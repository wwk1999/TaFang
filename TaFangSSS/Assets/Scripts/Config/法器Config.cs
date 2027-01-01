using System;
using System.Collections.Generic;
using Config;
using UnityEngine;
using Random = UnityEngine.Random;

public class 法器打造Item
{
    public 法器Type 法器Type;
    public QualityType 品质;
    // 默认1阶：旧存档无阶数字段时反序列化会保留字段初始值，避免出现0阶
    public int 阶数 = 1;
    public int count;
    public float 进度;
}

/// <summary>
/// 法器基础类型（仅含职业+部位，不含品质和阶数）
/// </summary>
public enum 法器Type
{
    None,

    // ============== 1. 战士 ==============
    战士武器,
    战士头盔,
    战士衣服,
    战士鞋子,

    // ============== 2. 控制 ==============
    控制武器,
    控制头盔,
    控制衣服,
    控制鞋子,

    // ============== 3. 辅助 ==============
    辅助武器,
    辅助头盔,
    辅助衣服,
    辅助鞋子,

    // ============== 4. 射手 ==============
    射手武器,
    射手头盔,
    射手衣服,
    射手鞋子,

    // ============== 5. 法师 ==============
    法师武器,
    法师头盔,
    法师衣服,
    法师鞋子,
}

public class 法器附加属性品质type
{
    public 法器附加属性Type 法器附加属性Type { get; set; }
    public int 阶数 { get; set; }

    public override bool Equals(object obj)
    {
        if (obj == null || GetType() != obj.GetType())
            return false;
        法器附加属性品质type other = (法器附加属性品质type)obj;
        return 法器附加属性Type == other.法器附加属性Type && 阶数 == other.阶数;
    }

    public override int GetHashCode()
    {
        unchecked
        {
            int hash = 17;
            hash = hash * 31 + 法器附加属性Type.GetHashCode();
            hash = hash * 31 + 阶数.GetHashCode();
            return hash;
        }
    }
}

public enum 法器附加属性Type
{
    None,
    暴击率,
    暴击伤害,
    火焰伤害,
    雷电伤害,
    黑暗伤害,
    冰霜伤害,
    物理伤害,
    最终伤害,
    普通怪增伤,
    精英怪增伤,
    首领怪增伤,
    火焰穿透,
    雷电穿透,
    物理穿透,
    冰霜穿透,
    黑暗穿透,
}

public enum 法器类型
{
    None,
    武器,
    衣服,
    头盔,
    鞋子,
}

public class 法器附加属性值
{
    public 法器附加属性Type 法器附加属性Type;
    public float count;
    public bool 锁 = false;
    public bool 无暇 = false;
}

public class 法器
{
    public 法器Type 法器Type;
    public QualityType 品质;
    // 默认1阶：旧存档无阶数字段时反序列化会保留字段初始值，避免0阶导致背包/分解/洗练异常
    public int 阶数 = 1;
    public List<法器附加属性值> list = new List<法器附加属性值>();
    public List<仙石> 仙石list = new List<仙石>();
    public HeroType HeroType = HeroType.None;
    public 符文 符文 = new 符文();
    public int 魂器等级;
    public float 魂器经验;
}

public class 法器属性
{
    public float 暴击率;
    public float 暴击伤害;
    public float 火焰伤害;
    public float 雷电伤害;
    public float 黑暗伤害;
    public float 冰霜伤害;
    public float 物理伤害;
    public float 最终伤害;
    public float 普通怪增伤;
    public float 精英怪增伤;
    public float 首领怪增伤;
    public float 火焰穿透;
    public float 雷电穿透;
    public float 物理穿透;
    public float 冰霜穿透;
    public float 黑暗穿透;

    public static 法器属性 operator +(法器属性 a, 法器属性 b)
    {
        if (a == null || b == null) return null;
        return new 法器属性
        {
            暴击率 = a.暴击率 + b.暴击率,
            暴击伤害 = a.暴击伤害 + b.暴击伤害,
            火焰伤害 = a.火焰伤害 + b.火焰伤害,
            雷电伤害 = a.雷电伤害 + b.雷电伤害,
            黑暗伤害 = a.黑暗伤害 + b.黑暗伤害,
            冰霜伤害 = a.冰霜伤害 + b.冰霜伤害,
            物理伤害 = a.物理伤害 + b.物理伤害,
            最终伤害 = a.最终伤害 + b.最终伤害,
            普通怪增伤 = a.普通怪增伤 + b.普通怪增伤,
            精英怪增伤 = a.精英怪增伤 + b.精英怪增伤,
            首领怪增伤 = a.首领怪增伤 + b.首领怪增伤,
            火焰穿透 = a.火焰穿透 + b.火焰穿透,
            雷电穿透 = a.雷电穿透 + b.雷电穿透,
            物理穿透 = a.物理穿透 + b.物理穿透,
            冰霜穿透 = a.冰霜穿透 + b.冰霜穿透,
            黑暗穿透 = a.黑暗穿透 + b.黑暗穿透,
        };
    }

    public static 法器属性 operator *(法器属性 a, float scalar)
    {
        if (a == null) return null;
        return new 法器属性
        {
            暴击率 = a.暴击率 * scalar,
            暴击伤害 = a.暴击伤害 * scalar,
            火焰伤害 = a.火焰伤害 * scalar,
            雷电伤害 = a.雷电伤害 * scalar,
            黑暗伤害 = a.黑暗伤害 * scalar,
            冰霜伤害 = a.冰霜伤害 * scalar,
            物理伤害 = a.物理伤害 * scalar,
            最终伤害 = a.最终伤害 * scalar,
            普通怪增伤 = a.普通怪增伤 * scalar,
            精英怪增伤 = a.精英怪增伤 * scalar,
            首领怪增伤 = a.首领怪增伤 * scalar,
            火焰穿透 = a.火焰穿透 * scalar,
            雷电穿透 = a.雷电穿透 * scalar,
            物理穿透 = a.物理穿透 * scalar,
            冰霜穿透 = a.冰霜穿透 * scalar,
            黑暗穿透 = a.黑暗穿透 * scalar,
        };
    }

    public static 法器属性 operator *(float scalar, 法器属性 a)
    {
        return a * scalar;
    }

    public void 清零()
    {
        暴击率 = 0;
        暴击伤害 = 0;
        火焰伤害 = 0;
        雷电伤害 = 0;
        黑暗伤害 = 0;
        冰霜伤害 = 0;
        物理伤害 = 0;
        最终伤害 = 0;
        普通怪增伤 = 0;
        精英怪增伤 = 0;
        首领怪增伤 = 0;
        火焰穿透 = 0;
        雷电穿透 = 0;
        物理穿透 = 0;
        冰霜穿透 = 0;
        黑暗穿透 = 0;
    }
}

public enum 法器材料Type
{
    None,
    铁,
    石,
    羽,
    砂,
}

public class 法器材料
{
    public 法器材料Type 法器材料Type;
    public int 阶数;
}

public class 法器Config
{
    // ==================== 概率与倍率 ====================

    /// <summary>
    /// 法器打造品质概率（按阶数，万分比累计阈值，从黄品到荒品顺序）
    /// </summary>
    public static Dictionary<int, List<float>> 法器打造品质概率 = new Dictionary<int, List<float>>()
    {
        { 1, new List<float>() { 10000, 3000, 1000, 0, 0, 0, 0, 0 } },
        { 2, new List<float>() { 10000, 5000, 2000, 0, 0, 0, 0, 0 } },
        { 3, new List<float>() { 10000, 7000, 3000, 500, 0, 0, 0, 0 }},
        { 4, new List<float>() { 10000, 9000, 4000, 1000, 0, 0, 0, 0 } },
        { 5, new List<float>() { 10000, 10000, 5000, 1500, 0, 0, 0, 0 } },
        { 6, new List<float>() { 10000, 10000, 6000, 2000, 200, 0, 0, 0 } },
        { 7, new List<float>() { 10000, 10000, 7000, 2500, 400, 0, 0, 0 } },
        { 8, new List<float>() { 10000, 10000, 8000, 3000, 600, 50, 0, 0 } },
        { 9, new List<float>() { 10000, 10000, 9000, 3500, 800, 100, 0, 0 } },
        { 10, new List<float>() { 10000, 10000, 8000, 3000, 600, 150, 0, 0 } },
        { 11, new List<float>() { 10000, 10000, 10000,4000, 1000,250, 20, 0 } },
        { 12, new List<float>() { 10000, 10000, 10000, 5000, 1400, 350, 50, 0 } },
        { 13, new List<float>() { 10000, 10000, 10000, 6000, 1800, 500, 100, 0 } },
        { 14, new List<float>() { 10000, 10000, 10000, 10000, 2200, 800, 200, 10 } },
        { 15, new List<float>() { 10000, 10000, 10000, 10000, 2600, 1200, 300, 20 } },
        { 16, new List<float>() { 10000, 10000, 10000, 10000, 3000, 1600, 500, 30 } },
    };
    /// <summary>
    /// 法器品质倍率（基础值乘此倍率）
    /// </summary>
    public static Dictionary<QualityType, float> 法器品质倍率 = new Dictionary<QualityType, float>()
    {
        { QualityType.黄品 ,1},
        { QualityType.玄品 ,1.5f},
        { QualityType.地品 ,2},
        { QualityType.天品 ,4},
        { QualityType.宇品 ,10},
        { QualityType.宙品 ,100},
        { QualityType.洪品 ,1000},
        { QualityType.荒品 ,10000},
    };

    public static Dictionary<法器类型, string> 法器类型String = new Dictionary<法器类型, string>()
    {
        { 法器类型.头盔 ,"头盔"},
        { 法器类型.武器 ,"武器"},
        { 法器类型.衣服 ,"衣服"},
        { 法器类型.鞋子 ,"鞋子"},
    };

    /// <summary>
    /// 法器打造时间（单位：道年），只与阶数有关；品质在打造完成后随机赋予
    /// </summary>
    public static Dictionary<int, float> 法器打造时间 = new Dictionary<int, float>()
    {
        { 1 ,0.01f},
        { 2 ,0.02f},
        { 3 ,0.05f},
        { 4 ,0.1f},
        { 5 ,0.2f},
        { 6 ,0.35f},
        { 7 ,0.55f},
        { 8 ,0.8f},
        { 9 ,1.1f},
        { 10 ,1.5f},
        { 11 ,2f},
        { 12 ,2.6f},
        { 13 ,3.3f},
        { 14 ,4.1f},
        { 15 ,5f},
        { 16 ,6f},
    };

    // ==================== 材料配置 ====================

    public static Dictionary<法器类型, List<法器材料Type>> 法器材料Dic = new Dictionary<法器类型, List<法器材料Type>>()
    {
        { 法器类型.武器 ,new List<法器材料Type>() { 法器材料Type.铁 ,法器材料Type.石}},
        { 法器类型.衣服 ,new List<法器材料Type>() { 法器材料Type.羽 ,法器材料Type.砂}},
        { 法器类型.头盔 ,new List<法器材料Type>() { 法器材料Type.铁 ,法器材料Type.砂}},
        { 法器类型.鞋子 ,new List<法器材料Type>() { 法器材料Type.羽 ,法器材料Type.石}},
    };

    public static Dictionary<法器材料Type, string[]> 材料名称 = new Dictionary<法器材料Type, string[]>()
    {
        { 法器材料Type.铁, new[]{ "凡铁", "精铁", "墨铁", "寒铁", "地火精金", "星辰铁", "鸿蒙紫铁", "混沌神铁", "太虚玄铁", "鸿蒙精铁", "混沌原铁", "造化神铁", "太初玄铁", "先天道铁", "无极圣铁", "大道仙铁" } },
        { 法器材料Type.砂, new[]{ "粗砂", "细砂", "灵砂", "星辰砂", "地脉砂", "玄天砂", "鸿蒙砂", "混沌砂", "太虚灵砂", "鸿蒙精砂", "混沌原砂", "造化神砂", "太初元砂", "先天道砂", "无极圣砂", "大道仙砂" } },
        { 法器材料Type.石, new[]{ "顽石", "硬石", "灵玉", "玄龟石", "地脉晶", "星辰石", "鸿蒙石", "混沌石", "太虚灵石", "鸿蒙晶石", "混沌原石", "造化神石", "太初元石", "先天道石", "无极圣石", "大道仙石" } },
        { 法器材料Type.羽, new[]{ "凡羽", "轻羽", "风灵羽", "云纹羽", "灵鹤羽", "鲲鹏羽", "鸿蒙羽", "混沌羽", "太虚无羽", "鸿蒙精羽", "混沌原羽", "造化神羽", "太初元羽", "先天道羽", "无极圣羽", "大道仙羽" } },
    };

