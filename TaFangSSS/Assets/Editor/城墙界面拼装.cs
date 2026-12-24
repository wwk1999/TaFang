using System.Collections.Generic;
using Config;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 按美术终版「任务城墙道宝_UI拆分合集/程序交接/layout.json」窗口 04 的坐标，1:1 拼装城墙界面、
/// 法宝详情弹窗（内嵌）以及城墙装备item / 城墙法宝item / 城墙道具升级信息item 三个条目预制体。
/// 所有按钮类节点统一挂 UI提亮，选中态用两张切图切换。
/// 菜单：工具 / 拼装城墙界面
/// </summary>
public static class 城墙界面拼装
{
    const string 贴图目录 = "Assets/Resources/Sprite/城墙新/";
    const string 品质框目录 = "Assets/Resources/Sprite/城墙新/品质框/";
    const string 字体路径 = "Assets/Art/Font/ttf/演示魁本楷书 SDF.asset";
    const string 提亮材质路径 = "Assets/Shaders/UIBrightness.mat";
    const string 预制体目录 = "Assets/Resources/Prefabs/Window/";
    const string 界面路径 = "Assets/Resources/Prefabs/Window/城墙界面.prefab";
    const string 详情窗口路径 = "Assets/Resources/Prefabs/Window/城墙详情窗口.prefab";

    static readonly Color32 墨色 = new Color32(25, 47, 42, 255);
    static readonly Color32 印红 = new Color32(154, 52, 38, 255);
    static readonly Color32 标题绿 = new Color32(35, 99, 87, 255);
    static readonly Color32 正文 = new Color32(44, 57, 50, 255);
    static readonly Color32 标金 = new Color32(122, 92, 42, 255);
    static readonly Color32 侧栏金 = new Color32(244, 237, 216, 255);
    static readonly Color32 按钮深字 = new Color32(58, 42, 18, 255);

    static TMP_FontAsset 字体;
    static Material 提亮;

    [MenuItem("工具/拼装城墙界面")]
    public static void 生成()
    {
        AssetDatabase.Refresh();
        设置贴图导入();

        字体 = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(字体路径);
        提亮 = AssetDatabase.LoadAssetAtPath<Material>(提亮材质路径);
        if (字体 == null) Debug.LogError("找不到 TMP 字体：" + 字体路径);
        if (提亮 == null) Debug.LogError("找不到提亮材质：" + 提亮材质路径);

        生成装备item();
        生成法宝item();
        生成升级信息item();
        生成界面();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("城墙界面拼装完成");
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

    #endregion

    static void 设置贴图导入()
    {
        foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Resources/Sprite/城墙新" }))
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
            // 弹窗底板要九宫格拉伸（有无升级信息两种高度），给个边框
            if (path.EndsWith("V04_0195_弹窗底板与金色外框_670x887.png"))
            {
                var 边框 = new Vector4(24, 24, 24, 24);
                if (ti.spriteBorder != 边框) { ti.spriteBorder = 边框; 脏 = true; }
            }
            if (脏) ti.SaveAndReimport();
        }
    }

    #region 城墙装备item

    static void 生成装备item()
    {
        var root = new GameObject("城墙装备item", typeof(RectTransform));
        var rt = (RectTransform)root.transform;
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1);
        rt.sizeDelta = new Vector2(343, 144);

        图("底板", root.transform, "V05_0091_装配槽底板_343x144", 0, 0, 343, 144, true);

        var content = 节点("内容", root.transform, 0, 0, 343, 144);
        var 品质框 = 图("品质框", content, "V05_0092_品质框_宙品_106x106", 17, 21, 106, 106);
        var icon = 空图("图标", content, 32, 33, 77, 77);
        var 名称 = 文字("名称", content, 141, 34, 180, 36, 29, 侧栏金);
        var 等级 = 文字("等级", content, 141, 81, 96, 29, 23, 侧栏金);
        var 标签 = 图("品质标签", content, "V05_0108_品质标签_洪品_50x26", 248, 82, 50, 26);
        var 品质字 = 文字("品质字", 标签, 0, 0, 50, 26, 18, 侧栏金, TextAlignmentOptions.Center);

        var suo = 节点("未解锁", root.transform, 0, 0, 343, 144);
        图("锁图标", suo, "V05_0169_图标_未解锁_27x36", 32, 54, 27, 36);
        var SuoText = 文字("解锁文本", suo, 141, 58, 180, 28, 24, 侧栏金);
        suo.gameObject.SetActive(false);

        var comp = root.AddComponent<城墙装备item>();
        comp.bg = root.GetComponent<Image>();
        comp.content = content.gameObject;
        comp.品质框 = 品质框.GetComponent<Image>();
        comp.icon = icon.GetComponent<Image>();
        comp.Name = 名称;
        comp.level = 等级;
        comp.品质标签 = 标签.GetComponent<Image>();
        comp.品质字 = 品质字;
        comp.suo = suo.gameObject;
        comp.SuoText = SuoText;

        var 放置 = root.AddComponent<城墙装备bg>();
        放置.城墙装备item = comp;

