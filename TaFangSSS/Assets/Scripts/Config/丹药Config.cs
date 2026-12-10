using System;
using System.Collections.Generic;
using Config;

public enum 丹药类型
{
    None,
    战斗丹药,
    辅助丹药,
    根基丹药,
    造化丹药,
}

public class 英雄根基丹药属性
{
    public float 火焰伤害;
    public float 冰霜伤害;
    public float 雷电伤害;
    public float 黑暗伤害;
    public float 物理伤害;
    public float 最终伤害;
    public float 暴击伤害;

    // 英雄根基丹药属性 * float
    public static 英雄根基丹药属性 operator *(英雄根基丹药属性 a, float scalar)
    {
        if (a == null) return null;

        return new 英雄根基丹药属性
        {
            火焰伤害 = a.火焰伤害 * scalar,
            冰霜伤害 = a.冰霜伤害 * scalar,
            雷电伤害 = a.雷电伤害 * scalar,
            黑暗伤害 = a.黑暗伤害 * scalar,
            物理伤害 = a.物理伤害 * scalar,
            最终伤害 = a.最终伤害 * scalar,
            暴击伤害 = a.暴击伤害 * scalar
        };
    }

    // float * 英雄根基丹药属性
    public static 英雄根基丹药属性 operator *(float scalar, 英雄根基丹药属性 a)
    {
        return a * scalar;
    }
}
public class 丹药属性
{
    public float 火焰伤害;
    public float 冰霜伤害;
    public float 雷电伤害;
    public float 黑暗伤害;
    public float 物理伤害;
    public float 战士伤害;
    public float 法师伤害;
    public float 射手伤害;
    public float 控制伤害;
    public float 辅助伤害;
    public float 最终伤害;
    public float 修炼速度;
    public float 掉宝率;
    public float 英雄暴击伤害;
    public float 加跟脚;
    public float 英雄火焰伤害;
    public float 英雄冰霜伤害;
    public float 英雄雷电伤害;
    public float 英雄黑暗伤害;
    public float 英雄物理伤害;
    public float 英雄最终伤害;

    // 加法重载（两个丹药属性相加）
    public static 丹药属性 operator +(丹药属性 a, 丹药属性 b)
    {
        if (a == null) return b;
        if (b == null) return a;

        return new 丹药属性
        {
            火焰伤害 = a.火焰伤害 + b.火焰伤害,
            冰霜伤害 = a.冰霜伤害 + b.冰霜伤害,
            雷电伤害 = a.雷电伤害 + b.雷电伤害,
            黑暗伤害 = a.黑暗伤害 + b.黑暗伤害,
            物理伤害 = a.物理伤害 + b.物理伤害,
            战士伤害 = a.战士伤害 + b.战士伤害,
            法师伤害 = a.法师伤害 + b.法师伤害,
            射手伤害 = a.射手伤害 + b.射手伤害,
            控制伤害 = a.控制伤害 + b.控制伤害,
            辅助伤害 = a.辅助伤害 + b.辅助伤害,
            最终伤害 = a.最终伤害 + b.最终伤害,
            修炼速度 = a.修炼速度 + b.修炼速度,
            掉宝率 = a.掉宝率 + b.掉宝率,
            英雄暴击伤害 = a.英雄暴击伤害 + b.英雄暴击伤害,
            加跟脚 = a.加跟脚 + b.加跟脚,
            英雄火焰伤害 = a.英雄火焰伤害 + b.英雄火焰伤害,
            英雄冰霜伤害 = a.英雄冰霜伤害 + b.英雄冰霜伤害,
            英雄雷电伤害 = a.英雄雷电伤害 + b.英雄雷电伤害,
            英雄黑暗伤害 = a.英雄黑暗伤害 + b.英雄黑暗伤害,
            英雄物理伤害 = a.英雄物理伤害 + b.英雄物理伤害,
            英雄最终伤害 = a.英雄最终伤害 + b.英雄最终伤害
        };
    }

    // 丹药属性 * float
    public static 丹药属性 operator *(丹药属性 a, float scalar)
    {
        if (a == null) return null;

        return new 丹药属性
        {
            火焰伤害 = a.火焰伤害 * scalar,
            冰霜伤害 = a.冰霜伤害 * scalar,
            雷电伤害 = a.雷电伤害 * scalar,
            黑暗伤害 = a.黑暗伤害 * scalar,
            物理伤害 = a.物理伤害 * scalar,
            战士伤害 = a.战士伤害 * scalar,
            法师伤害 = a.法师伤害 * scalar,
            射手伤害 = a.射手伤害 * scalar,
            控制伤害 = a.控制伤害 * scalar,
            辅助伤害 = a.辅助伤害 * scalar,
            最终伤害 = a.最终伤害 * scalar,
            修炼速度 = a.修炼速度 * scalar,
            掉宝率 = a.掉宝率 * scalar,
            英雄暴击伤害 = a.英雄暴击伤害 * scalar,
            加跟脚 = a.加跟脚 * scalar,
            英雄火焰伤害 = a.英雄火焰伤害 * scalar,
            英雄冰霜伤害 = a.英雄冰霜伤害 * scalar,
            英雄雷电伤害 = a.英雄雷电伤害 * scalar,
            英雄黑暗伤害 = a.英雄黑暗伤害 * scalar,
            英雄物理伤害 = a.英雄物理伤害 * scalar,
            英雄最终伤害 = a.英雄最终伤害 * scalar
        };
    }

    // float * 丹药属性
    public static 丹药属性 operator *(float scalar, 丹药属性 a)
    {
        return a * scalar;
    }
}
public class 丹药炼制Item
{
    public 丹药Type 丹药Type;
    public int 阶数;
    public int count;
    public float 进度;
}
public enum 丹药Type
{
    None,
    火焰伤害,
    冰霜伤害,
    雷电伤害,
    黑暗伤害,
    物理伤害,
    战士伤害,
    法师伤害,
    射手伤害,
    控制伤害,
    最终伤害,
    修炼速度,
    掉宝率,
    英雄暴击伤害,
    加跟脚,//轮回后不重置
    英雄火焰伤害,
    英雄冰霜伤害,
    英雄雷电伤害,
    英雄黑暗伤害,
    英雄物理伤害,
    英雄最终伤害,
}

public class 灵药
{
    public 灵药Type 灵药Type = 灵药Type.None;
    public QualityType QualityType = QualityType.None;

    public override bool Equals(object obj)
    {
        if (obj == null || GetType() != obj.GetType())
            return false;

        灵药 other = (灵药)obj;
        return 灵药Type == other.灵药Type && QualityType == other.QualityType;
    }

    public override int GetHashCode()
    {
        int hash = 17;
        hash = hash * 31 + 灵药Type.GetHashCode();
        hash = hash * 31 + QualityType.GetHashCode();
        return hash;
    }
}

public class 丹药
{
    public 丹药Type 丹药Type = 丹药Type.None;
    public QualityType QualityType = QualityType.None;
    public int 阶段 = 1;

    public override bool Equals(object obj)
    {
        if (obj == null || GetType() != obj.GetType())
            return false;

        丹药 other = (丹药)obj;
        return 丹药Type == other.丹药Type && QualityType == other.QualityType && 阶段 == other.阶段;
    }

    public override int GetHashCode()
    {
        int hash = 17;
        hash = hash * 31 + 丹药Type.GetHashCode();
        hash = hash * 31 + QualityType.GetHashCode();
        hash = hash * 31 + 阶段.GetHashCode();
        return hash;
    }
}

public enum 灵药Type
{
    None,
    金银花蕊,
    马兜铃果,
    四叶参根,
    千年雪莲,
    回春草,
    补血花,
    龙纹草,
    九曲黄泉草,
    千幻蝶恋花,
    聚灵凝神叶
}

public class 丹药Config
{

