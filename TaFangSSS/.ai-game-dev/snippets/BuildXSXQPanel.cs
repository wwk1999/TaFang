using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEditor;
using UnityEngine.EventSystems;

public class BuildXSXQPanel
{
    const string ART = "Assets/Art/美术终版/炼器_V03_八页UI精简拆分_Unity程序交接/程序交接/新增UI/";
    const string PREFAB_DIR = "Assets/Resources/Prefabs/Window/炼器/";
    static readonly string[] FOLDERS = { "00_合并底图/", "01_通用控件/", "02_品质与格位/", "03_炼器操作/", "04_弹窗与下拉/" };
    static TMP_FontAsset Font;
    static Material BrightMat;
    static readonly string[] 品质名 = { "黄品", "玄品", "地品", "天品", "宇品", "宙品", "洪品", "荒品" };

    static Sprite S(string name)
    {
        foreach (var f in FOLDERS)
        {
            var sp = AssetDatabase.LoadAssetAtPath<Sprite>(ART + f + name + ".png");
            if (sp != null) return sp;
        }
        Debug.LogWarning("[BuildXSXQ] sprite missing: " + name);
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

    static TextMeshProUGUI Txt(string n, Transform p, string s, float x, float y, float w, float h, float size, string hex, TextAlignmentOptions al, int key = 0, bool bold = false)
    {
        var rt = R(n, p); P(rt, x, y, w, h);
        var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        t.font = Font; t.fontSharedMaterial = Font.material; t.text = s; t.fontSize = size;
        Color c; ColorUtility.TryParseHtmlString(hex, out c); t.color = c;
        t.alignment = al; t.enableWordWrapping = false; t.raycastTarget = false; t.enableAutoSizing = false;
        t.lineSpacing = 0;
        if (bold) t.fontStyle = FontStyles.Bold;
        if (key > 0) { var m = rt.gameObject.AddComponent<多语言Tool>(); m.text = t; m.多语言Key = key; }
        return t;
    }

    // 普通图片按钮（带提亮）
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

    // 透明热区按钮（底图已画好美术）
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
        if (f == null) { Debug.LogWarning("[BuildXSXQ] field missing: " + field); return; }
        f.SetValue(target, v);
    }

    static Sprite[] 品质框(string pattern)
    {
        var arr = new Sprite[8];
        for (int i = 0; i < 8; i++) arr[i] = S(pattern.Replace("{q}", 品质名[i]));
        return arr;
    }

    // ---------------- item 预制体 ----------------

    static GameObject NewRoot(string name, float w, float h)
    {
        var go = new GameObject(name, typeof(RectTransform));
        var rt = (RectTransform)go.transform;
        rt.anchorMin = new Vector2(0, 1); rt.anchorMax = new Vector2(0, 1); rt.pivot = new Vector2(0, 1);
        rt.sizeDelta = new Vector2(w, h); rt.anchoredPosition = Vector2.zero;
        return go;
    }

    static void SaveItem(GameObject go, string name)
    {
        PrefabUtility.SaveAsPrefabAsset(go, PREFAB_DIR + name + ".prefab");
        UnityEngine.Object.DestroyImmediate(go);
    }

    static void Build镶嵌法器item()
    {
        var root = NewRoot("镶嵌法器item", 118, 125);
        var comp = root.AddComponent<镶嵌法器item>();

        var bgImg = Img("bg", root.transform, "物品整框_宇品_118x118", 0, 0, 118, 118, true);
        var bgBtn = bgImg.gameObject.AddComponent<Button>();
        bgBtn.transition = Selectable.Transition.None; bgBtn.targetGraphic = bgImg;
        Img("点击热区", bgImg.transform, null, 7, 5, 104, 104, true);
        var icon = Img("icon", bgImg.transform, null, 10, 8, 98, 78);
        var name = Txt("name", bgImg.transform, "诛仙剑", 10, 82, 98, 24, 19, "#FFF2D8", TextAlignmentOptions.Center);
        var gou = Img("勾", bgImg.transform, "选中整框_对勾_158x158", -20, -22, 158, 158);
        gou.gameObject.SetActive(false);
        var 头像 = R("头像", bgImg.transform); P((RectTransform)头像.transform, 0, 0, 1, 1);
        var 英雄头像 = Img("icon", 头像.transform, null, 0, 0, 1, 1);
        var 出战 = R("出战", bgImg.transform); P((RectTransform)出战.transform, 0, 0, 1, 1);

        Set(comp, "bg", bgBtn);
        Set(comp, "icon", icon);
        Set(comp, "name", name);
        Set(comp, "gou", gou.gameObject);
        Set(comp, "出战", 出战.gameObject);
        Set(comp, "头像", 头像.gameObject);
        Set(comp, "英雄头像", 英雄头像);
        Set(comp, "品质框", 品质框("物品整框_{q}_118x118"));
        SaveItem(root, "镶嵌法器item");
    }