        PrefabUtility.SaveAsPrefabAsset(root, 预制体目录 + "城墙装备item.prefab");
        Object.DestroyImmediate(root);
    }

    #endregion

    #region 城墙法宝item

    static void 生成法宝item()
    {
        var root = new GameObject("城墙法宝item", typeof(RectTransform));
        var rt = (RectTransform)root.transform;
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1);
        rt.sizeDelta = new Vector2(148, 178);

        var 品质框 = 图("品质框", root.transform, "V05_0167_品质框_荒品_148x148", 0, 0, 148, 148);
        var icon = 空图("图标", root.transform, 24, 31, 100, 100);
        var 等级底 = 图("等级墨底", root.transform, "V05_0179_等级墨底_89x28", 9, 8, 89, 28);
        var level = 文字("等级", 等级底, 0, 0, 89, 28, 20, 侧栏金, TextAlignmentOptions.Center);
        var 名称 = 文字("名称", root.transform, 0, 151, 148, 30, 24, 墨色, TextAlignmentOptions.Center);

        var 未解锁 = 节点("未解锁", root.transform, 0, 0, 148, 148);
        图("未解锁遮罩", 未解锁, "V05_0168_品质框_未解锁遮罩_138x138", 5, 3, 138, 138);
        图("未解锁图标", 未解锁, "V05_0169_图标_未解锁_27x36", 60, 45, 27, 36);
        var 未解锁字 = 文字("未解锁字", 未解锁, 41, 88, 66, 22, 18, 侧栏金, TextAlignmentOptions.Center);
        挂多语言(未解锁字, 758);
        未解锁.gameObject.SetActive(false);

        var 已装配 = 节点("已装配", root.transform, 105, 103, 35, 35);
        图("选中角标", 已装配, "V05_0067_装备选中角标_35x35", 0, 0, 35, 35);
        图("对勾", 已装配, "V05_0068_对勾_已装配_17x14", 9, 12, 17, 14);
        已装配.gameObject.SetActive(false);

        var 按钮节点 = 按钮("热区", root.transform, 0, 0, 148, 178);

        var comp = root.AddComponent<城墙法宝item>();
        comp.品质框 = 品质框.GetComponent<Image>();
        comp.img = 按钮节点;
        comp.icon = icon.GetComponent<Image>();
        comp.等级底 = 等级底.gameObject;
        comp.level = level;
        comp.name = 名称;
        comp.未解锁 = 未解锁.gameObject;
        comp.已装配 = 已装配.gameObject;

        // 拖拽组件必须和热区 Button 同节点：Button 会吃掉 IPointerDownHandler，挂父节点收不到长按
        var 拖动 = 按钮节点.gameObject.AddComponent<城墙法宝image>();
        拖动.城墙法宝item = comp;

        PrefabUtility.SaveAsPrefabAsset(root, 预制体目录 + "城墙法宝item.prefab");
        Object.DestroyImmediate(root);
    }

    #endregion

    #region 城墙道具升级信息item

    static void 生成升级信息item()
    {
        var root = new GameObject("城墙道具升级信息item", typeof(RectTransform));
        var rt = (RectTransform)root.transform;
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1);
        rt.sizeDelta = new Vector2(570, 56);

        图("等级条底", root.transform, "V04_0223_等级条底_570x56", 0, 0, 570, 56);
        var level = 文字("等级", root.transform, 18, 15, 90, 24, 22, 正文);
        var info = 文字("说明", root.transform, 118, 14, 380, 26, 21, 正文);
        图("对勾", root.transform, "V04_0227_对勾_达成_22x22", 530, 16, 22, 22);

        var comp = root.AddComponent<城墙道具升级信息item>();
        comp.level = level;
        comp.info = info;
        comp.对勾 = root.transform.Find("对勾").GetComponent<Image>();

        PrefabUtility.SaveAsPrefabAsset(root, 预制体目录 + "城墙道具升级信息item.prefab");
        Object.DestroyImmediate(root);
    }

    #endregion

    #region 城墙界面

    static void 生成界面()
    {
        var root = new GameObject("城墙界面");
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

        // 01 底板
        图("全屏底色", 界面, "V04_0001_全屏底色_1920x1080", 0, 0, 1920, 1080);
        图("底部分隔线", 界面, "V04_0002_底部分隔线_1890x1", 15, 1064, 1890, 1);
        图("主区金色分隔线", 界面, "V05_0003_主区金色分隔线_1890x2", 15, 734, 1890, 2);

        // 02 国画主景
        图("宣纸底色", 界面, "V05_0004_宣纸底色_1112x652", 404, 82, 1112, 652);
        图("国画主景", 界面, "V05_0005_太初遗垣_国画主景_1112x575", 404, 82, 1112, 575);
        图("国画留白_上", 界面, "V05_0006_国画留白_上_1112x80", 404, 82, 1112, 80);
        图("国画留白_下", 界面, "V05_0007_国画留白_下_1112x109", 404, 548, 1112, 109);

        // 03 名称与等级
        图("菱形标题线_左", 界面, "V05_0008_菱形标题线_左_79x11", 762, 136, 79, 11);
        var 墙名 = 文字("墙名", 界面, 852, 109, 216, 64, 52, 墨色, TextAlignmentOptions.Center);
        var 等级 = 文字("等级", 界面, 872, 181, 100, 29, 24, 墨色);
        图("菱形标题线_右", 界面, "V05_0010_菱形标题线_右_79x11", 1079, 136, 79, 11);
        var 品质标签 = 图("品质标签", 界面, "V05_0012_品质标签_荒品_60x30", 968, 180, 60, 30);
        var 品质 = 文字("品质", 品质标签, 0, 0, 60, 30, 18, 侧栏金, TextAlignmentOptions.Center);

        // 04 属性栏
        图("属性渐变底", 界面, "V05_0014_属性渐变底_1112x135", 404, 599, 1112, 135);
        var 生命值字 = 文字("字_生命值", 界面, 465, 640, 80, 23, 21, 正文, TextAlignmentOptions.Center);
        挂多语言(生命值字, 313);
        var 生命值 = 文字("生命值", 界面, 430, 677, 150, 31, 26, 正文, TextAlignmentOptions.Center);
        图("属性分隔线_1", 界面, "V05_0017_属性分隔线_1x65", 584, 631, 1, 65);
        var 防御字 = 文字("字_防御", 界面, 636, 640, 80, 23, 21, 正文, TextAlignmentOptions.Center);
        挂多语言(防御字, 314);
        var 防御 = 文字("防御", 界面, 586, 677, 180, 31, 26, 正文, TextAlignmentOptions.Center);
        图("属性分隔线_2", 界面, "V05_0017_属性分隔线_1x65", 773, 631, 1, 65);
        var 灵石字 = 文字("字_升级灵石", 界面, 834, 640, 124, 23, 21, 正文, TextAlignmentOptions.Center);
        挂多语言(灵石字, 315);
        var 灵石余额 = 文字("灵石余额", 界面, 760, 677, 160, 31, 26, 正文, TextAlignmentOptions.Center);
        文字("斜线", 界面, 904, 686, 16, 21, 22, 正文, TextAlignmentOptions.Center).text = "/";
        var 升级消耗 = 文字("升级消耗", 界面, 924, 681, 140, 26, 22, 印红);

        // 08 升级档位
        图("档位按钮底槽", 界面, "V05_0025_档位按钮底槽_446x49", 1043, 620, 446, 49);
        var 档位按钮 = new 城墙档位按钮[5];
        int[] 档位值 = { 1, 10, 100, 1000, 10000 };
        float[] 档位X = { 1047, 1117, 1193, 1279, 1375 };
        float[] 档位W = { 70, 76, 86, 96, 110 };
        string[] 常态图名 =
        {
            "V05_0134_档位按钮_1级_常态_70x41", "V05_0029_档位按钮_10级_常态_76x41",
            "V05_0032_档位按钮_100级_常态_86x41", "V05_0034_档位按钮_1000级_常态_96x41",
            "V05_0036_档位按钮_10000级_常态_110x41"
        };
        string[] 选中图名 =
        {
            "V05_0026_档位按钮_1级_选中_70x41", "V05_0136_档位按钮_10级_选中_76x41",
            "V05_0143_档位按钮_100级_选中_86x41", "V05_0151_档位按钮_1000级_选中_96x41",
            "V05_0158_档位按钮_10000级_选中_110x41"
        };
        for (int i = 0; i < 5; i++)
        {
            var btn = 按钮("档位按钮_" + 档位值[i], 界面, 档位X[i], 623, 档位W[i], 41);
            var 常态组 = 节点("常态", btn.transform, 0, 0, 档位W[i], 41);
            图("常态底", 常态组, 常态图名[i], 0, 0, 档位W[i], 41);
            var 常态字 = 文字("常态字", 常态组, 0, 0, 档位W[i], 41, 20, 按钮深字, TextAlignmentOptions.Center);
            常态字.text = 档位值[i] + 中文(756);

            var 选中组 = 节点("选中", btn.transform, 0, 0, 档位W[i], 41);
            图("选中底", 选中组, 选中图名[i], 0, 0, 档位W[i], 41);
            var 选中字 = 文字("选中字", 选中组, 0, 0, 档位W[i], 41, 20, 侧栏金, TextAlignmentOptions.Center);
            选中字.text = 档位值[i] + 中文(756);

            var comp = btn.gameObject.AddComponent<城墙档位按钮>();
            comp.档位 = 档位值[i];
            comp.选中 = 选中组.gameObject;
            comp.常态 = 常态组.gameObject;
            comp.设置选中(i == 0);
            档位按钮[i] = comp;
        }

        // 09 等级预览
        文字("等级前缀", 界面, 1080, 692, 34, 18, 16, 正文, TextAlignmentOptions.Right).text = "Lv.";
        var 当前等级 = 文字("当前等级", 界面, 1114, 684, 40, 28, 24, 正文, TextAlignmentOptions.Center);
        图("箭头_升级趋向", 界面, "V05_0040_箭头_升级趋向_36x13", 1155, 691, 36, 13);
        var 目标等级 = 文字("目标等级", 界面, 1198, 682, 74, 31, 26, 标题绿, TextAlignmentOptions.Center);

        // 10 升级操作
        var 升级按钮 = 按钮("升级按钮", 界面, 1282, 670, 210, 61);
        图("按钮底", 升级按钮.transform, "V05_0042_按钮_升级_210x61", 0, 0, 210, 61);
        var 升级按钮字 = 文字("按钮字", 升级按钮.transform, 0, 0, 210, 61, 30, 侧栏金, TextAlignmentOptions.Center);
        升级按钮字.text = 中文(760) + "1" + 中文(756);
        var 升级数量 = 文字("升级数量", 界面, 0, 0, 0, 0, 24, 正文);

        // 11 法宝底栏
        图("法宝宣纸底", 界面, "V05_0046_法宝宣纸底_1890x328", 15, 736, 1890, 328);
        图("浅墨山水", 界面, "V05_0047_浅墨山水_1890x328", 15, 736, 1890, 328);
        图("面板分隔线", 界面, "V05_0048_面板分隔线_1x265", 409, 767, 1, 265);

        // 12-14 分类按钮
        var 分类按钮 = new 城墙分类按钮[3];
        string[] 分类名 = { "混沌至宝", "先天至宝", "功德至宝" };
        string[] 分类常态图 = { "V05_0049_分类按钮_常态_286x90", "V05_0165_分类按钮_常态_286x91", "V05_0056_分类按钮_常态_286x90" };
        string[] 分类选中图 = { "V05_0163_分类按钮_选中_286x90", "V05_0052_分类按钮_选中_286x91", "V05_0176_分类按钮_选中_286x90" };
        float[] 分类Y = { 768, 856, 945 };
        float[] 分类H = { 90, 91, 90 };
        for (int i = 0; i < 3; i++)
        {
            var btn = 按钮("分类按钮_" + 分类名[i], 界面, 66, 分类Y[i], 286, 分类H[i]);
            var 常态组 = 节点("常态", btn.transform, 0, 0, 286, 分类H[i]);
            图("常态底", 常态组, 分类常态图[i], 0, 0, 286, 分类H[i]);
            图("菱形标记_常态", 常态组, "V05_0050_菱形标记_常态_19x19", 48, 34, 19, 19);
            var 常态名称 = 文字("名称", 常态组, 88, 30, 150, 28, 26, 侧栏金);
            var 选中组 = 节点("选中", btn.transform, 0, 0, 286, 分类H[i]);
            图("选中底", 选中组, 分类选中图[i], 0, 0, 286, 分类H[i]);
            图("菱形标记_选中", 选中组, "V05_0053_菱形标记_选中_19x19", 48, 34, 19, 19);
            var 选中名称 = 文字("名称", 选中组, 88, 30, 150, 28, 26, 按钮深字);
            图("箭头_已选择", 选中组, "V05_0055_箭头_已选择_12x14", 223, 36, 12, 14);

            var comp = btn.gameObject.AddComponent<城墙分类按钮>();
            comp.分类 = i;
            comp.选中 = 选中组.gameObject;
            comp.常态 = 常态组.gameObject;
            comp.名称 = 选中名称;
            comp.设置选中(i == 1);
            常态名称.text = 分类名[i];
            选中名称.text = 分类名[i];
            分类按钮[i] = comp;
        }

        // 15 法宝标题
        图("法宝标题线_左", 界面, "V04_0010_菱形标题线_左_14x15", 480, 781, 14, 15);
        var 法宝标题 = 文字("字_法宝", 界面, 505, 774, 56, 28, 26, 墨色);
        挂多语言(法宝标题, 755);
        图("法宝标题线_右", 界面, "V05_0060_菱形标题线_右_459x1", 578, 788, 459, 1);

        // 16-20 法宝滚动区
        var 滚动 = 节点("法宝滚动", 界面, 469, 830, 980, 178);
        var sr = 滚动.gameObject.AddComponent<ScrollRect>();
        var 视口 = 节点("Viewport", 滚动, 0, 0, 980, 178);
        视口.gameObject.AddComponent<RectMask2D>();
        var 内容 = 节点("法宝列表", 视口, 0, 0, 148, 178);
        var 布局 = 内容.gameObject.AddComponent<HorizontalLayoutGroup>();
        布局.childAlignment = TextAnchor.MiddleLeft;
        布局.spacing = 44;
        布局.childControlWidth = false;
        布局.childControlHeight = false;
        布局.childForceExpandWidth = false;
        布局.childForceExpandHeight = false;
        var 适配 = 内容.gameObject.AddComponent<ContentSizeFitter>();
        适配.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        适配.verticalFit = ContentSizeFitter.FitMode.Unconstrained;
        sr.viewport = 视口;
        sr.content = 内容;
        sr.horizontal = true;
        sr.vertical = false;
        sr.movementType = ScrollRect.MovementType.Clamped;
        sr.inertia = true;
        sr.scrollSensitivity = 30;

        // 22 左侧法宝栏
        图("左侧山水底", 界面, "V05_0088_左侧山水底_389x652", 15, 82, 389, 652);
        图("左侧投影", 界面, "V05_0089_左侧投影_397x659", 15, 82, 397, 659);
        图("左侧金色分隔线", 界面, "V05_0090_左侧金色分隔线_2x652", 402, 82, 2, 652);
        var 左装备 = 节点("左装备COntent", 界面, 37, 106, 343, 652);
        var 左布局 = 左装备.gameObject.AddComponent<VerticalLayoutGroup>();
        左布局.childAlignment = TextAnchor.UpperLeft;
        左布局.spacing = 10;
        左布局.childControlWidth = false;
        左布局.childControlHeight = false;
        左布局.childForceExpandWidth = false;
        左布局.childForceExpandHeight = false;

        // 27 右侧法宝栏
        图("右侧山水底", 界面, "V05_0110_右侧山水底_389x652", 1516, 82, 389, 652);
        图("右侧投影", 界面, "V05_0111_右侧投影_397x659", 1508, 82, 397, 659);
        图("右侧金色分隔线", 界面, "V05_0090_左侧金色分隔线_2x652", 1516, 82, 2, 652);
        var 右装备 = 节点("右装备COntent", 界面, 1540, 106, 343, 652);
        var 右布局 = 右装备.gameObject.AddComponent<VerticalLayoutGroup>();
        右布局.childAlignment = TextAnchor.UpperLeft;
        右布局.spacing = 10;
        右布局.childControlWidth = false;
        右布局.childControlHeight = false;
        右布局.childForceExpandWidth = false;
        右布局.childForceExpandHeight = false;

        // 21 标题栏
        图("顶栏山水", 界面, "V04_0028_顶栏山水_1920x91", 0, 0, 1920, 91);
        图("标题金菱", 界面, "V04_0029_标题金菱_34x34", 43, 26, 34, 34);
        图("顶栏游丝纹", 界面, "V04_0030_顶栏游丝纹_534x67", 1381, 9, 534, 67);
        var 标题 = 文字("字_城墙", 界面, 88, 14, 140, 56, 42, 侧栏金);
        挂多语言(标题, 317);

        var 详情按钮 = 按钮("详情按钮", 界面, 1606, 25, 92, 31);
        图("图标_详情", 详情按钮.transform, "V05_0083_图标_详情_31x31", 0, 0, 31, 31);
        var 详情字 = 文字("字_详情", 详情按钮.transform, 40, 4, 52, 22, 22, 侧栏金);
        挂多语言(详情字, 731);
        图("顶栏分隔线", 界面, "V05_0085_顶栏分隔线_1x19", 1725, 31, 1, 19);

        var 退出按钮 = 按钮("退出按钮", 界面, 1753, 25, 92, 31);
        图("图标_退出", 退出按钮.transform, "V04_0032_图标_退出_31x31", 0, 0, 31, 31);
        var 退出字 = 文字("字_退出", 退出按钮.transform, 40, 5, 52, 21, 22, 侧栏金);
        挂多语言(退出字, 732);

        // 32 边框
        图("金色细框", 界面, "V04_0061_金色细框_1902x1062", 9, 9, 1902, 1062);
        图("角花_右上", 界面, "V04_0062_角花_右上_98x70", 1807, 15, 98, 70);
        图("角花_左下", 界面, "V04_0063_角花_左下_98x70", 15, 995, 98, 70);
        图("角花_右下", 界面, "V04_0064_角花_右下_98x70", 1807, 995, 98, 70);

        // 拖拽跟随图标：和法宝 icon 一样大，中心跟手
        var 鼠标 = 节点("鼠标Image", 界面, 0, 0, 100, 100);
        鼠标.anchorMin = Vector2.zero;
        鼠标.anchorMax = Vector2.zero;
        鼠标.pivot = new Vector2(0.5f, 0.5f);
        var 鼠标图 = 鼠标.gameObject.AddComponent<Image>();
        鼠标图.raycastTarget = false;
        鼠标图.color = Color.white;
        鼠标.gameObject.SetActive(false);

        // 法宝详情弹窗
        var 弹窗 = 生成法宝详情弹窗(界面);

        // 旧介绍面板
        GameObject 详情Content = null;
        var 详情prefab = AssetDatabase.LoadAssetAtPath<GameObject>(详情窗口路径);
        if (详情prefab != null)
        {
            var obj = (GameObject)PrefabUtility.InstantiatePrefab(详情prefab, root.transform);
            obj.name = "详情Content";
            var 详情Canvas = obj.GetComponentInChildren<Canvas>(true);
            if (详情Canvas != null) 详情Canvas.sortingOrder = 5;
            var 详情Scaler = obj.GetComponentInChildren<CanvasScaler>(true);
            if (详情Scaler != null) 详情Scaler.enabled = false;
            obj.SetActive(false);
            详情Content = obj;
        }
        else
        {
            Debug.LogError("找不到旧介绍面板预制体：" + 详情窗口路径);
        }

        // 组件绑定
        var comp界面 = root.AddComponent<城墙界面>();
        comp界面.详情Content = 详情Content;
        comp界面.详情Button = 详情按钮;
        comp界面.exitbutton = 退出按钮;
        comp界面.墙名 = 墙名;
        comp界面.等级 = 等级;
        comp界面.生命值 = 生命值;
        comp界面.防御 = 防御;
        comp界面.品质 = 品质;
        comp界面.品质标签 = 品质标签.GetComponent<Image>();
        comp界面.灵石余额 = 灵石余额;
        comp界面.升级消耗 = 升级消耗;
        comp界面.当前等级 = 当前等级;
        comp界面.目标等级 = 目标等级;
        comp界面.升级数量 = 升级数量;
        comp界面.升级按钮字 = 升级按钮字;
        comp界面.升级button = 升级按钮;
        comp界面.档位按钮 = 档位按钮;
        comp界面.分类按钮 = 分类按钮;
        comp界面.左装备COntent = 左装备.gameObject;
        comp界面.右装备COntent = 右装备.gameObject;
        comp界面.列表Content = 内容.gameObject;
        comp界面.ScrollView = sr;
        comp界面.鼠标Image = 鼠标图;
        comp界面.canvasRectTransform = canvasRt;
        comp界面.城墙法宝详情弹窗 = 弹窗;

        整理层级(界面);

        PrefabUtility.SaveAsPrefabAsset(root, 界面路径);
        Object.DestroyImmediate(root);
    }

    /// <summary>
    /// 把平铺在「界面」下的节点按功能收进父节点，方便在 Hierarchy 里看。
    /// 父节点和「界面」同尺寸同锚点，子节点 anchoredPosition 不变，渲染顺序按分组顺序保持不变。
    /// </summary>
    static void 整理层级(Transform 界面)
    {
        var 分组表 = new (string 名, string[] 成员)[]
        {
            ("01_背景装饰", new[]
            {
                "全屏底色", "底部分隔线", "主区金色分隔线", "宣纸底色", "国画主景", "国画留白_上", "国画留白_下",
                "法宝宣纸底", "浅墨山水", "面板分隔线",
                "左侧山水底", "左侧投影", "左侧金色分隔线", "右侧山水底", "右侧投影", "右侧金色分隔线"
            }),
            ("02_城墙信息", new[]
            {
                "菱形标题线_左", "墙名", "等级", "菱形标题线_右", "品质标签",
                "属性渐变底", "字_生命值", "生命值", "属性分隔线_1", "字_防御", "防御", "属性分隔线_2",
                "字_升级灵石", "灵石余额", "斜线", "升级消耗"
            }),
            ("03_升级区", new[]
            {
                "档位按钮底槽", "档位按钮_1", "档位按钮_10", "档位按钮_100", "档位按钮_1000", "档位按钮_10000",
                "等级前缀", "当前等级", "箭头_升级趋向", "目标等级", "升级按钮", "升级数量"
            }),
            ("04_法宝区", new[]
            {
                "分类按钮_混沌至宝", "分类按钮_先天至宝", "分类按钮_功德至宝",
                "法宝标题线_左", "字_法宝", "法宝标题线_右", "法宝滚动"
            }),
            ("05_装备槽", new[] { "左装备COntent", "右装备COntent" }),
            ("06_顶栏", new[] { "顶栏山水", "标题金菱", "顶栏游丝纹", "字_城墙", "详情按钮", "顶栏分隔线", "退出按钮" }),
            ("07_边框", new[] { "金色细框", "角花_右上", "角花_左下", "角花_右下" }),
            ("08_覆盖层", new[] { "鼠标Image", "城墙法宝详情弹窗" })
        };

        var 组表 = new Dictionary<string, Transform>();
        foreach (var 组 in 分组表)
        {
            组表[组.名] = 节点(组.名, 界面, 0, 0, 1920, 1080);
        }

        // 按原 sibling 顺序搬运，保证组内绘制顺序和之前一致
        var 原顺序 = new List<Transform>();
        foreach (Transform t in 界面) 原顺序.Add(t);

        int 搬运数 = 0;
        foreach (var t in 原顺序)
        {
            if (组表.ContainsKey(t.name)) continue;
            Transform 目标 = null;
            foreach (var 组 in 分组表)
            {
                if (System.Array.IndexOf(组.成员, t.name) >= 0) { 目标 = 组表[组.名]; break; }
            }
            if (目标 == null)
            {
                Debug.LogWarning("整理层级：节点没有归组 → " + t.name);
                continue;
            }
            t.SetParent(目标, false);
            搬运数++;
        }

        Debug.Log("整理层级完成，归组节点 " + 搬运数 + " 个，分组 " + 分组表.Length + " 个");
    }

    static 城墙法宝详情弹窗 生成法宝详情弹窗(Transform 父)
    {
        var 弹窗 = 节点("城墙法宝详情弹窗", 父, 0, 0, 1920, 1080);
        var comp = 弹窗.gameObject.AddComponent<城墙法宝详情弹窗>();

        var 遮罩 = 按钮("遮罩", 弹窗, 0, 0, 1920, 1080);
        var 遮罩图 = (Image)遮罩.targetGraphic;
        遮罩图.sprite = 取图("弹窗遮罩");
        遮罩图.color = Color.white;

        var bg = 节点("bg", 弹窗, 624, 95, 673, 890);
        var 底板 = 图("弹窗底板与金色外框", bg, "V04_0195_弹窗底板与金色外框_670x887", 1, 2, 670, 887);
        var 底板图 = 底板.GetComponent<Image>();
        // 没有升级信息时弹窗要变矮，九宫格拉伸才不会把边框角压变形
        底板图.type = Image.Type.Sliced;
        图("弹窗顶栏", bg, "V04_0196_弹窗顶栏_652x72", 9, 9, 652, 72);
        图("标题金菱", bg, "V04_0197_标题金菱_30x30", 37, 29, 30, 30);
        var 标题 = 文字("字_法宝详情", bg, 87, 26, 151, 36, 30, 侧栏金);
        挂多语言(标题, 320);

        var 关闭按钮 = 按钮("关闭按钮", bg, 598, 27, 34, 34);
        图("图标_关闭", 关闭按钮.transform, "V04_0199_图标_关闭_34x34", 0, 0, 34, 34);

        图("法宝画卷", bg, "V04_0200_法宝画卷_652x797", 9, 81, 652, 797);
        var 画卷 = bg.Find("法宝画卷");

        var 品质框 = 图("品质框", bg, "V04_0201_品质框_洪品_144x144", 45, 113, 144, 144);
        var icon = 空图("图标", bg, 63, 128, 109, 109);
        var 名称 = 文字("名称", bg, 210, 113, 148, 43, 30, 墨色);
        var 等级 = 文字("等级", bg, 355, 121, 90, 25, 23, 墨色);
        var 标签 = 图("品质标签", bg, "V04_0204_品质标签_洪品_57x28", 459, 120, 57, 28);
        var 品质字 = 文字("品质字", 标签, 0, 0, 57, 28, 17, 侧栏金, TextAlignmentOptions.Center);
        var 介绍 = 文字("介绍", bg, 210, 166, 383, 84, 21, 正文, TextAlignmentOptions.TopLeft, true);

        图("效果标题线_左", bg, "V04_0010_菱形标题线_左_14x15", 60, 295, 14, 15);
        var 效果标题 = 文字("字_法宝效果", bg, 85, 290, 140, 26, 24, 墨色);
        挂多语言(效果标题, 322);
        图("效果标题线_右", bg, "V04_0210_菱形标题线_右_224x1", 206, 302, 224, 1);
        var 效果info = 文字("效果info", bg, 55, 331, 540, 29, 22, 正文, TextAlignmentOptions.Left, true);
        var 效果无 = 文字("效果无", bg, 55, 331, 540, 29, 22, 正文);
        var 效果tip = 文字("效果tip", bg, 58, 371, 400, 21, 18, 标金);
        挂多语言(效果tip, 324);

        图("升级奖励底", bg, "V04_0214_升级奖励底_570x61", 50, 420, 570, 61);
        图("菱形装饰", bg, "V04_0215_菱形装饰_18x18", 71, 441, 18, 18);
        var 升级奖励 = 文字("升级奖励", bg, 106, 438, 500, 28, 22, 标金);

        var 升级信息 = 节点("升级信息", bg, 0, 0, 673, 890);
        图("升级信息标题线_左", 升级信息, "V04_0010_菱形标题线_左_14x15", 60, 521, 14, 15);
        var 升级信息标题 = 文字("字_升级信息", 升级信息, 85, 516, 140, 26, 24, 墨色);
        挂多语言(升级信息标题, 323);
        图("升级信息标题线_右", 升级信息, "V04_0220_菱形标题线_右_224x1", 206, 528, 224, 1);
        var 升级计数 = 文字("升级计数", 升级信息, 430, 516, 100, 26, 22, 正文, TextAlignmentOptions.Right);
        var 已达成 = 文字("已达成", 升级信息, 540, 518, 60, 21, 18, 标金, TextAlignmentOptions.Center);
        挂多语言(已达成, 757);

        var 升级信息Content = 节点("升级信息Content", 升级信息, 50, 560, 570, 280);
        var 列表布局 = 升级信息Content.gameObject.AddComponent<VerticalLayoutGroup>();
        列表布局.childAlignment = TextAnchor.UpperLeft;
        列表布局.spacing = 0;
        列表布局.childControlWidth = false;
        列表布局.childControlHeight = false;
        列表布局.childForceExpandWidth = false;
        列表布局.childForceExpandHeight = false;

        comp.maskButton = 遮罩;
        comp.ExitButton = 关闭按钮;
        comp.bg = bg;
        comp.弹窗底板 = 底板图;
        comp.法宝画卷 = (RectTransform)画卷;
        comp.品质框 = 品质框.GetComponent<Image>();
        comp.image = icon.GetComponent<Image>();
        comp.name = 名称;
        comp.level = 等级;
        comp.品质标签 = 标签.GetComponent<Image>();
        comp.品质字 = 品质字;
        comp.desc = 介绍;
        comp.效果info = 效果info;
        comp.效果无 = 效果无;
        comp.效果tip = 效果tip.gameObject;
        comp.升级奖励 = 升级奖励;
        comp.升级信息 = 升级信息.gameObject;
        comp.升级信息Content = 升级信息Content.gameObject;
        comp.升级计数 = 升级计数;

        弹窗.gameObject.SetActive(false);
        return comp;
    }

    #endregion

    #region 预览

    static Sprite 城墙图标(string 名)
    {
        return AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/Sprite/城墙icon/" + 名 + ".png");
    }

    static Sprite 预览品质框(string 品质)
    {
        return AssetDatabase.LoadAssetAtPath<Sprite>(品质框目录 + 品质 + ".png");
    }

    static Sprite 预览品质标签(string 品质)
    {
        switch (品质)
        {
            case "宙品": return 取图("V05_0095_品质标签_宙品_50x26");
            case "洪品": return 取图("V05_0108_品质标签_洪品_50x26");
            case "荒品": return 取图("V05_0012_品质标签_荒品_60x30");
        }
        return null;
    }

    static void 填装备槽(GameObject 容器, string[] 名, int[] 等级, string[] 品质)
    {
        foreach (Transform 旧 in 容器.transform)
        {
            Object.DestroyImmediate(旧.gameObject);
        }
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(预制体目录 + "城墙装备item.prefab");
        for (int i = 0; i < 名.Length; i++)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, 容器.transform);
            var c = go.GetComponent<城墙装备item>();
            c.content.SetActive(true);
            c.suo.SetActive(false);
            c.icon.sprite = 城墙图标(名[i]);
            c.Name.text = 名[i];
            c.level.text = "Lv. " + 等级[i];
            c.品质框.sprite = 预览品质框(品质[i]);
            c.品质标签.sprite = 预览品质标签(品质[i]);
            c.品质字.text = 品质[i];
        }
    }

    static void 填法宝行(GameObject 容器, string[] 名, int[] 等级, bool[] 已装)
    {
        foreach (Transform 旧 in 容器.transform)
        {
            Object.DestroyImmediate(旧.gameObject);
        }
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(预制体目录 + "城墙法宝item.prefab");
        for (int i = 0; i < 名.Length; i++)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, 容器.transform);
            var c = go.GetComponent<城墙法宝item>();
            c.品质框.sprite = 预览品质框("洪品");
            c.icon.sprite = 城墙图标(名[i]);
            c.name.text = 名[i];
            c.level.text = "Lv. " + 等级[i];
            c.等级底.SetActive(true);
            c.未解锁.SetActive(false);
            c.已装配.SetActive(已装[i]);
        }
    }

    [MenuItem("工具/预览城墙界面")]
    public static void 预览()
    {
        const string 预览场景 = "Assets/城墙预览临时.unity";
        var 旧场景 = UnityEditor.SceneManagement.EditorSceneManager.GetSceneByPath(预览场景);
        if (旧场景.IsValid() && 旧场景.isLoaded)
        {
            UnityEditor.SceneManagement.EditorSceneManager.CloseScene(旧场景, true);
        }
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(预览场景) != null)
        {
            AssetDatabase.DeleteAsset(预览场景);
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

        var c界面 = inst.GetComponent<城墙界面>();
        c界面.墙名.text = "太初遗垣";
        c界面.等级.text = "Lv. 82";
        c界面.生命值.text = "1931亿";
        c界面.防御.text = "16,002,000";
        c界面.灵石余额.text = "3961亿";
        c界面.升级消耗.text = "500万";
        c界面.当前等级.text = "82";
        c界面.目标等级.text = "83";
        c界面.升级按钮字.text = "升1级";
        c界面.品质.text = "荒品";
        c界面.品质标签.sprite = 预览品质标签("荒品");

        填装备槽(c界面.左装备COntent,
            new[] { "不灭玄石", "九曲黄河阵", "土灵珠", "永恒之火" },
            new[] { 2463, 2464, 2505, 313 },
            new[] { "宙品", "宙品", "宙品", "洪品" });
        填装备槽(c界面.右装备COntent,
            new[] { "不朽魂晶", "不周山柱", "玄黄之气", "天命罗盘" },
            new[] { 336, 316, 309, 2406 },
            new[] { "洪品", "洪品", "洪品", "宙品" });
        填法宝行(c界面.列表Content,
            new[] { "轮回印记", "永恒之火", "玄黄之气", "不周山柱", "不朽魂晶" },
            new[] { 337, 313, 309, 316, 336 },
            new[] { false, true, true, true, true });

        // 法宝详情弹窗（永恒之火样本）
        var 弹窗 = c界面.城墙法宝详情弹窗;
        弹窗.gameObject.SetActive(true);
        弹窗.品质框.sprite = 预览品质框("洪品");
        弹窗.品质标签.sprite = 预览品质标签("洪品");
        弹窗.image.sprite = 城墙图标("永恒之火");
        弹窗.name.text = "永恒之火";
        弹窗.level.text = "Lv. 313";
        弹窗.品质字.text = "洪品";
        弹窗.desc.text = "混沌中诞生的天地不灭神火，生生不息，\n永恒不灭，可焚尽一切邪祟污秽，\n净化世间万恶。";
        弹窗.效果info.text = "每击杀一个敌人，英雄伤害增加0.5%";
        弹窗.效果info.gameObject.SetActive(true);
        弹窗.效果无.gameObject.SetActive(false);
        弹窗.效果tip.SetActive(true);
        弹窗.升级奖励.text = "升级奖励: <color=green>100%</color>最大生命值";
        弹窗.升级信息.SetActive(true);
        弹窗.升级计数.text = "5 / 5";

        foreach (Transform 旧 in 弹窗.升级信息Content.transform)
        {
            Object.DestroyImmediate(旧.gameObject);
        }
        var 行prefab = AssetDatabase.LoadAssetAtPath<GameObject>(预制体目录 + "城墙道具升级信息item.prefab");
        int[] 行等级 = { 3, 6, 10, 15, 25 };
        string[] 行文案 =
        {
            "击杀敌人增伤效果增加10%", "击杀敌人增伤效果增加25%", "击杀敌人增伤效果增加45%",
            "击杀敌人增伤效果增加80%", "击杀敌人增伤效果增加120%"
        };
        for (int i = 0; i < 5; i++)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(行prefab, 弹窗.升级信息Content.transform);
            var c = go.GetComponent<城墙道具升级信息item>();
            c.level.text = "Lv." + 行等级[i];
            c.info.text = 行文案[i];
            c.对勾.gameObject.SetActive(true);
        }

        UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene, 预览场景);
        Debug.Log("城墙界面预览场景已生成：" + 预览场景);
    }

    #endregion
}
