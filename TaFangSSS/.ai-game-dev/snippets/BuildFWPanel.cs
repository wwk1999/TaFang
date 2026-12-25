using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEditor;

public class BuildFWPanel
{
    const string ART = "Assets/Art/美术终版/炼器_V03_八页UI精简拆分_Unity程序交接/程序交接/新增UI/";
    const string PREFAB_DIR = "Assets/Resources/Prefabs/Window/炼器/";
    const string PREFAB_RUNE = "Assets/Resources/Prefabs/Window/符文之地/";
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
        Debug.LogWarning("[BuildFW] sprite missing: " + name);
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
        if (f == null) { Debug.LogWarning("[BuildFW] field missing: " + field); return; }
        f.SetValue(target, v);
    }

    static Sprite[] 品质标牌()
    {
        var arr = new Sprite[8];
        for (int i = 0; i < 8; i++) arr[i] = S("物品标牌_" + 品质名[i] + "_66x30");
        return arr;
    }

    static GameObject NewRoot(string name, float w, float h)
    {
        var go = new GameObject(name, typeof(RectTransform));
        var rt = (RectTransform)go.transform;
        rt.anchorMin = new Vector2(0, 1); rt.anchorMax = new Vector2(0, 1); rt.pivot = new Vector2(0, 1);
        rt.sizeDelta = new Vector2(w, h); rt.anchoredPosition = Vector2.zero;
        return go;
    }

    // 下拉区域（沿用仙石镶嵌页结构）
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

    // 背包网格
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

    // ---------------- item 预制体 ----------------

    // 把旧格子 item 摆到新的 118x125 格位（bg/icon/name/勾），出战角标与英雄头像保持原锚点不动
    static void PatchGridItem(string prefabName)
    {
        var path = PREFAB_RUNE + prefabName + ".prefab";
        var go = PrefabUtility.LoadPrefabContents(path);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = new Vector2(0, 1); rt.anchorMax = new Vector2(0, 1); rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = Vector2.zero; rt.sizeDelta = new Vector2(118, 125);

        var bg = go.transform.Find("bg") as RectTransform;
        if (bg == null) { Debug.LogWarning("[BuildFW] bg missing: " + prefabName); PrefabUtility.UnloadPrefabContents(go); return; }
        TopLeft(bg, 0, 0, 118, 118);

        var icon = bg.Find("icon") as RectTransform;
        if (icon != null)
        {
            TopLeft(icon, 10, 8, 98, 78);
            var ii = icon.GetComponent<Image>();
            if (ii != null) ii.color = Color.white;
        }

        var name = bg.Find("name") as RectTransform;
        if (name != null)
        {
            TopLeft(name, 10, 82, 98, 24);
            var tx = name.GetComponent<TextMeshProUGUI>();
            if (tx != null) { tx.fontSize = 19; tx.enableAutoSizing = false; tx.enableWordWrapping = false; }
        }

        var gou = bg.Find("勾") as RectTransform;
        if (gou != null)
        {
            TopLeft(gou, -20, 20, 158, 158);
            var gi = gou.GetComponent<Image>();
            if (gi != null) { gi.sprite = S("选中整框_对勾_158x158"); gi.color = Color.white; }
        }

        PrefabUtility.SaveAsPrefabAsset(go, path);
        PrefabUtility.UnloadPrefabContents(go);
    }

    static void TopLeft(RectTransform rt, float x, float y, float w, float h)
    {
        rt.anchorMin = new Vector2(0, 1); rt.anchorMax = new Vector2(0, 1); rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = new Vector2(x, -y); rt.sizeDelta = new Vector2(w, h);
    }

    static void Build熔炼Item()
    {
        var root = NewRoot("熔炼Item", 113, 113);
        var bg = root.AddComponent<Image>();
        bg.sprite = S("熔炼空位_113x113"); bg.raycastTarget = true; bg.type = Image.Type.Simple;
        var comp = root.AddComponent<熔炼Item>();
        var icon = Img("icon", root.transform, null, 8, 8, 97, 72);
        icon.color = Color.white;
        icon.gameObject.SetActive(false);

        Set(comp, "bg", bg);
        Set(comp, "icon", icon);
        Set(comp, "空位Sprite", S("熔炼空位_113x113"));
        Set(comp, "已选Sprite", S("熔炼材料框_113x113"));
        PrefabUtility.SaveAsPrefabAsset(root, PREFAB_RUNE + "熔炼Item.prefab");
        UnityEngine.Object.DestroyImmediate(root);
    }

    // ---------------- 05 符文附魔 ----------------

    static string Build符文附魔(GameObject c)
    {
        var panel = c.transform.Find("Canvas/符文附魔panel");
        while (panel.childCount > 0) UnityEngine.Object.DestroyImmediate(panel.GetChild(0).gameObject);
        var prt = (RectTransform)panel;
        prt.anchorMin = new Vector2(0, 1); prt.anchorMax = new Vector2(0, 1); prt.pivot = new Vector2(0, 1);
        prt.anchoredPosition = Vector2.zero; prt.sizeDelta = new Vector2(1920, 1080);

        Img("符文附魔_合并底图", panel, "符文附魔_合并底图_1920x1080", 0, 0, 1920, 1080, true);
        BuildNav(panel);

        // 左panel
        var left = R("左panel", panel); P(left, 0, 0, 1920, 1080);

        var 英雄筛选Btn = Btn("出战英雄", left, "下拉选择框_174x48", 774, 109, 174, 48);
        Txt("文字", 英雄筛选Btn.transform, "出战英雄", 22, 10, 130, 27, 23, "#FFEDC6", TextAlignmentOptions.Left, 808);
        var 符文排序Btn = Btn("排序", left, "下拉选择框_174x48", 774, 109, 174, 48);
        Txt("文字", 符文排序Btn.transform, "排序", 22, 10, 46, 27, 23, "#FFEDC6", TextAlignmentOptions.Left, 813);

        var 法器Btn = Btn("分类栏_法器", left, "物品分类_选中_230x48", 265, 221, 230, 48);
        Txt("文字", 法器Btn.transform, "法器", 0, 0, 230, 48, 24, "#FFEDC6", TextAlignmentOptions.Center, 62);
        var 符文Btn = Btn("分类栏_符文", left, "物品分类_常态_230x48", 499, 221, 230, 48);
        Txt("文字", 符文Btn.transform, "符文", 0, 0, 230, 48, 24, "#FFEDC6", TextAlignmentOptions.Center, 68);

        var 背包 = BuildGrid(left, 37, 301, 920, 625);

        Button 上一页; Button 下一页; TextMeshProUGUI 页数;
        BuildPageButtons(left, out 上一页, out 下一页, out 页数);

        // 右panel
        var right = R("右panel", panel); P(right, 0, 0, 1920, 1080);

        var Icon = Img("Icon", right, null, 1350, 215, 186, 180);
        Icon.color = Color.white;
        var 艺术字 = Img("艺术字", right, "物品标牌_宇品_66x30", 1349, 464, 66, 30);
        艺术字.color = Color.white;
        var 品质Name = Txt("品质Name", 艺术字.transform, "宇品", 0, 0, 66, 30, 21, "#FFF1CF", TextAlignmentOptions.Center);
        var name = Txt("name", right, "射日盔", 1429, 462, 108, 35, 35, "#203B36", TextAlignmentOptions.Center, 0, false, true);

        var 符文Content = R("符文Content", right); P(符文Content, 1080, 650, 730, 180);
        var 符文Icon = Img("符文详情图标", 符文Content, null, 20, 9, 74, 59);
        符文Icon.color = Color.white;
        var 符文名 = Txt("符文名", 符文Content, "噬魂", 118, 21, 64, 33, 24, "#203B36", TextAlignmentOptions.Center);
        Txt("数值标题", 符文Content, "数值", 582, 25, 46, 27, 22, "#657062", TextAlignmentOptions.Center, 190);
        var 符文数值 = Txt("符文数值", 符文Content, "0.57", 646, 20, 60, 37, 26, "#146A58", TextAlignmentOptions.Center, 0, false, true);
        var 符文效果 = Txt("符文效果", 符文Content, "击杀敌人额外获得神通能量", 20, 124, 300, 30, 22, "#657062", TextAlignmentOptions.Left);

        Txt("提示", right, "选择法器与符文后，可为法器附魔。", 1267, 868, 352, 26, 22, "#657062", TextAlignmentOptions.Center, 824);

        var 附魔按钮 = Btn("附魔按钮", right, "主操作_常态_282x80", 1302, 959, 282, 80);
        Txt("Text (TMP)", 附魔按钮.transform, "附魔", 7, 4, 268, 66, 29, "#FFEFD0", TextAlignmentOptions.Center, 822, true);

        // 下拉遮罩 + 两个下拉（英雄筛选 / 符文排序 共用 774,109 位置）
        var maskBtn = Hit("下拉区域mask", panel, 0, 0, 1920, 1080);
        maskBtn.gameObject.SetActive(false);
        var 英雄筛选Content = BuildDropdown(panel, "出战英雄筛选下拉区域", 720, 143, "下拉整底_364_234x419", 234, 419, 378);
        var 符文排序Content = BuildDropdown(panel, "符文排序下拉区域", 720, 143, "下拉整底_571_234x626", 234, 626, 585);

        panel.gameObject.SetActive(false);

        var comp = panel.GetComponent<符文附魔panel>();
        Set(comp, "符文排序Button", 符文排序Btn);
        Set(comp, "符文排序", panel.Find("符文排序下拉区域").gameObject);
        Set(comp, "符文排序Content", 符文排序Content);
        Set(comp, "英雄筛选Button", 英雄筛选Btn);
        Set(comp, "英雄筛选", panel.Find("出战英雄筛选下拉区域").gameObject);
        Set(comp, "英雄筛选Content", 英雄筛选Content);
        Set(comp, "英雄筛选mask", maskBtn);
        var 弹窗 = c.transform.Find("Canvas/符文确认附魔弹窗");
        if (弹窗 != null) Set(comp, "符文确认附魔弹窗", 弹窗.GetComponent<符文确认附魔弹窗>());
        else Debug.LogWarning("[BuildFW] 符文确认附魔弹窗 not found");
        Set(comp, "法器Button", 法器Btn);
        Set(comp, "符文Button", 符文Btn);
        Set(comp, "分类常态Sprite", S("物品分类_常态_230x48"));
        Set(comp, "分类选中Sprite", S("物品分类_选中_230x48"));
        Set(comp, "content", 背包.gameObject);
        Set(comp, "页数", 页数);
        Set(comp, "左箭头", 上一页);
        Set(comp, "右箭头", 下一页);
        Set(comp, "艺术字", 艺术字);
        Set(comp, "品质Name", 品质Name);
        Set(comp, "品质标牌Sprite", 品质标牌());
        Set(comp, "Icon", Icon);
        Set(comp, "nameObj", name.gameObject);
        Set(comp, "name", name);
        Set(comp, "符文Content", 符文Content.gameObject);
        Set(comp, "符文Icon", 符文Icon);
        Set(comp, "符文名", 符文名);
        Set(comp, "符文效果", 符文效果);
        Set(comp, "符文数值", 符文数值);
        Set(comp, "附魔Button", 附魔按钮);

        return "符文附魔panel children=" + panel.childCount;
    }

    // ---------------- 06 符文熔炼 ----------------

    static string Build符文熔炼(GameObject c)
    {
        var panel = c.transform.Find("Canvas/符文熔炼panel");
        while (panel.childCount > 0) UnityEngine.Object.DestroyImmediate(panel.GetChild(0).gameObject);
        var prt = (RectTransform)panel;
        prt.anchorMin = new Vector2(0, 1); prt.anchorMax = new Vector2(0, 1); prt.pivot = new Vector2(0, 1);
        prt.anchoredPosition = Vector2.zero; prt.sizeDelta = new Vector2(1920, 1080);

        Img("符文熔炼_合并底图", panel, "符文熔炼_合并底图_1920x1080", 0, 0, 1920, 1080, true);
        BuildNav(panel);

        // 左panel
        var left = R("左panel", panel); P(left, 0, 0, 1920, 1080);
        var 背包 = BuildGrid(left, 37, 201, 920, 750);
        Button 上一页; Button 下一页; TextMeshProUGUI 页数;
        BuildPageButtons(left, out 上一页, out 下一页, out 页数);

        // 右panel
        var right = R("右panel", panel); P(right, 0, 0, 1920, 1080);

        var slotPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PREFAB_RUNE + "熔炼Item.prefab");
        var 材料位 = new 熔炼Item[4];
        float[] sx = { 1109, 1664, 1109, 1664 };
        float[] sy = { 184, 184, 422, 422 };
        for (int i = 0; i < 4; i++)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(slotPrefab, right);
            go.name = "熔炼Item" + (i + 1);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = new Vector2(0, 1); rt.anchorMax = new Vector2(0, 1); rt.pivot = new Vector2(0, 1);
            rt.anchoredPosition = new Vector2(sx[i], -sy[i]); rt.sizeDelta = new Vector2(113, 113);
            材料位[i] = go.GetComponent<熔炼Item>();
            var so = new SerializedObject(材料位[i]);
            so.FindProperty("index").intValue = i + 1;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        var icon = Img("icon", right, null, 1351, 232, 184, 180);
        icon.color = Color.white;
        var 艺术字 = Img("艺术字", right, "物品标牌_宙品_66x30", 1367, 481, 66, 30);
        艺术字.color = Color.white;
        var 品质Name = Txt("品质Name", 艺术字.transform, "宙品", 0, 0, 66, 30, 21, "#FFF1CF", TextAlignmentOptions.Center);
        var name = Txt("name", right, "禁锁", 1447, 479, 72, 35, 35, "#203B36", TextAlignmentOptions.Center, 0, false, true);

        var 符文Content = R("符文Content", right); P(符文Content, 1080, 606, 730, 180);
        var 符文Icon = Img("符文详情图标", 符文Content, null, 20, 9, 74, 59);
        符文Icon.color = Color.white;
        var 符文名 = Txt("符文名", 符文Content, "禁锁", 118, 21, 64, 33, 24, "#203B36", TextAlignmentOptions.Center);
        Txt("数值标题", 符文Content, "数值", 518, 25, 46, 27, 22, "#657062", TextAlignmentOptions.Center, 190);
        var 符文数值 = Txt("符文数值", 符文Content, "4949.3%", 582, 20, 124, 37, 26, "#146A58", TextAlignmentOptions.Center, 0, false, true);
        var 符文效果 = Txt("符文效果", 符文Content, "每上场一个控制英雄，提高控制伤害", 20, 124, 400, 30, 22, "#657062", TextAlignmentOptions.Left);

        Txt("熔炼材料", right, "熔炼材料", 1364, 829, 110, 26, 22, "#203B36", TextAlignmentOptions.Center, 823);
        Txt("当前材料数", right, "0", 1474, 822, 16, 34, 29, "#146A58", TextAlignmentOptions.Center);
        Txt("材料总数", right, "/ 4", 1490, 829, 32, 26, 22, "#203B36", TextAlignmentOptions.Center);

        var 熔炼按钮 = Btn("熔炼按钮", right, "主操作_常态_282x80", 1302, 959, 282, 80);
        Txt("Text (TMP)", 熔炼按钮.transform, "熔炼", 7, 4, 268, 66, 29, "#FFEFD0", TextAlignmentOptions.Center, 76, true);

        panel.gameObject.SetActive(false);

        var comp = panel.GetComponent<符文熔炼panel>();
        Set(comp, "背包content", 背包.gameObject);
        Set(comp, "左Button", 上一页);
        Set(comp, "右Button", 下一页);
        Set(comp, "页数Text", 页数);
        Set(comp, "熔炼Item1", 材料位[0]);
        Set(comp, "熔炼Item2", 材料位[1]);
        Set(comp, "熔炼Item3", 材料位[2]);
        Set(comp, "熔炼Item4", 材料位[3]);
        Set(comp, "艺术字", 艺术字);
        Set(comp, "品质Name", 品质Name);
        Set(comp, "品质标牌Sprite", 品质标牌());
        Set(comp, "name", name);
        Set(comp, "icon", icon);
        Set(comp, "符文Content", 符文Content.gameObject);
        Set(comp, "符文名", 符文名);
        Set(comp, "符文效果", 符文效果);
        Set(comp, "符文数值", 符文数值);
        Set(comp, "熔炼Button", 熔炼按钮);

        return "符文熔炼panel children=" + panel.childCount;
    }

    public static string Run()
    {
        AssetDatabase.Refresh();
        Font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Art/Font/ttf/演示魁本楷书 SDF.asset");
        BrightMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Shaders/UIBrightness.mat");

        Build熔炼Item();
        PatchGridItem("符文附魔法器item");
        PatchGridItem("符文附魔符文item");
        PatchGridItem("符文熔炼选择item");

        var path = PREFAB_DIR + "炼器界面.prefab";
        var c = PrefabUtility.LoadPrefabContents(path);
        var r1 = Build符文附魔(c);
        PrefabUtility.SaveAsPrefabAsset(c, path);
        PrefabUtility.UnloadPrefabContents(c);

        var c2 = PrefabUtility.LoadPrefabContents(path);
        var r2 = Build符文熔炼(c2);
        PrefabUtility.SaveAsPrefabAsset(c2, path);
        PrefabUtility.UnloadPrefabContents(c2);

        AssetDatabase.SaveAssets();
        return r1 + " | " + r2;
    }
}
