using System.Collections.Generic;
using Config;

public enum 符文Type
{
    None,
    击杀怪物获得神通能量,
    击杀怪物减少神通冷却,
    技能伤害减少神通伤害增加,
    技能伤害增加不能释放神通,
    
    献祭自身加强相邻英雄,
    火同气连枝,//队伍中每有一个火系英雄，加火焰伤害3
    冰同气连枝,
    黑暗同气连枝,
    雷电同气连枝,
    物理同气连枝,
    战士同气连枝,
    射手同气连枝,
    控制同气连枝,
    法师同气连枝,
    辅助同气连枝,
    辅助印记增伤,
    
    元素每有一个不同增伤,
    职业每有一个不同增伤,
    
    对怪物的第一次伤害增加,
    对怪物攻击次数越多越加伤害,
    加强碎甲效果,
    碎甲为0时加伤害,
    
    每层火焰灼烧加伤,
    
    每层黑暗印记加伤,
    引爆时造成范围爆炸,
    
    雷属性打易电状态加伤害,
    增强易电效果,
    
    取消冰冻每冰冻概率增伤,
    冰减速效果,
    
    每有一个异常状态增伤,
    没有异常状态增伤,
    清除异常状态增伤,//每一个加伤
    //高品质英雄增伤,
    //低品质英雄增伤,
}

public class 符文属性
{
    public float 击杀怪物获得神通能量;
    public float 击杀怪物减少神通冷却;
    public float 技能伤害减少神通伤害增加;
    public float 技能伤害增加不能释放神通;
    public float 献祭自身加强相邻英雄;
    
    public float 火同气连枝;
    public float 冰同气连枝;
    public float 黑暗同气连枝;
    public float 雷电同气连枝;
    public float 物理同气连枝;
    public float 战士同气连枝;
    public float 射手同气连枝;
    public float 控制同气连枝;
    public float 法师同气连枝;
    public float 辅助同气连枝;
    public float 辅助印记增伤;
    
    public float 元素每有一个不同增伤;
    public float 职业每有一个不同增伤;
    
    public float 对怪物的第一次伤害增加;
    public float 对怪物攻击次数越多越加伤害;
    public float 加强碎甲效果;
    public float 碎甲为0时加伤害;
    
    public float 每层火焰灼烧加伤;
    
    public float  每层黑暗印记加伤;
    public float 引爆时造成范围爆炸;
    
    public float 雷属性打易电状态加伤害;
    public float 增强易电效果;
    
    public float 取消冰冻每冰冻概率增伤;
    public float 冰减速效果;
    
    public float 每有一个异常状态增伤;
    public float 没有异常状态增伤;
    public float 清除异常状态增伤;
}

public class 符文
{
    public 符文Type type;
    public QualityType quality;
    public float count;
    public bool 锁=false;
    public bool 融合;
    public 符文Type 融合type;
    public float 融合count;
    public QualityType 融合quality;
    public bool 融合无暇;
    public bool 无暇;
}
public class 符文Config
{
    /// <summary>
    /// 取符文数值范围：List索引 = (int)quality - 1，即 黄玄地天宇宙洪荒 对应 0~7
    /// </summary>
    public static minmax Get符文minmax(符文Type type, QualityType quality)
    {
        int index = (int)quality - 1;
        if (!符文配置Dic.TryGetValue(type, out var list) || index < 0 || index >= list.Count) return null;
        return list[index];
    }

    public static 符文属性 Get英雄符文属性(HeroType heroType)
    {
        符文属性 属性 = new 符文属性();

        // 符文石镶嵌在英雄的法器上，一个法器只能镶嵌一个。
        // 一个英雄最多戴4件法器（武器/衣服/头盔/鞋子），直接读英雄装备槽，
        // 遍历每件法器的镶嵌符文，按其 type 累加到对应字段（同类型多件法器相加）
        if (!PlayerData.S.HeroDataDic.TryGetValue(heroType, out var heroData) || heroData == null) return 属性;
        法器[] 法器s = { heroData.武器, heroData.衣服, heroData.头盔, heroData.鞋子 };
        foreach (法器 法器 in 法器s)
        {
            if (法器 == null) continue;
            符文 符文 = 法器.符文;
            if (符文 == null || 符文.type == 符文Type.None) continue;
            // 融合且主副符文都是无暇时，两个词条额外×10，叠加无暇自身×3，共×30
            float 额外倍数 = (符文.无暇 && 符文.融合 && 符文.融合无暇) ? 10f : 1f;
            // 无暇符文词条效果增幅3倍
            加符文属性(属性, 符文.type, 符文.count, 符文.无暇, 额外倍数);
            if (符文.融合 && 符文.融合type != 符文Type.None)
            {
                加符文属性(属性, 符文.融合type, 符文.融合count, 符文.融合无暇, 额外倍数);
            }
        }
        return 属性;
    }

    /// <summary>按符文类型把词条数值累加到属性上</summary>
    private static void 加符文属性(符文属性 属性, 符文Type 符文Type, float count, bool 无暇, float 额外倍数)
    {
        float 数值 = count * (无暇 ? 3f : 1f) * 额外倍数 * (1f + 属性config.仙子总属性.符文效果 / 100f);
        switch (符文Type)
            {
                case 符文Type.击杀怪物获得神通能量: 属性.击杀怪物获得神通能量 += 数值; break;
                case 符文Type.击杀怪物减少神通冷却: 属性.击杀怪物减少神通冷却 += 数值; break;
                case 符文Type.技能伤害减少神通伤害增加: 属性.技能伤害减少神通伤害增加 += 数值; break;
                case 符文Type.技能伤害增加不能释放神通: 属性.技能伤害增加不能释放神通 += 数值; break;
                case 符文Type.献祭自身加强相邻英雄: 属性.献祭自身加强相邻英雄 += 数值; break;
                case 符文Type.火同气连枝: 属性.火同气连枝 += 数值; break;
                case 符文Type.冰同气连枝: 属性.冰同气连枝 += 数值; break;
                case 符文Type.黑暗同气连枝: 属性.黑暗同气连枝 += 数值; break;
                case 符文Type.雷电同气连枝: 属性.雷电同气连枝 += 数值; break;
                case 符文Type.物理同气连枝: 属性.物理同气连枝 += 数值; break;
                case 符文Type.战士同气连枝: 属性.战士同气连枝 += 数值; break;
                case 符文Type.射手同气连枝: 属性.射手同气连枝 += 数值; break;
                case 符文Type.控制同气连枝: 属性.控制同气连枝 += 数值; break;
                case 符文Type.法师同气连枝: 属性.法师同气连枝 += 数值; break;
                case 符文Type.辅助同气连枝: 属性.辅助同气连枝 += 数值; break;
                case 符文Type.辅助印记增伤: 属性.辅助印记增伤 += 数值; break;
                case 符文Type.元素每有一个不同增伤: 属性.元素每有一个不同增伤 += 数值; break;
                case 符文Type.职业每有一个不同增伤: 属性.职业每有一个不同增伤 += 数值; break;
                case 符文Type.对怪物的第一次伤害增加: 属性.对怪物的第一次伤害增加 += 数值; break;
                case 符文Type.对怪物攻击次数越多越加伤害: 属性.对怪物攻击次数越多越加伤害 += 数值; break;
                case 符文Type.加强碎甲效果: 属性.加强碎甲效果 += 数值; break;
                case 符文Type.碎甲为0时加伤害: 属性.碎甲为0时加伤害 += 数值; break;
                case 符文Type.每层火焰灼烧加伤: 属性.每层火焰灼烧加伤 += 数值; break;
                case 符文Type.每层黑暗印记加伤: 属性.每层黑暗印记加伤 += 数值; break;
                case 符文Type.引爆时造成范围爆炸: 属性.引爆时造成范围爆炸 += 数值; break;
                case 符文Type.雷属性打易电状态加伤害: 属性.雷属性打易电状态加伤害 += 数值; break;
                case 符文Type.增强易电效果: 属性.增强易电效果 += 数值; break;
                case 符文Type.取消冰冻每冰冻概率增伤: 属性.取消冰冻每冰冻概率增伤 += 数值; break;
                case 符文Type.冰减速效果: 属性.冰减速效果 += 数值; break;
                case 符文Type.每有一个异常状态增伤: 属性.每有一个异常状态增伤 += 数值; break;
                case 符文Type.没有异常状态增伤: 属性.没有异常状态增伤 += 数值; break;
                case 符文Type.清除异常状态增伤: 属性.清除异常状态增伤 += 数值; break;
            }
    }
    private static string 取多语言符文(语言Key key)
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

