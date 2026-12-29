using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using static 灵植园界面拼装;

/// <summary>
/// 把灵植园里的 6 个弹窗（种植 / 施肥 / 土地升级 / 背包 / 商店 / 自动种植）
/// 按「灵植园_水墨全套拆分_去仙鹤_V25 / 02_布局与交互」的坐标重拼，
/// 并把 5 种物品格预制体换成新美术（品质底格 + 品级签 + 名称 + 数量）。
/// 图标（种子/作物/肥料）继续沿用旧资源。
/// 菜单：工具 / 拼装灵植园弹窗
/// </summary>
public static class 灵植园弹窗拼装
{
    const string 预制体根 = "Assets/Resources/Prefabs/Window/灵植园/";
    const string 界面路径 = 预制体根 + "灵植园界面.prefab";

    static readonly Color32 标题金 = new Color32(248, 222, 167, 255);
    static readonly Color32 浅金 = new Color32(255, 237, 198, 255);
    static readonly Color32 深绿 = new Color32(30, 66, 59, 255);
    static readonly Color32 亮绿 = new Color32(19, 110, 83, 255);
    static readonly Color32 绿字 = new Color32(20, 106, 88, 255);
    static readonly Color32 灰绿 = new Color32(92, 108, 94, 255);
    static readonly Color32 墨字 = new Color32(33, 60, 53, 255);
    static readonly Color32 数量字 = new Color32(24, 57, 49, 255);
    static readonly Color32 按钮字 = new Color32(255, 241, 200, 255);
    static readonly Color32 价格字 = new Color32(159, 73, 47, 255);
    static readonly Color32 签字 = new Color32(255, 247, 223, 255);

    [MenuItem("工具/拼装灵植园弹窗")]
    public static void 生成()
    {
        初始化素材();

        重做种植item();
        重做肥料item();
        重做灵植背包item();
        重做灵植商店item();
        重做自动种植灵植item();
        重做自动种植肥item("自动种植催生肥item");
        重做自动种植肥item("自动种植增产肥item");
        重做自动种植肥item("自动种植异化肥item");
        重做自动种植肥item("自动种植延时肥item");

        拼种植窗口();
        拼施肥窗口();
        拼土地窗口();
        拼背包窗口();
        拼商店窗口();
        拼自动种植窗口();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("灵植园弹窗拼装完成");
    }

    #region 通用节点

    static Image 图2(string 名, Transform 父, string 目录, string 贴图名, float x, float y, float w, float h)
    {
        return 贴图(名, 父, 取图(目录, 贴图名), x, y, w, h);
    }

    /// <summary>带 Button + UI提亮 的美术底板（按钮视觉本体）。</summary>
    static Image 底板(string 名, Transform 父, Sprite sprite, float x, float y, float w, float h)
    {
        var img = 贴图(名, 父, sprite, x, y, w, h);
        img.raycastTarget = true;
        var btn = img.gameObject.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.transition = Selectable.Transition.None;
        var 提亮 = img.gameObject.AddComponent<UI提亮>();
        提亮.提亮材质 = 提亮材质;
        return img;
    }

    static Button 关闭钮(Transform 父, float 图x, float 图y)
    {
        var btn = 按钮("关闭按钮", 父, 图x - 15, 图y - 14, 49, 49);
        图("关闭icon", btn.transform, "关闭", 15, 14, 20, 20);
        return btn;
    }

    static void 左右角花(Transform 父, float y, float 宽)
    {
        图2("左下角花", 父, "花饰", "左下角花", 11, y, 81, 58);
        图2("右下角花", 父, "花饰", "右下角花", 宽 - 93, y, 81, 58);
    }

    static TextMeshProUGUI 标签(Transform 父, string 名, float x, float y, float w, float h, float 字号,
        Color 色, string 文案, TextAlignmentOptions 对齐 = TextAlignmentOptions.Center)
    {
        var t = 文字(名, 父, x, y, w, h, 字号, 色, 对齐);
        t.text = 文案;
        return t;
    }

    /// <summary>勾选框 + 文案 的一体按钮（一键种植 / 一键施肥 / 全选）。</summary>
    static Button 勾选钮(Transform 父, string 名, string 文案, float x, float y, float 文案x, float 文案宽,
        out Image 方框)
    {
        var btn = 按钮(名, 父, x, y, 132, 30);
        方框 = 图2("方框", btn.transform, "按钮", "未选方框", 0, 1, 27, 27);
        标签(btn.transform, "字_" + 文案, 文案x - x, 0, 文案宽, 30, 24, 深绿, 文案);
        return btn;
    }

    /// <summary>滚动容器：返回 Content（脚本往里实例化 item）。</summary>
    static RectTransform 滚动区(Transform 父, string 名, float x, float y, float w, float h, bool 横向,
        Vector2 格, Vector2 间距, int 每行数, RectOffset 内边距)
    {
        var rt = 节点(名, 父, x, y, w, h);
        var 遮罩图 = rt.gameObject.AddComponent<Image>();
        遮罩图.color = new Color(0, 0, 0, 0);
        遮罩图.raycastTarget = true;
        rt.gameObject.AddComponent<RectMask2D>();

        var 视口 = 铺满("Viewport", rt);
        var 内容 = 节点("Content", 视口, 0, 0, w, h);
        if (横向)
        {
            内容.anchorMin = new Vector2(0, 1);
            内容.anchorMax = new Vector2(0, 1);
            内容.pivot = new Vector2(0, 1);
            内容.anchoredPosition = Vector2.zero;
        }
        else
        {
            内容.anchorMin = new Vector2(0, 1);
            内容.anchorMax = new Vector2(1, 1);
            内容.pivot = new Vector2(0, 1);
            内容.offsetMin = Vector2.zero;
            内容.offsetMax = Vector2.zero;
        }

        var 网格 = 内容.gameObject.AddComponent<GridLayoutGroup>();
        网格.cellSize = 格;
        网格.spacing = 间距;
        网格.padding = 内边距;
        网格.childAlignment = TextAnchor.UpperLeft;
        if (横向)
        {
            网格.constraint = GridLayoutGroup.Constraint.FixedRowCount;
            网格.constraintCount = 1;
        }
        else
        {
            网格.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            网格.constraintCount = 每行数;
        }
        var 适配 = 内容.gameObject.AddComponent<ContentSizeFitter>();
        适配.horizontalFit = 横向 ? ContentSizeFitter.FitMode.PreferredSize : ContentSizeFitter.FitMode.Unconstrained;
        适配.verticalFit = 横向 ? ContentSizeFitter.FitMode.Unconstrained : ContentSizeFitter.FitMode.PreferredSize;

        var 滚动 = rt.gameObject.AddComponent<ScrollRect>();
        滚动.horizontal = 横向;
        滚动.vertical = !横向;
        滚动.movementType = ScrollRect.MovementType.Clamped;
        滚动.scrollSensitivity = 30;
        滚动.viewport = 视口;
        滚动.content = 内容;
        return 内容;
    }