    public static string Get阶数string(int 阶数)
    {
        switch (阶数)
        {
            case 1:
                return "一阶";
            case 2:
                return "二阶";
            case 3:
                return "三阶";
            case 4:
                return "四阶";
            case 5:
                return "五阶";
            case 6:
                return "六阶";
            case 7:
                return "七阶";
            case 8:
                return "八阶";
            case 9:
                return "九阶";
            case 10:
                return "十阶";
            case 11:
                return "十一阶";
            case 12:
                return "十二阶";
            case 13:
                return "十三阶";
            case 14:
                return "十四阶";
            case 15:
                return "十五阶";
            case 16:
                return "十六阶";
            default:
                return string.Empty; // 或者 throw new ArgumentOutOfRangeException(nameof(阶数));
        }
    }
    public static float 丹药阶数倍数=2;
    /// <summary>每品质每阶数独立计数（各5次上限），数值按阶段翻倍</summary>
    public static 英雄根基丹药属性 Get英雄根基丹药属性(HeroType heroType)
    {
        英雄根基丹药属性 英雄根基丹药属性 = new 英雄根基丹药属性();
        for (int i = 1; i <= 8; i++)
        {
            var quality = (QualityType)i;
            for (int 阶段 = 1; 阶段 <= PlayerData.Get丹药最高阶段(quality); 阶段++)
            {
                英雄根基丹药属性.冰霜伤害 += PlayerData.S.Get英雄根基丹药服用(heroType, 丹药Type.英雄冰霜伤害, quality, 阶段) * Get丹药值(丹药Type.英雄冰霜伤害, quality, 阶段);
                英雄根基丹药属性.火焰伤害 += PlayerData.S.Get英雄根基丹药服用(heroType, 丹药Type.英雄火焰伤害, quality, 阶段) * Get丹药值(丹药Type.英雄火焰伤害, quality, 阶段);
                英雄根基丹药属性.雷电伤害 += PlayerData.S.Get英雄根基丹药服用(heroType, 丹药Type.英雄雷电伤害, quality, 阶段) * Get丹药值(丹药Type.英雄雷电伤害, quality, 阶段);
                英雄根基丹药属性.物理伤害 += PlayerData.S.Get英雄根基丹药服用(heroType, 丹药Type.英雄物理伤害, quality, 阶段) * Get丹药值(丹药Type.英雄物理伤害, quality, 阶段);
                英雄根基丹药属性.黑暗伤害 += PlayerData.S.Get英雄根基丹药服用(heroType, 丹药Type.英雄黑暗伤害, quality, 阶段) * Get丹药值(丹药Type.英雄黑暗伤害, quality, 阶段);
                英雄根基丹药属性.最终伤害 += PlayerData.S.Get英雄根基丹药服用(heroType, 丹药Type.英雄最终伤害, quality, 阶段) * Get丹药值(丹药Type.英雄最终伤害, quality, 阶段);
                英雄根基丹药属性.暴击伤害 += PlayerData.S.Get英雄根基丹药服用(heroType, 丹药Type.英雄暴击伤害, quality, 阶段) * Get丹药值(丹药Type.英雄暴击伤害, quality, 阶段);
            }
        }

        return 英雄根基丹药属性*(1f+体质Config.当前体质总属性.丹药效果/100f);
    }
    public static 丹药属性 Get战斗丹药属性()
    {
        丹药属性 丹药属性 = new 丹药属性();
        if (PlayerData.S.战斗选择丹药Dic[1].丹药Type != 丹药Type.None)
        {
            丹药属性 丹药属性1 = Get丹药属性(PlayerData.S.战斗选择丹药Dic[1].丹药Type, PlayerData.S.战斗选择丹药Dic[1].QualityType, PlayerData.S.战斗选择丹药Dic[1].阶段);
            丹药属性 +=丹药属性1;
        }
        if (PlayerData.S.战斗选择丹药Dic[2].丹药Type != 丹药Type.None)
        {
            丹药属性 丹药属性2 = Get丹药属性(PlayerData.S.战斗选择丹药Dic[2].丹药Type, PlayerData.S.战斗选择丹药Dic[2].QualityType, PlayerData.S.战斗选择丹药Dic[2].阶段);
            丹药属性 += 丹药属性2;
        }
        if (PlayerData.S.战斗选择丹药Dic[3].丹药Type != 丹药Type.None)
        {
            丹药属性 丹药属性3 = Get丹药属性(PlayerData.S.战斗选择丹药Dic[3].丹药Type, PlayerData.S.战斗选择丹药Dic[3].QualityType, PlayerData.S.战斗选择丹药Dic[3].阶段);
            丹药属性 += 丹药属性3;
        }
        return 丹药属性*(1f+体质Config.当前体质总属性.丹药效果/100f);
    }
    private static readonly Dictionary<丹药类型, 语言Key> 丹药类型多语言原文 = new Dictionary<丹药类型, 语言Key>()
    {
        { 丹药类型.None, new 语言Key(){ 简体中文 = "无", 繁体中文 = "無", 英文 = "None", 日文 = "なし", 韩文 = "없음", 泰文 = "ไม่มี" } },
        { 丹药类型.战斗丹药, new 语言Key(){ 简体中文 = "战斗丹药", 繁体中文 = "戰鬥丹藥", 英文 = "Combat Pill", 日文 = "戦闘丹薬", 韩文 = "전투 단약", 泰文 = "ยาต่อสู้" } },
        { 丹药类型.辅助丹药, new 语言Key(){ 简体中文 = "辅助丹药", 繁体中文 = "輔助丹藥", 英文 = "Support Pill", 日文 = "補助丹薬", 韩文 = "지원 단약", 泰文 = "ยาสนับสนุน" } },
        { 丹药类型.根基丹药, new 语言Key(){ 简体中文 = "根基丹药", 繁体中文 = "根基丹藥", 英文 = "Foundation Pill", 日文 = "根基丹薬", 韩文 = "근기 단약", 泰文 = "ยารากฐาน" } },
        { 丹药类型.造化丹药, new 语言Key(){ 简体中文 = "造化丹药", 繁体中文 = "造化丹藥", 英文 = "Creation Pill", 日文 = "造化丹薬", 韩文 = "조화 단약", 泰文 = "ยาสรรค์สร้าง" } },
    };

    private static readonly Dictionary<语言Type, Dictionary<丹药类型, string>> 多语言丹药类型缓存
        = new Dictionary<语言Type, Dictionary<丹药类型, string>>();

    /// <summary>丹药类型名：按当前语言即时返回；简中返回原表，其他语言构建后缓存。</summary>
    public static Dictionary<丹药类型, string> 多语言丹药类型String
    {
        get
        {
            var lang = PlayerData.S.当前语言;
            if (lang == 语言Type.简体中文) return 丹药类型String;
            if (!多语言丹药类型缓存.TryGetValue(lang, out var dict))
            {
                dict = new Dictionary<丹药类型, string>();
                foreach (var kv in 丹药类型String)
                {
                    dict[kv.Key] = 丹药类型多语言原文.TryGetValue(kv.Key, out var key) ? 取多语言(key) : kv.Value;
                }
                多语言丹药类型缓存[lang] = dict;
            }
            return dict;
        }
    }

    public static Dictionary<丹药类型, string> 丹药类型String = new Dictionary<丹药类型, string>()
    {
        { 丹药类型.战斗丹药, "战斗丹药" },
        { 丹药类型.根基丹药, "根基丹药" },
        { 丹药类型.造化丹药, "造化丹药" },
        { 丹药类型.辅助丹药, "辅助丹药" },
    };
    public static Dictionary<丹药类型, Dictionary<int, long>> 炼丹经验Dic = new Dictionary<丹药类型, Dictionary<int, long>>
    {
        { 丹药类型.战斗丹药, new Dictionary<int, long>
            { {1,30},{2,60},{3,120},{4,240},{5,500},{6,1000},{7,2000},{8,4000},{9,8000},} },
        { 丹药类型.辅助丹药, new Dictionary<int, long>
            { {1,50},{2,100},{3,200},{4,400},{5,800},{6,1500},{7,3000},{8,6000},{9,12000},} },
        { 丹药类型.根基丹药, new Dictionary<int, long>
            { {1,100},{2,200},{3,400},{4,800},{5,1500},{6,3000},{7,6000},{8,12000},{9,25000},} },
        { 丹药类型.造化丹药, new Dictionary<int, long>
            { {1,300},{2,600},{3,1200},{4,2400},{5,5000},{6,10000},{7,20000},{8,40000},{9,80000}, } },
    };

    public static float Get炼丹经验(int 等级)
    {
        if (等级 <= 100)
        {
            return 炼丹等级经验Dic[等级];
        }
        else
        {
            return 2000000000;
        }
    }
    public static Dictionary<float, float> 炼丹等级经验Dic = new Dictionary<float, float>()
{
    // 1-10级：每级+100
    {1,100}, {2,200}, {3,300}, {4,400}, {5,500}, {6,600}, {7,700}, {8,800}, {9,900}, {10,1000},

    // 11-20级：每级+300
    {11,1500}, {12,2000}, {13,2500}, {14,3000}, {15,3500}, {16,4000}, {17,4500}, {18,5000}, {19,5500}, {20,6000},

    // 21-30级：每级+1000
    {21,8000}, {22,10000}, {23,12000}, {24,14000}, {25,16000}, {26,18000}, {27,20000}, {28,22000}, {29,24000}, {30,26000},

    // 31-40级：每级+3000
    {31,30000}, {32,35000}, {33,40000}, {34,45000}, {35,50000}, {36,55000}, {37,60000}, {38,65000}, {39,70000}, {40,75000},

    // 41-50级：每级+10000
    {41,100000}, {42,120000}, {43,140000}, {44,160000}, {45,180000}, {46,200000}, {47,220000}, {48,240000}, {49,260000}, {50,280000},

    // 51-60级：每级+30000
    {51,350000}, {52,400000}, {53,450000}, {54,500000}, {55,550000}, {56,600000}, {57,650000}, {58,700000}, {59,750000}, {60,800000},

    // 61-70级：每级+100000
    {61,1000000}, {62,1500000}, {63,2000000}, {64,2500000}, {65,3000000}, {66,3500000}, {67,4000000}, {68,4500000}, {69,5000000}, {70,5500000},

    // 71-80级：每级+300000
    {71,10000000}, {72,15000000}, {73,20000000}, {74,25000000}, {75,30000000}, {76,35000000}, {77,40000000}, {78,45000000}, {79,50000000}, {80,55000000},

    // 81-90级：每级+1000000
    {81,70000000}, {82,100000000}, {83,130000000}, {84,160000000}, {85,190000000}, {86,220000000}, {87,250000000}, {88,280000000}, {89,310000000}, {90,340000000},

    // 91-100级：每级+3000000
    {91,400000000}, {92,500000000}, {93,600000000}, {94,700000000}, {95,800000000}, {96,900000000}, {97,1000000000}, {98,1100000000}, {99,1200000000}, {100,1300000000},{101,1800000000},
    
};
    private static readonly Dictionary<灵药Type, 语言Key> 灵药名多语言原文 = new Dictionary<灵药Type, 语言Key>()
    {
        { 灵药Type.金银花蕊, new 语言Key(){ 简体中文="金银花蕊", 繁体中文="金銀花蕊", 英文="Honeysuckle Bud", 日文="金銀花蕊", 韩文="금은화술", 泰文="ดอกสายน้ำผึ้ง" } },
        { 灵药Type.马兜铃果, new 语言Key(){ 简体中文="马兜铃果", 繁体中文="馬兜鈴果", 英文="Birthwort Fruit", 日文="馬兜鈴果", 韩文="마두령과", 泰文="ผลสมุนไพรมาดู่หลิง" } },
        { 灵药Type.四叶参根, new 语言Key(){ 简体中文="四叶参根", 繁体中文="四葉參根", 英文="Four-Leaf Ginseng Root", 日文="四葉参根", 韩文="사엽삼근", 泰文="รากโสมสี่ใบ" } },
        { 灵药Type.千年雪莲, new 语言Key(){ 简体中文="千年雪莲", 繁体中文="千年雪蓮", 英文="Millennium Snow Lotus", 日文="千年雪蓮", 韩文="천년설련", 泰文="บัวหิมะพันปี" } },
        { 灵药Type.回春草, new 语言Key(){ 简体中文="回春草", 繁体中文="回春草", 英文="Rejuvenation Grass", 日文="回春草", 韩文="회춘초", 泰文="หญ้าฟื้นชีวิต" } },
        { 灵药Type.补血花, new 语言Key(){ 简体中文="补血花", 繁体中文="補血花", 英文="Blood-Nourishing Flower", 日文="補血花", 韩文="보혈화", 泰文="ดอกบำรุงเลือด" } },
        { 灵药Type.龙纹草, new 语言Key(){ 简体中文="龙纹草", 繁体中文="龍紋草", 英文="Dragon-Vein Grass", 日文="龍紋草", 韩文="용문초", 泰文="หญ้าลายมังกร" } },
        { 灵药Type.九曲黄泉草, new 语言Key(){ 简体中文="九曲黄泉草", 繁体中文="九曲黃泉草", 英文="Nine-Bend Underworld Grass", 日文="九曲黄泉草", 韩文="구곡황천초", 泰文="หญ้าดินแดนมรณะเก้าคด" } },
        { 灵药Type.千幻蝶恋花, new 语言Key(){ 简体中文="千幻蝶恋花", 繁体中文="千幻蝶戀花", 英文="Thousand-Illusion Butterfly Flower", 日文="千幻蝶恋花", 韩文="천환접련화", 泰文="ดอกผีเสื้อพันลวง" } },
        { 灵药Type.聚灵凝神叶, new 语言Key(){ 简体中文="聚灵凝神叶", 繁体中文="聚靈凝神葉", 英文="Spirit-Gathering Leaf", 日文="聚霊凝神葉", 韩文="취령응신엽", 泰文="ใบรวมวิญญาณ" } },
    };

