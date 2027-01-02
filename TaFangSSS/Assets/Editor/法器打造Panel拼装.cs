using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 按美术终版「炼器室与供奉_程序切图_V08/炼器」重拼炼器界面里的法器打造panel。
/// 合并底图换成新的页眉合并底图（页签视觉已剥离），页签、花饰、展示环、材料格框、
/// 队列分隔线等全部按 图层坐标.csv / 文字清单.csv / 图标位置.csv 的像素坐标逐层重放。
/// 格子预制体同步换成 112x112 新物品框与 138x138 对勾选中框。
/// 菜单：工具/拼装法器打造panel
/// </summary>
public static class 法器打造Panel拼装
{
    const string 素材目录 = "Assets/Art/美术终版/炼器室与供奉_程序切图_V08/炼器/";
    const string 字体路径 = "Assets/Art/Font/ttf/演示魁本楷书 SDF.asset";
    const string 预制体目录 = "Assets/Resources/Prefabs/Window/炼器/";
    const string 界面路径 = "Assets/Resources/Prefabs/Window/炼器/炼器界面.prefab";
    const string 格子预制体名 = "法器打造item";
    const string 预览图片 = "D:/TFSSS/法器打造panel_预览.png";

    static readonly Color32 墨色 = new Color32(32, 59, 54, 255);
    static readonly Color32 数值色 = new Color32(7, 89, 69, 255);

    static TMP_FontAsset 字体;

    // 品质顺序：黄 玄 地 天 宇 宙 洪 荒
    static readonly string[] 品质框图 =
    {
        "04_物品框/物品整框_黄品_112x112_0c4db",
        "04_物品框/物品整框_玄品_112x112_21504",
        "04_物品框/物品整框_地品_112x112_f229a",
        "04_物品框/物品整框_天品_112x112_55681",
        "04_物品框/物品整框_宇品_112x112_56b23",
        "04_物品框/物品整框_宙品_112x112_059da",
        "04_物品框/物品整框_洪品_112x112_0f067",
        "04_物品框/物品整框_荒品_112x112_0a618",
    };

    // 页签常态花饰（法器打造页为选中态，花饰已烤进选中底板）
    static readonly (string 名, string 图, float x, float y, float w, float h)[] 页签花饰 =
    {
        ("页签花饰_法器洗练", "03_按钮/页签_法器洗练_常态_23x27_b802d", 453, 32, 23, 27),
        ("页签花饰_仙石镶嵌", "03_按钮/页签_仙石镶嵌_常态_29x27_f0298", 638, 32, 29, 27),
        ("页签花饰_仙石重铸", "03_按钮/页签_仙石重铸_常态_25x27_b8902", 828, 31, 25, 27),
        ("页签花饰_符文附魔", "03_按钮/页签_符文附魔_常态_20x26_3986f", 1018, 32, 20, 26),
        ("页签花饰_符文熔炼", "03_按钮/页签_符文熔炼_常态_29x28_656bf", 1202, 31, 29, 28),
        ("页签花饰_符文洗练", "03_按钮/页签_符文洗练_常态_25x28_85827", 1392, 30, 25, 28),
        ("页签花饰_符文融合", "03_按钮/页签_符文融合_常态_25x27_48c5a", 1580, 32, 25, 27),
    };

    static readonly (string 名, string 图, float x, float y, float w, float h)[] 页签文字 =
    {
        ("页签文字_法器打造", "05_文字/按钮文字/法器打造_105x24_660d7", 303, 32, 105, 24),
        ("页签文字_法器洗练", "05_文字/按钮文字/法器洗练_104x24_1795d", 491, 34, 104, 24),
        ("页签文字_仙石镶嵌", "05_文字/按钮文字/仙石镶嵌_105x24_d2cab", 679, 34, 105, 24),
        ("页签文字_仙石重铸", "05_文字/按钮文字/仙石重铸_105x24_9f744", 867, 34, 105, 24),
        ("页签文字_符文附魔", "05_文字/按钮文字/符文附魔_102x24_45b12", 1057, 34, 102, 24),
        ("页签文字_符文熔炼", "05_文字/按钮文字/符文熔炼_103x24_ab78d", 1245, 34, 103, 24),
        ("页签文字_符文洗练", "05_文字/按钮文字/符文洗练_102x24_6c7a7", 1433, 34, 102, 24),
        ("页签文字_符文融合", "05_文字/按钮文字/符文融合_103x24_71a55", 1621, 34, 103, 24),
    };