    /// <summary>窗口自己的子 Canvas（mask 与 弹窗 都在它下面）。</summary>
    static Transform 窗口画布(Transform 窗口)
    {
        var 画布 = 窗口.Find("Canvas");
        if (画布 == null) Debug.LogError("窗口下找不到 Canvas：" + 窗口.name);
        return 画布 != null ? 画布 : 窗口;
    }

    /// <summary>窗口重拼前的准备：取出（或补建）居中弹窗，旧内容收进「旧界面」并隐藏。</summary>
    static RectTransform 准备弹窗(Transform 窗口根, float 宽, float 高)
    {
        var 弹窗 = 窗口根.Find("弹窗");
        if (弹窗 == null)
        {
            var rt = 节点("弹窗", 窗口根, 0, 0, 宽, 高);
            弹窗 = rt;
        }
        var 弹窗rt = (RectTransform)弹窗;
        弹窗rt.anchorMin = new Vector2(0.5f, 0.5f);
        弹窗rt.anchorMax = new Vector2(0.5f, 0.5f);
        弹窗rt.pivot = new Vector2(0.5f, 0.5f);
        弹窗rt.anchoredPosition = Vector2.zero;
        弹窗rt.sizeDelta = new Vector2(宽, 高);

        // 弹窗范围内自己吃掉点击：否则点到窗底空白会穿透到 mask，把窗口关掉
        var 挡点击 = 弹窗.GetComponent<Image>();
        if (挡点击 == null) 挡点击 = 弹窗.gameObject.AddComponent<Image>();
        挡点击.sprite = null;
        挡点击.color = new Color(0, 0, 0, 0);
        挡点击.raycastTarget = true;

        var 旧界面 = 弹窗.Find("旧界面");
        if (旧界面 == null)
        {
            旧界面 = 节点("旧界面", 弹窗, 0, 0, 宽, 高);
            for (int i = 弹窗.childCount - 1; i >= 0; i--)
            {
                var 子节点 = 弹窗.GetChild(i);
                if (子节点 == 旧界面) continue;
                子节点.SetParent(旧界面, false);
            }
        }
        旧界面.gameObject.SetActive(false);

        var 旧新界面 = 弹窗.Find("新界面");
        if (旧新界面 != null) Object.DestroyImmediate(旧新界面.gameObject);

        return 铺满("新界面", 弹窗);
    }

    #endregion

    #region 物品格预制体

    static void 清空子节点(Transform 根)
    {
        for (int i = 根.childCount - 1; i >= 0; i--)
            Object.DestroyImmediate(根.GetChild(i).gameObject);
    }

    static void 设为格子(RectTransform 根, float 宽, float 高)
    {
        根.anchorMin = new Vector2(0.5f, 0.5f);
        根.anchorMax = new Vector2(0.5f, 0.5f);
        根.pivot = new Vector2(0.5f, 0.5f);
        根.anchoredPosition = Vector2.zero;
        根.sizeDelta = new Vector2(宽, 高);
    }

    /// <summary>品质底格 + 品级签 + 品级字 + 数量，四个 item 通用。</summary>
    static Image 格子底(Transform 父, float 宽, float 高, out TextMeshProUGUI 数量)
    {
        var 底 = 底板("bg", 父, 取图("物品格", "宙品_品质底格"), 0, 0, 宽, 高);
        图2("品级签", 底.transform, "物品格", "宙品_品级签", 11, 7, 25, 32);
        标签(底.transform, "品级字", 13, 8, 21, 21, 19, 签字, "宙");
        数量 = 标签(底.transform, "count", 宽 - 53, 7, 47, 28, 22, 数量字, "0", TextAlignmentOptions.Center);
        return 底;
    }

    static void 重做种植item()
    {
        var root = PrefabUtility.LoadPrefabContents(预制体根 + "种植item.prefab");
        try
        {
            清空子节点(root.transform);
            设为格子((RectTransform)root.transform, 158, 146);

            var 底 = 格子底(root.transform, 158, 146, out var 数量);
            数量.text = "9999";
            底.gameObject.AddComponent<种植itemImage>();

            var 图标 = 贴图("icon", 底.transform, 取图("控件", "青石"), 44, 26, 70, 70);
            图标.gameObject.name = "icon";
            标签(底.transform, "name", 4, 108, 150, 28, 22, 墨字, "灵植");

            var 组件 = root.GetComponent<种植item>();
            组件.bg = 底.GetComponent<Button>();
            组件.icon = 图标;
            组件.品级签 = 子(底.transform, "品级签").GetComponent<Image>();
            组件.品级字 = 子(底.transform, "品级字").GetComponent<TextMeshProUGUI>();
            组件.name = 子(底.transform, "name").GetComponent<TextMeshProUGUI>();
            组件.count = 数量;

            PrefabUtility.SaveAsPrefabAsset(root, 预制体根 + "种植item.prefab");
        }
        finally { PrefabUtility.UnloadPrefabContents(root); }
    }

