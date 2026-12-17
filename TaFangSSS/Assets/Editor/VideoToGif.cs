using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using UnityEngine.Networking;
using Debug = UnityEngine.Debug;

/// <summary>
/// 视频批量转 GIF 工具
/// 1. 选择/拖入包含 .mp4 的视频文件夹
/// 2. 设置帧率、宽度、起始时间、时长等
/// 3. 一键调用 ffmpeg 批量转成同目录(或 gif 子目录)下的 .gif
/// 首次使用会自动下载 ffmpeg 到 Library/VideoToGif，之后复用
/// 菜单: Tools / 视频转GIF
/// </summary>
public class VideoToGif : EditorWindow
{
    const string PrefFolder = "VideoToGif.Folder";
    const string PrefFFmpeg = "VideoToGif.FFmpegPath";
    const string PrefFps = "VideoToGif.Fps";
    const string PrefWidth = "VideoToGif.Width";

    // 国内可直连的 ffmpeg 静态单文件(约 80MB)
    static readonly string[] DownloadUrls =
    {
        "https://cdn.npmmirror.com/binaries/ffmpeg-static/b6.0/ffmpeg-win32-x64",
        "https://registry.npmmirror.com/-/binary/ffmpeg-static/b6.0/ffmpeg-win32-x64"
    };

    static readonly string[] VideoExts = { ".mp4", ".mov", ".m4v", ".avi", ".mkv", ".webm" };

    enum Stage { Idle, Downloading, Converting }

    // ===== 转换参数 =====
    string folderPath = "";
    bool recursive = false;
    int fps = 12;
    int width = 640;
    float startTime;
    float duration;
    bool loop = true;
    bool outputToSubFolder;
    bool skipExisting;

    // ===== 运行状态 =====
    Stage stage = Stage.Idle;
    string ffmpegPath = "";
    string status = "请选择或拖入包含 .mp4 的文件夹";

    readonly List<string> videos = new List<string>();
    readonly List<string> queue = new List<string>();
    int fileIndex;
    int okCount, failCount;

    // 下载
    UnityWebRequest downloadReq;
    float downloadProgress;
    int downloadUrlIndex;
    bool convertAfterSetup;

    // 进程与进度
    Process convertProc;
    readonly ConcurrentQueue<string> progressLines = new ConcurrentQueue<string>();
    readonly ConcurrentQueue<string> errorLines = new ConcurrentQueue<string>();
    float totalSeconds;
    float doneSeconds;

    Vector2 listScroll;
    double lastRepaint;
    bool lastRecursive;
    Rect folderRowRect;

    static string FFmpegDir
    {
        get { return Path.Combine(Path.GetDirectoryName(Application.dataPath), "Library", "VideoToGif"); }
    }

    [MenuItem("Tools/视频转GIF")]
    static void Open()
    {
        var win = GetWindow<VideoToGif>("视频转 GIF");
        win.minSize = new Vector2(700, 600);
    }

    void OnEnable()
    {
        folderPath = EditorPrefs.GetString(PrefFolder, "");

        // 默认指向项目里的 视频 文件夹
        if (string.IsNullOrEmpty(folderPath))
        {
            string def = Path.Combine(Application.dataPath, "Scripts", "视频").Replace('/', '\\');
            if (Directory.Exists(def)) folderPath = def;
        }

        fps = EditorPrefs.GetInt(PrefFps, 12);
        width = EditorPrefs.GetInt(PrefWidth, 640);
        ffmpegPath = EditorPrefs.GetString(PrefFFmpeg, "");
        if (string.IsNullOrEmpty(ffmpegPath) || !File.Exists(ffmpegPath))
            ffmpegPath = Path.Combine(FFmpegDir, "ffmpeg.exe");
        if (!File.Exists(ffmpegPath)) ffmpegPath = "";

        if (!string.IsNullOrEmpty(folderPath)) ScanVideos();

        EditorApplication.update += Tick;
    }

    void OnDisable()
    {
        EditorApplication.update -= Tick;
        KillProcess(convertProc);
        convertProc = null;
        if (downloadReq != null)
        {
            downloadReq.Abort();
            downloadReq.Dispose();
            downloadReq = null;
        }
        EditorPrefs.SetString(PrefFolder, folderPath);
        EditorPrefs.SetInt(PrefFps, fps);
        EditorPrefs.SetInt(PrefWidth, width);
    }

    static void KillProcess(Process p)
    {
        try
        {
            if (p != null && !p.HasExited) p.Kill();
        }
        catch { }
    }

