using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEditor;

/// <summary>仙女殿 V03 拼装：主界面(02) + 三个列表item + 灵植赠送弹窗(03)</summary>
public class BuildXianNvPanel
{
    const string ART = "Assets/Resources/Sprite/仙女殿新/";
    const string PREFAB_DIR = "Assets/Resources/Prefabs/Window/仙女殿/";
    static readonly string[] 品质名 = { "黄品", "玄品", "地品", "天品", "宇品", "宙品", "洪品", "荒品" };

    static TMP_FontAsset Font;
    static Material BrightMat;

    static Sprite S(string name)
    {
        var sp = AssetDatabase.LoadAssetAtPath<Sprite>(ART + name + ".png");
        if (sp == null) Debug.LogWarning("[BuildXianNv] sprite missing: " + name);
        return sp;
    }

    static Color C(string hex)
    {
        Color c;
        if (!ColorUtility.TryParseHtmlString(hex, out c)) c = Color.white;
        return c;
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

    static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
    }

    static Image Img(string n, Transform p, string sprite, float x, float y, float w, float h, bool ray = false)
    {
        var rt = R(n, p); P(rt, x, y, w, h);
        var i = rt.gameObject.AddComponent<Image>();
        i.sprite = S(sprite); i.raycastTarget = ray; i.type = Image.Type.Simple;
        if (i.sprite == null) i.color = new Color(1, 1, 1, 0);
        return i;
    }

    static TextMeshProUGUI Txt(string n, Transform p, string s, float x, float y, float w, float h,
        float size, string hex, TextAlignmentOptions al, int key = 0, bool bold = false, bool wrap = false, float lineSpacing = 0)
    {
        var rt = R(n, p); P(rt, x, y, w, h);
        var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        t.font = Font; t.fontSharedMaterial = Font.material; t.text = s; t.fontSize = size;
        t.color = C(hex); t.alignment = al; t.enableWordWrapping = wrap; t.raycastTarget = false;
        t.lineSpacing = lineSpacing;
        t.enableAutoSizing = false;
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
        if (f == null) { Debug.LogWarning("[BuildXianNv] field missing: " + field); return; }
        f.SetValue(target, v);
    }

    static void Clear(Transform t)
    {
        for (int i = t.childCount - 1; i >= 0; i--) UnityEngine.Object.DestroyImmediate(t.GetChild(i).gameObject);
    }

    // ---------------- item 预制体 ----------------

    static Sprite 旧头像, 旧灵植Icon, 旧赠礼Icon, 旧锁底, 旧遮罩;

    static void 读取旧占位图()
    {
        var old = AssetDatabase.LoadAssetAtPath<GameObject>(PREFAB_DIR + "仙女列表item.prefab");
        if (old != null)
        {
            var t = old.transform.Find("bg/content/头像/icon");
            if (t != null) 旧头像 = t.GetComponent<Image>().sprite;
        }
        old = AssetDatabase.LoadAssetAtPath<GameObject>(PREFAB_DIR + "仙女灵植item.prefab");
        if (old != null)
        {
            var t = old.transform.Find("bg/icon");
            if (t != null) 旧灵植Icon = t.GetComponent<Image>().sprite;
        }
        old = AssetDatabase.LoadAssetAtPath<GameObject>(PREFAB_DIR + "灵植赠送Item.prefab");
        if (old != null)
        {
            var t = old.transform.Find("icon");
            if (t != null) 旧赠礼Icon = t.GetComponent<Image>().sprite;
            var l = old.transform.Find("锁/mask/bg");
            if (l != null) 旧锁底 = l.GetComponent<Image>().sprite;
        }
        if (旧锁底 == null)
        {
            old = AssetDatabase.LoadAssetAtPath<GameObject>(PREFAB_DIR + "仙女列表item.prefab");
            if (old != null)
            {
                var l = old.transform.Find("锁/mask/bg");
                if (l != null) 旧锁底 = l.GetComponent<Image>().sprite;
            }
        }

        var 主界面 = AssetDatabase.LoadAssetAtPath<GameObject>(PREFAB_DIR + "仙女殿界面.prefab");
        if (主界面 != null)
        {
            var dm = 主界面.transform.Find("Canvas/详情窗口 (1)/Canvas/mask");
            if (dm != null) 旧遮罩 = dm.GetComponent<Image>().sprite;
        }
    }