    static void 重做肥料item()
    {
        var root = PrefabUtility.LoadPrefabContents(预制体根 + "肥料item.prefab");
        try
        {
            清空子节点(root.transform);
            设为格子((RectTransform)root.transform, 158, 166);

            var 底 = 格子底(root.transform, 158, 166, out var 数量);
            数量.text = "9999";
            底.gameObject.AddComponent<肥料itemImage>();

            var 图标 = 贴图("icon", 底.transform, 取图("控件", "青石"), 35, 28, 87, 87);
            标签(底.transform, "name", 4, 128, 150, 28, 22, 墨字, "肥料");

            var 组件 = root.GetComponent<肥料item>();
            组件.bg = 底.GetComponent<Button>();
            组件.icon = 图标;
            组件.品级签 = 子(底.transform, "品级签").GetComponent<Image>();
            组件.品级字 = 子(底.transform, "品级字").GetComponent<TextMeshProUGUI>();
            组件.name = 子(底.transform, "name").GetComponent<TextMeshProUGUI>();
            组件.count = 数量;

            PrefabUtility.SaveAsPrefabAsset(root, 预制体根 + "肥料item.prefab");
        }
        finally { PrefabUtility.UnloadPrefabContents(root); }
    }

    static void 重做灵植背包item()
    {
        var root = PrefabUtility.LoadPrefabContents(预制体根 + "灵植背包item.prefab");
        try
        {
            清空子节点(root.transform);
            设为格子((RectTransform)root.transform, 139, 157);

            var 底 = 格子底(root.transform, 139, 157, out var 数量);
            数量.text = "9999";
            底.gameObject.AddComponent<灵植背包itemImage>();

            var 变异签 = 图2("变异签", 底.transform, "物品格", "变异签", 10, 68, 25, 46);
            变异签.gameObject.SetActive(false);

            var 图标 = 贴图("icon", 底.transform, 取图("控件", "青石"), 30, 30, 80, 80);
            标签(底.transform, "name", 4, 122, 131, 28, 22, 墨字, "灵植");

            var 组件 = root.GetComponent<灵植背包item>();
            组件.bg = 底;
            组件.icon = 图标;
            组件.品级签 = 子(底.transform, "品级签").GetComponent<Image>();
            组件.品级字 = 子(底.transform, "品级字").GetComponent<TextMeshProUGUI>();
            组件.变异签 = 变异签;
            组件.name = 子(底.transform, "name").GetComponent<TextMeshProUGUI>();
            组件.count = 数量;

            PrefabUtility.SaveAsPrefabAsset(root, 预制体根 + "灵植背包item.prefab");
        }
        finally { PrefabUtility.UnloadPrefabContents(root); }
    }

    static void 重做灵植商店item()
    {
        var root = PrefabUtility.LoadPrefabContents(预制体根 + "灵植商店item.prefab");
        try
        {
            清空子节点(root.transform);
            设为格子((RectTransform)root.transform, 139, 172);

            var 底 = 格子底(root.transform, 139, 172, out var 价格);
            价格.rectTransform.anchoredPosition = new Vector2(72, -141);
            价格.rectTransform.sizeDelta = new Vector2(60, 26);
            价格.alignment = TextAlignmentOptions.Left;
            价格.color = 浅金;
            价格.text = "9999";
            价格.gameObject.name = "count";
            底.gameObject.AddComponent<灵植商店itemImage>();

            var 图标 = 贴图("icon", 底.transform, 取图("控件", "青石"), 35, 18, 70, 70);
            标签(底.transform, "name", 4, 100, 131, 28, 22, 墨字, "灵植");

            贴图("价格底", 底.transform, 取图("物品格", "价格底"), 4, 131, 131, 37);
            图2("价格青石", 底.transform, "控件", "青石", 52, 141, 16, 18);

            var 选中框 = 图2("选中框", 底.transform, "物品格", "物品选中框", -7, -8, 153, 187);
            选中框.gameObject.SetActive(false);
            var 角标 = 图2("选中角标", 底.transform, "物品格", "选中角标", 112, 145, 25, 25);
            角标.gameObject.SetActive(false);

            // 未解锁遮罩
            var 遮罩 = 图2("mask", 底.transform, "物品格", "物品选中框", -7, -8, 153, 187);
            遮罩.color = new Color(0.25f, 0.25f, 0.25f, 0.62f);
            遮罩.raycastTarget = true;
            标签(遮罩.transform, "解锁等级", 10, 70, 133, 30, 20, Color.white, "45级解锁");
            遮罩.gameObject.SetActive(false);

            var 组件 = root.GetComponent<灵植商店item>();
            组件.bg = 底.GetComponent<Button>();
            组件.icon = 图标;
            组件.品级签 = 子(底.transform, "品级签").GetComponent<Image>();
            组件.品级字 = 子(底.transform, "品级字").GetComponent<TextMeshProUGUI>();
            组件.name = 子(底.transform, "name").GetComponent<TextMeshProUGUI>();
            组件.count = 价格;
            组件.价格底 = 子(底.transform, "价格底").GetComponent<Image>();
            组件.价格青石 = 子(底.transform, "价格青石").GetComponent<Image>();
            组件.选中框 = 选中框;
            组件.选中角标 = 角标;
            组件.mask = 遮罩.gameObject;
            组件.解锁等级 = 子(遮罩.transform, "解锁等级").GetComponent<TextMeshProUGUI>();

            PrefabUtility.SaveAsPrefabAsset(root, 预制体根 + "灵植商店item.prefab");
        }
        finally { PrefabUtility.UnloadPrefabContents(root); }
    }