    // 直接贴的装饰/题字层：名称、图、x、y、宽、高
    static readonly (string 名, string 图, float x, float y, float w, float h)[] 贴图层 =
    {
        ("操作区浅青衬底", "04_展示与状态/操作区浅青衬底_920x126_4c2ae", 983, 939, 920, 126),
        ("左栏标题花饰", "02_独立花饰/01_法器打造/14 左栏标题花饰", 298, 119, 398, 11),
        ("右栏标题花饰", "02_独立花饰/01_法器打造/111 右栏标题花饰", 1244, 121, 398, 11),
        ("物品名称花饰", "02_独立花饰/01_法器打造/113 物品名称花饰", 1224, 474, 438, 11),
        ("数量横栏底纹", "02_独立花饰/01_法器打造/115 数量横栏底纹", 1055, 519, 776, 82),
        ("材料标题花饰", "02_独立花饰/01_法器打造/119 材料标题花饰", 1283, 661, 320, 11),
        ("队列分隔线", "02_独立花饰/01_法器打造/121 队列分隔线", 1055, 762, 776, 1),
        ("操作分隔线", "02_独立花饰/01_法器打造/125 操作分隔线", 1037, 937, 812, 1),
        ("页签底板", "03_按钮/页签_法器打造_选中_179x85_670b6", 246, 10, 179, 85),
        ("题字_炼器", "05_文字/题字/炼器_83x37_1240e", 97, 26, 83, 37),
        ("详情图标", "03_按钮/详情_33x33_f58e4", 1762, 29, 33, 33),
        ("详情字母i", "05_文字/按钮文字/i_8x17_ff196", 1774, 38, 8, 17),
        ("关闭图标", "03_按钮/关闭_18x18_ea9f8", 1831, 37, 18, 18),
        ("自动分解栏底", "04_展示与状态/自动分解栏底_902x48_b4871", 46, 324, 902, 48),
        ("题字_法器打造", "05_文字/题字/法器打造_129x28_92299", 433, 111, 129, 28),
        ("主物品展示环", "04_展示与状态/主物品展示环_285x285_5ab33", 1301, 162, 285, 285),
        ("题字_打造区域", "05_文字/题字/打造区域_129x30_a7d91", 1379, 111, 129, 30),
        ("题字_打造材料", "05_文字/题字/打造材料_113x26_ca1d9", 1387, 653, 113, 26),
        ("外框角花", "02_前景装饰/外框角花", 0, 0, 1920, 1080),
    };

    // 面板子节点最终层级顺序（自下而上）
    static readonly string[] 层序 =
    {
        "法器打造_合并底图",
        "操作区浅青衬底", "左栏标题花饰", "右栏标题花饰", "物品名称花饰", "数量横栏底纹",
        "材料标题花饰", "队列分隔线", "操作分隔线",
        "页签底板",
        "页签花饰_法器洗练", "页签花饰_仙石镶嵌", "页签花饰_仙石重铸", "页签花饰_符文附魔",
        "页签花饰_符文熔炼", "页签花饰_符文洗练", "页签花饰_符文融合",
        "页签文字_法器打造", "页签文字_法器洗练", "页签文字_仙石镶嵌", "页签文字_仙石重铸",
        "页签文字_符文附魔", "页签文字_符文熔炼", "页签文字_符文洗练", "页签文字_符文融合",
        "题字_炼器", "详情图标", "详情字母i", "关闭图标",
        "武器", "衣服", "鞋子", "头盔",
        "自动分解栏底", "自动分解标题",
        "黄品自动分解", "黄品文字", "玄品自动分解", "玄品文字",
        "地品自动分解", "地品文字", "天品自动分解", "天品文字",
        "宇品自动分解", "宇品文字", "宙品自动分解", "宙品文字",
        "洪品自动分解", "洪品文字", "荒品自动分解", "荒品文字",
        "背包", "上一页", "下一页", "当前页", "分页符", "总页数",
        "题字_法器打造", "主物品展示环", "icon", "艺术字", "name", "题字_打造区域",
        "数量区域", "题字_打造材料", "材料区域",
        "打造队列标题", "打造队列提示", "打造队列滚动区", "打造按钮",
        "外框角花",
    };

