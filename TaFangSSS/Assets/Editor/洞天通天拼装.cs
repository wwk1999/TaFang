using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 按美术终版「关卡弹窗_青绿V03_程序交接」的 layout.json 重拼 MainWindow 里的洞天秘境弹窗（窗口2）与通天塔弹窗（窗口6）。
/// 美术稿画布 2560×1440，工程 1920×1080，所有坐标/尺寸/字号统一乘 0.75。
/// 同时重建两边列表/掉落/派遣用的 item 预制体。
/// 文字一律 TMP + 多语言Tool，不引用美术烘焙字切图。
/// 菜单：工具 / 拼装洞天秘境与通天塔弹窗
/// </summary>
public static class 洞天通天拼装
{
    const string 美术根 = "Assets/Art/美术终版/关卡弹窗_青绿V03_程序交接/新增UI/";
    const string 圆景根 = "Assets/Art/美术终版/关卡弹窗_青绿V03_程序交接/关卡圆景/";
    const string 外部按钮根 = "Assets/Art/美术终版/关卡/八景守阵_镇兽柱脚版/图片素材/03_UI/Button/";
    const string 贴图目录 = "Assets/Resources/Sprite/关卡新/";
    const string 字体路径 = "Assets/Art/Font/ttf/演示魁本楷书 SDF.asset";
    const string 提亮材质路径 = "Assets/Shaders/UIBrightness.mat";
    const string 主界面路径 = "Assets/Resources/Prefabs/Window/MainWindow.prefab";

    const string 洞天关卡item路径 = "Assets/Resources/Prefabs/Window/洞天秘境关卡item.prefab";
    const string 洞天掉落item路径 = "Assets/Resources/Prefabs/Window/洞天掉落Item.prefab";
    const string 通天关卡item路径 = "Assets/Resources/Prefabs/Window/通天塔关卡item.prefab";
    const string 秘境界落item路径 = "Assets/Resources/Prefabs/Window/秘境掉落item.prefab";
    const string 英雄派遣item路径 = "Assets/Resources/Prefabs/Window/英雄派遣item.prefab";

    const float 比例 = 0.75f;

    const int Key洞天秘境 = 904;
    const int Key秘境 = 905;
    const int Key境界要求 = 906;
    const int Key掉落概率 = 907;
    const int Key当前 = 908;
    const int Key通天塔 = 909;
    const int Key寻宝中 = 910;
    const int Key英雄派遣 = 911;
    const int Key掉落数量 = 912;
    const int Key所需年数 = 913;
    const int Key品质要求 = 914;
    const int Key当前收获 = 915;
    const int Key重复寻宝 = 916;
    const int Key派遣说明 = 917;
    const int Key关卡介绍 = 898;
    const int Key关卡敌人 = 899;
    const int Key关卡掉落 = 900;
    const int Key挑战 = 901;
    const int Key神通配置 = 902;
    const int Key重复挑战 = 897;

