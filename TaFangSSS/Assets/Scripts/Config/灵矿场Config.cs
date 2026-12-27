using System.Collections.Generic;
using Config;
using UnityEngine;

public enum 矿工类型
{
    None,
    全脉矿工,
    多宝矿工,//挖宝箱快
    守脉矿工,//固定收益
    疾行矿工,//挖掘速度
    秀灵矿工,//成长速度
}

public enum 矿工装备Type
{
    None,
    稿子,
    衣服,
    护手,
    罗盘,
}

public enum 宝箱品质
{
    普通,
    卓越,
    至尊,
}
public enum 矿工词条类型
{
    None,
    百分比加挖掘速度,
    百分比加固定收益,
    百分比加挖宝速度,
    百分比加成长速度,
}

public class 宝物属性
{
    public float 加挖掘速度;
    public float 加固定收益;
    public float 加挖宝速度;
    public float 加成长速度;
    
    public float 加秀灵矿工成长速度;
    public float 加多宝矿工挖宝时间;
    public float 加守脉矿工固定收益;
    public float 加疾行矿工挖掘速度;
    
    public float 挖宝概率两个白;
    public float 灵矿价格上涨;
    public float 装备效果;
    public float 刷新价格降低;
    public float 装备分解增多;
    public float 解雇增多;
    public float 招募价格;
    public float 等级效果;
    public float 升星效果;
}
public enum 宝物Type
{
    None,
    加挖掘速度,
    加固定收益,
    加挖宝速度,
    加成长速度,
    
    加秀灵矿工成长速度,
    加多宝矿工挖宝时间,
    加守脉矿工固定收益,
    加疾行矿工挖掘速度,
    
    挖宝概率两个白,
    灵矿价格上涨,
    装备效果,
    刷新价格降低,
    装备分解增多,
    解雇增多,
    
    招募价格,
    等级效果,
    升星效果,
}
public enum 土层Type
{
    None,
    黑土浅层,
    岩石矿层,
    赤铜矿层,
    玄铁深层,
    金玉灵层,
    紫晶幻层,
    地火熔层,
    深渊暗层,
    归墟混元层,
    太初本源层,
    无量空处层,
}

public class 矿工人数上限配置
{
    public int 人数;
    public float 升级灵魂;
}
public class 宝物佩戴上限配置
{
    public int 个数;
    public float 升级灵魂;
}

public class 矿工招募概率配置
{
    public List<float> 招募概率 = new List<float>();
    public float 升级灵魂;
}

public class 矿工阶数上限配置
{
    public int 阶数;
    public float 升级灵魂;
}

public class 宝箱品质概率配置
{
    public List<float> 宝箱概率 = new List<float>();
    public float 升级灵魂;
}

public class 四维属性
 {
     public float 挖掘速度;
     public float 固定收益;
     public float 挖宝时间;
     public float 成长速度;
 }

public class 矿工
{
    public QualityType QualityType;
    public string name;
    public 矿工类型 矿工类型;
    public int 阶数;
    public 四维属性 基础四维=new 四维属性();
    public List<矿工词条类型> 词条列表 = new List<矿工词条类型>();
    public int 等级;
    public float 经验;
    public int 星级;
    public bool 已被招募;
    public 矿工装备 罗盘=null;
    public 矿工装备 稿子=null;
    public 矿工装备 护手=null;
    public 矿工装备 衣服=null;
    public float 当前挖宝时间 = 0;
}

public class 矿工装备
{
    public 矿工装备Type 矿工装备Type;
    public 四维属性 基础四维;
    public int 阶数;
    public QualityType QualityType;
    public bool 挖掘速度无暇;
    public bool 固定收益无暇;
    public bool 挖宝时间无暇;
    public bool 成长速度无暇;
    public bool 挖掘速度洗练锁;
    public bool 固定收益洗练锁;
    public bool 挖宝时间洗练锁;
    public bool 成长速度洗练锁;
    public bool 锁;
    public 矿工 矿工 = null;
}

public class 灵矿配置
{
    public int 阶数;
    public string 名称;
    public string 介绍;
    public float 价格;
}

public class 宝物
{
    public 宝物Type 宝物Type;
    public QualityType QualityType;
}

