using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 按美术终版「炼器室与供奉_程序切图_V08/炼器」重拼炼器界面里的符文附魔panel。
/// 左栏是 出战英雄/排序 两个下拉 + 法器/符文分类栏 + 8x5 背包，右栏是法器展示、
/// 符文效果底、附魔按钮，全部按 图层坐标.csv 的像素坐标重放。
/// 菜单：工具/拼装符文附魔panel
/// </summary>
public static class 符文附魔Panel拼装
{
    const string 面板名 = "符文附魔panel";
    const string 合并底图名 = "符文附魔_合并底图";
    const string 预览图片 = "D:/TFSSS/符文附魔panel_预览.png";
    const string 格子目录 = "Assets/Resources/Prefabs/Window/符文之地/";

    static readonly (string 名, string 图, float x, float y, float w, float h)[] 贴图层 =
    {
        ("操作区浅青衬底", "04_展示与状态/操作区浅青衬底_920x126_4c2ae", 983, 939, 920, 126),
        ("左栏标题花饰", "02_独立花饰/05_符文附魔/14 左栏标题花饰", 298, 128, 398, 11),
        ("右栏标题花饰", "02_独立花饰/05_符文附魔/61 右栏标题花饰", 1244, 121, 398, 11),
        ("物品名称花饰", "02_独立花饰/05_符文附魔/63 物品名称花饰", 1224, 474, 438, 11),
        ("效果标题花饰", "02_独立花饰/05_符文附魔/65 效果标题花饰", 1250, 573, 386, 11),
        ("符文效果底", "04_展示与状态/符文效果底_748x203_52c28", 1069, 633, 748, 203),
        ("符文图标外框", "04_展示与状态/符文图标外框_82x67_38a65", 1096, 655, 82, 67),
        ("符文内容分隔线", "02_独立花饰/05_符文附魔/300 符文内容分隔线", 1100, 742, 686, 1),
        ("操作分隔线", "02_独立花饰/05_符文附魔/68 操作分隔线", 1037, 937, 812, 1),
        ("主物品展示环", "04_展示与状态/主物品展示环_285x285_5ab33", 1301, 162, 285, 285),
        ("题字_炼器", "05_文字/题字/炼器_83x37_1240e", 97, 26, 83, 37),
        ("题字_符文附魔", "05_文字/题字/符文附魔_127x30_2a1f3", 434, 118, 127, 30),
        ("题字_附魔区域", "05_文字/题字/附魔区域_129x30_e2a4e", 1379, 111, 129, 30),
        ("题字_符文效果", "05_文字/题字/符文效果_114x27_5a08b", 1386, 565, 114, 27),
        ("详情图标", "03_按钮/详情_33x33_f58e4", 1762, 29, 33, 33),
        ("详情字母i", "05_文字/按钮文字/i_8x17_ff196", 1774, 38, 8, 17),
        ("关闭图标", "03_按钮/关闭_18x18_ea9f8", 1831, 37, 18, 18),
        ("外框角花", "02_前景装饰/外框角花", 0, 0, 1920, 1080),
    };

    static readonly string[] 层序 =
    {
        合并底图名,
        "操作区浅青衬底", "左栏标题花饰", "右栏标题花饰", "物品名称花饰", "效果标题花饰",
        "符文效果底", "符文图标外框", "符文内容分隔线", "操作分隔线", "主物品展示环",
        "题字_炼器", "题字_符文附魔", "题字_附魔区域", "题字_符文效果", "详情图标", "详情字母i", "关闭图标",
        "页签底板",
        "页签花饰_法器打造", "页签花饰_法器洗练", "页签花饰_仙石镶嵌", "页签花饰_仙石重铸",
        "页签花饰_符文熔炼", "页签花饰_符文洗练", "页签花饰_符文融合",
        "页签文字_法器打造", "页签文字_法器洗练", "页签文字_仙石镶嵌", "页签文字_仙石重铸",
        "页签文字_符文附魔", "页签文字_符文熔炼", "页签文字_符文洗练", "页签文字_符文融合",
        "左panel", "下拉区域mask", "出战英雄筛选下拉区域", "符文排序下拉区域", "右panel", "外框角花",
    };

    [MenuItem("工具/拼装符文附魔panel")]
    public static void 生成()
    {
        AssetDatabase.Refresh();
        炼器拼装.重拼112格(格子目录 + "符文附魔法器item.prefab", "04_展示与状态/选中整框_对勾_138x138_d4f7e");
        炼器拼装.重拼112格(格子目录 + "符文附魔符文item.prefab", "04_展示与状态/选中整框_对勾_138x138_d4f7e");
        重拼界面();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("符文附魔panel拼装完成");
    }

