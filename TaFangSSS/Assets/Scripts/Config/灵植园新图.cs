using Config;
using UnityEngine;

/// <summary>
/// 灵植园新美术（V25 水墨）的物品格与控件切图。
/// 只给灵植园弹窗用，不改动 ResourcesConfig.Get灵植背包格子（灵矿场/赌坊等旧界面还在用）。
/// </summary>
public static class 灵植园新图
{
    const string 根 = "Sprite/灵植园新/";

    public static Sprite 品质底格(QualityType 品质) => 取("物品格/" + 品质名(品质) + "_品质底格");
    public static Sprite 品级签(QualityType 品质) => 取("物品格/" + 品质名(品质) + "_品级签");

    /// <summary>品级签上的单字：宙 / 宇 / 天 …</summary>
    public static string 品级字(QualityType 品质)
    {
        if (品质 == QualityType.None) return "";
        string 名 = PropConfig.QualityNameDic.TryGetValue(品质, out string s) ? s : 品质.ToString();
        return string.IsNullOrEmpty(名) ? "" : 名.Substring(0, 1);
    }

    public static Sprite 物品选中框 => 取("物品格/物品选中框");
    public static Sprite 物品悬停框 => 取("物品格/物品悬停框");
    public static Sprite 选中角标 => 取("物品格/选中角标");
    public static Sprite 变异签 => 取("物品格/变异签");
    public static Sprite 价格底 => 取("物品格/价格底");

    public static Sprite 已选方框 => 取("按钮/已选方框");
    public static Sprite 未选方框 => 取("按钮/未选方框");
    public static Sprite 激活页签 => 取("按钮/激活页签");
    public static Sprite 灵植选项选中底 => 取("按钮/选中灵植选项");
    public static Sprite 灵植选项默认底 => 取("按钮/默认灵植选项");
    public static Sprite 品级高亮 => 取("按钮/品级高亮");

    public static Sprite 青石 => 取("控件/青石");

    static Sprite 取(string 名)
    {
        var s = Resources.Load<Sprite>(根 + 名);
        if (s == null) Debug.LogWarning("缺少切图：" + 根 + 名);
        return s;
    }

    /// <summary>洪品/荒品等新稿没出的品质，统一回退到宙品。</summary>
    static string 品质名(QualityType 品质)
    {
        switch (品质)
        {
            case QualityType.黄品: return "黄品";
            case QualityType.玄品: return "玄品";
            case QualityType.地品: return "地品";
            case QualityType.天品: return "天品";
            case QualityType.宇品: return "宇品";
            default: return "宙品";
        }
    }
}
