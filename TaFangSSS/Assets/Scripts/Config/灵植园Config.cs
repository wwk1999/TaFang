using System.Collections.Generic;
using Config;
using UnityEngine;
using UnityEngine.UI;

public enum 灵植Type
{
    None,
    紫云英,
    曜日葵,
    幻音铃,
    幻紫玫,
    九幽紫,
    赤焰百合,
    碧海螺,
    粉面佛莲,
    紫幽草,
    三生花,
    向阳花,
    白玉玲,
    赤阳花,
    寒星兰,
    赤霞花,
    惊雷子,
    幽兰铃,
    空谷幽兰,
    醉仙球,
    醉仙菌,
    太素花,
    灵犀铃,
    血菩提,
    紫晶铃,
    招财草,
    粉霞仙,
    黄龙掌,
    玄冰魄,
    修罗花,
    金乌葵,
    幻樱木,
    白玉莲,
}

public enum 土地Type
{
    None,
    未解锁,
    普通土地,
    黑土地,
    紫土地,
    金土地,
    红土地,
}

public enum 植物成长阶段Type
{
    None,
    播种,
    幼苗,
    成长,
    成熟,
}

public class 土地
{
    public int index;
    public 土地Type 土地Type;
    public 灵植Type 灵植Type;
    public 植物成长阶段Type 植物成长阶段Type;
    public bool 变异;
    public float 当前time;
    public float 所需time;
    public QualityType 提速肥料;
    public QualityType 增产肥料;
    public QualityType 延时肥料;
    public QualityType 异化肥料;
    /// <summary>收获后为 true，表示这块地允许自动补种；手动铲除时为 false，不参与自动种植</summary>
    public bool 可自动种植;
}

public enum 肥料Type
{
    None,
    提速,
    增产,
    异化,
    延时,
}

public class 土地数值
{
    public float 速度;
    public float 增产;
    public float 异化;
    public float 青石加成;
    public float 经验加成;
}

public class 灵植效果
{
    public float 城墙生命值;
    public float 城墙防御;
    public float 暴击率;
    public float 暴击伤害;
    public float 最终伤害;
    
    public float 战士伤害;
    public float 射手伤害;
    public float 控制伤害;
    public float 法师伤害;
    public float 黑暗伤害;
    public float 火焰伤害;
    public float 雷电伤害;
    public float 物理伤害;
    public float 冰霜伤害;
    
    public float 职业伤害;
    public float 元素伤害;
    public float 掉宝率;
    public float 灵气增幅;
    public float 功德增幅;
    public float 跟脚;
    public float 真灵;
    public float 时间流速;
    public float 修炼速度;
}
public class 灵植园Config
{
    public static float 变异倍数 = 10;
    
    /// <summary>每种灵植（普通/变异各自独立）最多可服用次数</summary>
    public const int 最大服用次数 = 100;

    /// <summary>
    /// 创建全灵植类型的服用次数记录字典（普通/变异各自一份）
    /// </summary>
    public static Dictionary<灵植Type, int> 创建服用次数Dic()
    {
        var dic = new Dictionary<灵植Type, int>();
        foreach (灵植Type t in System.Enum.GetValues(typeof(灵植Type)))
        {
            if (t == 灵植Type.None) continue;
            dic[t] = 0;
        }
        return dic;
    }

    public static Dictionary<土地Type, 土地数值> 土地数值 = new Dictionary<土地Type, 土地数值>()
    {
        { 土地Type.普通土地, new 土地数值() { 速度 = 0, 增产 = 0, 异化 = 0, 青石加成 = 0, 经验加成 = 0 } },
        { 土地Type.黑土地, new 土地数值() { 速度 = 30, 增产 = 0, 异化 = 0, 青石加成 = 0, 经验加成 = 0 } },
        { 土地Type.紫土地, new 土地数值() { 速度 = 50, 增产 = 20, 异化 = 0, 青石加成 = 0, 经验加成 = 0 } },
        { 土地Type.金土地, new 土地数值() { 速度 = 100, 增产 = 40, 异化 = 0, 青石加成 = 30, 经验加成 = 30 } },
        { 土地Type.红土地, new 土地数值() { 速度 = 200, 增产 = 60, 异化 = 100, 青石加成 = 50, 经验加成 = 50 } },
    };
    private static readonly Dictionary<肥料Type, 语言Key> 肥料名多语言原文 = new Dictionary<肥料Type, 语言Key>()
    {
        { 肥料Type.提速, new 语言Key(){ 简体中文="催生肥", 繁体中文="催生肥", 英文="Growth", 日文="催生肥", 韩文="촉성비", 泰文="เร่งโต" } },
        { 肥料Type.增产, new 语言Key(){ 简体中文="增产肥", 繁体中文="增產肥", 英文="Yield", 日文="増産肥", 韩文="증산비", 泰文="ผลผลิต" } },
        { 肥料Type.异化, new 语言Key(){ 简体中文="异化肥", 繁体中文="異化肥", 英文="Mutation", 日文="異化肥", 韩文="이화비", 泰文="กลายพันธุ์" } },
        { 肥料Type.延时, new 语言Key(){ 简体中文="延时肥", 繁体中文="延時肥", 英文="Delay", 日文="延時肥", 韩文="연시비", 泰文="ยืดเวลา" } },
    };

    private static readonly Dictionary<语言Type, Dictionary<肥料Type, string>> 多语言肥料名缓存
        = new Dictionary<语言Type, Dictionary<肥料Type, string>>();

