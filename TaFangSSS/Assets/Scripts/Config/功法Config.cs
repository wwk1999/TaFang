using System.Collections.Generic;
using Config;
using UnityEngine;

public enum 功法Type
{
    None,
    // 战士系列
    战士白,
    战士绿,
    战士蓝,
    战士紫,
    战士橙,
    战士粉,
    战士红,
    战士彩,
    // 射手系列
    射手白,
    射手绿,
    射手蓝,
    射手紫,
    射手橙,
    射手粉,
    射手红,
    射手彩,
    // 控制系列
    控制白,
    控制绿,
    控制蓝,
    控制紫,
    控制橙,
    控制粉,
    控制红,
    控制彩,
    // 辅助系列
    辅助白,
    辅助绿,
    辅助蓝,
    辅助紫,
    辅助橙,
    辅助粉,
    辅助红,
    辅助彩,
    // 法师系列
    法师白,
    法师绿,
    法师蓝,
    法师紫,
    法师橙,
    法师粉,
    法师红,
    法师彩,
}

public enum 功法属性Type
{
    None,
    攻击距离,
    冷却缩减,
    暴击伤害,
    控制效果,
    辅助效果,
}

public class 功法属性Item
{
    public 功法属性Type 功法属性Type;
    public float count;
}

public class 功法星级
{
    public int 星星;
    public int 月亮;
    public int 太阳;
    public int 钻石;
}

public class 功法Config
{

    public static Dictionary<功法星级Type, float> 星级增幅Dic = new Dictionary<功法星级Type, float>()
    {
        { 功法星级Type.钻石, 100000 },
        { 功法星级Type.太阳, 3000 },
        { 功法星级Type.月亮, 200 },
        { 功法星级Type.星星, 20 },
    };

    public static float Get功法星级总增幅(int level)
    {
        功法星级 功法星级 = Get功法星级(level);
        float count = 0;
        count += 功法星级.钻石 * 星级增幅Dic[功法星级Type.钻石];
        count += 功法星级.太阳 * 星级增幅Dic[功法星级Type.太阳];
        count += 功法星级.月亮 * 星级增幅Dic[功法星级Type.月亮];
        count += 功法星级.星星 * 星级增幅Dic[功法星级Type.星星];
        return count;
    }
    public static 功法星级 Get功法星级(int level)
    {
        if (level < 0)
        {
            level = 0;
        }

        // 按你的规则：
        // 1个月亮 = 5级
        // 1个太阳 = 25级
        int 钻石 = level / 125;
        int 剩余 = level % 125;

        int 太阳 = 剩余 / 25;
        剩余 = 剩余 % 25;
        int 月亮 = 剩余 / 5;
        剩余 = 剩余 % 5;

        int 星星 = 剩余;

        return new 功法星级
        {
            太阳 = 太阳,
            月亮 = 月亮,
            星星 = 星星,
            钻石=钻石,
        };
    }
    public static int Get功法升级经验(int level)
    {
        if (level <= 5)return 300;
        else if (level <= 10)return 500;
        else if (level <= 15)return 800;
        else if (level <= 20)return 1200;
        else if (level <= 25)return 1500;
        else if (level <= 30)return 1800;
        else if (level <= 35)return 2100;
        else if (level <= 40)return 2500;
        else if (level <= 45)return 3000;
        else if (level <= 50)return 3500;
        else if (level <= 55)return 4500;
        else if (level <= 60)return 5000;
        else if (level <= 65)return 5500;
        else if (level <= 70)return 6000;
        else if (level <= 75)return 6500;
        else if (level <= 80)return 7000;
        else if (level <= 85)return 7500;
        else if (level <= 90)return 8000;
        else if (level <= 95)return 8500;
        else if (level <= 100) return 9000;
        else return 10000;
    }
    
    public static Dictionary<QualityType, int> 功法升星经验 = new Dictionary<QualityType, int>()
    {
        { QualityType.黄品 ,100},
        { QualityType.玄品 ,300},
        { QualityType.地品 ,600},
        { QualityType.天品 ,1200},
        { QualityType.宇品 ,2500},
        { QualityType.宙品 ,5000},
        { QualityType.洪品 ,10000},
        { QualityType.荒品 ,20000},
    };
    
    public static Dictionary<QualityType, int> 功法分解经验 = new Dictionary<QualityType, int>()
    {
        { QualityType.黄品 ,30},
        { QualityType.玄品 ,50},
        { QualityType.地品 ,100},
        { QualityType.天品 ,250},
        { QualityType.宇品 ,500},
        { QualityType.宙品 ,1000},
        { QualityType.洪品 ,2000},
        { QualityType.荒品 ,4000},
    };
    public static Dictionary<功法Type, QualityType> 功法TypeQualityDic = new Dictionary<功法Type, QualityType>()
    {
        // 战士系列
        { 功法Type.战士白, QualityType.黄品 },
        { 功法Type.战士绿, QualityType.玄品 },
        { 功法Type.战士蓝, QualityType.地品 },
        { 功法Type.战士紫, QualityType.天品 },
        { 功法Type.战士橙, QualityType.宇品 },
        { 功法Type.战士粉, QualityType.宙品 },
        { 功法Type.战士红, QualityType.洪品 },
        { 功法Type.战士彩, QualityType.荒品 },

        // 射手系列
        { 功法Type.射手白, QualityType.黄品 },
        { 功法Type.射手绿, QualityType.玄品 },
        { 功法Type.射手蓝, QualityType.地品 },
        { 功法Type.射手紫, QualityType.天品 },
        { 功法Type.射手橙, QualityType.宇品 },
        { 功法Type.射手粉, QualityType.宙品 },
        { 功法Type.射手红, QualityType.洪品 },
        { 功法Type.射手彩, QualityType.荒品 },

        // 控制系列
        { 功法Type.控制白, QualityType.黄品 },
        { 功法Type.控制绿, QualityType.玄品 },
        { 功法Type.控制蓝, QualityType.地品 },
        { 功法Type.控制紫, QualityType.天品 },
        { 功法Type.控制橙, QualityType.宇品 },
        { 功法Type.控制粉, QualityType.宙品 },
        { 功法Type.控制红, QualityType.洪品 },
        { 功法Type.控制彩, QualityType.荒品 },

        // 辅助系列
        { 功法Type.辅助白, QualityType.黄品 },
        { 功法Type.辅助绿, QualityType.玄品 },
        { 功法Type.辅助蓝, QualityType.地品 },
        { 功法Type.辅助紫, QualityType.天品 },
        { 功法Type.辅助橙, QualityType.宇品 },
        { 功法Type.辅助粉, QualityType.宙品 },
        { 功法Type.辅助红, QualityType.洪品 },
        { 功法Type.辅助彩, QualityType.荒品 },

        // 法师系列
        { 功法Type.法师白, QualityType.黄品 },
        { 功法Type.法师绿, QualityType.玄品 },
        { 功法Type.法师蓝, QualityType.地品 },
        { 功法Type.法师紫, QualityType.天品 },
        { 功法Type.法师橙, QualityType.宇品 },
        { 功法Type.法师粉, QualityType.宙品 },
        { 功法Type.法师红, QualityType.洪品 },
        { 功法Type.法师彩, QualityType.荒品 },
    };

