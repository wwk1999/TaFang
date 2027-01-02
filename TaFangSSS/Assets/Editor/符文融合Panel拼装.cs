using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 按美术终版「炼器室与供奉_程序切图_V08/炼器」重拼炼器界面里的符文融合panel。
/// 右栏两个 271 展示位 + 中间融合印，上下两条符文效果条，主按钮改为 282x80 主操作样式。
/// 菜单：工具/拼装符文融合panel
/// </summary>
public static class 符文融合Panel拼装
{
    const string 面板名 = "符文融合panel";
    const string 合并底图名 = "符文融合_合并底图";
    const string 预览图片 = "D:/TFSSS/符文融合panel_预览.png";

    static readonly (string 名, string 图, float x, float y, float w, float h)[] 贴图层 =
    {
        ("操作区浅青衬底", "04_展示与状态/操作区浅青衬底_920x126_4c2ae", 983, 939, 920, 126),
        ("左栏标题花饰", "02_独立花饰/08_符文融合/15 左栏标题花饰", 298, 133, 398, 11),
        ("右栏标题花饰", "02_独立花饰/08_符文融合/69 右栏标题花饰", 1244, 121, 398, 11),
        ("主符文展示位", "03_按钮/主符文展示位_271x271_bb6da", 1098, 179, 271, 271),
        ("主符文名称花饰", "02_独立花饰/08_符文融合/71 主副符文名称花饰", 1108, 477, 251, 11),
        ("副符文名称花饰", "02_独立花饰/08_符文融合/73 主副符文名称花饰", 1527, 477, 251, 11),
        ("融合印底", "04_展示与状态/融合印底_96x101_c99a5", 1395, 268, 96, 101),
        ("符文效果底", "04_展示与状态/符文效果底_748x159_26cb0", 1069, 538, 748, 159),
        ("符文内容分隔线_上", "02_独立花饰/08_符文融合/76 符文内容分隔线", 1089, 615, 708, 1),
        ("符文内容分隔线_下", "02_独立花饰/08_符文融合/79 符文内容分隔线", 1089, 792, 708, 1),
        ("操作分隔线", "02_独立花饰/08_符文融合/78 操作分隔线", 1037, 937, 812, 1),
        ("无暇标记", "04_展示与状态/无暇标记_60x31_ed7e5", 1737, 739, 60, 31),
        ("题字_炼器", "05_文字/题字/炼器_83x37_1240e", 97, 26, 83, 37),
        ("题字_符文融合", "05_文字/题字/符文融合_128x30_96c5e", 434, 124, 128, 30),
        ("题字_融合区域", "05_文字/题字/融合区域_129x30_4117f", 1379, 111, 129, 30),
        ("题字_主符文", "05_文字/题字/主符文_90x29_a5597", 1190, 468, 90, 29),
        ("题字_副符文", "05_文字/题字/副符文_90x29_a28be", 1609, 468, 90, 29),
        ("题字_合", "05_文字/题字/合_30x28_b71a0", 1428, 302, 30, 28),
        ("详情图标", "03_按钮/详情_33x33_f58e4", 1762, 29, 33, 33),
        ("详情字母i", "05_文字/按钮文字/i_8x17_ff196", 1774, 38, 8, 17),
        ("关闭图标", "03_按钮/关闭_18x18_ea9f8", 1831, 37, 18, 18),
        ("外框角花", "02_前景装饰/外框角花", 0, 0, 1920, 1080),
    };

