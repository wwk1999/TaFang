using Config;
using UnityEngine;

/// <summary>
/// 关卡弹窗新美术（青绿 V03）的物品格与控件切图。
/// 只给主线关卡/洞天秘境等关卡弹窗用，不改动 ResourcesConfig 里的旧格子图集。
/// </summary>
public static class 关卡新图
{
    const string 根 = "Sprite/关卡新/";

    /// <summary>八品方格底（含品质边），索引按 黄玄地天宇宙洪荒。</summary>
    public static Sprite 方格底(QualityType 品质) => 取("八品/" + 品质名(品质) + "/方格底");

    /// <summary>八品品质短签（掉宝概率弹窗每行的品质签）。</summary>
    public static Sprite 品质短签(QualityType 品质) => 取("八品/" + 品质名(品质) + "/品质短签");

    /// <summary>空槽：浅色格子 + 中间加号。</summary>
    public static Sprite 空槽82 => 取("控件/空槽_82x82");

    public static Sprite 方格名称底79x30 => 取("控件/方格名称底_79x30");

    public static Sprite 方格名称底91x34 => 取("控件/方格名称底_91x34");

    /// <summary>空槽 90×90（洞天秘境/通天塔的丹药、派遣格）。</summary>
    public static Sprite 空槽90 => 取("控件/空槽_90x90");

    /// <summary>列表行三态：常态（深绿）/选中（金底）/禁用（灰）。</summary>
    public static Sprite 列表常态 => 取("控件/列表_常态_336x84");
    public static Sprite 列表选中 => 取("控件/列表_选中_336x84");
    public static Sprite 列表禁用 => 取("控件/列表_禁用_336x84");

    /// <summary>三十三重天的楼层格三态：常态/当前选中/未解锁。</summary>
    public static Sprite 楼层常态 => 取("控件/楼层格_常态");
    public static Sprite 楼层选中 => 取("控件/楼层格_选中");
    public static Sprite 楼层禁用 => 取("控件/楼层格_禁用");

    /// <summary>洞天秘境第 index 个境界（从 1 起）的圆景：秘境一~七、金仙境。</summary>
    public static Sprite 秘境圆景(int 境界序号) => 取("圆景/" + 圆景文件(境界序号));

    /// <summary>通天塔圆景：不论多少层都只用这一张（圆景/07_通天塔）。</summary>
    public static Sprite 通天塔圆景 => 取("圆景/07_通天塔");

    /// <summary>符文之地弹窗圆景：关卡图集第 12 张。</summary>
    public static Sprite 符文之地圆景 => 关卡图(11);

    /// <summary>三十三重天弹窗圆景：关卡图集第 13 张，所有天层共用。</summary>
    public static Sprite 三十三重天圆景 => 关卡图(12);

    /// <summary>远古遗迹弹窗圆景：关卡图集第 14 张。</summary>
    public static Sprite 远古遗迹圆景 => 关卡图(13);

    /// <summary>世界树弹窗中部圆景：关卡图集第 15 张（世界树）。</summary>
    public static Sprite 世界树圆景 => 关卡图(14);

    /// <summary>九幽血海弹窗中部圆景：关卡图集第 16 张（九幽血海）。</summary>
    public static Sprite 九幽血海圆景 => 关卡图(15);

    /// <summary>主线关卡弹窗圆景：傲来国起按美术「关卡」图集顺序，前四关沿用旧地图图。</summary>
    public static Sprite 主线关卡圆景(主线关卡Type 类型)
    {
        int i = System.Array.IndexOf(主线关卡顺序, 类型);
        return i < 0 ? null : 关卡图(i);
    }