    [MenuItem("工具/拼装法器打造panel")]
    public static void 生成()
    {
        AssetDatabase.Refresh();

        字体 = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(字体路径);
        if (字体 == null) Debug.LogError("找不到 TMP 字体：" + 字体路径);

        重拼格子预制体();
        重拼队列格子();
        重拼界面();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("法器打造panel拼装完成");
    }

    #region 基础节点

    static Sprite 取图(string 名)
    {
        var s = AssetDatabase.LoadAssetAtPath<Sprite>(素材目录 + 名 + ".png");
        if (s == null) Debug.LogError("缺少切图：" + 名);
        return s;
    }

    static Transform 找(Transform 父, string 名)
    {
        if (父 == null) return null;
        if (父.name == 名) return 父;
        for (int i = 0; i < 父.childCount; i++)
        {
            var r = 找(父.GetChild(i), 名);
            if (r != null) return r;
        }
        return null;
    }

    /// <summary>按 "父/子/孙" 路径逐级查找</summary>
    static Transform 找路径(Transform 根, string 路径)
    {
        var cur = 根;
        foreach (var 段 in 路径.Split('/'))
        {
            cur = cur.Find(段);
            if (cur == null) return null;
        }
        return cur;
    }

    static RectTransform 节点(string 名, Transform 父, float x, float y, float w, float h)
    {
        var go = new GameObject(名, typeof(RectTransform));
        var rt = (RectTransform)go.transform;
        rt.SetParent(父, false);
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = new Vector2(x, -y);
        rt.sizeDelta = new Vector2(w, h);
        rt.localScale = Vector3.one;
        return rt;
    }

    static RectTransform 贴图(string 名, Transform 父, string 图, float x, float y, float w, float h)
    {
        var rt = 节点(名, 父, x, y, w, h);
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = 取图(图);
        img.raycastTarget = false;
        img.type = Image.Type.Simple;
        return rt;
    }

    /// <summary>把已有节点摆到指定位置（左上锚点、左上轴心）</summary>
    static RectTransform 摆位(Transform 节点, float x, float y, float w, float h)
    {
        var rt = (RectTransform)节点;
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = new Vector2(x, -y);
        rt.sizeDelta = new Vector2(w, h);
        return rt;
    }

    static void 设文字(TextMeshProUGUI t, float 字号, Color 色, TextAlignmentOptions 对齐)
    {
        if (t == null) return;
        t.fontSize = 字号;
        t.color = 色;
        t.alignment = 对齐;
    }

    static void 改图(Transform 节点, string 图)
    {
        var img = 节点.GetComponent<Image>();
        if (img == null) img = 节点.gameObject.AddComponent<Image>();
        img.sprite = 取图(图);
        img.type = Image.Type.Simple;
    }

    static void 换底图(Transform 父, string 名, Sprite 图)
    {
        var t = 父.Find(名);
        if (t == null || 图 == null) return;
        var img = t.GetComponent<Image>();
        if (img != null) img.sprite = 图;
    }

    #endregion

    #region 格子预制体