    public static string Get多语言法器材料Name(法器材料Type 法器材料Type, int 阶数)
    {
        if (阶数 < 1 || 阶数 > 16) return string.Empty;
        if (多语言材料名称.TryGetValue(法器材料Type, out var names) && names != null && 阶数 - 1 < names.Length)
        {
            return 多语言Config.Get多语言阶数(阶数) + "·" + 取多语言(names[阶数 - 1]);
        }
        return Get法器材料Name(法器材料Type, 阶数);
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

    public static Dictionary<法器材料Type, 语言Key[]> 多语言材料名称 = new Dictionary<法器材料Type, 语言Key[]>()
    {
        { 法器材料Type.铁, new[]
        {
            new 语言Key(){ 简体中文 = "凡铁", 繁体中文 = "凡鐵", 英文 = "Common Iron", 日文 = "凡鉄", 韩文 = "범철", 泰文 = "เหล็กสามัญ" },
            new 语言Key(){ 简体中文 = "精铁", 繁体中文 = "精鐵", 英文 = "Fine Iron", 日文 = "精鉄", 韩文 = "정철", 泰文 = "เหล็กละเอียด" },
            new 语言Key(){ 简体中文 = "墨铁", 繁体中文 = "墨鐵", 英文 = "Ink Iron", 日文 = "墨鉄", 韩文 = "묵철", 泰文 = "เหล็กหมึก" },
            new 语言Key(){ 简体中文 = "寒铁", 繁体中文 = "寒鐵", 英文 = "Frost Iron", 日文 = "寒鉄", 韩文 = "한철", 泰文 = "เหล็กหนาว" },
            new 语言Key(){ 简体中文 = "地火精金", 繁体中文 = "地火精金", 英文 = "Earthfire Gold", 日文 = "地火精金", 韩文 = "지화정금", 泰文 = "ทองคำจากไฟใต้ดิน" },
            new 语言Key(){ 简体中文 = "星辰铁", 繁体中文 = "星辰鐵", 英文 = "Star Iron", 日文 = "星辰鉄", 韩文 = "성진철", 泰文 = "เหล็กจากดาว" },
            new 语言Key(){ 简体中文 = "鸿蒙紫铁", 繁体中文 = "鴻蒙紫鐵", 英文 = "Hongmeng Purple Iron", 日文 = "鸿蒙紫鉄", 韩文 = "홍몽자철", 泰文 = "เหล็กสีม่วงบรรพกาล" },
            new 语言Key(){ 简体中文 = "混沌神铁", 繁体中文 = "混沌神鐵", 英文 = "Chaos Divine Iron", 日文 = "混沌神鉄", 韩文 = "혼돈신철", 泰文 = "เหล็กเทพแห่งความโกลาหล" },
            new 语言Key(){ 简体中文 = "太虚玄铁", 繁体中文 = "太虛玄鐵", 英文 = "Void Mystic Iron", 日文 = "太虚玄鉄", 韩文 = "태허현철", 泰文 = "เหล็กลี้ลับแห่งสุญญะ" },
            new 语言Key(){ 简体中文 = "鸿蒙精铁", 繁体中文 = "鴻蒙精鐵", 英文 = "Hongmeng Fine Iron", 日文 = "鸿蒙精鉄", 韩文 = "홍몽정철", 泰文 = "เหล็กละเอียดบรรพกาล" },
            new 语言Key(){ 简体中文 = "混沌原铁", 繁体中文 = "混沌原鐵", 英文 = "Chaos Prime Iron", 日文 = "混沌原鉄", 韩文 = "혼돈원철", 泰文 = "เหล็กต้นฉบับความโกลาหล" },
            new 语言Key(){ 简体中文 = "造化神铁", 繁体中文 = "造化神鐵", 英文 = "Creation Divine Iron", 日文 = "造化神鉄", 韩文 = "조화신철", 泰文 = "เหล็กเทพแห่งการสร้างสรรค์" },
            new 语言Key(){ 简体中文 = "太初玄铁", 繁体中文 = "太初玄鐵", 英文 = "Primordial Mystic Iron", 日文 = "太初玄鉄", 韩文 = "태초현철", 泰文 = "เหล็กลี้ลับดึกดำบรรพ์" },
            new 语言Key(){ 简体中文 = "先天道铁", 繁体中文 = "先天道鐵", 英文 = "Innate Dao Iron", 日文 = "先天道鉄", 韩文 = "선천도철", 泰文 = "เหล็กเต๋ากำเนิดมา" },
            new 语言Key(){ 简体中文 = "无极圣铁", 繁体中文 = "無極聖鐵", 英文 = "Boundless Divine Iron", 日文 = "無極聖鉄", 韩文 = "무극성철", 泰文 = "เหล็กศักดิ์สิทธิ์ไร้ขอบ" },
            new 语言Key(){ 简体中文 = "大道仙铁", 繁体中文 = "大道仙鐵", 英文 = "Dao Immortal Iron", 日文 = "大道仙鉄", 韩文 = "대도선철", 泰文 = "เหล็กเซียนแห่งเต๋า" },
        }},
        { 法器材料Type.石, new[]
        {
            new 语言Key(){ 简体中文 = "顽石", 繁体中文 = "頑石", 英文 = "Stubborn Stone", 日文 = "頑石", 韩文 = "완석", 泰文 = "หินดื้อ" },
            new 语言Key(){ 简体中文 = "硬石", 繁体中文 = "硬石", 英文 = "Hard Stone", 日文 = "硬石", 韩文 = "경석", 泰文 = "หินแข็ง" },
            new 语言Key(){ 简体中文 = "灵玉", 繁体中文 = "靈玉", 英文 = "Spirit Jade", 日文 = "霊玉", 韩文 = "영옥", 泰文 = "หยกมวิญญาณ" },
            new 语言Key(){ 简体中文 = "玄龟石", 繁体中文 = "玄龜石", 英文 = "Mystic Turtle Stone", 日文 = "玄亀石", 韩文 = "현구석", 泰文 = "หินเต่าลี้ลับ" },
            new 语言Key(){ 简体中文 = "地脉晶", 繁体中文 = "地脈晶", 英文 = "Earthvein Crystal", 日文 = "地脈晶", 韩文 = "지맥정", 泰文 = "ผลึกแผ่นดิน" },
            new 语言Key(){ 简体中文 = "星辰石", 繁体中文 = "星辰石", 英文 = "Star Stone", 日文 = "星辰石", 韩文 = "성진석", 泰文 = "หินจากดาว" },
            new 语言Key(){ 简体中文 = "鸿蒙石", 繁体中文 = "鴻蒙石", 英文 = "Hongmeng Stone", 日文 = "鸿蒙石", 韩文 = "홍몽석", 泰文 = "หินบรรพกาล" },
            new 语言Key(){ 简体中文 = "混沌石", 繁体中文 = "混沌石", 英文 = "Chaos Stone", 日文 = "混沌石", 韩文 = "혼돈석", 泰文 = "หินความโกลาหล" },
            new 语言Key(){ 简体中文 = "太虚灵石", 繁体中文 = "太虛靈石", 英文 = "Void Spirit Stone", 日文 = "太虚霊石", 韩文 = "태허영석", 泰文 = "หินวิญญาณแห่งสุญญะ" },
            new 语言Key(){ 简体中文 = "鸿蒙晶石", 繁体中文 = "鴻蒙晶石", 英文 = "Hongmeng Crystal", 日文 = "鸿蒙晶石", 韩文 = "홍몽정석", 泰文 = "ผลึกบรรพกาล" },
            new 语言Key(){ 简体中文 = "混沌原石", 繁体中文 = "混沌原石", 英文 = "Chaos Prime Stone", 日文 = "混沌原石", 韩文 = "혼돈원석", 泰文 = "หินต้นฉบับความโกลาหล" },
            new 语言Key(){ 简体中文 = "造化神石", 繁体中文 = "造化神石", 英文 = "Creation Divine Stone", 日文 = "造化神石", 韩文 = "조화신석", 泰文 = "หินเทพแห่งการสร้างสรรค์" },
            new 语言Key(){ 简体中文 = "太初元石", 繁体中文 = "太初元石", 英文 = "Primordial Origin Stone", 日文 = "太初元石", 韩文 = "태초원석", 泰文 = "หินต้นกำเนิดดึกดำบรรพ์" },
            new 语言Key(){ 简体中文 = "先天道石", 繁体中文 = "先天道石", 英文 = "Innate Dao Stone", 日文 = "先天道石", 韩文 = "선천도석", 泰文 = "หินเต๋ากำเนิดมา" },
            new 语言Key(){ 简体中文 = "无极圣石", 繁体中文 = "無極聖石", 英文 = "Boundless Divine Stone", 日文 = "無極聖石", 韩文 = "무극성석", 泰文 = "หินศักดิ์สิทธิ์ไร้ขอบ" },
            new 语言Key(){ 简体中文 = "大道仙石", 繁体中文 = "大道仙石", 英文 = "Dao Immortal Stone", 日文 = "大道仙石", 韩文 = "대도선석", 泰文 = "หินเซียนแห่งเต๋า" },
        }},
        { 法器材料Type.羽, new[]
        {
            new 语言Key(){ 简体中文 = "凡羽", 繁体中文 = "凡羽", 英文 = "Common Feather", 日文 = "凡羽", 韩文 = "범우", 泰文 = "ขนสามัญ" },
            new 语言Key(){ 简体中文 = "轻羽", 繁体中文 = "輕羽", 英文 = "Light Feather", 日文 = "軽羽", 韩文 = "경우", 泰文 = "ขนเบา" },
            new 语言Key(){ 简体中文 = "风灵羽", 繁体中文 = "風靈羽", 英文 = "Wind Spirit Feather", 日文 = "風霊羽", 韩文 = "풍영우", 泰文 = "ขนพลังลม" },
            new 语言Key(){ 简体中文 = "云纹羽", 繁体中文 = "雲紋羽", 英文 = "Cloudpattern Feather", 日文 = "雲紋羽", 韩文 = "운문우", 泰文 = "ขนลายเมฆ" },
            new 语言Key(){ 简体中文 = "灵鹤羽", 繁体中文 = "靈鶴羽", 英文 = "Spirit Crane Feather", 日文 = "霊鶴羽", 韩文 = "영학우", 泰文 = "ขนกระเรียนวิญญาณ" },
            new 语言Key(){ 简体中文 = "鲲鹏羽", 繁体中文 = "鯤鵬羽", 英文 = "Kunpeng Feather", 日文 = "鲲鹏羽", 韩文 = "곤붕우", 泰文 = "ขนอสุรกาย" },
            new 语言Key(){ 简体中文 = "鸿蒙羽", 繁体中文 = "鴻蒙羽", 英文 = "Hongmeng Feather", 日文 = "鸿蒙羽", 韩文 = "홍몽우", 泰文 = "ขนบรรพกาล" },
            new 语言Key(){ 简体中文 = "混沌羽", 繁体中文 = "混沌羽", 英文 = "Chaos Feather", 日文 = "混沌羽", 韩文 = "혼돈우", 泰文 = "ขนความโกลาหล" },
            new 语言Key(){ 简体中文 = "太虚无羽", 繁体中文 = "太虛無羽", 英文 = "Void Ethereal Feather", 日文 = "太虚無羽", 韩文 = "태허무우", 泰文 = "ขนอมตะแห่งสุญญะ" },
            new 语言Key(){ 简体中文 = "鸿蒙精羽", 繁体中文 = "鴻蒙精羽", 英文 = "Hongmeng Fine Feather", 日文 = "鸿蒙精羽", 韩文 = "홍몽정우", 泰文 = "ขนละเอียดบรรพกาล" },
            new 语言Key(){ 简体中文 = "混沌原羽", 繁体中文 = "混沌原羽", 英文 = "Chaos Prime Feather", 日文 = "混沌原羽", 韩文 = "혼돈원우", 泰文 = "ขนต้นฉบับความโกลาหล" },
            new 语言Key(){ 简体中文 = "造化神羽", 繁体中文 = "造化神羽", 英文 = "Creation Divine Feather", 日文 = "造化神羽", 韩文 = "조화신우", 泰文 = "ขนเทพแห่งการสร้างสรรค์" },
            new 语言Key(){ 简体中文 = "太初元羽", 繁体中文 = "太初元羽", 英文 = "Primordial Origin Feather", 日文 = "太初元羽", 韩文 = "태초원우", 泰文 = "ขนต้นกำเนิดดึกดำบรรพ์" },
            new 语言Key(){ 简体中文 = "先天道羽", 繁体中文 = "先天道羽", 英文 = "Innate Dao Feather", 日文 = "先天道羽", 韩文 = "선천도우", 泰文 = "ขนเต๋ากำเนิดมา" },
            new 语言Key(){ 简体中文 = "无极圣羽", 繁体中文 = "無極聖羽", 英文 = "Boundless Divine Feather", 日文 = "無極聖羽", 韩文 = "무극성우", 泰文 = "ขนศักดิ์สิทธิ์ไร้ขอบ" },
            new 语言Key(){ 简体中文 = "大道仙羽", 繁体中文 = "大道仙羽", 英文 = "Dao Immortal Feather", 日文 = "大道仙羽", 韩文 = "대도선우", 泰文 = "ขนเซียนแห่งเต๋า" },
        }},
        { 法器材料Type.砂, new[]
        {
            new 语言Key(){ 简体中文 = "粗砂", 繁体中文 = "粗砂", 英文 = "Coarse Sand", 日文 = "粗砂", 韩文 = "조사", 泰文 = "ทรายหยาบ" },
            new 语言Key(){ 简体中文 = "细砂", 繁体中文 = "細砂", 英文 = "Fine Sand", 日文 = "細砂", 韩文 = "세사", 泰文 = "ทรายละเอียด" },
            new 语言Key(){ 简体中文 = "灵砂", 繁体中文 = "靈砂", 英文 = "Spirit Sand", 日文 = "霊砂", 韩文 = "영사", 泰文 = "ทรายวิญญาณ" },
            new 语言Key(){ 简体中文 = "星辰砂", 繁体中文 = "星辰砂", 英文 = "Star Sand", 日文 = "星辰砂", 韩文 = "성진사", 泰文 = "ทรายจากดาว" },
            new 语言Key(){ 简体中文 = "地脉砂", 繁体中文 = "地脈砂", 英文 = "Earthvein Sand", 日文 = "地脈砂", 韩文 = "지맥사", 泰文 = "ทรายแผ่นดิน" },
            new 语言Key(){ 简体中文 = "玄天砂", 繁体中文 = "玄天砂", 英文 = "Mystic Heaven Sand", 日文 = "玄天砂", 韩文 = "현천사", 泰文 = "ทรายสวรรค์ลี้ลับ" },
            new 语言Key(){ 简体中文 = "鸿蒙砂", 繁体中文 = "鴻蒙砂", 英文 = "Hongmeng Sand", 日文 = "鸿蒙砂", 韩文 = "홍몽사", 泰文 = "ทรายบรรพกาล" },
            new 语言Key(){ 简体中文 = "混沌砂", 繁体中文 = "混沌砂", 英文 = "Chaos Sand", 日文 = "混沌砂", 韩文 = "혼돈사", 泰文 = "ทรายความโกลาหล" },
            new 语言Key(){ 简体中文 = "太虚灵砂", 繁体中文 = "太虛靈砂", 英文 = "Void Spirit Sand", 日文 = "太虚霊砂", 韩文 = "태허영사", 泰文 = "ทรายวิญญาณแห่งสุญญะ" },
            new 语言Key(){ 简体中文 = "鸿蒙精砂", 繁体中文 = "鴻蒙精砂", 英文 = "Hongmeng Fine Sand", 日文 = "鸿蒙精砂", 韩文 = "홍몽정사", 泰文 = "ทรายละเอียดบรรพกาล" },
            new 语言Key(){ 简体中文 = "混沌原砂", 繁体中文 = "混沌原砂", 英文 = "Chaos Prime Sand", 日文 = "混沌原砂", 韩文 = "혼돈원사", 泰文 = "ทรายต้นฉบับความโกลาหล" },
            new 语言Key(){ 简体中文 = "造化神砂", 繁体中文 = "造化神砂", 英文 = "Creation Divine Sand", 日文 = "造化神砂", 韩文 = "조화신사", 泰文 = "ทรายเทพแห่งการสร้างสรรค์" },
            new 语言Key(){ 简体中文 = "太初元砂", 繁体中文 = "太初元砂", 英文 = "Primordial Origin Sand", 日文 = "太初元砂", 韩文 = "태초원사", 泰文 = "ทรายต้นกำเนิดดึกดำบรรพ์" },
            new 语言Key(){ 简体中文 = "先天道砂", 繁体中文 = "先天道砂", 英文 = "Innate Dao Sand", 日文 = "先天道砂", 韩文 = "선천도사", 泰文 = "ทรายเต๋ากำเนิดมา" },
            new 语言Key(){ 简体中文 = "无极圣砂", 繁体中文 = "無極聖砂", 英文 = "Boundless Divine Sand", 日文 = "無極聖砂", 韩文 = "무극성사", 泰文 = "ทรายศักดิ์สิทธิ์ไร้ขอบ" },
            new 语言Key(){ 简体中文 = "大道仙砂", 繁体中文 = "大道仙砂", 英文 = "Dao Immortal Sand", 日文 = "大道仙砂", 韩文 = "대도선사", 泰文 = "ทรายเซียนแห่งเต๋า" },
        }},
    };

    public static string Get法器材料Name(法器材料Type 法器材料Type, int 阶数)
    {
        if (阶数 < 1 || 阶数 > 16) return string.Empty;
        if (材料名称.TryGetValue(法器材料Type, out var names))
        {
            return 多语言Config.Get多语言阶数(阶数)+"·"+(names[阶数 - 1]);
        }
        return string.Empty;
    }

    public static Dictionary<法器材料Type, string[]> 材料描述 = new Dictionary<法器材料Type, string[]>()
    {
        { 法器材料Type.铁, new[]
        {
            "山间凡矿锤炼而成，质地粗粝，聊胜于无。",
            "凡铁百炼去芜存菁，锋芒初显。",
            "深埋幽谷，色沉如夜，坚逾精钢。",
            "采自极北玄冰之下，触之寒彻入骨。",
            "地肺熔岩中淬炼千年，赤纹隐现。",
            "陨星坠地所化，内蕴周天星辉。",
            "鸿蒙初判时凝结的神铁，紫气缭绕。",
            "混沌之气孕化而成，万法难侵。",
            "采自太虚深处，似有若无，虚实难辨。",
            "鸿蒙紫铁千锤百炼，去尽杂质。",
            "混沌本源所聚，锻之则鸣若道音。",
            "夺天地造化而生，自成灵性。",
            "太初之时便已存在，历万劫而不磨。",
            "先天而生，通体铭刻天地纹路。",
            "无极之境孕育的圣物，坚不可摧。",
            "大道载体所化，一击可碎星辰。",
        } },
        { 法器材料Type.石, new[]
        {
            "山岩崩落的粗胚，磨之尚可用。",
            "山石中至坚者，刀砍不留痕。",
            "蕴微量灵气的玉石，温润生光。",
            "玄龟驮负之石，刻有先天卦纹。",
            "地脉灵气结晶，触之可感大地脉动。",
            "夜空星屑凝聚，暗夜自发微光。",
            "鸿蒙气息浸染之石，内藏一线生机。",
            "混沌漩涡中捞出，形质变幻不定。",
            "太虚裂隙边缘拾得，时隐时现。",
            "鸿蒙之气凝晶而成，剔透生辉。",
            "混沌未分的本原石胎，重若山岳。",
            "造化之力点化顽石，已通灵窍。",
            "太初元气固结，万物之母。",
            "先天道韵所钟，纹理暗合天道。",
            "无极圣地核心之石，圣威内敛。",
            "大道长河冲刷而成，握之可闻道音。",
        } },
        { 法器材料Type.羽, new[]
        {
            "凡鸟脱落之羽，轻飘无力。",
            "灵雀褪下的细羽，轻若无物。",
            "风灵鸟之羽，持之耳畔生风。",
            "云鹤之羽，天生云纹，不沾尘露。",
            "千年灵鹤尾羽，丹顶一点朱红。",
            "鲲鹏换羽时遗落，大如蒲扇。",
            "鸿蒙灵禽之羽，振之紫气东来。",
            "混沌神鸟之羽，五色迷离。",
            "太虚鸟脱落的虚羽，视之不见其形。",
            "鸿蒙灵禽本命精羽，光华内蕴。",
            "混沌神鸟初生之羽，蕴藏原初之力。",
            "造化神禽之羽，落地即生灵芝。",
            "太初第一只神鸟之羽，万羽之祖。",
            "先天道禽尾羽，挥动间道韵流转。",
            "无极圣禽之羽，圣人亦难求得。",
            "大道仙禽之羽，一羽可遮一方天。",
        } },
        { 法器材料Type.砂, new[]
        {
            "河床粗砂，淘之可得微末铁屑。",
            "淘洗百遍的细砂，莹白如雪。",
            "灵泉冲刷之砂，粒粒含光。",
            "星辉洒落沙洲所化，夜放银芒。",
            "地脉缝隙淘出，温润如脂。",
            "玄天罡风磨砺而成，锋利异常。",
            "鸿蒙紫气流散凝结，紫砂点点。",
            "混沌气旋中心的沉砂，重逾金铁。",
            "太虚幻境中的灵砂，虚实相生。",
            "鸿蒙砂淘尽杂质，颗颗晶莹。",
            "混沌本源沉底之砂，万法归源。",
            "造化伟力所聚，撒之可成山川。",
            "太初洪流的沉淀，岁月之痕。",
            "先天灵河之砂，水过留痕皆是道。",
            "无极圣河河底之砂，圣光氤氲。",
            "大道长河之底的仙砂，一粒一世界。",
        } },
    };

    /// <summary>法器材料描述：材料风味文字 + 用途（打造N阶法器所需的材料。）</summary>
    public static string Get法器材料描述(法器材料Type 法器材料Type, int 阶数)
    {
        string 描述 = string.Empty;
        if (阶数 >= 1 && 阶数 <= 16 && 材料描述.TryGetValue(法器材料Type, out var descs))
        {
            描述 = descs[阶数 - 1];
        }
        return 描述 + "打造" + 阶数 + "阶法器所需的材料。";
    }

    /// <summary>法器材料描述的多语言版本：风味文字 + 用途，简中保持原输出。</summary>
    public static string Get多语言法器材料描述(法器材料Type 法器材料Type, int 阶数)
    {
        if (PlayerData.S.当前语言 == 语言Type.简体中文)
            return Get法器材料描述(法器材料Type, 阶数);

        if (!材料风味多语言.TryGetValue(法器材料Type, out var 风味Key))
            return Get法器材料描述(法器材料Type, 阶数);
        string 风味 = 取多语言(风味Key);
        string 阶 = 取阶数后缀(阶数);
        switch (PlayerData.S.当前语言)
        {
            case 语言Type.繁体中文: return 风味 + "打造" + 阶 + "法器所需的材料。";
            case 语言Type.英文: return 风味 + " Material required to forge a " + 阶 + " artifact.";
            case 语言Type.日文: return 风味 + 阶 + "法器の鍛造に必要な材料。";
            case 语言Type.韩文: return 风味 + " " + 阶 + " 법기 제작에 필요한 재료.";
            case 语言Type.泰文: return 风味 + " วัสดุที่ใช้สร้างเครื่องราง" + 阶;
            default: return Get法器材料描述(法器材料Type, 阶数);
        }
    }

    private static readonly Dictionary<法器材料Type, 语言Key> 材料风味多语言 = new Dictionary<法器材料Type, 语言Key>()
    {
        { 法器材料Type.铁, new 语言Key(){ 简体中文="由地心玄铁淬炼而成。", 繁体中文="由地心玄鐵淬煉而成。", 英文="Refined from mystic iron of the earth's core.", 日文="地心の玄鉄を鍛え上げたもの。", 韩文="지심의 현철을 단련한 것.", 泰文="หลอมจากเหล็กวิเศษใจกลางโลก." } },
        { 法器材料Type.石, new 语言Key(){ 简体中文="蕴藏地脉灵气的晶石。", 繁体中文="蘊藏地脈靈氣的晶石。", 英文="Crystal stone holding earth-vein spirit qi.", 日文="地脈の霊気を宿す晶石。", 韩文="지맥의 영기를 품은 결정석.", 泰文="หินผลึกที่กักพลังวิญญาณเส้นแผ่นดิน." } },
        { 法器材料Type.羽, new 语言Key(){ 简体中文="灵禽脱落的翎羽，轻若浮云。", 繁体中文="靈禽脫落的翎羽，輕若浮雲。", 英文="A spirit bird's feather, light as a floating cloud.", 日文="霊禽の落とした羽根、浮雲のように軽い。", 韩文="영금이 떨군 깃털, 뜬구름처럼 가볍다.", 泰文="ขนนกวิญญาณ เบาดั่งเมฆลอย." } },
        { 法器材料Type.砂, new 语言Key(){ 简体中文="大河之底沉淀的灵砂。", 繁体中文="大河之底沉澱的靈砂。", 英文="Spirit sand settled at the river's bed.", 日文="大河の底に沈む霊砂。", 韩文="대하 바닥에 가라앉은 영사.", 泰文="ทรายวิญญาณที่ทับถมใต้แม่น้ำ." } },
    };

    /// <summary>阶数对应的品质档位：每2阶一个品质（1~2阶黄品、3~4阶玄品、5~6阶地品、…、15~16阶荒品）</summary>
    public static QualityType Get阶数对应品质(int 阶数)
    {
        return (QualityType)Mathf.Clamp(1 + (阶数 - 1) / 2, 1, 8);
    }

    public static string Get多语言法器Name(法器Type type, int 阶数)
    {
        // 各语言16阶专属名；简中分支直接复用原表，显示与旧版逐字一致
        if (多语言法器阶数名Dic.TryGetValue(type, out var names) && names != null && names.Length > 0)
        {
            int index = Mathf.Clamp(阶数, 1, names.Length) - 1;
            return names[index];
        }
        return Get法器Name(type, 阶数);
    }

    /// <summary>阶数后缀（含数字），与中文「N阶」结构对应。</summary>
    private static string 取阶数后缀(int 阶数)
    {
        int n = Mathf.Clamp(阶数, 1, 16);
        switch (PlayerData.S.当前语言)
        {
            case 语言Type.繁体中文: return n + "階";
            case 语言Type.英文: return "Tier " + n;
            case 语言Type.日文: return n + "段";
            case 语言Type.韩文: return n + "단계";
            case 语言Type.泰文: return "ขั้นที่ " + n;
            default: return n + "阶";
        }
    }

    public static Dictionary<法器Type, 语言Key> 多语言法器基础名Dic = new Dictionary<法器Type, 语言Key>()
    {
        // 战士
        { 法器Type.战士武器, new 语言Key(){ 简体中文 = "崩山剑", 繁体中文 = "崩山劍", 英文 = "Mountain Sword", 日文 = "崩山剣", 韩文 = "붕산검", 泰文 = "ดาบทลายภูเขา" } },
        { 法器Type.战士头盔, new 语言Key(){ 简体中文 = "镇岳盔", 繁体中文 = "鎮嶽盔", 英文 = "Peak Helm", 日文 = "鎮嶽兜", 韩文 = "진악투구", 泰文 = "หมวกยอดเขา" } },
        { 法器Type.战士衣服, new 语言Key(){ 简体中文 = "玄武铠", 繁体中文 = "玄武鎧", 英文 = "Xuanwu Armor", 日文 = "玄武鎧", 韩文 = "현무갑", 泰文 = "เกราะเสินอู่" } },
        { 法器Type.战士鞋子, new 语言Key(){ 简体中文 = "惊雷靴", 繁体中文 = "驚雷靴", 英文 = "Thunder Boots", 日文 = "驚雷靴", 韩文 = "경뢰화", 泰文 = "รองเท้าสายฟ้า" } },
        // 控制
        { 法器Type.控制武器, new 语言Key(){ 简体中文 = "镇魂铃", 繁体中文 = "鎮魂鈴", 英文 = "Soul Bell", 日文 = "鎮魂鈴", 韩文 = "진혼령", 泰文 = "กระดิ่งกักวิญญาณ" } },
        { 法器Type.控制头盔, new 语言Key(){ 简体中文 = "玄机帽", 繁体中文 = "玄機帽", 英文 = "Mystic Hat", 日文 = "玄機帽", 韩文 = "현기모", 泰文 = "หมวกพิศวง" } },
        { 法器Type.控制衣服, new 语言Key(){ 简体中文 = "缚星袍", 繁体中文 = "縛星袍", 英文 = "Starbind Robe", 日文 = "縛星袍", 韩文 = "박성포", 泰文 = "เสื้อคลุมพันธนาการดาว" } },
        { 法器Type.控制鞋子, new 语言Key(){ 简体中文 = "踏云靴", 繁体中文 = "踏雲靴", 英文 = "Cloud Boots", 日文 = "踏雲靴", 韩文 = "답운화", 泰文 = "รองเท้าเหยียบเมฆ" } },
        // 辅助
        { 法器Type.辅助武器, new 语言Key(){ 简体中文 = "回春杖", 繁体中文 = "回春杖", 英文 = "Healing Staff", 日文 = "回春杖", 韩文 = "회춘장", 泰文 = "คทาฟื้นฟู" } },
        { 法器Type.辅助头盔, new 语言Key(){ 简体中文 = "聚灵冠", 繁体中文 = "聚靈冠", 英文 = "Spirit Crown", 日文 = "聚霊冠", 韩文 = "취령관", 泰文 = "มงกุฎรวมวิญญาณ" } },
        { 法器Type.辅助衣服, new 语言Key(){ 简体中文 = "慈航衣", 繁体中文 = "慈航衣", 英文 = "Mercy Robe", 日文 = "慈航衣", 韩文 = "자항의", 泰文 = "อาภรณ์เมตตา" } },
        { 法器Type.辅助鞋子, new 语言Key(){ 简体中文 = "流云履", 繁体中文 = "流雲履", 英文 = "Drifting Boots", 日文 = "流雲履", 韩文 = "유운리", 泰文 = "รองเท้าเมฆลอย" } },
        // 射手
        { 法器Type.射手武器, new 语言Key(){ 简体中文 = "穿云弓", 繁体中文 = "穿雲弓", 英文 = "Cloudpiercer Bow", 日文 = "穿雲弓", 韩文 = "천운궁", 泰文 = "ธนูทะลุเมฆ" } },
        { 法器Type.射手头盔, new 语言Key(){ 简体中文 = "鹰眼盔", 繁体中文 = "鷹眼盔", 英文 = "Eagle Eye Helm", 日文 = "鷹眼兜", 韩文 = "응안투구", 泰文 = "หมวกตาเหยี่ยว" } },
        { 法器Type.射手衣服, new 语言Key(){ 简体中文 = "疾风甲", 繁体中文 = "疾風甲", 英文 = "Gale Armor", 日文 = "疾風甲", 韩文 = "질풍갑", 泰文 = "เกราะลมกรรโชก" } },
        { 法器Type.射手鞋子, new 语言Key(){ 简体中文 = "追电靴", 繁体中文 = "追電靴", 英文 = "Lightning Boots", 日文 = "追電靴", 韩文 = "추전화", 泰文 = "รองเท้าสายฟ้า" } },
        // 法师
        { 法器Type.法师武器, new 语言Key(){ 简体中文 = "引雷杖", 繁体中文 = "引雷杖", 英文 = "Thunder Staff", 日文 = "引雷杖", 韩文 = "인뢰장", 泰文 = "คทาสายฟ้า" } },
        { 法器Type.法师头盔, new 语言Key(){ 简体中文 = "凝神冠", 繁体中文 = "凝神冠", 英文 = "Focus Crown", 日文 = "凝神冠", 韩文 = "응신관", 泰文 = "มงกุฎสมาธิ" } },
        { 法器Type.法师衣服, new 语言Key(){ 简体中文 = "万象袍", 繁体中文 = "萬象袍", 英文 = "Myriad Robe", 日文 = "万象袍", 韩文 = "만상포", 泰文 = "เสื้อคลุมหมื่นลักษณ์" } },
        { 法器Type.法师鞋子, new 语言Key(){ 简体中文 = "凌波履", 繁体中文 = "凌波履", 英文 = "Wave Boots", 日文 = "凌波履", 韩文 = "능파리", 泰文 = "รองเท้าคลื่น" } },
    };

    public static string Get法器Name(法器Type type, int 阶数)
    {
        if (法器阶数名Dic.TryGetValue(type, out var names) && names != null)
        {
            int index = Mathf.Clamp(阶数, 1, names.Length) - 1;
            return names[index];
        }
        return string.Empty;
    }

    /// <summary>
    /// 获取打造指定法器（按阶数）所需的材料PropType列表
    /// 每种材料按阶数取 石N/铁N/羽N/砂N，每件每种材料各1个
    /// </summary>
    public static List<PropType> Get打造法器材料(法器Type type, int 阶数)
    {
        List<PropType> result = new List<PropType>();
        if (!法器类型Dic.TryGetValue(type, out var 法器类型)) return result;
        if (!法器材料Dic.TryGetValue(法器类型, out var 材料List)) return result;

        foreach (var 材料类型 in 材料List)
        {
            string propName = 材料类型.ToString() + 阶数;
            if (Enum.IsDefined(typeof(PropType), propName))
            {
                result.Add((PropType)Enum.Parse(typeof(PropType), propName));
            }
        }

        return result;
    }

    public static int Get最大打造数量(法器Type type, int 阶数)
    {
        if (type == 法器Type.None) return 0;
        int 最大数量 = int.MaxValue;
        foreach (var propType in Get打造法器材料(type, 阶数))
        {
            PlayerData.S.PropListDic.TryGetValue(propType, out float count);
            最大数量 = Math.Min(最大数量, Mathf.FloorToInt(count));
        }
        return 最大数量 == int.MaxValue ? 0 : 最大数量;
    }

    // ==================== 基础属性 ====================

    /// <summary>
    /// 16阶法器的基础最终伤害值（品质倍率在外层乘）
    /// </summary>
    public static Dictionary<int, float> 法器基础属性Dic = new Dictionary<int, float>()
    {
        { 1, 10 },
        { 2, 20 },
        { 3, 30 },
        { 4, 50 },
        { 5, 80 },
        { 6, 120 },
        { 7, 180 },
        { 8, 300 },
        { 9, 450 },
        { 10, 650 },
        { 11, 900 },
        { 12, 1200 },
        { 13, 1600 },
        { 14, 2100 },
        { 15, 2800 },
        { 16, 3600 },
    };

    public static float Get法器基础伤害(int 阶数, QualityType 品质)
    {
        if (法器基础属性Dic.TryGetValue(阶数, out var 基础值) && 法器品质倍率.TryGetValue(品质, out var 倍率))
        {
            return 基础值 * 倍率;
        }
        return 0;
    }

    // ==================== 法器属性计算 ====================

    public static 法器属性 Get英雄法器属性(HeroType heroType)
    {
        法器属性 法器属性 = new 法器属性();
        法器属性 衣服属性 = Get法器属性(PlayerData.S.HeroDataDic[heroType].衣服);
        法器属性 头盔属性 = Get法器属性(PlayerData.S.HeroDataDic[heroType].头盔);
        法器属性 鞋子属性 = Get法器属性(PlayerData.S.HeroDataDic[heroType].鞋子);
        法器属性 武器属性 = Get法器属性(PlayerData.S.HeroDataDic[heroType].武器);
        法器属性 = 衣服属性 + 头盔属性 + 鞋子属性 + 武器属性;
        return 法器属性 * (1f + 体质Config.当前体质总属性.法器效果加成 / 100f)
            * (1f + 属性config.仙子总属性.法器效果 / 100f);
    }

    public static 法器属性 Get法器属性(法器 法器)
    {
        法器属性 法器属性 = new 法器属性();
        if (法器 == null) return 法器属性;

        // 基础伤害 = 阶数基础值 × 品质倍率
        法器属性.最终伤害 += Get法器基础伤害(法器.阶数, 法器.品质);

        // 无暇套装加成
        int count = 0;
        float 无暇加成 = 0;
        foreach (var item in 法器.list)
        {
            if (item != null && item.无暇) count++;
        }
        if (count >= 8) 无暇加成 = EquipConfig.无暇套装加成3 / 100f;
        else if (count >= 6) 无暇加成 = EquipConfig.无暇套装加成2 / 100f;
        else if (count >= 4) 无暇加成 = EquipConfig.无暇套装加成1 / 100f;

        foreach (var item in 法器.list)
        {
            if (item == null) continue;
            float 品质倍率 = 法器品质倍率[法器.品质];
            switch (item.法器附加属性Type)
            {
                case 法器附加属性Type.暴击率:
                    法器属性.暴击率 += item.count * 品质倍率 * (item.无暇 ? (1f + EquipConfig.无暇词条加成) : 1f) * (1f + 无暇加成) * (1f + 法器.魂器等级 / 100f);
                    break;
                case 法器附加属性Type.暴击伤害:
                    法器属性.暴击伤害 += item.count * 品质倍率 * (item.无暇 ? (1f + EquipConfig.无暇词条加成) : 1f) * (1f + 无暇加成) * (1f + 法器.魂器等级 / 100f);
                    break;
                case 法器附加属性Type.火焰伤害:
                    法器属性.火焰伤害 += item.count * 品质倍率 * (item.无暇 ? (1f + EquipConfig.无暇词条加成) : 1f) * (1f + 无暇加成) * (1f + 法器.魂器等级 / 100f);
                    break;
                case 法器附加属性Type.雷电伤害:
                    法器属性.雷电伤害 += item.count * 品质倍率 * (item.无暇 ? (1f + EquipConfig.无暇词条加成) : 1f) * (1f + 无暇加成) * (1f + 法器.魂器等级 / 100f);
                    break;
                case 法器附加属性Type.黑暗伤害:
                    法器属性.黑暗伤害 += item.count * 品质倍率 * (item.无暇 ? (1f + EquipConfig.无暇词条加成) : 1f) * (1f + 无暇加成) * (1f + 法器.魂器等级 / 100f);
                    break;
                case 法器附加属性Type.冰霜伤害:
                    法器属性.冰霜伤害 += item.count * 品质倍率 * (item.无暇 ? (1f + EquipConfig.无暇词条加成) : 1f) * (1f + 无暇加成) * (1f + 法器.魂器等级 / 100f);
                    break;
                case 法器附加属性Type.物理伤害:
                    法器属性.物理伤害 += item.count * 品质倍率 * (item.无暇 ? (1f + EquipConfig.无暇词条加成) : 1f) * (1f + 无暇加成) * (1f + 法器.魂器等级 / 100f);
                    break;
                case 法器附加属性Type.最终伤害:
                    法器属性.最终伤害 += item.count * 品质倍率 * (item.无暇 ? (1f + EquipConfig.无暇词条加成) : 1f) * (1f + 无暇加成) * (1f + 法器.魂器等级 / 100f);
                    break;
                case 法器附加属性Type.普通怪增伤:
                    法器属性.普通怪增伤 += item.count * 品质倍率 * (item.无暇 ? (1f + EquipConfig.无暇词条加成) : 1f) * (1f + 无暇加成) * (1f + 法器.魂器等级 / 100f);
                    break;
                case 法器附加属性Type.精英怪增伤:
                    法器属性.精英怪增伤 += item.count * 品质倍率 * (item.无暇 ? (1f + EquipConfig.无暇词条加成) : 1f) * (1f + 无暇加成) * (1f + 法器.魂器等级 / 100f);
                    break;
                case 法器附加属性Type.首领怪增伤:
                    法器属性.首领怪增伤 += item.count * 品质倍率 * (item.无暇 ? (1f + EquipConfig.无暇词条加成) : 1f) * (1f + 无暇加成) * (1f + 法器.魂器等级 / 100f);
                    break;
                case 法器附加属性Type.火焰穿透:
                    法器属性.火焰穿透 += item.count * 品质倍率 * (item.无暇 ? (1f + EquipConfig.无暇词条加成) : 1f) * (1f + 无暇加成) * (1f + 法器.魂器等级 / 100f);
                    break;
                case 法器附加属性Type.雷电穿透:
                    法器属性.雷电穿透 += item.count * 品质倍率 * (item.无暇 ? (1f + EquipConfig.无暇词条加成) : 1f) * (1f + 无暇加成) * (1f + 法器.魂器等级 / 100f);
                    break;
                case 法器附加属性Type.物理穿透:
                    法器属性.物理穿透 += item.count * 品质倍率 * (item.无暇 ? (1f + EquipConfig.无暇词条加成) : 1f) * (1f + 无暇加成) * (1f + 法器.魂器等级 / 100f);
                    break;
                case 法器附加属性Type.冰霜穿透:
                    法器属性.冰霜穿透 += item.count * 品质倍率 * (item.无暇 ? (1f + EquipConfig.无暇词条加成) : 1f) * (1f + 无暇加成) * (1f + 法器.魂器等级 / 100f);
                    break;
                case 法器附加属性Type.黑暗穿透:
                    法器属性.黑暗穿透 += item.count * 品质倍率 * (item.无暇 ? (1f + EquipConfig.无暇词条加成) : 1f) * (1f + 无暇加成) * (1f + 法器.魂器等级 / 100f);
                    break;
                case 法器附加属性Type.None:
                default:
                    break;
            }
        }

        // 仙石加成
        float 仙石效果 = 仙石Config.Get法器仙石效果(法器);
        foreach (var 仙石 in 法器.仙石list)
        {
            if (仙石.type == 仙石Type.None) continue;
            foreach (var item in 仙石.list)
            {
                if (item == null) continue;
                // 仙石词条按仙石自身品质倍率结算，不再跟随宿主法器品质
                float 品质倍率 = Get品质倍数(仙石Config.仙石品质倍数List, 仙石.quality);
                switch (item.法器附加属性Type)
                {
                    case 法器附加属性Type.暴击率:
                        法器属性.暴击率 += item.count * 品质倍率 * (item.无暇 ? (1f + EquipConfig.无暇词条加成) : 1f) * (1 + 仙石效果 / 100f) * (1f + 法器.魂器等级 / 100f);
                        break;
                    case 法器附加属性Type.暴击伤害:
                        法器属性.暴击伤害 += item.count * 品质倍率 * (item.无暇 ? (1f + EquipConfig.无暇词条加成) : 1f) * (1 + 仙石效果 / 100f) * (1f + 法器.魂器等级 / 100f);
                        break;
                    case 法器附加属性Type.火焰伤害:
                        法器属性.火焰伤害 += item.count * 品质倍率 * (item.无暇 ? (1f + EquipConfig.无暇词条加成) : 1f) * (1 + 仙石效果 / 100f) * (1f + 法器.魂器等级 / 100f);
                        break;
                    case 法器附加属性Type.雷电伤害:
                        法器属性.雷电伤害 += item.count * 品质倍率 * (item.无暇 ? (1f + EquipConfig.无暇词条加成) : 1f) * (1 + 仙石效果 / 100f) * (1f + 法器.魂器等级 / 100f);
                        break;
                    case 法器附加属性Type.黑暗伤害:
                        法器属性.黑暗伤害 += item.count * 品质倍率 * (item.无暇 ? (1f + EquipConfig.无暇词条加成) : 1f) * (1 + 仙石效果 / 100f) * (1f + 法器.魂器等级 / 100f);
                        break;
                    case 法器附加属性Type.冰霜伤害:
                        法器属性.冰霜伤害 += item.count * 品质倍率 * (item.无暇 ? (1f + EquipConfig.无暇词条加成) : 1f) * (1 + 仙石效果 / 100f) * (1f + 法器.魂器等级 / 100f);
                        break;
                    case 法器附加属性Type.物理伤害:
                        法器属性.物理伤害 += item.count * 品质倍率 * (item.无暇 ? (1f + EquipConfig.无暇词条加成) : 1f) * (1 + 仙石效果 / 100f) * (1f + 法器.魂器等级 / 100f);
                        break;
                    case 法器附加属性Type.最终伤害:
                        法器属性.最终伤害 += item.count * 品质倍率 * (item.无暇 ? (1f + EquipConfig.无暇词条加成) : 1f) * (1 + 仙石效果 / 100f) * (1f + 法器.魂器等级 / 100f);
                        break;
                    case 法器附加属性Type.普通怪增伤:
                        法器属性.普通怪增伤 += item.count * 品质倍率 * (item.无暇 ? (1f + EquipConfig.无暇词条加成) : 1f) * (1 + 仙石效果 / 100f) * (1f + 法器.魂器等级 / 100f);
                        break;
                    case 法器附加属性Type.精英怪增伤:
                        法器属性.精英怪增伤 += item.count * 品质倍率 * (item.无暇 ? (1f + EquipConfig.无暇词条加成) : 1f) * (1 + 仙石效果 / 100f) * (1f + 法器.魂器等级 / 100f);
                        break;
                    case 法器附加属性Type.首领怪增伤:
                        法器属性.首领怪增伤 += item.count * 品质倍率 * (item.无暇 ? (1f + EquipConfig.无暇词条加成) : 1f) * (1 + 仙石效果 / 100f) * (1f + 法器.魂器等级 / 100f);
                        break;
                    case 法器附加属性Type.火焰穿透:
                        法器属性.火焰穿透 += item.count * 品质倍率 * (item.无暇 ? (1f + EquipConfig.无暇词条加成) : 1f) * (1 + 仙石效果 / 100f) * (1f + 法器.魂器等级 / 100f);
                        break;
                    case 法器附加属性Type.雷电穿透:
                        法器属性.雷电穿透 += item.count * 品质倍率 * (item.无暇 ? (1f + EquipConfig.无暇词条加成) : 1f) * (1 + 仙石效果 / 100f) * (1f + 法器.魂器等级 / 100f);
                        break;
                    case 法器附加属性Type.物理穿透:
                        法器属性.物理穿透 += item.count * 品质倍率 * (item.无暇 ? (1f + EquipConfig.无暇词条加成) : 1f) * (1 + 仙石效果 / 100f) * (1f + 法器.魂器等级 / 100f);
                        break;
                    case 法器附加属性Type.冰霜穿透:
                        法器属性.冰霜穿透 += item.count * 品质倍率 * (item.无暇 ? (1f + EquipConfig.无暇词条加成) : 1f) * (1 + 仙石效果 / 100f) * (1f + 法器.魂器等级 / 100f);
                        break;
                    case 法器附加属性Type.黑暗穿透:
                        法器属性.黑暗穿透 += item.count * 品质倍率 * (item.无暇 ? (1f + EquipConfig.无暇词条加成) : 1f) * (1 + 仙石效果 / 100f) * (1f + 法器.魂器等级 / 100f);
                        break;
                    default:
                        break;
                }
            }
        }

        return 法器属性;
    }

    // ==================== 法器Type → 法器类型（部位） ====================

    public static Dictionary<法器Type, 法器类型> 法器类型Dic = new Dictionary<法器Type, 法器类型>()
    {
        // 战士
        { 法器Type.战士武器, 法器类型.武器 },
        { 法器Type.战士头盔, 法器类型.头盔 },
        { 法器Type.战士衣服, 法器类型.衣服 },
        { 法器Type.战士鞋子, 法器类型.鞋子 },
        // 控制
        { 法器Type.控制武器, 法器类型.武器 },
        { 法器Type.控制头盔, 法器类型.头盔 },
        { 法器Type.控制衣服, 法器类型.衣服 },
        { 法器Type.控制鞋子, 法器类型.鞋子 },
        // 辅助
        { 法器Type.辅助武器, 法器类型.武器 },
        { 法器Type.辅助头盔, 法器类型.头盔 },
        { 法器Type.辅助衣服, 法器类型.衣服 },
        { 法器Type.辅助鞋子, 法器类型.鞋子 },
        // 射手
        { 法器Type.射手武器, 法器类型.武器 },
        { 法器Type.射手头盔, 法器类型.头盔 },
        { 法器Type.射手衣服, 法器类型.衣服 },
        { 法器Type.射手鞋子, 法器类型.鞋子 },
        // 法师
        { 法器Type.法师武器, 法器类型.武器 },
        { 法器Type.法师头盔, 法器类型.头盔 },
        { 法器Type.法师衣服, 法器类型.衣服 },
        { 法器Type.法师鞋子, 法器类型.鞋子 },
    };

    // ==================== 附加属性描述 ====================
    private static readonly Dictionary<法器附加属性Type, 语言Key> 法器附加属性多语言原文 = new Dictionary<法器附加属性Type, 语言Key>()
    {
        { 法器附加属性Type.None, new 语言Key(){ 简体中文 = "无属性", 繁体中文 = "無屬性", 英文 = "No Attribute", 日文 = "属性なし", 韩文 = "속성 없음", 泰文 = "ไม่มีคุณสมบัติ" } },
        { 法器附加属性Type.暴击率, new 语言Key(){ 简体中文 = "暴击率", 繁体中文 = "暴擊率", 英文 = "Crit Rate", 日文 = "会心率", 韩文 = "치명타율", 泰文 = "อัตราคริติคอล" } },
        { 法器附加属性Type.暴击伤害, new 语言Key(){ 简体中文 = "暴击伤害", 繁体中文 = "暴擊傷害", 英文 = "Crit DMG", 日文 = "会心ダメージ", 韩文 = "치명타 피해", 泰文 = "ความเสียหายคริติคอล" } },
        { 法器附加属性Type.火焰伤害, new 语言Key(){ 简体中文 = "火焰伤害", 繁体中文 = "火焰傷害", 英文 = "Fire DMG", 日文 = "火炎ダメージ", 韩文 = "화염 피해", 泰文 = "ความเสียหายไฟ" } },
        { 法器附加属性Type.雷电伤害, new 语言Key(){ 简体中文 = "雷电伤害", 繁体中文 = "雷電傷害", 英文 = "Lightning DMG", 日文 = "雷ダメージ", 韩文 = "번개 피해", 泰文 = "ความเสียหายสายฟ้า" } },
        { 法器附加属性Type.黑暗伤害, new 语言Key(){ 简体中文 = "黑暗伤害", 繁体中文 = "黑暗傷害", 英文 = "Dark DMG", 日文 = "闇ダメージ", 韩文 = "암흑 피해", 泰文 = "ความเสียหายมืด" } },
        { 法器附加属性Type.冰霜伤害, new 语言Key(){ 简体中文 = "冰霜伤害", 繁体中文 = "冰霜傷害", 英文 = "Frost DMG", 日文 = "氷霜ダメージ", 韩文 = "빙상 피해", 泰文 = "ความเสียหายน้ำแข็ง" } },
        { 法器附加属性Type.物理伤害, new 语言Key(){ 简体中文 = "物理伤害", 繁体中文 = "物理傷害", 英文 = "Physical DMG", 日文 = "物理ダメージ", 韩文 = "물리 피해", 泰文 = "ความเสียหายกาย" } },
        { 法器附加属性Type.最终伤害, new 语言Key(){ 简体中文 = "最终伤害", 繁体中文 = "最終傷害", 英文 = "Final DMG", 日文 = "最終ダメージ", 韩文 = "최종 피해", 泰文 = "ความเสียหายสุดท้าย" } },
        { 法器附加属性Type.普通怪增伤, new 语言Key(){ 简体中文 = "普通怪增伤", 繁体中文 = "普通怪增傷", 英文 = "vs. Normal DMG", 日文 = "通常敵ダメージ増加", 韩文 = "일반 몬스터 피해 증가", 泰文 = "เพิ่มความเสียหายต่อมอนทั่วไป" } },
        { 法器附加属性Type.精英怪增伤, new 语言Key(){ 简体中文 = "精英怪增伤", 繁体中文 = "精英怪增傷", 英文 = "vs. Elite DMG", 日文 = "精鋭ダメージ増加", 韩文 = "정예 피해 증가", 泰文 = "เพิ่มความเสียหายต่อมอนชั้นสูง" } },
        { 法器附加属性Type.首领怪增伤, new 语言Key(){ 简体中文 = "首领怪增伤", 繁体中文 = "首領怪增傷", 英文 = "vs. Boss DMG", 日文 = "ボスダメージ増加", 韩文 = "보스 피해 증가", 泰文 = "เพิ่มความเสียหายต่อบอส" } },
        { 法器附加属性Type.火焰穿透, new 语言Key(){ 简体中文 = "火焰穿透", 繁体中文 = "火焰穿透", 英文 = "Fire PEN", 日文 = "火炎貫通", 韩文 = "화염 관통", 泰文 = "เจาะเกราะไฟ" } },
        { 法器附加属性Type.雷电穿透, new 语言Key(){ 简体中文 = "雷电穿透", 繁体中文 = "雷電穿透", 英文 = "Lightning PEN", 日文 = "雷貫通", 韩文 = "번개 관통", 泰文 = "เจาะเกราะสายฟ้า" } },
        { 法器附加属性Type.物理穿透, new 语言Key(){ 简体中文 = "物理穿透", 繁体中文 = "物理穿透", 英文 = "Physical PEN", 日文 = "物理貫通", 韩文 = "물리 관통", 泰文 = "เจาะเกราะกาย" } },
        { 法器附加属性Type.冰霜穿透, new 语言Key(){ 简体中文 = "冰霜穿透", 繁体中文 = "冰霜穿透", 英文 = "Frost PEN", 日文 = "氷霜貫通", 韩文 = "빙상 관통", 泰文 = "เจาะเกราะน้ำแข็ง" } },
        { 法器附加属性Type.黑暗穿透, new 语言Key(){ 简体中文 = "黑暗穿透", 繁体中文 = "黑暗穿透", 英文 = "Dark PEN", 日文 = "闇貫通", 韩文 = "암흑 관통", 泰文 = "เจาะเกราะมืด" } },
    };

    private static readonly Dictionary<语言Type, Dictionary<法器附加属性Type, string>> 法器附加属性多语言缓存
        = new Dictionary<语言Type, Dictionary<法器附加属性Type, string>>();

    /// <summary>法器附加属性名称：按当前语言即时返回；简中直接返回原表，其他语言构建后缓存。</summary>
    public static Dictionary<法器附加属性Type, string> 法器附加属性多语言Desc
    {
        get
        {
            var lang = PlayerData.S.当前语言;
            if (lang == 语言Type.简体中文) return 法器附加属性Desc;
            if (!法器附加属性多语言缓存.TryGetValue(lang, out var dict))
            {
                dict = new Dictionary<法器附加属性Type, string>();
                foreach (var kv in 法器附加属性Desc)
                {
                    dict[kv.Key] = 法器附加属性多语言原文.TryGetValue(kv.Key, out var key) ? 取多语言(key) : kv.Value;
                }
                法器附加属性多语言缓存[lang] = dict;
            }
            return dict;
        }
    }

    public static Dictionary<法器附加属性Type, string> 法器附加属性Desc = new Dictionary<法器附加属性Type, string>()
    {
        { 法器附加属性Type.None, "无属性" },
        { 法器附加属性Type.暴击率, "暴击率" },
        { 法器附加属性Type.暴击伤害, "暴击伤害" },
        { 法器附加属性Type.火焰伤害, "火焰伤害" },
        { 法器附加属性Type.雷电伤害, "雷电伤害" },
        { 法器附加属性Type.黑暗伤害, "黑暗伤害" },
        { 法器附加属性Type.冰霜伤害, "冰霜伤害" },
        { 法器附加属性Type.物理伤害, "物理伤害" },
        { 法器附加属性Type.最终伤害, "最终伤害" },
        { 法器附加属性Type.普通怪增伤, "普通怪增伤" },
        { 法器附加属性Type.精英怪增伤, "精英怪增伤" },
        { 法器附加属性Type.首领怪增伤, "首领怪增伤" },
        { 法器附加属性Type.火焰穿透, "火焰穿透" },
        { 法器附加属性Type.雷电穿透, "雷电穿透" },
        { 法器附加属性Type.物理穿透, "物理穿透" },
        { 法器附加属性Type.冰霜穿透, "冰霜穿透" },
        { 法器附加属性Type.黑暗穿透, "黑暗穿透" },
    };

    // ==================== 附加属性图标 ====================
    // 对应 Sprite/DaoJu/属性icon 切图 属性icon_0~属性icon_15
    public static Dictionary<法器附加属性Type, int> 法器附加属性Icon索引 = new Dictionary<法器附加属性Type, int>()
    {
        { 法器附加属性Type.暴击率, 0 },
        { 法器附加属性Type.暴击伤害, 1 },
        { 法器附加属性Type.火焰伤害, 2 },
        { 法器附加属性Type.雷电伤害, 3 },
        { 法器附加属性Type.黑暗伤害, 4 },
        { 法器附加属性Type.冰霜伤害, 5 },
        { 法器附加属性Type.物理伤害, 6 },
        { 法器附加属性Type.最终伤害, 7 },
        { 法器附加属性Type.普通怪增伤, 8 },
        { 法器附加属性Type.精英怪增伤, 9 },
        { 法器附加属性Type.首领怪增伤, 10 },
        { 法器附加属性Type.黑暗穿透, 11 },
        { 法器附加属性Type.火焰穿透, 12 },
        { 法器附加属性Type.冰霜穿透, 13 },
        { 法器附加属性Type.物理穿透, 14 },
        { 法器附加属性Type.雷电穿透, 15 },
    };

    /// <summary>法器附加属性名称（None 为「无属性」）</summary>
    public static string Get法器附加属性Name(法器附加属性Type type)
    {
        return 法器附加属性Desc.TryGetValue(type, out var name) ? name : string.Empty;
    }

    /// <summary>法器附加属性图标，None 返回 null</summary>
    public static Sprite Get法器附加属性Icon(法器附加属性Type type)
    {
        return 法器附加属性Icon索引.TryGetValue(type, out int 索引) ? ResourcesConfig.Get属性iconSprite(索引) : null;
    }

    /// <summary>词条显示文本，如 "暴击率 +12.0%"</summary>
    public static string Get法器附加属性描述(法器附加属性Type type, float count)
    {
        if (type == 法器附加属性Type.None) return string.Empty;
        return Get法器附加属性Name(type) + " +" + count.ToString("F1") + "%";
    }

    // ==================== 消耗/分解（阶数基础值 × 品质倍数） ====================
    // 键为1~16阶；数组索引 0=黄品 … 7=荒品
    public static List<float> 法器洗练品质倍数消耗 = new List<float>() { 1, 1.5f, 2f, 3, 5, 8, 12, 20 };
    public static List<float> 法器粉尘品质分解倍数 = new List<float>() { 1, 1.5f, 2f, 3, 5, 10, 20, 50 };

    /// <summary>品质倍数（黄品=1 … 荒品=50/20），越界按1处理</summary>
    public static float Get品质倍数(List<float> 倍数表, QualityType 品质)
    {
        int index = (int)品质 - 1;
        if (index < 0 || index >= 倍数表.Count) return 1f;
        return 倍数表[index];
    }

    /// <summary>法器分解粉尘 = 阶数基础值 × 品质分解倍数</summary>
    public static float Get法器分解粉尘(法器 法器)
    {
        int 阶数 = Mathf.Clamp(法器.阶数, 1, 16);
        float 基础 = 法器分解Dic.TryGetValue(阶数, out var value) ? value : 法器分解Dic[1];
        return 基础 * Get品质倍数(法器粉尘品质分解倍数, 法器.品质);
    }

    /// <summary>法器洗练粉尘消耗 = 阶数基础值 × 品质倍数 × 2^锁定词条数</summary>
    public static float Get法器洗练粉尘消耗(法器 法器, int 锁定数量)
    {
        int 阶数 = Mathf.Clamp(法器.阶数, 1, 16);
        float 基础 = 法器洗练消耗Dic.TryGetValue(阶数, out var value) ? value : 法器洗练消耗Dic[1];
        return 基础 * Get品质倍数(法器洗练品质倍数消耗, 法器.品质) * Mathf.Pow(2, 锁定数量);
    }

    /// <summary>法器材料分解粉尘 = 阶数基础值 × 该阶数对应品质的分解倍数</summary>
    public static float Get法器材料分解粉尘(int 阶数)
    {
        阶数 = Mathf.Clamp(阶数, 1, 16);
        float 基础 = 法器材料分解粉尘Dic.TryGetValue(阶数, out var value) ? value : 法器材料分解粉尘Dic[1];
        return 基础 * Get品质倍数(法器粉尘品质分解倍数, Get阶数对应品质(阶数));
    }

    public static Dictionary<int, float> 法器洗练消耗Dic = new Dictionary<int, float>()
    {
        { 1 ,50},
        { 2 ,150},
        { 3 ,500},
        { 4 ,1500},
        { 5 ,5000},
        { 6 ,15000},
        { 7 ,50000},
        { 8 ,250000},
        
        { 9 ,1500000},
        { 10 ,8000000},
        { 11 ,35000000},
        { 12 ,150000000},
        { 13 ,800000000},
        { 14 ,4000000000},
        { 15 ,20000000000},
        { 16 ,100000000000},
    };

    public static Dictionary<int, float> 法器分解Dic = new Dictionary<int, float>()
    {
        { 1 ,100},
        { 2 ,300},
        { 3 ,1000},
        { 4 ,3000},
        { 5 ,10000},
        { 6 ,30000},
        { 7 ,100000},
        { 8 ,500000},
        
        { 9 ,3000000},
        { 10 ,15000000},
        { 11 ,75000000},
        { 12 ,350000000},
        { 13 ,1600000000},
        { 14 ,8000000000},
        { 15 ,40000000000},
        { 16 ,200000000000},
    };

    public static Dictionary<int, float> 法器材料分解粉尘Dic = new Dictionary<int, float>()
    {
        { 1 ,30},
        { 2 ,100},
        { 3 ,300},
        { 4 ,1000},
        { 5 ,3000},
        { 6 ,10000},
        { 7 ,30000},
        { 8 ,150000},
        
        { 9 ,1000000},
        { 10 ,5000000},
        { 11 ,25000000},
        { 12 ,100000000},
        { 13 ,600000000},
        { 14 ,2500000000},
        { 15 ,10000000000},
        { 16 ,60000000000},
    };

    // ==================== 法器职业 ====================

    public static Dictionary<法器Type, ZhiYeType> 法器职业Dic = new Dictionary<法器Type, ZhiYeType>()
    {
        { 法器Type.战士武器, ZhiYeType.战士 },
        { 法器Type.战士头盔, ZhiYeType.战士 },
        { 法器Type.战士衣服, ZhiYeType.战士 },
        { 法器Type.战士鞋子, ZhiYeType.战士 },

        { 法器Type.控制武器, ZhiYeType.控制 },
        { 法器Type.控制头盔, ZhiYeType.控制 },
        { 法器Type.控制衣服, ZhiYeType.控制 },
        { 法器Type.控制鞋子, ZhiYeType.控制 },

        { 法器Type.辅助武器, ZhiYeType.辅助 },
        { 法器Type.辅助头盔, ZhiYeType.辅助 },
        { 法器Type.辅助衣服, ZhiYeType.辅助 },
        { 法器Type.辅助鞋子, ZhiYeType.辅助 },

        { 法器Type.射手武器, ZhiYeType.射手 },
        { 法器Type.射手头盔, ZhiYeType.射手 },
        { 法器Type.射手衣服, ZhiYeType.射手 },
        { 法器Type.射手鞋子, ZhiYeType.射手 },

        { 法器Type.法师武器, ZhiYeType.法师 },
        { 法器Type.法师头盔, ZhiYeType.法师 },
        { 法器Type.法师衣服, ZhiYeType.法师 },
        { 法器Type.法师鞋子, ZhiYeType.法师 },
    };

    // ==================== 法器描述（基础描述，不含品质） ====================
    private static readonly Dictionary<法器Type, 语言Key> 法器desc多语言原文 = new Dictionary<法器Type, 语言Key>()
    {
        { 法器Type.战士武器, new 语言Key(){ 简体中文="战士所用之巨剑，挥落时势可崩山裂岳。", 繁体中文="戰士所用之巨劍，揮落時勢可崩山裂嶽。", 英文="The greatsword of a warrior; its fall can shatter mountains and split peaks.", 日文="戦士が用いる巨剣。振り下ろせば山を崩し嶽を裂く勢い。", 韩文="전사가 쓰는 대검. 휘두르면 산을 무너뜨리고 봉우리를 가른다.", 泰文="ดาบใหญ่ของนักรบ ฟันลงสามารถทลายภูเขาผาเขา" } },
        { 法器Type.战士头盔, new 语言Key(){ 简体中文="战士所戴之重盔，镇首如岳，致命之击亦难伤分毫。", 繁体中文="戰士所戴之重盔，鎮首如嶽，致命之擊亦難傷分毫。", 英文="The heavy helm of a warrior; steady as a mountain, even lethal blows barely scratch it.", 日文="戦士がかぶる重兜。山のように頭を鎮め、致命の一撃も傷つけられない。", 韩文="전사가 쓰는 중투구. 산처럼 머리를 눌러 치명타도 상처 내기 어렵다.", 泰文="หมวกหนักของนักรบ หนักแน่นดั่งภูเขา แม้การโจมตีถึงตายก็ยากทำร้าย" } },
        { 法器Type.战士衣服, new 语言Key(){ 简体中文="战士所披之重铠，如玄武负山，刀枪不入。", 繁体中文="戰士所披之重鎧，如玄武負山，刀槍不入。", 英文="The heavy armor of a warrior, like Xuanwu bearing a mountain, impervious to blade and spear.", 日文="戦士がまとう重鎧。玄武が山を負うがごとく、刃も矛も通さない。", 韩文="전사가 두르는 중갑. 현무가 산을 지듯 칼과 창이 통하지 않는다.", 泰文="เกราะหนักของนักรบ ดั่งเสินอู่แบกภูเขา อาวุธไม่อาจทะลวง" } },
        { 法器Type.战士鞋子, new 语言Key(){ 简体中文="战士所踏之战靴，落地声若惊雷，冲锋无人能挡。", 繁体中文="戰士所踏之戰靴，落地聲若驚雷，衝鋒無人能擋。", 英文="The war boots of a warrior; each step booms like thunder, and no one can stop the charge.", 日文="戦士が履く戦靴。地を踏む音は驚雷のごとく、突撃を止める者はいない。", 韩文="전사가 신는 전화. 발을 디디면 뇌성 같아 돌격을 막을 자 없다.", 泰文="รองเท้าศึกของนักรบ ย่างก้าวดั่งฟ้าผ่า ไม่มีผู้หยุดการพุ่งชนได้" } },
        { 法器Type.控制武器, new 语言Key(){ 简体中文="控制系修士所持法宝，铃音定魂镇魄，封敌于无形。", 繁体中文="控制系修士所持法寶，鈴音定魂鎮魄，封敵於無形。", 英文="A control cultivator's artifact; its bell chime stills the soul and seals foes unseen.", 日文="制御系修士が持つ法宝。鈴の音は魂を定め魄を鎮め、敵を無形に封ずる。", 韩文="제어계 수사가 지닌 법보. 종소리가 혼을 정하고 백을 진압해 적을 무형에 봉한다.", 泰文="อาวุธวิเศษของนักพรตสายควบคุม เสียงกระดิ่งกำหนดวิญญาณ ผนึกศัตรูอย่างไร้รูป" } },
        { 法器Type.控制头盔, new 语言Key(){ 简体中文="控制系修士所戴兜帽，玄机暗藏，敌情洞察秋毫。", 繁体中文="控制系修士所戴兜帽，玄機暗藏，敵情洞察秋毫。", 英文="The hood of a control cultivator; hidden mysteries within, perceiving enemy movements to the finest detail.", 日文="制御系修士がかぶる兜。玄機を秘め、敵情を秋毫まで見通す。", 韩文="제어계 수사가 쓰는 두건. 현기를 감추고 적정을 추호까지 꿰뚫는다.", 泰文="ฮู้ดของนักพรตสายควบคุม ซ่อนกลไก หยั่งรู้ข้าศึกถึงเส้นยาแดง" } },
        { 法器Type.控制衣服, new 语言Key(){ 简体中文="控制系修士所着法袍，符文如星河缠绕，咒法威力倍增。", 繁体中文="控制系修士所著法袍，符文如星河纏繞，咒法威力倍增。", 英文="The robe of a control cultivator; runes coil like a galaxy, and curse power doubles.", 日文="制御系修士がまとう法袍。符文は星河のごとく絡み、呪法の威力は倍増する。", 韩文="제어계 수사가 입는 법포. 문양이 은하수처럼 감겨 주법 위력이 배가.", 泰文="ชุดคลุมของนักพรตสายควบคุม รูนพันดั่งทางช้างเผือก พลังคาถาทวีคูณ" } },
        { 法器Type.控制鞋子, new 语言Key(){ 简体中文="控制系修士所穿布靴，踏云乘风，来去无踪。", 繁体中文="控制系修士所穿布靴，踏雲乘風，來去無蹤。", 英文="The cloth boots of a control cultivator; riding clouds and wind, coming and going without trace.", 日文="制御系修士が履く布靴。雲を踏み風に乗り、行き来は跡を残さない。", 韩文="제어계 수사가 신는 포화. 구름을 밟고 바람을 타 이동하며 흔적이 없다.", 泰文="รองเท้าผ้าของนักพรตสายควบคุม เหยียบเมฆขี่ลม ไปมาไร้ร่องรอย" } },
        { 法器Type.辅助武器, new 语言Key(){ 简体中文="辅助系修士所持法杖，轻挥间天地灵气汇聚，枯木亦能回春。", 繁体中文="輔助系修士所持法杖，輕揮間天地靈氣匯聚，枯木亦能回春。", 英文="The staff of a support cultivator; a light wave gathers heaven-and-earth qi, and even dead wood blooms again.", 日文="補助系修士が持つ法杖。軽く振れば天地の霊気が集い、枯れ木も春を取り戻す。", 韩文="지원계 수사가 지닌 법장. 가볍게 휘두르면 천지 영기가 모여 마른 나무도 봄을 되찾는다.", 泰文="คทาของนักพรตสายสนับสนุน แกว่งเบาๆ วิญญาณฟ้าดินรวมตัว ไม้แห้งก็ผลิบาน" } },
        { 法器Type.辅助头盔, new 语言Key(){ 简体中文="辅助系修士所戴头冠，灵韵温润，福泽汇聚于身。", 繁体中文="輔助系修士所戴頭冠，靈韻溫潤，福澤匯聚於身。", 英文="The crown of a support cultivator; gentle spirit resonance gathers blessings upon the wearer.", 日文="補助系修士がかぶる頭冠。霊韻は温潤、福沢が身に集う。", 韩文="지원계 수사가 쓰는 관. 영운이 온윤해 복이 몸에 모인다.", 泰文="มงกุฎของนักพรตสายสนับสนุน วิญญาณอบอุ่น พรหลั่งรวมที่กาย" } },
        { 法器Type.辅助衣服, new 语言Key(){ 简体中文="辅助系修士所穿法衣，灵力流转，所到之处伤势尽愈。", 繁体中文="輔助系修士所穿法衣，靈力流轉，所到之處傷勢盡癒。", 英文="The robe of a support cultivator; spirit power flows, healing all wounds wherever it goes.", 日文="補助系修士がまとう法衣。霊力が巡り、至る所で傷が癒える。", 韩文="지원계 수사가 입는 법의. 영력이 흘러 가는 곳마다 상처가 낫는다.", 泰文="ชุดธรรมของนักพรตสายสนับสนุน พลังวิญญาณหมุนเวียน รักษาบาดแผลทุกที่ที่ไป" } },
        { 法器Type.辅助鞋子, new 语言Key(){ 简体中文="辅助系修士所着云履，飘然若仙，日行千里不疲。", 繁体中文="輔助系修士所著雲履，飄然若仙，日行千里不疲。", 英文="The cloud shoes of a support cultivator; drifting like an immortal, a thousand miles a day without fatigue.", 日文="補助系修士が履く雲履。仙人のごとく漂い、千里を行けども疲れない。", 韩文="지원계 수사가 신는 운리. 신선처럼 떠다니며 하루 천 리를 가도 지치지 않는다.", 泰文="รองเท้าเมฆของนักพรตสายสนับสนุน ลอยดั่งเซียน เดินพันลี้ต่อวันไม่เหนื่อย" } },
        { 法器Type.射手武器, new 语言Key(){ 简体中文="射手所用之猎弓，满月一箭，百步之外穿云裂石。", 繁体中文="射手所用之獵弓，滿月一箭，百步之外穿雲裂石。", 英文="The hunting bow of an archer; a full-moon draw pierces clouds and splits stone a hundred paces away.", 日文="射手が用いる狩猟弓。満月に引けば百歩の外の雲を貫き石を裂く。", 韩文="사수가 쓰는 사냥궁. 만월로 당기면 백 보 밖 구름을 꿰뚫고 돌을 가른다.", 泰文="ธนูล่าสัตว์ของนักธนู ง้างเต็มวง ร้อยก้าวทะลวงเมฆแตกหิน" } },
        { 法器Type.射手头盔, new 语言Key(){ 简体中文="射手所戴之轻盔，目若鹰隼，远敌无所遁形。", 繁体中文="射手所戴之輕盔，目若鷹隼，遠敵無所遁形。", 英文="The light helm of an archer; eyes like a falcon, no distant foe can hide.", 日文="射手がかぶる軽兜。目は鷹のごとく、遠き敵も逃れられない。", 韩文="사수가 쓰는 경투구. 눈이 매 같아 먼 적도 숨을 수 없다.", 泰文="หมวกเบาของนักธนู สายตาดั่งเหยี่ยว ศัตรูไกลไร้ที่ซ่อน" } },
        { 法器Type.射手衣服, new 语言Key(){ 简体中文="射手所穿之轻甲，疾风附体，进退自如。", 繁体中文="射手所穿之輕甲，疾風附體，進退自如。", 英文="The light armor of an archer; gale clings to the body, advancing and retreating freely.", 日文="射手がまとう軽甲。疾風が身に宿り、進退自在。", 韩文="사수가 입는 경갑. 질풍이 몸에 깃들어 진퇴가 자유롭다.", 泰文="เกราะเบาของนักธนู ลมกรรโชกสิงร่าง ถอยรุกได้อิสระ" } },
        { 法器Type.射手鞋子, new 语言Key(){ 简体中文="射手所着之劲靴，追风逐电，瞬息而至。", 繁体中文="射手所著之勁靴，追風逐電，瞬息而至。", 英文="The sturdy boots of an archer; chasing wind and lightning, arriving in an instant.", 日文="射手が履く勁靴。風を追い電を逐い、瞬時に至る。", 韩文="사수가 신는 경화. 바람을 쫓고 번개를 다퉈 순식간에 이른다.", 泰文="รองเท้าแข็งแรงของนักธนู ไล่ลมไล่ฟ้า ถึงในพริบตา" } },
        { 法器Type.法师武器, new 语言Key(){ 简体中文="法师所执之法杖，引动九霄神雷，法术所至万物成灰。", 繁体中文="法師所執之法杖，引動九霄神雷，法術所至萬物成灰。", 英文="The staff of a mage; it summons the divine thunder of the ninth heaven, reducing all to ash where spells fall.", 日文="法師が執る法杖。九霄の神雷を引き、術の至る所万物は灰となる。", 韩文="법사가 쥔 법장. 구소의 신뢰를 끌어 술법이 미치는 곳 모든 것이 재가 된다.", 泰文="คทาของจอมเวท ดึงสายฟ้าเทวะเก้าชั้น ทุกที่ที่เวทถึงสรรพสิ่งกลายเป็นเถ้า" } },
        { 法器Type.法师头盔, new 语言Key(){ 简体中文="法师所戴之法冠，凝神聚识，法威更盛三分。", 繁体中文="法師所戴之法冠，凝神聚識，法威更盛三分。", 英文="The crown of a mage; focusing mind and gathering awareness, its spell might grows threefold.", 日文="法師がかぶる法冠。神を凝らし識を集め、法威は三分増す。", 韩文="법사가 쓰는 법관. 정신을 모으고 인식을 모아 법위가 삼분 더 강해진다.", 泰文="มงกุฎเวทของจอมเวท รวมจิตและสติ อานุภาพเวทเพิ่มขึ้นสามส่วน" } },
        { 法器Type.法师衣服, new 语言Key(){ 简体中文="法师所穿之灵袍，符文万千，引灵助法，法术不绝。", 繁体中文="法師所穿之靈袍，符文萬千，引靈助法，法術不絕。", 英文="The spirit robe of a mage; thousands of runes draw spirits to aid its spells, endless casting.", 日文="法師がまとう霊袍。符文は万を数え、霊を引き法を助け術は絶えない。", 韩文="법사가 입는 영포. 문양이 수천, 영을 끌어 법을 도와 술법이 끊이지 않는다.", 泰文="ชุดวิญญาณของจอมเวท รูนนับพัน ดึงวิญญาณช่วยเวท ร่ายไม่ขาดสาย" } },
        { 法器Type.法师鞋子, new 语言Key(){ 简体中文="法师所着之法履，凌波踏空，灵气托身，飘然世外。", 繁体中文="法師所著之法履，凌波踏空，靈氣托身，飄然世外。", 英文="The mystic shoes of a mage; treading waves and void, borne by qi, drifting beyond the world.", 日文="法師が履く法履。波を凌ぎ空を踏み、霊気が身を支え世外に漂う。", 韩文="법사가 신는 법리. 물결을 넘고 허공을 밟아 영기가 몸을 받쳐 세외에 떠 있다.", 泰文="รองเท้าธรรมของจอมเวท เหยียบคลื่นย่างเวหา วิญญาณค้ำกายลอยพ้นโลก" } },
    };

    private static readonly Dictionary<语言Type, Dictionary<法器Type, string>> 多语言法器descDic缓存
        = new Dictionary<语言Type, Dictionary<法器Type, string>>();

    /// <summary>法器描述：按当前语言即时返回；简中直接返回原表，其他语言构建后缓存。</summary>
    public static Dictionary<法器Type, string> 多语言法器descDic
    {
        get
        {
            var lang = PlayerData.S.当前语言;
            if (lang == 语言Type.简体中文) return 法器descDic;
            if (!多语言法器descDic缓存.TryGetValue(lang, out var dict))
            {
                dict = new Dictionary<法器Type, string>();
                foreach (var kv in 法器descDic)
                    dict[kv.Key] = 法器desc多语言原文.TryGetValue(kv.Key, out var key) ? 取多语言(key) : kv.Value;
                多语言法器descDic缓存[lang] = dict;
            }
            return dict;
        }
    }

    public static Dictionary<法器Type, string> 法器descDic = new Dictionary<法器Type, string>()
    {
        // 战士
        { 法器Type.战士武器, "战士所用之巨剑，挥落时势可崩山裂岳。" },
        { 法器Type.战士头盔, "战士所戴之重盔，镇首如岳，致命之击亦难伤分毫。" },
        { 法器Type.战士衣服, "战士所披之重铠，如玄武负山，刀枪不入。" },
        { 法器Type.战士鞋子, "战士所踏之战靴，落地声若惊雷，冲锋无人能挡。" },
        // 控制
        { 法器Type.控制武器, "控制系修士所持法宝，铃音定魂镇魄，封敌于无形。" },
        { 法器Type.控制头盔, "控制系修士所戴兜帽，玄机暗藏，敌情洞察秋毫。" },
        { 法器Type.控制衣服, "控制系修士所着法袍，符文如星河缠绕，咒法威力倍增。" },
        { 法器Type.控制鞋子, "控制系修士所穿布靴，踏云乘风，来去无踪。" },
        // 辅助
        { 法器Type.辅助武器, "辅助系修士所持法杖，轻挥间天地灵气汇聚，枯木亦能回春。" },
        { 法器Type.辅助头盔, "辅助系修士所戴头冠，灵韵温润，福泽汇聚于身。" },
        { 法器Type.辅助衣服, "辅助系修士所穿法衣，灵力流转，所到之处伤势尽愈。" },
        { 法器Type.辅助鞋子, "辅助系修士所着云履，飘然若仙，日行千里不疲。" },
        // 射手
        { 法器Type.射手武器, "射手所用之猎弓，满月一箭，百步之外穿云裂石。" },
        { 法器Type.射手头盔, "射手所戴之轻盔，目若鹰隼，远敌无所遁形。" },
        { 法器Type.射手衣服, "射手所穿之轻甲，疾风附体，进退自如。" },
        { 法器Type.射手鞋子, "射手所着之劲靴，追风逐电，瞬息而至。" },
        // 法师
        { 法器Type.法师武器, "法师所执之法杖，引动九霄神雷，法术所至万物成灰。" },
        { 法器Type.法师头盔, "法师所戴之法冠，凝神聚识，法威更盛三分。" },
        { 法器Type.法师衣服, "法师所穿之灵袍，符文万千，引灵助法，法术不绝。" },
        { 法器Type.法师鞋子, "法师所着之法履，凌波踏空，灵气托身，飘然世外。" },
    };

    // ==================== 法器名称（基础名称，显示时拼接阶数） ====================

   

    // ==================== 法器阶数名称（1~16阶各自独立，阶数越高越神秘） ====================

    /// <summary>各器名后缀（剑/盔/铠/靴…）的6语言写法。</summary>
    private static readonly Dictionary<string, 语言Key> 法器阶数后缀多语言 = new Dictionary<string, 语言Key>()
    {
        { "剑", new 语言Key(){ 简体中文="剑", 繁体中文="劍", 英文="Sword", 日文="剣", 韩文="검", 泰文="ดาบ" } },
        { "盔", new 语言Key(){ 简体中文="盔", 繁体中文="盔", 英文="Helm", 日文="兜", 韩文="투구", 泰文="หมวก" } },
        { "铠", new 语言Key(){ 简体中文="铠", 繁体中文="鎧", 英文="Armor", 日文="鎧", 韩文="갑", 泰文="เกราะ" } },
        { "靴", new 语言Key(){ 简体中文="靴", 繁体中文="靴", 英文="Boots", 日文="靴", 韩文="화", 泰文="รองเท้า" } },
        { "铃", new 语言Key(){ 简体中文="铃", 繁体中文="鈴", 英文="Bell", 日文="鈴", 韩文="령", 泰文="กระดิ่ง" } },
        { "帽", new 语言Key(){ 简体中文="帽", 繁体中文="帽", 英文="Hat", 日文="帽", 韩文="모", 泰文="หมวก" } },
        { "袍", new 语言Key(){ 简体中文="袍", 繁体中文="袍", 英文="Robe", 日文="袍", 韩文="포", 泰文="เสื้อคลุม" } },
        { "杖", new 语言Key(){ 简体中文="杖", 繁体中文="杖", 英文="Staff", 日文="杖", 韩文="장", 泰文="คทา" } },
        { "冠", new 语言Key(){ 简体中文="冠", 繁体中文="冠", 英文="Crown", 日文="冠", 韩文="관", 泰文="มงกุฎ" } },
        { "衣", new 语言Key(){ 简体中文="衣", 繁体中文="衣", 英文="Robe", 日文="衣", 韩文="의", 泰文="อาภรณ์" } },
        { "履", new 语言Key(){ 简体中文="履", 繁体中文="履", 英文="Boots", 日文="履", 韩文="리", 泰文="รองเท้า" } },
        { "弓", new 语言Key(){ 简体中文="弓", 繁体中文="弓", 英文="Bow", 日文="弓", 韩文="궁", 泰文="ธนู" } },
        { "甲", new 语言Key(){ 简体中文="甲", 繁体中文="甲", 英文="Armor", 日文="甲", 韩文="갑", 泰文="เกราะ" } },
    };

    /// <summary>阶数名前缀（每阶专属二字词）的6语言写法。</summary>
    private static readonly Dictionary<string, 语言Key> 法器阶数前缀多语言 = new Dictionary<string, 语言Key>()
    {
        // 战士
        { "崩山", new 语言Key(){ 简体中文="崩山", 繁体中文="崩山", 英文="Mountain-Splitting", 日文="崩山", 韩文="붕산", 泰文="ทลายภูเขา" } },
        { "裂石", new 语言Key(){ 简体中文="裂石", 繁体中文="裂石", 英文="Stone-Rending", 日文="裂石", 韩文="열석", 泰文="แตกหิน" } },
        { "断岳", new 语言Key(){ 简体中文="断岳", 繁体中文="斷嶽", 英文="Peak-Rending", 日文="断岳", 韩文="단악", 泰文="หักยอดเขา" } },
        { "镇岳", new 语言Key(){ 简体中文="镇岳", 繁体中文="鎮嶽", 英文="Peak-Quelling", 日文="鎮嶽", 韩文="진악", 泰文="ปราบยอดเขา" } },
        { "焚天", new 语言Key(){ 简体中文="焚天", 繁体中文="焚天", 英文="Sky-Burning", 日文="焚天", 韩文="분천", 泰文="เผาสวรรค์" } },
        { "裂空", new 语言Key(){ 简体中文="裂空", 繁体中文="裂空", 英文="Sky-Rending", 日文="裂空", 韩文="열공", 泰文="ฉีกเวหา" } },
        { "斩星", new 语言Key(){ 简体中文="斩星", 繁体中文="斬星", 英文="Star-Cutting", 日文="斬星", 韩文="참성", 泰文="ฟันดวงดาว" } },
        { "覆海", new 语言Key(){ 简体中文="覆海", 繁体中文="覆海", 英文="Ocean-Toppling", 日文="覆海", 韩文="복해", 泰文="พลิกสมุทร" } },
        { "诛仙", new 语言Key(){ 简体中文="诛仙", 繁体中文="誅仙", 英文="Immortal-Slaying", 日文="誅仙", 韩文="주선", 泰文="สังหารเซียน" } },
        { "太阿", new 语言Key(){ 简体中文="太阿", 繁体中文="太阿", 英文="Tai'e", 日文="太阿", 韩文="태아", 泰文="ไท่อา" } },
        { "玄黄", new 语言Key(){ 简体中文="玄黄", 繁体中文="玄黃", 英文="Heaven-Earth", 日文="玄黃", 韩文="현황", 泰文="เสวียนหวง" } },
        { "混沌", new 语言Key(){ 简体中文="混沌", 繁体中文="混沌", 英文="Chaos", 日文="混沌", 韩文="혼돈", 泰文="โกลาหล" } },
        { "鸿蒙", new 语言Key(){ 简体中文="鸿蒙", 繁体中文="鴻蒙", 英文="Primordial", 日文="鴻蒙", 韩文="홍몽", 泰文="หงเหมิง" } },
        { "弑神", new 语言Key(){ 简体中文="弑神", 繁体中文="弒神", 英文="God-Slaying", 日文="弑神", 韩文="시신", 泰文="สังหารเทพ" } },
        { "万劫", new 语言Key(){ 简体中文="万劫", 繁体中文="萬劫", 英文="Myriad-Calamity", 日文="万劫", 韩文="만겁", 泰文="หมื่นภัยพิบัติ" } },
        { "无相", new 语言Key(){ 简体中文="无相", 繁体中文="無相", 英文="Formless", 日文="無相", 韩文="무상", 泰文="ไร้ลักษณ์" } },
        { "磐石", new 语言Key(){ 简体中文="磐石", 繁体中文="磐石", 英文="Boulder", 日文="磐石", 韩文="반석", 泰文="ศิลา" } },
        { "裂地", new 语言Key(){ 简体中文="裂地", 繁体中文="裂地", 英文="Earth-Rending", 日文="裂地", 韩文="열지", 泰文="แยกแผ่นดิน" } },
        { "玄光", new 语言Key(){ 简体中文="玄光", 繁体中文="玄光", 英文="Mystic Light", 日文="玄光", 韩文="현광", 泰文="แสงลึกลับ" } },
        { "龙鳞", new 语言Key(){ 简体中文="龙鳞", 繁体中文="龍鱗", 英文="Dragon Scale", 日文="龍鱗", 韩文="용린", 泰文="เกล็ดมังกร" } },
        { "山河", new 语言Key(){ 简体中文="山河", 繁体中文="山河", 英文="Mountain River", 日文="山河", 韩文="산하", 泰文="ภูเขาสายน้ำ" } },
        { "诛邪", new 语言Key(){ 简体中文="诛邪", 繁体中文="誅邪", 英文="Evil-Banishing", 日文="誅邪", 韩文="주사", 泰文="สังหารอสูร" } },
        { "太虚", new 语言Key(){ 简体中文="太虚", 繁体中文="太虛", 英文="Void", 日文="太虚", 韩文="태허", 泰文="สุญญตา" } },
        { "玄武", new 语言Key(){ 简体中文="玄武", 繁体中文="玄武", 英文="Xuanwu", 日文="玄武", 韩文="현무", 泰文="เสินอู่" } },
        { "铁壁", new 语言Key(){ 简体中文="铁壁", 繁体中文="鐵壁", 英文="Iron Wall", 日文="鉄壁", 韩文="철벽", 泰文="กำแพงเหล็ก" } },
        { "磐岳", new 语言Key(){ 简体中文="磐岳", 繁体中文="磐嶽", 英文="Stone Peak", 日文="磐嶽", 韩文="반악", 泰文="ยอดเขาศิลา" } },
        { "星辉", new 语言Key(){ 简体中文="星辉", 繁体中文="星輝", 英文="Starlight", 日文="星輝", 韩文="성휘", 泰文="แสงดาว" } },
        { "山海", new 语言Key(){ 简体中文="山海", 繁体中文="山海", 英文="Mountain Sea", 日文="山海", 韩文="산해", 泰文="ภูเขาทะเล" } },
        { "惊雷", new 语言Key(){ 简体中文="惊雷", 繁体中文="驚雷", 英文="Thunder", 日文="驚雷", 韩文="경뢰", 泰文="อสนีสะเทือน" } },
        { "踏山", new 语言Key(){ 简体中文="踏山", 繁体中文="踏山", 英文="Mountain Treader", 日文="踏山", 韩文="답산", 泰文="เหยียบภูเขา" } },
        { "玄岳", new 语言Key(){ 简体中文="玄岳", 繁体中文="玄嶽", 英文="Mystic Peak", 日文="玄嶽", 韩文="현악", 泰文="ยอดเขาลึกลับ" } },
        { "追星", new 语言Key(){ 简体中文="追星", 繁体中文="追星", 英文="Star-Chasing", 日文="追星", 韩文="추성", 泰文="ไล่ดาว" } },
        { "云海", new 语言Key(){ 简体中文="云海", 繁体中文="雲海", 英文="Cloud Sea", 日文="雲海", 韩文="운해", 泰文="ทะเลเมฆ" } },
        { "破空", new 语言Key(){ 简体中文="破空", 繁体中文="破空", 英文="Sky-Piercing", 日文="破空", 韩文="파공", 泰文="ทะลุเวหา" } },
        // 控制
        { "镇魂", new 语言Key(){ 简体中文="镇魂", 繁体中文="鎮魂", 英文="Soul-Quelling", 日文="鎮魂", 韩文="진혼", 泰文="กักวิญญาณ" } },
        { "摄魂", new 语言Key(){ 简体中文="摄魂", 繁体中文="攝魂", 英文="Soul-Capturing", 日文="摂魂", 韩文="섭혼", 泰文="ดูดวิญญาณ" } },
        { "勾魂", new 语言Key(){ 简体中文="勾魂", 繁体中文="勾魂", 英文="Soul-Hooking", 日文="勾魂", 韩文="구혼", 泰文="ลากวิญญาณ" } },
        { "锁魄", new 语言Key(){ 简体中文="锁魄", 繁体中文="鎖魄", 英文="Soul-Locking", 日文="鎖魄", 韩文="쇄백", 泰文="ล็อกวิญญาณ" } },
        { "焚心", new 语言Key(){ 简体中文="焚心", 繁体中文="焚心", 英文="Heart-Burning", 日文="焚心", 韩文="분심", 泰文="เผาหัวใจ" } },
        { "夺命", new 语言Key(){ 简体中文="夺命", 繁体中文="奪命", 英文="Life-Reaving", 日文="奪命", 韩文="탈명", 泰文="พรากชีวิต" } },
        { "迷魂", new 语言Key(){ 简体中文="迷魂", 繁体中文="迷魂", 英文="Soul-Bewildering", 日文="迷魂", 韩文="미혼", 泰文="มึนวิญญาณ" } },
        { "乱神", new 语言Key(){ 简体中文="乱神", 繁体中文="亂神", 英文="Mind-Chaos", 日文="乱神", 韩文="난신", 泰文="ป่วนจิต" } },
        { "诛魂", new 语言Key(){ 简体中文="诛魂", 繁体中文="誅魂", 英文="Soul-Slaying", 日文="誅魂", 韩文="주혼", 泰文="สังหารวิญญาณ" } },
        { "摄天", new 语言Key(){ 简体中文="摄天", 繁体中文="攝天", 英文="Heaven-Capturing", 日文="摂天", 韩文="섭천", 泰文="ดูดสวรรค์" } },
        { "九幽", new 语言Key(){ 简体中文="九幽", 繁体中文="九幽", 英文="Nine Abyss", 日文="九幽", 韩文="구유", 泰文="นพสุธา" } },
        { "幽冥", new 语言Key(){ 简体中文="幽冥", 繁体中文="幽冥", 英文="Underworld", 日文="幽冥", 韩文="유명", 泰文="ยมโลก" } },
        { "太阴", new 语言Key(){ 简体中文="太阴", 繁体中文="太陰", 英文="Shadow Moon", 日文="太陰", 韩文="태음", 泰文="จันทรา" } },
        { "罗刹", new 语言Key(){ 简体中文="罗刹", 繁体中文="羅剎", 英文="Rakshasa", 日文="羅刹", 韩文="나찰", 泰文="ราพณ์" } },
        { "劫灭", new 语言Key(){ 简体中文="劫灭", 繁体中文="劫滅", 英文="Calamity", 日文="劫滅", 韩文="겁멸", 泰文="ภัยพิบัติหายนะ" } },
        { "无心", new 语言Key(){ 简体中文="无心", 繁体中文="無心", 英文="Heartless", 日文="無心", 韩文="무심", 泰文="ไร้ใจ" } },
        { "玄机", new 语言Key(){ 简体中文="玄机", 繁体中文="玄機", 英文="Mystic", 日文="玄機", 韩文="현기", 泰文="กลลึกลับ" } },
        { "静心", new 语言Key(){ 简体中文="静心", 繁体中文="靜心", 英文="Calm Mind", 日文="静心", 韩文="정심", 泰文="ใจสงบ" } },
        { "定神", new 语言Key(){ 简体中文="定神", 繁体中文="定神", 英文="Steady Mind", 日文="定神", 韩文="정신", 泰文="จิตแน่ว" } },
        { "锁识", new 语言Key(){ 简体中文="锁识", 繁体中文="鎖識", 英文="Sense-Locking", 日文="鎖識", 韩文="쇄식", 泰文="ล็อกจิต" } },
        { "夺魄", new 语言Key(){ 简体中文="夺魄", 繁体中文="奪魄", 英文="Soul-Reaving", 日文="奪魄", 韩文="탈백", 泰文="พรากวิญญาณ" } },
        { "迷星", new 语言Key(){ 简体中文="迷星", 繁体中文="迷星", 英文="Bewildering Star", 日文="迷星", 韩文="미성", 泰文="ดาวหลง" } },
        { "缚星", new 语言Key(){ 简体中文="缚星", 繁体中文="縛星", 英文="Star-Binding", 日文="縛星", 韩文="박성", 泰文="พันธนาการดาว" } },
        { "踏云", new 语言Key(){ 简体中文="踏云", 繁体中文="踏雲", 英文="Cloud Treader", 日文="踏雲", 韩文="답운", 泰文="เหยียบเมฆ" } },
        { "御风", new 语言Key(){ 简体中文="御风", 繁体中文="御風", 英文="Wind-Riding", 日文="御風", 韩文="어풍", 泰文="ขี่ลม" } },
        { "凌虚", new 语言Key(){ 简体中文="凌虚", 繁体中文="凌虛", 英文="Void-Treading", 日文="凌虚", 韩文="능허", 泰文="เหนือสุญญตา" } },
        { "夺影", new 语言Key(){ 简体中文="夺影", 繁体中文="奪影", 英文="Shadow-Reaving", 日文="奪影", 韩文="탈영", 泰文="พรากเงา" } },
        { "迷踪", new 语言Key(){ 简体中文="迷踪", 繁体中文="迷蹤", 英文="Phantom Trace", 日文="迷蹤", 韩文="미종", 泰文="รอยเลือน" } },
        // 辅助
        { "回春", new 语言Key(){ 简体中文="回春", 繁体中文="回春", 英文="Spring-Restoring", 日文="回春", 韩文="회춘", 泰文="ฟื้นฟู" } },
        { "生息", new 语言Key(){ 简体中文="生息", 繁体中文="生息", 英文="Vitality", 日文="生息", 韩文="생식", 泰文="ฟื้นชีวิต" } },
        { "聚灵", new 语言Key(){ 简体中文="聚灵", 繁体中文="聚靈", 英文="Spirit-Gathering", 日文="聚霊", 韩文="취령", 泰文="รวมวิญญาณ" } },
        { "渡厄", new 语言Key(){ 简体中文="渡厄", 繁体中文="渡厄", 英文="Calamity-Ferrying", 日文="渡厄", 韩文="도액", 泰文="ข้ามเคราะห์" } },
        { "慈航", new 语言Key(){ 简体中文="慈航", 繁体中文="慈航", 英文="Merciful Voyage", 日文="慈航", 韩文="자항", 泰文="เรือเมตตา" } },
        { "甘露", new 语言Key(){ 简体中文="甘露", 繁体中文="甘露", 英文="Sweet Dew", 日文="甘露", 韩文="감로", 泰文="น้ำทิพย์" } },
        { "琼华", new 语言Key(){ 简体中文="琼华", 繁体中文="瓊華", 英文="Jade Splendor", 日文="瓊華", 韩文="경화", 泰文="หยกงาม" } },
        { "玄清", new 语言Key(){ 简体中文="玄清", 繁体中文="玄清", 英文="Mystic Purity", 日文="玄清", 韩文="현청", 泰文="บริสุทธิ์ลึก" } },
        { "太上", new 语言Key(){ 简体中文="太上", 繁体中文="太上", 英文="Supreme", 日文="太上", 韩文="태상", 泰文="ไท่ซ่าง" } },
        { "太素", new 语言Key(){ 简体中文="太素", 繁体中文="太素", 英文="Primal Simplicity", 日文="太素", 韩文="태소", 泰文="ไท่ซู่" } },
        { "天工", new 语言Key(){ 简体中文="天工", 繁体中文="天工", 英文="Heavenly Craft", 日文="天工", 韩文="천공", 泰文="ฝีมือสวรรค์" } },
        { "造化", new 语言Key(){ 简体中文="造化", 繁体中文="造化", 英文="Creation", 日文="造化", 韩文="조화", 泰文="เนรมิต" } },
        { "无极", new 语言Key(){ 简体中文="无极", 繁体中文="無極", 英文="Boundless", 日文="無極", 韩文="무극", 泰文="ไร้ขอบเขต" } },
        { "无量", new 语言Key(){ 简体中文="无量", 繁体中文="無量", 英文="Immeasurable", 日文="無量", 韩文="무량", 泰文="ประมาณมิได้" } },
        { "无垢", new 语言Key(){ 简体中文="无垢", 繁体中文="無垢", 英文="Stainless", 日文="無垢", 韩文="무구", 泰文="ไร้มลทิน" } },
        { "道源", new 语言Key(){ 简体中文="道源", 繁体中文="道源", 英文="Tao Source", 日文="道源", 韩文="도원", 泰文="ต้นธารเต๋า" } },
        { "凝露", new 语言Key(){ 简体中文="凝露", 繁体中文="凝露", 英文="Dew", 日文="凝露", 韩文="응로", 泰文="น้ำค้างรวม" } },
        { "清心", new 语言Key(){ 简体中文="清心", 繁体中文="清心", 英文="Pure Heart", 日文="清心", 韩文="청심", 泰文="ใจบริสุทธิ์" } },
        { "玄青", new 语言Key(){ 简体中文="玄青", 繁体中文="玄青", 英文="Mystic Blue", 日文="玄青", 韩文="현청", 泰文="ครามลึก" } },
        { "混元", new 语言Key(){ 简体中文="混元", 繁体中文="混元", 英文="Primordial Origin", 日文="混元", 韩文="혼원", 泰文="ปฐมธาตุ" } },
        { "流云", new 语言Key(){ 简体中文="流云", 繁体中文="流雲", 英文="Drifting Cloud", 日文="流雲", 韩文="유운", 泰文="เมฆลอย" } },
        // 射手
        { "穿云", new 语言Key(){ 简体中文="穿云", 繁体中文="穿雲", 英文="Cloud-Piercing", 日文="穿雲", 韩文="천운", 泰文="ทะลุเมฆ" } },
        { "破风", new 语言Key(){ 简体中文="破风", 繁体中文="破風", 英文="Wind-Splitting", 日文="破風", 韩文="파풍", 泰文="ฝ่าลม" } },
        { "惊弦", new 语言Key(){ 简体中文="惊弦", 繁体中文="驚弦", 英文="Thunder String", 日文="驚弦", 韩文="경현", 泰文="สายสะเทือน" } },
        { "落雁", new 语言Key(){ 简体中文="落雁", 繁体中文="落雁", 英文="Falling Goose", 日文="落雁", 韩文="낙안", 泰文="หงส์ร่วง" } },
        { "贯日", new 语言Key(){ 简体中文="贯日", 繁体中文="貫日", 英文="Sun-Piercing", 日文="貫日", 韩文="관일", 泰文="ทะลุดวงตะวัน" } },
        { "射日", new 语言Key(){ 简体中文="射日", 繁体中文="射日", 英文="Sun-Shooting", 日文="射日", 韩文="사일", 泰文="ยิงดวงตะวัน" } },
        { "天穹", new 语言Key(){ 简体中文="天穹", 繁体中文="天穹", 英文="Sky Vault", 日文="天穹", 韩文="천궁", 泰文="ฟากฟ้า" } },
        { "破军", new 语言Key(){ 简体中文="破军", 繁体中文="破軍", 英文="Army-Breaking", 日文="破軍", 韩文="파군", 泰文="ทำลายทัพ" } },
        { "流光", new 语言Key(){ 简体中文="流光", 繁体中文="流光", 英文="Flowing Light", 日文="流光", 韩文="유광", 泰文="แสงพราว" } },
        { "星陨", new 语言Key(){ 简体中文="星陨", 繁体中文="星隕", 英文="Fallen Star", 日文="星隕", 韩文="성운", 泰文="ดาวตก" } },
        { "归墟", new 语言Key(){ 简体中文="归墟", 繁体中文="歸墟", 英文="Abyss Return", 日文="帰墟", 韩文="귀허", 泰文="เหวง้าง" } },
        { "大荒", new 语言Key(){ 简体中文="大荒", 繁体中文="大荒", 英文="Wild Wastes", 日文="大荒", 韩文="대황", 泰文="แดนร้าง" } },
        { "震天", new 语言Key(){ 简体中文="震天", 繁体中文="震天", 英文="Heaven-Shaking", 日文="震天", 韩文="진천", 泰文="สะเทือนฟ้า" } },
        { "诛神", new 语言Key(){ 简体中文="诛神", 繁体中文="誅神", 英文="Divine-Purging", 日文="誅神", 韩文="주신", 泰文="ล้างเทพ" } },
        { "无咎", new 语言Key(){ 简体中文="无咎", 繁体中文="無咎", 英文="Blameless", 日文="無咎", 韩文="무구", 泰文="ไร้โทษ" } },
        { "鹰眼", new 语言Key(){ 简体中文="鹰眼", 繁体中文="鷹眼", 英文="Eagle Eye", 日文="鷹眼", 韩文="응안", 泰文="ตาเหยี่ยว" } },
        { "疾目", new 语言Key(){ 简体中文="疾目", 繁体中文="疾目", 英文="Swift Eye", 日文="疾目", 韩文="질목", 泰文="ตาฉับไว" } },
        { "凝眸", new 语言Key(){ 简体中文="凝眸", 繁体中文="凝眸", 英文="Gazing Eye", 日文="凝眸", 韩文="응모", 泰文="จ้องมอง" } },
        { "穿杨", new 语言Key(){ 简体中文="穿杨", 繁体中文="穿楊", 英文="Piercing Aim", 日文="穿楊", 韩文="천양", 泰文="ทะลุใบหลิว" } },
        { "疾风", new 语言Key(){ 简体中文="疾风", 繁体中文="疾風", 英文="Gale", 日文="疾風", 韩文="질풍", 泰文="ลมกรรโชก" } },
        { "轻云", new 语言Key(){ 简体中文="轻云", 繁体中文="輕雲", 英文="Light Cloud", 日文="軽雲", 韩文="경운", 泰文="เมฆเบา" } },
        { "追影", new 语言Key(){ 简体中文="追影", 繁体中文="追影", 英文="Shadow-Chasing", 日文="追影", 韩文="추영", 泰文="ไล่เงา" } },
        { "逐月", new 语言Key(){ 简体中文="逐月", 繁体中文="逐月", 英文="Moon-Chasing", 日文="逐月", 韩文="축월", 泰文="ไล่จันทรา" } },
        { "裂风", new 语言Key(){ 简体中文="裂风", 繁体中文="裂風", 英文="Wind-Rending", 日文="裂風", 韩文="열풍", 泰文="ฉีกลม" } },
        { "追电", new 语言Key(){ 简体中文="追电", 繁体中文="追電", 英文="Lightning-Chasing", 日文="追電", 韩文="추전", 泰文="ไล่สายฟ้า" } },
        { "逐影", new 语言Key(){ 简体中文="逐影", 繁体中文="逐影", 英文="Shadow-Pursuing", 日文="逐影", 韩文="축영", 泰文="ตามเงา" } },
        { "掠云", new 语言Key(){ 简体中文="掠云", 繁体中文="掠雲", 英文="Skimming Cloud", 日文="掠雲", 韩文="약운", 泰文="เฉียดเมฆ" } },
        { "踏月", new 语言Key(){ 简体中文="踏月", 繁体中文="踏月", 英文="Moon-Treading", 日文="踏月", 韩文="답월", 泰文="เหยียบจันทรา" } },
        // 法师
        { "引雷", new 语言Key(){ 简体中文="引雷", 繁体中文="引雷", 英文="Thunder-Calling", 日文="引雷", 韩文="인뢰", 泰文="เรียกสายฟ้า" } },
        { "聚雷", new 语言Key(){ 简体中文="聚雷", 繁体中文="聚雷", 英文="Thunder-Gathering", 日文="聚雷", 韩文="취뢰", 泰文="รวมสายฟ้า" } },
        { "玄雷", new 语言Key(){ 简体中文="玄雷", 繁体中文="玄雷", 英文="Mystic Thunder", 日文="玄雷", 韩文="현뢰", 泰文="สายฟ้าลึก" } },
        { "紫霄", new 语言Key(){ 简体中文="紫霄", 繁体中文="紫霄", 英文="Purple Heaven", 日文="紫霄", 韩文="자소", 泰文="นภาม่วง" } },
        { "九霄", new 语言Key(){ 简体中文="九霄", 繁体中文="九霄", 英文="Ninth Heaven", 日文="九霄", 韩文="구소", 泰文="นพนภา" } },
        { "雷池", new 语言Key(){ 简体中文="雷池", 繁体中文="雷池", 英文="Thunder Pool", 日文="雷池", 韩文="뇌지", 泰文="สระสายฟ้า" } },
        { "万象", new 语言Key(){ 简体中文="万象", 繁体中文="萬象", 英文="Myriad Forms", 日文="万象", 韩文="만상", 泰文="หมื่นลักษณ์" } },
        { "星河", new 语言Key(){ 简体中文="星河", 繁体中文="星河", 英文="Star River", 日文="星河", 韩文="성하", 泰文="ธารดารา" } },
        { "先天", new 语言Key(){ 简体中文="先天", 繁体中文="先天", 英文="Innate", 日文="先天", 韩文="선천", 泰文="แต่กำเนิด" } },
        { "太一", new 语言Key(){ 简体中文="太一", 繁体中文="太一", 英文="The One", 日文="太一", 韩文="태일", 泰文="ไท่อี" } },
        { "玄天", new 语言Key(){ 简体中文="玄天", 繁体中文="玄天", 英文="Mystic Heaven", 日文="玄天", 韩文="현천", 泰文="นภาลึก" } },
        { "天罚", new 语言Key(){ 简体中文="天罚", 繁体中文="天罰", 英文="Heaven's Wrath", 日文="天罰", 韩文="천벌", 泰文="ทัณฑ์สวรรค์" } },
        { "太初", new 语言Key(){ 简体中文="太初", 繁体中文="太初", 英文="Primal Dawn", 日文="太初", 韩文="태초", 泰文="ปฐมกาล" } },
        { "凝神", new 语言Key(){ 简体中文="凝神", 繁体中文="凝神", 英文="Focused Spirit", 日文="凝神", 韩文="응신", 泰文="จิตแน่ว" } },
        { "定识", new 语言Key(){ 简体中文="定识", 繁体中文="定識", 英文="Steady Sense", 日文="定識", 韩文="정식", 泰文="จิตมั่น" } },
        { "凌波", new 语言Key(){ 简体中文="凌波", 繁体中文="凌波", 英文="Wave-Riding", 日文="凌波", 韩文="능파", 泰文="เหนือคลื่น" } },
        { "踏虚", new 语言Key(){ 简体中文="踏虚", 繁体中文="踏虛", 英文="Void-Treading", 日文="踏虚", 韩文="답허", 泰文="เหยียบสุญญตา" } },
        { "步云", new 语言Key(){ 简体中文="步云", 繁体中文="步雲", 英文="Cloud Walking", 日文="歩雲", 韩文="보운", 泰文="ย่างเมฆ" } },
    };

    /// <summary>每种法器的器名后缀（用于拆出阶数前缀）。</summary>
    private static readonly Dictionary<法器Type, string> 法器阶数后缀Dic = new Dictionary<法器Type, string>()
    {
        { 法器Type.战士武器, "剑" }, { 法器Type.战士头盔, "盔" }, { 法器Type.战士衣服, "铠" }, { 法器Type.战士鞋子, "靴" },
        { 法器Type.控制武器, "铃" }, { 法器Type.控制头盔, "帽" }, { 法器Type.控制衣服, "袍" }, { 法器Type.控制鞋子, "履" },
        { 法器Type.辅助武器, "杖" }, { 法器Type.辅助头盔, "冠" }, { 法器Type.辅助衣服, "衣" }, { 法器Type.辅助鞋子, "履" },
        { 法器Type.射手武器, "弓" }, { 法器Type.射手头盔, "盔" }, { 法器Type.射手衣服, "甲" }, { 法器Type.射手鞋子, "靴" },
        { 法器Type.法师武器, "杖" }, { 法器Type.法师头盔, "冠" }, { 法器Type.法师衣服, "袍" }, { 法器Type.法师鞋子, "履" },
    };

    private static Dictionary<法器Type, string[]> 多语言阶数名缓存;
    private static 语言Type 多语言阶数名缓存语言 = (语言Type)(-1);

    /// <summary>
    /// 16阶法器名的6语言表：简中直接复用原表（逐字一致），其余语言由「阶数前缀 + 器名后缀」按各语言语序拼成，
    /// 首次取用时按当前语言构建并缓存，切换语言后自动重建。
    /// </summary>
    public static Dictionary<法器Type, string[]> 多语言法器阶数名Dic
    {
        get
        {
            语言Type 语言 = PlayerData.S.当前语言;
            if (多语言阶数名缓存 != null && 多语言阶数名缓存语言 == 语言) return 多语言阶数名缓存;

            var 结果 = new Dictionary<法器Type, string[]>();
            foreach (var kv in 法器阶数名Dic)
            {
                string[] 中文名 = kv.Value;
                if (中文名 == null || 语言 == 语言Type.简体中文)
                {
                    结果[kv.Key] = 中文名;
                    continue;
                }

                string 后缀 = 法器阶数后缀Dic.TryGetValue(kv.Key, out var s) ? s : "";
                var 译名 = new string[中文名.Length];
                for (int i = 0; i < 中文名.Length; i++)
                {
                    string 前缀 = 后缀.Length > 0 && 中文名[i].EndsWith(后缀)
                        ? 中文名[i].Substring(0, 中文名[i].Length - 后缀.Length)
                        : 中文名[i];
                    译名[i] = 拼接阶数名(语言, 前缀, 后缀);
                }
                结果[kv.Key] = 译名;
            }

            多语言阶数名缓存 = 结果;
            多语言阶数名缓存语言 = 语言;
            return 结果;
        }
    }

    /// <summary>按各语言语序拼接阶数名：中日韩为前缀+后缀，泰文为后缀+前缀，英文以空格分隔。</summary>
    private static string 拼接阶数名(语言Type 语言, string 中文前缀, string 中文后缀)
    {
        string 前缀 = 法器阶数前缀多语言.TryGetValue(中文前缀, out var 前缀key) ? 取多语言(前缀key) : 中文前缀;
        string 后缀 = 法器阶数后缀多语言.TryGetValue(中文后缀, out var 后缀key) ? 取多语言(后缀key) : 中文后缀;

        switch (语言)
        {
            case 语言Type.英文: return 前缀 + " " + 后缀;
            case 语言Type.泰文: return 后缀 + 前缀;
            default: return 前缀 + 后缀;
        }
    }

    public static Dictionary<法器Type, string[]> 法器阶数名Dic = new Dictionary<法器Type, string[]>()
    {
        // 战士
        { 法器Type.战士武器, new[]{ "崩山剑", "裂石剑", "断岳剑", "镇岳剑", "焚天剑", "裂空剑", "斩星剑", "覆海剑", "诛仙剑", "太阿剑", "玄黄剑", "混沌剑", "鸿蒙剑", "弑神剑", "万劫剑", "无相剑" } },
        { 法器Type.战士头盔, new[]{ "镇岳盔", "磐石盔", "裂地盔", "玄光盔", "焚天盔", "裂空盔", "龙鳞盔", "山河盔", "诛邪盔", "太虚盔", "玄黄盔", "混沌盔", "鸿蒙盔", "弑神盔", "万劫盔", "无相盔" } },
        { 法器Type.战士衣服, new[]{ "玄武铠", "铁壁铠", "磐岳铠", "玄光铠", "焚天铠", "龙鳞铠", "星辉铠", "山海铠", "诛邪铠", "太虚铠", "玄黄铠", "混沌铠", "鸿蒙铠", "弑神铠", "万劫铠", "无相铠" } },
        { 法器Type.战士鞋子, new[]{ "惊雷靴", "踏山靴", "裂地靴", "玄岳靴", "焚天靴", "追星靴", "云海靴", "破空靴", "诛邪靴", "太虚靴", "玄黄靴", "混沌靴", "鸿蒙靴", "弑神靴", "万劫靴", "无相靴" } },
        // 控制
        { 法器Type.控制武器, new[]{ "镇魂铃", "摄魂铃", "勾魂铃", "锁魄铃", "焚心铃", "夺命铃", "迷魂铃", "乱神铃", "诛魂铃", "摄天铃", "九幽铃", "幽冥铃", "太阴铃", "罗刹铃", "劫灭铃", "无心铃" } },
        { 法器Type.控制头盔, new[]{ "玄机帽", "静心帽", "定神帽", "锁识帽", "焚心帽", "夺魄帽", "迷星帽", "乱神帽", "诛魂帽", "摄天帽", "九幽帽", "幽冥帽", "太阴帽", "罗刹帽", "劫灭帽", "无心帽" } },
        { 法器Type.控制衣服, new[]{ "缚星袍", "定魂袍", "摄魂袍", "锁识袍", "焚心袍", "夺魄袍", "迷星袍", "乱神袍", "诛魂袍", "摄天袍", "九幽袍", "幽冥袍", "太阴袍", "罗刹袍", "劫灭袍", "无心袍" } },
        { 法器Type.控制鞋子, new[]{ "踏云履", "御风履", "凌虚履", "玄机履", "焚心履", "夺影履", "迷踪履", "乱神履", "诛魂履", "摄天履", "九幽履", "幽冥履", "太阴履", "罗刹履", "劫灭履", "无心履" } },
        // 辅助
        { 法器Type.辅助武器, new[]{ "回春杖", "生息杖", "聚灵杖", "渡厄杖", "慈航杖", "甘露杖", "琼华杖", "玄清杖", "太上杖", "太素杖", "天工杖", "造化杖", "无极杖", "无量杖", "无垢杖", "道源杖" } },
        { 法器Type.辅助头盔, new[]{ "聚灵冠", "凝露冠", "清心冠", "渡厄冠", "慈航冠", "甘露冠", "琼华冠", "玄清冠", "太上冠", "太素冠", "天工冠", "造化冠", "无极冠", "无量冠", "无垢冠", "道源冠" } },
        { 法器Type.辅助衣服, new[]{ "慈航衣", "生息衣", "聚灵衣", "渡厄衣", "甘露衣", "琼华衣", "玄青衣", "太上衣", "太素衣", "天工衣", "造化衣", "无极衣", "无量衣", "无垢衣", "道源衣", "混元衣" } },
        { 法器Type.辅助鞋子, new[]{ "流云履", "生息履", "聚灵履", "渡厄履", "慈航履", "甘露履", "琼华履", "玄清履", "太上履", "太素履", "天工履", "造化履", "无极履", "无量履", "无垢履", "道源履" } },
        // 射手
        { 法器Type.射手武器, new[]{ "穿云弓", "破风弓", "惊弦弓", "落雁弓", "裂空弓", "贯日弓", "射日弓", "天穹弓", "破军弓", "流光弓", "星陨弓", "归墟弓", "大荒弓", "震天弓", "诛神弓", "无咎弓" } },
        { 法器Type.射手头盔, new[]{ "鹰眼盔", "疾目盔", "凝眸盔", "穿杨盔", "破风盔", "贯日盔", "射日盔", "天穹盔", "破军盔", "流光盔", "星陨盔", "归墟盔", "大荒盔", "震天盔", "诛神盔", "无咎盔" } },
        { 法器Type.射手衣服, new[]{ "疾风甲", "轻云甲", "追影甲", "逐月甲", "裂风甲", "贯日甲", "射日甲", "天穹甲", "破军甲", "流光甲", "星陨甲", "归墟甲", "大荒甲", "震天甲", "诛神甲", "无咎甲" } },
        { 法器Type.射手鞋子, new[]{ "追电靴", "逐影靴", "掠云靴", "踏月靴", "裂风靴", "贯日靴", "射日靴", "天穹靴", "破军靴", "流光靴", "星陨靴", "归墟靴", "大荒靴", "震天靴", "诛神靴", "无咎靴" } },
        // 法师
        { 法器Type.法师武器, new[]{ "引雷杖", "聚雷杖", "玄雷杖", "紫霄杖", "九霄杖", "雷池杖", "万象杖", "星河杖", "先天杖", "太一杖", "玄天杖", "天罚杖", "诛仙杖", "太初杖", "鸿蒙杖", "无相杖" } },
        { 法器Type.法师头盔, new[]{ "凝神冠", "静心冠", "定识冠", "紫霄冠", "九霄冠", "雷池冠", "万象冠", "星河冠", "先天冠", "太一冠", "玄天冠", "天罚冠", "诛仙冠", "太初冠", "鸿蒙冠", "无相冠" } },
        { 法器Type.法师衣服, new[]{ "万象袍", "聚灵袍", "玄机袍", "紫霄袍", "九霄袍", "雷池袍", "星河袍", "流云袍", "先天袍", "太一袍", "玄天袍", "天罚袍", "诛仙袍", "太初袍", "鸿蒙袍", "无相袍" } },
        { 法器Type.法师鞋子, new[]{ "凌波履", "踏虚履", "步云履", "紫霄履", "九霄履", "雷池履", "星河履", "玄光履", "先天履", "太一履", "玄天履", "天罚履", "诛仙履", "太初履", "鸿蒙履", "无相履" } },
    };

    // ==================== 法器品质与阶数随机 ====================

    /// <summary>
    /// 按阶数对应的概率表随机品质（万分比，先抽荒品再往下）
    /// 概率表按 黄→荒 顺序存的是各品质的累计阈值
    /// </summary>
    public static QualityType Random品质(int 阶数)
    {
        float random = Random.Range(0f, 10000f);
        QualityType[] qualities = { QualityType.荒品, QualityType.洪品, QualityType.宙品, QualityType.宇品, QualityType.天品, QualityType.地品, QualityType.玄品, QualityType.黄品 };
        int[] 阈值索引 = { 7, 6, 5, 4, 3, 2, 1, 0 };
        if (!法器打造品质概率.TryGetValue(Mathf.Clamp(阶数, 1, 16), out var 概率表))
        {
            return QualityType.黄品;
        }
        for (int i = 0; i < qualities.Length; i++)
        {
            if (i == 0)
            {
                if (random < 概率表[阈值索引[i]]*(1f+属性config.仙子总属性.加荒品打造概率/100f)) return qualities[i];
            }
            else
            {
                if (random < 概率表[阈值索引[i]]) return qualities[i];
            }
        }
        return QualityType.黄品;
    }

    // ==================== 掉落 ====================

    public static List<float> 掉落数量概率List = new List<float>()
    {
        10, 40, 30, 15, 5
    };

    /// <summary>
    /// 法器材料掉落概率（前8阶，对应旧8品质；9~16阶暂时不掉落）
    /// </summary>
    public static Dictionary<JingJieType, List<float>> 法器材料掉落概率Dic = new Dictionary<JingJieType, List<float>>()
    {
        // 索引对应阶数-1：[0]=1阶, [1]=2阶, ..., [7]=8阶, [8~15]=0
        { JingJieType.练气 , new List<float>(){100,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0}},
        { JingJieType.筑基 , new List<float>(){80,20,0,0,0,0,0,0,0,0,0,0,0,0,0,0}},
        { JingJieType.金丹 , new List<float>(){50,50,0,0,0,0,0,0,0,0,0,0,0,0,0,0}},
        { JingJieType.元婴 , new List<float>(){10,70,20,0,0,0,0,0,0,0,0,0,0,0,0,0}},
        { JingJieType.化神 , new List<float>(){0,50,50,0,0,0,0,0,0,0,0,0,0,0,0,0}},
        { JingJieType.合体 , new List<float>(){0,20,70,10,0,0,0,0,0,0,0,0,0,0,0,0}},
        { JingJieType.大乘 , new List<float>(){0,0,80,20,0,0,0,0,0,0,0,0,0,0,0,0}},
        { JingJieType.天仙 , new List<float>(){0,0,60,40,0,0,0,0,0,0,0,0,0,0,0,0}},
        { JingJieType.玄仙 , new List<float>(){0,0,40,50,10,0,0,0,0,0,0,0,0,0,0,0}},
        { JingJieType.金仙 , new List<float>(){0,0,10,70,20,0,0,0,0,0,0,0,0,0,0,0}},
        { JingJieType.太乙金仙 , new List<float>(){0,0,0,70,30,0,0,0,0,0,0,0,0,0,0,0}},
        { JingJieType.大罗金仙 , new List<float>(){0,0,15,40,40,5,0,0,0,0,0,0,0,0,0,0}},
        { JingJieType.准圣 , new List<float>(){0,0,10,30,50,10,0,0,0,0,0,0,0,0,0,0}},
        { JingJieType.圣人 , new List<float>(){0,0,0,25,60,15,0,0,0,0,0,0,0,0,0,0}},
        { JingJieType.天道圣人 , new List<float>(){0,0,0,0,62,35,3,0,0,0,0,0,0,0,0,0}},
        { JingJieType.大道圣人 , new List<float>(){0,0,0,0,45,50,5,0,0,0,0,0,0,0,0,0}},
        { JingJieType.混元圣人 , new List<float>(){0,0,0,0,25,65,10,0,0,0,0,0,0,0,0,0}},
        { JingJieType.鸿蒙 , new List<float>(){0,0,0,0,14,70,15,1,0,0,0,0,0,0,0,0}},
    };

    public static 法器 Get坊市法器(法器Type type, QualityType qualityType, int 阶数)
    {
        法器 法器 = new 法器();
        法器.法器Type = type;
        法器.品质 = qualityType;
        法器.阶数 = 阶数;
        法器.list = Get法器附加属性(qualityType, 阶数);
        int 孔个数 = Get孔数量(qualityType);
        for (int i = 0; i < 孔个数; i++)
        {
            法器.仙石list.Add(new 仙石() { type = 仙石Type.None, quality = QualityType.None, list = null });
        }
        return 法器;
    }

    public static 法器材料 单次法器材料掉落(JingJieType jingJieType)
    {
        int 掉落阶数 = 1;
        float count = 0;
        float 阶数random = Random.Range(0, 100);
        if (法器材料掉落概率Dic.ContainsKey(jingJieType))
        {
            var probList = 法器材料掉落概率Dic[jingJieType];
            for (int i = 0; i < probList.Count; i++)
            {
                count += probList[i];
                if (阶数random < count)
                {
                    掉落阶数 = i + 1;
                    break;
                }
            }
        }

        法器材料 法器材料 = new 法器材料();
        法器材料.阶数 = 掉落阶数;
        法器材料.法器材料Type = (法器材料Type)Random.Range(1, 5);
        return 法器材料;
    }

    public static List<法器材料> Get关卡法器材料掉落(JingJieType jingJieType)
    {
        int 掉落数量 = 0;
        float count = 0;
        float 数量random = Random.Range(0, 100);
        foreach (var item in 掉落数量概率List)
        {
            count += item;
            if (数量random < count) break;
            掉落数量++;
        }

        掉落数量 = (int)(掉落数量 * 属性config.总掉宝率);
        List<法器材料> list = new List<法器材料>();
        for (int i = 0; i < 掉落数量; i++)
        {
            list.Add(单次法器材料掉落(jingJieType));
        }
        return list;
    }

    // ==================== 附加属性Minmaxes（16阶基础值，不含品质倍率） ====================

    public static Dictionary<法器附加属性品质type, minmax> 法器Minmaxes = new Dictionary<法器附加属性品质type, minmax>()
    {
        // ===== 冰霜伤害 =====
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.冰霜伤害, 阶数=1}, new minmax(){min = 5, max = 10}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.冰霜伤害, 阶数=2}, new minmax(){min = 10, max = 20}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.冰霜伤害, 阶数=3}, new minmax(){min = 20, max = 40}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.冰霜伤害, 阶数=4}, new minmax(){min = 40, max = 80}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.冰霜伤害, 阶数=5}, new minmax(){min = 80, max = 120}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.冰霜伤害, 阶数=6}, new minmax(){min = 120, max = 250}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.冰霜伤害, 阶数=7}, new minmax(){min = 250, max = 500}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.冰霜伤害, 阶数=8}, new minmax(){min = 500, max = 1000}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.冰霜伤害, 阶数=9}, new minmax(){min = 1000, max = 1500}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.冰霜伤害, 阶数=10}, new minmax(){min = 1500, max = 2200}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.冰霜伤害, 阶数=11}, new minmax(){min = 2200, max = 3200}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.冰霜伤害, 阶数=12}, new minmax(){min = 3200, max = 4600}}, 
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.冰霜伤害, 阶数=13}, new minmax(){min = 4600, max = 6500}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.冰霜伤害, 阶数=14}, new minmax(){min = 6500, max = 9000}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.冰霜伤害, 阶数=15}, new minmax(){min = 9000, max = 12000}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.冰霜伤害, 阶数=16}, new minmax(){min = 12000, max = 16000}}, 

        // ===== 火焰伤害 =====
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.火焰伤害, 阶数=1}, new minmax(){min = 5, max = 10}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.火焰伤害, 阶数=2}, new minmax(){min = 10, max = 20}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.火焰伤害, 阶数=3}, new minmax(){min = 20, max = 40}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.火焰伤害, 阶数=4}, new minmax(){min = 40, max = 80}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.火焰伤害, 阶数=5}, new minmax(){min = 80, max = 120}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.火焰伤害, 阶数=6}, new minmax(){min = 120, max = 250}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.火焰伤害, 阶数=7}, new minmax(){min = 250, max = 500}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.火焰伤害, 阶数=8}, new minmax(){min = 500, max = 1000}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.火焰伤害, 阶数=9}, new minmax(){min = 1000, max = 1500}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.火焰伤害, 阶数=10}, new minmax(){min = 1500, max = 2200}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.火焰伤害, 阶数=11}, new minmax(){min = 2200, max = 3200}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.火焰伤害, 阶数=12}, new minmax(){min = 3200, max = 4600}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.火焰伤害, 阶数=13}, new minmax(){min = 4600, max = 6500}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.火焰伤害, 阶数=14}, new minmax(){min = 6500, max = 9000}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.火焰伤害, 阶数=15}, new minmax(){min = 9000, max = 12000}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.火焰伤害, 阶数=16}, new minmax(){min = 12000, max = 16000}},

        // ===== 黑暗伤害 =====
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.黑暗伤害, 阶数=1}, new minmax(){min = 5, max = 10}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.黑暗伤害, 阶数=2}, new minmax(){min = 10, max = 20}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.黑暗伤害, 阶数=3}, new minmax(){min = 20, max = 40}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.黑暗伤害, 阶数=4}, new minmax(){min = 40, max = 80}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.黑暗伤害, 阶数=5}, new minmax(){min = 80, max = 120}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.黑暗伤害, 阶数=6}, new minmax(){min = 120, max = 250}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.黑暗伤害, 阶数=7}, new minmax(){min = 250, max = 500}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.黑暗伤害, 阶数=8}, new minmax(){min = 500, max = 1000}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.黑暗伤害, 阶数=9}, new minmax(){min = 1000, max = 1500}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.黑暗伤害, 阶数=10}, new minmax(){min = 1500, max = 2200}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.黑暗伤害, 阶数=11}, new minmax(){min = 2200, max = 3200}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.黑暗伤害, 阶数=12}, new minmax(){min = 3200, max = 4600}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.黑暗伤害, 阶数=13}, new minmax(){min = 4600, max = 6500}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.黑暗伤害, 阶数=14}, new minmax(){min = 6500, max = 9000}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.黑暗伤害, 阶数=15}, new minmax(){min = 9000, max = 12000}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.黑暗伤害, 阶数=16}, new minmax(){min = 12000, max = 16000}},

        // ===== 雷电伤害 =====
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.雷电伤害, 阶数=1}, new minmax(){min = 5, max = 10}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.雷电伤害, 阶数=2}, new minmax(){min = 10, max = 20}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.雷电伤害, 阶数=3}, new minmax(){min = 20, max = 40}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.雷电伤害, 阶数=4}, new minmax(){min = 40, max = 80}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.雷电伤害, 阶数=5}, new minmax(){min = 80, max = 120}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.雷电伤害, 阶数=6}, new minmax(){min = 120, max = 250}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.雷电伤害, 阶数=7}, new minmax(){min = 250, max = 500}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.雷电伤害, 阶数=8}, new minmax(){min = 500, max = 1000}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.雷电伤害, 阶数=9}, new minmax(){min = 1000, max = 1500}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.雷电伤害, 阶数=10}, new minmax(){min = 1500, max = 2200}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.雷电伤害, 阶数=11}, new minmax(){min = 2200, max = 3200}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.雷电伤害, 阶数=12}, new minmax(){min = 3200, max = 4600}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.雷电伤害, 阶数=13}, new minmax(){min = 4600, max = 6500}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.雷电伤害, 阶数=14}, new minmax(){min = 6500, max = 9000}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.雷电伤害, 阶数=15}, new minmax(){min = 9000, max = 12000}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.雷电伤害, 阶数=16}, new minmax(){min = 12000, max = 16000}},

        // ===== 物理伤害 =====
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.物理伤害, 阶数=1}, new minmax(){min = 5, max = 10}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.物理伤害, 阶数=2}, new minmax(){min = 10, max = 20}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.物理伤害, 阶数=3}, new minmax(){min = 20, max = 40}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.物理伤害, 阶数=4}, new minmax(){min = 40, max = 80}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.物理伤害, 阶数=5}, new minmax(){min = 80, max = 120}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.物理伤害, 阶数=6}, new minmax(){min = 120, max = 250}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.物理伤害, 阶数=7}, new minmax(){min = 250, max = 500}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.物理伤害, 阶数=8}, new minmax(){min = 500, max = 1000}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.物理伤害, 阶数=9}, new minmax(){min = 1000, max = 1500}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.物理伤害, 阶数=10}, new minmax(){min = 1500, max = 2200}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.物理伤害, 阶数=11}, new minmax(){min = 2200, max = 3200}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.物理伤害, 阶数=12}, new minmax(){min = 3200, max = 4600}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.物理伤害, 阶数=13}, new minmax(){min = 4600, max = 6500}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.物理伤害, 阶数=14}, new minmax(){min = 6500, max = 9000}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.物理伤害, 阶数=15}, new minmax(){min = 9000, max = 12000}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.物理伤害, 阶数=16}, new minmax(){min = 12000, max = 16000}},

        // ===== 冰霜穿透 =====
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.冰霜穿透, 阶数=1}, new minmax(){min = 5, max = 8}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.冰霜穿透, 阶数=2}, new minmax(){min = 8, max = 15}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.冰霜穿透, 阶数=3}, new minmax(){min = 15, max = 30}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.冰霜穿透, 阶数=4}, new minmax(){min = 30, max = 50}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.冰霜穿透, 阶数=5}, new minmax(){min = 50, max = 80}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.冰霜穿透, 阶数=6}, new minmax(){min = 80, max = 120}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.冰霜穿透, 阶数=7}, new minmax(){min = 120, max = 200}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.冰霜穿透, 阶数=8}, new minmax(){min = 200, max = 400}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.冰霜穿透, 阶数=9}, new minmax(){min = 400, max = 600}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.冰霜穿透, 阶数=10}, new minmax(){min = 600, max = 900}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.冰霜穿透, 阶数=11}, new minmax(){min = 900, max = 1300}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.冰霜穿透, 阶数=12}, new minmax(){min = 1300, max = 1800}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.冰霜穿透, 阶数=13}, new minmax(){min = 1800, max = 2500}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.冰霜穿透, 阶数=14}, new minmax(){min = 2500, max = 3500}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.冰霜穿透, 阶数=15}, new minmax(){min = 3500, max = 5000}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.冰霜穿透, 阶数=16}, new minmax(){min = 5000, max = 7000}},

        // ===== 火焰穿透 =====
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.火焰穿透, 阶数=1}, new minmax(){min = 5, max = 8}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.火焰穿透, 阶数=2}, new minmax(){min = 8, max = 15}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.火焰穿透, 阶数=3}, new minmax(){min = 15, max = 30}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.火焰穿透, 阶数=4}, new minmax(){min = 30, max = 50}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.火焰穿透, 阶数=5}, new minmax(){min = 50, max = 80}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.火焰穿透, 阶数=6}, new minmax(){min = 80, max = 120}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.火焰穿透, 阶数=7}, new minmax(){min = 120, max = 200}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.火焰穿透, 阶数=8}, new minmax(){min = 200, max = 400}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.火焰穿透, 阶数=9}, new minmax(){min = 400, max = 600}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.火焰穿透, 阶数=10}, new minmax(){min = 600, max = 900}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.火焰穿透, 阶数=11}, new minmax(){min = 900, max = 1300}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.火焰穿透, 阶数=12}, new minmax(){min = 1300, max = 1800}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.火焰穿透, 阶数=13}, new minmax(){min = 1800, max = 2500}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.火焰穿透, 阶数=14}, new minmax(){min = 2500, max = 3500}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.火焰穿透, 阶数=15}, new minmax(){min = 3500, max = 5000}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.火焰穿透, 阶数=16}, new minmax(){min = 5000, max = 7000}},

        // ===== 黑暗穿透 =====
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.黑暗穿透, 阶数=1}, new minmax(){min = 5, max = 8}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.黑暗穿透, 阶数=2}, new minmax(){min = 8, max = 15}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.黑暗穿透, 阶数=3}, new minmax(){min = 15, max = 30}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.黑暗穿透, 阶数=4}, new minmax(){min = 30, max = 50}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.黑暗穿透, 阶数=5}, new minmax(){min = 50, max = 80}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.黑暗穿透, 阶数=6}, new minmax(){min = 80, max = 120}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.黑暗穿透, 阶数=7}, new minmax(){min = 120, max = 200}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.黑暗穿透, 阶数=8}, new minmax(){min = 200, max = 400}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.黑暗穿透, 阶数=9}, new minmax(){min = 400, max = 600}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.黑暗穿透, 阶数=10}, new minmax(){min = 600, max = 900}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.黑暗穿透, 阶数=11}, new minmax(){min = 900, max = 1300}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.黑暗穿透, 阶数=12}, new minmax(){min = 1300, max = 1800}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.黑暗穿透, 阶数=13}, new minmax(){min = 1800, max = 2500}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.黑暗穿透, 阶数=14}, new minmax(){min = 2500, max = 3500}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.黑暗穿透, 阶数=15}, new minmax(){min = 3500, max = 5000}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.黑暗穿透, 阶数=16}, new minmax(){min = 5000, max = 7000}},

        // ===== 雷电穿透 =====
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.雷电穿透, 阶数=1}, new minmax(){min = 5, max = 8}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.雷电穿透, 阶数=2}, new minmax(){min = 8, max = 15}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.雷电穿透, 阶数=3}, new minmax(){min = 15, max = 30}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.雷电穿透, 阶数=4}, new minmax(){min = 30, max = 50}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.雷电穿透, 阶数=5}, new minmax(){min = 50, max = 80}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.雷电穿透, 阶数=6}, new minmax(){min = 80, max = 120}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.雷电穿透, 阶数=7}, new minmax(){min = 120, max = 200}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.雷电穿透, 阶数=8}, new minmax(){min = 200, max = 400}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.雷电穿透, 阶数=9}, new minmax(){min = 400, max = 600}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.雷电穿透, 阶数=10}, new minmax(){min = 600, max = 900}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.雷电穿透, 阶数=11}, new minmax(){min = 900, max = 1300}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.雷电穿透, 阶数=12}, new minmax(){min = 1300, max = 1800}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.雷电穿透, 阶数=13}, new minmax(){min = 1800, max = 2500}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.雷电穿透, 阶数=14}, new minmax(){min = 2500, max = 3500}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.雷电穿透, 阶数=15}, new minmax(){min = 3500, max = 5000}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.雷电穿透, 阶数=16}, new minmax(){min = 5000, max = 7000}},

        // ===== 物理穿透 =====
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.物理穿透, 阶数=1}, new minmax(){min = 5, max = 8}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.物理穿透, 阶数=2}, new minmax(){min = 8, max = 15}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.物理穿透, 阶数=3}, new minmax(){min = 15, max = 30}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.物理穿透, 阶数=4}, new minmax(){min = 30, max = 50}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.物理穿透, 阶数=5}, new minmax(){min = 50, max = 80}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.物理穿透, 阶数=6}, new minmax(){min = 80, max = 120}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.物理穿透, 阶数=7}, new minmax(){min = 120, max = 200}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.物理穿透, 阶数=8}, new minmax(){min = 200, max = 400}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.物理穿透, 阶数=9}, new minmax(){min = 400, max = 600}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.物理穿透, 阶数=10}, new minmax(){min = 600, max = 900}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.物理穿透, 阶数=11}, new minmax(){min = 900, max = 1300}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.物理穿透, 阶数=12}, new minmax(){min = 1300, max = 1800}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.物理穿透, 阶数=13}, new minmax(){min = 1800, max = 2500}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.物理穿透, 阶数=14}, new minmax(){min = 2500, max = 3500}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.物理穿透, 阶数=15}, new minmax(){min = 3500, max = 5000}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.物理穿透, 阶数=16}, new minmax(){min = 5000, max = 7000}},

        // ===== 最终伤害 =====
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.最终伤害, 阶数=1}, new minmax(){min = 5, max = 10}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.最终伤害, 阶数=2}, new minmax(){min = 10, max = 20}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.最终伤害, 阶数=3}, new minmax(){min = 20, max = 40}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.最终伤害, 阶数=4}, new minmax(){min = 40, max = 80}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.最终伤害, 阶数=5}, new minmax(){min = 80, max = 120}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.最终伤害, 阶数=6}, new minmax(){min = 120, max = 200}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.最终伤害, 阶数=7}, new minmax(){min = 200, max = 400}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.最终伤害, 阶数=8}, new minmax(){min = 400, max = 800}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.最终伤害, 阶数=9}, new minmax(){min = 800, max = 1200}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.最终伤害, 阶数=10}, new minmax(){min = 1200, max = 1800}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.最终伤害, 阶数=11}, new minmax(){min = 1800, max = 2600}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.最终伤害, 阶数=12}, new minmax(){min = 2600, max = 3600}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.最终伤害, 阶数=13}, new minmax(){min = 3600, max = 5000}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.最终伤害, 阶数=14}, new minmax(){min = 5000, max = 7000}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.最终伤害, 阶数=15}, new minmax(){min = 7000, max = 10000}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.最终伤害, 阶数=16}, new minmax(){min = 10000, max = 14000}},

        // ===== 暴击率 =====
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.暴击率, 阶数=1}, new minmax(){min = 5, max = 8}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.暴击率, 阶数=2}, new minmax(){min = 8, max = 15}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.暴击率, 阶数=3}, new minmax(){min = 15, max = 30}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.暴击率, 阶数=4}, new minmax(){min = 30, max = 50}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.暴击率, 阶数=5}, new minmax(){min = 50, max = 80}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.暴击率, 阶数=6}, new minmax(){min = 80, max = 120}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.暴击率, 阶数=7}, new minmax(){min = 120, max = 200}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.暴击率, 阶数=8}, new minmax(){min = 200, max = 400}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.暴击率, 阶数=9}, new minmax(){min = 400, max = 600}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.暴击率, 阶数=10}, new minmax(){min = 600, max = 900}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.暴击率, 阶数=11}, new minmax(){min = 900, max = 1300}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.暴击率, 阶数=12}, new minmax(){min = 1300, max = 1800}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.暴击率, 阶数=13}, new minmax(){min = 1800, max = 2500}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.暴击率, 阶数=14}, new minmax(){min = 2500, max = 3500}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.暴击率, 阶数=15}, new minmax(){min = 3500, max = 5000}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.暴击率, 阶数=16}, new minmax(){min = 5000, max = 7000}},

        // ===== 暴击伤害 =====
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.暴击伤害, 阶数=1}, new minmax(){min = 5, max = 10}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.暴击伤害, 阶数=2}, new minmax(){min = 10, max = 20}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.暴击伤害, 阶数=3}, new minmax(){min = 20, max = 40}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.暴击伤害, 阶数=4}, new minmax(){min = 40, max = 80}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.暴击伤害, 阶数=5}, new minmax(){min = 80, max = 120}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.暴击伤害, 阶数=6}, new minmax(){min = 120, max = 250}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.暴击伤害, 阶数=7}, new minmax(){min = 250, max = 500}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.暴击伤害, 阶数=8}, new minmax(){min = 500, max = 1000}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.暴击伤害, 阶数=9}, new minmax(){min = 1000, max = 1500}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.暴击伤害, 阶数=10}, new minmax(){min = 1500, max = 2200}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.暴击伤害, 阶数=11}, new minmax(){min = 2200, max = 3200}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.暴击伤害, 阶数=12}, new minmax(){min = 3200, max = 4600}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.暴击伤害, 阶数=13}, new minmax(){min = 4600, max = 6500}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.暴击伤害, 阶数=14}, new minmax(){min = 6500, max = 9000}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.暴击伤害, 阶数=15}, new minmax(){min = 9000, max = 12000}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.暴击伤害, 阶数=16}, new minmax(){min = 12000, max = 16000}},

        // ===== 普通怪增伤 =====
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.普通怪增伤, 阶数=1}, new minmax(){min = 5, max = 8}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.普通怪增伤, 阶数=2}, new minmax(){min = 8, max = 15}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.普通怪增伤, 阶数=3}, new minmax(){min = 15, max = 30}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.普通怪增伤, 阶数=4}, new minmax(){min = 30, max = 50}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.普通怪增伤, 阶数=5}, new minmax(){min = 50, max = 80}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.普通怪增伤, 阶数=6}, new minmax(){min = 80, max = 120}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.普通怪增伤, 阶数=7}, new minmax(){min = 120, max = 200}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.普通怪增伤, 阶数=8}, new minmax(){min = 200, max = 400}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.普通怪增伤, 阶数=9}, new minmax(){min = 400, max = 600}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.普通怪增伤, 阶数=10}, new minmax(){min = 600, max = 900}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.普通怪增伤, 阶数=11}, new minmax(){min = 900, max = 1300}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.普通怪增伤, 阶数=12}, new minmax(){min = 1300, max = 1800}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.普通怪增伤, 阶数=13}, new minmax(){min = 1800, max = 2500}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.普通怪增伤, 阶数=14}, new minmax(){min = 2500, max = 3500}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.普通怪增伤, 阶数=15}, new minmax(){min = 3500, max = 5000}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.普通怪增伤, 阶数=16}, new minmax(){min = 5000, max = 7000}},

        // ===== 精英怪增伤 =====
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.精英怪增伤, 阶数=1}, new minmax(){min = 5, max = 8}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.精英怪增伤, 阶数=2}, new minmax(){min = 8, max = 15}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.精英怪增伤, 阶数=3}, new minmax(){min = 15, max = 30}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.精英怪增伤, 阶数=4}, new minmax(){min = 30, max = 50}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.精英怪增伤, 阶数=5}, new minmax(){min = 50, max = 80}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.精英怪增伤, 阶数=6}, new minmax(){min = 80, max = 120}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.精英怪增伤, 阶数=7}, new minmax(){min = 120, max = 200}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.精英怪增伤, 阶数=8}, new minmax(){min = 200, max = 400}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.精英怪增伤, 阶数=9}, new minmax(){min = 400, max = 600}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.精英怪增伤, 阶数=10}, new minmax(){min = 600, max = 900}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.精英怪增伤, 阶数=11}, new minmax(){min = 900, max = 1300}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.精英怪增伤, 阶数=12}, new minmax(){min = 1300, max = 1800}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.精英怪增伤, 阶数=13}, new minmax(){min = 1800, max = 2500}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.精英怪增伤, 阶数=14}, new minmax(){min = 2500, max = 3500}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.精英怪增伤, 阶数=15}, new minmax(){min = 3500, max = 5000}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.精英怪增伤, 阶数=16}, new minmax(){min = 5000, max = 7000}},

        // ===== 首领怪增伤 =====
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.首领怪增伤, 阶数=1}, new minmax(){min = 5, max = 8}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.首领怪增伤, 阶数=2}, new minmax(){min = 8, max = 15}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.首领怪增伤, 阶数=3}, new minmax(){min = 15, max = 30}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.首领怪增伤, 阶数=4}, new minmax(){min = 30, max = 50}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.首领怪增伤, 阶数=5}, new minmax(){min = 50, max = 80}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.首领怪增伤, 阶数=6}, new minmax(){min = 80, max = 120}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.首领怪增伤, 阶数=7}, new minmax(){min = 120, max = 200}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.首领怪增伤, 阶数=8}, new minmax(){min = 200, max = 400}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.首领怪增伤, 阶数=9}, new minmax(){min = 400, max = 600}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.首领怪增伤, 阶数=10}, new minmax(){min = 600, max = 900}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.首领怪增伤, 阶数=11}, new minmax(){min = 900, max = 1300}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.首领怪增伤, 阶数=12}, new minmax(){min = 1300, max = 1800}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.首领怪增伤, 阶数=13}, new minmax(){min = 1800, max = 2500}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.首领怪增伤, 阶数=14}, new minmax(){min = 2500, max = 3500}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.首领怪增伤, 阶数=15}, new minmax(){min = 3500, max = 5000}},
        { new 法器附加属性品质type(){法器附加属性Type = 法器附加属性Type.首领怪增伤, 阶数=16}, new minmax(){min = 5000, max = 7000}},
    };

    // ==================== 辅助函数 ====================

    public static int Get孔数量(QualityType qualityType)
    {
        int max = (int)qualityType;
        int random = Random.Range(0, max + 1);
        return random;
    }

    /// <summary>
    /// 按品质确定词条数量，按阶数取Minmaxes基础值；词条存基础值，品质倍率在Get法器属性中统一乘算
    /// </summary>
    public static List<法器附加属性值> Get法器附加属性(QualityType qualityType, int 阶数)
    {
        List<法器附加属性值> list = new List<法器附加属性值>();
        // 词条数量按品质决定：黄品1条，玄品2条...荒品8条
        int 数量 = (int)qualityType;
        // 夹住阶数，避免旧存档（无阶数字段，值为0）触发Minmaxes索引异常
        阶数 = Mathf.Clamp(阶数, 1, 16);
        for (int i = 0; i < 数量; i++)
        {
            int type = Random.Range(1, Enum.GetValues(typeof(法器附加属性Type)).Length);
            法器附加属性Type 附加属性Type = (法器附加属性Type)type;
            var key = new 法器附加属性品质type() { 法器附加属性Type = 附加属性Type, 阶数 = 阶数 };
            float min = 法器Minmaxes[key].min;
            float max = 法器Minmaxes[key].max;
            法器附加属性值 法器附加属性值 = new 法器附加属性值();
            var 无暇random = Random.Range(0, 100f);
            if (无暇random < 1f)
            {
                法器附加属性值.无暇 = true;
                法器附加属性值.count = max;
            }
            else
            {
                法器附加属性值.无暇 = false;
                法器附加属性值.count = Random.Range(min, max);
            }
            法器附加属性值.法器附加属性Type = 附加属性Type;
            list.Add(法器附加属性值);
        }
        return list;
    }
}