    private static readonly Dictionary<语言Type, Dictionary<灵药Type, string>> 多语言灵药名缓存
        = new Dictionary<语言Type, Dictionary<灵药Type, string>>();

    /// <summary>灵药名：按当前语言即时返回；简中直接返回原表，其他语言构建后缓存。</summary>
    public static Dictionary<灵药Type, string> 多语言灵药名Dic
    {
        get
        {
            var lang = PlayerData.S.当前语言;
            if (lang == 语言Type.简体中文) return 灵药名Dic;
            if (!多语言灵药名缓存.TryGetValue(lang, out var dict))
            {
                dict = new Dictionary<灵药Type, string>();
                foreach (var kv in 灵药名Dic)
                    dict[kv.Key] = 灵药名多语言原文.TryGetValue(kv.Key, out var key) ? 取多语言(key) : kv.Value;
                多语言灵药名缓存[lang] = dict;
            }
            return dict;
        }
    }

    public static Dictionary<灵药Type, string> 灵药名Dic = new Dictionary<灵药Type, string>()
    {
        { 灵药Type.金银花蕊, "金银花蕊" },
        { 灵药Type.马兜铃果, "马兜铃果" },
        { 灵药Type.四叶参根, "四叶参根" },
        { 灵药Type.千年雪莲, "千年雪莲" },
        { 灵药Type.回春草, "回春草" },
        { 灵药Type.补血花, "补血花" },
        { 灵药Type.龙纹草, "龙纹草" },
        { 灵药Type.九曲黄泉草, "九曲黄泉草" },
        { 灵药Type.千幻蝶恋花, "千幻蝶恋花" },
        { 灵药Type.聚灵凝神叶, "聚灵凝神叶" },
    };
    
    public static Dictionary<丹药Type, YuanSuType> 丹药元素类型Dic = new Dictionary<丹药Type, YuanSuType>()
    {
        { 丹药Type.火焰伤害, YuanSuType.None },
        { 丹药Type.冰霜伤害, YuanSuType.None },
        { 丹药Type.雷电伤害, YuanSuType.None },
        { 丹药Type.黑暗伤害, YuanSuType.None },
        { 丹药Type.物理伤害, YuanSuType.None },
        { 丹药Type.战士伤害, YuanSuType.None },
        { 丹药Type.法师伤害, YuanSuType.None },
        { 丹药Type.射手伤害, YuanSuType.None },
        { 丹药Type.控制伤害, YuanSuType.None },
        { 丹药Type.最终伤害, YuanSuType.None},
        { 丹药Type.修炼速度, YuanSuType.None },
        { 丹药Type.掉宝率, YuanSuType.None },
        { 丹药Type.英雄暴击伤害, YuanSuType.None },
        { 丹药Type.加跟脚, YuanSuType.None },
        { 丹药Type.英雄火焰伤害, YuanSuType.火 },
        { 丹药Type.英雄冰霜伤害, YuanSuType.冰 },
        { 丹药Type.英雄雷电伤害, YuanSuType.电 },
        { 丹药Type.英雄黑暗伤害, YuanSuType.黑暗 },
        { 丹药Type.英雄物理伤害, YuanSuType.物理 },
        { 丹药Type.英雄最终伤害, YuanSuType.None },
    };

    public static Dictionary<丹药Type, 丹药类型> 丹药类型Dic = new Dictionary<丹药Type, 丹药类型>()
    {
        { 丹药Type.火焰伤害, 丹药类型.战斗丹药 },
        { 丹药Type.冰霜伤害, 丹药类型.战斗丹药 },
        { 丹药Type.雷电伤害, 丹药类型.战斗丹药 },
        { 丹药Type.黑暗伤害, 丹药类型.战斗丹药 },
        { 丹药Type.物理伤害, 丹药类型.战斗丹药 },
        { 丹药Type.战士伤害, 丹药类型.战斗丹药 },
        { 丹药Type.法师伤害, 丹药类型.战斗丹药 },
        { 丹药Type.射手伤害, 丹药类型.战斗丹药 },
        { 丹药Type.控制伤害, 丹药类型.战斗丹药 },
        { 丹药Type.最终伤害, 丹药类型.战斗丹药 },
        { 丹药Type.修炼速度, 丹药类型.辅助丹药 },
        { 丹药Type.掉宝率, 丹药类型.辅助丹药 },
        { 丹药Type.英雄暴击伤害, 丹药类型.根基丹药 },
        { 丹药Type.加跟脚, 丹药类型.造化丹药 },
        { 丹药Type.英雄火焰伤害, 丹药类型.根基丹药 },
        { 丹药Type.英雄冰霜伤害, 丹药类型.根基丹药 },
        { 丹药Type.英雄雷电伤害, 丹药类型.根基丹药 },
        { 丹药Type.英雄黑暗伤害, 丹药类型.根基丹药 },
        { 丹药Type.英雄物理伤害, 丹药类型.根基丹药 },
        { 丹药Type.英雄最终伤害, 丹药类型.根基丹药 },
    };

    /// <summary>获取丹药属性。1阶为基础值，每升一阶翻 丹药阶数倍数 倍（2阶2倍、3阶4倍……）</summary>
    public static 丹药属性 Get丹药属性(丹药Type type, QualityType qualityType, int 阶段 = 1)
    {
        float 值 = Get丹药值(type, qualityType, 阶段);
        丹药属性 result = new 丹药属性();
        switch (type)
        {
            case 丹药Type.火焰伤害: result.火焰伤害 = 值; break;
            case 丹药Type.冰霜伤害: result.冰霜伤害 = 值; break;
            case 丹药Type.雷电伤害: result.雷电伤害 = 值; break;
            case 丹药Type.黑暗伤害: result.黑暗伤害 = 值; break;
            case 丹药Type.物理伤害: result.物理伤害 = 值; break;
            case 丹药Type.战士伤害: result.战士伤害 = 值; break;
            case 丹药Type.法师伤害: result.法师伤害 = 值; break;
            case 丹药Type.射手伤害: result.射手伤害 = 值; break;
            case 丹药Type.控制伤害: result.控制伤害 = 值; break;
            case 丹药Type.最终伤害: result.最终伤害 = 值; break;
            case 丹药Type.修炼速度: result.修炼速度 = 值; break;
            case 丹药Type.掉宝率: result.掉宝率 = 值; break;
            case 丹药Type.英雄暴击伤害: result.英雄暴击伤害 = 值; break;
            case 丹药Type.加跟脚: result.加跟脚 = 值; break;
            case 丹药Type.英雄火焰伤害: result.英雄火焰伤害 = 值; break;
            case 丹药Type.英雄冰霜伤害: result.英雄冰霜伤害 = 值; break;
            case 丹药Type.英雄雷电伤害: result.英雄雷电伤害 = 值; break;
            case 丹药Type.英雄黑暗伤害: result.英雄黑暗伤害 = 值; break;
            case 丹药Type.英雄物理伤害: result.英雄物理伤害 = 值; break;
            case 丹药Type.英雄最终伤害: result.英雄最终伤害 = 值; break;
        }
        return result;
    }


    /// <summary>获取丹药效果数值。1阶为基础值，每升一阶翻 丹药阶数倍数 倍</summary>
    public static float Get丹药值(丹药Type type, QualityType qualityType,int 阶数)
    {
        float value = Get丹药值阶数基础值(type, 阶数);
        switch (qualityType)
        {
            case QualityType.黄品:
                value *= 丹药品质倍数[0];
                break;
            case QualityType.玄品:
                value *= 丹药品质倍数[1];
                break;
            case QualityType.地品:
                value *= 丹药品质倍数[2];
                break;
            case QualityType.天品:
                value *= 丹药品质倍数[3];
                break;
            case QualityType.宇品:
                value *= 丹药品质倍数[4];
                break;
            case QualityType.宙品:
                value *= 丹药品质倍数[5];
                break;
            case QualityType.洪品:
                value *= 丹药品质倍数[6];
                break;
            case QualityType.荒品:
                value *= 丹药品质倍数[7];
                break;
        }

        return value;
    }

    public static List<float> 丹药品质倍数 = new List<float>() { 1,1.2f,1.5f,2f,2.8f,4f,6f,10f};
        private static float Get丹药值阶数基础值(丹药Type type, int 阶数)
    {
        switch (type)
        {
            case 丹药Type.火焰伤害:
            case 丹药Type.冰霜伤害:
            case 丹药Type.雷电伤害:
            case 丹药Type.黑暗伤害:
            case 丹药Type.物理伤害:
            case 丹药Type.战士伤害:
            case 丹药Type.射手伤害:
            case 丹药Type.法师伤害:
            case 丹药Type.控制伤害:
                switch (阶数)
                {
                    case 1: return 10;
                    case 2: return 20;
                    case 3: return 50;
                    case 4: return 100;
                    case 5: return 300;
                    case 6: return 1000;
                    case 7: return 10000;
                    case 8: return 100000;
                    case 9: return 1000000;
                }

                break;
            case 丹药Type.最终伤害:
                switch (阶数)
                {
                    case 1: return 5;
                    case 2: return 10;
                    case 3: return 20;
                    case 4: return 50;
                    case 5: return 200;
                    case 6: return 500;
                    case 7: return 5000;
                    case 8: return 50000;
                    case 9: return 500000;
                }

                break;
            case 丹药Type.英雄最终伤害:
            case 丹药Type.英雄暴击伤害:
            case 丹药Type.英雄火焰伤害:
            case 丹药Type.英雄冰霜伤害:
            case 丹药Type.英雄雷电伤害:
            case 丹药Type.英雄黑暗伤害:
            case 丹药Type.英雄物理伤害:
                switch (阶数)
                {
                    case 1: return 5;
                    case 2: return 10;
                    case 3: return 20;
                    case 4: return 50;
                    case 5: return 200;
                    case 6: return 500;
                    case 7: return 5000;
                    case 8: return 50000;
                    case 9: return 500000;
                }

                break;

            case 丹药Type.掉宝率:
                switch (阶数)
                {
                    case 1: return 5;
                    case 2: return 10;
                    case 3: return 20;
                    case 4: return 30;
                    case 5: return 50;
                    case 6: return 80;
                    case 7: return 120;
                    case 8: return 180;
                    case 9: return 260;
                }

                break;

            case 丹药Type.修炼速度:
                switch (阶数)
                {
                    case 1: return 10;
                    case 2: return 20;
                    case 3: return 35;
                    case 4: return 60;
                    case 5: return 100;
                    case 6: return 150;
                    case 7: return 220;
                    case 8: return 350;
                    case 9: return 500;
                }

                break;

            case 丹药Type.加跟脚:
                switch (阶数)
                {
                    case 1: return 10;
                    case 2: return 20;
                    case 3: return 35;
                    case 4: return 60;
                    case 5: return 100;
                    case 6: return 150;
                    case 7: return 220;
                    case 8: return 350;
                    case 9: return 500;
                }
                break;
        }

        return 0;
    }

