using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 按美术终版「炼器室与供奉_程序切图_V08/炼器」重拼炼器界面里的仙石重铸panel。
/// 本页词条行是 357x59（4 行、行距 69），表头 357x47，背包 8x6 起于 (40,204)。
/// 菜单：工具/拼装仙石重铸panel
/// </summary>
public static class 仙石重铸Panel拼装
{
    const string 面板名 = "仙石重铸panel";
    const string 合并底图名 = "仙石重铸_合并底图";
    const string 预览图片 = "D:/TFSSS/仙石重铸panel_预览.png";
    const string 词条预制路径 = "Assets/Resources/Prefabs/Window/炼器/仙石重铸词条Item.prefab";

    static readonly (string 名, string 图, float x, float y, float w, float h)[] 贴图层 =
    {
        ("操作区浅青衬底", "04_展示与状态/操作区浅青衬底_920x170_9dad0", 983, 894, 920, 170),
        ("左栏标题花饰", "02_独立花饰/04_仙石重铸/14 左栏标题花饰", 298, 133, 398, 11),
        ("消耗分隔线", "02_独立花饰/04_仙石重铸/66 消耗分隔线", 1028, 892, 830, 1),
        ("右栏标题花饰", "02_独立花饰/04_仙石重铸/67 右栏标题花饰", 1244, 121, 398, 11),
        ("物品名称花饰", "02_独立花饰/04_仙石重铸/69 物品名称花饰", 1224, 474, 438, 11),
        ("主物品展示环", "04_展示与状态/主物品展示环_285x285_5ab33", 1301, 162, 285, 285),
        ("当前表头底", "04_展示与状态/当前表头底_357x47_6fd99", 1029, 526, 357, 47),
        ("结果表头底", "04_展示与状态/结果表头底_357x47_13bb6", 1500, 526, 357, 47),
        ("题字_炼器", "05_文字/题字/炼器_83x37_1240e", 97, 26, 83, 37),
        ("题字_仙石重铸", "05_文字/题字/仙石重铸_128x30_351c8", 433, 124, 128, 30),
        ("题字_重铸区域", "05_文字/题字/重铸区域_128x30_1ebd5", 1380, 111, 128, 30),
        ("详情图标", "03_按钮/详情_33x33_f58e4", 1762, 29, 33, 33),
        ("详情字母i", "05_文字/按钮文字/i_8x17_ff196", 1774, 38, 8, 17),
        ("关闭图标", "03_按钮/关闭_18x18_ea9f8", 1831, 37, 18, 18),
        ("外框角花", "02_前景装饰/外框角花", 0, 0, 1920, 1080),
    };

    static readonly string[] 层序 =
    {
        合并底图名,
        "操作区浅青衬底", "左栏标题花饰", "消耗分隔线", "右栏标题花饰", "物品名称花饰", "主物品展示环",
        "当前表头底", "结果表头底",
        "题字_炼器", "题字_仙石重铸", "题字_重铸区域", "详情图标", "详情字母i", "关闭图标",
        "页签底板",
        "页签花饰_法器打造", "页签花饰_法器洗练", "页签花饰_仙石镶嵌", "页签花饰_符文附魔",
        "页签花饰_符文熔炼", "页签花饰_符文洗练", "页签花饰_符文融合",
        "页签文字_法器打造", "页签文字_法器洗练", "页签文字_仙石镶嵌", "页签文字_仙石重铸",
        "页签文字_符文附魔", "页签文字_符文熔炼", "页签文字_符文洗练", "页签文字_符文融合",
        "左panel", "右panel", "仙石重铸无暇提示弹窗", "外框角花",
    };

    [MenuItem("工具/拼装仙石重铸panel")]
    public static void 生成()
    {
        AssetDatabase.Refresh();
        重拼格子();
        重拼词条();
        重拼界面();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("仙石重铸panel拼装完成");
    }

    #region 预制体

    static void 重拼格子()
    {
        炼器拼装.重拼112格("仙石重铸Item", "04_展示与状态/选中整框_对勾_138x138_2ac32");
    }

