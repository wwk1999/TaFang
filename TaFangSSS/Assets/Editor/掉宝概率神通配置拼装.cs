using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 按美术终版「关卡弹窗_青绿V03_程序交接」的 layout.json 重拼两个弹窗：
/// 窗口3 掉宝概率（656×832）、窗口4 神通配置（1100×584）。
/// 美术稿画布 2560×1440，工程 1920×1080，所有坐标/尺寸/字号统一乘 0.75。
/// 同时重建 洞天概率行 / 神通配置item / 神通配置英雄item 三个预制体。
/// 文字一律 TMP + 多语言Tool，不引用美术烘焙字切图。
/// 菜单：工具 / 拼装掉宝概率与神通配置弹窗
/// </summary>
public static class 掉宝概率神通配置拼装
{
    const string 美术根 = "Assets/Art/美术终版/关卡弹窗_青绿V03_程序交接/新增UI/";
    const string 贴图目录 = "Assets/Resources/Sprite/关卡新/";
    const string 字体路径 = "Assets/Art/Font/ttf/演示魁本楷书 SDF.asset";
    const string 提亮材质路径 = "Assets/Shaders/UIBrightness.mat";
    const string 主界面路径 = "Assets/Resources/Prefabs/Window/MainWindow.prefab";
    const string 概率行路径 = "Assets/Resources/Prefabs/Window/洞天概率行.prefab";
    const string 神通item路径 = "Assets/Resources/Prefabs/Window/神通配置item.prefab";
    const string 神通英雄item路径 = "Assets/Resources/Prefabs/Window/神通配置英雄item.prefab";

    /// <summary>美术 2560×1440 → 工程 1920×1080。</summary>
    const float 比例 = 0.75f;

    // 多语言 key
    const int Key掉宝概率 = 907;
    const int Key当前掉宝率 = 972;
    const int Key神通配置 = 902;
    const int Key已配置 = 973;
    const int Key可选神通 = 974;
    const int Key自动释放 = 975;
    const int Key添加 = 976;
    const int Key删除 = 977;
    const int Key能量 = 978;
    const int Key冷却 = 979;

    static readonly Color32 题头金 = new Color32(255, 232, 205, 255);
    static readonly Color32 墨绿 = new Color32(22, 62, 55, 255);
    static readonly Color32 境界棕 = new Color32(152, 87, 23, 255);
    static readonly Color32 按钮字金 = new Color32(254, 239, 205, 255);
    static readonly Color32 品名字金 = new Color32(255, 240, 206, 255);
    static readonly Color32 消耗金 = new Color32(255, 207, 118, 255);

    static TMP_FontAsset 字体;
    static Material 提亮材质;

    static readonly (string 源, string 目录, string 名)[] 切图清单 =
    {
        ("窗口/4_绢底.png", "窗口", "绢底_概率"),
        ("窗口/4_云纹.png", "窗口", "云纹_概率"),
        ("窗口/4_边框.png", "窗口", "边框_概率"),
        ("独立花饰与分隔线/4_题头侧饰.png", "控件", "题头侧饰_4"),

        ("窗口/5_绢底.png", "窗口", "绢底_神通"),
        ("窗口/5_云纹.png", "窗口", "云纹_神通"),
        ("窗口/5_边框.png", "窗口", "边框_神通"),
        ("独立花饰与分隔线/5_题头侧饰.png", "控件", "题头侧饰_5"),

        ("组件/题头短线_262x8.png", "控件", "题头短线_262x8"),
        ("组件/详情底_542x66.png", "控件", "详情底_542x66"),
        ("组件/详情底_773x146.png", "控件", "详情底_773x146"),
        ("组件/分隔细线_140x2.png", "控件", "分隔细线_140x2"),
        ("组件/分隔细线_44x2.png", "控件", "分隔细线_44x2"),
        ("组件/分隔细线_12x2.png", "控件", "分隔细线_12x2"),
        ("组件/方格名称底_106x39.png", "控件", "方格名称底_106x39"),
        ("组件/题头长线_490x8.png", "控件", "题头长线_490x8"),
        ("组件/主按钮_常态_240x62.png", "控件", "主按钮_240x62"),
        ("组件/次按钮_常态_240x62.png", "控件", "次按钮_240x62"),
        ("07_状态/方格选中.png", "控件", "方格选中"),
    };

    static readonly string[] 品阶 = { "黄品", "玄品", "地品", "天品", "宇品", "宙品", "洪品", "荒品" };