    static void Save(string path, GameObject root)
    {
        PrefabUtility.SaveAsPrefabAsset(root, path);
        UnityEngine.Object.DestroyImmediate(root);
    }

    static void Build列表Item()
    {
        var root = new GameObject("仙女列表item", typeof(RectTransform));
        var rt = (RectTransform)root.transform;
        rt.anchorMin = new Vector2(0, 1); rt.anchorMax = new Vector2(0, 1); rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(345, 103);

        var comp = root.AddComponent<仙女列表item>();

        var bg = root.AddComponent<Image>();
        bg.sprite = S("仙女名录行_常态_345x103"); bg.raycastTarget = true; bg.type = Image.Type.Simple;

        var content = R("content", root.transform); Stretch(content);

        var avatar = R("头像", content); P(avatar, 10, 9, 85, 85);
        var avatarImg = avatar.gameObject.AddComponent<Image>();
        avatarImg.sprite = 旧头像; avatarImg.raycastTarget = false;

        var name = Txt("name", content, "秦照雪", 113, 19, 161, 27, 27, "#FFEDC6", TextAlignmentOptions.Center);
        var heart = Txt("爱心", content, "♥", 113, 61, 17, 28, 23, "#EB8D94", TextAlignmentOptions.Center);
        var lv = Txt("等级", content, "LV.51", 138, 61, 47, 25, 21, "#FFEDC6", TextAlignmentOptions.Center);

        var barBg = Img("进度条背景框", content, "深底进度槽_113x11", 193, 68, 113, 11);
        var bar = Img("进度条", content, "好感进度_102x9", 194, 69, 111, 9);
        bar.type = Image.Type.Filled; bar.fillMethod = Image.FillMethod.Horizontal;
        bar.fillOrigin = 0; bar.fillAmount = 0.45f;

        var 锁 = R("锁", root.transform); Stretch(锁);
        var mask = R("mask", 锁); Stretch(mask);
        var maskImg = mask.gameObject.AddComponent<Image>();
        maskImg.color = new Color(0, 0, 0, 0); maskImg.raycastTarget = false;
        var 锁bg = R("bg", mask); 锁bg.anchorMin = 锁bg.anchorMax = new Vector2(0.5f, 0.5f);
        锁bg.sizeDelta = new Vector2(295, 44); 锁bg.anchoredPosition = Vector2.zero;
        var 锁bgImg = 锁bg.gameObject.AddComponent<Image>();
        锁bgImg.sprite = 旧锁底; 锁bgImg.raycastTarget = false;
        Txt("Text (TMP)", 锁bg, "未解锁", 0, 0, 295, 44, 26, "#FFFFFF", TextAlignmentOptions.Center);
        锁.gameObject.SetActive(false);

        Set(comp, "bg", bg);
        Set(comp, "content", content.gameObject);
        Set(comp, "头像", avatarImg);
        Set(comp, "name", name);
        Set(comp, "等级", lv);
        Set(comp, "进度条", bar);
        Set(comp, "锁", 锁.gameObject);

        Save(PREFAB_DIR + "仙女列表item.prefab", root);
    }

