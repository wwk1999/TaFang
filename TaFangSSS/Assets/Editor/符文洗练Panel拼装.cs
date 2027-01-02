using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 按美术终版「炼器室与供奉_程序切图_V08/炼器」重拼炼器界面里的符文洗练panel。
/// 左栏两个下拉 + 8x6 背包，右栏 318 展示环、效果/数值区、符箓消耗、洗练与一键无暇按钮。
/// 菜单：工具/拼装符文洗练panel
/// </summary>
public static class 符文洗练Panel拼装
{
    const string 面板名 = "符文洗练panel";
    const string 合并底图名 = "符文洗练_合并底图";
    const string 预览图片 = "D:/TFSSS/符文洗练panel_预览.png";

    static readonly (string 名, string 图, float x, float y, float w, float h)[] 贴图层 =
    {
        ("操作区浅青衬底", "04_展示与状态/操作区浅青衬底_920x170_9dad0", 983, 894, 920, 170),
        ("左栏标题花饰", "02_独立花饰/07_符文洗练/15 左栏标题花饰", 298, 133, 398, 11),
        ("消耗分隔线", "02_独立花饰/07_符文洗练/68 消耗分隔线", 1028, 892, 830, 1),
        ("右栏标题花饰", "02_独立花饰/07_符文洗练/69 右栏标题花饰", 1244, 121, 398, 11),
        ("主物品展示环", "04_展示与状态/主物品展示环_318x317_24908", 1284, 187, 318, 317),
        ("物品名称花饰", "02_独立花饰/07_符文洗练/71 物品名称花饰", 1242, 535, 402, 11),
        ("符文效果底", "04_展示与状态/符文效果底_792x233_1d1b3", 1047, 615, 792, 233),
        ("符文内容分隔线", "02_独立花饰/07_符文洗练/74 符文内容分隔线", 1082, 777, 722, 1),
        ("题字_炼器", "05_文字/题字/炼器_83x37_1240e", 97, 26, 83, 37),
        ("题字_符文洗练", "05_文字/题字/符文洗练_126x30_ac2e9", 434, 124, 126, 30),
        ("题字_洗练区域", "05_文字/题字/洗练区域_130x30_49ea8", 1378, 111, 130, 30),
        ("题字_破煞", "05_文字/题字/破煞_69x29_cc148", 1448, 526, 69, 29),
        ("详情图标", "03_按钮/详情_33x33_f58e4", 1762, 29, 33, 33),
        ("详情字母i", "05_文字/按钮文字/i_8x17_ff196", 1774, 38, 8, 17),
        ("关闭图标", "03_按钮/关闭_18x18_ea9f8", 1831, 37, 18, 18),
        ("外框角花", "02_前景装饰/外框角花", 0, 0, 1920, 1080),
    };

    static readonly string[] 层序 =
    {
        合并底图名,
        "操作区浅青衬底", "左栏标题花饰", "消耗分隔线", "右栏标题花饰", "主物品展示环", "物品名称花饰",
        "符文效果底", "符文内容分隔线",
        "题字_炼器", "题字_符文洗练", "题字_洗练区域", "题字_破煞",
        "详情图标", "详情字母i", "关闭图标",
        "页签底板",
        "页签花饰_法器打造", "页签花饰_法器洗练", "页签花饰_仙石镶嵌", "页签花饰_仙石重铸",
        "页签花饰_符文附魔", "页签花饰_符文熔炼", "页签花饰_符文融合",
        "页签文字_法器打造", "页签文字_法器洗练", "页签文字_仙石镶嵌", "页签文字_仙石重铸",
        "页签文字_符文附魔", "页签文字_符文熔炼", "页签文字_符文洗练", "页签文字_符文融合",
        "左panel", "下拉区域mask", "品质筛选下拉区域", "符文排序下拉区域", "右panel",
        "符文洗练无暇提示弹窗", "外框角花",
    };

