using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEditor;

public class BuildXSZZPanel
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
        Debug.LogWarning("[BuildXSZZ] sprite missing: " + name);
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
        if (i.sprite == null) i.color = new Color(0, 0, 0, 0);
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

    static Button Btn(string n, Transform p, string sprite, float x, float y, float w, float h)
    {
        var rt = R(n, p); P(rt, x, y, w, h);
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = S(sprite); img.raycastTarget = true; img.type = Image.Type.Simple;
        var b = rt.gameObject.AddComponent<Button>();
        b.transition = Selectable.Transition.None; b.targetGraphic = img;
        var ui = rt.gameObject.AddComponent<UI提亮>();
        ui.提亮材质 = BrightMat;
        return b;
    }

    // 透明热区按钮（美术画在底图/子节点上）
    static Button Hit(string n, Transform p, float x, float y, float w, float h, bool bright = false)
    {
        var rt = R(n, p); P(rt, x, y, w, h);
        var img = rt.gameObject.AddComponent<Image>();
        img.color = new Color(0, 0, 0, 0); img.raycastTarget = true;
        var b = rt.gameObject.AddComponent<Button>();
        b.transition = Selectable.Transition.None; b.targetGraphic = img;
        if (bright)
        {
            var ui = rt.gameObject.AddComponent<UI提亮>();
            ui.提亮材质 = BrightMat;
        }
        return b;
    }

    static void Set(object target, string field, object v)
    {
        var f = target.GetType().GetField(field);
        if (f == null) { Debug.LogWarning("[BuildXSZZ] field missing: " + field); return; }
        f.SetValue(target, v);
    }

    static Sprite[] 品质标牌()
    {
        var arr = new Sprite[8];
        for (int i = 0; i < 8; i++) arr[i] = S("物品标牌_" + 品质名[i] + "_66x30");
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

    static void Build仙石重铸Item()
    {
        var root = NewRoot("仙石重铸Item", 118, 125);
        var comp = root.AddComponent<仙石重铸Item>();

        var bgImg = Img("bg", root.transform, "物品整框_宇品_118x118", 0, 0, 118, 118, true);
        var bgBtn = bgImg.gameObject.AddComponent<Button>();
        bgBtn.transition = Selectable.Transition.None; bgBtn.targetGraphic = bgImg;
        Img("点击热区", bgImg.transform, null, 7, 5, 104, 104, true);
        var icon = Img("icon", bgImg.transform, null, 10, 8, 98, 78);
        var name = Txt("name", bgImg.transform, "清心玉", 10, 82, 98, 24, 19, "#FFF2D8", TextAlignmentOptions.Center);
        var gou = Img("勾", bgImg.transform, "选中整框_对勾_158x158", -20, -22, 158, 158);
        gou.gameObject.SetActive(false);

        Set(comp, "bg", bgBtn);
        Set(comp, "icon", icon);
        Set(comp, "name", name);
        Set(comp, "gou", gou.gameObject);
        PrefabUtility.SaveAsPrefabAsset(root, PREFAB_DIR + "仙石重铸Item.prefab");
        UnityEngine.Object.DestroyImmediate(root);
    }

    // 词条容器：纵向排列 4 行（沿用 法器洗练词条Item 351x50，行距 69 与美术对齐）
    static 洗练属性Content Build词条区(Transform parent, string name, float x, float y)
    {
        var rt = R(name, parent); P(rt, x, y, 351, 274);
        var vl = rt.gameObject.AddComponent<VerticalLayoutGroup>();
        vl.childAlignment = TextAnchor.UpperLeft;
        vl.spacing = 19;
        vl.childForceExpandWidth = false; vl.childForceExpandHeight = false;
        vl.childControlWidth = false; vl.childControlHeight = false;
        var comp = rt.gameObject.AddComponent<洗练属性Content>();
        comp.content = rt.gameObject;
        return comp;
    }

    // ---------------- 主流程 ----------------

    public static string Run()
    {
        AssetDatabase.Refresh();
        Font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Art/Font/ttf/演示魁本楷书 SDF.asset");
        BrightMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Shaders/UIBrightness.mat");

        Build仙石重铸Item();

        var path = PREFAB_DIR + "炼器界面.prefab";
        var c = PrefabUtility.LoadPrefabContents(path);
        var panel = c.transform.Find("Canvas/仙石重铸panel");

        // 保留提示弹窗（其余旧结构全部清掉）
        var 无暇弹窗 = panel.Find("仙石重铸无暇提示弹窗");
        for (int i = panel.childCount - 1; i >= 0; i--)
        {
            var ch = panel.GetChild(i);
            if (ch == 无暇弹窗) continue;
            UnityEngine.Object.DestroyImmediate(ch.gameObject);
        }

        var prt = (RectTransform)panel;
        prt.anchorMin = new Vector2(0, 1); prt.anchorMax = new Vector2(0, 1); prt.pivot = new Vector2(0, 1);
        prt.anchoredPosition = Vector2.zero; prt.sizeDelta = new Vector2(1920, 1080);

        Img("仙石重铸_合并底图", panel, "仙石重铸_合并底图_1920x1080", 0, 0, 1920, 1080, true);

        // 导航
        var nav = R("导航", panel); P(nav, 0, 0, 1920, 1080);
        string[] 页签名 = { "法器打造", "法器洗练", "仙石镶嵌", "仙石重铸", "符文附魔", "符文熔炼", "符文洗练", "符文融合" };
        for (int i = 0; i < 页签名.Length; i++) Hit(页签名[i], nav, 246 + 188 * i, 10, 179, 71);
        Hit("详情", nav, 1752, 22, 52, 47);
        Hit("关闭", nav, 1814, 22, 52, 47);

        // 左panel：仙石列表 8列x6行 + 翻页
        var left = R("左panel", panel); P(left, 0, 0, 1920, 1080);
        var 背包 = R("背包", left); P(背包, 37, 201, 920, 743);
        var grid = 背包.gameObject.AddComponent<GridLayoutGroup>();
        grid.cellSize = new Vector2(118, 125); grid.spacing = new Vector2(-3, 0);
        grid.startCorner = GridLayoutGroup.Corner.UpperLeft; grid.startAxis = GridLayoutGroup.Axis.Horizontal;
        grid.childAlignment = TextAnchor.UpperLeft;
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount; grid.constraintCount = 8;

        var 上一页 = Btn("上一页", left, "上一页_禁用_55x45", 365, 983, 55, 45);
        var 下一页 = Btn("下一页", left, "下一页_常态_55x45", 574, 983, 55, 45);
        var 页数 = Txt("当前页", left, "1", 463, 988, 21, 32, 27, "#FFEDC6", TextAlignmentOptions.Center);
        Txt("分页符", left, "/", 490, 988, 14, 32, 27, "#A59568", TextAlignmentOptions.Center);
        Txt("总页数", left, "2", 510, 988, 21, 32, 27, "#FFEDC6", TextAlignmentOptions.Center);

        // 右panel：重铸前后对照
        var right = R("右panel", panel); P(right, 0, 0, 1920, 1080);
        var icon = Img("icon", right, null, 1360, 224, 166, 161);
        var 艺术字 = Img("艺术字", right, "物品标牌_宇品_66x30", 1349, 464, 66, 30);
        var 品质Name = Txt("品质Name", 艺术字.transform, "宇品", 0, 0, 66, 30, 21, "#FFF1CF", TextAlignmentOptions.Center);
        var name = Txt("name", right, "清心玉", 1429, 462, 108, 35, 35, "#203B36", TextAlignmentOptions.Center, 0, false, true);

        Txt("当前词条标题", right, "当前词条", 1047, 533, 100, 30, 25, "#FFF0CD", TextAlignmentOptions.Center, 802);
        Txt("当前无暇", right, "无暇", 1304, 539, 45, 23, 20, "#EFE6CA", TextAlignmentOptions.Center, 139);
        Txt("洗练前无暇", right, "0", 1349, 535, 40, 28, 24, "#FFDA86", TextAlignmentOptions.Left);
        var 洗练前词条 = Build词条区(right, "洗练前词条Content", 1029, 587.5f);

        var 保留按钮 = Btn("保留按钮", right, "保留_常态_96x46", 1395, 705, 96, 46);
        Txt("Text (TMP)", 保留按钮.transform, "保留", 0, 0, 96, 46, 24, "#735522", TextAlignmentOptions.Center, 807);

        Txt("重铸结果标题", right, "重铸结果", 1524, 533, 100, 30, 25, "#FFF0CD", TextAlignmentOptions.Center, 820);
        Txt("结果无暇", right, "无暇", 1781, 539, 45, 23, 20, "#EFE6CA", TextAlignmentOptions.Center, 139);
        Txt("洗练后无暇", right, "0", 1826, 535, 40, 28, 24, "#FFDA86", TextAlignmentOptions.Left);
        var 洗练后词条 = Build词条区(right, "洗练后词条Content", 1506, 587.5f);

        var 箭头 = Img("箭头", right, null, 1424, 650, 60, 60);

        var 粉尘Icon = Img("粉尘icon", right, null, 1392, 912, 38, 36);
        Txt("单次消耗", right, "单次消耗", 1294, 916, 88, 26, 22, "#5C6557", TextAlignmentOptions.Center, 804);
        var 当前粉尘Count = Txt("当前粉尘Count", right, "31亿", 1440, 914, 53, 30, 25, "#0D6E5B", TextAlignmentOptions.Center, 0, false, true);
        Txt("斜杠", right, "/", 1503, 914, 12, 30, 25, "#978961", TextAlignmentOptions.Center);
        var 最大粉尘Count = Txt("最大粉尘Count", right, "500万", 1525, 914, 67, 30, 25, "#203B36", TextAlignmentOptions.Center, 0, false, true);

        var 重铸按钮 = Hit("重铸按钮", right, 1187, 963, 238, 66, true);
        Img("背景", 重铸按钮.transform, "单次操作_常态_250x78", -6, -3, 250, 78);
        Txt("Text (TMP)", 重铸按钮.transform, "重铸", 0, 0, 238, 66, 29, "#FFF3D5", TextAlignmentOptions.Center, 821, true);

        var 一键无暇按钮 = Hit("一键无暇按钮", right, 1461, 963, 238, 66, true);
        Img("背景", 一键无暇按钮.transform, "一键无暇_常态_258x86", -10, -10, 258, 86);
        Txt("Text (TMP)", 一键无暇按钮.transform, "一键无暇", 74, 16, 128, 34, 29, "#FFEFD0", TextAlignmentOptions.Center, 805, true);

        // 弹窗放最后，保证显示在最上层
        无暇弹窗.SetAsLastSibling();

        panel.gameObject.SetActive(false);

        // 字段绑定
        var comp2 = panel.GetComponent<仙石重铸panel>();
        Set(comp2, "仙石重铸无暇提示弹窗", 无暇弹窗.GetComponent<仙石重铸无暇提示弹窗>());
        Set(comp2, "重铸确认保留弹窗", c.transform.Find("Canvas/重铸确认保留弹窗").GetComponent<重铸确认保留弹窗>());
        Set(comp2, "Content", 背包.gameObject);
        Set(comp2, "左Button", 上一页);
        Set(comp2, "右Button", 下一页);
        Set(comp2, "页数", 页数);
        Set(comp2, "艺术字", 艺术字);
        Set(comp2, "品质Name", 品质Name);
        Set(comp2, "品质标牌Sprite", 品质标牌());
        Set(comp2, "icon", icon);
        Set(comp2, "nameObj", name.gameObject);
        Set(comp2, "nameText", name);
        Set(comp2, "保留Button", 保留按钮);
        Set(comp2, "重铸Button", 重铸按钮);
        Set(comp2, "当前粉尘Count", 当前粉尘Count);
        Set(comp2, "最大粉尘Count", 最大粉尘Count);
        Set(comp2, "洗练前词条", 洗练前词条);
        Set(comp2, "洗练后词条", 洗练后词条);
        Set(comp2, "箭头", 箭头.gameObject);
        Set(comp2, "粉尘Icon", 粉尘Icon.gameObject);

        int 子节点数 = panel.childCount;
        PrefabUtility.SaveAsPrefabAsset(c, path);
        PrefabUtility.UnloadPrefabContents(c);
        return "仙石重铸panel rebuilt: children=" + 子节点数;
    }
}