    /// <summary>肥料名：按当前语言即时返回；简中直接返回原表，其他语言构建后缓存。</summary>
    public static Dictionary<肥料Type, string> 多语言肥料名
    {
        get
        {
            var lang = PlayerData.S.当前语言;
            if (lang == 语言Type.简体中文) return 肥料名;
            if (!多语言肥料名缓存.TryGetValue(lang, out var dict))
            {
                dict = new Dictionary<肥料Type, string>();
                foreach (var kv in 肥料名)
                    dict[kv.Key] = 肥料名多语言原文.TryGetValue(kv.Key, out var key) ? 取多语言(key) : kv.Value;
                多语言肥料名缓存[lang] = dict;
            }
            return dict;
        }
    }

    public static Dictionary<肥料Type, string> 肥料名 = new Dictionary<肥料Type, string>()
    {
        { 肥料Type.提速 ,"催生肥"},
        { 肥料Type.增产 ,"增产肥"},
        { 肥料Type.异化 ,"异化肥"},
        { 肥料Type.延时 ,"延时肥"},
    };

    public static Dictionary<QualityType, float> 提速肥料数值 = new Dictionary<QualityType, float>()
    {
        { QualityType.黄品, 10 },
        { QualityType.玄品, 20 },
        { QualityType.地品, 30 },
        { QualityType.天品, 40 },
        { QualityType.宇品, 50 },
        { QualityType.宙品, 70 },
        { QualityType.洪品, 100 },
        { QualityType.荒品, 150 },
    };
    
    public static Dictionary<QualityType, float> 增产肥料数值 = new Dictionary<QualityType, float>()
    {
        { QualityType.黄品, 5 },
        { QualityType.玄品, 10 },
        { QualityType.地品, 15 },
        { QualityType.天品, 20 },
        { QualityType.宇品, 30 },
        { QualityType.宙品, 40 },
        { QualityType.洪品, 60 },
        { QualityType.荒品, 100 },
    };
    
    public static Dictionary<QualityType, float> 异化肥料数值 = new Dictionary<QualityType, float>()
    {
        { QualityType.黄品, 5 },
        { QualityType.玄品, 10 },
        { QualityType.地品, 15 },
        { QualityType.天品, 20 },
        { QualityType.宇品, 30 },
        { QualityType.宙品, 40 },
        { QualityType.洪品, 60 },
        { QualityType.荒品, 100 },
    };

    public static Dictionary<土地Type, float> 土地升级消耗 = new Dictionary<土地Type, float>()
    {
        { 土地Type.普通土地 ,5000},
        { 土地Type.黑土地 ,100000},
        { 土地Type.紫土地 ,3000000},
        { 土地Type.金土地 ,200000000},
    };
    
    public static Dictionary<QualityType, float> 延时肥料数值 = new Dictionary<QualityType, float>()
    {
        { QualityType.黄品, 0.3f },
        { QualityType.玄品, 0.5f },
        { QualityType.地品, 1 },
        { QualityType.天品, 2 },
        { QualityType.宇品, 4 },
        { QualityType.宙品, 8 },
        { QualityType.洪品, 15 },
        { QualityType.荒品, 30 },
    };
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