    static void Build镶嵌仙石item()
    {
        var root = NewRoot("镶嵌仙石item", 118, 125);
        var comp = root.AddComponent<镶嵌仙石item>();

        var bg = Img("bg", root.transform, "物品整框_宇品_118x118", 0, 0, 118, 118, true);
        Img("阶数底", bg.transform, "格位阶数底_98x22", 10, 8, 98, 22);
        var icon = Img("icon", bg.transform, null, 10, 30, 98, 55);
        var 阶数 = Txt("阶数", bg.transform, "九阶", 43, 9, 32, 19, 16, "#EBCA8A", TextAlignmentOptions.Center);
        var name = Txt("name", bg.transform, "清心玉", 10, 82, 98, 24, 19, "#FFF2D8", TextAlignmentOptions.Center);
        Img("点击热区", bg.transform, null, 7, 5, 104, 104, true);

        Set(comp, "bg", bg);
        Set(comp, "icon", icon);
        Set(comp, "name", name);
        Set(comp, "阶数", 阶数);
        Set(comp, "品质框", 品质框("物品整框_{q}_118x118"));
        SaveItem(root, "镶嵌仙石item");
    }

    static void Build镶嵌孔item()
    {
        var root = NewRoot("镶嵌孔item", 120, 120);
        var comp = root.AddComponent<镶嵌孔item>();

        var bg = Img("bg", root.transform, "镶嵌空孔_120x120", 0, 0, 120, 120, true);
        var icon = Img("icon", bg.transform, null, 6, 6, 108, 108);
        var name = Txt("name", bg.transform, "赤阳石", 9, 82, 102, 26, 20, "#FFEDC6", TextAlignmentOptions.Center);

        Set(comp, "bg", bg);
        Set(comp, "icon", icon);
        Set(comp, "name", name);
        Set(comp, "空孔Sprite", S("镶嵌空孔_120x120"));
        Set(comp, "品质框Sprite", 品质框("镶嵌仙石框_{q}_120x120"));
        SaveItem(root, "镶嵌孔item");
    }

    static void Build下拉item(string prefabName, Func<GameObject, Component> addComp)
    {
        var root = NewRoot(prefabName, 172, 51);
        var btnRt = R("Button", root.transform); P(btnRt, 0, 0, 172, 51);
        var img = btnRt.gameObject.AddComponent<Image>();
        img.color = new Color(0, 0, 0, 0); img.raycastTarget = true;
        var btn = btnRt.gameObject.AddComponent<Button>();
        btn.transition = Selectable.Transition.None; btn.targetGraphic = img;
        var txt = Txt("Text (TMP)", root.transform, "全部", 0, 0, 172, 51, 23, "#FFEDC6", TextAlignmentOptions.Center);

        var comp = addComp(root);
        Set(comp, "btn", btn);
        Set(comp, "text", txt);
        SaveItem(root, prefabName);
    }

    // ---------------- 下拉区域 ----------------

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

    // ---------------- 主流程 ----------------

