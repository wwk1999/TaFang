using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 按美术终版「关卡弹窗_青绿V03_程序交接」重拼 MainWindow 里的远古遗迹弹窗与符文之地弹窗。
/// 版式参照洞天福地（窗口2）与通天塔（窗口6）：左关卡列表 + 中圆形地景 + 右上三段信息 + 底栏按钮。
/// 美术稿画布 2560×1440，工程 1920×1080，所有坐标/尺寸/字号统一乘 0.75。
/// 同时重建 远古遗迹关卡item / 遗迹掉落Item / 符文之地关卡item / 符文之地掉落Item。
/// 文字一律 TMP + 多语言Tool，不引用美术烘焙字切图。
/// 菜单：工具 / 拼装远古遗迹与符文之地弹窗
/// </summary>
public static class 远古遗迹符文之地拼装
{
    const string 美术根 = "Assets/Art/美术终版/关卡弹窗_青绿V03_程序交接/新增UI/";
    const string 外部按钮根 = "Assets/Art/美术终版/关卡/八景守阵_镇兽柱脚版/图片素材/03_UI/Button/";
    const string 贴图目录 = "Assets/Resources/Sprite/关卡新/";
    const string 字体路径 = "Assets/Art/Font/ttf/演示魁本楷书 SDF.asset";
    const string 提亮材质路径 = "Assets/Shaders/UIBrightness.mat";
    const string 主界面路径 = "Assets/Resources/Prefabs/Window/MainWindow.prefab";

    const string 远古关卡item路径 = "Assets/Resources/Prefabs/Window/远古遗迹/远古遗迹关卡item.prefab";
    const string 远古掉落item路径 = "Assets/Resources/Prefabs/Window/远古遗迹/遗迹掉落Item.prefab";
    const string 符文关卡item路径 = "Assets/Resources/Prefabs/Window/符文之地/符文之地关卡item.prefab";
    const string 符文掉落item路径 = "Assets/Resources/Prefabs/Window/符文之地/符文之地掉落Item.prefab";

    /// <summary>美术 2560×1440 → 工程 1920×1080。</summary>
    const float 比例 = 0.75f;

    // 多语言 key
    const int Key远古遗迹 = 219;
    const int Key符文之地 = 220;
    const int Key遗迹 = 968;
    const int Key符文 = 969;
    const int Key远古遗迹介绍 = 970;
    const int Key符文之地介绍 = 971;
    const int Key重复挑战 = 897;
    const int Key关卡介绍 = 898;
    const int Key关卡敌人 = 899;
    const int Key关卡掉落 = 900;
    const int Key挑战 = 901;
    const int Key神通配置 = 902;
    const int Key掉落概率 = 907;
    const int Key当前 = 908;
    const int Key未解锁 = 758;
    const int Key已获得 = 770;

    /// <summary>旧地点图：两个弹窗没有逐关美术，中部地景沿用旧的地点图标。</summary>
    const string 远古地景图 = "Assets/Art/新界面/地图/北俱芦洲_UI素材包_0917_v01/02_地点图标_1024/远古遗迹_普通.png";
    const string 符文地景图 = "Assets/Art/新界面/地图/北俱芦洲_UI素材包_0917_v01/02_地点图标_1024/符文之地_普通.png";

    static readonly Color32 题头金 = new Color32(255, 243, 214, 255);
    static readonly Color32 墨绿 = new Color32(44, 70, 55, 255);
    static readonly Color32 介绍墨绿 = new Color32(22, 62, 55, 255);
    static readonly Color32 格名米 = new Color32(255, 240, 206, 255);
    static readonly Color32 列表灰 = new Color32(168, 170, 153, 255);

    static TMP_FontAsset 字体;
    static Material 提亮材质;