    static void 重做自动种植灵植item()
    {
        var root = PrefabUtility.LoadPrefabContents(预制体根 + "自动种植灵植item.prefab");
        try
        {
            清空子节点(root.transform);
            设为格子((RectTransform)root.transform, 219, 54);

            var 底 = 底板("底", root.transform, 取图("按钮", "默认灵植选项"), 0, 0, 219, 54);
            var 方框 = 图2("方框", 底.transform, "按钮", "未选方框", 14, 14, 27, 27);
            贴图("icon", 底.transform, 取图("控件", "青石"), 49, 5, 45, 45);
            标签(底.transform, "name", 98, 12, 100, 30, 24, 墨字, "灵植");

            var 组件 = root.GetComponent<自动种植灵植item>();
            组件.btn = 底.GetComponent<Button>();
            组件.底 = 底;
            组件.方框 = 方框;
            组件.name = 子(底.transform, "name").GetComponent<TextMeshProUGUI>();

            PrefabUtility.SaveAsPrefabAsset(root, 预制体根 + "自动种植灵植item.prefab");
        }
        finally { PrefabUtility.UnloadPrefabContents(root); }
    }

    static void 重做自动种植肥item(string 预制体名)
    {
        string 路径 = 预制体根 + 预制体名 + ".prefab";
        var root = PrefabUtility.LoadPrefabContents(路径);
        try
        {
            清空子节点(root.transform);
            设为格子((RectTransform)root.transform, 164, 55);

            var 底 = 底板("底", root.transform, null, 0, 0, 164, 55);
            底.color = new Color(1, 1, 1, 0);
            var 高亮 = 图2("高亮", 底.transform, "按钮", "品级高亮", 0, 0, 164, 54);
            高亮.gameObject.SetActive(false);
            图2("方框", 底.transform, "按钮", "未选方框", 0, 14, 27, 27);
            标签(底.transform, "name", 37, 12, 48, 29, 23, new Color32(55, 77, 69, 255), "黄品");

            var 组件 = root.GetComponent<MonoBehaviour>();
            var 类型 = root.GetComponents<MonoBehaviour>();
            foreach (var c in 类型) if (c != null && c.GetType().Name == 预制体名) { 组件 = c; break; }
            var so = new SerializedObject(组件);
            so.FindProperty("btn").objectReferenceValue = 底.GetComponent<Button>();
            so.FindProperty("高亮").objectReferenceValue = 高亮;
            so.FindProperty("方框").objectReferenceValue = 子(底.transform, "方框").GetComponent<Image>();
            so.FindProperty("name").objectReferenceValue = 子(底.transform, "name").GetComponent<TextMeshProUGUI>();
            so.ApplyModifiedPropertiesWithoutUndo();

            PrefabUtility.SaveAsPrefabAsset(root, 路径);
        }
        finally { PrefabUtility.UnloadPrefabContents(root); }
    }

    #endregion

    #region 种植 / 施肥

    static void 拼种植窗口()
    {
        var root = PrefabUtility.LoadPrefabContents(界面路径);
        try
        {
            var 窗口 = root.transform.Find("Canvas/种植窗口");
            var 内容根 = 窗口画布(窗口);
            var 脚本 = 窗口.GetComponent<种植窗口>();
            var 画布 = 准备弹窗(内容根, 1098, 761);

            图2("窗底", 画布, "窗底", "种植", 0, 0, 1098, 761);
            左右角花(画布, 692, 1098);
            图2("标题菱形", 画布, "花饰", "标题金菱", 39, 32, 29, 29);
            标签(画布, "标题", 87, 26, 80, 40, 38, 标题金, "种植", TextAlignmentOptions.Left);
            图2("标题标识", 画布, "花饰", "标题幼苗", 816, 35, 25, 23);
            标签(画布, "种子字样", 850, 32, 71, 29, 23, new Color32(235, 223, 190, 255), "种子", TextAlignmentOptions.Left);
            var 种数 = 标签(画布, "数量", 928, 30, 31, 33, 26, 浅金, "0", TextAlignmentOptions.Left);
            标签(画布, "种", 966, 32, 25, 29, 23, new Color32(235, 223, 190, 255), "种", TextAlignmentOptions.Left);

            图2("小标题菱形", 画布, "花饰", "小标题菱形", 47, 120, 26, 26);
            图2("小标题分隔", 画布, "花饰", "小标题分隔", 218, 132, 673, 1);
            标签(画布, "选择种子", 83, 117, 121, 31, 29, 深绿, "选择种子", TextAlignmentOptions.Left);
            var 关钮 = 关闭钮(画布, 1032, 36);

            var 一键种植 = 勾选钮(画布, "一键种植", "一键种植", 914, 118, 950, 98, out var 勾选框);

            图2("操作横线", 画布, "花饰", "横向分隔", 51, 653, 996, 1);
            图2("提示图标", 画布, "花饰", "右键操作", 54, 693, 18, 22);
            标签(画布, "提示", 83, 689, 178, 28, 22, new Color32(83, 105, 93, 255), "右键取消种植状态", TextAlignmentOptions.Left);

            var 内容 = 滚动区(画布, "背包", 48, 173, 1002, 460, false,
                new Vector2(158, 146), new Vector2(11, 11), 6, new RectOffset(0, 0, 0, 0));

            // 种子不足 18 个时，最后一格显示「前往商店」入口
            var 前往商店 = 按钮("前往商店", 画布, 895, 489, 152, 141);
            图2("补种入口", 前往商店.transform, "按钮", "补种入口", 0, 0, 152, 141);

            图2("操作按钮底", 画布, "按钮", "常规_金底", 846, 670, 209, 71);
            var 一键种植钮 = 按钮("一键种植按钮", 画布, 846, 670, 209, 71);
            标签(一键种植钮.transform, "字_一键种植", 46, 19, 117, 30, 28, 按钮字, "一键种植");

            脚本.mask = 子(内容根, "mask").GetComponent<Button>();
            脚本.背包 = 内容.gameObject;
            脚本.一键种植 = 一键种植;
            脚本.勾选框 = 勾选框;
            脚本.数量 = 种数;
            脚本.一键种植大按钮 = 一键种植钮;
            脚本.前往商店 = 前往商店;
            脚本.关闭按钮 = 关钮;

            PrefabUtility.SaveAsPrefabAsset(root, 界面路径);
        }
        finally { PrefabUtility.UnloadPrefabContents(root); }
    }