    public static float Get丹药分解值(丹药类型 type, int 阶数, QualityType qualityType)
    {
        float value = Get丹药分解值阶数基础值(type, 阶数);
        value *= 丹药分解品质倍数[(int)(qualityType - 1)];
        return value;
    }
        public static List<float> 丹药分解品质倍数=new List<float>(){1,1.2f,1.5f,2f,2.8f,4f,6f,10f};
        public static float Get丹药分解值阶数基础值(丹药类型 type, int 阶数)
    {
        switch (type)
        {
            case 丹药类型.战斗丹药:
                switch (阶数)
                {
                    case 1: return 100;
                    case 2: return 300;
                    case 3: return 1000;
                    case 4: return 3000;
                    case 5: return 10000;
                    case 6: return 30000;
                    case 7: return 100000;
                    case 8: return 300000;
                    case 9: return 1000000;
                }
                break;
            case 丹药类型.辅助丹药:
                switch (阶数)
                {
                    case 1: return 200;
                    case 2: return 600;
                    case 3: return 2000;
                    case 4: return 6000;
                    case 5: return 20000;
                    case 6: return 60000;
                    case 7: return 200000;
                    case 8: return 600000;
                    case 9: return 2000000;
                }
                break;

            case 丹药类型.根基丹药:
                switch (阶数)
                {
                    case 1: return 300;
                    case 2: return 1000;
                    case 3: return 3000;
                    case 4: return 10000;
                    case 5: return 30000;
                    case 6: return 100000;
                    case 7: return 300000;
                    case 8: return 1000000;
                    case 9: return 3000000;
                }

                break;

            case 丹药类型.造化丹药:
                switch (阶数)
                {
                    case 1: return 1000;
                    case 2: return 3000;
                    case 3: return 10000;
                    case 4: return 30000;
                    case 5: return 100000;
                    case 6: return 300000;
                    case 7: return 1000000;
                    case 8: return 3000000;
                    case 9: return 10000000;
                }
                break;
        }

        return 0;
    }


    public static float Get造化丹药总值()
    {
        float count = 0;
        for (int i = 0; i < PlayerData.S.造化丹药List.Count; i++)
        {
            // 阶段列表与品质列表按索引一一对应，旧档缺阶段记录时按 1 阶计
            int 阶段 = i < PlayerData.S.造化丹药阶段List.Count ? PlayerData.S.造化丹药阶段List[i] : 1;
            count += Get丹药值(丹药Type.加跟脚, PlayerData.S.造化丹药List[i], 阶段);
        }

        return count*(1f+体质Config.当前体质总属性.丹药效果/100f);
    }
    private static readonly Dictionary<丹药Type, 语言Key> 多语言丹药属性名 = new Dictionary<丹药Type, 语言Key>()
    {
        { 丹药Type.火焰伤害, new 语言Key(){ 简体中文 = "火焰伤害", 繁体中文 = "火焰傷害", 英文 = "Fire DMG", 日文 = "火炎ダメージ", 韩文 = "화염 피해", 泰文 = "ความเสียหายไฟ" } },
        { 丹药Type.黑暗伤害, new 语言Key(){ 简体中文 = "黑暗伤害", 繁体中文 = "黑暗傷害", 英文 = "Dark DMG", 日文 = "闇ダメージ", 韩文 = "암흑 피해", 泰文 = "ความเสียหายมืด" } },
        { 丹药Type.冰霜伤害, new 语言Key(){ 简体中文 = "冰霜伤害", 繁体中文 = "冰霜傷害", 英文 = "Frost DMG", 日文 = "氷霜ダメージ", 韩文 = "빙상 피해", 泰文 = "ความเสียหายน้ำแข็ง" } },
        { 丹药Type.雷电伤害, new 语言Key(){ 简体中文 = "雷电伤害", 繁体中文 = "雷電傷害", 英文 = "Lightning DMG", 日文 = "雷ダメージ", 韩文 = "번개 피해", 泰文 = "ความเสียหายสายฟ้า" } },
        { 丹药Type.物理伤害, new 语言Key(){ 简体中文 = "物理伤害", 繁体中文 = "物理傷害", 英文 = "Physical DMG", 日文 = "物理ダメージ", 韩文 = "물리 피해", 泰文 = "ความเสียหายกาย" } },
        { 丹药Type.战士伤害, new 语言Key(){ 简体中文 = "战士伤害", 繁体中文 = "戰士傷害", 英文 = "Warrior DMG", 日文 = "戦士ダメージ", 韩文 = "전사 피해", 泰文 = "ความเสียหายนักรบ" } },
        { 丹药Type.射手伤害, new 语言Key(){ 简体中文 = "射手伤害", 繁体中文 = "射手傷害", 英文 = "Archer DMG", 日文 = "射手ダメージ", 韩文 = "사수 피해", 泰文 = "ความเสียหายนักธนู" } },
        { 丹药Type.法师伤害, new 语言Key(){ 简体中文 = "法师伤害", 繁体中文 = "法師傷害", 英文 = "Mage DMG", 日文 = "法師ダメージ", 韩文 = "법사 피해", 泰文 = "ความเสียหายจอมเวทย์" } },
        { 丹药Type.控制伤害, new 语言Key(){ 简体中文 = "控制伤害", 繁体中文 = "控制傷害", 英文 = "Control DMG", 日文 = "制御ダメージ", 韩文 = "제어 피해", 泰文 = "ความเสียหายควบคุม" } },
        { 丹药Type.最终伤害, new 语言Key(){ 简体中文 = "最终伤害", 繁体中文 = "最終傷害", 英文 = "Final DMG", 日文 = "最終ダメージ", 韩文 = "최종 피해", 泰文 = "ความเสียหายสุดท้าย" } },
        { 丹药Type.英雄火焰伤害, new 语言Key(){ 简体中文 = "火焰伤害", 繁体中文 = "火焰傷害", 英文 = "Fire DMG", 日文 = "火炎ダメージ", 韩文 = "화염 피해", 泰文 = "ความเสียหายไฟ" } },
        { 丹药Type.英雄黑暗伤害, new 语言Key(){ 简体中文 = "黑暗伤害", 繁体中文 = "黑暗傷害", 英文 = "Dark DMG", 日文 = "闇ダメージ", 韩文 = "암흑 피해", 泰文 = "ความเสียหายมืด" } },
        { 丹药Type.英雄冰霜伤害, new 语言Key(){ 简体中文 = "冰霜伤害", 繁体中文 = "冰霜傷害", 英文 = "Frost DMG", 日文 = "氷霜ダメージ", 韩文 = "빙상 피해", 泰文 = "ความเสียหายน้ำแข็ง" } },
        { 丹药Type.英雄雷电伤害, new 语言Key(){ 简体中文 = "雷电伤害", 繁体中文 = "雷電傷害", 英文 = "Lightning DMG", 日文 = "雷ダメージ", 韩文 = "번개 피해", 泰文 = "ความเสียหายสายฟ้า" } },
        { 丹药Type.英雄物理伤害, new 语言Key(){ 简体中文 = "物理伤害", 繁体中文 = "物理傷害", 英文 = "Physical DMG", 日文 = "物理ダメージ", 韩文 = "물리 피해", 泰文 = "ความเสียหายกาย" } },
        { 丹药Type.英雄最终伤害, new 语言Key(){ 简体中文 = "最终伤害", 繁体中文 = "最終傷害", 英文 = "Final DMG", 日文 = "最終ダメージ", 韩文 = "최종 피해", 泰文 = "ความเสียหายสุดท้าย" } },
        { 丹药Type.英雄暴击伤害, new 语言Key(){ 简体中文 = "暴击伤害", 繁体中文 = "暴擊傷害", 英文 = "Crit DMG", 日文 = "会心ダメージ", 韩文 = "치명타 피해", 泰文 = "ความเสียหายคริติคอล" } },
    };

    private static readonly 语言Key 战斗Desc格式 = new 语言Key()
    {
        简体中文 = "战斗时服用,增加{0}%的{1}",
        繁体中文 = "戰鬥時服用，增加{0}%的{1}",
        英文 = "Take in battle: +{0}% {1}.",
        日文 = "戦闘時に服用すると{1}が{0}%増加。",
        韩文 = "전투 중 복용 시 {1} {0}% 증가.",
        泰文 = "กินตอนต่อสู้ เพิ่ม{1} {0}%",
    };

    private static readonly 语言Key 英雄Desc格式 = new 语言Key()
    {
        简体中文 = "服用后增加英雄{0}%的{1},每个英雄每品质丹药最多可服用5次",
        繁体中文 = "服用後增加英雄{0}%的{1}，每個英雄每品質丹藥最多可服用5次",
        英文 = "After use, increases hero's {1} by {0}%. Each hero can take up to 5 pills of each quality.",
        日文 = "服用すると英雄の{1}が{0}%増加。英雄ごと、品質ごとに最大5回まで服用可能。",
        韩文 = "복용 시 영웅의 {1} {0}% 증가. 영웅당 품질별 최대 5회 복용 가능.",
        泰文 = "กินแล้วเพิ่ม{1}ของฮีโร่ {0}% ฮีโร่แต่ละตัวกินยาแต่ละคุณภาพได้สูงสุด 5 ครั้ง",
    };