    public static string Get多语言功法名(功法Type 功法Type)
    {
        if (多语言功法名Dic.TryGetValue(功法Type, out var key)) return 取多语言(key);
        return 功法名Dic.TryGetValue(功法Type, out var name) ? name : "";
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

    public static Dictionary<功法Type, 语言Key> 多语言功法名Dic = new Dictionary<功法Type, 语言Key>()
    {
        // 战士系列
        { 功法Type.战士白, new 语言Key(){ 简体中文 = "莽牛劲", 繁体中文 = "莽牛勁", 英文 = "Bull Force", 日文 = "莽牛勁", 韩文 = "망우근", 泰文 = "กำลังวัวดุ" } },
        { 功法Type.战士绿, new 语言Key(){ 简体中文 = "开山诀", 繁体中文 = "開山訣", 英文 = "Mountain Splitter", 日文 = "開山訣", 韩文 = "개산결", 泰文 = "ระเบิดภูเขา" } },
        { 功法Type.战士蓝, new 语言Key(){ 简体中文 = "碎岳拳", 繁体中文 = "碎嶽拳", 英文 = "Peak Shatter Fist", 日文 = "碎嶽拳", 韩文 = "쇄악권", 泰文 = "หมัดหักยอดเขา" } },
        { 功法Type.战士紫, new 语言Key(){ 简体中文 = "霸体金身", 繁体中文 = "霸體金身", 英文 = "Tyrant Gold Body", 日文 = "覇体金身", 韩文 = "패체금신", 泰文 = "ร่างทองจอมพล" } },
        { 功法Type.战士橙, new 语言Key(){ 简体中文 = "蚩尤战血", 繁体中文 = "蚩尤戰血", 英文 = "Chiyou Battle Blood", 日文 = "蚩尤戦血", 韩文 = "치우전혈", 泰文 = "เลือดสงครามฉือยู" } },
        { 功法Type.战士粉, new 语言Key(){ 简体中文 = "刑天舞干戚", 繁体中文 = "刑天舞干戚", 英文 = "Xingtian Axe Dance", 日文 = "刑天舞干戚", 韩文 = "형천무간척", 泰文 = "นาฏยศัตรู" } },
        { 功法Type.战士红, new 语言Key(){ 简体中文 = "大巫真身", 繁体中文 = "大巫真身", 英文 = "Great Shaman Form", 日文 = "大巫真身", 韩文 = "대무진신", 泰文 = "ร่างแท้จอมหมอผี" } },
        { 功法Type.战士彩, new 语言Key(){ 简体中文 = "混沌开天经", 繁体中文 = "混沌開天經", 英文 = "Chaos Heaven Sutra", 日文 = "混沌開天経", 韩文 = "혼돈개천경", 泰文 = "คัมภีร์เปิดสวรรค์" } },

        // 射手系列
        { 功法Type.射手白, new 语言Key(){ 简体中文 = "穿杨诀", 繁体中文 = "穿楊訣", 英文 = "Willow Piercer", 日文 = "穿楊訣", 韩文 = "천양결", 泰文 = "ทะลุต้นไม้" } },
        { 功法Type.射手绿, new 语言Key(){ 简体中文 = "逐风箭", 繁体中文 = "逐風箭", 英文 = "Windchaser Arrow", 日文 = "逐風箭", 韩文 = "축풍전", 泰文 = "ธูล่าเสียง" } },
        { 功法Type.射手蓝, new 语言Key(){ 简体中文 = "落星弓", 繁体中文 = "落星弓", 英文 = "Starfall Bow", 日文 = "落星弓", 韩文 = "낙성궁", 泰文 = "ธนูดาวตก" } },
        { 功法Type.射手紫, new 语言Key(){ 简体中文 = "破虚神眼", 繁体中文 = "破虛神眼", 英文 = "Voidpiercing Eye", 日文 = "破虚神眼", 韩文 = "파허신안", 泰文 = "ตาพิศวงทะลุ" } },
        { 功法Type.射手橙, new 语言Key(){ 简体中文 = "九日落日箭", 繁体中文 = "九日落日箭", 英文 = "Nine Suns Arrow", 日文 = "九日落日箭", 韩文 = "구일낙일전", 泰文 = "ธูพระอาทิตย์" } },
        { 功法Type.射手粉, new 语言Key(){ 简体中文 = "射日神弓", 繁体中文 = "射日神弓", 英文 = "Sunpiercer Bow", 日文 = "射日神弓", 韩文 = "사일신궁", 泰文 = "ธนูทะลุดวงอาทิตย์" } },
        { 功法Type.射手红, new 语言Key(){ 简体中文 = "太阴凝光诀", 繁体中文 = "太陰凝光訣", 英文 = "Lunar Light Focus", 日文 = "太陰凝光訣", 韩文 = "태음응광결", 泰文 = "สมาธิแสงจันทร์" } },
        { 功法Type.射手彩, new 语言Key(){ 简体中文 = "天道诛仙矢", 繁体中文 = "天道誅仙矢", 英文 = "Heaven Slaying Arrow", 日文 = "天道誅仙矢", 韩文 = "천도주선시", 泰文 = "ธูสวรรค์สังหาร" } },

        // 控制系列
        { 功法Type.控制白, new 语言Key(){ 简体中文 = "缠藤术", 繁体中文 = "纏藤術", 英文 = "Vine Bind", 日文 = "纏藤術", 韩文 = "천등술", 泰文 = "เชือกเถาวง" } },
        { 功法Type.控制绿, new 语言Key(){ 简体中文 = "定身咒", 繁体中文 = "定身咒", 英文 = "Rooting Curse", 日文 = "定身呪", 韩文 = "정신주", 泰文 = "คาถาทำให้ดึง" } },
        { 功法Type.控制蓝, new 语言Key(){ 简体中文 = "画地为牢", 繁体中文 = "畫地為牢", 英文 = "Ground Prison", 日文 = "画地為牢", 韩文 = "화지위로", 泰文 = "ขังบนพื้น" } },
        { 功法Type.控制紫, new 语言Key(){ 简体中文 = "六合锁天阵", 繁体中文 = "六合鎖天陣", 英文 = "Six Realm Heaven Lock", 日文 = "六合鎖天陣", 韩文 = "육합쇄천진", 泰文 = "กำแพงสวรรค์หก" } },
        { 功法Type.控制橙, new 语言Key(){ 简体中文 = "八荒困仙阵", 繁体中文 = "八荒困仙陣", 英文 = "Immortal Binding Array", 日文 = "八荒困仙陣", 韩文 = "팔황곤선진", 泰文 = "อาณาเขตกักเซียน" } },
        { 功法Type.控制粉, new 语言Key(){ 简体中文 = "三千烦恼丝", 繁体中文 = "三千煩惱絲", 英文 = "Three Thousand Threads", 日文 = "三千煩悩絲", 韩文 = "삼천번뇌사", 泰文 = "เส้นความคิด" } },
        { 功法Type.控制红, new 语言Key(){ 简体中文 = "九幽镇魂咒", 繁体中文 = "九幽鎮魂咒", 英文 = "Nine Nether Soul Seal", 日文 = "九幽鎮魂呪", 韩文 = "구유진혼주", 泰文 = "คาถากักวิญญาณ" } },
        { 功法Type.控制彩, new 语言Key(){ 简体中文 = "混沌囚笼", 繁体中文 = "混沌囚籠", 英文 = "Chaos Cage", 日文 = "混沌囚籠", 韩文 = "혼돈우롱", 泰文 = "คอกความโกลาหล" } },

        // 辅助系列
        { 功法Type.辅助白, new 语言Key(){ 简体中文 = "养气诀", 繁体中文 = "養氣訣", 英文 = "Qi Nurture", 日文 = "養気訣", 韩文 = "양기결", 泰文 = "บำเพ็ญวิญญาณ" } },
        { 功法Type.辅助绿, new 语言Key(){ 简体中文 = "济世经", 繁体中文 = "濟世經", 英文 = "Salvation Sutra", 日文 = "済世経", 韩文 = "제세경", 泰文 = "คัมภีร์ช่วยโลก" } },
        { 功法Type.辅助蓝, new 语言Key(){ 简体中文 = "回春功", 繁体中文 = "回春功", 英文 = "Rejuvenation", 日文 = "回春功", 韩文 = "회춘공", 泰文 = "ฟื้นฟู" } },
        { 功法Type.辅助紫, new 语言Key(){ 简体中文 = "造化诀", 繁体中文 = "造化訣", 英文 = "Creation Art", 日文 = "造化訣", 韩文 = "조화결", 泰文 = "ฝีเท้าสร้างสรรค์" } },
        { 功法Type.辅助橙, new 语言Key(){ 简体中文 = "众生渡", 繁体中文 = "眾生渡", 英文 = "Deliverance", 日文 = "衆生渡", 韩文 = "중생도", 泰文 = "ส่งมวลมนุษย์" } },
        { 功法Type.辅助粉, new 语言Key(){ 简体中文 = "万象回春法", 繁体中文 = "萬象回春法", 英文 = "All Revival", 日文 = "万象回春法", 韩文 = "만상회춘법", 泰文 = "ฟื้นฟูทั้งปวง" } },
        { 功法Type.辅助红, new 语言Key(){ 简体中文 = "天道神符决", 繁体中文 = "天道神符訣", 英文 = "Heaven Divine Talisman", 日文 = "天道神符訣", 韩文 = "천도신부결", 泰文 = "คาถาเถาเทวี" } },
        { 功法Type.辅助彩, new 语言Key(){ 简体中文 = "无极造化决", 繁体中文 = "無極造化訣", 英文 = "Boundless Creation", 日文 = "無極造化訣", 韩文 = "무극조화결", 泰文 = "สร้างสรรค์ไร้ขอบ" } },

        // 法师系列
        { 功法Type.法师白, new 语言Key(){ 简体中文 = "聚灵诀", 繁体中文 = "聚靈訣", 英文 = "Spirit Gathering", 日文 = "聚霊訣", 韩文 = "취영결", 泰文 = "รวบรวมวิญญาณ" } },
        { 功法Type.法师绿, new 语言Key(){ 简体中文 = "凝神咒", 繁体中文 = "凝神咒", 英文 = "Focus Curse", 日文 = "凝神呪", 韩文 = "응신주", 泰文 = "สมาธิจิต" } },
        { 功法Type.法师蓝, new 语言Key(){ 简体中文 = "化元功", 繁体中文 = "化元功", 英文 = "Essence Transform", 日文 = "化元功", 韩文 = "화원공", 泰文 = "เปลี่ยนแก่น" } },
        { 功法Type.法师紫, new 语言Key(){ 简体中文 = "神念御天", 繁体中文 = "神念御天", 英文 = "Divine Will Control", 日文 = "神念御天", 韩文 = "신념어천", 泰文 = "จิตพิศวงควบคุม" } },
        { 功法Type.法师橙, new 语言Key(){ 简体中文 = "万法归宗", 繁体中文 = "萬法歸宗", 英文 = "All Laws Return", 日文 = "万法帰宗", 韩文 = "만법귀종", 泰文 = "กฎทั้งปวงเดียวกัน" } },
        { 功法Type.法师粉, new 语言Key(){ 简体中文 = "通玄经", 繁体中文 = "通玄經", 英文 = "Profound Sutra", 日文 = "通玄経", 韩文 = "통현경", 泰文 = "คัมภีร์ลี้ลับ" } },
        { 功法Type.法师红, new 语言Key(){ 简体中文 = "混元道决", 繁体中文 = "混元道訣", 英文 = "Primordial Dao", 日文 = "混元道訣", 韩文 = "혼원도결", 泰文 = "สำเนิดดั้งเดิม" } },
        { 功法Type.法师彩, new 语言Key(){ 简体中文 = "万法本源", 繁体中文 = "萬法本源", 英文 = "Origin of All Laws", 日文 = "万法本源", 韩文 = "만법본원", 泰文 = "ต้นกำเนิดกฎ" } },
    };

    public static Dictionary<功法Type, string> 功法名Dic = new Dictionary<功法Type, string>()
    {
        // 战士系列
        { 功法Type.战士白, "莽牛劲" },
        { 功法Type.战士绿, "开山诀" },
        { 功法Type.战士蓝, "碎岳拳" },
        { 功法Type.战士紫, "霸体金身" },
        { 功法Type.战士橙, "蚩尤战血" },
        { 功法Type.战士粉, "刑天舞干戚" },
        { 功法Type.战士红, "大巫真身" },
        { 功法Type.战士彩, "混沌开天经" },

        // 射手系列
        { 功法Type.射手白, "穿杨诀" },
        { 功法Type.射手绿, "逐风箭" },
        { 功法Type.射手蓝, "落星弓" },
        { 功法Type.射手紫, "破虚神眼" },
        { 功法Type.射手橙, "九日落日箭" },
        { 功法Type.射手粉, "射日神弓" },
        { 功法Type.射手红, "太阴凝光诀" },
        { 功法Type.射手彩, "天道诛仙矢" },

        // 控制系列
        { 功法Type.控制白, "缠藤术" },
        { 功法Type.控制绿, "定身咒" },
        { 功法Type.控制蓝, "画地为牢" },
        { 功法Type.控制紫, "六合锁天阵" },
        { 功法Type.控制橙, "八荒困仙阵" },
        { 功法Type.控制粉, "三千烦恼丝" },
        { 功法Type.控制红, "九幽镇魂咒" },
        { 功法Type.控制彩, "混沌囚笼" },

        // 辅助系列
        { 功法Type.辅助白, "养气诀" },
        { 功法Type.辅助绿, "济世经" },
        { 功法Type.辅助蓝, "回春功" },
        { 功法Type.辅助紫, "造化诀" },
        { 功法Type.辅助橙, "众生渡" },
        { 功法Type.辅助粉, "万象回春法" },
        { 功法Type.辅助红, "天道神符决" },
        { 功法Type.辅助彩, "无极造化决" },

        // 法师系列
        { 功法Type.法师白, "聚灵诀" },
        { 功法Type.法师绿, "凝神咒" },
        { 功法Type.法师蓝, "化元功" },
        { 功法Type.法师紫, "神念御天" },
        { 功法Type.法师橙, "万法归宗" },
        { 功法Type.法师粉, "通玄经" },
        { 功法Type.法师红, "混元道决" },
        { 功法Type.法师彩, "万法本源" },
    };

    public static Dictionary<功法Type, ZhiYeType> 功法职业Dic = new Dictionary<功法Type, ZhiYeType>()
    {
        // 战士系列
        { 功法Type.战士白, ZhiYeType.战士 },
        { 功法Type.战士绿, ZhiYeType.战士 },
        { 功法Type.战士蓝, ZhiYeType.战士 },
        { 功法Type.战士紫, ZhiYeType.战士 },
        { 功法Type.战士粉, ZhiYeType.战士 },
        { 功法Type.战士红, ZhiYeType.战士 },
        { 功法Type.战士橙, ZhiYeType.战士 },
        { 功法Type.战士彩, ZhiYeType.战士 },

        // 射手系列
        { 功法Type.射手白, ZhiYeType.射手 },
        { 功法Type.射手绿, ZhiYeType.射手 },
        { 功法Type.射手蓝, ZhiYeType.射手 },
        { 功法Type.射手紫, ZhiYeType.射手 },
        { 功法Type.射手粉, ZhiYeType.射手 },
        { 功法Type.射手红, ZhiYeType.射手 },
        { 功法Type.射手橙, ZhiYeType.射手 },
        { 功法Type.射手彩, ZhiYeType.射手 },

        // 控制系列
        { 功法Type.控制白, ZhiYeType.控制 },
        { 功法Type.控制绿, ZhiYeType.控制 },
        { 功法Type.控制蓝, ZhiYeType.控制 },
        { 功法Type.控制紫, ZhiYeType.控制 },
        { 功法Type.控制粉, ZhiYeType.控制 },
        { 功法Type.控制红, ZhiYeType.控制 },
        { 功法Type.控制橙, ZhiYeType.控制 },
        { 功法Type.控制彩, ZhiYeType.控制 },

        // 辅助系列
        { 功法Type.辅助白, ZhiYeType.辅助 },
        { 功法Type.辅助绿, ZhiYeType.辅助 },
        { 功法Type.辅助蓝, ZhiYeType.辅助 },
        { 功法Type.辅助紫, ZhiYeType.辅助 },
        { 功法Type.辅助粉, ZhiYeType.辅助 },
        { 功法Type.辅助红, ZhiYeType.辅助 },
        { 功法Type.辅助橙, ZhiYeType.辅助 },
        { 功法Type.辅助彩, ZhiYeType.辅助 },

        // 法师系列
        { 功法Type.法师白, ZhiYeType.法师 },
        { 功法Type.法师绿, ZhiYeType.法师 },
        { 功法Type.法师蓝, ZhiYeType.法师 },
        { 功法Type.法师紫, ZhiYeType.法师 },
        { 功法Type.法师粉, ZhiYeType.法师 },
        { 功法Type.法师红, ZhiYeType.法师 },
        { 功法Type.法师橙, ZhiYeType.法师 },
        { 功法Type.法师彩, ZhiYeType.法师 },
    };
    private static readonly Dictionary<功法Type, 语言Key> 功法介绍多语言原文 = new Dictionary<功法Type, 语言Key>()
    {
        { 功法Type.战士白, new 语言Key(){ 简体中文="蛮牛之力灌注全身，横冲直撞势不可挡，以绝对力量碾压一切对手。", 繁体中文="蠻牛之力灌注全身，橫衝直撞勢不可擋，以絕對力量碾壓一切對手。", 英文="Bull strength fills the body; charging headlong, it crushes all foes with absolute power.", 日文="蛮牛の力が全身に満ち、突進して阻むものなし。絶対の力で全ての敵を圧倒する。", 韩文="만우의 힘이 온몸에 차오르고, 돌진하면 막을 자 없다. 절대의 힘으로 모든 적을 짓밟는다.", 泰文="พลังกระทิงหลั่งไหลทั่วกาย พุ่งชนไม่อาจต้าน ทับขยี้ศัตรูทั้งปวงด้วยพลังเบ็ดเสร็จ" } },
        { 功法Type.战士绿, new 语言Key(){ 简体中文="一斧开山碎石裂地，气吞山河威震八方，势如破竹无人可挡。", 繁体中文="一斧開山碎石裂地，氣吞山河威震八方，勢如破竹無人可擋。", 英文="One axe splits mountains and shatters earth; its might shakes the world, unstoppable.", 日文="一斧で山を開き地を裂く。気は山河を呑み八方を震わせ、破竹の勢いで阻むものなし。", 韩文="도끼 한 번에 산을 가르고 땅을 쪼갠다. 기세가 산하를 삼키고 팔방을 진동시켜 막을 자 없다.", 泰文="ขวานเดียวผ่าเขาแตกแผ่นดิน พลังกลืนภูผาและสั่นสะเทือนทั้งแปดทิศ ไม่อาจต้าน" } },
        { 功法Type.战士蓝, new 语言Key(){ 简体中文="拳碎山岳力贯千钧，刚猛无俦破尽万法，一拳出则天地变色。", 繁体中文="拳碎山嶽力貫千鈞，剛猛無儔破盡萬法，一拳出則天地變色。", 英文="A fist shatters peaks with thousand-weight force, breaking all arts; heaven and earth change color when it lands.", 日文="拳は山岳を砕き力は千鈞を貫く。剛猛比類なく万法を破り、一拳で天地が色を変える。", 韩文="주먹이 산악을 부수고 힘이 천균을 꿰뚫는다. 강맹무쌍하게 만법을 깨뜨려 한 방에 천지가 변색.", 泰文="หมัดทุบขุนเขาสลาย พลังทะลวงพันชั่ง แกร่งกล้าไร้เทียมทาน หมัดเดียวฟ้าดินเปลี่ยนสี" } },
        { 功法Type.战士紫, new 语言Key(){ 简体中文="金刚不坏万法不侵，肉身成圣立于不败，纵横天地唯我独尊。", 繁体中文="金剛不壞萬法不侵，肉身成聖立於不敗，縱橫天地唯我獨尊。", 英文="A diamond body immune to all arts, flesh sanctified and undefeated; supreme across heaven and earth.", 日文="金剛不壊にして万法侵せず、肉身は聖と成り不敗に立つ。天地を縦横し唯我独尊。", 韩文="금강불괴로 만법이 침범 못하고, 육신이 성인이 되어 불패에 선다. 천지를 종횡하며 유아독존.", 泰文="กายเพชรไม่แตกสลาย ไม่อาจล่วงล้ำด้วยเวทใด เนื้อกายศักดิ์สิทธิ์ยืนหยัดไม่พ่าย ทั่วฟ้าดินมีเพียงเรา" } },
        { 功法Type.战士粉, new 语言Key(){ 简体中文="唤醒上古魔血沸腾，战意滔天不死不灭，愈战愈勇直至敌亡。", 繁体中文="喚醒上古魔血沸騰，戰意滔天不死不滅，愈戰愈勇直至敵亡。", 英文="Ancient demon blood boils awake; boundless fighting spirit, immortal, growing fiercer until the foe falls.", 日文="上古の魔血を呼び覚まし沸き立たせる。戦意は天を覆い不死不滅、敵が滅ぶまで戦い続ける。", 韩文="상고의 마혈을 깨워 끓어오른다. 전의가 하늘을 덮고 불사불멸, 적이 죽을 때까지 더 강해진다.", 泰文="ปลุกเลือดมารโบราณให้เดือดพล่าน จิตนักรบครอบฟ้า ไม่ตายไม่ดับ ยิ่งสู้ยิ่งกล้าจนศัตรูล่มสลาย" } },
        { 功法Type.战士红, new 语言Key(){ 简体中文="以乳为目以脐为口，刑天舞干戚永不息，战天斗地至死方休。", 繁体中文="以乳為目以臍為口，刑天舞干戚永不息，戰天鬥地至死方休。", 英文="Eyes on the chest and mouth at the navel, Xingtian dances axe and shield forever, fighting heaven and earth unto death.", 日文="乳を目とし臍を口とす刑天、干戚を振るい止むことなし。天地と戦い死して止む。", 韩文="젖을 눈 삼고 배꼽을 입 삼은 형천, 도끼와 방패를 영원히 휘두르며 천지와 싸워 죽어서야 멈춘다.", 泰文="ตาแทนนม ปากแทนสะดือ สิงเทียนร่ายขวานโล่ไม่หยุด สู้ฟ้าดินจนสิ้นใจ" } },
        { 功法Type.战士橙, new 语言Key(){ 简体中文="盘古后裔真身降临，肉身破万法力拔山河，一拳可碎星辰日月。", 繁体中文="盤古後裔真身降臨，肉身破萬法力拔山河，一拳可碎星辰日月。", 英文="The true form of Pangu's descendant descends; flesh breaks all arts, strength uproots mountains, one punch shatters stars, sun and moon.", 日文="盤古の末裔の真身が降臨。肉身は万法を破り力は山河を抜く。一拳で星辰日月を砕く。", 韩文="반고의 후예 진신이 강림. 육신은 만법을 깨고 힘은 산하를 뽑는다. 한 방에 성신일월을 부순다.", 泰文="ร่างจริงทายาทผานกู่ลงมา เนื้อกายทำลายทุกเวท พลังถอนภูผา หมัดเดียวทุบดวงดาวตะวันจันทราสลาย" } },
        { 功法Type.战士彩, new 语言Key(){ 简体中文="开天辟地之力加身，一拳碎虚空万法皆破，混沌之中唯我称尊。", 繁体中文="開天闢地之力加身，一拳碎虛空萬法皆破，混沌之中唯我稱尊。", 英文="Endowed with the power that split heaven from earth; one punch shatters the void and all arts, sole sovereign amid chaos.", 日文="天地開闢の力を身に宿し、一拳で虚空を砕き万法を破る。混沌の中唯我が尊。", 韩文="천지를 가른 힘을 지녀 한 방에 허공을 부수고 만법을 깨뜨린다. 혼돈 속 유일한 존귀.", 泰文="พลังแยกฟ้าดินสถิตในกาย หมัดเดียวทุบสุญญากาศและทุกเวทสลาย ในความโกลาหลมีเพียงเราที่เป็นใหญ่" } },

        { 功法Type.射手白, new 语言Key(){ 简体中文="百步穿杨箭无虚发，精准无双例不虚发，一箭出则敌首落地。", 繁体中文="百步穿楊箭無虛發，精準無雙例不虛發，一箭出則敵首落地。", 英文="A hundred paces through the willow leaf, no arrow wasted, unmatched precision; one shot and the foe's head falls.", 日文="百歩の柳を射抜き矢は無駄なし。比類なき正確さ、一矢で敵の首が落ちる。", 韩文="백 보 밖 버들잎을 꿰뚫어 헛射 없이 명중. 무쌍한 정확도로 한 발에 적의 목이 떨어진다.", 泰文="ร้อยก้าวทะลุใบหลิว ลูกธนูไม่พลาด แม่นยำไร้เทียมทาน ยิงนัดเดียวศัตรูขาดหัว" } },
        { 功法Type.射手绿, new 语言Key(){ 简体中文="追风逐电快如流星，敌人尚未察觉箭至，已穿喉而过命丧当场。", 繁体中文="追風逐電快如流星，敵人尚未察覺箭至，已穿喉而過命喪當場。", 英文="Chasing wind and lightning, swift as a meteor; the foe never sees the arrow before it pierces the throat.", 日文="風を追い電を逐う流星の速さ。敵が気づかぬうちに喉を貫かれ絶命する。", 韩文="바람을 쫓고 번개를 다투는 유성의 속도. 적이 알아채기 전에 목을 꿰뚫려 숨진다.", 泰文="ไล่ลมไล่ฟ้าไวดั่งดาวตก ก่อนศัตรูรู้ตัว ลูกธนูก็ทะลุคอสิ้นใจ" } },
        { 功法Type.射手蓝, new 语言Key(){ 简体中文="弯弓射星坠落九天，一箭出可定乾坤，万里之外取敌首级。", 繁体中文="彎弓射星墜落九天，一箭出可定乾坤，萬里之外取敵首級。", 英文="Bending the bow to shoot stars down from the nine heavens; one arrow decides the world, taking heads from ten thousand miles.", 日文="弓を引き九天の星を射落とす。一矢で乾坤を定め、万里の外より敵の首を取る。", 韩文="활을 당겨 구천의 별을 떨어뜨린다. 한 발로 건곤을 정하고 만 리 밖에서 적의 목을 베어 온다.", 泰文="ง้างธนูยิงดาวร่วงจากฟ้าเก้าชั้น ธนูดอกเดียวกำหนดฟ้าดิน เก็บหัวศัตรูได้ไกลหมื่นลี้" } },
        { 功法Type.射手紫, new 语言Key(){ 简体中文="洞虚破妄无所遁形，万物皆在神眼之中，箭箭穿心例不虚发。", 繁体中文="洞虛破妄無所遁形，萬物皆在神眼之中，箭箭穿心例不虛發。", 英文="Piercing illusion, nothing can hide; all things lie within the divine eye, every arrow through the heart.", 日文="虚を洞し妄を破り逃れられぬ。万物は神眼の内、矢はことごとく心を貫く。", 韩文="허를 꿰뚫고 망을 깨뜨려 숨을 곳 없다. 만물이 신안 안에 있어 화살마다 심장을 꿰뚫는다.", 泰文="ทะลวงสุญญาทำลายมายาไร้ที่ซ่อน สรรพสิ่งอยู่ในเนตรทิพย์ ทุกธนูทะลุหัวใจ" } },
        { 功法Type.射手粉, new 语言Key(){ 简体中文="后羿遗技九日齐坠，一箭惊天动地泣神，上古神射威震八方。", 繁体中文="后羿遺技九日齊墜，一箭驚天動地泣神，上古神射威震八方。", 英文="Houyi's legacy: nine suns fall together. One arrow shakes heaven and earth and moves the gods; ancient divine archery awes the world.", 日文="后羿の遺技、九つの太陽が斉しく落つ。一矢は天地を驚かせ神を泣かす。上古の神射が八方を震わす。", 韩文="후예의 유기, 아홉 해가 함께 떨어진다. 한 발이 천지를 놀라게 하고 신을 울린다. 상고의 신궁이 팔방을 진동.", 泰文="วิชาที่โฮ่วอี้ทิ้งไว้ ดวงอาทิตย์เก้าดวงร่วงพร้อมกัน ธนูเดียวสะเทือนฟ้าดินจนเทวาลหลั่งน้ำตา ธนูเทวะโบราณสะเทือนแปดทิศ" } },
        { 功法Type.射手红, new 语言Key(){ 简体中文="羿射九日万古留名，神弓一出天下皆惊，射日之威无人可敌。", 繁体中文="羿射九日萬古留名，神弓一出天下皆驚，射日之威無人可敵。", 英文="Yi's shooting of the nine suns is famed through the ages; the divine bow stuns the world, none can rival the might that shot the suns.", 日文="羿が九日を射た名は万古に残る。神弓が出れば天下皆驚く。射日の威に敵う者なし。", 韩文="예가 아홉 해를 쏜 이름이 만고에 남는다. 신궁이 나오면 천하가 놀란다. 해를 쏜 위엄에 적수 없다.", 泰文="ชื่อของอี้ที่ยิงดวงอาทิตย์เก้าดวงคงอยู่ชั่วนิรันดร์ ธนูเทวะออกมาทั่วหล้าตกใจ ฤทธิ์ยิงตะวันไร้ผู้ต้าน" } },
        { 功法Type.射手橙, new 语言Key(){ 简体中文="月华凝箭穿魂夺魄，无形无影防不胜防，一箭出则神魂俱灭。", 繁体中文="月華凝箭穿魂奪魄，無形無影防不勝防，一箭出則神魂俱滅。", 英文="Moonlight condenses into an arrow that pierces the soul and steals the spirit; formless and shadowless, impossible to guard, one shot and soul and spirit perish.", 日文="月華は矢と凝り魂を貫き魄を奪う。形も影もなく防ぎようがない。一矢で神魂ことごとく滅す。", 韩文="월화가 화살로 응집되어 혼을 꿰뚫고 백을 빼앗는다. 형체도 그림자도 없어 막을 수 없다. 한 발에 신혼이 모두 소멸.", 泰文="แสงจันทราก่อเป็นธนูทะลวงวิญญาณ ไร้รูปร่างไร้เงาเกินจะป้องกัน ธนูดอกเดียววิญญาณดับสิ้น" } },
        { 功法Type.射手彩, new 语言Key(){ 简体中文="代天行罚一箭诛仙，天道之下皆为蝼蚁，神罚之矢无人能挡。", 繁体中文="代天行罰一箭誅仙，天道之下皆為螻蟻，神罰之矢無人能擋。", 英文="Executing heaven's punishment, one arrow slays immortals; beneath the heavenly Dao all are ants, and none can stop the arrow of divine retribution.", 日文="天に代わり罰を執行し一矢で仙を誅す。天道の下は皆蟻、神罰の矢を阻む者なし。", 韩文="하늘을 대신해 벌을 집행하고 한 발로 선을 죽인다. 천도 아래는 모두 개미, 신벌의 화살을 막을 자 없다.", 泰文="พิพากษาแทนฟ้า ธนูเดียวสังหารเซียน ใต้ทางฟ้าล้วนเป็นมด ไม่อาจต้านธนูแห่งการลงทัณฑ์" } },

        { 功法Type.控制白, new 语言Key(){ 简体中文="荆棘缠身寸步难行，藤蔓束缚困敌于方寸之间，动弹不得任人宰割。", 繁体中文="荊棘纏身寸步難行，藤蔓束縛困敵於方寸之間，動彈不得任人宰割。", 英文="Thorns bind the body so no step can be taken; vines trap foes within a square inch, unable to move and left to slaughter.", 日文="荊棘が身を縛り一歩も動けず、蔦が敵を方寸に閉じ込める。身動きできずなすすべもない。", 韩文="가시가 몸을 휘감아 한 걸음도 못 떼고, 덩굴이 적을 한 뼘 안에 가둔다. 꼼짝 못해 도살당한다.", 泰文="หนามพันกายก้าวไม่ออก เถาวัลย์มัดศัตรูไว้ในพื้นที่คืบเดียว ขยับไม่ได้任由ถูกเชือด" } },
        { 功法Type.控制绿, new 语言Key(){ 简体中文="言出法随定住身形，一语既出敌人僵立，如坠冰窟无法挣脱。", 繁体中文="言出法隨定住身形，一語既出敵人僵立，如墜冰窟無法掙脫。", 英文="Words become law and freeze the body; one utterance and the foe stands rigid as if in an ice pit, unable to break free.", 日文="言えば法が随い身形を止める。一言で敵は凍りつき、氷窟に落ちたように逃れられない。", 韩文="말하면 법이 따라 몸을 묶는다. 한마디에 적이 얼어붙어 얼음굴에 빠진 듯 벗어나지 못한다.", 泰文="พูดแล้วธรรมตามมา หยุดกายไว้ คำเดียวศัตรูแข็งค้าง ราวตกเหวน้ำแข็ง ไม่อาจหลุดพ้น" } },
        { 功法Type.控制蓝, new 语言Key(){ 简体中文="一指画地自成囚笼，困锁万物无处可逃，方圆之内皆为牢狱。", 繁体中文="一指畫地自成囚籠，困鎖萬物無處可逃，方圓之內皆為牢獄。", 英文="One finger draws a line and a cage forms; all things are locked in with nowhere to flee, and within the circle is a prison.", 日文="一指で地に線を引けば囚籠となる。万物を閉じ込め逃げ場なし。円内はすべて牢獄。", 韩文="손가락 하나로 땅에 선을 그으면 우리가 된다. 만물을 가두어 도망칠 곳 없고 원 안은 모두 감옥.", 泰文="ชี้นิ้วลากเส้นบนดินเกิดกรงขัง ล็อกสรรพสิ่งไร้ที่หนี ในวงกลมล้วนเป็นคุก" } },
        { 功法Type.控制紫, new 语言Key(){ 简体中文="封锁六合困锁苍穹，天地四方皆为囚笼，插翅难逃插翅难飞。", 繁体中文="封鎖六合困鎖蒼穹，天地四方皆為囚籠，插翅難逃插翅難飛。", 英文="Sealing the six directions and locking the sky; heaven and earth on all sides become a cage, and even wings cannot escape.", 日文="六合を封鎖し蒼穹を閉じ込める。天地四方ことごとく囚籠、翼があっても逃れられない。", 韩文="육합을 봉쇄하고 창궁을 가둔다. 천지사방이 모두 우리, 날개가 있어도 도망칠 수 없다.", 泰文="ผนึกทั้งหกทิศล็อกท้องฟ้า ฟ้าดินสี่ด้านล้วนเป็นกรง แม้มีปีกก็หนีไม่พ้น" } },
        { 功法Type.控制粉, new 语言Key(){ 简体中文="八荒之力结为大阵，仙神难脱万古牢笼，阵中万物皆受禁锢。", 繁体中文="八荒之力結為大陣，仙神難脫萬古牢籠，陣中萬物皆受禁錮。", 英文="The power of the eight wastes forms a grand array; even immortals and gods cannot escape the eternal cage, and all within are bound.", 日文="八荒の力が大陣を結び、仙神も万古の牢籠を逃れられない。陣中の万物は皆禁固される。", 韩文="팔황의 힘이 대진을 이루어 선신도 만고의 우리를 벗어나지 못한다. 진중 만물이 모두 속박된다.", 泰文="พลังแปดแดนก่อเป็นมหาค่าย แม้เซียนเทวะก็หนีคุกนิรันดร์ไม่พ้น สรรพสิ่งในค่ายล้วนถูกกัก" } },
        { 功法Type.控制红, new 语言Key(){ 简体中文="情丝缠绕神智沉沦，坠入无尽轮回之痛，心神失守永堕黑暗。", 繁体中文="情絲纏繞神智沉淪，墜入無盡輪迴之痛，心神失守永墮黑暗。", 英文="Threads of emotion entangle and the mind sinks, falling into the pain of endless reincarnation; sanity lost, forever into darkness.", 日文="情の糸が絡み神智は沈み、果てなき輪廻の苦へ堕ちる。心神を失い永遠に闇へ。", 韩文="정념의 실이 얽혀 신지가 가라앉고 끝없는 윤회의 고통에 빠진다. 심신을 잃어 영원히 어둠으로.", 泰文="ด้ายอารมณ์พันรัดจิตใจจมดิ่ง ตกลงสู่ความเจ็บปวดเวียนว่ายไม่สิ้นสุด สติแตกสลายจมสู่ความมืดตลอดกาล" } },
        { 功法Type.控制橙, new 语言Key(){ 简体中文="九幽之力镇压神魂，永世不得超生轮回，魂魄被锁万劫不复。", 繁体中文="九幽之力鎮壓神魂，永世不得超生輪迴，魂魄被鎖萬劫不復。", 英文="The power of the nine abyss suppresses the soul; never to transcend reincarnation, the spirit is locked for ten thousand kalpas without redemption.", 日文="九幽の力が神魂を鎮圧し、永世に輪廻を超えられない。魂魄は鎖され万劫復たらず。", 韩文="구유의 힘이 신혼을 진압해 영원히 윤회를 초월하지 못한다. 혼백이 묶여 만겁 동안 구원 없다.", 泰文="พลังนรกเก้าชั้นกดทับวิญญาณ ไม่มีวันข้ามเวียนว่าย วิญญาณถูกล็อกหมื่นกัลป์ไม่ฟื้นคืน" } },
        { 功法Type.控制彩, new 语言Key(){ 简体中文="混沌之力化为囚笼，禁锢天地万法皆封，大道之下无人可破。", 繁体中文="混沌之力化為囚籠，禁錮天地萬法皆封，大道之下無人可破。", 英文="The power of chaos becomes a cage; heaven and earth are bound and all arts sealed, and none beneath the Dao can break it.", 日文="混沌の力が囚籠と化し、天地を禁固し万法を封ず。大道の下これを破る者なし。", 韩文="혼돈의 힘이 우리가 되어 천지를 가두고 만법을 봉한다. 대도 아래 이를 깰 자 없다.", 泰文="พลังความโกลาหลกลายเป็นกรง กักฟ้าดินผนึกทุกเวท ภายใต้เต๋าไม่มีผู้ทำลายได้" } },

        { 功法Type.辅助白, new 语言Key(){ 简体中文="温养元气强身健体，固本培元奠定修行之基，百病不侵气脉悠长。", 繁体中文="溫養元氣強身健體，固本培元奠定修行之基，百病不侵氣脈悠長。", 英文="Nourishing vital energy and strengthening the body; firming the foundation of cultivation, immune to all illness, with enduring meridians.", 日文="元気を温養し体を強め、本源を固めて修行の基を定める。百病侵さず気脈は長い。", 韩文="원기를 보양해 몸을 강하게 하고 근본을 굳혀 수행의 터를 다진다. 백병이 침범 못하고 기맥이 길다.", 泰文="หล่อเลี้ยงพลังปราณให้กายแข็งแรง ตั้งรากฐานการบำเพ็ญ โรคภัยไม่กล้ำกราย เส้นลมยืนยาว" } },
        { 功法Type.辅助绿, new 语言Key(){ 简体中文="心怀济世之念苍生，初通医理救人于危难，悬壶济世普惠众生。", 繁体中文="心懷濟世之念蒼生，初通醫理救人於危難，懸壺濟世普惠眾生。", 英文="A heart set on saving the world; first mastery of medicine rescues people in peril and heals all beings.", 日文="世を救う心を抱き、医理に初めて通じて危難の人を救う。懸壺の志で衆生を恵む。", 韩文="세상을 구하려는 마음으로 의리를 처음 통달해 위난의 사람을 구한다. 세상을 돕는 뜻으로 중생을 이롭게.", 泰文="ใจมุ่งช่วยโลก เข้าใจการแพทย์เบื้องต้น ช่วยคนยามวิกฤต ใช้ยาช่วยสรรพชีวิต" } },
        { 功法Type.辅助蓝, new 语言Key(){ 简体中文="枯木回春生机流转，愈合一切伤痛创伤，气血充盈活力焕发。", 繁体中文="枯木回春生機流轉，癒合一切傷痛創傷，氣血充盈活力煥發。", 英文="Dead wood blooms again as life flows; all wounds heal, qi and blood surge, and vitality is renewed.", 日文="枯れ木に春が戻り生気が巡る。あらゆる傷を癒し、気血満ちて活力が甦る。", 韩文="마른 나무에 봄이 돌아와 생기가 흐른다. 모든 상처를 치유하고 기혈이 충만해 활력이 되살아난다.", 泰文="ไม้แห้งผลิบานอีกครั้ง พลังชีวิตหมุนเวียน รักษาบาดแผลทั้งปวง เลือดลมเต็มเปี่ยมชีวิตชีวาคืนมา" } },
        { 功法Type.辅助紫, new 语言Key(){ 简体中文="夺天地之造化玄机，补众生之缺漏缺陷，逆转生死起死回生。", 繁体中文="奪天地之造化玄機，補眾生之缺漏缺陷，逆轉生死起死回生。", 英文="Seizing the secret creation of heaven and earth, mending the flaws of all beings, reversing life and death to raise the dead.", 日文="天地の造化の玄機を奪い、衆生の欠損を補う。生死を逆転し死者を甦らせる。", 韩文="천지 조화의 현기를 빼앗아 중생의 결함을 보충하고 생사를 역전시켜 죽은 자를 살린다.", 泰文="ฉวยกลไกสรรค์สร้างฟ้าดิน เติมเต็มข้อบกพร่องสรรพชีวิต พลิกชีวิตความตายให้ฟื้นคืน" } },
        { 功法Type.辅助粉, new 语言Key(){ 简体中文="渡尽众生福泽万物，大爱无疆慈悲为怀，普度天下惠及苍生。", 繁体中文="渡盡眾生福澤萬物，大愛無疆慈悲為懷，普度天下惠及蒼生。", 英文="Ferrying all beings and blessing all things; boundless love and compassion, salvation for the whole world.", 日文="衆生を渡し万物に福を及ぼす。大愛無疆、慈悲を旨とし天下を普度し蒼生を恵む。", 韩文="중생을 건네고 만물에 복을 준다. 대애무강 자비를 품어 천하를 건네 창생을 이롭게.", 泰文="ข้ามพาสรรพชีวิตให้พรแก่สรรพสิ่ง เมตตาไร้ขอบเขต ยื่นมือช่วยทั่วหล้าเป็นประโยชน์แก่สรรพชีวิต" } },
        { 功法Type.辅助红, new 语言Key(){ 简体中文="一念回春万象复苏，枯骨亦可生肉活命，造化之力妙手回春。", 繁体中文="一念回春萬象復甦，枯骨亦可生肉活命，造化之力妙手回春。", 英文="One thought brings spring and all things revive; even dry bones grow flesh and live, and the power of creation heals with wondrous hands.", 日文="一念で春が戻り万象が甦る。枯骨も肉を生み命を得る。造化の力、妙手回春。", 韩文="한 생각에 봄이 돌아와 만상이 소생. 마른 뼈도 살이 붙어 살아난다. 조화의 힘, 묘수회춘.", 泰文="เพียงคิดเดียวฤดูใบไม้ผลิมา สรรพสิ่งฟื้นคืน กระดูกแห้งยังเกิดเนื้อมีชีวิต พลังสรรค์สร้างมือวิเศษคืนชีพ" } },
        { 功法Type.辅助橙, new 语言Key(){ 简体中文="绘制天道神纹，引动天威福泽众生，护体加持所向披靡。", 繁体中文="繪製天道神紋，引動天威福澤眾生，護體加持所向披靡。", 英文="Inscribing divine patterns of the heavenly Dao and invoking heaven's might to bless all beings; with protective boons, unstoppable.", 日文="天道の神紋を描き、天威を引き衆生に福を与える。護体の加護を得て向かう所敵なし。", 韩文="천도의 신문을 그려 천위를 끌어 중생에 복을 준다. 호체 가호로 막을 자 없다.", 泰文="วาดลวดลายเทวะแห่งทางฟ้า ดึงอานุภาพฟ้าให้พรสรรพชีวิต มีการคุ้มครองกายไร้ผู้ต้าน" } },
        { 功法Type.辅助彩, new 语言Key(){ 简体中文="无极生造化天地开，生生不息万灵永昌盛，福泽绵长泽被苍生。", 繁体中文="無極生造化天地開，生生不息萬靈永昌盛，福澤綿長澤被蒼生。", 英文="From the limitless comes creation and heaven and earth open; life endless and all spirits forever flourish, blessings long upon all beings.", 日文="無極より造化が生まれ天地が開く。生生不息、万霊は永く栄え、福沢は長く蒼生を潤す。", 韩文="무극에서 조화가 나와 천지가 열린다. 생생불식, 만령이 길이 번창하고 복이 길게 창생을 적신다.", 泰文="จากไร้ขอบเขตเกิดสรรค์สร้างฟ้าดินเปิด สรรพชีวิตไม่สิ้นสุดหมื่นวิญญาณรุ่งเรืองตลอด พรยาวนานหลั่งสรรพชีวิต" } },

        { 功法Type.法师白, new 语言Key(){ 简体中文="汇聚天地灵气入体，感应元素初源之力，法力初生道基始成。", 繁体中文="匯聚天地靈氣入體，感應元素初源之力，法力初生道基始成。", 英文="Gathering heaven-and-earth qi into the body and sensing the primal power of the elements; mana is born and the Dao foundation forms.", 日文="天地の霊気を集めて体内に取り込み、元素の初源の力を感応する。法力が初生し道基が成る。", 韩文="천지 영기를 모아 몸에 들이고 원소 원초의 힘을 감응한다. 법력이 처음 생기고 도기가 이루어진다.", 泰文="รวมวิญญาณฟ้าดินเข้าสู่กาย รับรู้พลังต้นธาตุ พลังเวทเกิดใหม่รากฐานเต๋าเริ่มก่อ" } },
        { 功法Type.法师绿, new 语言Key(){ 简体中文="凝神静气精神御法，心念通达天地万物，一念起则风云变色。", 繁体中文="凝神靜氣精神御法，心念通達天地萬物，一念起則風雲變色。", 英文="Focusing the mind and calming qi, spirit commands the law; thoughts reach all things, and one thought turns wind and clouds.", 日文="神を凝らし気を静め精神で法を御す。心念は天地万物に通じ、一念で風雲が色を変える。", 韩文="정신을 모으고 기를 가라앉혀 정신으로 법을 다스린다. 심념이 천지만물에 통하고 한 생각에 풍운이 변색.", 泰文="รวมจิตสงบกำลัง จิตควบคุมเวท ความคิดถึงสรรพสิ่ง คิดเดียวลมเมฆเปลี่ยนสี" } },
        { 功法Type.法师蓝, new 语言Key(){ 简体中文="化灵为元法力澎湃，施法连绵不绝如缕，以一敌众游刃有余。", 繁体中文="化靈為元法力澎湃，施法連綿不絕如縷，以一敵眾游刃有餘。", 英文="Transforming spirit into primordial power, mana surges; casting flows endlessly and one fights many with ease.", 日文="霊を元と化し法力澎湃。施法は途切れず続き、一対多も余裕をもって戦う。", 韩文="영을 원으로 바꿔 법력이 넘친다. 시전이 끊임없이 이어져 하나로 여럿을 여유롭게 상대한다.", 泰文="เปลี่ยนวิญญาณเป็นพลังต้นธาตุ พลังเวทล้นหลาม ร่ายเวทไม่ขาดสาย หนึ่งต่อหลายอย่างสบาย" } },
        { 功法Type.法师紫, new 语言Key(){ 简体中文="神念外放御法天地，一念可动山河移位，精神之力浩瀚如海。", 繁体中文="神念外放御法天地，一念可動山河移位，精神之力浩瀚如海。", 英文="Divine sense radiates to command law, heaven and earth; a thought moves mountains and rivers, and spiritual power is vast as the sea.", 日文="神念を外に放ち天地の法を御す。一念で山河を動かし、精神の力は海のごとく浩瀚。", 韩文="신념을 밖으로 펼쳐 천지의 법을 다스린다. 한 생각에 산하를 움직이고 정신의 힘은 바다처럼 광활.", 泰文="แผ่ประสาทเทพออกควบคุมเวทฟ้าดิน คิดเดียวย้ายภูผาแม่น้ำ พลังจิตกว้างใหญ่ดั่งทะเล" } },
        { 功法Type.法师粉, new 语言Key(){ 简体中文="万般法术终归同源，一法通则万法皆通，触类旁通无师自通。", 繁体中文="萬般法術終歸同源，一法通则萬法皆通，觸類旁通無師自通。", 英文="All arts return to one source; master one and all are mastered, understanding by analogy without a teacher.", 日文="万般の術はついに同源に帰す。一法通じれば万法通じ、類推して独学で通じる。", 韩文="만반의 술법은 결국 같은 근원. 하나를 통달하면 만법이 통하고 유추로 스스로 깨친다.", 泰文="วิชาทั้งปวงล้วนมาจากต้นกำเนิดเดียว เข้าใจหนึ่งก็เข้าใจหมื่น รู้โดยอนุมานเองโดยไม่ต้องมีอาจารย์" } },
        { 功法Type.法师红, new 语言Key(){ 简体中文="通达玄妙洞悉天机，法术随心所欲不逾矩，大道至简万变不离。", 繁体中文="通達玄妙洞悉天機，法術隨心所欲不逾矩，大道至簡萬變不離。", 英文="Penetrating the profound and seeing heaven's secrets; spells follow the heart without overstepping, and the great Dao is simple amid all change.", 日文="玄妙に通じ天機を見通す。術は心のままに矩を越えず、大道は至簡にして万変離れず。", 韩文="현묘에 통달해 천기를 꿰뚫는다. 술법은 마음대로지만 규를 넘지 않고, 대도는 지극히 간단해 만변을 떠나지 않는다.", 泰文="เข้าถึงความลี้ลับหยั่งรู้กลฟ้า เวทตามใจไม่ล้ำเส้น ทางใหญ่เรียบง่ายที่สุดไม่แปรผัน" } },
        { 功法Type.法师橙, new 语言Key(){ 简体中文="混沌归元道果自成，半步踏入大道之门，离那至高只差一步。", 繁体中文="混沌歸元道果自成，半步踏入大道之門，離那至高只差一步。", 英文="Chaos returns to the source and the Dao fruit forms itself; half a step into the gate of the great Dao, one step from the supreme.", 日文="混沌帰元し道果自ずから成る。大道の門に半歩踏み入れ、至高まであと一歩。", 韩文="혼돈이 근원으로 돌아가 도과가 스스로 이루어진다. 대도문에 반걸음 들어서至高까지 한 걸음.", 泰文="ความโกลาหลคืนสู่ต้นกำเนิด ผลเต๋าเกิดเอง ก้าวครึ่งเข้าประตูทางใหญ่ เหลืออีกก้าวถึงที่สุด" } },
        { 功法Type.法师彩, new 语言Key(){ 简体中文="参悟万法本源之道，言出法随造化由心，天地法则尽在掌中。", 繁体中文="參悟萬法本源之道，言出法隨造化由心，天地法則盡在掌中。", 英文="Awakening to the Dao that is the source of all arts; words become law and creation follows the heart, heaven-and-earth's laws all in one's palm.", 日文="万法の本源の道を悟る。言えば法が随い造化は心のまま、天地の法則は掌中にあり。", 韩文="만법 본원의 도를 깨친다. 말하면 법이 따르고 조화가 마음대로, 천지 법칙이 손바닥 안에.", 泰文="หยั่งรู้เต๋าต้นกำเนิดหมื่นเวท พูดแล้วธรรมตาม สรรค์สร้างตามใจ กฎฟ้าดินอยู่ในกำมือ" } },
    };

    private static readonly Dictionary<语言Type, Dictionary<功法Type, string>> 多语言功法介绍Dic缓存
        = new Dictionary<语言Type, Dictionary<功法Type, string>>();

    /// <summary>功法介绍：按当前语言即时返回；简中直接返回原表，其他语言构建后缓存。</summary>
    public static Dictionary<功法Type, string> 多语言功法介绍Dic
    {
        get
        {
            var lang = PlayerData.S.当前语言;
            if (lang == 语言Type.简体中文) return 功法介绍Dic;
            if (!多语言功法介绍Dic缓存.TryGetValue(lang, out var dict))
            {
                dict = new Dictionary<功法Type, string>();
                foreach (var kv in 功法介绍Dic)
                    dict[kv.Key] = 功法介绍多语言原文.TryGetValue(kv.Key, out var key) ? 取多语言(key) : kv.Value;
                多语言功法介绍Dic缓存[lang] = dict;
            }
            return dict;
        }
    }

    public static Dictionary<功法Type, string> 功法介绍Dic = new Dictionary<功法Type, string>()
{
    // 战士系列
    { 功法Type.战士白, "蛮牛之力灌注全身，横冲直撞势不可挡，以绝对力量碾压一切对手。" },
    { 功法Type.战士绿, "一斧开山碎石裂地，气吞山河威震八方，势如破竹无人可挡。" },
    { 功法Type.战士蓝, "拳碎山岳力贯千钧，刚猛无俦破尽万法，一拳出则天地变色。" },
    { 功法Type.战士紫, "金刚不坏万法不侵，肉身成圣立于不败，纵横天地唯我独尊。" },
    { 功法Type.战士粉, "唤醒上古魔血沸腾，战意滔天不死不灭，愈战愈勇直至敌亡。" },
    { 功法Type.战士红, "以乳为目以脐为口，刑天舞干戚永不息，战天斗地至死方休。" },
    { 功法Type.战士橙, "盘古后裔真身降临，肉身破万法力拔山河，一拳可碎星辰日月。" },
    { 功法Type.战士彩, "开天辟地之力加身，一拳碎虚空万法皆破，混沌之中唯我称尊。" },

    // 射手系列
    { 功法Type.射手白, "百步穿杨箭无虚发，精准无双例不虚发，一箭出则敌首落地。" },
    { 功法Type.射手绿, "追风逐电快如流星，敌人尚未察觉箭至，已穿喉而过命丧当场。" },
    { 功法Type.射手蓝, "弯弓射星坠落九天，一箭出可定乾坤，万里之外取敌首级。" },
    { 功法Type.射手紫, "洞虚破妄无所遁形，万物皆在神眼之中，箭箭穿心例不虚发。" },
    { 功法Type.射手粉, "后羿遗技九日齐坠，一箭惊天动地泣神，上古神射威震八方。" },
    { 功法Type.射手红, "羿射九日万古留名，神弓一出天下皆惊，射日之威无人可敌。" },
    { 功法Type.射手橙, "月华凝箭穿魂夺魄，无形无影防不胜防，一箭出则神魂俱灭。" },
    { 功法Type.射手彩, "代天行罚一箭诛仙，天道之下皆为蝼蚁，神罚之矢无人能挡。" },

    // 控制系列
    { 功法Type.控制白, "荆棘缠身寸步难行，藤蔓束缚困敌于方寸之间，动弹不得任人宰割。" },
    { 功法Type.控制绿, "言出法随定住身形，一语既出敌人僵立，如坠冰窟无法挣脱。" },
    { 功法Type.控制蓝, "一指画地自成囚笼，困锁万物无处可逃，方圆之内皆为牢狱。" },
    { 功法Type.控制紫, "封锁六合困锁苍穹，天地四方皆为囚笼，插翅难逃插翅难飞。" },
    { 功法Type.控制粉, "八荒之力结为大阵，仙神难脱万古牢笼，阵中万物皆受禁锢。" },
    { 功法Type.控制红, "情丝缠绕神智沉沦，坠入无尽轮回之痛，心神失守永堕黑暗。" },
    { 功法Type.控制橙, "九幽之力镇压神魂，永世不得超生轮回，魂魄被锁万劫不复。" },
    { 功法Type.控制彩, "混沌之力化为囚笼，禁锢天地万法皆封，大道之下无人可破。" },

    // 辅助系列
    { 功法Type.辅助白, "温养元气强身健体，固本培元奠定修行之基，百病不侵气脉悠长。" },
    { 功法Type.辅助绿, "心怀济世之念苍生，初通医理救人于危难，悬壶济世普惠众生。" },
    { 功法Type.辅助蓝, "枯木回春生机流转，愈合一切伤痛创伤，气血充盈活力焕发。" },
    { 功法Type.辅助紫, "夺天地之造化玄机，补众生之缺漏缺陷，逆转生死起死回生。" },
    { 功法Type.辅助粉, "渡尽众生福泽万物，大爱无疆慈悲为怀，普度天下惠及苍生。" },
    { 功法Type.辅助红, "一念回春万象复苏，枯骨亦可生肉活命，造化之力妙手回春。" },
    { 功法Type.辅助橙, "绘制天道神纹，引动天威福泽众生，护体加持所向披靡。" },
    { 功法Type.辅助彩, "无极生造化天地开，生生不息万灵永昌盛，福泽绵长泽被苍生。" },

    // 法师系列
    { 功法Type.法师白, "汇聚天地灵气入体，感应元素初源之力，法力初生道基始成。" },
    { 功法Type.法师绿, "凝神静气精神御法，心念通达天地万物，一念起则风云变色。" },
    { 功法Type.法师蓝, "化灵为元法力澎湃，施法连绵不绝如缕，以一敌众游刃有余。" },
    { 功法Type.法师紫, "神念外放御法天地，一念可动山河移位，精神之力浩瀚如海。" },
    { 功法Type.法师粉, "万般法术终归同源，一法通则万法皆通，触类旁通无师自通。" },
    { 功法Type.法师红, "通达玄妙洞悉天机，法术随心所欲不逾矩，大道至简万变不离。" },
    { 功法Type.法师橙, "混沌归元道果自成，半步踏入大道之门，离那至高只差一步。" },
    { 功法Type.法师彩, "参悟万法本源之道，言出法随造化由心，天地法则尽在掌中。" },
};
    private static readonly 语言Key 功法属性名_战士攻击距离 = new 语言Key(){ 简体中文="战士攻击距离", 繁体中文="戰士攻擊距離", 英文="Warrior Attack Range", 日文="戦士攻撃距離", 韩文="전사 공격 거리", 泰文="ระยะโจมตีนักรบ" };
    private static readonly 语言Key 功法属性名_法师暴击伤害 = new 语言Key(){ 简体中文="法师暴击伤害", 繁体中文="法師暴擊傷害", 英文="Mage Crit DMG", 日文="法師会心ダメージ", 韩文="법사 치명타 피해", 泰文="ความเสียหายคริติคอลจอมเวท" };
    private static readonly 语言Key 功法属性名_辅助效果 = new 语言Key(){ 简体中文="辅助效果", 繁体中文="輔助效果", 英文="Support Effect", 日文="補助効果", 韩文="지원 효과", 泰文="เอฟเฟกต์สนับสนุน" };
    private static readonly 语言Key 功法属性名_控制效果 = new 语言Key(){ 简体中文="控制效果", 繁体中文="控制效果", 英文="Control Effect", 日文="制御効果", 韩文="제어 효과", 泰文="เอฟเฟกต์ควบคุม" };
    private static readonly 语言Key 功法属性名_射手冷却缩减 = new 语言Key(){ 简体中文="射手冷却缩减", 繁体中文="射手冷卻縮減", 英文="Archer Cooldown Reduction", 日文="射手クールダウン短縮", 韩文="사수 재사용 대기 감소", 泰文="ลดคูลดาวน์นักธนู" };

    public static string Get多语言功法基础属性String(功法Type type)
    {
        if (!功法基础属性Dic.TryGetValue(type, out var item)) return "";

        float value = item.count;
        switch (type)
        {
            case 功法Type.战士白:
            case 功法Type.战士绿:
            case 功法Type.战士蓝:
            case 功法Type.战士紫:
            case 功法Type.战士粉:
            case 功法Type.战士红:
            case 功法Type.战士橙:
            case 功法Type.战士彩:
                return 取多语言(功法属性名_战士攻击距离) + "+" + value;

            case 功法Type.法师白:
            case 功法Type.法师绿:
            case 功法Type.法师蓝:
            case 功法Type.法师紫:
            case 功法Type.法师粉:
            case 功法Type.法师红:
            case 功法Type.法师橙:
            case 功法Type.法师彩:
                return 取多语言(功法属性名_法师暴击伤害) + "+" + value + "%";

            case 功法Type.辅助白:
            case 功法Type.辅助绿:
            case 功法Type.辅助蓝:
            case 功法Type.辅助紫:
            case 功法Type.辅助粉:
            case 功法Type.辅助红:
            case 功法Type.辅助橙:
            case 功法Type.辅助彩:
                return 取多语言(功法属性名_辅助效果) + "+" + value + "%";

            case 功法Type.控制白:
            case 功法Type.控制绿:
            case 功法Type.控制蓝:
            case 功法Type.控制紫:
            case 功法Type.控制粉:
            case 功法Type.控制红:
            case 功法Type.控制橙:
            case 功法Type.控制彩:
                return 取多语言(功法属性名_控制效果) + "+" + value + "%";

            case 功法Type.射手白:
            case 功法Type.射手绿:
            case 功法Type.射手蓝:
            case 功法Type.射手紫:
            case 功法Type.射手粉:
            case 功法Type.射手红:
            case 功法Type.射手橙:
            case 功法Type.射手彩:
                return 取多语言(功法属性名_射手冷却缩减) + "+" + value + "%";

            default:
                return "";
        }
    }

    public static string Get功法基础属性String(功法Type type)
    {
        if (!功法基础属性Dic.ContainsKey(type)) return "";

        功法属性Item item = 功法基础属性Dic[type];
        float value = item.count;
        switch (type)
        {
            // 战士系列 - 攻击距离
            case 功法Type.战士白:
            case 功法Type.战士绿:
            case 功法Type.战士蓝:
            case 功法Type.战士紫:
            case 功法Type.战士粉:
            case 功法Type.战士红:
            case 功法Type.战士橙:
            case 功法Type.战士彩:
                return $"战士攻击距离+{value}";

            // 法师系列 - 暴击伤害
            case 功法Type.法师白:
            case 功法Type.法师绿:
            case 功法Type.法师蓝:
            case 功法Type.法师紫:
            case 功法Type.法师粉:
            case 功法Type.法师红:
            case 功法Type.法师橙:
            case 功法Type.法师彩:
                
                return $"法师暴击伤害+{value}%";

            // 辅助系列 - 辅助效果
            case 功法Type.辅助白:
            case 功法Type.辅助绿:
            case 功法Type.辅助蓝:
            case 功法Type.辅助紫:
            case 功法Type.辅助粉:
            case 功法Type.辅助红:
            case 功法Type.辅助橙:
            case 功法Type.辅助彩:
                return $"辅助效果+{value}%";

            // 控制系列 - 控制效果
            case 功法Type.控制白:
            case 功法Type.控制绿:
            case 功法Type.控制蓝:
            case 功法Type.控制紫:
            case 功法Type.控制粉:
            case 功法Type.控制红:
            case 功法Type.控制橙:
            case 功法Type.控制彩:
                return $"控制效果+{value}%";

            // 射手系列 - 冷却缩减
            case 功法Type.射手白:
            case 功法Type.射手绿:
            case 功法Type.射手蓝:
            case 功法Type.射手紫:
            case 功法Type.射手粉:
            case 功法Type.射手红:
            case 功法Type.射手橙:
            case 功法Type.射手彩:
                return $"射手冷却缩减+{value}%";

            default:
                return "";
        }
    }

    public static Dictionary<QualityType, float> 功法升级最终伤害奖励Dic = new Dictionary<QualityType, float>()
    {
        { QualityType.黄品, 3 },
        { QualityType.玄品, 6 },
        { QualityType.地品, 12 },
        { QualityType.天品, 25 },
        { QualityType.宇品, 50 },
        { QualityType.宙品, 100 },
        { QualityType.洪品, 250 },
        { QualityType.荒品, 1500 },
    };
    
    public static Dictionary<QualityType, float> 功法最高星级Dic = new Dictionary<QualityType, float>()
    {
        { QualityType.黄品, 5 },
        { QualityType.玄品, 10 },
        { QualityType.地品, 15 },
        { QualityType.天品, 20 },
        { QualityType.宇品, 25 },
        { QualityType.宙品, 30 },
        { QualityType.洪品, 35 },
        { QualityType.荒品, 9999999 },
    };
    
    //增加被辅助英雄伤害
    public static Dictionary<QualityType, float> 辅助功法升级奖励Dic = new Dictionary<QualityType, float>()
    {
        { QualityType.黄品, 3 },
        { QualityType.玄品, 6 },
        { QualityType.地品, 12 },
        { QualityType.天品, 25 },
        { QualityType.宇品, 50 },
        { QualityType.宙品, 100 },
        { QualityType.洪品, 250 },
        { QualityType.荒品, 1500 },
    };

    // 辅助英雄功法给被辅助英雄的最终伤害加成（比率，如0.15=15%）
    // 未装备功法返回0；多个辅助的加成在 MonsterBase.计算功法伤害 中与主英雄功法相加后统一乘一次
    public static float Get辅助功法伤害加成(HeroType 辅助英雄)
    {
        var 数据 = PlayerData.S.HeroDataDic[辅助英雄];
        if (数据.功法Type == 功法Type.None) return 0f;
        float 每重奖励 = 辅助功法升级奖励Dic[功法TypeQualityDic[数据.功法Type]];
        return 数据.功法等级 * 每重奖励 / 100f;
    }
    public static Dictionary<功法Type, 功法属性Item> 功法基础属性Dic = new Dictionary<功法Type, 功法属性Item>()
    {
        { 功法Type.战士白, new 功法属性Item() { 功法属性Type = 功法属性Type.攻击距离, count = 0.5f } },
        { 功法Type.战士绿, new 功法属性Item() { 功法属性Type = 功法属性Type.攻击距离, count = 0.7f } },
        { 功法Type.战士蓝, new 功法属性Item() { 功法属性Type = 功法属性Type.攻击距离, count = 1f } },
        { 功法Type.战士紫, new 功法属性Item() { 功法属性Type = 功法属性Type.攻击距离, count = 1.3f } },
        { 功法Type.战士橙, new 功法属性Item() { 功法属性Type = 功法属性Type.攻击距离, count = 1.8f } },
        { 功法Type.战士粉, new 功法属性Item() { 功法属性Type = 功法属性Type.攻击距离, count = 2.4f } },
        { 功法Type.战士红, new 功法属性Item() { 功法属性Type = 功法属性Type.攻击距离, count = 3 } },
        { 功法Type.战士彩, new 功法属性Item() { 功法属性Type = 功法属性Type.攻击距离, count = 4 } },

        { 功法Type.法师白, new 功法属性Item() { 功法属性Type = 功法属性Type.暴击伤害, count = 10f } },
        { 功法Type.法师绿, new 功法属性Item() { 功法属性Type = 功法属性Type.暴击伤害, count = 20f } },
        { 功法Type.法师蓝, new 功法属性Item() { 功法属性Type = 功法属性Type.暴击伤害, count = 50f } },
        { 功法Type.法师紫, new 功法属性Item() { 功法属性Type = 功法属性Type.暴击伤害, count = 100f } },
        { 功法Type.法师橙, new 功法属性Item() { 功法属性Type = 功法属性Type.暴击伤害, count = 200 } },
        { 功法Type.法师粉, new 功法属性Item() { 功法属性Type = 功法属性Type.暴击伤害, count = 500 } },
        { 功法Type.法师红, new 功法属性Item() { 功法属性Type = 功法属性Type.暴击伤害, count = 2000 } },
        { 功法Type.法师彩, new 功法属性Item() { 功法属性Type = 功法属性Type.暴击伤害, count = 10000 } },

        { 功法Type.辅助白, new 功法属性Item() { 功法属性Type = 功法属性Type.辅助效果, count = 5f } },
        { 功法Type.辅助绿, new 功法属性Item() { 功法属性Type = 功法属性Type.辅助效果, count = 10f } },
        { 功法Type.辅助蓝, new 功法属性Item() { 功法属性Type = 功法属性Type.辅助效果, count = 15f } },
        { 功法Type.辅助紫, new 功法属性Item() { 功法属性Type = 功法属性Type.辅助效果, count = 25f } },
        { 功法Type.辅助橙, new 功法属性Item() { 功法属性Type = 功法属性Type.辅助效果, count = 40f } },
        { 功法Type.辅助粉, new 功法属性Item() { 功法属性Type = 功法属性Type.辅助效果, count = 60f } },
        { 功法Type.辅助红, new 功法属性Item() { 功法属性Type = 功法属性Type.辅助效果, count = 90 } },
        { 功法Type.辅助彩, new 功法属性Item() { 功法属性Type = 功法属性Type.辅助效果, count = 150 } },

        { 功法Type.控制白, new 功法属性Item() { 功法属性Type = 功法属性Type.控制效果, count = 5f } },
        { 功法Type.控制绿, new 功法属性Item() { 功法属性Type = 功法属性Type.控制效果, count = 10f } },
        { 功法Type.控制蓝, new 功法属性Item() { 功法属性Type = 功法属性Type.控制效果, count = 15f } },
        { 功法Type.控制紫, new 功法属性Item() { 功法属性Type = 功法属性Type.控制效果, count = 25f } },
        { 功法Type.控制橙, new 功法属性Item() { 功法属性Type = 功法属性Type.控制效果, count = 40f } },
        { 功法Type.控制粉, new 功法属性Item() { 功法属性Type = 功法属性Type.控制效果, count = 60f } },
        { 功法Type.控制红, new 功法属性Item() { 功法属性Type = 功法属性Type.控制效果, count = 90 } },
        { 功法Type.控制彩, new 功法属性Item() { 功法属性Type = 功法属性Type.控制效果, count = 150 } },

        { 功法Type.射手白, new 功法属性Item() { 功法属性Type = 功法属性Type.冷却缩减, count = 5f } },
        { 功法Type.射手绿, new 功法属性Item() { 功法属性Type = 功法属性Type.冷却缩减, count = 10f } },
        { 功法Type.射手蓝, new 功法属性Item() { 功法属性Type = 功法属性Type.冷却缩减, count = 15f } },
        { 功法Type.射手紫, new 功法属性Item() { 功法属性Type = 功法属性Type.冷却缩减, count = 20f } },
        { 功法Type.射手橙, new 功法属性Item() { 功法属性Type = 功法属性Type.冷却缩减, count = 30f } },
        { 功法Type.射手粉, new 功法属性Item() { 功法属性Type = 功法属性Type.冷却缩减, count = 50f } },
        { 功法Type.射手红, new 功法属性Item() { 功法属性Type = 功法属性Type.冷却缩减, count = 80f } },
        { 功法Type.射手彩, new 功法属性Item() { 功法属性Type = 功法属性Type.冷却缩减, count = 120f } },
    };

    public static Dictionary<QualityType, int> 传道消耗Dic = new Dictionary<QualityType, int>()
    {
        { QualityType.黄品, 100 },
        { QualityType.玄品, 400 },
        { QualityType.地品, 2000 },
        { QualityType.天品, 10000 },
        { QualityType.宇品, 50000 },
        { QualityType.宙品, 400000 },
        { QualityType.洪品, 5000000 },
        { QualityType.荒品, 100000000 },
    };

    public static Dictionary<QualityType, List<float>> 传道概率Dic = new Dictionary<QualityType, List<float>>()
    {
        { QualityType.黄品, new List<float>() { 100, 0, 0, 0, 0, 0, 0, 0 } },
        { QualityType.玄品, new List<float>() { 70, 30, 0, 0, 0, 0, 0, 0 } },
        { QualityType.地品, new List<float>() { 20, 60, 20, 0, 0, 0, 0, 0 } },
        { QualityType.天品, new List<float>() { 0, 55, 30, 15, 0, 0, 0, 0 } },
        { QualityType.宇品, new List<float>() { 0, 0, 65, 25, 10, 0, 0, 0 } },
        { QualityType.宙品, new List<float>() { 0, 0, 0, 75, 20, 5, 0, 0 } },
        { QualityType.洪品, new List<float>() { 0, 0, 0, 0, 87, 10, 3, 0 } },
        { QualityType.荒品, new List<float>() { 0, 0, 0, 0, 0, 89, 10, 1 } },
    };

    public static 功法Type Get功法(QualityType qualityType)
    {
        switch (qualityType)
        {
            case QualityType.黄品:
                int random = Random.Range(1, 6);
                switch (random)
                {
                    case 1: return 功法Type.战士白;
                    case 2: return 功法Type.法师白;
                    case 3: return 功法Type.辅助白;
                    case 4: return 功法Type.控制白;
                    case 5: return 功法Type.射手白;
                }

                break;

            case QualityType.玄品:
                random = Random.Range(1, 6);
                switch (random)
                {
                    case 1: return 功法Type.战士绿;
                    case 2: return 功法Type.法师绿;
                    case 3: return 功法Type.辅助绿;
                    case 4: return 功法Type.控制绿;
                    case 5: return 功法Type.射手绿;
                }

                break;

            case QualityType.地品:
                random = Random.Range(1, 6);
                switch (random)
                {
                    case 1: return 功法Type.战士蓝;
                    case 2: return 功法Type.法师蓝;
                    case 3: return 功法Type.辅助蓝;
                    case 4: return 功法Type.控制蓝;
                    case 5: return 功法Type.射手蓝;
                }

                break;

            case QualityType.天品:
                random = Random.Range(1, 6);
                switch (random)
                {
                    case 1: return 功法Type.战士紫;
                    case 2: return 功法Type.法师紫;
                    case 3: return 功法Type.辅助紫;
                    case 4: return 功法Type.控制紫;
                    case 5: return 功法Type.射手紫;
                }

                break;

            case QualityType.宙品:
                random = Random.Range(1, 6);
                switch (random)
                {
                    case 1: return 功法Type.战士粉;
                    case 2: return 功法Type.法师粉;
                    case 3: return 功法Type.辅助粉;
                    case 4: return 功法Type.控制粉;
                    case 5: return 功法Type.射手粉;
                }

                break;

            case QualityType.洪品:
                random = Random.Range(1, 6);
                switch (random)
                {
                    case 1: return 功法Type.战士红;
                    case 2: return 功法Type.法师红;
                    case 3: return 功法Type.辅助红;
                    case 4: return 功法Type.控制红;
                    case 5: return 功法Type.射手红;
                }

                break;

            case QualityType.宇品:
                random = Random.Range(1, 6);
                switch (random)
                {
                    case 1: return 功法Type.战士橙;
                    case 2: return 功法Type.法师橙;
                    case 3: return 功法Type.辅助橙;
                    case 4: return 功法Type.控制橙;
                    case 5: return 功法Type.射手橙;
                }

                break;

            case QualityType.荒品:
                random = Random.Range(1, 6);
                switch (random)
                {
                    case 1: return 功法Type.战士彩;
                    case 2: return 功法Type.法师彩;
                    case 3: return 功法Type.辅助彩;
                    case 4: return 功法Type.控制彩;
                    case 5: return 功法Type.射手彩;
                }

                break;
        }
        return 功法Type.None;
    }

    public static int Get传道消耗(QualityType qualityType)
    {
        return Mathf.RoundToInt(传道消耗Dic[qualityType]
            * (1f - Mathf.Clamp(属性config.仙子总属性.传道功德消耗减少, 0f, 100f) / 100f));
    }

    public static int Get功法分解经验(QualityType qualityType)
    {
        return Mathf.RoundToInt(功法分解经验[qualityType]
            * (1f + 属性config.仙子总属性.加功法分解粉尘 / 100f));
    }

    public static int Get功法属性数值(功法Type 功法Type)
    {
        return Mathf.RoundToInt(功法基础属性Dic[功法Type].count
            * (1f + 属性config.仙子总属性.功法层数效果 / 100f));
    }

    public static 功法Type 传道(QualityType qualityType)
    {
        List<float> list = 传道概率Dic[qualityType];
        int index = 0;
        float count = 0;
        float random = Random.Range(0, 100);
        foreach (var item in list)
        {
            count += item;
            if (random < count)
            {
                break;
            }
            index++;
        }

        switch (index)
        {
            case 0:
                return Get功法(QualityType.黄品);
            case 1:
                return Get功法(QualityType.玄品);
            case 2:
                return Get功法(QualityType.地品);
            case 3:
                return Get功法(QualityType.天品);
            case 4:
                return Get功法(QualityType.宇品);
            case 5:
                return Get功法(QualityType.宙品);
            case 6:
                return Get功法(QualityType.洪品);
            case 7:
                return Get功法(QualityType.荒品);
        }

        return 功法Type.None;
    }
}