    [MenuItem("工具/拼装掉宝概率与神通配置弹窗")]
    public static void 生成()
    {
        初始化素材();
        重做概率行();
        重做神通item();
        重做神通英雄item();
        重做掉宝概率弹窗();
        重做神通配置弹窗();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("掉宝概率与神通配置弹窗拼装完成");
    }

    #region 素材

    static void 初始化素材()
    {
        AssetDatabase.Refresh();
        导入切图();
        字体 = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(字体路径);
        if (字体 == null) Debug.LogError("找不到 TMP 字体：" + 字体路径);
        提亮材质 = AssetDatabase.LoadAssetAtPath<Material>(提亮材质路径);
        if (提亮材质 == null) Debug.LogError("找不到提亮材质：" + 提亮材质路径);
    }

    static void 确保目录(string 目录)
    {
        if (AssetDatabase.IsValidFolder(目录)) return;
        string 父 = 目录.Substring(0, 目录.LastIndexOf('/'));
        string 名 = 目录.Substring(目录.LastIndexOf('/') + 1);
        确保目录(父);
        AssetDatabase.CreateFolder(父, 名);
    }

    static void 导入切图()
    {
        确保目录(贴图目录.TrimEnd('/'));

        foreach (var 项 in 切图清单)
        {
            确保目录(贴图目录 + 项.目录);
            string 目标 = 贴图目录 + 项.目录 + "/" + 项.名 + ".png";
            string 源 = 美术根 + 项.源;
            if (AssetDatabase.LoadAssetAtPath<Texture2D>(目标) == null)
            {
                if (AssetDatabase.LoadAssetAtPath<Texture2D>(源) == null) { Debug.LogError("缺少美术切图：" + 源); continue; }
                AssetDatabase.CopyAsset(源, 目标);
            }
        }

        // 八品品质短签
        foreach (var 品 in 品阶)
        {
            确保目录(贴图目录 + "八品/" + 品);
            string 目标 = 贴图目录 + "八品/" + 品 + "/品质短签.png";
            if (AssetDatabase.LoadAssetAtPath<Texture2D>(目标) != null) continue;
            string 源 = 美术根 + "03_八品/" + 品 + "/品质短签.png";
            if (AssetDatabase.LoadAssetAtPath<Texture2D>(源) == null) { Debug.LogError("缺少品质短签：" + 源); continue; }
            AssetDatabase.CopyAsset(源, 目标);
        }

        AssetDatabase.Refresh();
        设置导入();
    }