    static readonly string[] 层序 =
    {
        合并底图名,
        "操作区浅青衬底", "左栏标题花饰", "右栏标题花饰", "主符文展示位", "主符文名称花饰", "副符文名称花饰",
        "融合印底", "符文效果底", "符文内容分隔线_上", "符文内容分隔线_下", "操作分隔线", "无暇标记",
        "题字_炼器", "题字_符文融合", "题字_融合区域", "题字_主符文", "题字_副符文", "题字_合",
        "详情图标", "详情字母i", "关闭图标",
        "页签底板",
        "页签花饰_法器打造", "页签花饰_法器洗练", "页签花饰_仙石镶嵌", "页签花饰_仙石重铸",
        "页签花饰_符文附魔", "页签花饰_符文熔炼", "页签花饰_符文洗练",
        "页签文字_法器打造", "页签文字_法器洗练", "页签文字_仙石镶嵌", "页签文字_仙石重铸",
        "页签文字_符文附魔", "页签文字_符文熔炼", "页签文字_符文洗练", "页签文字_符文融合",
        "左panel", "下拉区域mask", "品质筛选下拉区域", "符文排序下拉区域", "右panel",
        "符文融合提示弹窗", "外框角花",
    };

    [MenuItem("工具/拼装符文融合panel")]
    public static void 生成()
    {
        AssetDatabase.Refresh();
        炼器拼装.重拼112格("符文融合item", "04_展示与状态/选中整框_主副标记_138x138_aeb2c");
        重拼界面();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("符文融合panel拼装完成");
    }