    public static string Run()
    {
        AssetDatabase.Refresh();
        Font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Art/Font/ttf/演示魁本楷书 SDF.asset");
        BrightMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Shaders/UIBrightness.mat");

        Build镶嵌法器item();
        Build镶嵌仙石item();
        Build镶嵌孔item();
        Build下拉item("仙石筛选选项item", go => go.AddComponent<仙石筛选选项item>());
        Build下拉item("仙石排序选项item", go => go.AddComponent<仙石排序选项item>());
        Build下拉item("仙石镶嵌英雄筛选Item", go => go.AddComponent<仙石镶嵌英雄筛选Item>());

        var path = PREFAB_DIR + "炼器界面.prefab";
        var c = PrefabUtility.LoadPrefabContents(path);
        var panel = c.transform.Find("Canvas/仙石镶嵌panel");
        while (panel.childCount > 0) UnityEngine.Object.DestroyImmediate(panel.GetChild(0).gameObject);
        var prt = (RectTransform)panel;
        prt.anchorMin = new Vector2(0, 1); prt.anchorMax = new Vector2(0, 1); prt.pivot = new Vector2(0, 1);
        prt.anchoredPosition = Vector2.zero; prt.sizeDelta = new Vector2(1920, 1080);

        Img("仙石镶嵌_合并底图", panel, "仙石镶嵌_合并底图_1920x1080", 0, 0, 1920, 1080, true);

        // 导航
        var nav = R("导航", panel); P(nav, 0, 0, 1920, 1080);
        string[] 页签名 = { "法器打造", "法器洗练", "仙石镶嵌", "仙石重铸", "符文附魔", "符文熔炼", "符文洗练", "符文融合" };
        for (int i = 0; i < 页签名.Length; i++) Hit(页签名[i], nav, 246 + 188 * i, 10, 179, 71);
        Hit("详情", nav, 1752, 22, 52, 47);
        Hit("关闭", nav, 1814, 22, 52, 47);

        // 左panel
        var left = R("左panel", panel); P(left, 0, 0, 1920, 1080);

        var 出战英雄 = Btn("出战英雄", left, "下拉选择框_174x48", 46, 109, 174, 48);
        Txt("文字", 出战英雄.transform, "出战英雄", 22, 10, 92, 27, 23, "#FFEDC6", TextAlignmentOptions.Left, 808);

        var 筛选Btn = Btn("筛选", left, "下拉选择框_174x48", 46, 109, 174, 48);
        Txt("文字", 筛选Btn.transform, "筛选", 22, 10, 92, 27, 23, "#FFEDC6", TextAlignmentOptions.Left, 812);

        var 排序Btn = Btn("排序", left, "下拉选择框_174x48", 774, 109, 174, 48);
        Txt("文字", 排序Btn.transform, "排序", 22, 10, 92, 27, 23, "#FFEDC6", TextAlignmentOptions.Left, 813);

        var 法器Btn = Btn("分类栏_法器", left, "物品分类_选中_230x48", 265, 221, 230, 48);
        Txt("文字", 法器Btn.transform, "法器", 0, 0, 230, 48, 24, "#FFEDC6", TextAlignmentOptions.Center, 62);
        var 仙石Btn = Btn("分类栏_仙石", left, "物品分类_常态_230x48", 499, 221, 230, 48);
        Txt("文字", 仙石Btn.transform, "仙石", 0, 0, 230, 48, 24, "#FFEDC6", TextAlignmentOptions.Center, 63);

        var 背包 = R("背包", left); P(背包, 37, 301, 920, 625);
        var grid = 背包.gameObject.AddComponent<GridLayoutGroup>();
        grid.cellSize = new Vector2(118, 125); grid.spacing = new Vector2(-3.5f, 0);
        grid.startCorner = GridLayoutGroup.Corner.UpperLeft; grid.startAxis = GridLayoutGroup.Axis.Horizontal;
        grid.childAlignment = TextAnchor.UpperLeft;
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount; grid.constraintCount = 8;

        var 上一页 = Btn("上一页", left, "上一页_常态_55x45", 365, 983, 55, 45);
        var 下一页 = Btn("下一页", left, "下一页_常态_55x45", 574, 983, 55, 45);
        var 页数 = Txt("当前页", left, "1", 463, 988, 21, 32, 29, "#146A58", TextAlignmentOptions.Center);
        Txt("分页符", left, "/", 490, 988, 14, 32, 24, "#203B36", TextAlignmentOptions.Center);
        var 总页数 = Txt("总页数", left, "1", 510, 988, 21, 32, 29, "#146A58", TextAlignmentOptions.Center);

        // 下拉遮罩 + 三个下拉
        var maskBtn = Hit("下拉区域mask", panel, 0, 0, 1920, 1080);
        maskBtn.gameObject.SetActive(false);
        var 英雄筛选Content = BuildDropdown(panel, "出战英雄筛选下拉区域", 16, 143, "下拉整底_364_234x419", 234, 419, 378);
        var 筛选Content = BuildDropdown(panel, "仙石筛选下拉区域", 16, 143, "下拉整底_364_234x419", 234, 419, 378);
        var 排序Content = BuildDropdown(panel, "仙石排序下拉区域", 720, 143, "下拉整底_571_234x626", 234, 626, 585);

        // 右panel
        var right = R("右panel", panel); P(right, 0, 0, 1920, 1080);
        var icon = Img("Icon", right, null, 1321, 182, 245, 245);
        var 艺术字 = Img("艺术字", right, "物品标牌_宇品_66x30", 1349, 464, 66, 30);
        var name = Txt("name", right, "万象杖", 1429, 462, 108, 35, 35, "#203B36", TextAlignmentOptions.Center);
        Txt("已镶嵌", right, "已镶嵌", 1069, 538, 96, 28, 24, "#203B36", TextAlignmentOptions.Center, 814);
        var 已镶嵌Count = Txt("已镶嵌数量", right, "0", 1165, 533, 16, 34, 29, "#146A58", TextAlignmentOptions.Center);
        Txt("镶嵌总数", right, "/ 8", 1181, 538, 36, 28, 24, "#203B36", TextAlignmentOptions.Center);

        Img("数量_4", right, "仙石数量_激活_69x36", 1585, 532, 69, 36);
        Txt("文字", right.Find("数量_4"), "4 颗", 0, 0, 69, 36, 21, "#FFEDC6", TextAlignmentOptions.Center, 815);
        Img("数量_6", right, "仙石数量_常态_70x36", 1666, 532, 70, 36);
        Txt("文字", right.Find("数量_6"), "6 颗", 0, 0, 70, 36, 21, "#657063", TextAlignmentOptions.Center, 816);
        Img("数量_8", right, "仙石数量_常态_69x36", 1748, 532, 69, 36);
        Txt("文字", right.Find("数量_8"), "8 颗", 0, 0, 69, 36, 21, "#657063", TextAlignmentOptions.Center, 817);

        var 孔content = R("孔content", right); P(孔content, 1152, 600, 582, 243);
        var 孔grid = 孔content.gameObject.AddComponent<GridLayoutGroup>();
        孔grid.cellSize = new Vector2(120, 120); 孔grid.spacing = new Vector2(34, 3);
        孔grid.startCorner = GridLayoutGroup.Corner.UpperLeft; 孔grid.startAxis = GridLayoutGroup.Axis.Horizontal;
        孔grid.childAlignment = TextAnchor.UpperLeft;
        孔grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount; 孔grid.constraintCount = 4;

        Txt("提示", right, "镶嵌 4、6、8 颗同类仙石时，仙石效果增强。", 1222, 852, 442, 26, 22, "#657062", TextAlignmentOptions.Center, 819);

        var 镶嵌按钮 = Btn("镶嵌按钮", right, "主操作_常态_282x80", 1302, 959, 282, 80);
        Txt("文字", 镶嵌按钮.transform, "镶嵌", 7, 4, 268, 66, 29, "#FFEFD0", TextAlignmentOptions.Center, 818, true);

        panel.gameObject.SetActive(false);

        // 字段绑定
        var comp2 = panel.GetComponent<仙石镶嵌panel>();
        Set(comp2, "英雄筛选Button", 出战英雄);
        Set(comp2, "英雄筛选", panel.Find("出战英雄筛选下拉区域").gameObject);
        Set(comp2, "英雄筛选Content", 英雄筛选Content);
        Set(comp2, "英雄筛选mask", maskBtn);
        Set(comp2, "排序", 排序Btn.gameObject);
        Set(comp2, "筛选", 筛选Btn.gameObject);
        Set(comp2, "排序按钮", 排序Btn);
        Set(comp2, "筛选按钮", 筛选Btn);
        Set(comp2, "筛选区域", panel.Find("仙石筛选下拉区域").gameObject);
        Set(comp2, "排序区域", panel.Find("仙石排序下拉区域").gameObject);
        Set(comp2, "筛选区域Content", 筛选Content);
        Set(comp2, "排序区域Content", 排序Content);
        Set(comp2, "下拉区域Mask", maskBtn);
        Set(comp2, "法器Button", 法器Btn);
        Set(comp2, "仙石Button", 仙石Btn);
        Set(comp2, "分类常态Sprite", S("物品分类_常态_230x48"));
        Set(comp2, "分类选中Sprite", S("物品分类_选中_230x48"));
        Set(comp2, "content", 背包.gameObject);
        Set(comp2, "页数", 页数);
        Set(comp2, "左箭头", 上一页);
        Set(comp2, "右箭头", 下一页);
        Set(comp2, "艺术字", 艺术字);
        Set(comp2, "品质标牌Sprite", 品质框("物品标牌_{q}_66x30"));
        Set(comp2, "Icon", icon);
        Set(comp2, "nameObj", name.gameObject);
        Set(comp2, "name", name);
        Set(comp2, "已镶嵌Count", 已镶嵌Count);
        Set(comp2, "孔content", 孔content.gameObject);

        int 子节点数 = panel.childCount;
        PrefabUtility.SaveAsPrefabAsset(c, path);
        PrefabUtility.UnloadPrefabContents(c);
        return "仙石镶嵌panel rebuilt: children=" + 子节点数;
    }
}
