using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 按美术终版「炼器室与供奉_程序切图_V08/炼器」重拼炼器界面里的仙石镶嵌panel。
/// 合并底图、页签、花饰、展示环、已镶嵌计数、4/6/8 颗指示、镶嵌孔区、主操作按钮
/// 全部按 图层坐标.csv 的像素坐标重放；背包格 112、镶嵌孔 120。
/// 菜单：工具/拼装仙石镶嵌panel
/// </summary>
public static class 仙石镶嵌Panel拼装
{
    const string 面板名 = "仙石镶嵌panel";
    const string 合并底图名 = "仙石镶嵌_合并底图";
    const string 预览图片 = "D:/TFSSS/仙石镶嵌panel_预览.png";

    static readonly (string 名, string 图, float x, float y, float w, float h)[] 贴图层 =
    {
        ("操作区浅青衬底", "04_展示与状态/操作区浅青衬底_920x126_4c2ae", 983, 939, 920, 126),
        ("左栏标题花饰", "02_独立花饰/03_仙石镶嵌/15 左栏标题花饰", 298, 128, 398, 11),
        ("右栏标题花饰", "02_独立花饰/03_仙石镶嵌/102 右栏标题花饰", 1244, 121, 398, 11),
        ("物品名称花饰", "02_独立花饰/03_仙石镶嵌/104 物品名称花饰", 1224, 474, 438, 11),
        ("镶嵌分隔线", "02_独立花饰/03_仙石镶嵌/106 镶嵌分隔线", 1069, 519, 748, 63),
        ("操作分隔线", "02_独立花饰/03_仙石镶嵌/118 操作分隔线", 1037, 937, 812, 1),
        ("主物品展示环", "04_展示与状态/主物品展示环_285x285_5ab33", 1301, 162, 285, 285),
        ("题字_炼器", "05_文字/题字/炼器_83x37_1240e", 97, 26, 83, 37),
        ("题字_仙石镶嵌", "05_文字/题字/仙石镶嵌_129x30_90e86", 433, 118, 129, 30),
        ("题字_镶嵌区域", "05_文字/题字/镶嵌区域_130x30_39232", 1378, 111, 130, 30),
        ("详情图标", "03_按钮/详情_33x33_f58e4", 1762, 29, 33, 33),
        ("详情字母i", "05_文字/按钮文字/i_8x17_ff196", 1774, 38, 8, 17),
        ("关闭图标", "03_按钮/关闭_18x18_ea9f8", 1831, 37, 18, 18),
        ("外框角花", "02_前景装饰/外框角花", 0, 0, 1920, 1080),
    };

    static readonly string[] 层序 =
    {
        合并底图名,
        "操作区浅青衬底", "左栏标题花饰", "右栏标题花饰", "物品名称花饰", "镶嵌分隔线", "操作分隔线",
        "主物品展示环",
        "题字_炼器", "题字_仙石镶嵌", "题字_镶嵌区域", "详情图标", "详情字母i", "关闭图标",
        "页签底板",
        "页签花饰_法器打造", "页签花饰_法器洗练", "页签花饰_仙石重铸", "页签花饰_符文附魔",
        "页签花饰_符文熔炼", "页签花饰_符文洗练", "页签花饰_符文融合",
        "页签文字_法器打造", "页签文字_法器洗练", "页签文字_仙石镶嵌", "页签文字_仙石重铸",
        "页签文字_符文附魔", "页签文字_符文熔炼", "页签文字_符文洗练", "页签文字_符文融合",
        "左panel", "下拉区域mask", "出战英雄筛选下拉区域", "仙石筛选下拉区域", "仙石排序下拉区域",
        "右panel", "仙石确认镶嵌弹窗", "外框角花",
    };

    [MenuItem("工具/拼装仙石镶嵌panel")]
    public static void 生成()
    {
        AssetDatabase.Refresh();
        重拼格子();
        重拼镶嵌孔();
        重拼界面();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("仙石镶嵌panel拼装完成");
    }

    #region 预制体

    static void 重拼格子()
    {
        重拼112格("镶嵌法器item");
        重拼112格("镶嵌仙石item");
    }

