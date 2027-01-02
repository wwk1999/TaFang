using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 按美术终版「炼器室与供奉_程序切图_V08/炼器」重拼炼器界面里的法器洗练panel。
/// 合并底图、页签、花饰、展示环、词条表头/词条行、消耗区、主操作按钮全部按
/// 图层坐标.csv 的像素坐标重放；背包与词条 item 预制体同步换成 112 格与 357x36 行。
/// 菜单：工具/拼装法器洗练panel
/// </summary>
public static class 法器洗练Panel拼装
{
    const string 面板名 = "法器洗练panel";
    const string 合并底图名 = "法器洗练_合并底图";
    const string 预览图片 = "D:/TFSSS/法器洗练panel_预览.png";

    // 静态装饰/题字/前景层
    static readonly (string 名, string 图, float x, float y, float w, float h)[] 贴图层 =
    {
        ("操作区浅青衬底", "04_展示与状态/操作区浅青衬底_920x170_9dad0", 983, 894, 920, 170),
        ("左栏标题花饰", "02_独立花饰/02_法器洗练/15 左栏标题花饰", 298, 133, 398, 11),
        ("右栏标题花饰", "02_独立花饰/02_法器洗练/68 右栏标题花饰", 1244, 121, 398, 11),
        ("物品名称花饰", "02_独立花饰/02_法器洗练/70 物品名称花饰", 1224, 474, 438, 11),
        ("消耗分隔线", "02_独立花饰/02_法器洗练/67 消耗分隔线", 1028, 892, 830, 1),
        ("主物品展示环", "04_展示与状态/主物品展示环_285x285_5ab33", 1301, 162, 285, 285),
        ("题字_炼器", "05_文字/题字/炼器_83x37_1240e", 97, 26, 83, 37),
        ("题字_法器洗练", "05_文字/题字/法器洗练_127x28_0ee32", 433, 125, 127, 28),
        ("题字_洗练区域", "05_文字/题字/洗练区域_130x30_49ea8", 1378, 111, 130, 30),
        ("详情图标", "03_按钮/详情_33x33_f58e4", 1762, 29, 33, 33),
        ("详情字母i", "05_文字/按钮文字/i_8x17_ff196", 1774, 38, 8, 17),
        ("关闭图标", "03_按钮/关闭_18x18_ea9f8", 1831, 37, 18, 18),
        ("外框角花", "02_前景装饰/外框角花", 0, 0, 1920, 1080),
    };

    // 面板子节点最终层级顺序（自下而上）
    static readonly string[] 层序 =
    {
        合并底图名,
        "操作区浅青衬底", "左栏标题花饰", "右栏标题花饰", "物品名称花饰", "消耗分隔线", "主物品展示环",
        "题字_炼器", "题字_法器洗练", "题字_洗练区域", "详情图标", "详情字母i", "关闭图标",
        "页签底板",
        "页签花饰_法器打造", "页签花饰_仙石镶嵌", "页签花饰_仙石重铸", "页签花饰_符文附魔",
        "页签花饰_符文熔炼", "页签花饰_符文洗练", "页签花饰_符文融合",
        "页签文字_法器打造", "页签文字_法器洗练", "页签文字_仙石镶嵌", "页签文字_仙石重铸",
        "页签文字_符文附魔", "页签文字_符文熔炼", "页签文字_符文洗练", "页签文字_符文融合",
        "左panel", "下拉区域mask", "出战英雄筛选下拉区域", "右panel",
        "法器洗练无暇提示弹窗", "外框角花",
    };

    [MenuItem("工具/拼装法器洗练panel")]
    public static void 生成()
    {
        AssetDatabase.Refresh();
        重拼格子();
        重拼词条();
        重拼界面();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("法器洗练panel拼装完成");
    }

    #region 格子 / 词条预制体

