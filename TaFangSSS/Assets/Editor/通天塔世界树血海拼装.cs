using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 按美术终版「关卡弹窗_青绿V03_程序交接」layout.json 窗口 6（通天塔）重拼 MainWindow 里的
/// 通天塔 / 世界树 / 九幽血海 三个弹窗，并重建三套关卡列表行与英雄派遣格预制体。
/// 三个弹窗共用同一版式，只有标题、第三行属性标签、关卡介绍（三段）不同。
/// 美术稿画布 2560×1440，工程 1920×1080，坐标/尺寸/字号统一乘 0.75。
/// 文字一律 TMP + 多语言Tool，不引用美术烘焙字切图；按钮统一挂 UI提亮。
/// 菜单：工具 / 拼装通天塔·世界树·九幽血海弹窗
/// </summary>
public static class 通天塔世界树血海拼装
{
    const string 美术根 = "Assets/Art/美术终版/关卡弹窗_青绿V03_程序交接/新增UI/";
    const string 圆景根 = "Assets/Art/美术终版/关卡弹窗_青绿V03_程序交接/关卡圆景/";
    const string 世界树图标 = "Assets/Art/新界面/地图/西牛贺州_UI素材包_0917_v01/02_地点图标_1024/世界树_普通.png";
    const string 血海图标 = "Assets/Art/新界面/地图/南赡部洲_UI素材包_0917_v01/02_地点图标_1024/九幽血海_普通.png";
    const string 贴图目录 = "Assets/Resources/Sprite/关卡新/";
    const string 字体路径 = "Assets/Art/Font/ttf/演示魁本楷书 SDF.asset";
    const string 提亮材质路径 = "Assets/Shaders/UIBrightness.mat";
    const string 主界面路径 = "Assets/Resources/Prefabs/Window/MainWindow.prefab";
    const string 预制体目录 = "Assets/Resources/Prefabs/Window/";

    /// <summary>美术 2560×1440 → 工程 1920×1080。</summary>
    const float 比例 = 0.75f;

    // 多语言 key
    const int Key通天塔 = 909;
    const int Key世界树 = 218;
    const int Key九幽血海 = 217;
    const int Key秘境 = 905;
    const int Key当前 = 908;
    const int Key寻宝中 = 910;
    const int Key英雄派遣 = 911;
    const int Key掉落数量 = 912;
    const int Key所需年数 = 913;
    const int Key品质要求 = 914;
    const int Key当前收获 = 915;
    const int Key重复寻宝 = 916;
    const int Key派遣说明 = 917;
    const int Key境界要求 = 906;
    const int Key关卡介绍 = 898;
    const int Key关卡掉落 = 900;
    const int Key元素要求 = 953;
    const int Key职业要求 = 954;

    static readonly Color32 题头金 = new Color32(255, 232, 205, 255);
    static readonly Color32 墨绿 = new Color32(22, 62, 55, 255);
    static readonly Color32 数值棕 = new Color32(152, 87, 23, 255);
    static readonly Color32 列表金 = new Color32(255, 240, 206, 255);
    static readonly Color32 列表灰 = new Color32(168, 170, 153, 255);
    static readonly Color32 按钮字米 = new Color32(254, 239, 205, 255);
    static readonly Color32 寻宝时间米 = new Color32(219, 213, 188, 255);

    static TMP_FontAsset 字体;
    static Material 提亮材质;

    static readonly (string 源, string 目录, string 名)[] 切图清单 =
    {
        ("窗口/6_绢底.png", "窗口", "绢底_通天"),
        ("窗口/6_云纹.png", "窗口", "云纹_通天"),
        ("窗口/6_边框.png", "窗口", "边框_通天"),
        ("独立花饰与分隔线/6_题头侧饰.png", "控件", "题头侧饰_6"),

        ("组件/列表_常态_336x84.png", "控件", "列表_常态_336x84"),
        ("组件/列表_选中_336x84.png", "控件", "列表_选中_336x84"),
        ("组件/列表_禁用_336x84.png", "控件", "列表_禁用_336x84"),
        ("05_关卡/寻宝状态签.png", "控件", "寻宝状态签"),
        ("07_状态/锁定.png", "控件", "锁定"),
        ("07_状态/方格禁用.png", "控件", "方格禁用"),
        ("01_通用框/朱印底.png", "控件", "朱印底"),
        ("组件/金菱_16x16.png", "控件", "金菱"),
        ("组件/纵向分隔_2x697.png", "控件", "纵向分隔_2x697"),
        ("组件/题头长线_473x8.png", "控件", "题头长线_473x8"),
        ("组件/小标题金线_422x8.png", "控件", "小标题金线_422x8"),
        ("组件/小标题金线_60x8.png", "控件", "小标题金线_60x8"),
        ("组件/方格名称底_91x34.png", "控件", "方格名称底_91x34"),
        ("组件/次按钮_常态_207x62.png", "控件", "次按钮_207x62"),
        ("组件/主按钮_禁用_394x62_灰.png", "控件", "主按钮_禁用_394x62_灰"),
        ("组件/规则提示_30x30.png", "控件", "规则提示_30x30"),
        ("组件/勾选框_常态_32x32.png", "控件", "勾选框_常态"),
        ("组件/勾选笔迹_32x32.png", "控件", "勾选笔迹"),
        ("组件/空槽_90x90.png", "控件", "空槽_90x90"),
        ("05_关卡/地景绢底.png", "控件", "地景绢底"),
        ("05_关卡/地景裁切.png", "控件", "地景裁切"),
        ("05_关卡/地景金环.png", "控件", "地景金环"),
    };

