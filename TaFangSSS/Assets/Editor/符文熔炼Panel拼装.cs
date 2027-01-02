using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 按美术终版「炼器室与供奉_程序切图_V08/炼器」重拼炼器界面里的符文熔炼panel。
/// 左栏 8x6 背包，右栏 4 个熔炼位 + 展示环 + 符文效果底 + 熔炼材料 + 主按钮，
/// 熔炼位坐标本来就与美术一致，只重贴周边装饰与文字。
/// 菜单：工具/拼装符文熔炼panel
/// </summary>
public static class 符文熔炼Panel拼装
{
    const string 面板名 = "符文熔炼panel";
    const string 合并底图名 = "符文熔炼_合并底图";
    const string 预览图片 = "D:/TFSSS/符文熔炼panel_预览.png";
    const string 格子目录 = "Assets/Resources/Prefabs/Window/符文之地/";

    static readonly (string 名, string 图, float x, float y, float w, float h)[] 贴图层 =
    {
        ("操作区浅青衬底", "04_展示与状态/操作区浅青衬底_920x126_4c2ae", 983, 939, 920, 126),
        ("左栏标题花饰", "02_独立花饰/06_符文熔炼/14 左栏标题花饰", 298, 133, 398, 11),
        ("熔炼连线", "02_独立花饰/06_符文熔炼/67 熔炼连线", 1161, 231, 564, 243),
        ("右栏标题花饰", "02_独立花饰/06_符文熔炼/66 右栏标题花饰", 1244, 121, 398, 11),
        ("物品名称花饰", "02_独立花饰/06_符文熔炼/73 物品名称花饰", 1242, 491, 402, 11),
        ("符文效果底", "04_展示与状态/符文效果底_748x203_52c28", 1069, 589, 748, 203),
        ("符文图标外框", "04_展示与状态/符文图标外框_82x67_38a65", 1085, 611, 82, 67),
        ("符文内容分隔线", "02_独立花饰/06_符文熔炼/300 符文内容分隔线", 1089, 698, 708, 1),
        ("操作分隔线", "02_独立花饰/06_符文熔炼/77 操作分隔线", 1037, 937, 812, 1),
        ("主物品展示环", "04_展示与状态/主物品展示环_285x285_5ab33", 1301, 179, 285, 285),
        ("题字_炼器", "05_文字/题字/炼器_83x37_1240e", 97, 26, 83, 37),
        ("题字_符文熔炼", "05_文字/题字/符文熔炼_128x30_bf0dc", 434, 124, 128, 30),
        ("题字_熔炼区域", "05_文字/题字/熔炼区域_130x30_cfccd", 1378, 111, 130, 30),
        ("题字_禁锁", "05_文字/题字/禁锁_69x33_17b1b", 1449, 480, 69, 33),
        ("详情图标", "03_按钮/详情_33x33_f58e4", 1762, 29, 33, 33),
        ("详情字母i", "05_文字/按钮文字/i_8x17_ff196", 1774, 38, 8, 17),
        ("关闭图标", "03_按钮/关闭_18x18_ea9f8", 1831, 37, 18, 18),
        ("外框角花", "02_前景装饰/外框角花", 0, 0, 1920, 1080),
    };

    static readonly string[] 层序 =
    {
        合并底图名,
        "操作区浅青衬底", "左栏标题花饰", "熔炼连线", "右栏标题花饰", "物品名称花饰",
        "符文效果底", "符文图标外框", "符文内容分隔线", "操作分隔线", "主物品展示环",
        "题字_炼器", "题字_符文熔炼", "题字_熔炼区域", "题字_禁锁",
        "详情图标", "详情字母i", "关闭图标",
        "页签底板",
        "页签花饰_法器打造", "页签花饰_法器洗练", "页签花饰_仙石镶嵌", "页签花饰_仙石重铸",
        "页签花饰_符文附魔", "页签花饰_符文洗练", "页签花饰_符文融合",
        "页签文字_法器打造", "页签文字_法器洗练", "页签文字_仙石镶嵌", "页签文字_仙石重铸",
        "页签文字_符文附魔", "页签文字_符文熔炼", "页签文字_符文洗练", "页签文字_符文融合",
        "左panel", "右panel", "外框角花",
    };

    [MenuItem("工具/拼装符文熔炼panel")]
    public static void 生成()
    {
        AssetDatabase.Refresh();
        炼器拼装.重拼112格(格子目录 + "符文熔炼选择item.prefab", "04_展示与状态/选中整框_主副标记_138x138_a6680");
        重拼界面();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("符文熔炼panel拼装完成");
    }

