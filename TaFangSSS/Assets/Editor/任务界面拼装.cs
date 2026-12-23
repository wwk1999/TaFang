using Config;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 按美术终版「任务城墙道宝_UI拆分合集/程序交接/layout.json」窗口 01 的坐标，1:1 拼装任务界面与任务条目预制体。
/// 所有按钮类节点统一挂 UI提亮，选中态用「选中底/常态底」两张切图切换。
/// 菜单：工具 / 拼装任务界面
/// </summary>
public static class 任务界面拼装
{
    const string 贴图目录 = "Assets/Resources/Sprite/任务新/";
    const string 字体路径 = "Assets/Art/Font/ttf/演示魁本楷书 SDF.asset";
    const string 提亮材质路径 = "Assets/Shaders/UIBrightness.mat";
    const string item路径 = "Assets/Resources/Prefabs/Window/任务/任务界面item.prefab";
    const string 界面路径 = "Assets/Resources/Prefabs/Window/任务/任务界面.prefab";

    static readonly Color32 墨色 = new Color32(25, 47, 42, 255);
    static readonly Color32 印红 = new Color32(154, 52, 38, 255);
    static readonly Color32 标题绿 = new Color32(35, 99, 87, 255);
    static readonly Color32 正文 = new Color32(44, 57, 50, 255);
    static readonly Color32 标金 = new Color32(122, 92, 42, 255);
    static readonly Color32 侧栏金 = new Color32(244, 237, 216, 255);
    static readonly Color32 数值金 = new Color32(128, 84, 27, 255);
    static readonly Color32 按钮深字 = new Color32(58, 42, 18, 255);
    static readonly Color32 按钮浅字 = new Color32(198, 204, 200, 255);

    static TMP_FontAsset 字体;
    static Material 提亮;

