using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEditor;

public class BuildLZFPanel
{
    const string SD = "Assets/Resources/Sprite/领主府新/";
    static TMP_FontAsset Font;

    static Sprite S(string n) { return AssetDatabase.LoadAssetAtPath<Sprite>(SD + n + ".png"); }
    static RectTransform R(string n, Transform p) { var go = new GameObject(n, typeof(RectTransform)); go.transform.SetParent(p, false); return (RectTransform)go.transform; }
    static void P(RectTransform rt, float x, float y, float w, float h)
    {
        rt.anchorMin = new Vector2(0, 1); rt.anchorMax = new Vector2(0, 1); rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = new Vector2(x, -y); rt.sizeDelta = new Vector2(w, h);
    }
    static Image Img(string n, Transform p, string sprite, float x, float y, float w, float h, bool ray = false)
    {
        var rt = R(n, p); P(rt, x, y, w, h);
        var i = rt.gameObject.AddComponent<Image>();
        i.sprite = S(sprite); i.raycastTarget = ray; i.type = Image.Type.Simple;
        return i;
    }
    static TextMeshProUGUI Txt(string n, Transform p, string s, float x, float y, float w, float h, float size, string hex, TextAlignmentOptions al, int key = 0)
    {
        var rt = R(n, p); P(rt, x, y, w, h);
        var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        t.font = Font; t.fontSharedMaterial = Font.material; t.text = s; t.fontSize = size;
        Color c; ColorUtility.TryParseHtmlString(hex, out c); t.color = c;
        t.alignment = al; t.enableWordWrapping = false; t.raycastTarget = false; t.enableAutoSizing = false;
        t.lineSpacing = 0;
        if (key > 0) { var m = t.gameObject.AddComponent<多语言Tool>(); m.text = t; m.多语言Key = key; }
        return t;
    }

    public static string Run()
    {
        AssetDatabase.Refresh();
        Font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath("0ccff17556e6aed418ae29e4834d6ce5"));
        var path = "Assets/Resources/Prefabs/Window/领主府/领主府界面.prefab";
        var c = PrefabUtility.LoadPrefabContents(path);
        var canvas = c.transform.Find("Canvas");
        var bg = canvas.Find("bg");
        var panel = bg.Find("建筑panel");
        while (panel.childCount > 0) UnityEngine.Object.DestroyImmediate(panel.GetChild(0).gameObject);
        var prt = (RectTransform)panel;
        prt.anchorMin = Vector2.zero; prt.anchorMax = Vector2.one; prt.offsetMin = Vector2.zero; prt.offsetMax = Vector2.zero;

        // 整张底图（含左侧列表底、资源条、升级材料栏、外框）
        var 底图 = Img("建筑_合并底图", panel, "027_建筑_合并底图_1920x1080", 0, 0, 1920, 1080);
        底图.rectTransform.anchorMin = Vector2.zero; 底图.rectTransform.anchorMax = Vector2.one;
        底图.rectTransform.offsetMin = Vector2.zero; 底图.rectTransform.offsetMax = Vector2.zero;

        // 建筑详情区
        var icon = Img("icon", panel, "039_建筑_聚贤阁_455x331", 1240, 225, 455, 331);
        Img("建筑等级印底", panel, "041_建筑等级印底_81x38", 652, 298, 81, 38);
        var 升级表 = Img("升级表", panel, "042_升级表_聚贤阁_1391x289", 461, 587, 1391, 289);

        var 建筑名 = Txt("建筑名", panel, "聚贤阁", 473, 292, 200, 47, 34, "#8C6A2F", TextAlignmentOptions.Left);
        var 建筑等级 = Txt("建筑等级", panel, "13", 664, 302, 57, 27, 23, "#FFF2D0", TextAlignmentOptions.Center);
        var info = Txt("info", panel, "", 473, 373, 500, 85, 25, "#1B302D", TextAlignmentOptions.TopLeft);
        info.enableWordWrapping = true; info.lineSpacing = 18;