    private static readonly Dictionary<符文Type, 语言Key> 符文名多语言原文 = new Dictionary<符文Type, 语言Key>()
    {
        { 符文Type.None, new 语言Key(){ 简体中文="", 繁体中文="", 英文="", 日文="", 韩文="", 泰文="" } },
        { 符文Type.击杀怪物获得神通能量, new 语言Key(){ 简体中文="噬魂", 繁体中文="噬魂", 英文="Soul Devour", 日文="噬魂", 韩文="식혼", 泰文="กลืนวิญญาณ" } },
        { 符文Type.击杀怪物减少神通冷却, new 语言Key(){ 简体中文="斩业", 繁体中文="斬業", 英文="Karma Cut", 日文="斬業", 韩文="참업", 泰文="ตัดกรรม" } },
        { 符文Type.技能伤害减少神通伤害增加, new 语言Key(){ 简体中文="舍末", 繁体中文="捨末", 英文="Sacrifice", 日文="捨末", 韩文="사말", 泰文="สละปลาย" } },
        { 符文Type.技能伤害增加不能释放神通, new 语言Key(){ 简体中文="禁法", 繁体中文="禁法", 英文="Seal Arts", 日文="禁法", 韩文="금법", 泰文="ผนึกวิชา" } },
        { 符文Type.辅助印记增伤, new 语言Key(){ 简体中文="圣灵", 繁体中文="聖靈", 英文="Holy Spirit", 日文="聖霊", 韩文="성령", 泰文="วิญญาณศักดิ์สิทธิ์" } },
        { 符文Type.献祭自身加强相邻英雄, new 语言Key(){ 简体中文="燃身", 繁体中文="燃身", 英文="Self Burn", 日文="燃身", 韩文="연신", 泰文="เผาตัว" } },
        { 符文Type.火同气连枝, new 语言Key(){ 简体中文="赤炎", 繁体中文="赤炎", 英文="Crimson Flame", 日文="赤炎", 韩文="적염", 泰文="เปลวแดง" } },
        { 符文Type.冰同气连枝, new 语言Key(){ 简体中文="玄冰", 繁体中文="玄冰", 英文="Mystic Ice", 日文="玄氷", 韩文="현빙", 泰文="น้ำแข็งลี้ลับ" } },
        { 符文Type.黑暗同气连枝, new 语言Key(){ 简体中文="幽暗", 繁体中文="幽暗", 英文="Gloom", 日文="幽暗", 韩文="유암", 泰文="มืดมิด" } },
        { 符文Type.雷电同气连枝, new 语言Key(){ 简体中文="紫雷", 繁体中文="紫雷", 英文="Violet Bolt", 日文="紫雷", 韩文="자뢰", 泰文="สายฟ้าม่วง" } },
        { 符文Type.物理同气连枝, new 语言Key(){ 简体中文="体脉", 繁体中文="體脈", 英文="Body Vein", 日文="体脈", 韩文="체맥", 泰文="เส้นกาย" } },
        { 符文Type.战士同气连枝, new 语言Key(){ 简体中文="战魄", 繁体中文="戰魄", 英文="War Soul", 日文="戦魄", 韩文="전백", 泰文="วิญญาณรบ" } },
        { 符文Type.射手同气连枝, new 语言Key(){ 简体中文="射星", 繁体中文="射星", 英文="Star Shot", 日文="射星", 韩文="사성", 泰文="ยิงดาว" } },
        { 符文Type.控制同气连枝, new 语言Key(){ 简体中文="禁锁", 繁体中文="禁鎖", 英文="Binding", 日文="禁鎖", 韩文="금쇄", 泰文="ล็อกผนึก" } },
        { 符文Type.法师同气连枝, new 语言Key(){ 简体中文="灵法", 繁体中文="靈法", 英文="Spirit Art", 日文="霊法", 韩文="영법", 泰文="วิชาวิญญาณ" } },
        { 符文Type.辅助同气连枝, new 语言Key(){ 简体中文="辅道", 繁体中文="輔道", 英文="Aid Path", 日文="輔道", 韩文="보도", 泰文="ทางสนับสนุน" } },
        { 符文Type.元素每有一个不同增伤, new 语言Key(){ 简体中文="万象", 繁体中文="萬象", 英文="Myriad", 日文="万象", 韩文="만상", 泰文="หมื่นลักษณ์" } },
        { 符文Type.职业每有一个不同增伤, new 语言Key(){ 简体中文="百道", 繁体中文="百道", 英文="Hundred Ways", 日文="百道", 韩文="백도", 泰文="ร้อยทาง" } },
        { 符文Type.对怪物的第一次伤害增加, new 语言Key(){ 简体中文="破煞", 繁体中文="破煞", 英文="Evil Break", 日文="破煞", 韩文="파살", 泰文="ทลายมาร" } },
        { 符文Type.对怪物攻击次数越多越加伤害, new 语言Key(){ 简体中文="重诛", 繁体中文="重誅", 英文="Multi Strike", 日文="重誅", 韩文="중주", 泰文="ลงทัณฑ์ซ้ำ" } },
        { 符文Type.加强碎甲效果, new 语言Key(){ 简体中文="裂甲", 繁体中文="裂甲", 英文="Armor Break", 日文="裂甲", 韩文="열갑", 泰文="แตกเกราะ" } },
        { 符文Type.碎甲为0时加伤害, new 语言Key(){ 简体中文="碎魂", 繁体中文="碎魂", 英文="Soul Shatter", 日文="砕魂", 韩文="쇄혼", 泰文="แตกวิญญาณ" } },
        { 符文Type.每层火焰灼烧加伤, new 语言Key(){ 简体中文="焚身", 繁体中文="焚身", 英文="Flame Body", 日文="焚身", 韩文="분신", 泰文="เผาร่าง" } },
        { 符文Type.每层黑暗印记加伤, new 语言Key(){ 简体中文="暗印", 繁体中文="暗印", 英文="Dark Mark", 日文="闇印", 韩文="암인", 泰文="ตรามืด" } },
        { 符文Type.引爆时造成范围爆炸, new 语言Key(){ 简体中文="爆印", 繁体中文="爆印", 英文="Mark Blast", 日文="爆印", 韩文="폭인", 泰文="ตราระเบิด" } },
        { 符文Type.雷属性打易电状态加伤害, new 语言Key(){ 简体中文="雷引", 繁体中文="雷引", 英文="Thunder Pull", 日文="雷引", 韩文="뇌인", 泰文="ชักสายฟ้า" } },
        { 符文Type.增强易电效果, new 语言Key(){ 简体中文="引雷", 繁体中文="引雷", 英文="Thunder Call", 日文="引雷", 韩文="인뢰", 泰文="เรียกสายฟ้า" } },
        { 符文Type.取消冰冻每冰冻概率增伤, new 语言Key(){ 简体中文="碎霜", 繁体中文="碎霜", 英文="Frost Shatter", 日文="砕霜", 韩文="쇄상", 泰文="แตกน้ำค้างแข็ง" } },
        { 符文Type.冰减速效果, new 语言Key(){ 简体中文="寒滞", 繁体中文="寒滯", 英文="Cold Slow", 日文="寒滯", 韩文="한체", 泰文="หนาวหนืด" } },
        { 符文Type.每有一个异常状态增伤, new 语言Key(){ 简体中文="万厄", 繁体中文="萬厄", 英文="Myriad Bane", 日文="万厄", 韩文="만액", 泰文="หมื่นภัย" } },
        { 符文Type.没有异常状态增伤, new 语言Key(){ 简体中文="无垢", 繁体中文="無垢", 英文="Purity", 日文="無垢", 韩文="무구", 泰文="บริสุทธิ์" } },
        { 符文Type.清除异常状态增伤, new 语言Key(){ 简体中文="清道", 繁体中文="清道", 英文="Cleanse", 日文="清道", 韩文="청도", 泰文="ชำระทาง" } },
    };