    [MenuItem("工具/拼装任务界面")]
    public static void 生成()
    {
        字体 = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(字体路径);
        提亮 = AssetDatabase.LoadAssetAtPath<Material>(提亮材质路径);
        if (字体 == null) Debug.LogError("找不到 TMP 字体：" + 字体路径);

        生成item();
        生成界面();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("任务界面拼装完成");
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

    static RectTransform 图(string 名, Transform 父, string 贴图名, float x, float y, float w, float h)
    {
        var rt = 节点(名, 父, x, y, w, h);
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = 取图(贴图名);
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

    /// <summary>透明热区按钮，可见底图由子节点提供。</summary>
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

    /// <summary>底图即按钮本身的按钮。</summary>
    static Button 图片按钮(string 名, Transform 父, string 贴图名, float x, float y, float w, float h)
    {
        var btn = 按钮(名, 父, x, y, w, h);
        var img = (Image)btn.targetGraphic;
        img.sprite = 取图(贴图名);
        img.color = Color.white;
        return btn;
    }

    #endregion

    static void 生成item()
    {
        var root = new GameObject("任务界面item", typeof(RectTransform));
        var rt = (RectTransform)root.transform;
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1);
        rt.sizeDelta = new Vector2(428, 140);

        var 常态 = 图("常态底", root.transform, "V04_0057_任务条底_常态_410x122", 9, 9, 410, 122);
        var 选中 = 图("选中底", root.transform, "V04_0044_任务条底_选中_428x140", 0, 0, 428, 140);

        var 标签底 = 图("标签底", root.transform, "V04_0051_标签底_支线_60x30", 33, 26, 60, 30);
        var 标签字 = 文字("标签字", 标签底, 0, 0, 60, 30, 20, 侧栏金, TextAlignmentOptions.Center);
        var 名称 = 文字("名称", root.transform, 108, 22, 240, 38, 31, 侧栏金);
        var 描述 = 文字("描述", root.transform, 33, 71, 320, 29, 23, new Color32(217, 208, 184, 255));

        var 已完成 = 节点("已完成", root.transform, 300, 32, 110, 20);
        图("对勾", 已完成, "V04_0054_完成对勾_21x17", 0, 2, 21, 17);
        var 已完成字 = 文字("已完成字", 已完成, 27, 0, 80, 20, 18, new Color32(207, 199, 176, 255));
        已完成字.text = 中文(751);
        var 箭头 = 图("箭头", root.transform, "V04_0048_箭头_向右_13x14", 381, 34, 13, 14);

        var 热区 = root.AddComponent<Image>();
        热区.color = new Color(1, 1, 1, 0);
        热区.raycastTarget = true;
        var btn = root.AddComponent<Button>();
        btn.targetGraphic = 热区;
        btn.transition = Selectable.Transition.None;
        var 亮 = root.AddComponent<UI提亮>();
        亮.提亮材质 = 提亮;

        var comp = root.AddComponent<任务界面item>();
        comp.已完成 = 已完成.gameObject;
        comp.箭头 = 箭头.gameObject;
        comp.name = 名称;
        comp.desc = 描述;
        comp.标签字 = 标签字;
        comp.已完成字 = 已完成字;
        comp.标签底 = 标签底.GetComponent<Image>();
        comp.选中底 = 选中.gameObject;
        comp.常态底 = 常态.gameObject;
        comp.主线标签 = 取图("V04_0045_标签底_主线_60x30");
        comp.支线标签 = 取图("V04_0051_标签底_支线_60x30");
        comp.bg = btn;

        PrefabUtility.SaveAsPrefabAsset(root, item路径);
        Object.DestroyImmediate(root);
    }

    static void 生成界面()
    {
        var root = new GameObject("任务界面");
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

        // 底板与画卷
        图("全屏底色", 界面, "V04_0001_全屏底色_1920x1080", 0, 0, 1920, 1080);
        图("底部分隔线", 界面, "V04_0002_底部分隔线_1890x1", 15, 1064, 1890, 1);
        图("宣纸底色", 界面, "V04_0003_宣纸底色_1411x982", 494, 82, 1411, 982);
        图("道场_原景", 界面, "V04_0004_道场_原景_1411x982", 494, 82, 1411, 982);
        图("画卷留白蒙版", 界面, "V04_0005_画卷留白蒙版_1411x982", 494, 82, 1411, 982);
        图("任务侧栏山水", 界面, "V04_0034_任务侧栏山水_499x982", 15, 82, 499, 982);

        // 顶栏
        图("顶栏山水", 界面, "V04_0028_顶栏山水_1920x91", 0, 0, 1920, 91);
        图("标题金菱", 界面, "V04_0029_标题金菱_34x34", 43, 26, 34, 34);
        图("顶栏游丝纹", 界面, "V04_0030_顶栏游丝纹_534x67", 1381, 9, 534, 67);
        var 标题 = 文字("字_任务", 界面, 88, 15, 200, 54, 42, 侧栏金);
        挂多语言(标题, 752);

        var 退出按钮 = 按钮("退出按钮", 界面, 1753, 25, 92, 31);
        图("图标_退出", 退出按钮.transform, "V04_0032_图标_退出_31x31", 0, 0, 31, 31);
        var 退出字 = 文字("字_退出", 退出按钮.transform, 40, 5, 52, 21, 22, 侧栏金);
        挂多语言(退出字, 732);

        // 任务侧栏标题
        图("菱形标题线_左", 界面, "V04_0035_菱形标题线_左_79x11", 99, 148, 79, 11);
        图("菱形标题线_右", 界面, "V04_0037_菱形标题线_右_79x11", 332, 148, 79, 11);
        var 列表标题 = 文字("字_任务列表", 界面, 192, 138, 126, 30, 26, 侧栏金, TextAlignmentOptions.Center);
        挂多语言(列表标题, 747);

        // 筛选按钮
        var 全部 = 筛选("筛选_全部", 界面, 50, 205, 133, 48, "V04_0040_任务筛选按钮_常态_138x54",
            "V04_0038_任务筛选按钮_选中_147x62", 729);
        var 主线 = 筛选("筛选_主线", 界面, 189, 205, 133, 48, "V04_0042_任务筛选按钮_常态_139x54",
            "V04_0038_任务筛选按钮_选中_147x62", 753);
        var 支线 = 筛选("筛选_支线", 界面, 327, 205, 133, 48, "V04_0042_任务筛选按钮_常态_139x54",
            "V04_0038_任务筛选按钮_选中_147x62", 754);
        全部.组件.设置选中(true);

        // 任务列表滚动区
        var 滚动 = 节点("任务滚动", 界面, 41, 267, 428, 787);
        var sr = 滚动.gameObject.AddComponent<ScrollRect>();
        var 视口 = 节点("Viewport", 滚动, 0, 0, 428, 787);
        视口.gameObject.AddComponent<RectMask2D>();
        var 内容 = 节点("任务列表", 视口, 0, 0, 428, 0);
        var 布局 = 内容.gameObject.AddComponent<VerticalLayoutGroup>();
        布局.childAlignment = TextAnchor.UpperLeft;
        布局.spacing = -5;
        布局.childControlWidth = false;
        布局.childControlHeight = false;
        布局.childForceExpandWidth = false;
        布局.childForceExpandHeight = false;
        var 自适应 = 内容.gameObject.AddComponent<ContentSizeFitter>();
        自适应.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        sr.content = 内容;
        sr.viewport = 视口;
        sr.horizontal = false;
        sr.vertical = true;
        sr.movementType = ScrollRect.MovementType.Clamped;
        sr.scrollSensitivity = 40;

        // 任务详情
        var 信息 = 节点("任务信息", 界面, 0, 0, 1920, 1080);
        var 题名 = 文字("字_任务名", 信息, 586, 170, 300, 85, 60, 墨色);
        图("朱印外框", 信息, "V04_0007_朱印外框_43x66", 893, 180, 43, 66);
        var 印章 = 文字("字_印章", 信息, 897, 183, 36, 60, 20, 印红, TextAlignmentOptions.Center, true);
        印章.lineSpacing = 0;

        // 任务目标
        图("菱形标题线_左_目标", 信息, "V04_0010_菱形标题线_左_14x15", 596, 331, 14, 15);
        图("菱形标题线_右_目标", 信息, "V04_0012_菱形标题线_右_224x1", 746, 338, 224, 1);
        var 目标标题 = 文字("字_任务目标", 信息, 620, 325, 110, 27, 24, 标金);
        挂多语言(目标标题, 47);
        var 目标 = 文字("字_任务目标内容", 信息, 589, 372, 620, 40, 32, 标题绿, TextAlignmentOptions.Left, true);

        // 任务详情
        图("菱形标题线_左_详情", 信息, "V04_0010_菱形标题线_左_14x15", 596, 472, 14, 15);
        图("菱形标题线_右_详情", 信息, "V04_0015_菱形标题线_右_224x1", 746, 479, 224, 1);
        var 详情标题 = 文字("字_任务详情", 信息, 620, 466, 110, 26, 24, 标金);
        挂多语言(详情标题, 48);
        var 详情 = 文字("字_任务详情内容", 信息, 589, 514, 640, 96, 26, 正文, TextAlignmentOptions.TopLeft, true);

        // 任务奖励
        图("菱形标题线_左_奖励", 信息, "V04_0010_菱形标题线_左_14x15", 596, 817, 14, 15);
        图("菱形标题线_右_奖励", 信息, "V04_0019_菱形标题线_右_224x1", 746, 824, 224, 1);
        var 奖励标题 = 文字("字_任务奖励", 信息, 621, 811, 109, 27, 24, 标金);
        挂多语言(奖励标题, 748);
        图("品质框_地品", 信息, "V04_0020_品质框_地品_115x115", 585, 861, 115, 115);
        var 灵魂图标 = 节点("灵魂图标", 信息, 598, 872, 88, 88);
        var 图标Image = 灵魂图标.gameObject.AddComponent<Image>();
        图标Image.raycastTarget = false;
        var 灵物名称 = 文字("字_灵魂", 信息, 720, 880, 120, 33, 27, new Color32(37, 55, 49, 255));
        灵物名称.text = 中文(36);
        var 灵气 = 文字("数值_灵魂", 信息, 720, 919, 200, 35, 30, 数值金);

        // 底部操作按钮
        var 完成任务按钮 = 按钮("完成任务按钮", 信息, 1391, 911, 210, 59);
        var 完成禁用底 = 图("完成禁用底", 完成任务按钮.transform, "V04_0023_按钮_禁用_210x59", 0, 0, 210, 59);
        var 完成金色底 = 图("完成金色底", 完成任务按钮.transform, "V04_0025_按钮_金色_224x73", -7, -7, 224, 73);
        完成金色底.gameObject.SetActive(false);
        var 完成按钮字 = 文字("字_任务完成", 完成任务按钮.transform, 0, 0, 210, 59, 26, 按钮浅字, TextAlignmentOptions.Center);
        挂多语言(完成按钮字, 750);

        var 跳转按钮 = 图片按钮("跳转按钮", 信息, "V04_0025_按钮_金色_224x73", 1616, 907, 224, 73);
        图("箭头_向右", 跳转按钮.transform, "V04_0026_箭头_向右_17x20", 70, 24, 17, 20);
        var 跳转字 = 文字("字_跳转", 跳转按钮.transform, 102, 21, 57, 28, 26, 按钮深字);
        挂多语言(跳转字, 749);

        // 边框装饰
        图("金色细框", 界面, "V04_0061_金色细框_1902x1062", 9, 9, 1902, 1062);
        图("角花_右上", 界面, "V04_0062_角花_右上_98x70", 1807, 15, 98, 70);
        图("角花_左下", 界面, "V04_0063_角花_左下_98x70", 15, 995, 98, 70);
        图("角花_右下", 界面, "V04_0064_角花_右下_98x70", 1807, 995, 98, 70);

        // 绑定脚本
        var 脚本 = root.AddComponent<任务界面>();
        脚本.任务列表 = 内容.gameObject;
        脚本.任务信息 = 信息.gameObject;
        脚本.name = 题名;
        脚本.目标 = 目标;
        脚本.详情 = 详情;
        脚本.灵气 = 灵气;
        脚本.灵物名称 = 灵物名称;
        脚本.印章 = 印章;
        脚本.灵魂图标 = 图标Image;
        脚本.完成任务按钮 = 完成任务按钮;
        脚本.跳转按钮 = 跳转按钮;
        脚本.完成禁用底 = 完成禁用底.gameObject;
        脚本.完成金色底 = 完成金色底.gameObject;
        脚本.完成按钮字 = 完成按钮字;
        脚本.全部按钮 = 全部.按钮;
        脚本.主线按钮 = 主线.按钮;
        脚本.支线按钮 = 支线.按钮;
        脚本.全部筛选 = 全部.组件;
        脚本.主线筛选 = 主线.组件;
        脚本.支线筛选 = 支线.组件;
        脚本.exitButton = 退出按钮;

        PrefabUtility.SaveAsPrefabAsset(root, 界面路径);
        Object.DestroyImmediate(root);
    }

    struct 筛选结果
    {
        public Button 按钮;
        public 任务筛选按钮 组件;
        public TextMeshProUGUI 字;
    }

    /// <summary>筛选按钮：热区 133x48，选中底 147x62、常态底 138/139x54 均居中。</summary>
    static 筛选结果 筛选(string 名, Transform 父, float x, float y, float w, float h,
        string 常态贴图, string 选中贴图, int 多语言Key)
    {
        var 热区按钮 = 按钮(名, 父, x, y, w, h);
        var 常态 = 图("常态", 热区按钮.transform, 常态贴图, (w - 138f) / 2f, (h - 54f) / 2f, 138, 54);
        var 选中 = 图("选中", 热区按钮.transform, 选中贴图, (w - 147f) / 2f, (h - 62f) / 2f, 147, 62);
        var 字 = 文字("字", 热区按钮.transform, 0, 0, w, h, 24, 侧栏金, TextAlignmentOptions.Center);
        挂多语言(字, 多语言Key);
        var 组件 = 热区按钮.gameObject.AddComponent<任务筛选按钮>();
        组件.选中 = 选中.gameObject;
        组件.常态 = 常态.gameObject;
        组件.设置选中(false);
        return new 筛选结果 { 按钮 = 热区按钮, 组件 = 组件, 字 = 字 };
    }
}