        // 资源条
        Txt("字_矿石", panel, "矿石", 523, 111, 46, 27, 23, "#1B302D", TextAlignmentOptions.Center, 40);
        var 矿石数量 = Txt("矿石数量", panel, "", 583, 109, 80, 31, 26, "#203830", TextAlignmentOptions.Center);
        var 矿石速度 = Txt("矿石速度", panel, "", 523, 146, 62, 23, 20, "#157561", TextAlignmentOptions.Center);
        Txt("道年1", panel, "/ 道年", 585, 146, 54, 23, 20, "#6E7668", TextAlignmentOptions.Center);
        Txt("字_玄铁", panel, "玄铁", 805, 111, 46, 27, 23, "#1B302D", TextAlignmentOptions.Center, 39);
        var 玄铁数量 = Txt("玄铁数量", panel, "", 865, 109, 80, 31, 26, "#203830", TextAlignmentOptions.Center);
        var 玄铁速度 = Txt("玄铁速度", panel, "", 805, 146, 62, 23, 20, "#157561", TextAlignmentOptions.Center);
        Txt("道年2", panel, "/ 道年", 867, 146, 55, 23, 20, "#6E7668", TextAlignmentOptions.Center);
        Txt("字_玉髓", panel, "玉髓", 1088, 111, 46, 27, 23, "#1B302D", TextAlignmentOptions.Center, 38);
        var 玉髓数量 = Txt("玉髓数量", panel, "", 1148, 109, 80, 31, 26, "#203830", TextAlignmentOptions.Center);
        var 玉髓速度 = Txt("玉髓速度", panel, "", 1088, 146, 62, 23, 20, "#157561", TextAlignmentOptions.Center);
        Txt("道年3", panel, "/ 道年", 1150, 146, 54, 23, 20, "#6E7668", TextAlignmentOptions.Center);
        Txt("字_功德", panel, "功德", 1373, 111, 46, 27, 23, "#1B302D", TextAlignmentOptions.Center, 35);
        var 功德数量 = Txt("功德数量", panel, "", 1433, 109, 109, 31, 26, "#203830", TextAlignmentOptions.Center);
        var 功德速度 = Txt("功德速度", panel, "", 1373, 146, 100, 23, 20, "#157561", TextAlignmentOptions.Center);
        Txt("道年4", panel, "/ 道年", 1473, 146, 54, 23, 20, "#6E7668", TextAlignmentOptions.Center);
        Txt("字_灵石", panel, "灵石", 1690, 126, 46, 27, 23, "#1B302D", TextAlignmentOptions.Center, 37);
        var 灵石数量 = Txt("灵石数量", panel, "", 1750, 124, 94, 31, 26, "#203830", TextAlignmentOptions.Center);

        // 升级效果表：表头 + 当前/升级后 + 数值列
        Txt("字_招募品质概率", panel, "招募品质概率　　— 表示未列出", 1568, 589, 284, 23, 20, "#6E7668", TextAlignmentOptions.Center);
        var 左表等级当前 = Txt("左表当前", panel, "13 级", 502, 766, 70, 26, 22, "#1B302D", TextAlignmentOptions.Center, 780);
        Txt("左表当前字", panel, "当前", 559, 768, 40, 23, 20, "#1B302D", TextAlignmentOptions.Center, 778);
        var 右表等级当前 = Txt("右表当前", panel, "13 级", 1212, 766, 70, 26, 22, "#1B302D", TextAlignmentOptions.Center, 780);
        Txt("右表当前字", panel, "当前", 1268, 768, 40, 23, 20, "#1B302D", TextAlignmentOptions.Center, 778);
        var 左表等级升级后 = Txt("左表升级后", panel, "14 级", 492, 830, 70, 26, 22, "#17634F", TextAlignmentOptions.Center, 780);
        Txt("左表升级后字", panel, "升级后", 549, 832, 60, 23, 20, "#17634F", TextAlignmentOptions.Center, 779);
        var 右表等级升级后 = Txt("右表升级后", panel, "14 级", 1202, 830, 70, 26, 22, "#17634F", TextAlignmentOptions.Center, 780);
        Txt("右表升级后字", panel, "升级后", 1258, 832, 60, 23, 20, "#17634F", TextAlignmentOptions.Center, 779);

        // 品质列头
        Txt("左_地品", panel, "地品", 680, 707, 46, 27, 23, "#306487", TextAlignmentOptions.Center);
        Txt("左_天品", panel, "天品", 805, 707, 46, 27, 23, "#764F8A", TextAlignmentOptions.Center);
        Txt("左_宇品", panel, "宇品", 930, 707, 46, 27, 23, "#98631B", TextAlignmentOptions.Center);
        Txt("左_宙品", panel, "宙品", 1056, 707, 46, 27, 23, "#A53E68", TextAlignmentOptions.Center);
        Txt("右_宇品", panel, "宇品", 1389, 707, 46, 27, 23, "#98631B", TextAlignmentOptions.Center);
        Txt("右_宙品", panel, "宙品", 1515, 707, 46, 27, 23, "#A53E68", TextAlignmentOptions.Center);
        Txt("右_洪品", panel, "洪品", 1640, 707, 46, 27, 23, "#AA3726", TextAlignmentOptions.Center);
        Txt("右_荒品", panel, "荒品", 1765, 707, 46, 27, 23, "#4D5588", TextAlignmentOptions.Center);

