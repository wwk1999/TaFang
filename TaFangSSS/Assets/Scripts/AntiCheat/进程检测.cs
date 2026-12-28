using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using UnityEngine;

/// <summary>
/// 作弊工具检测：
/// 1) 特征库：常见修改器/调试器的进程名、窗口标题、本进程注入模块；
/// 2) 句柄扫描：枚举系统句柄，找出“持有本进程写内存权限”的外部进程，
///    不依赖工具名字，改名/自研修改器也能抓到。
/// 全部在后台线程扫描，主线程只读取结果，不注入、不拦截、不结束任何进程。
/// </summary>
public static class 进程检测
{
    private const int 扫描间隔秒 = 5;
    private const int 进程查询权限 = 0x1000;      // PROCESS_QUERY_LIMITED_INFORMATION
    private const int 进程复制句柄权限 = 0x0040;  // PROCESS_DUP_HANDLE
    private const uint 写内存权限掩码 = 0x28;     // PROCESS_VM_WRITE | PROCESS_VM_OPERATION

    // ---------------- 特征库 ----------------

    private static readonly string[] 进程关键字 =
    {
        "cheatengine", "cheat engine", "artmoney", "wemod",
        "flingtrainer", "fling trainer", "mrantifun", "cheathappens", "cheat happens",
        "3dmgame", "ali213", ".trainer", "trainer.", " trainer",
        "修改器", "风灵", "作弊"
    };

    private static readonly string[] 调试器文件名 =
    {
        "x64dbg.exe", "x32dbg.exe", "ollydbg.exe", "windbg.exe",
        "ida.exe", "ida64.exe", "idaq.exe", "idaq64.exe"
    };

    private static readonly string[] 窗口关键字 =
    {
        "cheat engine", "artmoney", "wemod", "cheat happens",
        "x64dbg", "ollydbg", "windbg", "修改器", "风灵", "作弊"
    };

    private static readonly string[] 模块关键字 =
    {
        "speedhack", "cheatengine", "wemod"
    };

    // 句柄扫描白名单：系统进程、杀毒、Overlay、开发调试器
    private static readonly string[] 句柄白名单 =
    {
        "system", "csrss", "wininit", "winlogon", "services", "lsass", "svchost",
        "smss", "fontdrvhost", "dwm", "explorer", "sihost", "taskhostw",
        "msmpeng", "nissrv", "avast", "avgsvc", "bdservicehost", "ekrn", "ccsvchst",
        "mcshield", "sophos", "symantec", "360", "qqpcmgr", "huorong", "usysdiag",
        "steam", "steamwebhelper", "gameoverlayui", "devenv", "rider64", "msvsmon", "vsdbg",
        "obs", "rtss", "conhost", "epicgameslauncher", "galaxyclient", "battlenet",
        "origin", "eadesktop", "ubisoft", "rockstar", "unityhub", "unitycrashhandler", "dotnet"
    };

    // ---------------- 运行时状态 ----------------

    private static readonly int[] 进程缓冲 = new int[2048];
    private static readonly StringBuilder 文本缓冲 = new StringBuilder(1024);
    private static readonly StringBuilder 窗口文本 = new StringBuilder(256);
    private static readonly EnumWindowsProc 窗口回调 = 检查单个窗口;

    private static bool 已初始化;
    private static bool 平台可用;
    private static float 下次扫描时间;
    private static int 扫描中;
    private static bool 找到关键窗口;
    private static IntPtr 句柄缓冲;
    private static int 句柄缓冲长度;
    private static int 父进程Id = -1;

    // 后台扫描结果，主线程只读
    private static int 结果类型; // 0=无 1=特征库 2=调试器 3=句柄
    private static volatile string 结果名称 = string.Empty;

    private static bool 已上报标记;

    public static void 采样()
    {
        if (!已初始化)
        {
            已初始化 = true;
            平台可用 = Application.platform == RuntimePlatform.WindowsPlayer ||
                       Application.platform == RuntimePlatform.WindowsEditor;
            下次扫描时间 = Time.unscaledTime;
        }

        if (!平台可用) return;

        if (Time.unscaledTime >= 下次扫描时间 && Interlocked.CompareExchange(ref 扫描中, 1, 0) == 0)
        {
            下次扫描时间 = Time.unscaledTime + 扫描间隔秒;
            System.Threading.Tasks.Task.Run(() =>
            {
                try
                {
                    执行扫描();
                }
                catch
                {
                }
                finally
                {
                    Interlocked.Exchange(ref 扫描中, 0);
                }
            });
        }

        int 类型 = Volatile.Read(ref 结果类型);
        if (类型 != 0)
        {
            if (!已上报标记)
            {
                已上报标记 = true;
                反作弊管理器.S.标记作弊工具(结果名称);
            }
        }
        else if (已上报标记)
        {
            已上报标记 = false;
            反作弊管理器.S.清除作弊工具标记();
        }
    }