    private static readonly 语言Key 掉宝率Desc格式 = new 语言Key()
    {
        简体中文 = "服用后增加{0}%的掉宝率,持续一道年",
        繁体中文 = "服用後增加{0}%的掉寶率，持續一道年",
        英文 = "After use, +{0}% loot rate for one Dao-year.",
        日文 = "服用するとドロップ率が{0}%増加。1道年の間持続。",
        韩文 = "복용 시 드롭률 {0}% 증가, 1도년 지속.",
        泰文 = "กินแล้วเพิ่มอัตราดรอป {0}% นาน 1 ปีเต๋า",
    };

    private static readonly 语言Key 修炼速度Desc格式 = new 语言Key()
    {
        简体中文 = "服用后增加{0}%的修炼速度,持续一道年",
        繁体中文 = "服用後增加{0}%的修煉速度，持續一道年",
        英文 = "After use, +{0}% cultivation speed for one Dao-year.",
        日文 = "服用すると修練速度が{0}%増加。1道年の間持続。",
        韩文 = "복용 시 수련 속도 {0}% 증가, 1도년 지속.",
        泰文 = "กินแล้วเพิ่มความเร็วฝึก {0}% นาน 1 ปีเต๋า",
    };

    private static readonly 语言Key 跟脚Desc格式 = new 语言Key()
    {
        简体中文 = "服用后永久增加{0}%的跟脚,轮回保留",
        繁体中文 = "服用後永久增加{0}%的跟腳，輪迴保留",
        英文 = "After use, permanently +{0}% Root; kept through reincarnation.",
        日文 = "服用すると跟脚が永続的に{0}%増加。輪廻後も保持。",
        韩文 = "복용 시 근각 {0}% 영구 증가, 윤회 후에도 유지.",
        泰文 = "กินแล้วเพิ่มก่งเจี่ยว {0}% อย่างถาวร คงอยู่แม้เวียนว่าย",
    };

    private static string 取丹药属性名(丹药Type t)
        => 多语言丹药属性名.TryGetValue(t, out var k) ? 取多语言(k) : "";

    public static string Get多语言丹药Desc(丹药Type 丹药Type, QualityType qualityType, int 阶段 = 1)
    {
        string 丹药值 = Get丹药值(丹药Type, qualityType, 阶段).ToString();
        switch (丹药Type)
        {
            case 丹药Type.火焰伤害:
            case 丹药Type.黑暗伤害:
            case 丹药Type.冰霜伤害:
            case 丹药Type.雷电伤害:
            case 丹药Type.物理伤害:
            case 丹药Type.战士伤害:
            case 丹药Type.射手伤害:
            case 丹药Type.法师伤害:
            case 丹药Type.控制伤害:
            case 丹药Type.最终伤害:
                return string.Format(取多语言(战斗Desc格式), 丹药值, 取丹药属性名(丹药Type));

            case 丹药Type.英雄火焰伤害:
            case 丹药Type.英雄黑暗伤害:
            case 丹药Type.英雄冰霜伤害:
            case 丹药Type.英雄雷电伤害:
            case 丹药Type.英雄物理伤害:
            case 丹药Type.英雄最终伤害:
            case 丹药Type.英雄暴击伤害:
                return string.Format(取多语言(英雄Desc格式), 丹药值, 取丹药属性名(丹药Type));

            case 丹药Type.掉宝率:
                return string.Format(取多语言(掉宝率Desc格式), 丹药值);
            case 丹药Type.修炼速度:
                return string.Format(取多语言(修炼速度Desc格式), 丹药值);
            case 丹药Type.加跟脚:
                return string.Format(取多语言(跟脚Desc格式), 丹药值);
        }
        return null;
    }

    public static string Get丹药Desc(丹药Type 丹药Type, QualityType qualityType, int 阶段 = 1)
    {
        string 丹药值 = Get丹药值(丹药Type, qualityType, 阶段).ToString();
        switch (丹药Type)
        {
            case 丹药Type.火焰伤害:
                return $"战斗时服用,增加{丹药值}%的火焰伤害";
            case 丹药Type.黑暗伤害:
                return $"战斗时服用,增加{丹药值}%的黑暗伤害";
            case 丹药Type.冰霜伤害:
                return $"战斗时服用,增加{丹药值}%的冰霜伤害";
            case 丹药Type.雷电伤害:
                return $"战斗时服用,增加{丹药值}%的雷电伤害";
            case 丹药Type.物理伤害:
                return $"战斗时服用,增加{丹药值}%的物理伤害";
            case 丹药Type.战士伤害:
                return $"战斗时服用,增加{丹药值}%的战士伤害";
            case 丹药Type.射手伤害:
                return $"战斗时服用,增加{丹药值}%的射手伤害";
            case 丹药Type.法师伤害:
                return $"战斗时服用,增加{丹药值}%的法师伤害";
            case 丹药Type.控制伤害:
                return $"战斗时服用,增加{丹药值}%的控制伤害";
            case 丹药Type.最终伤害:
                return $"战斗时服用,增加{丹药值}%的最终伤害";


            case 丹药Type.英雄火焰伤害:
                return $"服用后增加英雄{丹药值}%的火焰伤害,每个英雄每品质丹药最多可服用5次";
            case 丹药Type.英雄黑暗伤害:
                return $"服用后增加英雄{丹药值}%的黑暗伤害,每个英雄每品质丹药最多可服用5次";
            case 丹药Type.英雄冰霜伤害:
                return $"服用后增加英雄{丹药值}%的冰霜伤害,每个英雄每品质丹药最多可服用5次";
            case 丹药Type.英雄雷电伤害:
                return $"服用后增加英雄{丹药值}%的雷电伤害,每个英雄每品质丹药最多可服用5次";
            case 丹药Type.英雄物理伤害:
                return $"服用后增加英雄{丹药值}%的物理伤害,每个英雄每品质丹药最多可服用5次";
            case 丹药Type.英雄最终伤害:
                return $"服用后增加英雄{丹药值}%的最终伤害,每个英雄每品质丹药最多可服用5次";
            case 丹药Type.英雄暴击伤害:
                return $"服用后增加英雄{丹药值}%的暴击伤害,每个英雄每品质丹药最多可服用5次";
            
            case 丹药Type.掉宝率:
                return $"服用后增加{丹药值}%的掉宝率,持续一道年";
            case 丹药Type.修炼速度:
                return $"服用后增加{丹药值}%的修炼速度,持续一道年";
            case 丹药Type.加跟脚:
                return $"服用后永久增加{丹药值}%的跟脚,轮回保留";
        }
        return null;
    }

    public static string Get多语言丹药名(丹药Type 丹药Type)
    {
        if (多语言丹药名Dic.TryGetValue(丹药Type, out var key)) return 取多语言(key);
        return 丹药名Dic != null && 丹药名Dic.TryGetValue(丹药Type, out var name) ? name : "";
    }

    private static string 取多语言(语言Key key)
    {
        if (key == null) return "";
        switch (PlayerData.S.当前语言)
        {
            case 语言Type.繁体中文: return key.繁体中文;
            case 语言Type.英文: return key.英文;
            case 语言Type.日文: return key.日文;
            case 语言Type.韩文: return key.韩文;
            case 语言Type.泰文: return key.泰文;
            default: return key.简体中文;
        }
    }