    static void 重拼界面()
    {
        var root = PrefabUtility.LoadPrefabContents(炼器拼装.界面路径);
        try
        {
            var panel = 炼器拼装.找(root.transform, 面板名);
            if (panel == null) { Debug.LogError("炼器界面里找不到 " + 面板名); return; }
            var 组件 = panel.GetComponent<符文附魔panel>();

            var 底图 = 炼器拼装.找(panel, 合并底图名);
            if (底图 != null)
            {
                炼器拼装.摆位(底图, 0, 0, 1920, 1080);
                炼器拼装.改图(底图, "01_装饰底图/炼器_页眉合并底图_1920x1080");
            }

            foreach (var 层 in 贴图层) 炼器拼装.删(panel, 层.名);
            foreach (var 层 in 贴图层) 炼器拼装.贴图(层.名, panel, 层.图, 层.x, 层.y, 层.w, 层.h);
            炼器拼装.贴页签(panel, "符文附魔");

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

    static void 摆左栏(Transform panel, 符文附魔panel 组件)
    {
        var 左 = 炼器拼装.找(panel, "左panel");
        炼器拼装.摆位(左, 0, 0, 1920, 1080);

        // 出战英雄（显示法器时出现）
        var 出战 = 炼器拼装.找路径(panel, "左panel/出战英雄");
        炼器拼装.摆位(出战, 46, 115, 174, 48);
        炼器拼装.改图(出战, "03_按钮/下拉选择框_174x48_0fea7");
        var 出战文字 = 炼器拼装.找路径(panel, "左panel/出战英雄/文字");
        炼器拼装.摆位(出战文字, 22, 10, 130, 28);
        炼器拼装.设文字(出战文字.GetComponent<TextMeshProUGUI>(), 21, 炼器拼装.淡金, TextAlignmentOptions.Left);

        // 符文排序（显示符文时出现）
        var 排序 = 炼器拼装.找路径(panel, "左panel/排序");
        炼器拼装.摆位(排序, 774, 109, 174, 48);
        炼器拼装.改图(排序, "03_按钮/下拉选择框_174x48_0fea7");
        var 排序文字 = 炼器拼装.找路径(panel, "左panel/排序/文字");
        炼器拼装.摆位(排序文字, 22, 12, 130, 28);
        炼器拼装.设文字(排序文字.GetComponent<TextMeshProUGUI>(), 21, 炼器拼装.淡金, TextAlignmentOptions.Left);

        // 分类栏
        var 法器栏 = 炼器拼装.找路径(panel, "左panel/分类栏_法器");
        炼器拼装.摆位(法器栏, 265, 221, 230, 48);
        炼器拼装.改图(法器栏, "03_按钮/物品分类_选中_230x48_9f142");
        var 法器字 = 炼器拼装.找路径(panel, "左panel/分类栏_法器/文字");
        炼器拼装.摆位(法器字, 0, 0, 230, 48);
        炼器拼装.设文字(法器字.GetComponent<TextMeshProUGUI>(), 21, 炼器拼装.浅金, TextAlignmentOptions.Center);

        var 符文栏 = 炼器拼装.找路径(panel, "左panel/分类栏_符文");
        炼器拼装.摆位(符文栏, 499, 221, 230, 48);
        炼器拼装.改图(符文栏, "03_按钮/物品分类_常态_230x48_8b1ec");
        var 符文字 = 炼器拼装.找路径(panel, "左panel/分类栏_符文/文字");
        炼器拼装.摆位(符文字, 0, 0, 230, 48);
        炼器拼装.设文字(符文字.GetComponent<TextMeshProUGUI>(), 21, 炼器拼装.淡金, TextAlignmentOptions.Center);

        // 背包：8 列 × 5 行，起于 (40,304)
        炼器拼装.清空孩子(炼器拼装.找路径(panel, "左panel/背包"));
        炼器拼装.摆背包网格(panel, "左panel/背包", 40, 304, 5);
        炼器拼装.摆翻页(panel, "左panel");
        炼器拼装.改图(炼器拼装.找路径(panel, "左panel/上一页"), "03_按钮/上一页_55x45_0740f");
        炼器拼装.改图(炼器拼装.找路径(panel, "左panel/下一页"), "03_按钮/下一页_55x45_535cb");

        组件.分类常态Sprite = 炼器拼装.取图("03_按钮/物品分类_常态_230x48_8b1ec");
        组件.分类选中Sprite = 炼器拼装.取图("03_按钮/物品分类_选中_230x48_9f142");
        组件.品质标牌Sprite[4] = 炼器拼装.取图("04_展示与状态/物品标牌_宇品_66x30_422d1");

        // 两个下拉框的弹出区域，紧贴各自按钮下沿
        炼器拼装.摆位(炼器拼装.找(panel, "下拉区域mask"), 0, 0, 1920, 1080);
        炼器拼装.摆位(炼器拼装.找(panel, "出战英雄筛选下拉区域"), 46, 163, 174, 255);
        炼器拼装.摆位(炼器拼装.找(panel, "符文排序下拉区域"), 774, 157, 174, 255);
    }

    static void 摆右栏(Transform panel, 符文附魔panel 组件)
    {
        var 右 = 炼器拼装.找(panel, "右panel");
        炼器拼装.摆位(右, 0, 0, 1920, 1080);

        // 主展示区
        炼器拼装.摆位(炼器拼装.找(panel, "Icon"), 1343, 214, 200, 181);
        炼器拼装.设不透明(炼器拼装.找(panel, "Icon"));
        var 艺术字 = 炼器拼装.找(panel, "艺术字");
        炼器拼装.摆位(艺术字, 1349, 464, 66, 30);
        炼器拼装.改图(艺术字, "04_展示与状态/物品标牌_宇品_66x30_422d1");
        炼器拼装.摆位(炼器拼装.找路径(panel, "艺术字/品质Name"), 0, 0, 66, 30);

        var 名称 = 炼器拼装.找(panel, "name");
        炼器拼装.摆位(名称, 1432, 463, 103, 33);
        炼器拼装.设文字(名称.GetComponent<TextMeshProUGUI>(), 33, 炼器拼装.墨色, TextAlignmentOptions.Left);

        // 符文详情
        var 符文Content = 炼器拼装.找路径(panel, "右panel/符文Content");
        炼器拼装.摆位(符文Content, 0, 0, 1920, 1080);

        炼器拼装.摆位(炼器拼装.找路径(panel, "右panel/符文Content/符文详情图标"), 1096, 655, 82, 67);
        炼器拼装.设不透明(炼器拼装.找路径(panel, "右panel/符文Content/符文详情图标"));

        var 符文名 = 炼器拼装.找路径(panel, "右panel/符文Content/符文名");
        炼器拼装.摆位(符文名, 1199, 674, 62, 27);
        炼器拼装.设文字(符文名.GetComponent<TextMeshProUGUI>(), 26, 炼器拼装.墨色, TextAlignmentOptions.Left);

        var 数值标题 = 炼器拼装.找路径(panel, "右panel/符文Content/数值标题");
        炼器拼装.摆位(数值标题, 1663, 679, 45, 20);
        炼器拼装.设文字(数值标题.GetComponent<TextMeshProUGUI>(), 20, 炼器拼装.淡金, TextAlignmentOptions.Center);

        var 符文数值 = 炼器拼装.找路径(panel, "右panel/符文Content/符文数值");
        炼器拼装.摆位(符文数值, 1728, 678, 57, 22);
        炼器拼装.设文字(符文数值.GetComponent<TextMeshProUGUI>(), 22, 炼器拼装.数值色, TextAlignmentOptions.Left);

        var 符文效果 = 炼器拼装.找路径(panel, "右panel/符文Content/符文效果");
        炼器拼装.摆位(符文效果, 1101, 777, 298, 24);
        炼器拼装.设文字(符文效果.GetComponent<TextMeshProUGUI>(), 20, 炼器拼装.灰绿, TextAlignmentOptions.Left);

        // 提示
        var 提示 = 炼器拼装.找(panel, "提示");
        炼器拼装.摆位(提示, 1268, 871, 338, 21);
        炼器拼装.设文字(提示.GetComponent<TextMeshProUGUI>(), 19, 炼器拼装.灰绿, TextAlignmentOptions.Left);

        // 主按钮
        炼器拼装.摆主按钮(panel, "附魔按钮", "03_按钮/主操作_常态_282x80_f05ff", 1302, 959, 282, 80, 109, 23, 62, 31, 29);
        组件.品质标牌Sprite[4] = 炼器拼装.取图("04_展示与状态/物品标牌_宇品_66x30_422d1");
    }

    #region 预览

    [MenuItem("工具/预览符文附魔panel")]
    public static void 预览()
    {
        炼器拼装.渲染预览<符文附魔panel>(面板名, 预览图片, 填预览);
    }

    static void 填预览(Transform panel)
    {
        foreach (var 路径 in new[]
                 {
                     "左panel/出战英雄", "左panel/排序", "左panel/分类栏_法器", "左panel/分类栏_符文",
                     "左panel/背包", "左panel/上一页", "左panel/下一页", "左panel/当前页",
                     "左panel/分页符", "左panel/总页数",
                     "右panel/Icon", "右panel/艺术字", "右panel/name", "右panel/符文Content",
                     "右panel/提示", "右panel/附魔按钮",
                 })
        {
            var t = 炼器拼装.找路径(panel, 路径);
            if (t != null) t.gameObject.SetActive(true);
        }
        炼器拼装.找路径(panel, "左panel/排序").gameObject.SetActive(false);

        填背包(panel);

        炼器拼装.找路径(panel, "左panel/当前页").GetComponent<TextMeshProUGUI>().text = "1";
        炼器拼装.找路径(panel, "左panel/总页数").GetComponent<TextMeshProUGUI>().text = "2";
        炼器拼装.找路径(panel, "左panel/分页符").GetComponent<TextMeshProUGUI>().text = "/";
        炼器拼装.找路径(panel, "左panel/出战英雄/文字").GetComponent<TextMeshProUGUI>().text = "全部英雄";
        炼器拼装.找路径(panel, "左panel/排序/文字").GetComponent<TextMeshProUGUI>().text = "排序";
        炼器拼装.找路径(panel, "左panel/分类栏_法器/文字").GetComponent<TextMeshProUGUI>().text = "法器";
        炼器拼装.找路径(panel, "左panel/分类栏_符文/文字").GetComponent<TextMeshProUGUI>().text = "符文";

        炼器拼装.找路径(panel, "右panel/name").GetComponent<TextMeshProUGUI>().text = "射日盔";
        炼器拼装.找路径(panel, "右panel/艺术字/品质Name").GetComponent<TextMeshProUGUI>().text = "宇品";
        炼器拼装.找路径(panel, "右panel/提示").GetComponent<TextMeshProUGUI>().text = "选择法器与符文后，可为法器附魔。";
        炼器拼装.找路径(panel, "右panel/附魔按钮/Text (TMP)").GetComponent<TextMeshProUGUI>().text = "附魔";

        炼器拼装.找路径(panel, "右panel/符文Content/符文名").GetComponent<TextMeshProUGUI>().text = "噬魂";
        炼器拼装.找路径(panel, "右panel/符文Content/数值标题").GetComponent<TextMeshProUGUI>().text = "数值";
        炼器拼装.找路径(panel, "右panel/符文Content/符文数值").GetComponent<TextMeshProUGUI>().text = "0.57";
        炼器拼装.找路径(panel, "右panel/符文Content/符文效果").GetComponent<TextMeshProUGUI>().text = "击杀敌人额外获得神通能量";

        var 法器图 = Resources.LoadAll<Sprite>("Sprite/法器/射手头盔");
        var 主图标 = 炼器拼装.找路径(panel, "右panel/Icon").GetComponent<Image>();
        主图标.enabled = true;
        主图标.sprite = ResourcesConfig.Get法器Sprite(法器Type.射手头盔, 9);
        if (主图标.sprite == null && 法器图.Length > 8) 主图标.sprite = 法器图[8];

        var 符文图 = Resources.LoadAll<Sprite>("Sprite/符文/噬魂斩业");
        var 符文图标 = 炼器拼装.找路径(panel, "右panel/符文Content/符文详情图标").GetComponent<Image>();
        符文图标.enabled = true;
        if (符文图.Length > 0) 符文图标.sprite = 符文图[0];
    }

    static readonly string[] 背包名 =
    {
        "星河冠", "玄光履", "射日靴", "万象杖", "射日盔", "射日甲", "星河履", "射日弓",
        "万象冠", "星河袍", "雷池履", "雷池冠", "雷池袍", "雷池杖", "穿杨盔", "紫霄冠",
    };

    static void 填背包(Transform panel)
    {
        var 格子 = AssetDatabase.LoadAssetAtPath<GameObject>(格子目录 + "符文附魔法器item.prefab");
        var 背包 = 炼器拼装.找路径(panel, "左panel/背包");
        var 宇品框 = 炼器拼装.取图(炼器拼装.品质框图[4]);
        var 图集 = Resources.LoadAll<Sprite>("Sprite/法器/战士武器");

        for (int i = 0; i < 40; i++)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(格子, 背包);
            var item = go.GetComponent<符文附魔法器item>();
            if (item.bg != null) item.bg.image.sprite = 宇品框;
            if (item.icon != null && 图集.Length > 0) item.icon.sprite = 图集[(i * 3) % 图集.Length];
            if (item.name != null) item.name.text = 背包名[i % 背包名.Length];
            if (item.gou != null) item.gou.SetActive(i == 4);
        }
    }

    #endregion
}