    private static readonly Dictionary<灵植Type, 语言Key> 灵植名多语言原文 = new Dictionary<灵植Type, 语言Key>()
    {
        { 灵植Type.紫云英, new 语言Key(){ 简体中文="紫云英", 繁体中文="紫雲英", 英文="Purple Cloud Herb", 日文="紫雲英", 韩文="자운영", 泰文="ถั่วม่วงเมฆ" } },
        { 灵植Type.曜日葵, new 语言Key(){ 简体中文="曜日葵", 繁体中文="曜日葵", 英文="Sunflare Bloom", 日文="曜日葵", 韩文="요일규", 泰文="ดอกตะวันส่อง" } },
        { 灵植Type.幻音铃, new 语言Key(){ 简体中文="幻音铃", 繁体中文="幻音鈴", 英文="Phantom Chime", 日文="幻音鈴", 韩文="환음령", 泰文="กระดิ่งภาพลวง" } },
        { 灵植Type.幻紫玫, new 语言Key(){ 简体中文="幻紫玫", 繁体中文="幻紫玫", 英文="Violet Phantom Rose", 日文="幻紫薔薇", 韩文="환자매", 泰文="กุหลาบม่วงลวง" } },
        { 灵植Type.九幽紫, new 语言Key(){ 简体中文="九幽紫", 繁体中文="九幽紫", 英文="Abyss Violet", 日文="九幽紫", 韩文="구유자", 泰文="ม่วงเหวนรก" } },
        { 灵植Type.赤焰百合, new 语言Key(){ 简体中文="赤焰百合", 繁体中文="赤焰百合", 英文="Crimson Flame Lily", 日文="赤焔百合", 韩文="적염백합", 泰文="ลิลลี่เปลวแดง" } },
        { 灵植Type.碧海螺, new 语言Key(){ 简体中文="碧海螺", 繁体中文="碧海螺", 英文="Jade Sea Conch", 日文="碧海螺", 韩文="벽해라", 泰文="หอยทะเลหยก" } },
        { 灵植Type.粉面佛莲, new 语言Key(){ 简体中文="粉面佛莲", 繁体中文="粉面佛蓮", 英文="Pink Buddha Lotus", 日文="粉面仏蓮", 韩文="분면불련", 泰文="บัวพุทธชมพู" } },
        { 灵植Type.紫幽草, new 语言Key(){ 简体中文="紫幽草", 繁体中文="紫幽草", 英文="Violet Shade Grass", 日文="紫幽草", 韩文="자유초", 泰文="หญ้าเงาม่วง" } },
        { 灵植Type.三生花, new 语言Key(){ 简体中文="三生花", 繁体中文="三生花", 英文="Flower of Three Lives", 日文="三生花", 韩文="삼생화", 泰文="ดอกสามชาติ" } },
        { 灵植Type.向阳花, new 语言Key(){ 简体中文="向阳花", 繁体中文="向陽花", 英文="Sunward Bloom", 日文="向陽花", 韩文="향양화", 泰文="ดอกตะวัน" } },
        { 灵植Type.白玉玲, new 语言Key(){ 简体中文="白玉玲", 繁体中文="白玉玲", 英文="White Jade Chime", 日文="白玉鈴", 韩文="백옥령", 泰文="กระดิ่งหยกขาว" } },
        { 灵植Type.赤阳花, new 语言Key(){ 简体中文="赤阳花", 繁体中文="赤陽花", 英文="Crimson Sun Bloom", 日文="赤陽花", 韩文="적양화", 泰文="ดอกตะวันแดง" } },
        { 灵植Type.寒星兰, new 语言Key(){ 简体中文="寒星兰", 繁体中文="寒星蘭", 英文="Cold Star Orchid", 日文="寒星蘭", 韩文="한성란", 泰文="กล้วยไม้ดาวหนาว" } },
        { 灵植Type.赤霞花, new 语言Key(){ 简体中文="赤霞花", 繁体中文="赤霞花", 英文="Crimson Cloud Bloom", 日文="赤霞花", 韩文="적하화", 泰文="ดอกเมฆแดง" } },
        { 灵植Type.惊雷子, new 语言Key(){ 简体中文="惊雷子", 繁体中文="驚雷子", 英文="Thunder Seed", 日文="驚雷子", 韩文="경뢰자", 泰文="เมล็ดฟ้าผ่า" } },
        { 灵植Type.幽兰铃, new 语言Key(){ 简体中文="幽兰铃", 繁体中文="幽蘭鈴", 英文="Secluded Orchid Bell", 日文="幽蘭鈴", 韩文="유란령", 泰文="กระดิ่งกล้วยไม้เงียบ" } },
        { 灵植Type.空谷幽兰, new 语言Key(){ 简体中文="空谷幽兰", 繁体中文="空谷幽蘭", 英文="Lone Valley Orchid", 日文="空谷幽蘭", 韩文="공곡유란", 泰文="กล้วยไม้หุบเขา" } },
        { 灵植Type.醉仙球, new 语言Key(){ 简体中文="醉仙球", 繁体中文="醉仙球", 英文="Drunken Immortal Orb", 日文="酔仙球", 韩文="취선구", 泰文="ลูกเซียนเมา" } },
        { 灵植Type.醉仙菌, new 语言Key(){ 简体中文="醉仙菌", 繁体中文="醉仙菌", 英文="Drunken Immortal Fungus", 日文="酔仙菌", 韩文="취선균", 泰文="เห็ดเซียนเมา" } },
        { 灵植Type.太素花, new 语言Key(){ 简体中文="太素花", 繁体中文="太素花", 英文="Primordial Bloom", 日文="太素花", 韩文="태소화", 泰文="ดอกไท่ซู่" } },
        { 灵植Type.灵犀铃, new 语言Key(){ 简体中文="灵犀铃", 繁体中文="靈犀鈴", 英文="Spirit Resonance Bell", 日文="霊犀鈴", 韩文="영서령", 泰文="กระดิ่งวิญญาณ" } },
        { 灵植Type.血菩提, new 语言Key(){ 简体中文="血菩提", 繁体中文="血菩提", 英文="Blood Bodhi", 日文="血菩提", 韩文="혈보리", 泰文="โพธิ์เลือด" } },
        { 灵植Type.紫晶铃, new 语言Key(){ 简体中文="紫晶铃", 繁体中文="紫晶鈴", 英文="Amethyst Bell", 日文="紫晶鈴", 韩文="자정령", 泰文="กระดิ่งม่วงคริสตัล" } },
        { 灵植Type.招财草, new 语言Key(){ 简体中文="招财草", 繁体中文="招財草", 英文="Fortune Grass", 日文="招財草", 韩文="초재초", 泰文="หญ้าเรียกทรัพย์" } },
        { 灵植Type.粉霞仙, new 语言Key(){ 简体中文="粉霞仙", 繁体中文="粉霞仙", 英文="Pink Cloud Fairy", 日文="粉霞仙", 韩文="분하선", 泰文="นางเมฆชมพู" } },
        { 灵植Type.黄龙掌, new 语言Key(){ 简体中文="黄龙掌", 繁体中文="黃龍掌", 英文="Yellow Dragon Palm", 日文="黄龍掌", 韩文="황룡장", 泰文="ตะบองมังกรเหลือง" } },
        { 灵植Type.玄冰魄, new 语言Key(){ 简体中文="玄冰魄", 繁体中文="玄冰魄", 英文="Mystic Ice Soul", 日文="玄氷魄", 韩文="현빙백", 泰文="วิญญาณน้ำแข็งลี้ลับ" } },
        { 灵植Type.修罗花, new 语言Key(){ 简体中文="修罗花", 繁体中文="修羅花", 英文="Asura Flower", 日文="修羅花", 韩文="수라화", 泰文="ดอกอสูร" } },
        { 灵植Type.金乌葵, new 语言Key(){ 简体中文="金乌葵", 繁体中文="金烏葵", 英文="Golden Crow Bloom", 日文="金烏葵", 韩文="금오규", 泰文="ดอกอีกาทอง" } },
        { 灵植Type.幻樱木, new 语言Key(){ 简体中文="幻樱木", 繁体中文="幻櫻木", 英文="Phantom Cherry", 日文="幻桜木", 韩文="환앵목", 泰文="ซากุระลวง" } },
        { 灵植Type.白玉莲, new 语言Key(){ 简体中文="白玉莲", 繁体中文="白玉蓮", 英文="White Jade Lotus", 日文="白玉蓮", 韩文="백옥련", 泰文="บัวหยกขาว" } },
    };