    public static Dictionary<丹药Type, 语言Key> 多语言丹药名Dic = new Dictionary<丹药Type, 语言Key>()
    {
        { 丹药Type.None, new 语言Key(){ 简体中文 = "无", 繁体中文 = "無", 英文 = "None", 日文 = "なし", 韩文 = "없음", 泰文 = "ไม่มี" } },
        { 丹药Type.火焰伤害, new 语言Key(){ 简体中文 = "火元丹", 繁体中文 = "火元丹", 英文 = "Fire Pill", 日文 = "火元丹", 韩文 = "화원단", 泰文 = "ยาไฟ" } },
        { 丹药Type.冰霜伤害, new 语言Key(){ 简体中文 = "霜华丹", 繁体中文 = "霜華丹", 英文 = "Frost Pill", 日文 = "霜華丹", 韩文 = "서화단", 泰文 = "ยาน้ำแข็ง" } },
        { 丹药Type.雷电伤害, new 语言Key(){ 简体中文 = "雷魄丹", 繁体中文 = "雷魄丹", 英文 = "Thunder Pill", 日文 = "雷魄丹", 韩文 = "뢰백단", 泰文 = "ยาสายฟ้า" } },
        { 丹药Type.黑暗伤害, new 语言Key(){ 简体中文 = "玄冥丹", 繁体中文 = "玄冥丹", 英文 = "Dark Pill", 日文 = "玄冥丹", 韩文 = "현명단", 泰文 = "ยาความมืด" } },
        { 丹药Type.物理伤害, new 语言Key(){ 简体中文 = "破罡丹", 繁体中文 = "破罡丹", 英文 = "Physical Pill", 日文 = "破罡丹", 韩文 = "파강단", 泰文 = "ยากายภาพ" } },
        { 丹药Type.战士伤害, new 语言Key(){ 简体中文 = "虎力丹", 繁体中文 = "虎力丹", 英文 = "Warrior Pill", 日文 = "虎力丹", 韩文 = "호력단", 泰文 = "ยานักรบ" } },
        { 丹药Type.法师伤害, new 语言Key(){ 简体中文 = "灵蕴丹", 繁体中文 = "靈蘊丹", 英文 = "Mage Pill", 日文 = "霊蘊丹", 韩文 = "영온단", 泰文 = "ยาจอมเวทย์" } },
        { 丹药Type.射手伤害, new 语言Key(){ 简体中文 = "凝矢丹", 繁体中文 = "凝矢丹", 英文 = "Archer Pill", 日文 = "凝矢丹", 韩文 = "응시단", 泰文 = "ยานักธนู" } },
        { 丹药Type.控制伤害, new 语言Key(){ 简体中文 = "缚灵丹", 繁体中文 = "縛靈丹", 英文 = "Control Pill", 日文 = "縛霊丹", 韩文 = "박령단", 泰文 = "ยาควบคุม" } },
        { 丹药Type.最终伤害, new 语言Key(){ 简体中文 = "归元丹", 繁体中文 = "歸元丹", 英文 = "Final Pill", 日文 = "帰元丹", 韩文 = "귀원단", 泰文 = "ยาสุดยอด" } },
        { 丹药Type.修炼速度, new 语言Key(){ 简体中文 = "悟道丹", 繁体中文 = "悟道丹", 英文 = "Insight Pill", 日文 = "悟道丹", 韩文 = "오도단", 泰文 = "ยาตระหนัก" } },
        { 丹药Type.掉宝率, new 语言Key(){ 简体中文 = "寻龙丹", 繁体中文 = "尋龍丹", 英文 = "Loot Pill", 日文 = "尋龍丹", 韩文 = "심룡단", 泰文 = "ยาขุมทรัพย์" } },
        { 丹药Type.英雄暴击伤害, new 语言Key(){ 简体中文 = "绝杀丹", 繁体中文 = "絕殺丹", 英文 = "Crit Pill", 日文 = "絶殺丹", 韩文 = "절살단", 泰文 = "ยาคริติคอล" } },
        { 丹药Type.加跟脚, new 语言Key(){ 简体中文 = "造化丹", 繁体中文 = "造化丹", 英文 = "Creation Pill", 日文 = "造化丹", 韩文 = "조화단", 泰文 = "ยาสร้างสรรค์" } },
        { 丹药Type.英雄火焰伤害, new 语言Key(){ 简体中文 = "凤火丹", 繁体中文 = "鳳火丹", 英文 = "Hero Fire Pill", 日文 = "鳳火丹", 韩文 = "봉화단", 泰文 = "ยาไฟฮีโร่" } },
        { 丹药Type.英雄冰霜伤害, new 语言Key(){ 简体中文 = "玄冰丹", 繁体中文 = "玄冰丹", 英文 = "Hero Frost Pill", 日文 = "玄冰丹", 韩文 = "현빙단", 泰文 = "ยาน้ำแข็งฮีโร่" } },
        { 丹药Type.英雄雷电伤害, new 语言Key(){ 简体中文 = "奔雷丹", 繁体中文 = "奔雷丹", 英文 = "Hero Thunder Pill", 日文 = "奔雷丹", 韩文 = "분뢰단", 泰文 = "ยาสายฟ้าฮีโร่" } },
        { 丹药Type.英雄黑暗伤害, new 语言Key(){ 简体中文 = "幽泉丹", 繁体中文 = "幽泉丹", 英文 = "Hero Dark Pill", 日文 = "幽泉丹", 韩文 = "유천단", 泰文 = "ยาความมืดฮีโร่" } },
        { 丹药Type.英雄物理伤害, new 语言Key(){ 简体中文 = "金刚丹", 繁体中文 = "金剛丹", 英文 = "Hero Physical Pill", 日文 = "金剛丹", 韩文 = "금강단", 泰文 = "ยากายภาพฮีโร่" } },
        { 丹药Type.英雄最终伤害, new 语言Key(){ 简体中文 = "混元丹", 繁体中文 = "混元丹", 英文 = "Hero Final Pill", 日文 = "混元丹", 韩文 = "혼원단", 泰文 = "ยาสุดยอดฮีโร่" } },
    };
    public static Dictionary<丹药Type, string> 丹药名Dic = new Dictionary<丹药Type, string>()
    {
        { 丹药Type.None, "无" },
        { 丹药Type.火焰伤害, "火元丹" },
        { 丹药Type.冰霜伤害, "霜华丹" },
        { 丹药Type.雷电伤害, "雷魄丹" },
        { 丹药Type.黑暗伤害, "玄冥丹" },
        { 丹药Type.物理伤害, "破罡丹" },
        { 丹药Type.战士伤害, "虎力丹" },
        { 丹药Type.法师伤害, "灵蕴丹" },
        { 丹药Type.射手伤害, "凝矢丹" },
        { 丹药Type.控制伤害, "缚灵丹" },
        { 丹药Type.最终伤害, "归元丹" },
        { 丹药Type.修炼速度, "悟道丹" },
        { 丹药Type.掉宝率, "寻龙丹" },
        { 丹药Type.英雄暴击伤害, "绝杀丹" },
        { 丹药Type.加跟脚, "造化丹" },
        { 丹药Type.英雄火焰伤害, "凤火丹" },
        { 丹药Type.英雄冰霜伤害, "玄冰丹" },
        { 丹药Type.英雄雷电伤害, "奔雷丹" },
        { 丹药Type.英雄黑暗伤害, "幽泉丹" },
        { 丹药Type.英雄物理伤害, "金刚丹" },

        { 丹药Type.英雄最终伤害, "混元丹" },
    };
    private static readonly Dictionary<语言Type, Dictionary<丹药Type, string>> 多语言丹方Desc缓存
        = new Dictionary<语言Type, Dictionary<丹药Type, string>>();

    /// <summary>
    /// 丹方说明：按当前语言即时返回。简体中文直接返回原表；
    /// 其他语言用「本地化模板 + 本地化丹药名」生成并缓存，切换语言后自动生效。
    /// </summary>
    public static Dictionary<丹药Type, string> 多语言丹方DescDic
    {
        get
        {
            var lang = PlayerData.S.当前语言;
            if (lang == 语言Type.简体中文) return 丹方DescDic;
            if (!多语言丹方Desc缓存.TryGetValue(lang, out var dict))
            {
                dict = new Dictionary<丹药Type, string>();
                foreach (var kv in 丹方DescDic)
                {
                    if (kv.Key == 丹药Type.None)
                    {
                        dict[kv.Key] = lang == 语言Type.泰文 ? "ไม่มี" : lang == 语言Type.英文 ? "None" : lang == 语言Type.日文 ? "なし" : lang == 语言Type.韩文 ? "없음" : "無";
                        continue;
                    }
                    dict[kv.Key] = string.Format(取丹方Desc格式(lang), Get多语言丹药名(kv.Key));
                }
                多语言丹方Desc缓存[lang] = dict;
            }
            return dict;
        }
    }

    private static string 取丹方Desc格式(语言Type lang)
    {
        switch (lang)
        {
            case 语言Type.繁体中文: return "使用後可煉製{0}";
            case 语言Type.英文: return "Can refine {0} after use.";
            case 语言Type.日文: return "使用すると{0}を錬成できる。";
            case 语言Type.韩文: return "사용하면 {0} 제련 가능.";
            case 语言Type.泰文: return "ใช้แล้วปรุง{0}ได้";
            default: return "使用后可炼制{0}";
        }
    }

    public static Dictionary<丹药Type, string> 丹方DescDic = new Dictionary<丹药Type, string>()
    {
        { 丹药Type.None, "无" },
        { 丹药Type.火焰伤害, "使用后可炼制火元丹" },
        { 丹药Type.冰霜伤害, "使用后可炼制霜华丹" },
        { 丹药Type.雷电伤害, "使用后可炼制雷魄丹" },
        { 丹药Type.黑暗伤害, "使用后可炼制玄冥丹" },
        { 丹药Type.物理伤害, "使用后可炼制破罡丹" },
        { 丹药Type.战士伤害, "使用后可炼制虎力丹" },
        { 丹药Type.法师伤害, "使用后可炼制灵蕴丹" },
        { 丹药Type.射手伤害, "使用后可炼制凝矢丹" },
        { 丹药Type.控制伤害, "使用后可炼制缚灵丹" },
        { 丹药Type.最终伤害, "使用后可炼制归元丹" },
        { 丹药Type.修炼速度, "使用后可炼制悟道丹" },
        { 丹药Type.掉宝率, "使用后可炼制寻龙丹" },
        { 丹药Type.英雄暴击伤害, "使用后可炼制绝杀丹" },
        { 丹药Type.加跟脚, "使用后可炼制造化丹" },
        { 丹药Type.英雄火焰伤害, "使用后可炼制凤火丹" },
        { 丹药Type.英雄冰霜伤害, "使用后可炼制玄冰丹" },
        { 丹药Type.英雄雷电伤害, "使用后可炼制奔雷丹" },
        { 丹药Type.英雄黑暗伤害, "使用后可炼制幽泉丹" },
        { 丹药Type.英雄物理伤害, "使用后可炼制金刚丹" },

        { 丹药Type.英雄最终伤害, "使用后可炼制混元丹" },
    };

    public static string Get多语言丹方名(丹药Type 丹药Type)
    {
        if (多语言丹方名Dic.TryGetValue(丹药Type, out var key)) return 取多语言(key);
        return 丹方名Dic != null && 丹方名Dic.TryGetValue(丹药Type, out var name) ? name : "";
    }