    static void 重拼界面()
    {
        var root = PrefabUtility.LoadPrefabContents(炼器拼装.界面路径);
        try
        {
            var panel = 炼器拼装.找(root.transform, 面板名);
            if (panel == null) { Debug.LogError("炼器界面里找不到 " + 面板名); return; }

            var 底图 = 炼器拼装.找(panel, 合并底图名);
            if (底图 != null)
            {
                炼器拼装.摆位(底图, 0, 0, 1920, 1080);
                炼器拼装.改图(底图, "01_装饰底图/炼器_页眉合并底图_1920x1080");
            }

            foreach (var 层 in 贴图层) 炼器拼装.删(panel, 层.名);
            foreach (var 层 in 贴图层) 炼器拼装.贴图(层.名, panel, 层.图, 层.x, 层.y, 层.w, 层.h);
            炼器拼装.贴页签(panel, "符文融合");

            摆左栏(panel);
            摆右栏(panel);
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

        var 品质筛选 = 炼器拼装.找路径(panel, "左panel/品质筛选Button");
        炼器拼装.摆位(品质筛选, 46, 115, 174, 48);
        炼器拼装.改图(品质筛选, "03_按钮/下拉选择框_174x48_49a28");
        var 品质字 = 炼器拼装.找路径(panel, "左panel/品质筛选Button/文字");
        炼器拼装.摆位(品质字, 22, 10, 130, 28);
        炼器拼装.设文字(品质字.GetComponent<TextMeshProUGUI>(), 21, 炼器拼装.淡金, TextAlignmentOptions.Left);

        var 符文筛选 = 炼器拼装.找路径(panel, "左panel/符文筛选Button");
        炼器拼装.摆位(符文筛选, 774, 115, 174, 48);
        炼器拼装.改图(符文筛选, "03_按钮/下拉选择框_174x48_49a28");
        var 符文排序字 = 炼器拼装.找路径(panel, "左panel/符文筛选Button/文字");
        炼器拼装.摆位(符文排序字, 22, 10, 130, 28);
        炼器拼装.设文字(符文排序字.GetComponent<TextMeshProUGUI>(), 21, 炼器拼装.淡金, TextAlignmentOptions.Left);

        炼器拼装.清空孩子(炼器拼装.找路径(panel, "左panel/背包"));
        炼器拼装.摆背包网格(panel, "左panel/背包", 40, 204, 6);
        炼器拼装.摆翻页(panel, "左panel");
        炼器拼装.改图(炼器拼装.找路径(panel, "左panel/上一页"), "03_按钮/上一页_55x45_0740f");
        炼器拼装.改图(炼器拼装.找路径(panel, "左panel/下一页"), "03_按钮/下一页_55x45_535cb");

        炼器拼装.摆位(炼器拼装.找(panel, "下拉区域mask"), 0, 0, 1920, 1080);
        炼器拼装.摆位(炼器拼装.找(panel, "品质筛选下拉区域"), 46, 163, 174, 255);
        炼器拼装.摆位(炼器拼装.找(panel, "符文排序下拉区域"), 774, 163, 174, 255);
    }

    static void 摆右栏(Transform panel)
    {
        var 右 = 炼器拼装.找(panel, "右panel");
        炼器拼装.摆位(右, 0, 0, 1920, 1080);

        // 两个展示位：主位用装饰图，副位用预制体里的展示底节点
        炼器拼装.摆位(炼器拼装.找(panel, "主符文Icon"), 1131, 216, 205, 198);
        var 副展示底 = 炼器拼装.找(panel, "副符文展示底");
        炼器拼装.摆位(副展示底, 1517, 179, 271, 271);
        炼器拼装.改图(副展示底, "03_按钮/副符文展示位_271x271_cc746");
        炼器拼装.摆位(炼器拼装.找(panel, "副符文Icon"), 1550, 216, 205, 198);

        var 副效果底 = 炼器拼装.找(panel, "副符文效果底");
        炼器拼装.摆位(副效果底, 1069, 715, 748, 159);
        炼器拼装.改图(副效果底, "04_展示与状态/符文效果底_748x159_26cb0");

        // 主符文
        var 主标题 = 炼器拼装.找(panel, "主符文标题");
        炼器拼装.摆位(主标题, 1090, 566, 70, 22);
        炼器拼装.设文字(主标题.GetComponent<TextMeshProUGUI>(), 20, 炼器拼装.淡金, TextAlignmentOptions.Left);

        var 主名 = 炼器拼装.找(panel, "主符文名");
        炼器拼装.摆位(主名, 1187, 564, 55, 27);
        炼器拼装.设文字(主名.GetComponent<TextMeshProUGUI>(), 26, 炼器拼装.墨色, TextAlignmentOptions.Left);

        var 主数值标题 = 炼器拼装.找(panel, "主符文数值标题");
        炼器拼装.摆位(主数值标题, 1592, 568, 46, 20);
        炼器拼装.设文字(主数值标题.GetComponent<TextMeshProUGUI>(), 20, 炼器拼装.淡金, TextAlignmentOptions.Center);

        var 主数值 = 炼器拼装.找(panel, "主符文数值");
        炼器拼装.摆位(主数值, 1658, 567, 138, 24);
        炼器拼装.设文字(主数值.GetComponent<TextMeshProUGUI>(), 23, 炼器拼装.数值色, TextAlignmentOptions.Left);

        var 主无暇 = 炼器拼装.找(panel, "主符文无暇");
        炼器拼装.摆位(主无暇, 1737, 568, 60, 31);
        炼器拼装.设文字(主无暇.GetComponent<TextMeshProUGUI>(), 20, 炼器拼装.淡金, TextAlignmentOptions.Center);

        var 主效果 = 炼器拼装.找(panel, "主符文效果");
        炼器拼装.摆位(主效果, 1090, 645, 584, 24);
        炼器拼装.设文字(主效果.GetComponent<TextMeshProUGUI>(), 19, 炼器拼装.灰绿, TextAlignmentOptions.Left);

        // 副符文
        var 副标题 = 炼器拼装.找(panel, "副符文标题");
        炼器拼装.摆位(副标题, 1091, 743, 69, 22);
        炼器拼装.设文字(副标题.GetComponent<TextMeshProUGUI>(), 20, 炼器拼装.淡金, TextAlignmentOptions.Left);

        var 副名 = 炼器拼装.找(panel, "副符文名");
        炼器拼装.摆位(副名, 1187, 743, 54, 23);
        炼器拼装.设文字(副名.GetComponent<TextMeshProUGUI>(), 23, 炼器拼装.墨色, TextAlignmentOptions.Left);

        var 副数值标题 = 炼器拼装.找(panel, "副符文数值标题");
        炼器拼装.摆位(副数值标题, 1532, 745, 46, 20);
        炼器拼装.设文字(副数值标题.GetComponent<TextMeshProUGUI>(), 20, 炼器拼装.淡金, TextAlignmentOptions.Center);

        var 副数值 = 炼器拼装.找(panel, "副符文数值");
        炼器拼装.摆位(副数值, 1597, 745, 121, 23);
        炼器拼装.设文字(副数值.GetComponent<TextMeshProUGUI>(), 23, 炼器拼装.数值色, TextAlignmentOptions.Left);

        var 副无暇 = 炼器拼装.找(panel, "副符文无暇");
        炼器拼装.摆位(副无暇, 1747, 747, 41, 16);
        炼器拼装.设文字(副无暇.GetComponent<TextMeshProUGUI>(), 16, 炼器拼装.墨色, TextAlignmentOptions.Center);

        var 副效果 = 炼器拼装.找(panel, "副符文效果");
        炼器拼装.摆位(副效果, 1090, 822, 392, 24);
        炼器拼装.设文字(副效果.GetComponent<TextMeshProUGUI>(), 19, 炼器拼装.灰绿, TextAlignmentOptions.Left);

        // 展示位上的点击热区
        炼器拼装.摆位(炼器拼装.找(panel, "更换主符文"), 1106, 187, 255, 255);
        炼器拼装.摆位(炼器拼装.找(panel, "移除副符文"), 1525, 187, 255, 255);

        // 主按钮
        炼器拼装.摆主按钮(panel, "融合Button", "03_按钮/主操作_常态_282x80_f05ff", 1302, 959, 282, 80, 109, 24, 63, 30, 28);
    }

    #region 预览

    [MenuItem("工具/预览符文融合panel")]
    public static void 预览()
    {
        炼器拼装.渲染预览<符文融合panel>(面板名, 预览图片, 填预览);
    }

    static void 填预览(Transform panel)
    {
        foreach (var 路径 in new[]
                 {
                     "左panel/品质筛选Button", "左panel/符文筛选Button", "左panel/背包",
                     "左panel/上一页", "左panel/下一页", "左panel/当前页", "左panel/分页符", "左panel/总页数",
                     "右panel/主符文Icon", "右panel/副符文展示底", "右panel/副符文Icon",
                     "右panel/主符文标题", "右panel/主符文名", "右panel/主符文数值标题", "右panel/主符文数值",
                     "右panel/主符文效果",
                     "右panel/副符文标题", "右panel/副符文名", "右panel/副符文数值标题", "右panel/副符文数值",
                     "右panel/副符文无暇", "右panel/副符文效果",
                     "右panel/更换主符文", "右panel/移除副符文", "右panel/融合Button",
                 })
        {
            var t = 炼器拼装.找路径(panel, 路径);
            if (t != null) t.gameObject.SetActive(true);
        }
        var 主无暇 = 炼器拼装.找路径(panel, "右panel/主符文无暇");
        if (主无暇 != null) 主无暇.gameObject.SetActive(false);

        填背包(panel);

        炼器拼装.找路径(panel, "左panel/当前页").GetComponent<TextMeshProUGUI>().text = "1";
        炼器拼装.找路径(panel, "左panel/总页数").GetComponent<TextMeshProUGUI>().text = "2";
        炼器拼装.找路径(panel, "左panel/分页符").GetComponent<TextMeshProUGUI>().text = "/";
        炼器拼装.找路径(panel, "左panel/品质筛选Button/文字").GetComponent<TextMeshProUGUI>().text = "品质";
        炼器拼装.找路径(panel, "左panel/符文筛选Button/文字").GetComponent<TextMeshProUGUI>().text = "排序";

        炼器拼装.找路径(panel, "右panel/主符文标题").GetComponent<TextMeshProUGUI>().text = "主符文";
        炼器拼装.找路径(panel, "右panel/主符文名").GetComponent<TextMeshProUGUI>().text = "清道";
        炼器拼装.找路径(panel, "右panel/主符文数值标题").GetComponent<TextMeshProUGUI>().text = "数值";
        炼器拼装.找路径(panel, "右panel/主符文数值").GetComponent<TextMeshProUGUI>().text = "17452.4%";
        炼器拼装.找路径(panel, "右panel/主符文效果").GetComponent<TextMeshProUGUI>().text = "敌人每有一个异常状态，额外承受伤害，但会清除异常。";
        炼器拼装.找路径(panel, "右panel/副符文标题").GetComponent<TextMeshProUGUI>().text = "副符文";
        炼器拼装.找路径(panel, "右panel/副符文名").GetComponent<TextMeshProUGUI>().text = "无垢";
        炼器拼装.找路径(panel, "右panel/副符文数值标题").GetComponent<TextMeshProUGUI>().text = "数值";
        炼器拼装.找路径(panel, "右panel/副符文数值").GetComponent<TextMeshProUGUI>().text = "3268.3%";
        炼器拼装.找路径(panel, "右panel/副符文无暇").GetComponent<TextMeshProUGUI>().text = "无暇";
        炼器拼装.找路径(panel, "右panel/副符文效果").GetComponent<TextMeshProUGUI>().text = "敌人没有异常状态时，额外承受伤害。";
        炼器拼装.找路径(panel, "右panel/融合Button/Text (TMP)").GetComponent<TextMeshProUGUI>().text = "融合";

        var 主图 = Resources.LoadAll<Sprite>("Sprite/符文/无垢清道");
        var 主图标 = 炼器拼装.找路径(panel, "右panel/主符文Icon").GetComponent<Image>();
        if (主图.Length > 0) 主图标.sprite = 主图[0];
        var 副图 = Resources.LoadAll<Sprite>("Sprite/符文/无垢清道");
        var 副图标 = 炼器拼装.找路径(panel, "右panel/副符文Icon").GetComponent<Image>();
        if (副图.Length > 1) 副图标.sprite = 副图[1];
    }

    static readonly string[] 背包名 =
    {
        "裂甲", "辅道", "清道", "碎魂", "燃身", "斩业", "噬魂", "清道",
        "雷引", "幽暗", "碎魂", "焚身", "幽暗", "暗印", "战魄", "无垢",
        "引雷", "破煞", "幽暗", "舍末", "碎魂", "暗印", "紫雷", "破煞",
        "体脉", "射星", "寒霜", "爆印", "碎魂", "紫雷", "寒霜", "暗印",
        "战魄", "雷引", "体脉", "无垢", "爆印", "雷引", "体脉", "寒霜",
        "破煞", "雷引", "紫雷", "清道", "裂甲", "万象", "射星", "爆印",
    };

    static void 填背包(Transform panel)
    {
        var 格子 = AssetDatabase.LoadAssetAtPath<GameObject>(炼器拼装.预制体目录 + "符文融合item.prefab");
        var 背包 = 炼器拼装.找路径(panel, "左panel/背包");
        var 宇品框 = 炼器拼装.取图(炼器拼装.品质框图[4]);
        var 图集 = Resources.LoadAll<Sprite>("Sprite/符文/裂甲碎魂");

        for (int i = 0; i < 48; i++)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(格子, 背包);
            var item = go.GetComponent<符文融合item>();
            if (item.bg != null) item.bg.image.sprite = 宇品框;
            if (item.icon != null && 图集.Length > 0) item.icon.sprite = 图集[i % 图集.Length];
            if (item.name != null) item.name.text = 背包名[i % 背包名.Length];
            if (item.gou != null) item.gou.SetActive(i == 1 || i == 2);
        }
    }

    #endregion
}