    private static void 执行扫描()
    {
        int 类型 = 0;
        string 名称 = string.Empty;

        if (检查调试器())
        {
            类型 = 2;
            名称 = "调试器";
        }

        if (类型 == 0)
        {
            string 进程 = 查找可疑进程();
            if (进程 != null)
            {
                类型 = 1;
                名称 = 进程;
            }
        }

        if (类型 == 0 && 查找关键窗口())
        {
            类型 = 1;
            名称 = "修改器窗口";
        }

        if (类型 == 0)
        {
            string 模块 = 查找注入模块();
            if (模块 != null)
            {
                类型 = 1;
                名称 = 模块;
            }
        }

        if (类型 == 0)
        {
            string 外部 = 查找写内存句柄();
            if (外部 != null)
            {
                类型 = 3;
                名称 = 外部;
            }
        }

        结果名称 = 名称;
        Volatile.Write(ref 结果类型, 类型);
    }

    // ---------------- 调试器 ----------------

    [DllImport("kernel32.dll")]
    private static extern bool IsDebuggerPresent();

    [DllImport("kernel32.dll")]
    private static extern bool CheckRemoteDebuggerPresent(IntPtr 进程句柄, ref bool 调试中);

    [DllImport("kernel32.dll")]
    private static extern IntPtr GetCurrentProcess();

    private static bool 检查调试器()
    {
#if UNITY_EDITOR
        // 编辑器下 VS/Rider 的调试器会误报，开发期跳过
        return false;
#else
        try
        {
            if (IsDebuggerPresent()) return true;
            bool 调试中 = false;
            CheckRemoteDebuggerPresent(GetCurrentProcess(), ref 调试中);
            return 调试中;
        }
        catch
        {
            return false;
        }
#endif
    }

    // ---------------- 特征库：进程 ----------------

    [DllImport("psapi.dll", SetLastError = true)]
    private static extern bool EnumProcesses(int[] 进程列表, int 字节数, out int 返回字节数);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr OpenProcess(int 访问权限, bool 继承句柄, int 进程Id);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool QueryFullProcessImageNameW(IntPtr 进程句柄, int 标志, StringBuilder 路径, ref int 大小);

    [DllImport("kernel32.dll")]
    private static extern bool CloseHandle(IntPtr 句柄);

    [DllImport("kernel32.dll")]
    private static extern int GetCurrentProcessId();

    private static string 查找可疑进程()
    {
        int 返回字节;
        if (!EnumProcesses(进程缓冲, 进程缓冲.Length * sizeof(int), out 返回字节)) return null;

        int 数量 = 返回字节 / sizeof(int);
        int 自身 = GetCurrentProcessId();

        for (int i = 0; i < 数量 && i < 进程缓冲.Length; i++)
        {
            int 进程Id = 进程缓冲[i];
            if (进程Id <= 0 || 进程Id == 自身) continue;

            string 文件名 = 读取进程名(进程Id);
            if (string.IsNullOrEmpty(文件名)) continue;

            string 小写 = 文件名.ToLowerInvariant();
            if (包含任一(小写, 进程关键字) || 匹配调试器(小写)) return 文件名;
        }

        return null;
    }

    private static bool 匹配调试器(string 文件名)
    {
        for (int i = 0; i < 调试器文件名.Length; i++)
        {
            if (文件名 == 调试器文件名[i]) return true;
        }
        return false;
    }

    private static string 读取进程名(int 进程Id)
    {
        IntPtr 句柄 = OpenProcess(进程查询权限, false, 进程Id);
        if (句柄 == IntPtr.Zero) return null;

        try
        {
            文本缓冲.Length = 0;
            int 大小 = 文本缓冲.Capacity;
            if (!QueryFullProcessImageNameW(句柄, 0, 文本缓冲, ref 大小)) return null;
            return Path.GetFileName(文本缓冲.ToString());
        }
        finally
        {
            CloseHandle(句柄);
        }
    }

    // ---------------- 特征库：窗口 ----------------

    private delegate bool EnumWindowsProc(IntPtr 窗口句柄, IntPtr 参数);