    static void Build等级Item()
    {
        var root = new GameObject("好感度等级item", typeof(RectTransform));
        var rt = (RectTransform)root.transform;
        rt.anchorMin = new Vector2(0, 1); rt.anchorMax = new Vector2(0, 1); rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(577, 41);

        var comp = root.AddComponent<好感度等级item>();
        var bg = root.AddComponent<Image>();
        bg.sprite = S("好感加成_达成_577x41"); bg.raycastTarget = false; bg.type = Image.Type.Simple;

        var lv = Txt("等级Text", root.transform, "5级", 0, 7, 88, 26, 22, "#FFF8E0", TextAlignmentOptions.Center);
        var attr = Txt("效果Text", root.transform, "元素伤害", 118, 7, 262, 26, 22, "#254038", TextAlignmentOptions.Center);
        var val = Txt("数值Text", root.transform, "+10%", 390, 7, 169, 26, 22, "#116657", TextAlignmentOptions.Right);

        Set(comp, "bg", bg);
        Set(comp, "等级Text", lv);
        Set(comp, "效果Text", attr);
        Set(comp, "数值Text", val);

        Save(PREFAB_DIR + "好感度等级item.prefab", root);
    }

    static void Build灵植Item()
    {
        var root = new GameObject("仙女灵植item", typeof(RectTransform));
        var rt = (RectTransform)root.transform;
        rt.anchorMin = new Vector2(0, 1); rt.anchorMax = new Vector2(0, 1); rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(70, 70);

        var comp = root.AddComponent<仙女灵植item>();
        var bg = root.AddComponent<Image>();
        bg.sprite = S("喜好灵植_黄品_70x70"); bg.raycastTarget = true; bg.type = Image.Type.Simple;
        root.AddComponent<仙女灵植itemImage>();

        var icon = R("icon", root.transform); P(icon, 7, 4, 56, 56);
        var iconImg = icon.gameObject.AddComponent<Image>();
        iconImg.sprite = 旧灵植Icon; iconImg.raycastTarget = false;

        Set(comp, "bg", bg);
        Set(comp, "icon", iconImg);

        Save(PREFAB_DIR + "仙女灵植item.prefab", root);
    }

    static void Build赠送Item()
    {
        var root = new GameObject("灵植赠送Item", typeof(RectTransform));
        var rt = (RectTransform)root.transform;
        rt.anchorMin = new Vector2(0, 1); rt.anchorMax = new Vector2(0, 1); rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(140, 160);

        var comp = root.AddComponent<灵植赠送item>();
        var bg = root.AddComponent<Image>();
        bg.sprite = S("赠礼灵植_黄品_140x160"); bg.raycastTarget = true; bg.type = Image.Type.Simple;
        var btn = root.AddComponent<Button>();
        btn.transition = Selectable.Transition.None; btn.targetGraphic = bg;

        var icon = R("icon", root.transform); P(icon, 26, 35, 88, 83);
        var iconImg = icon.gameObject.AddComponent<Image>();
        iconImg.sprite = 旧赠礼Icon; iconImg.raycastTarget = false;

        var name = Txt("name", root.transform, "紫晶铃", 7, 118, 126, 33, 17, "#FFF4DA", TextAlignmentOptions.Center);
        var count = Txt("count", root.transform, "999", 60, 11, 60, 24, 20, "#132F2E", TextAlignmentOptions.Right);

        Set(comp, "bg", bg);
        Set(comp, "icon", iconImg);
        Set(comp, "name", name);
        Set(comp, "count", count);

        Save(PREFAB_DIR + "灵植赠送Item.prefab", root);
    }

    // ---------------- 02 仙女殿主界面 ----------------

