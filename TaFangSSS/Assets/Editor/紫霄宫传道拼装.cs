using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 按美术终版「关卡弹窗_青绿V03_程序交接」的 layout.json（窗口1 紫霄宫）重拼 MainWindow 里的紫霄宫传道弹窗。
/// 美术稿画布 2560×1440，工程 1920×1080，所有坐标/尺寸/字号统一乘 0.75。
/// 同时重建 传道item.prefab（八品卡面、传道按钮、功德消耗）。
/// 文字一律 TMP + 多语言Tool，不引用美术烘焙字切图。
/// 菜单：工具 / 拼装紫霄宫传道弹窗
/// </summary>
public static class 紫霄宫传道拼装
{
    const string 美术根 = "Assets/Art/美术终版/关卡弹窗_青绿V03_程序交接/新增UI/";
    const string 外部按钮根 = "Assets/Art/美术终版/关卡/八景守阵_镇兽柱脚版/图片素材/03_UI/Button/";
    const string 外部功德图标 = "Assets/Art/美术终版/地图/東勝神州_选关UI(1)/旧绢道场版/游戏素材/03_复用道场/实装/12_六项资源/功德图标.png";
    const string 贴图目录 = "Assets/Resources/Sprite/传道新/";
    const string 字体路径 = "Assets/Art/Font/ttf/演示魁本楷书 SDF.asset";
    const string 提亮材质路径 = "Assets/Shaders/UIBrightness.mat";
    const string 主界面路径 = "Assets/Resources/Prefabs/Window/MainWindow.prefab";
    const string 传道item路径 = "Assets/Resources/Prefabs/Window/传道item.prefab";

    /// <summary>美术 2560×1440 → 工程 1920×1080。</summary>
    const float 比例 = 0.75f;

    static readonly string[] 品名 = { "黄品", "玄品", "地品", "天品", "宇品", "宙品", "洪品", "荒品" };

    static readonly Color32 标签金 = new Color32(247, 232, 196, 255);
    static readonly Color32 数值金 = new Color32(255, 243, 214, 255);
    static readonly Color32 品阶白 = new Color32(242, 234, 217, 255);
    static readonly Color32 墨绿 = new Color32(44, 70, 55, 255);
    static readonly Color32 说明墨绿 = new Color32(70, 72, 56, 255);
    static readonly Color32 倍率金 = new Color32(176, 122, 60, 255);

    static TMP_FontAsset 字体;
    static Material 提亮材质;