    /// <summary>仙石重铸的词条行是 357x59，复制一份法器洗练词条预制体改成新尺寸与行底</summary>
    static void 重拼词条()
    {
        var src = PrefabUtility.LoadPrefabContents(炼器拼装.预制体目录 + "法器洗练词条Item.prefab");
        try
        {
            var 组件 = src.GetComponent<法器洗练词条Item>();
            var rt = (RectTransform)src.transform;
            rt.sizeDelta = new Vector2(357, 59);

            var 行底 = 炼器拼装.找(src.transform, "词条行底");
            炼器拼装.摆位(行底, 0, 0, 357, 59);
            炼器拼装.改图(行底, "04_展示与状态/词条行底_常态_357x59_491db");
            组件.行底 = 行底.GetComponent<Image>();
            组件.常态底Sprite = 炼器拼装.取图("04_展示与状态/词条行底_常态_357x59_491db");
            组件.替换底Sprite = 炼器拼装.取图("04_展示与状态/词条行底_替换_357x59_f5f0d");
            组件.提升底Sprite = 炼器拼装.取图("04_展示与状态/词条行底_提升_357x59_d74d6");
            组件.降低底Sprite = 炼器拼装.取图("04_展示与状态/词条行底_降低_357x59_dd067");

            var 词条名 = 炼器拼装.找(src.transform, "info").GetComponent<TextMeshProUGUI>();
            炼器拼装.摆位(词条名.transform, 14, 17, 150, 24);
            炼器拼装.设文字(词条名, 22, 炼器拼装.墨色, TextAlignmentOptions.Left);

            var 数值 = 炼器拼装.找(src.transform, "数值").GetComponent<TextMeshProUGUI>();
            炼器拼装.摆位(数值.transform, 130, 17, 213, 24);
            炼器拼装.设文字(数值, 23, 炼器拼装.数值色, TextAlignmentOptions.Right);

            炼器拼装.摆位(炼器拼装.找(src.transform, "锁"), 309, 9, 40, 40);
            炼器拼装.摆位(炼器拼装.找(src.transform, "提升箭头"), 140, 21, 11, 16);

            PrefabUtility.SaveAsPrefabAsset(src, 词条预制路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(src);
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
            var 组件 = panel.GetComponent<仙石重铸panel>();

            var 底图 = 炼器拼装.找(panel, 合并底图名);
            if (底图 != null)
            {
                炼器拼装.摆位(底图, 0, 0, 1920, 1080);
                炼器拼装.改图(底图, "01_装饰底图/炼器_页眉合并底图_1920x1080");
            }

            foreach (var 层 in 贴图层) 炼器拼装.删(panel, 层.名);
            foreach (var 层 in 贴图层) 炼器拼装.贴图(层.名, panel, 层.图, 层.x, 层.y, 层.w, 层.h);
            炼器拼装.贴页签(panel, "仙石重铸");

            摆左栏(panel);
            摆右栏(panel, 组件);
            炼器拼装.排层级(panel, 层序);

            PrefabUtility.SaveAsPrefabAsset(root, 炼器拼装.界面路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    static void 摆左栏(Transform panel)
    {
        var 左 = 炼器拼装.找(panel, "左panel");
        炼器拼装.摆位(左, 0, 0, 1920, 1080);

        炼器拼装.清空孩子(炼器拼装.找路径(panel, "左panel/背包"));
        炼器拼装.摆背包网格(panel, "左panel/背包", 40, 204, 6);
        炼器拼装.摆翻页(panel, "左panel");
        炼器拼装.改图(炼器拼装.找路径(panel, "左panel/上一页"), "03_按钮/上一页_55x45_0740f");
        炼器拼装.改图(炼器拼装.找路径(panel, "左panel/下一页"), "03_按钮/下一页_55x45_535cb");
    }

    static void 摆右栏(Transform panel, 仙石重铸panel 组件)
    {
        var 右 = 炼器拼装.找(panel, "右panel");
        炼器拼装.摆位(右, 0, 0, 1920, 1080);

        // 主展示区
        炼器拼装.摆位(炼器拼装.找(panel, "icon"), 1343, 214, 200, 181);
        var 艺术字 = 炼器拼装.找(panel, "艺术字");
        炼器拼装.摆位(艺术字, 1349, 464, 66, 30);
        炼器拼装.改图(艺术字, "04_展示与状态/物品标牌_宇品_66x30_d10ae");
        炼器拼装.摆位(炼器拼装.找路径(panel, "艺术字/品质Name"), 0, 0, 66, 30);

        var 名称 = 炼器拼装.找(panel, "name");
        炼器拼装.摆位(名称, 1433, 463, 100, 33);
        炼器拼装.设文字(名称.GetComponent<TextMeshProUGUI>(), 33, 炼器拼装.墨色, TextAlignmentOptions.Left);

        // 表头文字
        var 当前标题 = 炼器拼装.找(panel, "当前词条标题");
        炼器拼装.摆位(当前标题, 1051, 536, 95, 24);
        炼器拼装.设文字(当前标题.GetComponent<TextMeshProUGUI>(), 22, 炼器拼装.淡金, TextAlignmentOptions.Center);

        var 当前无暇 = 炼器拼装.找(panel, "当前无暇");
        炼器拼装.摆位(当前无暇, 1311, 544, 40, 15);
        炼器拼装.设文字(当前无暇.GetComponent<TextMeshProUGUI>(), 13, 炼器拼装.淡金, TextAlignmentOptions.Center);

        var 洗练前无暇 = 炼器拼装.找(panel, "洗练前无暇");
        炼器拼装.摆位(洗练前无暇, 1356, 542, 11, 16);
        炼器拼装.设文字(洗练前无暇.GetComponent<TextMeshProUGUI>(), 16, 炼器拼装.米白, TextAlignmentOptions.Center);

        var 结果标题 = 炼器拼装.找(panel, "重铸结果标题");
        炼器拼装.摆位(结果标题, 1519, 537, 98, 23);
        炼器拼装.设文字(结果标题.GetComponent<TextMeshProUGUI>(), 21, 炼器拼装.淡金, TextAlignmentOptions.Center);

        var 结果无暇 = 炼器拼装.找(panel, "结果无暇");
        炼器拼装.摆位(结果无暇, 1782, 544, 40, 15);
        炼器拼装.设文字(结果无暇.GetComponent<TextMeshProUGUI>(), 13, 炼器拼装.淡金, TextAlignmentOptions.Center);

        var 洗练后无暇 = 炼器拼装.找(panel, "洗练后无暇");
        炼器拼装.摆位(洗练后无暇, 1827, 542, 11, 16);
        炼器拼装.设文字(洗练后无暇.GetComponent<TextMeshProUGUI>(), 16, 炼器拼装.米白, TextAlignmentOptions.Center);

        // 词条列表：4 行 357x59，行距 69
        var 词条预制 = AssetDatabase.LoadAssetAtPath<GameObject>(词条预制路径);
        foreach (var 名 in new[] { "右panel/洗练前词条Content", "右panel/洗练后词条Content" })
        {
            var t = 炼器拼装.找路径(panel, 名);
            if (t == null) { Debug.LogWarning("找不到词条区：" + 名); continue; }
            炼器拼装.清空孩子(t);
            炼器拼装.摆位(t, 名.Contains("前") ? 1029 : 1500, 583, 357, 266);
            var 纵向 = t.GetComponent<VerticalLayoutGroup>();
            if (纵向 != null)
            {
                纵向.padding = new RectOffset(0, 0, 0, 0);
                纵向.spacing = 10;
                纵向.childAlignment = TextAnchor.UpperLeft;
            }
            var 内容 = t.GetComponent<洗练属性Content>();
            if (内容 != null) 内容.词条Prefab = 词条预制;
        }

        // 保留按钮
        var 保留 = 炼器拼装.找(panel, "保留按钮");
        炼器拼装.摆位(保留, 1392, 703, 102, 51);
        炼器拼装.改图(保留, "03_按钮/保留_常态_102x51_53750");
        var 保留字 = 保留 != null ? 保留.Find("Text (TMP)") : null;
        if (保留字 != null)
        {
            炼器拼装.摆位(保留字, 27, 15, 45, 21);
            炼器拼装.设文字(保留字.GetComponent<TextMeshProUGUI>(), 19, 炼器拼装.浅金, TextAlignmentOptions.Center);
        }

        // 对照箭头
        var 箭头 = 炼器拼装.找(panel, "箭头");
        炼器拼装.摆位(箭头, 1423, 643, 38, 35);
        炼器拼装.改图(箭头, "04_展示与状态/对照箭头_38x35_cebfa");

        // 消耗区
        炼器拼装.摆位(炼器拼装.找(panel, "粉尘icon"), 1385, 912, 38, 36);
        炼器拼装.设不透明(炼器拼装.找(panel, "粉尘icon"));
        var 单次 = 炼器拼装.找(panel, "单次消耗");
        炼器拼装.摆位(单次, 1295, 918, 87, 22);
        炼器拼装.设文字(单次.GetComponent<TextMeshProUGUI>(), 21, 炼器拼装.淡金, TextAlignmentOptions.Center);

        var 当前粉 = 炼器拼装.找(panel, "当前粉尘Count");
        炼器拼装.摆位(当前粉, 1441, 918, 51, 21);
        炼器拼装.设文字(当前粉.GetComponent<TextMeshProUGUI>(), 20, 炼器拼装.数值色, TextAlignmentOptions.Center);

        var 斜杠 = 炼器拼装.找(panel, "斜杠");
        炼器拼装.摆位(斜杠, 1503, 920, 12, 23);
        炼器拼装.设文字(斜杠.GetComponent<TextMeshProUGUI>(), 20, 炼器拼装.墨色, TextAlignmentOptions.Center);

        var 最大粉 = 炼器拼装.找(panel, "最大粉尘Count");
        炼器拼装.摆位(最大粉, 1526, 920, 64, 19);
        炼器拼装.设文字(最大粉.GetComponent<TextMeshProUGUI>(), 20, 炼器拼装.数值色, TextAlignmentOptions.Center);

        // 主操作按钮
        炼器拼装.摆主按钮(panel, "重铸按钮", "03_按钮/单次操作_常态_250x78_fd049", 1181, 960, 250, 78, 93, 23, 61, 29, 26);
        炼器拼装.摆主按钮(panel, "一键无暇按钮", "03_按钮/一键无暇_常态_252x80_cb3d7", 1454, 959, 252, 80, 80, 24, 128, 29, 24);
    }

    #endregion

    #region 预览

    [MenuItem("工具/预览仙石重铸panel")]
    public static void 预览()
    {
        炼器拼装.渲染预览<仙石重铸panel>(面板名, 预览图片, 填预览);
    }

    static void 填预览(Transform panel)
    {
        foreach (var 路径 in new[]
                 {
                     "左panel/背包", "左panel/上一页", "左panel/下一页", "左panel/当前页",
                     "左panel/分页符", "左panel/总页数", "右panel/icon", "右panel/艺术字", "右panel/name",
                     "右panel/当前词条标题", "右panel/当前无暇", "右panel/洗练前无暇",
                     "右panel/重铸结果标题", "右panel/结果无暇", "右panel/洗练后无暇",
                     "右panel/当前词条Content", "右panel/洗练后词条Content", "右panel/保留按钮",
                     "右panel/箭头", "右panel/粉尘icon", "右panel/单次消耗", "右panel/当前粉尘Count",
                     "右panel/斜杠", "右panel/最大粉尘Count", "右panel/重铸按钮", "右panel/一键无暇按钮",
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
        炼器拼装.找路径(panel, "右panel/name").GetComponent<TextMeshProUGUI>().text = "清心玉";
        炼器拼装.找路径(panel, "右panel/艺术字/品质Name").GetComponent<TextMeshProUGUI>().text = "宇品";
        炼器拼装.找路径(panel, "右panel/当前词条标题").GetComponent<TextMeshProUGUI>().text = "当前词条";
        炼器拼装.找路径(panel, "右panel/当前无暇").GetComponent<TextMeshProUGUI>().text = "无暇";
        炼器拼装.找路径(panel, "右panel/洗练前无暇").GetComponent<TextMeshProUGUI>().text = "0";
        炼器拼装.找路径(panel, "右panel/重铸结果标题").GetComponent<TextMeshProUGUI>().text = "重铸结果";
        炼器拼装.找路径(panel, "右panel/结果无暇").GetComponent<TextMeshProUGUI>().text = "无暇";
        炼器拼装.找路径(panel, "右panel/洗练后无暇").GetComponent<TextMeshProUGUI>().text = "0";
        炼器拼装.找路径(panel, "右panel/单次消耗").GetComponent<TextMeshProUGUI>().text = "单次消耗";
        炼器拼装.找路径(panel, "右panel/当前粉尘Count").GetComponent<TextMeshProUGUI>().text = "31亿";
        炼器拼装.找路径(panel, "右panel/最大粉尘Count").GetComponent<TextMeshProUGUI>().text = "500万";
        炼器拼装.找路径(panel, "右panel/斜杠").GetComponent<TextMeshProUGUI>().text = "/";
        炼器拼装.找路径(panel, "右panel/重铸按钮/Text (TMP)").GetComponent<TextMeshProUGUI>().text = "重铸";
        炼器拼装.找路径(panel, "右panel/一键无暇按钮/Text (TMP)").GetComponent<TextMeshProUGUI>().text = "一键无暇";
        炼器拼装.找路径(panel, "右panel/保留按钮/Text (TMP)").GetComponent<TextMeshProUGUI>().text = "保留";

        var 图标 = 炼器拼装.找路径(panel, "右panel/icon").GetComponent<Image>();
        图标.sprite = 取仙石图("清心玉", 8);
        var 粉尘 = 炼器拼装.找路径(panel, "右panel/粉尘icon");
        if (粉尘 != null) 粉尘.GetComponent<Image>().sprite = 取仙石图("精华", 0);
    }

    /// <summary>仙石切图按「名字_阶数」命名，取对应阶数的那一张</summary>
    static Sprite 取仙石图(string 名, int 阶数)
    {
        var 图集 = Resources.LoadAll<Sprite>("Sprite/仙石");
        Sprite 结果 = null;
        foreach (var sp in 图集)
        {
            if (!sp.name.StartsWith(名)) continue;
            if (结果 == null) 结果 = sp;
            if (sp.name == 名 + "_" + 阶数) return sp;
        }
        return 结果;
    }

    static readonly string[] 背包名 =
    {
        "清心玉", "太虚石", "天罡石", "赤阳石", "玄冥石", "玄灵晶", "清心玉", "太虚石",
    };

    static void 填背包(Transform panel)
    {
        var 格子 = AssetDatabase.LoadAssetAtPath<GameObject>(炼器拼装.预制体目录 + "仙石重铸Item.prefab");
        var 背包 = 炼器拼装.找路径(panel, "左panel/背包");
        var 宇品框 = 炼器拼装.取图(炼器拼装.品质框图[4]);

        for (int i = 0; i < 48; i++)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(格子, 背包);
            var item = go.GetComponent<仙石重铸Item>();
            if (item.bg != null) item.bg.image.sprite = 宇品框;
            var 名 = 背包名[i % 背包名.Length];
            item.icon.sprite = 取仙石图(名, i % 16 + 1);
            if (item.name != null) item.name.text = 名;
            if (item.gou != null) item.gou.SetActive(i == 4);
        }
    }

    static readonly string[] 重铸前名 = { "仙石类型", "首领怪增伤", "黑暗穿透", "最终伤害" };
    static readonly string[] 重铸前值 = { "清心玉", "+5350.3%", "+5510.2%", "+11756.6%" };
    static readonly string[] 重铸后名 = { "仙石类型", "精英怪增伤", "雷电伤害", "最终伤害" };
    static readonly string[] 重铸后值 = { "太虚石", "+4290.1%", "+12912.0%", "+11566.3%" };

    static void 填词条(Transform panel)
    {
        var 预制 = AssetDatabase.LoadAssetAtPath<GameObject>(词条预制路径);
        var 常态 = 炼器拼装.取图("04_展示与状态/词条行底_常态_357x59_491db");
        var 替换 = 炼器拼装.取图("04_展示与状态/词条行底_替换_357x59_f5f0d");
        var 降低 = 炼器拼装.取图("04_展示与状态/词条行底_降低_357x59_dd067");

        var 前 = 炼器拼装.找路径(panel, "右panel/洗练前词条Content");
        for (int i = 0; i < 4; i++)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(预制, 前);
            var item = go.GetComponent<法器洗练词条Item>();
            if (item.行底 != null) item.行底.sprite = 常态;
            if (item.锁 != null) item.锁.gameObject.SetActive(false);
            if (item.提升箭头 != null) item.提升箭头.SetActive(false);
            item.text.text = 重铸前名[i];
            item.数值.text = 重铸前值[i];
        }

        var 后 = 炼器拼装.找路径(panel, "右panel/洗练后词条Content");
        for (int i = 0; i < 4; i++)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(预制, 后);
            var item = go.GetComponent<法器洗练词条Item>();
            if (item.行底 != null) item.行底.sprite = i == 3 ? 降低 : 替换;
            if (item.锁 != null) item.锁.gameObject.SetActive(false);
            if (item.提升箭头 != null) item.提升箭头.SetActive(false);
            item.text.text = 重铸后名[i];
            item.数值.text = 重铸后值[i];
        }
    }

    #endregion
}
