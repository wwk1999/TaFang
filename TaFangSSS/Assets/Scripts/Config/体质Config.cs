using System.Collections.Generic;
using Config;
using UnityEngine;

public enum 体质Type
{
    None,
    凡体,
    火焰伤害灵体,
    寒冰伤害灵体,
    雷电伤害灵体,
    黑暗伤害灵体,
    物理伤害灵体,
    战士伤害灵体,
    法师伤害灵体,
    射手伤害灵体,
    辅助伤害灵体,
    控制伤害灵体,
    
    最终伤害仙体,
    暴击伤害仙体,
    攻击速度仙体,
    丹药仙体,
    寻宝仙体,
    功法仙体,//功法升级速度加快
    法器仙体,//增强法器效果
    
    火焰伤害仙体,
    寒冰伤害仙体,
    雷电伤害仙体,
    黑暗伤害仙体,
    物理伤害仙体,
    战士伤害仙体,
    法师伤害仙体,
    射手伤害仙体,
    辅助伤害仙体,
    控制伤害仙体,
    
    元素伤害圣体,
    职业伤害圣体,
    最终伤害圣体,
    暴击伤害圣体,
    攻击速度圣体,
    丹药圣体,
    寻宝圣体,
    功法圣体,//功法升级速度加快
    法器圣体,//增强法器效果
    
    丹药道体,
    寻宝道体,
    轮回道体,
    长生道体,
    时间道体,
}

public class 体质总属性
{
    public float 火焰伤害=0;
    public float 雷电伤害=0;
    public float 冰霜伤害=0;
    public float 物理伤害=0;
    public float 黑暗伤害=0;
    
    public float 战士伤害=0;
    public float 射手伤害=0;
    public float 法师伤害=0;
    public float 控制伤害=0;
    public float 辅助伤害=0;
    
    public float 最终伤害=0;
    public float 暴击伤害=0;
    public float 攻击速度=0;
    
    public float 丹药效果=0;
    public float 炼丹速度=0;
    public float 炼丹经验加成=0;
    public float 掉宝率=0;
    public float 功法经验加成=0;
    public float 功法每层效果=0;
    public float 法器效果加成=0;
    public float 炼器速度=0;
    
    public float 轮回系数=0;
    public float 轮回次数加伤害=0;
    public float 每道年增加伤害=0;
    public float 时间流速加成=0;
}
public class 体质Config
{
    public static string Get多语言体质品阶(体质Type type)
    {
        QualityType QualityType = 体质品质Dic[type];
        switch (QualityType)
        {
            case QualityType.黄品: return 取多语言(品阶凡体);
            case QualityType.地品: return 取多语言(品阶灵体);
            case QualityType.宇品: return 取多语言(品阶仙体);
            case QualityType.洪品: return 取多语言(品阶圣体);
            case QualityType.荒品: return 取多语言(品阶道体);
        }
        return 取多语言(品阶凡体);
    }

    private static readonly 语言Key 品阶凡体 = new 语言Key(){ 简体中文 = "凡体", 繁体中文 = "凡體", 英文 = "Mortal", 日文 = "凡体", 韩文 = "범체", 泰文 = "มนุษย์" };
    private static readonly 语言Key 品阶灵体 = new 语言Key(){ 简体中文 = "灵体", 繁体中文 = "靈體", 英文 = "Spirit", 日文 = "霊体", 韩文 = "영체", 泰文 = "วิญญาณ" };
    private static readonly 语言Key 品阶仙体 = new 语言Key(){ 简体中文 = "仙体", 繁体中文 = "仙體", 英文 = "Immortal", 日文 = "仙体", 韩文 = "선체", 泰文 = "เซียน" };
    private static readonly 语言Key 品阶圣体 = new 语言Key(){ 简体中文 = "圣体", 繁体中文 = "聖體", 英文 = "Sacred", 日文 = "聖体", 韩文 = "성체", 泰文 = "ศาสก์" };
    private static readonly 语言Key 品阶道体 = new 语言Key(){ 简体中文 = "道体", 繁体中文 = "道體", 英文 = "Dao", 日文 = "道体", 韩文 = "도체", 泰文 = "เต๋า" };

    public static string Get体质品阶(体质Type type)
    {
        QualityType QualityType = 体质品质Dic[type];
        switch (QualityType)
        {
            case QualityType.黄品:
                return "凡体";
            case QualityType.地品:
                return "灵体";
            case QualityType.宇品:
                return "仙体";
            case QualityType.洪品:
                return "圣体";
            case QualityType.荒品:
                return "道体";
        }

        return "凡体";
    }

