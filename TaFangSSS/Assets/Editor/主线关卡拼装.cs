using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 按美术终版「关卡弹窗_青绿V03_程序交接」的 layout.json（窗口9 关卡信息）重拼 MainWindow 里的主线关卡弹窗。
/// 美术稿画布 2560×1440，工程 1920×1080，所有坐标/尺寸/字号统一乘 0.75。
/// 同时把三个关卡弹窗共用的 item（DiaoLuoItem / MonsterItem / 战斗丹药tem）换成新美术格子。
/// 文字一律 TMP + 多语言Tool，不引用美术烘焙字切图。
/// 菜单：工具 / 拼装主线关卡弹窗
/// </summary>
public static class 主线关卡拼装
{
    const string 美术根 = "Assets/Art/美术终版/关卡弹窗_青绿V03_程序交接/新增UI/";
    const string 关卡图集源 = "Assets/Art/美术终版/关卡弹窗_青绿V03_程序交接/关卡圆景/关卡.png";
    const string 外部按钮根 = "Assets/Art/美术终版/关卡/八景守阵_镇兽柱脚版/图片素材/03_UI/Button/";
    const string 贴图目录 = "Assets/Resources/Sprite/关卡新/";
    const string 关卡图集目标 = 贴图目录 + "圆景/关卡.png";
    const string 字体路径 = "Assets/Art/Font/ttf/演示魁本楷书 SDF.asset";
    const string 提亮材质路径 = "Assets/Shaders/UIBrightness.mat";
    const string 主界面路径 = "Assets/Resources/Prefabs/Window/MainWindow.prefab";
    const string 掉落item路径 = "Assets/Resources/Prefabs/Window/DiaoLuoItem.prefab";
    const string 敌人item路径 = "Assets/Resources/Prefabs/Window/MonsterItem.prefab";
    const string 丹药item路径 = "Assets/Resources/Prefabs/Window/炼丹界面/战斗丹药tem.prefab";

    /// <summary>美术 2560×1440 → 工程 1920×1080。</summary>
    const float 比例 = 0.75f;

    // 多语言 key
    const int Key关卡信息 = 894;
    const int Key推荐境界 = 895;
    const int Key通关奖励 = 896;
    const int Key重复挑战 = 897;
    const int Key关卡介绍 = 898;
    const int Key关卡敌人 = 899;
    const int Key关卡掉落 = 900;
    const int Key挑战 = 901;
    const int Key神通配置 = 902;
    const int Key配置提示 = 903;
    const int Key主线 = 753;

    static readonly string[] 品名 = { "黄品", "玄品", "地品", "天品", "宇品", "宙品", "洪品", "荒品" };

    static readonly Color32 题头金 = new Color32(255, 243, 214, 255);
    static readonly Color32 墨绿 = new Color32(44, 70, 55, 255);
    static readonly Color32 介绍墨绿 = new Color32(22, 62, 55, 255);
    static readonly Color32 境界棕 = new Color32(152, 87, 23, 255);
    static readonly Color32 奖励绿 = new Color32(18, 101, 84, 255);
    static readonly Color32 格名米 = new Color32(255, 240, 206, 255);

    static TMP_FontAsset 字体;
    static Material 提亮材质;