    static void 拼施肥窗口()
    {
        var root = PrefabUtility.LoadPrefabContents(界面路径);
        try
        {
            var 窗口 = root.transform.Find("Canvas/肥料窗口");
            var 内容根 = 窗口画布(窗口);
            var 脚本 = 窗口.GetComponent<肥料窗口>();
            var 画布 = 准备弹窗(内容根, 1098, 543);

            图2("窗底", 画布, "窗底", "施肥", 0, 0, 1098, 543);
            左右角花(画布, 474, 1098);
            图2("标题菱形", 画布, "花饰", "标题金菱", 39, 32, 29, 29);
            标签(画布, "标题", 87, 26, 80, 40, 38, 标题金, "施肥", TextAlignmentOptions.Left);
            图2("标题标识", 画布, "花饰", "标题背包", 833, 34, 22, 24);
            标签(画布, "肥料字样", 865, 32, 71, 29, 23, new Color32(235, 223, 190, 255), "肥料", TextAlignmentOptions.Left);
            var 种数 = 标签(画布, "数量", 943, 30, 20, 33, 26, 浅金, "0", TextAlignmentOptions.Left);
            标签(画布, "种", 966, 32, 25, 29, 23, new Color32(235, 223, 190, 255), "种", TextAlignmentOptions.Left);

            图2("小标题菱形", 画布, "花饰", "小标题菱形", 47, 120, 26, 26);
            图2("小标题分隔", 画布, "花饰", "小标题分隔", 218, 132, 673, 1);
            标签(画布, "选择肥料", 83, 117, 121, 31, 29, 深绿, "选择肥料", TextAlignmentOptions.Left);
            var 关钮 = 关闭钮(画布, 1032, 36);

            var 一键施肥 = 勾选钮(画布, "一键施肥", "一键施肥", 914, 118, 950, 98, out var 勾选框);

            var 内容 = 滚动区(画布, "背包", 48, 173, 1002, 166, true,
                new Vector2(158, 166), new Vector2(11, 0), 6, new RectOffset(0, 0, 0, 0));

            图2("说明底", 画布, "窗底", "说明底", 51, 358, 974, 54);
            图2("说明竖线", 画布, "花饰", "竖线", 170, 374, 1, 22);
            var 说明名称 = 标签(画布, "说明名称", 67, 371, 100, 29, 27, new Color32(38, 99, 83, 255), "催生肥", TextAlignmentOptions.Left);
            var 说明内容 = 标签(画布, "说明内容", 189, 371, 200, 29, 23, 灰绿, "缩短生长时间", TextAlignmentOptions.Left);

            图2("操作横线", 画布, "花饰", "横向分隔", 51, 435, 996, 1);
            图2("提示图标", 画布, "花饰", "右键操作", 54, 475, 18, 22);
            标签(画布, "提示", 83, 471, 178, 28, 22, new Color32(83, 105, 93, 255), "右键取消施肥状态", TextAlignmentOptions.Left);

            图2("操作按钮底", 画布, "按钮", "常规_金底", 846, 452, 209, 71);
            var 施肥钮 = 按钮("施肥按钮", 画布, 846, 452, 209, 71);
            标签(施肥钮.transform, "字_施肥", 46, 19, 117, 30, 28, 按钮字, "施肥");

            脚本.mask = 子(内容根, "mask").GetComponent<Button>();
            脚本.背包 = 内容.gameObject;
            脚本.一键施肥 = 一键施肥;
            脚本.勾选框 = 勾选框;
            脚本.数量 = 种数;
            脚本.说明名称 = 说明名称;
            脚本.说明内容 = 说明内容;
            脚本.一键施肥大按钮 = 施肥钮;
            脚本.关闭按钮 = 关钮;

            PrefabUtility.SaveAsPrefabAsset(root, 界面路径);
        }
        finally { PrefabUtility.UnloadPrefabContents(root); }
    }

    #endregion

    #region 土地升级

