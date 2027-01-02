using System;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 按美术终版「炼器室与供奉_程序切图_V08/领主府供奉」的 图层坐标.csv（供奉申请页，1920×1080 左上原点）
/// 1:1 重拼 领主府界面.prefab 里 Canvas/bg/供奉panel 的静态外壳：
/// 整页底图、分栏线、标题花饰、栏底提示、页签、招募设置、详情/退出热区、外框角花。
/// 三套行 item（当前供奉item / 供奉申请item / 供奉保留item）与运行时逻辑保持原样不动。
/// 菜单：工具 / 拼装领主府供奉界面
/// </summary>
public static class 领主府供奉拼装
{
    const string 美术根 = "Assets/Art/美术终版/炼器室与供奉_程序切图_V08/领主府供奉/";
    const string 贴图目录 = "Assets/Resources/Sprite/领主府新/";
    const string 字体路径 = "Assets/Art/Font/ttf/演示魁本楷书 SDF.asset";
    const string 界面路径 = "Assets/Resources/Prefabs/Window/领主府/领主府界面.prefab";
    const string 预览输出 = "D:/TFSSS/领主府供奉_拼装对照.png";

    // 美术稿取色：栏底提示文字 48,78,66
    static readonly Color32 提示色 = new Color32(48, 78, 66, 255);
    static readonly Color32 个数金 = new Color32(248, 211, 140, 255);
    static readonly Color32 斜杠色 = new Color32(208, 198, 173, 255);

    static TMP_FontAsset 字体;

    /// <summary>新切图清单：源文件（相对美术根） → 目标名（落在 Assets/Resources/Sprite/领主府新）。</summary>
    static readonly (string 源, string 名)[] 切图清单 =
    {
        ("01_装饰底图/领主府供奉_页眉合并底图_1920x1080.png", "供奉_页眉合并底图_1920x1080"),
        ("02_独立花饰/09_供奉申请/08 左栏标题下分隔线.png", "供奉_左栏标题下分隔线_874x1"),
        ("02_独立花饰/09_供奉申请/33 右栏标题下分隔线.png", "供奉_右栏标题下分隔线_873x1"),
        ("02_独立花饰/09_供奉申请/09 当前供奉标题花饰.png", "供奉_当前供奉标题花饰_404x26"),
        ("02_独立花饰/09_供奉申请/32 左栏提示菱形.png", "供奉_左栏提示菱形_345x20"),
        ("02_独立花饰/09_供奉申请/51 右栏提示菱形.png", "供奉_右栏提示菱形_534x20"),
        ("03_按钮/供奉分页0_选中_226x59_ee9b8.png", "供奉_分页0选中_226x59"),
        ("03_按钮/供奉分页0_常态_218x51_b0a6e.png", "供奉_分页0常态_218x51"),
        ("03_按钮/供奉分页1_选中_227x59_cd846.png", "供奉_分页1选中_227x59"),
        ("03_按钮/供奉分页1_常态_219x51_43863.png", "供奉_分页1常态_219x51"),
        ("05_文字/按钮文字/申请列表_97x25_8cb94.png", "供奉_字_申请列表_97x25"),
        ("05_文字/按钮文字/保留列表_100x25_054d0.png", "供奉_字_保留列表_100x25"),
        ("03_按钮/按钮_浅色_170x49_7bc73.png", "供奉_按钮浅色_170x49"),
        ("05_文字/按钮文字/招募设置_90x22_09136.png", "供奉_字_招募设置_90x22"),
        ("02_前景装饰/外框角花.png", "供奉_外框角花_1920x1080"),
    };

    [MenuItem("工具/拼装领主府供奉界面")]
    public static void 拼装()
    {
        导入切图();
        字体 = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(字体路径);
        if (字体 == null) { Debug.LogError("找不到 TMP 字体：" + 字体路径); return; }

        重拼面板();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("领主府供奉界面拼装完成");
    }

    #region 切图