    private static readonly Dictionary<语言Type, Dictionary<灵植Type, string>> 多语言灵植名缓存
        = new Dictionary<语言Type, Dictionary<灵植Type, string>>();

    /// <summary>灵植名称：按当前语言即时返回；简中直接返回原表，其他语言构建后缓存。</summary>
    public static Dictionary<灵植Type, string> 多语言灵植名
    {
        get
        {
            var lang = PlayerData.S.当前语言;
            if (lang == 语言Type.简体中文) return 灵植名;
            if (!多语言灵植名缓存.TryGetValue(lang, out var dict))
            {
                dict = new Dictionary<灵植Type, string>();
                foreach (var kv in 灵植名)
                    dict[kv.Key] = 灵植名多语言原文.TryGetValue(kv.Key, out var key) ? 取多语言(key) : kv.Value;
                多语言灵植名缓存[lang] = dict;
            }
            return dict;
        }
    }
    public static Dictionary<灵植Type, string> 灵植名 = new Dictionary<灵植Type, string>()
    {
        { 灵植Type.紫云英, "紫云英" },
        { 灵植Type.曜日葵, "曜日葵" },
        { 灵植Type.幻音铃, "幻音铃" },
        { 灵植Type.幻紫玫, "幻紫玫" },
        { 灵植Type.九幽紫, "九幽紫" },
        { 灵植Type.赤焰百合, "赤焰百合" },
        { 灵植Type.碧海螺, "碧海螺" },
        { 灵植Type.粉面佛莲, "粉面佛莲" },
        { 灵植Type.紫幽草, "紫幽草" },
        { 灵植Type.三生花, "三生花" },
        { 灵植Type.向阳花, "向阳花" },
        { 灵植Type.白玉玲, "白玉玲" },
        { 灵植Type.赤阳花, "赤阳花" },
        { 灵植Type.寒星兰, "寒星兰" },
        { 灵植Type.赤霞花, "赤霞花" },
        { 灵植Type.惊雷子, "惊雷子" },
        { 灵植Type.幽兰铃, "幽兰铃" },
        { 灵植Type.空谷幽兰, "空谷幽兰" },
        { 灵植Type.醉仙球, "醉仙球" },
        { 灵植Type.醉仙菌, "醉仙菌" },
        { 灵植Type.太素花, "太素花" },
        { 灵植Type.灵犀铃, "灵犀铃" },
        { 灵植Type.血菩提, "血菩提" },
        { 灵植Type.紫晶铃, "紫晶铃" },
        { 灵植Type.招财草, "招财草" },
        { 灵植Type.粉霞仙, "粉霞仙" },
        { 灵植Type.黄龙掌, "黄龙掌" },
        { 灵植Type.玄冰魄, "玄冰魄" },
        { 灵植Type.修罗花, "修罗花" },
        { 灵植Type.金乌葵, "金乌葵" },
        { 灵植Type.幻樱木, "幻樱木" },
        { 灵植Type.白玉莲, "白玉莲" },
    };
    
    public static Dictionary<灵植Type, QualityType> 灵植品质Dic = new Dictionary<灵植Type, QualityType>()
    {
        // 黄品（前4个）
        { 灵植Type.紫云英, QualityType.黄品 },
        { 灵植Type.曜日葵, QualityType.黄品 },
        { 灵植Type.幻音铃, QualityType.黄品 },
        { 灵植Type.幻紫玫, QualityType.黄品 },

        // 玄品（4个）
        { 灵植Type.九幽紫, QualityType.玄品 },
        { 灵植Type.赤焰百合, QualityType.玄品 },
        { 灵植Type.碧海螺, QualityType.玄品 },
        { 灵植Type.粉面佛莲, QualityType.玄品 },
        { 灵植Type.紫幽草, QualityType.玄品 },
        
        
        { 灵植Type.三生花, QualityType.地品 },
        { 灵植Type.向阳花, QualityType.地品 },
        { 灵植Type.白玉玲, QualityType.地品 },
        { 灵植Type.赤阳花, QualityType.地品 },
        { 灵植Type.寒星兰, QualityType.地品 },
        
        
        { 灵植Type.赤霞花, QualityType.天品 },
        { 灵植Type.惊雷子, QualityType.天品 },
        { 灵植Type.幽兰铃, QualityType.天品 },
        { 灵植Type.空谷幽兰, QualityType.天品 },
        
        
        { 灵植Type.醉仙球, QualityType.宇品 },
        { 灵植Type.醉仙菌, QualityType.宇品 },
        { 灵植Type.太素花, QualityType.宇品 },
        { 灵植Type.灵犀铃, QualityType.宇品 },
        { 灵植Type.血菩提, QualityType.宇品 },
        
        
        
        { 灵植Type.紫晶铃, QualityType.宙品 },
        { 灵植Type.招财草, QualityType.宙品 },
        { 灵植Type.粉霞仙, QualityType.宙品 },
        { 灵植Type.黄龙掌, QualityType.宙品 },
        { 灵植Type.玄冰魄, QualityType.宙品 },

        // 荒品（4个）
        { 灵植Type.修罗花, QualityType.洪品 },
        { 灵植Type.金乌葵, QualityType.洪品 },
        { 灵植Type.幻樱木, QualityType.洪品 },
        
        
        
        { 灵植Type.白玉莲, QualityType.荒品 },
    };