    public static Dictionary<丹药Type, 语言Key> 多语言丹方名Dic = new Dictionary<丹药Type, 语言Key>()
    {
        { 丹药Type.None, new 语言Key(){ 简体中文 = "无", 繁体中文 = "無", 英文 = "None", 日文 = "なし", 韩文 = "없음", 泰文 = "ไม่มี" } },
        { 丹药Type.火焰伤害, new 语言Key(){ 简体中文 = "火元丹方", 繁体中文 = "火元丹方", 英文 = "Fire Pill Recipe", 日文 = "火元丹方", 韩文 = "화원단방", 泰文 = "ตำรับยาไฟ" } },
        { 丹药Type.冰霜伤害, new 语言Key(){ 简体中文 = "霜华丹方", 繁体中文 = "霜華丹方", 英文 = "Frost Pill Recipe", 日文 = "霜華丹方", 韩文 = "서화단방", 泰文 = "ตำรับยาน้ำแข็ง" } },
        { 丹药Type.雷电伤害, new 语言Key(){ 简体中文 = "雷魄丹方", 繁体中文 = "雷魄丹方", 英文 = "Thunder Pill Recipe", 日文 = "雷魄丹方", 韩文 = "뢰백단방", 泰文 = "ตำรับยาสายฟ้า" } },
        { 丹药Type.黑暗伤害, new 语言Key(){ 简体中文 = "玄冥丹方", 繁体中文 = "玄冥丹方", 英文 = "Dark Pill Recipe", 日文 = "玄冥丹方", 韩文 = "현명단방", 泰文 = "ตำรับยาความมืด" } },
        { 丹药Type.物理伤害, new 语言Key(){ 简体中文 = "破罡丹方", 繁体中文 = "破罡丹方", 英文 = "Physical Pill Recipe", 日文 = "破罡丹方", 韩文 = "파강단방", 泰文 = "ตำรับยากายภาพ" } },
        { 丹药Type.战士伤害, new 语言Key(){ 简体中文 = "虎力丹方", 繁体中文 = "虎力丹方", 英文 = "Warrior Pill Recipe", 日文 = "虎力丹方", 韩文 = "호력단방", 泰文 = "ตำรับยานักรบ" } },
        { 丹药Type.法师伤害, new 语言Key(){ 简体中文 = "灵蕴丹方", 繁体中文 = "靈蘊丹方", 英文 = "Mage Pill Recipe", 日文 = "霊蘊丹方", 韩文 = "영온단방", 泰文 = "ตำรับยาจอมเวทย์" } },
        { 丹药Type.射手伤害, new 语言Key(){ 简体中文 = "凝矢丹方", 繁体中文 = "凝矢丹方", 英文 = "Archer Pill Recipe", 日文 = "凝矢丹方", 韩文 = "응시단방", 泰文 = "ตำรับยานักธนู" } },
        { 丹药Type.控制伤害, new 语言Key(){ 简体中文 = "缚灵丹方", 繁体中文 = "縛靈丹方", 英文 = "Control Pill Recipe", 日文 = "縛霊丹方", 韩文 = "박령단방", 泰文 = "ตำรับยาควบคุม" } },
        { 丹药Type.最终伤害, new 语言Key(){ 简体中文 = "归元丹方", 繁体中文 = "歸元丹方", 英文 = "Final Pill Recipe", 日文 = "帰元丹方", 韩文 = "귀원단방", 泰文 = "ตำรับยาสุดยอด" } },
        { 丹药Type.修炼速度, new 语言Key(){ 简体中文 = "悟道丹方", 繁体中文 = "悟道丹方", 英文 = "Insight Pill Recipe", 日文 = "悟道丹方", 韩文 = "오도단방", 泰文 = "ตำรับยาตระหนัก" } },
        { 丹药Type.掉宝率, new 语言Key(){ 简体中文 = "寻龙丹方", 繁体中文 = "尋龍丹方", 英文 = "Loot Pill Recipe", 日文 = "尋龍丹方", 韩文 = "심룡단방", 泰文 = "ตำรับยาขุมทรัพย์" } },
        { 丹药Type.英雄暴击伤害, new 语言Key(){ 简体中文 = "绝杀丹方", 繁体中文 = "絕殺丹方", 英文 = "Crit Pill Recipe", 日文 = "絶殺丹方", 韩文 = "절살단방", 泰文 = "ตำรับยาคริติคอล" } },
        { 丹药Type.加跟脚, new 语言Key(){ 简体中文 = "造化丹方", 繁体中文 = "造化丹方", 英文 = "Creation Pill Recipe", 日文 = "造化丹方", 韩文 = "조화단방", 泰文 = "ตำรับยาสร้างสรรค์" } },
        { 丹药Type.英雄火焰伤害, new 语言Key(){ 简体中文 = "凤火丹方", 繁体中文 = "鳳火丹方", 英文 = "Hero Fire Pill Recipe", 日文 = "鳳火丹方", 韩文 = "봉화단방", 泰文 = "ตำรับยาไฟฮีโร่" } },
        { 丹药Type.英雄冰霜伤害, new 语言Key(){ 简体中文 = "玄冰丹方", 繁体中文 = "玄冰丹方", 英文 = "Hero Frost Pill Recipe", 日文 = "玄冰丹方", 韩文 = "현빙단방", 泰文 = "ตำรับยาน้ำแข็งฮีโร่" } },
        { 丹药Type.英雄雷电伤害, new 语言Key(){ 简体中文 = "奔雷丹方", 繁体中文 = "奔雷丹方", 英文 = "Hero Thunder Pill Recipe", 日文 = "奔雷丹方", 韩文 = "분뢰단방", 泰文 = "ตำรับยาสายฟ้าฮีโร่" } },
        { 丹药Type.英雄黑暗伤害, new 语言Key(){ 简体中文 = "幽泉丹方", 繁体中文 = "幽泉丹方", 英文 = "Hero Dark Pill Recipe", 日文 = "幽泉丹方", 韩文 = "유천단방", 泰文 = "ตำรับยาความมืดฮีโร่" } },
        { 丹药Type.英雄物理伤害, new 语言Key(){ 简体中文 = "金刚丹方", 繁体中文 = "金剛丹方", 英文 = "Hero Physical Pill Recipe", 日文 = "金剛丹方", 韩文 = "금강단방", 泰文 = "ตำรับยากายภาพฮีโร่" } },
        { 丹药Type.英雄最终伤害, new 语言Key(){ 简体中文 = "混元丹方", 繁体中文 = "混元丹方", 英文 = "Hero Final Pill Recipe", 日文 = "混元丹方", 韩文 = "혼원단방", 泰文 = "ตำรับยาสุดยอดฮีโร่" } },
    };
    public static Dictionary<丹药Type, string> 丹方名Dic = new Dictionary<丹药Type, string>()
    {
        { 丹药Type.None, "无" },
        { 丹药Type.火焰伤害, "火元丹方" },
        { 丹药Type.冰霜伤害, "霜华丹方" },
        { 丹药Type.雷电伤害, "雷魄丹方" },
        { 丹药Type.黑暗伤害, "玄冥丹方" },
        { 丹药Type.物理伤害, "破罡丹方" },
        { 丹药Type.战士伤害, "虎力丹方" },
        { 丹药Type.法师伤害, "灵蕴丹方" },
        { 丹药Type.射手伤害, "凝矢丹方" },
        { 丹药Type.控制伤害, "缚灵丹方" },
        { 丹药Type.最终伤害, "归元丹方" },
        { 丹药Type.修炼速度, "悟道丹方" },
        { 丹药Type.掉宝率, "寻龙丹方" },
        { 丹药Type.英雄暴击伤害, "绝杀丹方" },
        { 丹药Type.加跟脚, "造化丹方" },
        { 丹药Type.英雄火焰伤害, "凤火丹方" },
        { 丹药Type.英雄冰霜伤害, "玄冰丹方" },
        { 丹药Type.英雄雷电伤害, "奔雷丹方" },
        { 丹药Type.英雄黑暗伤害, "幽泉丹方" },
        { 丹药Type.英雄物理伤害, "金刚丹方" },

        { 丹药Type.英雄最终伤害, "混元丹方" },
    };
    
    public static Dictionary<丹药Type, List<灵药Type>> 丹方Dic = new Dictionary<丹药Type, List<灵药Type>>()
    {
        // 按顺序轮换，保证每种灵药出现的频率几乎相等（每种刚好被用到8~9次）
        { 丹药Type.火焰伤害, new List<灵药Type> { 灵药Type.金银花蕊, 灵药Type.马兜铃果, 灵药Type.四叶参根, 灵药Type.千年雪莲 } },
        { 丹药Type.冰霜伤害, new List<灵药Type> { 灵药Type.回春草, 灵药Type.补血花, 灵药Type.龙纹草, 灵药Type.九曲黄泉草 } },
        { 丹药Type.雷电伤害, new List<灵药Type> { 灵药Type.千幻蝶恋花, 灵药Type.聚灵凝神叶, 灵药Type.金银花蕊, 灵药Type.马兜铃果 } },
        { 丹药Type.黑暗伤害, new List<灵药Type> { 灵药Type.四叶参根, 灵药Type.千年雪莲, 灵药Type.回春草, 灵药Type.补血花 } },
        { 丹药Type.物理伤害, new List<灵药Type> { 灵药Type.龙纹草, 灵药Type.九曲黄泉草, 灵药Type.千幻蝶恋花, 灵药Type.聚灵凝神叶 } },
        { 丹药Type.战士伤害, new List<灵药Type> { 灵药Type.金银花蕊, 灵药Type.四叶参根, 灵药Type.补血花, 灵药Type.九曲黄泉草 } },
        { 丹药Type.法师伤害, new List<灵药Type> { 灵药Type.马兜铃果, 灵药Type.千年雪莲, 灵药Type.龙纹草, 灵药Type.千幻蝶恋花 } },
        { 丹药Type.射手伤害, new List<灵药Type> { 灵药Type.回春草, 灵药Type.聚灵凝神叶, 灵药Type.金银花蕊, 灵药Type.四叶参根 } },
        { 丹药Type.控制伤害, new List<灵药Type> { 灵药Type.补血花, 灵药Type.马兜铃果, 灵药Type.九曲黄泉草, 灵药Type.千年雪莲 } },
        { 丹药Type.最终伤害, new List<灵药Type> { 灵药Type.金银花蕊, 灵药Type.千年雪莲, 灵药Type.马兜铃果, 灵药Type.九曲黄泉草 } },
        { 丹药Type.修炼速度, new List<灵药Type> { 灵药Type.四叶参根, 灵药Type.龙纹草, 灵药Type.补血花, 灵药Type.千幻蝶恋花 } },
        { 丹药Type.掉宝率, new List<灵药Type> { 灵药Type.回春草, 灵药Type.聚灵凝神叶, 灵药Type.马兜铃果, 灵药Type.九曲黄泉草 } },
        { 丹药Type.英雄暴击伤害, new List<灵药Type> { 灵药Type.金银花蕊, 灵药Type.千年雪莲, 灵药Type.龙纹草, 灵药Type.四叶参根 } },
        { 丹药Type.加跟脚, new List<灵药Type> { 灵药Type.补血花, 灵药Type.千幻蝶恋花, 灵药Type.马兜铃果, 灵药Type.聚灵凝神叶 } },
        { 丹药Type.英雄火焰伤害, new List<灵药Type> { 灵药Type.九曲黄泉草, 灵药Type.回春草, 灵药Type.金银花蕊, 灵药Type.龙纹草 } },
        { 丹药Type.英雄冰霜伤害, new List<灵药Type> { 灵药Type.千年雪莲, 灵药Type.四叶参根, 灵药Type.千幻蝶恋花, 灵药Type.补血花 } },
        { 丹药Type.英雄雷电伤害, new List<灵药Type> { 灵药Type.聚灵凝神叶, 灵药Type.马兜铃果, 灵药Type.回春草, 灵药Type.九曲黄泉草 } },
        { 丹药Type.英雄黑暗伤害, new List<灵药Type> { 灵药Type.金银花蕊, 灵药Type.龙纹草, 灵药Type.千年雪莲, 灵药Type.千幻蝶恋花 } },
        { 丹药Type.英雄物理伤害, new List<灵药Type> { 灵药Type.四叶参根, 灵药Type.补血花, 灵药Type.聚灵凝神叶, 灵药Type.马兜铃果 } },
        { 丹药Type.英雄最终伤害, new List<灵药Type> { 灵药Type.回春草, 灵药Type.九曲黄泉草, 灵药Type.龙纹草, 灵药Type.千年雪莲 } },
    };

    // ============ 新增：按阶数维度的配置（替代旧的品质维度Dic） ============