    static readonly (string 源, string 目录, string 名)[] 切图清单 =
    {
        ("窗口/1_绢底.png", "窗口", "绢底"),
        ("窗口/1_云纹.png", "窗口", "云纹"),
        ("窗口/1_边框.png", "窗口", "边框"),

        ("01_通用框/朱印底.png", "控件", "朱印底"),
        ("01_通用框/分隔细线.png", "控件", "分隔细线"),
        ("独立花饰与分隔线/1_题头侧饰.png", "控件", "题头侧饰"),
        ("组件/题头长线_612x8.png", "控件", "题头长线"),
        ("组件/金菱_16x16.png", "控件", "金菱"),
        ("组件/规则提示_30x30.png", "控件", "规则提示"),
        ("组件/勾选框_常态_32x32.png", "控件", "勾选框_常态"),
        ("组件/勾选笔迹_32x32.png", "控件", "勾选笔迹"),
        ("组件/分隔细线_2x28.png", "控件", "分隔细线_竖"),
        ("04_传道/传道按钮_禁用.png", "控件", "传道按钮_禁用"),

        ("03_八品/黄品/传道底.png", "八品/黄品", "传道底"),
        ("03_八品/黄品/传道边.png", "八品/黄品", "传道边"),
        ("03_八品/黄品/传道环.png", "八品/黄品", "传道环"),
        ("03_八品/黄品/传道题饰.png", "八品/黄品", "传道题饰"),
        ("03_八品/黄品/按钮_常态.png", "八品/黄品", "按钮_常态"),
        ("03_八品/黄品/按钮_预选.png", "八品/黄品", "按钮_预选"),
        ("03_八品/黄品/按钮_按下.png", "八品/黄品", "按钮_按下"),

        ("03_八品/玄品/传道底.png", "八品/玄品", "传道底"),
        ("03_八品/玄品/传道边.png", "八品/玄品", "传道边"),
        ("03_八品/玄品/传道环.png", "八品/玄品", "传道环"),
        ("03_八品/玄品/传道题饰.png", "八品/玄品", "传道题饰"),
        ("03_八品/玄品/按钮_常态.png", "八品/玄品", "按钮_常态"),
        ("03_八品/玄品/按钮_预选.png", "八品/玄品", "按钮_预选"),
        ("03_八品/玄品/按钮_按下.png", "八品/玄品", "按钮_按下"),

        ("03_八品/地品/传道底.png", "八品/地品", "传道底"),
        ("03_八品/地品/传道边.png", "八品/地品", "传道边"),
        ("03_八品/地品/传道环.png", "八品/地品", "传道环"),
        ("03_八品/地品/传道题饰.png", "八品/地品", "传道题饰"),
        ("03_八品/地品/按钮_常态.png", "八品/地品", "按钮_常态"),
        ("03_八品/地品/按钮_预选.png", "八品/地品", "按钮_预选"),
        ("03_八品/地品/按钮_按下.png", "八品/地品", "按钮_按下"),

        ("03_八品/天品/传道底.png", "八品/天品", "传道底"),
        ("03_八品/天品/传道边.png", "八品/天品", "传道边"),
        ("03_八品/天品/传道环.png", "八品/天品", "传道环"),
        ("03_八品/天品/传道题饰.png", "八品/天品", "传道题饰"),
        ("03_八品/天品/按钮_常态.png", "八品/天品", "按钮_常态"),
        ("03_八品/天品/按钮_预选.png", "八品/天品", "按钮_预选"),
        ("03_八品/天品/按钮_按下.png", "八品/天品", "按钮_按下"),

        ("03_八品/宇品/传道底.png", "八品/宇品", "传道底"),
        ("03_八品/宇品/传道边.png", "八品/宇品", "传道边"),
        ("03_八品/宇品/传道环.png", "八品/宇品", "传道环"),
        ("03_八品/宇品/传道题饰.png", "八品/宇品", "传道题饰"),
        ("03_八品/宇品/按钮_常态.png", "八品/宇品", "按钮_常态"),
        ("03_八品/宇品/按钮_预选.png", "八品/宇品", "按钮_预选"),
        ("03_八品/宇品/按钮_按下.png", "八品/宇品", "按钮_按下"),

        ("03_八品/宙品/传道底.png", "八品/宙品", "传道底"),
        ("03_八品/宙品/传道边.png", "八品/宙品", "传道边"),
        ("03_八品/宙品/传道环.png", "八品/宙品", "传道环"),
        ("03_八品/宙品/传道题饰.png", "八品/宙品", "传道题饰"),
        ("03_八品/宙品/按钮_常态.png", "八品/宙品", "按钮_常态"),
        ("03_八品/宙品/按钮_预选.png", "八品/宙品", "按钮_预选"),
        ("03_八品/宙品/按钮_按下.png", "八品/宙品", "按钮_按下"),

        ("03_八品/洪品/传道底.png", "八品/洪品", "传道底"),
        ("03_八品/洪品/传道边.png", "八品/洪品", "传道边"),
        ("03_八品/洪品/传道环.png", "八品/洪品", "传道环"),
        ("03_八品/洪品/传道题饰.png", "八品/洪品", "传道题饰"),
        ("03_八品/洪品/按钮_常态.png", "八品/洪品", "按钮_常态"),
        ("03_八品/洪品/按钮_预选.png", "八品/洪品", "按钮_预选"),
        ("03_八品/洪品/按钮_按下.png", "八品/洪品", "按钮_按下"),

        ("03_八品/荒品/传道底.png", "八品/荒品", "传道底"),
        ("03_八品/荒品/传道边.png", "八品/荒品", "传道边"),
        ("03_八品/荒品/传道环.png", "八品/荒品", "传道环"),
        ("03_八品/荒品/传道题饰.png", "八品/荒品", "传道题饰"),
        ("03_八品/荒品/按钮_常态.png", "八品/荒品", "按钮_常态"),
        ("03_八品/荒品/按钮_预选.png", "八品/荒品", "按钮_预选"),
        ("03_八品/荒品/按钮_按下.png", "八品/荒品", "按钮_按下"),
    };