    static void 导入切图()
    {
        foreach (var 项 in 切图清单)
        {
            string 目标 = 贴图目录 + 项.名 + ".png";
            if (AssetDatabase.LoadAssetAtPath<Texture2D>(目标) == null)
                AssetDatabase.CopyAsset(美术根 + 项.源, 目标);
        }
        AssetDatabase.Refresh();

        foreach (var 项 in 切图清单)
        {
            var ti = AssetImporter.GetAtPath(贴图目录 + 项.名 + ".png") as TextureImporter;
            if (ti == null) continue;
            bool 脏 = false;
            if (ti.textureType != TextureImporterType.Sprite) { ti.textureType = TextureImporterType.Sprite; 脏 = true; }
            if (ti.spriteImportMode != SpriteImportMode.Single) { ti.spriteImportMode = SpriteImportMode.Single; 脏 = true; }
            if (ti.mipmapEnabled) { ti.mipmapEnabled = false; 脏 = true; }
            if (ti.maxTextureSize < 2048) { ti.maxTextureSize = 2048; 脏 = true; }
            if (ti.textureCompression != TextureImporterCompression.Uncompressed) { ti.textureCompression = TextureImporterCompression.Uncompressed; 脏 = true; }
            if (脏) ti.SaveAndReimport();
        }
    }

    static Sprite 取图(string 名)
    {
        var s = AssetDatabase.LoadAssetAtPath<Sprite>(贴图目录 + 名 + ".png");
        if (s == null) Debug.LogError("缺少切图：" + 名);
        return s;
    }

    #endregion

    #region 基础节点

    static RectTransform 节点(string 名, Transform 父, float x, float y, float w, float h)
    {
        var go = new GameObject(名, typeof(RectTransform));
        var rt = (RectTransform)go.transform;
        rt.SetParent(父, false);
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = new Vector2(x, -y);
        rt.sizeDelta = new Vector2(w, h);
        rt.localScale = Vector3.one;
        return rt;
    }

    static void 摆位(Transform 节点, float x, float y, float w, float h)
    {
        if (节点 == null) return;
        var rt = (RectTransform)节点;
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = new Vector2(x, -y);
        rt.sizeDelta = new Vector2(w, h);
        rt.localScale = Vector3.one;
    }

    static RectTransform 贴图(string 名, Transform 父, string 图, float x, float y, float w, float h)
    {
        var rt = 节点(名, 父, x, y, w, h);
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = 取图(图);
        img.type = Image.Type.Simple;
        img.raycastTarget = false;
        img.color = Color.white;
        return rt;
    }

    static void 换图(Transform 节点, string 图)
    {
        if (节点 == null) return;
        var img = 节点.GetComponent<Image>();
        if (img == null) img = 节点.gameObject.AddComponent<Image>();
        img.sprite = 取图(图);
        img.type = Image.Type.Simple;
        img.color = Color.white;
    }

    static void 删(Transform 父, string 名)
    {
        for (int i = 父.childCount - 1; i >= 0; i--)
        {
            var c = 父.GetChild(i);
            if (c.name == 名) UnityEngine.Object.DestroyImmediate(c.gameObject);
        }
    }

    static TextMeshProUGUI 文字(string 名, Transform 父, float x, float y, float w, float h, float 字号, Color 色, int 多语言Key)
    {
        var rt = 节点(名, 父, x, y, w, h);
        var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        t.font = 字体;
        t.fontSharedMaterial = 字体.material;
        t.fontSize = 字号;
        t.color = 色;
        t.alignment = TextAlignmentOptions.Center;
        t.enableWordWrapping = false;
        t.overflowMode = TextOverflowModes.Overflow;
        t.raycastTarget = false;
        t.text = Config.多语言Config.多语言配置[多语言Key].简体中文;

        var tool = rt.gameObject.AddComponent<多语言Tool>();
        tool.多语言Key = 多语言Key;
        tool.text = t;
        return t;
    }

    #endregion

    #region 重拼

    // 层级顺序（底 → 顶）
    static readonly string[] 层序 =
    {
        "供奉_合并底图",
        "左栏标题下分隔线", "当前供奉标题花饰", "字_当前供奉",
        "当前供奉个数", "当前供奉斜杠", "当前最大供奉个数", "当前供奉列表",
        "左栏提示菱形", "左栏提示文字",
        "右栏标题下分隔线",
        "申请列表Button", "保留列表Button", "招募设置Button",
        "供奉申请列表", "右栏提示菱形", "右栏提示文字",
        "外框角花",
    };