    static void 拼土地窗口()
    {
        var root = PrefabUtility.LoadPrefabContents(界面路径);
        try
        {
            var 窗口 = root.transform.Find("Canvas/土地窗口");
            var 内容根 = 窗口画布(窗口);
            var 脚本 = 窗口.GetComponent<土地窗口>();
            var 画布 = 准备弹窗(内容根, 1100, 717);

            图2("窗底", 画布, "窗底", "土地升级", 0, 0, 1100, 717);
            左右角花(画布, 648, 1100);
            图2("标题菱形", 画布, "花饰", "标题金菱", 39, 32, 29, 29);
            标签(画布, "标题", 87, 26, 159, 40, 38, 标题金, "土地升级", TextAlignmentOptions.Left);
            var 关钮 = 关闭钮(画布, 1034, 36);
            图2("资源青石", 画布, "控件", "青石", 874, 33, 22, 26);
            var 青石 = 标签(画布, "青石数量", 907, 31, 86, 33, 26, 浅金, "0", TextAlignmentOptions.Left);

            // 升级前 / 升级后
            var 当前图 = 图2("当前土地Image", 画布, "土地", "01_普通土地", 103, 142, 283, 150);
            当前图.preserveAspect = true;
            图2("升级前名饰", 画布, "花饰", "升级前名饰", 136, 308, 217, 1);
            var 当前名 = 标签(画布, "当前土地名", 199, 293, 91, 31, 29, new Color32(149, 94, 39, 255), "普通土地");
            var 升级图 = 图2("升级后土地Image", 画布, "土地", "02_黑土地", 714, 142, 283, 150);
            升级图.preserveAspect = true;
            图2("升级后名饰", 画布, "花饰", "升级后名饰", 747, 308, 217, 1);
            var 升级名 = 标签(画布, "升级后土地名", 810, 293, 91, 31, 29, new Color32(153, 62, 44, 255), "黑土地");
            图2("升级箭头", 画布, "花饰", "升级箭头", 466, 174, 168, 40);

            图2("表格边线", 画布, "花饰", "表格边线", 51, 338, 998, 257);

            string[] 属性 = { "生长速度", "产量加成", "青石加成", "经验加成", "变异概率" };
            var 当前数值 = new TextMeshProUGUI[5];
            var 升级后数值 = new TextMeshProUGUI[5];
            for (int i = 0; i < 5; i++)
            {
                float y = 339 + i * 51;
                图2("属性行底" + i, 画布, "窗底", i % 2 == 0 ? "属性行底A" : "属性行底B", 51, y, 998, 51);
                当前数值[i] = 标签(画布, "当前数值" + i, 211, y + 9, 140, 33, 26, 深绿, "0%", TextAlignmentOptions.Left);
                标签(画布, "属性名" + i, 501, y + 11, 98, 30, 24, 浅金, 属性[i]);
                升级后数值[i] = 标签(画布, "升级后数值" + i, 818, y + 9, 140, 33, 26, 亮绿, "0%", TextAlignmentOptions.Left);
            }

            图2("操作横线", 画布, "花饰", "横向分隔", 51, 609, 998, 1);
            图2("等级提示", 画布, "花饰", "等级满足", 309, 653, 17, 14);
            标签(画布, "所需灵植园等级", 50, 645, 178, 28, 22, 深绿, "所需灵植园等级", TextAlignmentOptions.Left);
            var 需要等级 = 标签(画布, "需要等级", 238, 644, 70, 32, 25, 绿字, "Lv.1", TextAlignmentOptions.Left);

            图2("价格青石", 画布, "控件", "青石", 728, 647, 22, 26);
            标签(画布, "升级消耗", 624, 645, 90, 28, 22, 深绿, "升级消耗", TextAlignmentOptions.Left);
            var 需要青石 = 标签(画布, "需要青石", 764, 645, 100, 32, 25, 价格字, "0", TextAlignmentOptions.Left);

            图2("操作按钮底", 画布, "按钮", "常规_金底", 877, 626, 180, 71);
            var 升级钮 = 按钮("升级按钮", 画布, 877, 626, 180, 71);
            标签(升级钮.transform, "字_升级", 60, 19, 60, 30, 28, 按钮字, "升级");

            脚本.mask = 子(内容根, "mask").GetComponent<Button>();
            脚本.当前土地Image = 当前图;
            脚本.当前土地名 = 当前名;
            脚本.升级后土地Image = 升级图;
            脚本.升级后土地名 = 升级名;
            脚本.当前数值 = 当前数值;
            脚本.升级后数值 = 升级后数值;
            脚本.升级Button = 升级钮;
            脚本.需要等级 = 需要等级;
            脚本.需要青石 = 需要青石;
            脚本.青石 = 青石;
            脚本.关闭按钮 = 关钮;

            PrefabUtility.SaveAsPrefabAsset(root, 界面路径);
        }
        finally { PrefabUtility.UnloadPrefabContents(root); }
    }

    #endregion

    #region 背包 / 商店公用

    static Button 页签钮(Transform 父, string 名, float x, string 文案, out Image 激活底)
    {
        var btn = 按钮(名, 父, x, 99, 131, 70);
        激活底 = 贴图("激活底", btn.transform, 取图("按钮", "激活页签"), 0, 0, 131, 70);
        激活底.raycastTarget = false;
        标签(btn.transform, "字_" + 文案, 0, 16, 131, 28, 26, 深绿, 文案);
        return btn;
    }

    static Button 翻页钮(Transform 父, string 名, string 图名, float x, float y)
    {
        var btn = 按钮(名, 父, x, y, 48, 42);
        图2("icon", btn.transform, "按钮", 图名, 0, 0, 48, 42);
        return btn;
    }

    static RectTransform 网格(Transform 父, string 名, float x, float y, float w, float h,
        Vector2 格, Vector2 间距, int 列数)
    {
        var rt = 节点(名, 父, x, y, w, h);
        var g = rt.gameObject.AddComponent<GridLayoutGroup>();
        g.cellSize = 格;
        g.spacing = 间距;
        g.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        g.constraintCount = 列数;
        g.childAlignment = TextAnchor.UpperLeft;
        g.padding = new RectOffset(0, 0, 0, 0);
        return rt;
    }

    #endregion

    #region 背包

