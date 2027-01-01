using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 按美术终版「关卡弹窗_青绿V03_程序交接」的 layout.json（窗口2 洞天秘境）重拼 MainWindow 里的洞天福地弹窗。
/// 美术稿画布 2560×1440，工程 1920×1080，所有坐标/尺寸/字号统一乘 0.75。
/// 同时重建 洞天秘境关卡item（列表行）与 洞天掉落Item（掉落格）。
/// 文字一律 TMP + 多语言Tool，不引用美术烘焙字切图。
/// 菜单：工具 / 拼装洞天秘境弹窗
/// </summary>
public static class 洞天秘境拼装
{
    const string 美术根 = "Assets/Art/美术终版/关卡弹窗_青绿V03_程序交接/新增UI/";
    const string 圆景根 = "Assets/Art/美术终版/关卡弹窗_青绿V03_程序交接/关卡圆景/";
    const string 贴图目录 = "Assets/Resources/Sprite/关卡新/";
    const string 字体路径 = "Assets/Art/Font/ttf/演示魁本楷书 SDF.asset";
    const string 提亮材质路径 = "Assets/Shaders/UIBrightness.mat";
    const string 主界面路径 = "Assets/Resources/Prefabs/Window/MainWindow.prefab";
    const string 关卡item路径 = "Assets/Resources/Prefabs/Window/洞天秘境关卡item.prefab";
    const string 掉落item路径 = "Assets/Resources/Prefabs/Window/洞天掉落Item.prefab";

    /// <summary>美术 2560×1440 → 工程 1920×1080。</summary>
    const float 比例 = 0.75f;

    // 多语言 key
    const int Key洞天秘境 = 904;
    const int Key秘境 = 905;
    const int Key境界要求 = 906;
    const int Key掉落概率 = 907;
    const int Key关卡介绍 = 898;
    const int Key关卡敌人 = 899;
    const int Key关卡掉落 = 900;
    const int Key重复挑战 = 897;
    const int Key挑战 = 901;
    const int Key神通配置 = 902;
    const int Key当前 = 908;
    const int Key介绍1 = 950;
    const int Key介绍2 = 951;
    const int Key介绍3 = 952;

    static readonly Color32 题头金 = new Color32(255, 232, 205, 255);
    static readonly Color32 墨绿 = new Color32(22, 62, 55, 255);
    static readonly Color32 境界棕 = new Color32(152, 87, 23, 255);
    static readonly Color32 按钮字金 = new Color32(254, 239, 205, 255);

    static TMP_FontAsset 字体;
    static Material 提亮材质;

    static readonly (string 源, string 目录, string 名)[] 切图清单 =
    {
        ("窗口/2_绢底.png", "窗口", "绢底_洞天"),
        ("窗口/2_云纹.png", "窗口", "云纹_洞天"),
        ("窗口/2_边框.png", "窗口", "边框_洞天"),

        ("独立花饰与分隔线/2_题头侧饰.png", "控件", "题头侧饰_2"),
        ("组件/小标题金线_422x8.png", "控件", "小标题金线_422x8"),
        ("组件/题头长线_473x8.png", "控件", "题头长线_473x8"),
        ("组件/纵向分隔_2x697.png", "控件", "纵向分隔_2x697"),
        ("组件/详情底_119x52.png", "控件", "详情底_119x52"),
        ("组件/翻页底_常态_58x52.png", "控件", "翻页底_58x52"),
        ("02_控件/左箭头.png", "控件", "左箭头"),
        ("02_控件/右箭头.png", "控件", "右箭头"),
        ("组件/主按钮_常态_140x62.png", "控件", "主按钮_140x62"),
        ("组件/次按钮_常态_164x62.png", "控件", "次按钮_164x62"),
        ("组件/次按钮_常态_167x62.png", "控件", "次按钮_167x62"),
        ("组件/列表_常态_336x84.png", "控件", "列表_常态_336x84"),
        ("组件/列表_选中_336x84.png", "控件", "列表_选中_336x84"),
        ("组件/列表_禁用_336x84.png", "控件", "列表_禁用_336x84"),
        ("07_状态/锁定.png", "控件", "锁定"),
        ("组件/空槽_90x90.png", "控件", "空槽_90x90"),
    };

    static readonly string[] 圆景文件 =
    {
        "15_秘境一", "16_秘境二", "17_秘境三", "18_金仙境", "19_秘境五", "20_秘境六", "21_秘境七",
    };