    /// <summary>每株灵植赠送时提供的基础好感度，实际好感再按喜好（×2）与变异（×变异倍数）乘算</summary>
    public static Dictionary<灵植Type, float> 灵植赠送好感度Dic = new Dictionary<灵植Type, float>()
    {
        { 灵植Type.紫云英, 10 },
        { 灵植Type.曜日葵, 10 },
        { 灵植Type.幻音铃, 10 },
        { 灵植Type.幻紫玫, 10 },
        
        { 灵植Type.九幽紫, 30 },
        { 灵植Type.赤焰百合, 40 },
        { 灵植Type.碧海螺, 50 },
        { 灵植Type.粉面佛莲, 60 },
        { 灵植Type.紫幽草, 80 },
        
        
        { 灵植Type.三生花, 200 },
        { 灵植Type.向阳花, 250 },
        { 灵植Type.白玉玲, 300 },
        { 灵植Type.赤阳花, 350 },
        { 灵植Type.寒星兰, 400 },
        
        
        { 灵植Type.赤霞花, 1000 },
        { 灵植Type.惊雷子, 1500 },
        { 灵植Type.幽兰铃, 2000 },
        { 灵植Type.空谷幽兰, 2500 },
        
        
        { 灵植Type.醉仙球, 6000 },
        { 灵植Type.醉仙菌, 7000 },
        { 灵植Type.太素花, 8000 },
        { 灵植Type.灵犀铃, 9000 },
        { 灵植Type.血菩提, 10000 },
        
        
        { 灵植Type.紫晶铃, 30000 },
        { 灵植Type.招财草, 40000 },
        { 灵植Type.粉霞仙, 50000 },
        { 灵植Type.黄龙掌, 60000 },
        { 灵植Type.玄冰魄, 80000 },

        
        { 灵植Type.修罗花, 200000 },
        { 灵植Type.金乌葵, 250000 },
        { 灵植Type.幻樱木, 300000 },
        
        
        { 灵植Type.白玉莲, 1000000 },
    };
    
    
    public static Dictionary<灵植Type, 灵植效果> 灵植效果 = new Dictionary<灵植Type, 灵植效果>()
    {
        { 灵植Type.紫云英, new 灵植效果(){战士伤害=2} },
        { 灵植Type.曜日葵, new 灵植效果(){射手伤害=2} },
        { 灵植Type.幻音铃, new 灵植效果(){控制伤害=2} },
        { 灵植Type.幻紫玫, new 灵植效果(){法师伤害=2} },
        
        { 灵植Type.九幽紫, new 灵植效果(){黑暗伤害=5} },
        { 灵植Type.赤焰百合, new 灵植效果(){火焰伤害=5} },
        { 灵植Type.碧海螺, new 灵植效果(){雷电伤害=5} },
        { 灵植Type.粉面佛莲, new 灵植效果(){物理伤害=5}},
        { 灵植Type.紫幽草, new 灵植效果(){冰霜伤害=5} },
        
        { 灵植Type.三生花, new 灵植效果(){最终伤害= 10} },
        { 灵植Type.向阳花, new 灵植效果(){暴击伤害= 10} },
        { 灵植Type.白玉玲, new 灵植效果(){暴击率= 2} },
        { 灵植Type.赤阳花, new 灵植效果(){灵气增幅= 0.1f} },
        { 灵植Type.寒星兰, new 灵植效果(){功德增幅= 0.1f} },
        
        { 灵植Type.赤霞花, new 灵植效果(){战士伤害=50} },
        { 灵植Type.惊雷子, new 灵植效果(){法师伤害=50} },
        { 灵植Type.幽兰铃, new 灵植效果(){射手伤害=50} },
        { 灵植Type.空谷幽兰, new 灵植效果(){灵气增幅= 0.2f} },
        
        { 灵植Type.醉仙球, new 灵植效果(){黑暗伤害=200} },
        { 灵植Type.醉仙菌, new 灵植效果(){火焰伤害=200} },
        { 灵植Type.太素花, new 灵植效果(){物理伤害=200} },
        { 灵植Type.灵犀铃, new 灵植效果(){冰霜伤害=200} },
        { 灵植Type.血菩提, new 灵植效果(){灵气增幅= 0.5f} },
        
        { 灵植Type.紫晶铃, new 灵植效果(){职业伤害=1000} },
        { 灵植Type.招财草, new 灵植效果(){元素伤害=1000} },
        { 灵植Type.粉霞仙,new 灵植效果(){灵气增幅= 1} },
        { 灵植Type.黄龙掌, new 灵植效果(){功德增幅= 1} },
        { 灵植Type.玄冰魄, new 灵植效果(){修炼速度= 10} },
        
        { 灵植Type.修罗花, new 灵植效果(){跟脚= 100} },
        { 灵植Type.金乌葵, new 灵植效果(){掉宝率= 1} },
        { 灵植Type.幻樱木, new 灵植效果(){时间流速= 1f}},
        
        { 灵植Type.白玉莲, new 灵植效果(){真灵= 20}},
    };
    