    static readonly string[] 圆景文件 =
    {
        "22_第一层", "23_第二层", "24_第三层", "25_第四层", "26_第五层", "27_第六层",
    };

    [MenuItem("工具/拼装通天塔·世界树·九幽血海弹窗")]
    public static void 生成()
    {
        初始化素材();
        重做通天塔关卡item();
        重做世界树关卡item();
        重做血海关卡item();
        重做通天塔派遣格();
        重做世界树派遣格();
        重做血海派遣格();
        重做秘境掉落item();
        重做三个界面();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("通天塔 / 世界树 / 九幽血海弹窗拼装完成");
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
        确保目录(贴图目录 + "圆景");

        foreach (var 项 in 切图清单)
        {
            string 目标 = 贴图目录 + 项.目录 + "/" + 项.名 + ".png";
            if (AssetDatabase.LoadAssetAtPath<Texture2D>(目标) != null) continue;
            string 源 = 美术根 + 项.源;
            if (AssetDatabase.LoadAssetAtPath<Texture2D>(源) == null) { Debug.LogError("缺少美术切图：" + 源); continue; }
            确保目录(贴图目录 + 项.目录);
            AssetDatabase.CopyAsset(源, 目标);
        }

        foreach (var 名 in 圆景文件)
        {
            string 目标 = 贴图目录 + "圆景/" + 名 + ".png";
            if (AssetDatabase.LoadAssetAtPath<Texture2D>(目标) != null) continue;
            string 源 = 圆景根 + 名 + ".png";
            if (AssetDatabase.LoadAssetAtPath<Texture2D>(源) == null) { Debug.LogError("缺少圆景切图：" + 源); continue; }
            AssetDatabase.CopyAsset(源, 目标);
        }

        // 世界树 / 九幽血海暂无专属圆景，用地图地点图标顶上
        复制单图(世界树图标, 贴图目录 + "圆景/世界树.png");
        复制单图(血海图标, 贴图目录 + "圆景/九幽血海.png");

        AssetDatabase.Refresh();
        设置导入();
    }

    static void 复制单图(string 源, string 目标)
    {
        if (AssetDatabase.LoadAssetAtPath<Texture2D>(目标) != null) return;
        if (AssetDatabase.LoadAssetAtPath<Texture2D>(源) == null) { Debug.LogError("缺少圆景切图：" + 源); return; }
        AssetDatabase.CopyAsset(源, 目标);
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
        var 底 = 图("底", btn.transform, "控件", 贴图名, 0, 0, w, h);
        底.raycastTarget = false;
        var 字 = 文字("字", btn.transform, 0, 0, w, h, 字号, 按钮字米, TextAlignmentOptions.Center);
        挂多语言(字, key);
        return btn;
    }

    /// <summary>勾选项：透明热区 + 勾选框 + 勾选笔迹。</summary>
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

    /// <summary>竖向滚动容器（Viewport 用 RectMask2D 裁切），返回 Content 节点。</summary>
    static RectTransform 滚动容器(string 名, Transform 父, float x, float y, float w, float h, float 间距)
    {
        var 根 = 节点(名, 父, x, y, w, h);
        var 背景 = 根.gameObject.AddComponent<Image>();
        背景.color = new Color(0, 0, 0, 0);
        背景.raycastTarget = true;

        var 滚动 = 根.gameObject.AddComponent<ScrollRect>();
        滚动.movementType = ScrollRect.MovementType.Clamped;
        滚动.horizontal = false;
        滚动.vertical = true;
        滚动.scrollSensitivity = 30;

        var 视口 = 节点("Viewport", 根, 0, 0, w, h);
        视口.anchorMin = Vector2.zero;
        视口.anchorMax = Vector2.one;
        视口.offsetMin = Vector2.zero;
        视口.offsetMax = Vector2.zero;
        视口.gameObject.AddComponent<RectMask2D>();

        var 内容 = 节点("Content", 视口, 0, 0, w, h);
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

        滚动.viewport = 视口;
        滚动.content = 内容;
        return 内容;
    }

    /// <summary>横向排列：子节点按自身尺寸摆放，只控制间距与对齐。</summary>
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

    #region 列表行

    /// <summary>列表行里被脚本引用的节点。</summary>
    class 行引用
    {
        public Button bg;
        public Image 圆景;
        public TextMeshProUGUI 关卡名;
        public GameObject 锁;
        public TextMeshProUGUI suoText;
        public GameObject 寻宝中;
        public Image 当前icon;
    }