    [DllImport("user32.dll")]
    private static extern bool EnumWindows(EnumWindowsProc 回调, IntPtr 参数);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int GetWindowTextW(IntPtr 窗口句柄, StringBuilder 文本, int 最大长度);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int GetClassNameW(IntPtr 窗口句柄, StringBuilder 文本, int 最大长度);

    [DllImport("user32.dll")]
    private static extern bool IsWindowVisible(IntPtr 窗口句柄);

    private static bool 查找关键窗口()
    {
        找到关键窗口 = false;
        try
        {
            EnumWindows(窗口回调, IntPtr.Zero);
        }
        catch
        {
            找到关键窗口 = false;
        }
        return 找到关键窗口;
    }

    private static bool 检查单个窗口(IntPtr 窗口句柄, IntPtr 参数)
    {
        if (!IsWindowVisible(窗口句柄)) return true;

        窗口文本.Length = 0;
        GetWindowTextW(窗口句柄, 窗口文本, 窗口文本.Capacity);
        if (包含任一(窗口文本.ToString().ToLowerInvariant(), 窗口关键字))
        {
            找到关键窗口 = true;
            return false;
        }

        窗口文本.Length = 0;
        GetClassNameW(窗口句柄, 窗口文本, 窗口文本.Capacity);
        if (包含任一(窗口文本.ToString().ToLowerInvariant(), 窗口关键字))
        {
            找到关键窗口 = true;
            return false;
        }

        return true;
    }

    // ---------------- 特征库：本进程注入模块 ----------------

    [DllImport("psapi.dll", SetLastError = true)]
    private static extern bool EnumProcessModules(IntPtr 进程句柄, IntPtr[] 模块列表, int 字节数, out int 返回字节数);