    [MenuItem("工具/拼装符文洗练panel")]
    public static void 生成()
    {
        AssetDatabase.Refresh();
        炼器拼装.重拼112格("符文洗练item", "04_展示与状态/选中整框_对勾_138x138_db8ae");
        重拼界面();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("符文洗练panel拼装完成");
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
            炼器拼装.贴页签(panel, "符文洗练");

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

        // 主展示区
        炼器拼装.摆位(炼器拼装.找(panel, "icon"), 1343, 255, 200, 181);
        var 艺术字 = 炼器拼装.找(panel, "艺术字");
        炼器拼装.摆位(艺术字, 1367, 525, 66, 30);
        炼器拼装.改图(艺术字, "04_展示与状态/物品标牌_宙品_66x30_7eeaf");
        炼器拼装.摆位(炼器拼装.找路径(panel, "艺术字/品质Name"), 0, 0, 66, 30);

        var 名称 = 炼器拼装.找(panel, "name");
        炼器拼装.摆位(名称, 1448, 526, 69, 29);
        炼器拼装.设文字(名称.GetComponent<TextMeshProUGUI>(), 29, 炼器拼装.墨色, TextAlignmentOptions.Left);

        // 效果 / 数值
        var 效果标题 = 炼器拼装.找(panel, "效果标题");
        炼器拼装.摆位(效果标题, 1084, 656, 54, 24);
        炼器拼装.设文字(效果标题.GetComponent<TextMeshProUGUI>(), 20, 炼器拼装.淡金, TextAlignmentOptions.Center);

        var 符文效果 = 炼器拼装.找(panel, "符文效果");
        炼器拼装.摆位(符文效果, 1177, 655, 429, 26);
        炼器拼装.设文字(符文效果.GetComponent<TextMeshProUGUI>(), 20, 炼器拼装.墨色, TextAlignmentOptions.Left);

        var 数值标题 = 炼器拼装.找(panel, "数值标题");
        炼器拼装.摆位(数值标题, 1083, 722, 56, 23);
        炼器拼装.设文字(数值标题.GetComponent<TextMeshProUGUI>(), 20, 炼器拼装.淡金, TextAlignmentOptions.Center);

        var 符文数值 = 炼器拼装.找(panel, "符文数值");
        炼器拼装.摆位(符文数值, 1177, 723, 129, 25);
        炼器拼装.设文字(符文数值.GetComponent<TextMeshProUGUI>(), 23, 炼器拼装.数值色, TextAlignmentOptions.Left);

        var 无暇说明 = 炼器拼装.找(panel, "无暇说明");
        炼器拼装.摆位(无暇说明, 1083, 799, 465, 20);
        炼器拼装.设文字(无暇说明.GetComponent<TextMeshProUGUI>(), 18, 炼器拼装.灰绿, TextAlignmentOptions.Left);

        var 无暇 = 炼器拼装.找(panel, "无暇Text");
        炼器拼装.摆位(无暇, 1560, 797, 60, 22);
        炼器拼装.设文字(无暇.GetComponent<TextMeshProUGUI>(), 20, 炼器拼装.淡金, TextAlignmentOptions.Center);

        // 消耗区
        炼器拼装.摆位(炼器拼装.找(panel, "符箓Icon"), 1381, 912, 38, 36);
        炼器拼装.设不透明(炼器拼装.找(panel, "符箓Icon"));
        var 单次 = 炼器拼装.找(panel, "单次消耗");
        炼器拼装.摆位(单次, 1285, 918, 86, 22);
        炼器拼装.设文字(单次.GetComponent<TextMeshProUGUI>(), 21, 炼器拼装.淡金, TextAlignmentOptions.Center);

        var 当前符箓 = 炼器拼装.找(panel, "当前符箓");
        炼器拼装.摆位(当前符箓, 1431, 920, 63, 19);
        炼器拼装.设文字(当前符箓.GetComponent<TextMeshProUGUI>(), 19, 炼器拼装.数值色, TextAlignmentOptions.Center);

        var 分隔 = 炼器拼装.找(panel, "分隔");
        炼器拼装.摆位(分隔, 1506, 920, 12, 23);
        炼器拼装.设文字(分隔.GetComponent<TextMeshProUGUI>(), 20, 炼器拼装.墨色, TextAlignmentOptions.Center);

        var 需要符箓 = 炼器拼装.找(panel, "需要符箓");
        炼器拼装.摆位(需要符箓, 1529, 920, 73, 21);
        炼器拼装.设文字(需要符箓.GetComponent<TextMeshProUGUI>(), 19, 炼器拼装.数值色, TextAlignmentOptions.Center);

        // 主操作按钮
        炼器拼装.摆主按钮(panel, "洗练Button", "03_按钮/单次操作_常态_250x78_fd049", 1181, 960, 250, 78, 94, 23, 60, 29, 26);
        炼器拼装.摆主按钮(panel, "一键无暇", "03_按钮/一键无暇_常态_252x80_cb3d7", 1454, 959, 252, 80, 80, 24, 128, 29, 24);
    }

    #region 预览

    [MenuItem("工具/预览符文洗练panel")]
    public static void 预览()
    {
        炼器拼装.渲染预览<符文洗练panel>(面板名, 预览图片, 填预览);
    }