        // 数值列（运行时由脚本/表逻辑填充，这里放美术样例）
        Txt("左_当前_地", panel, "—", 690, 764, 26, 31, 26, "#6E7668", TextAlignmentOptions.Center);
        Txt("左_当前_天", panel, "64%", 802, 764, 52, 31, 26, "#1B302D", TextAlignmentOptions.Center);
        Txt("左_当前_宇", panel, "30%", 927, 764, 52, 31, 26, "#1B302D", TextAlignmentOptions.Center);
        Txt("左_当前_宙", panel, "6%", 1060, 764, 38, 31, 26, "#1B302D", TextAlignmentOptions.Center);
        Txt("左_升级_地", panel, "—", 690, 828, 26, 31, 26, "#6E7668", TextAlignmentOptions.Center);
        Txt("左_升级_天", panel, "57%", 802, 828, 52, 31, 26, "#1B302D", TextAlignmentOptions.Center);
        Txt("左_升级_宇", panel, "35%", 927, 828, 52, 31, 26, "#157561", TextAlignmentOptions.Center);
        Txt("左_升级_宇箭头", panel, "↑", 982, 828, 8, 19, 16, "#387558", TextAlignmentOptions.Center);
        Txt("左_升级_宙", panel, "8%", 1060, 828, 38, 31, 26, "#157561", TextAlignmentOptions.Center);
        Txt("左_升级_宙箭头", panel, "↑", 1101, 828, 8, 19, 16, "#387558", TextAlignmentOptions.Center);
        Txt("右_当前_宇", panel, "64%", 1386, 764, 52, 31, 26, "#1B302D", TextAlignmentOptions.Center);
        Txt("右_当前_宙", panel, "30%", 1512, 764, 52, 31, 26, "#1B302D", TextAlignmentOptions.Center);
        Txt("右_当前_洪", panel, "6%", 1644, 764, 38, 31, 26, "#1B302D", TextAlignmentOptions.Center);
        Txt("右_当前_荒", panel, "—", 1775, 764, 26, 31, 26, "#6E7668", TextAlignmentOptions.Center);
        Txt("右_升级_宇", panel, "56.5%", 1376, 828, 72, 31, 26, "#1B302D", TextAlignmentOptions.Center);
        Txt("右_升级_宙", panel, "35%", 1512, 828, 52, 31, 26, "#157561", TextAlignmentOptions.Center);
        Txt("右_升级_宙箭头", panel, "↑", 1567, 828, 8, 19, 16, "#387558", TextAlignmentOptions.Center);
        Txt("右_升级_洪", panel, "8%", 1644, 828, 38, 31, 26, "#157561", TextAlignmentOptions.Center);
        Txt("右_升级_洪箭头", panel, "↑", 1685, 828, 8, 19, 16, "#387558", TextAlignmentOptions.Center);
        Txt("右_升级_荒", panel, "—", 1775, 828, 26, 31, 26, "#6E7668", TextAlignmentOptions.Center);

        // 升级材料
        Txt("字_持有所需", panel, "持有 / 所需", 518, 997, 93, 22, 19, "#586759", TextAlignmentOptions.Center, 777);
        var 材料contentRt = R("升级材料content", panel); P(材料contentRt, 745, 952, 720, 74);
        var hl = 材料contentRt.gameObject.AddComponent<HorizontalLayoutGroup>();
        hl.childAlignment = TextAnchor.MiddleLeft; hl.spacing = 58; hl.childForceExpandWidth = false; hl.childForceExpandHeight = false;
        hl.childControlWidth = false; hl.childControlHeight = false;

        // 升级按钮
        var 升级按钮Rt = R("升级Button", panel); P(升级按钮Rt, 1633, 946, 224, 64);
        var 升级按钮底 = 升级按钮Rt.gameObject.AddComponent<Image>(); 升级按钮底.sprite = S("046_按钮_金色_224x64"); 升级按钮底.raycastTarget = true;
        var 升级按钮 = 升级按钮Rt.gameObject.AddComponent<Button>(); 升级按钮.transition = Selectable.Transition.None; 升级按钮.targetGraphic = 升级按钮底;
        var 提亮 = 升级按钮Rt.gameObject.AddComponent<UI提亮>(); 提亮.提亮材质 = AssetDatabase.LoadAssetAtPath<Material>("Assets/Shaders/UIBrightness.mat");
        var 升级文字 = Txt("文字", 升级按钮Rt, "升级", 0, 0, 224, 64, 27, "#FFF4D7", TextAlignmentOptions.Center, 775);
        var 材料不足 = Txt("材料不足", panel, "材料不足", 1705, 1011, 80, 23, 20, "#9B492F", TextAlignmentOptions.Center, 776);