    public static Dictionary<灵植Type, float> 灵植成熟时间Dic = new Dictionary<灵植Type, float>()
    {
        { 灵植Type.紫云英, 2 },
        { 灵植Type.曜日葵, 2.5f },
        { 灵植Type.幻音铃, 3f },
        { 灵植Type.幻紫玫, 3.5f },
        
        { 灵植Type.九幽紫, 6f },
        { 灵植Type.赤焰百合, 7f },
        { 灵植Type.碧海螺, 8f },
        { 灵植Type.粉面佛莲, 9f },
        { 灵植Type.紫幽草, 10f },
        
        { 灵植Type.三生花, 20f },
        { 灵植Type.向阳花, 22f },
        { 灵植Type.白玉玲, 24f },
        { 灵植Type.赤阳花, 26f },
        { 灵植Type.寒星兰, 28f },
        
        { 灵植Type.赤霞花, 60f },
        { 灵植Type.惊雷子, 70f },
        { 灵植Type.幽兰铃, 80f },
        { 灵植Type.空谷幽兰, 90f },
        
        { 灵植Type.醉仙球, 200f },
        { 灵植Type.醉仙菌, 240f },
        { 灵植Type.太素花, 280f },
        { 灵植Type.灵犀铃, 320f },
        { 灵植Type.血菩提, 360f },
        
        { 灵植Type.紫晶铃, 700f },
        { 灵植Type.招财草, 800f },
        { 灵植Type.粉霞仙, 900f },
        { 灵植Type.黄龙掌, 1000f },
        { 灵植Type.玄冰魄, 1100f },
        
        { 灵植Type.修罗花, 2500f },
        { 灵植Type.金乌葵, 3000f },
        { 灵植Type.幻樱木, 3500f },
        
        { 灵植Type.白玉莲, 10000f },
    };
    
    public static Dictionary<灵植Type, float> 灵植收获青石Dic = new Dictionary<灵植Type, float>()
    {
        { 灵植Type.紫云英, 20 },
        { 灵植Type.曜日葵, 25 },
        { 灵植Type.幻音铃, 30 },
        { 灵植Type.幻紫玫, 40 },
        
        { 灵植Type.九幽紫, 100 },
        { 灵植Type.赤焰百合, 140 },
        { 灵植Type.碧海螺, 180 },
        { 灵植Type.粉面佛莲, 220 },
        { 灵植Type.紫幽草, 260 },
        
        { 灵植Type.三生花, 600 },
        { 灵植Type.向阳花, 700 },
        { 灵植Type.白玉玲, 800 },
        { 灵植Type.赤阳花, 900 },
        { 灵植Type.寒星兰, 1000 },
        
        { 灵植Type.赤霞花, 2500 },
        { 灵植Type.惊雷子, 3000 },
        { 灵植Type.幽兰铃, 3500 },
        { 灵植Type.空谷幽兰, 4000 },
        
        { 灵植Type.醉仙球, 10000 },
        { 灵植Type.醉仙菌, 12000 },
        { 灵植Type.太素花, 14000 },
        { 灵植Type.灵犀铃, 16000 },
        { 灵植Type.血菩提, 18000 },
        
        { 灵植Type.紫晶铃, 40000 },
        { 灵植Type.招财草, 50000 },
        { 灵植Type.粉霞仙, 60000 },
        { 灵植Type.黄龙掌, 70000 },
        { 灵植Type.玄冰魄, 80000 },
        
        { 灵植Type.修罗花, 200000 },
        { 灵植Type.金乌葵, 300000 },
        { 灵植Type.幻樱木, 400000 },
        
        { 灵植Type.白玉莲, 1000000 },
    };

    public static float Get肥料价格(肥料Type type, QualityType qualityType)
    {
        switch (type)
        {
            case 肥料Type.提速:
                switch (qualityType)
                {
                    case QualityType.黄品:
                        return 10;
                    case QualityType.玄品:
                        return 50;
                    case QualityType.地品:
                        return 300;
                    case QualityType.天品:
                        return 1250;
                    case QualityType.宇品:
                        return 5000;
                    case QualityType.宙品:
                        return 20000;
                    case QualityType.洪品:
                        return 100000;
                    case QualityType.荒品:
                        return 300000;
                }
                break;
            
            case 肥料Type.增产:
                switch (qualityType)
                {
                    case QualityType.黄品:
                        return 10;
                    case QualityType.玄品:
                        return 50;
                    case QualityType.地品:
                        return 300;
                    case QualityType.天品:
                        return 1250;
                    case QualityType.宇品:
                        return 5000;
                    case QualityType.宙品:
                        return 20000;
                    case QualityType.洪品:
                        return 100000;
                    case QualityType.荒品:
                        return 300000;
                }
                break;
            
            case 肥料Type.延时:
                switch (qualityType)
                {
                    case QualityType.黄品:
                        return 5;
                    case QualityType.玄品:
                        return 10;
                    case QualityType.地品:
                        return 20;
                    case QualityType.天品:
                        return 40;
                    case QualityType.宇品:
                        return 80;
                    case QualityType.宙品:
                        return 150;
                    case QualityType.洪品:
                        return 300;
                    case QualityType.荒品:
                        return 600;
                }
                break;
            
            case 肥料Type.异化:
                switch (qualityType)
                {
                    case QualityType.黄品:
                        return 30;
                    case QualityType.玄品:
                        return 200;
                    case QualityType.地品:
                        return 1000;
                    case QualityType.天品:
                        return 3000;
                    case QualityType.宇品:
                        return 12000;
                    case QualityType.宙品:
                        return 50000;
                    case QualityType.洪品:
                        return 300000;
                    case QualityType.荒品:
                        return 1000000;
                }
                break;
        }

        return 0;
    }
    
