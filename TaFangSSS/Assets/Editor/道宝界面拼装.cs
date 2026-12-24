using Config;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 按美术终版「任务城墙道宝_UI拆分合集/程序交接/layout.json」窗口 12 的坐标，1:1 拼装道宝界面，
/// 以及道宝item / 道宝分组item / 道宝羁绊item 三个条目预制体（道宝没有详情弹窗，点格子不弹窗）。
/// 内容区 5 个品质纵向滚动；所有按钮类节点统一挂 UI提亮。
/// 菜单：工具 / 拼装道宝界面
/// </summary>
public static class 道宝界面拼装
{
    const string 贴图目录 = "Assets/Resources/Sprite/道宝新/";
    const string 品质框目录 = "Assets/Resources/Sprite/道宝新/品质框/";
    const string 字体路径 = "Assets/Art/Font/ttf/演示魁本楷书 SDF.asset";
    const string 提亮材质路径 = "Assets/Shaders/UIBrightness.mat";
    const string 预制体目录 = "Assets/Resources/Prefabs/Window/";
    const string 界面路径 = "Assets/Resources/Prefabs/Window/道宝界面.prefab";

    static readonly Color32 墨色 = new Color32(25, 47, 42, 255);
    static readonly Color32 印红 = new Color32(154, 52, 38, 255);
    static readonly Color32 正文 = new Color32(44, 57, 50, 255);
    static readonly Color32 标金 = new Color32(122, 92, 42, 255);
    static readonly Color32 侧栏金 = new Color32(244, 237, 216, 255);
    static readonly Color32 按钮深字 = new Color32(58, 42, 18, 255);
    static readonly Color32 激活绿 = new Color32(92, 148, 76, 255);

    static TMP_FontAsset 字体;
    static Material 提亮;

    [MenuItem("工具/拼装道宝界面")]
    public static void 生成()
    {
        AssetDatabase.Refresh();
        设置贴图导入();

        字体 = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(字体路径);
        提亮 = AssetDatabase.LoadAssetAtPath<Material>(提亮材质路径);
        if (字体 == null) Debug.LogError("找不到 TMP 字体：" + 字体路径);
        if (提亮 == null) Debug.LogError("找不到提亮材质：" + 提亮材质路径);

        生成道宝item();
        生成分组item();
        生成羁绊item();
        生成界面();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("道宝界面拼装完成");
    }

    #region 基础节点

    static string 中文(int key)
    {
        return 多语言Config.多语言配置[key].简体中文;
    }

    static Sprite 取图(string 名)
    {
        var s = AssetDatabase.LoadAssetAtPath<Sprite>(贴图目录 + 名 + ".png");
        if (s == null) Debug.LogError("缺少切图：" + 名);
        return s;
    }