    static readonly (string 源, string 目标目录, string 名)[] 外部切图清单 =
    {
        (外部按钮根 + "button_normal.png", "控件", "关闭底_常态"),
        (外部按钮根 + "button_hover.png", "控件", "关闭底_预选"),
        (外部按钮根 + "button_press.png", "控件", "关闭底_按下"),
        (外部按钮根 + "icon_close.png", "控件", "关闭叉号"),
        (外部功德图标, "控件", "功德图标"),
    };

    [MenuItem("工具/拼装紫霄宫传道弹窗")]
    public static void 生成()
    {
        初始化素材();
        重做传道item();
        重做界面();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("紫霄宫传道弹窗拼装完成");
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

    #region 传道item

    static void 重做传道item()
    {
        var root = new GameObject("传道item", typeof(RectTransform));
        var rt = (RectTransform)root.transform;
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(294 * 比例, 306 * 比例);

        var bg = 图("bg", root.transform, "八品/黄品", "传道底", 0, 0, 294, 306);
        var 题饰 = 图("题饰", root.transform, "八品/黄品", "传道题饰", 26, 27, 242, 14);
        var 品阶 = 文字("品阶字", root.transform, 94, 10, 106, 48, 36, 品阶白, TextAlignmentOptions.Center);
        var 环 = 图("环", root.transform, "八品/黄品", "传道环", 77, 52, 140, 140);

        var icon = 节点("icon", root.transform, 74, 68, 146, 112);
        var icon图 = icon.gameObject.AddComponent<Image>();
        icon图.raycastTarget = false;
        icon图.preserveAspect = true;

        // 功德消耗：图标 + 数值，整体居中（美术 priceLayout alignment=center）
        var 消耗组 = 节点("消耗组", root.transform, 66, 189, 200, 40);
        var hl = 消耗组.gameObject.AddComponent<HorizontalLayoutGroup>();
        hl.childAlignment = TextAnchor.MiddleCenter;
        hl.spacing = 4 * 比例;
        hl.childControlWidth = true;
        hl.childControlHeight = false;
        hl.childForceExpandWidth = false;
        hl.childForceExpandHeight = false;

        var 功德图标 = 图("功德图标", 消耗组, "控件", "功德图标", 0, 0, 32, 32);
        var 功德布局 = 功德图标.gameObject.AddComponent<LayoutElement>();
        功德布局.preferredWidth = 32 * 比例;
        功德布局.preferredHeight = 32 * 比例;
        功德布局.flexibleWidth = 0;

        var 功德 = 文字("功德count", 消耗组, 0, 0, 0, 40, 26, 数值金, TextAlignmentOptions.MidlineLeft);

        var 传道按钮 = 按钮("传道button", root.transform, 35, 236, 224, 50);
        var 传道底图 = 传道按钮.GetComponent<Image>();
        传道底图.color = Color.white;
        传道底图.sprite = 取图("八品/黄品", "按钮_常态");
        传道按钮.transition = Selectable.Transition.SpriteSwap;
        var 传道字 = 文字("传道字", 传道按钮.transform, 0, 0, 224, 50, 30, 数值金, TextAlignmentOptions.Center);
        挂多语言(传道字, 923);

        var 边 = 图("边", root.transform, "八品/黄品", "传道边", 0, 0, 294, 306);

        var comp = root.AddComponent<传道item>();
        comp.bg = bg;
        comp.题饰 = 题饰;
        comp.品阶字 = 品阶;
        comp.环 = 环;
        comp.icon = icon图;
        comp.边 = 边;
        comp.功德count = 功德;
        comp.传道Button = 传道按钮;

        comp.卡底 = new Sprite[8];
        comp.卡饰 = new Sprite[8];
        comp.卡环 = new Sprite[8];
        comp.卡边 = new Sprite[8];
        comp.卡按钮 = new Sprite[8];
        comp.卡预选 = new Sprite[8];
        comp.卡按下 = new Sprite[8];
        for (int i = 0; i < 8; i++)
        {
            string 目录 = "八品/" + 品名[i];
            comp.卡底[i] = 取图(目录, "传道底");
            comp.卡饰[i] = 取图(目录, "传道题饰");
            comp.卡环[i] = 取图(目录, "传道环");
            comp.卡边[i] = 取图(目录, "传道边");
            comp.卡按钮[i] = 取图(目录, "按钮_常态");
            comp.卡预选[i] = 取图(目录, "按钮_预选");
            comp.卡按下[i] = 取图(目录, "按钮_按下");
        }
        comp.卡禁用 = 取图("控件", "传道按钮_禁用");

        PrefabUtility.SaveAsPrefabAsset(root, 传道item路径);
        Object.DestroyImmediate(root);
    }

    #endregion

    #region 界面

    static void 重做界面()
    {
        var root = PrefabUtility.LoadPrefabContents(主界面路径);
        try
        {
            var 脚本 = root.GetComponentInChildren<紫霄宫传道窗口>(true);
            if (脚本 == null) { Debug.LogError("MainWindow 里找不到 紫霄宫传道窗口 组件"); return; }

            var 画布 = 脚本.transform.Find("Canvas");
            if (画布 == null) { Debug.LogError("找不到 紫霄宫传道窗口/Canvas"); return; }

            var 面板 = 画布.Find("美术终版_紫霄宫");
            if (面板 == null) { Debug.LogError("找不到 Canvas/美术终版_紫霄宫"); return; }

            for (int i = 面板.childCount - 1; i >= 0; i--)
                Object.DestroyImmediate(面板.GetChild(i).gameObject);

            var 面板rt = (RectTransform)面板;
            面板rt.anchorMin = new Vector2(0.5f, 0.5f);
            面板rt.anchorMax = new Vector2(0.5f, 0.5f);
            面板rt.pivot = new Vector2(0.5f, 0.5f);
            面板rt.anchoredPosition = Vector2.zero;
            面板rt.localScale = Vector3.one;
            面板rt.sizeDelta = new Vector2(1344 * 比例, 896 * 比例);

            // 窗底 / 题头云纹
            图("窗底", 面板, "窗口", "绢底", 0, 0, 1344, 896);
            图("题头云纹", 面板, "窗口", "云纹", 0, 0, 1344, 172);

            // 题字 + 朱印
            var 标题 = 文字("紫霄宫", 面板, 533, 17, 243, 83, 62, 数值金, TextAlignmentOptions.Center);
            挂多语言(标题, 919);
            图("朱印底", 面板, "控件", "朱印底", 777, 32, 32, 52);
            var 印文 = 文字("印文", 面板, 777, 32, 32, 52, 18, 数值金, TextAlignmentOptions.Center);
            挂多语言(印文, 927);
            图("题头侧饰", 面板, "控件", "题头侧饰", 321, 52, 703, 12);

            // 关闭：美术未出新切图，按 layout external 复用八景守阵的圆底 + 叉号
            var 关闭 = 按钮("关闭按钮", 面板, 1236, 28, 60, 60);
            图("关闭底", 关闭.transform, "控件", "关闭底_常态", 3, 3, 54, 54);
            图("关闭叉号", 关闭.transform, "控件", "关闭叉号", 16, 16, 28, 28);

            // 题头右侧：剩余次数 | 每道年获得 1 次 ⓘ
            var 次数标签 = 文字("剩余传道次数", 面板, 402, 94, 170, 36, 26, 标签金, TextAlignmentOptions.MidlineRight);
            挂多语言(次数标签, 920);
            var 次数 = 文字("剩余次数", 面板, 568, 92, 104, 40, 30, 数值金, TextAlignmentOptions.MidlineLeft);
            次数.text = "0";
            图("分隔细线", 面板, "控件", "分隔细线", 680, 100, 2, 24);
            var 每道年 = 文字("每道年获得", 面板, 699, 95, 138, 35, 25, 标签金, TextAlignmentOptions.MidlineRight);
            挂多语言(每道年, 921);
            var 恢复数 = 文字("每年恢复", 面板, 832, 93, 28, 38, 25, 数值金, TextAlignmentOptions.Center);
            恢复数.text = "1";
            var 次 = 文字("次", 面板, 855, 95, 34, 35, 25, 标签金, TextAlignmentOptions.MidlineLeft);
            挂多语言(次, 922);

            var 规则 = 按钮("规则提示", 面板, 901, 92, 40, 40);
            图("规则图标", 规则.transform, "控件", "规则提示", 5, 5, 30, 30);

            // 八品卡面：运行时由 传道item 填充
            var content = 节点("content", 面板, 0, 0, 1344, 896);
            var grid = content.gameObject.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(294 * 比例, 306 * 比例);
            grid.spacing = new Vector2((364 - 42 - 294) * 比例, (476 - 148 - 306) * 比例);
            grid.padding = new RectOffset(Mathf.RoundToInt(42 * 比例), 0, Mathf.RoundToInt(148 * 比例), 0);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 4;
            grid.childAlignment = TextAnchor.UpperLeft;

            // 底栏
            图("题头长线_左", 面板, "控件", "题头长线", 49, 797, 612, 8);
            图("题头长线_右", 面板, "控件", "题头长线", 683, 797, 612, 8);
            图("金菱", 面板, "控件", "金菱", 664, 793, 16, 16);

            var 传道所有 = 勾选项("传道所有", 面板, 66, 817, 174, 44, 4, 6);
            var 传道所有字 = 文字("传道所有字", 传道所有.transform, 43, 2, 131, 41, 29.7f, 墨绿, TextAlignmentOptions.MidlineLeft);
            挂多语言(传道所有字, 924);

            图("分隔细线_竖", 面板, "控件", "分隔细线_竖", 266, 825, 2, 28);

            var 消耗次数 = 勾选项("消耗传道次数", 面板, 300, 817, 235, 44, 4, 6);
            var 消耗次数字 = 文字("消耗传道次数字", 消耗次数.transform, 43, 2, 193, 41, 29.7f, 墨绿, TextAlignmentOptions.MidlineLeft);
            挂多语言(消耗次数字, 925);

            var 功德说明 = 文字("不消耗次数说明", 面板, 908, 821, 308, 36, 26, 说明墨绿, TextAlignmentOptions.MidlineLeft);
            挂多语言(功德说明, 926);
            var 倍率 = 文字("功德倍率", 面板, 1201, 818, 78, 42, 30, 倍率金, TextAlignmentOptions.Center);
            倍率.text = "×3";

            // 金边与角花
            图("金边与角花", 面板, "窗口", "边框", 0, 0, 1344, 896);

            脚本.传道次数 = 次数;
            脚本.exitButton = 关闭;
            脚本.Content = content.gameObject;
            脚本.查看按钮 = 规则;
            脚本.传道所有Toggle = 传道所有;
            脚本.消耗传道次数Toggle = 消耗次数;

            PrefabUtility.SaveAsPrefabAsset(root, 主界面路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    #endregion
}