    static void 重拼格子预制体()
    {
        var root = PrefabUtility.LoadPrefabContents(预制体目录 + 格子预制体名 + ".prefab");
        try
        {
            var rt = (RectTransform)root.transform;
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0, 1);
            rt.sizeDelta = new Vector2(112, 112);

            var comp = root.GetComponent<法器打造item>();
            comp.品质框 = new Sprite[8];
            for (int i = 0; i < 8; i++) comp.品质框[i] = 取图(品质框图[i]);

            var bg = 找(root.transform, "bg");
            摆位(bg, 0, 0, 112, 112);
            bg.GetComponent<Image>().sprite = comp.品质框[4];

            // 图标区：新美术为 98x55（阶数栏在图标上方）
            摆位(找(root.transform, "icon"), 7, 27, 98, 55);

            摆位(找(root.transform, "格位阶数底"), 7, 5, 98, 22);
            改图(找(root.transform, "格位阶数底"), "04_展示与状态/格位阶数底_98x22_372e3");

            设文字(找(root.transform, "阶数").GetComponent<TextMeshProUGUI>(), 17,
                new Color32(243, 210, 143, 255), TextAlignmentOptions.Center);
            摆位(找(root.transform, "阶数"), 13, 5, 34, 21);

            设文字(找(root.transform, "count").GetComponent<TextMeshProUGUI>(), 17,
                new Color32(247, 236, 214, 255), TextAlignmentOptions.Right);
            摆位(找(root.transform, "count"), 72, 5, 33, 21);

            设文字(找(root.transform, "name").GetComponent<TextMeshProUGUI>(), 19,
                new Color32(245, 234, 204, 255), TextAlignmentOptions.Center);
            摆位(找(root.transform, "name"), 7, 79, 98, 23);

            摆位(找(root.transform, "mask"), 5, 5, 102, 102);

            // 选中对勾改成 138x138，四周各外扩 13 像素
            var 勾 = 找(root.transform, "勾");
            摆位(勾, -13, -13, 138, 138);
            改图(勾, "04_展示与状态/选中整框_对勾_138x138_a7abe");

            PrefabUtility.SaveAsPrefabAsset(root, 预制体目录 + 格子预制体名 + ".prefab");
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    #endregion

    #region 队列格子

    /// <summary>队列格子换成 V08 的打造队列整格底图，并校正内部文字位置</summary>
    static void 重拼队列格子()
    {
        var root = PrefabUtility.LoadPrefabContents(预制体目录 + "打造item.prefab");
        try
        {
            var bg = root.GetComponent<Image>();
            if (bg != null) bg.sprite = 取图("03_按钮/打造队列整格_186x67_800c6");

            摆位(找(root.transform, "name"), 75, 11, 60, 24);
            摆位(找(root.transform, "count"), 75, 35, 60, 22);
            PrefabUtility.SaveAsPrefabAsset(root, 预制体目录 + "打造item.prefab");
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
        var root = PrefabUtility.LoadPrefabContents(界面路径);
        try
        {
            var panel = 找(root.transform, "法器打造panel");
            if (panel == null) { Debug.LogError("炼器界面里找不到 法器打造panel"); return; }

            var 组件 = panel.GetComponent<法器打造panel>();

            // 合并底图换成新的页眉合并底图
            var 底图 = 找(panel, "法器打造_合并底图");
            if (底图 != null)
            {
                摆位(底图, 0, 0, 1920, 1080);
                改图(底图, "01_装饰底图/炼器_页眉合并底图_1920x1080");
            }

            清理上次生成(panel);

            // 装饰层 / 页签 / 题字
            foreach (var 层 in 贴图层) 贴图(层.名, panel, 层.图, 层.x, 层.y, 层.w, 层.h);
            foreach (var 层 in 页签花饰) 贴图(层.名, panel, 层.图, 层.x, 层.y, 层.w, 层.h);
            foreach (var 层 in 页签文字) 贴图(层.名, panel, 层.图, 层.x, 层.y, 层.w, 层.h);

            摆左侧(panel, 组件);
            摆右侧(panel, 组件);
            排层级(panel);

            PrefabUtility.SaveAsPrefabAsset(root, 界面路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    static void 清理上次生成(Transform panel)
    {
        var 旧 = new List<string>();
        foreach (var 层 in 贴图层) 旧.Add(层.名);
        foreach (var 层 in 页签花饰) 旧.Add(层.名);
        foreach (var 层 in 页签文字) 旧.Add(层.名);
        旧.Add("材料格框_1");
        旧.Add("材料格框_2");

        foreach (var 名 in 旧)
        {
            var t = 找(panel, 名);
            while (t != null)
            {
                Object.DestroyImmediate(t.gameObject);
                t = 找(panel, 名);
            }
        }
    }

    static void 摆左侧(Transform panel, 法器打造panel 组件)
    {
        // 四个打造分类按钮
        摆位(找(panel, "武器"), 107, 222, 192, 48);
        摆位(找(panel, "衣服"), 303, 222, 192, 48);
        摆位(找(panel, "鞋子"), 499, 222, 192, 48);
        摆位(找(panel, "头盔"), 695, 222, 192, 48);
        设文字(找路径(panel, "武器/文字").GetComponent<TextMeshProUGUI>(), 24,
            new Color32(255, 246, 220, 255), TextAlignmentOptions.Center);
        设文字(找路径(panel, "衣服/文字").GetComponent<TextMeshProUGUI>(), 24,
            new Color32(255, 237, 198, 255), TextAlignmentOptions.Center);
        设文字(找路径(panel, "鞋子/文字").GetComponent<TextMeshProUGUI>(), 24,
            new Color32(255, 237, 198, 255), TextAlignmentOptions.Center);
        设文字(找路径(panel, "头盔/文字").GetComponent<TextMeshProUGUI>(), 24,
            new Color32(255, 237, 198, 255), TextAlignmentOptions.Center);

        组件.分类常态Sprite = 取图("03_按钮/打造分类_常态_192x48_0c607");
        组件.分类选中Sprite = 取图("03_按钮/打造分类_选中_192x48_77683");
        // 预制体静态图标同步换成新切图，默认选中武器
        换底图(panel, "武器", 组件.分类选中Sprite);
        换底图(panel, "衣服", 组件.分类常态Sprite);
        换底图(panel, "鞋子", 组件.分类常态Sprite);
        换底图(panel, "头盔", 组件.分类常态Sprite);

        // 自动分解栏
        摆位(找(panel, "自动分解标题"), 47, 334, 85, 26);
        设文字(找(panel, "自动分解标题").GetComponent<TextMeshProUGUI>(), 21,
            new Color32(223, 191, 133, 255), TextAlignmentOptions.Center);

        var 品质文字X = new[] { 197f, 298f, 399f, 500f, 601f, 702f, 803f, 904f };
        var 开关名 = new[] { "黄品自动分解", "玄品自动分解", "地品自动分解", "天品自动分解",
                             "宇品自动分解", "宙品自动分解", "洪品自动分解", "荒品自动分解" };
        var 文字名 = new[] { "黄品文字", "玄品文字", "地品文字", "天品文字",
                             "宇品文字", "宙品文字", "洪品文字", "荒品文字" };
        for (int i = 0; i < 8; i++)
        {
            摆位(找(panel, 开关名[i]), 161 + i * 101, 339, 31, 19);
            摆位(找(panel, 文字名[i]), 品质文字X[i], 334, 43, 26);
            设文字(找(panel, 文字名[i]).GetComponent<TextMeshProUGUI>(), 21,
                new Color32(228, 232, 213, 255), TextAlignmentOptions.Center);
        }

        // 物品格：8 列 × 5 行，格子 112，横向间距 2.571、纵向 13
        var 背包 = 找(panel, "背包");
        摆位(背包, 40, 374, 914, 612);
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

        // 翻页
        摆位(找(panel, "上一页"), 365, 1000, 55, 45);
        摆位(找(panel, "下一页"), 574, 1000, 55, 45);
        组件.左翻页Button = 找(panel, "上一页").GetComponent<Button>();
        组件.右翻页Button = 找(panel, "下一页").GetComponent<Button>();
        组件.上一页常态Sprite = 取图("03_按钮/上一页_55x45_0740f");
        组件.上一页禁用Sprite = 取图("03_按钮/上一页_55x45_0bad6");
        组件.下一页常态Sprite = 取图("03_按钮/下一页_55x45_87eef");
        组件.下一页禁用Sprite = 取图("03_按钮/下一页_55x45_535cb");
        换底图(panel, "上一页", 组件.上一页禁用Sprite);
        换底图(panel, "下一页", 组件.下一页常态Sprite);

        摆位(找(panel, "当前页"), 463, 1005, 22, 33);
        设文字(找(panel, "当前页").GetComponent<TextMeshProUGUI>(), 27,
            new Color32(32, 63, 56, 255), TextAlignmentOptions.Center);
        摆位(找(panel, "分页符"), 490, 1005, 14, 33);
        设文字(找(panel, "分页符").GetComponent<TextMeshProUGUI>(), 27,
            new Color32(115, 93, 49, 255), TextAlignmentOptions.Center);
        摆位(找(panel, "总页数"), 509, 1005, 22, 33);
        设文字(找(panel, "总页数").GetComponent<TextMeshProUGUI>(), 27,
            new Color32(32, 63, 56, 255), TextAlignmentOptions.Center);
    }

    static void 摆右侧(Transform panel, 法器打造panel 组件)
    {
        // 主展示区
        摆位(找(panel, "icon"), 1343, 214, 200, 181);
        摆位(找(panel, "艺术字"), 1349, 464, 66, 30);
        摆位(找(panel, "name"), 1429, 461, 108, 36);
        设文字(找(panel, "name").GetComponent<TextMeshProUGUI>(), 35, 墨色, TextAlignmentOptions.Left);

        // 数量区
        var 数量区域 = 找(panel, "数量区域");
        摆位(数量区域, 0, 0, 1920, 1080);
        摆位(找(panel, "打造数量标题"), 1118, 546, 97, 28);
        设文字(找(panel, "打造数量标题").GetComponent<TextMeshProUGUI>(), 24, 墨色, TextAlignmentOptions.Left);

        摆位(找(panel, "减少"), 1245, 541, 38, 38);
        摆位(找(panel, "增加"), 1654, 541, 38, 38);
        摆位(找(panel, "数量进度条"), 1301, 549, 335, 22);
        改图(找路径(panel, "数量区域/减少"), "03_按钮/数量加减底_38x38_d2afe");
        改图(找路径(panel, "数量区域/增加"), "03_按钮/数量加减底_38x38_d2afe");
        改图(找路径(panel, "数量区域/数量进度条/数量轨道"), "03_按钮/数量轨道_335x8_4c01b");
        改图(找路径(panel, "数量区域/数量进度条/Fill Area/Fill"), "03_按钮/数量进度_84x8_9408d");
        改图(找路径(panel, "数量区域/数量进度条/Handle Slide Area/Handle"), "03_按钮/数量滑块_16x16_dc1fb");
        摆位(找(panel, "count"), 1714, 543, 47, 34);
        设文字(找(panel, "count").GetComponent<TextMeshProUGUI>(), 28, 数值色, TextAlignmentOptions.Center);

        // 材料区
        var 材料区域 = 找(panel, "材料区域");
        摆位(材料区域, 0, 0, 1920, 1080);
        贴图("材料格框_1", 材料区域, "04_展示与状态/材料格框_110x108_6f53c", 1137, 631, 110, 108);
        贴图("材料格框_2", 材料区域, "04_展示与状态/材料格框_110x108_6f53c", 1639, 631, 110, 108);
        找(材料区域, "材料格框_1").SetAsFirstSibling();
        找(材料区域, "材料格框_1").SetSiblingIndex(0);
        找(材料区域, "材料格框_2").SetSiblingIndex(1);

        摆位(找(panel, "材料1icon"), 1150, 641, 84, 82);
        摆位(找(panel, "材料2icon"), 1652, 641, 84, 82);
        摆位(找(panel, "材料1Count"), 1190, 641, 34, 23);
        设文字(找(panel, "材料1Count").GetComponent<TextMeshProUGUI>(), 19,
            new Color32(255, 232, 172, 255), TextAlignmentOptions.Right);
        摆位(找(panel, "材料2Count"), 1692, 641, 34, 23);
        设文字(找(panel, "材料2Count").GetComponent<TextMeshProUGUI>(), 19,
            new Color32(255, 232, 172, 255), TextAlignmentOptions.Right);
        摆位(找(panel, "材料提示"), 1299, 696, 287, 27);
        设文字(找(panel, "材料提示").GetComponent<TextMeshProUGUI>(), 22,
            new Color32(69, 88, 75, 255), TextAlignmentOptions.Center);

        // 打造队列
        摆位(找(panel, "打造队列标题"), 1055, 774, 96, 29);
        设文字(找(panel, "打造队列标题").GetComponent<TextMeshProUGUI>(), 24, 墨色, TextAlignmentOptions.Left);
        摆位(找(panel, "打造队列提示"), 1651, 777, 180, 23);
        设文字(找(panel, "打造队列提示").GetComponent<TextMeshProUGUI>(), 20,
            new Color32(69, 88, 75, 255), TextAlignmentOptions.Right);
        摆位(找(panel, "打造队列滚动区"), 1055, 814, 578, 67);

        // 主操作按钮
        var 打造按钮 = 找(panel, "打造按钮");
        摆位(打造按钮, 1309, 963, 268, 66);
        摆位(找路径(打造按钮, "背景"), -7, -4, 282, 80);
        改图(找路径(打造按钮, "背景"), "03_按钮/主操作_常态_282x80_f05ff");
        设文字(找路径(打造按钮, "文字").GetComponent<TextMeshProUGUI>(), 29,
            new Color32(255, 246, 220, 255), TextAlignmentOptions.Center);
    }

    static void 排层级(Transform panel)
    {
        for (int i = 0; i < 层序.Length; i++)
        {
            var t = panel.Find(层序[i]);
            if (t == null) { Debug.LogWarning("层级顺序里缺少节点：" + 层序[i]); continue; }
            t.SetSiblingIndex(i);
        }
    }

    #endregion

    #region 预览

    [MenuItem("工具/预览法器打造panel")]
    public static void 预览()
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(界面路径);
        if (prefab == null) { Debug.LogError("找不到 " + 界面路径); return; }

        var 场景 = UnityEditor.SceneManagement.EditorSceneManager.NewScene(
            UnityEditor.SceneManagement.NewSceneSetup.EmptyScene,
            UnityEditor.SceneManagement.NewSceneMode.Additive);

        var camGo = new GameObject("预览相机");
        var cam = camGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 540f;
        cam.nearClipPlane = 0.3f;
        cam.farClipPlane = 2000f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.06f, 0.09f, 0.08f, 1f);
        cam.transform.position = new Vector3(0, 0, -100);

        var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        UnityEditor.SceneManagement.EditorSceneManager.MoveGameObjectToScene(camGo, 场景);
        UnityEditor.SceneManagement.EditorSceneManager.MoveGameObjectToScene(inst, 场景);

        var canvas = inst.transform.Find("Canvas").GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = cam;
        canvas.planeDistance = 100;

        foreach (Transform child in canvas.transform)
        {
            child.gameObject.SetActive(child.name == "法器打造panel");
        }

        var panel = canvas.transform.Find("法器打造panel");
        填预览(panel);

        Canvas.ForceUpdateCanvases();
        foreach (var g in panel.GetComponentsInChildren<GridLayoutGroup>(true))
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)g.transform);
        }

        var rt = new RenderTexture(1920, 1080, 0, RenderTextureFormat.ARGB32);
        cam.targetTexture = rt;
        cam.Render();

        var 旧 = RenderTexture.active;
        RenderTexture.active = rt;
        var tex = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0);
        tex.Apply();
        RenderTexture.active = 旧;
        File.WriteAllBytes(预览图片, tex.EncodeToPNG());