    static void BuildListPanel(Transform bg, out GameObject contentGO)
    {
        var scrollRT = R("列表", bg); P(scrollRT, 39, 162, 345, 873);
        var scroll = scrollRT.gameObject.AddComponent<ScrollRect>();
        scroll.horizontal = false; scroll.vertical = true;
        scroll.movementType = ScrollRect.MovementType.Clamped; scroll.scrollSensitivity = 30;

        var vp = R("Viewport", scrollRT); Stretch(vp);
        var vpImg = vp.gameObject.AddComponent<Image>();
        vpImg.color = new Color(1, 1, 1, 0.004f); vpImg.raycastTarget = true;
        vp.gameObject.AddComponent<RectMask2D>();

        var content = R("Content", vp);
        content.anchorMin = new Vector2(0, 1); content.anchorMax = new Vector2(1, 1);
        content.pivot = new Vector2(0.5f, 1); content.anchoredPosition = Vector2.zero; content.sizeDelta = Vector2.zero;
        var vl = content.gameObject.AddComponent<VerticalLayoutGroup>();
        vl.childAlignment = TextAnchor.UpperCenter; vl.spacing = 7;
        vl.childForceExpandWidth = false; vl.childForceExpandHeight = false;
        vl.childControlWidth = false; vl.childControlHeight = false;
        var fitter = content.gameObject.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        scroll.viewport = vp; scroll.content = content;
        contentGO = content.gameObject;
    }

    static RectTransform BuildLevelList(Transform bg)
    {
        var list = R("等级列表", bg); P(list, 1292, 524, 577, 262);
        var vl = list.gameObject.AddComponent<VerticalLayoutGroup>();
        vl.childAlignment = TextAnchor.UpperCenter; vl.spacing = 3;
        vl.childForceExpandWidth = false; vl.childForceExpandHeight = false;
        vl.childControlWidth = false; vl.childControlHeight = false;
        return list;
    }

    static RectTransform Build灵植List(Transform bg)
    {
        var list = R("灵植列表", bg); P(list, 1286, 952, 588, 70);
        var hl = list.gameObject.AddComponent<HorizontalLayoutGroup>();
        hl.childAlignment = TextAnchor.MiddleLeft; hl.spacing = 4;
        hl.childForceExpandWidth = false; hl.childForceExpandHeight = false;
        hl.childControlWidth = false; hl.childControlHeight = false;
        return list;
    }