    /// <summary>336×84 列表行：底图 + 圆形圆景 + 寻宝状态签 + 关卡名 + 锁标 + 当前朱印。</summary>
    static 行引用 造列表行(GameObject root)
    {
        var 行 = new 行引用();

        var bg节点 = 节点("bg", root.transform, 0, 0, 336, 84);
        var bg图 = bg节点.gameObject.AddComponent<Image>();
        bg图.sprite = 取图("控件", "列表_常态_336x84");
        bg图.raycastTarget = true;
        var bg按钮 = bg节点.gameObject.AddComponent<Button>();
        bg按钮.targetGraphic = bg图;
        bg按钮.transition = Selectable.Transition.None;
        var 提亮 = bg节点.gameObject.AddComponent<UI提亮>();
        提亮.提亮材质 = 提亮材质;
        行.bg = bg按钮;

        // 圆景：圆形遮罩裁切（layout 列表圆景 idle 68,154 相对行左上 56,143 → 12,11）
        var 遮罩 = 节点("圆景遮罩", root.transform, 12, 11, 62, 62);
        var 遮罩图 = 遮罩.gameObject.AddComponent<Image>();
        遮罩图.sprite = 取图("控件", "地景裁切");
        遮罩图.raycastTarget = false;
        var mask = 遮罩.gameObject.AddComponent<Mask>();
        mask.showMaskGraphic = false;

        var 圆景节点 = 节点("圆景", 遮罩, 0, 0, 62, 62);
        var 圆景图 = 圆景节点.gameObject.AddComponent<Image>();
        圆景图.raycastTarget = false;
        行.圆景 = 圆景图;

        // 寻宝状态签（寻宝中时显示，圆景让到右侧）
        var 寻宝中节点 = 节点("寻宝中", root.transform, 7, 25, 86, 35);
        var 签图 = 寻宝中节点.gameObject.AddComponent<Image>();
        签图.sprite = 取图("控件", "寻宝状态签");
        签图.raycastTarget = false;
        var 寻宝字 = 文字("寻宝中字", 寻宝中节点, 7, 2, 72, 30, 21, 按钮字米, TextAlignmentOptions.Center);
        挂多语言(寻宝字, Key寻宝中);
        寻宝中节点.gameObject.SetActive(false);
        行.寻宝中 = 寻宝中节点.gameObject;

        行.关卡名 = 文字("关卡名", root.transform, 49, 17, 238, 50, 30, 列表金, TextAlignmentOptions.Center);

        var 锁节点 = 节点("锁", root.transform, 52, 26, 25, 30);
        图("锁图标", 锁节点, "控件", "锁定", 0, 0, 25, 30);
        行.锁 = 锁节点.gameObject;
        行.suoText = 文字("suoText", root.transform, 64, 17, 238, 50, 30, 列表灰, TextAlignmentOptions.Center);
        锁节点.gameObject.SetActive(false);
        行.suoText.gameObject.SetActive(false);

        var 当前节点 = 节点("当前", root.transform, 289, 16, 32, 52);
        var 朱印 = 当前节点.gameObject.AddComponent<Image>();
        朱印.sprite = 取图("控件", "朱印底");
        朱印.raycastTarget = false;
        var 印文 = 文字("当前印文", 当前节点, 0, 0, 32, 52, 18, 按钮字米, TextAlignmentOptions.Center);
        印文.enableWordWrapping = true;
        挂多语言(印文, Key当前);
        当前节点.gameObject.SetActive(false);
        行.当前icon = 朱印;

        return 行;
    }

    static void 重做通天塔关卡item()
    {
        var root = new GameObject("通天塔关卡item", typeof(RectTransform));
        ((RectTransform)root.transform).sizeDelta = new Vector2(336 * 比例, 84 * 比例);
        var 行 = 造列表行(root);

        var comp = root.AddComponent<通天塔关卡item>();
        comp.bg = 行.bg;
        comp.圆景 = 行.圆景;
        comp.关卡名 = 行.关卡名;
        comp.锁 = 行.锁;
        comp.suoText = 行.suoText;
        comp.寻宝中 = 行.寻宝中;
        comp.当前icon = 行.当前icon;

        PrefabUtility.SaveAsPrefabAsset(root, 预制体目录 + "通天塔关卡item.prefab");
        Object.DestroyImmediate(root);
    }

    static void 重做世界树关卡item()
    {
        var root = new GameObject("世界树关卡item", typeof(RectTransform));
        ((RectTransform)root.transform).sizeDelta = new Vector2(336 * 比例, 84 * 比例);
        var 行 = 造列表行(root);

        var comp = root.AddComponent<世界树关卡item>();
        comp.bg = 行.bg;
        comp.圆景 = 行.圆景;
        comp.关卡名 = 行.关卡名;
        comp.锁 = 行.锁;
        comp.suoText = 行.suoText;
        comp.寻宝中 = 行.寻宝中;
        comp.当前icon = 行.当前icon;

        PrefabUtility.SaveAsPrefabAsset(root, 预制体目录 + "世界树关卡item.prefab");
        Object.DestroyImmediate(root);
    }

    static void 重做血海关卡item()
    {
        var root = new GameObject("血海关卡item", typeof(RectTransform));
        ((RectTransform)root.transform).sizeDelta = new Vector2(336 * 比例, 84 * 比例);
        var 行 = 造列表行(root);

        var comp = root.AddComponent<血海关卡item>();
        comp.bg = 行.bg;
        comp.圆景 = 行.圆景;
        comp.关卡名 = 行.关卡名;
        comp.锁 = 行.锁;
        comp.suoText = 行.suoText;
        comp.寻宝中 = 行.寻宝中;
        comp.当前icon = 行.当前icon;

        PrefabUtility.SaveAsPrefabAsset(root, 预制体目录 + "血海关卡item.prefab");
        Object.DestroyImmediate(root);
    }

    #endregion

    #region 英雄派遣格

    class 派遣引用
    {
        public Button bg;
        public GameObject content;
        public Image image;
        public Image 元素icon;
        public Image 职业icon;
        public TextMeshProUGUI name;
        public Image[] 星 = new Image[5];
        public GameObject mask;
    }