        cam.targetTexture = null;
        Object.DestroyImmediate(tex);
        rt.Release();
        Object.DestroyImmediate(rt);

        UnityEditor.SceneManagement.EditorSceneManager.CloseScene(场景, true);
        Debug.Log("法器打造panel预览已生成：" + 预览图片);
    }

    static void 填预览(Transform panel)
    {
        var 组件 = panel.GetComponent<法器打造panel>();
        var 格子 = AssetDatabase.LoadAssetAtPath<GameObject>(预制体目录 + 格子预制体名 + ".prefab");
        var 队列格 = AssetDatabase.LoadAssetAtPath<GameObject>(预制体目录 + "打造item.prefab");

        var 背包 = 找(panel, "背包");
        var 武器图集 = Resources.LoadAll<Sprite>("Sprite/法器/战士武器");
        for (int i = 0; i < 40; i++)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(格子, 背包);
            var item = go.GetComponent<法器打造item>();
            item.法器Type = 法器Type.战士武器;
            item.阶数 = 16 - i % 8;
            item.SetItem();
            if (item.icon.sprite == null && 武器图集.Length > 0)
                item.icon.sprite = 武器图集[Mathf.Clamp(item.阶数 - 1, 0, 武器图集.Length - 1)];
            // 预览时按美术图给出有库存的表现
            item.count.text = (999 - i * 23).ToString();
            item.mask.gameObject.SetActive(false);
            item.gou.SetActive(i == 3);
        }

        var 区域 = 找(panel, "打造区域");
        for (int i = 0; i < 3; i++)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(队列格, 区域);
            var item = go.GetComponent<打造item>();
            item.count = 565 + i * 300;
            item.SetItem();
        }

        // 面板 OnEnable 会按“未选中”隐藏右栏，预览时统一打开
        HeroWindowController.S.法器打造法器类型 = 法器类型.武器;
        HeroWindowController.S.法器打造法器Type = 法器Type.射手武器;
        HeroWindowController.S.法器打造法器阶数 = 9;
        foreach (var 路径 in new[]
                 {
                     "icon", "艺术字", "艺术字/品质Name", "name",
                     "数量区域", "数量区域/count", "数量区域/数量进度条",
                     "材料区域", "材料区域/材料1icon", "材料区域/材料2icon",
                     "材料区域/材料1Count", "材料区域/材料2Count",
                 })
        {
            var t = 找路径(panel, 路径);
            if (t != null) t.gameObject.SetActive(true);
        }

        // 右侧展示一个已选中的法器
        var 图标 = 找路径(panel, "icon").GetComponent<Image>();
        var 名称 = 找路径(panel, "name").GetComponent<TextMeshProUGUI>();
        var 品质 = 找路径(panel, "艺术字/品质Name").GetComponent<TextMeshProUGUI>();
        var 材料1 = 找路径(panel, "材料区域/材料1icon").GetComponent<Image>();
        var 材料2 = 找路径(panel, "材料区域/材料2icon").GetComponent<Image>();
        图标.sprite = ResourcesConfig.Get法器Sprite(法器Type.射手武器, 9);
        if (图标.sprite == null)
        {
            var 主图集 = Resources.LoadAll<Sprite>("Sprite/法器/射手武器");
            if (主图集.Length > 8) 图标.sprite = 主图集[8];
        }
        名称.text = 法器Config.Get多语言法器Name(法器Type.射手武器, 9);
        品质.text = "宇品";
        var 材料 = 法器Config.Get打造法器材料(法器Type.射手武器, 9);
        材料1.sprite = ResourcesConfig.GetPropSprite(材料[0]);
        材料2.sprite = ResourcesConfig.GetPropSprite(材料[1]);
        if (材料1.sprite == null || 材料2.sprite == null)
        {
            var 材料图集 = Resources.LoadAll<Sprite>("Sprite/法器材料/法器材料");
            if (材料图集.Length > 0)
            {
                材料1.sprite = 材料图集[0];
                材料2.sprite = 材料图集[Mathf.Min(1, 材料图集.Length - 1)];
            }
        }
        找路径(panel, "材料区域/材料1Count").GetComponent<TextMeshProUGUI>().text = "999";
        找路径(panel, "材料区域/材料2Count").GetComponent<TextMeshProUGUI>().text = "999";
        找路径(panel, "数量区域/count").GetComponent<TextMeshProUGUI>().text = "239";
        找路径(panel, "艺术字").GetComponent<Image>().sprite =
            AssetDatabase.LoadAssetAtPath<Sprite>(素材目录 + "04_展示与状态/物品标牌_宇品_66x30_422d1.png");
        组件.数量进度条.maxValue = 999;
        组件.数量进度条.value = 239;
    }

    #endregion
}