    static void 设置导入()
    {
        foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { 贴图目录.TrimEnd('/') }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (!(AssetImporter.GetAtPath(path) is TextureImporter ti)) continue;
            bool 脏 = false;
            if (ti.textureType != TextureImporterType.Sprite) { ti.textureType = TextureImporterType.Sprite; 脏 = true; }
            if (ti.spriteImportMode != SpriteImportMode.Single) { ti.spriteImportMode = SpriteImportMode.Single; 脏 = true; }
            if (!ti.alphaIsTransparency) { ti.alphaIsTransparency = true; 脏 = true; }
            if (ti.mipmapEnabled) { ti.mipmapEnabled = false; 脏 = true; }
            if (ti.maxTextureSize < 2048) { ti.maxTextureSize = 2048; 脏 = true; }
            if (ti.textureCompression != TextureImporterCompression.Uncompressed) { ti.textureCompression = TextureImporterCompression.Uncompressed; 脏 = true; }
            if (脏) ti.SaveAndReimport();
        }
        AssetDatabase.Refresh();
    }

    static Sprite 取图(string 目录, string 名)
    {
        var s = AssetDatabase.LoadAssetAtPath<Sprite>(贴图目录 + 目录 + "/" + 名 + ".png");
        if (s == null) Debug.LogError("缺少切图：" + 目录 + "/" + 名);
        return s;
    }

    #endregion

    #region 基础节点

    /// <summary>左上锚点节点；x/y/w/h 传美术 2560 稿坐标，内部统一乘 0.75。</summary>
    static RectTransform 节点(string 名, Transform 父, float x, float y, float w, float h)
    {
        var go = new GameObject(名, typeof(RectTransform));
        var rt = (RectTransform)go.transform;
        rt.SetParent(父, false);
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = new Vector2(x * 比例, -y * 比例);
        rt.sizeDelta = new Vector2(w * 比例, h * 比例);
        return rt;
    }

    static Image 贴图(string 名, Transform 父, Sprite sprite, float x, float y, float w, float h)
    {
        var rt = 节点(名, 父, x, y, w, h);
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.raycastTarget = false;
        return img;
    }

    static Image 图(string 名, Transform 父, string 目录, string 贴图名, float x, float y, float w, float h)
    {
        return 贴图(名, 父, 取图(目录, 贴图名), x, y, w, h);
    }

    /// <summary>水平镜像的图：枢轴改到右上，翻转后仍占 [x, x+w] 区间。</summary>
    static Image 图镜像(string 名, Transform 父, string 目录, string 贴图名, float x, float y, float w, float h)
    {
        var img = 图(名, 父, 目录, 贴图名, x, y, w, h);
        var rt = (RectTransform)img.transform;
        rt.pivot = new Vector2(1, 1);
        rt.anchoredPosition = new Vector2(x * 比例, -y * 比例);
        rt.localScale = new Vector3(-1, 1, 1);
        return img;
    }

    /// <summary>字号同样传美术稿像素，内部乘比例。</summary>
    static TextMeshProUGUI 文字(string 名, Transform 父, float x, float y, float w, float h, float 字号, Color 色,
        TextAlignmentOptions 对齐 = TextAlignmentOptions.MidlineLeft)
    {
        var rt = 节点(名, 父, x, y, w, h);
        var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        t.font = 字体;
        t.fontSharedMaterial = 字体.material;
        t.fontSize = 字号 * 比例;
        t.color = 色;
        t.alignment = 对齐;
        t.enableWordWrapping = false;
        t.overflowMode = TextOverflowModes.Overflow;
        t.raycastTarget = false;
        t.text = "";
        return t;
    }

    static void 挂多语言(TextMeshProUGUI t, int key)
    {
        t.text = Config.多语言Config.多语言配置[key].简体中文;
        var tool = t.gameObject.AddComponent<多语言Tool>();
        tool.多语言Key = key;
        tool.text = t;
    }

    /// <summary>透明热区按钮，挂 UI提亮。</summary>
    static Button 按钮(string 名, Transform 父, float x, float y, float w, float h)
    {
        var rt = 节点(名, 父, x, y, w, h);
        var img = rt.gameObject.AddComponent<Image>();
        img.color = new Color(0, 0, 0, 0);
        img.raycastTarget = true;

        var btn = rt.gameObject.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.transition = Selectable.Transition.None;

        var 提亮 = rt.gameObject.AddComponent<UI提亮>();
        提亮.提亮材质 = 提亮材质;
        return btn;
    }

    /// <summary>底图 + 文字的可点按钮。</summary>
    static Button 图文按钮(string 名, Transform 父, float x, float y, float w, float h, string 贴图名, int key, float 字号)
    {
        var btn = 按钮(名, 父, x, y, w, h);
        图("底", btn.transform, "控件", 贴图名, 0, 0, w, h);
        var 字 = 文字("字", btn.transform, 0, 0, w, h, 字号, 按钮字金, TextAlignmentOptions.Center);
        挂多语言(字, key);
        return btn;
    }

    /// <summary>勾选项：透明热区 + 勾选框 + 勾选笔迹，勾选笔迹由 Toggle.graphic 控制。</summary>
    static Toggle 勾选项(string 名, Transform 父, float x, float y, float w, float h, float 框x, float 框y)
    {
        var rt = 节点(名, 父, x, y, w, h);
        var 热区 = rt.gameObject.AddComponent<Image>();
        热区.color = new Color(0, 0, 0, 0);
        热区.raycastTarget = true;

        var 框 = 图("勾选框", rt, "控件", "勾选框_常态", 框x, 框y, 32, 32);
        框.raycastTarget = true;
        var 笔迹 = 图("勾选笔迹", rt, "控件", "勾选笔迹", 框x, 框y, 32, 32);

        var toggle = rt.gameObject.AddComponent<Toggle>();
        toggle.targetGraphic = 框;
        toggle.graphic = 笔迹;
        toggle.transition = Selectable.Transition.None;
        toggle.isOn = true;

        var 提亮 = rt.gameObject.AddComponent<UI提亮>();
        提亮.提亮材质 = 提亮材质;
        return toggle;
    }

    /// <summary>全屏透明遮罩（点空白关闭）。</summary>
    static Button 全屏遮罩(string 名, Transform 父)
    {
        var go = new GameObject(名, typeof(RectTransform));
        var rt = (RectTransform)go.transform;
        rt.SetParent(父, false);
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        var img = go.AddComponent<Image>();
        img.color = new Color(0, 0, 0, 0);
        img.raycastTarget = true;

        var btn = go.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.transition = Selectable.Transition.None;
        return btn;
    }

    /// <summary>横向滚动容器（Viewport 用 RectMask2D 裁切），返回 Content 节点。</summary>
    static RectTransform 横向滚动容器(string 名, Transform 父, float x, float y, float w, float h, float 间距)
    {
        var 根 = 节点(名, 父, x, y, w, h);
        var 背景 = 根.gameObject.AddComponent<Image>();
        背景.color = new Color(0, 0, 0, 0);
        背景.raycastTarget = true;

        var 滚动 = 根.gameObject.AddComponent<ScrollRect>();
        滚动.movementType = ScrollRect.MovementType.Clamped;
        滚动.horizontal = true;
        滚动.vertical = false;
        滚动.scrollSensitivity = 30;

        var 视口 = 节点("Viewport", 根, 0, 0, w, h);
        视口.anchorMin = Vector2.zero;
        视口.anchorMax = Vector2.one;
        视口.offsetMin = Vector2.zero;
        视口.offsetMax = Vector2.zero;
        视口.gameObject.AddComponent<RectMask2D>();

        var 内容 = 节点("Content", 视口, 0, 0, w, h);
        内容.anchorMin = new Vector2(0, 0);
        内容.anchorMax = new Vector2(0, 1);
        内容.pivot = new Vector2(0, 1);
        内容.offsetMin = Vector2.zero;
        内容.offsetMax = Vector2.zero;
        内容.sizeDelta = new Vector2(w, 0);

        var 排版 = 内容.gameObject.AddComponent<HorizontalLayoutGroup>();
        排版.spacing = 间距 * 比例;
        排版.padding = new RectOffset(0, 0, (int)(10 * 比例), 0);
        排版.childAlignment = TextAnchor.MiddleLeft;
        排版.childControlWidth = false;
        排版.childControlHeight = false;
        排版.childForceExpandWidth = false;
        排版.childForceExpandHeight = false;

        var 适配 = 内容.gameObject.AddComponent<ContentSizeFitter>();
        适配.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;

        滚动.viewport = 视口;
        滚动.content = 内容;
        return 内容;
    }

    /// <summary>横向排列：子节点按自身尺寸摆放，只控制间距与对齐。</summary>
    static HorizontalLayoutGroup 横排(Transform 父, float 间距, int 上边距)
    {
        var hl = 父.gameObject.AddComponent<HorizontalLayoutGroup>();
        hl.spacing = 间距 * 比例;
        hl.padding = new RectOffset(0, 0, (int)(上边距 * 比例), 0);
        hl.childAlignment = TextAnchor.MiddleLeft;
        hl.childControlWidth = false;
        hl.childControlHeight = false;
        hl.childForceExpandWidth = false;
        hl.childForceExpandHeight = false;
        return hl;
    }

    #endregion

    #region item

    /// <summary>概率行：隔行详情底 + 品质短签 + 品名 + 分隔细线 + 概率。</summary>
    static void 重做概率行()
    {
        var root = new GameObject("洞天概率行", typeof(RectTransform));
        var rt = (RectTransform)root.transform;
        rt.sizeDelta = new Vector2(542 * 比例, 66 * 比例);

        var 底 = 图("底", root.transform, "控件", "详情底_542x66", 0, 0, 542, 66);
        var 短签 = 图("品质短签", root.transform, "八品/黄品", "品质短签", 35, 10, 136, 46);
        var 品名 = 文字("品名", root.transform, 61, 14, 84, 38, 27, 品名字金, TextAlignmentOptions.Center);
        图("分隔细线", root.transform, "控件", "分隔细线_140x2", 193, 32, 140, 2);
        var 概率 = 文字("概率", root.transform, 347, 8, 154, 50, 34, 境界棕, TextAlignmentOptions.Center);

        var comp = root.AddComponent<洞天概率行>();
        comp.底 = 底;
        comp.短签 = 短签;
        comp.品名 = 品名;
        comp.概率 = 概率;

        PrefabUtility.SaveAsPrefabAsset(root, 概率行路径);
        Object.DestroyImmediate(root);
    }

    /// <summary>已配置神通格：方格底（按品质换色）+ 图标 + 名称底 + 名称。</summary>
    static void 重做神通item()
    {
        var root = new GameObject("神通配置item", typeof(RectTransform));
        var rt = (RectTransform)root.transform;
        rt.sizeDelta = new Vector2(116 * 比例, 116 * 比例);

        var bg = 图("bg", root.transform, "八品/黄品", "方格底", 0, 0, 116, 116);
        var icon节点 = 贴图("Image", root.transform, null, 19, 11, 79, 79);
        icon节点.preserveAspect = true;
        图("方格名称底", root.transform, "控件", "方格名称底_106x39", 5, 72, 106, 39);
        var 名称 = 文字("name", root.transform, 4, 82, 108, 29, 21.5f, 品名字金, TextAlignmentOptions.Center);

        var comp = root.AddComponent<神通配置item>();
        comp.bg = bg;
        comp.icon = icon节点;
        comp.name = 名称;

        PrefabUtility.SaveAsPrefabAsset(root, 神通item路径);
        Object.DestroyImmediate(root);
    }

    /// <summary>可选神通格：方格底按钮 + 图标 + 名称底 + 名称 + 能量 + 选中叠层。</summary>
    static void 重做神通英雄item()
    {
        var root = new GameObject("神通配置英雄item", typeof(RectTransform));
        var rt = (RectTransform)root.transform;
        rt.sizeDelta = new Vector2(116 * 比例, 116 * 比例);

        var bg = 图("bg", root.transform, "八品/黄品", "方格底", 0, 0, 116, 116);
        bg.raycastTarget = true;

        var btn = root.AddComponent<Button>();
        btn.targetGraphic = bg;
        btn.transition = Selectable.Transition.None;
        var 提亮 = root.AddComponent<UI提亮>();
        提亮.提亮材质 = 提亮材质;

        var icon节点 = 贴图("Image", root.transform, null, 19, 11, 79, 79);
        icon节点.preserveAspect = true;
        图("方格名称底", root.transform, "控件", "方格名称底_106x39", 5, 72, 106, 39);
        var 名称 = 文字("name", root.transform, 4, 82, 108, 29, 21.5f, 品名字金, TextAlignmentOptions.Center);
        var 能量 = 文字("能量", root.transform, 57, 3, 48, 30, 21, 消耗金, TextAlignmentOptions.Center);
        var gou = 图("方格选中", root.transform, "控件", "方格选中", 0, 0, 116, 116);
        gou.gameObject.SetActive(false);

        var comp = root.AddComponent<神通配置英雄item>();
        comp.bg = btn;
        comp.icon = icon节点;
        comp.name = 名称;
        comp.能量 = 能量;
        comp.gou = gou.gameObject;

        PrefabUtility.SaveAsPrefabAsset(root, 神通英雄item路径);
        Object.DestroyImmediate(root);
    }

    #endregion

    #region 界面

    static void 重做掉宝概率弹窗()
    {
        var root = PrefabUtility.LoadPrefabContents(主界面路径);
        try
        {
            var 脚本 = root.GetComponentInChildren<洞天掉宝概率弹窗>(true);
            if (脚本 == null) { Debug.LogError("MainWindow 里找不到 洞天掉宝概率弹窗 组件"); return; }
            var 根 = 脚本.transform;

            foreach (var 旧名 in new[] { "弹窗 (1)", "美术终版_掉宝概率" })
            {
                var 旧 = 根.Find(旧名);
                if (旧 != null) Object.DestroyImmediate(旧.gameObject);
            }

            var 遮罩节点 = 根.Find("mask");
            Button 遮罩;
            if (遮罩节点 == null)
            {
                遮罩 = 全屏遮罩("mask", 根);
            }
            else
            {
                遮罩节点.SetAsFirstSibling();
                遮罩 = 遮罩节点.GetComponent<Button>();
                if (遮罩 == null) 遮罩 = 遮罩节点.gameObject.AddComponent<Button>();
                var img = 遮罩节点.GetComponent<Image>();
                if (img == null) img = 遮罩节点.gameObject.AddComponent<Image>();
                img.color = new Color(0, 0, 0, 0);
                img.raycastTarget = true;
                遮罩.targetGraphic = img;
                遮罩.transition = Selectable.Transition.None;
            }

            var 面板 = (RectTransform)new GameObject("美术终版_掉宝概率", typeof(RectTransform)).transform;
            面板.SetParent(根, false);
            面板.anchorMin = new Vector2(0.5f, 0.5f);
            面板.anchorMax = new Vector2(0.5f, 0.5f);
            面板.pivot = new Vector2(0.5f, 0.5f);
            面板.anchoredPosition = Vector2.zero;
            面板.sizeDelta = new Vector2(656 * 比例, 832 * 比例);

            // 窗底 / 题头云纹（窗底吃点击，避免点面板空白处被全屏遮罩关掉）
            图("窗底", 面板, "窗口", "绢底_概率", 0, 0, 656, 832).raycastTarget = true;
            图("题头云纹", 面板, "窗口", "云纹_概率", 0, 0, 656, 107);

            // 题字 + 题头侧饰
            var 标题 = 文字("掉宝概率", 面板, 202, 20, 252, 70, 52, 题头金, TextAlignmentOptions.Center);
            挂多语言(标题, Key掉宝概率);
            图("题头侧饰", 面板, "控件", "题头侧饰_4", 105, 49, 446, 12);

            // 关闭
            var 关闭 = 按钮("关闭按钮", 面板, 548, 25, 60, 60);
            图("关闭底", 关闭.transform, "控件", "关闭底_常态", 3, 3, 54, 54);
            图("关闭叉号", 关闭.transform, "控件", "关闭叉号", 16, 16, 28, 28);

            // 当前掉宝率
            var 标签 = 文字("当前掉宝率标签", 面板, 122, 104, 169, 42, 31, 墨绿);
            挂多语言(标签, Key当前掉宝率);
            var 当前掉宝率 = 文字("当前掉宝率数值", 面板, 324, 101, 188, 49, 36, 境界棕, TextAlignmentOptions.Center);

            // 分隔线
            图("题头短线_左", 面板, "控件", "题头短线_262x8", 55, 165, 262, 8);
            图("题头短线_右", 面板, "控件", "题头短线_262x8", 339, 165, 262, 8);
            图("金菱", 面板, "控件", "金菱", 320, 161, 16, 16);

            // 品阶概率行（运行时按品质生成，行距 76）
            var 概率列表 = 节点("概率列表", 面板, 57, 186, 542, 634);
            var 排版 = 概率列表.gameObject.AddComponent<VerticalLayoutGroup>();
            排版.spacing = 10 * 比例;
            排版.childAlignment = TextAnchor.UpperLeft;
            排版.childControlWidth = false;
            排版.childControlHeight = false;
            排版.childForceExpandWidth = false;
            排版.childForceExpandHeight = false;
            var 适配 = 概率列表.gameObject.AddComponent<ContentSizeFitter>();
            适配.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            图("金边与角花", 面板, "窗口", "边框_概率", 0, 0, 656, 832);

            脚本.当前掉宝率Count = 当前掉宝率;
            脚本.Content = 概率列表.gameObject;
            脚本.关闭Button = 关闭;
            脚本.maskButton = 遮罩;

            面板.SetSiblingIndex(1);

            PrefabUtility.SaveAsPrefabAsset(root, 主界面路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    static void 重做神通配置弹窗()
    {
        var root = PrefabUtility.LoadPrefabContents(主界面路径);
        try
        {
            var 脚本 = root.GetComponentInChildren<神通配置弹窗>(true);
            if (脚本 == null) { Debug.LogError("MainWindow 里找不到 神通配置弹窗 组件"); return; }

            var 画布 = 脚本.transform.Find("Canvas");
            if (画布 == null) { Debug.LogError("找不到 神通配置弹窗/Canvas"); return; }

            foreach (var 旧名 in new[] { "弹窗", "mask", "美术终版_神通配置" })
            {
                var 旧 = 画布.Find(旧名);
                if (旧 != null) Object.DestroyImmediate(旧.gameObject);
            }

            var 遮罩 = 全屏遮罩("mask", 画布);

            var 面板 = (RectTransform)new GameObject("美术终版_神通配置", typeof(RectTransform)).transform;
            面板.SetParent(画布, false);
            面板.anchorMin = new Vector2(0.5f, 0.5f);
            面板.anchorMax = new Vector2(0.5f, 0.5f);
            面板.pivot = new Vector2(0.5f, 0.5f);
            面板.anchoredPosition = Vector2.zero;
            面板.sizeDelta = new Vector2(1100 * 比例, 584 * 比例);

            // 窗底 / 题头云纹（窗底吃点击，避免点面板空白处被全屏遮罩关掉）
            图("窗底", 面板, "窗口", "绢底_神通", 0, 0, 1100, 584).raycastTarget = true;
            图("题头云纹", 面板, "窗口", "云纹_神通", 0, 0, 1100, 132);

            // 题字 + 题头侧饰
            var 标题 = 文字("神通配置", 面板, 424, 20, 252, 70, 52, 题头金, TextAlignmentOptions.Center);
            挂多语言(标题, Key神通配置);
            图("题头侧饰", 面板, "控件", "题头侧饰_5", 217, 49, 666, 12);

            // 关闭
            var 关闭 = 按钮("关闭按钮", 面板, 992, 25, 60, 60);
            图("关闭底", 关闭.transform, "控件", "关闭底_常态", 3, 3, 54, 54);
            图("关闭叉号", 关闭.transform, "控件", "关闭叉号", 16, 16, 28, 28);

            // 已配置
            图("金菱_已配置", 面板, "控件", "金菱", 63, 173, 16, 16);
            var 已配置标签 = 文字("已配置标签", 面板, 88, 160, 107, 42, 31, 墨绿);
            挂多语言(已配置标签, Key已配置);
            图("分隔细线_已配置", 面板, "控件", "分隔细线_44x2", 210, 180, 44, 2);
            图("已配置底", 面板, "控件", "详情底_773x146", 273, 108, 773, 146);
            var 已配置列表 = 横向滚动容器("已配置列表", 面板, 283, 113, 753, 126, 14);

            // 可选神通
            图("金菱_可选神通", 面板, "控件", "金菱", 63, 351, 16, 16);
            var 可选标签 = 文字("可选神通标签", 面板, 87, 338, 140, 42, 31, 墨绿);
            挂多语言(可选标签, Key可选神通);
            图("分隔细线_可选神通", 面板, "控件", "分隔细线_12x2", 242, 358, 12, 2);
            图("可选底", 面板, "控件", "详情底_773x146", 273, 286, 773, 146);
            var 可选列表 = 节点("可选神通列表", 面板, 293, 301, 636, 116);
            横排(可选列表, 14, 0);

            // 左侧预览：能量 / 冷却
            var 能量标签 = 文字("能量标签", 面板, 89, 382, 80, 36, 24, 墨绿);
            挂多语言(能量标签, Key能量);
            var 能量值 = 文字("能量值", 面板, 169, 382, 66, 36, 24, 墨绿);
            var 冷却标签 = 文字("冷却标签", 面板, 89, 413, 80, 34, 24, 墨绿);
            挂多语言(冷却标签, Key冷却);
            var 冷却值 = 文字("冷却值", 面板, 169, 413, 66, 34, 24, 墨绿);

            // 底栏分隔
            图("题头长线_左", 面板, "控件", "题头长线_490x8", 49, 460, 490, 8);
            图镜像("题头长线_右", 面板, "控件", "题头长线_490x8", 561, 460, 490, 8);
            图("金菱_底栏", 面板, "控件", "金菱", 542, 456, 16, 16);

            // 自动释放
            var 自动释放 = 勾选项("自动释放", 面板, 91, 490, 163, 44, 4, 6);
            var 自动释放字 = 文字("自动释放字", 自动释放.transform, 43, 4, 120, 37, 27, 墨绿);
            挂多语言(自动释放字, Key自动释放);

            // 添加 / 删除
            var 添加 = 图文按钮("添加按钮", 面板, 408, 481, 240, 62, "主按钮_240x62", Key添加, 31);
            var 删除 = 图文按钮("删除按钮", 面板, 686, 481, 240, 62, "次按钮_240x62", Key删除, 31);

            图("金边与角花", 面板, "窗口", "边框_神通", 0, 0, 1100, 584);

            脚本.神通Content = 已配置列表.gameObject;
            脚本.英雄contnt = 可选列表.gameObject;
            脚本.添加Button = 添加;
            脚本.删除Button = 删除;
            脚本.ExitButton = 关闭;
            脚本.maskButton = 遮罩;
            脚本.自动释放Toggle = 自动释放;
            脚本.预览能量值 = 能量值;
            脚本.预览冷却值 = 冷却值;

            面板.SetSiblingIndex(1);

            PrefabUtility.SaveAsPrefabAsset(root, 主界面路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    #endregion
}