    static readonly (string 源, string 目录, string 名)[] 切图清单 =
    {
        ("窗口/2_绢底.png", "窗口", "洞天绢底"),
        ("窗口/2_云纹.png", "窗口", "洞天云纹"),
        ("窗口/2_边框.png", "窗口", "洞天边框"),
        ("窗口/6_绢底.png", "窗口", "通天绢底"),
        ("窗口/6_云纹.png", "窗口", "通天云纹"),
        ("窗口/6_边框.png", "窗口", "通天边框"),
        ("独立花饰与分隔线/2_题头侧饰.png", "控件", "洞天题头侧饰"),
        ("独立花饰与分隔线/6_题头侧饰.png", "控件", "通天题头侧饰"),

        ("组件/列表_常态_336x84.png", "控件", "列表_常态_336x84"),
        ("组件/列表_选中_336x84.png", "控件", "列表_选中_336x84"),
        ("组件/列表_禁用_336x84.png", "控件", "列表_禁用_336x84"),
        ("组件/方格名称底_79x30.png", "控件", "方格名称底_79x30"),
        ("组件/主按钮_常态_140x62.png", "控件", "主按钮_140x62"),
        ("组件/次按钮_常态_164x62.png", "控件", "次按钮_164x62"),
        ("组件/次按钮_常态_167x62.png", "控件", "次按钮_167x62"),
        ("组件/纵向分隔_2x697.png", "控件", "纵向分隔_2x697"),
        ("组件/题头长线_473x8.png", "控件", "题头长线_473x8"),
        ("组件/小标题金线_422x8.png", "控件", "小标题金线_422x8"),
        ("组件/金菱_16x16.png", "控件", "金菱"),
        ("组件/勾选框_常态_32x32.png", "控件", "勾选框_常态"),
        ("组件/勾选笔迹_32x32.png", "控件", "勾选笔迹"),
        ("01_通用框/朱印底.png", "控件", "朱印底"),
        ("07_状态/锁定.png", "控件", "锁定"),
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

    [MenuItem("工具/拼装远古遗迹与符文之地弹窗")]
    public static void 生成()
    {
        初始化素材();
        重做远古遗迹关卡item();
        重做符文之地关卡item();
        重做遗迹掉落item();
        重做符文之地掉落item();
        重做远古遗迹界面();
        重做符文之地界面();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("远古遗迹 / 符文之地弹窗拼装完成");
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
            string 目标 = 贴图目录 + 项.目录 + "/" + 项.名 + ".png";
            if (AssetDatabase.LoadAssetAtPath<Texture2D>(目标) != null) continue;
            string 源 = 美术根 + 项.源;
            if (AssetDatabase.LoadAssetAtPath<Texture2D>(源) == null) { Debug.LogError("缺少美术切图：" + 源); continue; }
            确保目录(贴图目录 + 项.目录);
            AssetDatabase.CopyAsset(源, 目标);
        }

        foreach (var 项 in 外部切图清单)
        {
            string 目标 = 贴图目录 + 项.目标目录 + "/" + 项.名 + ".png";
            if (AssetDatabase.LoadAssetAtPath<Texture2D>(目标) != null) continue;
            if (AssetDatabase.LoadAssetAtPath<Texture2D>(项.源) == null) { Debug.LogError("缺少外部切图：" + 项.源); continue; }
            AssetDatabase.CopyAsset(项.源, 目标);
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

    /// <summary>铺满父节点的 Image，父节点尺寸变化时跟着变。</summary>
    static Image 铺满(string 名, Transform 父)
    {
        var go = new GameObject(名, typeof(RectTransform));
        var rt = (RectTransform)go.transform;
        rt.SetParent(父, false);
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        return go.AddComponent<Image>();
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

    static VerticalLayoutGroup 竖排(Transform 父, float 间距)
    {
        var vl = 父.gameObject.AddComponent<VerticalLayoutGroup>();
        vl.spacing = 间距 * 比例;
        vl.childAlignment = TextAnchor.UpperCenter;
        vl.childControlWidth = false;
        vl.childControlHeight = false;
        vl.childForceExpandWidth = false;
        vl.childForceExpandHeight = false;
        return vl;
    }

    static void 关闭按钮(Transform 面板, float x, float y)
    {
        var 关闭 = 按钮("关闭按钮", 面板, x, y, 60, 60);
        图("关闭底", 关闭.transform, "控件", "关闭底_常态", 3, 3, 54, 54);
        图("关闭叉号", 关闭.transform, "控件", "关闭叉号", 16, 16, 28, 28);
    }

    static void 小标题(Transform 面板, int Key, string 文字名, float 金菱x, float 标题x, float 标题y)
    {
        图("金菱_" + 文字名, 面板, "控件", "金菱", 金菱x, 标题y + 13, 16, 16);
        var t = 文字(文字名, 面板, 标题x, 标题y, 140, 42, 31, 墨绿, TextAlignmentOptions.MidlineLeft);
        挂多语言(t, Key);
        图("小标题金线_" + 文字名, 面板, "控件", "小标题金线_422x8", 988, 标题y + 17, 422, 8);
    }

    /// <summary>圆形地景：绢底 + 圆形裁切 + 金环，返回可被替换的 Image。</summary>
    static Image 圆形地景(Transform 面板, float x, float y, float 直径)
    {
        图("地景绢底", 面板, "控件", "地景绢底", x, y, 直径, 直径);

        var 地景 = 节点("关卡地景", 面板, x, y, 直径, 直径);
        var 遮罩 = 地景.gameObject.AddComponent<Image>();
        遮罩.sprite = 取图("控件", "地景裁切");
        遮罩.raycastTarget = false;
        var mask = 地景.gameObject.AddComponent<Mask>();
        mask.showMaskGraphic = false;

        var 内 = 节点("Image", 地景, 0, 0, 直径, 直径);
        var 图image = 内.gameObject.AddComponent<Image>();
        图image.raycastTarget = false;

        图("地景金环", 面板, "控件", "地景金环", x, y, 直径, 直径);
        return 图image;
    }

    #endregion

    #region item 预制体

    /// <summary>列表行共用：三态底 + 关卡名 + 锁定 + 当前朱印。</summary>
    static RectTransform 行列底(string 名, out Image 底图, out Button 按钮组件, out TextMeshProUGUI 关卡名,
        out GameObject 锁, out TextMeshProUGUI 锁字, out Image 当前图)
    {
        var root = new GameObject(名, typeof(RectTransform));
        var rt = (RectTransform)root.transform;
        rt.sizeDelta = new Vector2(336 * 比例, 84 * 比例);

        var bg节点 = 节点("bg", root.transform, 0, 0, 336, 84);
        底图 = bg节点.gameObject.AddComponent<Image>();
        底图.sprite = 取图("控件", "列表_常态_336x84");
        底图.raycastTarget = true;
        按钮组件 = bg节点.gameObject.AddComponent<Button>();
        按钮组件.targetGraphic = 底图;
        按钮组件.transition = Selectable.Transition.None;
        var 提亮 = bg节点.gameObject.AddComponent<UI提亮>();
        提亮.提亮材质 = 提亮材质;

        关卡名 = 文字("关卡名", root.transform, 16, 17, 290, 50, 30, 格名米, TextAlignmentOptions.Center);

        var 锁节点 = 节点("锁", root.transform, 44, 17, 216, 50);
        图("icon", 锁节点, "控件", "锁定", 0, 10, 25, 30);
        锁字 = 文字("suoText", 锁节点, 30, 0, 180, 50, 28, 列表灰, TextAlignmentOptions.MidlineLeft);
        锁 = 锁节点.gameObject;
        锁.SetActive(false);

        var 当前 = 节点("当前", root.transform, 289, 16, 32, 52);
        当前图 = 当前.gameObject.AddComponent<Image>();
        当前图.sprite = 取图("控件", "朱印底");
        当前图.raycastTarget = false;
        var 当前字 = 文字("当前字", 当前, 0, 0, 32, 52, 18, 题头金, TextAlignmentOptions.Center);
        当前字.enableWordWrapping = true;
        挂多语言(当前字, Key当前);
        当前.gameObject.SetActive(false);

        return rt;
    }

    static void 重做远古遗迹关卡item()
    {
        var root = 行列底("远古遗迹关卡item", out _, out var btn, out var 名称, out var 锁, out var 锁字, out var 当前图);
        挂多语言(锁字, Key未解锁);

        // 已获得：通关过的关卡在右上角盖一枚小标签
        var 已获得 = 节点("已获得", root, 236, 27, 79, 30);
        图("名称底", 已获得, "控件", "方格名称底_79x30", 0, 0, 79, 30);
        var 已获得字 = 文字("已获得字", 已获得, 0, 0, 79, 30, 21.5f, 墨绿, TextAlignmentOptions.Center);
        挂多语言(已获得字, Key已获得);
        已获得.gameObject.SetActive(false);

        var comp = root.gameObject.AddComponent<远古遗迹关卡item>();
        comp.关卡名 = 名称;
        comp.当前icon = 当前图;
        comp.bg = btn;
        comp.锁 = 锁;
        comp.已获得 = 已获得.gameObject;

        PrefabUtility.SaveAsPrefabAsset(root.gameObject, 远古关卡item路径);
        Object.DestroyImmediate(root.gameObject);
    }

    static void 重做符文之地关卡item()
    {
        var root = 行列底("符文之地关卡item", out _, out var btn, out var 名称, out var 锁, out var 锁字, out var 当前图);

        var comp = root.gameObject.AddComponent<符文之地关卡item>();
        comp.关卡名 = 名称;
        comp.当前icon = 当前图;
        comp.bg = btn;
        comp.锁 = 锁;
        comp.suoText = 锁字;

        PrefabUtility.SaveAsPrefabAsset(root.gameObject, 符文关卡item路径);
        Object.DestroyImmediate(root.gameObject);
    }

    /// <summary>掉落格：方格底（按品质换色）+ 图标 + 方格名称底 + 名称。</summary>
    static RectTransform 掉落格底(string 名, out Image 底图, out Image 图标图, out TextMeshProUGUI 名称)
    {
        var root = new GameObject(名, typeof(RectTransform));
        var rt = (RectTransform)root.transform;
        rt.sizeDelta = new Vector2(89 * 比例, 89 * 比例);

        底图 = 铺满("bg", root.transform);
        底图.sprite = 取图("八品/黄品", "方格底");
        底图.raycastTarget = true;

        var 图标 = 节点("Image", root.transform, 13, 8, 61, 61);
        图标图 = 图标.gameObject.AddComponent<Image>();
        图标图.sprite = null;
        图标图.preserveAspect = true;
        图标图.raycastTarget = false;

        图("名称底", root.transform, "控件", "方格名称底_79x30", 5, 54, 79, 30);

        名称 = 文字("name", root.transform, 4, 58, 81, 29, 21.5f, 格名米, TextAlignmentOptions.Center);
        名称.enableAutoSizing = true;
        名称.fontSizeMin = 9 * 比例;
        名称.fontSizeMax = 21.5f * 比例;

        return rt;
    }

    static void 重做遗迹掉落item()
    {
        var root = 掉落格底("遗迹掉落Item", out var bg, out var 图标, out var 名称);
        var comp = root.gameObject.AddComponent<遗迹掉落Item>();
        comp.bg = bg;
        comp.image = 图标;
        comp.name = 名称;

        // 悬停显示道具信息浮窗，必须挂在可接收射线的 bg 上
        var 悬停 = bg.gameObject.AddComponent<遗迹掉落ItemImage>();
        悬停.遗迹掉落Item = comp;

        PrefabUtility.SaveAsPrefabAsset(root.gameObject, 远古掉落item路径);
        Object.DestroyImmediate(root.gameObject);
    }

    static void 重做符文之地掉落item()
    {
        var root = 掉落格底("符文之地掉落Item", out var bg, out var 图标, out var 名称);
        var comp = root.gameObject.AddComponent<符文之地掉落Item>();
        comp.bg = bg;
        comp.image = 图标;
        comp.name = 名称;

        var 悬停 = bg.gameObject.AddComponent<符文之地掉落ItemImage>();
        悬停.符文之地掉落Item = comp;

        PrefabUtility.SaveAsPrefabAsset(root.gameObject, 符文掉落item路径);
        Object.DestroyImmediate(root.gameObject);
    }

    #endregion

    #region 界面

    class 界面部件
    {
        public GameObject 关卡列表;
        public TextMeshProUGUI 标题;
        public TextMeshProUGUI 介绍;
        public GameObject 敌人Content;
        public GameObject 掉落Content;
        public Button 挑战按钮;
        public Button 神通按钮;
        public Button 概率按钮;
        public Button 关闭按钮;
        public Toggle 重复挑战;
        public GameObject 丹药Content;
        public GameObject 概率弹窗;
    }

    static void 重做远古遗迹界面()
    {
        var root = PrefabUtility.LoadPrefabContents(主界面路径);
        try
        {
            var 脚本 = root.GetComponentInChildren<远古遗迹窗口>(true);
            if (脚本 == null) { Debug.LogError("MainWindow 里找不到 远古遗迹窗口 组件"); return; }
            var 画布 = 脚本.transform.Find("Canvas");
            if (画布 == null) { Debug.LogError("找不到 远古遗迹窗口/Canvas"); return; }

            var 部件 = 构建界面(画布, "美术终版_远古遗迹", "远古遗迹掉宝概率弹窗",
                Key远古遗迹, Key遗迹, Key远古遗迹介绍, "洞天绢底", "洞天云纹", "洞天边框", "洞天题头侧饰", 377, 718,
                远古地景图, 12, true);

            脚本.神通配置Button = 部件.神通按钮;
            脚本.丹药content = 部件.丹药Content;
            脚本.title = 部件.标题;
            脚本.description = 部件.介绍;
            脚本.敌人Content = 部件.敌人Content;
            脚本.掉落Content = 部件.掉落Content;
            脚本.挑战Button = 部件.挑战按钮;
            脚本.掉落概率Button = 部件.概率按钮;
            脚本.掉落概率弹窗 = 部件.概率弹窗;
            脚本.ExitButton = 部件.关闭按钮;
            脚本.关卡列表GameObject = 部件.关卡列表;
            脚本.重复挑战Toggle = 部件.重复挑战;

            PrefabUtility.SaveAsPrefabAsset(root, 主界面路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    static void 重做符文之地界面()
    {
        var root = PrefabUtility.LoadPrefabContents(主界面路径);
        try
        {
            var 脚本 = root.GetComponentInChildren<符文之地窗口>(true);
            if (脚本 == null) { Debug.LogError("MainWindow 里找不到 符文之地窗口 组件"); return; }
            var 画布 = 脚本.transform.Find("Canvas");
            if (画布 == null) { Debug.LogError("找不到 符文之地窗口/Canvas"); return; }

            var 部件 = 构建界面(画布, "美术终版_符文之地", "符文掉宝概率弹窗",
                Key符文之地, Key符文, Key符文之地介绍, "通天绢底", "通天云纹", "通天边框", "通天题头侧饰", 408, 657,
                符文地景图, 10, false);

            脚本.神通配置Button = 部件.神通按钮;
            脚本.丹药content = 部件.丹药Content;
            脚本.title = 部件.标题;
            脚本.description = 部件.介绍;
            脚本.敌人Content = 部件.敌人Content;
            脚本.掉落Content = 部件.掉落Content;
            脚本.挑战Button = 部件.挑战按钮;
            脚本.掉落Button = 部件.概率按钮;
            脚本.掉落概率GameObject = 部件.概率弹窗;
            脚本.ExitButton = 部件.关闭按钮;
            脚本.关卡列表GameObject = 部件.关卡列表;
            脚本.重复挑战Toggle = 部件.重复挑战;

            PrefabUtility.SaveAsPrefabAsset(root, 主界面路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    /// <summary>按洞天的版式重建一个窗口面板，并把原来的掉宝概率弹窗、介绍文字搬到新面板上。</summary>
    static 界面部件 构建界面(Transform 画布, string 面板名, string 弹窗名, int 题字Key, int 印文Key, int 介绍Key,
        string 绢底, string 云纹, string 边框, string 题头侧饰, float 侧饰x, float 侧饰宽,
        string 地景图路径, int 关卡数, bool 显示提示)
    {
        var 旧界面 = 画布.Find("bg");
        var 弹窗 = 旧界面 != null ? 旧界面.Find(弹窗名) : null;
        string 介绍文字 = 取旧文字(旧界面, "信息区域/关卡介绍/Text (TMP)");
        string 提示文字 = 取旧文字(旧界面, "信息区域/tip");

        var 旧面板 = 画布.Find(面板名);
        if (旧面板 != null) Object.DestroyImmediate(旧面板.gameObject);

        var 面板 = (RectTransform)new GameObject(面板名, typeof(RectTransform)).transform;
        面板.SetParent(画布, false);
        面板.anchorMin = new Vector2(0.5f, 0.5f);
        面板.anchorMax = new Vector2(0.5f, 0.5f);
        面板.pivot = new Vector2(0.5f, 0.5f);
        面板.anchoredPosition = Vector2.zero;
        面板.sizeDelta = new Vector2(1472 * 比例, 864 * 比例);

        var 部件 = new 界面部件();

        图("窗底", 面板, "窗口", 绢底, 0, 0, 1472, 864);
        图("题头云纹", 面板, "窗口", 云纹, 0, 0, 1472, 172);
        var 题字 = 文字("题字", 面板, 584, 17, 304, 83, 62, 题头金, TextAlignmentOptions.Center);
        挂多语言(题字, 题字Key);
        图("题头侧饰", 面板, "控件", 题头侧饰, 侧饰x, 52, 侧饰宽, 12);
        关闭按钮(面板, 1364, 28);
        部件.关闭按钮 = 面板.Find("关闭按钮").GetComponent<Button>();

        // 左侧关卡列表：行数超过可视高度可滚动
        var 列表框 = 节点("关卡列表", 面板, 56, 143, 336, 619);
        var 滚动 = 列表框.gameObject.AddComponent<ScrollRect>();
        var 视口 = 节点("Viewport", 列表框, 0, 0, 336, 619);
        var 视口图 = 视口.gameObject.AddComponent<Image>();
        视口图.color = new Color(0, 0, 0, 0);
        视口图.raycastTarget = true;
        视口.gameObject.AddComponent<RectMask2D>();
        var 内容高 = 关卡数 * 84f + (关卡数 - 1) * 23f;
        var 关卡列表 = 节点("content", 视口, 0, 0, 336, 内容高);
        竖排(关卡列表, 23);
        滚动.content = 关卡列表;
        滚动.viewport = 视口;
        滚动.horizontal = false;
        滚动.vertical = true;
        滚动.movementType = ScrollRect.MovementType.Clamped;
        滚动.scrollSensitivity = 40;
        部件.关卡列表 = 关卡列表.gameObject;

        图("纵向分隔", 面板, "控件", "纵向分隔_2x697", 419, 105, 2, 697);

        // 中栏：关卡名 + 圆形地景 + 朱印 + 战斗丹药
        部件.标题 = 文字("关卡名", 面板, 467, 122, 304, 48, 36, 墨绿, TextAlignmentOptions.Center);

        var 地景 = 圆形地景(面板, 467, 177, 304);
        var 地景图 = AssetDatabase.LoadAssetAtPath<Sprite>(地景图路径);
        if (地景图 == null) Debug.LogError("缺少地景图：" + 地景图路径);
        地景.sprite = 地景图;

        图("朱印底", 面板, "控件", "朱印底", 488, 398, 32, 52);
        var 印文 = 文字("印文", 面板, 488, 398, 32, 52, 18, 题头金, TextAlignmentOptions.Center);
        印文.enableWordWrapping = true;
        挂多语言(印文, 印文Key);

        部件.丹药Content = 节点("丹药content", 面板, 469, 588, 278, 90).gameObject;
        横排(部件.丹药Content.transform, 14);

        // 右栏：关卡介绍 / 关卡敌人 / 关卡掉落
        小标题(面板, Key关卡介绍, "关卡介绍标签", 810, 834, 126);
        部件.介绍 = 文字("description", 面板, 821, 183, 598, 132, 24.6f, 介绍墨绿, TextAlignmentOptions.TopLeft);
        部件.介绍.enableWordWrapping = true;
        部件.介绍.overflowMode = TextOverflowModes.Ellipsis;
        挂多语言(部件.介绍, 介绍Key);
        if (!string.IsNullOrEmpty(介绍文字)) 部件.介绍.text = 介绍文字;

        小标题(面板, Key关卡敌人, "关卡敌人标签", 810, 834, 320);
        部件.敌人Content = 节点("敌人列表", 面板, 821, 381, 547, 101).gameObject;
        横排(部件.敌人Content.transform, 16);

        小标题(面板, Key关卡掉落, "关卡掉落标签", 810, 834, 514);
        部件.掉落Content = 横向滚动(面板, "掉落列表", 821, 581, 547, 101, 16);

        if (显示提示 && !string.IsNullOrEmpty(提示文字))
        {
            var 提示 = 文字("tip", 面板, 821, 684, 547, 30, 22, 介绍墨绿, TextAlignmentOptions.MidlineRight);
            提示.enableWordWrapping = true;
            提示.text = 提示文字;
        }

        // 底栏：长线 + 重复挑战 + 挑战 / 神通配置 / 掉落概率
        图("题头长线_左", 面板, "控件", "题头长线_473x8", 452, 716, 473, 8);
        图("题头长线_右", 面板, "控件", "题头长线_473x8", 947, 716, 473, 8);
        图("金菱_底栏", 面板, "控件", "金菱", 928, 712, 16, 16);

        部件.重复挑战 = 勾选项("重复挑战", 面板, 465, 762, 159, 44, 4, 6);
        var 重复挑战字 = 文字("重复挑战字", 部件.重复挑战.transform, 43, 2, 116, 40, 26, 墨绿, TextAlignmentOptions.MidlineLeft);
        挂多语言(重复挑战字, Key重复挑战);

        部件.挑战按钮 = 图文按钮("挑战按钮", 面板, 730, 753, 140, 62, "主按钮_140x62", Key挑战, 29);
        部件.神通按钮 = 图文按钮("神通配置按钮", 面板, 976, 753, 164, 62, "次按钮_164x62", Key神通配置, 26);
        部件.概率按钮 = 图文按钮("掉落概率按钮", 面板, 1245, 753, 167, 62, "次按钮_167x62", Key掉落概率, 25);

        图("金边与角花", 面板, "窗口", 边框, 0, 0, 1472, 864);

        // 掉宝概率弹窗保留原有内容，挂到 Canvas 上并铺满
        if (弹窗 != null)
        {
            弹窗.SetParent(画布, false);
            var rt = (RectTransform)弹窗;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            部件.概率弹窗 = 弹窗.gameObject;
        }

        if (旧界面 != null) Object.DestroyImmediate(旧界面.gameObject);
        if (画布.childCount > 1) 面板.SetSiblingIndex(1);

        return 部件;
    }

    static string 取旧文字(Transform 旧界面, string 路径)
    {
        if (旧界面 == null) return null;
        var t = 旧界面.Find(路径);
        if (t == null) return null;
        var tmp = t.GetComponent<TMP_Text>();
        return tmp != null ? tmp.text : null;
    }

    /// <summary>底图 + 文字的可点按钮。</summary>
    static Button 图文按钮(string 名, Transform 父, float x, float y, float w, float h, string 贴图名, int key, float 字号)
    {
        var btn = 按钮(名, 父, x, y, w, h);
        var 底 = 图("底", btn.transform, "控件", 贴图名, 0, 0, w, h);
        底.raycastTarget = false;
        var 字 = 文字("字", btn.transform, 0, 0, w, h, 字号, 题头金, TextAlignmentOptions.Center);
        挂多语言(字, key);
        return btn;
    }

    /// <summary>横向滚动视图：透明热区 + RectMask2D 视口 + 自适应宽度的排版组 Content。</summary>
    static GameObject 横向滚动(Transform 父, string 名, float x, float y, float w, float h, float 间距)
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

        var content = 节点("Content", 视口, 0, 0, w, h);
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
        return content.gameObject;
    }

    #endregion
}
