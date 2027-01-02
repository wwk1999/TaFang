using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 按美术终版「关卡弹窗_青绿V03_程序交接」的 layout.json（窗口10 三十三重天）重拼 MainWindow 里的三十三重天弹窗。
/// 美术稿画布 2560×1440，工程 1920×1080，所有坐标/尺寸/字号统一乘 0.75。
/// 同时重做楼层格 item（混沌虚空格子item）。
/// 文字一律 TMP + 多语言Tool，不引用美术烘焙字切图。
/// 菜单：工具 / 拼装三十三重天弹窗
/// </summary>
public static class 三十三重天拼装
{
    const string 美术根 = "Assets/Art/美术终版/关卡弹窗_青绿V03_程序交接/新增UI/";
    const string 圆景根 = "Assets/Art/美术终版/关卡弹窗_青绿V03_程序交接/关卡圆景/";
    const string 贴图目录 = "Assets/Resources/Sprite/关卡新/";
    const string 字体路径 = "Assets/Art/Font/ttf/演示魁本楷书 SDF.asset";
    const string 提亮材质路径 = "Assets/Shaders/UIBrightness.mat";
    const string 主界面路径 = "Assets/Resources/Prefabs/Window/MainWindow.prefab";
    const string 格子item路径 = "Assets/Resources/Prefabs/Window/混沌虚空格子item.prefab";

    /// <summary>美术 2560×1440 → 工程 1920×1080。</summary>
    const float 比例 = 0.75f;

    // 多语言 key
    const int Key三十三重天 = 221;
    const int Key关卡信息 = 894;
    const int Key关卡介绍 = 898;
    const int Key关卡敌人 = 899;
    const int Key关卡掉落 = 900;
    const int Key挑战 = 901;
    const int Key神通配置 = 902;
    const int Key重复挑战 = 897;
    const int Key秘境 = 905;
    const int Key关卡层数 = 964;
    const int Key自动下一关 = 965;
    const int Key掉宝加成 = 966;
    const int Key关卡介绍正文 = 967;

    static readonly Color32 题头金 = new Color32(255, 243, 214, 255);
    static readonly Color32 墨绿 = new Color32(44, 70, 55, 255);
    static readonly Color32 介绍墨绿 = new Color32(22, 62, 55, 255);
    static readonly Color32 格名米 = new Color32(255, 240, 206, 255);

    static TMP_FontAsset 字体;
    static Material 提亮材质;

    static readonly (string 源, string 目录, string 名)[] 切图清单 =
    {
        ("窗口/10_绢底.png", "窗口", "绢底_三十三"),
        ("窗口/10_云纹.png", "窗口", "云纹_三十三"),
        ("窗口/10_边框.png", "窗口", "边框_三十三"),

        ("独立花饰与分隔线/10_题头侧饰.png", "控件", "题头侧饰_10"),
        ("组件/纵向分隔_2x720.png", "控件", "纵向分隔_2x720"),
        ("组件/小标题金线_156x8.png", "控件", "小标题金线_156x8"),
        ("组件/小标题金线_321x8.png", "控件", "小标题金线_321x8"),
        ("组件/详情底_168x52.png", "控件", "详情底_168x52"),
        ("组件/翻页底_常态_58x52.png", "控件", "翻页底_58x52"),
        ("02_控件/左箭头.png", "控件", "左箭头"),
        ("02_控件/右箭头.png", "控件", "右箭头"),
        ("组件/金菱_16x16.png", "控件", "金菱"),
        ("组件/次按钮_常态_233x62.png", "控件", "次按钮_233x62"),
        ("组件/主按钮_常态_148x62.png", "控件", "主按钮_148x62"),
        ("组件/勾选框_常态_32x32.png", "控件", "勾选框_常态"),
        ("组件/勾选笔迹_32x32.png", "控件", "勾选笔迹"),

        ("05_关卡/楼层格_常态.png", "控件", "楼层格_常态"),
        ("05_关卡/楼层格_选中.png", "控件", "楼层格_选中"),
        ("05_关卡/楼层格_禁用.png", "控件", "楼层格_禁用"),
        ("05_关卡/地景绢底.png", "控件", "地景绢底"),
        ("05_关卡/地景裁切.png", "控件", "地景裁切"),
        ("05_关卡/地景金环.png", "控件", "地景金环"),

        ("01_通用框/朱印底.png", "控件", "朱印底"),
    };

    /// <summary>三十三重天（混沌虚空）圆形地景：取关卡图集「关卡.png」里的 关卡_12，所有天层共用这一张。</summary>
    const string 关卡图集切图名 = "关卡_12";
    const string 关卡图集目标 = 贴图目录 + "圆景/关卡.png";