    static void BuildMain()
    {
        var path = PREFAB_DIR + "仙女殿界面.prefab";
        var c = PrefabUtility.LoadPrefabContents(path);
        var canvas = c.transform.Find("Canvas");
        var bgT = canvas.Find("bg");
        var bgImg = bgT.GetComponent<Image>();
        bgImg.sprite = S("仙女殿_合并底图_1920x1080");
        bgImg.raycastTarget = true;
        var bgRT = (RectTransform)bgT; Stretch(bgRT);
        Clear(bgT);

        // 顶栏热区（图标已烘焙在底图里）
        Hit("详情按钮", bgT, 1752, 22, 52, 47);
        Hit("退出按钮", bgT, 1814, 22, 52, 47);

        GameObject 列表ContentGO;
        BuildListPanel(bgT, out 列表ContentGO);

        // 立绘 + 诗签
        var 立绘 = Img("立绘", bgT, "秦照雪_即梦全身场景_845x865", 410, 82, 845, 865);
        Img("诗签整底", bgT, "诗签整底_106x555", 436, 144, 106, 555);
        var 仙子名 = Txt("仙子名", bgT, "秦照雪", 467, 176, 45, 149, 42, "#FFE9B6", TextAlignmentOptions.Center, 0, false, true);
        var 描述1 = Txt("描述1", bgT, "寒锋映雪，心若冰壶", 458, 383, 27, 270, 23, "#FFF8E4", TextAlignmentOptions.Center, 0, false, true);
        var 描述2 = Txt("描述2", bgT, "霜华照夜，剑凛九霄", 495, 383, 27, 270, 23, "#FFF8E4", TextAlignmentOptions.Center, 0, false, true);

        // 三个操作按钮
        var 双修 = Btn("双修按钮", bgT, "绛红按钮_221_常态_233x78", 472, 971, 233, 78);
        Txt("Text (TMP)", 双修.transform, "双修", 6, 3, 221, 66, 29, "#FFF3D5", TextAlignmentOptions.Center, 838, true);
        var 赠送 = Btn("赠送按钮", bgT, "金色按钮_221_常态_235x80", 715, 970, 235, 80);
        Txt("Text (TMP)", 赠送.transform, "赠送", 7, 4, 221, 66, 29, "#FFEFD0", TextAlignmentOptions.Center, 839, true);
        var 一键升级 = Btn("一键升级按钮", bgT, "墨绿按钮_221_常态_233x78", 960, 971, 233, 78);
        Txt("Text (TMP)", 一键升级.transform, "一键升级", 6, 3, 221, 66, 29, "#FFF3D5", TextAlignmentOptions.Center, 840, true);

        // 右侧信息
        Txt("姓名标签", bgT, "姓名", 1292, 165, 44, 26, 22, "#647165", TextAlignmentOptions.Center, 833);
        var 姓名 = Txt("姓名", bgT, "秦照雪", 1368, 163, 92, 30, 30, "#855930", TextAlignmentOptions.Center);
        Txt("身份标签", bgT, "身份", 1292, 207, 44, 26, 22, "#647165", TextAlignmentOptions.Center, 834);
        var 身份 = Txt("身份", bgT, "霜华剑仙，青冥剑阁守剑人", 1368, 207, 264, 26, 22, "#203B36", TextAlignmentOptions.Left);
        Txt("性格标签", bgT, "性格", 1292, 249, 44, 26, 22, "#647165", TextAlignmentOptions.Center, 835);
        var 性格 = Txt("性格", bgT, "冷冽寡言，剑心澄明，只以剑论高低，待你却总留半招。", 1368, 249, 484, 58, 22, "#203B36", TextAlignmentOptions.TopLeft, 0, false, true, 6);
        Txt("简介标签", bgT, "简介", 1292, 323, 44, 26, 22, "#647165", TextAlignmentOptions.Center, 836);
        var 简介 = Txt("简介", bgT, "生于万剑冢，三岁抱剑而眠，剑意如霜雪覆野。", 1368, 323, 484, 57, 22, "#203B36", TextAlignmentOptions.TopLeft, 0, false, true, 6);

        var 每级标题 = Txt("每级效果标题", bgT, "每提升一级，最终伤害", 1444, 484, 225, 26, 22, "#203B36", TextAlignmentOptions.Center);
        var 每级效果 = Txt("每级效果", bgT, "+1%", 1669, 484, 48, 26, 22, "#997035", TextAlignmentOptions.Center, 0, true);

        var 等级列表 = BuildLevelList(bgT);

        Img("好感进度底", bgT, "浅底进度槽_329x14", 1391, 861, 329, 14);
        var 好感进度条 = Img("好感进度条", bgT, "好感进度_136x14", 1391, 861, 329, 14);
        好感进度条.type = Image.Type.Filled; 好感进度条.fillMethod = Image.FillMethod.Horizontal;
        好感进度条.fillOrigin = 0; 好感进度条.fillAmount = 0.42f;

        var 好感等级 = Txt("好感等级", bgT, "Lv.51", 1325, 854, 54, 28, 24, "#203B36", TextAlignmentOptions.Center);
        var 当前好感 = Txt("当前好感", bgT, "83万", 1724, 854, 70, 28, 24, "#203B36", TextAlignmentOptions.Right);
        Txt("好感斜杠", bgT, "/", 1796, 854, 12, 28, 24, "#203B36", TextAlignmentOptions.Center);
        var 最大好感 = Txt("最大好感", bgT, "200万", 1810, 854, 60, 28, 24, "#203B36", TextAlignmentOptions.Left);

        var 灵植列表 = Build灵植List(bgT);

        // 示例 item（运行时会被清空重生成，仅用于编辑器预览）
        var listItem = AssetDatabase.LoadAssetAtPath<GameObject>(PREFAB_DIR + "仙女列表item.prefab");
        var lvItem = AssetDatabase.LoadAssetAtPath<GameObject>(PREFAB_DIR + "好感度等级item.prefab");
        var zhItem = AssetDatabase.LoadAssetAtPath<GameObject>(PREFAB_DIR + "仙女灵植item.prefab");
        string[] 示例名 = { "秦照雪", "白蘅芜", "顾熔霜", "姜卷舒", "谢云篆", "裴明光", "温鹿鸣", "崔绛雪" };
        int[] 示例等级 = { 51, 23, 62, 71, 43, 54, 60, 64 };
        for (int i = 0; i < 8; i++)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(listItem, 列表ContentGO.transform);
            go.name = "仙女列表item" + (i == 0 ? "" : " (" + i + ")");
            go.transform.Find("content/name").GetComponent<TextMeshProUGUI>().text = 示例名[i];
            go.transform.Find("content/等级").GetComponent<TextMeshProUGUI>().text = "LV." + 示例等级[i];
            go.transform.Find("content/进度条").GetComponent<Image>().fillAmount = 0.2f + 0.08f * i;
            var 头像图 = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/Sprite/仙子头像/" + (i + 1) + ".png");
            if (头像图 != null) go.transform.Find("content/头像").GetComponent<Image>().sprite = 头像图;
        }
        string[] 等级示例 = { "5级", "12级", "20级", "30级", "60级", "100级" };
        string[] 属性示例 = { "元素伤害", "职业伤害", "元素穿透", "暴击率", "暴击伤害", "攻击力" };
        string[] 数值示例 = { "+10%", "+20%", "+30%", "+20%", "+300%", "+1000%" };
        for (int i = 0; i < 6; i++)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(lvItem, 等级列表);
            go.name = "好感度等级item" + (i == 0 ? "" : " (" + i + ")");
            go.transform.Find("等级Text").GetComponent<TextMeshProUGUI>().text = 等级示例[i];
            go.transform.Find("效果Text").GetComponent<TextMeshProUGUI>().text = 属性示例[i];
            go.transform.Find("数值Text").GetComponent<TextMeshProUGUI>().text = 数值示例[i];
            bool 达成 = i < 4;
            go.GetComponent<Image>().sprite = S(达成 ? "好感加成_达成_577x41" : "好感加成_未达成_577x41");
            var ac = 达成 ? "#254038" : "#727871"; var vc = 达成 ? "#116657" : "#727871";
            go.transform.Find("效果Text").GetComponent<TextMeshProUGUI>().color = C(ac);
            go.transform.Find("数值Text").GetComponent<TextMeshProUGUI>().color = C(vc);
        }
        for (int i = 0; i < 8; i++)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(zhItem, 灵植列表);
            go.name = "仙女灵植item" + (i == 0 ? "" : " (" + i + ")");
            go.GetComponent<Image>().sprite = S("喜好灵植_" + 品质名[i] + "_70x70");
            var 图集 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子" + (i % 3 + 1));
            if (图集 != null && 图集.Length > 0)
                go.transform.Find("icon").GetComponent<Image>().sprite = 图集[(i * 3 + 4) % 图集.Length];
        }

        // 接线
        var comp = c.GetComponent<仙女殿界面>();
        Set(comp, "退出按钮", bgT.Find("退出按钮").GetComponent<Button>());
        Set(comp, "赠送按钮", 赠送);
        Set(comp, "列表Content", 列表ContentGO);
        Set(comp, "立绘", 立绘);
        Set(comp, "仙子名", 仙子名);
        Set(comp, "描述1", 描述1);
        Set(comp, "描述2", 描述2);
        Set(comp, "姓名", 姓名);
        Set(comp, "身份", 身份);
        Set(comp, "性格", 性格);
        Set(comp, "简介", 简介);
        Set(comp, "每级效果", 每级效果);
        Set(comp, "每级效果标题", 每级标题);
        Set(comp, "好感等级", 好感等级);
        Set(comp, "当前好感", 当前好感);
        Set(comp, "最大好感", 最大好感);
        Set(comp, "好感进度条", 好感进度条);
        Set(comp, "等级列表Content", 等级列表.gameObject);
        Set(comp, "灵植列表Content", 灵植列表.gameObject);
        Set(comp, "详情Button", bgT.Find("详情按钮").GetComponent<Button>());
        var gift = canvas.Find("灵植赠送窗口");
        if (gift != null) Set(comp, "赠送窗口", gift.GetComponent<灵植赠送窗口>());
        var detail = canvas.Find("详情窗口 (1)");
        if (detail != null) Set(comp, "详情界面", detail.gameObject);

        PrefabUtility.SaveAsPrefabAsset(c, path);
        PrefabUtility.UnloadPrefabContents(c);
    }

    // ---------------- 03 灵植赠送弹窗 ----------------

    static void BuildGift()
    {
        var path = PREFAB_DIR + "仙女殿界面.prefab";
        var c = PrefabUtility.LoadPrefabContents(path);
        var gift = c.transform.Find("Canvas/灵植赠送窗口");
        var gcanvas = gift.Find("Canvas");
        Clear(gcanvas);

        var mask = R("mask", gcanvas); Stretch(mask);
        var maskImg = mask.gameObject.AddComponent<Image>();
        // 与项目其他浮窗保持一致：内置 UISprite 九宫格 + 黑色 0.6
        var 遮罩图 = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        if (遮罩图 == null) 遮罩图 = 旧遮罩;
        maskImg.sprite = 遮罩图;
        maskImg.type = Image.Type.Sliced;
        maskImg.color = new Color(0, 0, 0, 0.6f); maskImg.raycastTarget = true;
        var maskBtn = mask.gameObject.AddComponent<Button>();
        maskBtn.transition = Selectable.Transition.None; maskBtn.targetGraphic = maskImg;

        var 弹窗 = R("弹窗", gcanvas);
        弹窗.anchorMin = 弹窗.anchorMax = new Vector2(0.5f, 0.5f); 弹窗.pivot = new Vector2(0.5f, 0.5f);
        弹窗.sizeDelta = new Vector2(1220, 654); 弹窗.anchoredPosition = Vector2.zero;
        var bg = 弹窗.gameObject.AddComponent<Image>();
        bg.sprite = S("赠送_合并底图_1220x654"); bg.type = Image.Type.Simple; bg.raycastTarget = true;

        Img("弹窗题字", 弹窗, "弹窗题字_赠送_62x29", 79, 27, 62, 29);
        var 关闭 = Hit("关闭弹窗", 弹窗, 1161, 18, 54, 48);

        Txt("赠予标签", 弹窗, "赠予", 48, 108, 72, 28, 24, "#203B36", TextAlignmentOptions.Center, 841);
        var 赠予对象 = Txt("赠予对象", 弹窗, "秦照雪", 120, 110, 89, 29, 29, "#203B36", TextAlignmentOptions.Center);

        Txt("好感度标签", 弹窗, "好感度", 857, 109, 64, 28, 24, "#203B36", TextAlignmentOptions.Center, 143);
        var 好感等级 = Txt("好感等级", 弹窗, "Lv.51", 933, 109, 97, 28, 24, "#203B36", TextAlignmentOptions.Left);
        var 当前好感 = Txt("当前好感", 弹窗, "83万", 1020, 109, 58, 28, 24, "#203B36", TextAlignmentOptions.Right);
        Txt("好感斜杠", 弹窗, "/", 1080, 109, 12, 28, 24, "#203B36", TextAlignmentOptions.Center);
        var 最大好感 = Txt("最大好感", 弹窗, "200万", 1094, 109, 78, 28, 24, "#203B36", TextAlignmentOptions.Left, 0, true);

        var 背包 = R("背包", 弹窗); P(背包, 43, 164, 1134, 322);
        var grid = 背包.gameObject.AddComponent<GridLayoutGroup>();
        grid.cellSize = new Vector2(140, 160); grid.spacing = new Vector2(2, 2);
        grid.startCorner = GridLayoutGroup.Corner.UpperLeft; grid.startAxis = GridLayoutGroup.Axis.Horizontal;
        grid.childAlignment = TextAnchor.UpperLeft;
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount; grid.constraintCount = 8;

        var 左翻页 = Btn("左翻页", 弹窗, "赠送上一页_禁用_51x42", 497, 566, 51, 42);
        var 右翻页 = Btn("右翻页", 弹窗, "下一页_禁用_51x42", 673, 566, 51, 42);
        var 页数 = Txt("页数", 弹窗, "1", 578, 571, 20, 31, 26, "#203B36", TextAlignmentOptions.Center);
        Txt("分页符", 弹窗, "/", 604, 571, 12, 31, 26, "#A59568", TextAlignmentOptions.Center);
        var 总页数 = Txt("总页数", 弹窗, "1", 622, 571, 21, 31, 26, "#203B36", TextAlignmentOptions.Center);

        Txt("tip", 弹窗, "右键赠送，长按右键快速赠送，Shift + 右键赠送该灵植的全部库存。喜好灵植好感度翻倍。",
            190, 512, 840, 25, 21, "#203B36", TextAlignmentOptions.Center, 842);

        // 示例 item
        var item = AssetDatabase.LoadAssetAtPath<GameObject>(PREFAB_DIR + "灵植赠送Item.prefab");
        string[] 花名 = { "紫晶铃", "变异·紫晶铃", "灵犀铃", "幽兰铃", "空谷幽兰", "变异·空谷幽兰", "三生花", "赤阳花", "寒星兰", "变异·赤阳花", "九幽紫", "紫幽草" };
        string[] 花数 = { "4985", "16", "362", "1636", "8078", "3", "1696", "3896", "631", "5", "520", "2270" };
        int[] 花品 = { 0, 1, 2, 3, 4, 5, 6, 7, 2, 5, 3, 1 };
        for (int i = 0; i < 12; i++)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(item, 背包);
            go.name = "灵植赠送Item" + (i == 0 ? "" : " (" + i + ")");
            go.GetComponent<Image>().sprite = S("赠礼灵植_" + 品质名[花品[i]] + "_140x160");
            go.transform.Find("name").GetComponent<TextMeshProUGUI>().text = 花名[i];
            go.transform.Find("count").GetComponent<TextMeshProUGUI>().text = 花数[i];
            var 图集 = Resources.LoadAll<Sprite>("Sprite/灵植icon/种子" + (i % 3 + 1));
            if (图集 != null && 图集.Length > 0)
                go.transform.Find("icon").GetComponent<Image>().sprite = 图集[(i * 2 + 1) % 图集.Length];
        }

        var comp = gift.GetComponent<灵植赠送窗口>();
        Set(comp, "mask", maskBtn);
        Set(comp, "背包", 背包.gameObject);
        Set(comp, "左翻页", 左翻页);
        Set(comp, "右翻页", 右翻页);
        Set(comp, "页数", 页数);
        Set(comp, "总页数", 总页数);
        Set(comp, "赠予对象", 赠予对象);
        Set(comp, "好感等级", 好感等级);
        Set(comp, "当前好感", 当前好感);
        Set(comp, "最大好感", 最大好感);

        PrefabUtility.SaveAsPrefabAsset(c, path);
        PrefabUtility.UnloadPrefabContents(c);
    }

    public static string Run()
    {
        AssetDatabase.Refresh();
        Font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Art/Font/ttf/演示魁本楷书 SDF.asset");
        BrightMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Shaders/UIBrightness.mat");
        if (Font == null) return "font missing";

        读取旧占位图();
        Build列表Item();
        Build等级Item();
        Build灵植Item();
        Build赠送Item();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        BuildMain();
        BuildGift();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        return "仙女殿 rebuild done";
    }
}