    /// <summary>丹药阶数上限：阶数与品质互相独立，任何品质都可存在 1-16 阶</summary>
    public const int 丹药最高阶数 = 9;

    /// <summary>阶数→品质映射（每2阶一组：1-2黄/3-4玄/5-6地/7-8天/9-10宇/11-12宙/13-14洪/15-16荒）</summary>
    public static QualityType Get材料品质(int 阶数)
    {
        switch (阶数)
        {
            case 1:
                return QualityType.黄品;
            case 2:
                return QualityType.玄品;
            case 3:
                return QualityType.地品;
            case 4:
                return QualityType.天品;
            case 5:
                return QualityType.宇品;
            case 6:
                return QualityType.宙品;
            case 7:
                return QualityType.洪品;
            case 8:
                return QualityType.荒品;
            case 9:
                return QualityType.荒品;
        }
        return QualityType.黄品;
    }

    /// <summary>阶数→丹方展示品质（1白/2绿/3蓝/4紫/5-6橙/7-8粉/9-10红/11-16彩）</summary>
    public static QualityType Get丹方品质(int 阶数)
    {
        switch (阶数)
        {
            case 1:
                return QualityType.黄品;
            case 2:
                return QualityType.玄品;
            case 3:
                return QualityType.地品;
            case 4:
                return QualityType.天品;
            case 5:
                return QualityType.宇品;
            case 6:
                return QualityType.宙品;
            case 7:
                return QualityType.宇品;
            case 8:
                return QualityType.荒品;
        }
        return QualityType.黄品;
    }

    /// <summary>阶数→单种材料数量（奇数阶1个，偶数阶3个：1阶1/2阶3/3阶1/4阶3...）</summary>
    public static int Get单种材料数量(int 阶数)
    {
        return 阶数 % 2 == 0 ? 1 : 1;
    }
    

    /// <summary>造化丹药（加跟脚）的基础灵植类型配置（按品质轮序排列）</summary>
    public static Dictionary<QualityType, List<灵植Type>> 造化丹药灵植Dic = new Dictionary<QualityType, List<灵植Type>>
    {
        { QualityType.黄品, new List<灵植Type> { 灵植Type.紫云英, 灵植Type.曜日葵, 灵植Type.幻音铃, 灵植Type.幻紫玫 } },
        { QualityType.玄品, new List<灵植Type> { 灵植Type.九幽紫, 灵植Type.赤焰百合, 灵植Type.碧海螺, 灵植Type.粉面佛莲 } },
        { QualityType.地品, new List<灵植Type> { 灵植Type.紫幽草, 灵植Type.三生花, 灵植Type.向阳花, 灵植Type.白玉玲 } },
        { QualityType.天品, new List<灵植Type> { 灵植Type.赤阳花, 灵植Type.寒星兰, 灵植Type.赤霞花, 灵植Type.惊雷子 } },
        { QualityType.宇品, new List<灵植Type> { 灵植Type.幽兰铃, 灵植Type.空谷幽兰, 灵植Type.醉仙球, 灵植Type.醉仙菌 } },
        { QualityType.宙品, new List<灵植Type> { 灵植Type.太素花, 灵植Type.灵犀铃, 灵植Type.血菩提, 灵植Type.紫晶铃 } },
        { QualityType.洪品, new List<灵植Type> { 灵植Type.招财草, 灵植Type.粉霞仙, 灵植Type.黄龙掌, 灵植Type.玄冰魄 } },
        { QualityType.荒品, new List<灵植Type> { 灵植Type.修罗花, 灵植Type.金乌葵, 灵植Type.幻樱木, 灵植Type.白玉莲 } },
    };

    // ============ 炼丹等级要求（按阶数1-16，替代旧品质Dic） ============
    public static Dictionary<丹药类型, Dictionary<int, long>> 炼丹等级要求Dic = new Dictionary<丹药类型, Dictionary<int, long>>
    {
        { 丹药类型.战斗丹药, new Dictionary<int, long>
            { {1,1},{2,5},{3,10},{4,16},{5,25},{6,35},{7,48},{8,65},{9,80}, } },
        { 丹药类型.辅助丹药, new Dictionary<int, long>
            { {1,3},{2,8},{3,13},{4,20},{5,30},{6,43},{7,55},{8,70},{9,85},} },
        { 丹药类型.根基丹药, new Dictionary<int, long>
            { {1,6},{2,12},{3,20},{4,30},{5,38},{6,50},{7,62},{8,75},{9,90},} },
        { 丹药类型.造化丹药, new Dictionary<int, long>
            { {1,10},{2,16},{3,25},{4,36},{5,48},{6,60},{7,72},{8,85},{9,100},} },
    };

    // ============ 炼制时间（按阶数1-16，单位=基础时间×每年秒数系数，替代旧品质Dic） ============
    public static Dictionary<丹药类型, Dictionary<int, float>> 炼丹时间Dic = new Dictionary<丹药类型, Dictionary<int, float>>
    {
        { 丹药类型.战斗丹药, new Dictionary<int, float>
            { {1,0.1f},{2,0.15f},{3,0.2f},{4,0.3f},{5,0.4f},{6,0.6f},{7,0.9f},{8,1.3f},{9,1.8f}, } },
        { 丹药类型.辅助丹药, new Dictionary<int, float>
            { {1,0.15f},{2,0.25f},{3,0.4f},{4,0.55f},{5,0.7f},{6,0.9f},{7,1.2f},{8,1.6f},{9,2f},} },
        { 丹药类型.根基丹药, new Dictionary<int, float>
            { {1,0.2f},{2,0.35f},{3,0.5f},{4,0.65f},{5,0.8f},{6,1f},{7,1.3f},{8,1.8f},{9,2.3f}, } },
        { 丹药类型.造化丹药, new Dictionary<int, float>
            { {1,0.3f},{2,0.5f},{3,0.7f},{4,0.9f},{5,1.2f},{6,1.5f},{7,2f},{8,3f},{9,5f},} },
    };

    // ============ 炼丹等级升级经验 ============
    // 旧字典（float/float类型但存整数，直接复用）见 514行 炼丹等级经验Dic

    // ============ 品质概率（固定值，品质随机时按此概率抽取） ============
    // 顺序：黄、玄、地、天、宇、宙、洪、荒，权重越高越容易出
    public static Dictionary<int, List<float>> 阶数品质概率 = new Dictionary<int, List<float>>()
    {
        {1,new List<float>(){100,25,5,0,0,0,0,0}},
        {2,new List<float>(){100,40,10,0,0,0,0,0}},
        {3,new List<float>(){100,52,15,3,0,0,0,0}},
        {4,new List<float>(){0,100,20,6,0,0,0,0}},
        {5,new List<float>(){0,100,30,10,2,0,0,0}},
        {6,new List<float>(){0,100,40,15,5,2,0,0}},
        {7,new List<float>(){0,0,100,30,10,5,2,0}},
        {8,new List<float>(){0,0,100,40,14,10,5,1}},
        {9,new List<float>(){0,0,0,100,20,15,8,2}},
    };
   

    /// <summary>按品质概率Dic随机抽取品质</summary>
    public static QualityType 随机品质(int 阶数)
    {
        float random = UnityEngine.Random.value * 100f;
        float 累计 = 0;
        var list = 阶数品质概率[阶数];
        for (int i = 7; i >= 0; i--)
        {
            if (i == 7)
            {
                if (random < list[i] * (1f + 属性config.仙子总属性.荒品丹药概率/100f)* (1f + 属性config.仙子总属性.宇品以上丹药概率/100f))
                {
                    return QualityType.荒品;
                }
            }
            else if (i >= 4)
            {
                if (random < list[i] *  (1f + 属性config.仙子总属性.宇品以上丹药概率/100f))
                {
                    return (QualityType)(i+1);
                }
            }
            else
            {
                if (random < list[i])
                {
                    return (QualityType)(i+1);
                }
            }
        }
        return QualityType.黄品;
    }

    // ============ 新的方法：按阶数获取炼制参数 ============
    /// <summary>炼丹等级要求：纯数值，与语言无关，委托原实现。</summary>
    public static long Get多语言炼丹等级要求(丹药Type type, int 阶数)
    {
        return Get炼丹等级要求(type, 阶数);
    }

    /// <summary>炼制经验：纯数值，与语言无关，委托原实现。</summary>
    public static float Get多语言炼制经验(丹药Type type, int 阶数)
    {
        return Get炼制经验(type, 阶数);
    }

    /// <summary>炼制时间：纯数值，与语言无关，委托原实现。</summary>
    public static float Get多语言炼制时间(丹药Type type, int 阶数)
    {
        return Get炼制时间(type, 阶数);
    }

    /// <summary>按阶数获取炼丹等级要求</summary>
    public static long Get炼丹等级要求(丹药Type type, int 阶数)
    {
        丹药类型 类型 = 丹药类型Dic[type];
        if (炼丹等级要求Dic.TryGetValue(类型, out var dic) && dic.TryGetValue(阶数, out var value))
            return value;
        return 0;
    }

    /// <summary>按阶数获取炼制经验</summary>
    public static float Get炼制经验(丹药Type type, int 阶数)
    {
        丹药类型 类型 = 丹药类型Dic[type];
        float 经验 = 0;
        if (炼丹经验Dic.TryGetValue(类型, out var dic) && dic.TryGetValue(阶数, out var v))
            经验 = v;
        return 经验 * (1f + 体质Config.当前体质总属性.炼丹经验加成 / 100f)
                   * (1f + 道场Config.供奉总属性.增加炼丹经验 / 100f)
                   * (1f + 属性config.仙子总属性.炼丹经验 / 100f);
    }

    /// <summary>按阶数获取炼制时间</summary>
    public static float Get炼制时间(丹药Type type, int 阶数)
    {
        丹药类型 类型 = 丹药类型Dic[type];
        float 系数 = 0;
        if (炼丹时间Dic.TryGetValue(类型, out var dic) && dic.TryGetValue(阶数, out var v))
            系数 = v;
        float 需要时间 = 属性config.每年秒数 * 系数;
        需要时间 /= (1f + 体质Config.当前体质总属性.炼丹速度 / 100f);
        需要时间 /= (1f + 道场Config.供奉总属性.炼丹速度 / 100f);
        需要时间 /= (1f + 属性config.仙子总属性.炼丹速度 / 100f);
        return 需要时间 / (1f + 体质Config.当前体质总属性.炼丹速度 / 100f);
    }

}