    static void 重拼面板()
    {
        var root = PrefabUtility.LoadPrefabContents(界面路径);
        try
        {
            var 面板 = root.transform.Find("Canvas/bg/供奉panel");
            if (面板 == null) { Debug.LogError("找不到 Canvas/bg/供奉panel"); return; }

            // 旧装饰（含上次拼装产物）全部清掉，重跑安全
            foreach (var 名 in new[]
            {
                "青绿山水底", "宣纸山水底", "分栏标题线", "标题分隔线", "菱形纹", "字_当前供奉",
                "字_供奉可提升道场各项产出效率",
                "字_接纳申请或让供奉下场后，供奉会进入保留列表。",
                "供奉_合并底图", "左栏标题下分隔线", "右栏标题下分隔线", "当前供奉标题花饰",
                "左栏提示菱形", "左栏提示文字", "右栏提示菱形", "右栏提示文字", "外框角花",
            })
                删(面板, 名);

            // 整页底图（顶栏已烘焙在里面）
            贴图("供奉_合并底图", 面板, "供奉_页眉合并底图_1920x1080", 0, 0, 1920, 1080);

            // 左栏
            贴图("左栏标题下分隔线", 面板, "供奉_左栏标题下分隔线_874x1", 51, 187, 874, 1);
            贴图("当前供奉标题花饰", 面板, "供奉_当前供奉标题花饰_404x26", 51, 122, 404, 26);
            // 题字与旧版逐字节一致，直接复用旧切图
            贴图("字_当前供奉", 面板, "0006_字_当前供奉_133x32", 99, 119, 133, 32);

            // 计数（数值 TMP 保持原节点，只摆位）
            var 个数 = 面板.Find("当前供奉个数");
            摆位(个数, 835, 121, 36, 26);
            设字号(个数, 28, 个数金);
            var 斜杠 = 面板.Find("当前供奉斜杠");
            摆位(斜杠, 876, 124, 12, 22);
            设字号(斜杠, 22, 斜杠色);
            var 最大 = 面板.Find("当前最大供奉个数");
            摆位(最大, 888, 124, 36, 22);
            设字号(最大, 22, 斜杠色);

            // 左右列表（行 item 不动，只与美术行底 881/880 对齐）
            摆位(面板.Find("当前供奉列表"), 46, 204, 881, 788);
            摆位(面板.Find("供奉申请列表"), 991, 204, 880, 788);

            // 栏底提示
            贴图("左栏提示菱形", 面板, "供奉_左栏提示菱形_345x20", 316, 1017, 345, 20);
            文字("左栏提示文字", 面板, 351, 1016, 273, 21, 19, 提示色, 980);
            贴图("右栏提示菱形", 面板, "供奉_右栏提示菱形_534x20", 1166, 1017, 534, 20);
            文字("右栏提示文字", 面板, 1201, 1016, 450, 21, 18, 提示色, 981);

            // 右栏标题线
            贴图("右栏标题下分隔线", 面板, "供奉_右栏标题下分隔线_873x1", 996, 187, 873, 1);

            // 页签（申请 / 保留）
            摆页签(面板);

            // 招募设置
            摆招募设置(面板);

            // 前景外框角花（美术稿顺序 246，压在最上面）
            贴图("外框角花", 面板, "供奉_外框角花_1920x1080", 0, 0, 1920, 1080);

            排层级(面板, 层序);

            // 页签花饰/文字按默认状态（供奉页 + 申请列表）落一份，运行期由 领主府 脚本继续切
            var 申请 = 面板.Find("申请列表Button");
            var 保留 = 面板.Find("保留列表Button");
            设显隐(root.transform, "Canvas/bg/供奉Button/供奉选中底", true);
            设显隐(root.transform, "Canvas/bg/供奉Button/供奉图标", false);
            设显隐(root.transform, "Canvas/bg/建筑Button/建筑选中底", false);
            设显隐(root.transform, "Canvas/bg/建筑Button/建筑图标", true);
            if (申请 != null)
            {
                设显隐(申请, "申请Tab选中底", true);
                设显隐(申请, "申请Tab常态底", false);
                设显隐(申请, "申请Tab文字选中", true);
                设显隐(申请, "申请Tab文字常态", false);
            }
            if (保留 != null)
            {
                设显隐(保留, "保留Tab选中底", false);
                设显隐(保留, "保留Tab常态底", true);
                设显隐(保留, "保留Tab文字选中", false);
                设显隐(保留, "保留Tab文字常态", true);
            }

            var 组件 = root.GetComponent<领主府>();
            if (组件 != null)
            {
                var 供 = 找(root.transform, "Canvas/bg/供奉Button/供奉图标");
                var 建 = 找(root.transform, "Canvas/bg/建筑Button/建筑图标");
                组件.供奉图标 = 供 == null ? null : 供.gameObject;
                组件.建筑图标 = 建 == null ? null : 建.gameObject;
            }

            PrefabUtility.SaveAsPrefabAsset(root, 界面路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    static void 设字号(Transform 节点, float 字号, Color 色)
    {
        if (节点 == null) return;
        var t = 节点.GetComponent<TextMeshProUGUI>();
        if (t == null) return;
        t.fontSize = 字号;
        t.color = 色;
        t.alignment = TextAlignmentOptions.Center;
    }

    static void 摆页签(Transform 面板)
    {
        // 申请列表（选中态）
        var 申请 = 面板.Find("申请列表Button");
        if (申请 != null)
        {
            摆位(申请, 992, 107, 226, 59);
            摆位(申请.Find("申请Tab选中底"), 0, 0, 226, 59);
            换图(申请.Find("申请Tab选中底"), "供奉_分页0选中_226x59");
            摆位(申请.Find("申请Tab常态底"), 4, 2, 218, 51);
            换图(申请.Find("申请Tab常态底"), "供奉_分页0常态_218x51");
            foreach (var 名 in new[] { "申请Tab文字选中", "申请Tab文字常态" })
            {
                摆位(申请.Find(名), 31, 15, 97, 25);
                换图(申请.Find(名), "供奉_字_申请列表_97x25");
            }
            var 个 = 申请.Find("当前供奉申请个数"); 摆位(个, 145, 20, 16, 19); 设字号(个, 20, 个 == null ? Color.white : 个.GetComponent<TextMeshProUGUI>().color);
            var 斜 = 申请.Find("申请斜杠"); 摆位(斜, 156, 20, 10, 19); 设字号(斜, 20, 斜 == null ? Color.white : 斜.GetComponent<TextMeshProUGUI>().color);
            var 大 = 申请.Find("当前最大供奉申请个数"); 摆位(大, 166, 20, 28, 19); 设字号(大, 20, 大 == null ? Color.white : 大.GetComponent<TextMeshProUGUI>().color);
        }

        // 保留列表（常态态）
        var 保留 = 面板.Find("保留列表Button");
        if (保留 != null)
        {
            摆位(保留, 1224, 107, 227, 59);
            摆位(保留.Find("保留Tab选中底"), 0, 0, 227, 59);
            换图(保留.Find("保留Tab选中底"), "供奉_分页1选中_227x59");
            摆位(保留.Find("保留Tab常态底"), 4, 2, 219, 51);
            换图(保留.Find("保留Tab常态底"), "供奉_分页1常态_219x51");
            foreach (var 名 in new[] { "保留Tab文字选中", "保留Tab文字常态" })
            {
                摆位(保留.Find(名), 29, 15, 100, 25);
                换图(保留.Find(名), "供奉_字_保留列表_100x25");
            }
            var 个 = 保留.Find("当前供奉保留个数"); 摆位(个, 145, 20, 16, 19); 设字号(个, 20, 个 == null ? Color.white : 个.GetComponent<TextMeshProUGUI>().color);
            var 斜 = 保留.Find("保留斜杠"); 摆位(斜, 156, 20, 10, 19); 设字号(斜, 20, 斜 == null ? Color.white : 斜.GetComponent<TextMeshProUGUI>().color);
            var 大 = 保留.Find("当前最大供奉保留个数"); 摆位(大, 166, 20, 28, 19); 设字号(大, 20, 大 == null ? Color.white : 大.GetComponent<TextMeshProUGUI>().color);
        }
    }

    static void 摆招募设置(Transform 面板)
    {
        var 按钮 = 面板.Find("招募设置Button");
        if (按钮 == null) return;
        摆位(按钮, 1699, 110, 170, 49);
        var 底 = 按钮.Find("招募设置底");
        摆位(底, 0, 0, 170, 49);
        换图(底, "供奉_按钮浅色_170x49");
        // 新稿没有齿轮图标，只留文字
        var 图标 = 按钮.Find("设置图标");
        if (图标 != null) 图标.gameObject.SetActive(false);
        var 字 = 按钮.Find("字_招募设置");
        摆位(字, 56, 13, 90, 22);
        换图(字, "供奉_字_招募设置_90x22");
    }

    static void 排层级(Transform 面板, string[] 层序)    {
        for (int i = 0; i < 层序.Length; i++)
        {
            var t = 面板.Find(层序[i]);
            if (t == null) { Debug.LogWarning("层级顺序里缺少节点：" + 层序[i]); continue; }
            t.SetSiblingIndex(i);
        }
    }

    static Transform 找(Transform 根, string 路径)
    {
        var cur = 根;
        foreach (var 段 in 路径.Split('/'))
        {
            cur = cur.Find(段);
            if (cur == null) return null;
        }
        return cur;
    }

    static void 设显隐(Transform 根, string 路径, bool 显示)
    {
        var t = 找(根, 路径);
        if (t != null) t.gameObject.SetActive(显示);
    }

    #endregion

    #region 预览

    [MenuItem("工具/预览领主府供奉界面")]
    public static void 预览()
    {
        渲染预览("供奉panel", 预览输出, 填示例行);
    }

    static void 填示例行(Transform 面板)
    {
        var 左 = 面板.Find("当前供奉列表/Scroll View/Viewport/Content");
        var 右 = 面板.Find("供奉申请列表/Scroll View/Viewport/Content");
        填行(左, "Assets/Resources/Prefabs/Window/领主府/当前供奉item.prefab", 4);
        填行(右, "Assets/Resources/Prefabs/Window/领主府/供奉申请item.prefab", 3);
    }

    static void 填行(Transform content, string 预制路径, int 个数)
    {
        if (content == null) return;
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(预制路径);
        if (prefab == null) return;
        for (int i = 0; i < 个数; i++)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, content);
            var icon = go.transform.Find("icon");
            if (icon != null) icon.gameObject.SetActive(false);
        }
    }

    /// <summary>离屏渲染整页预览（Overlay 画布拍不到，需要切 ScreenSpaceCamera + 正交相机）</summary>
    static void 渲染预览(string 面板名, string 图片路径, Action<Transform> 填充)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(界面路径);
        if (prefab == null) { Debug.LogError("找不到 " + 界面路径); return; }

        for (int i = UnityEngine.SceneManagement.SceneManager.sceneCount - 1; i >= 0; i--)
        {
            var 旧场景 = UnityEngine.SceneManagement.SceneManager.GetSceneAt(i);
            if (string.IsNullOrEmpty(旧场景.path) && !旧场景.isDirty)
                UnityEditor.SceneManagement.EditorSceneManager.CloseScene(旧场景, true);
        }

        var 场景 = UnityEditor.SceneManagement.EditorSceneManager.NewScene(
            UnityEditor.SceneManagement.NewSceneSetup.EmptyScene,
            UnityEditor.SceneManagement.NewSceneMode.Additive);

        var camGo = new GameObject("预览相机");
        var cam = camGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 540f;
        cam.nearClipPlane = 0.3f;
        cam.farClipPlane = 2000f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.06f, 0.09f, 0.08f, 1f);
        cam.transform.position = new Vector3(0, 0, -100);