    static void 重拼格子()
    {
        const string 路径 = 炼器拼装.预制体目录 + "洗练法器item.prefab";
        var root = PrefabUtility.LoadPrefabContents(路径);
        try
        {
            var comp = root.GetComponent<洗练法器item>();
            comp.品质框 = new Sprite[8];
            for (int i = 0; i < 8; i++) comp.品质框[i] = 炼器拼装.取图(炼器拼装.品质框图[i]);

            var rt = (RectTransform)root.transform;
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0, 1);
            rt.sizeDelta = new Vector2(112, 112);

            var bg = 炼器拼装.找(root.transform, "bg");
            炼器拼装.摆位(bg, 0, 0, 112, 112);
            bg.GetComponent<Image>().sprite = comp.品质框[4];

            炼器拼装.摆位(炼器拼装.找(root.transform, "icon"), 7, 25, 98, 55);
            炼器拼装.摆位(炼器拼装.找(root.transform, "点击热区"), 0, 0, 112, 112);

            var 名称 = 炼器拼装.找(root.transform, "name").GetComponent<TextMeshProUGUI>();
            炼器拼装.设文字(名称, 19, 炼器拼装.米白, TextAlignmentOptions.Center);
            炼器拼装.摆位(名称.transform, 7, 79, 98, 23);

            // 选中对勾 138x138，四周各外扩 13 像素
            var 勾 = 炼器拼装.找(root.transform, "勾");
            炼器拼装.摆位(勾, -13, -13, 138, 138);
            炼器拼装.改图(勾, "04_展示与状态/选中整框_对勾_138x138_a7abe");

            PrefabUtility.SaveAsPrefabAsset(root, 路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    static void 重拼词条()
    {
        const string 路径 = 炼器拼装.预制体目录 + "法器洗练词条Item.prefab";
        var root = PrefabUtility.LoadPrefabContents(路径);
        try
        {
            var comp = root.GetComponent<法器洗练词条Item>();

            var rt = (RectTransform)root.transform;
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0, 1);
            rt.sizeDelta = new Vector2(357, 36);

            var 行底 = 炼器拼装.找(root.transform, "词条行底");
            炼器拼装.摆位(行底, 0, 0, 357, 36);
            炼器拼装.改图(行底, "04_展示与状态/词条行底_常态_357x36_0f199");
            comp.行底 = 行底.GetComponent<Image>();
            comp.常态底Sprite = 炼器拼装.取图("04_展示与状态/词条行底_常态_357x36_0f199");
            comp.替换底Sprite = 炼器拼装.取图("04_展示与状态/词条行底_替换_357x36_5a3ad");
            comp.提升底Sprite = 炼器拼装.取图("04_展示与状态/词条行底_提升_357x36_b4c76");
            comp.降低底Sprite = 炼器拼装.取图("04_展示与状态/词条行底_降低_357x36_56f36");

            var 词条名 = 炼器拼装.找(root.transform, "info").GetComponent<TextMeshProUGUI>();
            炼器拼装.摆位(词条名.transform, 14, 6, 150, 24);
            炼器拼装.设文字(词条名, 22, 炼器拼装.墨色, TextAlignmentOptions.Left);

            var 数值 = 炼器拼装.找(root.transform, "数值").GetComponent<TextMeshProUGUI>();
            炼器拼装.摆位(数值.transform, 100, 6, 210, 24);
            炼器拼装.设文字(数值, 23, 炼器拼装.数值色, TextAlignmentOptions.Right);

            // 锁按钮整体左移，解锁/锁定图标对齐美术 1349,577（行内 320,8）
            var 锁 = 炼器拼装.找(root.transform, "锁");
            炼器拼装.摆位(锁, 309, 0, 40, 40);
            炼器拼装.摆位(炼器拼装.找(root.transform, "锁/解锁图标"), 11, -8, 18, 21);
            炼器拼装.改图(炼器拼装.找(root.transform, "锁/解锁图标"), "03_按钮/词条锁_解锁_18x21_25a7f");
            var 锁定图标 = 炼器拼装.找(root.transform, "锁/锁定图标");
            炼器拼装.摆位(锁定图标, 0, -4, 40, 36);
            炼器拼装.改图(锁定图标, "03_按钮/词条锁_锁定_40x36_793e0");

            // 提升行在数值前加一个 ↑ 标记
            炼器拼装.删(root.transform, "提升箭头");
            var 箭头 = 炼器拼装.贴图("提升箭头", root.transform, "05_文字/动态文字/↑_11x16_bc278", 110, 9, 11, 16);
            箭头.gameObject.SetActive(false);
            comp.提升箭头 = 箭头.gameObject;

            PrefabUtility.SaveAsPrefabAsset(root, 路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    #endregion

    #region 界面

    static void 重拼界面()
    {
        var root = PrefabUtility.LoadPrefabContents(炼器拼装.界面路径);
        try
        {
            var panel = 炼器拼装.找(root.transform, 面板名);
            if (panel == null) { Debug.LogError("炼器界面里找不到 " + 面板名); return; }
            var 组件 = panel.GetComponent<法器洗练panel>();

            var 底图 = 炼器拼装.找(panel, 合并底图名);
            if (底图 != null)
            {
                炼器拼装.摆位(底图, 0, 0, 1920, 1080);
                炼器拼装.改图(底图, "01_装饰底图/炼器_页眉合并底图_1920x1080");
            }

            foreach (var 层 in 贴图层) 炼器拼装.删(panel, 层.名);
            foreach (var 层 in 贴图层) 炼器拼装.贴图(层.名, panel, 层.图, 层.x, 层.y, 层.w, 层.h);
            炼器拼装.贴页签(panel, "法器洗练");

            摆左栏(panel, 组件);
            摆右栏(panel, 组件);
            清词条Prefab(panel);
            炼器拼装.排层级(panel, 层序);

            PrefabUtility.SaveAsPrefabAsset(root, 炼器拼装.界面路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    /// <summary>两个词条区都改用统一的新词条预制体，不再用八词条样式</summary>
    static void 清词条Prefab(Transform panel)
    {
        foreach (var 名 in new[] { "右panel/当前词条Content", "右panel/洗练后词条Content" })
        {
            var t = 炼器拼装.找路径(panel, 名);
            if (t == null) continue;
            var c = t.GetComponent<洗练属性Content>();
            if (c != null) c.词条Prefab = null;
        }
    }

    static void 摆左栏(Transform panel, 法器洗练panel 组件)
    {
        var 左 = 炼器拼装.找(panel, "左panel");
        炼器拼装.摆位(左, 0, 0, 1920, 1080);

        var 出战 = 炼器拼装.找路径(panel, "左panel/出战英雄");
        炼器拼装.摆位(出战, 46, 115, 174, 48);
        炼器拼装.改图(出战, "03_按钮/下拉选择框_174x48_49a28");
        var 出战文字 = 炼器拼装.找路径(panel, "左panel/出战英雄/文字");
        炼器拼装.摆位(出战文字, 25, 12, 89, 21);
        炼器拼装.设文字(出战文字.GetComponent<TextMeshProUGUI>(), 21, 炼器拼装.淡金, TextAlignmentOptions.Center);

        // 背包：8 列 × 6 行，格子 112，横向间距 2.5714、纵向 13
        var 背包 = 炼器拼装.找路径(panel, "左panel/背包");
        炼器拼装.摆位(背包, 40, 204, 914, 737);
        var 网格 = 背包.GetComponent<GridLayoutGroup>();
        if (网格 != null)
        {
            网格.padding = new RectOffset(0, 0, 0, 0);
            网格.cellSize = new Vector2(112, 112);
            网格.spacing = new Vector2(2.5714f, 13);
            网格.startCorner = GridLayoutGroup.Corner.UpperLeft;
            网格.startAxis = GridLayoutGroup.Axis.Horizontal;
            网格.childAlignment = TextAnchor.UpperLeft;
            网格.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            网格.constraintCount = 8;
        }

        炼器拼装.摆翻页(panel, "左panel");
        炼器拼装.改图(炼器拼装.找路径(panel, "左panel/上一页"), "03_按钮/上一页_55x45_0bad6");
        炼器拼装.改图(炼器拼装.找路径(panel, "左panel/下一页"), "03_按钮/下一页_55x45_87eef");

        var 品质标牌 = 组件.品质标牌Sprite;
        品质标牌[4] = 炼器拼装.取图("04_展示与状态/物品标牌_宇品_66x30_422d1");
        品质标牌[5] = 炼器拼装.取图("04_展示与状态/物品标牌_宙品_66x30_2274f");
    }

    static void 摆右栏(Transform panel, 法器洗练panel 组件)
    {
        var 右 = 炼器拼装.找(panel, "右panel");
        炼器拼装.摆位(右, 0, 0, 1920, 1080);

        // 主展示区
        炼器拼装.摆位(炼器拼装.找(panel, "icon"), 1343, 214, 200, 181);
        var 艺术字 = 炼器拼装.找(panel, "艺术字");
        炼器拼装.摆位(艺术字, 1349, 464, 66, 30);
        炼器拼装.改图(艺术字, "04_展示与状态/物品标牌_宇品_66x30_422d1");
        炼器拼装.摆位(炼器拼装.找路径(panel, "艺术字/品质Name"), 0, 0, 66, 30);
        var 名称 = 炼器拼装.找(panel, "name");
        炼器拼装.摆位(名称, 1429, 463, 108, 33);
        炼器拼装.设文字(名称.GetComponent<TextMeshProUGUI>(), 33, 炼器拼装.墨色, TextAlignmentOptions.Left);

        // 词条表头
        var 当前表头遮盖 = 炼器拼装.找(panel, "当前词条表头遮盖");
        炼器拼装.摆位(当前表头遮盖, 1029, 526, 357, 40);
        var 当前表头 = 炼器拼装.找(panel, "当前词条表头底");
        炼器拼装.摆位(当前表头, 1029, 526, 357, 40);
        炼器拼装.改图(当前表头, "04_展示与状态/当前表头底_357x40_a115c");
        var 结果表头遮盖 = 炼器拼装.找(panel, "洗练结果表头遮盖");
        炼器拼装.摆位(结果表头遮盖, 1500, 526, 357, 40);
        var 结果表头 = 炼器拼装.找(panel, "洗练结果表头底");
        炼器拼装.摆位(结果表头, 1500, 526, 357, 40);
        炼器拼装.改图(结果表头, "04_展示与状态/结果表头底_357x40_34dca");

        var 当前标题 = 炼器拼装.找(panel, "当前词条标题");
        炼器拼装.摆位(当前标题, 1051, 535, 91, 23);
        炼器拼装.设文字(当前标题.GetComponent<TextMeshProUGUI>(), 22, 炼器拼装.淡金, TextAlignmentOptions.Center);

        var 当前无暇 = 炼器拼装.找(panel, "当前无暇");
        炼器拼装.摆位(当前无暇, 1311, 541, 40, 15);
        炼器拼装.设文字(当前无暇.GetComponent<TextMeshProUGUI>(), 13, 炼器拼装.淡金, TextAlignmentOptions.Center);

        var 洗练前无暇 = 炼器拼装.找(panel, "洗练前无暇");
        炼器拼装.摆位(洗练前无暇, 1356, 539, 11, 16);
        炼器拼装.设文字(洗练前无暇.GetComponent<TextMeshProUGUI>(), 16, 炼器拼装.米白, TextAlignmentOptions.Center);

        var 结果标题 = 炼器拼装.找(panel, "洗练结果标题");
        炼器拼装.摆位(结果标题, 1520, 536, 93, 22);
        炼器拼装.设文字(结果标题.GetComponent<TextMeshProUGUI>(), 21, 炼器拼装.淡金, TextAlignmentOptions.Center);

        var 结果无暇 = 炼器拼装.找(panel, "结果无暇");
        炼器拼装.摆位(结果无暇, 1782, 541, 40, 15);
        炼器拼装.设文字(结果无暇.GetComponent<TextMeshProUGUI>(), 13, 炼器拼装.淡金, TextAlignmentOptions.Center);

        var 洗练后无暇 = 炼器拼装.找(panel, "洗练后无暇");
        炼器拼装.摆位(洗练后无暇, 1827, 539, 11, 16);
        炼器拼装.设文字(洗练后无暇.GetComponent<TextMeshProUGUI>(), 16, 炼器拼装.米白, TextAlignmentOptions.Center);

        // 词条列表：357x36 行，8 行共 309
        炼器拼装.摆位(炼器拼装.找(panel, "当前词条Content"), 1029, 569, 357, 309);
        炼器拼装.摆位(炼器拼装.找(panel, "洗练后词条Content"), 1500, 569, 357, 309);

        // 保留按钮
        var 保留 = 炼器拼装.找(panel, "保留按钮");
        炼器拼装.摆位(保留, 1392, 711, 102, 51);
        炼器拼装.改图(保留, "03_按钮/保留_常态_102x51_53750");
        var 保留字 = 保留 != null ? 保留.Find("Text (TMP)") : null;
        炼器拼装.摆位(保留字, 27, 15, 45, 21);
        炼器拼装.设文字(保留字.GetComponent<TextMeshProUGUI>(), 19, 炼器拼装.浅金, TextAlignmentOptions.Center);

        // 对照箭头
        炼器拼装.摆位(炼器拼装.找(panel, "箭头遮盖"), 1421, 649, 42, 39);
        var 箭头 = 炼器拼装.找(panel, "箭头");
        炼器拼装.摆位(箭头, 1423, 651, 38, 35);
        炼器拼装.改图(箭头, "04_展示与状态/对照箭头_38x35_cebfa");

        // 消耗区
        炼器拼装.摆位(炼器拼装.找(panel, "粉尘icon"), 1385, 912, 38, 36);
        var 单次 = 炼器拼装.找(panel, "单次消耗");
        炼器拼装.摆位(单次, 1288, 918, 87, 22);
        炼器拼装.设文字(单次.GetComponent<TextMeshProUGUI>(), 21, 炼器拼装.淡金, TextAlignmentOptions.Center);

        var 当前粉 = 炼器拼装.找(panel, "当前粉尘Count");
        炼器拼装.摆位(当前粉, 1434, 918, 65, 21);
        炼器拼装.设文字(当前粉.GetComponent<TextMeshProUGUI>(), 20, 炼器拼装.数值色, TextAlignmentOptions.Center);

        var 斜杠 = 炼器拼装.找(panel, "斜杠");
        炼器拼装.摆位(斜杠, 1510, 920, 12, 23);
        炼器拼装.设文字(斜杠.GetComponent<TextMeshProUGUI>(), 20, 炼器拼装.墨色, TextAlignmentOptions.Center);

        var 需要粉 = 炼器拼装.找(panel, "需要粉尘Count");
        炼器拼装.摆位(需要粉, 1533, 920, 64, 19);
        炼器拼装.设文字(需要粉.GetComponent<TextMeshProUGUI>(), 20, 炼器拼装.数值色, TextAlignmentOptions.Center);

        // 主操作按钮
        摆主按钮(panel, "洗练按钮", "03_按钮/单次操作_常态_250x78_fd049", 1181, 960, 250, 78, 94, 23, 60, 29, 26);
        摆主按钮(panel, "一键无暇按钮", "03_按钮/一键无暇_常态_252x80_cb3d7", 1454, 959, 252, 80, 80, 24, 128, 29, 24);
    }

    static void 摆主按钮(Transform panel, string 名, string 图, float x, float y, float w, float h,
        float 字x, float 字y, float 字w, float 字h, float 字号)
    {
        var 按钮 = 炼器拼装.找(panel, 名);
        if (按钮 == null) { Debug.LogWarning("找不到按钮：" + 名); return; }
        炼器拼装.摆位(按钮, x, y, w, h);
        炼器拼装.改图(按钮, 图);
        var 背景 = 按钮.Find("背景");
        if (背景 != null)
        {
            炼器拼装.摆位(背景, 0, 0, w, h);
            炼器拼装.改图(背景, 图);
        }
        var 字 = 按钮.Find("Text (TMP)");
        if (字 != null)
        {
            炼器拼装.摆位(字, 字x, 字y, 字w, 字h);
            炼器拼装.设文字(字.GetComponent<TextMeshProUGUI>(), 字号, 炼器拼装.浅金, TextAlignmentOptions.Center);
        }
    }

    #endregion

    #region 预览

    [MenuItem("工具/预览法器洗练panel")]
    public static void 预览()
    {
        炼器拼装.渲染预览<法器洗练panel>(面板名, 预览图片, 填预览);
    }

    static void 填预览(Transform panel)
    {
        foreach (var 路径 in new[]
                 {
                     "左panel/背包", "左panel/上一页", "左panel/下一页", "左panel/当前页",
                     "左panel/分页符", "左panel/总页数", "右panel/icon", "右panel/艺术字", "右panel/name",
                     "右panel/保留按钮", "右panel/箭头", "右panel/粉尘icon", "右panel/单次消耗",
                     "右panel/当前粉尘Count", "右panel/斜杠", "右panel/需要粉尘Count",
                     "右panel/当前词条Content", "右panel/洗练后词条Content",
                     "右panel/当前词条标题", "右panel/当前无暇", "右panel/洗练前无暇",
                     "右panel/洗练结果标题", "右panel/结果无暇", "右panel/洗练后无暇",
                     "右panel/洗练按钮", "右panel/一键无暇按钮",
                 })
        {
            var t = 炼器拼装.找路径(panel, 路径);
            if (t != null) t.gameObject.SetActive(true);
        }

        填背包(panel);
        填词条(panel);

        炼器拼装.找路径(panel, "左panel/当前页").GetComponent<TextMeshProUGUI>().text = "1";
        炼器拼装.找路径(panel, "左panel/总页数").GetComponent<TextMeshProUGUI>().text = "2";
        炼器拼装.找路径(panel, "左panel/分页符").GetComponent<TextMeshProUGUI>().text = "/";
        炼器拼装.找路径(panel, "右panel/当前无暇").GetComponent<TextMeshProUGUI>().text = "无暇";
        炼器拼装.找路径(panel, "右panel/结果无暇").GetComponent<TextMeshProUGUI>().text = "无暇";
        炼器拼装.找路径(panel, "右panel/洗练前无暇").GetComponent<TextMeshProUGUI>().text = "0";
        炼器拼装.找路径(panel, "右panel/洗练后无暇").GetComponent<TextMeshProUGUI>().text = "0";
        炼器拼装.找路径(panel, "右panel/当前词条标题").GetComponent<TextMeshProUGUI>().text = "当前词条";
        炼器拼装.找路径(panel, "右panel/洗练结果标题").GetComponent<TextMeshProUGUI>().text = "洗练结果";
        炼器拼装.找路径(panel, "右panel/单次消耗").GetComponent<TextMeshProUGUI>().text = "单次消耗";
        炼器拼装.找路径(panel, "右panel/当前粉尘Count").GetComponent<TextMeshProUGUI>().text = "521亿";
        炼器拼装.找路径(panel, "右panel/需要粉尘Count").GetComponent<TextMeshProUGUI>().text = "400万";
        炼器拼装.找路径(panel, "右panel/斜杠").GetComponent<TextMeshProUGUI>().text = "/";
        炼器拼装.找路径(panel, "右panel/name").GetComponent<TextMeshProUGUI>().text = "射日盔";
        炼器拼装.找路径(panel, "右panel/洗练按钮/Text (TMP)").GetComponent<TextMeshProUGUI>().text = "洗练";
        炼器拼装.找路径(panel, "右panel/一键无暇按钮/Text (TMP)").GetComponent<TextMeshProUGUI>().text = "一键无暇";
        炼器拼装.找路径(panel, "右panel/保留按钮/Text (TMP)").GetComponent<TextMeshProUGUI>().text = "保留";

        var 图标 = 炼器拼装.找路径(panel, "右panel/icon").GetComponent<Image>();
        var 图集 = Resources.LoadAll<Sprite>("Sprite/法器/射手头盔");
        图标.sprite = ResourcesConfig.Get法器Sprite(法器Type.射手头盔, 9);
        if (图标.sprite == null && 图集.Length > 8) 图标.sprite = 图集[8];
    }

    static void 填背包(Transform panel)
    {
        var 格子 = AssetDatabase.LoadAssetAtPath<GameObject>(炼器拼装.预制体目录 + "洗练法器item.prefab");
        var 背包 = 炼器拼装.找路径(panel, "左panel/背包");
        var 图集 = Resources.LoadAll<Sprite>("Sprite/法器/战士武器");
        var 名称表 = new[]
        {
            "星河冠", "玄光履", "射日靴", "万象杖", "射日盔", "射日甲", "星河履", "射日弓",
            "万象冠", "星河袍", "雷池履", "雷池冠", "雷池袍", "雷池杖", "穿杨盔", "紫霄冠",
        };
        for (int i = 0; i < 48; i++)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(格子, 背包);
            var item = go.GetComponent<洗练法器item>();
            if (item.品质框 != null && item.品质框.Length == 8 && item.品质框[4] != null)
                item.bg.image.sprite = item.品质框[i == 4 ? 4 : 4];
            if (item.icon.sprite == null && 图集.Length > 0)
                item.icon.sprite = 图集[(i * 3) % 图集.Length];
            if (item.name != null) item.name.text = 名称表[i % 名称表.Length];
            if (item.gou != null) item.gou.SetActive(i == 4);
            if (item.头像 != null) item.头像.SetActive(false);
            if (item.出战 != null) item.出战.SetActive(false);
        }
    }

    static readonly string[] 洗练前名 =
    {
        "暴击伤害", "普通怪增伤", "精英怪增伤", "冰霜穿透", "暴击伤害", "首领怪增伤", "元素穿透", "最终伤害",
    };

    static readonly string[] 洗练前值 =
    {
        "+4515.6%", "+1996.9%", "+1754.2%", "+1878.8%", "+3763.0%", "+3286.4%", "+1420.6%", "+2658.3%",
    };

    // 洗练结果：0 替换、5/6/7 提升（带 ↑），其余常态
    static readonly string[] 洗练后名 =
    {
        "精英怪增伤", "普通怪增伤", "精英怪增伤", "冰霜穿透", "暴击伤害", "首领怪增伤", "元素穿透", "最终伤害",
    };

    static readonly string[] 洗练后值 =
    {
        "+1862.2%", "+1996.9%", "+1754.2%", "+1878.8%", "+3763.0%", "+3612.8%", "+1556.4%", "+2847.1%",
    };

    static void 填词条(Transform panel)
    {
        var 预制 = AssetDatabase.LoadAssetAtPath<GameObject>(炼器拼装.预制体目录 + "法器洗练词条Item.prefab");
        var 常态 = 炼器拼装.取图("04_展示与状态/词条行底_常态_357x36_0f199");
        var 替换 = 炼器拼装.取图("04_展示与状态/词条行底_替换_357x36_5a3ad");
        var 提升 = 炼器拼装.取图("04_展示与状态/词条行底_提升_357x36_b4c76");

        var 前 = 炼器拼装.找路径(panel, "右panel/当前词条Content");
        for (int i = 0; i < 8; i++)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(预制, 前);
            var item = go.GetComponent<法器洗练词条Item>();
            if (item.行底 != null) item.行底.sprite = 常态;
            if (item.提升箭头 != null) item.提升箭头.SetActive(false);
            item.text.text = 洗练前名[i];
            item.数值.text = 洗练前值[i];
            item.锁.gameObject.SetActive(true);
        }

        var 后 = 炼器拼装.找路径(panel, "右panel/洗练后词条Content");
        for (int i = 0; i < 8; i++)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(预制, 后);
            var item = go.GetComponent<法器洗练词条Item>();
            bool 是替换 = i == 0;
            bool 是提升 = i >= 5;
            if (item.行底 != null) item.行底.sprite = 是替换 ? 替换 : (是提升 ? 提升 : 常态);
            if (item.提升箭头 != null) item.提升箭头.SetActive(是提升);
            item.text.text = 洗练后名[i];
            item.数值.text = 洗练后值[i];
            item.锁.gameObject.SetActive(true);
        }
    }

    #endregion
}
