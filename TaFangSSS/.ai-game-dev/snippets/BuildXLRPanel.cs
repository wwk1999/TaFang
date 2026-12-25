using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEditor;

public class BuildXLRPanel
{
    const string ART = "Assets/Art/美术终版/炼器_V03_八页UI精简拆分_Unity程序交接/程序交接/新增UI/";
    const string PREFAB_DIR = "Assets/Resources/Prefabs/Window/炼器/";
    static readonly string[] FOLDERS = { "00_合并底图/", "01_通用控件/", "02_品质与格位/", "03_炼器操作/", "04_弹窗与下拉/" };
    static readonly string[] 品质名 = { "黄品", "玄品", "地品", "天品", "宇品", "宙品", "洪品", "荒品" };
    static TMP_FontAsset Font;
    static Material BrightMat;

    static Sprite S(string name)
    {
        foreach (var f in FOLDERS)
        {
            var sp = AssetDatabase.LoadAssetAtPath<Sprite>(ART + f + name + ".png");
            if (sp != null) return sp;
        }
        Debug.LogWarning("[BuildXLR] sprite missing: " + name);
        return null;
    }

    static RectTransform R(string n, Transform p)
    {
        var go = new GameObject(n, typeof(RectTransform));
        go.transform.SetParent(p, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = new Vector2(0, 1); rt.anchorMax = new Vector2(0, 1); rt.pivot = new Vector2(0, 1);
        rt.localScale = Vector3.one;
        return rt;
    }

    static void P(RectTransform rt, float x, float y, float w, float h)
    {
        rt.anchoredPosition = new Vector2(x, -y);
        rt.sizeDelta = new Vector2(w, h);
    }

    static Image Img(string n, Transform p, string sprite, float x, float y, float w, float h, bool ray = false)
    {
        var rt = R(n, p); P(rt, x, y, w, h);
        var i = rt.gameObject.AddComponent<Image>();
        i.sprite = S(sprite); i.raycastTarget = ray; i.type = Image.Type.Simple;
        if (i.sprite == null) i.color = new Color(1, 1, 1, 0);
        return i;
    }

    static TextMeshProUGUI Txt(string n, Transform p, string s, float x, float y, float w, float h, float size, string hex, TextAlignmentOptions al, int key = 0, bool bold = false, bool auto = false)
    {
        var rt = R(n, p); P(rt, x, y, w, h);
        var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        t.font = Font; t.fontSharedMaterial = Font.material; t.text = s; t.fontSize = size;
        Color c; ColorUtility.TryParseHtmlString(hex, out c); t.color = c;
        t.alignment = al; t.enableWordWrapping = false; t.raycastTarget = false;
        t.lineSpacing = 0;
        if (auto) { t.enableAutoSizing = true; t.fontSizeMin = 12; t.fontSizeMax = size; }
        else t.enableAutoSizing = false;
        if (bold) t.fontStyle = FontStyles.Bold;
        if (key > 0) { var m = rt.gameObject.AddComponent<多语言Tool>(); m.text = t; m.多语言Key = key; }
        return t;
    }

    static Button Btn(string n, Transform p, string sprite, float x, float y, float w, float h, bool bright = true)
    {
        var rt = R(n, p); P(rt, x, y, w, h);
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = S(sprite); img.raycastTarget = true; img.type = Image.Type.Simple;
        var b = rt.gameObject.AddComponent<Button>();
        b.transition = Selectable.Transition.None; b.targetGraphic = img;
        if (bright)
        {
            var ui = rt.gameObject.AddComponent<UI提亮>();
            ui.提亮材质 = BrightMat;
        }
        return b;
    }

    static Button Hit(string n, Transform p, float x, float y, float w, float h)
    {
        var rt = R(n, p); P(rt, x, y, w, h);
        var img = rt.gameObject.AddComponent<Image>();
        img.color = new Color(0, 0, 0, 0); img.raycastTarget = true;
        var b = rt.gameObject.AddComponent<Button>();
        b.transition = Selectable.Transition.None; b.targetGraphic = img;
        return b;
    }

    static void Set(object target, string field, object v)
    {
        var f = target.GetType().GetField(field);
        if (f == null) { Debug.LogWarning("[BuildXLR] field missing: " + field); return; }
        f.SetValue(target, v);
    }

    static Sprite[] 品质标牌()
    {
        var arr = new Sprite[8];
        for (int i = 0; i < 8; i++) arr[i] = S("物品标牌_" + 品质名[i] + "_66x30");
        return arr;
    }

    static GameObject BuildDropdown(Transform parent, string name, float x, float y, string bgSprite, float w, float h, float viewH)
    {
        var rt = R(name, parent); P(rt, x, y, w, h);
        var bg = rt.gameObject.AddComponent<Image>();
        bg.sprite = S(bgSprite); bg.raycastTarget = true; bg.type = Image.Type.Simple;

        var scroll = rt.gameObject.AddComponent<ScrollRect>();
        scroll.horizontal = false; scroll.vertical = true; scroll.movementType = ScrollRect.MovementType.Clamped;

        var vp = R("Viewport", rt); P(vp, 31, 21, 172, viewH);
        var vpImg = vp.gameObject.AddComponent<Image>();
        vpImg.color = new Color(1, 1, 1, 0.004f); vpImg.raycastTarget = true;
        vp.gameObject.AddComponent<RectMask2D>();

        var content = R("Content", vp);
        content.anchorMin = new Vector2(0, 1); content.anchorMax = new Vector2(1, 1); content.pivot = new Vector2(0.5f, 1);
        content.anchoredPosition = Vector2.zero; content.sizeDelta = new Vector2(0, 0);
        var vl = content.gameObject.AddComponent<VerticalLayoutGroup>();
        vl.childAlignment = TextAnchor.UpperCenter; vl.spacing = 1;
        vl.childForceExpandWidth = false; vl.childForceExpandHeight = false;
        vl.childControlWidth = false; vl.childControlHeight = false;
        var fitter = content.gameObject.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        scroll.viewport = vp; scroll.content = content;
        rt.gameObject.SetActive(false);
        return content.gameObject;
    }

    static RectTransform BuildGrid(Transform parent, float x, float y, float w, float h)
    {
        var rt = R("背包", parent); P(rt, x, y, w, h);
        var grid = rt.gameObject.AddComponent<GridLayoutGroup>();
        grid.cellSize = new Vector2(118, 125); grid.spacing = new Vector2(-3.43f, 0);
        grid.startCorner = GridLayoutGroup.Corner.UpperLeft; grid.startAxis = GridLayoutGroup.Axis.Horizontal;
        grid.childAlignment = TextAnchor.UpperLeft;
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount; grid.constraintCount = 8;
        return rt;
    }

    static void BuildPageButtons(Transform left, out Button 上一页, out Button 下一页, out TextMeshProUGUI 页数)
    {
        上一页 = Btn("上一页", left, "上一页_禁用_55x45", 365, 983, 55, 45);
        下一页 = Btn("下一页", left, "下一页_常态_55x45", 574, 983, 55, 45);
        页数 = Txt("当前页", left, "1", 463, 988, 21, 32, 27, "#FFEDC6", TextAlignmentOptions.Center);
        Txt("分页符", left, "/", 490, 988, 14, 32, 27, "#A59568", TextAlignmentOptions.Center);
        Txt("总页数", left, "2", 510, 988, 21, 32, 27, "#FFEDC6", TextAlignmentOptions.Center);
    }

    static void BuildNav(Transform panel)
    {
        var nav = R("导航", panel); P(nav, 0, 0, 1920, 1080);
        string[] 页签名 = { "法器打造", "法器洗练", "仙石镶嵌", "仙石重铸", "符文附魔", "符文熔炼", "符文洗练", "符文融合" };
        for (int i = 0; i < 页签名.Length; i++) Hit(页签名[i], nav, 246 + 188 * i, 10, 179, 71);
        Hit("详情", nav, 1752, 22, 52, 47);
        Hit("关闭", nav, 1814, 22, 52, 47);
    }

    static void TopLeft(RectTransform rt, float x, float y, float w, float h)
    {
        rt.anchorMin = new Vector2(0, 1); rt.anchorMax = new Vector2(0, 1); rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = new Vector2(x, -y); rt.sizeDelta = new Vector2(w, h);
    }

    // 格子 item 摆到 118x125 格位，勾用指定整框 sprite
    static void PatchGridItem(string prefabName, string 勾Sprite)
    {
        var path = PREFAB_DIR + prefabName + ".prefab";
        var go = PrefabUtility.LoadPrefabContents(path);
        var rt = (RectTransform)go.transform;
        TopLeft(rt, 0, 0, 118, 125);

        var bg = go.transform.Find("bg") as RectTransform;
        if (bg == null) { Debug.LogWarning("[BuildXLR] bg missing: " + prefabName); PrefabUtility.UnloadPrefabContents(go); return; }
        TopLeft(bg, 0, 0, 118, 118);

        var icon = bg.Find("icon") as RectTransform;
        if (icon != null)
        {
            TopLeft(icon, 10, 8, 98, 78);
            icon.localScale = Vector3.one;
            var ii = icon.GetComponent<Image>();
            if (ii != null) ii.color = Color.white;
        }

        var name = bg.Find("name") as RectTransform;
        if (name != null)
        {
            TopLeft(name, 10, 82, 98, 24);
            name.localScale = Vector3.one;
            var tx = name.GetComponent<TextMeshProUGUI>();
            if (tx != null) { tx.fontSize = 19; tx.enableAutoSizing = false; tx.enableWordWrapping = false; }
        }

        var gou = bg.Find("勾") as RectTransform;
        if (gou != null)
        {
            TopLeft(gou, -20, 20, 158, 158);
            gou.localScale = Vector3.one;
            var gi = gou.GetComponent<Image>();
            if (gi != null) { gi.sprite = S(勾Sprite); gi.color = Color.white; }
        }

        PrefabUtility.SaveAsPrefabAsset(go, path);
        PrefabUtility.UnloadPrefabContents(go);
    }

    // ---------------- 07 符文洗练 ----------------

    static string Build符文洗练(GameObject c)
    {
        var panel = c.transform.Find("Canvas/符文洗练panel");
        var popup = panel.Find("符文洗练无暇提示弹窗");
        for (int i = panel.childCount - 1; i >= 0; i--)
        {
            var ch = panel.GetChild(i);
            if (popup != null && ch == popup) continue;
            UnityEngine.Object.DestroyImmediate(ch.gameObject);
        }
        var prt = (RectTransform)panel;
        TopLeft(prt, 0, 0, 1920, 1080);

        Img("符文洗练_合并底图", panel, "符文洗练_合并底图_1920x1080", 0, 0, 1920, 1080, true);
        BuildNav(panel);

        var left = R("左panel", panel); P(left, 0, 0, 1920, 1080);

        var 品质筛选Btn = Btn("品质筛选Button", left, "下拉选择框_174x48", 46, 115, 174, 48);
        Txt("文字", 品质筛选Btn.transform, "品质", 22, 9, 46, 27, 23, "#FFEDC6", TextAlignmentOptions.Left, 90);
        var 符文筛选Btn = Btn("符文筛选Button", left, "下拉选择框_174x48", 774, 115, 174, 48);
        Txt("文字", 符文筛选Btn.transform, "排序", 22, 9, 46, 27, 23, "#FFEDC6", TextAlignmentOptions.Left, 813);

        var 背包 = BuildGrid(left, 37, 201, 920, 750);

        Button 上一页; Button 下一页; TextMeshProUGUI 页数;
        BuildPageButtons(left, out 上一页, out 下一页, out 页数);

        var right = R("右panel", panel); P(right, 0, 0, 1920, 1080);

        var icon = Img("icon", right, null, 1349, 241, 188, 208);
        icon.color = Color.white;
        var 艺术字 = Img("艺术字", right, "物品标牌_宙品_66x30", 1367, 525, 66, 30);
        艺术字.color = Color.white;
        var 品质Name = Txt("品质Name", 艺术字.transform, "宙品", 0, 0, 66, 30, 21, "#FFF1CF", TextAlignmentOptions.Center);
        var nameText = Txt("name", right, "破煞", 1447, 523, 72, 35, 35, "#203B36", TextAlignmentOptions.Center, 0, false, true);

        Txt("效果标题", right, "效果", 1082, 651, 60, 32, 23, "#657062", TextAlignmentOptions.Center, 192);
        var 符文效果 = Txt("符文效果", right, "对敌人造成第一次伤害时，提高伤害", 1176, 651, 432, 32, 22, "#657062", TextAlignmentOptions.Left);

        Txt("数值标题", right, "数值", 1082, 717, 60, 32, 23, "#657062", TextAlignmentOptions.Center, 190);
        var 符文数值 = Txt("符文数值", right, "4218.3%", 1176, 714, 131, 40, 26, "#146A58", TextAlignmentOptions.Center, 0, false, true);
        var 无暇Text = Txt("无暇Text", right, "无暇", 1315, 719, 80, 32, 20, "#EFE6CA", TextAlignmentOptions.Left, 139);

        Txt("无暇说明", right, "无暇符文数值固定为当前品级上限，并增幅", 1082, 796, 478, 25, 20, "#657062", TextAlignmentOptions.Left, 825);

        var 符箓Icon = Img("符箓Icon", right, null, 1381, 912, 38, 36);
        Txt("单次消耗", right, "单次消耗", 1283, 916, 88, 26, 21, "#657062", TextAlignmentOptions.Center, 804);
        var 当前符箓Count = Txt("当前符箓", right, "590万", 1409, 914, 87, 30, 22, "#203B36", TextAlignmentOptions.Right, 0, false, true);
        Txt("分隔", right, "/", 1500, 914, 12, 30, 22, "#657062", TextAlignmentOptions.Center);
        var 需要符箓Count = Txt("需要符箓", right, "25,000", 1518, 914, 86, 30, 22, "#146A58", TextAlignmentOptions.Left, 0, false, true);

        var 洗练按钮 = Btn("洗练Button", right, "单次操作_常态_250x78", 1181, 960, 250, 78);
        Txt("Text (TMP)", 洗练按钮.transform, "洗练", 6, 3, 238, 66, 29, "#FFEFD0", TextAlignmentOptions.Center, 806, true);

        var 一键无暇按钮 = Btn("一键无暇", right, "一键无暇_常态_258x86", 1451, 953, 258, 86);
        Txt("Text (TMP)", 一键无暇按钮.transform, "一键无暇", 84, 26, 128, 34, 26, "#FFEFD0", TextAlignmentOptions.Center, 805, true);

        // 下拉遮罩 + 两个下拉
        var maskBtn = Hit("下拉区域mask", panel, 0, 0, 1920, 1080);
        maskBtn.gameObject.SetActive(false);
        var 品质筛选Content = BuildDropdown(panel, "品质筛选下拉区域", 15, 149, "下拉整底_467_234x522", 234, 522, 481);
        var 符文筛选Content = BuildDropdown(panel, "符文排序下拉区域", 743, 149, "下拉整底_571_234x626", 234, 626, 585);

        panel.gameObject.SetActive(false);
        if (popup != null) { popup.SetAsLastSibling(); popup.gameObject.SetActive(false); }

        var comp = panel.GetComponent<符文洗练panel>();
        Set(comp, "符文筛选Button", 符文筛选Btn);
        Set(comp, "符文筛选", panel.Find("符文排序下拉区域").gameObject);
        Set(comp, "符文筛选Content", 符文筛选Content);
        Set(comp, "符文筛选mask", maskBtn);
        Set(comp, "品质筛选Button", 品质筛选Btn);
        Set(comp, "品质筛选", panel.Find("品质筛选下拉区域").gameObject);
        Set(comp, "品质筛选Content", 品质筛选Content);
        Set(comp, "品质筛选mask", maskBtn);
        Set(comp, "Content", 背包.gameObject);
        Set(comp, "左Button", 上一页);
        Set(comp, "右Button", 下一页);
        Set(comp, "页数", 页数);
        Set(comp, "艺术字", 艺术字);
        Set(comp, "icon", icon);
        Set(comp, "nameObj", nameText.gameObject);
        Set(comp, "nameText", nameText);
        Set(comp, "洗练Button", 洗练按钮);
        Set(comp, "当前符箓Count", 当前符箓Count);
        Set(comp, "需要符箓Count", 需要符箓Count);
        Set(comp, "符箓Icon", 符箓Icon.gameObject);
        Set(comp, "符文效果", 符文效果);
        Set(comp, "符文数值", 符文数值);
        Set(comp, "无暇Text", 无暇Text);
        if (popup != null) Set(comp, "符文洗练无暇提示弹窗", popup.GetComponent<符文洗练无暇提示弹窗>());
        else Debug.LogWarning("[BuildXLR] 符文洗练无暇提示弹窗 not found");

        return "符文洗练panel children=" + panel.childCount;
    }

    // ---------------- 08 符文融合 ----------------

    static string Build符文融合(GameObject c)
    {
        var panel = c.transform.Find("Canvas/符文融合panel");
        var popup = panel.Find("符文融合提示弹窗");
        for (int i = panel.childCount - 1; i >= 0; i--)
        {
            var ch = panel.GetChild(i);
            if (popup != null && ch == popup) continue;
            UnityEngine.Object.DestroyImmediate(ch.gameObject);
        }
        var prt = (RectTransform)panel;
        TopLeft(prt, 0, 0, 1920, 1080);

        Img("符文融合_合并底图", panel, "符文融合_合并底图_1920x1080", 0, 0, 1920, 1080, true);
        BuildNav(panel);

        var left = R("左panel", panel); P(left, 0, 0, 1920, 1080);

        var 品质筛选Btn = Btn("品质筛选Button", left, "下拉选择框_174x48", 46, 115, 174, 48);
        Txt("文字", 品质筛选Btn.transform, "品质", 22, 9, 46, 27, 23, "#FFEDC6", TextAlignmentOptions.Left, 90);
        var 符文筛选Btn = Btn("符文筛选Button", left, "下拉选择框_174x48", 774, 115, 174, 48);
        Txt("文字", 符文筛选Btn.transform, "排序", 22, 9, 46, 27, 23, "#FFEDC6", TextAlignmentOptions.Left, 813);

        var 背包 = BuildGrid(left, 37, 201, 920, 750);

        Button 上一页; Button 下一页; TextMeshProUGUI 页数;
        BuildPageButtons(left, out 上一页, out 下一页, out 页数);

        var right = R("右panel", panel); P(right, 0, 0, 1920, 1080);

        // 主符文
        var 主符文Icon = Img("主符文Icon", right, null, 1131, 216, 205, 198);
        主符文Icon.color = Color.white;
        Txt("主符文标题", right, "主符文", 1100, 565, 72, 24, 22, "#657062", TextAlignmentOptions.Left, 479);
        var 主符文名 = Txt("主符文名", right, "清道", 1196, 560, 58, 34, 24, "#203B36", TextAlignmentOptions.Center, 0, false, true);
        Txt("主符文数值标题", right, "数值", 1581, 564, 46, 27, 21, "#657062", TextAlignmentOptions.Center, 190);
        var 主符文数值 = Txt("主符文数值", right, "17452.4%", 1645, 559, 141, 37, 26, "#146A58", TextAlignmentOptions.Center, 0, false, true);
        var 主符文无暇 = Txt("主符文无暇", right, "无暇", 1795, 562, 80, 32, 20, "#EFE6CA", TextAlignmentOptions.Left, 139);
        var 主符文效果 = Txt("主符文效果", right, "敌人每有一个异常状态，额外承受伤害，但会", 1100, 642, 600, 28, 22, "#657062", TextAlignmentOptions.Left);

        // 副符文
        Img("副符文展示底", right, "副符文展示底_271x275", 1517, 179, 271, 275);
        Img("副符文效果底", right, "副符文效果底_748x159", 1069, 715, 748, 159);
        var 副符文Icon = Img("副符文Icon", right, null, 1550, 216, 205, 198);
        副符文Icon.color = Color.white;
        Txt("副符文标题", right, "副符文", 1100, 742, 72, 24, 22, "#657062", TextAlignmentOptions.Left, 480);
        var 副符文名 = Txt("副符文名", right, "无垢", 1196, 737, 58, 34, 24, "#203B36", TextAlignmentOptions.Center, 0, false, true);
        Txt("副符文数值标题", right, "数值", 1520, 741, 46, 27, 21, "#657062", TextAlignmentOptions.Center, 190);
        var 副符文数值 = Txt("副符文数值", right, "3268.3%", 1584, 736, 124, 37, 26, "#146A58", TextAlignmentOptions.Center, 0, false, true);
        var 副符文无暇 = Txt("副符文无暇", right, "无暇", 1726, 739, 80, 32, 20, "#EFE6CA", TextAlignmentOptions.Left, 139);
        var 副符文效果 = Txt("副符文效果", right, "敌人没有异常状态时，额外承受伤害。", 1100, 819, 408, 28, 22, "#657062", TextAlignmentOptions.Left);

        Hit("更换主符文", right, 1106, 187, 255, 255);
        Hit("移除副符文", right, 1525, 187, 255, 255);

        var 融合按钮 = Btn("融合Button", right, "主操作_常态_282x80", 1302, 959, 282, 80);
        Txt("Text (TMP)", 融合按钮.transform, "融合", 7, 4, 268, 66, 29, "#FFEFD0", TextAlignmentOptions.Center, 478, true);

        // 下拉遮罩 + 两个下拉
        var maskBtn = Hit("下拉区域mask", panel, 0, 0, 1920, 1080);
        maskBtn.gameObject.SetActive(false);
        var 品质筛选Content = BuildDropdown(panel, "品质筛选下拉区域", 15, 149, "下拉整底_467_234x522", 234, 522, 481);
        var 符文筛选Content = BuildDropdown(panel, "符文排序下拉区域", 743, 149, "下拉整底_571_234x626", 234, 626, 585);

        panel.gameObject.SetActive(false);
        if (popup != null) { popup.SetAsLastSibling(); popup.gameObject.SetActive(false); }

        var comp = panel.GetComponent<符文融合panel>();
        Set(comp, "符文筛选Button", 符文筛选Btn);
        Set(comp, "符文筛选", panel.Find("符文排序下拉区域").gameObject);
        Set(comp, "符文筛选Content", 符文筛选Content);
        Set(comp, "符文筛选mask", maskBtn);
        Set(comp, "品质筛选Button", 品质筛选Btn);
        Set(comp, "品质筛选", panel.Find("品质筛选下拉区域").gameObject);
        Set(comp, "品质筛选Content", 品质筛选Content);
        Set(comp, "品质筛选mask", maskBtn);
        Set(comp, "Content", 背包.gameObject);
        Set(comp, "左Button", 上一页);
        Set(comp, "右Button", 下一页);
        Set(comp, "页数", 页数);
        Set(comp, "主符文Icon", 主符文Icon);
        Set(comp, "主符文名", 主符文名);
        Set(comp, "主符文效果", 主符文效果);
        Set(comp, "主符文数值", 主符文数值);
        Set(comp, "主符文无暇", 主符文无暇);
        Set(comp, "副符文Icon", 副符文Icon);
        Set(comp, "副符文名", 副符文名);
        Set(comp, "副符文效果", 副符文效果);
        Set(comp, "副符文数值", 副符文数值);
        Set(comp, "副符文无暇", 副符文无暇);
        Set(comp, "融合Button", 融合按钮);
        if (popup != null) Set(comp, "符文融合提示弹窗", popup.GetComponent<符文融合提示弹窗>());
        else Debug.LogWarning("[BuildXLR] 符文融合提示弹窗 not found");

        return "符文融合panel children=" + panel.childCount;
    }

    public static string Run()
    {
        AssetDatabase.Refresh();
        Font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Art/Font/ttf/演示魁本楷书 SDF.asset");
        BrightMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Shaders/UIBrightness.mat");

        PatchGridItem("符文洗练item", "选中整框_对勾_158x158");
        PatchGridItem("符文融合item", "选中整框_主副标记_158x158");

        var path = PREFAB_DIR + "炼器界面.prefab";
        var c = PrefabUtility.LoadPrefabContents(path);
        var r1 = Build符文洗练(c);
        PrefabUtility.SaveAsPrefabAsset(c, path);
        PrefabUtility.UnloadPrefabContents(c);

        var c2 = PrefabUtility.LoadPrefabContents(path);
        var r2 = Build符文融合(c2);
        PrefabUtility.SaveAsPrefabAsset(c2, path);
        PrefabUtility.UnloadPrefabContents(c2);

        AssetDatabase.SaveAssets();
        return r1 + " | " + r2;
    }
}