    private static readonly Dictionary<语言Type, Dictionary<符文Type, string>> 多语言符文名缓存
        = new Dictionary<语言Type, Dictionary<符文Type, string>>();

    /// <summary>符文名：按当前语言即时返回；简中直接返回原表，其他语言构建后缓存。</summary>
    public static Dictionary<符文Type, string> 多语言符文名Dic
    {
        get
        {
            var lang = PlayerData.S.当前语言;
            if (lang == 语言Type.简体中文) return 符文名Dic;
            if (!多语言符文名缓存.TryGetValue(lang, out var dict))
            {
                dict = new Dictionary<符文Type, string>();
                foreach (var kv in 符文名Dic)
                    dict[kv.Key] = 符文名多语言原文.TryGetValue(kv.Key, out var key) ? 取多语言符文(key) : kv.Value;
                多语言符文名缓存[lang] = dict;
            }
            return dict;
        }
    }

    public static Dictionary<符文Type, string> 符文名Dic = new Dictionary<符文Type, string>()
    {
        { 符文Type.None, "" },

        { 符文Type.击杀怪物获得神通能量, "噬魂" },
        { 符文Type.击杀怪物减少神通冷却, "斩业" },
        { 符文Type.技能伤害减少神通伤害增加, "舍末" },
        { 符文Type.技能伤害增加不能释放神通, "禁法" },
        { 符文Type.辅助印记增伤, "圣灵" },

        { 符文Type.献祭自身加强相邻英雄, "燃身" },
        { 符文Type.火同气连枝, "赤炎" },
        { 符文Type.冰同气连枝, "玄冰" },
        { 符文Type.黑暗同气连枝, "幽暗" },
        { 符文Type.雷电同气连枝, "紫雷" },
        { 符文Type.物理同气连枝, "体脉" },
        { 符文Type.战士同气连枝, "战魄" },
        { 符文Type.射手同气连枝, "射星" },
        { 符文Type.控制同气连枝, "禁锁" },
        { 符文Type.法师同气连枝, "灵法" },
        { 符文Type.辅助同气连枝, "辅道" },

        { 符文Type.元素每有一个不同增伤, "万象" },
        { 符文Type.职业每有一个不同增伤, "百道" },

        { 符文Type.对怪物的第一次伤害增加, "破煞" },
        { 符文Type.对怪物攻击次数越多越加伤害, "重诛" },
        { 符文Type.加强碎甲效果, "裂甲" },
        { 符文Type.碎甲为0时加伤害, "碎魂" },

        { 符文Type.每层火焰灼烧加伤, "焚身" },

        { 符文Type.每层黑暗印记加伤, "暗印" },
        { 符文Type.引爆时造成范围爆炸, "爆印" },

        { 符文Type.雷属性打易电状态加伤害, "雷引" },
        { 符文Type.增强易电效果, "引雷" },

        { 符文Type.取消冰冻每冰冻概率增伤, "碎霜" },
        { 符文Type.冰减速效果, "寒滞" },

        { 符文Type.每有一个异常状态增伤, "万厄" },
        { 符文Type.没有异常状态增伤, "无垢" },
        { 符文Type.清除异常状态增伤, "清道" },
    };

    public static Dictionary<QualityType, float> 符文分解Dictionary = new Dictionary<QualityType, float>()
    {
        { QualityType.黄品, 100 },
        { QualityType.玄品, 300 },
        { QualityType.地品, 1000 },
        { QualityType.天品, 3000 },
        { QualityType.宇品, 10000 },
        { QualityType.宙品, 50000 },
        { QualityType.洪品, 500000 },
        { QualityType.荒品, 10000000 },
    };
    public static Dictionary<QualityType, float> 符文洗练Dictionary = new Dictionary<QualityType, float>()
    {
        { QualityType.黄品, 50 },
        { QualityType.玄品, 150 },
        { QualityType.地品, 500 },
        { QualityType.天品, 1500 },
        { QualityType.宇品, 5000 },
        { QualityType.宙品, 25000 },
        { QualityType.洪品, 250000 },
        { QualityType.荒品, 5000000 },
    };