    static readonly (string 源, string 目录, string 名)[] 切图清单 =
    {
        ("窗口/9_绢底.png", "窗口", "绢底"),
        ("窗口/9_云纹.png", "窗口", "云纹"),
        ("窗口/9_边框.png", "窗口", "边框"),

        ("独立花饰与分隔线/9_题头侧饰.png", "控件", "题头侧饰"),
        ("01_通用框/朱印底.png", "控件", "朱印底"),
        ("组件/金菱_16x16.png", "控件", "金菱"),
        ("组件/勾选框_常态_32x32.png", "控件", "勾选框_常态"),
        ("组件/勾选笔迹_32x32.png", "控件", "勾选笔迹"),
        ("组件/纵向分隔_2x615.png", "控件", "纵向分隔"),
        ("组件/小标题金线_609x8.png", "控件", "小标题金线_长"),
        ("组件/小标题金线_115x8.png", "控件", "小标题金线_短"),
        ("组件/主按钮_常态_197x62.png", "控件", "主按钮_挑战"),
        ("组件/次按钮_常态_212x62.png", "控件", "次按钮_神通配置"),
        ("组件/空槽_82x82.png", "控件", "空槽_82x82"),
        ("组件/方格名称底_79x30.png", "控件", "方格名称底_79x30"),

        ("05_关卡/地景绢底.png", "控件", "地景绢底"),
        ("05_关卡/地景裁切.png", "控件", "地景裁切"),
        ("05_关卡/地景金环.png", "控件", "地景金环"),

        ("03_八品/黄品/方格底.png", "八品/黄品", "方格底"),
        ("03_八品/玄品/方格底.png", "八品/玄品", "方格底"),
        ("03_八品/地品/方格底.png", "八品/地品", "方格底"),
        ("03_八品/天品/方格底.png", "八品/天品", "方格底"),
        ("03_八品/宇品/方格底.png", "八品/宇品", "方格底"),
        ("03_八品/宙品/方格底.png", "八品/宙品", "方格底"),
        ("03_八品/洪品/方格底.png", "八品/洪品", "方格底"),
        ("03_八品/荒品/方格底.png", "八品/荒品", "方格底"),
    };

    static readonly (string 源, string 目标目录, string 名)[] 外部切图清单 =
    {
        (外部按钮根 + "button_normal.png", "控件", "关闭底_常态"),
        (外部按钮根 + "button_hover.png", "控件", "关闭底_预选"),
        (外部按钮根 + "button_press.png", "控件", "关闭底_按下"),
        (外部按钮根 + "icon_close.png", "控件", "关闭叉号"),
    };