    static void 拼背包窗口()
    {
        var root = PrefabUtility.LoadPrefabContents(界面路径);
        try
        {
            var 窗口 = root.transform.Find("Canvas/灵植背包窗口");
            var 内容根 = 窗口画布(窗口);
            var 脚本 = 窗口.GetComponent<灵植背包窗口>();
            var 画布 = 准备弹窗(内容根, 1288, 638);

            图2("窗底", 画布, "窗底", "背包", 0, 0, 1288, 638);
            左右角花(画布, 569, 1288);
            图2("标题菱形", 画布, "花饰", "标题金菱", 39, 32, 29, 29);
            标签(画布, "标题", 87, 26, 80, 40, 38, 标题金, "背包", TextAlignmentOptions.Left);
            图2("标题标识", 画布, "花饰", "标题背包", 1054, 34, 22, 24);
            标签(画布, "共", 1086, 32, 25, 29, 23, new Color32(235, 223, 190, 255), "共", TextAlignmentOptions.Left);
            var 数量 = 标签(画布, "数量", 1118, 30, 40, 33, 26, 浅金, "0", TextAlignmentOptions.Left);
            标签(画布, "种", 1156, 32, 25, 29, 23, new Color32(235, 223, 190, 255), "种", TextAlignmentOptions.Left);
            var 关钮 = 关闭钮(画布, 1222, 36);

            图2("页签横线", 画布, "花饰", "横向分隔", 51, 161, 1183, 1);
            图2("操作横线", 画布, "花饰", "横向分隔", 51, 530, 1186, 1);

            var 作物钮 = 页签钮(画布, "作物按钮", 51, "作物", out var 作物底);
            var 种子钮 = 页签钮(画布, "种子按钮", 192, "种子", out var 种子底);
            var 肥料钮 = 页签钮(画布, "肥料按钮", 333, "肥料", out var 肥料底);

            var 背包 = 网格(画布, "背包", 48, 185, 1192, 325, new Vector2(139, 157), new Vector2(11.5f, 11), 8);

            var 左翻页 = 翻页钮(画布, "左翻页", "上一页", 535, 560);
            var 右翻页 = 翻页钮(画布, "右翻页", "下一页", 705, 560);
            var 页数 = 标签(画布, "页数", 613, 565, 17, 33, 26, 深绿, "1");
            标签(画布, "页分隔", 632, 567, 24, 30, 24, new Color32(170, 138, 82, 255), "/");
            var 总页数 = 标签(画布, "总页数", 658, 565, 17, 33, 26, 深绿, "1");

            脚本.mask = 子(内容根, "mask").GetComponent<Button>();
            脚本.背包 = 背包.gameObject;
            脚本.作物Button = 作物钮;
            脚本.种子Button = 种子钮;
            脚本.肥料Button = 肥料钮;
            脚本.作物底 = 作物底;
            脚本.种子底 = 种子底;
            脚本.肥料底 = 肥料底;
            脚本.左翻页 = 左翻页;
            脚本.右翻页 = 右翻页;
            脚本.页数 = 页数;
            脚本.总页数 = 总页数;
            脚本.数量 = 数量;
            脚本.关闭按钮 = 关钮;

            PrefabUtility.SaveAsPrefabAsset(root, 界面路径);
        }
        finally { PrefabUtility.UnloadPrefabContents(root); }
    }

    #endregion

    #region 商店

    static void 拼商店窗口()
    {
        var root = PrefabUtility.LoadPrefabContents(界面路径);
        try
        {
            var 窗口 = root.transform.Find("Canvas/灵植商店窗口");
            var 内容根 = 窗口画布(窗口);
            var 脚本 = 窗口.GetComponent<灵植商店窗口>();
            var 画布 = 准备弹窗(内容根, 1288, 668);

            图2("窗底", 画布, "窗底", "商店", 0, 0, 1288, 668);
            左右角花(画布, 599, 1288);
            图2("标题菱形", 画布, "花饰", "标题金菱", 39, 32, 29, 29);
            标签(画布, "标题", 87, 26, 80, 40, 38, 标题金, "商店", TextAlignmentOptions.Left);
            图2("资源青石", 画布, "控件", "青石", 1062, 33, 22, 26);
            标签(画布, "青石数量", 1095, 31, 86, 33, 26, 浅金, "0", TextAlignmentOptions.Left);
            var 关钮 = 关闭钮(画布, 1222, 36);

            图2("页签横线", 画布, "花饰", "横向分隔", 51, 161, 1183, 1);
            图2("操作横线", 画布, "花饰", "横向分隔", 51, 560, 1186, 1);

            var 种子钮 = 页签钮(画布, "种子按钮", 51, "种子", out var 种子底);
            var 肥料钮 = 页签钮(画布, "肥料按钮", 192, "肥料", out var 肥料底);
            标签(画布, "提示", 825, 116, 413, 28, 22, 灰绿, "右键购买 1 件 · Shift ＋ 右键购买 10 件",
                TextAlignmentOptions.Left);

            var 商店 = 网格(画布, "商店", 48, 185, 1192, 355, new Vector2(139, 172), new Vector2(11, 11), 8);

            var 左 = 翻页钮(画布, "左Button", "上一页", 51, 590);
            var 右 = 翻页钮(画布, "右Button", "下一页", 221, 590);
            var 页数 = 标签(画布, "页数", 129, 595, 17, 33, 26, 深绿, "1");
            标签(画布, "页分隔", 148, 597, 24, 30, 24, new Color32(170, 138, 82, 255), "/");
            var 总页数 = 标签(画布, "总页数", 174, 595, 17, 33, 26, 深绿, "2");

            图2("数量条底", 画布, "按钮", "数量条底", 740, 591, 144, 40);
            var 减少 = 按钮("数量减少", 画布, 741, 592, 38, 38);
            图2("icon_减少", 减少.transform, "按钮", "减少", 0, 0, 38, 38);
            var 增加 = 按钮("数量增加", 画布, 845, 592, 38, 38);
            图2("icon_增加", 增加.transform, "按钮", "增加", 0, 0, 38, 38);
            var 数量 = 标签(画布, "数量", 804, 596, 26, 30, 24, 深绿, "1");

            标签(画布, "合计字样", 907, 596, 46, 28, 22, 深绿, "合计", TextAlignmentOptions.Left);
            图2("合计青石", 画布, "控件", "青石", 964, 598, 22, 26);
            var 合计 = 标签(画布, "合计", 997, 595, 60, 33, 26, 绿字, "0", TextAlignmentOptions.Left);

            图2("操作按钮底", 画布, "按钮", "常规_金底", 1074, 577, 171, 71);
            var 购买 = 按钮("购买Button", 画布, 1074, 577, 171, 71);
            标签(购买.transform, "字_购买", 56, 19, 59, 30, 28, 按钮字, "购买");

            脚本.maskButton = 子(内容根, "mask").GetComponent<Button>();
            脚本.种子Button = 种子钮;
            脚本.肥料Button = 肥料钮;
            脚本.种子底 = 种子底;
            脚本.肥料底 = 肥料底;
            脚本.商店 = 商店.gameObject;
            脚本.左Button = 左;
            脚本.右Button = 右;
            脚本.text = 页数;
            脚本.总页数 = 总页数;
            脚本.数量减少 = 减少;
            脚本.数量增加 = 增加;
            脚本.数量 = 数量;
            脚本.合计 = 合计;
            脚本.购买Button = 购买;
            脚本.关闭按钮 = 关钮;

            PrefabUtility.SaveAsPrefabAsset(root, 界面路径);
        }
        finally { PrefabUtility.UnloadPrefabContents(root); }
    }

