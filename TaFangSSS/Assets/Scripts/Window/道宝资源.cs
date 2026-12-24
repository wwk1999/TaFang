using Config;
using UnityEngine;

/// <summary>道宝界面新美术资源：八品通用品质框、品质标签。</summary>
public static class 道宝资源
{
    static readonly string[] 品质名 = { "", "1_黄品", "2_玄品", "3_地品", "4_天品", "5_宇品", "6_宙品", "7_洪品", "8_荒品" };
    static readonly Sprite[] 品质框缓存 = new Sprite[9];
    static readonly Sprite[] 品质标签缓存 = new Sprite[9];

    /// <summary>八品通用品质框（512x512，按格位尺寸等比缩放）。</summary>
    public static Sprite 品质框(QualityType 品质)
    {
        int i = 越界修正(品质);
        if (品质框缓存[i] == null)
        {
            品质框缓存[i] = Resources.Load<Sprite>("Sprite/道宝新/品质框/" + 品质名[i]);
        }
        return 品质框缓存[i];
    }

    /// <summary>品质标签底：新稿只提供荒/洪/宙三档，其余沿用旧标签。</summary>
    public static Sprite 品质标签(QualityType 品质)
    {
        int i = 越界修正(品质);
        if (品质标签缓存[i] == null)
        {
            品质标签缓存[i] = 品质 switch
            {
                QualityType.荒品 => Resources.Load<Sprite>("Sprite/道宝新/V05_0012_品质标签_荒品_60x30"),
                QualityType.洪品 => Resources.Load<Sprite>("Sprite/道宝新/V05_0108_品质标签_洪品_50x26"),
                QualityType.宙品 => Resources.Load<Sprite>("Sprite/道宝新/V05_0095_品质标签_宙品_50x26"),
                QualityType.黄品 => ResourcesConfig.品质标签白,
                QualityType.玄品 => ResourcesConfig.品质标签绿,
                QualityType.地品 => ResourcesConfig.品质标签蓝,
                QualityType.天品 => ResourcesConfig.品质标签紫,
                QualityType.宇品 => ResourcesConfig.品质标签橙,
                _ => ResourcesConfig.品质标签彩,
            };
        }
        return 品质标签缓存[i];
    }

    /// <summary>品质名的多语言 Key：79 黄品 … 86 荒品。</summary>
    public static int 品质Key(QualityType 品质)
    {
        return 78 + 越界修正(品质);
    }

    static int 越界修正(QualityType 品质)
    {
        int i = (int)品质;
        if (i < 1 || i > 8) i = 1;
        return i;
    }
}