    [MenuItem("工具/拼装主线关卡弹窗")]
    public static void 生成()
    {
        初始化素材();
        重做掉落item();
        重做敌人item();
        重做丹药item();
        重做界面();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("主线关卡弹窗拼装完成");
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

        foreach (var 项 in 外部切图清单)
        {
            确保目录(贴图目录 + 项.目标目录);
            string 目标 = 贴图目录 + 项.目标目录 + "/" + 项.名 + ".png";
            if (AssetDatabase.LoadAssetAtPath<Texture2D>(目标) == null)
            {
                if (AssetDatabase.LoadAssetAtPath<Texture2D>(项.源) == null) { Debug.LogError("缺少外部切图：" + 项.源); continue; }
                AssetDatabase.CopyAsset(项.源, 目标);
            }
        }

        // 关卡圆景图集（关卡_0~关卡_15）：傲来国…九幽血海，多切图必须保留 Multiple
        确保目录(贴图目录 + "圆景");
        if (AssetDatabase.LoadAssetAtPath<Texture2D>(关卡图集目标) == null)
        {
            if (AssetDatabase.LoadAssetAtPath<Texture2D>(关卡图集源) == null) Debug.LogError("缺少关卡圆景图集：" + 关卡图集源);
            else AssetDatabase.CopyAsset(关卡图集源, 关卡图集目标);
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
            if (path == 关卡图集目标)
            {
                bool 脏集 = false;
                if (ti.textureType != TextureImporterType.Sprite) { ti.textureType = TextureImporterType.Sprite; 脏集 = true; }
                if (ti.spriteImportMode != SpriteImportMode.Multiple) { ti.spriteImportMode = SpriteImportMode.Multiple; 脏集 = true; }
                if (!ti.alphaIsTransparency) { ti.alphaIsTransparency = true; 脏集 = true; }
                if (ti.mipmapEnabled) { ti.mipmapEnabled = false; 脏集 = true; }
                if (ti.maxTextureSize < 2048) { ti.maxTextureSize = 2048; 脏集 = true; }
                if (ti.textureCompression != TextureImporterCompression.Uncompressed) { ti.textureCompression = TextureImporterCompression.Uncompressed; 脏集 = true; }
                if (脏集) ti.SaveAndReimport();
                continue;
            }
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

    #endregion

    #region 公用 item

    /// <summary>横向滚动视图：透明热区 + RectMask2D 视口 + 自适应宽度的排版组 Content。</summary>
    static ScrollRect 横向滚动(Transform 父, string 名, float x, float y, float w, float h, float 间距, out RectTransform content)
    {
        var 根 = 节点(名, 父, x, y, w, h);
        var 热区 = 根.gameObject.AddComponent<Image>();
        热区.color = new Color(0, 0, 0, 0);
        热区.raycastTarget = true;

        var 视口 = 节点("Viewport", 根, 0, 0, w, h);
        视口.anchorMin = Vector2.zero;
        视口.anchorMax = Vector2.one;
        视口.pivot = new Vector2(0, 1);
        视口.offsetMin = Vector2.zero;
        视口.offsetMax = Vector2.zero;
        视口.gameObject.AddComponent<RectMask2D>();

        content = 节点("Content", 视口, 0, 0, w, h);
        content.anchorMin = new Vector2(0, 0);
        content.anchorMax = new Vector2(0, 1);
        content.pivot = new Vector2(0, 1);
        content.anchoredPosition = Vector2.zero;
        content.sizeDelta = new Vector2(0, 0);
        横排(content, 间距);
        var 适配 = content.gameObject.AddComponent<ContentSizeFitter>();
        适配.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        适配.verticalFit = ContentSizeFitter.FitMode.Unconstrained;

        var 滚动 = 根.gameObject.AddComponent<ScrollRect>();
        滚动.content = content;
        滚动.viewport = 视口;
        滚动.horizontal = true;
        滚动.vertical = false;
        滚动.movementType = ScrollRect.MovementType.Clamped;
        滚动.inertia = true;
        滚动.decelerationRate = 0.135f;
        滚动.scrollSensitivity = 52.5f;
        return 滚动;
    }

    /// <summary>横向排列：子节点按自身尺寸摆放（item 预制体尺寸已定），只控制间距与对齐。</summary>
    static HorizontalLayoutGroup 横排(Transform 父, float 间距)
    {
        var hl = 父.gameObject.AddComponent<HorizontalLayoutGroup>();
        hl.spacing = 间距 * 比例;
        hl.childAlignment = TextAnchor.UpperLeft;
        hl.childControlWidth = false;
        hl.childControlHeight = false;
        hl.childForceExpandWidth = false;
        hl.childForceExpandHeight = false;
        return hl;
    }

    /// <summary>掉落格：方格底（按品质换色）+ 图标 + 方格名称底 + 名称。</summary>
    static void 重做掉落item()
    {
        var root = new GameObject("DiaoLuoItem", typeof(RectTransform));
        var rt = (RectTransform)root.transform;
        rt.sizeDelta = new Vector2(89 * 比例, 89 * 比例);

        var bg = 图("bg", root.transform, "八品/黄品", "方格底", 0, 0, 89, 89);
        bg.raycastTarget = true;

        var 图标 = 节点("Image", root.transform, 13, 8, 61, 61);
        var icon图 = 图标.gameObject.AddComponent<Image>();
        icon图.sprite = null;
        icon图.preserveAspect = true;
        icon图.raycastTarget = false;

        图("名称底", root.transform, "控件", "方格名称底_79x30", 5, 54, 79, 30);

        var 名称 = 文字("name", root.transform, 4, 58, 81, 29, 21.5f, 格名米, TextAlignmentOptions.Center);
        名称.enableAutoSizing = true;
        名称.fontSizeMin = 9 * 比例;
        名称.fontSizeMax = 21.5f * 比例;

        var comp = root.AddComponent<DiaoLuoItem>();
        comp.bg = bg;
        comp.image = icon图;
        comp.name = 名称;

        var 悬停 = bg.gameObject.AddComponent<主线关卡掉落Image>();
        悬停.DiaoLuoItem = comp;

        PrefabUtility.SaveAsPrefabAsset(root, 掉落item路径);
        Object.DestroyImmediate(root);
    }

    /// <summary>敌人格：方格底 + 图标。</summary>
    static void 重做敌人item()
    {
        var root = new GameObject("MonsterItem", typeof(RectTransform));
        var rt = (RectTransform)root.transform;
        rt.sizeDelta = new Vector2(102 * 比例, 102 * 比例);

        图("bg", root.transform, "八品/黄品", "方格底", 0, 0, 102, 102);

        var 图标 = 节点("Image", root.transform, 11, 11, 81, 81);
        var icon图 = 图标.gameObject.AddComponent<Image>();
        icon图.sprite = null;
        icon图.preserveAspect = true;
        icon图.raycastTarget = false;

        var comp = root.AddComponent<MonsterItem>();
        comp.image = icon图;

        PrefabUtility.SaveAsPrefabAsset(root, 敌人item路径);
        Object.DestroyImmediate(root);
    }

    /// <summary>丹药格：空槽（加号）/ 方格底 + 图标 + 名称 + 数量。</summary>
    static void 重做丹药item()
    {
        var root = new GameObject("战斗丹药tem", typeof(RectTransform));
        var rt = (RectTransform)root.transform;
        rt.sizeDelta = new Vector2(82 * 比例, 82 * 比例);

        var bg节点 = 节点("bg", root.transform, 0, 0, 82, 82);
        var bg图 = bg节点.gameObject.AddComponent<Image>();
        bg图.sprite = 取图("控件", "空槽_82x82");
        bg图.raycastTarget = true;

        var btn = bg节点.gameObject.AddComponent<Button>();
        btn.targetGraphic = bg图;
        btn.transition = Selectable.Transition.None;

        var 提亮 = bg节点.gameObject.AddComponent<UI提亮>();
        提亮.提亮材质 = 提亮材质;

        var 图标 = 节点("icon", root.transform, 13, 0, 56, 56);
        var icon图 = 图标.gameObject.AddComponent<Image>();
        icon图.sprite = null;
        icon图.preserveAspect = true;
        icon图.raycastTarget = false;

        var 名称 = 文字("name", root.transform, 0, 55, 82, 24, 16.6f, 格名米, TextAlignmentOptions.Center);
        名称.enableAutoSizing = true;
        名称.fontSizeMin = 8 * 比例;
        名称.fontSizeMax = 16.6f * 比例;

        // 名称底挂在名称下面：空槽时名称被隐藏，名称底跟着一起隐藏
        图("名称底", 名称.transform, "控件", "方格名称底_79x30", 1.5f, -3, 79, 30);

        var 数量 = 文字("count", root.transform, 40, 2, 40, 22, 22, 格名米, TextAlignmentOptions.TopRight);

        var comp = root.AddComponent<战斗丹药tem>();
        comp.bg = btn;
        comp.icon = icon图;
        comp.name = 名称;
        comp.count = 数量;

        var 悬停 = bg节点.gameObject.AddComponent<战斗丹药temImage>();
        悬停.item = comp;

        PrefabUtility.SaveAsPrefabAsset(root, 丹药item路径);
        Object.DestroyImmediate(root);
    }

    #endregion

    #region 界面

    static void 重做界面()
    {
        var root = PrefabUtility.LoadPrefabContents(主界面路径);
        try
        {
            var 脚本 = root.GetComponentInChildren<主线关卡窗口>(true);
            if (脚本 == null) { Debug.LogError("MainWindow 里找不到 主线关卡窗口 组件"); return; }

            var 画布 = 脚本.transform.Find("Canvas");
            if (画布 == null) { Debug.LogError("找不到 主线关卡窗口/Canvas"); return; }

            // 旧界面整块删掉，只保留遮罩与新手引导遮罩
            var 旧界面 = 画布.Find("bg");
            if (旧界面 != null) Object.DestroyImmediate(旧界面.gameObject);

            var 旧面板 = 画布.Find("美术终版_主线关卡");
            if (旧面板 != null) Object.DestroyImmediate(旧面板.gameObject);

            var 面板 = (RectTransform)new GameObject("美术终版_主线关卡", typeof(RectTransform)).transform;
            面板.SetParent(画布, false);
            面板.anchorMin = new Vector2(0.5f, 0.5f);
            面板.anchorMax = new Vector2(0.5f, 0.5f);
            面板.pivot = new Vector2(0.5f, 0.5f);
            面板.anchoredPosition = Vector2.zero;
            面板.sizeDelta = new Vector2(1408 * 比例, 800 * 比例);

            // 窗底 / 题头云纹
            图("窗底", 面板, "窗口", "绢底", 0, 0, 1408, 800);
            图("题头云纹", 面板, "窗口", "云纹", 0, 0, 1408, 172);

            // 题字 + 题头侧饰
            var 题字 = 文字("关卡信息", 面板, 552, 17, 304, 83, 62, 题头金, TextAlignmentOptions.Center);
            挂多语言(题字, Key关卡信息);
            图("题头侧饰", 面板, "控件", "题头侧饰", 345, 52, 718, 12);

            // 关闭：美术未出图，按 layout external 复用八景守阵的圆底 + 叉号
            var 关闭 = 按钮("关闭按钮", 面板, 1300, 28, 60, 60);
            图("关闭底", 关闭.transform, "控件", "关闭底_常态", 3, 3, 54, 54);
            图("关闭叉号", 关闭.transform, "控件", "关闭叉号", 16, 16, 28, 28);

            // 左栏：关卡名 + 圆形地景
            var 关卡名 = 文字("title", 面板, 92, 122, 384, 48, 36, 墨绿, TextAlignmentOptions.Center);

            图("地景绢底", 面板, "控件", "地景绢底", 92, 177, 384, 384);

            var 地景 = 节点("关卡地景", 面板, 92, 177, 384, 384);
            var 遮罩 = 地景.gameObject.AddComponent<Image>();
            遮罩.sprite = 取图("控件", "地景裁切");
            遮罩.raycastTarget = false;
            var mask = 地景.gameObject.AddComponent<Mask>();
            mask.showMaskGraphic = false;

            var 地景图 = 节点("Image", 地景, 0, 0, 384, 384);
            var 关卡图 = 地景图.gameObject.AddComponent<Image>();
            关卡图.raycastTarget = false;
            关卡图.preserveAspect = false;

            图("地景金环", 面板, "控件", "地景金环", 92, 177, 384, 384);

            图("朱印底", 面板, "控件", "朱印底", 123, 464, 32, 52);
            var 印文 = 文字("印文", 面板, 123, 464, 32, 52, 18, 题头金, TextAlignmentOptions.Center);
            印文.enableWordWrapping = true;
            挂多语言(印文, Key主线);

            // 左栏：推荐境界 / 通关奖励 / 重复挑战
            图("金菱_境界", 面板, "控件", "金菱", 111, 600, 16, 16);
            var 境界标签 = 文字("推荐境界标签", 面板, 135, 590, 115, 36, 26, 墨绿, TextAlignmentOptions.MidlineLeft);
            挂多语言(境界标签, Key推荐境界);
            var 境界值 = 文字("境界", 面板, 261, 586, 214, 44, 27, 境界棕, TextAlignmentOptions.MidlineLeft);

            图("金菱_奖励", 面板, "控件", "金菱", 111, 648, 16, 16);
            var 奖励标签 = 文字("通关奖励标签", 面板, 135, 639, 111, 35, 25, 墨绿, TextAlignmentOptions.MidlineLeft);
            挂多语言(奖励标签, Key通关奖励);
            var 奖励值 = 文字("通关奖励", 面板, 257, 634, 214, 44, 26, 奖励绿, TextAlignmentOptions.MidlineLeft);

            var 重复挑战 = 勾选项("重复挑战", 面板, 105, 697, 159, 37, 0, 2);
            var 重复挑战字 = 文字("重复挑战字", 重复挑战.transform, 39, 0, 120, 37, 26, 墨绿, TextAlignmentOptions.MidlineLeft);
            挂多语言(重复挑战字, Key重复挑战);

            图("纵向分隔", 面板, "控件", "纵向分隔", 516, 116, 2, 615);

            // 右栏：关卡介绍
            图("金菱_介绍", 面板, "控件", "金菱", 563, 146, 16, 16);
            var 介绍标签 = 文字("关卡介绍标签", 面板, 587, 133, 140, 42, 31, 墨绿, TextAlignmentOptions.MidlineLeft);
            挂多语言(介绍标签, Key关卡介绍);
            图("小标题金线_介绍", 面板, "控件", "小标题金线_长", 741, 150, 609, 8);

            var 介绍 = 文字("description", 面板, 574, 198, 794, 84, 26, 介绍墨绿, TextAlignmentOptions.TopLeft);
            介绍.enableWordWrapping = true;
            介绍.overflowMode = TextOverflowModes.Ellipsis;

            // 右栏：关卡敌人
            图("金菱_敌人", 面板, "控件", "金菱", 563, 312, 16, 16);
            var 敌人标签 = 文字("关卡敌人标签", 面板, 587, 299, 140, 42, 31, 墨绿, TextAlignmentOptions.MidlineLeft);
            挂多语言(敌人标签, Key关卡敌人);
            图("小标题金线_敌人", 面板, "控件", "小标题金线_长", 741, 316, 609, 8);

            var 敌人Content = 节点("敌人content", 面板, 574, 364, 338, 102);
            横排(敌人Content, 16);

            // 右栏：关卡掉落
            图("金菱_掉落", 面板, "控件", "金菱", 563, 509, 16, 16);
            var 掉落标签 = 文字("关卡掉落标签", 面板, 587, 496, 140, 42, 31, 墨绿, TextAlignmentOptions.MidlineLeft);
            挂多语言(掉落标签, Key关卡掉落);
            图("小标题金线_掉落", 面板, "控件", "小标题金线_短", 741, 513, 115, 8);

            var 配置提示 = 文字("提示", 面板, 855, 498, 495, 38, 22.8f, 介绍墨绿, TextAlignmentOptions.MidlineRight);
            挂多语言(配置提示, Key配置提示);

            // 掉落列表：横向滚动视图，掉落件数超出可视宽度时可拖动/滚轮查看
            横向滚动(面板, "掉落列表", 574, 557, 775, 89, 9, out var 掉落Content);

            // 底栏：挑战 / 神通配置 / 丹药槽
            var 挑战按钮 = 按钮("挑战按钮", 面板, 575, 678, 197, 62);
            图("挑战底", 挑战按钮.transform, "控件", "主按钮_挑战", 0, 0, 197, 62);
            var 挑战字 = 文字("挑战字", 挑战按钮.transform, 0, 0, 197, 62, 31, 题头金, TextAlignmentOptions.Center);
            挂多语言(挑战字, Key挑战);

            var 神通按钮 = 按钮("神通配置按钮", 面板, 790, 678, 212, 62);
            图("神通配置底", 神通按钮.transform, "控件", "次按钮_神通配置", 0, 0, 212, 62);
            var 神通字 = 文字("神通配置字", 神通按钮.transform, 0, 0, 212, 62, 31, 题头金, TextAlignmentOptions.Center);
            挂多语言(神通字, Key神通配置);

            var 丹药Content = 节点("丹药content", 面板, 1071, 668, 278, 82);
            横排(丹药Content, 14);

            // 金边与角花
            图("金边与角花", 面板, "窗口", "边框", 0, 0, 1408, 800);

            脚本.image = 关卡图;
            脚本.title = 关卡名;
            脚本.description = 介绍;
            脚本.境界 = 境界值;
            脚本.通关奖励 = 奖励值;
            脚本.敌人Content = 敌人Content.gameObject;
            脚本.掉落Content = 掉落Content.gameObject;
            脚本.挑战Button = 挑战按钮;
            脚本.神通配置Button = 神通按钮;
            脚本.ExitButton = 关闭;
            脚本.重复挑战Toggle = 重复挑战;
            脚本.丹药content = 丹药Content.gameObject;

            // 面板排到遮罩之后、新手引导遮罩之前
            if (画布.childCount > 1) 面板.SetSiblingIndex(1);

            PrefabUtility.SaveAsPrefabAsset(root, 主界面路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    #endregion
}