    public static Dictionary<灵植Type, float> 灵植价格Dic = new Dictionary<灵植Type, float>()
    {
        { 灵植Type.紫云英, 5 },
        { 灵植Type.曜日葵, 10 },
        { 灵植Type.幻音铃, 15 },
        { 灵植Type.幻紫玫, 20 },
        
        { 灵植Type.九幽紫, 25 },
        { 灵植Type.赤焰百合, 30 },
        { 灵植Type.碧海螺, 35 },
        { 灵植Type.粉面佛莲, 40 },
        { 灵植Type.紫幽草, 50 },
        
        { 灵植Type.三生花, 150 },
        { 灵植Type.向阳花, 200 },
        { 灵植Type.白玉玲, 250 },
        { 灵植Type.赤阳花, 300 },
        { 灵植Type.寒星兰, 350 },
        
        { 灵植Type.赤霞花, 600 },
        { 灵植Type.惊雷子, 700 },
        { 灵植Type.幽兰铃, 800 },
        { 灵植Type.空谷幽兰, 900 },
        
        { 灵植Type.醉仙球, 2500 },
        { 灵植Type.醉仙菌, 3000 },
        { 灵植Type.太素花, 3500 },
        { 灵植Type.灵犀铃, 4000 },
        { 灵植Type.血菩提, 4500 },
        
        { 灵植Type.紫晶铃, 10000 },
        { 灵植Type.招财草, 12000 },
        { 灵植Type.粉霞仙, 14000 },
        { 灵植Type.黄龙掌, 18000 },
        { 灵植Type.玄冰魄, 20000 },
        
        { 灵植Type.修罗花, 50000 },
        { 灵植Type.金乌葵, 60000 },
        { 灵植Type.幻樱木, 70000 },
        
        { 灵植Type.白玉莲, 250000 },
    };

    public static Dictionary<灵植Type, int> 灵植解锁等级Dic = new Dictionary<灵植Type, int>()
    {
        { 灵植Type.紫云英, 1 },
        { 灵植Type.曜日葵, 4 },
        { 灵植Type.幻音铃, 7 },
        { 灵植Type.幻紫玫, 10 },
        
        { 灵植Type.九幽紫, 13 },
        { 灵植Type.赤焰百合, 16 },
        { 灵植Type.碧海螺, 19 },
        { 灵植Type.粉面佛莲, 22 },
        { 灵植Type.紫幽草, 25 },
        
        { 灵植Type.三生花, 28 },
        { 灵植Type.向阳花, 31 },
        { 灵植Type.白玉玲, 34 },
        { 灵植Type.赤阳花, 37 },
        { 灵植Type.寒星兰, 40 },
        
        { 灵植Type.赤霞花, 43 },
        { 灵植Type.惊雷子, 46 },
        { 灵植Type.幽兰铃, 49 },
        { 灵植Type.空谷幽兰, 52 },
        
        { 灵植Type.醉仙球, 55 },
        { 灵植Type.醉仙菌, 58 },
        { 灵植Type.太素花, 61 },
        { 灵植Type.灵犀铃, 64 },
        { 灵植Type.血菩提, 67 },
        
        { 灵植Type.紫晶铃, 70 },
        { 灵植Type.招财草, 73 },
        { 灵植Type.粉霞仙, 76 },
        { 灵植Type.黄龙掌, 79 },
        { 灵植Type.玄冰魄, 82 },
        
        { 灵植Type.修罗花, 85 },
        { 灵植Type.金乌葵, 90 },
        { 灵植Type.幻樱木, 95 },
        
        { 灵植Type.白玉莲, 100 },
    };
    
    
    public static Dictionary<int, float> 灵植园等级经验 = new Dictionary<int, float>()
    {
        {1,100},
        {2,120},
        {3,140},
        {4,160},
        {5,180},
        {6,200},
        {7,220},
        {8,240},
        {9,260},
        
        {10,300},
        {11,400},
        {12,500},
        {13,600},
        {14,700},
        {15,800},
        {16,900},
        {17,1000},
        {18,1100},
        {19,1200},
        {20,1300},
        
        {21,1800},
        {22,2000},
        {23,2200},
        {24,2400},
        {25,2600},
        {26,2800},
        {27,3000},
        {28,3200},
        {29,3400},
        
        {30,4000},
        {31,5000},
        {32,6000},
        {33,7000},
        {34,8000},
        {35,9000},
        {36,10000},
        {37,11000},
        {38,12000},
        {39,13000},
        
        {40,15000},
        {41,22000},
        {42,30000},
        {43,37000},
        {44,45000},
        {45,52000},
        {46,60000},
        {47,67000},
        {48,75000},
        {49,82000},
        
        {50,100000},
        {51,150000},
        {52,200000},
        {53,250000},
        {54,300000},
        {55,350000},
        {56,400000},
        {57,450000},
        {58,500000},
        {59,550000},
        
        
        {60,700000},
        {61,1000000},
        {62,1300000},
        {63,1600000},
        {64,1900000},
        {65,2200000},
        {66,2500000},
        {67,2800000},
        {68,3100000},
        {69,3500000},
        
        {70,5000000},
        {71,7000000},
        {72,9000000},
        {73,11000000},
        {74,13000000},
        {75,15000000},
        {76,17000000},
        {77,19000000},
        {78,21000000},
        {79,23000000},
        
        {80,30000000},
        {81,50000000},
        {82,70000000},
        {83,90000000},
        {84,110000000},
        {85,130000000},
        {86,150000000},
        {87,170000000},
        {88,190000000},
        {89,210000000},
        
        {90,300000000},
        {91,500000000},
        {92,700000000},
        {93,900000000},
        {94,1100000000},
        {95,1300000000},
        {96,1500000000},
        {97,1700000000},
        {98,1900000000},
        {99,2100000000},
        
        {100,999999999999},
        
    };

    
    public static Dictionary<灵植Type, float> 灵植收获经验Dic = new Dictionary<灵植Type, float>()
    {
        { 灵植Type.紫云英, 20 },
        { 灵植Type.曜日葵, 25 },
        { 灵植Type.幻音铃, 30 },
        { 灵植Type.幻紫玫, 40 },
        
        { 灵植Type.九幽紫, 100 },
        { 灵植Type.赤焰百合, 140 },
        { 灵植Type.碧海螺, 180 },
        { 灵植Type.粉面佛莲, 220 },
        { 灵植Type.紫幽草, 260 },
        
        { 灵植Type.三生花, 600 },
        { 灵植Type.向阳花, 700 },
        { 灵植Type.白玉玲, 800 },
        { 灵植Type.赤阳花, 900 },
        { 灵植Type.寒星兰, 1000 },
        
        { 灵植Type.赤霞花, 2500 },
        { 灵植Type.惊雷子, 3000 },
        { 灵植Type.幽兰铃, 3500 },
        { 灵植Type.空谷幽兰, 4000 },
        
        { 灵植Type.醉仙球, 10000 },
        { 灵植Type.醉仙菌, 12000 },
        { 灵植Type.太素花, 14000 },
        { 灵植Type.灵犀铃, 16000 },
        { 灵植Type.血菩提, 18000 },
        
        { 灵植Type.紫晶铃, 40000 },
        { 灵植Type.招财草, 50000 },
        { 灵植Type.粉霞仙, 60000 },
        { 灵植Type.黄龙掌, 70000 },
        { 灵植Type.玄冰魄, 80000 },
        
        { 灵植Type.修罗花, 200000 },
        { 灵植Type.金乌葵, 300000 },
        { 灵植Type.幻樱木, 400000 },
        
        { 灵植Type.白玉莲, 1000000 },
    };
    