    /// <summary>101×101 英雄格：八品方格底 + 立绘 + 名称底 + 元素/职业 + 星级 + 禁用遮罩。</summary>
    static 派遣引用 造派遣格(GameObject root)
    {
        var 格 = new 派遣引用();

        var bg节点 = 节点("bg", root.transform, 0, 0, 101, 101);
        var bg图 = bg节点.gameObject.AddComponent<Image>();
        bg图.sprite = 取图("控件", "空槽_90x90");
        bg图.raycastTarget = true;
        var bg按钮 = bg节点.gameObject.AddComponent<Button>();
        bg按钮.targetGraphic = bg图;
        bg按钮.transition = Selectable.Transition.None;
        var 提亮 = bg节点.gameObject.AddComponent<UI提亮>();
        提亮.提亮材质 = 提亮材质;
        格.bg = bg按钮;

        var content = 节点("content", root.transform, 0, 0, 101, 101);
        格.content = content.gameObject;

        格.image = 贴图("image", content, null, 16, 9, 69, 69);
        格.image.preserveAspect = true;

        图("名称底", content, "控件", "方格名称底_91x34", 5, 62, 91, 34);
        格.name = 文字("name", content, 4, 69, 93, 29, 21.5f, 列表金, TextAlignmentOptions.Center);
        格.name.enableAutoSizing = true;
        格.name.fontSizeMin = 9 * 比例;
        格.name.fontSizeMax = 21.5f * 比例;

        格.元素icon = 贴图("元素icon", content, null, 4, 4, 26, 26);
        格.元素icon.preserveAspect = true;
        格.职业icon = 贴图("职业icon", content, null, 34, 4, 26, 26);
        格.职业icon.preserveAspect = true;

        for (int i = 0; i < 5; i++)
        {
            格.星[i] = 贴图("xx" + (i + 1), content, null, 46 + i * 11, 32, 11, 11);
        }

        var mask节点 = 节点("mask", root.transform, 0, 0, 101, 101);
        var mask图 = mask节点.gameObject.AddComponent<Image>();
        mask图.color = new Color(0f, 0f, 0f, 0.45f);
        mask图.raycastTarget = false;
        mask节点.gameObject.SetActive(false);
        格.mask = mask节点.gameObject;

        return 格;
    }

    static void 重做通天塔派遣格()
    {
        var root = new GameObject("英雄派遣item", typeof(RectTransform));
        ((RectTransform)root.transform).sizeDelta = new Vector2(101 * 比例, 101 * 比例);
        var 格 = 造派遣格(root);

        var comp = root.AddComponent<英雄派遣item>();
        填派遣字段(comp, 格);

        var 右键 = 格.bg.gameObject.AddComponent<英雄派遣itembg>();
        右键.英雄派遣item = comp;

        PrefabUtility.SaveAsPrefabAsset(root, 预制体目录 + "英雄派遣item.prefab");
        Object.DestroyImmediate(root);
    }

    static void 重做世界树派遣格()
    {
        var root = new GameObject("世界树英雄派遣item", typeof(RectTransform));
        ((RectTransform)root.transform).sizeDelta = new Vector2(101 * 比例, 101 * 比例);
        var 格 = 造派遣格(root);

        var comp = root.AddComponent<世界树英雄派遣item>();
        填派遣字段(comp, 格);

        var 右键 = 格.bg.gameObject.AddComponent<世界树英雄派遣itembg>();
        右键.世界树英雄派遣item = comp;

        PrefabUtility.SaveAsPrefabAsset(root, 预制体目录 + "世界树英雄派遣item.prefab");
        Object.DestroyImmediate(root);
    }

    static void 重做血海派遣格()
    {
        var root = new GameObject("血海英雄派遣item", typeof(RectTransform));
        ((RectTransform)root.transform).sizeDelta = new Vector2(101 * 比例, 101 * 比例);
        var 格 = 造派遣格(root);

        var comp = root.AddComponent<血海英雄派遣item>();
        填派遣字段(comp, 格);

        var 右键 = 格.bg.gameObject.AddComponent<血海英雄派遣itembg>();
        右键.血海英雄派遣item = comp;

        PrefabUtility.SaveAsPrefabAsset(root, 预制体目录 + "血海英雄派遣item.prefab");
        Object.DestroyImmediate(root);
    }

    /// <summary>三个英雄格脚本字段同名，统一赋值。</summary>
    static void 填派遣字段(object 脚本, 派遣引用 格)
    {
        var t = 脚本.GetType();
        void 设(string 名, object 值) { t.GetField(名).SetValue(脚本, 值); }
        设("bg", 格.bg);
        设("content", 格.content);
        设("image", 格.image);
        设("元素icon", 格.元素icon);
        设("职业icon", 格.职业icon);
        设("name", 格.name);
        设("xx1", 格.星[0]);
        设("xx2", 格.星[1]);
        设("xx3", 格.星[2]);
        设("xx4", 格.星[3]);
        设("xx5", 格.星[4]);
        设("mask", 格.mask);
    }

    #endregion

    #region 弹窗界面

    /// <summary>版式里被窗口脚本引用的节点。</summary>
    class 面板引用
    {
        public RectTransform 面板;
        public Button 关闭;
        public GameObject 关卡列表;
        public TextMeshProUGUI 关卡名;
        public Image 地景;
        public TextMeshProUGUI 掉落数量;
        public TextMeshProUGUI 年数;
        public TextMeshProUGUI 第三行;
        public TextMeshProUGUI 星级;
        public GameObject 英雄派遣;
        public GameObject 掉落;
        public Button 当前收获;
        public Button 寻宝;
        public TextMeshProUGUI 寻宝字;
        public Toggle 重复寻宝;
        public Button 概率;
    }