    public static 体质总属性 当前体质总属性 => 体质属性Dic[PlayerData.S.当前体质];
    public static Dictionary<体质Type, 体质总属性> 体质属性Dic = new Dictionary<体质Type, 体质总属性>()
    {
        { 体质Type.凡体 ,new 体质总属性()},
        { 体质Type.寒冰伤害灵体 ,new 体质总属性(){冰霜伤害 = 100}},
        { 体质Type.火焰伤害灵体 ,new 体质总属性(){火焰伤害 = 100}},
        { 体质Type.物理伤害灵体 ,new 体质总属性(){物理伤害 = 100}},
        { 体质Type.黑暗伤害灵体 ,new 体质总属性(){黑暗伤害 = 100}},
        { 体质Type.雷电伤害灵体 ,new 体质总属性(){雷电伤害 = 100}},
        { 体质Type.战士伤害灵体 ,new 体质总属性(){战士伤害 = 100}},
        { 体质Type.射手伤害灵体 ,new 体质总属性(){射手伤害 = 100}},
        { 体质Type.法师伤害灵体 ,new 体质总属性(){法师伤害 = 100}},
        { 体质Type.辅助伤害灵体 ,new 体质总属性(){辅助伤害 = 100}},
        { 体质Type.控制伤害灵体 ,new 体质总属性(){控制伤害 = 100}},
        
        { 体质Type.寒冰伤害仙体 ,new 体质总属性(){冰霜伤害 = 500}},
        { 体质Type.火焰伤害仙体 ,new 体质总属性(){火焰伤害 = 500}},
        { 体质Type.物理伤害仙体 ,new 体质总属性(){物理伤害 = 500}},
        { 体质Type.黑暗伤害仙体 ,new 体质总属性(){黑暗伤害 = 500}},
        { 体质Type.雷电伤害仙体 ,new 体质总属性(){雷电伤害 = 500}},
        { 体质Type.战士伤害仙体 ,new 体质总属性(){战士伤害 = 500}},
        { 体质Type.射手伤害仙体 ,new 体质总属性(){射手伤害 = 500}},
        { 体质Type.法师伤害仙体 ,new 体质总属性(){法师伤害 = 500}},
        { 体质Type.辅助伤害仙体 ,new 体质总属性(){辅助伤害 = 500}},
        { 体质Type.控制伤害仙体 ,new 体质总属性(){控制伤害 = 500}},
        { 体质Type.寻宝仙体 ,new 体质总属性(){掉宝率 = 60}},
        { 体质Type.功法仙体 ,new 体质总属性(){功法经验加成 =100,功法每层效果 = 30}},
        { 体质Type.丹药仙体 ,new 体质总属性(){丹药效果 = 40,炼丹经验加成 = 60,炼丹速度 = 60}},
        { 体质Type.攻击速度仙体 ,new 体质总属性(){攻击速度 = 60,最终伤害 = 150}},
        { 体质Type.最终伤害仙体 ,new 体质总属性(){最终伤害 = 300}},
        { 体质Type.暴击伤害仙体 ,new 体质总属性(){暴击伤害 = 300}},
        { 体质Type.法器仙体 ,new 体质总属性(){法器效果加成 = 100,炼器速度 = 100}},
        
        { 体质Type.丹药圣体 ,new 体质总属性(){丹药效果 = 80,炼丹经验加成 = 150,炼丹速度 = 150}},
        { 体质Type.元素伤害圣体 ,new 体质总属性(){火焰伤害 = 2000,冰霜伤害 = 2000,物理伤害 = 2000,雷电伤害 = 2000,黑暗伤害 = 2000}},
        { 体质Type.功法圣体 ,new 体质总属性(){功法经验加成 = 250,功法每层效果 = 100}},
        { 体质Type.寻宝圣体 ,new 体质总属性(){掉宝率 = 150}},
        { 体质Type.攻击速度圣体 ,new 体质总属性(){攻击速度 = 120,最终伤害 = 300}},
        { 体质Type.职业伤害圣体 ,new 体质总属性(){战士伤害 = 2000,射手伤害 = 2000,辅助伤害 = 2000,法师伤害 = 2000,控制伤害 = 2000}},
        { 体质Type.暴击伤害圣体 ,new 体质总属性(){暴击伤害 = 1200}},
        { 体质Type.最终伤害圣体 ,new 体质总属性(){最终伤害 = 1200}},
        { 体质Type.法器圣体 ,new 体质总属性(){法器效果加成 = 300,炼器速度 = 300}},

        { 体质Type.丹药道体 ,new 体质总属性(){丹药效果 = 200,炼丹经验加成 = 500,炼丹速度 = 500}},
        { 体质Type.寻宝道体 ,new 体质总属性(){掉宝率 = 300}},
        { 体质Type.长生道体 ,new 体质总属性(){每道年增加伤害 = 10}},
        { 体质Type.轮回道体 ,new 体质总属性(){轮回系数 = 0.8f,轮回次数加伤害 = 100}},
        { 体质Type.时间道体 ,new 体质总属性(){时间流速加成 = 200}},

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

    private static readonly Dictionary<体质Type, 语言Key> 体质名多语言原文 = new Dictionary<体质Type, 语言Key>()
    {
        { 体质Type.None, new 语言Key(){ 简体中文="无", 繁体中文="無", 英文="None", 日文="なし", 韩文="없음", 泰文="ไม่มี" } },
        { 体质Type.凡体, new 语言Key(){ 简体中文="凡体", 繁体中文="凡體", 英文="Mortal Body", 日文="凡体", 韩文="범체", 泰文="ร่างมนุษย์" } },
        { 体质Type.火焰伤害灵体, new 语言Key(){ 简体中文="阳灵体", 繁体中文="陽靈體", 英文="Yang Spirit Body", 日文="陽霊体", 韩文="양령체", 泰文="ร่างวิญญาณหยาง" } },
        { 体质Type.寒冰伤害灵体, new 语言Key(){ 简体中文="霜灵体", 繁体中文="霜靈體", 英文="Frost Spirit Body", 日文="霜霊体", 韩文="상령체", 泰文="ร่างวิญญาณน้ำค้างแข็ง" } },
        { 体质Type.雷电伤害灵体, new 语言Key(){ 简体中文="雷灵体", 繁体中文="雷靈體", 英文="Thunder Spirit Body", 日文="雷霊体", 韩文="뇌령체", 泰文="ร่างวิญญาณสายฟ้า" } },
        { 体质Type.黑暗伤害灵体, new 语言Key(){ 简体中文="幽影灵体", 繁体中文="幽影靈體", 英文="Shadow Spirit Body", 日文="幽影霊体", 韩文="유영령체", 泰文="ร่างวิญญาณเงามืด" } },
        { 体质Type.物理伤害灵体, new 语言Key(){ 简体中文="金刚灵体", 繁体中文="金剛靈體", 英文="Vajra Spirit Body", 日文="金剛霊体", 韩文="금강령체", 泰文="ร่างวิญญาณวัชระ" } },
        { 体质Type.战士伤害灵体, new 语言Key(){ 简体中文="虎贲灵体", 繁体中文="虎賁靈體", 英文="Tiger Guard Body", 日文="虎賁霊体", 韩文="호분령체", 泰文="ร่างวิญญาณทหารเสือ" } },
        { 体质Type.法师伤害灵体, new 语言Key(){ 简体中文="灵枢灵体", 繁体中文="靈樞靈體", 英文="Spirit Pivot Body", 日文="霊枢霊体", 韩文="영추령체", 泰文="ร่างวิญญาณแกนวิญญาณ" } },
        { 体质Type.射手伤害灵体, new 语言Key(){ 简体中文="穿云灵体", 繁体中文="穿雲靈體", 英文="Cloud Piercer Body", 日文="穿雲霊体", 韩文="천운령체", 泰文="ร่างวิญญาณเจาะเมฆ" } },
        { 体质Type.辅助伤害灵体, new 语言Key(){ 简体中文="甘霖灵体", 繁体中文="甘霖靈體", 英文="Sweet Rain Body", 日文="甘霖霊体", 韩文="감림령체", 泰文="ร่างวิญญาณฝนทิพย์" } },
        { 体质Type.控制伤害灵体, new 语言Key(){ 简体中文="囚笼灵体", 繁体中文="囚籠靈體", 英文="Cage Spirit Body", 日文="囚籠霊体", 韩文="수롱령체", 泰文="ร่างวิญญาณกรงขัง" } },
        { 体质Type.最终伤害仙体, new 语言Key(){ 简体中文="破妄仙体", 繁体中文="破妄仙體", 英文="Illusion-Breaker Body", 日文="破妄仙体", 韩文="파망선체", 泰文="ร่างเซียนทำลายมายา" } },
        { 体质Type.暴击伤害仙体, new 语言Key(){ 简体中文="天命仙体", 繁体中文="天命仙體", 英文="Fate Immortal Body", 日文="天命仙体", 韩文="천명선체", 泰文="ร่างเซียนชะตาฟ้า" } },
        { 体质Type.攻击速度仙体, new 语言Key(){ 简体中文="流光仙体", 繁体中文="流光仙體", 英文="Flowing Light Body", 日文="流光仙体", 韩文="유광선체", 泰文="ร่างเซียนแสงไหล" } },
        { 体质Type.丹药仙体, new 语言Key(){ 简体中文="丹心仙体", 繁体中文="丹心仙體", 英文="Pill Heart Body", 日文="丹心仙体", 韩文="단심선체", 泰文="ร่างเซียนใจยาตำนาน" } },
        { 体质Type.寻宝仙体, new 语言Key(){ 简体中文="宝光仙体", 繁体中文="寶光仙體", 英文="Treasure Light Body", 日文="宝光仙体", 韩文="보광선체", 泰文="ร่างเซียนแสงสมบัติ" } },
        { 体质Type.功法仙体, new 语言Key(){ 简体中文="通明仙体", 繁体中文="通明仙體", 英文="Clear Mind Body", 日文="通明仙体", 韩文="통명선체", 泰文="ร่างเซียนปัญญาแจ้ง" } },
        { 体质Type.法器仙体, new 语言Key(){ 简体中文="御灵仙体", 繁体中文="御靈仙體", 英文="Spirit Master Body", 日文="御霊仙体", 韩文="어령선체", 泰文="ร่างเซียนบัญชาวิญญาณ" } },
        { 体质Type.火焰伤害仙体, new 语言Key(){ 简体中文="大日仙体", 繁体中文="大日仙體", 英文="Great Sun Body", 日文="大日仙体", 韩文="대일선체", 泰文="ร่างเซียนสุริยะใหญ่" } },
        { 体质Type.寒冰伤害仙体, new 语言Key(){ 简体中文="寒狱仙体", 繁体中文="寒獄仙體", 英文="Frost Prison Body", 日文="寒獄仙体", 韩文="한옥선체", 泰文="ร่างเซียนคุกน้ำแข็ง" } },
        { 体质Type.雷电伤害仙体, new 语言Key(){ 简体中文="紫霄仙体", 繁体中文="紫霄仙體", 英文="Purple Heaven Body", 日文="紫霄仙体", 韩文="자소선체", 泰文="ร่างเซียนจื่อเซียว" } },
        { 体质Type.黑暗伤害仙体, new 语言Key(){ 简体中文="九幽仙体", 繁体中文="九幽仙體", 英文="Nine Abyss Body", 日文="九幽仙体", 韩文="구유선체", 泰文="ร่างเซียนนรกเก้าชั้น" } },
        { 体质Type.物理伤害仙体, new 语言Key(){ 简体中文="须弥仙体", 繁体中文="須彌仙體", 英文="Sumeru Body", 日文="須弥仙体", 韩文="수미선체", 泰文="ร่างเซียนสุเมรุ" } },
        { 体质Type.战士伤害仙体, new 语言Key(){ 简体中文="破军仙体", 繁体中文="破軍仙體", 英文="Pojun Body", 日文="破軍仙体", 韩文="파군선체", 泰文="ร่างเซียนพั่วจวิน" } },
        { 体质Type.法师伤害仙体, new 语言Key(){ 简体中文="天枢仙体", 繁体中文="天樞仙體", 英文="Tianshu Body", 日文="天枢仙体", 韩文="천추선체", 泰文="ร่างเซียนเทียนซู" } },
        { 体质Type.射手伤害仙体, new 语言Key(){ 简体中文="逐日仙体", 繁体中文="逐日仙體", 英文="Sun Chaser Body", 日文="逐日仙体", 韩文="축일선체", 泰文="ร่างเซียนไล่ตะวัน" } },
        { 体质Type.辅助伤害仙体, new 语言Key(){ 简体中文="沐霖仙体", 繁体中文="沐霖仙體", 英文="Bathing Rain Body", 日文="沐霖仙体", 韩文="목림선체", 泰文="ร่างเซียนอาบฝน" } },
        { 体质Type.控制伤害仙体, new 语言Key(){ 简体中文="镇狱仙体", 繁体中文="鎮獄仙體", 英文="Prison Suppressor Body", 日文="鎮獄仙体", 韩文="진옥선체", 泰文="ร่างเซียนสะกดนรก" } },
        { 体质Type.元素伤害圣体, new 语言Key(){ 简体中文="五行圣体", 繁体中文="五行聖體", 英文="Five Elements Body", 日文="五行聖体", 韩文="오행성체", 泰文="ร่างศาสก์ธาตุห้า" } },
        { 体质Type.职业伤害圣体, new 语言Key(){ 简体中文="万象圣体", 繁体中文="萬象聖體", 英文="Myriad Forms Body", 日文="万象聖体", 韩文="만상성체", 泰文="ร่างศาสก์สรรพสิ่ง" } },
        { 体质Type.最终伤害圣体, new 语言Key(){ 简体中文="归墟圣体", 繁体中文="歸墟聖體", 英文="Returning Abyss Body", 日文="帰墟聖体", 韩文="귀허성체", 泰文="ร่างศาสก์เหวลึก" } },
        { 体质Type.暴击伤害圣体, new 语言Key(){ 简体中文="劫运圣体", 繁体中文="劫運聖體", 英文="Calamity Fate Body", 日文="劫運聖体", 韩文="겁운성체", 泰文="ร่างศาสก์ชะตากรรม" } },
        { 体质Type.攻击速度圣体, new 语言Key(){ 简体中文="浮光圣体", 繁体中文="浮光聖體", 英文="Floating Light Body", 日文="浮光聖体", 韩文="부광성체", 泰文="ร่างศาสก์แสงลอย" } },
        { 体质Type.丹药圣体, new 语言Key(){ 简体中文="玄丹圣体", 繁体中文="玄丹聖體", 英文="Mystic Pill Body", 日文="玄丹聖体", 韩文="현단성체", 泰文="ร่างศาสก์ยาลี้ลับ" } },
        { 体质Type.寻宝圣体, new 语言Key(){ 简体中文="天机圣体", 繁体中文="天機聖體", 英文="Heavenly Secret Body", 日文="天機聖体", 韩文="천기성체", 泰文="ร่างศาสก์กลลวงฟ้า" } },
        { 体质Type.功法圣体, new 语言Key(){ 简体中文="道衍圣体", 繁体中文="道衍聖體", 英文="Dao Derivation Body", 日文="道衍聖体", 韩文="도연성체", 泰文="ร่างศาสก์แพร่เต๋า" } },
        { 体质Type.法器圣体, new 语言Key(){ 简体中文="万器圣体", 繁体中文="萬器聖體", 英文="Ten-Thousand Artifacts Body", 日文="万器聖体", 韩文="만기성체", 泰文="ร่างศาสก์หมื่นศิลป์" } },
        { 体质Type.丹药道体, new 语言Key(){ 简体中文="造化道体", 繁体中文="造化道體", 英文="Creation Dao Body", 日文="造化道体", 韩文="조화도체", 泰文="ร่างเต๋าสรรค์สร้าง" } },
        { 体质Type.寻宝道体, new 语言Key(){ 简体中文="寻龙道体", 繁体中文="尋龍道體", 英文="Dragon Seeker Body", 日文="尋龍道体", 韩文="심룡도체", 泰文="ร่างเต๋าค้นมังกร" } },
        { 体质Type.轮回道体, new 语言Key(){ 简体中文="轮回道体", 繁体中文="輪回道體", 英文="Reincarnation Body", 日文="輪廻道体", 韩文="윤회도체", 泰文="ร่างเต๋าเวียนว่าย" } },
        { 体质Type.长生道体, new 语言Key(){ 简体中文="长生道体", 繁体中文="長生道體", 英文="Longevity Body", 日文="長生道体", 韩文="장생도체", 泰文="ร่างเต๋าอมตะ" } },
        { 体质Type.时间道体, new 语言Key(){ 简体中文="刹那道体", 繁体中文="剎那道體", 英文="Instant Body", 日文="刹那道体", 韩文="찰나도체", 泰文="ร่างเต๋าชั่วขณะ" } },
    };

    private static readonly Dictionary<语言Type, Dictionary<体质Type, string>> 多语言体质名缓存
        = new Dictionary<语言Type, Dictionary<体质Type, string>>();

    /// <summary>体质名称：按当前语言即时返回；简中直接返回原表，其他语言构建后缓存。</summary>
    public static Dictionary<体质Type, string> 多语言体质名Dic
    {
        get
        {
            var lang = PlayerData.S.当前语言;
            if (lang == 语言Type.简体中文) return 体质名Dic;
            if (!多语言体质名缓存.TryGetValue(lang, out var dict))
            {
                dict = new Dictionary<体质Type, string>();
                foreach (var kv in 体质名Dic)
                    dict[kv.Key] = 体质名多语言原文.TryGetValue(kv.Key, out var key) ? 取多语言(key) : kv.Value;
                多语言体质名缓存[lang] = dict;
            }
            return dict;
        }
    }

    public static Dictionary<体质Type, string> 体质名Dic = new Dictionary<体质Type, string>()
    {
        { 体质Type.None, "无" },
        { 体质Type.凡体, "凡体" },
        // 灵体
        { 体质Type.火焰伤害灵体, "阳灵体" },
        { 体质Type.寒冰伤害灵体, "霜灵体" },
        { 体质Type.雷电伤害灵体, "雷灵体" },
        { 体质Type.黑暗伤害灵体, "幽影灵体" },
        { 体质Type.物理伤害灵体, "金刚灵体" },
        { 体质Type.战士伤害灵体, "虎贲灵体" },
        { 体质Type.法师伤害灵体, "灵枢灵体" },
        { 体质Type.射手伤害灵体, "穿云灵体" },
        { 体质Type.辅助伤害灵体, "甘霖灵体" },
        { 体质Type.控制伤害灵体, "囚笼灵体" },
        // 仙体
        { 体质Type.最终伤害仙体, "破妄仙体" },
        { 体质Type.暴击伤害仙体, "天命仙体" },
        { 体质Type.攻击速度仙体, "流光仙体" },
        { 体质Type.丹药仙体, "丹心仙体" },
        { 体质Type.寻宝仙体, "宝光仙体" },
        { 体质Type.功法仙体, "通明仙体" },
        { 体质Type.法器仙体, "御灵仙体" },
        { 体质Type.火焰伤害仙体, "大日仙体" },
        { 体质Type.寒冰伤害仙体, "寒狱仙体" },
        { 体质Type.雷电伤害仙体, "紫霄仙体" },
        { 体质Type.黑暗伤害仙体, "九幽仙体" },
        { 体质Type.物理伤害仙体, "须弥仙体" },
        { 体质Type.战士伤害仙体, "破军仙体" },
        { 体质Type.法师伤害仙体, "天枢仙体" },
        { 体质Type.射手伤害仙体, "逐日仙体" },
        { 体质Type.辅助伤害仙体, "沐霖仙体" },
        { 体质Type.控制伤害仙体, "镇狱仙体" },
        // 圣体
        { 体质Type.元素伤害圣体, "五行圣体" },
        { 体质Type.职业伤害圣体, "万象圣体" },
        { 体质Type.最终伤害圣体, "归墟圣体" },
        { 体质Type.暴击伤害圣体, "劫运圣体" },
        { 体质Type.攻击速度圣体, "浮光圣体" },
        { 体质Type.丹药圣体, "玄丹圣体" },
        { 体质Type.寻宝圣体, "天机圣体" },
        { 体质Type.功法圣体, "道衍圣体" },
        { 体质Type.法器圣体, "万器圣体" },
        // 道体
        { 体质Type.丹药道体, "造化道体" },
        { 体质Type.寻宝道体, "寻龙道体" },
        { 体质Type.轮回道体, "轮回道体" },
        { 体质Type.长生道体, "长生道体" },
        { 体质Type.时间道体, "刹那道体" },
    };
    private static readonly Dictionary<体质Type, 语言Key> 体质Desc多语言原文 = new Dictionary<体质Type, 语言Key>()
    {
        { 体质Type.None, new 语言Key(){ 简体中文="无特殊体质", 繁体中文="無特殊體質", 英文="No special physique.", 日文="特殊体質なし", 韩文="특수 체질 없음", 泰文="ไม่มีร่างพิเศษ" } },
        { 体质Type.凡体, new 语言Key(){ 简体中文="凡俗之体，根骨平平，无任何先天禀赋", 繁体中文="凡俗之體，根骨平平，無任何先天稟賦", 英文="An ordinary body with average aptitude and no innate gifts.", 日文="凡俗の体。根骨は平凡で、先天の才能はない。", 韩文="범속한 몸. 근골이 평범하고 선천적 재능이 없다.", 泰文="ร่างสามัญ ลักษณะกระดูกธรรมดา ไม่มีพรสวรรค์แต่กำเนิด" } },
        { 体质Type.火焰伤害灵体, new 语言Key(){ 简体中文="阳火之体，天性亲火，于烈焰中修行事半功倍", 繁体中文="陽火之體，天性親火，於烈焰中修行事半功倍", 英文="A yang-fire body naturally attuned to flame; cultivation amid blazing fire yields double results.", 日文="陽火の体。天性火と親しく、炎の中で修行すれば成果は倍。", 韩文="양화의 몸. 타고난 불과 친해 화염 속 수행이 배로 효율적.", 泰文="ร่างไฟหยาง ใกล้ชิดเปลวเพลิงโดยธรรมชาติ ฝึกในกองไฟได้ผลสองเท่า" } },
        { 体质Type.寒冰伤害灵体, new 语言Key(){ 简体中文="霜寒之体，身负冰魄，极寒之地如履平地", 繁体中文="霜寒之體，身負冰魄，極寒之地如履平地", 英文="A frost body bearing an ice soul; walks the coldest lands as if on flat ground.", 日文="霜寒の体。氷魄を宿し、極寒の地も平地のごとく歩む。", 韩文="상한의 몸. 빙백을 지녀 극한의 땅도 평지처럼 걷는다.", 泰文="ร่างน้ำค้างแข็ง มีวิญญาณน้ำแข็ง เดินในแดนหนาวสุดขั้วราวพื้นราบ" } },
        { 体质Type.雷电伤害灵体, new 语言Key(){ 简体中文="雷蕴之体，天生御雷，引九天雷霆淬炼己身", 繁体中文="雷蘊之體，天生御雷，引九天雷霆淬煉己身", 英文="A thunder body born to command lightning, tempering itself with the thunder of the nine heavens.", 日文="雷蘊の体。天生れの雷使いで、九天の雷霆を引き己を鍛える。", 韩文="뇌온의 몸. 타고난 번개를 다루며 구천의 뇌정으로 자신을 단련.", 泰文="ร่างสายฟ้า เกิดมาควบคุมสายฟ้า ดึงสายฟ้าเก้าชั้นมาหล่อหลอมตนเอง" } },
        { 体质Type.黑暗伤害灵体, new 语言Key(){ 简体中文="幽影之体，融于暗夜，隐匿潜伏如同本能", 繁体中文="幽影之體，融於暗夜，隱匿潛伏如同本能", 英文="A shadow body that melts into the night; hiding and stalking come as instinct.", 日文="幽影の体。闇夜に溶け込み、隠密潜伏は本能のごとく。", 韩文="유영의 몸. 어둠에 녹아들며 은신 잠복이 본능과 같다.", 泰文="ร่างเงามืด กลมกลืนกับราตรี ซ่อนเร้นและดักซุ่มราวสัญชาตญาณ" } },
        { 体质Type.物理伤害灵体, new 语言Key(){ 简体中文="金刚之体，筋骨如铁，纯粹肉身之力远超同侪", 繁体中文="金剛之體，筋骨如鐵，純粹肉身之力遠超同儕", 英文="A vajra body with iron sinews; raw physical strength far exceeds peers.", 日文="金剛の体。筋骨は鉄のごとく、純粋な肉体の力は同輩を遥かに超える。", 韩文="금강의 몸. 근골이 쇠와 같아 순수 육체의 힘이 동료를 능가.", 泰文="ร่างวัชระ เอ็นกระดูกแข็งดั่งเหล็ก พลังกายล้วนเหนือกว่าเพื่อน" } },
        { 体质Type.战士伤害灵体, new 语言Key(){ 简体中文="虎贲之体，战意勃发，近身搏杀天赋绝伦", 繁体中文="虎賁之體，戰意勃發，近身搏殺天賦絕倫", 英文="A tiger-guard body with surging martial spirit; peerless talent in close combat.", 日文="虎賁の体。戦意が漲り、近接格闘の才能は卓越。", 韩文="호분의 몸. 전의가 끓어올라 근접 격투 재능이 탁월.", 泰文="ร่างทหารเสือ จิตนักรบพลุ่งพล่าน พรสวรรค์ต่อสู้ระยะประชิดเหนือชั้น" } },
        { 体质Type.法师伤害灵体, new 语言Key(){ 简体中文="灵枢之体，通晓法理，参悟术法远超常人", 繁体中文="靈樞之體，通曉法理，參悟術法遠超常人", 英文="A spirit-pivot body that grasps arcane law; comprehends spells far beyond ordinary people.", 日文="霊枢の体。法理に通じ、術法の悟りは常人を遥かに超える。", 韩文="영추의 몸. 법리를 통달해 술법 깨달음이 범인을 능가.", 泰文="ร่างแกนวิญญาณ เข้าใจหลักเวท หยั่งรู้วิชาเวทเหนือคนทั่วไป" } },
        { 体质Type.射手伤害灵体, new 语言Key(){ 简体中文="穿云之体，目贯苍穹，箭出必中百步之外", 繁体中文="穿雲之體，目貫蒼穹，箭出必中百步之外", 英文="A cloud-piercing body; its eyes pierce the sky and every arrow hits beyond a hundred paces.", 日文="穿雲の体。目は蒼穹を貫き、放つ矢は百歩先でも必中。", 韩文="천운의 몸. 눈이 창공을 꿰뚫어 쏜 화살은 백 보 밖도 명중.", 泰文="ร่างเจาะเมฆ สายตาทะลวงฟากฟ้า ลูกธนูออกไปต้องเป้าเกินร้อยก้าว" } },
        { 体质Type.辅助伤害灵体, new 语言Key(){ 简体中文="甘霖之体，心怀济世，辅助之术浑然天成", 繁体中文="甘霖之體，心懷濟世，輔助之術渾然天成", 英文="A sweet-rain body with a heart to save the world; support arts come naturally.", 日文="甘霖の体。世を救う心を持ち、補助の術は天成のもの。", 韩文="감림의 몸. 세상을 구하려는 마음에 지원 술법이 천성.", 泰文="ร่างฝนทิพย์ ใจมุ่งช่วยโลก วิชาสนับสนุนเป็นธรรมชาติ" } },
        { 体质Type.控制伤害灵体, new 语言Key(){ 简体中文="囚笼之体，善缚敌手，控场困锁信手拈来", 繁体中文="囚籠之體，善縛敵手，控場困鎖信手拈來", 英文="A cage body skilled at binding foes; locking down the field comes effortlessly.", 日文="囚籠の体。敵を縛るに長け、場の制圧と拘束は容易。", 韩文="수롱의 몸. 적을 묶는 데 능해 전장 통제와 속박이 손쉽다.", 泰文="ร่างกรงขัง เก่งในการมัดศัตรู ควบคุมสนามและกักขังได้ง่ายดาย" } },
        { 体质Type.火焰伤害仙体, new 语言Key(){ 简体中文="大日之体，火中真灵，万火俯首焚天煮海", 繁体中文="大日之體，火中真靈，萬火俯首焚天煮海", 英文="A great-sun body, true spirit of fire; all flames bow as it burns heaven and boils seas.", 日文="大日の体。火中の真霊にして、万火は伏し天を焼き海を煮る。", 韩文="대일의 몸. 불 속의 진령으로 만불이 굴복, 하늘을 태우고 바다를 끓인다.", 泰文="ร่างสุริยะใหญ่ วิญญาณแท้แห่งไฟ เปลวเพลิงทั้งปวงก้มหัว เผาฟ้าต้มทะเล" } },
        { 体质Type.寒冰伤害仙体, new 语言Key(){ 简体中文="寒狱之体，冰魄凝魂，一念霜封千里之地", 繁体中文="寒獄之體，冰魄凝魂，一念霜封千里之地", 英文="A frost-prison body whose ice soul freezes a thousand miles with a single thought.", 日文="寒獄の体。氷魄が魂を凝らし、一念で千里を霜封す。", 韩文="한옥의 몸. 빙백이 혼을 응집해 한 생각에 천 리를 얼린다.", 泰文="ร่างคุกน้ำแข็ง วิญญาณน้ำแข็งก่อเกิด เพียงคิดเดียวก็น้ำค้างแข็งพันลี้" } },
        { 体质Type.雷电伤害仙体, new 语言Key(){ 简体中文="紫霄之体，雷霆加身，驭九天之电如臂使指", 繁体中文="紫霄之體，雷霆加身，馭九天之電如臂使指", 英文="A purple-heaven body clad in thunder; it commands the lightning of nine heavens like its own arm.", 日文="紫霄の体。雷霆を纏い、九天の電を手足のごとく操る。", 韩文="자소의 몸. 뇌정을 두르고 구천의 번개를 팔처럼 다룬다.", 泰文="ร่างจื่อเซียว ห่อหุ้มด้วยสายฟ้า คุมสายฟ้าเก้าชั้นดั่งแขนของตน" } },
        { 体质Type.黑暗伤害仙体, new 语言Key(){ 简体中文="九幽之体，暗影共鸣，深得幽冥之力真传", 繁体中文="九幽之體，暗影共鳴，深得幽冥之力真傳", 英文="A nine-abyss body resonating with shadow, truly inheriting the power of the underworld.", 日文="九幽の体。暗影と共鳴し、幽冥の力の真伝を得る。", 韩文="구유의 몸. 암영과 공명해 유명의 힘을 전수받았다.", 泰文="ร่างนรกเก้าชั้น สั่นพ้องกับเงามืด ได้รับถ่ายทอดพลังยมโลกอย่างแท้จริง" } },
        { 体质Type.物理伤害仙体, new 语言Key(){ 简体中文="须弥之体，肉身成岳，力可开山断岳万法不侵", 繁体中文="須彌之體，肉身成嶽，力可開山斷嶽萬法不侵", 英文="A Sumeru body whose flesh becomes a mountain; its strength splits peaks and no art can harm it.", 日文="須弥の体。肉身は山岳となり、山を裂き岳を断ち万法も侵せない。", 韩文="수미의 몸. 육신이 산악이 되어 산을 가르고 만법이 침범 못한다.", 泰文="ร่างสุเมรุ เนื้อกายเป็นขุนเขา พลังผ่าเขา ไม่มีเวทใดทำอันตรายได้" } },
        { 体质Type.战士伤害仙体, new 语言Key(){ 简体中文="破军之体，战意如虹，愈战愈勇所向披靡", 繁体中文="破軍之體，戰意如虹，愈戰愈勇所向披靡", 英文="A Pojun body with rainbow-bright martial spirit; the more it fights, the fiercer it becomes.", 日文="破軍の体。戦意は虹のごとく、戦うほど勇ましく向かう所敵なし。", 韩文="파군의 몸. 전의가 무지개 같고 싸울수록 용맹해 막을 자 없다.", 泰文="ร่างพั่วจวิน จิตนักรบเจิดจ้าดั่งรุ้ง ยิ่งสู้ยิ่งกล้าไร้ผู้ต้าน" } },
        { 体质Type.法师伤害仙体, new 语言Key(){ 简体中文="天枢之体，法道天选，仙术奥义一点即通", 繁体中文="天樞之體，法道天選，仙術奧義一點即通", 英文="A Tianshu body chosen by the arcane path; immortal arts are understood at a touch.", 日文="天枢の体。法道の天選にして、仙術の奥義は一点で通じる。", 韩文="천추의 몸. 법도가 선택한 자로 선술 오의를 한 번에 깨친다.", 泰文="ร่างเทียนซู ผู้ถูกเลือกแห่งวิถีเวท วิชาเซียนหยั่งถึงเพียงสัมผัส" } },
        { 体质Type.射手伤害仙体, new 语言Key(){ 简体中文="逐日之体，箭道通神，千里穿杨例不虚发", 繁体中文="逐日之體，箭道通神，千里穿楊例不虛發", 英文="A sun-chaser body whose archery reaches the divine; it never misses from a thousand miles.", 日文="逐日の体。矢道は神に通じ、千里の柳も外さず必ず中てる。", 韩文="축일의 몸. 궁도가 신에 통하여 천 리 밖도 빗나가지 않는다.", 泰文="ร่างไล่ตะวัน วิถีธนูถึงขั้นเทวะ พันลี้ก็ไม่พลาด" } },
        { 体质Type.辅助伤害仙体, new 语言Key(){ 简体中文="沐霖之体，泽被苍生，辅助之术出神入化", 繁体中文="沐霖之體，澤被蒼生，輔助之術出神入化", 英文="A bathing-rain body that blesses all beings; its support arts reach perfection.", 日文="沐霖の体。蒼生を潤し、補助の術は神域に達する。", 韩文="목림의 몸. 만물을 적셔 지원 술법이 신의 경지에 이른다.", 泰文="ร่างอาบฝน หลั่งพรแก่สรรพชีวิต วิชาสนับสนุนถึงขั้นสุดยอด" } },
        { 体质Type.控制伤害仙体, new 语言Key(){ 简体中文="镇狱之体，困锁大道，万敌入阵如陷泥沼", 繁体中文="鎮獄之體，困鎖大道，萬敵入陣如陷泥沼", 英文="A prison-suppressor body that locks the great Dao; foes in its formation sink as in a swamp.", 日文="鎮獄の体。大道を閉じ込め、陣に入る敵は泥沼に沈む。", 韩文="진옥의 몸. 대도를 가두어 진에 든 적은 수렁에 빠진다.", 泰文="ร่างสะกดนรก ล็อกวิถีใหญ่ ศัตรูที่เข้าสู่ค่ายจมดั่งปลักโคลน" } },
        { 体质Type.最终伤害仙体, new 语言Key(){ 简体中文="破妄之体，直指本源，出手便是极致之威", 繁体中文="破妄之體，直指本源，出手便是極致之威", 英文="An illusion-breaker body pointing straight at the source; every strike is ultimate power.", 日文="破妄の体。本源を直指し、放つ一撃は極致の威。", 韩文="파망의 몸. 본원을 바로 가리켜 한 수가 극치의 위력.", 泰文="ร่างทำลายมายา ชี้ตรงสู่ต้นกำเนิด ทุกการโจมตีคือพลังสูงสุด" } },
        { 体质Type.暴击伤害仙体, new 语言Key(){ 简体中文="天命之体，气运所钟，招招致命直取要害", 繁体中文="天命之體，氣運所鍾，招招致命直取要害", 英文="A fate body favored by fortune; every move is lethal and strikes the vital point.", 日文="天命の体。気運に愛され、一撃ごとに急所を突き命を奪う。", 韩文="천명의 몸. 기운의 총애로 매 수가 급소를 찔러 치명적.", 泰文="ร่างชะตาฟ้า วาสนากลั่นกรอง ทุกท่าถูกจุดตายถึงชีวิต" } },
        { 体质Type.攻击速度仙体, new 语言Key(){ 简体中文="流光之体，身法如电，出手之迅疾难以捕捉", 繁体中文="流光之體，身法如電，出手之迅疾難以捕捉", 英文="A flowing-light body moving like lightning; its speed is impossible to catch.", 日文="流光の体。身のこなしは電光のごとく、その速さは捉え難い。", 韩文="유광의 몸. 몸놀림이 번개 같아 속도를 잡기 어렵다.", 泰文="ร่างแสงไหล เคลื่อนไหวดั่งสายฟ้า ความไวเกินจะจับต้อง" } },
        { 体质Type.丹药仙体, new 语言Key(){ 简体中文="丹心之体，通晓药性，炼丹制药天赋异禀", 繁体中文="丹心之體，通曉藥性，煉丹製藥天賦異稟", 英文="A pill-heart body versed in herb properties; exceptional talent in alchemy.", 日文="丹心の体。薬性に通じ、錬丹製薬の才能は抜きん出る。", 韩文="단심의 몸. 약성을 꿰뚫어 연단 제약 재능이 비범.", 泰文="ร่างใจยาตำนาน เข้าใจสรรพคุณยา พรสวรรค์ปรุงยาเลิศ" } },
        { 体质Type.寻宝仙体, new 语言Key(){ 简体中文="宝光之体，身怀灵犀，天材地宝无所遁形", 繁体中文="寶光之體，身懷靈犀，天材地寶無所遁形", 英文="A treasure-light body with mystic intuition; no natural treasure can hide from it.", 日文="宝光の体。霊犀を宿し、天材地宝は隠れられない。", 韩文="보광의 몸. 영서를 지녀 천재지보가 숨을 수 없다.", 泰文="ร่างแสงสมบัติ มีญาณหยั่งรู้ สมบัติล้ำค่าซ่อนไม่ได้" } },
        { 体质Type.功法仙体, new 语言Key(){ 简体中文="通明之体，过目不忘，功法修行一日千里", 繁体中文="通明之體，過目不忘，功法修行一日千里", 英文="A clear-mind body that never forgets what it sees; technique training advances by leaps.", 日文="通明の体。一目見れば忘れず、功法修行は一日千里。", 韩文="통명의 몸. 한 번 보면 잊지 않아 공법 수행이 일일천리.", 泰文="ร่างปัญญาแจ้ง เห็นแล้วจำไม่ลืม ฝึกวิชาก้าวหน้าวันละพันลี้" } },
        { 体质Type.法器仙体, new 语言Key(){ 简体中文="御灵之体，法器亲和，驱使法宝威力倍增", 繁体中文="御靈之體，法器親和，驅使法寶威力倍增", 英文="A spirit-master body attuned to artifacts; artifact power doubles in its hands.", 日文="御霊の体。法器と親和し、法具の威力は倍増する。", 韩文="어령의 몸. 법기와 친화해 법보 위력이 배가.", 泰文="ร่างบัญชาวิญญาณ ใกล้ชิดอาวุธวิเศษ พลังทวีคูณ" } },
        { 体质Type.元素伤害圣体, new 语言Key(){ 简体中文="五行之体，万化由心，天地元素尽在掌控之中", 繁体中文="五行之體，萬化由心，天地元素盡在掌控之中", 英文="A five-element body transforming all at will; the elements of heaven and earth are all under control.", 日文="五行の体。万化は心のまま、天地の元素を掌握する。", 韩文="오행의 몸. 만화가 마음대로, 천지 원소를 장악.", 泰文="ร่างธาตุห้า แปรเปลี่ยนตามใจ ธาตุฟ้าดินอยู่ในกำมือ" } },
        { 体质Type.职业伤害圣体, new 语言Key(){ 简体中文="万象之体，诸道皆通，各职业战技信手拈来", 繁体中文="萬象之體，諸道皆通，各職業戰技信手拈來", 英文="A myriad-forms body versed in all paths; every class's combat art comes naturally.", 日文="万象の体。諸道に通じ、各職業の戦技を自在に扱う。", 韩文="만상의 몸. 모든 도에 통달해 각 직업 전기가 자유롭다.", 泰文="ร่างสรรพสิ่ง เข้าใจทุกวิถี วิชาต่อสู้ทุกอาชีพใช้ได้คล่อง" } },
        { 体质Type.最终伤害圣体, new 语言Key(){ 简体中文="归墟之体，触及大道尽头，出手便为极限之威", 繁体中文="歸墟之體，觸及大道盡頭，出手便為極限之威", 英文="A returning-abyss body touching the end of the Dao; every strike reaches the limit.", 日文="帰墟の体。大道の果てに触れ、放つ一撃は限界の威。", 韩文="귀허의 몸. 대도의 끝에 닿아 한 수가 극한의 위력.", 泰文="ร่างเหวลึก แตะถึงปลายทางวิถีใหญ่ ทุกการโจมตีคือขีดสุด" } },
        { 体质Type.暴击伤害圣体, new 语言Key(){ 简体中文="劫运之体，洞悉破绽，一击必中无可躲避", 繁体中文="劫運之體，洞悉破綻，一擊必中無可躲避", 英文="A calamity-fate body that sees every flaw; one strike always lands, unavoidable.", 日文="劫運の体。破綻を見抜き、一撃必中で避けられない。", 韩文="겁운의 몸. 허점을 꿰뚫어 일격필중, 피할 수 없다.", 泰文="ร่างชะตากรรม มองเห็นจุดอ่อน ยิงเดียวโดนไม่อาจหลบ" } },
        { 体质Type.攻击速度圣体, new 语言Key(){ 简体中文="浮光之体，动静如幻，瞬息之间已历千百回合", 繁体中文="浮光之體，動靜如幻，瞬息之間已歷千百回合", 英文="A floating-light body, motion and stillness like illusion; a thousand exchanges in an instant.", 日文="浮光の体。動静は幻のごとく、瞬く間に千百の攻防を経る。", 韩文="부광의 몸. 동정이 환영 같아 순식간에 천백 합을 치른다.", 泰文="ร่างแสงลอย เคลื่อนไหวนิ่งราวภาพลวง ในพริบตาแลกหมัด千百ครั้ง" } },
        { 体质Type.丹药圣体, new 语言Key(){ 简体中文="玄丹之体，药道圣姿，丹成异象药力超凡", 繁体中文="玄丹之體，藥道聖姿，丹成異象藥力超凡", 英文="A mystic-pill body of sacred alchemical form; pills form with omens and peerless potency.", 日文="玄丹の体。薬道の聖姿、丹成れば異象が現れ薬力は超凡。", 韩文="현단의 몸. 약도의 성스러운 자태, 단이 이루어지면 이변이 일고 약효가 초월.", 泰文="ร่างยาลี้ลับ ท่วงท่าศักดิ์สิทธิ์แห่งวิถียา ปรุงสำเร็จเกิดอาเพศ ฤทธิ์ยาเหนือชั้น" } },
        { 体质Type.寻宝圣体, new 语言Key(){ 简体中文="天机之体，洞悉机缘，世间奇珍尽入彀中", 繁体中文="天機之體，洞悉機緣，世間奇珍盡入彀中", 英文="A heavenly-secret body perceiving opportunity; all rare treasures of the world fall into its grasp.", 日文="天機の体。機縁を見通し、世の奇珍はすべて手中に収まる。", 韩文="천기의 몸. 기연을 꿰뚫어 세상 진기한 보물이 모두 손에 들어온다.", 泰文="ร่างกลลวงฟ้า หยั่งรู้โอกาส สมบัติหายากทั้งโลกตกในมือ" } },
        { 体质Type.功法圣体, new 语言Key(){ 简体中文="道衍之体，法理天成，任何功法一触即通", 繁体中文="道衍之體，法理天成，任何功法一觸即通", 英文="A dao-derivation body with innate law; any technique is mastered on contact.", 日文="道衍の体。法理は天成にして、いかなる功法も触れれば通じる。", 韩文="도연의 몸. 법리가 천성이라 어떤 공법도 접하면 통달.", 泰文="ร่างแพร่เต๋า หลักธรรมเกิดเอง วิชาใดแตะก็เข้าใจ" } },
        { 体质Type.法器圣体, new 语言Key(){ 简体中文="万器之体，万宝朝宗，法宝在手即化至强", 繁体中文="萬器之體，萬寶朝宗，法寶在手即化至強", 英文="A ten-thousand-artifact body; all treasures pay homage and any artifact turns supreme in its hand.", 日文="万器の体。万宝が集い、法具は手にすれば最強と化す。", 韩文="만기의 몸. 만보가 모이고 법보가 손에 들면 최강이 된다.", 泰文="ร่างหมื่นศิลป์ สมบัติทั้งปวงสยบ อาวุธวิเศษในมือกลายเป็นสุดแกร่ง" } },
        { 体质Type.丹药道体, new 语言Key(){ 简体中文="造化之体，天地为炉，万物为药，丹道至高", 繁体中文="造化之體，天地為爐，萬物為藥，丹道至高", 英文="A creation body: heaven and earth its furnace, all things its medicine, supreme in alchemy.", 日文="造化の体。天地を炉とし万物を薬とす、丹道の至高。", 韩文="조화의 몸. 천지를 화로 삼고 만물을 약으로, 단도의 지고.", 泰文="ร่างสรรค์สร้าง ฟ้าดินเป็นเตา สรรพสิ่งเป็นยา ล้ำเลิศแห่งวิถียา" } },
        { 体质Type.寻宝道体, new 语言Key(){ 简体中文="寻龙之体，望气堪舆，天下龙脉宝穴无所不察", 繁体中文="尋龍之體，望氣堪輿，天下龍脈寶穴無所不察", 英文="A dragon-seeker body reading qi and terrain; every dragon vein and treasure hollow is known.", 日文="尋龍の体。気を望み地を読む、天下の龍脈と宝穴を見逃さない。", 韩文="심룡의 몸. 기를 살피고 지세를 읽어 천하의 용맥과 보혈을 모조리 안다.", 泰文="ร่างค้นมังกร มองลมและภูมิประเทศ เส้นมังกรและถ้ำสมบัติทั้งหล้ารู้หมด" } },
        { 体质Type.轮回道体, new 语言Key(){ 简体中文="轮回之体，历劫不灭，百世积累道果归于一身", 繁体中文="輪迴之體，歷劫不滅，百世積累道果歸於一身", 英文="A reincarnation body enduring kalpas; the fruits of a hundred lives gather in one.", 日文="輪廻の体。劫を経て滅びず、百世の道果を一身に集める。", 韩文="윤회의 몸. 겁을 겪어도 사라지지 않고 백세의 도과가 한 몸에 모인다.", 泰文="ร่างเวียนว่าย ผ่านภัยไม่ดับ ผลวิถีร้อยชาติน้อมรวมกายเดียว" } },
        { 体质Type.长生道体, new 语言Key(){ 简体中文="长生之体，寿元无尽，与天地同寿日月同辉", 繁体中文="長生之體，壽元無盡，與天地同壽日月同輝", 英文="A longevity body with endless lifespan; it lives as long as heaven and earth, shining with sun and moon.", 日文="長生の体。寿元尽きず、天地と同寿、日月と同輝。", 韩文="장생의 몸. 수명이 다함 없어 천지와 함께 살고 일월과 빛난다.", 泰文="ร่างอมตะ อายุขัยไม่สิ้นสุด อยู่เท้าฟ้าดิน รุ่งเรืองกับตะวันจันทรา" } },
        { 体质Type.时间道体, new 语言Key(){ 简体中文="刹那之体，超脱岁月，掌光阴流转万古为瞬", 繁体中文="剎那之體，超脫歲月，掌光陰流轉萬古為瞬", 英文="An instant body beyond the years; it holds the flow of time and makes ages a blink.", 日文="刹那の体。歳月を超え、光陰の流れを掌り万古を一瞬とする。", 韩文="찰나의 몸. 세월을 초탈해 광음의 흐름을 쥐어 만고를 한순간으로.", 泰文="ร่างชั่วขณะ ก้าวข้ามกาลเวลา ควบคุมการไหลของเวลาให้หมื่นยุคเป็นพริบตา" } },
    };

    private static readonly Dictionary<语言Type, Dictionary<体质Type, string>> 体质Desc多语言缓存
        = new Dictionary<语言Type, Dictionary<体质Type, string>>();

    /// <summary>体质说明：按当前语言即时返回；简中直接返回原表，其他语言构建后缓存。</summary>
    public static Dictionary<体质Type, string> 体质多语言DescDic
    {
        get
        {
            var lang = PlayerData.S.当前语言;
            if (lang == 语言Type.简体中文) return 体质DescDic;
            if (!体质Desc多语言缓存.TryGetValue(lang, out var dict))
            {
                dict = new Dictionary<体质Type, string>();
                foreach (var kv in 体质DescDic)
                    dict[kv.Key] = 体质Desc多语言原文.TryGetValue(kv.Key, out var key) ? 取多语言(key) : kv.Value;
                体质Desc多语言缓存[lang] = dict;
            }
            return dict;
        }
    }

    public static Dictionary<体质Type, string> 体质DescDic = new Dictionary<体质Type, string>()
{
    { 体质Type.None, "无特殊体质" },
    { 体质Type.凡体, "凡俗之体，根骨平平，无任何先天禀赋" },

    // 灵体
    { 体质Type.火焰伤害灵体, "阳火之体，天性亲火，于烈焰中修行事半功倍" },
    { 体质Type.寒冰伤害灵体, "霜寒之体，身负冰魄，极寒之地如履平地" },
    { 体质Type.雷电伤害灵体, "雷蕴之体，天生御雷，引九天雷霆淬炼己身" },
    { 体质Type.黑暗伤害灵体, "幽影之体，融于暗夜，隐匿潜伏如同本能" },
    { 体质Type.物理伤害灵体, "金刚之体，筋骨如铁，纯粹肉身之力远超同侪" },
    { 体质Type.战士伤害灵体, "虎贲之体，战意勃发，近身搏杀天赋绝伦" },
    { 体质Type.法师伤害灵体, "灵枢之体，通晓法理，参悟术法远超常人" },
    { 体质Type.射手伤害灵体, "穿云之体，目贯苍穹，箭出必中百步之外" },
    { 体质Type.辅助伤害灵体, "甘霖之体，心怀济世，辅助之术浑然天成" },
    { 体质Type.控制伤害灵体, "囚笼之体，善缚敌手，控场困锁信手拈来" },

    // 仙体
    { 体质Type.火焰伤害仙体, "大日之体，火中真灵，万火俯首焚天煮海" },
    { 体质Type.寒冰伤害仙体, "寒狱之体，冰魄凝魂，一念霜封千里之地" },
    { 体质Type.雷电伤害仙体, "紫霄之体，雷霆加身，驭九天之电如臂使指" },
    { 体质Type.黑暗伤害仙体, "九幽之体，暗影共鸣，深得幽冥之力真传" },
    { 体质Type.物理伤害仙体, "须弥之体，肉身成岳，力可开山断岳万法不侵" },
    { 体质Type.战士伤害仙体, "破军之体，战意如虹，愈战愈勇所向披靡" },
    { 体质Type.法师伤害仙体, "天枢之体，法道天选，仙术奥义一点即通" },
    { 体质Type.射手伤害仙体, "逐日之体，箭道通神，千里穿杨例不虚发" },
    { 体质Type.辅助伤害仙体, "沐霖之体，泽被苍生，辅助之术出神入化" },
    { 体质Type.控制伤害仙体, "镇狱之体，困锁大道，万敌入阵如陷泥沼" },
    { 体质Type.最终伤害仙体, "破妄之体，直指本源，出手便是极致之威" },
    { 体质Type.暴击伤害仙体, "天命之体，气运所钟，招招致命直取要害" },
    { 体质Type.攻击速度仙体, "流光之体，身法如电，出手之迅疾难以捕捉" },
    { 体质Type.丹药仙体, "丹心之体，通晓药性，炼丹制药天赋异禀" },
    { 体质Type.寻宝仙体, "宝光之体，身怀灵犀，天材地宝无所遁形" },
    { 体质Type.功法仙体, "通明之体，过目不忘，功法修行一日千里" },
    { 体质Type.法器仙体, "御灵之体，法器亲和，驱使法宝威力倍增" },

    // 圣体
    { 体质Type.元素伤害圣体, "五行之体，万化由心，天地元素尽在掌控之中" },
    { 体质Type.职业伤害圣体, "万象之体，诸道皆通，各职业战技信手拈来" },
    { 体质Type.最终伤害圣体, "归墟之体，触及大道尽头，出手便为极限之威" },
    { 体质Type.暴击伤害圣体, "劫运之体，洞悉破绽，一击必中无可躲避" },
    { 体质Type.攻击速度圣体, "浮光之体，动静如幻，瞬息之间已历千百回合" },
    { 体质Type.丹药圣体, "玄丹之体，药道圣姿，丹成异象药力超凡" },
    { 体质Type.寻宝圣体, "天机之体，洞悉机缘，世间奇珍尽入彀中" },
    { 体质Type.功法圣体, "道衍之体，法理天成，任何功法一触即通" },
    { 体质Type.法器圣体, "万器之体，万宝朝宗，法宝在手即化至强" },

    // 道体
    { 体质Type.丹药道体, "造化之体，天地为炉，万物为药，丹道至高" },
    { 体质Type.寻宝道体, "寻龙之体，望气堪舆，天下龙脉宝穴无所不察" },
    { 体质Type.轮回道体, "轮回之体，历劫不灭，百世积累道果归于一身" },
    { 体质Type.长生道体, "长生之体，寿元无尽，与天地同寿日月同辉" },
    { 体质Type.时间道体, "刹那之体，超脱岁月，掌光阴流转万古为瞬" },
};
    public static Dictionary<体质Type, QualityType> 体质品质Dic = new Dictionary<体质Type, QualityType>()
    {
        { 体质Type.None, QualityType.None },
        { 体质Type.凡体, QualityType.黄品 },
        // 灵体
        { 体质Type.火焰伤害灵体, QualityType.地品 },
        { 体质Type.寒冰伤害灵体, QualityType.地品 },
        { 体质Type.雷电伤害灵体, QualityType.地品 },
        { 体质Type.黑暗伤害灵体, QualityType.地品 },
        { 体质Type.物理伤害灵体, QualityType.地品 },
        { 体质Type.战士伤害灵体, QualityType.地品 },
        { 体质Type.法师伤害灵体, QualityType.地品 },
        { 体质Type.射手伤害灵体, QualityType.地品 },
        { 体质Type.辅助伤害灵体, QualityType.地品 },
        { 体质Type.控制伤害灵体, QualityType.地品 },
        // 仙体
        { 体质Type.最终伤害仙体, QualityType.宇品 },
        { 体质Type.暴击伤害仙体, QualityType.宇品 },
        { 体质Type.攻击速度仙体, QualityType.宇品 },
        { 体质Type.丹药仙体, QualityType.宇品 },
        { 体质Type.寻宝仙体, QualityType.宇品 },
        { 体质Type.功法仙体, QualityType.宇品 },
        { 体质Type.法器仙体, QualityType.宇品 },
        { 体质Type.火焰伤害仙体, QualityType.宇品 },
        { 体质Type.寒冰伤害仙体, QualityType.宇品 },
        { 体质Type.雷电伤害仙体, QualityType.宇品 },
        { 体质Type.黑暗伤害仙体, QualityType.宇品 },
        { 体质Type.物理伤害仙体, QualityType.宇品 },
        { 体质Type.战士伤害仙体, QualityType.宇品 },
        { 体质Type.法师伤害仙体, QualityType.宇品 },
        { 体质Type.射手伤害仙体, QualityType.宇品 },
        { 体质Type.辅助伤害仙体, QualityType.宇品 },
        { 体质Type.控制伤害仙体, QualityType.宇品 },
        // 圣体
        { 体质Type.元素伤害圣体, QualityType.洪品 },
        { 体质Type.职业伤害圣体, QualityType.洪品 },
        { 体质Type.最终伤害圣体, QualityType.洪品 },
        { 体质Type.暴击伤害圣体, QualityType.洪品 },
        { 体质Type.攻击速度圣体, QualityType.洪品 },
        { 体质Type.丹药圣体, QualityType.洪品 },
        { 体质Type.寻宝圣体, QualityType.洪品 },
        { 体质Type.功法圣体, QualityType.洪品 },
        { 体质Type.法器圣体, QualityType.洪品 },
        // 道体
        { 体质Type.丹药道体, QualityType.荒品 },
        { 体质Type.寻宝道体, QualityType.荒品 },
        { 体质Type.轮回道体, QualityType.荒品 },
        { 体质Type.长生道体, QualityType.荒品 },
        { 体质Type.时间道体, QualityType.荒品 },
    };
    
    public static Dictionary<QualityType, List<体质Type>> 体质列表Dic = new Dictionary<QualityType, List<体质Type>>()
    {
        {
            QualityType.黄品, new List<体质Type>
            {
                体质Type.凡体,
            }
        },
        {
            QualityType.地品, new List<体质Type>
            {
                体质Type.火焰伤害灵体,
                体质Type.寒冰伤害灵体,
                体质Type.雷电伤害灵体,
                体质Type.黑暗伤害灵体,
                体质Type.物理伤害灵体,
                体质Type.战士伤害灵体,
                体质Type.法师伤害灵体,
                体质Type.射手伤害灵体,
                体质Type.辅助伤害灵体,
                体质Type.控制伤害灵体,
            }
        },
        {
            QualityType.宇品, new List<体质Type>
            {
                体质Type.最终伤害仙体,
                体质Type.暴击伤害仙体,
                体质Type.攻击速度仙体,
                体质Type.丹药仙体,
                体质Type.寻宝仙体,
                体质Type.功法仙体,
                体质Type.法器仙体,
                体质Type.火焰伤害仙体,
                体质Type.寒冰伤害仙体,
                体质Type.雷电伤害仙体,
                体质Type.黑暗伤害仙体,
                体质Type.物理伤害仙体,
                体质Type.战士伤害仙体,
                体质Type.法师伤害仙体,
                体质Type.射手伤害仙体,
                体质Type.辅助伤害仙体,
                体质Type.控制伤害仙体,
            }
        },
        {
            QualityType.洪品, new List<体质Type>
            {
                体质Type.元素伤害圣体,
                体质Type.职业伤害圣体,
                体质Type.最终伤害圣体,
                体质Type.暴击伤害圣体,
                体质Type.攻击速度圣体,
                体质Type.丹药圣体,
                体质Type.寻宝圣体,
                体质Type.功法圣体,
                体质Type.法器圣体,
            }
        },
        {
            QualityType.荒品, new List<体质Type>
            {
                体质Type.丹药道体,
                体质Type.寻宝道体,
                体质Type.轮回道体,
                体质Type.长生道体,
                体质Type.时间道体,
            }
        },
    };

    public static Dictionary<QualityType, int> 体质修炼速度Dic = new Dictionary<QualityType, int>()
    {
        { QualityType.黄品, 1 },
        { QualityType.地品, 3 },
        { QualityType.宇品, 10 },
        { QualityType.洪品, 30 },
        { QualityType.荒品, 100 },
    };
    
    public static Dictionary<QualityType, int> 锁体质轮回石数量Dic = new Dictionary<QualityType, int>()
    {
        { QualityType.黄品, 0 },
        { QualityType.地品, 15 },
        { QualityType.宇品, 30 },
        { QualityType.洪品, 80 },
        { QualityType.荒品, 200 },
    };

        public static List<float> Get轮回体质列表()
        { 
            BigDouble 跟脚 = JingJieConfig.跟脚;
        List<float> list = null;
        int 阶数 = PlayerData.S.Get数字阶数(JingJieConfig.跟脚);
        if (跟脚 < 10)
        {
            list = new List<float>(){80,20,0,0,0};
        }else if (跟脚 < 100)
        {
            list = new List<float>(){50,50,0,0,0};
        }
        else if (跟脚 < 1000)
        {
            list = new List<float>(){25,60,15,0,0};
        }else if (跟脚 < 10000)
        {
            list = new List<float>(){0,70,30,0,0};
        }else if (跟脚 < 100000)
        {
            list = new List<float>(){0,55,40,0,0};
        }else if (跟脚 < 1000000)
        {
            list = new List<float>(){0,50,50,0,0};
        }else if (跟脚 < 10000000)
        {
            list = new List<float>(){0,45,55,0,0};
        }else if (跟脚 < 100000000)
        {
            list = new List<float>(){0,35,60,5,0};
        }
        else if (跟脚 < 1000000000)
        {
            list = new List<float>(){0,28,65,7,0};
        }
        else if (跟脚 < 10000000000)
        {
            list = new List<float>(){0,20,70,10,0};
        }
        else if (跟脚 < 100000000000)
        {
            list = new List<float>(){0,13,75,12,0};
        }
        else if (跟脚 < 1000000000000)
        {
            list = new List<float>(){0,5,80,15,0};
        }
        else if (跟脚 < 10000000000000)
        {
            list = new List<float>(){0,0,82,18,0};
        }
        else if (阶数 < 4)
        {
            list = new List<float>(){0,0,78,20,2};
        }
        else if (阶数 < 5)
        {
            list = new List<float>(){0,0,65,30,5};
        }
        else if (阶数 < 6)
        {
            list = new List<float>(){0,0,52,40,8};
        }
        else if (阶数 < 7)
        {
            list = new List<float>(){0,0,40,50,10};
        }
        else if (阶数 < 8)
        {
            list = new List<float>(){0,0,28,60,12};
        }
        else if (阶数 < 9)
        {
            list = new List<float>(){0,0,15,70,15};
        }
        else if (阶数 < 10)
        {
            list = new List<float>(){0,0,3,80,17};
        }
        else if (阶数 < 11)
        {
            list = new List<float>(){0,0,0,80,20};
        }
        else if (阶数 < 12)
        {
            list = new List<float>(){0,0,0,78,22};
        }
        else if (阶数 < 13)
        {
            list = new List<float>(){0,0,0,75,25};
        }
        else if (阶数 < 14)
        {
            list = new List<float>(){0,0,0,73,27};
        }
        else if (阶数 < 15)
        {
            list = new List<float>(){0,0,0,70,30};
        }
        else
        {
            list = new List<float>(){0,0,0,70,30};
        }
        return list;
    }

    public static QualityType Get轮回体质品质(BigDouble 跟脚)
    {
        List<float> list = null;
        int 阶数 = PlayerData.S.Get数字阶数(JingJieConfig.跟脚);
        if (跟脚 < 10)
        {
            list = new List<float>(){80,20,0,0,0};
        }else if (跟脚 < 100)
        {
            list = new List<float>(){50,50,0,0,0};
        }
        else if (跟脚 < 1000)
        {
            list = new List<float>(){25,60,15,0,0};
        }else if (跟脚 < 10000)
        {
            list = new List<float>(){0,70,30,0,0};
        }else if (跟脚 < 100000)
        {
            list = new List<float>(){0,55,40,0,0};
        }else if (跟脚 < 1000000)
        {
            list = new List<float>(){0,50,50,0,0};
        }else if (跟脚 < 10000000)
        {
            list = new List<float>(){0,45,55,0,0};
        }else if (跟脚 < 100000000)
        {
            list = new List<float>(){0,35,60,5,0};
        }
        else if (跟脚 < 1000000000)
        {
            list = new List<float>(){0,28,65,7,0};
        }
        else if (跟脚 < 10000000000)
        {
            list = new List<float>(){0,20,70,10,0};
        }
        else if (跟脚 < 100000000000)
        {
            list = new List<float>(){0,13,75,12,0};
        }
        else if (跟脚 < 1000000000000)
        {
            list = new List<float>(){0,5,80,15,0};
        }
        else if (跟脚 < 10000000000000)
        {
            list = new List<float>(){0,0,82,18,0};
        }
        else if (阶数 < 4)
        {
            list = new List<float>(){0,0,78,20,2};
        }
        else if (阶数 < 5)
        {
            list = new List<float>(){0,0,65,30,5};
        }
        else if (阶数 < 6)
        {
            list = new List<float>(){0,0,52,40,8};
        }
        else if (阶数 < 7)
        {
            list = new List<float>(){0,0,40,50,10};
        }
        else if (阶数 < 8)
        {
            list = new List<float>(){0,0,28,60,12};
        }
        else if (阶数 < 9)
        {
            list = new List<float>(){0,0,15,70,15};
        }
        else if (阶数 < 10)
        {
            list = new List<float>(){0,0,3,80,17};
        }
        else if (阶数 < 11)
        {
            list = new List<float>(){0,0,0,80,20};
        }
        else if (阶数 < 12)
        {
            list = new List<float>(){0,0,0,78,22};
        }
        else if (阶数 < 13)
        {
            list = new List<float>(){0,0,62,75,25};
        }
        else if (阶数 < 14)
        {
            list = new List<float>(){0,0,0,73,27};
        }
        else if (阶数 < 15)
        {
            list = new List<float>(){0,0,0,70,30};
        }
        else
        {
            list = new List<float>(){0,0,0,70,30};
        }

        var random = Random.Range(0, 100f);
        float count = 0;
        for (int i = 0; i <= 5; i++)
        {
            count += list[i];
            if (random <= count)
            {
                switch (i)
                {
                    case 0:
                        return QualityType.黄品;
                    case 1:
                        return QualityType.地品;
                    case 2:
                        return QualityType.宇品;
                    case 3:
                        return QualityType.洪品;
                    case 4:
                        return QualityType.荒品;

                }
            }
        }

        return QualityType.黄品;
    }

    private static readonly Dictionary<string, 语言Key> 体质属性名多语言Dic = new Dictionary<string, 语言Key>()
    {
        { "火焰伤害增幅", new 语言Key(){ 简体中文="火焰伤害增幅：", 繁体中文="火焰傷害增幅：", 英文="Fire DMG Bonus:", 日文="火炎ダメージ増加：", 韩文="화염 피해 증가:", 泰文="โบนัสความเสียหายไฟ:" } },
        { "雷电伤害增幅", new 语言Key(){ 简体中文="雷电伤害增幅：", 繁体中文="雷電傷害增幅：", 英文="Lightning DMG Bonus:", 日文="雷ダメージ増加：", 韩文="번개 피해 증가:", 泰文="โบนัสความเสียหายสายฟ้า:" } },
        { "冰霜伤害增幅", new 语言Key(){ 简体中文="冰霜伤害增幅：", 繁体中文="冰霜傷害增幅：", 英文="Frost DMG Bonus:", 日文="氷霜ダメージ増加：", 韩文="빙상 피해 증가:", 泰文="โบนัสความเสียหายน้ำแข็ง:" } },
        { "物理伤害增幅", new 语言Key(){ 简体中文="物理伤害增幅：", 繁体中文="物理傷害增幅：", 英文="Physical DMG Bonus:", 日文="物理ダメージ増加：", 韩文="물리 피해 증가:", 泰文="โบนัสความเสียหายกาย:" } },
        { "黑暗伤害增幅", new 语言Key(){ 简体中文="黑暗伤害增幅：", 繁体中文="黑暗傷害增幅：", 英文="Dark DMG Bonus:", 日文="闇ダメージ増加：", 韩文="암흑 피해 증가:", 泰文="โบนัสความเสียหายมืด:" } },
        { "战士伤害增幅", new 语言Key(){ 简体中文="战士伤害增幅：", 繁体中文="戰士傷害增幅：", 英文="Warrior DMG Bonus:", 日文="戦士ダメージ増加：", 韩文="전사 피해 증가:", 泰文="โบนัสความเสียหายนักรบ:" } },
        { "射手伤害增幅", new 语言Key(){ 简体中文="射手伤害增幅：", 繁体中文="射手傷害增幅：", 英文="Archer DMG Bonus:", 日文="射手ダメージ増加：", 韩文="사수 피해 증가:", 泰文="โบนัสความเสียหายนักธนู:" } },
        { "法师伤害增幅", new 语言Key(){ 简体中文="法师伤害增幅：", 繁体中文="法師傷害增幅：", 英文="Mage DMG Bonus:", 日文="法師ダメージ増加：", 韩文="법사 피해 증가:", 泰文="โบนัสความเสียหายจอมเวท:" } },
        { "控制伤害增幅", new 语言Key(){ 简体中文="控制伤害增幅：", 繁体中文="控制傷害增幅：", 英文="Control DMG Bonus:", 日文="制御ダメージ増加：", 韩文="제어 피해 증가:", 泰文="โบนัสความเสียหายควบคุม:" } },
        { "辅助伤害增幅", new 语言Key(){ 简体中文="辅助伤害增幅：", 繁体中文="輔助傷害增幅：", 英文="Support DMG Bonus:", 日文="補助ダメージ増加：", 韩文="지원 피해 증가:", 泰文="โบนัสความเสียหายสนับสนุน:" } },
        { "最终伤害增幅", new 语言Key(){ 简体中文="最终伤害增幅：", 繁体中文="最終傷害增幅：", 英文="Final DMG Bonus:", 日文="最終ダメージ増加：", 韩文="최종 피해 증가:", 泰文="โบนัสความเสียหายสุดท้าย:" } },
        { "暴击伤害增幅", new 语言Key(){ 简体中文="暴击伤害增幅：", 繁体中文="暴擊傷害增幅：", 英文="Crit DMG Bonus:", 日文="会心ダメージ増加：", 韩文="치명타 피해 증가:", 泰文="โบนัสความเสียหายคริติคอล:" } },
        { "攻击速度增幅", new 语言Key(){ 简体中文="攻击速度增幅：", 繁体中文="攻擊速度增幅：", 英文="Attack Speed Bonus:", 日文="攻撃速度増加：", 韩文="공격 속도 증가:", 泰文="โบนัสความเร็วโจมตี:" } },
        { "丹药效果增幅", new 语言Key(){ 简体中文="丹药效果增幅：", 繁体中文="丹藥效果增幅：", 英文="Pill Effect Bonus:", 日文="丹薬効果増加：", 韩文="단약 효과 증가:", 泰文="โบนัสประสิทธิภาพยา:" } },
        { "炼丹速度增幅", new 语言Key(){ 简体中文="炼丹速度增幅：", 繁体中文="煉丹速度增幅：", 英文="Alchemy Speed Bonus:", 日文="錬丹速度増加：", 韩文="연단 속도 증가:", 泰文="โบนัสความเร็วปรุงยา:" } },
        { "炼丹经验加成", new 语言Key(){ 简体中文="炼丹经验加成：", 繁体中文="煉丹經驗加成：", 英文="Alchemy EXP Bonus:", 日文="錬丹経験加成：", 韩文="연단 경험 보너스:", 泰文="โบนัสประสบการณ์ปรุงยา:" } },
        { "掉宝率加成", new 语言Key(){ 简体中文="掉宝率加成：", 繁体中文="掉寶率加成：", 英文="Drop Rate Bonus:", 日文="ドロップ率加成：", 韩文="드롭률 보너스:", 泰文="โบนัสอัตราดรอป:" } },
        { "功法经验加成", new 语言Key(){ 简体中文="功法经验加成：", 繁体中文="功法經驗加成：", 英文="Technique EXP Bonus:", 日文="功法経験加成：", 韩文="공법 경험 보너스:", 泰文="โบนัสประสบการณ์วิชา:" } },
        { "功法每层效果提升", new 语言Key(){ 简体中文="功法每层效果提升：", 繁体中文="功法每層效果提升：", 英文="Technique Per-Level Effect Up:", 日文="功法階層効果アップ：", 韩文="공법 층당 효과 증가:", 泰文="เพิ่มเอฟเฟกต์ต่อชั้นวิชา:" } },
        { "法器效果加成", new 语言Key(){ 简体中文="法器效果加成：", 繁体中文="法器效果加成：", 英文="Artifact Effect Bonus:", 日文="法具効果加成：", 韩文="법기 효과 보너스:", 泰文="โบนัสเอฟเฟกต์อาวุธวิเศษ:" } },
        { "炼器速度加成", new 语言Key(){ 简体中文="炼器速度加成：", 繁体中文="煉器速度加成：", 英文="Forging Speed Bonus:", 日文="錬器速度加成：", 韩文="연기 속도 보너스:", 泰文="โบนัสความเร็วหลอมอาวุธ:" } },
        { "轮回系数加成", new 语言Key(){ 简体中文="轮回系数加成：", 繁体中文="輪迴係數加成：", 英文="Reincarnation Coefficient Bonus:", 日文="輪廻係数加成：", 韩文="윤회 계수 보너스:", 泰文="โบนัสค่าสัมประสิทธิ์เวียนว่าย:" } },
        { "每轮回次数加伤害", new 语言Key(){ 简体中文="每轮回次数加伤害：", 繁体中文="每輪迴次數加傷害：", 英文="DMG per Reincarnation:", 日文="輪廻回数ごとのダメージ：", 韩文="윤회 횟수당 피해:", 泰文="ความเสียหายต่อจำนวนเวียนว่าย:" } },
        { "每道年增加伤害", new 语言Key(){ 简体中文="每道年增加伤害：", 繁体中文="每道年增加傷害：", 英文="DMG per Dao Year:", 日文="道年ごとのダメージ：", 韩文="도년당 피해 증가:", 泰文="ความเสียหายต่อปีเต๋า:" } },
        { "时间流速加成", new 语言Key(){ 简体中文="时间流速加成：", 繁体中文="時間流速加成：", 英文="Time Flow Bonus:", 日文="時間流速加成：", 韩文="시간 흐름 보너스:", 泰文="โบนัสความเร็วเวลา:" } },
    };

    /// <summary>体质属性名称（传入中文名，自动按当前语言返回带冒号的标签）。</summary>
    public static string Get多语言体质属性名(string 中文名)
    {
        if (string.IsNullOrEmpty(中文名)) return "";
        var key = 中文名.TrimEnd('：', ':');
        return 体质属性名多语言Dic.TryGetValue(key, out var lang) ? 取多语言(lang) : 中文名;
    }

    public static 体质Type Get轮回体质()
    {
        QualityType qualityType = Get轮回体质品质(JingJieConfig.跟脚);
        var list=体质列表Dic[qualityType];
        int random = Random.Range(0, list.Count);
        return list[random];
    }
}