    private static readonly Dictionary<符文Type, 语言Key> 符文效果多语言原文 = new Dictionary<符文Type, 语言Key>()
    {
        { 符文Type.击杀怪物获得神通能量, new 语言Key(){ 简体中文="击杀敌人额外获得{0}神通能量", 繁体中文="擊殺敵人額外獲得{0}神通能量", 英文="Gain {0} extra divine energy on kill", 日文="敵撃破時、追加で{0}神通エネルギーを獲得", 韩文="적 처치 시 신통 에너지 {0} 추가 획득", 泰文="สังหารศัตรูรับพลังงานเทพ {0} เพิ่ม" } },
        { 符文Type.击杀怪物减少神通冷却, new 语言Key(){ 简体中文="击杀敌人额外减少{0}神通冷却", 繁体中文="擊殺敵人額外減少{0}神通冷卻", 英文="Kill enemies to reduce divine CD by {0}", 日文="敵撃破時、神通クールダウンを{0}追加短縮", 韩文="적 처치 시 신통 쿨다운 {0} 추가 감소", 泰文="สังหารศัตรูลดคูลดาวน์เทพ {0} เพิ่ม" } },
        { 符文Type.技能伤害减少神通伤害增加, new 语言Key(){ 简体中文="技能伤害减少50%,但增加{0}神通伤害", 繁体中文="技能傷害減少50%,但增加{0}神通傷害", 英文="Skill DMG -50%, but divine DMG +{0}", 日文="スキルダメージ-50%、神通ダメージ+{0}", 韩文="스킬 피해 -50%, 신통 피해 +{0}", 泰文="ดาเมจสกิล -50% แต่ดาเมจเทพ +{0}" } },
        { 符文Type.技能伤害增加不能释放神通, new 语言Key(){ 简体中文="增加{0}技能伤害,但无法释放神通", 繁体中文="增加{0}技能傷害,但無法釋放神通", 英文="Skill DMG +{0}, but cannot cast divine skill", 日文="スキルダメージ+{0}、神通を発動できない", 韩文="스킬 피해 +{0}, 신통 사용 불가", 泰文="ดาเมจสกิล +{0} แต่ใช้神通ไม่ได้" } },
        { 符文Type.辅助印记增伤, new 语言Key(){ 简体中文="每辅助一次英雄添加圣灵印记,每层圣灵印记提高{0}伤害", 繁体中文="每輔助一次英雄添加聖靈印記,每層聖靈印記提高{0}傷害", 英文="Each ally assist adds a Holy Mark; each stack +{0} DMG", 日文="英雄を補助するたび聖霊印を付与、1層ごとにダメージ+{0}", 韩文="아군 지원 시 성령 표식 부여, 중첩당 피해 +{0}", 泰文="สนับสนุนฮีโร่แต่ละครั้งเพิ่มตราศักดิ์สิทธิ์, แต่ละชั้นดาเมจ +{0}" } },
        { 符文Type.献祭自身加强相邻英雄, new 语言Key(){ 简体中文="献祭自身,为相邻英雄提高{0}属性", 繁体中文="獻祭自身,為相鄰英雄提高{0}屬性", 英文="Sacrifice self to grant adjacent allies +{0} stats", 日文="自身を捧げ、隣接英雄の属性を{0}強化", 韩文="자신을 희생해 인접 아군 능력치 +{0}", 泰文="สังเวยตนเอง เพิ่มค่าสถานะฮีโร่ข้างเคียง {0}" } },
        { 符文Type.火同气连枝, new 语言Key(){ 简体中文="每上场一个火元素英雄,提高{0}火焰伤害", 繁体中文="每上場一個火元素英雄,提高{0}火焰傷害", 英文="Each fire ally deployed: +{0} fire DMG", 日文="火属性英雄が1体出場ごとに火ダメージ+{0}", 韩文="화염 아군 1명 출전 시 화염 피해 +{0}", 泰文="ฮีโร่ธาตุไฟออกศึก 1 ตัว เพิ่มดาเมจไฟ {0}" } },
        { 符文Type.冰同气连枝, new 语言Key(){ 简体中文="每上场一个冰元素英雄,提高{0}冰霜伤害", 繁体中文="每上場一個冰元素英雄,提高{0}冰霜傷害", 英文="Each ice ally deployed: +{0} frost DMG", 日文="氷属性英雄が1体出場ごとに氷霜ダメージ+{0}", 韩文="빙결 아군 1명 출전 시 빙상 피해 +{0}", 泰文="ฮีโร่ธาตุน้ำแข็งออกศึก 1 ตัว เพิ่มดาเมจน้ำแข็ง {0}" } },
        { 符文Type.黑暗同气连枝, new 语言Key(){ 简体中文="每上场一个黑暗元素英雄,提高{0}黑暗伤害", 繁体中文="每上場一個黑暗元素英雄,提高{0}黑暗傷害", 英文="Each dark ally deployed: +{0} dark DMG", 日文="闇属性英雄が1体出場ごとに闇ダメージ+{0}", 韩文="암흑 아군 1명 출전 시 암흑 피해 +{0}", 泰文="ฮีโร่ธาตุมืดออกศึก 1 ตัว เพิ่มดาเมจมืด {0}" } },
        { 符文Type.雷电同气连枝, new 语言Key(){ 简体中文="每上场一个雷电元素英雄,提高{0}雷电伤害", 繁体中文="每上場一個雷電元素英雄,提高{0}雷電傷害", 英文="Each thunder ally deployed: +{0} thunder DMG", 日文="雷属性英雄が1体出場ごとに雷ダメージ+{0}", 韩文="번개 아군 1명 출전 시 번개 피해 +{0}", 泰文="ฮีโร่ธาตุสายฟ้าออกศึก 1 ตัว เพิ่มดาเมจสายฟ้า {0}" } },
        { 符文Type.物理同气连枝, new 语言Key(){ 简体中文="每上场一个物理英雄,提高{0}物理伤害", 繁体中文="每上場一個物理英雄,提高{0}物理傷害", 英文="Each physical ally deployed: +{0} physical DMG", 日文="物理英雄が1体出場ごとに物理ダメージ+{0}", 韩文="물리 아군 1명 출전 시 물리 피해 +{0}", 泰文="ฮีโร่กายภาพออกศึก 1 ตัว เพิ่มดาเมจกายภาพ {0}" } },
        { 符文Type.战士同气连枝, new 语言Key(){ 简体中文="每上场一个战士英雄,提高{0}战士伤害", 繁体中文="每上場一個戰士英雄,提高{0}戰士傷害", 英文="Each warrior ally deployed: +{0} warrior DMG", 日文="戦士英雄が1体出場ごとに戦士ダメージ+{0}", 韩文="전사 아군 1명 출전 시 전사 피해 +{0}", 泰文="ฮีโร่นักรบออกศึก 1 ตัว เพิ่มดาเมจนักรบ {0}" } },
        { 符文Type.射手同气连枝, new 语言Key(){ 简体中文="每上场一个射手英雄,提高{0}射手伤害", 繁体中文="每上場一個射手英雄,提高{0}射手傷害", 英文="Each marksman ally deployed: +{0} marksman DMG", 日文="射手英雄が1体出場ごとに射手ダメージ+{0}", 韩文="사수 아군 1명 출전 시 사수 피해 +{0}", 泰文="ฮีโร่พลธนูออกศึก 1 ตัว เพิ่มดาเมจพลธนู {0}" } },
        { 符文Type.控制同气连枝, new 语言Key(){ 简体中文="每上场一个控制英雄,提高{0}控制伤害", 繁体中文="每上場一個控制英雄,提高{0}控制傷害", 英文="Each controller ally deployed: +{0} control DMG", 日文="制御英雄が1体出場ごとに制御ダメージ+{0}", 韩文="제어 아군 1명 출전 시 제어 피해 +{0}", 泰文="ฮีโร่ควบคุมออกศึก 1 ตัว เพิ่มดาเมจควบคุม {0}" } },
        { 符文Type.法师同气连枝, new 语言Key(){ 简体中文="每上场一个法师英雄,提高{0}法师伤害", 繁体中文="每上場一個法師英雄,提高{0}法師傷害", 英文="Each mage ally deployed: +{0} mage DMG", 日文="法師英雄が1体出場ごとに法師ダメージ+{0}", 韩文="법사 아군 1명 출전 시 법사 피해 +{0}", 泰文="ฮีโร่จอมเวทออกศึก 1 ตัว เพิ่มดาเมจจอมเวท {0}" } },
        { 符文Type.辅助同气连枝, new 语言Key(){ 简体中文="每上场一个辅助英雄,提高{0}所有伤害", 繁体中文="每上場一個輔助英雄,提高{0}所有傷害", 英文="Each support ally deployed: +{0} all DMG", 日文="補助英雄が1体出場ごとに全ダメージ+{0}", 韩文="보조 아군 1명 출전 시 모든 피해 +{0}", 泰文="ฮีโร่สนับสนุนออกศึก 1 ตัว เพิ่มดาเมจทั้งหมด {0}" } },
        { 符文Type.元素每有一个不同增伤, new 语言Key(){ 简体中文="每上场一个不同元素英雄,提高{0}伤害", 繁体中文="每上場一個不同元素英雄,提高{0}傷害", 英文="Each different element ally: +{0} DMG", 日文="異なる元素英雄が1体ごとにダメージ+{0}", 韩文="서로 다른 원소 아군 1명당 피해 +{0}", 泰文="ฮีโร่ธาตุต่างกัน 1 ตัว เพิ่มดาเมจ {0}" } },
        { 符文Type.职业每有一个不同增伤, new 语言Key(){ 简体中文="每上场一个不同职业英雄,提高{0}伤害", 繁体中文="每上場一個不同職業英雄,提高{0}傷害", 英文="Each different class ally: +{0} DMG", 日文="異なる職業英雄が1体ごとにダメージ+{0}", 韩文="서로 다른 직업 아군 1명당 피해 +{0}", 泰文="ฮีโร่ต่างอาชีพ 1 ตัว เพิ่มดาเมจ {0}" } },
        { 符文Type.对怪物的第一次伤害增加, new 语言Key(){ 简体中文="对敌人造成第一次伤害时,提高{0}伤害", 繁体中文="對敵人造成第一次傷害時,提高{0}傷害", 英文="First hit on an enemy: +{0} DMG", 日文="敵への初撃時、ダメージ+{0}", 韩文="적 첫 타격 시 피해 +{0}", 泰文="โจมตีศัตรูครั้งแรก เพิ่มดาเมจ {0}" } },
        { 符文Type.对怪物攻击次数越多越加伤害, new 语言Key(){ 简体中文="对同一敌人每多攻击一次,提高{0}伤害", 繁体中文="對同一敵人每多攻擊一次,提高{0}傷害", 英文="Each extra hit on same enemy: +{0} DMG", 日文="同じ敵への攻撃1回ごとにダメージ+{0}", 韩文="같은 적 추가 타격마다 피해 +{0}", 泰文="โจมตีศัตรูตัวเดิมเพิ่ม 1 ครั้ง เพิ่มดาเมจ {0}" } },
        { 符文Type.加强碎甲效果, new 语言Key(){ 简体中文="提高{0}碎甲效果", 繁体中文="提高{0}碎甲效果", 英文="Armor break effect +{0}", 日文="甲割り効果+{0}", 韩文="방어 감소 효과 +{0}", 泰文="เพิ่มผลทำลายเกราะ {0}" } },
        { 符文Type.碎甲为0时加伤害, new 语言Key(){ 简体中文="敌人防御为0时,提高{0}伤害", 繁体中文="敵人防禦為0時,提高{0}傷害", 英文="When enemy DEF is 0: +{0} DMG", 日文="敵防御0時、ダメージ+{0}", 韩文="적 방어력 0일 때 피해 +{0}", 泰文="เมื่อป้องกันศัตรูเป็น 0 เพิ่มดาเมจ {0}" } },
        { 符文Type.每层火焰灼烧加伤, new 语言Key(){ 简体中文="每层火焰灼烧提高{0}伤害", 繁体中文="每層火焰灼燒提高{0}傷害", 英文="Each burn stack: +{0} DMG", 日文="火傷1層ごとにダメージ+{0}", 韩文="화상 중첩당 피해 +{0}", 泰文="แต่ละชั้นเผาไหม้ เพิ่มดาเมจ {0}" } },
        { 符文Type.每层黑暗印记加伤, new 语言Key(){ 简体中文="每层黑暗印记提高{0}伤害", 繁体中文="每層黑暗印記提高{0}傷害", 英文="Each dark mark stack: +{0} DMG", 日文="闇印1層ごとにダメージ+{0}", 韩文="암흑 표식 중첩당 피해 +{0}", 泰文="แต่ละชั้นตรามืด เพิ่มดาเมจ {0}" } },
        { 符文Type.引爆时造成范围爆炸, new 语言Key(){ 简体中文="黑暗印记引爆时,提高{0}爆炸范围", 繁体中文="黑暗印記引爆時,提高{0}爆炸範圍", 英文="Dark mark detonation: +{0} blast range", 日文="闇印爆発時、爆発範囲+{0}", 韩文="암흑 표식 폭발 시 폭발 범위 +{0}", 泰文="เมื่อตรามืดระเบิด เพิ่มระยะระเบิด {0}" } },
        { 符文Type.雷属性打易电状态加伤害, new 语言Key(){ 简体中文="雷属性攻击易电状态敌人时,提高{0}伤害", 繁体中文="雷屬性攻擊易電狀態敵人時,提高{0}傷害", 英文="Thunder hit on electrified enemy: +{0} DMG", 日文="雷属性で帯電敵を攻撃時、ダメージ+{0}", 韩文="번개로 대전 상태 적 공격 시 피해 +{0}", 泰文="โจมตีศัตรูสถานะไฟฟ้าด้วยสายฟ้า เพิ่มดาเมจ {0}" } },
        { 符文Type.增强易电效果, new 语言Key(){ 简体中文="提高{0}易电效果", 繁体中文="提高{0}易電效果", 英文="Electrified effect +{0}", 日文="帯電効果+{0}", 韩文="대전 효과 +{0}", 泰文="เพิ่มผลสถานะไฟฟ้า {0}" } },
        { 符文Type.取消冰冻每冰冻概率增伤, new 语言Key(){ 简体中文="冰元素每点冰冻概率提高{0}伤害,但无法冰冻", 繁体中文="冰元素每點冰凍概率提高{0}傷害,但無法冰凍", 英文="Ice allies: +{0} DMG per freeze chance, but cannot freeze", 日文="氷元素の凍結確率1ごとにダメージ+{0}、凍結不可", 韩文="빙결 원소 동결 확률당 피해 +{0}, 동결 불가", 泰文="ธาตุน้ำแข็งเพิ่มดาเมจ {0} ต่อโอกาสแช่แข็ง แต่แช่แข็งไม่ได้" } },
        { 符文Type.冰减速效果, new 语言Key(){ 简体中文="提高{0}冰元素减速效果", 繁体中文="提高{0}冰元素減速效果", 英文="Ice slow effect +{0}", 日文="氷元素の減速効果+{0}", 韩文="빙결 원소 감속 효과 +{0}", 泰文="เพิ่มผลชะลอของน้ำแข็ง {0}" } },
        { 符文Type.每有一个异常状态增伤, new 语言Key(){ 简体中文="敌人每有一个异常状态,额外承受{0}伤害", 繁体中文="敵人每有一個異常狀態,額外承受{0}傷害", 英文="Each debuff on enemy: +{0} DMG taken", 日文="敵の異常状態1つごとに被ダメージ+{0}", 韩文="적 이상 상태 1개당 받는 피해 +{0}", 泰文="ศัตรูมีสถานะผิดปกติ 1 อย่าง รับดาเมจเพิ่ม {0}" } },
        { 符文Type.没有异常状态增伤, new 语言Key(){ 简体中文="敌人没有异常状态时,额外承受{0}伤害", 繁体中文="敵人沒有異常狀態時,額外承受{0}傷害", 英文="Enemy with no debuff: +{0} DMG taken", 日文="敵に異常状態がない時、被ダメージ+{0}", 韩文="적에게 이상 상태가 없을 때 받는 피해 +{0}", 泰文="เมื่อศัตรูไม่มีสถานะผิดปกติ รับดาเมจเพิ่ม {0}" } },
        { 符文Type.清除异常状态增伤, new 语言Key(){ 简体中文="敌人每有一个异常状态,额外承受{0}伤害,但会清除敌人异常", 繁体中文="敵人每有一個異常狀態,額外承受{0}傷害,但會清除敵人異常", 英文="Each debuff on enemy: +{0} DMG taken, but clears debuffs", 日文="敵の異常状態1つごとに被ダメージ+{0}、ただし異常を解除", 韩文="적 이상 상태 1개당 받는 피해 +{0}, 단 이상 상태 해제", 泰文="ศัตรูมีสถานะผิดปกติ 1 อย่าง รับดาเมจเพิ่ม {0} แต่ล้างสถานะศัตรู" } },
    };