        var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        UnityEditor.SceneManagement.EditorSceneManager.MoveGameObjectToScene(camGo, 场景);
        UnityEditor.SceneManagement.EditorSceneManager.MoveGameObjectToScene(inst, 场景);

        var canvas = inst.transform.Find("Canvas").GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = cam;
        canvas.planeDistance = 100;

        // 供奉panel 挂在 Canvas/bg 下面：bg 与 mask 留着，其它窗口一律关掉
        var 面板 = inst.transform.Find("Canvas/bg/" + 面板名);
        if (面板 == null) { Debug.LogError("找不到面板：Canvas/bg/" + 面板名); return; }
        var 画布层 = 面板.parent;
        foreach (Transform child in canvas.transform)
            if (child != 画布层 && child.name != "mask") child.gameObject.SetActive(false);
        画布层.gameObject.SetActive(true);
        foreach (Transform child in 画布层)
            if (child != 面板 && child.name.Contains("panel")) child.gameObject.SetActive(false);

        var 组件 = 面板.GetComponent<领主府>();
        if (组件 != null) 组件.enabled = false;
        面板.gameObject.SetActive(true);
        填充?.Invoke(面板);

        Canvas.ForceUpdateCanvases();
        foreach (var g in 面板.GetComponentsInChildren<LayoutGroup>(true))
            LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)g.transform);

        var rt = new RenderTexture(1920, 1080, 0, RenderTextureFormat.ARGB32);
        cam.targetTexture = rt;
        cam.Render();

        var 旧 = RenderTexture.active;
        RenderTexture.active = rt;
        var tex = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0);
        tex.Apply();
        RenderTexture.active = 旧;
        System.IO.File.WriteAllBytes(图片路径, tex.EncodeToPNG());

        cam.targetTexture = null;
        UnityEngine.Object.DestroyImmediate(tex);
        rt.Release();
        UnityEngine.Object.DestroyImmediate(rt);

        UnityEditor.SceneManagement.EditorSceneManager.CloseScene(场景, true);
        Debug.Log(面板名 + "预览已生成：" + 图片路径);
    }

    #endregion
}