    static void 重做三个界面()
    {
        var root = PrefabUtility.LoadPrefabContents(主界面路径);
        try
        {
            var 塔脚本 = root.GetComponentInChildren<通天塔窗口>(true);
            if (塔脚本 != null) 搭通天塔(塔脚本);
            else Debug.LogError("MainWindow 里找不到 通天塔窗口 组件");

            var 树脚本 = root.GetComponentInChildren<世界树窗口>(true);
            if (树脚本 != null) 搭世界树(树脚本);
            else Debug.LogError("MainWindow 里找不到 世界树窗口 组件");

            var 海脚本 = root.GetComponentInChildren<血海窗口>(true);
            if (海脚本 != null) 搭血海(海脚本);
            else Debug.LogError("MainWindow 里找不到 血海窗口 组件");

            PrefabUtility.SaveAsPrefabAsset(root, 主界面路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    static void 搭通天塔(通天塔窗口 脚本)
    {
        var r = 搭面板(脚本.transform, "美术终版_通天塔", Key通天塔, new[] { 955, 956, 957 }, Key品质要求, null);
        if (r == null) return;
        脚本.关卡列表GameObj = r.关卡列表;
        脚本.关卡名 = r.关卡名;
        脚本.掉落GameObject = r.掉落;
        脚本.英雄派遣GameObject = r.英雄派遣;
        脚本.掉落数量 = r.掉落数量;
        脚本.年数 = r.年数;
        脚本.品质 = r.第三行;
        脚本.星级 = r.星级;
        脚本.当前收获Button = r.当前收获;
        脚本.寻宝按钮 = r.寻宝;
        脚本.寻宝按钮Text = r.寻宝字;
        脚本.重复寻宝 = r.重复寻宝;
        脚本.概率Button = r.概率;
        脚本.ExitButton = r.关闭;
        脚本.地景 = r.地景;
    }

    static void 搭世界树(世界树窗口 脚本)
    {
        var r = 搭面板(脚本.transform, "美术终版_世界树", Key世界树, new[] { 958, 959, 960 }, Key元素要求,
            取图("圆景", "世界树"));
        if (r == null) return;
        脚本.关卡列表GameObj = r.关卡列表;
        脚本.关卡名 = r.关卡名;
        脚本.掉落GameObject = r.掉落;
        脚本.英雄派遣GameObject = r.英雄派遣;
        脚本.掉落数量 = r.掉落数量;
        脚本.年数 = r.年数;
        脚本.元素 = r.第三行;
        脚本.星级 = r.星级;
        脚本.当前收获Button = r.当前收获;
        脚本.寻宝按钮 = r.寻宝;
        脚本.寻宝按钮Text = r.寻宝字;
        脚本.重复寻宝 = r.重复寻宝;
        脚本.概率Button = r.概率;
        脚本.ExitButton = r.关闭;
        脚本.地景 = r.地景;
    }

    static void 搭血海(血海窗口 脚本)
    {
        var r = 搭面板(脚本.transform, "美术终版_九幽血海", Key九幽血海, new[] { 961, 962, 963 }, Key职业要求,
            取图("圆景", "九幽血海"));
        if (r == null) return;
        脚本.关卡列表GameObj = r.关卡列表;
        脚本.关卡名 = r.关卡名;
        脚本.掉落GameObject = r.掉落;
        脚本.英雄派遣GameObject = r.英雄派遣;
        脚本.掉落数量 = r.掉落数量;
        脚本.年数 = r.年数;
        脚本.职业 = r.第三行;
        脚本.星级 = r.星级;
        脚本.当前收获Button = r.当前收获;
        脚本.寻宝按钮 = r.寻宝;
        脚本.寻宝按钮Text = r.寻宝字;
        脚本.重复寻宝 = r.重复寻宝;
        脚本.概率Button = r.概率;
        脚本.ExitButton = r.关闭;
        脚本.地景 = r.地景;
    }

    /// <summary>建一块 1472×864 的青绿版式面板，返回脚本要挂的节点。</summary>
    static 面板引用 搭面板(Transform 窗口, string 面板名, int Key标题, int[] Keys介绍, int Key第三行, Sprite 固定圆景)
    {
        var 画布 = 窗口.Find("Canvas");
        if (画布 == null) { Debug.LogError(窗口.name + " 下找不到 Canvas"); return null; }

        foreach (var 旧名 in new[] { "bg", "美术终版_通天塔", "美术终版_世界树", "美术终版_九幽血海" })
        {
            var 旧 = 画布.Find(旧名);
            if (旧 != null) Object.DestroyImmediate(旧.gameObject);
        }

        var 面板 = (RectTransform)new GameObject(面板名, typeof(RectTransform)).transform;
        面板.SetParent(画布, false);
        面板.anchorMin = new Vector2(0.5f, 0.5f);
        面板.anchorMax = new Vector2(0.5f, 0.5f);
        面板.pivot = new Vector2(0.5f, 0.5f);
        面板.anchoredPosition = Vector2.zero;
        面板.sizeDelta = new Vector2(1472 * 比例, 864 * 比例);

        var r = new 面板引用 { 面板 = 面板 };

        图("窗底", 面板, "窗口", "绢底_通天", 0, 0, 1472, 864);
        图("题头云纹", 面板, "窗口", "云纹_通天", 0, 0, 1472, 172);
        var 标题 = 文字("标题", 面板, 536, 17, 400, 83, 62, 题头金, TextAlignmentOptions.Center);
        挂多语言(标题, Key标题);
        图("题头侧饰", 面板, "控件", "题头侧饰_6", 408, 52, 657, 12);

        r.关闭 = 按钮("关闭按钮", 面板, 1364, 28, 60, 60);
        图("关闭底", r.关闭.transform, "控件", "关闭底_常态", 3, 3, 54, 54);
        图("关闭叉号", r.关闭.transform, "控件", "关闭叉号", 16, 16, 28, 28);

        r.关卡列表 = 滚动容器("关卡列表", 面板, 56, 143, 336, 619, 23).gameObject;

        图("纵向分隔", 面板, "控件", "纵向分隔_2x697", 419, 105, 2, 697);

        r.关卡名 = 文字("关卡名", 面板, 557, 122, 125, 48, 36, 墨绿, TextAlignmentOptions.Center);

        图("地景绢底", 面板, "控件", "地景绢底", 467, 177, 304, 304);
        var 地景节点 = 节点("关卡地景", 面板, 467, 177, 304, 304);
        var 遮罩图 = 地景节点.gameObject.AddComponent<Image>();
        遮罩图.sprite = 取图("控件", "地景裁切");
        遮罩图.raycastTarget = false;
        var 地景mask = 地景节点.gameObject.AddComponent<Mask>();
        地景mask.showMaskGraphic = false;
        var 关卡图节点 = 节点("Image", 地景节点, 0, 0, 304, 304);
        r.地景 = 关卡图节点.gameObject.AddComponent<Image>();
        r.地景.raycastTarget = false;
        if (固定圆景 != null) r.地景.sprite = 固定圆景;
        图("地景金环", 面板, "控件", "地景金环", 467, 177, 304, 304);

        图("朱印底", 面板, "控件", "朱印底", 488, 398, 32, 52);
        var 印文 = 文字("印文", 面板, 488, 398, 32, 52, 18, 按钮字米, TextAlignmentOptions.Center);
        印文.enableWordWrapping = true;
        挂多语言(印文, Key秘境);

        // 中栏四行属性：掉落数量 / 所需年数 / 第三行（品质·元素·职业）/ 境界要求
        var 行Y = new[] { 534f, 576f, 618f, 660f };
        var 行Key = new[] { Key掉落数量, Key所需年数, Key第三行, Key境界要求 };
        var 值 = new TextMeshProUGUI[4];
        for (int i = 0; i < 4; i++) 值[i] = 属性行(面板, 行Key[i], 行Y[i]);
        r.掉落数量 = 值[0];
        r.年数 = 值[1];
        r.第三行 = 值[2];
        r.星级 = 值[3];

        小标题(面板, Key关卡介绍, "关卡介绍标签", 810, 834, 126, "小标题金线_422x8", 988, 422);
        for (int i = 0; i < 3; i++)
        {
            var t = 文字("介绍" + (i + 1), 面板, 821, 185 + 38 * i, 598, 36, 24.6f, 墨绿,
                TextAlignmentOptions.MidlineLeft);
            挂多语言(t, Keys介绍[i]);
        }

        小标题(面板, Key关卡掉落, "关卡掉落标签", 810, 834, 320, "小标题金线_422x8", 988, 422);
        // 关卡掉落：运行时按配置填 秘境掉落item（101×101，带浮窗）
        var 掉落容器 = 节点("掉落", 面板, 821, 381, 452, 101);
        横排(掉落容器, 16);
        r.掉落 = 掉落容器.gameObject;

        小标题(面板, Key英雄派遣, "英雄派遣标签", 810, 834, 514, "小标题金线_60x8", 988, 60);
        var 派遣说明 = 文字("派遣说明", 面板, 1070, 516, 348, 39, 22, 墨绿, TextAlignmentOptions.MidlineLeft);
        挂多语言(派遣说明, Key派遣说明);

        var 派遣容器 = 节点("英雄派遣", 面板, 821, 581, 452, 101);
        横排(派遣容器, 16);
        r.英雄派遣 = 派遣容器.gameObject;

        图("题头长线_左", 面板, "控件", "题头长线_473x8", 452, 716, 473, 8);
        图镜像("题头长线_右", 面板, "控件", "题头长线_473x8", 947, 716, 473, 8);
        图("金菱_中线", 面板, "控件", "金菱", 928, 712, 16, 16);

        r.当前收获 = 图文按钮("当前收获按钮", 面板, 476, 753, 207, 62, "次按钮_207x62", Key当前收获, 28);

        r.寻宝 = 按钮("寻宝按钮", 面板, 723, 753, 394, 62);
        var 寻宝底 = 图("寻宝底", r.寻宝.transform, "控件", "主按钮_禁用_394x62_灰", 0, 0, 394, 62);
        寻宝底.raycastTarget = false;
        r.寻宝字 = 文字("寻宝按钮Text", r.寻宝.transform, 67, 12, 300, 39, 28, 寻宝时间米,
            TextAlignmentOptions.MidlineLeft);

        r.重复寻宝 = 勾选项("重复寻宝", 面板, 1166, 762, 163, 44, 4, 6);
        var 重复字 = 文字("重复寻宝字", r.重复寻宝.transform, 43, 4, 120, 37, 27, 墨绿, TextAlignmentOptions.MidlineLeft);
        挂多语言(重复字, Key重复寻宝);

        r.概率 = 按钮("概率按钮", 面板, 1360, 764, 40, 40);
        图("规则提示", r.概率.transform, "控件", "规则提示_30x30", 5, 5, 30, 30);

        图("金边与角花", 面板, "窗口", "边框_通天", 0, 0, 1472, 864);

        // 面板排在遮罩之后、三个子弹窗之前
        面板.SetSiblingIndex(1);
        return r;
    }

    /// <summary>中栏一行：金菱 + 标签 + 数值，返回数值 TMP。</summary>
    static TextMeshProUGUI 属性行(Transform 面板, int key, float y)
    {
        图("金菱_" + key, 面板, "控件", "金菱", 469, y, 16, 16);
        var 标签 = 文字("标签_" + key, 面板, 493, y - 10, 115, 30, 26, 墨绿, TextAlignmentOptions.MidlineLeft);
        挂多语言(标签, key);
        return 文字("值_" + key, 面板, 619, y - 14, 214, 44, 27, 数值棕, TextAlignmentOptions.MidlineLeft);
    }

    static void 小标题(Transform 面板, int key, string 名, float 金菱x, float 标题x, float y,
        string 金线贴图, float 金线x, float 金线w)
    {
        图("金菱_" + 名, 面板, "控件", "金菱", 金菱x, y + 13, 16, 16);
        var t = 文字(名, 面板, 标题x, y, 140, 42, 31, 墨绿, TextAlignmentOptions.MidlineLeft);
        挂多语言(t, key);
        图("小标题金线_" + 名, 面板, "控件", 金线贴图, 金线x, y + 17, 金线w, 8);
    }

    #endregion

    #region 关卡掉落格

    /// <summary>101×101 掉落格：八品方格底 + 浮窗，品质由运行时按配置填。</summary>
    static void 重做秘境掉落item()
    {
        var root = new GameObject("秘境掉落item", typeof(RectTransform));
        ((RectTransform)root.transform).sizeDelta = new Vector2(101 * 比例, 101 * 比例);

        var bg节点 = 节点("bg", root.transform, 0, 0, 101, 101);
        var bg图 = bg节点.gameObject.AddComponent<Image>();
        bg图.sprite = 取图("八品/天品", "方格底");
        bg图.raycastTarget = true;

        var comp = root.AddComponent<秘境掉落item>();
        comp.bg = bg图;

        var 浮窗 = bg节点.gameObject.AddComponent<秘境掉落Image>();
        浮窗.秘境掉落item = comp;

        PrefabUtility.SaveAsPrefabAsset(root, 预制体目录 + "秘境掉落item.prefab");
        Object.DestroyImmediate(root);
    }

    #endregion

    #region 对照截图

    [MenuItem("工具/截图通天塔·世界树·九幽血海弹窗")]
    public static void 菜单截图()
    {
        Debug.Log(截图三个弹窗("D:/TFSSS"));
    }

    /// <summary>三张拼装对照截图：逐层只留一个弹窗，列表按美术示意填 6 行。</summary>
    public static string 截图三个弹窗(string 输出目录)
    {
        初始化素材();
        截图单个("通天塔窗口", "美术终版_通天塔", "通天塔关卡item", null, "26_第五层", Key品质要求, "天品",
            "通天塔_拼装对照", 输出目录);
        截图单个("世界树窗口", "美术终版_世界树", "世界树关卡item", "世界树", "世界树", Key元素要求, "木",
            "世界树_拼装对照", 输出目录);
        截图单个("血海窗口", "美术终版_九幽血海", "血海关卡item", "九幽血海", "九幽血海", Key职业要求, "战士",
            "九幽血海_拼装对照", 输出目录);
        return "截图完成";
    }

    static void 截图单个(string 窗口名, string 面板名, string item名, string 列表圆景集, string 大地景,
        int Key第三行, string 第三行值, string 文件名, string 输出目录)
    {
        var 预制体 = AssetDatabase.LoadAssetAtPath<GameObject>(主界面路径);
        var go = Object.Instantiate(预制体);
        GameObject 相机节点 = null;
        try
        {
            Transform 窗口 = null;
            foreach (var t in go.GetComponentsInChildren<Transform>(true))
            {
                if (t.name == 窗口名) { 窗口 = t; break; }
            }
            if (窗口 == null) { Debug.LogError("截图找不到窗口：" + 窗口名); return; }

            // 只留这个弹窗这条链，其余同级全部关掉，背景交给相机清屏色
            var cur = 窗口;
            while (cur != null && cur != go.transform)
            {
                foreach (Transform s in cur.parent)
                {
                    if (s != cur) s.gameObject.SetActive(false);
                }
                cur = cur.parent;
            }
            窗口.gameObject.SetActive(true);

            var 画布 = 窗口.Find("Canvas");
            foreach (Transform c in 画布)
            {
                c.gameObject.SetActive(c.name == "mask" || c.name == 面板名);
            }
            var 面板 = 画布.Find(面板名);
            if (面板 == null) { Debug.LogError("截图找不到面板：" + 面板名); return; }

            // 列表：6 行，第 5 行选中且寻宝中，第 6 行锁定
            var content = 面板.Find("关卡列表/Viewport/Content");
            var 关卡item = AssetDatabase.LoadAssetAtPath<GameObject>(预制体目录 + item名 + ".prefab");
            for (int i = 0; i < 6; i++)
            {
                var item = Object.Instantiate(关卡item, content);
                item.name = item名 + (i + 1);
                bool 选中 = i == 4;
                bool 锁定 = i == 5;
                bool 寻宝中 = i == 0 || i == 3 || i == 4;

                item.transform.Find("bg").GetComponent<Image>().sprite =
                    锁定 ? 取图("控件", "列表_禁用_336x84")
                    : 选中 ? 取图("控件", "列表_选中_336x84")
                    : 取图("控件", "列表_常态_336x84");

                var 遮罩 = (RectTransform)item.transform.Find("圆景遮罩");
                遮罩.anchoredPosition = new Vector2((寻宝中 ? 255f : 12f) * 比例, 遮罩.anchoredPosition.y);
                遮罩.Find("圆景").GetComponent<Image>().sprite = 列表圆景集 == null
                    ? 取图("圆景", 通天塔文件(i + 1))
                    : 取图("圆景", 列表圆景集);
                遮罩.gameObject.SetActive(!(选中 && 寻宝中));

                var 名 = item.transform.Find("关卡名").GetComponent<TextMeshProUGUI>();
                名.text = "第" + 中文数字(i + 1) + "层";
                名.color = 锁定 ? 列表灰 : 列表金;
                名.gameObject.SetActive(!锁定);

                item.transform.Find("寻宝中").gameObject.SetActive(寻宝中);
                item.transform.Find("锁").gameObject.SetActive(锁定);
                var suoText = item.transform.Find("suoText").GetComponent<TextMeshProUGUI>();
                suoText.text = "太乙金仙解锁";
                suoText.gameObject.SetActive(锁定);
                item.transform.Find("当前").gameObject.SetActive(选中);
            }

            // 中栏与底栏按美术示意填一份示例值
            面板.Find("关卡名").GetComponent<TextMeshProUGUI>().text = "第五层";
            面板.Find("关卡地景/Image").GetComponent<Image>().sprite = 取图("圆景", 大地景);
            面板.Find("值_" + Key掉落数量).GetComponent<TextMeshProUGUI>().text = "5";
            面板.Find("值_" + Key所需年数).GetComponent<TextMeshProUGUI>().text = "4";
            面板.Find("值_" + Key第三行).GetComponent<TextMeshProUGUI>().text = 第三行值;
            面板.Find("值_" + Key境界要求).GetComponent<TextMeshProUGUI>().text = "6";
            面板.Find("寻宝按钮/寻宝按钮Text").GetComponent<TextMeshProUGUI>().text = "寻宝中(剩余 94 秒)";

            // 关卡掉落：示意四档品质
            var 掉落容器 = 面板.Find("掉落");
            var 掉落预制体 = AssetDatabase.LoadAssetAtPath<GameObject>(预制体目录 + "秘境掉落item.prefab");
            var 品质表 = new[] { "天品", "宇品", "宙品", "洪品" };
            foreach (var 品质 in 品质表)
            {
                var 格 = Object.Instantiate(掉落预制体, 掉落容器);
                格.name = "掉落_" + 品质;
                格.transform.Find("bg").GetComponent<Image>().sprite = 取图("八品/" + 品质, "方格底");
            }

            var 派遣容器 = 面板.Find("英雄派遣");
            var 派遣item名 = 窗口名 == "通天塔窗口" ? "英雄派遣item"
                : 窗口名 == "世界树窗口" ? "世界树英雄派遣item" : "血海英雄派遣item";
            var 派遣item = AssetDatabase.LoadAssetAtPath<GameObject>(预制体目录 + 派遣item名 + ".prefab");
            for (int i = 0; i < 4; i++)
            {
                var 格 = Object.Instantiate(派遣item, 派遣容器);
                格.name = 派遣item名 + (i + 1);
                格.transform.Find("bg").GetComponent<Image>().sprite = 取图("控件", "空槽_90x90");
                格.transform.Find("content").gameObject.SetActive(false);
                格.transform.Find("mask").gameObject.SetActive(false);
            }

            void 置层(Transform t)
            {
                t.gameObject.layer = 5;
                foreach (Transform c in t) 置层(c);
            }
            置层(go.transform);

            Canvas 根画布 = 画布.GetComponent<Canvas>();
            相机节点 = new GameObject("秘境弹窗截图相机", typeof(Camera));
            var 相机 = 相机节点.GetComponent<Camera>();
            相机.orthographic = true;
            相机.orthographicSize = 5.4f;
            相机.cullingMask = 1 << 5;
            相机.clearFlags = CameraClearFlags.SolidColor;
            相机.backgroundColor = new Color(0.08f, 0.1f, 0.09f, 1);
            相机节点.transform.position = new Vector3(0, 0, -10);
            相机节点.transform.rotation = Quaternion.identity;

            if (根画布 != null)
            {
                根画布.renderMode = RenderMode.ScreenSpaceCamera;
                根画布.worldCamera = 相机;
                根画布.planeDistance = 20;
                var 缩放 = 根画布.GetComponent<CanvasScaler>();
                if (缩放 != null)
                {
                    缩放.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
                    缩放.scaleFactor = 1;
                }
            }

            foreach (var 文本 in go.GetComponentsInChildren<TMP_Text>(true)) 文本.ForceMeshUpdate();
            Canvas.ForceUpdateCanvases();

            var rt = new RenderTexture(1920, 1080, 24);
            相机.targetTexture = rt;
            相机.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0);
            tex.Apply();
            System.IO.File.WriteAllBytes(输出目录 + "/" + 文件名 + ".png", tex.EncodeToPNG());
            RenderTexture.active = null;
            相机.targetTexture = null;
            Object.DestroyImmediate(rt);
            Object.DestroyImmediate(tex);
        }
        finally
        {
            if (相机节点 != null) Object.DestroyImmediate(相机节点);
            Object.DestroyImmediate(go);
        }
    }

    static string 通天塔文件(int 层)
    {
        int i = Mathf.Clamp(层 - 1, 0, 圆景文件.Length - 1);
        return 圆景文件[i];
    }

    static string 中文数字(int n)
    {
        var 表 = new[] { "零", "一", "二", "三", "四", "五", "六", "七", "八", "九", "十" };
        return n >= 0 && n < 表.Length ? 表[n] : n.ToString();
    }

    #endregion
}