    /// <summary>取符文效果描述（多语言，去掉数值占位符），供已单独显示数值的界面使用</summary>
    public static string Get多语言符文描述(符文Type 符文Type)
    {
        if (PlayerData.S.当前语言 == 语言Type.简体中文) return Get符文描述(符文Type);
        if (符文效果多语言原文.TryGetValue(符文Type, out var key) && key != null)
        {
            string 文本 = 取多语言符文(key);
            if (!string.IsNullOrEmpty(文本)) return 文本.Replace("{0}", "");
        }
        return Get符文描述(符文Type);
    }

    /// <summary>取符文效果描述（多语言），并把数值以绿色嵌入句中</summary>
    public static string Get多语言符文效果(符文Type 符文Type, float count)
    {
        if (PlayerData.S.当前语言 == 语言Type.简体中文) return Get符文效果(符文Type, count);
        // 神通能量为固定数值，其余词条均按百分比显示
        string 数值 = 符文Type == global::符文Type.击杀怪物获得神通能量
            ? count.ToString("F2")
            : count.ToString("F1") + "%";
        string 文本 = null;
        if (符文效果多语言原文.TryGetValue(符文Type, out var key) && key != null)
            文本 = 取多语言符文(key);
        if (string.IsNullOrEmpty(文本))
            文本 = 符文效果Dic.TryGetValue(符文Type, out var 原文) ? 原文 : "";
        return string.Format(文本, "<color=#40564C>" + 数值 + "</color>");
    }