    // =====================================================================
    // 界面
    // =====================================================================
    void OnGUI()
    {
        // ===== ffmpeg 状态 =====
        GUILayout.Space(6);
        GUILayout.Label("ffmpeg", EditorStyles.boldLabel);
        using (new EditorGUILayout.HorizontalScope())
        {
            if (string.IsNullOrEmpty(ffmpegPath))
            {
                EditorGUILayout.HelpBox("未找到 ffmpeg，首次使用需下载一次(约 80MB)", MessageType.Warning);
            }
            else
            {
                using (new EditorGUI.DisabledScope(true))
                    EditorGUILayout.TextField(ffmpegPath);
            }

            using (new EditorGUI.DisabledScope(stage == Stage.Downloading))
            {
                if (GUILayout.Button(string.IsNullOrEmpty(ffmpegPath) ? "自动下载" : "重新下载", GUILayout.Width(80)))
                    StartDownload(false);
                if (GUILayout.Button("浏览", GUILayout.Width(50)))
                {
                    string p = EditorUtility.OpenFilePanel("选择 ffmpeg.exe", "", "exe");
                    if (!string.IsNullOrEmpty(p))
                    {
                        ffmpegPath = p.Replace('/', '\\');
                        EditorPrefs.SetString(PrefFFmpeg, ffmpegPath);
                    }
                }
            }
        }

        // ===== 视频文件夹 =====
        GUILayout.Space(6);
        GUILayout.Label("视频文件夹", EditorStyles.boldLabel);
        using (new EditorGUILayout.HorizontalScope())
        {
            folderPath = EditorGUILayout.TextField(folderPath);
            if (GUILayout.Button("浏览", GUILayout.Width(50)))
            {
                string p = EditorUtility.OpenFolderPanel("选择视频文件夹", folderPath, "");
                if (!string.IsNullOrEmpty(p))
                {
                    folderPath = p.Replace('/', '\\');
                    EditorPrefs.SetString(PrefFolder, folderPath);
                    ScanVideos();
                }
            }
            if (GUILayout.Button("扫描", GUILayout.Width(50))) ScanVideos();
        }
        folderRowRect = GUILayoutUtility.GetLastRect();
        HandleDragDrop();

        recursive = EditorGUILayout.ToggleLeft("包含子文件夹", recursive);
        if (recursive != lastRecursive)
        {
            lastRecursive = recursive;
            ScanVideos();
        }

        // ===== 扫描结果 =====
        GUILayout.Space(4);
        if (videos.Count == 0)
        {
            EditorGUILayout.HelpBox(string.IsNullOrEmpty(folderPath) ? "请选择视频文件夹" : "该文件夹内没有找到视频文件", MessageType.Info);
        }
        else
        {
            EditorGUILayout.LabelField("找到 " + videos.Count + " 个视频", EditorStyles.miniBoldLabel);
            listScroll = EditorGUILayout.BeginScrollView(listScroll, GUILayout.Height(90));
            foreach (var v in videos)
                EditorGUILayout.LabelField("• " + Path.GetFileName(v), EditorStyles.miniLabel);
            EditorGUILayout.EndScrollView();
        }

        // ===== 参数 =====
        GUILayout.Space(6);
        GUILayout.Label("转换参数", EditorStyles.boldLabel);
        using (new EditorGUILayout.HorizontalScope())
        {
            fps = EditorGUILayout.IntSlider("帧率", fps, 1, 30);
            width = EditorGUILayout.IntSlider("宽度", width, 0, 1920);
        }
        using (new EditorGUILayout.HorizontalScope())
        {
            GUILayout.Label("0 帧率 = 原始，宽度 0 = 原始尺寸", EditorStyles.miniLabel);
        }
        using (new EditorGUILayout.HorizontalScope())
        {
            startTime = EditorGUILayout.FloatField("起始(秒)", Mathf.Max(0f, startTime));
            duration = EditorGUILayout.FloatField("时长(秒)", Mathf.Max(0f, duration));
            GUILayout.Label(duration <= 0f ? "0 = 整段" : "", EditorStyles.miniLabel, GUILayout.Width(60));
        }
        loop = EditorGUILayout.ToggleLeft("无限循环播放", loop);
        outputToSubFolder = EditorGUILayout.ToggleLeft("输出到同级 gif 子文件夹", outputToSubFolder);
        skipExisting = EditorGUILayout.ToggleLeft("跳过已存在的 .gif", skipExisting);

        // ===== 操作 =====
        GUILayout.Space(8);
        using (new EditorGUILayout.HorizontalScope())
        {
            bool busy = stage != Stage.Idle;
            using (new EditorGUI.DisabledScope(busy || videos.Count == 0))
            {
                if (GUILayout.Button("开始转换", GUILayout.Height(30)))
                {
                    if (string.IsNullOrEmpty(ffmpegPath)) StartDownload(true);
                    else StartConvertQueue();
                }
            }
            using (new EditorGUI.DisabledScope(!busy))
            {
                if (GUILayout.Button("取消", GUILayout.Height(30), GUILayout.Width(70))) CancelAll();
            }
        }

        // ===== 进度 =====
        GUILayout.Space(6);
        string barLabel = status;
        float barValue = 0f;
        switch (stage)
        {
            case Stage.Downloading:
                barValue = downloadProgress;
                barLabel = "下载 ffmpeg " + Mathf.RoundToInt(downloadProgress * 100f) + "%";
                break;
            case Stage.Converting:
                barValue = queue.Count == 0 ? 0f : (fileIndex + FileProgress()) / queue.Count;
                barLabel = status;
                break;
        }

        var rect = GUILayoutUtility.GetRect(10f, 20f, GUILayout.ExpandWidth(true));
        EditorGUI.ProgressBar(rect, Mathf.Clamp01(barValue), barLabel);

        if (stage == Stage.Converting)
        {
            float p = FileProgress();
            if (p > 0f) EditorGUILayout.LabelField("当前文件 " + Mathf.RoundToInt(p * 100f) + "%", EditorStyles.miniLabel);
        }

        if (!string.IsNullOrEmpty(ffmpegPath))
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("打开 ffmpeg 所在目录", EditorStyles.miniButton))
                    EditorUtility.RevealInFinder(ffmpegPath);
                if (!string.IsNullOrEmpty(folderPath) && Directory.Exists(folderPath))
                {
                    if (GUILayout.Button("打开输出目录", EditorStyles.miniButton))
                        EditorUtility.RevealInFinder(outputToSubFolder ? Path.Combine(folderPath, "gif") : folderPath);
                }
            }
        }
    }

    float FileProgress()
    {
        if (totalSeconds <= 0.01f) return 0f;
        return Mathf.Clamp01(doneSeconds / totalSeconds);
    }

    void HandleDragDrop()
    {
        var evt = Event.current;
        if (!folderRowRect.Contains(evt.mousePosition)) return;

        if (evt.type == EventType.DragUpdated && DragAndDrop.paths.Length > 0 && Directory.Exists(DragAndDrop.paths[0]))
            DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
        else if (evt.type == EventType.DragPerform && DragAndDrop.paths.Length > 0 && Directory.Exists(DragAndDrop.paths[0]))
        {
            folderPath = DragAndDrop.paths[0].Replace('/', '\\');
            EditorPrefs.SetString(PrefFolder, folderPath);
            DragAndDrop.AcceptDrag();
            ScanVideos();
        }
    }

    // =====================================================================
    // 扫描
    // =====================================================================
    void ScanVideos()
    {
        videos.Clear();
        if (string.IsNullOrEmpty(folderPath) || !Directory.Exists(folderPath))
        {
            status = "文件夹不存在";
            Repaint();
            return;
        }

        var opt = recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
        foreach (var f in Directory.GetFiles(folderPath, "*.*", opt))
        {
            string ext = Path.GetExtension(f).ToLowerInvariant();
            if (Array.IndexOf(VideoExts, ext) >= 0) videos.Add(f);
        }
        videos.Sort(StringComparer.OrdinalIgnoreCase);
        status = videos.Count == 0 ? "没有找到视频文件" : "共 " + videos.Count + " 个视频，等待转换";
        Repaint();
    }

    // =====================================================================
    // ffmpeg 下载
    // =====================================================================
    void StartDownload(bool convertWhenReady)
    {
        convertAfterSetup = convertWhenReady;
        downloadUrlIndex = 0;
        BeginDownloadRequest();
    }

    void BeginDownloadRequest()
    {
        try
        {
            Directory.CreateDirectory(FFmpegDir);
            string partPath = Path.Combine(FFmpegDir, "ffmpeg.download");
            if (File.Exists(partPath)) File.Delete(partPath);

            downloadReq = UnityWebRequest.Get(DownloadUrls[downloadUrlIndex]);
            downloadReq.downloadHandler = new DownloadHandlerFile(partPath);
            downloadReq.SendWebRequest();
            downloadProgress = 0f;
            stage = Stage.Downloading;
            status = "开始下载 ffmpeg (" + (downloadUrlIndex + 1) + "/" + DownloadUrls.Length + ")";
        }
        catch (Exception e)
        {
            status = "下载启动失败: " + e.Message;
            stage = Stage.Idle;
            convertAfterSetup = false;
        }
        Repaint();
    }

    // =====================================================================
    // 转换队列
    // =====================================================================
    void StartConvertQueue()
    {
        if (videos.Count == 0) { status = "没有可转换的视频"; Repaint(); return; }

        queue.Clear();
        queue.AddRange(videos);
        fileIndex = 0;
        okCount = 0;
        failCount = 0;
        stage = Stage.Converting;
        NextFile();
    }

    string OutputPathFor(string src)
    {
        string dir = Path.GetDirectoryName(src);
        if (outputToSubFolder) dir = Path.Combine(dir, "gif");
        return Path.Combine(dir, Path.GetFileNameWithoutExtension(src) + ".gif");
    }

    void NextFile()
    {
        while (fileIndex < queue.Count)
        {
            string src = queue[fileIndex];
            string dst = OutputPathFor(src);

            if (skipExisting && File.Exists(dst))
            {
                fileIndex++;
                continue;
            }

            if (string.IsNullOrEmpty(ffmpegPath) || !File.Exists(ffmpegPath))
            {
                status = "ffmpeg 不可用，已停止";
                stage = Stage.Idle;
                Repaint();
                return;
            }

            try
            {
                string dir = Path.GetDirectoryName(dst);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

                totalSeconds = ProbeDuration(src);
                doneSeconds = 0f;

                var psi = new ProcessStartInfo(ffmpegPath, BuildArgs(src, dst))
                {
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    StandardOutputEncoding = System.Text.Encoding.UTF8,
                    StandardErrorEncoding = System.Text.Encoding.UTF8
                };

                var p = new Process { StartInfo = psi };
                p.OutputDataReceived += (s, e) =>
                {
                    if (!string.IsNullOrEmpty(e.Data)) progressLines.Enqueue(e.Data);
                };
                p.ErrorDataReceived += (s, e) =>
                {
                    if (!string.IsNullOrEmpty(e.Data)) errorLines.Enqueue(e.Data);
                };
                p.Start();
                p.BeginOutputReadLine();
                p.BeginErrorReadLine();
                convertProc = p;

                status = "转换中 (" + (fileIndex + 1) + "/" + queue.Count + "): " + Path.GetFileName(src);
            }
            catch (Exception e)
            {
                failCount++;
                status = "启动转换失败: " + e.Message;
                fileIndex++;
                continue;
            }
            Repaint();
            return;
        }

        FinishAll();
    }

    string BuildArgs(string src, string dst)
    {
        string vf = "fps=" + fps.ToString(CultureInfo.InvariantCulture);
        if (width > 0) vf += ",scale=" + width.ToString(CultureInfo.InvariantCulture) + ":-1:flags=lanczos";
        vf += ",split[s0][s1];[s0]palettegen=stats_mode=diff[p];[s1][p]paletteuse=dither=bayer:bayer_scale=5:diff_mode=rectangle";

        var sb = new System.Text.StringBuilder();
        sb.Append("-hide_banner -loglevel error -y -progress pipe:1 -nostats ");
        if (startTime > 0f)
            sb.Append("-ss ").Append(startTime.ToString("0.###", CultureInfo.InvariantCulture)).Append(' ');
        if (duration > 0f)
            sb.Append("-t ").Append(duration.ToString("0.###", CultureInfo.InvariantCulture)).Append(' ');
        sb.Append("-i \"").Append(src).Append("\" ");
        sb.Append("-vf \"").Append(vf).Append("\" ");
        sb.Append("-loop ").Append(loop ? 0 : -1).Append(' ');
        sb.Append('"').Append(dst).Append('"');
        return sb.ToString();
    }

    float ProbeDuration(string file)
    {
        try
        {
            var psi = new ProcessStartInfo(ffmpegPath, "-hide_banner -i \"" + file + "\"")
            {
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardError = true
            };
            using (var p = Process.Start(psi))
            {
                string err = p.StandardError.ReadToEnd();
                p.WaitForExit();
                var m = Regex.Match(err, @"Duration:\s*(\d+):(\d+):(\d+(?:\.\d+)?)");
                if (m.Success)
                {
                    int h = int.Parse(m.Groups[1].Value);
                    int mi = int.Parse(m.Groups[2].Value);
                    float s = float.Parse(m.Groups[3].Value, CultureInfo.InvariantCulture);
                    return h * 3600f + mi * 60f + s;
                }
            }
        }
        catch { }
        return 0f;
    }

    void FinishAll()
    {
        stage = Stage.Idle;
        convertProc = null;
        status = "完成: 成功 " + okCount + " 个" + (failCount > 0 ? "，失败 " + failCount + " 个" : "");
        AssetDatabase.Refresh();
        Repaint();
    }

    void CancelAll()
    {
        KillProcess(convertProc);
        convertProc = null;
        if (downloadReq != null)
        {
            downloadReq.Abort();
            downloadReq.Dispose();
            downloadReq = null;
        }
        stage = Stage.Idle;
        convertAfterSetup = false;
        status = "已取消";
        Repaint();
    }

    // =====================================================================
    // 轮询
    // =====================================================================
    void Tick()
    {
        switch (stage)
        {
            case Stage.Downloading:
                if (downloadReq == null) return;
                HandleDownload();
                break;

            case Stage.Converting:
                if (convertProc == null) return;
                DrainProgress();
                if (!convertProc.HasExited) { RequestRepaint(); return; }
                FinishCurrentFile();
                break;
        }
    }

    void HandleDownload()
    {
        downloadProgress = downloadReq.downloadProgress;
        if (!downloadReq.isDone) { RequestRepaint(); return; }

        bool ok = downloadReq.result == UnityWebRequest.Result.Success;
        string err = downloadReq.error;
        downloadReq.Dispose();
        downloadReq = null;

        string partPath = Path.Combine(FFmpegDir, "ffmpeg.download");
        long len = File.Exists(partPath) ? new FileInfo(partPath).Length : 0;

        // 下载完整且体积合理才算成功
        if (ok && len > 10 * 1024 * 1024)
        {
            try
            {
                string exePath = Path.Combine(FFmpegDir, "ffmpeg.exe");
                if (File.Exists(exePath)) File.Delete(exePath);
                File.Move(partPath, exePath);
                ffmpegPath = exePath;
                EditorPrefs.SetString(PrefFFmpeg, ffmpegPath);
                stage = Stage.Idle;
                status = "ffmpeg 准备完成";
                if (convertAfterSetup)
                {
                    convertAfterSetup = false;
                    StartConvertQueue();
                    return;
                }
            }
            catch (Exception e)
            {
                status = "ffmpeg 安装失败: " + e.Message;
                stage = Stage.Idle;
                convertAfterSetup = false;
            }
            Repaint();
            return;
        }

        try { if (File.Exists(partPath)) File.Delete(partPath); } catch { }

        // 换下一个镜像重试
        downloadUrlIndex++;
        if (downloadUrlIndex < DownloadUrls.Length)
        {
            BeginDownloadRequest();
            return;
        }

        status = "ffmpeg 下载失败: " + (string.IsNullOrEmpty(err) ? "文件不完整，可手动指定 ffmpeg.exe" : err);
        stage = Stage.Idle;
        convertAfterSetup = false;
        Repaint();
    }

    void DrainProgress()
    {
        string line;
        while (progressLines.TryDequeue(out line))
        {
            var m = Regex.Match(line, @"^(?:out_time_us|out_time_ms)=(\d+)");
            if (m.Success)
                doneSeconds = long.Parse(m.Groups[1].Value) / 1000000f;
        }
        while (errorLines.TryDequeue(out line))
        {
            if (!string.IsNullOrWhiteSpace(line)) status = line.Trim();
        }
    }

    void FinishCurrentFile()
    {
        int code;
        try
        {
            convertProc.WaitForExit();
            code = convertProc.ExitCode;
            convertProc.Dispose();
        }
        catch { code = -1; }
        convertProc = null;

        DrainProgress();
        string src = queue[fileIndex];
        string dst = OutputPathFor(src);

        if (code == 0 && File.Exists(dst))
        {
            okCount++;
            doneSeconds = totalSeconds;
        }
        else
        {
            failCount++;
            Debug.LogWarning("[视频转GIF] 转换失败: " + src + "\n" + status);
        }

        fileIndex++;
        NextFile();
    }

    void RequestRepaint()
    {
        // 限制重绘频率，避免每帧刷新拖慢编辑器
        if (EditorApplication.timeSinceStartup - lastRepaint < 0.1) return;
        lastRepaint = EditorApplication.timeSinceStartup;
        Repaint();
    }
}