    static Sprite 取品质框(string 品质名)
    {
        var s = AssetDatabase.LoadAssetAtPath<Sprite>(品质框目录 + 品质名 + ".png");
        if (s == null) Debug.LogError("缺少品质框：" + 品质名);
        return s;
    }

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
        return rt;
    }

    static RectTransform 图(string 名, Transform 父, string 贴图名, float x, float y, float w, float h, bool 可点击 = false)
    {
        return 贴图(名, 父, 取图(贴图名), x, y, w, h, 可点击);
    }

    static RectTransform 贴图(string 名, Transform 父, Sprite sprite, float x, float y, float w, float h, bool 可点击 = false)
    {
        var rt = 节点(名, 父, x, y, w, h);
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.raycastTarget = 可点击;
        return rt;
    }

    static RectTransform 空图(string 名, Transform 父, float x, float y, float w, float h)
    {
        var rt = 节点(名, 父, x, y, w, h);
        var img = rt.gameObject.AddComponent<Image>();
        img.color = Color.white;
        img.raycastTarget = false;
        return rt;
    }

    static TextMeshProUGUI 文字(string 名, Transform 父, float x, float y, float w, float h, float 字号, Color 色,
        TextAlignmentOptions 对齐 = TextAlignmentOptions.Left, bool 换行 = false)
    {
        var rt = 节点(名, 父, x, y, w, h);
        var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        t.font = 字体;
        t.fontSize = 字号;
        t.color = 色;
        t.alignment = 对齐;
        t.enableWordWrapping = 换行;
        t.overflowMode = TextOverflowModes.Overflow;
        t.raycastTarget = false;
        t.text = "";
        return t;
    }

    static void 挂多语言(TextMeshProUGUI t, int key)
    {
        t.text = 中文(key);
        var tool = t.gameObject.AddComponent<多语言Tool>();
        tool.多语言Key = key;
        tool.text = t;
    }

    /// <summary>透明热区 + 提亮，可见底图由子节点提供。</summary>
    static Button 按钮(string 名, Transform 父, float x, float y, float w, float h)
    {
        var rt = 节点(名, 父, x, y, w, h);
        var img = rt.gameObject.AddComponent<Image>();
        img.color = new Color(1, 1, 1, 0);
        img.raycastTarget = true;
        var btn = rt.gameObject.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.transition = Selectable.Transition.None;
        var 亮 = rt.gameObject.AddComponent<UI提亮>();
        亮.提亮材质 = 提亮;
        return btn;
    }

    static void 设置贴图导入()
    {
        foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Resources/Sprite/道宝新" }))
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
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
    }

    #endregion

    #region 道宝item

    static void 生成道宝item()
    {
        var root = new GameObject("道宝item", typeof(RectTransform));
        var rt = (RectTransform)root.transform;
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1);
        rt.sizeDelta = new Vector2(136, 170);

        // 根节点做整格热区，同时挂提亮，子级的品质框/图标/文字都会跟着变亮
        var 热区图 = root.AddComponent<Image>();
        热区图.color = new Color(1, 1, 1, 0);
        热区图.raycastTarget = true;
        var btn = root.AddComponent<Button>();
        btn.targetGraphic = 热区图;
        btn.transition = Selectable.Transition.None;
        var 亮 = root.AddComponent<UI提亮>();
        亮.提亮材质 = 提亮;

        var 品质框 = 贴图("品质框", root.transform, 取品质框("8_荒品"), 0, 0, 136, 136);
        var icon = 空图("图标", root.transform, 19, 17, 98, 98);
        var 等级墨底 = 图("等级墨底", root.transform, "V04_0108_等级墨底_76x28", 9, 8, 76, 28);
        var level = 文字("等级", root.transform, 9, 11, 76, 24, 18, 侧栏金, TextAlignmentOptions.Center);

        var 未解锁 = 节点("未解锁", root.transform, 0, 0, 136, 136);
        图("未解锁遮罩", 未解锁, "V05_0168_品质框_未解锁遮罩_138x138", 0, 0, 136, 136);
        图("锁图标", 未解锁, "V04_0095_图标_未解锁_27x36", 55, 31, 27, 36);
        var 未解锁字 = 文字("字_未解锁", 未解锁, 40, 79, 57, 20, 17, 侧栏金, TextAlignmentOptions.Center);
        挂多语言(未解锁字, 758);

        var 名称 = 文字("名称", root.transform, 20, 141, 97, 29, 21, 墨色, TextAlignmentOptions.Center);

        var comp = root.AddComponent<道宝item>();
        comp.品质框 = 品质框.GetComponent<Image>();
        comp.icon = icon.GetComponent<Image>();
        comp.等级墨底 = 等级墨底.gameObject;
        comp.level = level;
        comp.name = 名称;
        comp.未解锁 = 未解锁.gameObject;
        comp.bg = btn;

        PrefabUtility.SaveAsPrefabAsset(root, 预制体目录 + "道宝item.prefab");
        Object.DestroyImmediate(root);
    }

    #endregion

    #region 道宝分组item

    static void 生成分组item()
    {
        var root = new GameObject("道宝分组item", typeof(RectTransform));
        var rt = (RectTransform)root.transform;
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1);
        rt.sizeDelta = new Vector2(1207, 282);

        var 竖排 = root.AddComponent<VerticalLayoutGroup>();
        竖排.childAlignment = TextAnchor.UpperLeft;
        竖排.spacing = 0;
        竖排.childControlWidth = false;
        竖排.childControlHeight = false;
        竖排.childForceExpandWidth = false;
        竖排.childForceExpandHeight = false;

        var 标题行 = 节点("标题行", root.transform, 0, 0, 1207, 62);
        图("菱形标题线_左", 标题行, "V04_0010_菱形标题线_左_14x15", 11, 8, 14, 15);
        var title = 文字("标题", 标题行, 36, 0, 300, 30, 24, 墨色);
        图("菱形标题线_右", 标题行, "V04_0091_菱形标题线_右_883x1", 181, 15, 883, 1);
        var 已解锁字 = 文字("字_已解锁", 标题行, 1085, 4, 60, 21, 17, 标金);
        挂多语言(已解锁字, 761);
        var 已解锁计数 = 文字("已解锁计数", 标题行, 1141, 2, 70, 27, 20, 正文, TextAlignmentOptions.Right);

        var 格位 = 节点("格位Content", root.transform, 0, 62, 1207, 170);
        var 布局 = 格位.gameObject.AddComponent<GridLayoutGroup>();
        布局.cellSize = new Vector2(136, 170);
        布局.spacing = new Vector2(17, 24);
        布局.startCorner = GridLayoutGroup.Corner.UpperLeft;
        布局.startAxis = GridLayoutGroup.Axis.Horizontal;
        布局.childAlignment = TextAnchor.UpperLeft;
        布局.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        布局.constraintCount = 8;

        var comp = root.AddComponent<道宝分组item>();
        comp.title = title;
        comp.已解锁计数 = 已解锁计数;
        comp.content = 格位.gameObject;
        comp.格位布局 = 布局;

        PrefabUtility.SaveAsPrefabAsset(root, 预制体目录 + "道宝分组item.prefab");
        Object.DestroyImmediate(root);
    }

    #endregion

    #region 道宝羁绊item

    static void 生成羁绊item()
    {
        var root = new GameObject("道宝羁绊item", typeof(RectTransform));
        var rt = (RectTransform)root.transform;
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1);
        rt.sizeDelta = new Vector2(477, 115);

        var 热区图 = root.AddComponent<Image>();
        热区图.color = new Color(1, 1, 1, 0);
        热区图.raycastTarget = true;
        var btn = root.AddComponent<Button>();
        btn.targetGraphic = 热区图;
        btn.transition = Selectable.Transition.None;
        var 亮 = root.AddComponent<UI提亮>();
        亮.提亮材质 = 提亮;

        图("列表分隔线", root.transform, "V04_0159_列表分隔线_477x1", 0, 0, 477, 1);
        图("卡底", root.transform, "V04_0160_羁绊卡底_常态_477x114", 0, 1, 477, 114);
        图("圆形格位", root.transform, "V04_0161_圆形格位_81x79", 16, 17, 81, 79);
        var icon = 空图("图标", root.transform, 21, 21, 72, 72);
        var 名称 = 文字("名称", root.transform, 118, 23, 180, 32, 24, 侧栏金);
        var level = 文字("等级", root.transform, 340, 27, 110, 24, 19, 侧栏金, TextAlignmentOptions.Right);
        var 效果 = 文字("效果", root.transform, 118, 64, 300, 26, 18, 侧栏金);
        图("箭头_进入", root.transform, "V04_0166_箭头_进入_11x18", 447, 48, 11, 18);

        var comp = root.AddComponent<道宝羁绊item>();
        comp.icon = icon.GetComponent<Image>();
        comp.name = 名称;
        comp.level = level;
        comp.效果 = 效果;
        comp.bg = btn;

        PrefabUtility.SaveAsPrefabAsset(root, 预制体目录 + "道宝羁绊item.prefab");
        Object.DestroyImmediate(root);
    }

    #endregion

    #region 羁绊弹窗

    /// <summary>筛选按钮：常态/选中两张底图互斥，文字 + 计数。</summary>
    static Button 筛选按钮(Transform 父, string 名, float x, float y, float w, int 字Key,
        out GameObject 选中底, out GameObject 常态底, out TextMeshProUGUI 字, out TextMeshProUGUI 数量)
    {
        var btn = 按钮(名, 父, x, y, w, 46);
        常态底 = 图("底_常态", btn.transform, "V04_0335_筛选按钮_常态_171x46", 0, 0, w, 46).gameObject;
        选中底 = 图("底_选中", btn.transform, "V04_0338_筛选按钮_选中_171x46", 0, 0, w, 46).gameObject;
        选中底.SetActive(false);

        字 = 文字("字", btn.transform, 40, 12, w - 88, 24, 21, 侧栏金, TextAlignmentOptions.Center);
        挂多语言(字, 字Key);
        数量 = 文字("数量", btn.transform, w - 46, 11, 40, 26, 20, 侧栏金, TextAlignmentOptions.Left);
        return btn;
    }

    static GameObject 生成羁绊弹窗(Transform 父)
    {
        var 弹窗 = 节点("羁绊弹窗", 父, 203, 96, 1515, 889);

        // 透明遮罩：挡住弹窗以外的点击
        var 遮罩图 = 空图("遮罩", 弹窗, -203, -96, 1920, 1080).GetComponent<Image>();
        遮罩图.color = new Color(0, 0, 0, 0);
        遮罩图.raycastTarget = true;

        图("弹窗底板与金色外框", 弹窗, "V04_0237_弹窗底板与金色外框_1512x886", 1, 1, 1512, 886);

        var 顶栏 = 图("弹窗顶栏", 弹窗, "V04_0238_弹窗顶栏_1494x72", 10, 10, 1494, 72);
        图("标题金菱", 顶栏, "V04_0239_标题金菱_30x30", 28, 21, 30, 30);
        var 标题 = 文字("字_羁绊", 顶栏, 79, 18, 71, 38, 32, 侧栏金, TextAlignmentOptions.Center);
        挂多语言(标题, 327);

        var 关闭按钮 = 按钮("关闭按钮", 弹窗, 1435, 23, 45, 45);
        图("图标_关闭", 关闭按钮.transform, "V04_0199_图标_关闭_34x34", 6, 6, 34, 34);

        // 左侧：侧栏 + 三分筛
        图("羁绊侧栏山水", 弹窗, "V04_0241_羁绊侧栏山水_574x796", 10, 82, 574, 796);

        var 全部按钮 = 筛选按钮(弹窗, "筛选按钮_全部", 32, 104, 171, 729,
            out var 全部选中底, out var 全部常态底, out var 全部字, out var 全部数量);
        var 已激活按钮 = 筛选按钮(弹窗, "筛选按钮_已激活", 210, 104, 172, 765,
            out var 已激活选中底, out var 已激活常态底, out var 已激活字, out var 已激活数量);
        var 未激活按钮 = 筛选按钮(弹窗, "筛选按钮_未激活", 389, 104, 171, 766,
            out var 未激活选中底, out var 未激活常态底, out var 未激活字, out var 未激活数量);

        // 左侧：羁绊列表（滚动）
        var 滚动 = 节点("羁绊列表滚动", 弹窗, 32, 166, 528, 686);
        var 列表sr = 滚动.gameObject.AddComponent<ScrollRect>();
        var 视口 = 节点("Viewport", 滚动, 0, 0, 528, 686);
        视口.gameObject.AddComponent<RectMask2D>();
        var 视口图 = 视口.gameObject.AddComponent<Image>();
        视口图.color = new Color(1, 1, 1, 0);
        var 列表内容 = 节点("内容Content", 视口, 0, 0, 528, 86);
        var 列表布局 = 列表内容.gameObject.AddComponent<VerticalLayoutGroup>();
        列表布局.childAlignment = TextAnchor.UpperLeft;
        列表布局.spacing = 0;
        列表布局.childControlWidth = false;
        列表布局.childControlHeight = false;
        列表布局.childForceExpandWidth = false;
        列表布局.childForceExpandHeight = false;
        var 列表适配 = 列表内容.gameObject.AddComponent<ContentSizeFitter>();
        列表适配.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        列表适配.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        列表sr.viewport = 视口;
        列表sr.content = 列表内容;
        列表sr.horizontal = false;
        列表sr.vertical = true;
        列表sr.movementType = ScrollRect.MovementType.Clamped;
        列表sr.inertia = true;
        列表sr.scrollSensitivity = 40;

        // 运行时实例化的模板（隐藏）
        var 模板 = 节点("模板", 弹窗, 0, 0, 0, 0);
        模板.gameObject.SetActive(false);

        var 卡片根 = 按钮("道宝羁绊卡片", 模板, 0, 0, 528, 86);
        var 卡片常态底 = 图("底_常态", 卡片根.transform, "V04_0259_羁绊卡底_常态_528x86", 0, 0, 528, 86).gameObject;
        var 卡片选中底 = 图("底_选中", 卡片根.transform, "V04_0251_羁绊卡底_选中_528x86", 0, 0, 528, 86).gameObject;
        卡片选中底.SetActive(false);
        图("圆形格位", 卡片根.transform, "V04_0252_圆形格位_64x64", 17, 11, 64, 64);
        var 卡片图标 = 空图("图标", 卡片根.transform, 20, 14, 58, 58);
        var 卡片名称 = 文字("名称", 卡片根.transform, 97, 11, 128, 31, 26, 侧栏金);
        var 卡片等级 = 文字("等级或成员", 卡片根.transform, 225, 14, 110, 24, 20, 侧栏金, TextAlignmentOptions.Right);
        var 卡片效果 = 文字("效果", 卡片根.transform, 97, 48, 300, 26, 20, 侧栏金);

        var 卡片已激活组 = 节点("已激活组", 卡片根.transform, 420, 32, 100, 22);
        图("图标_已激活", 卡片已激活组, "V04_0257_图标_已激活_22x22", 0, 0, 22, 22);
        var 卡片已激活字 = 文字("字_已激活", 卡片已激活组, 32, 2, 54, 18, 17, 激活绿);
        挂多语言(卡片已激活字, 765);

        var 卡片未激活组 = 节点("未激活组", 卡片根.transform, 420, 32, 100, 22);
        图("图标_未激活", 卡片未激活组, "V04_0284_图标_未激活_16x19", 3, 0, 16, 19);
        var 卡片未激活字 = 文字("字_未激活", 卡片未激活组, 31, 0, 56, 20, 17, 侧栏金);
        挂多语言(卡片未激活字, 766);
        卡片未激活组.gameObject.SetActive(false);

        var 卡片组件 = 卡片根.gameObject.AddComponent<道宝羁绊卡片>();
        卡片组件.选中底 = 卡片选中底;
        卡片组件.常态底 = 卡片常态底;
        卡片组件.icon = 卡片图标.GetComponent<Image>();
        卡片组件.name = 卡片名称;
        卡片组件.等级或成员 = 卡片等级;
        卡片组件.效果 = 卡片效果;
        卡片组件.已激活组 = 卡片已激活组.gameObject;
        卡片组件.未激活组 = 卡片未激活组.gameObject;
        卡片组件.未激活字 = 卡片未激活字;
        卡片组件.bg = 卡片根;

        var 成员根 = 节点("道宝羁绊成员卡", 模板, 0, 0, 205, 240);
        var 成员品质框 = 空图("品质框", 成员根, 2, 2, 126, 126);
        图("金色外描边", 成员根, "V04_0317_金色外描边_130x130", 0, 0, 130, 130);
        var 成员图标 = 空图("图标", 成员根, 19, 17, 92, 92);
        var 成员名称 = 文字("名称", 成员根, 5, 137, 120, 29, 22, 墨色, TextAlignmentOptions.Center);
        var 成员等级 = 文字("等级", 成员根, 31, 174, 69, 26, 18, 正文, TextAlignmentOptions.Center);
        var 最低等级组 = 节点("最低等级组", 成员根, 14, 209, 102, 28);
        图("标签底", 最低等级组, "V04_0321_最低等级标签底_102x28", 0, 0, 102, 28);
        var 最低等级字 = 文字("字_最低等级", 最低等级组, 13, 4, 75, 19, 15, 按钮深字, TextAlignmentOptions.Center);
        挂多语言(最低等级字, 771);
        var 连接菱形 = 图("连接菱形", 成员根, "V04_0323_成员连接菱形_69x12", 134, 59, 69, 12).gameObject;

        var 成员卡组件 = 成员根.gameObject.AddComponent<道宝羁绊成员卡>();
        成员卡组件.品质框 = 成员品质框.GetComponent<Image>();
        成员卡组件.icon = 成员图标.GetComponent<Image>();
        成员卡组件.name = 成员名称;
        成员卡组件.level = 成员等级;
        成员卡组件.最低等级组 = 最低等级组.gameObject;
        成员卡组件.连接菱形 = 连接菱形;

        // 右侧：宣纸底板 + 山水 + 羁绊详情
        图("宣纸底板", 弹窗, "V04_0295_宣纸底板_920x796", 584, 82, 920, 796);
        图("山水与底纹", 弹窗, "V04_0296_山水与底纹_920x796", 584, 82, 920, 796);

        图("羁绊圆形格位", 弹窗, "V04_0297_羁绊圆形格位_174x174", 636, 118, 174, 174);
        var 详情图标 = 空图("详情图标", 弹窗, 664, 143, 118, 118);
        图("水墨圆环", 弹窗, "V04_0298_水墨圆环_刻度_172x172", 637, 116, 172, 172);

        var 详情名称 = 文字("详情名称", 弹窗, 843, 136, 200, 53, 40, 墨色);
        var 详情已激活组 = 节点("已激活组", 弹窗, 1050, 151, 120, 22);
        图("图标_已激活", 详情已激活组, "V04_0257_图标_已激活_22x22", 0, 0, 22, 22);
        var 详情已激活字 = 文字("字_已激活", 详情已激活组, 32, 2, 54, 18, 17, 激活绿);
        挂多语言(详情已激活字, 765);
        var 详情未激活组 = 节点("未激活组", 弹窗, 1050, 151, 120, 22);
        图("图标_未激活", 详情未激活组, "V04_0284_图标_未激活_16x19", 3, 0, 16, 19);
        var 详情未激活字 = 文字("字_未激活", 详情未激活组, 31, 0, 56, 20, 17, 墨色);
        挂多语言(详情未激活字, 766);
        详情未激活组.gameObject.SetActive(false);

        var 详情介绍 = 文字("详情介绍", 弹窗, 843, 201, 340, 66, 22, 正文, TextAlignmentOptions.TopLeft, true);

        // 属性栏：羁绊等级 / 每级效果 / 当前加成
        图("属性栏底板", 弹窗, "V04_0304_属性栏底板_818x114", 635, 322, 818, 114);
        图("属性分隔线_左", 弹窗, "V04_0305_属性分隔线_1x70", 877, 344, 1, 70);
        图("属性分隔线_右", 弹窗, "V04_0305_属性分隔线_1x70", 1209, 344, 1, 70);

        var 字_羁绊等级 = 文字("字_羁绊等级", 弹窗, 690, 346, 132, 23, 20, 标金, TextAlignmentOptions.Center);
        挂多语言(字_羁绊等级, 333);
        var 详情等级 = 文字("详情等级", 弹窗, 690, 376, 132, 38, 28, 墨色, TextAlignmentOptions.Center);

        var 字_每级效果 = 文字("字_每级效果", 弹窗, 979, 347, 128, 23, 20, 标金, TextAlignmentOptions.Center);
        挂多语言(字_每级效果, 768);
        var 详情属性名 = 文字("详情属性名", 弹窗, 950, 384, 130, 30, 18, 墨色, TextAlignmentOptions.Left);
        var 详情每级数值 = 文字("详情每级数值", 弹窗, 1072, 382, 90, 30, 22, 墨色, TextAlignmentOptions.Left);

        var 字_当前加成 = 文字("字_当前加成", 弹窗, 1241, 347, 180, 21, 20, 标金, TextAlignmentOptions.Center);
        挂多语言(字_当前加成, 769);
        var 详情当前加成 = 文字("详情当前加成", 弹窗, 1241, 376, 180, 40, 30, 墨色, TextAlignmentOptions.Center);

        // 羁绊成员
        图("菱形标题线_左", 弹窗, "V04_0010_菱形标题线_左_14x15", 645, 484, 14, 15);
        var 字_羁绊成员 = 文字("字_羁绊成员", 弹窗, 671, 477, 110, 28, 24, 墨色);
        挂多语言(字_羁绊成员, 335);
        图("菱形标题线_右", 弹窗, "V04_0314_菱形标题线_右_224x1", 799, 491, 224, 1);

        var 字_已获得 = 文字("字_已获得", 弹窗, 1320, 481, 62, 21, 18, 标金, TextAlignmentOptions.Left);
        挂多语言(字_已获得, 770);
        var 已获得数量 = 文字("已获得数量", 弹窗, 1388, 477, 66, 26, 20, 墨色, TextAlignmentOptions.Left);

        var 成员Content = 节点("成员Content", 弹窗, 672, 532, 745, 240);

        图("分隔边线", 弹窗, "V04_0333_分隔边线_818x1", 635, 800, 818, 1);
        图("菱形装饰", 弹窗, "V04_0215_菱形装饰_18x18", 868, 826, 18, 18);
        var 等级说明 = 文字("字_等级说明", 弹窗, 898, 824, 340, 22, 16, 标金, TextAlignmentOptions.Center);
        挂多语言(等级说明, 772);

        var 组件 = 弹窗.gameObject.AddComponent<道宝羁绊弹窗>();
        组件.关闭按钮 = 关闭按钮;
        组件.全部按钮 = 全部按钮;
        组件.已激活按钮 = 已激活按钮;
        组件.未激活按钮 = 未激活按钮;
        组件.全部选中底 = 全部选中底;
        组件.全部常态底 = 全部常态底;
        组件.已激活选中底 = 已激活选中底;
        组件.已激活常态底 = 已激活常态底;
        组件.未激活选中底 = 未激活选中底;
        组件.未激活常态底 = 未激活常态底;
        组件.全部数量 = 全部数量;
        组件.已激活数量 = 已激活数量;
        组件.未激活数量 = 未激活数量;
        组件.全部字 = 全部字;
        组件.已激活字 = 已激活字;
        组件.未激活字 = 未激活字;
        组件.列表Content = 列表内容.gameObject;
        组件.卡片模板 = 卡片根.gameObject;
        组件.详情图标 = 详情图标.GetComponent<Image>();
        组件.详情名称 = 详情名称;
        组件.详情已激活组 = 详情已激活组.gameObject;
        组件.详情未激活组 = 详情未激活组.gameObject;
        组件.详情介绍 = 详情介绍;
        组件.详情等级 = 详情等级;
        组件.详情属性名 = 详情属性名;
        组件.详情每级数值 = 详情每级数值;
        组件.详情当前加成 = 详情当前加成;
        组件.已获得数量 = 已获得数量;
        组件.成员Content = 成员Content.gameObject;
        组件.成员模板 = 成员根.gameObject;

        return 弹窗.gameObject;
    }

    #endregion

    #region 道宝界面

    static void 生成界面()
    {
        // 旧预制体里的说明面板先取出来，重构后原样挂回，逻辑不断
        var 旧详情面板 = 复制旧节点("详情窗口 (1)");

        var root = new GameObject("道宝界面");
        var canvasGo = new GameObject("Canvas", typeof(RectTransform));
        canvasGo.transform.SetParent(root.transform, false);
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 4;
        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0;
        canvasGo.AddComponent<GraphicRaycaster>();
        var canvasRt = (RectTransform)canvasGo.transform;
        canvasRt.anchorMin = Vector2.zero;
        canvasRt.anchorMax = Vector2.zero;
        canvasRt.pivot = Vector2.zero;
        canvasRt.sizeDelta = Vector2.zero;

        var 界面 = 节点("界面", canvasGo.transform, 0, 0, 1920, 1080);

        // 顶层分区：每个分区都是全屏容器，子节点坐标可直接沿用美术稿
        var 背景区 = 节点("背景", 界面, 0, 0, 1920, 1080);
        var 道宝区 = 节点("道宝区", 界面, 0, 0, 1920, 1080);
        var 侧栏区 = 节点("羁绊侧栏", 界面, 0, 0, 1920, 1080);
        var 标题栏区 = 节点("标题栏", 界面, 0, 0, 1920, 1080);
        var 边框区 = 节点("边框装饰", 界面, 0, 0, 1920, 1080);
        var 弹窗区 = 节点("弹窗层", 界面, 0, 0, 1920, 1080);

        // 01 底板
        图("全屏底色", 背景区, "V04_0001_全屏底色_1920x1080", 0, 0, 1920, 1080);
        图("底部分隔线", 背景区, "V04_0002_底部分隔线_1890x1", 15, 1064, 1890, 1);
        图("道宝山水底", 背景区, "V04_0089_道宝山水底_1329x982", 15, 82, 1329, 982);
        图("羁绊侧栏山水", 背景区, "V04_0150_羁绊侧栏山水_579x982", 1326, 82, 579, 982);

        // 02 道宝内容（5 个品质纵向滚动）
        var 滚动 = 节点("道宝滚动", 道宝区, 15, 82, 1329, 982);
        var sr = 滚动.gameObject.AddComponent<ScrollRect>();
        var 视口 = 节点("Viewport", 滚动, 0, 0, 1329, 982);
        视口.gameObject.AddComponent<RectMask2D>();
        var 视口图 = 视口.gameObject.AddComponent<Image>();
        视口图.color = new Color(1, 1, 1, 0);
        var 内容 = 节点("内容Content", 视口, 0, 0, 1329, 282);
        var 内容布局 = 内容.gameObject.AddComponent<VerticalLayoutGroup>();
        内容布局.childAlignment = TextAnchor.UpperLeft;
        内容布局.spacing = 78;
        内容布局.padding = new RectOffset(60, 62, 50, 40);
        内容布局.childControlWidth = false;
        内容布局.childControlHeight = false;
        内容布局.childForceExpandWidth = false;
        内容布局.childForceExpandHeight = false;
        var 内容适配 = 内容.gameObject.AddComponent<ContentSizeFitter>();
        内容适配.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        内容适配.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        sr.viewport = 视口;
        sr.content = 内容;
        sr.horizontal = false;
        sr.vertical = true;
        sr.movementType = ScrollRect.MovementType.Clamped;
        sr.inertia = true;
        sr.scrollSensitivity = 40;

        // 03 羁绊侧栏头部
        var 侧栏头部 = 节点("侧栏头部", 侧栏区, 0, 0, 1920, 1080);
        图("菱形标题线_左", 侧栏头部, "V04_0151_菱形标题线_左_79x11", 1429, 137, 79, 11);
        var 加成标题 = 文字("字_总修炼速度加成", 侧栏头部, 1523, 128, 206, 28, 24, 侧栏金);
        挂多语言(加成标题, 762);
        图("菱形标题线_右", 侧栏头部, "V04_0153_菱形标题线_右_79x11", 1744, 137, 79, 11);
        var 总修炼速度加成 = 文字("总修炼速度加成", 侧栏头部, 1494, 172, 264, 56, 40, 侧栏金, TextAlignmentOptions.Center);
        图("金色分隔线", 侧栏头部, "V04_0155_金色分隔线_491x1", 1380, 253, 491, 1);
        图("图标_双环", 侧栏头部, "V04_0156_图标_双环_34x26", 1402, 283, 34, 26);
        var 已激活标题 = 文字("字_已激活羁绊", 侧栏头部, 1455, 283, 139, 27, 24, 侧栏金);
        挂多语言(已激活标题, 763);
        var 已激活数量 = 文字("已激活数量", 侧栏头部, 1770, 280, 80, 32, 24, 侧栏金, TextAlignmentOptions.Right);

        // 04 已激活羁绊列表（可滚动）
        var 羁绊滚动 = 节点("羁绊滚动", 侧栏区, 1387, 334, 477, 577);
        var 羁绊sr = 羁绊滚动.gameObject.AddComponent<ScrollRect>();
        var 羁绊视口 = 节点("Viewport", 羁绊滚动, 0, 0, 477, 577);
        羁绊视口.gameObject.AddComponent<RectMask2D>();
        var 羁绊视口图 = 羁绊视口.gameObject.AddComponent<Image>();
        羁绊视口图.color = new Color(1, 1, 1, 0);
        var 羁绊内容 = 节点("羁绊Content", 羁绊视口, 0, 0, 477, 115);
        var 羁绊布局 = 羁绊内容.gameObject.AddComponent<VerticalLayoutGroup>();
        羁绊布局.childAlignment = TextAnchor.UpperLeft;
        羁绊布局.spacing = 0;
        羁绊布局.childControlWidth = false;
        羁绊布局.childControlHeight = false;
        羁绊布局.childForceExpandWidth = false;
        羁绊布局.childForceExpandHeight = false;
        var 羁绊适配 = 羁绊内容.gameObject.AddComponent<ContentSizeFitter>();
        羁绊适配.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        羁绊适配.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        羁绊sr.viewport = 羁绊视口;
        羁绊sr.content = 羁绊内容;
        羁绊sr.horizontal = false;
        羁绊sr.vertical = true;
        羁绊sr.movementType = ScrollRect.MovementType.Clamped;
        羁绊sr.inertia = true;
        羁绊sr.scrollSensitivity = 40;

        // 05 全部羁绊按钮
        var 羁绊按钮 = 按钮("全部羁绊按钮", 侧栏区, 1492, 927, 267, 68);
        图("按钮底", 羁绊按钮.transform, "V04_0188_按钮_金色_267x68", 0, 0, 267, 68);
        var 羁绊字 = 文字("字_全部羁绊", 羁绊按钮.transform, 40, 19, 170, 30, 24, 按钮深字, TextAlignmentOptions.Center);
        挂多语言(羁绊字, 764);
        图("箭头_向右", 羁绊按钮.transform, "V04_0190_箭头_向右_10x16", 192, 24, 10, 16);

        // 06 标题栏
        var 顶栏装饰 = 节点("顶栏装饰", 标题栏区, 0, 0, 1920, 1080);
        图("顶栏山水", 顶栏装饰, "V04_0028_顶栏山水_1920x91", 0, 0, 1920, 91);
        图("标题金菱", 顶栏装饰, "V04_0029_标题金菱_34x34", 43, 26, 34, 34);
        图("顶栏游丝纹", 顶栏装饰, "V04_0030_顶栏游丝纹_534x67", 1381, 9, 534, 67);
        var 标题 = 文字("字_道宝", 顶栏装饰, 90, 12, 180, 60, 40, 侧栏金);
        挂多语言(标题, 326);

        var 顶栏按钮 = 节点("顶栏按钮", 标题栏区, 0, 0, 1920, 1080);
        var 详情按钮 = 按钮("详情按钮", 顶栏按钮, 1606, 25, 92, 31);
        图("图标_详情", 详情按钮.transform, "V05_0083_图标_详情_31x31", 0, 0, 31, 31);
        var 详情字 = 文字("字_详情", 详情按钮.transform, 40, 4, 52, 22, 22, 侧栏金);
        挂多语言(详情字, 731);
        图("顶栏分隔线", 顶栏装饰, "V05_0085_顶栏分隔线_1x19", 1725, 31, 1, 19);

        var 退出按钮 = 按钮("退出按钮", 顶栏按钮, 1753, 25, 92, 31);
        图("图标_退出", 退出按钮.transform, "V04_0032_图标_退出_31x31", 0, 0, 31, 31);
        var 退出字 = 文字("字_退出", 退出按钮.transform, 40, 5, 52, 21, 22, 侧栏金);
        挂多语言(退出字, 732);

        // 07 边框
        图("金色细框", 边框区, "V04_0061_金色细框_1902x1062", 9, 9, 1902, 1062);
        图("角花_右上", 边框区, "V04_0062_角花_右上_98x70", 1807, 15, 98, 70);
        图("角花_左下", 边框区, "V04_0063_角花_左下_98x70", 15, 995, 98, 70);
        图("角花_右下", 边框区, "V04_0064_角花_右下_98x70", 1807, 995, 98, 70);

        // 08 旧面板：说明面板（本轮不动，先保底）
        GameObject 详情界面 = null;
        if (旧详情面板 != null)
        {
            旧详情面板.transform.SetParent(弹窗区, false);
            旧详情面板.SetActive(false);
            详情界面 = 旧详情面板;
        }

        // 09 羁绊弹窗
        var 羁绊弹窗 = 生成羁绊弹窗(弹窗区);
        羁绊弹窗.SetActive(false);

        var comp界面 = root.AddComponent<道宝界面>();
        comp界面.详情Button1 = 详情按钮;
        comp界面.详情界面 = 详情界面;
        comp界面.exitButton = 退出按钮;
        comp界面.羁绊Button = 羁绊按钮;
        comp界面.羁绊弹窗 = 羁绊弹窗;
        comp界面.内容Content = 内容.gameObject;
        comp界面.羁绊Content = 羁绊内容.gameObject;
        comp界面.总修炼速度加成 = 总修炼速度加成;
        comp界面.已激活数量 = 已激活数量;

        PrefabUtility.SaveAsPrefabAsset(root, 界面路径);
        Object.DestroyImmediate(root);
    }

    /// <summary>递归按名字找子节点，旧预制体的分区结构变过也不影响拷贝。</summary>
    static Transform 找子节点(Transform 父, string 名)
    {
        if (父.name == 名) return 父;
        foreach (Transform c in 父)
        {
            var r = 找子节点(c, 名);
            if (r != null) return r;
        }
        return null;
    }

    /// <summary>把旧道宝界面预制体里的节点整棵拷出来（旧预制体随后被新预制体覆盖）。</summary>
    static GameObject 复制旧节点(string 名)
    {
        if (AssetDatabase.LoadAssetAtPath<GameObject>(界面路径) == null) return null;
        var 旧 = PrefabUtility.LoadPrefabContents(界面路径);
        GameObject 拷贝 = null;
        try
        {
            var canvas = 旧.transform.Find("Canvas");
            var src = canvas != null ? 找子节点(canvas, 名.Trim()) : null;
            if (src == null)
            {
                Debug.LogWarning("旧道宝界面里找不到节点：" + 名);
                return null;
            }
            拷贝 = Object.Instantiate(src.gameObject);
            拷贝.name = 名.Trim();
            // 移出预制体临时场景，否则 UnloadPrefabContents 会一起销毁
            拷贝.transform.SetParent(null);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(旧);
        }
        return 拷贝;
    }

    #endregion

    #region 预览

    static Sprite 道宝图标(string 名)
    {
        return AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/Sprite/道宝/" + 名 + ".png");
    }

    static Sprite 羁绊图标(string 名)
    {
        return AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/Sprite/羁绊图标/" + 名 + ".png");
    }

    static void 填分组(GameObject 内容, string 组名, string 品质框名, string[] 名, int[] 等级, bool 显示名字)
    {
        var 分组prefab = AssetDatabase.LoadAssetAtPath<GameObject>(预制体目录 + "道宝分组item.prefab");
        var go = (GameObject)PrefabUtility.InstantiatePrefab(分组prefab, 内容.transform);
        var 分组 = go.GetComponent<道宝分组item>();
        分组.title.text = 组名;
        分组.格位布局.cellSize = new Vector2(136, 显示名字 ? 170 : 136);
        分组.格位布局.GetComponent<RectTransform>().sizeDelta = new Vector2(1207, 显示名字 ? 170 : 136);
        ((RectTransform)go.transform).sizeDelta = new Vector2(1207, 显示名字 ? 232 : 198);

        int 已解锁 = 0;
        foreach (var t in 等级) if (t > 0) 已解锁++;
        分组.已解锁计数.text = 已解锁 + " / " + 名.Length;

        var itemprefab = AssetDatabase.LoadAssetAtPath<GameObject>(预制体目录 + "道宝item.prefab");
        for (int i = 0; i < 名.Length; i++)
        {
            var itemGo = (GameObject)PrefabUtility.InstantiatePrefab(itemprefab, 分组.content.transform);
            var item = itemGo.GetComponent<道宝item>();
            item.品质框.sprite = 取品质框(品质框名);
            item.icon.sprite = 道宝图标(名[i]);
            if (item.icon.sprite == null) item.icon.color = new Color(1, 1, 1, 0);
            item.name.text = 名[i];
            item.name.gameObject.SetActive(显示名字);
            bool 开 = 等级[i] > 0;
            item.未解锁.SetActive(!开);
            item.等级墨底.SetActive(开);
            item.level.gameObject.SetActive(开);
            item.level.text = "Lv." + 等级[i];
        }
    }

    static void 填羁绊(GameObject 内容, string[] 名, int[] 等级, string[] 效果)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(预制体目录 + "道宝羁绊item.prefab");
        for (int i = 0; i < 名.Length; i++)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, 内容.transform);
            var c = go.GetComponent<道宝羁绊item>();
            c.icon.sprite = 羁绊图标(名[i]);
            if (c.icon.sprite == null) c.icon.color = new Color(1, 1, 1, 0);
            c.name.text = 名[i];
            c.level.text = "Lv." + 等级[i];
            c.效果.text = 效果[i];
        }
    }

    [MenuItem("工具/预览道宝界面")]
    public static void 预览()
    {
        预览场景();
    }

    static void 填羁绊弹窗(GameObject 弹窗go)
    {
        弹窗go.SetActive(true);
        var 弹窗 = 弹窗go.GetComponent<道宝羁绊弹窗>();
        弹窗.全部数量.text = "14";
        弹窗.已激活数量.text = "8";
        弹窗.未激活数量.text = "6";

        var 列表 = 弹窗.列表Content.transform;
        foreach (Transform t in 列表)
        {
            Object.DestroyImmediate(t.gameObject);
        }

        void 加卡片(string 名, string 等级, string 效果, bool 选中, bool 激活)
        {
            var go = Object.Instantiate(弹窗.卡片模板, 列表);
            go.SetActive(true);
            var c = go.GetComponent<道宝羁绊卡片>();
            var 字色 = 选中 ? new Color32(25, 47, 42, 255) : new Color32(244, 237, 216, 255);
            c.选中底.SetActive(选中);
            c.常态底.SetActive(!选中);
            c.icon.sprite = 羁绊图标(名);
            if (c.icon.sprite == null) c.icon.color = new Color(1, 1, 1, 0);
            c.name.text = 名;
            c.name.color = 字色;
            c.等级或成员.text = 等级;
            c.等级或成员.color = 字色;
            c.效果.text = 效果;
            c.效果.color = 字色;
            c.已激活组.SetActive(激活);
            c.未激活组.SetActive(!激活);
        }

        加卡片("五方照落", "Lv. 205", "火焰伤害增幅  +410%", true, true);
        加卡片("五行飞仙斩", "Lv. 160", "物理伤害增幅  +320%", false, true);
        加卡片("照落金莲", "Lv. 94", "雷电伤害增幅  +188%", false, true);
        加卡片("紫金断岳", "Lv. 171", "冰霜伤害增幅  +342%", false, true);
        加卡片("诛仙剑阵", "Lv. 134", "功德增幅  +134%", false, true);
        加卡片("天地人三书", "成员 2 / 3", "法师伤害增幅  <size=16>每级</size> +2%", false, false);
        加卡片("山河七宝", "成员 1 / 2", "射手伤害增幅  <size=16>每级</size> +2%", false, false);
        加卡片("弑神定海", "成员 1 / 2", "战士伤害增幅  <size=16>每级</size> +2%", false, false);

        弹窗.详情图标.sprite = 羁绊图标("五方照落");
        if (弹窗.详情图标.sprite == null) 弹窗.详情图标.color = new Color(1, 1, 1, 0);
        弹窗.详情名称.text = "五方照落";
        弹窗.详情介绍.text = "五方旗镇守气运，照妖镜洞察诸邪，翻天印碎山河，天命罗盘定四方。";
        弹窗.详情等级.text = "Lv. 205";
        弹窗.详情属性名.text = "火焰伤害增幅";
        弹窗.详情每级数值.text = "+2%";
        弹窗.详情当前加成.text = "+410%";
        弹窗.已获得数量.text = "4 / 4";

        var 成员区 = 弹窗.成员Content.transform;
        foreach (Transform t in 成员区)
        {
            Object.DestroyImmediate(t.gameObject);
        }

        string[] 成员名 = { "先天五方旗", "照妖镜", "翻天印", "天命罗盘" };
        int[] 成员等级值 = { 205, 218, 205, 1011 };
        for (int i = 0; i < 成员名.Length; i++)
        {
            var go = Object.Instantiate(弹窗.成员模板, 成员区);
            go.SetActive(true);
            ((RectTransform)go.transform).anchoredPosition = new Vector2(i * 205f, 0f);
            var 卡 = go.GetComponent<道宝羁绊成员卡>();
            卡.icon.sprite = 道宝图标(成员名[i]);
            if (卡.icon.sprite == null) 卡.icon.color = new Color(1, 1, 1, 0);
            卡.品质框.sprite = 取品质框(i == 3 ? "6_宙品" : "4_天品");
            卡.name.text = 成员名[i];
            卡.level.text = "Lv." + 成员等级值[i];
            卡.最低等级组.SetActive(成员等级值[i] == 205);
            卡.连接菱形.SetActive(i < 成员名.Length - 1);
        }
    }

    static void 预览场景()
    {
        const string 预览场景路径 = "Assets/道宝预览临时.unity";
        var 旧场景 = UnityEditor.SceneManagement.EditorSceneManager.GetSceneByPath(预览场景路径);
        if (旧场景.IsValid() && 旧场景.isLoaded)
        {
            UnityEditor.SceneManagement.EditorSceneManager.CloseScene(旧场景, true);
        }
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(预览场景路径) != null)
        {
            AssetDatabase.DeleteAsset(预览场景路径);
        }

        var scene = UnityEditor.SceneManagement.EditorSceneManager.NewScene(
            UnityEditor.SceneManagement.NewSceneSetup.EmptyScene, UnityEditor.SceneManagement.NewSceneMode.Additive);

        var camGo = new GameObject("预览相机");
        var cam = camGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 540f;
        cam.nearClipPlane = 0.3f;
        cam.farClipPlane = 1000f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.06f, 0.09f, 0.08f, 1f);
        cam.depth = 100;
        camGo.transform.position = new Vector3(0, 0, -100);

        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(界面路径);
        var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        var canvas = inst.transform.Find("Canvas").GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = cam;
        canvas.planeDistance = 100;

        UnityEditor.SceneManagement.EditorSceneManager.MoveGameObjectToScene(camGo, scene);
        UnityEditor.SceneManagement.EditorSceneManager.MoveGameObjectToScene(inst, scene);

        var c界面 = inst.GetComponent<道宝界面>();
        c界面.总修炼速度加成.text = "+30,936.5%";
        c界面.已激活数量.text = "5 / 8";

        foreach (Transform 旧 in c界面.内容Content.transform)
        {
            Object.DestroyImmediate(旧.gameObject);
        }

        填分组(c界面.内容Content, "混沌至宝", "8_荒品",
            new[] { "混沌青莲", "造化玉碟", "混沌珠", "开天斧" },
            new[] { 0, 0, 0, 0 }, true);
        填分组(c界面.内容Content, "先天至宝", "7_洪品",
            new[] { "盘古幡", "混沌钟", "诛仙剑", "戮仙剑", "陷仙剑", "绝仙剑" },
            new[] { 171, 157, 160, 134, 180, 148 }, true);
        填分组(c界面.内容Content, "功德至宝", "6_宙品",
            new[] { "玲珑塔", "轩辕剑", "女娲石", "炼妖壶", "玉净瓶", "乾坤鼎", "菩提妙树", "风火轮" },
            new[] { 1011, 978, 906, 1006, 995, 921, 965, 94 }, false);
        填分组(c界面.内容Content, "先天灵宝", "5_宇品",
            new[] { "山河社稷图", "七宝妙树", "天书", "地书", "冥书", "弑神枪", "定海神珠", "河图洛书" },
            new[] { 260, 233, 210, 198, 176, 152, 140, 128 }, true);
        填分组(c界面.内容Content, "后天法宝", "4_天品",
            new[] { "翻天印", "紫金葫芦", "金蛟剪", "斩仙飞刀", "五色神光", "宝莲灯", "落宝金钱", "先天五方旗", "照妖镜", "如意金箍棒" },
            new[] { 96, 88, 77, 65, 54, 43, 39, 31, 25, 18 }, true);

        foreach (Transform 旧 in c界面.羁绊Content.transform)
        {
            Object.DestroyImmediate(旧.gameObject);
        }

        填羁绊(c界面.羁绊Content,
            new[] { "五方照落", "五行飞仙斩", "照落金莲", "紫金断岳", "诛仙剑阵" },
            new[] { 205, 160, 94, 171, 134 },
            new[] { "每级提供3%的火焰伤害增幅", "每级提供3%的物理伤害增幅", "每级提供3%的雷电伤害增幅", "每级提供3%的冰霜伤害增幅", "每级提供3%的功德增幅" });

        填羁绊弹窗(c界面.羁绊弹窗);

        UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene, 预览场景路径);
        Debug.Log("道宝界面预览场景已生成：" + 预览场景路径);
    }

    #endregion
}