    static readonly Color32 题头金 = new Color32(255, 243, 214, 255);
    static readonly Color32 墨绿 = new Color32(44, 70, 55, 255);
    static readonly Color32 介绍墨绿 = new Color32(22, 62, 55, 255);
    static readonly Color32 数值棕 = new Color32(152, 87, 23, 255);
    static readonly Color32 格名米 = new Color32(255, 240, 206, 255);
    static readonly Color32 列表灰 = new Color32(168, 170, 153, 255);
    static readonly Color32 寻宝时间米 = new Color32(219, 213, 188, 255);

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
        ("组件/翻页底_常态_58x52.png", "控件", "翻页底_常态_58x52"),
        ("组件/详情底_119x52.png", "控件", "详情底_119x52"),
        ("组件/空槽_90x90.png", "控件", "空槽_90x90"),
        ("组件/方格名称底_91x34.png", "控件", "方格名称底_91x34"),
        ("组件/主按钮_常态_140x62.png", "控件", "主按钮_140x62"),
        ("组件/次按钮_常态_164x62.png", "控件", "次按钮_164x62"),
        ("组件/次按钮_常态_167x62.png", "控件", "次按钮_167x62"),
        ("组件/次按钮_常态_207x62.png", "控件", "次按钮_207x62"),
        ("组件/主按钮_禁用_394x62_灰.png", "控件", "主按钮_禁用_394x62_灰"),
        ("组件/规则提示_30x30.png", "控件", "规则提示_30x30"),
        ("组件/纵向分隔_2x697.png", "控件", "纵向分隔_2x697"),
        ("组件/题头长线_473x8.png", "控件", "题头长线_473x8"),
        ("组件/小标题金线_422x8.png", "控件", "小标题金线_422x8"),
        ("组件/小标题金线_60x8.png", "控件", "小标题金线_60x8"),
        ("组件/金菱_16x16.png", "控件", "金菱"),
        ("组件/勾选框_常态_32x32.png", "控件", "勾选框_常态"),
        ("组件/勾选笔迹_32x32.png", "控件", "勾选笔迹"),
        ("01_通用框/朱印底.png", "控件", "朱印底"),
        ("02_控件/左箭头.png", "控件", "左箭头"),
        ("02_控件/右箭头.png", "控件", "右箭头"),
        ("07_状态/锁定.png", "控件", "锁定"),
        ("07_状态/方格禁用.png", "控件", "方格禁用"),
        ("05_关卡/寻宝状态签.png", "控件", "寻宝状态签"),
        ("05_关卡/地景绢底.png", "控件", "地景绢底"),
        ("05_关卡/地景裁切.png", "控件", "地景裁切"),
        ("05_关卡/地景金环.png", "控件", "地景金环"),
    };

    static readonly (string 源, string 目标目录, string 名)[] 外部切图清单 =
    {
        (外部按钮根 + "button_normal.png", "控件", "关闭底_常态"),
        (外部按钮根 + "button_hover.png", "控件", "关闭底_预选"),
        (外部按钮根 + "button_press.png", "控件", "关闭底_按下"),
        (外部按钮根 + "icon_close.png", "控件", "关闭叉号"),
    };

    static readonly string[] 圆景文件 =
    {
        "15_秘境一", "16_秘境二", "17_秘境三", "18_金仙境", "19_秘境五", "20_秘境六", "21_秘境七",
        "22_第一层", "23_第二层", "24_第三层", "25_第四层", "26_第五层", "27_第六层",
    };

    [MenuItem("工具/拼装洞天秘境与通天塔弹窗")]
    public static void 生成()
    {
        初始化素材();
        重做洞天关卡item();
        重做洞天掉落item();
        重做通天关卡item();
        重做秘境界落item();
        重做英雄派遣item();
        重做洞天秘境界面();
        重做通天塔界面();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("洞天秘境 / 通天塔弹窗拼装完成");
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
            string 源 = 美术根 + 项.源;
            if (AssetDatabase.LoadAssetAtPath<Texture2D>(目标) != null) continue;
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

        foreach (var 名 in 圆景文件)
        {
            string 目标 = 贴图目录 + "圆景/" + 名 + ".png";
            if (AssetDatabase.LoadAssetAtPath<Texture2D>(目标) != null) continue;
            AssetDatabase.CopyAsset(圆景根 + 名 + ".png", 目标);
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

    /// <summary>带底图的按钮：底图铺满，字居中。</summary>
    static Button 图按钮(string 名, Transform 父, float x, float y, float w, float h, string 贴图名)
    {
        var rt = 节点(名, 父, x, y, w, h);
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = 取图("控件", 贴图名);
        img.raycastTarget = true;

        var btn = rt.gameObject.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.transition = Selectable.Transition.None;

        var 提亮 = rt.gameObject.AddComponent<UI提亮>();
        提亮.提亮材质 = 提亮材质;
        return btn;
    }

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

    /// <summary>圆形地景：绢底 + 圆形裁切 + 金环，返回可被脚本赋图的 Image。</summary>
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

    static void 关闭按钮(Transform 面板, float x, float y)
    {
        var 关闭 = 按钮("关闭按钮", 面板, x, y, 60, 60);
        图("关闭底", 关闭.transform, "控件", "关闭底_常态", 3, 3, 54, 54);
        图("关闭叉号", 关闭.transform, "控件", "关闭叉号", 16, 16, 28, 28);
    }

    static void 小标题(Transform 面板, int Key, string 文字名, float 金菱x, float 标题x, float 标题y, string 金线贴图, float 金线x, float 金线w)
    {
        图("金菱_" + 文字名, 面板, "控件", "金菱", 金菱x, 标题y + 13, 16, 16);
        var t = 文字(文字名, 面板, 标题x, 标题y, 140, 42, 31, 墨绿, TextAlignmentOptions.MidlineLeft);
        挂多语言(t, Key);
        图("小标题金线_" + 文字名, 面板, "控件", 金线贴图, 金线x, 标题y + 17, 金线w, 8);
    }

    #endregion

    #region item 预制体

    static void 重做洞天关卡item()
    {
        var root = new GameObject("洞天秘境关卡item", typeof(RectTransform));
        var rt = (RectTransform)root.transform;
        rt.sizeDelta = new Vector2(336 * 比例, 84 * 比例);

        var bg节点 = 节点("bg", root.transform, 0, 0, 336, 84);
        var bg图 = bg节点.gameObject.AddComponent<Image>();
        bg图.sprite = 取图("控件", "列表_禁用_336x84");
        bg图.raycastTarget = true;
        var btn = bg节点.gameObject.AddComponent<Button>();
        btn.targetGraphic = bg图;
        btn.transition = Selectable.Transition.None;
        var 提亮 = bg节点.gameObject.AddComponent<UI提亮>();
        提亮.提亮材质 = 提亮材质;

        var 圆景 = 贴图("圆景", root.transform, 取图("圆景", "15_秘境一"), 11, 10, 64, 64);
        圆景.preserveAspect = true;

        var 名称 = 文字("关卡名", root.transform, 70, 17, 230, 50, 30, 列表灰, TextAlignmentOptions.Center);

        var 锁定 = 贴图("锁定", root.transform, 取图("控件", "锁定"), 81, 26, 25, 30);

        var 当前 = 节点("当前", root.transform, 289, 16, 32, 52);
        var 当前图 = 当前.gameObject.AddComponent<Image>();
        当前图.sprite = 取图("控件", "朱印底");
        当前图.raycastTarget = false;
        var 当前字 = 文字("当前字", 当前, 0, 0, 32, 52, 18, 题头金, TextAlignmentOptions.Center);
        当前字.enableWordWrapping = true;
        挂多语言(当前字, Key当前);

        var comp = root.AddComponent<洞天秘境关卡item>();
        comp.suo = 锁定.gameObject;
        comp.bg = btn;
        comp.当前icon = 当前图;
        comp.关卡名 = 名称;
        comp.圆景 = 圆景;

        PrefabUtility.SaveAsPrefabAsset(root, 洞天关卡item路径);
        Object.DestroyImmediate(root);
    }

    static void 重做洞天掉落item()
    {
        var root = new GameObject("洞天掉落Item", typeof(RectTransform));
        var rt = (RectTransform)root.transform;
        rt.sizeDelta = new Vector2(101 * 比例, 101 * 比例);

        var bg = 图("bg", root.transform, "八品/地品", "方格底", 0, 0, 101, 101);

        var 图标 = 节点("image", root.transform, 11, 11, 80, 80);
        var icon图 = 图标.gameObject.AddComponent<Image>();
        icon图.preserveAspect = true;
        icon图.raycastTarget = false;

        var comp = root.AddComponent<洞天掉落Item>();
        comp.bg = bg;
        comp.image = icon图;

        PrefabUtility.SaveAsPrefabAsset(root, 洞天掉落item路径);
        Object.DestroyImmediate(root);
    }

    static void 重做通天关卡item()
    {
        var root = new GameObject("通天塔关卡item", typeof(RectTransform));
        var rt = (RectTransform)root.transform;
        rt.sizeDelta = new Vector2(336 * 比例, 84 * 比例);

        var bg节点 = 节点("bg", root.transform, 0, 0, 336, 84);
        var bg图 = bg节点.gameObject.AddComponent<Image>();
        bg图.sprite = 取图("控件", "列表_常态_336x84");
        bg图.raycastTarget = true;
        var btn = bg节点.gameObject.AddComponent<Button>();
        btn.targetGraphic = bg图;
        btn.transition = Selectable.Transition.None;
        var 提亮 = bg节点.gameObject.AddComponent<UI提亮>();
        提亮.提亮材质 = 提亮材质;

        var 圆景 = 贴图("圆景", root.transform, 取图("圆景", "22_第一层"), 12, 11, 62, 62);
        圆景.preserveAspect = true;

        var 寻宝中 = 节点("寻宝中", root.transform, 7, 25, 86, 35);
        var 签图 = 寻宝中.gameObject.AddComponent<Image>();
        签图.sprite = 取图("控件", "寻宝状态签");
        签图.raycastTarget = false;
        var 寻宝字 = 文字("寻宝中字", 寻宝中, 7, 2, 72, 30, 21, 题头金, TextAlignmentOptions.Center);
        挂多语言(寻宝字, Key寻宝中);

        var 名称 = 文字("关卡名", root.transform, 49, 17, 238, 50, 30, 格名米, TextAlignmentOptions.Center);

        var 锁定 = 贴图("锁定", root.transform, 取图("控件", "锁定"), 52, 26, 25, 30);
        var 锁文字 = 文字("suoText", root.transform, 64, 17, 238, 50, 30, 列表灰, TextAlignmentOptions.Center);

        var 当前 = 节点("当前", root.transform, 289, 16, 32, 52);
        var 当前图 = 当前.gameObject.AddComponent<Image>();
        当前图.sprite = 取图("控件", "朱印底");
        当前图.raycastTarget = false;
        var 当前字 = 文字("当前字", 当前, 0, 0, 32, 52, 18, 题头金, TextAlignmentOptions.Center);
        当前字.enableWordWrapping = true;
        挂多语言(当前字, Key当前);

        var comp = root.AddComponent<通天塔关卡item>();
        comp.关卡名 = 名称;
        comp.当前icon = 当前图;
        comp.bg = btn;
        comp.锁 = 锁定.gameObject;
        comp.suoText = 锁文字;
        comp.寻宝中 = 寻宝中.gameObject;
        comp.圆景 = 圆景;

        PrefabUtility.SaveAsPrefabAsset(root, 通天关卡item路径);
        Object.DestroyImmediate(root);
    }

    static void 重做秘境界落item()
    {
        var root = new GameObject("秘境掉落item", typeof(RectTransform));
        var rt = (RectTransform)root.transform;
        rt.sizeDelta = new Vector2(101 * 比例, 101 * 比例);

        var bg = 图("bg", root.transform, "八品/地品", "方格底", 0, 0, 101, 101);

        var comp = root.AddComponent<秘境掉落item>();
        comp.bg = bg;

        PrefabUtility.SaveAsPrefabAsset(root, 秘境界落item路径);
        Object.DestroyImmediate(root);
    }

    static void 重做英雄派遣item()
    {
        var root = new GameObject("英雄派遣item", typeof(RectTransform));
        var rt = (RectTransform)root.transform;
        rt.sizeDelta = new Vector2(101 * 比例, 101 * 比例);

        var bg节点 = 节点("bg", root.transform, 0, 0, 101, 101);
        var bg图 = bg节点.gameObject.AddComponent<Image>();
        bg图.sprite = 取图("八品/宙品", "方格底");
        bg图.raycastTarget = true;
        var btn = bg节点.gameObject.AddComponent<Button>();
        btn.targetGraphic = bg图;
        btn.transition = Selectable.Transition.None;
        var 提亮 = bg节点.gameObject.AddComponent<UI提亮>();
        提亮.提亮材质 = 提亮材质;

        var content = 节点("content", root.transform, 0, 0, 101, 101);

        var 立绘 = 贴图("image", content, null, 16, 9, 69, 69);
        立绘.preserveAspect = true;

        图("名称底", content, "控件", "方格名称底_91x34", 5, 62, 91, 34);
        var 名称 = 文字("name", content, 4, 69, 93, 29, 21.5f, 格名米, TextAlignmentOptions.Center);
        名称.enableAutoSizing = true;
        名称.fontSizeMin = 9 * 比例;
        名称.fontSizeMax = 21.5f * 比例;

        var 元素 = 贴图("元素icon", content, null, 4, 4, 26, 26);
        元素.preserveAspect = true;
        var 职业 = 贴图("职业icon", content, null, 34, 4, 26, 26);
        职业.preserveAspect = true;

        var 星 = new Image[5];
        for (int i = 0; i < 5; i++) 星[i] = 贴图("xx" + (i + 1), content, null, 46 + i * 11, 32, 11, 11);

        var mask节点 = 节点("mask", root.transform, 0, 0, 101, 101);
        var mask图 = mask节点.gameObject.AddComponent<Image>();
        mask图.color = new Color(0f, 0f, 0f, 0.45f);
        mask图.raycastTarget = false;
        mask节点.gameObject.SetActive(false);

        var comp = root.AddComponent<英雄派遣item>();
        comp.元素icon = 元素;
        comp.职业icon = 职业;
        comp.name = 名称;
        comp.xx1 = 星[0];
        comp.xx2 = 星[1];
        comp.xx3 = 星[2];
        comp.xx4 = 星[3];
        comp.xx5 = 星[4];
        comp.image = 立绘;
        comp.bg = btn;
        comp.content = content.gameObject;
        comp.mask = mask节点.gameObject;

        PrefabUtility.SaveAsPrefabAsset(root, 英雄派遣item路径);
        Object.DestroyImmediate(root);
    }

    #endregion

    #region 洞天秘境界面

    static void 重做洞天秘境界面()
    {
        var root = PrefabUtility.LoadPrefabContents(主界面路径);
        try
        {
            var 脚本 = root.GetComponentInChildren<洞天秘境窗口>(true);
            if (脚本 == null) { Debug.LogError("MainWindow 里找不到 洞天秘境窗口 组件"); return; }
            var 画布 = 脚本.transform.Find("Canvas");
            if (画布 == null) { Debug.LogError("找不到 洞天秘境窗口/Canvas"); return; }

            var 旧界面 = 画布.Find("bg");
            if (旧界面 != null) Object.DestroyImmediate(旧界面.gameObject);
            var 旧面板 = 画布.Find("美术终版_洞天秘境");
            if (旧面板 != null) Object.DestroyImmediate(旧面板.gameObject);

            var 面板 = (RectTransform)new GameObject("美术终版_洞天秘境", typeof(RectTransform)).transform;
            面板.SetParent(画布, false);
            面板.anchorMin = new Vector2(0.5f, 0.5f);
            面板.anchorMax = new Vector2(0.5f, 0.5f);
            面板.pivot = new Vector2(0.5f, 0.5f);
            面板.anchoredPosition = Vector2.zero;
            面板.sizeDelta = new Vector2(1472 * 比例, 864 * 比例);

            图("窗底", 面板, "窗口", "洞天绢底", 0, 0, 1472, 864);
            图("题头云纹", 面板, "窗口", "洞天云纹", 0, 0, 1472, 172);
            var 题字 = 文字("洞天秘境", 面板, 584, 17, 304, 83, 62, 题头金, TextAlignmentOptions.Center);
            挂多语言(题字, Key洞天秘境);
            图("题头侧饰", 面板, "控件", "洞天题头侧饰", 377, 52, 718, 12);
            关闭按钮(面板, 1364, 28);

            // 左侧关卡列表：7 行刚好占满
            var 关卡列表 = 节点("关卡列表", 面板, 56, 128, 336, 648);
            竖排(关卡列表, 10);

            图("纵向分隔", 面板, "控件", "纵向分隔_2x697", 419, 105, 2, 697);

            var 关卡名 = 文字("关卡名", 面板, 467, 122, 304, 48, 36, 墨绿, TextAlignmentOptions.Center);

            var 地景 = 圆形地景(面板, 467, 177, 304);

            图("朱印底", 面板, "控件", "朱印底", 488, 398, 32, 52);
            var 印文 = 文字("印文", 面板, 488, 398, 32, 52, 18, 题头金, TextAlignmentOptions.Center);
            印文.enableWordWrapping = true;
            挂多语言(印文, Key秘境);

            图("金菱_境界", 面板, "控件", "金菱", 477, 532, 16, 16);
            var 境界标签 = 文字("境界要求标签", 面板, 501, 522, 115, 36, 26, 墨绿, TextAlignmentOptions.MidlineLeft);
            挂多语言(境界标签, Key境界要求);
            var 境界值 = 文字("境界要求", 面板, 627, 518, 214, 44, 27, 数值棕, TextAlignmentOptions.MidlineLeft);

            var 丹药Content = 节点("丹药content", 面板, 469, 588, 278, 90);
            横排(丹药Content, 14);

            小标题(面板, Key关卡介绍, "关卡介绍标签", 810, 834, 126, "小标题金线_422x8", 988, 422);
            var 介绍 = 文字("description", 面板, 821, 183, 598, 120, 24.6f, 介绍墨绿, TextAlignmentOptions.TopLeft);
            介绍.enableWordWrapping = true;
            介绍.overflowMode = TextOverflowModes.Ellipsis;

            小标题(面板, Key关卡敌人, "关卡敌人标签", 810, 834, 320, "小标题金线_422x8", 988, 422);
            var 敌人Content = 节点("敌人列表", 面板, 821, 381, 452, 101);
            横排(敌人Content, 16);

            小标题(面板, Key关卡掉落, "关卡掉落标签", 810, 834, 514, "小标题金线_422x8", 988, 422);
            var 掉落Content = 节点("掉落列表", 面板, 821, 581, 452, 101);
            横排(掉落Content, 16);

            图("题头长线_左", 面板, "控件", "题头长线_473x8", 452, 716, 473, 8);
            图("题头长线_右", 面板, "控件", "题头长线_473x8", 947, 716, 473, 8);
            图("金菱_底栏", 面板, "控件", "金菱", 928, 712, 16, 16);

            var 重复挑战 = 勾选项("重复挑战", 面板, 465, 762, 159, 44, 4, 6);
            var 重复挑战字 = 文字("重复挑战字", 重复挑战.transform, 43, 2, 116, 40, 26, 墨绿, TextAlignmentOptions.MidlineLeft);
            挂多语言(重复挑战字, Key重复挑战);

            var 左翻页 = 图按钮("左翻页", 面板, 640, 758, 58, 52, "翻页底_常态_58x52");
            图("左箭头", 左翻页.transform, "控件", "左箭头", 17, 9, 24, 34);

            图("详情底", 面板, "控件", "详情底_119x52", 708, 758, 119, 52);
            var 难度 = 文字("难度", 面板, 708, 758, 119, 52, 26, 数值棕, TextAlignmentOptions.Center);

            var 右翻页 = 图按钮("右翻页", 面板, 837, 758, 58, 52, "翻页底_常态_58x52");
            图("右箭头", 右翻页.transform, "控件", "右箭头", 14, 9, 24, 34);

            var 挑战按钮 = 图按钮("挑战按钮", 面板, 910, 753, 140, 62, "主按钮_140x62");
            var 挑战字 = 文字("挑战字", 挑战按钮.transform, 0, 0, 140, 62, 29, 题头金, TextAlignmentOptions.Center);
            挂多语言(挑战字, Key挑战);

            var 神通按钮 = 图按钮("神通配置按钮", 面板, 1065, 753, 164, 62, "次按钮_164x62");
            var 神通字 = 文字("神通配置字", 神通按钮.transform, 0, 0, 164, 62, 26, 题头金, TextAlignmentOptions.Center);
            挂多语言(神通字, Key神通配置);

            var 概率按钮 = 图按钮("掉落概率按钮", 面板, 1245, 753, 167, 62, "次按钮_167x62");
            var 概率字 = 文字("掉落概率字", 概率按钮.transform, 0, 0, 167, 62, 25, 题头金, TextAlignmentOptions.Center);
            挂多语言(概率字, Key掉落概率);

            图("金边与角花", 面板, "窗口", "洞天边框", 0, 0, 1472, 864);

            脚本.神通配置Button = 神通按钮;
            脚本.丹药content = 丹药Content.gameObject;
            脚本.exitButton = 面板.Find("关闭按钮").gameObject.GetComponent<Button>();
            脚本.掉落概率Button = 概率按钮;
            脚本.关卡列表 = 关卡列表.gameObject;
            脚本.关卡名 = 关卡名;
            脚本.敌人列表 = 敌人Content.gameObject;
            脚本.掉落列表 = 掉落Content.gameObject;
            脚本.境界要求 = 境界值;
            脚本.left = 左翻页;
            脚本.right = 右翻页;
            脚本.难度 = 难度;
            脚本.挑战按钮 = 挑战按钮;
            脚本.重复挑战 = 重复挑战;
            脚本.地景 = 地景;

            if (画布.childCount > 1) 面板.SetSiblingIndex(1);
            PrefabUtility.SaveAsPrefabAsset(root, 主界面路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    #endregion

    #region 通天塔界面

    static void 重做通天塔界面()
    {
        var root = PrefabUtility.LoadPrefabContents(主界面路径);
        try
        {
            var 脚本 = root.GetComponentInChildren<通天塔窗口>(true);
            if (脚本 == null) { Debug.LogError("MainWindow 里找不到 通天塔窗口 组件"); return; }
            var 画布 = 脚本.transform.Find("Canvas");
            if (画布 == null) { Debug.LogError("找不到 通天塔窗口/Canvas"); return; }

            var 旧界面 = 画布.Find("bg");
            Transform 派遣弹窗 = null, 收获弹窗 = null, 概率弹窗 = null;
            if (旧界面 != null)
            {
                派遣弹窗 = 旧界面.Find("通天塔英雄派遣弹窗");
                收获弹窗 = 旧界面.Find("通天塔当前收获弹窗");
                概率弹窗 = 旧界面.Find("通天塔概率弹窗");
                foreach (var t in new[] { 派遣弹窗, 收获弹窗, 概率弹窗 })
                {
                    if (t == null) continue;
                    t.SetParent(画布, false);
                    var rt = (RectTransform)t;
                    rt.anchorMin = Vector2.zero;
                    rt.anchorMax = Vector2.one;
                    rt.offsetMin = Vector2.zero;
                    rt.offsetMax = Vector2.zero;
                }
                Object.DestroyImmediate(旧界面.gameObject);
            }
            if (派遣弹窗 != null) 脚本.通天塔英雄派遣弹窗 = 派遣弹窗.GetComponent<通天塔英雄派遣弹窗>();
            if (收获弹窗 != null) 脚本.通天塔当前收获弹窗 = 收获弹窗.GetComponent<通天塔当前收获弹窗>();
            if (概率弹窗 != null) 脚本.通天塔概率弹窗 = 概率弹窗.GetComponent<通天塔概率弹窗>();

            var 旧面板 = 画布.Find("美术终版_通天塔");
            if (旧面板 != null) Object.DestroyImmediate(旧面板.gameObject);

            var 面板 = (RectTransform)new GameObject("美术终版_通天塔", typeof(RectTransform)).transform;
            面板.SetParent(画布, false);
            面板.anchorMin = new Vector2(0.5f, 0.5f);
            面板.anchorMax = new Vector2(0.5f, 0.5f);
            面板.pivot = new Vector2(0.5f, 0.5f);
            面板.anchoredPosition = Vector2.zero;
            面板.sizeDelta = new Vector2(1472 * 比例, 864 * 比例);

            图("窗底", 面板, "窗口", "通天绢底", 0, 0, 1472, 864);
            图("题头云纹", 面板, "窗口", "通天云纹", 0, 0, 1472, 172);
            var 题字 = 文字("通天塔", 面板, 615, 17, 243, 83, 62, 题头金, TextAlignmentOptions.Center);
            挂多语言(题字, Key通天塔);
            图("题头侧饰", 面板, "控件", "通天题头侧饰", 408, 52, 657, 12);
            关闭按钮(面板, 1364, 28);

            // 左侧关卡列表：10 层要能滚动
            var 列表框 = 节点("关卡列表", 面板, 56, 143, 336, 619);
            var 滚动 = 列表框.gameObject.AddComponent<ScrollRect>();
            var 视口 = 节点("Viewport", 列表框, 0, 0, 336, 619);
            var 视口图 = 视口.gameObject.AddComponent<Image>();
            视口图.color = new Color(0, 0, 0, 0);
            视口图.raycastTarget = true;
            视口.gameObject.AddComponent<RectMask2D>();
            var 关卡列表 = 节点("content", 视口, 0, 0, 336, 1047);
            竖排(关卡列表, 23);
            滚动.content = 关卡列表;
            滚动.viewport = 视口;
            滚动.horizontal = false;
            滚动.vertical = true;
            滚动.movementType = ScrollRect.MovementType.Clamped;
            滚动.scrollSensitivity = 40;

            图("纵向分隔", 面板, "控件", "纵向分隔_2x697", 419, 105, 2, 697);

            var 关卡名 = 文字("关卡名", 面板, 467, 122, 304, 48, 36, 墨绿, TextAlignmentOptions.Center);
            var 地景 = 圆形地景(面板, 467, 177, 304);

            图("朱印底", 面板, "控件", "朱印底", 488, 398, 32, 52);
            var 印文 = 文字("印文", 面板, 488, 398, 32, 52, 18, 题头金, TextAlignmentOptions.Center);
            印文.enableWordWrapping = true;
            挂多语言(印文, Key秘境);

            var 掉落数量值 = 属性行(面板, Key掉落数量, 534);
            var 年数值 = 属性行(面板, Key所需年数, 576);
            var 品质值 = 属性行(面板, Key品质要求, 618);
            var 星级值 = 属性行(面板, Key境界要求, 660);

            小标题(面板, Key关卡介绍, "关卡介绍标签", 810, 834, 126, "小标题金线_422x8", 988, 422);
            var 介绍 = 文字("description", 面板, 821, 183, 598, 120, 24.6f, 介绍墨绿, TextAlignmentOptions.TopLeft);
            介绍.enableWordWrapping = true;
            介绍.overflowMode = TextOverflowModes.Ellipsis;

            小标题(面板, Key关卡敌人, "关卡敌人标签", 810, 834, 320, "小标题金线_422x8", 988, 422);
            未知敌人(面板, 821, 381, "天品", new Color32(241, 217, 255, 255));
            未知敌人(面板, 938, 381, "宇品", new Color32(255, 224, 160, 255));
            未知敌人(面板, 1055, 381, "宙品", new Color32(255, 212, 221, 255));
            未知敌人(面板, 1172, 381, "洪品", new Color32(255, 205, 158, 255));

            小标题(面板, Key英雄派遣, "英雄派遣标签", 810, 834, 514, "小标题金线_60x8", 988, 60);
            var 派遣说明 = 文字("派遣说明", 面板, 1070, 516, 348, 39, 22, 介绍墨绿, TextAlignmentOptions.MidlineLeft);
            挂多语言(派遣说明, Key派遣说明);

            var 派遣Content = 节点("英雄派遣", 面板, 821, 581, 452, 101);
            横排(派遣Content, 16);

            // 掉落列表：新稿不展示，保留节点供运行时填充
            var 掉落Content = 节点("掉落", 面板, 821, 581, 452, 101);
            横排(掉落Content, 16);
            掉落Content.gameObject.SetActive(false);

            图("题头长线_左", 面板, "控件", "题头长线_473x8", 452, 716, 473, 8);
            图("题头长线_右", 面板, "控件", "题头长线_473x8", 947, 716, 473, 8);
            图("金菱_底栏", 面板, "控件", "金菱", 928, 712, 16, 16);

            var 当前收获按钮 = 图按钮("当前收获按钮", 面板, 476, 753, 207, 62, "次按钮_207x62");
            var 当前收获字 = 文字("当前收获字", 当前收获按钮.transform, 0, 0, 207, 62, 28, 题头金, TextAlignmentOptions.Center);
            挂多语言(当前收获字, Key当前收获);

            var 寻宝按钮 = 图按钮("寻宝按钮", 面板, 723, 753, 394, 62, "主按钮_禁用_394x62_灰");
            var 寻宝字 = 文字("寻宝按钮Text", 寻宝按钮.transform, 67, 12, 300, 39, 28, 寻宝时间米, TextAlignmentOptions.MidlineLeft);

            var 重复寻宝 = 勾选项("重复寻宝", 面板, 1166, 762, 163, 44, 4, 6);
            var 重复寻宝字 = 文字("重复寻宝字", 重复寻宝.transform, 43, 2, 120, 40, 27, 墨绿, TextAlignmentOptions.MidlineLeft);
            挂多语言(重复寻宝字, Key重复寻宝);

            var 概率按钮 = 按钮("概率按钮", 面板, 1360, 764, 40, 40);
            图("规则提示", 概率按钮.transform, "控件", "规则提示_30x30", 5, 5, 30, 30);

            图("金边与角花", 面板, "窗口", "通天边框", 0, 0, 1472, 864);

            脚本.关卡列表GameObj = 关卡列表.gameObject;
            脚本.关卡名 = 关卡名;
            脚本.掉落GameObject = 掉落Content.gameObject;
            脚本.英雄派遣GameObject = 派遣Content.gameObject;
            脚本.掉落数量 = 掉落数量值;
            脚本.年数 = 年数值;
            脚本.品质 = 品质值;
            脚本.星级 = 星级值;
            脚本.当前收获Button = 当前收获按钮;
            脚本.寻宝按钮 = 寻宝按钮;
            脚本.寻宝按钮Text = 寻宝字;
            脚本.重复寻宝 = 重复寻宝;
            脚本.概率Button = 概率按钮;
            脚本.ExitButton = 面板.Find("关闭按钮").GetComponent<Button>();
            脚本.地景 = 地景;

            if (画布.childCount > 1) 面板.SetSiblingIndex(1);
            PrefabUtility.SaveAsPrefabAsset(root, 主界面路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    /// <summary>通天塔左侧 金菱 + 标签 + 数值 一行，返回数值 TMP。</summary>
    static TextMeshProUGUI 属性行(Transform 面板, int Key, float y)
    {
        图("金菱_" + Key, 面板, "控件", "金菱", 469, y + 6, 16, 16);
        var 标签 = 文字("标签_" + Key, 面板, 493, y - 4, 115, 36, 26, 墨绿, TextAlignmentOptions.MidlineLeft);
        挂多语言(标签, Key);
        return 文字("值_" + Key, 面板, 619, y - 8, 214, 44, 27, 数值棕, TextAlignmentOptions.MidlineLeft);
    }

    static void 未知敌人(Transform 面板, float x, float y, string 品质, Color32 字色)
    {
        图("问底_" + 品质, 面板, "八品/" + 品质, "方格底", x, y, 101, 101);
        var t = 文字("未知敌人_" + 品质, 面板, x + 6, y + 6, 89, 89, 68, 字色, TextAlignmentOptions.Center);
        t.text = "?";
    }

    #endregion
}