    static void 填预览(Transform panel)
    {
        foreach (var 路径 in new[]
                 {
                     "左panel/品质筛选Button", "左panel/符文筛选Button", "左panel/背包",
                     "左panel/上一页", "左panel/下一页", "左panel/当前页", "左panel/分页符", "左panel/总页数",
                     "右panel/icon", "右panel/艺术字", "右panel/name", "右panel/效果标题", "右panel/符文效果",
                     "右panel/数值标题", "右panel/符文数值", "右panel/无暇说明", "右panel/符箓Icon",
                     "右panel/单次消耗", "右panel/当前符箓", "右panel/分隔", "右panel/需要符箓",
                     "右panel/洗练Button", "右panel/一键无暇",
                 })
        {
            var t = 炼器拼装.找路径(panel, 路径);
            if (t != null) t.gameObject.SetActive(true);
        }
        var 无暇 = 炼器拼装.找路径(panel, "右panel/无暇Text");
        if (无暇 != null) 无暇.gameObject.SetActive(false);

        填背包(panel);

        炼器拼装.找路径(panel, "左panel/当前页").GetComponent<TextMeshProUGUI>().text = "1";
        炼器拼装.找路径(panel, "左panel/总页数").GetComponent<TextMeshProUGUI>().text = "2";
        炼器拼装.找路径(panel, "左panel/分页符").GetComponent<TextMeshProUGUI>().text = "/";
        炼器拼装.找路径(panel, "左panel/品质筛选Button/文字").GetComponent<TextMeshProUGUI>().text = "品质";
        炼器拼装.找路径(panel, "左panel/符文筛选Button/文字").GetComponent<TextMeshProUGUI>().text = "排序";

        炼器拼装.找路径(panel, "右panel/name").GetComponent<TextMeshProUGUI>().text = "破煞";
        炼器拼装.找路径(panel, "右panel/艺术字/品质Name").GetComponent<TextMeshProUGUI>().text = "宙品";
        炼器拼装.找路径(panel, "右panel/效果标题").GetComponent<TextMeshProUGUI>().text = "效果";
        炼器拼装.找路径(panel, "右panel/符文效果").GetComponent<TextMeshProUGUI>().text = "对敌人造成第一次伤害时，提高伤害";
        炼器拼装.找路径(panel, "右panel/数值标题").GetComponent<TextMeshProUGUI>().text = "数值";
        炼器拼装.找路径(panel, "右panel/符文数值").GetComponent<TextMeshProUGUI>().text = "4218.3%";
        炼器拼装.找路径(panel, "右panel/无暇说明").GetComponent<TextMeshProUGUI>().text = "无暇符文数值固定为当前品级上限，并增幅 300%。";
        炼器拼装.找路径(panel, "右panel/单次消耗").GetComponent<TextMeshProUGUI>().text = "单次消耗";
        炼器拼装.找路径(panel, "右panel/当前符箓").GetComponent<TextMeshProUGUI>().text = "590万";
        炼器拼装.找路径(panel, "右panel/需要符箓").GetComponent<TextMeshProUGUI>().text = "25,000";
        炼器拼装.找路径(panel, "右panel/分隔").GetComponent<TextMeshProUGUI>().text = "/";
        炼器拼装.找路径(panel, "右panel/洗练Button/Text (TMP)").GetComponent<TextMeshProUGUI>().text = "洗练";
        炼器拼装.找路径(panel, "右panel/一键无暇/Text (TMP)").GetComponent<TextMeshProUGUI>().text = "一键无暇";

        var 图 = Resources.LoadAll<Sprite>("Sprite/符文/破煞重诛");
        var 主图标 = 炼器拼装.找路径(panel, "右panel/icon").GetComponent<Image>();
        if (图.Length > 0) 主图标.sprite = 图[0];

        var 符箓图 = Resources.LoadAll<Sprite>("Sprite/符文/符箓");
        var 符箓图标 = 炼器拼装.找路径(panel, "右panel/符箓Icon").GetComponent<Image>();
        符箓图标.enabled = true;
        if (符箓图.Length > 0) 符箓图标.sprite = 符箓图[0];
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
        var 格子 = AssetDatabase.LoadAssetAtPath<GameObject>(炼器拼装.预制体目录 + "符文洗练item.prefab");
        var 背包 = 炼器拼装.找路径(panel, "左panel/背包");
        var 宇品框 = 炼器拼装.取图(炼器拼装.品质框图[4]);
        var 图集 = Resources.LoadAll<Sprite>("Sprite/符文/裂甲碎魂");

        for (int i = 0; i < 48; i++)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(格子, 背包);
            var item = go.GetComponent<符文洗练item>();
            if (item.bg != null) item.bg.image.sprite = 宇品框;
            if (item.icon != null && 图集.Length > 0) item.icon.sprite = 图集[i % 图集.Length];
            if (item.name != null) item.name.text = 背包名[i % 背包名.Length];
            if (item.gou != null) item.gou.SetActive(i == 1);
        }
    }

    #endregion
}