        // 建筑列表（Scroll View）
        var 列表Rt = R("建筑列表", panel); P(列表Rt, 30, 183, 390, 860);
        var scroll = 列表Rt.gameObject.AddComponent<ScrollRect>();
        var vpRt = R("Viewport", 列表Rt); vpRt.anchorMin = Vector2.zero; vpRt.anchorMax = Vector2.one; vpRt.offsetMin = Vector2.zero; vpRt.offsetMax = Vector2.zero;
        var vpImg = vpRt.gameObject.AddComponent<Image>(); vpImg.color = new Color(1, 1, 1, 0.004f);
        vpRt.gameObject.AddComponent<RectMask2D>();
        var contentRt = R("Content", vpRt); contentRt.anchorMin = new Vector2(0, 1); contentRt.anchorMax = new Vector2(1, 1); contentRt.pivot = new Vector2(0.5f, 1);
        contentRt.anchoredPosition = Vector2.zero; contentRt.sizeDelta = new Vector2(0, 0);
        var vl = contentRt.gameObject.AddComponent<VerticalLayoutGroup>();
        vl.childAlignment = TextAnchor.UpperCenter; vl.spacing = 11; vl.childForceExpandWidth = false; vl.childForceExpandHeight = false;
        vl.childControlWidth = false; vl.childControlHeight = false;
        var fitter = contentRt.gameObject.AddComponent<ContentSizeFitter>(); fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        scroll.content = contentRt; scroll.viewport = vpRt; scroll.horizontal = false; scroll.vertical = true; scroll.movementType = ScrollRect.MovementType.Clamped;

        // 效果容器（保留旧逻辑：概率/数值升级效果item 仍从这里实例化）
        var 当前效果content = R("当前效果content", panel); P(当前效果content, 664, 762, 496, 34);
        var 当前hl = 当前效果content.gameObject.AddComponent<HorizontalLayoutGroup>();
        当前hl.childAlignment = TextAnchor.MiddleLeft; 当前hl.spacing = 30; 当前hl.childForceExpandWidth = false; 当前hl.childForceExpandHeight = false; 当前hl.childControlWidth = false; 当前hl.childControlHeight = false;
        var 升级后效果content = R("升级后效果content", panel); P(升级后效果content, 664, 824, 496, 34);
        var 升级hl = 升级后效果content.gameObject.AddComponent<HorizontalLayoutGroup>();
        升级hl.childAlignment = TextAnchor.MiddleLeft; 升级hl.spacing = 30; 升级hl.childForceExpandWidth = false; 升级hl.childForceExpandHeight = false; 升级hl.childControlWidth = false; 升级hl.childControlHeight = false;

        // 绑定领主府字段
        var lzf = (MonoBehaviour)c.GetComponentInChildren<领主府>(true);
        void Set(string field, object v)
        {
            var f = lzf.GetType().GetField(field);
            if (f != null) f.SetValue(lzf, v);
        }
        Set("建筑panel", panel.gameObject);
        Set("建筑列表", contentRt.gameObject);
        Set("建筑名", 建筑名);
        Set("建筑等级", 建筑等级);
        Set("icon", icon);
        Set("info", info);
        Set("升级材料content", 材料contentRt.gameObject);
        Set("当前效果content", 当前效果content.gameObject);
        Set("升级效果content", 升级后效果content.gameObject);
        Set("升级按钮", 升级按钮);
        Set("聚贤阁等级文字", new TextMeshProUGUI[] { 左表等级当前, 右表等级当前, 左表等级升级后, 右表等级升级后 });
        Set("矿石数量", 矿石数量); Set("矿石速度", 矿石速度);
        Set("玄铁数量", 玄铁数量); Set("玄铁速度", 玄铁速度);
        Set("玉髓数量", 玉髓数量); Set("玉髓速度", 玉髓速度);
        Set("功德数量", 功德数量); Set("功德速度", 功德速度);
        Set("灵石数量", 灵石数量);
        Set("矿石数量RectTransform", 矿石数量.rectTransform); Set("矿石RectTransform", 矿石速度.rectTransform);
        Set("玄铁数量RectTransform", 玄铁数量.rectTransform); Set("玄铁RectTransform", 玄铁速度.rectTransform);
        Set("玉髓数量RectTransform", 玉髓数量.rectTransform); Set("玉髓RectTransform", 玉髓速度.rectTransform);
        Set("功德数量RectTransform", 功德数量.rectTransform); Set("功德RectTransform", 功德速度.rectTransform);

        PrefabUtility.SaveAsPrefabAsset(c, path);
        PrefabUtility.UnloadPrefabContents(c);
        return "panel rebuilt: children=" + panel.childCount;
    }
}