    [MenuItem("工具/拼装三十三重天弹窗")]
    public static void 生成()
    {
        初始化素材();
        重做格子item();
        重做界面();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("三十三重天弹窗拼装完成");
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
        if (AssetDatabase.LoadAssetAtPath<Texture2D>(关卡图集目标) == null)
        {
            string 图集源 = 圆景根 + "关卡.png";
            if (AssetDatabase.LoadAssetAtPath<Texture2D>(图集源) == null) Debug.LogError("缺少关卡圆景图集：" + 图集源);
            else AssetDatabase.CopyAsset(图集源, 关卡图集目标);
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
            // 关卡圆景是 2048 多切图，必须保留 Multiple，改成 Single 会让 关卡_0~15 全部丢失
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

    static Sprite 取图集(string 名)
    {
        foreach (var o in AssetDatabase.LoadAllAssetsAtPath(关卡图集目标))
        {
            var s = o as Sprite;
            if (s != null && s.name == 名) return s;
        }
        Debug.LogError("缺少图集切图：" + 名);
        return null;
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
        var 字 = 文字("字", btn.transform, 0, 0, w, h, 字号, 题头金, TextAlignmentOptions.Center);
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

    /// <summary>横向排列：子节点按自身尺寸摆放（item 预制体尺寸已定），只控制间距与对齐。</summary>
    static HorizontalLayoutGroup 横排(Transform 父, float 间距)
    {
        var hl = 父.gameObject.AddComponent<HorizontalLayoutGroup>();
        hl.spacing = 间距 * 比例;
        hl.childAlignment = TextAnchor.MiddleLeft;
        hl.childControlWidth = false;
        hl.childControlHeight = false;
        hl.childForceExpandWidth = false;
        hl.childForceExpandHeight = false;
        return hl;
    }

    /// <summary>楼层格网格：6 列固定，格子尺寸与间距按美术稿。</summary>
    static GridLayoutGroup 网格(Transform 父, float 单元, float 间距x, float 间距y, int 列)
    {
        var g = 父.gameObject.AddComponent<GridLayoutGroup>();
        g.cellSize = new Vector2(单元 * 比例, 单元 * 比例);
        g.spacing = new Vector2(间距x * 比例, 间距y * 比例);
        g.startCorner = GridLayoutGroup.Corner.UpperLeft;
        g.startAxis = GridLayoutGroup.Axis.Horizontal;
        g.childAlignment = TextAnchor.UpperLeft;
        g.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        g.constraintCount = 列;
        return g;
    }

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

        content = 节点("Content", 视口, 0, 0, 0, h);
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

    #endregion

    #region 楼层格 item

    /// <summary>楼层格：常态/选中/禁用底 + 层数，底图与字色由 item 脚本按状态切换。</summary>
    static void 重做格子item()
    {
        var root = new GameObject("混沌虚空格子item", typeof(RectTransform));
        var rt = (RectTransform)root.transform;
        rt.sizeDelta = new Vector2(92 * 比例, 92 * 比例);

        var bg节点 = 节点("bg", root.transform, 0, 0, 92, 92);
        var bg图 = bg节点.gameObject.AddComponent<Image>();
        bg图.sprite = 取图("控件", "楼层格_常态");
        bg图.raycastTarget = true;

        var 按钮 = bg节点.gameObject.AddComponent<Button>();
        按钮.targetGraphic = bg图;
        按钮.transition = Selectable.Transition.None;

        var 提亮 = bg节点.gameObject.AddComponent<UI提亮>();
        提亮.提亮材质 = 提亮材质;

        var 层数 = 文字("count", root.transform, 5, 19, 83, 55, 34, 格名米, TextAlignmentOptions.Center);

        var comp = root.AddComponent<混沌虚空格子item>();
        comp.bg = 按钮;
        comp.count = 层数;

        PrefabUtility.SaveAsPrefabAsset(root, 格子item路径);
        Object.DestroyImmediate(root);
    }

    #endregion

    #region 界面

    static void 重做界面()
    {
        var root = PrefabUtility.LoadPrefabContents(主界面路径);
        try
        {
            var 脚本 = root.GetComponentInChildren<混沌虚空窗口>(true);
            if (脚本 == null) { Debug.LogError("MainWindow 里找不到 混沌虚空窗口 组件"); return; }

            var 画布 = 脚本.transform.Find("Canvas");
            if (画布 == null) { Debug.LogError("找不到 三十三重天窗口/Canvas"); return; }

            // 旧界面整块删掉（旧界面里的图片位是空的，地景改用美术包的圆景）
            foreach (var 旧名 in new[] { "bg", "退出按钮", "退出按钮 (1)" })
            {
                var 旧 = 画布.Find(旧名);
                if (旧 != null) Object.DestroyImmediate(旧.gameObject);
            }

            var 旧面板 = 画布.Find("美术终版_三十三重天");
            if (旧面板 != null) Object.DestroyImmediate(旧面板.gameObject);

            var 面板 = (RectTransform)new GameObject("美术终版_三十三重天", typeof(RectTransform)).transform;
            面板.SetParent(画布, false);
            面板.anchorMin = new Vector2(0.5f, 0.5f);
            面板.anchorMax = new Vector2(0.5f, 0.5f);
            面板.pivot = new Vector2(0.5f, 0.5f);
            面板.anchoredPosition = Vector2.zero;
            面板.localScale = Vector3.one;
            面板.sizeDelta = new Vector2(1584 * 比例, 900 * 比例);

            // 窗底 / 题头云纹 / 题字 / 题头侧饰
            图("窗底", 面板, "窗口", "绢底_三十三", 0, 0, 1584, 900);
            图("题头云纹", 面板, "窗口", "云纹_三十三", 0, 0, 1584, 172);

            var 题字 = 文字("题字", 面板, 621, 17, 342, 83, 62, 题头金, TextAlignmentOptions.Center);
            挂多语言(题字, Key三十三重天);
            图("题头侧饰", 面板, "控件", "题头侧饰_10", 414, 52, 756, 12);

            var 关闭 = 按钮("关闭按钮", 面板, 1476, 28, 60, 60);
            图("关闭底", 关闭.transform, "控件", "关闭底_常态", 3, 3, 54, 54);
            图("关闭叉号", 关闭.transform, "控件", "关闭叉号", 16, 16, 28, 28);

            图("纵向分隔", 面板, "控件", "纵向分隔_2x720", 694, 115, 2, 720);

            // 左栏：关卡层数（6×4 网格 + 翻页）
            var 层数标签 = 文字("关卡层数标签", 面板, 289, 130, 162, 48, 36, 墨绿);
            挂多语言(层数标签, Key关卡层数);
            图("金线_层数右", 面板, "控件", "小标题金线_156x8", 476, 150, 156, 8);
            图镜像("金线_层数左", 面板, "控件", "小标题金线_156x8", 108, 150, 156, 8);

            var 层数网格 = 节点("关卡层数", 面板, 69, 226, 602, 410);
            网格(层数网格, 92, 10, 14, 6);

            图("页码底", 面板, "控件", "详情底_168x52", 286, 720, 168, 52);
            var 页码 = 文字("页码", 面板, 288, 722, 164, 48, 34, 格名米, TextAlignmentOptions.Center);

            var 左翻页 = 按钮("左翻页", 面板, 218, 720, 58, 52);
            图("翻页底", 左翻页.transform, "控件", "翻页底_58x52", 0, 0, 58, 52);
            图("左箭头", 左翻页.transform, "控件", "左箭头", 17, 9, 24, 34);

            var 右翻页 = 按钮("右翻页", 面板, 464, 720, 58, 52);
            图("翻页底", 右翻页.transform, "控件", "翻页底_58x52", 0, 0, 58, 52);
            图("右箭头", 右翻页.transform, "控件", "右箭头", 17, 9, 24, 34);

            // 中栏：关卡名 + 圆形地景 + 印文
            var 关卡名 = 文字("关卡名", 面板, 774, 189, 203, 48, 36, 墨绿, TextAlignmentOptions.Center);
            挂多语言(关卡名, Key三十三重天);

            图("地景绢底", 面板, "控件", "地景绢底", 753, 244, 245, 245);

            var 地景节点 = 节点("关卡地景", 面板, 753, 244, 245, 245);
            var 遮罩图 = 地景节点.gameObject.AddComponent<Image>();
            遮罩图.sprite = 取图("控件", "地景裁切");
            遮罩图.raycastTarget = false;
            var 地景mask = 地景节点.gameObject.AddComponent<Mask>();
            地景mask.showMaskGraphic = false;

            var 地景图 = 贴图("Image", 地景节点, 取图集(关卡图集切图名), 0, 0, 245, 245);
            地景图.preserveAspect = false;

            图("地景金环", 面板, "控件", "地景金环", 753, 244, 245, 245);

            图("朱印底", 面板, "控件", "朱印底", 766, 417, 32, 52);
            var 印文 = 文字("印文", 面板, 766, 417, 32, 52, 18, 题头金, TextAlignmentOptions.Center);
            印文.enableWordWrapping = true;
            挂多语言(印文, Key秘境);

            var 神通按钮 = 图文按钮("神通配置按钮", 面板, 761, 538, 233, 62, "次按钮_233x62", Key神通配置, 29);

            var 掉宝加成 = 文字("掉宝加成", 面板, 719, 635, 318, 38, 24.4f, 介绍墨绿, TextAlignmentOptions.Center);
            挂多语言(掉宝加成, Key掉宝加成);

            var 丹药Content = 节点("丹药content", 面板, 743, 711, 268, 80);
            横排(丹药Content, 9);

            // 右栏：关卡信息
            var 信息标签 = 文字("关卡信息标签", 面板, 1045, 130, 162, 48, 36, 墨绿);
            挂多语言(信息标签, Key关卡信息);
            图("金线_信息右", 面板, "控件", "小标题金线_156x8", 1232, 150, 156, 8);
            图镜像("金线_信息左", 面板, "控件", "小标题金线_156x8", 864, 150, 156, 8);

            // 右栏：关卡介绍
            图("金菱_介绍", 面板, "控件", "金菱", 1027, 210, 16, 16);
            var 介绍标签 = 文字("关卡介绍标签", 面板, 1051, 197, 140, 42, 31, 墨绿);
            挂多语言(介绍标签, Key关卡介绍);
            图("小标题金线_介绍", 面板, "控件", "小标题金线_321x8", 1205, 214, 321, 8);

            var 介绍 = 文字("关卡介绍正文", 面板, 1038, 246, 495, 152, 24.8f, 介绍墨绿, TextAlignmentOptions.TopLeft);
            介绍.enableWordWrapping = true;
            挂多语言(介绍, Key关卡介绍正文);

            // 右栏：关卡敌人（4 格）
            图("金菱_敌人", 面板, "控件", "金菱", 1027, 432, 16, 16);
            var 敌人标签 = 文字("关卡敌人标签", 面板, 1051, 419, 140, 42, 31, 墨绿);
            挂多语言(敌人标签, Key关卡敌人);
            图("小标题金线_敌人", 面板, "控件", "小标题金线_321x8", 1205, 436, 321, 8);

            var 敌人Content = 节点("敌人content", 面板, 1038, 474, 388, 85);
            横排(敌人Content, 16);

            // 右栏：关卡掉落（横向滚动，件数超出可视宽度可拖动查看）
            图("金菱_掉落", 面板, "控件", "金菱", 1027, 596, 16, 16);
            var 掉落标签 = 文字("关卡掉落标签", 面板, 1051, 583, 140, 42, 31, 墨绿);
            挂多语言(掉落标签, Key关卡掉落);
            图("小标题金线_掉落", 面板, "控件", "小标题金线_321x8", 1205, 600, 321, 8);

            横向滚动(面板, "掉落列表", 1038, 639, 475, 87, 10, out var 掉落Content);

            // 底栏：自动下一关 / 重复挑战 / 挑战
            var 自动下一关 = 勾选项("自动下一关", 面板, 1021, 778, 171, 44, 4, 6);
            var 自动下一关字 = 文字("自动下一关字", 自动下一关.transform, 43, 6, 128, 33, 23, 墨绿);
            挂多语言(自动下一关字, Key自动下一关);

            var 重复挑战 = 勾选项("重复挑战", 面板, 1205, 778, 147, 44, 4, 6);
            var 重复挑战字 = 文字("重复挑战字", 重复挑战.transform, 43, 6, 104, 33, 23, 墨绿);
            挂多语言(重复挑战字, Key重复挑战);

            var 挑战按钮 = 图文按钮("挑战按钮", 面板, 1379, 769, 148, 62, "主按钮_148x62", Key挑战, 31);

            // 金边与角花
            图("金边与角花", 面板, "窗口", "边框_三十三", 0, 0, 1584, 900);

            脚本.关卡层数GameObject = 层数网格.gameObject;
            脚本.PageNumText = 页码;
            脚本.左箭头 = 左翻页;
            脚本.右箭头 = 右翻页;
            脚本.敌人Content = 敌人Content.gameObject;
            脚本.掉落Content = 掉落Content.gameObject;
            脚本.丹药content = 丹药Content.gameObject;
            脚本.挑战Button = 挑战按钮;
            脚本.神通配置Button = 神通按钮;
            脚本.ExitButton = 关闭;
            脚本.重复挑战Toggle = 重复挑战;
            脚本.自动下一关Toggle = 自动下一关;

            // 面板排到遮罩之后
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