    #endregion

    #region 自动种植

    static void 拼自动种植窗口()
    {
        var root = PrefabUtility.LoadPrefabContents(界面路径);
        try
        {
            var 窗口 = root.transform.Find("Canvas/自动种植详情弹窗");
            var 内容根 = 窗口画布(窗口);
            var 脚本 = 窗口.GetComponent<自动种植详情弹窗>();
            var 画布 = 准备弹窗(内容根, 1252, 819);

            // 这个窗口原本没有「弹窗」层，旧 bg 手动收进旧界面
            var 旧组 = (Transform)画布.parent.Find("旧界面") ?? 画布.parent;
            var 旧bg = 内容根.Find("bg");
            if (旧bg != null) { 旧bg.SetParent(旧组, false); 旧bg.gameObject.SetActive(false); }

            图2("窗底", 画布, "窗底", "自动种植", 0, 0, 1252, 819);
            左右角花(画布, 750, 1252);
            图2("标题菱形", 画布, "花饰", "标题金菱", 39, 32, 29, 29);
            标签(画布, "标题", 87, 26, 159, 40, 38, 标题金, "自动种植", TextAlignmentOptions.Left);
            var 关钮 = 关闭钮(画布, 1186, 36);

            图2("小标题菱形_灵植", 画布, "花饰", "小标题菱形", 47, 117, 26, 26);
            图2("小标题分隔_灵植", 画布, "花饰", "小标题分隔", 218, 129, 652, 1);
            标签(画布, "灵植选择", 83, 114, 121, 31, 29, 深绿, "灵植选择", TextAlignmentOptions.Left);

            // 已选统计（多选稿面先摆放，逻辑仍为单选）
            标签(画布, "已选", 893, 117, 51, 28, 22, 灰绿, "已选", TextAlignmentOptions.Left);
            标签(画布, "已选数", 942, 114, 20, 32, 25, 绿字, "1", TextAlignmentOptions.Left);
            标签(画布, "已选总数", 956, 117, 47, 28, 22, 灰绿, "/ 20", TextAlignmentOptions.Left);
            图2("竖线", 画布, "花饰", "竖线", 1130, 119, 1, 22);
            勾选钮(画布, "全选", "全选", 1023, 115, 1059, 50, out _);
            var 清空 = 按钮("清空", 画布, 1153, 115, 48, 30);
            标签(清空.transform, "字_清空", 0, 0, 48, 30, 24, new Color32(151, 104, 50, 255), "清空");

            var 灵植内容 = 滚动区(画布, "灵植列表", 51, 161, 1150, 246, false,
                new Vector2(219, 54), new Vector2(14, 8), 5, new RectOffset(0, 0, 0, 0));

            图2("小标题菱形_肥料", 画布, "花饰", "小标题菱形", 47, 433, 26, 26);
            图2("小标题分隔_肥料", 画布, "花饰", "小标题分隔", 218, 445, 585, 1);
            标签(画布, "自动施肥", 83, 430, 121, 31, 29, 深绿, "自动施肥", TextAlignmentOptions.Left);

            string[] 肥料行 = { "催生肥", "增产肥", "异化肥", "延时肥" };
            var 行图标 = new Image[4];
            var 行内容 = new GameObject[4];
            for (int i = 0; i < 4; i++)
            {
                float y = 477 + i * 55;
                图2("肥料行底" + i, 画布, "窗底", i % 2 == 0 ? "肥料行底A" : "肥料行底B", 51, y, 1150, 55);
                行图标[i] = 贴图("肥料行图标" + i, 画布, 取图("控件", "青石"), 66, y + 3, 50, 50);
                标签(画布, "肥料名" + i, 123, y + 13, 74, 30, 24, new Color32(255, 242, 212, 255), 肥料行[i],
                    TextAlignmentOptions.Left);
                行内容[i] = 滚动区(画布, 肥料行[i] + "品级", 256, y, 945, 55, true,
                    new Vector2(164, 55), new Vector2(0, 0), 1, new RectOffset(0, 0, 0, 0)).gameObject;
            }

            标签(画布, "施肥说明", 826, 432, 376, 28, 22, 灰绿, "每类肥料可选一个品级，再次点击取消",
                TextAlignmentOptions.Left);

            图2("操作横线", 画布, "花饰", "横向分隔", 51, 715, 1150, 1);
            图2("操作按钮底", 画布, "按钮", "常规_金底", 496, 730, 260, 71);
            var 开始种植 = 按钮("种植Button", 画布, 496, 730, 260, 71);
            标签(开始种植.transform, "字_开始种植", 71, 19, 118, 30, 28, 按钮字, "开始种植");

            脚本.maskButton = 子(内容根, "mask").GetComponent<Button>();
            脚本.种植Button = 开始种植;
            脚本.灵植Content = 灵植内容.gameObject;
            脚本.催生肥Content = 行内容[0];
            脚本.增产肥Content = 行内容[1];
            脚本.异化肥Content = 行内容[2];
            脚本.延时肥Content = 行内容[3];
            脚本.肥料行图标 = 行图标;
            脚本.关闭按钮 = 关钮;

            PrefabUtility.SaveAsPrefabAsset(root, 界面路径);
        }
        finally { PrefabUtility.UnloadPrefabContents(root); }
    }

    #endregion
}