    [MenuItem("工具/拼装洞天秘境弹窗")]
    public static void 生成()
    {
        初始化素材();
        重做关卡item();
        重做掉落item();
        重做界面();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("洞天秘境弹窗拼装完成");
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

        确保目录(贴图目录 + "圆景");
        foreach (var 名 in 圆景文件)
        {
            string 目标 = 贴图目录 + "圆景/" + 名 + ".png";
            if (AssetDatabase.LoadAssetAtPath<Texture2D>(目标) != null) continue;
            string 源 = 圆景根 + 名 + ".png";
            if (AssetDatabase.LoadAssetAtPath<Texture2D>(源) == null) { Debug.LogError("缺少圆景切图：" + 源); continue; }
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
        var 底 = (Image)null;
        底 = 图("底", btn.transform, "控件", 贴图名, 0, 0, w, h);
        底.raycastTarget = false;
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

    /// <summary>滚动容器（Viewport 用 RectMask2D 裁切），返回 Content 节点，运行时 item 挂在它下面。</summary>
    static RectTransform 滚动容器(string 名, Transform 父, float x, float y, float w, float h, bool 竖向, float 间距)
    {
        var 根 = 节点(名, 父, x, y, w, h);
        var 背景 = 根.gameObject.AddComponent<Image>();
        背景.color = new Color(0, 0, 0, 0);
        背景.raycastTarget = true;

        var 滚动 = 根.gameObject.AddComponent<ScrollRect>();
        滚动.movementType = ScrollRect.MovementType.Clamped;
        滚动.horizontal = !竖向;
        滚动.vertical = 竖向;
        滚动.scrollSensitivity = 30;

        var 视口 = 节点("Viewport", 根, 0, 0, w, h);
        视口.anchorMin = Vector2.zero;
        视口.anchorMax = Vector2.one;
        视口.offsetMin = Vector2.zero;
        视口.offsetMax = Vector2.zero;
        视口.gameObject.AddComponent<RectMask2D>();

        var 内容 = 节点("Content", 视口, 0, 0, w, h);

        if (竖向)
        {
            内容.anchorMin = new Vector2(0, 1);
            内容.anchorMax = new Vector2(1, 1);
            内容.pivot = new Vector2(0.5f, 1);
            内容.sizeDelta = new Vector2(0, h);

            var 排版 = 内容.gameObject.AddComponent<VerticalLayoutGroup>();
            排版.spacing = 间距 * 比例;
            排版.childAlignment = TextAnchor.UpperLeft;
            排版.childControlWidth = false;
            排版.childControlHeight = false;
            排版.childForceExpandWidth = false;
            排版.childForceExpandHeight = false;

            var 适配 = 内容.gameObject.AddComponent<ContentSizeFitter>();
            适配.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        }
        else
        {
            内容.anchorMin = new Vector2(0, 0);
            内容.anchorMax = new Vector2(0, 1);
            内容.pivot = new Vector2(0, 1);
            内容.offsetMin = Vector2.zero;
            内容.offsetMax = Vector2.zero;
            内容.sizeDelta = new Vector2(w, 0);

            var 排版 = 内容.gameObject.AddComponent<HorizontalLayoutGroup>();
            排版.spacing = 间距 * 比例;
            排版.childAlignment = TextAnchor.MiddleLeft;
            排版.childControlWidth = false;
            排版.childControlHeight = false;
            排版.childForceExpandWidth = false;
            排版.childForceExpandHeight = false;

            var 适配 = 内容.gameObject.AddComponent<ContentSizeFitter>();
            适配.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        }

        滚动.viewport = 视口;
        滚动.content = 内容;
        return 内容;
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

    #endregion

    #region item

    /// <summary>列表行：336×84 底（常态/选中/禁用）+ 圆形圆景 + 关卡名 + 锁标 + 当前朱印。</summary>
    static void 重做关卡item()
    {
        var root = new GameObject("洞天秘境关卡item", typeof(RectTransform));
        var rt = (RectTransform)root.transform;
        rt.sizeDelta = new Vector2(336 * 比例, 84 * 比例);

        var bg节点 = 节点("bg", root.transform, 0, 0, 336, 84);
        var bg图 = bg节点.gameObject.AddComponent<Image>();
        bg图.sprite = 取图("控件", "列表_常态_336x84");
        bg图.raycastTarget = true;

        var bg按钮 = bg节点.gameObject.AddComponent<Button>();
        bg按钮.targetGraphic = bg图;
        bg按钮.transition = Selectable.Transition.None;

        var 提亮 = bg节点.gameObject.AddComponent<UI提亮>();
        提亮.提亮材质 = 提亮材质;

        // 圆景：地景裁切做圆形遮罩（列表圆景 rect 67,138 相对行左上 56,128 → 行内 11,10）
        var 遮罩 = 节点("圆景遮罩", root.transform, 11, 10, 64, 64);
        var 遮罩图 = 遮罩.gameObject.AddComponent<Image>();
        遮罩图.sprite = 取图("控件", "地景裁切");
        遮罩图.raycastTarget = false;
        var mask = 遮罩.gameObject.AddComponent<Mask>();
        mask.showMaskGraphic = false;

        var 圆景节点 = 节点("圆景", 遮罩, 0, 0, 64, 64);
        var 圆景图 = 圆景节点.gameObject.AddComponent<Image>();
        圆景图.raycastTarget = false;

        var 关卡名 = 文字("关卡名", root.transform, 64, 17, 238, 50, 30, new Color32(255, 240, 206, 255),
            TextAlignmentOptions.Center);

        // 锁定行：锁标
        var 锁 = 节点("锁", root.transform, 81, 26, 25, 30);
        图("锁图标", 锁, "控件", "锁定", 0, 0, 25, 30);

        // 当前行：朱印 + 印文
        var 当前节点 = 节点("当前", root.transform, 289, 16, 32, 52);
        var 朱印 = 当前节点.gameObject.AddComponent<Image>();
        朱印.sprite = 取图("控件", "朱印底");
        朱印.raycastTarget = false;
        var 印文 = 文字("当前印文", 当前节点, 0, 0, 32, 52, 18, 按钮字金, TextAlignmentOptions.Center);
        印文.enableWordWrapping = true;
        挂多语言(印文, Key当前);

        var comp = root.AddComponent<洞天秘境关卡item>();
        comp.bg = bg按钮;
        comp.suo = 锁.gameObject;
        comp.关卡名 = 关卡名;
        comp.圆景 = 圆景图;
        comp.当前icon = 朱印;

        PrefabUtility.SaveAsPrefabAsset(root, 关卡item路径);
        Object.DestroyImmediate(root);
    }

    /// <summary>掉落格：方格底（按品质换色）+ 图标。</summary>
    static void 重做掉落item()
    {
        var root = new GameObject("洞天掉落Item", typeof(RectTransform));
        var rt = (RectTransform)root.transform;
        rt.sizeDelta = new Vector2(101 * 比例, 101 * 比例);

        var bg节点 = 节点("bg", root.transform, 0, 0, 101, 101);
        var bg图 = bg节点.gameObject.AddComponent<Image>();
        bg图.sprite = 取图("八品/黄品", "方格底");
        bg图.raycastTarget = true;

        var 图标节点 = 节点("Image", root.transform, 10.5f, 10.5f, 80, 80);
        var 图标 = 图标节点.gameObject.AddComponent<Image>();
        图标.raycastTarget = false;
        图标.preserveAspect = true;

        var comp = root.AddComponent<洞天掉落Item>();
        comp.bg = bg图;
        comp.image = 图标;

        var 悬停 = bg节点.gameObject.AddComponent<洞天掉落ItemImage>();
        悬停.DiaoLuoItem = comp;

        PrefabUtility.SaveAsPrefabAsset(root, 掉落item路径);
        Object.DestroyImmediate(root);
    }

    #endregion

    #region 界面

    static void 重做界面()
    {
        var root = PrefabUtility.LoadPrefabContents(主界面路径);
        try
        {
            var 脚本 = root.GetComponentInChildren<洞天秘境窗口>(true);
            if (脚本 == null) { Debug.LogError("MainWindow 里找不到 洞天秘境窗口 组件"); return; }

            var 画布 = 脚本.transform.Find("Canvas");
            if (画布 == null) { Debug.LogError("找不到 洞天秘境窗口/Canvas"); return; }

            // 旧界面整块删掉，保留遮罩与掉宝概率弹窗
            foreach (var 旧名 in new[] { "bg", "退出按钮 (1)", "美术终版_洞天秘境" })
            {
                var 旧 = 画布.Find(旧名);
                if (旧 != null) Object.DestroyImmediate(旧.gameObject);
            }

            var 面板 = (RectTransform)new GameObject("美术终版_洞天秘境", typeof(RectTransform)).transform;
            面板.SetParent(画布, false);
            面板.anchorMin = new Vector2(0.5f, 0.5f);
            面板.anchorMax = new Vector2(0.5f, 0.5f);
            面板.pivot = new Vector2(0.5f, 0.5f);
            面板.anchoredPosition = Vector2.zero;
            面板.sizeDelta = new Vector2(1472 * 比例, 864 * 比例);

            // 窗底 / 题头云纹
            图("窗底", 面板, "窗口", "绢底_洞天", 0, 0, 1472, 864);
            图("题头云纹", 面板, "窗口", "云纹_洞天", 0, 0, 1472, 172);

            // 题字 + 题头侧饰
            var 标题 = 文字("洞天秘境", 面板, 584, 17, 304, 83, 62, 题头金, TextAlignmentOptions.Center);
            挂多语言(标题, Key洞天秘境);
            图("题头侧饰", 面板, "控件", "题头侧饰_2", 377, 52, 718, 12);

            // 关闭：美术未出图，按 layout external 复用八景守阵的圆底 + 叉号
            var 关闭 = 按钮("关闭按钮", 面板, 1364, 28, 60, 60);
            图("关闭底", 关闭.transform, "控件", "关闭底_常态", 3, 3, 54, 54);
            图("关闭叉号", 关闭.transform, "控件", "关闭叉号", 16, 16, 28, 28);

            // 左栏：关卡列表（运行时由 洞天秘境关卡item 填充，行距 94）
            // 左栏：关卡列表（竖向滚动，行距 94；运行时由 洞天秘境关卡item 填充）
            var 关卡列表 = 滚动容器("关卡列表", 面板, 56, 128, 336, 648, true, 10);

            图("纵向分隔", 面板, "控件", "纵向分隔_2x697", 419, 105, 2, 697);

            // 中栏：关卡名 + 圆形地景
            var 关卡名 = 文字("关卡名", 面板, 557, 122, 125, 48, 36, 墨绿, TextAlignmentOptions.Center);

            图("地景绢底", 面板, "控件", "地景绢底", 467, 177, 304, 304);

            var 地景节点 = 节点("关卡地景", 面板, 467, 177, 304, 304);
            var 遮罩图 = 地景节点.gameObject.AddComponent<Image>();
            遮罩图.sprite = 取图("控件", "地景裁切");
            遮罩图.raycastTarget = false;
            var 地景mask = 地景节点.gameObject.AddComponent<Mask>();
            地景mask.showMaskGraphic = false;

            var 关卡图节点 = 节点("Image", 地景节点, 0, 0, 304, 304);
            var 关卡图 = 关卡图节点.gameObject.AddComponent<Image>();
            关卡图.raycastTarget = false;

            图("地景金环", 面板, "控件", "地景金环", 467, 177, 304, 304);

            图("朱印底", 面板, "控件", "朱印底", 488, 398, 32, 52);
            var 印文 = 文字("印文", 面板, 488, 398, 32, 52, 18, 按钮字金, TextAlignmentOptions.Center);
            印文.enableWordWrapping = true;
            挂多语言(印文, Key秘境);

            // 右栏：关卡介绍
            图("金菱_介绍", 面板, "控件", "金菱", 810, 139, 16, 16);
            var 介绍标签 = 文字("关卡介绍标签", 面板, 834, 126, 140, 42, 31, 墨绿);
            挂多语言(介绍标签, Key关卡介绍);
            图("小标题金线_介绍", 面板, "控件", "小标题金线_422x8", 988, 143, 422, 8);

            var 介绍1 = 文字("介绍1", 面板, 821, 185, 598, 36, 24.6f, 墨绿);
            挂多语言(介绍1, Key介绍1);
            var 介绍2 = 文字("介绍2", 面板, 821, 223, 598, 36, 24.6f, 墨绿);
            挂多语言(介绍2, Key介绍2);
            var 介绍3 = 文字("介绍3", 面板, 821, 261, 598, 36, 24.6f, 墨绿);
            挂多语言(介绍3, Key介绍3);

            // 右栏：关卡敌人
            图("金菱_敌人", 面板, "控件", "金菱", 810, 333, 16, 16);
            var 敌人标签 = 文字("关卡敌人标签", 面板, 834, 320, 140, 42, 31, 墨绿);
            挂多语言(敌人标签, Key关卡敌人);
            图("小标题金线_敌人", 面板, "控件", "小标题金线_422x8", 988, 337, 422, 8);

            var 敌人列表 = 节点("敌人列表", 面板, 821, 381, 449, 101);
            横排(敌人列表, 15);

            // 右栏：关卡掉落
            图("金菱_掉落", 面板, "控件", "金菱", 810, 527, 16, 16);
            var 掉落标签 = 文字("关卡掉落标签", 面板, 834, 514, 140, 42, 31, 墨绿);
            挂多语言(掉落标签, Key关卡掉落);
            图("小标题金线_掉落", 面板, "控件", "小标题金线_422x8", 988, 531, 422, 8);

            // 右栏：关卡掉落（横向滚动）
            var 掉落列表 = 滚动容器("掉落列表", 面板, 821, 581, 449, 101, false, 15);

            // 中栏：境界要求 + 丹药格
            图("金菱_境界", 面板, "控件", "金菱", 477, 532, 16, 16);
            var 境界标签 = 文字("境界要求标签", 面板, 501, 522, 115, 36, 26, 墨绿);
            挂多语言(境界标签, Key境界要求);
            var 境界值 = 文字("境界", 面板, 627, 518, 214, 44, 27, 境界棕);

            var 丹药content = 节点("丹药content", 面板, 469, 588, 312, 90);
            横排(丹药content, 22);

            // 底栏
            图("题头长线_左", 面板, "控件", "题头长线_473x8", 452, 716, 473, 8);
            图镜像("题头长线_右", 面板, "控件", "题头长线_473x8", 947, 716, 473, 8);
            图("金菱_中线", 面板, "控件", "金菱", 928, 712, 16, 16);

            var 重复挑战 = 勾选项("重复挑战", 面板, 465, 762, 159, 44, 4, 6);
            var 重复挑战字 = 文字("重复挑战字", 重复挑战.transform, 43, 4, 116, 36, 26, 墨绿);
            挂多语言(重复挑战字, Key重复挑战);

            图("详情底", 面板, "控件", "详情底_119x52", 708, 758, 119, 52);
            var 难度 = 文字("难度", 面板, 708, 758, 119, 52, 30, 按钮字金, TextAlignmentOptions.Center);

            var 左翻页 = 按钮("左翻页", 面板, 640, 758, 58, 52);
            图("翻页底", 左翻页.transform, "控件", "翻页底_58x52", 0, 0, 58, 52);
            图("左箭头", 左翻页.transform, "控件", "左箭头", 17, 9, 24, 34);

            var 右翻页 = 按钮("右翻页", 面板, 837, 758, 58, 52);
            图("翻页底", 右翻页.transform, "控件", "翻页底_58x52", 0, 0, 58, 52);
            图("右箭头", 右翻页.transform, "控件", "右箭头", 17, 9, 24, 34);

            var 挑战按钮 = 图文按钮("挑战按钮", 面板, 910, 753, 140, 62, "主按钮_140x62", Key挑战, 29);
            var 神通按钮 = 图文按钮("神通配置按钮", 面板, 1065, 753, 164, 62, "次按钮_164x62", Key神通配置, 26);
            var 概率按钮 = 图文按钮("掉落概率按钮", 面板, 1245, 753, 167, 62, "次按钮_167x62", Key掉落概率, 25);

            // 金边与角花
            图("金边与角花", 面板, "窗口", "边框_洞天", 0, 0, 1472, 864);

            脚本.关卡列表 = 关卡列表.gameObject;
            脚本.关卡名 = 关卡名;
            脚本.地景 = 关卡图;
            脚本.境界要求 = 境界值;
            脚本.敌人列表 = 敌人列表.gameObject;
            脚本.掉落列表 = 掉落列表.gameObject;
            脚本.丹药content = 丹药content.gameObject;
            脚本.难度 = 难度;
            脚本.left = 左翻页;
            脚本.right = 右翻页;
            脚本.挑战按钮 = 挑战按钮;
            脚本.神通配置Button = 神通按钮;
            脚本.掉落概率Button = 概率按钮;
            脚本.重复挑战 = 重复挑战;
            脚本.exitButton = 关闭;
            脚本.maskButton = 画布.Find("mask")?.GetComponent<Button>();

            var 概率弹窗 = 画布.Find("洞天掉宝概率弹窗");
            if (概率弹窗 != null) 脚本.掉落概率弹窗 = 概率弹窗.gameObject;

            // 面板排到遮罩之后、掉宝概率弹窗之前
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