public enum 宝箱物品Type
{
    None,
    灵矿,
    装备,
    宝物,
}
public class 灵矿场Config
{
    public static Dictionary<int, int> 矿工最大星级 = new Dictionary<int, int>()
    {
        { 1, 5 },
        { 2, 10 },
        { 3, 15 },
        { 4, 20 },
        { 5, 25 },
        { 6, 30 },
        { 7, 35 },
        { 8, 40 },
        { 9, 45 },
        { 10, 99999999 },
    };
    public static List<minmax> 矿工位置 = new List<minmax>()
    {
        new minmax() { min = 0, max = 0 },
        new minmax() { min = 300, max = 0 },
        new minmax() { min = -300, max = 0 },
        new minmax() { min = 600, max = 0 },
        new minmax() { min = -600, max = 0 },
        new minmax() { min = 880, max = 0 },
        new minmax() { min = -880, max = 0 },
        new minmax() { min = 0, max = 0 },
        new minmax() { min = 0, max = 0 },
        new minmax() { min = 0, max = 0 },
        new minmax() { min = 0, max = 0 },
        new minmax() { min = 0, max = 0 },
        new minmax() { min = 0, max = 0 },
        new minmax() { min = 0, max = 0 },
        new minmax() { min = 0, max = 0 },
        new minmax() { min = 0, max = 0 },
        new minmax() { min = 0, max = 0 },
        new minmax() { min = 0, max = 0 },
        new minmax() { min = 0, max = 0 },
        new minmax() { min = 0, max = 0 },
    };
    /// <summary>宝箱品质名：按当前语言返回，简中与原枚举名一致。</summary>
    public static string Get多语言宝箱品质(宝箱品质 品质)
    {
        switch (品质)
        {
            case 宝箱品质.普通: return 取多语言(宝箱品质名_普通);
            case 宝箱品质.卓越: return 取多语言(宝箱品质名_卓越);
            case 宝箱品质.至尊: return 取多语言(宝箱品质名_至尊);
            default: return 品质.ToString();
        }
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

    private static readonly 语言Key 宝箱品质名_普通 = new 语言Key(){ 简体中文="普通", 繁体中文="普通", 英文="Common", 日文="普通", 韩文="일반", 泰文="ธรรมดา" };
    private static readonly 语言Key 宝箱品质名_卓越 = new 语言Key(){ 简体中文="卓越", 繁体中文="卓越", 英文="Superior", 日文="卓越", 韩文="탁월", 泰文="เลิศ" };
    private static readonly 语言Key 宝箱品质名_至尊 = new 语言Key(){ 简体中文="至尊", 繁体中文="至尊", 英文="Supreme", 日文="至尊", 韩文="지존", 泰文="สูงสุด" };

    private static readonly Dictionary<矿工词条类型, 语言Key> 矿工词条效果模板 = new Dictionary<矿工词条类型, 语言Key>()
    {
        { 矿工词条类型.百分比加挖掘速度, new 语言Key(){ 简体中文="挖掘速度+{0}%", 繁体中文="挖掘速度+{0}%", 英文="Mining speed +{0}%", 日文="採掘速度+{0}%", 韩文="채굴 속도 +{0}%", 泰文="ความเร็วขุด +{0}%" } },
        { 矿工词条类型.百分比加固定收益, new 语言Key(){ 简体中文="固定收益+{0}%", 繁体中文="固定收益+{0}%", 英文="Fixed income +{0}%", 日文="固定収益+{0}%", 韩文="고정 수익 +{0}%", 泰文="รายได้คงที่ +{0}%" } },
        { 矿工词条类型.百分比加挖宝速度, new 语言Key(){ 简体中文="挖宝速度+{0}%", 繁体中文="挖寶速度+{0}%", 英文="Treasure-digging speed +{0}%", 日文="宝探し速度+{0}%", 韩文="보물 탐색 속도 +{0}%", 泰文="ความเร็วขุดสมบัติ +{0}%" } },
        { 矿工词条类型.百分比加成长速度, new 语言Key(){ 简体中文="成长速度+{0}%", 繁体中文="成長速度+{0}%", 英文="Growth speed +{0}%", 日文="成長速度+{0}%", 韩文="성장 속도 +{0}%", 泰文="ความเร็วเติบโต +{0}%" } },
    };

    public static string Get矿工词条效果(矿工词条类型 矿工词条类型, QualityType qualityType)
    {
        if (矿工词条类型 == 矿工词条类型.None) return string.Empty;
        if (!矿工词条效果模板.TryGetValue(矿工词条类型, out var 模板)) return string.Empty;

        string 数值 = Get矿工词条属性(矿工词条类型, qualityType).ToString("0");
        return string.Format(取多语言(模板), 数值);
    }

    private static readonly Dictionary<宝物Type, 语言Key> 宝物名多语言原文 = new Dictionary<宝物Type, 语言Key>()
    {
        { 宝物Type.None, new 语言Key(){ 简体中文="无", 繁体中文="無", 英文="None", 日文="なし", 韩文="없음", 泰文="ไม่มี" } },
        { 宝物Type.加挖掘速度, new 语言Key(){ 简体中文="穿山印", 繁体中文="穿山印", 英文="Mountain-Piercing Seal", 日文="穿山印", 韩文="천산인", 泰文="ตราทะลุภูเขา" } },
        { 宝物Type.加固定收益, new 语言Key(){ 简体中文="聚宝盆", 繁体中文="聚寶盆", 英文="Treasure Basin", 日文="聚宝盆", 韩文="취보분", 泰文="อ่างรวมสมบัติ" } },
        { 宝物Type.加挖宝速度, new 语言Key(){ 简体中文="寻龙镜", 繁体中文="尋龍鏡", 英文="Dragon-Seeking Mirror", 日文="尋龍鏡", 韩文="심룡경", 泰文="กระจกเสาะมังกร" } },
        { 宝物Type.加成长速度, new 语言Key(){ 简体中文="悟道珠", 繁体中文="悟道珠", 英文="Enlightenment Pearl", 日文="悟道珠", 韩文="오도주", 泰文="ลูกปัดหยั่งเต๋า" } },
        { 宝物Type.加秀灵矿工成长速度, new 语言Key(){ 简体中文="秀灵露", 繁体中文="秀靈露", 英文="Elegant Spirit Dew", 日文="秀霊露", 韩文="수령로", 泰文="น้ำค้างวิญญาณงาม" } },
        { 宝物Type.加多宝矿工挖宝时间, new 语言Key(){ 简体中文="多宝塔", 繁体中文="多寶塔", 英文="Treasure Tower", 日文="多宝塔", 韩文="다보탑", 泰文="เจดีย์สมบัติ" } },
        { 宝物Type.加守脉矿工固定收益, new 语言Key(){ 简体中文="守脉符", 繁体中文="守脈符", 英文="Vein-Guarding Talisman", 日文="守脈符", 韩文="수맥부", 泰文="ยันต์พิทักษ์เส้นแร่" } },
        { 宝物Type.加疾行矿工挖掘速度, new 语言Key(){ 简体中文="疾行靴", 繁体中文="疾行靴", 英文="Swift Boots", 日文="疾行靴", 韩文="질행화", 泰文="รองเท้าเร็ว" } },
        { 宝物Type.挖宝概率两个白, new 语言Key(){ 简体中文="双宝璧", 繁体中文="雙寶璧", 英文="Twin Treasure Jade", 日文="双宝璧", 韩文="쌍보벽", 泰文="หยกสมบัติคู่" } },
        { 宝物Type.灵矿价格上涨, new 语言Key(){ 简体中文="点金石", 繁体中文="點金石", 英文="Philosopher's Stone", 日文="点金石", 韩文="점금석", 泰文="หินทองคำ" } },
        { 宝物Type.装备效果, new 语言Key(){ 简体中文="铸灵鼎", 繁体中文="鑄靈鼎", 英文="Spirit-Forging Cauldron", 日文="鋳霊鼎", 韩文="주령정", 泰文="กระทะหล่อวิญญาณ" } },
        { 宝物Type.刷新价格降低, new 语言Key(){ 简体中文="省元符", 繁体中文="省元符", 英文="Yuan-Saving Talisman", 日文="省元符", 韩文="성원부", 泰文="ยันต์ประหยัดหยวน" } },
        { 宝物Type.装备分解增多, new 语言Key(){ 简体中文="归元炉", 繁体中文="歸元爐", 英文="Origin-Returning Furnace", 日文="帰元炉", 韩文="귀원로", 泰文="เตาหลอมคืนต้นกำเนิด" } },
        { 宝物Type.解雇增多, new 语言Key(){ 简体中文="散灵符", 繁体中文="散靈符", 英文="Spirit-Dispersing Talisman", 日文="散霊符", 韩文="산령부", 泰文="ยันต์สลายวิญญาณ" } },
        { 宝物Type.招募价格, new 语言Key(){ 简体中文="聚贤令", 繁体中文="聚賢令", 英文="Talent-Gathering Token", 日文="聚賢令", 韩文="취현령", 泰文="ป้ายรวมผู้ทรงคุณ" } },
        { 宝物Type.等级效果, new 语言Key(){ 简体中文="登天阶", 繁体中文="登天階", 英文="Heaven-Climbing Steps", 日文="登天階", 韩文="등천계", 泰文="บันไดขึ้นฟ้า" } },
        { 宝物Type.升星效果, new 语言Key(){ 简体中文="星辰砂", 繁体中文="星辰砂", 英文="Star Sand", 日文="星辰砂", 韩文="성신사", 泰文="ทรายดวงดาว" } },
    };

    private static readonly Dictionary<语言Type, Dictionary<宝物Type, string>> 多语言宝物名缓存
        = new Dictionary<语言Type, Dictionary<宝物Type, string>>();

    /// <summary>宝物名：按当前语言即时返回；简中直接返回原表，其他语言构建后缓存。</summary>
    public static Dictionary<宝物Type, string> 多语言宝物名
    {
        get
        {
            var lang = PlayerData.S.当前语言;
            if (lang == 语言Type.简体中文) return 宝物名;
            if (!多语言宝物名缓存.TryGetValue(lang, out var dict))
            {
                dict = new Dictionary<宝物Type, string>();
                foreach (var kv in 宝物名)
                    dict[kv.Key] = 宝物名多语言原文.TryGetValue(kv.Key, out var key) ? 取多语言(key) : kv.Value;
                多语言宝物名缓存[lang] = dict;
            }
            return dict;
        }
    }
    public static Dictionary<宝物Type, string> 宝物名 = new Dictionary<宝物Type, string>()
    {
        { 宝物Type.None, "无" },
        { 宝物Type.加挖掘速度, "穿山印" },
        { 宝物Type.加固定收益, "聚宝盆" },
        { 宝物Type.加挖宝速度, "寻龙镜" },
        { 宝物Type.加成长速度, "悟道珠" },

        { 宝物Type.加秀灵矿工成长速度, "秀灵露" },
        { 宝物Type.加多宝矿工挖宝时间, "多宝塔" },
        { 宝物Type.加守脉矿工固定收益, "守脉符" },
        { 宝物Type.加疾行矿工挖掘速度, "疾行靴" },

        { 宝物Type.挖宝概率两个白, "双宝璧" },
        { 宝物Type.灵矿价格上涨, "点金石" },
        { 宝物Type.装备效果, "铸灵鼎" },
        { 宝物Type.刷新价格降低, "省元符" },
        { 宝物Type.装备分解增多, "归元炉" },
        { 宝物Type.解雇增多, "散灵符" },

        { 宝物Type.招募价格, "聚贤令" },
        { 宝物Type.等级效果, "登天阶" },
        { 宝物Type.升星效果, "星辰砂" },
    };
    private static readonly Dictionary<宝物Type, 语言Key> 宝物效果名多语言原文 = new Dictionary<宝物Type, 语言Key>()
    {
        { 宝物Type.None, new 语言Key(){ 简体中文="无", 繁体中文="無", 英文="None", 日文="なし", 韩文="없음", 泰文="ไม่มี" } },
        { 宝物Type.加挖掘速度, new 语言Key(){ 简体中文="破石穿山", 繁体中文="破石穿山", 英文="Rock Break", 日文="破石穿山", 韩文="파석천산", 泰文="ทะลุหิน" } },
        { 宝物Type.加固定收益, new 语言Key(){ 简体中文="坐享灵脉", 繁体中文="坐享靈脈", 英文="Vein Yield", 日文="坐享霊脈", 韩文="좌향영맥", 泰文="รับแร่" } },
        { 宝物Type.加挖宝速度, new 语言Key(){ 简体中文="寻龙探宝", 繁体中文="尋龍探寶", 英文="Seek Treasure", 日文="尋龍探宝", 韩文="심룡탐보", 泰文="หาสมบัติ" } },
        { 宝物Type.加成长速度, new 语言Key(){ 简体中文="悟道通玄", 繁体中文="悟道通玄", 英文="Dao Insight", 日文="悟道通玄", 韩文="오도통현", 泰文="หยั่งเต๋า" } },
        { 宝物Type.加秀灵矿工成长速度, new 语言Key(){ 简体中文="毓秀钟灵", 繁体中文="毓秀鍾靈", 英文="Spirit Grace", 日文="毓秀鍾霊", 韩文="육수종령", 泰文="งามวิญญาณ" } },
        { 宝物Type.加多宝矿工挖宝时间, new 语言Key(){ 简体中文="宝光长明", 繁体中文="寶光長明", 英文="Ever Glow", 日文="宝光長明", 韩文="보광장명", 泰文="แสงยาว" } },
        { 宝物Type.加守脉矿工固定收益, new 语言Key(){ 简体中文="守脉固元", 繁体中文="守脈固元", 英文="Vein Guard", 日文="守脈固元", 韩文="수맥고원", 泰文="เฝ้าแร่" } },
        { 宝物Type.加疾行矿工挖掘速度, new 语言Key(){ 简体中文="疾行如风", 繁体中文="疾行如風", 英文="Swift Wind", 日文="疾行如風", 韩文="질행여풍", 泰文="ลมเร็ว" } },
        { 宝物Type.挖宝概率两个白, new 语言Key(){ 简体中文="双宝临门", 繁体中文="雙寶臨門", 英文="Double Luck", 日文="双宝臨門", 韩文="쌍보임문", 泰文="โชคคู่" } },
        { 宝物Type.灵矿价格上涨, new 语言Key(){ 简体中文="点石成金", 繁体中文="點石成金", 英文="Gold Touch", 日文="点石成金", 韩文="점석성금", 泰文="หินเป็นทอง" } },
        { 宝物Type.装备效果, new 语言Key(){ 简体中文="器灵共鸣", 繁体中文="器靈共鳴", 英文="Spirit Sync", 日文="器霊共鳴", 韩文="기령공명", 泰文="ประสาน" } },
        { 宝物Type.刷新价格降低, new 语言Key(){ 简体中文="开源节流", 繁体中文="開源節流", 英文="Save Cost", 日文="開源節流", 韩文="개원절류", 泰文="ประหยัด" } },
        { 宝物Type.装备分解增多, new 语言Key(){ 简体中文="化器归元", 繁体中文="化器歸元", 英文="Refine Gear", 日文="化器帰元", 韩文="화기귀원", 泰文="คืนวัสดุ" } },
        { 宝物Type.解雇增多, new 语言Key(){ 简体中文="散灵聚财", 繁体中文="散靈聚財", 英文="Gather Gold", 日文="散霊聚財", 韩文="산령취재", 泰文="รวมทรัพย์" } },
        { 宝物Type.招募价格, new 语言Key(){ 简体中文="广纳贤才", 繁体中文="廣納賢才", 英文="Draw Talent", 日文="広納賢才", 韩文="광납현재", 泰文="รับคนเก่ง" } },
        { 宝物Type.等级效果, new 语言Key(){ 简体中文="登阶问道", 繁体中文="登階問道", 英文="Climb Dao", 日文="登階問道", 韩文="등계문도", 泰文="ขึ้นขั้น" } },
        { 宝物Type.升星效果, new 语言Key(){ 简体中文="星辉淬体", 繁体中文="星輝淬體", 英文="Star Forge", 日文="星輝淬体", 韩文="성휘쉬체", 泰文="หล่อดาว" } },
    };

    private static readonly Dictionary<语言Type, Dictionary<宝物Type, string>> 多语言宝物效果名缓存
        = new Dictionary<语言Type, Dictionary<宝物Type, string>>();

    /// <summary>宝物效果名：按当前语言即时返回；简中直接返回原表，其他语言构建后缓存。</summary>
    public static Dictionary<宝物Type, string> 多语言宝物效果名
    {
        get
        {
            var lang = PlayerData.S.当前语言;
            if (lang == 语言Type.简体中文) return 宝物效果名;
            if (!多语言宝物效果名缓存.TryGetValue(lang, out var dict))
            {
                dict = new Dictionary<宝物Type, string>();
                foreach (var kv in 宝物效果名)
                    dict[kv.Key] = 宝物效果名多语言原文.TryGetValue(kv.Key, out var key) ? 取多语言(key) : kv.Value;
                多语言宝物效果名缓存[lang] = dict;
            }
            return dict;
        }
    }

    public static Dictionary<宝物Type, string> 宝物效果名 = new Dictionary<宝物Type, string>()
    {
        { 宝物Type.None, "无" },
        { 宝物Type.加挖掘速度, "破石穿山" },
        { 宝物Type.加固定收益, "坐享灵脉" },
        { 宝物Type.加挖宝速度, "寻龙探宝" },
        { 宝物Type.加成长速度, "悟道通玄" },

        { 宝物Type.加秀灵矿工成长速度, "毓秀钟灵" },
        { 宝物Type.加多宝矿工挖宝时间, "宝光长明" },
        { 宝物Type.加守脉矿工固定收益, "守脉固元" },
        { 宝物Type.加疾行矿工挖掘速度, "疾行如风" },

        { 宝物Type.挖宝概率两个白, "双宝临门" },
        { 宝物Type.灵矿价格上涨, "点石成金" },
        { 宝物Type.装备效果, "器灵共鸣" },
        { 宝物Type.刷新价格降低, "开源节流" },
        { 宝物Type.装备分解增多, "化器归元" },
        { 宝物Type.解雇增多, "散灵聚财" },

        { 宝物Type.招募价格, "广纳贤才" },
        { 宝物Type.等级效果, "登阶问道" },
        { 宝物Type.升星效果, "星辉淬体" },
    };
    public static float Get装备分解粉尘(int 阶数, QualityType qualityType)
    {
        阶数 = Mathf.Clamp(阶数, 1, 10);
        float 基础 = 装备分解粉尘[阶数];
        基础 *= 装备分解品质粉尘倍数[Get装备品质索引(qualityType)];
        基础 *= (1f + 当前总宝物属性.装备分解增多 / 100f);
        return 基础;
    }
    
    public static float Get装备洗练粉尘(int 阶数, QualityType qualityType)
    {
        阶数 = Mathf.Clamp(阶数, 1, 10);
        float 基础 = 装备洗练粉尘[阶数];
        基础 *= 装备分解品质粉尘倍数[Get装备品质索引(qualityType)];
        return 基础;
    }


    public static float Get宝物格子升级碎片(int 等级)
    {
        return 等级 + 1;
    }

    public static Dictionary<QualityType, float> 宝物分解碎片 = new Dictionary<QualityType, float>()
    {
        { QualityType.黄品 ,1},
        { QualityType.地品 ,3},
        { QualityType.宇品 ,6},
        { QualityType.洪品 ,15},
        { QualityType.荒品 ,50},
    };

    public static float Get宝物碎片(QualityType qualityType)
    {
        float 基础=宝物分解碎片[qualityType];
        return 基础;
    }
   

    // 装备/宝物只使用黄、地、宇、洪、荒五种品质，枚举值不连续，这里映射到 0~4
    private static int Get装备品质索引(QualityType qualityType)
    {
        switch (qualityType)
        {
            case QualityType.地品:
                return 1;
            case QualityType.宇品:
                return 2;
            case QualityType.洪品:
                return 3;
            case QualityType.荒品:
                return 4;
            default:
                return 0;
        }
    }
    public static List<float>装备分解品质粉尘倍数=new List<float>(){1,2,4,10,30};
    public static Dictionary<int, float> 装备分解粉尘 = new Dictionary<int, float>()
    {
        { 1, 100 },
        { 2, 300 },
        { 3, 1000 },
        { 4, 3000 },
        { 5, 10000 },
        { 6, 30000 },
        { 7, 100000 },
        { 8, 300000 },
        { 9, 1000000 },
        { 10, 3000000 },
    };
    
    public static Dictionary<int, float> 装备洗练粉尘 = new Dictionary<int, float>()
    {
        { 1, 30 },
        { 2, 100 },
        { 3, 300 },
        { 4, 1000 },
        { 5, 3000 },
        { 6, 10000 },
        { 7, 30000 },
        { 8, 100000 },
        { 9, 300000 },
        { 10, 1000000 },
    };
    /// <summary>全局汇总宝物效果：按当前语言输出，数值口径与 Get总宝物效果 一致。</summary>
    public static string Get多语言总宝物效果(宝物Type 宝物Type)
    {
        return Get多语言总宝物效果(宝物Type, 当前总宝物属性);
    }

    public static string Get多语言总宝物效果(宝物Type 宝物Type, 宝物属性 属性)
    {
        if (宝物Type == 宝物Type.None) return string.Empty;
        if (!宝物效果模板.TryGetValue(宝物Type, out var 模板)) return string.Empty;

        string 数值 = ((int)Get总宝物数值(宝物Type, 属性)).ToString();
        return string.Format(取多语言(模板), 数值);
    }

    public static string Get总宝物效果(宝物Type 宝物Type)
    {
        if (宝物Type == 宝物Type.None) return string.Empty;

        var 属性 = 当前总宝物属性;
        string 数值 = ((int)Get总宝物数值(宝物Type, 属性)).ToString();
        switch (宝物Type)
        {
            case 宝物Type.加挖掘速度:
                return "所有矿工挖掘速度+" + 数值 + "%";
            case 宝物Type.加固定收益:
                return "所有矿工固定收益+" + 数值 + "%";
            case 宝物Type.加挖宝速度:
                return "所有矿工挖宝速度+" + 数值 + "%";
            case 宝物Type.加成长速度:
                return "所有矿工成长速度+" + 数值 + "%";

            case 宝物Type.加秀灵矿工成长速度:
                return "秀灵矿工成长速度+" + 数值 + "%";
            case 宝物Type.加多宝矿工挖宝时间:
                return "多宝矿工挖宝速度+" + 数值 + "%";
            case 宝物Type.加守脉矿工固定收益:
                return "守脉矿工固定收益+" + 数值 + "%";
            case 宝物Type.加疾行矿工挖掘速度:
                return "疾行矿工挖掘速度+" + 数值 + "%";

            case 宝物Type.挖宝概率两个白:
                return "挖宝时" + 数值 + "%概率一次挖出两个宝箱";
            case 宝物Type.灵矿价格上涨:
                return "灵矿出售价格+" + 数值 + "%";
            case 宝物Type.装备效果:
                return "矿工装备效果+" + 数值 + "%";
            case 宝物Type.刷新价格降低:
                return "招募刷新价格-" + 数值 + "%";
            case 宝物Type.装备分解增多:
                return "装备分解收益+" + 数值 + "%";
            case 宝物Type.解雇增多:
                return "解雇矿工返还+" + 数值 + "%";

            case 宝物Type.招募价格:
                return "招募矿工价格-" + 数值 + "%";
            case 宝物Type.等级效果:
                return "矿工等级效果+" + 数值 + "%";
            case 宝物Type.升星效果:
                return "矿工升星效果+" + 数值 + "%";
        }

        return string.Empty;
    }

    // 取汇总后的宝物属性值（对应 宝物属性 的字段）
    public static float Get总宝物数值(宝物Type 宝物Type, 宝物属性 属性)
    {
        switch (宝物Type)
        {
            case 宝物Type.加挖掘速度: return 属性.加挖掘速度;
            case 宝物Type.加固定收益: return 属性.加固定收益;
            case 宝物Type.加挖宝速度: return 属性.加挖宝速度;
            case 宝物Type.加成长速度: return 属性.加成长速度;

            case 宝物Type.加秀灵矿工成长速度: return 属性.加秀灵矿工成长速度;
            case 宝物Type.加多宝矿工挖宝时间: return 属性.加多宝矿工挖宝时间;
            case 宝物Type.加守脉矿工固定收益: return 属性.加守脉矿工固定收益;
            case 宝物Type.加疾行矿工挖掘速度: return 属性.加疾行矿工挖掘速度;

            case 宝物Type.挖宝概率两个白: return 属性.挖宝概率两个白;
            case 宝物Type.灵矿价格上涨: return 属性.灵矿价格上涨;
            case 宝物Type.装备效果: return 属性.装备效果;
            case 宝物Type.刷新价格降低: return 属性.刷新价格降低;
            case 宝物Type.装备分解增多: return 属性.装备分解增多;
            case 宝物Type.解雇增多: return 属性.解雇增多;

            case 宝物Type.招募价格: return 属性.招募价格;
            case 宝物Type.等级效果: return 属性.等级效果;
            case 宝物Type.升星效果: return 属性.升星效果;
        }
        return 0;
    }
    private static readonly 语言Key 品质名_普通 = new 语言Key(){ 简体中文="普通", 繁体中文="普通", 英文="Common", 日文="普通", 韩文="일반", 泰文="ธรรมดา" };
    private static readonly 语言Key 品质名_稀有 = new 语言Key(){ 简体中文="稀有", 繁体中文="稀有", 英文="Rare", 日文="レア", 韩文="희귀", 泰文="หายาก" };
    private static readonly 语言Key 品质名_罕见 = new 语言Key(){ 简体中文="罕见", 繁体中文="罕見", 英文="Epic", 日文="エピック", 韩文="에픽", 泰文="พิเศษ" };
    private static readonly 语言Key 品质名_神话 = new 语言Key(){ 简体中文="神话", 繁体中文="神話", 英文="Mythic", 日文="ミシック", 韩文="신화", 泰文="ตำนาน" };
    private static readonly 语言Key 品质名_永恒 = new 语言Key(){ 简体中文="永恒", 繁体中文="永恆", 英文="Eternal", 日文="エターナル", 韩文="영원", 泰文="นิรันดร์" };

    public static string Get多语言品质显示名(QualityType qualityType)
    {
        switch (qualityType)
        {
            case QualityType.黄品: return 取多语言(品质名_普通);
            case QualityType.地品: return 取多语言(品质名_稀有);
            case QualityType.宇品: return 取多语言(品质名_罕见);
            case QualityType.洪品: return 取多语言(品质名_神话);
            case QualityType.荒品: return 取多语言(品质名_永恒);
            default: return PropConfig.多语言QualityNameDic.TryGetValue(qualityType, out var 名) ? 名 : qualityType.ToString();
        }
    }

    // 灵矿场品质显示名：黄→普通、地→稀有、宇→罕见、洪→神话、荒→永恒
    public static string Get品质显示名(QualityType qualityType)
    {
        switch (qualityType)
        {
            case QualityType.黄品: return "普通";
            case QualityType.地品: return "稀有";
            case QualityType.宇品: return "罕见";
            case QualityType.洪品: return "神话";
            case QualityType.荒品: return "永恒";
            default: return PropConfig.QualityNameDic[qualityType];
        }
    }
    private static readonly Dictionary<宝物Type, 语言Key> 宝物效果模板 = new Dictionary<宝物Type, 语言Key>()
    {
        { 宝物Type.加挖掘速度, new 语言Key(){ 简体中文="所有矿工挖掘速度+{0}%", 繁体中文="所有礦工挖掘速度+{0}%", 英文="All miners' mining speed +{0}%", 日文="全鉱夫の採掘速度+{0}%", 韩文="모든 광부 채굴 속도 +{0}%", 泰文="ความเร็วขุดของคนงานทั้งหมด +{0}%" } },
        { 宝物Type.加固定收益, new 语言Key(){ 简体中文="所有矿工固定收益+{0}%", 繁体中文="所有礦工固定收益+{0}%", 英文="All miners' fixed income +{0}%", 日文="全鉱夫の固定収益+{0}%", 韩文="모든 광부 고정 수익 +{0}%", 泰文="รายได้คงที่ของคนงานทั้งหมด +{0}%" } },
        { 宝物Type.加挖宝速度, new 语言Key(){ 简体中文="所有矿工挖宝速度+{0}%", 繁体中文="所有礦工挖寶速度+{0}%", 英文="All miners' treasure-digging speed +{0}%", 日文="全鉱夫の宝探し速度+{0}%", 韩文="모든 광부 보물 탐색 속도 +{0}%", 泰文="ความเร็วขุดสมบัติของคนงานทั้งหมด +{0}%" } },
        { 宝物Type.加成长速度, new 语言Key(){ 简体中文="所有矿工成长速度+{0}%", 繁体中文="所有礦工成長速度+{0}%", 英文="All miners' growth speed +{0}%", 日文="全鉱夫の成長速度+{0}%", 韩文="모든 광부 성장 속도 +{0}%", 泰文="ความเร็วเติบโตของคนงานทั้งหมด +{0}%" } },
        { 宝物Type.加秀灵矿工成长速度, new 语言Key(){ 简体中文="秀灵矿工成长速度+{0}%", 繁体中文="秀靈礦工成長速度+{0}%", 英文="Elegant miner growth speed +{0}%", 日文="秀霊鉱夫の成長速度+{0}%", 韩文="수령 광부 성장 속도 +{0}%", 泰文="ความเร็วเติบโตของคนงานซิ่วหลิง +{0}%" } },
        { 宝物Type.加多宝矿工挖宝时间, new 语言Key(){ 简体中文="多宝矿工挖宝速度+{0}%", 繁体中文="多寶礦工挖寶時間+{0}%", 英文="Treasure miner digging time +{0}%", 日文="多宝鉱夫の宝探し時間+{0}%", 韩文="다보 광부 보물 탐색 시간 +{0}%", 泰文="เวลาขุดสมบัติของคนงานต้าป่าว +{0}%" } },
        { 宝物Type.加守脉矿工固定收益, new 语言Key(){ 简体中文="守脉矿工固定收益+{0}%", 繁体中文="守脈礦工固定收益+{0}%", 英文="Vein-guard miner fixed income +{0}%", 日文="守脈鉱夫の固定収益+{0}%", 韩文="수맥 광부 고정 수익 +{0}%", 泰文="รายได้คงที่ของคนงานโซ่วม่าย +{0}%" } },
        { 宝物Type.加疾行矿工挖掘速度, new 语言Key(){ 简体中文="疾行矿工挖掘速度+{0}%", 繁体中文="疾行礦工挖掘速度+{0}%", 英文="Swift miner mining speed +{0}%", 日文="疾行鉱夫の採掘速度+{0}%", 韩文="질행 광부 채굴 속도 +{0}%", 泰文="ความเร็วขุดของคนงานจี๋สิง +{0}%" } },
        { 宝物Type.挖宝概率两个白, new 语言Key(){ 简体中文="挖宝时{0}%概率一次挖出两个宝箱", 繁体中文="挖寶時{0}%機率一次挖出兩個寶箱", 英文="{0}% chance to dig out two chests at once", 日文="宝探し時{0}%の確率で一度に宝箱2つ", 韩文="보물 탐색 시 {0}% 확률로 상자 2개 동시 획득", 泰文="โอกาส {0}% ที่จะขุดได้หีบสมบัติสองใบพร้อมกัน" } },
        { 宝物Type.灵矿价格上涨, new 语言Key(){ 简体中文="灵矿出售价格+{0}%", 繁体中文="靈礦出售價格+{0}%", 英文="Spirit ore sale price +{0}%", 日文="霊鉱の売却価格+{0}%", 韩文="영광 판매 가격 +{0}%", 泰文="ราคาขายแร่วิญญาณ +{0}%" } },
        { 宝物Type.装备效果, new 语言Key(){ 简体中文="矿工装备效果+{0}%", 繁体中文="礦工裝備效果+{0}%", 英文="Miner equipment effect +{0}%", 日文="鉱夫装備効果+{0}%", 韩文="광부 장비 효과 +{0}%", 泰文="เอฟเฟกต์อุปกรณ์ของคนงาน +{0}%" } },
        { 宝物Type.刷新价格降低, new 语言Key(){ 简体中文="招募刷新价格-{0}%", 繁体中文="招募刷新價格-{0}%", 英文="Recruitment refresh cost -{0}%", 日文="招集リフレッシュ価格-{0}%", 韩文="모집 새로고침 가격 -{0}%", 泰文="ราคารีเฟรชการเรียก -{0}%" } },
        { 宝物Type.装备分解增多, new 语言Key(){ 简体中文="装备分解收益+{0}%", 繁体中文="裝備分解收益+{0}%", 英文="Equipment dismantle gain +{0}%", 日文="装備分解収益+{0}%", 韩文="장비 분해 수익 +{0}%", 泰文="รายได้จากการแยกอุปกรณ์ +{0}%" } },
        { 宝物Type.解雇增多, new 语言Key(){ 简体中文="解雇矿工返还+{0}%", 繁体中文="解僱礦工返還+{0}%", 英文="Miner dismissal refund +{0}%", 日文="解雇返還+{0}%", 韩文="해고 광부 반환 +{0}%", 泰文="เงินคืนจากการไล่คนงาน +{0}%" } },
        { 宝物Type.招募价格, new 语言Key(){ 简体中文="招募矿工价格-{0}%", 繁体中文="招募礦工價格-{0}%", 英文="Miner recruitment cost -{0}%", 日文="鉱夫招集価格-{0}%", 韩文="광부 모집 가격 -{0}%", 泰文="ราคาจ้างคนงาน -{0}%" } },
        { 宝物Type.等级效果, new 语言Key(){ 简体中文="矿工等级效果+{0}%", 繁体中文="礦工等級效果+{0}%", 英文="Miner level effect +{0}%", 日文="鉱夫レベル効果+{0}%", 韩文="광부 레벨 효과 +{0}%", 泰文="เอฟเฟกต์ระดับคนงาน +{0}%" } },
        { 宝物Type.升星效果, new 语言Key(){ 简体中文="矿工升星效果+{0}%", 繁体中文="礦工升星效果+{0}%", 英文="Miner star-up effect +{0}%", 日文="鉱夫昇星効果+{0}%", 韩文="광부 성급 효과 +{0}%", 泰文="เอฟเฟกต์เพิ่มดาวคนงาน +{0}%" } },
    };

    public static string Get多语言宝物效果(宝物Type 宝物Type, QualityType qualityType)
    {
        if (宝物Type == 宝物Type.None) return string.Empty;
        if (!宝物效果模板.TryGetValue(宝物Type, out var 模板)) return string.Empty;

        string 数值 = Get宝物属性(宝物Type, qualityType).ToString("0");
        return string.Format(取多语言(模板), 数值);
    }

    public static string Get宝物效果(宝物Type 宝物Type, QualityType qualityType)
    {
        if (宝物Type == 宝物Type.None) return string.Empty;

        string 数值 = Get宝物属性(宝物Type, qualityType).ToString("0");
        switch (宝物Type)
        {
            case 宝物Type.加挖掘速度:
                return "所有矿工挖掘速度+" + 数值 + "%";
            case 宝物Type.加固定收益:
                return "所有矿工固定收益+" + 数值 + "%";
            case 宝物Type.加挖宝速度:
                return "所有矿工挖宝速度+" + 数值 + "%";
            case 宝物Type.加成长速度:
                return "所有矿工成长速度+" + 数值 + "%";

            case 宝物Type.加秀灵矿工成长速度:
                return "秀灵矿工成长速度+" + 数值 + "%";
            case 宝物Type.加多宝矿工挖宝时间:
                return "多宝矿工挖宝速度+" + 数值 + "%";
            case 宝物Type.加守脉矿工固定收益:
                return "守脉矿工固定收益+" + 数值 + "%";
            case 宝物Type.加疾行矿工挖掘速度:
                return "疾行矿工挖掘速度+" + 数值 + "%";

            case 宝物Type.挖宝概率两个白:
                return "挖宝时"+数值+"%概率一次挖出两个宝箱";
            case 宝物Type.灵矿价格上涨:
                return "灵矿出售价格+" + 数值 + "%";
            case 宝物Type.装备效果:
                return "矿工装备效果+" + 数值 + "%";
            case 宝物Type.刷新价格降低:
                return "招募刷新价格-" + 数值 + "%";
            case 宝物Type.装备分解增多:
                return "装备分解收益+" + 数值 + "%";
            case 宝物Type.解雇增多:
                return "解雇矿工返还+" + 数值 + "%";

            case 宝物Type.招募价格:
                return "招募矿工价格-" + 数值 + "%";
            case 宝物Type.等级效果:
                return "矿工等级效果+" + 数值 + "%";
            case 宝物Type.升星效果:
                return "矿工升星效果+" + 数值 + "%";
        }

        return string.Empty;
    }
    private static readonly Dictionary<宝物Type, 语言Key> 宝物描述多语言原文 = new Dictionary<宝物Type, 语言Key>()
    {
        { 宝物Type.None, new 语言Key(){ 简体中文="无", 繁体中文="無", 英文="None", 日文="なし", 韩文="없음", 泰文="ไม่มี" } },
        { 宝物Type.加挖掘速度, new 语言Key(){ 简体中文="古印蕴有穿山之能，佩戴后挖掘速度提升，破岩如穿纸。", 繁体中文="古印蘊有穿山之能，佩戴後挖掘速度提升，破岩如穿紙。", 英文="This ancient seal holds the power to pierce mountains; wearing it boosts mining speed, breaking rock like paper.", 日文="古印には山を貫く力が宿る。装備すると採掘速度が上がり、岩を紙のように破る。", 韩文="고대 인장에는 산을 꿰뚫는 힘이 깃들어 있다. 착용하면 채굴 속도가 올라 바위를 종이처럼 뚫는다.", 泰文="ตราโบราณมีพลังทะลุภูเขา สวมใส่แล้วความเร็วขุดเพิ่มขึ้น ทลายหินราวกระดาษ" } },
        { 宝物Type.加固定收益, new 语言Key(){ 简体中文="盆底聚气生财，矿工固定收益提升，日进斗金。", 繁体中文="盆底聚氣生財，礦工固定收益提升，日進斗金。", 英文="Qi gathers at the basin's base to draw wealth; miners' fixed income rises, earning gold daily.", 日文="盆の底に気が集まり財を生む。鉱夫の固定収益が上がり、日々金を稼ぐ。", 韩文="분 바닥에 기가 모여 재물을 낳는다. 광부 고정 수익이 올라 날마다 금을 번다.", 泰文="พลังรวมที่ก้นอ่างเกิดทรัพย์ รายได้คงที่ของคนงานเพิ่มขึ้น หาทองได้ทุกวัน" } },
        { 宝物Type.加挖宝速度, new 语言Key(){ 简体中文="镜照地脉，寻龙点穴，挖宝速度大幅提升。", 繁体中文="鏡照地脈，尋龍點穴，挖寶速度大幅提升。", 英文="The mirror reflects the earth veins, seeking dragons and pinpointing spots; treasure-digging speed rises greatly.", 日文="鏡が地脈を映し、龍を尋ね穴を点ずる。宝探し速度が大幅に上がる。", 韩文="거울이 지맥을 비추어 용을 찾고 혈을 짚는다. 보물 탐색 속도가 크게 오른다.", 泰文="กระจกส่องเส้นแผ่นดิน เสาะมังกรชี้จุด ความเร็วขุดสมบัติเพิ่มขึ้นมาก" } },
        { 宝物Type.加成长速度, new 语言Key(){ 简体中文="珠中藏道，矿工悟性大增，成长速度提升。", 繁体中文="珠中藏道，礦工悟性大增，成長速度提升。", 英文="The Dao hides within the pearl; miners' insight surges and growth speed rises.", 日文="珠に道が宿り、鉱夫の悟性が大いに増し成長速度が上がる。", 韩文="구슬 속에 도가 깃들어 광부의 오성이 크게 늘고 성장 속도가 오른다.", 泰文="เต๋าซ่อนในลูกปัด ปัญญาคนงานเพิ่มพูน ความเร็วเติบโตสูงขึ้น" } },
        { 宝物Type.加秀灵矿工成长速度, new 语言Key(){ 简体中文="灵露滋养，秀灵矿工成长速度提升，灵秀更胜往昔。", 繁体中文="靈露滋養，秀靈礦工成長速度提升，靈秀更勝往昔。", 英文="Nourished by spirit dew, elegant miners grow faster and shine more than before.", 日文="霊露に育まれ、秀霊鉱夫の成長速度が上がり往日以上に秀でる。", 韩文="영로의 자양으로 수령 광부의 성장 속도가 올라 예전보다 빼어나다.", 泰文="หล่อเลี้ยงด้วยน้ำค้างวิญญาณ คนงานซิ่วหลิงเติบโตเร็วขึ้น งดงามกว่าเดิม" } },
        { 宝物Type.加多宝矿工挖宝时间, new 语言Key(){ 简体中文="塔镇多宝，多宝矿工挖宝速度加快，财源滚滚。", 繁体中文="塔鎮多寶，多寶礦工挖寶時間延長，財源滾滾。", 英文="The tower guards many treasures; treasure miners dig longer, and wealth rolls in.", 日文="塔が多宝を鎮め、多宝鉱夫の宝探し時間が延び財が滾る。", 韩文="탑이 많은 보물을 지켜 다보 광부의 보물 탐색 시간이 늘고 재물이 굴러든다.", 泰文="เจดีย์รักษาสมบัติมากมาย เวลาขุดสมบัติของคนงานต้าป่าวยาวขึ้น ทรัพย์หลั่งไหล" } },
        { 宝物Type.加守脉矿工固定收益, new 语言Key(){ 简体中文="符守地脉，守脉矿工固定收益提升，稳如磐石。", 繁体中文="符守地脈，守脈礦工固定收益提升，穩如磐石。", 英文="The talisman guards the earth veins; vein-guard miners' fixed income rises, steady as rock.", 日文="符が地脈を守り、守脈鉱夫の固定収益が上がり磐石のごとく安定。", 韩文="부적이 지맥을 지켜 수맥 광부의 고정 수익이 올라 반석처럼 안정.", 泰文="ยันต์พิทักษ์เส้นแผ่นดิน รายได้คงที่ของคนงานโซ่วม่ายเพิ่มขึ้น มั่นคงดั่งหินผา" } },
        { 宝物Type.加疾行矿工挖掘速度, new 语言Key(){ 简体中文="靴踏疾风，疾行矿工挖掘速度提升，快若奔雷。", 繁体中文="靴踏疾風，疾行礦工挖掘速度提升，快若奔雷。", 英文="Boots tread the gale; swift miners mine faster, quick as thunder.", 日文="靴が疾風を踏み、疾行鉱夫の採掘速度が上がり奔雷のごとく速い。", 韩文="장화가 질풍을 밟아 질행 광부의 채굴 속도가 올라 달리는 천둥처럼 빠르다.", 泰文="รองเท้าเหยียบลมกรรโชก ความเร็วขุดของคนงานจี๋สิงเพิ่มขึ้น เร็วดั่งฟ้าผ่า" } },
        { 宝物Type.挖宝概率两个白, new 语言Key(){ 简体中文="双璧合一，挖宝时更易一次得双白，好事成双。", 繁体中文="雙璧合一，挖寶時更易一次得雙白，好事成雙。", 英文="Twin jades unite; treasure digs more often yield two at once—good things come in pairs.", 日文="双璧が合一し、宝探しで一度に二つ得やすくなる。好事は重なる。", 韩文="쌍벽이 하나 되어 보물 탐색 시 한 번에 둘을 얻기 쉽다. 좋은 일은 겹친다.", 泰文="หยกคู่รวมเป็นหนึ่ง ขุดสมบัติได้สองพร้อมกันง่ายขึ้น เรื่องดีมาคู่" } },
        { 宝物Type.灵矿价格上涨, new 语言Key(){ 简体中文="金石点化，灵矿出售价格上涨，点石成金。", 繁体中文="金石點化，靈礦出售價格上漲，點石成金。", 英文="The golden stone transmutes; spirit ore sells higher—turning stone into gold.", 日文="金石が点化し、霊鉱の売却価格が上がる。石を点じて金と成す。", 韩文="금석이 변화시켜 영광 판매 가격이 오른다. 돌을 금으로 만든다.", 泰文="หินทองแปรสภาพ ราคาขายแร่วิญญาณสูงขึ้น เสกหินเป็นทอง" } },
        { 宝物Type.装备效果, new 语言Key(){ 简体中文="鼎炼灵装，装备效果提升，器灵共鸣。", 繁体中文="鼎煉靈裝，裝備效果提升，器靈共鳴。", 英文="The cauldron forges spirit gear; equipment effects rise as item spirits resonate.", 日文="鼎が霊装を錬り、装備効果が上がり器霊が共鳴する。", 韩文="정이 영장을 단련해 장비 효과가 오르고 기령이 공명한다.", 泰文="กระทะหลอมอุปกรณ์วิญญาณ เอฟเฟกต์อุปกรณ์เพิ่มขึ้น วิญญาณอุปกรณ์ก้องกังวาน" } },
        { 宝物Type.刷新价格降低, new 语言Key(){ 简体中文="符省元宝，刷新价格降低，开源节流。", 繁体中文="符省元寶，刷新價格降低，開源節流。", 英文="The talisman saves yuanbao; refresh costs drop—opening sources and cutting costs.", 日文="符が元宝を省き、リフレッシュ価格が下がる。源を開き流れを節す。", 韩文="부적이 원보를 아껴 새로고침 가격이 내린다. 재원을 열고 지출을 줄인다.", 泰文="ยันต์ประหยัดหยวนเป่า ราคารีเฟรชลดลง เปิดทางรายรับประหยัดรายจ่าย" } },
        { 宝物Type.装备分解增多, new 语言Key(){ 简体中文="炉归元材，装备分解所得增多，化零为整。", 繁体中文="爐歸元材，裝備分解所得增多，化零為整。", 英文="The furnace returns primal materials; dismantling yields more—pieces become whole.", 日文="炉が元材に帰し、装備分解の収益が増える。零を化して整と成す。", 韩文="노가 원재로 돌려 장비 분해 수익이 늘어난다. 조각을 모아 온전하게.", 泰文="เตาหลอมคืนวัสดุต้นกำเนิด แยกอุปกรณ์ได้มากขึ้น รวมเศษเป็นองค์รวม" } },
        { 宝物Type.解雇增多, new 语言Key(){ 简体中文="符散灵契，解雇返还增多，好聚好散。", 繁体中文="符散靈契，解僱返還增多，好聚好散。", 英文="The talisman dissolves spirit pacts; dismissal refunds increase—parting on good terms.", 日文="符が霊契を散らし、解雇返還が増える。良く集い良く散る。", 韩文="부적이 영계를 풀어 해고 반환이 늘어난다. 좋게 모이고 좋게 헤어진다.", 泰文="ยันต์สลายสัญญาวิญญาณ เงินคืนจากการไล่ออกเพิ่มขึ้น พรากจากกันด้วยดี" } },
        { 宝物Type.招募价格, new 语言Key(){ 简体中文="令牌聚贤，招募价格降低，广纳良才。", 繁体中文="令牌聚賢，招募價格降低，廣納良才。", 英文="The token gathers talent; recruitment costs drop—welcoming many fine minds.", 日文="令牌が賢を集め、招集価格が下がる。広く良才を納れる。", 韩文="영패가 현인을 모아 모집 가격이 내린다. 널리 인재를 받아들인다.", 泰文="ป้ายรวมผู้ทรงคุณ ราคาจ้างลดลง รับผู้มีความสามารถมากมาย" } },
        { 宝物Type.等级效果, new 语言Key(){ 简体中文="阶登天梯，等级效果提升，步步登高。", 繁体中文="階登天梯，等級效果提升，步步登高。", 英文="Steps climb the heavenly ladder; level effects rise—ascending step by step.", 日文="階は天梯を登り、レベル効果が上がる。一歩一歩高みへ。", 韩文="계단이 하늘 사다리를 올라 레벨 효과가 오른다. 한 걸음씩 높이.", 泰文="ขั้นบันไดขึ้นฟ้า เอฟเฟกต์ระดับเพิ่มขึ้น ก้าวขึ้นสูงทีละขั้น" } },
        { 宝物Type.升星效果, new 语言Key(){ 简体中文="砂聚星辰，升星效果提升，星光璀璨。", 繁体中文="砂聚星辰，升星效果提升，星光璀璨。", 英文="Sand gathers the stars; star-up effects rise, starlight dazzling.", 日文="砂が星辰を集め、昇星効果が上がり星光燦爛。", 韩文="모래가 성신을 모아 성급 효과가 오르고 별빛이 찬란하다.", 泰文="ทรายรวมดวงดาว เอฟเฟกต์เพิ่มดาวสูงขึ้น แสงดาวเจิดจ้า" } },
    };

    private static readonly Dictionary<语言Type, Dictionary<宝物Type, string>> 多语言宝物描述缓存
        = new Dictionary<语言Type, Dictionary<宝物Type, string>>();

    /// <summary>宝物描述：按当前语言即时返回；简中直接返回原表，其他语言构建后缓存。</summary>
    public static Dictionary<宝物Type, string> 多语言宝物描述
    {
        get
        {
            var lang = PlayerData.S.当前语言;
            if (lang == 语言Type.简体中文) return 宝物描述;
            if (!多语言宝物描述缓存.TryGetValue(lang, out var dict))
            {
                dict = new Dictionary<宝物Type, string>();
                foreach (var kv in 宝物描述)
                    dict[kv.Key] = 宝物描述多语言原文.TryGetValue(kv.Key, out var key) ? 取多语言(key) : kv.Value;
                多语言宝物描述缓存[lang] = dict;
            }
            return dict;
        }
    }

    public static Dictionary<宝物Type, string> 宝物描述 = new Dictionary<宝物Type, string>()
    {
        { 宝物Type.None, "无" },

        // ===== 基础增益 =====
        { 宝物Type.加挖掘速度,     "古印蕴有穿山之能，佩戴后挖掘速度提升，破岩如穿纸。" },
        { 宝物Type.加固定收益,     "盆底聚气生财，矿工固定收益提升，日进斗金。" },
        { 宝物Type.加挖宝速度,     "镜照地脉，寻龙点穴，挖宝速度大幅提升。" },
        { 宝物Type.加成长速度,     "珠中藏道，矿工悟性大增，成长速度提升。" },

        // ===== 矿工专属 =====
        { 宝物Type.加秀灵矿工成长速度, "灵露滋养，秀灵矿工成长速度提升，灵秀更胜往昔。" },
        { 宝物Type.加多宝矿工挖宝时间, "塔镇多宝，多宝矿工挖宝速度加快，财源滚滚。" },
        { 宝物Type.加守脉矿工固定收益, "符守地脉，守脉矿工固定收益提升，稳如磐石。" },
        { 宝物Type.加疾行矿工挖掘速度, "靴踏疾风，疾行矿工挖掘速度提升，快若奔雷。" },

        // ===== 挖宝与收益 =====
        { 宝物Type.挖宝概率两个白,  "双璧合一，挖宝时更易一次得双白，好事成双。" },
        { 宝物Type.灵矿价格上涨,    "金石点化，灵矿出售价格上涨，点石成金。" },
        { 宝物Type.装备效果,        "鼎炼灵装，装备效果提升，器灵共鸣。" },
        { 宝物Type.刷新价格降低,    "符省元宝，刷新价格降低，开源节流。" },
        { 宝物Type.装备分解增多,    "炉归元材，装备分解所得增多，化零为整。" },
        { 宝物Type.解雇增多,        "符散灵契，解雇返还增多，好聚好散。" },

        // ===== 招募与成长 =====
        { 宝物Type.招募价格,        "令牌聚贤，招募价格降低，广纳良才。" },
        { 宝物Type.等级效果,        "阶登天梯，等级效果提升，步步登高。" },
        { 宝物Type.升星效果,        "砂聚星辰，升星效果提升，星光璀璨。" },
    };
    public static 土层Type Get当前层()
    {
        foreach (var item in 土层米数)
        {
            if (PlayerData.S.灵矿场当前米数 < item.Value)
            {
                return  item.Key-1;
            }
        }
        return 土层Type.太初本源层;
    }
    private static readonly Dictionary<矿工词条类型, 语言Key> 矿工词条名多语言原文 = new Dictionary<矿工词条类型, 语言Key>()
    {
        { 矿工词条类型.百分比加挖掘速度, new 语言Key(){ 简体中文="掘速如风", 繁体中文="掘速如風", 英文="Swift Dig", 日文="掘速如風", 韩文="굴속여풍", 泰文="ขุดดั่งลม" } },
        { 矿工词条类型.百分比加固定收益, new 语言Key(){ 简体中文="聚灵纳财", 繁体中文="聚靈納財", 英文="Gather Wealth", 日文="聚霊納財", 韩文="취령납재", 泰文="รวมทรัพย์" } },
        { 矿工词条类型.百分比加挖宝速度, new 语言Key(){ 简体中文="寻龙觅宝", 繁体中文="尋龍覓寶", 英文="Seek Treasure", 日文="尋龍覓宝", 韩文="심룡멱보", 泰文="หาสมบัติ" } },
        { 矿工词条类型.百分比加成长速度, new 语言Key(){ 简体中文="悟道通玄", 繁体中文="悟道通玄", 英文="Dao Insight", 日文="悟道通玄", 韩文="오도통현", 泰文="หยั่งเต๋า" } },
    };

    private static readonly Dictionary<语言Type, Dictionary<矿工词条类型, string>> 多语言矿工词条名缓存
        = new Dictionary<语言Type, Dictionary<矿工词条类型, string>>();

    /// <summary>矿工词条名：按当前语言即时返回；简中直接返回原表，其他语言构建后缓存。</summary>
    public static Dictionary<矿工词条类型, string> 多语言矿工词条名
    {
        get
        {
            var lang = PlayerData.S.当前语言;
            if (lang == 语言Type.简体中文) return 矿工词条名;
            if (!多语言矿工词条名缓存.TryGetValue(lang, out var dict))
            {
                dict = new Dictionary<矿工词条类型, string>();
                foreach (var kv in 矿工词条名)
                    dict[kv.Key] = 矿工词条名多语言原文.TryGetValue(kv.Key, out var key) ? 取多语言(key) : kv.Value;
                多语言矿工词条名缓存[lang] = dict;
            }
            return dict;
        }
    }

    public static Dictionary<矿工词条类型, string> 矿工词条名 = new Dictionary<矿工词条类型, string>()
    {
        { 矿工词条类型.百分比加挖掘速度 ,"掘速如风"},
        { 矿工词条类型.百分比加固定收益 ,"聚灵纳财"},
        { 矿工词条类型.百分比加挖宝速度 ,"寻龙觅宝"},
        { 矿工词条类型.百分比加成长速度 ,"悟道通玄"},

    };

    public static void 刷新招募列表(int 阶数)
    {
        var 概率 = 矿工招募概率配置[PlayerData.S.矿洞矿工招募概率等级];
        PlayerData.S.当前招募矿工列表.Clear();
        for (int i = 0; i < 5; i++)
        {
            float random = Random.Range(0f, 100f);
            if (random < 概率.招募概率[4])
            {
                矿工 矿工 = 生成招募矿工((矿工类型)Random.Range(1,6),阶数, QualityType.荒品);
                PlayerData.S.当前招募矿工列表.Add(矿工);
            }else if (random < 概率.招募概率[4]+概率.招募概率[3])
            {
                矿工 矿工 = 生成招募矿工((矿工类型)Random.Range(1,6),阶数, QualityType.洪品);
                PlayerData.S.当前招募矿工列表.Add(矿工);
            }else if (random < 概率.招募概率[4]+概率.招募概率[3]+概率.招募概率[2])
            {
                矿工 矿工 = 生成招募矿工((矿工类型)Random.Range(1,6),阶数, QualityType.宇品);
                PlayerData.S.当前招募矿工列表.Add(矿工);
            }else if (random < 概率.招募概率[1]+概率.招募概率[2]+概率.招募概率[3]+概率.招募概率[4])
            {
                矿工 矿工 = 生成招募矿工((矿工类型)Random.Range(1,6),阶数, QualityType.地品);
                PlayerData.S.当前招募矿工列表.Add(矿工);
            }else 
            {
                矿工 矿工 = 生成招募矿工((矿工类型)Random.Range(1,6),阶数, QualityType.黄品);
                PlayerData.S.当前招募矿工列表.Add(矿工);
            }
        }
        
    }
    private static readonly Dictionary<宝箱品质, 语言Key> 宝箱介绍多语言原文 = new Dictionary<宝箱品质, 语言Key>()
    {
        { 宝箱品质.普通, new 语言Key(){ 简体中文="普通宝箱，最高可开出稀有品质物品", 繁体中文="普通寶箱，最高可開出稀有品質物品", 英文="Common chest, best: Rare items", 日文="普通宝箱、最高でレア品質", 韩文="일반 상자, 최대 희귀 품질", 泰文="หีบธรรมดา สูงสุดไอเทมหรูหรา" } },
        { 宝箱品质.卓越, new 语言Key(){ 简体中文="卓越宝箱，最高可开出神话品质物品", 繁体中文="卓越寶箱，最高可開出神話品質物品", 英文="Superior chest, best: Mythic items", 日文="卓越宝箱、最高でミシック品質", 韩文="탁월 상자, 최대 신화 품질", 泰文="หีบเลิศ สูงสุดไอเทมตำนาน" } },
        { 宝箱品质.至尊, new 语言Key(){ 简体中文="至尊宝箱，最高可开出永恒品质物品", 繁体中文="至尊寶箱，最高可開出永恆品質物品", 英文="Supreme chest, best: Eternal items", 日文="至尊宝箱、最高でエターナル品質", 韩文="지존 상자, 최대 영원 품질", 泰文="หีบสูงสุด สูงสุดไอเทมนิรันดร์" } },
    };

    private static readonly Dictionary<语言Type, Dictionary<宝箱品质, string>> 多语言宝箱介绍缓存
        = new Dictionary<语言Type, Dictionary<宝箱品质, string>>();

    /// <summary>宝箱介绍：按当前语言即时返回；简中直接返回原表，其他语言构建后缓存。</summary>
    public static Dictionary<宝箱品质, string> 多语言宝箱介绍
    {
        get
        {
            var lang = PlayerData.S.当前语言;
            if (lang == 语言Type.简体中文) return 宝箱介绍;
            if (!多语言宝箱介绍缓存.TryGetValue(lang, out var dict))
            {
                dict = new Dictionary<宝箱品质, string>();
                foreach (var kv in 宝箱介绍)
                    dict[kv.Key] = 宝箱介绍多语言原文.TryGetValue(kv.Key, out var key) ? 取多语言(key) : kv.Value;
                多语言宝箱介绍缓存[lang] = dict;
            }
            return dict;
        }
    }

    public static Dictionary<宝箱品质, string> 宝箱介绍 = new Dictionary<宝箱品质, string>()
    {
        { 宝箱品质.普通 ,"普通宝箱，最高可开出稀有品质物品"},
        { 宝箱品质.卓越 ,"卓越宝箱，最高可开出神话品质物品"},
        { 宝箱品质.至尊 ,"至尊宝箱，最高可开出永恒品质物品"},

    };

    public static Dictionary<QualityType, float> 灵矿品质倍率 = new Dictionary<QualityType, float>()
    {
        { QualityType.黄品 ,1},
        { QualityType.地品 ,2},
        { QualityType.宇品 ,4},
        { QualityType.洪品 ,10},
        { QualityType.荒品 ,30},
    };
    public static float Get灵矿价格(int 阶数, QualityType qualityType)
    {
        float 基础价格 = 灵矿配置表[阶数].价格;
        基础价格 *= (1f+当前总宝物属性.灵矿价格上涨 / 100f);
        基础价格*=灵矿品质倍率[qualityType];
        return 基础价格;
    }

    private static readonly Dictionary<int, 语言Key> 灵矿名多语言原文 = new Dictionary<int, 语言Key>()
    {
        { 1, new 语言Key(){ 简体中文="黑土灵石", 繁体中文="黑土靈石", 英文="Black Soil Stone", 日文="黒土霊石", 韩文="흑토영석", 泰文="หินวิญญาณดินดำ" } },
        { 2, new 语言Key(){ 简体中文="岩石灵髓", 繁体中文="岩石靈髓", 英文="Rock Spirit Marrow", 日文="岩石霊髄", 韩文="암석영수", 泰文="แก่นวิญญาณหิน" } },
        { 3, new 语言Key(){ 简体中文="赤铜灵砂", 繁体中文="赤銅靈砂", 英文="Copper Spirit Sand", 日文="赤銅霊砂", 韩文="적동영사", 泰文="ทรายวิญญาณทองแดง" } },
        { 4, new 语言Key(){ 简体中文="玄铁灵矿", 繁体中文="玄鐵靈礦", 英文="Mystic Iron Ore", 日文="玄鉄霊鉱", 韩文="현철영광", 泰文="แร่เหล็กวิเศษ" } },
        { 5, new 语言Key(){ 简体中文="金玉灵精", 繁体中文="金玉靈精", 英文="Gold-Jade Essence", 日文="金玉霊精", 韩文="금옥영정", 泰文="แก่นวิญญาณทองหยก" } },
        { 6, new 语言Key(){ 简体中文="紫晶幻髓", 繁体中文="紫晶幻髓", 英文="Amethyst Illusion Marrow", 日文="紫晶幻髄", 韩文="자정환수", 泰文="แก่นภาพลวงผลึกม่วง" } },
        { 7, new 语言Key(){ 简体中文="地火熔晶", 繁体中文="地火熔晶", 英文="Earthfire Crystal", 日文="地火熔晶", 韩文="지화용정", 泰文="ผลึกไฟใต้ดิน" } },
        { 8, new 语言Key(){ 简体中文="深渊暗金", 繁体中文="深淵暗金", 英文="Abyssal Dark Gold", 日文="深淵暗金", 韩文="심연암금", 泰文="ทองมืดเหวลึก" } },
        { 9, new 语言Key(){ 简体中文="归墟混元石", 繁体中文="歸墟混元石", 英文="Guixu Primordial Stone", 日文="帰墟混元石", 韩文="귀허혼원석", 泰文="หินเกยซู" } },
        { 10, new 语言Key(){ 简体中文="太初本源晶", 繁体中文="太初本源晶", 英文="Primordial Origin Crystal", 日文="太初本源晶", 韩文="태초본원정", 泰文="ผลึกต้นกำเนิดไท่ชู" } },
    };

    private static readonly Dictionary<int, 语言Key> 灵矿介绍多语言原文 = new Dictionary<int, 语言Key>()
    {
        { 1, new 语言Key(){ 简体中文="黑土浅层中凝结的粗浅灵石，杂质颇多。", 繁体中文="黑土淺層中凝結的粗淺靈石，雜質頗多。", 英文="Crude spirit stones condensed in the shallow black soil, full of impurities.", 日文="黒土浅層に凝結した粗末な霊石、不純物が多い。", 韩文="흑토 얕은 층에서 응결된 조잡한 영석으로 불순물이 많다.", 泰文="หินวิญญาณหยาบที่ก่อตัวในชั้นดินดำตื้น มีสิ่งเจือปนมาก" } },
        { 2, new 语言Key(){ 简体中文="岩石矿层深处孕育的灵髓，质地坚硬，是寻常矿工赖以糊口的矿料。", 繁体中文="岩石礦層深處孕育的靈髓，質地堅硬，是尋常礦工賴以糊口的礦料。", 英文="Spirit marrow bred deep in the rock layer. Hard and sturdy, it is the ore common miners live on.", 日文="岩石鉱層の深部に育つ霊髄。硬く、一般の鉱夫が生計を立てる鉱料だ。", 韩文="암석 광층 깊은 곳에서 자란 영수. 단단하여 평범한 광부의 생계를 잇는 광물이다.", 泰文="แก่นวิญญาณที่เกิดในชั้นหินลึก แข็งและเหนียว เป็นแร่ที่คนขุดแร่ทั่วไปใช้เลี้ยงชีพ" } },
        { 3, new 语言Key(){ 简体中文="赤铜矿层伴生的灵砂，色泽赤红如火，磨碎后可炼器，矿市之中颇为抢手。", 繁体中文="赤銅礦層伴生的靈砂，色澤赤紅如火，磨碎後可煉器，礦市之中頗為搶手。", 英文="Spirit sand from copper veins. Red as fire; when ground it can forge artifacts, and sells well in the ore market.", 日文="赤銅鉱層に伴う霊砂。火のような赤色で、砕けば法器を鍛えられ、鉱市で人気が高い。", 韩文="적동 광층에서 나는 영사. 불처럼 붉고 갈면 법기를 단조할 수 있어 광물 시장에서 인기가 높다.", 泰文="ทรายวิญญาณเกิดร่วมชั้นทองแดงแดง สีแดงดั่งไฟ บดแล้วใช้หลอม法器ได้ เป็นที่ต้องการในตลาดแร่" } },
        { 4, new 语言Key(){ 简体中文="玄铁深层所出的灵矿，沉重异常，是打造中品法器的上佳材料。", 繁体中文="玄鐵深層所出的靈礦，沉重異常，是打造中品法器的上佳材料。", 英文="Ore from the deep mystic iron layer. Exceptionally heavy, it is excellent material for mid-grade artifacts.", 日文="玄鉄深層から出る霊鉱。非常に重く、中品法器を作る上質な材料だ。", 韩文="현철 심층에서 나오는 영광. 매우 무거워 중품 법기를 만드는 좋은 재료다.", 泰文="แร่วิญญาณจากชั้นเหล็กวิเศษลึก หนักมาก เป็นวัสดุดีเยี่ยมสำหรับหลอม法器ชั้นกลาง" } },
        { 5, new 语言Key(){ 简体中文="金玉灵层中灵气凝聚而成的精华，温润生辉，多为世家争相囤积之物。", 繁体中文="金玉靈層中靈氣凝聚而成的精華，溫潤生輝，多為世家爭相囤積之物。", 英文="Essence of condensed spirit qi from the gold-jade layer. Warm and radiant, hoarded by noble clans.", 日文="金玉霊層で霊気が凝り固まった精華。温潤に輝き、世家が争って蓄える品だ。", 韩文="금옥 영층에서 영기가 응결된 정화. 따뜻하게 빛나 명문가들이 앞다퉈 비축한다.", 泰文="แก่นที่เกิดจากพลังวิญญาณรวมตัวในชั้นทองหยก อบอุ่นเป็นประกาย ตระกูลใหญ่ต่างกักตุน" } },
        { 6, new 语言Key(){ 简体中文="紫晶幻层独有的幻髓，流光变幻不定，是炼制幻术法宝与高阶阵盘的珍材。", 繁体中文="紫晶幻層獨有的幻髓，流光變幻不定，是煉製幻術法寶與高階陣盤的珍材。", 英文="Illusion marrow unique to the amethyst layer. Shifting light; a rare material for illusion artifacts and high-tier arrays.", 日文="紫晶幻層だけの幻髄。流光が揺れ動き、幻術法宝や高階陣盤を錬る貴重材だ。", 韩文="자정 환층에만 있는 환수. 유광이 변하며, 환술 법기와 고급 진반을 만드는 진귀한 재료다.", 泰文="แก่นภาพลวงเฉพาะชั้นผลึกม่วง แสงเปลี่ยนตลอด เป็นวัสดุล้ำค่าสำหรับหลอม法器ภาพลวงและแผงค่ายชั้นสูง" } },
        { 7, new 语言Key(){ 简体中文="地火熔层经万年地火淬炼而成的熔晶，内蕴地火之力，唯有大能方能开采。", 繁体中文="地火熔層經萬年地火淬煉而成的熔晶，內蘊地火之力，唯有大能方能開採。", 英文="Crystal forged by ten thousand years of earthfire in the molten layer, holding earthfire power; only great cultivators can mine it.", 日文="地火熔層で万年の地火に鍛えられた熔晶。地火の力を秘め、大能のみ採掘できる。", 韩文="지화 용층에서 만년의 지화로 단련된 용정. 지화의 힘을 담아 대능만이 채굴할 수 있다.", 泰文="ผลึกหลอมที่ผ่านไฟใต้ดินหมื่นปีในชั้นหลอมไฟ มีพลังไฟใต้ดิน มีแต่ผู้ยิ่งใหญ่จึงขุดได้" } },
        { 8, new 语言Key(){ 简体中文="深渊暗层独有的暗金，不反光、不显灵，却沉重如岳，矿工称之为\"哑金\"。", 繁体中文="深淵暗層獨有的暗金，不反光、不顯靈，卻沉重如岳，礦工稱之為「啞金」。", 英文="Dark gold unique to the abyss layer. It reflects no light nor shows spirit, yet weighs like a mountain; miners call it \"dumb gold\".", 日文="深淵暗層だけの暗金。光も霊も放たず、山のように重い。鉱夫は「唖金」と呼ぶ。", 韩文="심연 암층에만 있는 암금. 빛도 영기도 없지만 산처럼 무거워 광부들은 \"벙어리 금\"이라 부른다.", 泰文="ทองมืดเฉพาะชั้นเหวลึก ไม่สะท้อนแสงไม่สำแดงวิญญาณ แต่หนักดั่งภูเขา คนขุดแร่เรียก \"ทองใบ้\"" } },
        { 9, new 语言Key(){ 简体中文="归墟混元层中混元之气凝结而成的奇石，纵是仙门大宗也视之为镇派之宝。", 繁体中文="歸墟混元層中混元之氣凝結而成的奇石，縱是仙門大宗也視之為鎮派之寶。", 英文="Strange stone condensed from primordial qi in the Guixu layer; even great immortal sects treasure it as a guardian relic.", 日文="帰墟混元層で混元の気が凝った奇石。仙門の大宗でも鎮派の宝とする。", 韩文="귀허 혼원층에서 혼원의 기가 응결된 기석. 선문 대종도 진파의 보물로 여긴다.", 泰文="หินประหลาดที่พลัง혼원รวมตัวในชั้นเกยซู แม้แต่สำนักเซียนใหญ่ยังถือเป็นสมบัติประจำสำนัก" } },
        { 10, new 语言Key(){ 简体中文="太初本源层的最深处，天地未开时的一缕本源之力凝成此晶，得之可窥大道。", 繁体中文="太初本源層的最深處，天地未開時的一縷本源之力凝成此晶，得之可窺大道。", 英文="Deepest part of the Taichu origin layer, where a thread of origin power from before heaven and earth formed this crystal; obtaining it grants a glimpse of the Dao.", 日文="太初本源層の最深部、天地未開の頃の本源の力が凝った晶。得れば大道を窺える。", 韩文="태초 본원층 가장 깊은 곳, 천지가 열리기 전 본원의 힘이 응결된 정. 얻으면 대도를 엿볼 수 있다.", 泰文="ส่วนลึกสุดของชั้นต้นกำเนิดไท่ชู พลังต้นกำเนิดก่อนฟ้าแผ่นดินเกิดรวมเป็นผลึกนี้ ผู้ได้มาสามารถเห็นเต๋า" } },
    };

    public static string Get多语言灵矿名称(int 层数)
    {
        if (PlayerData.S.当前语言 == 语言Type.简体中文)
            return 灵矿配置表.TryGetValue(层数, out var 配置) ? 配置.名称 : "";

        if (灵矿名多语言原文.TryGetValue(层数, out var key) && key != null)
        {
            string 名称 = 取多语言(key);
            if (!string.IsNullOrEmpty(名称)) return 名称;
        }
        return 灵矿配置表.TryGetValue(层数, out var 回退) ? 回退.名称 : "";
    }

    public static string Get多语言灵矿介绍(int 层数)
    {
        if (PlayerData.S.当前语言 == 语言Type.简体中文)
            return 灵矿配置表.TryGetValue(层数, out var 配置) ? 配置.介绍 : "";

        if (灵矿介绍多语言原文.TryGetValue(层数, out var key) && key != null)
        {
            string 介绍 = 取多语言(key);
            if (!string.IsNullOrEmpty(介绍)) return 介绍;
        }
        return 灵矿配置表.TryGetValue(层数, out var 回退) ? 回退.介绍 : "";
    }
    public static Dictionary<int, 灵矿配置> 灵矿配置表 = new Dictionary<int, 灵矿配置>()
    {
        {
            1, new 灵矿配置
            {
                阶数 = 1,
                名称 = "黑土灵石",
                介绍 = "黑土浅层中凝结的粗浅灵石，杂质颇多。",
                价格 = 150f,
            }
        },
        {
            2, new 灵矿配置
            {
                阶数 = 2,
                名称 = "岩石灵髓",
                介绍 = "岩石矿层深处孕育的灵髓，质地坚硬，是寻常矿工赖以糊口的矿料。",
                价格 = 500f,
            }
        },
        {
            3, new 灵矿配置
            {
                阶数 = 3,
                名称 = "赤铜灵砂",
                介绍 = "赤铜矿层伴生的灵砂，色泽赤红如火，磨碎后可炼器，矿市之中颇为抢手。",
                价格 = 2000f,
            }
        },
        {
            4, new 灵矿配置
            {
                阶数 = 4,
                名称 = "玄铁灵矿",
                介绍 = "玄铁深层所出的灵矿，沉重异常，是打造中品法器的上佳材料。",
                价格 = 10000f,
            }
        },
        {
            5, new 灵矿配置
            {
                阶数 = 5,
                名称 = "金玉灵精",
                介绍 = "金玉灵层中灵气凝聚而成的精华，温润生辉，多为世家争相囤积之物。",
                价格 = 50000f,
            }
        },
        {
            6, new 灵矿配置
            {
                阶数 = 6,
                名称 = "紫晶幻髓",
                介绍 = "紫晶幻层独有的幻髓，流光变幻不定，是炼制幻术法宝与高阶阵盘的珍材。",
                价格 = 300000f,
            }
        },
        {
            7, new 灵矿配置
            {
                阶数 = 7,
                名称 = "地火熔晶",
                介绍 = "地火熔层经万年地火淬炼而成的熔晶，内蕴地火之力，唯有大能方能开采。",
                价格 = 1500000f,
            }
        },
        {
            8, new 灵矿配置
            {
                阶数 = 8,
                名称 = "深渊暗金",
                介绍 = "深渊暗层独有的暗金，不反光、不显灵，却沉重如岳，矿工称之为\"哑金\"。",
                价格 = 8000000f,
            }
        },
        {
            9, new 灵矿配置
            {
                阶数 = 9,
                名称 = "归墟混元石",
                介绍 = "归墟混元层中混元之气凝结而成的奇石，纵是仙门大宗也视之为镇派之宝。",
                价格 = 40000000f,
            }
        },
        {
            10, new 灵矿配置
            {
                阶数 = 10,
                名称 = "太初本源晶",
                介绍 = "太初本源层的最深处，天地未开时的一缕本源之力凝成此晶，得之可窥大道。",
                价格 = 200000000f,
            }
        },
    };

    public static float 基础挖宝箱年数 = 0.2f;
    public static float 基础每道年固定收益 = 3000;
    public static float 基础每道年挖掘米数 = 80;
    public static float 基础每道年增加经验 = 100;
    public static float 随机最小区间 = 0.7f;//矿工
    public static float 随机最大区间 = 1.3f;
    public static float 装备随机最小区间 = 0.65f;//装备
    public static float 装备随机最大区间 = 1.35f;
    public static float 其余矿工倍数 = 2f;
    public static float 均衡矿工倍数 = 1.25f;
    public static float 词条概率 = 15;

    public static Dictionary<int, float> 土层挖宝时间倍数 = new Dictionary<int, float>()
    {
        { 1, 1 },
        { 2, 2 },
        { 3, 5f },
        { 4, 13f },
        { 5, 35f },
        { 6, 110f },
        { 7, 500f },
        { 8, 3000f },
        { 9, 30000f },
        { 10, 500000f },
    };

public static List<string> 矿工名称List = new List<string>()
{
    // ===== 100 个两字 =====
    "凌寒", "萧然", "叶尘", "顾北", "沈墨", "陆玄", "楚风", "江澈", "林渊", "苏夜",
    "秦朗", "白羽", "洛衡", "云策", "谢珩", "韩煜", "温岐", "宋澜", "裴晏", "卫峥",
    "许沧", "方朔", "程砚", "邵陵", "唐渡", "傅霄", "蒋陌", "杜衡", "阮溪", "魏然",
    "齐曜", "尹川", "霍青", "孟迟", "段誉", "卢照", "高珩", "夏岚", "钟离", "严冽",
    "贺兰", "龙渊", "凤仪", "慕容", "欧阳", "司马", "上官", "诸葛", "东方", "独孤",
    "南宫", "西门", "轩辕", "公孙", "令狐", "皇甫", "尉迟", "长孙", "宇文", "司徒",
    "申屠", "太史", "端木", "百里", "呼延", "东郭", "南门", "北堂", "西陵", "中行",
    "澹台", "公冶", "宗政", "濮阳", "淳于", "单于", "赫连", "拓跋", "鲜于", "闾丘",
    "子车", "颛孙", "巫马", "公西", "漆雕", "乐正", "壤驷", "公良", "宰父", "谷梁",
    "晋楚", "闫法", "汝鄢", "涂钦", "段干", "南荣", "第五", "微生", "羊舌", "梁丘",

    // ===== 300 个三字 =====
    "顾北辰", "叶孤城", "陆沉舟", "萧无涯", "沈青崖", "楚云飞", "江照影", "林听风", "苏望舒", "秦关月",
    "白泽川", "叶凡", "云中鹤", "谢仙客", "韩非子", "温故知", "宋玉书", "裴航远", "卫庄生", "许由心",
    "方外士", "程门雪", "邵平瓜", "唐突西", "傅说岩", "蒋干云", "韩立", "阮籍啸", "魏武鞭", "齐物论",
    "尹喜关", "霍去病", "孟尝君", "段玉裁", "卢仝茶", "高渐离", "夏禹王", "钟馗剑", "严光钓", "贺铸词",
    "龙且勇", "凤雏才", "慕白首", "欧冶子", "司南指", "上善水", "诸健行", "东君令", "独钓雪", "南星耀",
    "西子湖", "轩窗月", "公瑾瑾", "令仪容", "皇舆图", "尉缭子", "长庚星", "宇文化", "司晨鸡", "申生孝",
    "太清境", "端方士", "百川海", "呼风雀", "东篱菊", "南山寿", "北冥鱼", "西昆玉", "中流柱", "澹泊志",
    "公明灯", "宗元柳", "濮上音", "淳风朴", "单骑走", "赫曦光", "拓荒牛", "鲜克有", "闾巷深", "子衿青",
    "颛顼帝", "端居正", "巫山云", "公休沐", "漆园吏", "乐天派", "壤父歌", "公输巧", "宰予昼", "谷雨茶",
    "晋阳城", "闫闾里", "汝南月", "涂山氏", "段桥柳", "东野旷", "南华经", "第五伦", "微之诗", "羊角风",
    "梁父吟", "左思赋", "东阿王", "西蜀道", "南浦云", "北固楼", "夏口渡", "万石君", "闻韶乐", "赫日明",
    "皇天厚", "澹然心", "公田禾", "公度尺", "宗周礼", "濮水钓", "淳朴风", "单父琴", "太和春", "申白辩",
    "公沙穆", "仲尼师", "钟山雨", "长卿赋", "宇内清", "司农谷", "鲜卑骑", "空同山", "闾阎扑", "子产仁",
    "亓官礼", "司城守", "仉氏训", "子渊乐", "颛民安", "端直行", "巫咸卜", "公叔文", "漆身吞", "乐正音",
    "壤土沃", "公若愚", "拓落志", "夹谷会", "宰国政", "谷口耕", "段氏礼", "百里奚", "东胡马", "南越王",
    "呼韩邪", "归雁门", "羊续悬", "微子启", "梁鸿案", "左慈术", "东皇太", "西王母", "南伯子", "公玉带",
    "公祖句", "公夏首", "南史笔", "北史书", "东史简", "西史册", "南燕王", "北燕王", "东燕王", "西燕王",
    "南郑伯", "北郑伯", "东郑伯", "西郑伯", "上郑伯", "下郑伯", "左郑伯", "右郑伯", "前郑伯", "后郑伯",
    "太祝祷", "太史书", "太傅训", "仲父言", "叔父教", "季父诲", "孟父训", "公父语", "王父命", "长父令",
    "宇文泰", "慕容冲", "独孤信", "南宫适", "东方朔", "西门豹", "轩辕辙", "令狐楚", "凌虚子", "萧逸才",
    "叶擎天", "顾瞻前", "沈潜渊", "陆游诗", "楚辞章", "江淹笔", "林逋梅", "苏武魂", "秦观词", "白起兵",
    "洛滨赋", "云台将", "谢安棋", "韩愈文", "温峤玉", "宋慈案", "裴度印", "卫青骑", "许逊剑", "方腊旗",
    "程颐理", "邵雍数", "唐寅画", "傅山医", "蒋琬才", "杜牧诗", "阮咸琴", "魏征谏", "齐桓霸", "尹文辩",
    "霍光辅", "孟轲仁", "段颎将", "卢植儒", "高适诗", "夏竦谋", "钟繇书", "严助策", "贺循礼", "龙城将",
    "凤翔舞", "慕荣华", "欧鹭盟", "司牧守", "上宫雅", "诸冯耕", "东陵瓜", "独步天", "南冠客", "西冷印",
    "轩冕贵", "公车书", "令名远", "皇路清", "尉候望", "长亭晚", "宇文化", "司契信", "申旦明", "太初元",
    "端冕正", "百越地", "呼卢喝", "东作耕", "南讹化", "北朔雪", "西成收", "中正衡", "澹荡风", "公庭断",
    "宗匠手", "濮达道", "淳厚德", "单阏岁", "赫怒威", "拓提山", "鲜食味", "闾左居", "子墨守", "颛蒙开",
    "端策谋", "巫祝祷", "公族亲", "漆书经", "乐职守", "壤歌谣", "公忠义", "宰木拱", "谷风清", "晋贤士",
    "闫闾门", "汝坟诗", "涂轨正", "段干木", "东郭履", "南郭竽", "第五伦", "微生高", "凌霜剑", "萧瑟秋",

    // ===== 100 个四字 =====
    "凌寒傲雪", "萧然物外", "叶尘不染", "顾北望南", "沈墨成川", "陆玄问道", "楚风拂柳", "江澈见底", "林渊听泉", "苏夜观星",
    "秦朗照月", "白羽凌空", "洛衡持正", "云策千里", "谢珩鸣玉", "韩煜生辉", "温岐守拙", "宋澜观海", "裴晏临风", "卫峥立雪",
    "许沧踏浪", "方朔偷桃", "程砚磨墨", "邵陵怀古", "唐渡横舟", "傅霄冲汉", "蒋陌寻幽", "杜衡采芝", "阮溪钓月", "魏然独立",
    "齐曜东方", "尹川赴海", "霍青踏岳", "孟迟待旦", "段誉凌波", "卢照邻家", "高珩击磬", "夏岚出岫", "钟离抱朴", "严冽凝霜",
    "贺兰牧马", "龙渊藏剑", "凤仪栖梧", "慕容复国", "欧阳修文", "司马长卿", "上官婉儿", "诸葛观星", "东方既白", "独孤求败",
    "南宫问天", "西门吹雪", "轩辕黄帝", "公孙大娘", "令狐冲虚", "皇甫嵩岳", "尉迟敬德", "长孙无忌", "宇文成都", "司徒空明",
    "申屠裂石", "太史公书", "端木遗风", "百里挑一", "呼延灼灼", "东郭先生", "南门守正", "北堂萱草", "西陵松柏", "中行说客",
    "澹台灭明", "公冶长鸣", "宗政怀远", "濮阳兴雨", "淳于缇萦", "单于射雕", "赫连勃勃", "拓跋珪璋", "鲜于仲通", "闾丘避世",
    "子车奄息", "颛孙师儒", "巫马施仁", "公西赤诚", "漆雕开明", "乐正子春", "壤驷赤心", "公良孺子", "宰父守约", "谷梁赤文"
};

public static 宝物属性 当前总宝物属性 => Get当前宝物属性();
public static float 星星加成 = 5;
public static float 月亮加成 = 40;
public static float 太阳加成 = 300;
public static float 钻石加成 = 2000;

public static float Get星级加成(int 星级)
{
    功法星级 功法星级 = 功法Config.Get功法星级(星级);
    float value = 0;
    value += 钻石加成 * 功法星级.钻石;
    value += 太阳加成 * 功法星级.太阳;
    value += 月亮加成 * 功法星级.月亮;
    value += 星星加成 * 功法星级.星星;
    return  value;
}

public static float Get矿工挖宝箱时间(矿工 矿工)
{
    var 属性 = Get矿工最终四维属性(矿工);
    return 基础挖宝箱年数*土层挖宝时间倍数[(int)Get当前层()] / (1f + 属性.挖宝时间 / 100f);
}
public static float Get矿工每道年增加经验(矿工 矿工)
{
    var 属性 = Get矿工最终四维属性(矿工);
    return 基础每道年增加经验 * (1f + 属性.成长速度 / 100f);
}
public static void 矿工挖宝()
{
    var 宝箱概率 = 宝箱品质概率配置[PlayerData.S.矿洞宝箱品质概率等级];
    float random = Random.Range(0, 100f);
    if (random < 宝箱概率.宝箱概率[2])
    {
        PlayerData.S.Set宝箱数量(宝箱品质.至尊, PlayerData.S.Get宝箱数量(宝箱品质.至尊)+1);
    }else if (random < 宝箱概率.宝箱概率[2] + 宝箱概率.宝箱概率[1])
    {
        PlayerData.S.Set宝箱数量(宝箱品质.卓越, PlayerData.S.Get宝箱数量(宝箱品质.卓越)+1);
    }
    else
    {
        PlayerData.S.Set宝箱数量(宝箱品质.普通, PlayerData.S.Get宝箱数量(宝箱品质.普通)+1);
    }
}
public static 宝物属性 Get宝物属性(Dictionary<int, 宝物> 宝物列表)
{
    宝物属性 宝物属性 = new 宝物属性();
    if (宝物列表 == null) return 宝物属性;
    foreach (var item in 宝物列表)
    {
        if (item.Value != null && item.Value.宝物Type != 宝物Type.None)
        {
            switch (item.Value.宝物Type)
            {
                case 宝物Type.加挖掘速度:
                    宝物属性.加挖掘速度+=Get宝物属性(item.Value.宝物Type,item.Value.QualityType)*(1f+PlayerData.S.宝物佩戴格子等级[item.Key]/100f);
                    break;
                case 宝物Type.加固定收益:
                    宝物属性.加固定收益+=Get宝物属性(item.Value.宝物Type,item.Value.QualityType)*(1f+PlayerData.S.宝物佩戴格子等级[item.Key]/100f);
                    break;
                case 宝物Type.加挖宝速度:
                    宝物属性.加挖宝速度+=Get宝物属性(item.Value.宝物Type,item.Value.QualityType)*(1f+PlayerData.S.宝物佩戴格子等级[item.Key]/100f);
                    break;
                case 宝物Type.加成长速度:
                    宝物属性.加成长速度+=Get宝物属性(item.Value.宝物Type,item.Value.QualityType)*(1f+PlayerData.S.宝物佩戴格子等级[item.Key]/100f);
                    break;
                case 宝物Type.加秀灵矿工成长速度:
                    宝物属性.加秀灵矿工成长速度+=Get宝物属性(item.Value.宝物Type,item.Value.QualityType)*(1f+PlayerData.S.宝物佩戴格子等级[item.Key]/100f);
                    break;
                case 宝物Type.加多宝矿工挖宝时间:
                    宝物属性.加多宝矿工挖宝时间+=Get宝物属性(item.Value.宝物Type,item.Value.QualityType)*(1f+PlayerData.S.宝物佩戴格子等级[item.Key]/100f);
                    break;
                case 宝物Type.加守脉矿工固定收益:
                    宝物属性.加守脉矿工固定收益+=Get宝物属性(item.Value.宝物Type,item.Value.QualityType)*(1f+PlayerData.S.宝物佩戴格子等级[item.Key]/100f);
                    break;
                case 宝物Type.加疾行矿工挖掘速度:
                    宝物属性.加疾行矿工挖掘速度+=Get宝物属性(item.Value.宝物Type,item.Value.QualityType)*(1f+PlayerData.S.宝物佩戴格子等级[item.Key]/100f);
                    break;
                case 宝物Type.挖宝概率两个白:
                    宝物属性.挖宝概率两个白+=Get宝物属性(item.Value.宝物Type,item.Value.QualityType)*(1f+PlayerData.S.宝物佩戴格子等级[item.Key]/100f);
                    break;
                case 宝物Type.灵矿价格上涨:
                    宝物属性.灵矿价格上涨+=Get宝物属性(item.Value.宝物Type,item.Value.QualityType)*(1f+PlayerData.S.宝物佩戴格子等级[item.Key]/100f);
                    break;
                case 宝物Type.装备效果:
                    宝物属性.装备效果+=Get宝物属性(item.Value.宝物Type,item.Value.QualityType)*(1f+PlayerData.S.宝物佩戴格子等级[item.Key]/100f);
                    break;
                case 宝物Type.刷新价格降低:
                    宝物属性.刷新价格降低+=Get宝物属性(item.Value.宝物Type,item.Value.QualityType)*(1f+PlayerData.S.宝物佩戴格子等级[item.Key]/100f);
                    break;
                case 宝物Type.装备分解增多:
                    宝物属性.装备分解增多+=Get宝物属性(item.Value.宝物Type,item.Value.QualityType)*(1f+PlayerData.S.宝物佩戴格子等级[item.Key]/100f);
                    break;
                case 宝物Type.解雇增多:
                    宝物属性.解雇增多+=Get宝物属性(item.Value.宝物Type,item.Value.QualityType)*(1f+PlayerData.S.宝物佩戴格子等级[item.Key]/100f);
                    break;
                case 宝物Type.招募价格:
                    宝物属性.招募价格+=Get宝物属性(item.Value.宝物Type,item.Value.QualityType)*(1f+PlayerData.S.宝物佩戴格子等级[item.Key]/100f);
                    break;
                case 宝物Type.等级效果:
                    宝物属性.等级效果+=Get宝物属性(item.Value.宝物Type,item.Value.QualityType)*(1f+PlayerData.S.宝物佩戴格子等级[item.Key]/100f);
                    break;
                case 宝物Type.升星效果:
                    宝物属性.升星效果+=Get宝物属性(item.Value.宝物Type,item.Value.QualityType)*(1f+PlayerData.S.宝物佩戴格子等级[item.Key]/100f);
                    break;
            }
        }
    }

    return 宝物属性;
}

public static Dictionary<int, 宝物> Get当前宝物方案()
{
    switch (PlayerData.S.当前宝物方案)
    {
        case 2: return PlayerData.S.方案二宝物;
        case 3: return PlayerData.S.方案三宝物;
        case 4: return PlayerData.S.方案四宝物;
        default: return PlayerData.S.方案一宝物;
    }
}

public static 宝物属性 Get当前宝物属性()
{
    return Get宝物属性(Get当前宝物方案());
}

public static string Get矿工名称(矿工类型 矿工类型)
{
    if (矿工类型 != 矿工类型.秀灵矿工)
    {
        return 矿工名称List[Random.Range(0,矿工名称List.Count)];
    }
    else
    {
        return 道场Config.女供奉名List[Random.Range(0, 道场Config.女供奉名List.Count)];
    }
}

public static float Get词条效果值(List<矿工词条类型> 矿工词条)
{
    if (矿工词条 == null || 矿工词条.Count == 0) return 100;

    Dictionary<矿工词条类型, int> 同名词条个数 = new Dictionary<矿工词条类型, int>();
    int 最大同名个数 = 0;
    foreach (var item in 矿工词条)
    {
        if (item == 矿工词条类型.None) continue;
        同名词条个数.TryGetValue(item, out int 个数);
        个数++;
        同名词条个数[item] = 个数;
        if (个数 > 最大同名个数) 最大同名个数 = 个数;
    }

    switch (最大同名个数)
    {
        case 1: return 100;
        case 2: return 200;
        case 3: return 400;
        default: return 0;
    }
}

public static 矿工词条类型 Get词条效果类型(List<矿工词条类型> 矿工词条)
{
    if (矿工词条 == null || 矿工词条.Count == 0) return 矿工词条类型.None;

    Dictionary<矿工词条类型, int> 同名词条个数 = new Dictionary<矿工词条类型, int>();
    矿工词条类型 最多词条 = 矿工词条类型.None;
    int 最大同名个数 = 0;
    foreach (var item in 矿工词条)
    {
        if (item == 矿工词条类型.None) continue;
        同名词条个数.TryGetValue(item, out int 个数);
        个数++;
        同名词条个数[item] = 个数;
        // 用严格大于，保证并列最多时返回最先出现的那个
        if (个数 > 最大同名个数)
        {
            最大同名个数 = 个数;
            最多词条 = item;
        }
    }

    return 最多词条;
}
public static 矿工 生成招募矿工(矿工类型 矿工类型, int 阶数, QualityType qualityType)
    {
        矿工 矿工 = new 矿工();
        矿工.name = 矿工类型string[矿工类型];
        矿工.QualityType = qualityType;
        List<矿工词条类型> 矿工词条 = new List<矿工词条类型>();
        for (int i = 0; i < 3; i++)
        {
            if (Random.Range(0f, 100f) < 词条概率)
            {
                矿工词条.Add((矿工词条类型)Random.Range(1,5));
            }
        }
        矿工.词条列表 = 矿工词条;
        四维属性 基础四维 = new 四维属性();
        基础四维.挖掘速度=矿工阶数基础四维属性[阶数].挖掘速度;
        基础四维.挖宝时间=矿工阶数基础四维属性[阶数].挖宝时间;
        基础四维.成长速度=矿工阶数基础四维属性[阶数].成长速度;
        基础四维.固定收益=矿工阶数基础四维属性[阶数].固定收益;
        float 词条挖掘速度 = 0;
        float 词条固定收益 = 0;
        float 词条挖宝速度 = 0;
        float 词条成长速度 = 0;
        float 词条效果 = 100;
        矿工词条类型 词条效果类型 = 矿工词条类型.None;
        if (矿工词条.Count >= 2)
        {
            词条效果 = Get词条效果值(矿工词条);
            词条效果类型 = Get词条效果类型(矿工词条);
        }
        foreach (var item in 矿工词条)
        {
            switch (item)
            {
                case 矿工词条类型.百分比加挖掘速度:
                    if (词条效果类型 == item)
                    {
                        词条挖掘速度+= Get矿工词条属性(item, qualityType)*词条效果/100f;
                    }
                    else
                    {
                        词条挖掘速度+= Get矿工词条属性(item, qualityType);
                    }
                    break;
                case 矿工词条类型.百分比加固定收益:
                    if (词条效果类型 == item)
                    {
                        词条固定收益+= Get矿工词条属性(item, qualityType)*词条效果/100f;
                    }
                    else
                    {
                        词条固定收益+= Get矿工词条属性(item, qualityType);
                    }                    break;
                case 矿工词条类型.百分比加挖宝速度:
                    if (词条效果类型 == item)
                    {
                        词条挖宝速度+= Get矿工词条属性(item, qualityType)*词条效果/100f;
                    }
                    else
                    {
                        词条挖宝速度+= Get矿工词条属性(item, qualityType);
                    }                    break;
                case 矿工词条类型.百分比加成长速度:
                    if (词条效果类型 == item)
                    {
                        词条成长速度+= Get矿工词条属性(item, qualityType)*词条效果/100f;
                    }
                    else
                    {
                        词条成长速度+= Get矿工词条属性(item, qualityType);
                    }                   
                    break;
            }
        }
        基础四维.挖掘速度 *= (1f+词条挖掘速度/100f);
        基础四维.固定收益 *= (1f+词条固定收益/100f);
        基础四维.挖宝时间 *= (1f+词条挖宝速度/100f);
        基础四维.成长速度 *= (1f+词条成长速度/100f);
        
        基础四维.固定收益 *= Random.Range(随机最小区间, 随机最大区间);
        基础四维.成长速度 *= Random.Range(随机最小区间, 随机最大区间);
        基础四维.挖宝时间 *= Random.Range(随机最小区间, 随机最大区间);
        基础四维.挖掘速度 *= Random.Range(随机最小区间, 随机最大区间);
        switch (矿工类型)
        {
            case 矿工类型.全脉矿工:
                基础四维.固定收益 *= 均衡矿工倍数;
                基础四维.成长速度 *= 均衡矿工倍数;
                基础四维.挖宝时间 *= 均衡矿工倍数;
                基础四维.挖掘速度 *= 均衡矿工倍数;
                break;
            case 矿工类型.多宝矿工:
                基础四维.挖宝时间 *= 其余矿工倍数;
                break;
            case 矿工类型.守脉矿工:
                基础四维.固定收益 *= 其余矿工倍数;
                break;
            case 矿工类型.疾行矿工:
                基础四维.挖掘速度 *= 其余矿工倍数;
                break;
            case 矿工类型.秀灵矿工:
                基础四维.成长速度 *= 其余矿工倍数;
                break;
        }
        switch (qualityType)
        {
            case QualityType.地品:
                基础四维.固定收益 *= 品质倍率[1];
                基础四维.成长速度 *= 品质倍率[1];
                基础四维.挖宝时间 *= 品质倍率[1];
                基础四维.挖掘速度 *= 品质倍率[1];
                break;
            case QualityType.宇品:
                基础四维.固定收益 *= 品质倍率[2];
                基础四维.成长速度 *= 品质倍率[2];
                基础四维.挖宝时间 *= 品质倍率[2];
                基础四维.挖掘速度 *= 品质倍率[2];
                break;
            case QualityType.洪品:
                基础四维.固定收益 *= 品质倍率[3];
                基础四维.成长速度 *= 品质倍率[3];
                基础四维.挖宝时间 *= 品质倍率[3];
                基础四维.挖掘速度 *= 品质倍率[3];
                break;
            case QualityType.荒品:
                基础四维.固定收益 *= 品质倍率[4];
                基础四维.成长速度 *= 品质倍率[4];
                基础四维.挖宝时间 *= 品质倍率[4];
                基础四维.挖掘速度 *= 品质倍率[4];
                break;
        }

        矿工.基础四维 = 基础四维;
        矿工.等级 = 1;
        矿工.护手 = null;
        矿工.星级 = 0;
        矿工.矿工类型 = 矿工类型;
        矿工.经验 = 0;
        矿工.稿子 = null;
        矿工.罗盘 = null;
        矿工.衣服 = null;
        矿工.阶数 = 阶数;
        矿工.name = 矿工类型string[矿工类型];
        return 矿工;
    }

    
    public static float 无暇倍率 = 2;

    
    public static 矿工装备 生成矿工装备(int 阶数, QualityType qualityType)
    {
        矿工装备 矿工装备 = new 矿工装备();
        矿工装备.QualityType = qualityType;
        矿工装备.阶数 = 阶数;
        矿工装备.矿工装备Type = (矿工装备Type)Random.Range(1, 5);
        // 复制一份配置值，避免随机加成直接改到静态配置表
        四维属性 配置四维 = 装备四维属性[阶数];
        四维属性 基础四维属性 = new 四维属性()
        {
            挖掘速度 = 配置四维.挖掘速度,
            固定收益 = 配置四维.固定收益,
            挖宝时间 = 配置四维.挖宝时间,
            成长速度 = 配置四维.成长速度,
        };
        bool 挖掘速度无暇 = Random.Range(0f, 100f) < 1f;
        bool 成长速度无暇 = Random.Range(0f, 100f) < 1f;
        bool 挖宝速度无暇 = Random.Range(0f, 100f) < 1f;
        bool 固定收益无暇 = Random.Range(0f, 100f) < 1f;
        if (!挖掘速度无暇) 基础四维属性.挖掘速度 *= Random.Range(装备随机最小区间, 装备随机最大区间);
        if (!挖宝速度无暇) 基础四维属性.挖宝时间 *= Random.Range(装备随机最小区间, 装备随机最大区间);
        if (!成长速度无暇) 基础四维属性.成长速度 *= Random.Range(装备随机最小区间, 装备随机最大区间);
        if (!固定收益无暇) 基础四维属性.固定收益 *= Random.Range(装备随机最小区间, 装备随机最大区间);
        switch (qualityType)
        {
            case QualityType.地品:
                基础四维属性.挖掘速度 *= 品质倍率[1];
                基础四维属性.挖宝时间 *= 品质倍率[1];
                基础四维属性.成长速度 *= 品质倍率[1];
                基础四维属性.固定收益 *= 品质倍率[1];
                break;
            case QualityType.宇品:
                基础四维属性.挖掘速度 *= 品质倍率[2];
                基础四维属性.挖宝时间 *= 品质倍率[2];
                基础四维属性.成长速度 *= 品质倍率[2];
                基础四维属性.固定收益 *= 品质倍率[2];
                break;
            case QualityType.洪品:
                基础四维属性.挖掘速度 *= 品质倍率[3];
                基础四维属性.挖宝时间 *= 品质倍率[3];
                基础四维属性.成长速度 *= 品质倍率[3];
                基础四维属性.固定收益 *= 品质倍率[3];
                break;
            case QualityType.荒品:
                基础四维属性.挖掘速度 *= 品质倍率[4];
                基础四维属性.挖宝时间 *= 品质倍率[4];
                基础四维属性.成长速度 *= 品质倍率[4];
                基础四维属性.固定收益 *= 品质倍率[4];
                break;
        }
        if (挖掘速度无暇) 基础四维属性.挖掘速度 *= 无暇倍率;
        if (成长速度无暇) 基础四维属性.成长速度 *= 无暇倍率;
        if (固定收益无暇) 基础四维属性.固定收益 *= 无暇倍率;
        if (挖宝速度无暇) 基础四维属性.挖宝时间 *= 无暇倍率;
        矿工装备.固定收益无暇 = 固定收益无暇;
        矿工装备.成长速度无暇 = 成长速度无暇;
        矿工装备.挖掘速度无暇 = 挖掘速度无暇;
        矿工装备.挖宝时间无暇 = 挖宝速度无暇;
        矿工装备.基础四维 = 基础四维属性;
        return 矿工装备;
    }

    public static 四维属性 四维属性相加(四维属性 四维属性1, 四维属性 四维属性2)
    {
        四维属性 四维属性 = new 四维属性();
        四维属性.挖掘速度 = 四维属性1.挖掘速度 + 四维属性2.挖掘速度;
        四维属性.固定收益 = 四维属性1.固定收益 + 四维属性2.固定收益;
        四维属性.挖宝时间 = 四维属性1.挖宝时间 + 四维属性2.挖宝时间;
        四维属性.成长速度 = 四维属性1.成长速度 + 四维属性2.成长速度;
        return 四维属性;
    }
    public static 四维属性 Get矿工最终四维属性(矿工 矿工)
    {
        四维属性 基础四维 = 矿工.基础四维;
        四维属性 装备四维属性 = new 四维属性();
        if (矿工.护手 != null) 装备四维属性 = 四维属性相加(装备四维属性,矿工.护手.基础四维);
        if (矿工.罗盘 != null) 装备四维属性 = 四维属性相加(装备四维属性,矿工.罗盘.基础四维);
        if (矿工.衣服 != null) 装备四维属性 = 四维属性相加(装备四维属性,矿工.衣服.基础四维);
        if (矿工.稿子 != null) 装备四维属性 = 四维属性相加(装备四维属性,矿工.稿子.基础四维);
        装备四维属性.挖掘速度 *= (1f + 当前总宝物属性.装备效果 / 100f);
        装备四维属性.成长速度 *= (1f + 当前总宝物属性.装备效果 / 100f);
        装备四维属性.固定收益 *= (1f + 当前总宝物属性.装备效果 / 100f);
        装备四维属性.挖宝时间 *= (1f + 当前总宝物属性.装备效果 / 100f);
        基础四维=四维属性相加(基础四维,装备四维属性);
        基础四维.挖掘速度*= (1f + 当前总宝物属性.加挖掘速度 / 100f);
        基础四维.固定收益*= (1f + 当前总宝物属性.加固定收益 / 100f);
        基础四维.成长速度*= (1f + 当前总宝物属性.加成长速度 / 100f);
        基础四维.挖宝时间*= (1f + 当前总宝物属性.加挖宝速度 / 100f);
        switch (矿工.矿工类型)
        {
            case 矿工类型.多宝矿工:
                基础四维.挖宝时间*= (1f + 当前总宝物属性.加多宝矿工挖宝时间 / 100f);
                break;
            case 矿工类型.秀灵矿工:
                基础四维.成长速度*= (1f + 当前总宝物属性.加秀灵矿工成长速度 / 100f);
                break;
            case 矿工类型.守脉矿工:
                基础四维.固定收益*= (1f + 当前总宝物属性.加守脉矿工固定收益 / 100f);
                break;
            case 矿工类型.疾行矿工:
                基础四维.挖掘速度*= (1f + 当前总宝物属性.加疾行矿工挖掘速度 / 100f);
                break;
        }
        基础四维.挖掘速度 *= 矿工等级挖掘固定倍率表[矿工.等级]*(1f+当前总宝物属性.等级效果/100f);
        基础四维.固定收益 *= 矿工等级挖掘固定倍率表[矿工.等级]*(1f+当前总宝物属性.等级效果/100f);
        
        基础四维.挖掘速度 *=(1f+Get星级加成(矿工.星级)/100f*(1f+当前总宝物属性.升星效果/100f));
        基础四维.固定收益 *=(1f+Get星级加成(矿工.星级)/100f*(1f+当前总宝物属性.升星效果/100f));

        
        return 基础四维;
    }

    public static float Get总挖掘速度()
    {
        float 挖掘速度 = 0;
        foreach (var item in PlayerData.S.矿工列表)
        {
            挖掘速度+=基础每道年挖掘米数 *(1f+Get矿工最终四维属性(item).挖掘速度/100f);
        }

        return 挖掘速度;
    }
    
    public static float Get总固定收益()
    {
        float 固定收益 = 0;
        foreach (var item in PlayerData.S.矿工列表)
        {
            固定收益+=基础每道年固定收益 *(1f+Get矿工最终四维属性(item).固定收益/100f);
        }

        return 固定收益;
    }
    public static List<float> 普通宝箱品质概率 = new List<float>() { 80, 20, 0, 0, 0 };
    public static List<float> 卓越宝箱品质概率 = new List<float>() { 17, 60, 20, 3, 0 };
    public static List<float> 至尊宝箱品质概率 = new List<float>() { 0, 0, 89, 10, 1 };


    public static List<float> 品质倍率 = new List<float>() { 1, 1.2f, 1.6f, 2.5f, 5f };

    public static List<float> 装备挖掘速度品质倍率 = new List<float>() { 1, 1.2f, 1.6f, 2.5f, 5f };
    public static List<float> 装备固定收益品质倍率 = new List<float>() { 1, 1.2f, 1.6f, 2.5f, 5f };
    public static List<float> 装备成长速度品质倍率 = new List<float>() { 1, 1.1f, 1.3f, 1.5f, 2f };
    public static List<float> 装备挖宝速度品质倍率 = new List<float>() { 1, 1.1f, 1.3f, 1.5f, 2f };

  
    private static 语言Key 装备K(string 简, string 繁, string 英, string 日, string 韩, string 泰)
    {
        return new 语言Key() { 简体中文 = 简, 繁体中文 = 繁, 英文 = 英, 日文 = 日, 韩文 = 韩, 泰文 = 泰 };
    }

    private static readonly Dictionary<矿工装备Type, 语言Key[]> 装备名称多语言原文 = new Dictionary<矿工装备Type, 语言Key[]>()
    {
        { 矿工装备Type.稿子, new 语言Key[]
            {
                null,
                装备K("锈铁镐", "鏽鐵鎬", "Rusty Iron Pick", "錆鉄鎬", "녹슨 철 곡괭이", "อีเต้อเหล็กขึ้นสนิม"),
                装备K("粗钢镐", "粗鋼鎬", "Rough Steel Pick", "粗鋼鎬", "조강 곡괭이", "อีเต้อเหล็กกล้าหยาบ"),
                装备K("玄铁镐", "玄鐵鎬", "Mystic Iron Pick", "玄鉄鎬", "현철 곡괭이", "อีเต้อเหล็กวิเศษ"),
                装备K("寒晶镐", "寒晶鎬", "Frost Crystal Pick", "寒晶鎬", "한정 곡괭이", "อีเต้อผลึกหนาว"),
                装备K("灵银镐", "靈銀鎬", "Spirit Silver Pick", "霊銀鎬", "영은 곡괭이", "อีเต้อเงินวิญญาณ"),
                装备K("赤炎镐", "赤炎鎬", "Crimson Flame Pick", "赤炎鎬", "적염 곡괭이", "อีเต้อเปลวแดง"),
                装备K("星陨镐", "星隕鎬", "Starfall Pick", "星隕鎬", "성운 곡괭이", "อีเต้อดาวตก"),
                装备K("紫霄破岳镐", "紫霄破岳鎬", "Purple Sky Mountain-Breaker Pick", "紫霄破岳鎬", "자소 파악 곡괭이", "อีเต้อทลายเขาพุราหิม"),
                装备K("太虚开天镐", "太虛開天鎬", "Taixu Sky-Opening Pick", "太虚開天鎬", "태허 개천 곡괭이", "อีเต้อเปิดฟ้าไท่ซู"),
                装备K("混沌辟地镐", "混沌辟地鎬", "Chaos Earth-Splitting Pick", "混沌辟地鎬", "혼돈 벽지 곡괭이", "อีเต้อแยกปฐพีเหวินตุ้น"),
            }
        },
        { 矿工装备Type.衣服, new 语言Key[]
            {
                null,
                装备K("粗布矿衣", "粗布礦衣", "Rough Cloth Mining Garb", "粗布鉱衣", "조포 광의", "ชุดเหมืองผ้าหยาบ"),
                装备K("牛皮矿袍", "牛皮礦袍", "Cowhide Mining Robe", "牛皮鉱袍", "우피 광포", "เสื้อเหมืองหนังวัว"),
                装备K("玄铁矿甲", "玄鐵礦甲", "Mystic Iron Ore Armor", "玄鉄鉱甲", "현철 광갑", "เกราะแร่เหล็กวิเศษ"),
                装备K("寒晶矿袍", "寒晶礦袍", "Frost Crystal Mining Robe", "寒晶鉱袍", "한정 광포", "เสื้อเหมืองผลึกหนาว"),
                装备K("灵银法袍", "靈銀法袍", "Spirit Silver Robe", "霊銀法袍", "영은 법포", "ชุด法师เงินวิญญาณ"),
                装备K("赤炎矿衣", "赤炎礦衣", "Crimson Flame Mining Garb", "赤炎鉱衣", "적염 광의", "ชุดเหมืองเปลวแดง"),
                装备K("星陨战袍", "星隕戰袍", "Starfall Battle Robe", "星隕戦袍", "성운 전포", "ชุดรบดาวตก"),
                装备K("紫霄灵甲", "紫霄靈甲", "Purple Sky Spirit Armor", "紫霄霊甲", "자소 영갑", "เกราะวิญญาณพุราหิม"),
                装备K("太虚道袍", "太虛道袍", "Taixu Daoist Robe", "太虚道袍", "태허 도포", "ชุดเต๋าไท่ซู"),
                装备K("混沌不灭衣", "混沌不滅衣", "Chaos Immortal Garb", "混沌不滅衣", "혼돈 불멸의", "ชุดอมตะเหวินตุ้น"),
            }
        },
        { 矿工装备Type.护手, new 语言Key[]
            {
                null,
                装备K("麻布护手", "麻布護手", "Hemp Gloves", "麻布護手", "마포 호수", "ถุงมือผ้าป่าน"),
                装备K("皮革护手", "皮革護手", "Leather Gloves", "皮革護手", "피혁 호수", "ถุงมือหนัง"),
                装备K("玄铁护手", "玄鐵護手", "Mystic Iron Gauntlets", "玄鉄護手", "현철 호수", "ถุงมือเหล็กวิเศษ"),
                装备K("寒晶护手", "寒晶護手", "Frost Crystal Gauntlets", "寒晶護手", "한정 호수", "ถุงมือผลึกหนาว"),
                装备K("灵银护手", "靈銀護手", "Spirit Silver Gauntlets", "霊銀護手", "영은 호수", "ถุงมือเงินวิญญาณ"),
                装备K("赤炎护手", "赤炎護手", "Crimson Flame Gauntlets", "赤炎護手", "적염 호수", "ถุงมือเปลวแดง"),
                装备K("星陨护手", "星隕護手", "Starfall Gauntlets", "星隕護手", "성운 호수", "ถุงมือดาวตก"),
                装备K("紫霄灵纹护手", "紫霄靈紋護手", "Purple Sky Spirit-Vein Gauntlets", "紫霄霊紋護手", "자소 영문 호수", "ถุงมือลายวิญญาณพุราหิม"),
                装备K("太虚缚龙护手", "太虛縛龍護手", "Taixu Dragon-Binding Gauntlets", "太虚縛龍護手", "태허 박룡 호수", "ถุงมือพันธมังกรไท่ซู"),
                装备K("混沌擒天护手", "混沌擒天護手", "Chaos Sky-Seizing Gauntlets", "混沌擒天護手", "혼돈 금천 호수", "ถุงมือคว้าฟ้าเหวินตุ้น"),
            }
        },
        { 矿工装备Type.罗盘, new 语言Key[]
            {
                null,
                装备K("木制寻脉盘", "木製尋脈盤", "Wooden Vein-Finding Compass", "木製尋脈盤", "목제 심맥반", "เข็มทิศไม้หาเส้นแร่"),
                装备K("铜制寻脉盘", "銅製尋脈盤", "Bronze Vein-Finding Compass", "銅製尋脈盤", "동제 심맥반", "เข็มทิศทองแดงหาเส้นแร่"),
                装备K("玄铁定脉盘", "玄鐵定脈盤", "Mystic Iron Vein-Locating Compass", "玄鉄定脈盤", "현철 정맥반", "เข็มทิศเหล็กวิเศษระบุเส้นแร่"),
                装备K("寒晶探脉盘", "寒晶探脈盤", "Frost Crystal Vein-Probing Compass", "寒晶探脈盤", "한정 탐맥반", "เข็มทิศผลึกหนาวสำรวจเส้นแร่"),
                装备K("灵银寻龙盘", "靈銀尋龍盤", "Spirit Silver Dragon-Seeking Compass", "霊銀尋龍盤", "영은 심룡반", "เข็มทิศเงินวิญญาณหามังกร"),
                装备K("赤炎辨脉盘", "赤炎辨脈盤", "Crimson Flame Vein-Reading Compass", "赤炎辨脈盤", "적염 변맥반", "เข็มทิศเปลวแดงจำแนกเส้นแร่"),
                装备K("星陨窥脉盘", "星隕窺脈盤", "Starfall Vein-Peering Compass", "星隕窺脈盤", "성운 규맥반", "เข็มทิศดาวตกส่องเส้นแร่"),
                装备K("紫霄通天盘", "紫霄通天盤", "Purple Sky Heaven-Reaching Compass", "紫霄通天盤", "자소 통천반", "เข็มทิศทะลุฟ้าพุราหิม"),
                装备K("太虚定乾坤盘", "太虛定乾坤盤", "Taixu Universe-Steadying Compass", "太虚定乾坤盤", "태허 정건곤반", "เข็มทิศกำหนดจักรวาลไท่ซู"),
                装备K("混沌衍天盘", "混沌衍天盤", "Chaos Heaven-Deriving Compass", "混沌衍天盤", "혼돈 연천반", "เข็มทิศคลี่ฟ้าเหวินตุ้น"),
            }
        },
    };

    /// <summary>矿工装备名：按当前语言即时返回；超出阶数取最高阶，缺失回退中文。</summary>
    public static string Get多语言装备名称(矿工装备Type type, int 阶数)
    {
        if (type == 矿工装备Type.None || 阶数 <= 0)
            return string.Empty;
        if (PlayerData.S.当前语言 == 语言Type.简体中文)
            return Get装备名称(type, 阶数);

        if (!装备名称多语言原文.TryGetValue(type, out var 表) || 表 == null || 表.Length == 0)
            return Get装备名称(type, 阶数);

        int 索引 = 阶数 >= 表.Length ? 表.Length - 1 : 阶数;
        var key = 表[索引];
        if (key == null)
            return Get装备名称(type, 阶数);

        string 名称 = 取多语言(key);
        return string.IsNullOrEmpty(名称) ? Get装备名称(type, 阶数) : 名称;
    }

    public static string Get装备名称(矿工装备Type type, int 阶数)
    {
        if (type == 矿工装备Type.None || 阶数 <= 0)
            return string.Empty;

        // 每种装备每一阶的独特名称，索引 = 阶数（1~10 阶）
        string[] 名称表;
        switch (type)
        {
            case 矿工装备Type.稿子:
                名称表 = new[]
                {
                    "", // 0 阶占位
                    "锈铁镐", // 1
                    "粗钢镐", // 2
                    "玄铁镐", // 3
                    "寒晶镐", // 4
                    "灵银镐", // 5
                    "赤炎镐", // 6
                    "星陨镐", // 7
                    "紫霄破岳镐", // 8
                    "太虚开天镐", // 9
                    "混沌辟地镐", // 10
                };
                break;

            case 矿工装备Type.衣服:
                名称表 = new[]
                {
                    "",
                    "粗布矿衣", // 1
                    "牛皮矿袍", // 2
                    "玄铁矿甲", // 3
                    "寒晶矿袍", // 4
                    "灵银法袍", // 5
                    "赤炎矿衣", // 6
                    "星陨战袍", // 7
                    "紫霄灵甲", // 8
                    "太虚道袍", // 9
                    "混沌不灭衣", // 10
                };
                break;

            case 矿工装备Type.护手:
                名称表 = new[]
                {
                    "",
                    "麻布护手", // 1
                    "皮革护手", // 2
                    "玄铁护手", // 3
                    "寒晶护手", // 4
                    "灵银护手", // 5
                    "赤炎护手", // 6
                    "星陨护手", // 7
                    "紫霄灵纹护手", // 8
                    "太虚缚龙护手", // 9
                    "混沌擒天护手", // 10
                };
                break;

            case 矿工装备Type.罗盘:
                名称表 = new[]
                {
                    "",
                    "木制寻脉盘", // 1
                    "铜制寻脉盘", // 2
                    "玄铁定脉盘", // 3
                    "寒晶探脉盘", // 4
                    "灵银寻龙盘", // 5
                    "赤炎辨脉盘", // 6
                    "星陨窥脉盘", // 7
                    "紫霄通天盘", // 8
                    "太虚定乾坤盘", // 9
                    "混沌衍天盘", // 10
                };
                break;

            default:
                return string.Empty;
        }

        if (阶数 >= 名称表.Length)
            return 名称表[名称表.Length - 1]; // 超出上限取最高阶

        return 名称表[阶数];
    }
    private static readonly Dictionary<矿工装备Type, 语言Key[]> 装备介绍多语言原文 = new Dictionary<矿工装备Type, 语言Key[]>()
    {
        { 矿工装备Type.稿子, new 语言Key[]
            {
                null,
                装备K("一把锈迹斑斑的铁镐，勉强能敲开浅层矿脉，是每个矿工起步的伙伴。", "一把鏽跡斑斑的鐵鎬，勉強能敲開淺層礦脈，是每個礦工起步的夥伴。", "A rust-covered iron pick that barely cracks shallow veins, the partner of every rookie miner.", "錆びだらけの鉄の鎬。浅い鉱脈を辛うじて砕け、全ての鉱夫の最初の相棒だ。", "녹슨 철 곡괭이. 얕은 광맥을 겨우 캘 수 있으며 모든 광부의 첫 동료다.", "อีเต้อเหล็กขึ้นสนิม เลาะได้แค่เส้นแร่ตื้น เป็นเพื่อนคู่แรกของคนขุดแร่ทุกคน"),
                装备K("粗钢锻造的矿镐，刃口结实耐用，足以应付常见的岩石与矿层。", "粗鋼鍛造的礦鎬，刃口結實耐用，足以應付常見的岩石與礦層。", "A pick forged from rough steel. Its sturdy edge handles common rock and ore layers with ease.", "粗鋼で鍛えた鉱鎬。刃は頑丈で、よくある岩石や鉱層なら十分に対応できる。", "조강으로 단조한 곡괭이. 날이 튼튼해 흔한 암석과 광층은 거뜬히 다룬다.", "อีเต้อหลอมจากเหล็กกล้าหยาบ คมแข็งทนทาน รับมือหินและชั้นแร่ทั่วไปได้สบาย"),
                装备K("玄铁打造的矿镐，沉重而锋利，破岩如切豆腐，深井作业也不在话下。", "玄鐵打造的礦鎬，沉重而鋒利，破岩如切豆腐，深井作業也不在話下。", "Forged of mystic iron, heavy and sharp. It cuts rock like tofu and handles deep-shaft work with ease.", "玄鉄製の鉱鎬。重く鋭く、岩を豆腐のように割り、深井戸作業も容易い。", "현철로 만든 곡괭이. 무겁고 날카로워 바위를 두부 베듯 깨며 깊은 갱 작업도 문제없다.", "อีเต้อเหล็กวิเศษ หนักและคม แหวกหินดั่งตัดเต้าหู้ ทำงานเหมืองลึกได้สบาย"),
                装备K("以寒晶为刃的矿镐，镐身透着寒气，敲击时能震裂坚硬矿脉。", "以寒晶為刃的礦鎬，鎬身透著寒氣，敲擊時能震裂堅硬礦脈。", "A pick bladed with frost crystal. Its body radiates cold, and each strike cracks hard veins.", "寒晶を刃とした鉱鎬。身から冷気が漂い、打撃で硬い鉱脈を震裂させる。", "한정을 날로 삼은 곡괭이. 몸에서 냉기가 풍기고, 내리치면 단단한 광맥이 갈라진다.", "อีเต้อใบมีดผลึกหนาว ตัวอีเต้อมีไอเย็น ฟันทีก็แตกร้าวเส้นแร่แข็ง"),
                装备K("灵银铸成的矿镐，隐隐有灵光流转，能感应地下矿脉的走向。", "靈銀鑄成的礦鎬，隱隱有靈光流轉，能感應地下礦脈的走向。", "Cast from spirit silver, faint spirit light flows within, sensing the direction of underground veins.", "霊銀で鋳た鉱鎬。かすかな霊光が流れ、地下鉱脈の向きを感じ取る。", "영은으로 주조한 곡괭이. 은은한 영광이 흐르며 지하 광맥의 방향을 감지한다.", "อีเต้อหล่อจากเงินวิญญาณ มีแสงวิญญาณไหลวน สัมผัสทิศทางเส้นแร่ใต้ดินได้"),
                装备K("赤炎矿镐，镐头炽热如焰，一击可熔开顽固矿层。", "赤炎礦鎬，鎬頭熾熱如焰，一擊可熔開頑固礦層。", "A crimson flame pick whose head burns like fire; one strike melts stubborn ore layers.", "赤炎の鉱鎬。頭部は炎のように熱く、一撃で頑固な鉱層を溶かす。", "적염 곡괭이. 머리가 불꽃처럼 뜨거워 한 방에 완고한 광층을 녹인다.", "อีเต้อเปลวแดง หัวร้อนดั่งเปลวไฟ ฟันครั้งเดียวก็หลอมชั้นแร่ดื้อได้"),
                装备K("星陨矿镐，以天外陨铁锻造，挥动时有星辉洒落，开山裂石。", "星隕礦鎬，以天外隕鐵鍛造，揮動時有星輝灑落，開山裂石。", "Forged from meteor iron, a starfall pick scatters starlight when swung, splitting mountains and boulders.", "星隕の鉱鎬。天外の隕鉄で鍛え、振れば星輝が降り注ぎ、山を裂き岩を砕く。", "성운 곡괭이. 천외 운철로 단조해 휘두르면 성휘가 흩날리며 산을 가르고 바위를 깬다.", "อีเต้อดาวตก หลอมจากเหล็กอุกกาบาต เหวี่ยงแล้วแสงดาวโปรย แยกภูเขาทุบหิน"),
                装备K("紫霄破岳镐，紫气缠绕，一镐落下可撼动山岳，是宗师级矿工的象征。", "紫霄破岳鎬，紫氣纏繞，一鎬落下可撼動山嶽，是宗師級礦工的象徵。", "Purple Sky Mountain-Breaker, wreathed in purple qi; one swing shakes mountains, the mark of a grandmaster miner.", "紫霄破岳鎬。紫気を纏い、一振りで山嶽を揺るがす、宗師級鉱夫の証。", "자소 파악 곡괭이. 자색 기운이 감돌고 한 번에 산악을 흔드니 종사급 광부의 상징이다.", "อีเต้อทลายเขาพุราหิม พันด้วยพลังม่วง ฟันครั้งเดียวสะเทือนภูเขา สัญลักษณ์คนขุดแร่ระดับปรมาจารย์"),
                装备K("太虚开天镐，镐身似有虚空之力，一挥便可开辟天地，掘穿万丈岩层。", "太虛開天鎬，鎬身似有虛空之力，一揮便可開闢天地，掘穿萬丈岩層。", "Taixu Sky-Opening Pick holds void power; one swing parts heaven and earth and pierces ten thousand fathoms of rock.", "太虚開天鎬。身に虚空の力が宿り、一振りで天地を開き、万丈の岩層を掘り抜く。", "태허 개천 곡괭이. 허공의 힘이 깃들어 한 번에 천지를 열고 만장 암층을 뚫는다.", "อีเต้อเปิดฟ้าไท่ซู มีพลังสุญญากาศ เหวี่ยงครั้งเดียวแยกฟ้าแผ่นดิน เจาะชั้นหินหมื่นวา"),
                装备K("混沌辟地镐，传说中开天辟地之器，握于手中，山河矿脉皆可一念而破。", "混沌辟地鎬，傳說中開天闢地之器，握於手中，山河礦脈皆可一念而破。", "Chaos Earth-Splitting Pick, a legendary tool of creation; held in hand, mountains, rivers and veins break at a thought.", "混沌辟地鎬。天地を開いた伝説の器で、握れば山河の鉱脈も一念で砕ける。", "혼돈 벽지 곡괭이. 천지를 연 전설의 도구로, 쥐면 산하의 광맥도 일념에 부서진다.", "อีเต้อแยกปฐพีเหวินตุ้น ตำนานเครื่องมือเปิดฟ้าแผ่นดิน ถือไว้แล้วภูเขาลำน้ำเส้นแร่แตกได้เพียงความคิด"),
            }
        },
        { 矿工装备Type.衣服, new 语言Key[]
            {
                null,
                装备K("粗布缝制的矿衣，能挡些尘土碎石，聊胜于无。", "粗布縫製的礦衣，能擋些塵土碎石，聊勝於無。", "A mining garb of rough cloth. It blocks some dust and gravel—better than nothing.", "粗布で縫った鉱衣。多少の塵や碎石を防げる、ないよりましだ。", "조포로 지은 광의. 먼지와 자갈을 조금 막아주니 없는 것보다 낫다.", "ชุดเหมืองผ้าหยาบ กันฝุ่นและหินกรวดได้บ้าง ดีกว่าไม่มี"),
                装备K("牛皮矿袍，耐磨抗刮，适合在碎石堆里摸爬滚打。", "牛皮礦袍，耐磨抗刮，適合在碎石堆裡摸爬滾打。", "A cowhide mining robe, wear- and scratch-resistant, made for crawling through rubble.", "牛皮の鉱袍。耐磨耗・耐傷に優れ、碎石の山で這い回るのに向く。", "우피 광포. 마모와 긁힘에 강해 자갈더미에서 뒹굴기에 알맞다.", "เสื้อเหมืองหนังวัว ทนต่อการเสียดสีและรอยขีด เหมาะกับการคลานในกองหิน"),
                装备K("玄铁矿甲，坚硬厚重，能抵御落石与矿洞中的意外冲击。", "玄鐵礦甲，堅硬厚重，能抵禦落石與礦洞中的意外衝擊。", "Mystic iron ore armor, hard and heavy, guards against falling rocks and sudden impacts in the mine.", "玄鉄鉱甲。硬く重く、落石や坑内の不意の衝撃を防ぐ。", "현철 광갑. 단단하고 무거워 낙석과 갱도 내 돌발 충격을 막는다.", "เกราะแร่เหล็กวิเศษ แข็งและหนัก กันหินถล่มและแรงกระแทกในเหมือง"),
                装备K("寒晶矿袍，衣料沁凉，可隔绝地底酷热与矿火侵袭。", "寒晶礦袍，衣料沁涼，可隔絕地底酷熱與礦火侵襲。", "A frost crystal robe with cooling fabric that wards off underground heat and ore fire.", "寒晶鉱袍。生地が涼しく、地底の酷熱や鉱火の侵襲を遮る。", "한정 광포. 옷감이 서늘해 지하의 혹열과 광화 침습을 막는다.", "เสื้อเหมืองผลึกหนาว เนื้อผ้าเย็นสบาย กันความร้อนใต้ดินและไฟแร่"),
                装备K("灵银法袍，银纹流转，能抵御矿脉中溢出的浊气。", "靈銀法袍，銀紋流轉，能抵禦礦脈中溢出的濁氣。", "A spirit silver robe with flowing silver patterns that resists turbid qi leaking from veins.", "霊銀法袍。銀の紋が流れ、鉱脈から溢れる濁気を防ぐ。", "영은 법포. 은빛 무늬가 흐르며 광맥에서 새는 탁기를 막는다.", "ชุด法师เงินวิญญาณ ลายเงินไหลวน กันพลังขุ่นที่ล้นจากเส้นแร่"),
                装备K("赤炎矿衣，衣上隐有火纹，可抗高温与熔岩热浪。", "赤炎礦衣，衣上隱有火紋，可抗高溫與熔岩熱浪。", "A crimson flame garb with hidden fire patterns, resisting high heat and lava waves.", "赤炎鉱衣。衣に火紋が隠れ、高温と溶岩の熱波に耐える。", "적염 광의. 옷에 화문이 숨어 고온과 용암 열파를 견딘다.", "ชุดเหมืองเปลวแดง มีลายไฟซ่อนอยู่ ทนความร้อนสูงและคลื่นลาวา"),
                装备K("星陨战袍，陨铁丝织成，坚韧异常，星辉护体。", "星隕戰袍，隕鐵絲織成，堅韌異常，星輝護體。", "A starfall battle robe woven from meteor iron threads, exceptionally tough, shielded by starlight.", "星隕戦袍。隕鉄糸で織られ、極めて強靱で星輝が身を守る。", "성운 전포. 운철사로 짜여 매우 질기고 성휘가 몸을 지킨다.", "ชุดรบดาวตก ทอจากเส้นเหล็กอุกกาบาต เหนียวเป็นพิเศษ แสงดาวคุ้มกาย"),
                装备K("紫霄灵甲，紫气护身，能挡下深层矿洞中的灵气冲击。", "紫霄靈甲，紫氣護身，能擋下深層礦洞中的靈氣衝擊。", "Purple Sky spirit armor, guarded by purple qi, blocks spirit-qi impacts in deep mines.", "紫霄霊甲。紫気が身を守り、深層坑道の霊気衝撃を防ぐ。", "자소 영갑. 자색 기운이 몸을 지켜 심층 갱도의 영기 충격을 막는다.", "เกราะวิญญาณพุราหิม พลังม่วงคุ้มกาย กันแรงกระแทกพลังวิญญาณในเหมืองลึก"),
                装备K("太虚道袍，衣袂飘飘却坚不可摧，虚空之力护住周身。", "太虛道袍，衣袂飄飄卻堅不可摧，虛空之力護住周身。", "A Taixu Daoist robe, flowing yet indestructible, void power shields the whole body.", "太虚道袍。裾はなびけども破れず、虚空の力が全身を守る。", "태허 도포. 옷자락은 나부끼나 부서지지 않고 허공의 힘이 온몸을 지킨다.", "ชุดเต๋าไท่ซู ชายผ้าพลิ้วแต่มิอาจทำลาย พลังสุญญากาศคุ้มทั้งกาย"),
                装备K("混沌不灭衣，传说穿之可避万劫，矿洞崩塌亦难伤分毫。", "混沌不滅衣，傳說穿之可避萬劫，礦洞崩塌亦難傷分毫。", "The Chaos Immortal Garb is said to avert all calamities; even a mine collapse cannot scratch it.", "混沌不滅衣。着れば万劫を避け、坑道崩落でも傷ひとつ負わないという。", "혼돈 불멸의. 입으면 만겁을 피하고 갱도 붕괴에도 상처 하나 없다고 전한다.", "ชุดอมตะเหวินตุ้น ว่ากันว่าสวมแล้วพ้นภัยหมื่น劫 เหมืองถล่มก็ไม่อาจทำอันตราย"),
            }
        },
        { 矿工装备Type.护手, new 语言Key[]
            {
                null,
                装备K("麻布护手，简单裹住双手，防止磨破皮肉。", "麻布護手，簡單裹住雙手，防止磨破皮肉。", "Hemp gloves that simply wrap the hands, keeping skin from being rubbed raw.", "麻布護手。手を簡単に包み、皮が擦りむけるのを防ぐ。", "마포 호수. 손을 간단히 감싸 살갗이 벗겨지는 것을 막는다.", "ถุงมือผ้าป่าน ห่อมืออย่างง่าย กันผิวถลอก"),
                装备K("皮革护手，柔韧贴合，握镐时更稳当。", "皮革護手，柔韌貼合，握鎬時更穩當。", "Leather gloves, supple and snug, for a steadier grip on the pick.", "皮革護手。柔軟で密着し、鎬を握るときより安定する。", "피혁 호수. 유연하게 밀착되어 곡괭이를 더 안정적으로 쥔다.", "ถุงมือหนัง นุ่มและกระชับ จับอีเต้อมั่นคงขึ้น"),
                装备K("玄铁护手，铁甲护指，能挡住飞溅的碎石。", "玄鐵護手，鐵甲護指，能擋住飛濺的碎石。", "Mystic iron gauntlets with armored fingers that block flying gravel.", "玄鉄護手。鉄甲が指を守り、飛び散る碎石を防ぐ。", "현철 호수. 철갑이 손가락을 지켜 튀는 자갈을 막는다.", "ถุงมือเหล็กวิเศษ หุ้มนิ้วด้วยเหล็ก กันหินกรวดกระเด็น"),
                装备K("寒晶护手，触手生凉，可缓解长时间挖矿的灼热。", "寒晶護手，觸手生涼，可緩解長時間挖礦的灼熱。", "Frost crystal gauntlets feel cool to the touch, easing the burn of long mining hours.", "寒晶護手。触れると涼しく、長時間の採掘の灼熱を和らげる。", "한정 호수. 만지면 서늘해 장시간 채굴의 열감을 덜어준다.", "ถุงมือผลึกหนาว สัมผัสเย็น ช่วยคลายความร้อนจากการขุดนาน"),
                装备K("灵银护手，灵光附于指节，挥镐时更省力。", "靈銀護手，靈光附於指節，揮鎬時更省力。", "Spirit silver gauntlets with spirit light on the knuckles, making every swing easier.", "霊銀護手。指の関節に霊光が宿り、鎬を振るのが楽になる。", "영은 호수. 손가락 마디에 영광이 깃들어 곡괭이질이 한결 수월하다.", "ถุงมือเงินวิญญาณ มีแสงวิญญาณที่ข้อนิ้ว เหวี่ยงอีเต้อได้ง่ายขึ้น"),
                装备K("赤炎护手，掌心隐有热力，握持炽热矿镐也不烫手。", "赤炎護手，掌心隱有熱力，握持熾熱礦鎬也不燙手。", "Crimson flame gauntlets with hidden heat in the palms; even a blazing pick does not burn.", "赤炎護手。掌に熱が隠れ、熱い鉱鎬を握っても火傷しない。", "적염 호수. 손바닥에 열이 숨어 뜨거운 곡괭이를 쥐어도 데지 않는다.", "ถุงมือเปลวแดง มีความร้อนซ่อนในฝ่ามือ จับอีเต้อร้อนก็ไม่ลวก"),
                装备K("星陨护手，陨铁打造，坚固轻巧，挥动如风。", "星隕護手，隕鐵打造，堅固輕巧，揮動如風。", "Starfall gauntlets forged from meteor iron—sturdy yet light, swinging like the wind.", "星隕護手。隕鉄製で頑丈かつ軽く、風のように振れる。", "성운 호수. 운철로 만들어 단단하면서 가벼워 바람처럼 휘두른다.", "ถุงมือดาวตก หลอมจากเหล็กอุกกาบาต แข็งแรงเบา เหวี่ยงดั่งลม"),
                装备K("紫霄灵纹护手，灵纹缠绕指间，可引导矿脉灵气。", "紫霄靈紋護手，靈紋纏繞指間，可引導礦脈靈氣。", "Purple Sky spirit-vein gauntlets, with spirit patterns winding between the fingers to guide vein qi.", "紫霄霊紋護手。指の間に霊紋が絡み、鉱脈の霊気を導く。", "자소 영문 호수. 손가락 사이로 영문이 감겨 광맥의 영기를 이끈다.", "ถุงมือลายวิญญาณพุราหิม ลายวิญญาณพันรอบนิ้ว นำพลังวิญญาณเส้นแร่"),
                装备K("太虚缚龙护手，传说能缚住地底蛟龙之力，握力惊人。", "太虛縛龍護手，傳說能縛住地底蛟龍之力，握力驚人。", "Taixu dragon-binding gauntlets, said to bind the power of underground dragons, with astonishing grip.", "太虚縛龍護手。地底の蛟龍の力を縛るといわれ、握力は驚異的だ。", "태허 박룡 호수. 지하 교룡의 힘을 묶는다 전하며 악력이 놀랍다.", "ถุงมือพันธมังกรไท่ซู ว่ากันว่าพันพลังมังกรใต้ดินได้ แรงกำน่าทึ่ง"),
                装备K("混沌擒天护手，一双手可擒天揽地，挖矿如探囊取物。", "混沌擒天護手，一雙手可擒天攬地，挖礦如探囊取物。", "Chaos sky-seizing gauntlets—hands that grasp heaven and earth, mining as easily as reaching into a bag.", "混沌擒天護手。天を掴み地を抱く手で、採掘は袋から物を取るが如し。", "혼돈 금천 호수. 하늘을 붙잡고 땅을 끌어안는 손으로 채굴은 주머니 속 물건 꺼내기 같다.", "ถุงมือคว้าฟ้าเหวินตุ้น สองมือคว้าฟ้าฉวยปฐพี ขุดแร่ดั่งล้วงของในถุง"),
            }
        },
        { 矿工装备Type.罗盘, new 语言Key[]
            {
                null,
                装备K("木制寻脉盘，指针简陋，只能大概感知附近的矿脉。", "木製尋脈盤，指針簡陋，只能大概感知附近的礦脈。", "A wooden vein-finding compass with a crude needle that only roughly senses nearby veins.", "木製尋脈盤。指針は粗末で、近くの鉱脈を漠然と感じるだけだ。", "목제 심맥반. 바늘이 조잡해 근처 광맥을 대략적으로만 감지한다.", "เข็มทิศไม้หาเส้นแร่ เข็มหยาบ สัมผัสเส้นแร่ใกล้เคียงได้เพียงคร่าว ๆ"),
                装备K("铜制寻脉盘，刻度清晰，能较准确地指出矿脉方向。", "銅製尋脈盤，刻度清晰，能較準確地指出礦脈方向。", "A bronze vein-finding compass with clear markings that points out vein directions fairly accurately.", "銅製尋脈盤。目盛りが明瞭で、鉱脈の方角をかなり正確に指す。", "동제 심맥반. 눈금이 선명해 광맥 방향을 비교적 정확히 가리킨다.", "เข็มทิศทองแดงหาเส้นแร่ ขีดบอกชัด ชี้ทิศเส้นแร่ได้ค่อนข้างแม่น"),
                装备K("玄铁定脉盘，盘身沉稳，可锁定地下矿脉的位置。", "玄鐵定脈盤，盤身沉穩，可鎖定地下礦脈的位置。", "A mystic iron vein-locating compass, steady and heavy, able to lock onto underground veins.", "玄鉄定脈盤。盤は重厚で、地下鉱脈の位置を捉えられる。", "현철 정맥반. 몸체가 묵직해 지하 광맥 위치를 고정할 수 있다.", "เข็มทิศเหล็กวิเศษระบุเส้นแร่ ตัวหนักมั่นคง ล็อกตำแหน่งเส้นแร่ใต้ดินได้"),
                装备K("寒晶探脉盘，晶针灵敏，能探知深层矿脉的寒意。", "寒晶探脈盤，晶針靈敏，能探知深層礦脈的寒意。", "A frost crystal vein-probing compass with a sensitive crystal needle that detects the chill of deep veins.", "寒晶探脈盤。晶針が敏感で、深層鉱脈の冷気を探り当てる。", "한정 탐맥반. 수정 바늘이 예민해 심층 광맥의 냉기를 감지한다.", "เข็มทิศผลึกหนาวสำรวจเส้นแร่ เข็มผลึกไว สัมผัสไอเย็นเส้นแร่ลึกได้"),
                装备K("灵银寻龙盘，银针游走如龙，善寻大矿脉。", "靈銀尋龍盤，銀針游走如龍，善尋大礦脈。", "A spirit silver dragon-seeking compass whose silver needle roams like a dragon, adept at finding large veins.", "霊銀尋龍盤。銀針が龍のように巡り、大鉱脈を見つけるのが得意だ。", "영은 심룡반. 은침이 용처럼 누비며 큰 광맥을 잘 찾는다.", "เข็มทิศเงินวิญญาณหามังกร เข็มเงินแล่นดั่งมังกร เก่งในการหาเส้นแร่ใหญ่"),
                装备K("赤炎辨脉盘，以热辨矿，能区分不同矿种的脉络。", "赤炎辨脈盤，以熱辨礦，能區分不同礦種的脈絡。", "A crimson flame vein-reading compass that identifies ore by heat, distinguishing the veins of different ores.", "赤炎辨脈盤。熱で鉱を判じ、鉱種ごとの脈を区別する。", "적염 변맥반. 열로 광물을 판별해 광종별 맥을 구분한다.", "เข็มทิศเปลวแดงจำแนกเส้นแร่ ใช้ความร้อนจำแนกแร่ แยกเส้นแร่ต่างชนิดได้"),
                装备K("星陨窥脉盘，借星辉窥探地脉，矿藏分布一目了然。", "星隕窺脈盤，借星輝窺探地脈，礦藏分布一目了然。", "A starfall vein-peering compass that reads earth veins by starlight, showing ore distribution at a glance.", "星隕窺脈盤。星輝で地脈を覗き、鉱蔵の分布が一目で分かる。", "성운 규맥반. 성휘로 지맥을 살펴 광맥 분포가 한눈에 들어온다.", "เข็มทิศดาวตกส่องเส้นแร่ ใช้แสงดาวส่องดูเส้นแร่ใต้ดิน เห็นการกระจายแร่ในพริบตา"),
                装备K("紫霄通天盘，紫气通天，可感应方圆百里的矿脉走向。", "紫霄通天盤，紫氣通天，可感應方圓百里的礦脈走向。", "A purple sky heaven-reaching compass; its purple qi reaches the sky and senses veins within a hundred li.", "紫霄通天盤。紫気が天に通り、百里四方の鉱脈の向きを感じ取る。", "자소 통천반. 자색 기운이 하늘에 통하여 백 리 안 광맥의 방향을 감지한다.", "เข็มทิศทะลุฟ้าพุราหิม พลังม่วงทะลุฟ้า สัมผัสทิศทางเส้นแร่ในรัศมีร้อยลี้"),
                装备K("太虚定乾坤盘，盘转乾坤，能定地下矿脉之根本。", "太虛定乾坤盤，盤轉乾坤，能定地下礦脈之根本。", "A Taixu universe-steadying compass; as the plate turns, it fixes the very root of underground veins.", "太虚定乾坤盤。盤が乾坤を巡り、地下鉱脈の根本を定める。", "태허 정건곤반. 판이 건곤을 돌려 지하 광맥의 근본을 정한다.", "เข็มทิศกำหนดจักรวาลไท่ซู หมุนจานกำหนดจักรวาล วางรากเส้นแร่ใต้ดินได้"),
                装备K("混沌衍天盘，传说可衍算天地矿藏，一盘的指引胜过千军万马。", "混沌衍天盤，傳說可衍算天地礦藏，一盤的指引勝過千軍萬馬。", "A chaos heaven-deriving compass said to calculate all ore in heaven and earth; its guidance beats a thousand armies.", "混沌衍天盤。天地の鉱蔵を演算するといわれ、一盘の導きは千軍万馬に勝る。", "혼돈 연천반. 천지의 광물을 계산한다 전하며, 한 판의 안내가 천군만마를 이긴다.", "เข็มทิศคลี่ฟ้าเหวินตุ้น ว่ากันว่าคำนวณแร่ทั้งฟ้าแผ่นดินได้ แนะนำแผ่นเดียวชนะกองทัพมหึมา"),
            }
        },
    };

    /// <summary>矿工装备介绍：按当前语言即时返回；超出阶数取最高阶，缺失回退中文。</summary>
    public static string Get多语言装备介绍(矿工装备Type type, int 阶数)
    {
        if (type == 矿工装备Type.None || 阶数 <= 0)
            return string.Empty;
        if (PlayerData.S.当前语言 == 语言Type.简体中文)
            return Get装备介绍(type, 阶数);

        if (!装备介绍多语言原文.TryGetValue(type, out var 表) || 表 == null || 表.Length == 0)
            return Get装备介绍(type, 阶数);

        int 索引 = 阶数 >= 表.Length ? 表.Length - 1 : 阶数;
        var key = 表[索引];
        if (key == null)
            return Get装备介绍(type, 阶数);

        string 介绍 = 取多语言(key);
        return string.IsNullOrEmpty(介绍) ? Get装备介绍(type, 阶数) : 介绍;
    }

public static string Get装备介绍(矿工装备Type type, int 阶数)
{
    if (type == 矿工装备Type.None || 阶数 <= 0)
        return string.Empty;

    // 每种装备每一阶的独特介绍，索引 = 阶数（1~10 阶）
    string[] 介绍表;
    switch (type)
    {
        case 矿工装备Type.稿子:
            介绍表 = new[]
            {
                "", // 0 阶占位
                "一把锈迹斑斑的铁镐，勉强能敲开浅层矿脉，是每个矿工起步的伙伴。", // 1
                "粗钢锻造的矿镐，刃口结实耐用，足以应付常见的岩石与矿层。", // 2
                "玄铁打造的矿镐，沉重而锋利，破岩如切豆腐，深井作业也不在话下。", // 3
                "以寒晶为刃的矿镐，镐身透着寒气，敲击时能震裂坚硬矿脉。", // 4
                "灵银铸成的矿镐，隐隐有灵光流转，能感应地下矿脉的走向。", // 5
                "赤炎矿镐，镐头炽热如焰，一击可熔开顽固矿层。", // 6
                "星陨矿镐，以天外陨铁锻造，挥动时有星辉洒落，开山裂石。", // 7
                "紫霄破岳镐，紫气缠绕，一镐落下可撼动山岳，是宗师级矿工的象征。", // 8
                "太虚开天镐，镐身似有虚空之力，一挥便可开辟天地，掘穿万丈岩层。", // 9
                "混沌辟地镐，传说中开天辟地之器，握于手中，山河矿脉皆可一念而破。", // 10
            };
            break;

        case 矿工装备Type.衣服:
            介绍表 = new[]
            {
                "",
                "粗布缝制的矿衣，能挡些尘土碎石，聊胜于无。", // 1
                "牛皮矿袍，耐磨抗刮，适合在碎石堆里摸爬滚打。", // 2
                "玄铁矿甲，坚硬厚重，能抵御落石与矿洞中的意外冲击。", // 3
                "寒晶矿袍，衣料沁凉，可隔绝地底酷热与矿火侵袭。", // 4
                "灵银法袍，银纹流转，能抵御矿脉中溢出的浊气。", // 5
                "赤炎矿衣，衣上隐有火纹，可抗高温与熔岩热浪。", // 6
                "星陨战袍，陨铁丝织成，坚韧异常，星辉护体。", // 7
                "紫霄灵甲，紫气护身，能挡下深层矿洞中的灵气冲击。", // 8
                "太虚道袍，衣袂飘飘却坚不可摧，虚空之力护住周身。", // 9
                "混沌不灭衣，传说穿之可避万劫，矿洞崩塌亦难伤分毫。", // 10
            };
            break;

        case 矿工装备Type.护手:
            介绍表 = new[]
            {
                "",
                "麻布护手，简单裹住双手，防止磨破皮肉。", // 1
                "皮革护手，柔韧贴合，握镐时更稳当。", // 2
                "玄铁护手，铁甲护指，能挡住飞溅的碎石。", // 3
                "寒晶护手，触手生凉，可缓解长时间挖矿的灼热。", // 4
                "灵银护手，灵光附于指节，挥镐时更省力。", // 5
                "赤炎护手，掌心隐有热力，握持炽热矿镐也不烫手。", // 6
                "星陨护手，陨铁打造，坚固轻巧，挥动如风。", // 7
                "紫霄灵纹护手，灵纹缠绕指间，可引导矿脉灵气。", // 8
                "太虚缚龙护手，传说能缚住地底蛟龙之力，握力惊人。", // 9
                "混沌擒天护手，一双手可擒天揽地，挖矿如探囊取物。", // 10
            };
            break;

        case 矿工装备Type.罗盘:
            介绍表 = new[]
            {
                "",
                "木制寻脉盘，指针简陋，只能大概感知附近的矿脉。", // 1
                "铜制寻脉盘，刻度清晰，能较准确地指出矿脉方向。", // 2
                "玄铁定脉盘，盘身沉稳，可锁定地下矿脉的位置。", // 3
                "寒晶探脉盘，晶针灵敏，能探知深层矿脉的寒意。", // 4
                "灵银寻龙盘，银针游走如龙，善寻大矿脉。", // 5
                "赤炎辨脉盘，以热辨矿，能区分不同矿种的脉络。", // 6
                "星陨窥脉盘，借星辉窥探地脉，矿藏分布一目了然。", // 7
                "紫霄通天盘，紫气通天，可感应方圆百里的矿脉走向。", // 8
                "太虚定乾坤盘，盘转乾坤，能定地下矿脉之根本。", // 9
                "混沌衍天盘，传说可衍算天地矿藏，一盘的指引胜过千军万马。", // 10
            };
            break;

        default:
            return string.Empty;
    }

    if (阶数 >= 介绍表.Length)
        return 介绍表[介绍表.Length - 1]; // 超出上限取最高阶

    return 介绍表[阶数];
}
   

    public static float Get宝物属性(宝物Type 宝物Type, QualityType qualityType)
    {
        switch (宝物Type)
        {
            case 宝物Type.加挖掘速度:
                switch (qualityType)
                {
                    case QualityType.黄品:
                        return 10;
                    case QualityType.地品:
                        return 20;
                    case QualityType.宇品:
                        return 40;
                    case QualityType.洪品:
                        return 80;
                    case QualityType.荒品:
                        return 200;
                }

                break;

            case 宝物Type.加固定收益:
                switch (qualityType)
                {
                    case QualityType.黄品:
                        return 10;
                    case QualityType.地品:
                        return 20;
                    case QualityType.宇品:
                        return 40;
                    case QualityType.洪品:
                        return 80;
                    case QualityType.荒品:
                        return 200;
                }

                break;

            case 宝物Type.加挖宝速度:
                switch (qualityType)
                {
                    case QualityType.黄品:
                        return 10;
                    case QualityType.地品:
                        return 20;
                    case QualityType.宇品:
                        return 40;
                    case QualityType.洪品:
                        return 80;
                    case QualityType.荒品:
                        return 200;
                }

                break;

            case 宝物Type.加成长速度:
                switch (qualityType)
                {
                    case QualityType.黄品:
                        return 10;
                    case QualityType.地品:
                        return 20;
                    case QualityType.宇品:
                        return 40;
                    case QualityType.洪品:
                        return 80;
                    case QualityType.荒品:
                        return 200;
                }

                break;

            case 宝物Type.加秀灵矿工成长速度:
                switch (qualityType)
                {
                    case QualityType.黄品:
                        return 20;
                    case QualityType.地品:
                        return 40;
                    case QualityType.宇品:
                        return 80;
                    case QualityType.洪品:
                        return 150;
                    case QualityType.荒品:
                        return 500;
                }

                break;

            case 宝物Type.加多宝矿工挖宝时间:
                switch (qualityType)
                {
                    case QualityType.黄品:
                        return 20;
                    case QualityType.地品:
                        return 40;
                    case QualityType.宇品:
                        return 80;
                    case QualityType.洪品:
                        return 150;
                    case QualityType.荒品:
                        return 500;
                }

                break;


            case 宝物Type.加守脉矿工固定收益:
                switch (qualityType)
                {
                    case QualityType.黄品:
                        return 20;
                    case QualityType.地品:
                        return 40;
                    case QualityType.宇品:
                        return 80;
                    case QualityType.洪品:
                        return 150;
                    case QualityType.荒品:
                        return 500;
                }

                break;

            case 宝物Type.加疾行矿工挖掘速度:
                switch (qualityType)
                {
                    case QualityType.黄品:
                        return 20;
                    case QualityType.地品:
                        return 40;
                    case QualityType.宇品:
                        return 80;
                    case QualityType.洪品:
                        return 150;
                    case QualityType.荒品:
                        return 500;
                }

                break;

            case 宝物Type.挖宝概率两个白:
                switch (qualityType)
                {
                    case QualityType.黄品:
                        return 3;
                    case QualityType.地品:
                        return 6;
                    case QualityType.宇品:
                        return 10;
                    case QualityType.洪品:
                        return 15;
                    case QualityType.荒品:
                        return 25;
                }

                break;

            case 宝物Type.灵矿价格上涨:
                switch (qualityType)
                {
                    case QualityType.黄品:
                        return 10;
                    case QualityType.地品:
                        return 20;
                    case QualityType.宇品:
                        return 40;
                    case QualityType.洪品:
                        return 80;
                    case QualityType.荒品:
                        return 200;
                }

                break;

            case 宝物Type.装备效果:
                switch (qualityType)
                {
                    case QualityType.黄品:
                        return 5;
                    case QualityType.地品:
                        return 10;
                    case QualityType.宇品:
                        return 15;
                    case QualityType.洪品:
                        return 25;
                    case QualityType.荒品:
                        return 50;
                }

                break;

            case 宝物Type.刷新价格降低:
                switch (qualityType)
                {
                    case QualityType.黄品:
                        return 10;
                    case QualityType.地品:
                        return 20;
                    case QualityType.宇品:
                        return 30;
                    case QualityType.洪品:
                        return 50;
                    case QualityType.荒品:
                        return 100;
                }

                break;

            case 宝物Type.装备分解增多:
                switch (qualityType)
                {
                    case QualityType.黄品:
                        return 10;
                    case QualityType.地品:
                        return 20;
                    case QualityType.宇品:
                        return 30;
                    case QualityType.洪品:
                        return 50;
                    case QualityType.荒品:
                        return 100;
                }

                break;

            case 宝物Type.解雇增多:
                switch (qualityType)
                {
                    case QualityType.黄品:
                        return 10;
                    case QualityType.地品:
                        return 20;
                    case QualityType.宇品:
                        return 30;
                    case QualityType.洪品:
                        return 50;
                    case QualityType.荒品:
                        return 100;
                }

                break;
            
            case 宝物Type.招募价格:
                switch (qualityType)
                {
                    case QualityType.黄品:
                        return 10;
                    case QualityType.地品:
                        return 20;
                    case QualityType.宇品:
                        return 30;
                    case QualityType.洪品:
                        return 50;
                    case QualityType.荒品:
                        return 100;
                }
                
                break;
            
            case 宝物Type.等级效果:
                switch (qualityType)
                {
                    case QualityType.黄品:
                        return 10;
                    case QualityType.地品:
                        return 20;
                    case QualityType.宇品:
                        return 30;
                    case QualityType.洪品:
                        return 50;
                    case QualityType.荒品:
                        return 100;
                }

                break;
            
            case 宝物Type.升星效果:
                switch (qualityType)
                {
                    case QualityType.黄品:
                        return 10;
                    case QualityType.地品:
                        return 20;
                    case QualityType.宇品:
                        return 30;
                    case QualityType.洪品:
                        return 50;
                    case QualityType.荒品:
                        return 100;
                }

                break;
        }

        return 0;
    }

    public static float Get矿工词条属性(矿工词条类型 矿工词条类型, QualityType qualityType)
    {
        switch (矿工词条类型)
        {
            case 矿工词条类型.百分比加挖掘速度:
                switch (qualityType)
                {
                    case QualityType.黄品:
                        return 10;
                    case QualityType.地品:
                        return 20;
                    case QualityType.宇品:
                        return 40;
                    case QualityType.洪品:
                        return 80;
                    case QualityType.荒品:
                        return 200;
                }

                break;

            case 矿工词条类型.百分比加固定收益:
                switch (qualityType)
                {
                    case QualityType.黄品:
                        return 10;
                    case QualityType.地品:
                        return 20;
                    case QualityType.宇品:
                        return 40;
                    case QualityType.洪品:
                        return 80;
                    case QualityType.荒品:
                        return 200;
                }

                break;

            case 矿工词条类型.百分比加挖宝速度:
                switch (qualityType)
                {
                    case QualityType.黄品:
                        return 10;
                    case QualityType.地品:
                        return 20;
                    case QualityType.宇品:
                        return 40;
                    case QualityType.洪品:
                        return 80;
                    case QualityType.荒品:
                        return 200;
                }

                break;

            case 矿工词条类型.百分比加成长速度:
                switch (qualityType)
                {
                    case QualityType.黄品:
                        return 10;
                    case QualityType.地品:
                        return 20;
                    case QualityType.宇品:
                        return 40;
                    case QualityType.洪品:
                        return 80;
                    case QualityType.荒品:
                        return 200;
                }

                break;
        }

        return 0;
    }

    public static Dictionary<int, float> 矿工经验表 = new Dictionary<int, float>()
{
    { 1, 100f }, { 2, 200f }, { 3, 300f }, { 4, 400f }, { 5, 500f },
    { 6, 600f }, { 7, 700f }, { 8, 800f }, { 9, 900f }, { 10, 1000f },
    { 11, 1300f }, { 12, 1600f }, { 13, 1900f }, { 14, 2200f }, { 15, 2500f },
    { 16, 2800f }, { 17, 3100f }, { 18, 3400f }, { 19, 3700f }, { 20, 4000f },
    { 21, 5000f }, { 22, 6000f }, { 23, 7000f }, { 24, 8000f }, { 25, 9000f },
    { 26, 10000f }, { 27, 11000f }, { 28, 12000f }, { 29, 13000f }, { 30, 14000f },
    { 31, 17000f }, { 32, 20000f }, { 33, 23000f }, { 34, 26000f }, { 35, 29000f },
    { 36, 32000f }, { 37, 35000f }, { 38, 38000f }, { 39, 41000f }, { 40, 44000f },
    { 41, 53000f }, { 42, 62000f }, { 43, 71000f }, { 44, 80000f }, { 45, 89000f },
    { 46, 98000f }, { 47, 107000f }, { 48, 116000f }, { 49, 125000f }, { 50, 134000f },
    { 51, 161000f }, { 52, 188000f }, { 53, 215000f }, { 54, 242000f }, { 55, 269000f },
    { 56, 296000f }, { 57, 323000f }, { 58, 350000f }, { 59, 377000f }, { 60, 404000f },
    { 61, 485000f }, { 62, 566000f }, { 63, 647000f }, { 64, 728000f }, { 65, 809000f },
    { 66, 890000f }, { 67, 971000f }, { 68, 1052000f }, { 69, 1133000f }, { 70, 1214000f },
    { 71, 1457000f }, { 72, 1700000f }, { 73, 1943000f }, { 74, 2186000f }, { 75, 2429000f },
    { 76, 2672000f }, { 77, 2915000f }, { 78, 3158000f }, { 79, 3401000f }, { 80, 3644000f },
    { 81, 4373000f }, { 82, 5102000f }, { 83, 5831000f }, { 84, 6560000f }, { 85, 7289000f },
    { 86, 8018000f }, { 87, 8747000f }, { 88, 9476000f }, { 89, 10205000f }, { 90, 10934000f },
    { 91, 13121000f }, { 92, 15308000f }, { 93, 17495000f }, { 94, 19682000f }, { 95, 21869000f },
    { 96, 24056000f }, { 97, 26243000f }, { 98, 28430000f }, { 99, 30617000f }, { 100, 32804000f },
    { 101, 39365000f }, { 102, 45926000f }, { 103, 52487000f }, { 104, 59048000f }, { 105, 65609000f },
    { 106, 72170000f }, { 107, 78731000f }, { 108, 85292000f }, { 109, 91853000f }, { 110, 98414000f },
    { 111, 118097000f }, { 112, 137780000f }, { 113, 157463000f }, { 114, 177146000f }, { 115, 196829000f },
    { 116, 216512000f }, { 117, 236195000f }, { 118, 255878000f }, { 119, 275561000f }, { 120, 295244000f },
    { 121, 354293000f }, { 122, 413342000f }, { 123, 472391000f }, { 124, 531440000f }, { 125, 590489000f },
    { 126, 649538000f }, { 127, 708587000f }, { 128, 767636000f }, { 129, 826685000f }, { 130, 885734000f },
    { 131, 1062785000f }, { 132, 1239836000f }, { 133, 1416887000f }, { 134, 1593938000f }, { 135, 1770989000f },
    { 136, 1948040000f }, { 137, 2125091000f }, { 138, 2302142000f }, { 139, 2479193000f }, { 140, 2656244000f },
    { 141, 3187493000f }, { 142, 3718742000f }, { 143, 4249991000f }, { 144, 4781240000f }, { 145, 5312489000f },
    { 146, 5843738000f }, { 147, 6374987000f }, { 148, 6906236000f }, { 149, 7437485000f }, { 150, 7968734000f },

    { 151, 9031855000f }, { 152, 10094976000f }, { 153, 11158097000f }, { 154, 12221218000f }, { 155, 13284339000f },
    { 156, 14347460000f }, { 157, 15410581000f }, { 158, 16473702000f }, { 159, 17536823000f }, { 160, 18600044000f },
    { 161, 21040047000f }, { 162, 23480050000f }, { 163, 25920053000f }, { 164, 28360056000f }, { 165, 30800059000f },
    { 166, 33240062000f }, { 167, 35680065000f }, { 168, 38120068000f }, { 169, 40560071000f }, { 170, 43000074000f },
    { 171, 48600081000f }, { 172, 54200088000f }, { 173, 59800095000f }, { 174, 65400102000f }, { 175, 71000109000f },
    { 176, 76600116000f }, { 177, 82200123000f }, { 178, 87800130000f }, { 179, 93400137000f }, { 180, 99000144000f },
    { 181, 111800159000f }, { 182, 124600174000f }, { 183, 137400189000f }, { 184, 150200204000f }, { 185, 163000219000f },
    { 186, 175800234000f }, { 187, 188600249000f }, { 188, 201400264000f }, { 189, 214200279000f }, { 190, 227000294000f },
    { 191, 256400325000f }, { 192, 285800356000f }, { 193, 315200387000f }, { 194, 344600418000f }, { 195, 374000449000f },
    { 196, 403400480000f }, { 197, 432800511000f }, { 198, 462200542000f }, { 199, 491600573000f }, { 200, 521000604000f },
    { 201, 588000673000f }, { 202, 655000742000f }, { 203, 722000811000f }, { 204, 789000880000f }, { 205, 856000949000f },
    { 206, 923001018000f }, { 207, 990001087000f }, { 208, 1057001156000f }, { 209, 1124001225000f }, { 210, 1191001294000f },
    { 211, 1343001448000f }, { 212, 1495001602000f }, { 213, 1647001756000f }, { 214, 1799001910000f }, { 215, 1951002064000f },
    { 216, 2103002218000f }, { 217, 2255002372000f }, { 218, 2407002526000f }, { 219, 2559002680000f }, { 220, 2711002834000f },
    { 221, 3054003159000f }, { 222, 3397003484000f }, { 223, 3740003809000f }, { 224, 4083004134000f }, { 225, 4426004459000f },
    { 226, 4769004784000f }, { 227, 5112005109000f }, { 228, 5455005434000f }, { 229, 5798005759000f }, { 230, 6141006084000f },
    { 231, 6905006801000f }, { 232, 7669007518000f }, { 233, 8433008235000f }, { 234, 9197008952000f }, { 235, 9961009669000f },
    { 236, 10725010386000f }, { 237, 11489011103000f }, { 238, 12253011820000f }, { 239, 13017012537000f }, { 240, 13781013254000f },
    { 241, 15467014757000f }, { 242, 17153016260000f }, { 243, 18839017763000f }, { 244, 20525019266000f }, { 245, 22211020769000f },
    { 246, 23897022272000f }, { 247, 25583023775000f }, { 248, 27269025278000f }, { 249, 28955026781000f }, { 250, 30641028284000f },
    { 251, 34329031414000f }, { 252, 38017034544000f }, { 253, 41705037674000f }, { 254, 45393040804000f }, { 255, 49081043934000f },
    { 256, 52769047064000f }, { 257, 56457050194000f }, { 258, 60145053324000f }, { 259, 63833056454000f }, { 260, 67521059584000f },
    { 261, 75519066044000f }, { 262, 83517072504000f }, { 263, 91515078964000f }, { 264, 99513085424000f }, { 265, 107511091884000f },
    { 266, 115509098344000f }, { 267, 123507104804000f }, { 268, 131505111264000f }, { 269, 139503117724000f }, { 270, 147501124184000f },
    { 271, 164501138404000f }, { 272, 181501152624000f }, { 273, 198501166844000f }, { 274, 215501181064000f }, { 275, 232501195284000f },
    { 276, 249501209504000f }, { 277, 266501223724000f }, { 278, 283501237944000f }, { 279, 300501252164000f }, { 280, 317501266384000f },
    { 281, 353501295384000f }, { 282, 389501324384000f }, { 283, 425501353384000f }, { 284, 461501382384000f }, { 285, 497501411384000f },
    { 286, 533501440384000f }, { 287, 569501469384000f }, { 288, 605501498384000f }, { 289, 641501527384000f }, { 290, 677501556384000f },
    { 291, 753501610384000f }, { 292, 829501664384000f }, { 293, 905501718384000f }, { 294, 981501772384000f }, { 295, 1057501826384000f },
    { 296, 1133501880384000f }, { 297, 1209501934384000f }, { 298, 1285501988384000f }, { 299, 1361502042384000f }, { 300, 1437502096384000f },
    { 301, 1599502229984000f }, { 302, 1761502363584000f }, { 303, 1923502497184000f }, { 304, 2085502630784000f }, { 305, 2247502764384000f },
    { 306, 2409502897984000f }, { 307, 2571503031584000f }, { 308, 2733503165184000f }, { 309, 2895503298784000f }, { 310, 3057503432384000f },
    { 311, 3405503732384000f }, { 312, 3753504032384000f }, { 313, 4101504332384000f }, { 314, 4449504632384000f }, { 315, 4797504932384000f },
    { 316, 5145505232384000f }, { 317, 5493505532384000f }, { 318, 5841505832384000f }, { 319, 6189506132384000f }, { 320, 6537506432384000f },
    { 321, 7275507106384000f }, { 322, 8013507780384000f }, { 323, 8751508454384000f }, { 324, 9489509128384000f }, { 325, 10227509802384000f },
    { 326, 10965501048384000f }, { 327, 11703501128384000f }, { 328, 12441501208384000f }, { 329, 13179501288384000f }, { 330, 13917501368384000f },
    { 331, 15477501523384000f }, { 332, 17037501678384000f }, { 333, 18597501833384000f }, { 334, 20157501988384000f }, { 335, 21717502143384000f },
    { 336, 23277502298384000f }, { 337, 24837502453384000f }, { 338, 26397502608384000f }, { 339, 27957502763384000f }, { 340, 29517502918384000f },
    { 341, 32853503247384000f }, { 342, 36189503576384000f }, { 343, 39525503905384000f }, { 344, 42861504234384000f }, { 345, 46197504563384000f },
    { 346, 49533504892384000f }, { 347, 52869505221384000f }, { 348, 56205505550384000f }, { 349, 59541505879384000f }, { 350, 62877506208384000f },
    { 351, 69942506905384000f }, { 352, 77007507602384000f }, { 353, 84072508299384000f }, { 354, 91137508996384000f }, { 355, 98202509693384000f },
    { 356, 105267510390384000f }, { 357, 112332511087384000f }, { 358, 119397511784384000f }, { 359, 126462512481384000f }, { 360, 133527513178384000f },
    { 361, 148527514630384000f }, { 362, 163527516082384000f }, { 363, 178527517534384000f }, { 364, 193527518986384000f }, { 365, 208527520438384000f },
    { 366, 223527521890384000f }, { 367, 238527523342384000f }, { 368, 253527524794384000f }, { 369, 268527526246384000f }, { 370, 283527527698384000f },
    { 371, 315227530746384000f }, { 372, 346927533794384000f }, { 373, 378627536842384000f }, { 374, 410327539890384000f }, { 375, 442027542938384000f },
    { 376, 473727545986384000f }, { 377, 505427549034384000f }, { 378, 537127552082384000f }, { 379, 568827555130384000f }, { 380, 600527558178384000f },
    { 381, 668227564882384000f }, { 382, 735927571586384000f }, { 383, 803627578290384000f }, { 384, 871327584994384000f }, { 385, 939027591698384000f },
    { 386, 1006727598402384000f }, { 387, 1074427605104384000f }, { 388, 1142127611806384000f }, { 389, 1209827618508384000f }, { 390, 1277527625210384000f },
    { 391, 1420927638614384000f }, { 392, 1564327652018384000f }, { 393, 1707727665422384000f }, { 394, 1851127678826384000f }, { 395, 1994527692230384000f },
    { 396, 2137927705634384000f }, { 397, 2281327719038384000f }, { 398, 2424727732442384000f }, { 399, 2568127745846384000f }, { 400, 2711527759250384000f },
    { 401, 3015727792110384000f }, { 402, 3319927824970384000f }, { 403, 3624127857830384000f }, { 404, 3928327890690384000f }, { 405, 4232527923550384000f },
    { 406, 4536727956410384000f }, { 407, 4840927989270384000f }, { 408, 5145128022130384000f }, { 409, 5449328054990384000f }, { 410, 5753528087850384000f },
    { 411, 6391928159294384000f }, { 412, 7030328230738384000f }, { 413, 7668728302182384000f }, { 414, 8307128373626384000f }, { 415, 8945528445070384000f },
    { 416, 9583928516514384000f }, { 417, 10222328587958384000f }, { 418, 10860728659392384000f }, { 419, 11499128730826384000f }, { 420, 12137528802260384000f },
    { 421, 13484728950696384000f }, { 422, 14831929099132384000f }, { 423, 16179129247568384000f }, { 424, 17526329396004384000f }, { 425, 18873529544440384000f },
    { 426, 20220729692876384000f }, { 427, 21567929841312384000f }, { 428, 22915129989748384000f }, { 429, 24262330138184384000f }, { 430, 25609530286620384000f },
    { 431, 28444730590936384000f }, { 432, 31279930895252384000f }, { 433, 34115131199568384000f }, { 434, 36950331503884384000f }, { 435, 39785531808200384000f },
    { 436, 42620732112516384000f }, { 437, 45455932416832384000f }, { 438, 48291132721148384000f }, { 439, 51126333025464384000f }, { 440, 53961533329780384000f },
    { 441, 59955533969668384000f }, { 442, 65949534609556384000f }, { 443, 71943535249444384000f }, { 444, 77937535889332384000f }, { 445, 83931536529220384000f },
    { 446, 89925537169108384000f }, { 447, 95919537808996384000f }, { 448, 101913538448884384000f }, { 449, 107907539088772384000f }, { 450, 113901539728660384000f },
    { 451, 126513541140724384000f }, { 452, 139125542552788384000f }, { 453, 151737543964852384000f }, { 454, 164349545376916384000f }, { 455, 176961546788980384000f },
    { 456, 189573548201044384000f }, { 457, 202185549613108384000f }, { 458, 214797551025172384000f }, { 459, 227409552437236384000f }, { 460, 240021553849300384000f },
    { 461, 266613556793428384000f }, { 462, 293205559737556384000f }, { 463, 319797562681684384000f }, { 464, 346389565625812384000f }, { 465, 372981568569940384000f },
    { 466, 399573571514068384000f }, { 467, 426165574458196384000f }, { 468, 452757577402324384000f }, { 469, 479349580346452384000f }, { 470, 505941583290580384000f },
    { 471, 561465589230964384000f }, { 472, 616989595171348384000f }, { 473, 672513601111732384000f }, { 474, 728037607052116384000f }, { 475, 783561612992500384000f },
    { 476, 839085618932884384000f }, { 477, 894609624873268384000f }, { 478, 950133630813652384000f }, { 479, 1005657636754036384000f }, { 480, 1061181642694420384000f },
    { 481, 1177729653900180384000f }, { 482, 1294277665105940384000f }, { 483, 1410825676311700384000f }, { 484, 1527373687517460384000f }, { 485, 1643921698723220384000f },
    { 486, 1760469709928980384000f }, { 487, 1877017721134740384000f }, { 488, 1993565732340500384000f }, { 489, 2110113743546260384000f }, { 490, 2226661754752020384000f },
    { 491, 2465274378547060384000f }, { 492, 2703887002342100384000f }, { 493, 2942499626137140384000f }, { 494, 3181112249932180384000f }, { 495, 3419724873727220384000f },
    { 496, 3658337497522260384000f }, { 497, 3896950121317300384000f }, { 498, 4135562745112340384000f }, { 499, 4374175368907380384000f }, { 500, 4612787992702420384000f },
};
    

    public static float Get矿工价格(int 阶数, QualityType qualityType)
    {
        float 品质倍数;
        switch (qualityType)
        {
            case QualityType.黄品:
                品质倍数 = 矿工品质价格倍数[0];
                break;
            case QualityType.地品:
                品质倍数 = 矿工品质价格倍数[1];
                break;
            case QualityType.宇品:
                品质倍数 = 矿工品质价格倍数[2];
                break;
            case QualityType.洪品:
                品质倍数 = 矿工品质价格倍数[3];
                break;
            case QualityType.荒品:
                品质倍数 = 矿工品质价格倍数[4];
                break;
            default:
                return 0;
        }

        // 聚贤令（招募价格）对所有品质都要减价，原先荒品分支漏了这一段
        return 矿工基础招募价格[阶数] * 品质倍数 / (1 + 当前总宝物属性.招募价格 / 100f);
    }
    public static List<float> 矿工品质价格倍数 = new List<float>() { 1, 2, 5, 15, 100 };

    public static float Get刷新价格(int 阶数)
    {
        return 矿工基础刷新价格[阶数] / (1 + 当前总宝物属性.刷新价格降低 / 100f);
    }
    public static Dictionary<int, float> 矿工基础刷新价格 = new Dictionary<int, float>()
    {
        { 1, 100 },
        { 2, 200 },
        { 3, 500 },
        { 4, 1000 },
        { 5, 3000 },
        { 6, 10000 },
        { 7, 40000 },
        { 8, 200000 },
        { 9, 1000000 },
        { 10,5000000 },
    };
    public static Dictionary<int, float> 矿工基础招募价格 = new Dictionary<int, float>()
    {
        { 1, 300 },
        { 2, 900 },
        { 3, 3000 },
        { 4, 9000 },
        { 5, 30000 },
        { 6, 90000 },
        { 7, 300000 },
        { 8, 900000 },
        { 9, 3000000 },
        { 10, 9000000 },
    };
    
    public static Dictionary<int, float> 矿工等级挖掘固定倍率表 = new Dictionary<int, float>()
{
    { 1, 1f }, { 2, 1.001f }, { 3, 1.002f }, { 4, 1.003f }, { 5, 1.004f },
    { 6, 1.005f }, { 7, 1.006f }, { 8, 1.007f }, { 9, 1.008f }, { 10, 1.009f },

    { 11, 1.011f }, { 12, 1.013f }, { 13, 1.015f }, { 14, 1.017f }, { 15, 1.019f },
    { 16, 1.021f }, { 17, 1.023f }, { 18, 1.025f }, { 19, 1.027f }, { 20, 1.029f },

    { 21, 1.033f }, { 22, 1.037f }, { 23, 1.041f }, { 24, 1.045f }, { 25, 1.049f },
    { 26, 1.053f }, { 27, 1.057f }, { 28, 1.061f }, { 29, 1.065f }, { 30, 1.069f },

    { 31, 1.077f }, { 32, 1.085f }, { 33, 1.093f }, { 34, 1.1f }, { 35, 1.19f },

    { 36, 1.33f }, { 37, 1.47f }, { 38, 1.61f }, { 39, 1.75f }, { 40, 1.89f },
    { 41, 2.03f }, { 42, 2.17f }, { 43, 2.31f }, { 44, 2.45f }, { 45, 2.59f },
    { 46, 2.73f }, { 47, 2.87f }, { 48, 3.01f }, { 49, 3.15f }, { 50, 3.29f },
    { 51, 3.43f }, { 52, 3.57f }, { 53, 3.71f }, { 54, 3.85f }, { 55, 3.99f },
    { 56, 4.13f }, { 57, 4.27f }, { 58, 4.41f }, { 59, 4.55f }, { 60, 4.69f },
    { 61, 4.83f }, { 62, 4.97f }, { 63, 5.11f }, { 64, 5.25f }, { 65, 5.39f },
    { 66, 5.53f }, { 67, 5.67f }, { 68, 5.81f }, { 69, 5.95f }, { 70, 6.09f },
    { 71, 6.23f }, { 72, 6.37f }, { 73, 6.51f }, { 74, 6.65f }, { 75, 6.79f },
    { 76, 6.93f }, { 77, 7.07f }, { 78, 7.21f }, { 79, 7.35f }, { 80, 7.49f },
    { 81, 7.63f }, { 82, 7.77f }, { 83, 7.91f }, { 84, 8.05f }, { 85, 8.19f },
    { 86, 8.33f }, { 87, 8.47f }, { 88, 8.61f }, { 89, 8.75f }, { 90, 8.89f },
    { 91, 9.03f }, { 92, 9.17f }, { 93, 9.31f }, { 94, 9.45f }, { 95, 9.59f },
    { 96, 9.73f }, { 97, 9.87f }, { 98, 10.01f }, { 99, 10.15f }, { 100, 10.29f },

    // 101~200：10.29 → 30.00，线性步长 (30.00 - 10.29) / 100 = 0.1971
    { 101, 10.49f }, { 102, 10.69f }, { 103, 10.88f }, { 104, 11.08f }, { 105, 11.28f },
    { 106, 11.48f }, { 107, 11.67f }, { 108, 11.87f }, { 109, 12.07f }, { 110, 12.27f },
    { 111, 12.46f }, { 112, 12.66f }, { 113, 12.86f }, { 114, 13.06f }, { 115, 13.25f },
    { 116, 13.45f }, { 117, 13.65f }, { 118, 13.85f }, { 119, 14.04f }, { 120, 14.24f },
    { 121, 14.44f }, { 122, 14.64f }, { 123, 14.83f }, { 124, 15.03f }, { 125, 15.23f },
    { 126, 15.43f }, { 127, 15.62f }, { 128, 15.82f }, { 129, 16.02f }, { 130, 16.22f },
    { 131, 16.41f }, { 132, 16.61f }, { 133, 16.81f }, { 134, 17.01f }, { 135, 17.20f },
    { 136, 17.40f }, { 137, 17.60f }, { 138, 17.80f }, { 139, 17.99f }, { 140, 18.19f },
    { 141, 18.39f }, { 142, 18.59f }, { 143, 18.78f }, { 144, 18.98f }, { 145, 19.18f },
    { 146, 19.38f }, { 147, 19.57f }, { 148, 19.77f }, { 149, 19.97f }, { 150, 20.17f },
    { 151, 20.36f }, { 152, 20.56f }, { 153, 20.76f }, { 154, 20.96f }, { 155, 21.15f },
    { 156, 21.35f }, { 157, 21.55f }, { 158, 21.75f }, { 159, 21.94f }, { 160, 22.14f },
    { 161, 22.34f }, { 162, 22.54f }, { 163, 22.73f }, { 164, 22.93f }, { 165, 23.13f },
    { 166, 23.33f }, { 167, 23.52f }, { 168, 23.72f }, { 169, 23.92f }, { 170, 24.12f },
    { 171, 24.31f }, { 172, 24.51f }, { 173, 24.71f }, { 174, 24.91f }, { 175, 25.10f },
    { 176, 25.30f }, { 177, 25.50f }, { 178, 25.70f }, { 179, 25.89f }, { 180, 26.09f },
    { 181, 26.29f }, { 182, 26.49f }, { 183, 26.68f }, { 184, 26.88f }, { 185, 27.08f },
    { 186, 27.28f }, { 187, 27.47f }, { 188, 27.67f }, { 189, 27.87f }, { 190, 28.07f },
    { 191, 28.26f }, { 192, 28.46f }, { 193, 28.66f }, { 194, 28.86f }, { 195, 29.05f },
    { 196, 29.25f }, { 197, 29.45f }, { 198, 29.65f }, { 199, 29.84f }, { 200, 30.00f },

    // 201~300：30.00 → 100.00，线性步长 (100.00 - 30.00) / 100 = 0.70
    { 201, 30.70f }, { 202, 31.40f }, { 203, 32.10f }, { 204, 32.80f }, { 205, 33.50f },
    { 206, 34.20f }, { 207, 34.90f }, { 208, 35.60f }, { 209, 36.30f }, { 210, 37.00f },
    { 211, 37.70f }, { 212, 38.40f }, { 213, 39.10f }, { 214, 39.80f }, { 215, 40.50f },
    { 216, 41.20f }, { 217, 41.90f }, { 218, 42.60f }, { 219, 43.30f }, { 220, 44.00f },
    { 221, 44.70f }, { 222, 45.40f }, { 223, 46.10f }, { 224, 46.80f }, { 225, 47.50f },
    { 226, 48.20f }, { 227, 48.90f }, { 228, 49.60f }, { 229, 50.30f }, { 230, 51.00f },
    { 231, 51.70f }, { 232, 52.40f }, { 233, 53.10f }, { 234, 53.80f }, { 235, 54.50f },
    { 236, 55.20f }, { 237, 55.90f }, { 238, 56.60f }, { 239, 57.30f }, { 240, 58.00f },
    { 241, 58.70f }, { 242, 59.40f }, { 243, 60.10f }, { 244, 60.80f }, { 245, 61.50f },
    { 246, 62.20f }, { 247, 62.90f }, { 248, 63.60f }, { 249, 64.30f }, { 250, 65.00f },
    { 251, 65.70f }, { 252, 66.40f }, { 253, 67.10f }, { 254, 67.80f }, { 255, 68.50f },
    { 256, 69.20f }, { 257, 69.90f }, { 258, 70.60f }, { 259, 71.30f }, { 260, 72.00f },
    { 261, 72.70f }, { 262, 73.40f }, { 263, 74.10f }, { 264, 74.80f }, { 265, 75.50f },
    { 266, 76.20f }, { 267, 76.90f }, { 268, 77.60f }, { 269, 78.30f }, { 270, 79.00f },
    { 271, 79.70f }, { 272, 80.40f }, { 273, 81.10f }, { 274, 81.80f }, { 275, 82.50f },
    { 276, 83.20f }, { 277, 83.90f }, { 278, 84.60f }, { 279, 85.30f }, { 280, 86.00f },
    { 281, 86.70f }, { 282, 87.40f }, { 283, 88.10f }, { 284, 88.80f }, { 285, 89.50f },
    { 286, 90.20f }, { 287, 90.90f }, { 288, 91.60f }, { 289, 92.30f }, { 290, 93.00f },
    { 291, 93.70f }, { 292, 94.40f }, { 293, 95.10f }, { 294, 95.80f }, { 295, 96.50f },
    { 296, 97.20f }, { 297, 97.90f }, { 298, 98.60f }, { 299, 99.30f }, { 300, 100.00f },

    // 301~400：100.00 → 300.00，线性步长 (300.00 - 100.00) / 100 = 2.00
    { 301, 102.00f }, { 302, 104.00f }, { 303, 106.00f }, { 304, 108.00f }, { 305, 110.00f },
    { 306, 112.00f }, { 307, 114.00f }, { 308, 116.00f }, { 309, 118.00f }, { 310, 120.00f },
    { 311, 122.00f }, { 312, 124.00f }, { 313, 126.00f }, { 314, 128.00f }, { 315, 130.00f },
    { 316, 132.00f }, { 317, 134.00f }, { 318, 136.00f }, { 319, 138.00f }, { 320, 140.00f },
    { 321, 142.00f }, { 322, 144.00f }, { 323, 146.00f }, { 324, 148.00f }, { 325, 150.00f },
    { 326, 152.00f }, { 327, 154.00f }, { 328, 156.00f }, { 329, 158.00f }, { 330, 160.00f },
    { 331, 162.00f }, { 332, 164.00f }, { 333, 166.00f }, { 334, 168.00f }, { 335, 170.00f },
    { 336, 172.00f }, { 337, 174.00f }, { 338, 176.00f }, { 339, 178.00f }, { 340, 180.00f },
    { 341, 182.00f }, { 342, 184.00f }, { 343, 186.00f }, { 344, 188.00f }, { 345, 190.00f },
    { 346, 192.00f }, { 347, 194.00f }, { 348, 196.00f }, { 349, 198.00f }, { 350, 200.00f },
    { 351, 202.00f }, { 352, 204.00f }, { 353, 206.00f }, { 354, 208.00f }, { 355, 210.00f },
    { 356, 212.00f }, { 357, 214.00f }, { 358, 216.00f }, { 359, 218.00f }, { 360, 220.00f },
    { 361, 222.00f }, { 362, 224.00f }, { 363, 226.00f }, { 364, 228.00f }, { 365, 230.00f },
    { 366, 232.00f }, { 367, 234.00f }, { 368, 236.00f }, { 369, 238.00f }, { 370, 240.00f },
    { 371, 242.00f }, { 372, 244.00f }, { 373, 246.00f }, { 374, 248.00f }, { 375, 250.00f },
    { 376, 252.00f }, { 377, 254.00f }, { 378, 256.00f }, { 379, 258.00f }, { 380, 260.00f },
    { 381, 262.00f }, { 382, 264.00f }, { 383, 266.00f }, { 384, 268.00f }, { 385, 270.00f },
    { 386, 272.00f }, { 387, 274.00f }, { 388, 276.00f }, { 389, 278.00f }, { 390, 280.00f },
    { 391, 282.00f }, { 392, 284.00f }, { 393, 286.00f }, { 394, 288.00f }, { 395, 290.00f },
    { 396, 292.00f }, { 397, 294.00f }, { 398, 296.00f }, { 399, 298.00f }, { 400, 300.00f },

    // 401~500：300.00 → 1000.00，线性步长 (1000.00 - 300.00) / 100 = 7.00
    { 401, 307.00f }, { 402, 314.00f }, { 403, 321.00f }, { 404, 328.00f }, { 405, 335.00f },
    { 406, 342.00f }, { 407, 349.00f }, { 408, 356.00f }, { 409, 363.00f }, { 410, 370.00f },
    { 411, 377.00f }, { 412, 384.00f }, { 413, 391.00f }, { 414, 398.00f }, { 415, 405.00f },
    { 416, 412.00f }, { 417, 419.00f }, { 418, 426.00f }, { 419, 433.00f }, { 420, 440.00f },
    { 421, 447.00f }, { 422, 454.00f }, { 423, 461.00f }, { 424, 468.00f }, { 425, 475.00f },
    { 426, 482.00f }, { 427, 489.00f }, { 428, 496.00f }, { 429, 503.00f }, { 430, 510.00f },
    { 431, 517.00f }, { 432, 524.00f }, { 433, 531.00f }, { 434, 538.00f }, { 435, 545.00f },
    { 436, 552.00f }, { 437, 559.00f }, { 438, 566.00f }, { 439, 573.00f }, { 440, 580.00f },
    { 441, 587.00f }, { 442, 594.00f }, { 443, 601.00f }, { 444, 608.00f }, { 445, 615.00f },
    { 446, 622.00f }, { 447, 629.00f }, { 448, 636.00f }, { 449, 643.00f }, { 450, 650.00f },
    { 451, 657.00f }, { 452, 664.00f }, { 453, 671.00f }, { 454, 678.00f }, { 455, 685.00f },
    { 456, 692.00f }, { 457, 699.00f }, { 458, 706.00f }, { 459, 713.00f }, { 460, 720.00f },
    { 461, 727.00f }, { 462, 734.00f }, { 463, 741.00f }, { 464, 748.00f }, { 465, 755.00f },
    { 466, 762.00f }, { 467, 769.00f }, { 468, 776.00f }, { 469, 783.00f }, { 470, 790.00f },
    { 471, 797.00f }, { 472, 804.00f }, { 473, 811.00f }, { 474, 818.00f }, { 475, 825.00f },
    { 476, 832.00f }, { 477, 839.00f }, { 478, 846.00f }, { 479, 853.00f }, { 480, 860.00f },
    { 481, 867.00f }, { 482, 874.00f }, { 483, 881.00f }, { 484, 888.00f }, { 485, 895.00f },
    { 486, 902.00f }, { 487, 909.00f }, { 488, 916.00f }, { 489, 923.00f }, { 490, 930.00f },
    { 491, 937.00f }, { 492, 944.00f }, { 493, 951.00f }, { 494, 958.00f }, { 495, 965.00f },
    { 496, 972.00f }, { 497, 979.00f }, { 498, 986.00f }, { 499, 993.00f }, { 500, 1000.00f },
};
    private static readonly Dictionary<矿工类型, 语言Key> 矿工类型多语言原文 = new Dictionary<矿工类型, 语言Key>()
    {
        { 矿工类型.多宝矿工, new 语言Key(){ 简体中文="多宝矿工", 繁体中文="多寶礦工", 英文="Treasurer", 日文="多宝鉱夫", 韩文="다보 광부", 泰文="สมบัติ" } },
        { 矿工类型.守脉矿工, new 语言Key(){ 简体中文="守脉矿工", 繁体中文="守脈礦工", 英文="Vein Guard", 日文="守脈鉱夫", 韩文="수맥 광부", 泰文="เฝ้าแร่" } },
        { 矿工类型.疾行矿工, new 语言Key(){ 简体中文="疾行矿工", 繁体中文="疾行礦工", 英文="Sprinter", 日文="疾行鉱夫", 韩文="질행 광부", 泰文="ขุดเร็ว" } },
        { 矿工类型.全脉矿工, new 语言Key(){ 简体中文="全脉矿工", 繁体中文="全脈礦工", 英文="All Veins", 日文="全脈鉱夫", 韩文="전맥 광부", 泰文="ทุกสายแร่" } },
        { 矿工类型.秀灵矿工, new 语言Key(){ 简体中文="秀灵矿工", 繁体中文="秀靈礦工", 英文="Elegant", 日文="秀霊鉱夫", 韩文="수령 광부", 泰文="วิญญาณงาม" } },
    };

    private static readonly Dictionary<语言Type, Dictionary<矿工类型, string>> 多语言矿工类型缓存
        = new Dictionary<语言Type, Dictionary<矿工类型, string>>();

    /// <summary>矿工类型名：按当前语言即时返回；简中直接返回原表，其他语言构建后缓存。</summary>
    public static Dictionary<矿工类型, string> 多语言矿工类型string
    {
        get
        {
            var lang = PlayerData.S.当前语言;
            if (lang == 语言Type.简体中文) return 矿工类型string;
            if (!多语言矿工类型缓存.TryGetValue(lang, out var dict))
            {
                dict = new Dictionary<矿工类型, string>();
                foreach (var kv in 矿工类型string)
                    dict[kv.Key] = 矿工类型多语言原文.TryGetValue(kv.Key, out var key) ? 取多语言(key) : kv.Value;
                多语言矿工类型缓存[lang] = dict;
            }
            return dict;
        }
    }

    public static Dictionary<矿工类型, string> 矿工类型string = new Dictionary<矿工类型, string>()
    {
        { 矿工类型.多宝矿工, "多宝矿工" },
        { 矿工类型.守脉矿工, "守脉矿工" },
        { 矿工类型.疾行矿工, "疾行矿工" },
        { 矿工类型.全脉矿工, "全脉矿工" },
        { 矿工类型.秀灵矿工, "秀灵矿工" },
    };
    private static readonly Dictionary<QualityType, 语言Key> 矿工品质多语言原文 = new Dictionary<QualityType, 语言Key>()
    {
        { QualityType.黄品, 品质名_普通 },
        { QualityType.地品, 品质名_稀有 },
        { QualityType.宇品, 品质名_罕见 },
        { QualityType.洪品, 品质名_神话 },
        { QualityType.荒品, 品质名_永恒 },
    };

    private static readonly Dictionary<语言Type, Dictionary<QualityType, string>> 多语言矿工品质缓存
        = new Dictionary<语言Type, Dictionary<QualityType, string>>();

    /// <summary>矿工品质名：按当前语言即时返回；简中直接返回原表，其他语言构建后缓存。</summary>
    public static Dictionary<QualityType, string> 多语言矿工品质string
    {
        get
        {
            var lang = PlayerData.S.当前语言;
            if (lang == 语言Type.简体中文) return 矿工品质string;
            if (!多语言矿工品质缓存.TryGetValue(lang, out var dict))
            {
                dict = new Dictionary<QualityType, string>();
                foreach (var kv in 矿工品质string)
                    dict[kv.Key] = 矿工品质多语言原文.TryGetValue(kv.Key, out var key) ? 取多语言(key) : kv.Value;
                多语言矿工品质缓存[lang] = dict;
            }
            return dict;
        }
    }

    public static Dictionary<QualityType, string> 矿工品质string = new Dictionary<QualityType, string>()
    {
        { QualityType.黄品 ,"普通"},
        { QualityType.地品 ,"稀有"},
        { QualityType.宇品 ,"罕见"},
        { QualityType.洪品 ,"神话"},
        { QualityType.荒品 ,"永恒"},
    };

    public static Dictionary<int, 四维属性> 装备四维属性 = new Dictionary<int, 四维属性>()
    {
        { 1, new 四维属性() { 挖掘速度 = 10, 成长速度 = 10, 固定收益 = 10, 挖宝时间 = 5, } },
        { 2, new 四维属性() { 挖掘速度 = 20, 成长速度 = 15, 固定收益 = 20, 挖宝时间 = 10, } },
        { 3, new 四维属性() { 挖掘速度 = 40, 成长速度 = 25, 固定收益 = 40, 挖宝时间 = 15, } },
        { 4, new 四维属性() { 挖掘速度 = 80, 成长速度 = 50, 固定收益 = 80, 挖宝时间 = 25, } },
        { 5, new 四维属性() { 挖掘速度 = 180, 成长速度 = 100, 固定收益 = 180, 挖宝时间 = 50, } },
        { 6, new 四维属性() { 挖掘速度 = 400, 成长速度 = 200, 固定收益 = 400, 挖宝时间 = 100, } },
        { 7, new 四维属性() { 挖掘速度 = 1000, 成长速度 = 400, 固定收益 = 1000, 挖宝时间 = 200, } },
        { 8, new 四维属性() { 挖掘速度 = 2000, 成长速度 = 800, 固定收益 = 2000, 挖宝时间 = 400, } },
        { 9, new 四维属性() { 挖掘速度 = 4000, 成长速度 = 1500, 固定收益 = 4000, 挖宝时间 = 800, } },
        { 10, new 四维属性() { 挖掘速度 = 10000, 成长速度 = 3000, 固定收益 = 10000, 挖宝时间 = 1500, } },
    };
    public static Dictionary<int, 四维属性> 矿工阶数基础四维属性 = new Dictionary<int, 四维属性>()
    {
        { 1, new 四维属性() { 挖掘速度 = 30, 固定收益 = 30, 成长速度 = 20, 挖宝时间 = 10 } },
        { 2, new 四维属性() { 挖掘速度 = 70, 固定收益 = 70, 成长速度 = 40, 挖宝时间 = 20 } },
        { 3, new 四维属性() { 挖掘速度 = 160, 固定收益 = 160, 成长速度 = 80, 挖宝时间 = 40 } },
        { 4, new 四维属性() { 挖掘速度 = 350, 固定收益 = 350, 成长速度 = 150, 挖宝时间 = 80 } },
        { 5, new 四维属性() { 挖掘速度 = 800, 固定收益 = 800, 成长速度 = 300, 挖宝时间 = 150 } },
        { 6, new 四维属性() { 挖掘速度 = 1800, 固定收益 = 1800, 成长速度 = 600, 挖宝时间 = 300 } },
        { 7, new 四维属性() { 挖掘速度 = 4000, 固定收益 = 4000, 成长速度 = 1200, 挖宝时间 = 600 } },
        { 8, new 四维属性() { 挖掘速度 = 9000, 固定收益 = 9000, 成长速度 = 2500, 挖宝时间 = 1200 } },
        { 9, new 四维属性() { 挖掘速度 = 20000, 固定收益 = 20000, 成长速度 = 5000, 挖宝时间 = 2500 } },
        { 10, new 四维属性() { 挖掘速度 = 50000, 固定收益 = 50000, 成长速度 = 10000, 挖宝时间 = 5000 } },
    };

    public static Dictionary<int, 矿工人数上限配置> 矿工人数上限配置 = new Dictionary<int, 矿工人数上限配置>()
    {
        { 1, new 矿工人数上限配置() { 人数 = 1, 升级灵魂 = 1000 } },
        { 2, new 矿工人数上限配置() { 人数 = 2, 升级灵魂 = 5000 } },
        { 3, new 矿工人数上限配置() { 人数 = 3, 升级灵魂 = 10000 } },
        { 4, new 矿工人数上限配置() { 人数 = 4, 升级灵魂 = 25000 } },
        { 5, new 矿工人数上限配置() { 人数 = 5, 升级灵魂 = 50000 } },
        { 6, new 矿工人数上限配置() { 人数 = 6, 升级灵魂 = 80000 } },
        { 7, new 矿工人数上限配置() { 人数 = 7, 升级灵魂 = 150000 } },
        { 8, new 矿工人数上限配置() { 人数 = 8, 升级灵魂 = 250000 } },
        { 9, new 矿工人数上限配置() { 人数 = 9, 升级灵魂 = 400000 } },
        { 10, new 矿工人数上限配置() { 人数 = 10, 升级灵魂 = 600000 } },
        { 11, new 矿工人数上限配置() { 人数 = 11, 升级灵魂 = 900000 } },
        { 12, new 矿工人数上限配置() { 人数 = 12, 升级灵魂 = 1300000 } },
        { 13, new 矿工人数上限配置() { 人数 = 13, 升级灵魂 = 1800000 } },
        { 14, new 矿工人数上限配置() { 人数 = 14, 升级灵魂 = 2500000 } },
        { 15, new 矿工人数上限配置() { 人数 = 15, 升级灵魂 = 3500000 } },
        { 16, new 矿工人数上限配置() { 人数 = 16, 升级灵魂 = 5000000 } },
        { 17, new 矿工人数上限配置() { 人数 = 17, 升级灵魂 = 8000000 } },
        { 18, new 矿工人数上限配置() { 人数 = 18, 升级灵魂 = 12000000 } },
        { 19, new 矿工人数上限配置() { 人数 = 19, 升级灵魂 = 18000000 } },
        { 20, new 矿工人数上限配置() { 人数 = 20, 升级灵魂 = 25000000 } },
        { 21, new 矿工人数上限配置() { 人数 = 21, 升级灵魂 = 35000000 } },
        { 22, new 矿工人数上限配置() { 人数 = 22, 升级灵魂 = 50000000 } },
        { 23, new 矿工人数上限配置() { 人数 = 23, 升级灵魂 = 70000000 } },
        { 24, new 矿工人数上限配置() { 人数 = 24, 升级灵魂 = 100000000 } },
        { 25, new 矿工人数上限配置() { 人数 = 25, 升级灵魂 = 130000000 } },
        { 26, new 矿工人数上限配置() { 人数 = 26, 升级灵魂 = 180000000 } },
        { 27, new 矿工人数上限配置() { 人数 = 27, 升级灵魂 = 250000000 } },
        { 28, new 矿工人数上限配置() { 人数 = 28, 升级灵魂 = 350000000 } },
        { 29, new 矿工人数上限配置() { 人数 = 29, 升级灵魂 = 500000000 } },
        { 30, new 矿工人数上限配置() { 人数 = 30, 升级灵魂 = 700000000 } },
        { 31, new 矿工人数上限配置() { 人数 = 31, 升级灵魂 = 1000000000 } },
    };

    public static void Get宝箱()
    {
        var 概率 = 宝箱品质概率配置[PlayerData.S.矿洞宝箱品质概率等级].宝箱概率;
        float random=Random.Range(0, 100f);
        if (random < 概率[0])
        {
            PlayerData.S.宝箱Dic[宝箱品质.普通]++;
        }else if (random < 概率[1]+概率[0])
        {
            PlayerData.S.宝箱Dic[宝箱品质.卓越]++;
        }else 
            PlayerData.S.宝箱Dic[宝箱品质.至尊]++;
    }

    public static Dictionary<宝箱品质, List<float>> 开宝箱品质配置 = new Dictionary<宝箱品质, List<float>>()
    {
        { 宝箱品质.普通 ,new List<float>(){70,30,0,0,0}},
        { 宝箱品质.卓越 ,new List<float>(){0,69,30,1,0}},
        { 宝箱品质.至尊 ,new List<float>(){0,0,95.9f,4,0.1f}},
    };

    public static (string 名称, QualityType 品质, 矿工装备 装备) 开宝箱(宝箱品质 品质, bool 刷新任务 = true)
    {
        if (PlayerData.S.Get宝箱数量(品质) <= 0)
        {
            return (null, QualityType.黄品, null);
        }

        PlayerData.S.Set宝箱数量(品质, PlayerData.S.Get宝箱数量(品质) - 1);

        // 宝箱品质决定开出物品的品质，再决定物品类型
        QualityType 物品品质 = Roll宝箱物品品质(开宝箱品质配置[品质]);
        宝箱物品Type 物品类型 = Roll宝箱物品类型();

        // 第一层出第一阶，随当前土层提升
        int 阶数 = Mathf.Clamp((int)Get当前层(), 1, 10);

        string 名称 = string.Empty;
        矿工装备 装备 = null;
        switch (物品类型)
        {
            case 宝箱物品Type.灵矿:
                PlayerData.S.Set灵矿数量(阶数, 物品品质, PlayerData.S.Get灵矿数量(阶数, 物品品质) + 1);
                名称 = 灵矿配置表[阶数].名称;
                break;
            case 宝箱物品Type.装备:
                装备 = 生成矿工装备(阶数, 物品品质);
                PlayerData.S.矿工装备列表.Add(装备);
                名称 = Get多语言装备名称(装备.矿工装备Type, 阶数);
                break;
            case 宝箱物品Type.宝物:
                var 随机宝物Type = (宝物Type)Random.Range(1, (int)宝物Type.升星效果 + 1);
                PlayerData.S.Set宝物数量(随机宝物Type, 物品品质,
                    PlayerData.S.Get宝物数量(随机宝物Type, 物品品质) + 1);
                名称 = 宝物名[随机宝物Type];
                break;
        }
        PlayerData.S.任务完成字典[任务Type.开宝箱] = true;
        // 批量开箱时由调用方统一刷新一次，避免每开一个箱子都重建一次任务栏
        if (刷新任务) ObserverModuleManager.S.SendEvent("刷新任务栏");
        return (名称, 物品品质, 装备);
    }

    private static QualityType Roll宝箱物品品质(List<float> 概率)
    {
        QualityType[] 品质列表 =
        {
            QualityType.黄品, QualityType.地品, QualityType.宇品, QualityType.洪品, QualityType.荒品,
        };

        float random = Random.Range(0f, 100f);
        float 累计 = 0;
        for (int i = 0; i < 品质列表.Length && i < 概率.Count; i++)
        {
            累计 += 概率[i];
            if (random < 累计) return 品质列表[i];
        }

        return QualityType.黄品;
    }

    private static 宝箱物品Type Roll宝箱物品类型()
    {
        float 总概率 = 0;
        foreach (var item in 开宝箱物品概率)
        {
            总概率 += item.Value;
        }

        float random = Random.Range(0f, 总概率);
        float 累计 = 0;
        foreach (var item in 开宝箱物品概率)
        {
            累计 += item.Value;
            if (random < 累计) return item.Key;
        }

        return 宝箱物品Type.灵矿;
    }
    public static Dictionary<宝箱物品Type, float> 开宝箱物品概率 = new Dictionary<宝箱物品Type, float>()
    {
        { 宝箱物品Type.灵矿 ,80},
        { 宝箱物品Type.装备 ,15},
        { 宝箱物品Type.宝物 ,5},
    };
    public static Dictionary<int, 宝箱品质概率配置> 宝箱品质概率配置 = new Dictionary<int, 宝箱品质概率配置>()
    {
        { 1, new 宝箱品质概率配置() { 宝箱概率 = new List<float>() { 90, 10, 0 }, 升级灵魂 = 5000 } },
        { 2, new 宝箱品质概率配置() { 宝箱概率 = new List<float>() { 80, 20, 0 }, 升级灵魂 = 30000 } },
        { 3, new 宝箱品质概率配置() { 宝箱概率 = new List<float>() { 70, 30, 0 }, 升级灵魂 = 500000 } },
        { 4, new 宝箱品质概率配置() { 宝箱概率 = new List<float>() { 60, 40, 0 }, 升级灵魂 = 8000000 } },
        { 5, new 宝箱品质概率配置() { 宝箱概率 = new List<float>() { 49, 50, 1 }, 升级灵魂 = 50000000 } },
        { 6, new 宝箱品质概率配置() { 宝箱概率 = new List<float>() { 38, 60, 2 }, 升级灵魂 = 200000000 } },
        { 7, new 宝箱品质概率配置() { 宝箱概率 = new List<float>() { 27, 70, 3 }, 升级灵魂 = 800000000 } },
        { 8, new 宝箱品质概率配置() { 宝箱概率 = new List<float>() { 16, 80, 4 }, 升级灵魂 = 35000000000 } },
        { 9, new 宝箱品质概率配置() { 宝箱概率 = new List<float>() { 5, 90, 5 }, 升级灵魂 =  150000000000 } },
        { 10, new 宝箱品质概率配置() { 宝箱概率 = new List<float>() { 0, 94, 6 }, 升级灵魂 = 600000000000 } },
    };
    
    public static Dictionary<int, 矿工招募概率配置> 矿工招募概率配置 = new Dictionary<int, 矿工招募概率配置>()
    {
        { 1, new 矿工招募概率配置() { 招募概率 = new List<float>() { 75, 25, 0 ,0,0}, 升级灵魂 = 5000 } },
        { 2, new 矿工招募概率配置() { 招募概率 = new List<float>() { 60, 40, 0 ,0,0}, 升级灵魂 = 30000 } },
        { 3, new 矿工招募概率配置() { 招募概率 = new List<float>() { 45, 55, 10 ,0,0}, 升级灵魂 = 500000 } },
        { 4, new 矿工招募概率配置() { 招募概率 = new List<float>() { 10, 70, 20 ,0,0}, 升级灵魂 = 8000000 } },
        { 5, new 矿工招募概率配置() { 招募概率 = new List<float>() { 0, 70, 30 ,0,0}, 升级灵魂 = 50000000 } },
        { 6, new 矿工招募概率配置() { 招募概率 = new List<float>() { 0, 55, 40 ,5,0}, 升级灵魂 = 200000000 } },
        { 7, new 矿工招募概率配置() { 招募概率 = new List<float>() { 0, 40, 50 ,10,0}, 升级灵魂 =800000000 } },
        { 8, new 矿工招募概率配置() { 招募概率 = new List<float>() { 0, 25, 60 ,15,0}, 升级灵魂 =3500000000 } },
        { 9, new 矿工招募概率配置() { 招募概率 = new List<float>() { 0, 0, 79 ,20,1}, 升级灵魂 = 15000000000 } },
        { 10, new 矿工招募概率配置() { 招募概率 = new List<float>() { 0, 0, 73 ,25,2}, 升级灵魂 =60000000000 } },
    };

    public static Dictionary<int, 矿工阶数上限配置> 矿工阶数上限配置 = new Dictionary<int, 矿工阶数上限配置>()
    {
        { 1, new 矿工阶数上限配置() { 阶数 = 1, 升级灵魂 = 5000 } },
        { 2, new 矿工阶数上限配置() { 阶数 = 2, 升级灵魂 = 30000 } },
        { 3, new 矿工阶数上限配置() { 阶数 = 3, 升级灵魂 = 500000 } },
        { 4, new 矿工阶数上限配置() { 阶数 = 4, 升级灵魂 = 8000000 } },
        { 5, new 矿工阶数上限配置() { 阶数 = 5, 升级灵魂 = 50000000 } },
        { 6, new 矿工阶数上限配置() { 阶数 = 6, 升级灵魂 = 200000000 } },
        { 7, new 矿工阶数上限配置() { 阶数 = 7, 升级灵魂 = 800000000 } },
        { 8, new 矿工阶数上限配置() { 阶数 = 8, 升级灵魂 = 3500000000 } },
        { 9, new 矿工阶数上限配置() { 阶数 = 9, 升级灵魂 = 15000000000 } },
        { 10, new 矿工阶数上限配置() { 阶数 = 10, 升级灵魂=60000000000 } },
    };
    
    public static Dictionary<int, 宝物佩戴上限配置> 宝物佩戴上限配置 = new Dictionary<int, 宝物佩戴上限配置>()
    {
        { 1, new 宝物佩戴上限配置() { 个数 = 1, 升级灵魂 = 5000 } },
        { 2, new 宝物佩戴上限配置() { 个数 = 2, 升级灵魂 = 30000 } },
        { 3, new 宝物佩戴上限配置() { 个数 = 3, 升级灵魂 = 500000 } },
        { 4, new 宝物佩戴上限配置() { 个数 = 4, 升级灵魂 = 8000000 } },
        { 5, new 宝物佩戴上限配置() { 个数 = 5, 升级灵魂 = 50000000 } },
        { 6, new 宝物佩戴上限配置() { 个数 = 6, 升级灵魂 = 250000000 } },
        { 7, new 宝物佩戴上限配置() { 个数 = 7, 升级灵魂 = 1000000000 } },
        { 8, new 宝物佩戴上限配置() { 个数 = 8, 升级灵魂 = 3000000000 } },
        { 9, new 宝物佩戴上限配置() { 个数 = 9, 升级灵魂 = 10000000000 } },
        { 10, new 宝物佩戴上限配置() { 个数 = 10, 升级灵魂=50000000000 } }, };

    public static Dictionary<土层Type, float> 土层米数 = new Dictionary<土层Type, float>()
    {
        { 土层Type.黑土浅层, 0 },
        { 土层Type.岩石矿层, 1000 },
        { 土层Type.赤铜矿层, 10000 },
        { 土层Type.玄铁深层, 100000 },
        { 土层Type.金玉灵层, 1500000 },
        { 土层Type.紫晶幻层, 30000000 },
        { 土层Type.地火熔层, 1000000000 },
        { 土层Type.深渊暗层, 100000000000 },
        { 土层Type.归墟混元层,30000000000000},
        { 土层Type.太初本源层,30000000000000000},
        { 土层Type.无量空处层, 999999999999999999 },
    };
    private static readonly Dictionary<土层Type, 语言Key> 土层名称多语言原文 = new Dictionary<土层Type, 语言Key>()
    {
        { 土层Type.黑土浅层, new 语言Key(){ 简体中文="黑土浅层", 繁体中文="黑土淺層", 英文="Topsoil", 日文="黒土浅層", 韩文="흑토 얕은 층", 泰文="ดินดำตื้น" } },
        { 土层Type.岩石矿层, new 语言Key(){ 简体中文="岩石矿层", 繁体中文="岩石礦層", 英文="Rock Ore", 日文="岩石鉱層", 韩文="암석 광층", 泰文="แร่หิน" } },
        { 土层Type.赤铜矿层, new 语言Key(){ 简体中文="赤铜矿层", 繁体中文="赤銅礦層", 英文="Copper Ore", 日文="赤銅鉱層", 韩文="적동 광층", 泰文="แร่ทองแดง" } },
        { 土层Type.玄铁深层, new 语言Key(){ 简体中文="玄铁深层", 繁体中文="玄鐵深層", 英文="Deep Iron", 日文="玄鉄深層", 韩文="현철 심층", 泰文="เหล็กลึก" } },
        { 土层Type.金玉灵层, new 语言Key(){ 简体中文="金玉灵层", 繁体中文="金玉靈層", 英文="Gold Jade", 日文="金玉霊層", 韩文="금옥 영층", 泰文="หยกทอง" } },
        { 土层Type.紫晶幻层, new 语言Key(){ 简体中文="紫晶幻层", 繁体中文="紫晶幻層", 英文="Amethyst", 日文="紫晶幻層", 韩文="자정 환층", 泰文="ผลึกม่วง" } },
        { 土层Type.地火熔层, new 语言Key(){ 简体中文="地火熔层", 繁体中文="地火熔層", 英文="Magma", 日文="地火熔層", 韩文="지화 용층", 泰文="แมกมา" } },
        { 土层Type.深渊暗层, new 语言Key(){ 简体中文="深渊暗层", 繁体中文="深淵暗層", 英文="Abyss", 日文="深淵暗層", 韩文="심연 암층", 泰文="เหวมืด" } },
        { 土层Type.归墟混元层, new 语言Key(){ 简体中文="归墟混元层", 繁体中文="歸墟混元層", 英文="Guixu Chaos", 日文="帰墟混元層", 韩文="귀허 혼원층", 泰文="เกยซวี๋" } },
        { 土层Type.太初本源层, new 语言Key(){ 简体中文="太初本源层", 繁体中文="太初本源層", 英文="Taichu Origin", 日文="太初本源層", 韩文="태초 본원층", 泰文="ไท่ชู" } },
    };

    private static readonly Dictionary<语言Type, Dictionary<土层Type, string>> 多语言土层名称缓存
        = new Dictionary<语言Type, Dictionary<土层Type, string>>();

    /// <summary>土层名称：按当前语言即时返回；简中直接返回原表，其他语言构建后缓存。</summary>
    public static Dictionary<土层Type, string> 多语言土层名称
    {
        get
        {
            var lang = PlayerData.S.当前语言;
            if (lang == 语言Type.简体中文) return 土层名称;
            if (!多语言土层名称缓存.TryGetValue(lang, out var dict))
            {
                dict = new Dictionary<土层Type, string>();
                foreach (var kv in 土层名称)
                    dict[kv.Key] = 土层名称多语言原文.TryGetValue(kv.Key, out var key) ? 取多语言(key) : kv.Value;
                多语言土层名称缓存[lang] = dict;
            }
            return dict;
        }
    }

    public static Dictionary<土层Type, string> 土层名称 = new Dictionary<土层Type, string>()
    {
        { 土层Type.黑土浅层, "黑土浅层"},
        { 土层Type.岩石矿层, "岩石矿层" },
        { 土层Type.赤铜矿层, "赤铜矿层" },
        { 土层Type.玄铁深层, "玄铁深层" },
        { 土层Type.金玉灵层, "金玉灵层" },
        { 土层Type.紫晶幻层, "紫晶幻层" },
        { 土层Type.地火熔层, "地火熔层" },
        { 土层Type.深渊暗层, "深渊暗层" },
        { 土层Type.归墟混元层, "归墟混元层" },
        { 土层Type.太初本源层, "太初本源层" },
    };

    public static float Get矿工升星价格(int 阶数, QualityType qualityType)
    {
        float 基础 = 基础升星碎片[阶数];
        switch (qualityType)
        {
            case QualityType.黄品:
                基础*=升星品质倍数[0];
                break;
            case QualityType.地品:
                基础*=升星品质倍数[1];
                break;
            case QualityType.宇品:
                基础*=升星品质倍数[2];
                break;
            case QualityType.洪品:
                基础*=升星品质倍数[3];
                break;
            case QualityType.荒品:
                基础*=升星品质倍数[4];
                break;
        }

        return 基础;
    }
    
    public static float Get矿工分解价格(int 阶数, QualityType qualityType)
    {
        float 基础 = 基础矿工分解碎片[阶数];
        switch (qualityType)
        {
            case QualityType.黄品:
                基础*=升星品质倍数[0];
                break;
            case QualityType.地品:
                基础*=升星品质倍数[1];
                break;
            case QualityType.宇品:
                基础*=升星品质倍数[2];
                break;
            case QualityType.洪品:
                基础*=升星品质倍数[3];
                break;
            case QualityType.荒品:
                基础*=升星品质倍数[4];
                break;
        }

        基础 *= (1f + 当前总宝物属性.解雇增多 / 100f);
        return 基础;
    }

    public static List<float> 升星品质倍数 = new List<float>() { 1,2,4,8,15};

    public static Dictionary<int, float> 基础升星碎片 = new Dictionary<int, float>()
    {
        {1,30},
        {2,150},
        {3,600},
        {4,3000},
        {5,13000},
        {6,60000},
        {7,240000},
        {8,3000000},
        {9,12000000},
        {10,50000000},
    };
    
    public static Dictionary<int, float> 基础矿工分解碎片 = new Dictionary<int, float>()
    {
        {1,30},
        {2,100},
        {3,300},
        {4,1000},
        {5,3000},
        {6,10000},
        {7,30000},
        {8,100000},
        {9,300000},
        {10,1000000},
    };


}