    [DllImport("psapi.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern int GetModuleFileNameExW(IntPtr 进程句柄, IntPtr 模块句柄, StringBuilder 路径, int 最大长度);

    private static string 查找注入模块()
    {
        var 模块列表 = new IntPtr[256];
        int 返回字节;
        if (!EnumProcessModules(GetCurrentProcess(), 模块列表, 模块列表.Length * IntPtr.Size, out 返回字节)) return null;

        int 数量 = Math.Min(模块列表.Length, 返回字节 / IntPtr.Size);
        var 路径 = new StringBuilder(512);

        for (int i = 0; i < 数量; i++)
        {
            路径.Length = 0;
            if (GetModuleFileNameExW(GetCurrentProcess(), 模块列表[i], 路径, 路径.Capacity) == 0) continue;

            string 小写 = 路径.ToString().ToLowerInvariant();
            if (包含任一(小写, 模块关键字)) return Path.GetFileName(路径.ToString());
        }

        return null;
    }

    // ---------------- 句柄扫描：谁持有本进程的写内存权限 ----------------

    [StructLayout(LayoutKind.Sequential)]
    private struct 进程基本信息
    {
        public IntPtr 退出状态;
        public IntPtr Peb地址;
        public IntPtr 亲和掩码;
        public int 基础优先级;
        public int 保留;
        public IntPtr 进程Id;
        public IntPtr 父进程Id;
    }

    [DllImport("ntdll.dll")]
    private static extern int NtQuerySystemInformation(int 信息类别, IntPtr 信息, int 长度, out int 返回长度);

    [DllImport("ntdll.dll")]
    private static extern int NtQueryInformationProcess(IntPtr 进程句柄, int 信息类别,
        ref 进程基本信息 信息, int 长度, out int 返回长度);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool DuplicateHandle(IntPtr 源进程, IntPtr 源句柄, IntPtr 目标进程,
        out IntPtr 目标句柄, uint 访问权限, bool 继承句柄, uint 选项);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern uint GetProcessId(IntPtr 进程句柄);

    private static int 获取父进程Id()
    {
        if (父进程Id >= 0) return 父进程Id;

        父进程Id = 0;
        try
        {
            var 信息 = new 进程基本信息();
            int 状态 = NtQueryInformationProcess(GetCurrentProcess(), 0, ref 信息,
                Marshal.SizeOf<进程基本信息>(), out _);
            if (状态 == 0) 父进程Id = (int)信息.父进程Id.ToInt64();
        }
        catch
        {
        }
        return 父进程Id;
    }

    private static string 查找写内存句柄()
    {
        IntPtr 自身句柄 = OpenProcess(进程查询权限, false, GetCurrentProcessId());
        if (自身句柄 == IntPtr.Zero) return null;

        try
        {
            int 长度 = 句柄缓冲长度 > 0 ? Math.Max(句柄缓冲长度, 8 * 1024 * 1024) : 8 * 1024 * 1024;

            for (int 尝试 = 0; 尝试 < 5; 尝试++)
            {
                if (句柄缓冲 == IntPtr.Zero || 句柄缓冲长度 < 长度)
                {
                    if (句柄缓冲 != IntPtr.Zero)
                    {
                        Marshal.FreeHGlobal(句柄缓冲);
                        句柄缓冲 = IntPtr.Zero;
                        句柄缓冲长度 = 0;
                    }

                    句柄缓冲 = Marshal.AllocHGlobal(长度);
                    句柄缓冲长度 = 长度;
                }

                int 返回;
                int 状态 = NtQuerySystemInformation(64, 句柄缓冲, 句柄缓冲长度, out 返回);
                if (状态 == 0)
                {
                    return 解析句柄表(句柄缓冲, 自身句柄);
                }

                if (状态 != unchecked((int)0xC0000004)) return null;
                长度 = Math.Max(返回 + 1024 * 1024, 句柄缓冲长度 * 2);
                if (长度 > 64 * 1024 * 1024) return null;
            }
        }
        finally
        {
            CloseHandle(自身句柄);
        }

        return null;
    }

    private static string 解析句柄表(IntPtr 基址, IntPtr 自身句柄)
    {
        long 数量 = Marshal.ReadIntPtr(基址, 0).ToInt64();
        if (数量 <= 0) return null;

        int 指针 = IntPtr.Size;
        int 项大小 = 指针 == 8 ? 40 : 28;
        int Pid偏移 = 指针;
        int 句柄偏移 = 指针 * 2;
        int 权限偏移 = 指针 * 3;
        int 类型偏移 = 指针 * 3 + 6;
        long 起点 = 基址.ToInt64() + 指针 * 2;
        long 自身Id = GetCurrentProcessId();
        int 父Id = 获取父进程Id();
        uint 自身句柄值 = (uint)(long)自身句柄;

        ushort 进程类型 = 0;
        for (long i = 0; i < 数量; i++)
        {
            IntPtr 项 = new IntPtr(起点 + i * 项大小);
            if ((uint)(long)Marshal.ReadIntPtr(项, 句柄偏移) != 自身句柄值) continue;
            if (Marshal.ReadIntPtr(项, Pid偏移).ToInt64() != 自身Id) continue;
            进程类型 = (ushort)Marshal.ReadInt16(项, 类型偏移);
            break;
        }

        if (进程类型 == 0) return null;

        for (long i = 0; i < 数量; i++)
        {
            IntPtr 项 = new IntPtr(起点 + i * 项大小);
            if ((ushort)Marshal.ReadInt16(项, 类型偏移) != 进程类型) continue;

            long 所属Id = Marshal.ReadIntPtr(项, Pid偏移).ToInt64();
            // 跳过系统进程、自己和父进程（启动器/Steam 通常持有全权限句柄）
            if (所属Id <= 4 || 所属Id == 自身Id || 所属Id == 父Id) continue;

            uint 权限 = (uint)Marshal.ReadInt32(项, 权限偏移);
            if ((权限 & 写内存权限掩码) != 写内存权限掩码) continue;

            string 名称 = 读取进程名((int)所属Id);
            if (string.IsNullOrEmpty(名称)) continue;
            if (是白名单(名称)) continue;

            // Object 字段在普通权限下可能被清零，不能用来比对；
            // 复制句柄后 GetProcessId 才能确认它指向的就是本进程
            if (目标是本进程(所属Id, (uint)(long)Marshal.ReadIntPtr(项, 句柄偏移))) return 名称;
        }

        return null;
    }

    private static bool 目标是本进程(long 所属Id, uint 句柄值)
    {
        IntPtr 源进程 = OpenProcess(进程复制句柄权限, false, (int)所属Id);
        if (源进程 == IntPtr.Zero) return false;

        try
        {
            IntPtr 副本;
            if (!DuplicateHandle(源进程, new IntPtr(句柄值), GetCurrentProcess(), out 副本, 0, false, 2))
            {
                return false;
            }

            try
            {
                return GetProcessId(副本) == (uint)GetCurrentProcessId();
            }
            finally
            {
                CloseHandle(副本);
            }
        }
        finally
        {
            CloseHandle(源进程);
        }
    }

    private static bool 是白名单(string 名称)
    {
        if (string.IsNullOrEmpty(名称)) return false;
        return 包含任一(名称.ToLowerInvariant(), 句柄白名单);
    }

    private static bool 包含任一(string 文本, string[] 关键字)
    {
        for (int i = 0; i < 关键字.Length; i++)
        {
            if (文本.Contains(关键字[i])) return true;
        }
        return false;
    }
}