    public static Dictionary<灵植Type, float> 灵植产量Dic = new Dictionary<灵植Type, float>()
    {
        { 灵植Type.紫云英, 10 },
        { 灵植Type.曜日葵, 12f },
        { 灵植Type.幻音铃, 15f },
        { 灵植Type.幻紫玫, 20f },
        
        { 灵植Type.九幽紫, 10 },
        { 灵植Type.赤焰百合, 12 },
        { 灵植Type.碧海螺, 15 },
        { 灵植Type.粉面佛莲, 20},
        
        { 灵植Type.紫幽草, 10 },
        { 灵植Type.三生花, 12 },
        { 灵植Type.向阳花, 15 },
        { 灵植Type.白玉玲, 20 },
        
        { 灵植Type.赤阳花, 10 },
        { 灵植Type.寒星兰, 12 },
        { 灵植Type.赤霞花, 15 },
        { 灵植Type.惊雷子, 20 },
        
        { 灵植Type.幽兰铃, 12 },
        { 灵植Type.空谷幽兰, 14 },
        { 灵植Type.醉仙球, 16 },
        { 灵植Type.醉仙菌, 18 },
        
        { 灵植Type.太素花, 12 },
        { 灵植Type.灵犀铃, 14 },
        { 灵植Type.血菩提, 16 },
        { 灵植Type.紫晶铃, 18 },
        
        { 灵植Type.招财草, 12f },
        { 灵植Type.粉霞仙, 14f },
        { 灵植Type.黄龙掌, 16f },
        { 灵植Type.玄冰魄, 18f },
        
        { 灵植Type.修罗花, 12f },
        { 灵植Type.金乌葵, 14f },
        { 灵植Type.幻樱木, 16f },
        { 灵植Type.白玉莲, 15f },
    };

    /// <summary>
    /// 土地在界面上的中心坐标（1920×1080 左上原点换算成以画布中心为原点的 UI 坐标）。
    /// 按美术 V25 园景网格：中心 x = 913+140*(i-j)，y = 400+70*(i+j)，index = 5j+i+1。
    /// </summary>
    public static Dictionary<int, minmax> 植物位置Dic = new Dictionary<int, minmax>()
    {
        {1, new minmax(){min = -47f, max = 140f}},
        {2, new minmax(){min = 93f, max = 70f}},
        {3, new minmax(){min = 233f, max = 0f}},
        {4, new minmax(){min = 373f, max = -70f}},
        {5, new minmax(){min = 513f, max = -140f}},
        {6, new minmax(){min = -187f, max = 70f}},
        {7, new minmax(){min = -47f, max = 0f}},
        {8, new minmax(){min = 93f, max = -70f}},
        {9, new minmax(){min = 233f, max = -140f}},
        {10, new minmax(){min = 373f, max = -210f}},
        {11, new minmax(){min = -327f, max = 0f}},
        {12, new minmax(){min = -187f, max = -70f}},
        {13, new minmax(){min = -47f, max = -140f}},
        {14, new minmax(){min = 93f, max = -210f}},
        {15, new minmax(){min = 233f, max = -280f}},
        {16, new minmax(){min = -467f, max = -70f}},
        {17, new minmax(){min = -327f, max = -140f}},
        {18, new minmax(){min = -187f, max = -210f}},
        {19, new minmax(){min = -47f, max = -280f}},
        {20, new minmax(){min = 93f, max = -350f}},
    };

    /// <summary>
    /// 按领主府「灵植园」建筑等级同步土地解锁：每级解锁一块土地
    /// </summary>

    public static List<int> 土地解锁顺序 = new List<int>() { };
    public static void 同步土地解锁()
    {
        int 等级 = PlayerData.S.建筑等级Dic[建筑Type.灵植园];
        if (!道场Config.灵植园配置.ContainsKey(等级)) return;
        int 土地个数 = 道场Config.灵植园配置[等级].土地个数;
        foreach (var item in PlayerData.S.灵植土地列表)
        {
            if (item.Value.index > 土地个数) continue;
            if (item.Value.土地Type == 土地Type.未解锁)
            {
                item.Value.土地Type = 土地Type.普通土地;
            }
        }
    }
}