    /// <summary>东胜神洲前四关与天庭各关的圆景单图：圆景/01_花果山~14_昊天殿。兜率宫美术没出图，返回 null 交旧图兜底。</summary>
    public static Sprite 单图圆景(主线关卡Type 类型)
    {
        string 文件;
        switch (类型)
        {
            case 主线关卡Type.花果山: 文件 = "01_花果山"; break;
            case 主线关卡Type.水帘洞: 文件 = "02_水帘洞"; break;
            case 主线关卡Type.蓬莱仙岛: 文件 = "03_蓬莱仙岛"; break;
            case 主线关卡Type.五行山: 文件 = "04_五行山"; break;
            case 主线关卡Type.南天门: 文件 = "08_南天门"; break;
            case 主线关卡Type.瑶池仙境: 文件 = "09_瑶池仙境"; break;
            case 主线关卡Type.斩妖台: 文件 = "10_斩妖台"; break;
            case 主线关卡Type.御马监: 文件 = "11_御马监"; break;
            case 主线关卡Type.蟠桃园: 文件 = "12_蟠桃园"; break;
            case 主线关卡Type.紫微宫: 文件 = "13_紫微宫"; break;
            case 主线关卡Type.昊天殿: 文件 = "14_昊天殿"; break;
            default: return null;
        }
        return 取("圆景/" + 文件);
    }

    /// <summary>关卡弹窗取图顺序：图集（傲来国…) → 圆景单图（花果山/天庭） → 旧地图图兜底。</summary>
    public static Sprite 主线关卡弹窗圆景(主线关卡Type 类型) => 主线关卡圆景(类型) ?? 单图圆景(类型);

    // 图集「关卡_0~关卡_15」的顺序：傲来国、高老庄、女儿国、小雷音寺、平顶山、火焰山、芭蕉洞、流沙河、
    // 狮驼岭、东海龙宫、冥府、符文之地、三十三重天、远古遗迹、世界树、九幽血海
    static readonly 主线关卡Type[] 主线关卡顺序 =
    {
        主线关卡Type.傲来国, 主线关卡Type.高老庄, 主线关卡Type.女儿国, 主线关卡Type.小雷音寺,
        主线关卡Type.平顶山, 主线关卡Type.火焰山, 主线关卡Type.芭蕉洞, 主线关卡Type.流沙河,
        主线关卡Type.狮驼岭, 主线关卡Type.东海龙宫, 主线关卡Type.冥府,
    };

    const string 关卡图集路径 = "Sprite/关卡新/圆景/关卡";

    static Sprite[] 关卡图集;

    /// <summary>关卡图集 关卡_0~关卡_15：傲来国、高老庄…世界树、九幽血海。</summary>
    public static Sprite 关卡图(int 序号)
    {
        if (关卡图集 == null) 关卡图集 = Resources.LoadAll<Sprite>(关卡图集路径);
        string 名 = "关卡_" + 序号;
        foreach (var s in 关卡图集)
        {
            if (s != null && s.name == 名) return s;
        }
        Debug.LogWarning("缺少关卡图集切图：" + 关卡图集路径 + "/" + 名);
        return null;
    }

    static readonly string[] 秘境文件 =
    {
        "15_秘境一", "16_秘境二", "17_秘境三", "18_金仙境", "19_秘境五", "20_秘境六", "21_秘境七",
    };

    static string 圆景文件(int 境界序号)
    {
        int i = Mathf.Clamp(境界序号 - 1, 0, 秘境文件.Length - 1);
        return 秘境文件[i];
    }

    static Sprite 取(string 名)
    {
        var s = Resources.Load<Sprite>(根 + 名);
        if (s == null) Debug.LogWarning("缺少切图：" + 根 + 名);
        return s;
    }

    static string 品质名(QualityType 品质)
    {
        switch (品质)
        {
            case QualityType.黄品: return "黄品";
            case QualityType.玄品: return "玄品";
            case QualityType.地品: return "地品";
            case QualityType.天品: return "天品";
            case QualityType.宇品: return "宇品";
            case QualityType.宙品: return "宙品";
            case QualityType.洪品: return "洪品";
            case QualityType.荒品: return "荒品";
            default: return "黄品";
        }
    }
}