    static void 重拼112格(string 预制名)
    {
        var 路径 = 炼器拼装.预制体目录 + 预制名 + ".prefab";
        var root = PrefabUtility.LoadPrefabContents(路径);
        try
        {
            var rt = (RectTransform)root.transform;
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0, 1);
            rt.sizeDelta = new Vector2(112, 112);

            var bg = 炼器拼装.找(root.transform, "bg");
            炼器拼装.摆位(bg, 0, 0, 112, 112);

            if (预制名 == "镶嵌仙石item")
            {
                var 仙石 = root.GetComponent<镶嵌仙石item>();
                仙石.品质框 = 新品质框();
                bg.GetComponent<Image>().sprite = 仙石.品质框[4];

                var 阶数底 = 炼器拼装.找(root.transform, "阶数底");
                炼器拼装.摆位(阶数底, 7, 5, 98, 22);
                炼器拼装.改图(阶数底, "04_展示与状态/格位阶数底_98x22_372e3");

                var 阶数 = 炼器拼装.找(root.transform, "阶数").GetComponent<TextMeshProUGUI>();
                炼器拼装.摆位(阶数.transform, 13, 5, 34, 21);
                炼器拼装.设文字(阶数, 17, new Color32(243, 210, 143, 255), TextAlignmentOptions.Center);

                炼器拼装.摆位(炼器拼装.找(root.transform, "icon"), 7, 27, 98, 55);
            }
            else
            {
                var 法器 = root.GetComponent<镶嵌法器item>();
                法器.品质框 = 新品质框();
                bg.GetComponent<Image>().sprite = 法器.品质框[4];

                炼器拼装.摆位(炼器拼装.找(root.transform, "icon"), 7, 25, 98, 55);
                炼器拼装.摆位(炼器拼装.找(root.transform, "点击热区"), 0, 0, 112, 112);

                var 勾 = 炼器拼装.找(root.transform, "勾");
                炼器拼装.摆位(勾, -13, -13, 138, 138);
                炼器拼装.改图(勾, "04_展示与状态/选中整框_对勾_138x138_a7abe");
            }

            var 名 = 炼器拼装.找(root.transform, "name").GetComponent<TextMeshProUGUI>();
            炼器拼装.摆位(名.transform, 7, 79, 98, 23);
            炼器拼装.设文字(名, 19, 炼器拼装.米白, TextAlignmentOptions.Center);

            PrefabUtility.SaveAsPrefabAsset(root, 路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    static void 重拼镶嵌孔()
    {
        const string 路径 = 炼器拼装.预制体目录 + "镶嵌孔item.prefab";
        var root = PrefabUtility.LoadPrefabContents(路径);
        try
        {
            var comp = root.GetComponent<镶嵌孔item>();

            var rt = (RectTransform)root.transform;
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0, 1);
            rt.sizeDelta = new Vector2(120, 120);

            var bg = 炼器拼装.找(root.transform, "bg");
            炼器拼装.摆位(bg, 0, 0, 120, 120);

            comp.空孔Sprite = 炼器拼装.取图("03_按钮/镶嵌空孔_120x120_e9f0a");
            // 新美术只给了宇品镶嵌框，其余品质沿用同一张框
            comp.品质框Sprite = new Sprite[8];
            var 框 = 炼器拼装.取图("03_按钮/镶嵌仙石框_宇品_120x120_fbab2");
            for (int i = 0; i < 8; i++) comp.品质框Sprite[i] = 框;

            var icon = 炼器拼装.找(root.transform, "icon");
            炼器拼装.摆位(icon, 6, 6, 108, 108);

            var 名 = 炼器拼装.找(root.transform, "name").GetComponent<TextMeshProUGUI>();
            炼器拼装.摆位(名.transform, 31, 86, 57, 18);
            炼器拼装.设文字(名, 19, 炼器拼装.米白, TextAlignmentOptions.Center);

            PrefabUtility.SaveAsPrefabAsset(root, 路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    static Sprite[] 新品质框()
    {
        var 表 = new Sprite[8];
        for (int i = 0; i < 8; i++) 表[i] = 炼器拼装.取图(炼器拼装.品质框图[i]);
        return 表;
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
            var 组件 = panel.GetComponent<仙石镶嵌panel>();

            var 底图 = 炼器拼装.找(panel, 合并底图名);
            if (底图 != null)
            {
                炼器拼装.摆位(底图, 0, 0, 1920, 1080);
                炼器拼装.改图(底图, "01_装饰底图/炼器_页眉合并底图_1920x1080");
            }

            foreach (var 层 in 贴图层) 炼器拼装.删(panel, 层.名);
            foreach (var 层 in 贴图层) 炼器拼装.贴图(层.名, panel, 层.图, 层.x, 层.y, 层.w, 层.h);
            炼器拼装.贴页签(panel, "仙石镶嵌");

            摆左栏(panel, 组件);
            摆右栏(panel, 组件);
            炼器拼装.排层级(panel, 层序);

            PrefabUtility.SaveAsPrefabAsset(root, 炼器拼装.界面路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    static void 摆左栏(Transform panel, 仙石镶嵌panel 组件)
    {
        炼器拼装.摆位(炼器拼装.找(panel, "左panel"), 0, 0, 1920, 1080);

        摆下拉(panel, "左panel/出战英雄", 46, 109, 42, 13, 89, 21);
        摆下拉(panel, "左panel/筛选", 46, 109, 24, 13, 44, 21);
        摆下拉(panel, "左panel/排序", 774, 109, 22, 13, 45, 22);

        var 法器 = 炼器拼装.找路径(panel, "左panel/分类栏_法器");
        炼器拼装.摆位(法器, 265, 221, 230, 48);
        组件.分类常态Sprite = 炼器拼装.取图("03_按钮/物品分类_常态_230x48_8b1ec");
        炼器拼装.改图(法器, "03_按钮/物品分类_常态_230x48_8b1ec");
        var 法器字 = 炼器拼装.找路径(panel, "左panel/分类栏_法器/文字");
        炼器拼装.摆位(法器字, 93, 14, 45, 21);
        炼器拼装.设文字(法器字.GetComponent<TextMeshProUGUI>(), 21, 炼器拼装.淡金, TextAlignmentOptions.Center);

        var 仙石 = 炼器拼装.找路径(panel, "左panel/分类栏_仙石");
        炼器拼装.摆位(仙石, 499, 221, 230, 48);
        组件.分类选中Sprite = 炼器拼装.取图("03_按钮/物品分类_选中_230x48_9f142");
        炼器拼装.改图(仙石, "03_按钮/物品分类_选中_230x48_9f142");
        var 仙石字 = 炼器拼装.找路径(panel, "左panel/分类栏_仙石/文字");
        炼器拼装.摆位(仙石字, 91, 15, 46, 20);
        炼器拼装.设文字(仙石字.GetComponent<TextMeshProUGUI>(), 21, 炼器拼装.浅金, TextAlignmentOptions.Center);

        // 背包：8 列 × 5 行，格子 112
        var 背包 = 炼器拼装.找路径(panel, "左panel/背包");
        炼器拼装.摆位(背包, 40, 304, 914, 612);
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
        品质标牌[4] = 炼器拼装.取图("04_展示与状态/物品标牌_宇品_66x30_ee9b9");
        品质标牌[5] = 炼器拼装.取图("04_展示与状态/物品标牌_宙品_66x30_7eeaf");
    }

    static void 摆下拉(Transform panel, string 路径, float x, float y, float 字x, float 字y, float 字w, float 字h)
    {
        var 按钮 = 炼器拼装.找路径(panel, 路径);
        if (按钮 == null) { Debug.LogWarning("找不到下拉框：" + 路径); return; }
        炼器拼装.摆位(按钮, x, y, 174, 48);
        炼器拼装.改图(按钮, "03_按钮/下拉选择框_174x48_0fea7");
        var 字 = 按钮.Find("文字");
        if (字 != null)
        {
            炼器拼装.摆位(字, 字x, 字y, 字w, 字h);
            炼器拼装.设文字(字.GetComponent<TextMeshProUGUI>(), 21, 炼器拼装.淡金, TextAlignmentOptions.Center);
        }
    }

    static void 摆右栏(Transform panel, 仙石镶嵌panel 组件)
    {
        炼器拼装.摆位(炼器拼装.找(panel, "右panel"), 0, 0, 1920, 1080);

        炼器拼装.摆位(炼器拼装.找(panel, "Icon"), 1343, 214, 200, 181);

        var 艺术字 = 炼器拼装.找(panel, "艺术字");
        炼器拼装.摆位(艺术字, 1349, 464, 66, 30);
        炼器拼装.改图(艺术字, "04_展示与状态/物品标牌_宇品_66x30_ee9b9");

        var 名称 = 炼器拼装.找(panel, "name");
        炼器拼装.摆位(名称, 1431, 464, 105, 32);
        炼器拼装.设文字(名称.GetComponent<TextMeshProUGUI>(), 33, 炼器拼装.墨色, TextAlignmentOptions.Left);

        var 已镶嵌 = 炼器拼装.找(panel, "已镶嵌");
        炼器拼装.摆位(已镶嵌, 1072, 541, 69, 23);
        炼器拼装.设文字(已镶嵌.GetComponent<TextMeshProUGUI>(), 21, 炼器拼装.淡金, TextAlignmentOptions.Center);

        var 已镶嵌数量 = 炼器拼装.找(panel, "已镶嵌数量");
        炼器拼装.摆位(已镶嵌数量, 1166, 541, 14, 20);
        炼器拼装.设文字(已镶嵌数量.GetComponent<TextMeshProUGUI>(), 20, 炼器拼装.数值色, TextAlignmentOptions.Center);

        var 镶嵌总数 = 炼器拼装.找(panel, "镶嵌总数");
        炼器拼装.摆位(镶嵌总数, 1186, 544, 30, 22);
        炼器拼装.设文字(镶嵌总数.GetComponent<TextMeshProUGUI>(), 19, 炼器拼装.淡金, TextAlignmentOptions.Center);

        摆数量(panel, "数量_4", "04_展示与状态/仙石数量_激活_69x36_86021", 1585, 69, 16, 37);
        摆数量(panel, "数量_6", "04_展示与状态/仙石数量_常态_70x36_0f408", 1666, 70, 17, 36);
        摆数量(panel, "数量_8", "04_展示与状态/仙石数量_常态_69x36_c0b46", 1748, 69, 16, 36);

        // 镶嵌孔：4 列 × 2 行，孔 120，横向间距 34、纵向 3
        var 孔 = 炼器拼装.找(panel, "孔content");
        炼器拼装.摆位(孔, 1152, 600, 582, 243);
        var 孔网格 = 孔.GetComponent<GridLayoutGroup>();
        if (孔网格 != null)
        {
            孔网格.padding = new RectOffset(0, 0, 0, 0);
            孔网格.cellSize = new Vector2(120, 120);
            孔网格.spacing = new Vector2(34, 3);
            孔网格.startCorner = GridLayoutGroup.Corner.UpperLeft;
            孔网格.startAxis = GridLayoutGroup.Axis.Horizontal;
            孔网格.childAlignment = TextAnchor.UpperLeft;
            孔网格.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            孔网格.constraintCount = 4;
        }

        var 提示 = 炼器拼装.找(panel, "提示");
        炼器拼装.摆位(提示, 1222, 855, 429, 21);
        炼器拼装.设文字(提示.GetComponent<TextMeshProUGUI>(), 18, 炼器拼装.灰绿, TextAlignmentOptions.Center);

        var 按钮 = 炼器拼装.找(panel, "镶嵌按钮");
        炼器拼装.摆位(按钮, 1302, 959, 282, 80);
        炼器拼装.改图(按钮, "03_按钮/主操作_常态_282x80_f05ff");
        var 字 = 按钮.Find("文字");
        if (字 != null)
        {
            炼器拼装.摆位(字, 107, 23, 65, 32);
            炼器拼装.设文字(字.GetComponent<TextMeshProUGUI>(), 26, 炼器拼装.浅金, TextAlignmentOptions.Center);
        }
    }

    static void 摆数量(Transform panel, string 名, string 图, float x, float 宽, float 字x, float 字宽)
    {
        var 数量 = 炼器拼装.找(panel, 名);
        if (数量 == null) { Debug.LogWarning("找不到数量指示：" + 名); return; }
        炼器拼装.摆位(数量, x, 532, 宽, 36);
        炼器拼装.改图(数量, 图);
        var 字 = 数量.Find("文字");
        if (字 != null)
        {
            炼器拼装.摆位(字, 字x, 9, 字宽, 17);
            炼器拼装.设文字(字.GetComponent<TextMeshProUGUI>(), 17, 炼器拼装.米白, TextAlignmentOptions.Center);
        }
    }

    #endregion

    #region 预览

    [MenuItem("工具/预览仙石镶嵌panel")]
    public static void 预览()
    {
        炼器拼装.渲染预览<仙石镶嵌panel>(面板名, 预览图片, 填预览);
    }

    static readonly string[] 仙石名 = { "赤阳石", "清心玉", "玄冥石", "天罡石", "太虚石", "玄灵晶", "赤阳石", "清心玉" };

    static void 填预览(Transform panel)
    {
        foreach (var 路径 in new[]
                 {
                     "左panel/出战英雄", "左panel/筛选", "左panel/排序",
                     "左panel/分类栏_法器", "左panel/分类栏_仙石", "左panel/背包",
                     "左panel/上一页", "左panel/下一页", "左panel/当前页", "左panel/分页符", "左panel/总页数",
                     "右panel/Icon", "右panel/艺术字", "右panel/name", "右panel/已镶嵌",
                     "右panel/已镶嵌数量", "右panel/镶嵌总数", "右panel/数量_4", "右panel/数量_6",
                     "右panel/数量_8", "右panel/孔content", "右panel/提示", "右panel/镶嵌按钮",
                 })
        {
            var t = 炼器拼装.找路径(panel, 路径);
            if (t != null) t.gameObject.SetActive(true);
        }

        // 美术图为仙石页签：隐藏出战英雄下拉、显示筛选与排序
        炼器拼装.找路径(panel, "左panel/出战英雄").gameObject.SetActive(false);
        炼器拼装.找路径(panel, "左panel/筛选").gameObject.SetActive(true);
        炼器拼装.找路径(panel, "左panel/排序").gameObject.SetActive(true);

        炼器拼装.找路径(panel, "左panel/当前页").GetComponent<TextMeshProUGUI>().text = "1";
        炼器拼装.找路径(panel, "左panel/总页数").GetComponent<TextMeshProUGUI>().text = "2";
        炼器拼装.找路径(panel, "左panel/分页符").GetComponent<TextMeshProUGUI>().text = "/";
        炼器拼装.找路径(panel, "左panel/筛选/文字").GetComponent<TextMeshProUGUI>().text = "筛选";
        炼器拼装.找路径(panel, "左panel/排序/文字").GetComponent<TextMeshProUGUI>().text = "排序";
        炼器拼装.找路径(panel, "左panel/分类栏_法器/文字").GetComponent<TextMeshProUGUI>().text = "法器";
        炼器拼装.找路径(panel, "左panel/分类栏_仙石/文字").GetComponent<TextMeshProUGUI>().text = "仙石";

        炼器拼装.找路径(panel, "右panel/name").GetComponent<TextMeshProUGUI>().text = "万象杖";
        炼器拼装.找路径(panel, "右panel/已镶嵌").GetComponent<TextMeshProUGUI>().text = "已镶嵌";
        炼器拼装.找路径(panel, "右panel/已镶嵌数量").GetComponent<TextMeshProUGUI>().text = "5";
        炼器拼装.找路径(panel, "右panel/镶嵌总数").GetComponent<TextMeshProUGUI>().text = "/ 8";
        炼器拼装.找路径(panel, "右panel/数量_4/文字").GetComponent<TextMeshProUGUI>().text = "4 颗";
        炼器拼装.找路径(panel, "右panel/数量_6/文字").GetComponent<TextMeshProUGUI>().text = "6 颗";
        炼器拼装.找路径(panel, "右panel/数量_8/文字").GetComponent<TextMeshProUGUI>().text = "8 颗";
        炼器拼装.找路径(panel, "右panel/提示").GetComponent<TextMeshProUGUI>().text = "镶嵌 4、6、8 颗同类仙石时，仙石效果增强。";
        炼器拼装.找路径(panel, "右panel/镶嵌按钮/文字").GetComponent<TextMeshProUGUI>().text = "镶嵌";

        var 图标 = 炼器拼装.找路径(panel, "右panel/Icon").GetComponent<Image>();
        图标.sprite = ResourcesConfig.Get法器Sprite(法器Type.射手武器, 9);
        if (图标.sprite == null)
        {
            var 图集 = Resources.LoadAll<Sprite>("Sprite/法器/射手武器");
            if (图集.Length > 8) 图标.sprite = 图集[8];
        }

        填背包(panel);
        填孔(panel);
    }

    static void 填背包(Transform panel)
    {
        var 格子 = AssetDatabase.LoadAssetAtPath<GameObject>(炼器拼装.预制体目录 + "镶嵌仙石item.prefab");
        var 背包 = 炼器拼装.找路径(panel, "左panel/背包");
        for (int i = 0; i < 40; i++)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(格子, 背包);
            var item = go.GetComponent<镶嵌仙石item>();
            if (item.品质框 != null && item.品质框.Length == 8 && item.品质框[4] != null)
                item.bg.sprite = item.品质框[4];
            if (item.阶数 != null) item.阶数.text = "九阶";
            if (item.name != null) item.name.text = 仙石名[i % 仙石名.Length];
        }
    }

    static void 填孔(Transform panel)
    {
        var 预制 = AssetDatabase.LoadAssetAtPath<GameObject>(炼器拼装.预制体目录 + "镶嵌孔item.prefab");
        var 容器 = 炼器拼装.找路径(panel, "右panel/孔content");
        for (int i = 0; i < 8; i++)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(预制, 容器);
            var item = go.GetComponent<镶嵌孔item>();
            if (i < 5)
            {
                if (item.品质框Sprite != null && item.品质框Sprite.Length == 8 && item.品质框Sprite[4] != null)
                    item.bg.sprite = item.品质框Sprite[4];
                item.icon.gameObject.SetActive(true);
                item.name.gameObject.SetActive(true);
                item.name.text = 仙石名[i % 仙石名.Length];
            }
            else
            {
                item.bg.sprite = item.空孔Sprite;
                item.icon.gameObject.SetActive(false);
                item.name.gameObject.SetActive(false);
            }
        }
    }

    #endregion
}