    public static string Get符文效果(符文Type 符文Type, float count)
    {
        // 神通能量为固定数值，其余词条均按百分比显示
        string 数值 = 符文Type == global::符文Type.击杀怪物获得神通能量
            ? count.ToString("F2")
            : count.ToString("F1") + "%";
        // 这里必须用带 {0} 的原文，不能用已去掉占位符的 Get符文描述
        string 模板 = 符文效果Dic.TryGetValue(符文Type, out var 原文) ? 原文 : "";
        if (string.IsNullOrEmpty(模板) || !模板.Contains("{0}"))
            return 模板;
        return string.Format(模板, "<color=#40564C>" + 数值 + "</color>");
    }

    /// <summary>取符文的纯文字描述（去掉数值占位符），供已单独显示数值的界面使用</summary>
    public static string Get符文描述(符文Type 符文Type)
    {
        return 符文效果Dic.TryGetValue(符文Type, out string 文本) ? 文本.Replace("{0}", "") : "";
    }
    public static Dictionary<符文Type, string> 符文效果Dic = new Dictionary<符文Type, string>()
    {
        { 符文Type.击杀怪物获得神通能量, "击杀敌人额外获得{0}神通能量" },
        { 符文Type.击杀怪物减少神通冷却, "击杀敌人额外减少{0}神通冷却" },
        { 符文Type.技能伤害减少神通伤害增加, "技能伤害减少50%,但增加{0}神通伤害" },
        { 符文Type.技能伤害增加不能释放神通, "增加{0}技能伤害,但无法释放神通" },
        { 符文Type.辅助印记增伤, "每辅助一次英雄添加圣灵印记,每层圣灵印记提高{0}伤害" },

        { 符文Type.献祭自身加强相邻英雄, "献祭自身,为相邻英雄提高{0}属性" },
        { 符文Type.火同气连枝, "每上场一个火元素英雄,提高{0}火焰伤害" },
        { 符文Type.冰同气连枝, "每上场一个冰元素英雄,提高{0}冰霜伤害" },
        { 符文Type.黑暗同气连枝, "每上场一个黑暗元素英雄,提高{0}黑暗伤害" },
        { 符文Type.雷电同气连枝, "每上场一个雷电元素英雄,提高{0}雷电伤害" },
        { 符文Type.物理同气连枝, "每上场一个物理英雄,提高{0}物理伤害" },
        { 符文Type.战士同气连枝, "每上场一个战士英雄,提高{0}战士伤害" },
        { 符文Type.射手同气连枝, "每上场一个射手英雄,提高{0}射手伤害" },
        { 符文Type.控制同气连枝, "每上场一个控制英雄,提高{0}控制伤害" },
        { 符文Type.法师同气连枝, "每上场一个法师英雄,提高{0}法师伤害" },
        { 符文Type.辅助同气连枝, "每上场一个辅助英雄,提高{0}所有伤害" },

        { 符文Type.元素每有一个不同增伤, "每上场一个不同元素英雄,提高{0}伤害" },
        { 符文Type.职业每有一个不同增伤, "每上场一个不同职业英雄,提高{0}伤害" },

        { 符文Type.对怪物的第一次伤害增加, "对敌人造成第一次伤害时,提高{0}伤害" },
        { 符文Type.对怪物攻击次数越多越加伤害, "对同一敌人每多攻击一次,提高{0}伤害" },
        { 符文Type.加强碎甲效果, "提高{0}碎甲效果" },
        { 符文Type.碎甲为0时加伤害, "敌人防御为0时,提高{0}伤害" },

        { 符文Type.每层火焰灼烧加伤, "每层火焰灼烧提高{0}伤害" },

        { 符文Type.每层黑暗印记加伤, "每层黑暗印记提高{0}伤害" },
        { 符文Type.引爆时造成范围爆炸, "黑暗印记引爆时,提高{0}爆炸范围" },

        { 符文Type.雷属性打易电状态加伤害, "雷属性攻击易电状态敌人时,提高{0}伤害" },
        { 符文Type.增强易电效果, "提高{0}易电效果" },

        { 符文Type.取消冰冻每冰冻概率增伤, "冰元素每点冰冻概率提高{0}伤害,但无法冰冻" },
        { 符文Type.冰减速效果, "提高{0}冰元素减速效果" },

        { 符文Type.每有一个异常状态增伤, "敌人每有一个异常状态,额外承受{0}伤害" },
        { 符文Type.没有异常状态增伤, "敌人没有异常状态时,额外承受{0}伤害" },
        { 符文Type.清除异常状态增伤, "敌人每有一个异常状态,额外承受{0}伤害,但会清除敌人异常" },
    };