    static void 重拼界面()
    {
        var root = PrefabUtility.LoadPrefabContents(炼器拼装.界面路径);
        try
        {
            var panel = 炼器拼装.找(root.transform, 面板名);
            if (panel == null) { Debug.LogError("炼器界面里找不到 " + 面板名); return; }
            var 组件 = panel.GetComponent<符文熔炼panel>();

            var 底图 = 炼器拼装.找(panel, 合并底图名);
            if (底图 != null)
            {
                炼器拼装.摆位(底图, 0, 0, 1920, 1080);
                炼器拼装.改图(底图, "01_装饰底图/炼器_页眉合并底图_1920x1080");
            }

            foreach (var 层 in 贴图层) 炼器拼装.删(panel, 层.名);
            foreach (var 层 in 贴图层) 炼器拼装.贴图(层.名, panel, 层.图, 层.x, 层.y, 层.w, 层.h);
            炼器拼装.贴页签(panel, "符文熔炼");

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

    static void 摆右栏(Transform panel, 符文熔炼panel 组件)
    {
        var 右 = 炼器拼装.找(panel, "右panel");
        炼器拼装.摆位(右, 0, 0, 1920, 1080);

        // 4 个熔炼位坐标与美术一致，只需保证尺寸与空位/已选切图
        var 空位 = 炼器拼装.取图("03_按钮/熔炼空位_113x113_8b2a2");
        foreach (var 名 in new[] { "熔炼Item1", "熔炼Item2", "熔炼Item3", "熔炼Item4" })
        {
            var t = 炼器拼装.找路径(panel, "右panel/" + 名);
            if (t == null) { Debug.LogWarning("找不到熔炼位：" + 名); continue; }
            var c = t.GetComponent<熔炼Item>();
            if (c == null) continue;
            c.空位Sprite = 空位;
            if (c.bg != null) c.bg.sprite = 空位;
            if (c.icon != null) c.icon.gameObject.SetActive(false);
        }

        // 主展示区
        炼器拼装.摆位(炼器拼装.找(panel, "icon"), 1343, 231, 200, 181);
        var 艺术字 = 炼器拼装.找(panel, "艺术字");
        炼器拼装.摆位(艺术字, 1367, 481, 66, 30);
        炼器拼装.改图(艺术字, "04_展示与状态/物品标牌_宙品_66x30_2274f");
        炼器拼装.摆位(炼器拼装.找路径(panel, "艺术字/品质Name"), 0, 0, 66, 30);

        var 名称 = 炼器拼装.找(panel, "name");
        炼器拼装.摆位(名称, 1449, 480, 69, 33);
        炼器拼装.设文字(名称.GetComponent<TextMeshProUGUI>(), 33, 炼器拼装.墨色, TextAlignmentOptions.Left);

        // 符文详情
        var 符文Content = 炼器拼装.找路径(panel, "右panel/符文Content");
        炼器拼装.摆位(符文Content, 0, 0, 1920, 1080);

        炼器拼装.摆位(炼器拼装.找路径(panel, "右panel/符文Content/符文详情图标"), 1085, 611, 82, 67);

        var 符文名 = 炼器拼装.找路径(panel, "右panel/符文Content/符文名");
        炼器拼装.摆位(符文名, 1188, 629, 60, 29);
        炼器拼装.设文字(符文名.GetComponent<TextMeshProUGUI>(), 26, 炼器拼装.墨色, TextAlignmentOptions.Left);

        var 数值标题 = 炼器拼装.找路径(panel, "右panel/符文Content/数值标题");
        炼器拼装.摆位(数值标题, 1610, 635, 46, 20);
        炼器拼装.设文字(数值标题.GetComponent<TextMeshProUGUI>(), 20, 炼器拼装.淡金, TextAlignmentOptions.Center);

        var 符文数值 = 炼器拼装.找路径(panel, "右panel/符文Content/符文数值");
        炼器拼装.摆位(符文数值, 1674, 635, 122, 23);
        炼器拼装.设文字(符文数值.GetComponent<TextMeshProUGUI>(), 23, 炼器拼装.数值色, TextAlignmentOptions.Left);

        var 符文效果 = 炼器拼装.找路径(panel, "右panel/符文Content/符文效果");
        炼器拼装.摆位(符文效果, 1089, 733, 398, 25);
        炼器拼装.设文字(符文效果.GetComponent<TextMeshProUGUI>(), 20, 炼器拼装.灰绿, TextAlignmentOptions.Left);

        // 熔炼材料
        var 熔炼材料 = 炼器拼装.找(panel, "熔炼材料");
        炼器拼装.摆位(熔炼材料, 1364, 832, 88, 20);
        炼器拼装.设文字(熔炼材料.GetComponent<TextMeshProUGUI>(), 19, 炼器拼装.淡金, TextAlignmentOptions.Center);

        var 当前材料数 = 炼器拼装.找(panel, "当前材料数");
        炼器拼装.摆位(当前材料数, 1475, 831, 14, 19);
        炼器拼装.设文字(当前材料数.GetComponent<TextMeshProUGUI>(), 19, 炼器拼装.数值色, TextAlignmentOptions.Center);

        var 材料总数 = 炼器拼装.找(panel, "材料总数");
        炼器拼装.摆位(材料总数, 1494, 834, 28, 21);
        炼器拼装.设文字(材料总数.GetComponent<TextMeshProUGUI>(), 19, 炼器拼装.墨色, TextAlignmentOptions.Center);

        // 主按钮
        炼器拼装.摆主按钮(panel, "熔炼按钮", "03_按钮/主操作_常态_282x80_f05ff", 1302, 959, 282, 80, 107, 24, 64, 30, 28);
        组件.品质标牌Sprite[5] = 炼器拼装.取图("04_展示与状态/物品标牌_宙品_66x30_2274f");
    }

    #region 预览

    [MenuItem("工具/预览符文熔炼panel")]
    public static void 预览()
    {
        炼器拼装.渲染预览<符文熔炼panel>(面板名, 预览图片, 填预览);
    }

    static void 填预览(Transform panel)
    {
        foreach (var 路径 in new[]
                 {
                     "左panel/背包", "左panel/上一页", "左panel/下一页", "左panel/当前页",
                     "左panel/分页符", "左panel/总页数",
                     "右panel/熔炼Item1", "右panel/熔炼Item2", "右panel/熔炼Item3", "右panel/熔炼Item4",
                     "右panel/icon", "右panel/艺术字", "右panel/name", "右panel/符文Content",
                     "右panel/熔炼材料", "右panel/当前材料数", "右panel/材料总数", "右panel/熔炼按钮",
                 })
        {
            var t = 炼器拼装.找路径(panel, 路径);
            if (t != null) t.gameObject.SetActive(true);
        }

        填背包(panel);

        炼器拼装.找路径(panel, "左panel/当前页").GetComponent<TextMeshProUGUI>().text = "1";
        炼器拼装.找路径(panel, "左panel/总页数").GetComponent<TextMeshProUGUI>().text = "2";
        炼器拼装.找路径(panel, "左panel/分页符").GetComponent<TextMeshProUGUI>().text = "/";
        炼器拼装.找路径(panel, "右panel/name").GetComponent<TextMeshProUGUI>().text = "禁锁";
        炼器拼装.找路径(panel, "右panel/艺术字/品质Name").GetComponent<TextMeshProUGUI>().text = "宙品";
        炼器拼装.找路径(panel, "右panel/符文Content/符文名").GetComponent<TextMeshProUGUI>().text = "禁锁";
        炼器拼装.找路径(panel, "右panel/符文Content/数值标题").GetComponent<TextMeshProUGUI>().text = "数值";
        炼器拼装.找路径(panel, "右panel/符文Content/符文数值").GetComponent<TextMeshProUGUI>().text = "4949.3%";
        炼器拼装.找路径(panel, "右panel/符文Content/符文效果").GetComponent<TextMeshProUGUI>().text = "每上场一个控制英雄，提高控制伤害";
        炼器拼装.找路径(panel, "右panel/熔炼材料").GetComponent<TextMeshProUGUI>().text = "熔炼材料";
        炼器拼装.找路径(panel, "右panel/当前材料数").GetComponent<TextMeshProUGUI>().text = "0";
        炼器拼装.找路径(panel, "右panel/材料总数").GetComponent<TextMeshProUGUI>().text = "/ 4";
        炼器拼装.找路径(panel, "右panel/熔炼按钮/Text (TMP)").GetComponent<TextMeshProUGUI>().text = "熔炼";

        var 符文图 = Resources.LoadAll<Sprite>("Sprite/符文");
        var 主图标 = 炼器拼装.找路径(panel, "右panel/icon").GetComponent<Image>();
        var 符文图标 = 炼器拼装.找路径(panel, "右panel/符文Content/符文详情图标").GetComponent<Image>();
        foreach (var sp in 符文图)
        {
            if (!sp.name.Contains("禁锁")) continue;
            if (主图标.sprite == null) 主图标.sprite = sp;
            if (符文图标.sprite == null) 符文图标.sprite = sp;
        }
    }

    static readonly string[] 背包名 =
    {
        "裂甲", "辅道", "清道", "碎魂", "燃身", "斩业", "噬魂", "清道",
        "雷引", "幽暗", "碎魂", "焚身", "幽暗", "暗印", "禁锁", "无垢",
        "引雷", "破煞", "幽暗", "舍末", "碎魂", "暗印", "紫雷", "破煞",
        "体脉", "射星", "寒霜", "爆印", "碎魂", "紫雷", "寒霜", "暗印",
        "战魄", "雷引", "体脉", "无垢", "爆印", "雷引", "体脉", "寒霜",
        "破煞", "雷引", "紫雷", "清道", "裂甲", "万象", "射星", "爆印",
    };

    static void 填背包(Transform panel)
    {
        var 格子 = AssetDatabase.LoadAssetAtPath<GameObject>(格子目录 + "符文熔炼选择item.prefab");
        var 背包 = 炼器拼装.找路径(panel, "左panel/背包");
        var 宇品框 = 炼器拼装.取图(炼器拼装.品质框图[4]);
        var 图集 = Resources.LoadAll<Sprite>("Sprite/符文/裂甲碎魂");

        for (int i = 0; i < 48; i++)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(格子, 背包);
            var item = go.GetComponent<符文熔炼选择item>();
            if (item.bg != null) item.bg.image.sprite = 宇品框;
            if (item.icon != null && 图集.Length > 0) item.icon.sprite = 图集[i % 图集.Length];
            if (item.name != null) item.name.text = 背包名[i % 背包名.Length];
            if (item.gou != null) item.gou.SetActive(false);
        }
    }

    #endregion
}