    // List索引 = (int)QualityType - 1，即 黄(0) 玄(1) 地(2) 天(3) 宇(4) 宙(5) 洪(6) 荒(7)
    public static Dictionary<符文Type, List<minmax>> 符文配置Dic = new Dictionary<符文Type, List<minmax>>()
    {
        {
            符文Type.击杀怪物获得神通能量, new List<minmax>()
            {
                new minmax() { min = 0.11f, max = 0.16f }, new minmax() { min = 0.13f, max = 0.2f },
                new minmax() { min = 0.16f, max = 0.24f }, new minmax() { min = 0.2f, max = 0.29f },
                new minmax() { min = 0.24f, max = 0.36f }, new minmax() { min = 0.4f, max = 0.6f },
                new minmax() { min = 0.64f, max = 0.96f }, new minmax() { min = 1.2f, max = 1.8f }
            }
        },
        {
            符文Type.击杀怪物减少神通冷却, new List<minmax>()
            {
                new minmax() { min = 0.53f, max = 0.8f }, new minmax() { min = 0.65f, max = 0.98f },
                new minmax() { min = 0.8f, max = 1.2f }, new minmax() { min = 0.98f, max = 1.47f },
                new minmax() { min = 1.2f, max = 1.8f }, new minmax() { min = 1.6f, max = 2.4f },
                new minmax() { min = 2.4f, max = 3.6f }, new minmax() { min = 4f, max = 6f }
            }
        },
        {
            符文Type.技能伤害减少神通伤害增加, new List<minmax>()
            {
                new minmax() { min = 50f, max = 80f }, new minmax() { min = 80f, max = 150f },
                new minmax() { min = 200f, max = 400f }, new minmax() { min = 400f, max = 800f },
                new minmax() { min = 1000f, max = 2000f }, new minmax() { min = 2000f, max = 5000f },
                new minmax() { min = 8000f, max = 20000f }, new minmax() { min = 40000f, max = 100000f }
            }
        },
        {
            符文Type.技能伤害增加不能释放神通, new List<minmax>()
            {
                new minmax() { min = 50f, max = 80f }, new minmax() { min = 80f, max = 150f },
                new minmax() { min = 200f, max = 400f }, new minmax() { min = 400f, max = 800f },
                new minmax() { min = 1000f, max = 2000f }, new minmax() { min = 2000f, max = 5000f },
                new minmax() { min = 8000f, max = 20000f }, new minmax() { min = 40000f, max = 100000f }
            }
        },

        {
            符文Type.献祭自身加强相邻英雄, new List<minmax>()
            {
                new minmax() { min = 50f, max = 80f }, new minmax() { min = 80f, max = 150f },
                new minmax() { min = 200f, max = 400f }, new minmax() { min = 400f, max = 800f },
                new minmax() { min = 1000f, max = 2000f }, new minmax() { min = 2000f, max = 5000f },
                new minmax() { min = 8000f, max = 20000f }, new minmax() { min = 40000f, max = 100000f }
            }
        },
        {
            符文Type.火同气连枝, new List<minmax>()
            {
                new minmax() { min = 50f, max = 80f }, new minmax() { min = 80f, max = 150f },
                new minmax() { min = 200f, max = 400f }, new minmax() { min = 400f, max = 800f },
                new minmax() { min = 1000f, max = 2000f }, new minmax() { min = 2000f, max = 5000f },
                new minmax() { min = 8000f, max = 20000f }, new minmax() { min = 40000f, max = 100000f }
            }
        },
        {
            符文Type.冰同气连枝, new List<minmax>()
            {
                new minmax() { min = 50f, max = 80f }, new minmax() { min = 80f, max = 150f },
                new minmax() { min = 200f, max = 400f }, new minmax() { min = 400f, max = 800f },
                new minmax() { min = 1000f, max = 2000f }, new minmax() { min = 2000f, max = 5000f },
                new minmax() { min = 8000f, max = 20000f }, new minmax() { min = 40000f, max = 100000f }
            }
        },
        {
            符文Type.黑暗同气连枝, new List<minmax>()
            {
                new minmax() { min = 50f, max = 80f }, new minmax() { min = 80f, max = 150f },
                new minmax() { min = 200f, max = 400f }, new minmax() { min = 400f, max = 800f },
                new minmax() { min = 1000f, max = 2000f }, new minmax() { min = 2000f, max = 5000f },
                new minmax() { min = 8000f, max = 20000f }, new minmax() { min = 40000f, max = 100000f }
            }
        },
        {
            符文Type.雷电同气连枝, new List<minmax>()
            {
                new minmax() { min = 50f, max = 80f }, new minmax() { min = 80f, max = 150f },
                new minmax() { min = 200f, max = 400f }, new minmax() { min = 400f, max = 800f },
                new minmax() { min = 1000f, max = 2000f }, new minmax() { min = 2000f, max = 5000f },
                new minmax() { min = 8000f, max = 20000f }, new minmax() { min = 40000f, max = 100000f }
            }
        },
        {
            符文Type.物理同气连枝, new List<minmax>()
            {
                new minmax() { min = 50f, max = 80f }, new minmax() { min = 80f, max = 150f },
                new minmax() { min = 200f, max = 400f }, new minmax() { min = 400f, max = 800f },
                new minmax() { min = 1000f, max = 2000f }, new minmax() { min = 2000f, max = 5000f },
                new minmax() { min = 8000f, max = 20000f }, new minmax() { min = 40000f, max = 100000f }
            }
        },
        {
            符文Type.战士同气连枝, new List<minmax>()
            {
                new minmax() { min = 50f, max = 80f }, new minmax() { min = 80f, max = 150f },
                new minmax() { min = 200f, max = 400f }, new minmax() { min = 400f, max = 800f },
                new minmax() { min = 1000f, max = 2000f }, new minmax() { min = 2000f, max = 5000f },
                new minmax() { min = 8000f, max = 20000f }, new minmax() { min = 40000f, max = 100000f }
            }
        },
        {
            符文Type.射手同气连枝, new List<minmax>()
            {
                new minmax() { min = 50f, max = 80f }, new minmax() { min = 80f, max = 150f },
                new minmax() { min = 200f, max = 400f }, new minmax() { min = 400f, max = 800f },
                new minmax() { min = 1000f, max = 2000f }, new minmax() { min = 2000f, max = 5000f },
                new minmax() { min = 8000f, max = 20000f }, new minmax() { min = 40000f, max = 100000f }
            }
        },
        {
            符文Type.控制同气连枝, new List<minmax>()
            {
                new minmax() { min = 50f, max = 80f }, new minmax() { min = 80f, max = 150f },
                new minmax() { min = 200f, max = 400f }, new minmax() { min = 400f, max = 800f },
                new minmax() { min = 1000f, max = 2000f }, new minmax() { min = 2000f, max = 5000f },
                new minmax() { min = 8000f, max = 20000f }, new minmax() { min = 40000f, max = 100000f }
            }
        },
        {
            符文Type.法师同气连枝, new List<minmax>()
            {
                new minmax() { min = 50f, max = 80f }, new minmax() { min = 80f, max = 150f },
                new minmax() { min = 200f, max = 400f }, new minmax() { min = 400f, max = 800f },
                new minmax() { min = 1000f, max = 2000f }, new minmax() { min = 2000f, max = 5000f },
                new minmax() { min = 8000f, max = 20000f }, new minmax() { min = 40000f, max = 100000f }
            }
        },
        {
            符文Type.辅助同气连枝, new List<minmax>()
            {
                new minmax() { min = 50f, max = 80f }, new minmax() { min = 80f, max = 150f },
                new minmax() { min = 200f, max = 400f }, new minmax() { min = 400f, max = 800f },
                new minmax() { min = 1000f, max = 2000f }, new minmax() { min = 2000f, max = 5000f },
                new minmax() { min = 8000f, max = 20000f }, new minmax() { min = 40000f, max = 100000f }
            }
        },
        {
            符文Type.辅助印记增伤, new List<minmax>()
            {
                new minmax() { min = 10f, max = 20f }, new minmax() { min = 20f, max = 40f },
                new minmax() { min = 40f, max = 100f }, new minmax() { min = 100f, max = 200f },
                new minmax() { min = 200f, max = 400f }, new minmax() { min = 400f, max = 800f },
                new minmax() { min = 1000f, max = 2000f }, new minmax() { min = 5000f, max = 10000f }
            }
        },

        {
            符文Type.元素每有一个不同增伤, new List<minmax>()
            {
                new minmax() { min = 50f, max = 80f }, new minmax() { min = 80f, max = 150f },
                new minmax() { min = 200f, max = 400f }, new minmax() { min = 400f, max = 800f },
                new minmax() { min = 1000f, max = 2000f }, new minmax() { min = 2000f, max = 5000f },
                new minmax() { min = 8000f, max = 20000f }, new minmax() { min = 40000f, max = 100000f }
            }
        },
        {
            符文Type.职业每有一个不同增伤, new List<minmax>()
            {
                new minmax() { min = 50f, max = 80f }, new minmax() { min = 80f, max = 150f },
                new minmax() { min = 200f, max = 400f }, new minmax() { min = 400f, max = 800f },
                new minmax() { min = 1000f, max = 2000f }, new minmax() { min = 2000f, max = 5000f },
                new minmax() { min = 8000f, max = 20000f }, new minmax() { min = 40000f, max = 100000f }
            }
        },

        {
            符文Type.对怪物的第一次伤害增加, new List<minmax>()
            {
                new minmax() { min = 50f, max = 80f }, new minmax() { min = 80f, max = 150f },
                new minmax() { min = 200f, max = 400f }, new minmax() { min = 400f, max = 800f },
                new minmax() { min = 1000f, max = 2000f }, new minmax() { min = 2000f, max = 5000f },
                new minmax() { min = 8000f, max = 20000f }, new minmax() { min = 40000f, max = 100000f }
            }
        },
        {
            符文Type.对怪物攻击次数越多越加伤害, new List<minmax>()
            {
                new minmax() { min = 10f, max = 20f }, new minmax() { min = 20f, max = 40f },
                new minmax() { min = 40f, max = 100f }, new minmax() { min = 100f, max = 200f },
                new minmax() { min = 200f, max = 400f }, new minmax() { min = 400f, max = 800f },
                new minmax() { min = 1000f, max = 2000f }, new minmax() { min = 5000f, max = 10000f }
            }
        },
        {
            符文Type.加强碎甲效果, new List<minmax>()
            {
                new minmax() { min = 11f, max = 16f }, new minmax() { min = 13f, max = 20f },
                new minmax() { min = 16f, max = 24f }, new minmax() { min = 20f, max = 29f },
                new minmax() { min = 24f, max = 36f }, new minmax() { min = 40f, max = 60f },
                new minmax() { min = 64f, max = 96f }, new minmax() { min = 120f, max = 180f }
            }
        },
        {
            符文Type.碎甲为0时加伤害, new List<minmax>()
            {
                new minmax() { min = 50f, max = 80f }, new minmax() { min = 80f, max = 150f },
                new minmax() { min = 200f, max = 400f }, new minmax() { min = 400f, max = 800f },
                new minmax() { min = 1000f, max = 2000f }, new minmax() { min = 2000f, max = 5000f },
                new minmax() { min = 8000f, max = 20000f }, new minmax() { min = 40000f, max = 100000f }
            }
        },

        {
            符文Type.每层火焰灼烧加伤, new List<minmax>()
            {
                new minmax() { min = 50f, max = 80f }, new minmax() { min = 80f, max = 150f },
                new minmax() { min = 200f, max = 400f }, new minmax() { min = 400f, max = 800f },
                new minmax() { min = 1000f, max = 2000f }, new minmax() { min = 2000f, max = 5000f },
                new minmax() { min = 8000f, max = 20000f }, new minmax() { min = 40000f, max = 100000f }
            }
        },

        {
            符文Type.每层黑暗印记加伤, new List<minmax>()
            {
                new minmax() { min = 50f, max = 80f }, new minmax() { min = 80f, max = 150f },
                new minmax() { min = 200f, max = 400f }, new minmax() { min = 400f, max = 800f },
                new minmax() { min = 1000f, max = 2000f }, new minmax() { min = 2000f, max = 5000f },
                new minmax() { min = 8000f, max = 20000f }, new minmax() { min = 40000f, max = 100000f }
            }
        },
        {
            符文Type.引爆时造成范围爆炸, new List<minmax>()
            {
                new minmax() { min = 50f, max = 80f }, new minmax() { min = 80f, max = 150f },
                new minmax() { min = 200f, max = 400f }, new minmax() { min = 400f, max = 800f },
                new minmax() { min = 1000f, max = 2000f }, new minmax() { min = 2000f, max = 5000f },
                new minmax() { min = 8000f, max = 20000f }, new minmax() { min = 40000f, max = 100000f }
            }
        },

        {
            符文Type.雷属性打易电状态加伤害, new List<minmax>()
            {
                new minmax() { min = 50f, max = 80f }, new minmax() { min = 80f, max = 150f },
                new minmax() { min = 200f, max = 400f }, new minmax() { min = 400f, max = 800f },
                new minmax() { min = 1000f, max = 2000f }, new minmax() { min = 2000f, max = 5000f },
                new minmax() { min = 8000f, max = 20000f }, new minmax() { min = 40000f, max = 100000f }
            }
        },
        {
            符文Type.增强易电效果, new List<minmax>()
            {
                new minmax() { min = 20f, max = 33f }, new minmax() { min = 24f, max = 41f },
                new minmax() { min = 30f, max = 50f }, new minmax() { min = 37f, max = 61f },
                new minmax() { min = 50f, max = 100f }, new minmax() { min = 100f, max = 200f },
                new minmax() { min = 200f, max = 400f }, new minmax() { min = 400f, max = 1000f }
            }
        },

        {
            符文Type.取消冰冻每冰冻概率增伤, new List<minmax>()
            {
                new minmax() { min = 50f, max = 80f }, new minmax() { min = 80f, max = 150f },
                new minmax() { min = 200f, max = 400f }, new minmax() { min = 400f, max = 800f },
                new minmax() { min = 1000f, max = 2000f }, new minmax() { min = 2000f, max = 5000f },
                new minmax() { min = 8000f, max = 20000f }, new minmax() { min = 40000f, max = 100000f }
            }
        },
        {
            符文Type.冰减速效果, new List<minmax>()
            {
                new minmax() { min = 5f, max = 8f }, new minmax() { min = 7f, max = 10f },
                new minmax() { min = 8f, max = 12f }, new minmax() { min = 10f, max = 15f },
                new minmax() { min = 12f, max = 20f }, new minmax() { min = 20f, max = 30f },
                new minmax() { min = 30f, max = 50f }, new minmax() { min = 50f, max = 100f }
            }
        },

        {
            符文Type.每有一个异常状态增伤, new List<minmax>()
            {
                new minmax() { min = 50f, max = 80f }, new minmax() { min = 80f, max = 150f },
                new minmax() { min = 200f, max = 400f }, new minmax() { min = 400f, max = 800f },
                new minmax() { min = 1000f, max = 2000f }, new minmax() { min = 2000f, max = 5000f },
                new minmax() { min = 8000f, max = 20000f }, new minmax() { min = 40000f, max = 100000f }
            }
        },
        {
            符文Type.没有异常状态增伤, new List<minmax>()
            {
                new minmax() { min = 50f, max = 80f }, new minmax() { min = 80f, max = 150f },
                new minmax() { min = 200f, max = 400f }, new minmax() { min = 400f, max = 800f },
                new minmax() { min = 1000f, max = 2000f }, new minmax() { min = 2000f, max = 5000f },
                new minmax() { min = 8000f, max = 20000f }, new minmax() { min = 40000f, max = 100000f }
            }
        },
        {
            符文Type.清除异常状态增伤, new List<minmax>()
            {
                new minmax() { min = 50f, max = 80f }, new minmax() { min = 80f, max = 150f },
                new minmax() { min = 200f, max = 400f }, new minmax() { min = 400f, max = 800f },
                new minmax() { min = 1000f, max = 2000f }, new minmax() { min = 2000f, max = 5000f },
                new minmax() { min = 8000f, max = 20000f }, new minmax() { min = 40000f, max = 100000f }
            }
        },
    };
}
