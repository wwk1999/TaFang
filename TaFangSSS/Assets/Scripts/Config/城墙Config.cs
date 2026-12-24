using System.Collections.Generic;
using Config;

public enum 城墙道具Type
{
    None,
    不动明王阵,
    不周山柱,
    不朽魂晶,
    不死木,
    不灭玄石,
    九曲黄河阵,
    初源露,
    厚土珠,
    不灭岩,
    周天星斗大阵,
    土灵珠,
    地髓晶,
    大道本源,
    天命罗盘,
    天机石,
    天罡石,
    山河阵盘,
    星辰沙,
    星辰铁,
    永恒之火,
    混沌磐石,
    灵兽骨粉,
    灵石尘,
    灵藤蔓,
    玄武石,
    玄黄之气,
    百年桃木,
    蛟龙骨,
    血琥珀,
    轮回印记,
    雷击木,
    鸿蒙灵根,
}

public enum 城墙道具属性Type
{
    None,
    
    涅槃,
    泥沼,
    冰冻,
     
    杀怪回血,
    杀怪增伤,
    无敌,
    伤害减免,
    每段时间护盾,
    
    低血量增伤,
    低血量伤害减免,
    高血量增伤,
    高血量伤害减免,
    每秒回血,
    免疫护盾,
    开局护盾,
}

public class 寻宝城墙道具item
{
    public 城墙道具Type 城墙道具Type;
    public int count;
}
public class 城墙Config
{
    public static int Get当前装备城墙道具等级(城墙道具Type Type)
    {
        foreach (var item in PlayerData.S.当前装备城墙道具Dic)
        {
            if (item.Value == Type)
            {
                return PlayerData.S.城墙道具等级Dic[Type];
            }
        }

        return 0;
    }

    public static int 涅槃次数 => Get涅槃次数();

    public static int Get涅槃次数()
    {
        int level = Get当前装备城墙道具等级(城墙道具属性ToDic[城墙道具属性Type.涅槃]);
        if (level == 0)
        {
            return 0;
        }else if (level < 城墙道具升级List[2])
        {
            return 1;
        }else if (level < 城墙道具升级List[4])
        {
            return 2;
        }
        else
        {
            return 3;
        }
    }
    
    public static int 涅槃无敌时间 => Get涅槃无敌时间();

    public static int Get涅槃无敌时间()
    {
        int level = Get当前装备城墙道具等级(城墙道具属性ToDic[城墙道具属性Type.涅槃]);
        if (level == 0)
        {
            return 0;
        }else if (level < 城墙道具升级List[1])
        {
            return 2;
        }else 
        {
            return 3;
        }
    }
    
    public static int 涅槃血量 => Get涅槃血量();

    public static int Get涅槃血量()
    {
        int level = Get当前装备城墙道具等级(城墙道具属性ToDic[城墙道具属性Type.涅槃]);
        if (level == 0)
        {
            return 0;
        }else if (level < 城墙道具升级List[0])
        {
            return 30;
        }if (level < 城墙道具升级List[3])
        {
            return 50;
        }else 
        {
            return 80;
        }
    }
    
    public static float 泥沼减速距离 => Get泥沼减速距离();

    public static float Get泥沼减速距离()
    {
        int level = Get当前装备城墙道具等级(城墙道具属性ToDic[城墙道具属性Type.泥沼]);
        if (level == 0)
        {
            return -5f;
        }else if (level < 城墙道具升级List[1])
        {
            return -1;
        }if (level < 城墙道具升级List[3])
        {
            return 0;
        }if (level < 城墙道具升级List[4])
        {
            return 1;
        }else 
        {
            return 3;
        }
    }
    
    public static float 泥沼减速效果 => Get泥沼减速效果();

    public static float Get泥沼减速效果()
    {
        int level = Get当前装备城墙道具等级(城墙道具属性ToDic[城墙道具属性Type.泥沼]);
        if (level == 0)
        {
            return 0;
        }else if (level < 城墙道具升级List[0])
        {
            return 30;
        }if (level < 城墙道具升级List[2])
        {
            return 40;
        }else 
        {
            return 50;
        }
    }
    
    public static float 冰冻间隔 => Get冰冻间隔();

    public static float Get冰冻间隔()
    {
        int level = Get当前装备城墙道具等级(城墙道具属性ToDic[城墙道具属性Type.冰冻]);
        if (level == 0)
        {
            return int.MaxValue;
        }else if (level < 城墙道具升级List[1])
        {
            return 10;
        }if (level < 城墙道具升级List[3])
        {
            return 8;
        }else 
        {
            return 6;
        }
    }
    public static float 冰冻时间 => Get冰冻时间();

    public static float Get冰冻时间()
    {
        int level = Get当前装备城墙道具等级(城墙道具属性ToDic[城墙道具属性Type.冰冻]);
        if (level == 0)
        {
            return 0;
        }else if (level < 城墙道具升级List[0])
        {
            return 1f;
        }if (level < 城墙道具升级List[2])
        {
            return 1.3f;
        }if (level < 城墙道具升级List[4])
        {
            return 1.6f;
        }else 
        {
            return 2f;
        }
    }
    
    
    public static float 杀怪回血数值 => Get杀怪回血数值();

    public static float Get杀怪回血数值()
    {
        int level = Get当前装备城墙道具等级(城墙道具属性ToDic[城墙道具属性Type.杀怪回血]);
        if (level == 0)
        {
            return 0;
        }else if (level < 城墙道具升级List[0])
        {
            return 1f;
        }if (level < 城墙道具升级List[1])
        {
            return 1.1f;
        }if (level < 城墙道具升级List[2])
        {
            return 1.25f;
        }if (level < 城墙道具升级List[3])
        {
            return 1.45f;
        }if (level < 城墙道具升级List[4])
        {
            return 1.8f;
        }else 
        {
            return 2.2f;
        }
    }
    
    public static float 杀怪增伤数值 => Get杀怪增伤数值();

    public static float Get杀怪增伤数值()
    {
        int level = Get当前装备城墙道具等级(城墙道具属性ToDic[城墙道具属性Type.杀怪增伤]);
        if (level == 0)
        {
            return 0;
        }else if (level < 城墙道具升级List[0])
        {
            return 0.5f;
        }if (level < 城墙道具升级List[1])
        {
            return 0.55f;
        }if (level < 城墙道具升级List[2])
        {
            return 0.65f;
        }if (level < 城墙道具升级List[3])
        {
            return 0.75f;
        }if (level < 城墙道具升级List[4])
        {
            return 0.9f;
        }else 
        {
            return 1.1f;
        }
    }
    
    public static float 无敌时间 => Get无敌时间();

    public static float Get无敌时间()
    {
        int level = Get当前装备城墙道具等级(城墙道具属性ToDic[城墙道具属性Type.无敌]);
        if (level == 0)
        {
            return 0;
        }else if (level < 城墙道具升级List[1])
        {
            return 1f;
        }if (level < 城墙道具升级List[3])
        {
            return 1.2f;
        }else 
        {
            return 1.5f;
        }
    }
    
    public static float 无敌间隔时间 => Get无敌间隔时间();

    public static float Get无敌间隔时间()
    {
        int level = Get当前装备城墙道具等级(城墙道具属性ToDic[城墙道具属性Type.无敌]);
        if (level == 0)
        {
            return int.MaxValue;
        }else if (level < 城墙道具升级List[0])
        {
            return 10f;
        }if (level < 城墙道具升级List[2])
        {
            return 9f;
        }if (level < 城墙道具升级List[4])
        {
            return 8f;
        }else 
        {
            return 7f;
        }
    }
    
    public static float 伤害减免 => Get伤害减免();

    public static float Get伤害减免()
    {
        int level = Get当前装备城墙道具等级(城墙道具属性ToDic[城墙道具属性Type.伤害减免]);
        if (level == 0)
        {
            return 0;
        }else if (level < 城墙道具升级List[0])
        {
            return 20f;
        }if (level < 城墙道具升级List[1])
        {
            return 22f;
        }if (level < 城墙道具升级List[2])
        {
            return 25f;
        }if (level < 城墙道具升级List[3])
        {
            return 28f;
        }if (level < 城墙道具升级List[4])
        {
            return 33f;
        }else 
        {
            return 40f;
        }
    }
    
    public static float 护盾间隔时间 => Get护盾间隔时间();

    public static float Get护盾间隔时间()
    {
        int level = Get当前装备城墙道具等级(城墙道具属性ToDic[城墙道具属性Type.每段时间护盾]);
        if (level == 0)
        {
            return int.MaxValue;
        }else if (level < 城墙道具升级List[1])
        {
            return 10f;
        }if (level < 城墙道具升级List[3])
        {
            return 8f;
        }else 
        {
            return 6f;
        }
    }
    
    public static float 每段时间护盾值 => Get每段时间护盾值();

    public static float Get每段时间护盾值()
    {
        int level = Get当前装备城墙道具等级(城墙道具属性ToDic[城墙道具属性Type.每段时间护盾]);
        if (level == 0)
        {
            return 0;
        }else if (level < 城墙道具升级List[0])
        {
            return 10f;
        }if (level < 城墙道具升级List[2])
        {
            return 11f;
        }if (level < 城墙道具升级List[4])
        {
            return 12.5f;
        }else 
        {
            return 15f;
        }
    }
    
    public static float 低血量增伤血量值 => Get低血量增伤血量值();

    public static float Get低血量增伤血量值()
    {
        int level = Get当前装备城墙道具等级(城墙道具属性ToDic[城墙道具属性Type.低血量增伤]);
        if (level == 0)
        {
            return 0;
        }else if (level < 城墙道具升级List[0])
        {
            return 30f;
        }if (level < 城墙道具升级List[2])
        {
            return 35f;
        }if (level < 城墙道具升级List[4])
        {
            return 40f;
        }else 
        {
            return 50f;
        }
    }
    
    public static float 低血量增伤值 => Get低血量增伤值();

    public static float Get低血量增伤值()
    {
        int level = Get当前装备城墙道具等级(城墙道具属性ToDic[城墙道具属性Type.低血量增伤]);
        if (level == 0)
        {
            return 0;
        }else if (level < 城墙道具升级List[1])
        {
            return 30f;
        }if (level < 城墙道具升级List[3])
        {
            return 40;
        }else 
        {
            return 50f;
        }
    }
    
    public static float Get低血量伤害减免血量值()
    {
        int level = Get当前装备城墙道具等级(城墙道具属性ToDic[城墙道具属性Type.低血量伤害减免]);
        if (level == 0)
        {
            return 0;
        }else if (level < 城墙道具升级List[0])
        {
            return 30f;
        }if (level < 城墙道具升级List[2])
        {
            return 35f;
        }if (level < 城墙道具升级List[4])
        {
            return 40f;
        }else 
        {
            return 50f;
        }
    }
    
    public static float 低血量伤害减免值 => Get低血量伤害减免值();

    public static float Get低血量伤害减免值()
    {
        int level = Get当前装备城墙道具等级(城墙道具属性ToDic[城墙道具属性Type.低血量伤害减免]);
        if (level == 0)
        {
            return 0;
        }else if (level < 城墙道具升级List[1])
        {
            return 25;
        }if (level < 城墙道具升级List[3])
        {
            return 30;
        }else 
        {
            return 40f;
        }
    }
    
    public static float 高血量伤害减免值 => Get高血量伤害减免值();

    public static float Get高血量伤害减免值()
    {
        int level = Get当前装备城墙道具等级(城墙道具属性ToDic[城墙道具属性Type.高血量伤害减免]);
        if (level == 0)
        {
            return 0;
        }else if (level < 城墙道具升级List[1])
        {
            return 25;
        }if (level < 城墙道具升级List[3])
        {
            return 30;
        }else 
        {
            return 40f;
        }
    }
    
    public static float Get高血量伤害减免血量值()
    {
        int level = Get当前装备城墙道具等级(城墙道具属性ToDic[城墙道具属性Type.高血量伤害减免]);
        if (level == 0)
        {
            return 1000;
        }else if (level < 城墙道具升级List[0])
        {
            return 70f;
        }if (level < 城墙道具升级List[2])
        {
            return 65f;
        }if (level < 城墙道具升级List[4])
        {
            return 60f;
        }else 
        {
            return 50f;
        }
    }
    
    
    public static float 高血量增伤血量值 => Get高血量增伤血量值();

    public static float Get高血量增伤血量值()
    {
        int level = Get当前装备城墙道具等级(城墙道具属性ToDic[城墙道具属性Type.高血量增伤]);
        if (level == 0)
        {
            return 1000;
        }else if (level < 城墙道具升级List[0])
        {
            return 70f;
        }if (level < 城墙道具升级List[2])
        {
            return 65f;
        }if (level < 城墙道具升级List[4])
        {
            return 60f;
        }else 
        {
            return 50f;
        }
    }
    
    public static float 高血量增伤值 => Get高血量增伤值();

    public static float Get高血量增伤值()
    {
        int level = Get当前装备城墙道具等级(城墙道具属性ToDic[城墙道具属性Type.高血量增伤]);
        if (level == 0)
        {
            return 0;
        }else if (level < 城墙道具升级List[1])
        {
            return 30f;
        }if (level < 城墙道具升级List[3])
        {
            return 40;
        }else 
        {
            return 50f;
        }
    }
    
    public static float 每秒回血值 => Get每秒回血值();

    public static float Get每秒回血值()
    {
        int level = Get当前装备城墙道具等级(城墙道具属性ToDic[城墙道具属性Type.每秒回血]);
        if (level == 0)
        {
            return 0;
        }else if (level < 城墙道具升级List[0])
        {
            return 0.5f;
        }if (level < 城墙道具升级List[1])
        {
            return 0.6f;
        }if (level < 城墙道具升级List[2])
        {
            return 0.8f;
        }if (level < 城墙道具升级List[3])
        {
            return 1.1f;
        }if (level < 城墙道具升级List[4])
        {
            return 1.5f;
        }else 
        {
            return 2f;
        }
    }
    
    public static float 免疫护盾间隔时间 => Get免疫护盾间隔时间();

    public static float Get免疫护盾间隔时间()
    {
        int level = Get当前装备城墙道具等级(城墙道具属性ToDic[城墙道具属性Type.免疫护盾]);
        if (level == 0)
        {
            return int.MaxValue;
        }else if (level < 城墙道具升级List[0])
        {
            return 5f;
        }if (level < 城墙道具升级List[1])
        {
            return 4.5f;
        }if (level < 城墙道具升级List[2])
        {
            return 4f;
        }if (level < 城墙道具升级List[3])
        {
            return 3.5f;
        }if (level < 城墙道具升级List[4])
        {
            return 3f;
        }else 
        {
            return 2.5f;
        }
    }
    
    public static float 开局护盾值 => Get开局护盾值();

    public static float Get开局护盾值()
    {
        int level = Get当前装备城墙道具等级(城墙道具属性ToDic[城墙道具属性Type.开局护盾]);
        if (level == 0)
        {
            return 0;
        }else if (level < 城墙道具升级List[0])
        {
            return 30f;
        }if (level < 城墙道具升级List[1])
        {
            return 35f;
        }if (level < 城墙道具升级List[2])
        {
            return 40f;
        }if (level < 城墙道具升级List[3])
        {
            return 50f;
        }if (level < 城墙道具升级List[4])
        {
            return 60f;
        }else 
        {
            return 80f;
        }
    }
    private static readonly Dictionary<城墙道具Type, 语言Key> 城墙道具介绍多语言原文 = new Dictionary<城墙道具Type, 语言Key>()
    {
        { 城墙道具Type.None, new 语言Key(){ 简体中文="无", 繁体中文="無", 英文="None", 日文="なし", 韩文="없음", 泰文="ไม่มี" } },
        { 城墙道具Type.不动明王阵, new 语言Key(){ 简体中文="佛门无上护法大阵，金光普照十方世界，万邪不侵，固若金汤，稳如泰山，巍然不动。", 繁体中文="佛門無上護法大陣，金光普照十方世界，萬邪不侵，固若金湯，穩如泰山，巍然不動。", 英文="The supreme Buddhist guardian formation. Golden light shines upon the ten directions, repelling all evil. Impregnable and unshakable as Mount Tai, it stands firm and immovable.", 日文="仏門無上の護法大陣。金色の光が十方世界を遍く照らし、あらゆる邪気を寄せ付けない。金城湯池のごとく堅固で、泰山のように揺るがず、巍然として動かない。", 韩文="불교의 최상위 호법 대진. 금빛 광명이 시방 세계를 두루 비추어 모든 사악함을 물리친다. 금성탕지처럼 견고하고 태산처럼 흔들림 없이 우뚝 서서 꿈쩍하지 않는다.", 泰文="ค่ายคุ้มครองอันสูงสุดของพุทธศาสนา แสงทองส่องทั่วสิบทิศ ป้องกันความชั่วร้ายทั้งปวง มั่นคงดุจปราการทองคำ หนักแน่นดั่งภูเขาไท่ซาน ตั้งตระหง่านไม่ขยับเขยื้อน" } },
        { 城墙道具Type.不周山柱, new 语言Key(){ 简体中文="上古擎天之柱的远古残骸，坚不可摧，力可撑起一方天地之重，镇压万古，无人可撼。", 繁体中文="上古擎天之柱的遠古殘骸，堅不可摧，力可撐起一方天地之重，鎮壓萬古，無人可撼。", 英文="Ancient remains of the primordial sky-supporting pillar. Indestructible and powerful enough to bear the weight of heaven and earth, it has suppressed the ages and cannot be shaken by anyone.", 日文="古の天を支えた柱の太古の残骸。堅牢無比で、一方の天地の重みをも支える力を持つ。万古を鎮め、誰にも揺るがせない。", 韩文="태고에 하늘을 떠받치던 기둥의 태고 유해. 어떤 것으로도 부술 수 없으며, 한쪽 천지의 무게를 떠받칠 힘이 있다. 만고를 진압하며 그 누구도 흔들 수 없다.", 泰文="ซากโบราณของเสาที่เคยค้ำฟ้าในยุคดึกดำบรรพ์ แข็งแกร่งไม่อาจทำลาย มีพลังรองรับน้ำหนักของฟ้าดินได้ ปราบปรามมาตลอดกาล ไม่มีผู้ใดขยับเขยื้อนได้" } },
        { 城墙道具Type.不朽魂晶, new 语言Key(){ 简体中文="蕴含上古大能不朽意志的传奇结晶，纵使身死道消，英魂亦不灭，永世长存，万古流芳。", 繁体中文="蘊含上古大能不朽意志的傳奇結晶，縱使身死道消，英魂亦不滅，永世長存，萬古流芳。", 英文="A legendary crystal imbued with the undying will of an ancient mighty being. Though the body perishes and the Dao fades, the heroic soul endures forever, immortal through the ages.", 日文="上古の大能の不朽の意志を秘めた伝説の結晶。たとえ身が滅び道が消えても、英魂は滅びず、永世に存在し、その名は万古に残る。", 韩文="태고의 대능자가 지닌 불후의 의지를 품은 전설의 결정. 몸이 죽고 도가 사라져도 영혼은 꺼지지 않고 영원히 존재하며, 그 이름은 만고에 길이 남는다.", 泰文="ผลึกในตำนานที่อัดแน่นด้วยเจตจำนงอมตะของผู้ยิ่งใหญ่ในยุคโบราณ แม้ร่างสิ้นและวิถีดับไป วิญญาณวีรชนก็ไม่มีวันดับสูญ ดำรงอยู่ชั่วนิรันดร์และขจรขจายตลอดกาล" } },
        { 城墙道具Type.不死木, new 语言Key(){ 简体中文="枯而不朽的太古神木，蕴藏不死真意，死而复生，生生不息，轮回不止，永恒不灭。", 繁体中文="枯而不朽的太古神木，蘊藏不死真意，死而復生，生生不息，輪迴不止，永恆不滅。", 英文="A primordial sacred tree that remains undecaying even in death. Imbued with the true meaning of immortality, it dies and revives endlessly, living through ceaseless reincarnation, eternal and indestructible.", 日文="枯れても朽ちない太古の神木。不死の真意を秘め、死しては蘇り、生生流転を繰り返す。輪廻は止まらず、永遠に不滅である。", 韩文="말라도 썩지 않는 태고의 신목. 불사의 진의를 품고 있어 죽었다가 다시 살아나며 생생 불식한다. 윤회가 끊이지 않고 영원히 불멸한다.", 泰文="ไม้ศักดิ์สิทธิ์ยุคดึกดำบรรพ์ที่แห้งตายแต่ไม่เน่าผุ อัดแน่นด้วยสารัตถ์แห่งความเป็นอมตะ ตายแล้วฟื้นใหม่ งอกงามไม่รู้สิ้น เวียนว่ายตายเกิดไม่หยุดยั้ง คงอยู่นิรันดร์" } },
        { 城墙道具Type.不灭玄石, new 语言Key(){ 简体中文="历经万劫雷火反复淬炼而不灭，亘古永存，坚硬至极，万法不可破，诸邪不可侵。", 繁体中文="歷經萬劫雷火反覆淬鍊而不滅，亙古永存，堅硬至極，萬法不可破，諸邪不可侵。", 英文="Tempered repeatedly by the lightning and fire of countless tribulations without ever being destroyed. Existing since time immemorial and supremely hard, it cannot be broken by any art or invaded by any evil.", 日文="万劫の雷火に幾度も鍛えられても滅びず、亘古より永く存在する。堅さは極みに達し、いかなる法でも破れず、あらゆる邪気も侵せない。", 韩文="만겁의 뇌화로 거듭 단련받아도 멸하지 않고, 태고부터 영원히 존재해 왔다. 극도로 단단하여 어떤 법으로도 깨뜨릴 수 없고, 어떤 사악한 것도 침범할 수 없다.", 泰文="ผ่านการหล่อหลอมซ้ำแล้วซ้ำเล่าด้วยสายฟ้าและไฟแห่งหมื่นภัยพิบัติแต่ไม่สูญสลาย ดำรงอยู่ตั้งแต่โบราณกาล แข็งที่สุด ไม่มีวิชาใดทำลายและไม่มีความชั่วร้ายใดรุกรานได้" } },
        { 城墙道具Type.九曲黄河阵, new 语言Key(){ 简体中文="暗合天地杀机的九曲大阵，蜿蜒十八弯，困敌于无形之中，杀机四伏，入者必陷其中。", 繁体中文="暗合天地殺機的九曲大陣，蜿蜒十八彎，困敵於無形之中，殺機四伏，入者必陷其中。", 英文="A nine-bend formation attuned to the killing intent of heaven and earth. Its paths wind through eighteen bends, trapping foes unseen amid danger at every turn; all who enter are doomed to be ensnared.", 日文="天地の殺機に暗合する九曲の大陣。十八もの曲がりを描き、敵を無形のうちに閉じ込める。殺機が随所に潜み、入った者は必ず陥る。", 韩文="천지의 살기와 맞닿은 구곡 대진. 구불구불한 길이 열여덟 번 꺾여 적을 보이지 않는 가운데 가둔다. 살기가 곳곳에 도사리고 있어 들어온 자는 반드시 빠져든다.", 泰文="ค่ายเก้าโค้งที่สอดคล้องกับเจตนาสังหารของฟ้าดิน ทางคดเคี้ยวสิบแปดโค้งดักข้าศึกโดยไม่ให้รู้ตัว อันตรายซุ่มอยู่ทุกหนแห่ง ผู้ใดเข้าไปย่อมติดกับ" } },
        { 城墙道具Type.初源露, new 语言Key(){ 简体中文="天地初开时混沌中凝聚的第一滴灵露，蕴藏万物本源生机，一滴可润苍生，复苏天地万物。", 繁体中文="天地初開時混沌中凝聚的第一滴靈露，蘊藏萬物本源生機，一滴可潤蒼生，復甦天地萬物。", 英文="The first spiritual dewdrop condensed from chaos when heaven and earth were created. Imbued with the origin of all life, a single drop can nourish all beings and revive everything in the world.", 日文="天地開闢の時、混沌から凝結した最初の霊露。万物の根源となる生機を秘め、一滴で蒼生を潤し、天地の万物を蘇らせる。", 韩文="천지가 처음 열릴 때 혼돈 속에서 응결된 최초의 영로. 만물의 근원인 생기를 품고 있어 한 방울로 창생을 적시고 천지 만물을 소생시킬 수 있다.", 泰文="หยดน้ำค้างวิญญาณหยดแรกที่ควบแน่นจากความว่างเปล่าเมื่อกำเนิดฟ้าดิน บรรจุชีวิตต้นกำเนิดของสรรพสิ่ง เพียงหยดเดียวชโลมสรรพชีวิตและฟื้นฟูทุกสิ่งในฟ้าดิน" } },
        { 城墙道具Type.厚土珠, new 语言Key(){ 简体中文="大地之精所化的无上灵珠，厚德载物，可承万钧冲击之力，稳若大地，不可动摇分毫。", 繁体中文="大地之精所化的無上靈珠，厚德載物，可承萬鈞衝擊之力，穩若大地，不可動搖分毫。", 英文="A supreme spirit pearl formed from the essence of the earth. Bearing all things with boundless virtue, it can withstand impacts of immense force. As steady as the earth itself, it cannot be moved in the slightest.", 日文="大地の精が化した無上の霊珠。厚徳をもって万物を載せ、万鈞の衝撃をも受け止める。大地のごとく揺るぎなく、寸分たりとも動かない。", 韩文="대지의 정수가 화한 최상급 영주. 후덕한 품성으로 만물을 품고 만균의 충격도 견뎌 낸다. 대지처럼 굳건하여 조금도 흔들리지 않는다.", 泰文="ไข่มุกวิญญาณสูงสุดที่ก่อจากสาระของแผ่นดิน เปี่ยมคุณธรรมอันใหญ่หลวงและรองรับสรรพสิ่ง ทนแรงกระแทกมหาศาลได้ มั่นคงดั่งพื้นปฐพี ไม่ขยับแม้เพียงน้อย" } },
        { 城墙道具Type.不灭岩, new 语言Key(){ 简体中文="历经九重天雷地火反复淬炼而不碎，世间至坚，万古不灭，无可摧之，永世长存不朽。", 繁体中文="歷經九重天雷地火反覆淬鍊而不碎，世間至堅，萬古不滅，無可摧之，永世長存不朽。", 英文="Tempered repeatedly by ninefold heavenly lightning and terrestrial fire without shattering. The hardest substance in the world, it endures through the ages, cannot be destroyed, and will exist immortally forever.", 日文="九重の天雷と地火に幾度も鍛えられても砕けない、世で最も堅い岩。万古不滅で何者にも砕けず、永世にわたり朽ちることなく存在する。", 韩文="구중천뢰와 지화로 거듭 단련되어도 깨지지 않는 세상에서 가장 단단한 바위. 만고불멸하며 그 무엇도 부술 수 없고, 영원토록 존재하며 썩지 않는다.", 泰文="หินที่ผ่านสายฟ้าสวรรค์เก้าชั้นและไฟใต้พิภพหล่อหลอมซ้ำแล้วซ้ำเล่าแต่ไม่แตกสลาย แข็งที่สุดในโลก คงอยู่ชั่วกาล ไม่มีสิ่งใดทำลายได้ และเป็นอมตะตลอดนิรันดร์" } },
        { 城墙道具Type.周天星斗大阵, new 语言Key(){ 简体中文="引周天三百六十五颗星辰之力，化漫天星斗为不灭守护屏障，笼罩八荒，镇压十方邪祟。", 繁体中文="引周天三百六十五顆星辰之力，化漫天星斗為不滅守護屏障，籠罩八荒，鎮壓十方邪祟。", 英文="Drawing on the power of the 365 stars of the heavens, it turns the starry sky into an indestructible protective barrier that shrouds the eight wildernesses and suppresses evil in all ten directions.", 日文="周天の三百六十五の星辰の力を引き、満天の星斗を不滅の守護結界へと変える。八荒を覆い、十方の邪祟を鎮圧する。", 韩文="주천의 365개 별에서 힘을 끌어와 하늘 가득한 성두를 불멸의 수호 장벽으로 바꾼다. 팔황을 뒤덮고 시방의 사악한 존재들을 진압한다.", 泰文="ดึงพลังจากดวงดาว 365 ดวงทั่วฟ้า เปลี่ยนหมู่ดาวให้เป็นม่านปกป้องอมตะ ปกคลุมแปดทิศและปราบความชั่วร้ายทั้งสิบทิศ" } },
        { 城墙道具Type.土灵珠, new 语言Key(){ 简体中文="土元之力高度凝聚的先天灵珠，与大地深层共鸣，防御固若金汤，不可破，稳如泰山磐石。", 繁体中文="土元之力高度凝聚的先天靈珠，與大地深層共鳴，防禦固若金湯，不可破，穩如泰山磐石。", 英文="An innate spirit pearl formed from highly condensed earth energy. Resonating with the depths of the earth, its defense is impregnable, unbreakable, and as steady as Mount Tai.", 日文="土元の力を高密度に凝縮した先天の霊珠。大地の深層と共鳴し、防御は金城湯池のごとく堅固で破れず、泰山や盤石のように揺るがない。", 韩文="토원의 힘이 고도로 응집된 선천 영주. 대지 깊은 곳과 공명하여 방어가 금성탕지처럼 견고하고 깨뜨릴 수 없으며, 태산이나 반석처럼 흔들리지 않는다.", 泰文="ไข่มุกวิญญาณกำเนิดแต่แรกที่เกิดจากพลังธาตุดินควบแน่นหนาแน่น สั่นพ้องกับแผ่นดินเบื้องลึก ป้องกันมั่นคงดุจปราการทองคำ ทำลายไม่ได้ และหนักแน่นดั่งภูเขาไท่ซาน" } },
        { 城墙道具Type.地髓晶, new 语言Key(){ 简体中文="大地深处精华凝结的万年晶石，蕴藏浑厚磅礴地脉之力，取之不尽用之不竭，源源不绝。", 繁体中文="大地深處精華凝結的萬年晶石，蘊藏渾厚磅礴地脈之力，取之不盡用之不竭，源源不絕。", 英文="A ten-thousand-year crystal condensed from the essence deep within the earth. It contains vast, mighty leyline power that is inexhaustible and flows without end.", 日文="大地の深奥の精華が凝結した万年の晶石。重厚で膨大な地脈の力を秘め、取っても使っても尽きず、絶えることなく供給される。", 韩文="대지 깊은 곳의 정화가 응결된 만년 정석. 웅후하고 방대한 지맥의 힘을 품고 있어 아무리 써도 마르지 않고 끊임없이 솟아난다.", 泰文="ผลึกหมื่นปีที่ควบแน่นจากสาระสำคัญในแก่นแผ่นดิน อัดแน่นด้วยพลังสายเลือดแผ่นดินอันลึกซึ้งมหาศาล ใช้ไม่มีวันหมดและไหลมาไม่ขาดสาย" } },
        { 城墙道具Type.大道本源, new 语言Key(){ 简体中文="万物运行之始，天地法则之源，一缕气息可定天地乾坤，演化无穷造化，玄妙不可言说。", 繁体中文="萬物運行之始，天地法則之源，一縷氣息可定天地乾坤，演化無窮造化，玄妙不可言說。", 英文="The beginning of all motion and the source of the laws of heaven and earth. A single wisp of its aura can stabilize the cosmos and evolve boundless creation, its mysteries beyond words.", 日文="万物の運行の始まりにして、天地法則の源。その気の一筋で天地乾坤を定め、無窮の造化を演じる。その玄妙さは言葉では表せない。", 韩文="만물 운행의 시작이자 천지 법칙의 근원. 기운 한 줄기만으로도 천지건곤을 안정시키고 무궁한 조화를 연출할 수 있으며, 그 현묘함은 말로 다 표현할 수 없다.", 泰文="จุดเริ่มต้นของการเคลื่อนไหวของสรรพสิ่งและต้นกำเนิดแห่งกฎฟ้าดิน เพียงกระแสพลังเส้นเดียวก็ทำให้ฟ้าดินมั่นคงและก่อกำเนิดสร้างสรรค์ไม่สิ้นสุด ลี้ลับเกินจะบรรยาย" } },
        { 城墙道具Type.天命罗盘, new 语言Key(){ 简体中文="掌天命定吉凶祸福，可于绝境之中逆转一线天机，夺天地之造化生机，逆天改命扭转乾坤。", 繁体中文="掌天命定吉凶禍福，可於絕境之中逆轉一線天機，奪天地之造化生機，逆天改命扭轉乾坤。", 英文="It governs destiny and determines fortune and misfortune. In desperate straits, it can reverse a slim thread of heavenly fate, seize creation and vitality from heaven and earth, defy destiny, and turn the cosmos around.", 日文="天命を掌り、吉凶禍福を定める羅盤。絶境において一筋の天機を逆転させ、天地の造化と生機を奪い、運命に逆らって命を改め、乾坤を覆す。", 韩文="천명을 쥐고 길흉화복을 정하는 나반. 절망적인 상황에서 한줄기 천기를 뒤바꾸고, 천지의 조화와 생기를 취해 하늘을 거스르고 운명을 바꾸며 건곤을 뒤집는다.", 泰文="เข็มทิศที่ควบคุมโชคชะตาและกำหนดลางดีร้าย สามารถพลิกเส้นทางสวรรค์อันริบหรี่ในยามจนตรอก ช่วงชิงพลังก่อกำเนิดและชีวิตจากฟ้าดิน ต่อต้านและเปลี่ยนโชคชะตา พลิกฟ้าดิน" } },
        { 城墙道具Type.天机石, new 语言Key(){ 简体中文="蕴含命运大道之力的远古异石，可窥探未来一线渺茫天机，料敌于先机，未卜先知洞察一切。", 繁体中文="蘊含命運大道之力的遠古異石，可窺探未來一線渺茫天機，料敵於先機，未卜先知洞察一切。", 英文="An ancient wondrous stone imbued with the power of the Dao of Fate. It can glimpse a faint thread of future heavenly secrets, anticipate the enemy, foresee the unknown, and perceive all things.", 日文="運命の大道の力を秘めた太古の奇石。未来の儚い一筋の天機を垣間見て、敵の先手を読み、未起の事を知り、あらゆるものを洞察できる。", 韩文="운명의 대도를 품은 태고의 기이한 돌. 미래에 숨은 희미한 천기를 엿보고 적의 다음 수를 예측하며, 일어나지 않은 일을 미리 알고 모든 것을 꿰뚫어 볼 수 있다.", 泰文="ศิลามหัศจรรย์โบราณที่อัดแน่นด้วยพลังแห่งวิถีโชคชะตา มองเห็นร่องรอยอันเลือนรางของความลับสวรรค์ในอนาคต รู้แผนข้าศึกก่อนกาล ทำนายสิ่งที่ยังไม่เกิด และเข้าใจทุกสิ่ง" } },
        { 城墙道具Type.天罡石, new 语言Key(){ 简体中文="三十六天罡星力凝结的无上神石，护体神光照耀十方，万法不侵，邪魔退避，诸恶莫敢近之。", 繁体中文="三十六天罡星力凝結的無上神石，護體神光照耀十方，萬法不侵，邪魔退避，諸惡莫敢近之。", 英文="A supreme divine stone condensed from the power of the thirty-six Tiangang stars. Its protective divine light shines in all ten directions, immune to all arts; demons retreat and no evil dares approach.", 日文="三十六天罡星の力が凝結した無上の神石。護身の神光が十方を照らし、あらゆる法を寄せ付けず、邪魔は退散し、諸悪も近づこうとしない。", 韩文="삼십육천강성의 힘이 응결된 최상의 신석. 호신 신광이 시방을 비추어 어떤 법도 침범하지 못하며, 사악한 마물은 물러나고 모든 악은 감히 접근하지 못한다.", 泰文="ศิลาเทพสูงสุดที่ควบแน่นจากพลังดาวเทียนกังทั้งสามสิบหก แสงเทพพิทักษ์ส่องทั่วสิบทิศ ป้องกันทุกวิชา อสูรชั่วร้ายต้องล่าถอย และความชั่วทั้งปวงไม่กล้าเข้าใกล้" } },
        { 城墙道具Type.山河阵盘, new 语言Key(){ 简体中文="以山河为阵基天地为阵盘，可困锁镇压一方虚空世界，令万物不得出，鬼神亦难逃此阵。", 繁体中文="以山河為陣基天地為陣盤，可困鎖鎮壓一方虛空世界，令萬物不得出，鬼神亦難逃此陣。", 英文="With mountains and rivers as its foundation and heaven and earth as its formation disk, it can imprison and suppress an entire region of space. Nothing can escape, and even ghosts and gods cannot flee this formation.", 日文="山河を陣の基盤、天地を陣盤として、一方の虚空世界を封鎖・鎮圧する。万物はそこから出られず、鬼神もこの陣から逃れられない。", 韩文="산하를 진의 기반으로, 천지를 진반으로 삼아 한쪽 허공 세계를 가두고 진압한다. 만물이 빠져나오지 못하고 귀신도 이 진에서 벗어나지 못한다.", 泰文="ใช้ภูเขาและสายน้ำเป็นรากฐานค่าย และฟ้าดินเป็นแผ่นค่าย กักขังและปราบปรามโลกแห่งช่องว่างทั้งผืน สรรพสิ่งหนีไม่พ้น แม้แต่ภูตและเทพก็หนีค่ายนี้ไม่ได้" } },
        { 城墙道具Type.星辰沙, new 语言Key(){ 简体中文="九天星河碎裂后的远古沙砾，聚散无常，却可筑不灭之壁，御万般攻击，守护一方安宁净土。", 繁体中文="九天星河碎裂後的遠古沙礫，聚散無常，卻可築不滅之壁，禦萬般攻擊，守護一方安寧淨土。", 英文="Ancient grains of sand from the shattered galaxy of the nine heavens. Though they scatter and gather unpredictably, they can form an indestructible wall that withstands all attacks and protects a peaceful sanctuary.", 日文="九天の星河が砕けて生まれた太古の砂礫。集まり散じる定めはないが、不滅の壁を築き、あらゆる攻撃を防ぎ、一方の安寧なる浄土を守れる。", 韩文="구천의 은하수가 깨져 생긴 태고의 모래알. 흩어지고 모이기를 오가지만 불멸의 벽을 쌓아 온갖 공격을 막고 한쪽 평화로운 정토를 지킬 수 있다.", 泰文="เม็ดทรายโบราณจากทางช้างเผือกเก้าชั้นฟ้าที่แตกสลาย แม้จะรวมและกระจายไม่แน่นอน แต่สร้างกำแพงอมตะต้านทุกการโจมตีและปกป้องดินแดนสงบสุขได้" } },
        { 城墙道具Type.星辰铁, new 语言Key(){ 简体中文="星辰核心历经万载淬炼的玄铁，坚逾金刚，凡间神兵不可伤其分毫，至坚至硬无物可断。", 繁体中文="星辰核心歷經萬載淬鍊的玄鐵，堅逾金剛，凡間神兵不可傷其分毫，至堅至硬無物可斷。", 英文="Mystic iron tempered for ten thousand years within a star's core, harder than diamond. No mortal divine weapon can harm it in the slightest; supremely hard, nothing can sever it.", 日文="星辰の核で万載にわたって鍛えられた玄鉄。金剛より堅く、凡界の神兵でも毛ほども傷つけられない。至堅至硬にして、断てぬものはない。", 韩文="별의 핵에서 만 년 동안 단련된 현철. 금강보다 단단하여 인간계의 신병으로도 조금도 상처 낼 수 없다. 가장 단단하고 견고하여 끊을 수 있는 것이 없다.", 泰文="เหล็กลึกลับที่หล่อหลอมในแกนดาวนานหมื่นปี แข็งกว่าเพชร อาวุธเทพในโลกมนุษย์ทำร้ายไม่ได้แม้แต่น้อย แข็งแกร่งที่สุดและไม่มีสิ่งใดตัดขาดได้" } },
        { 城墙道具Type.永恒之火, new 语言Key(){ 简体中文="混沌中诞生的天地不灭神火，生生不息，永恒不灭，可焚尽一切邪祟污秽，净化世间万恶。", 繁体中文="混沌中誕生的天地不滅神火，生生不息，永恆不滅，可焚盡一切邪祟污穢，淨化世間萬惡。", 英文="An indestructible divine flame born from chaos, endlessly regenerating and eternally burning. It can incinerate all evil and filth, purifying every wickedness in the world.", 日文="混沌から生まれた天地不滅の神火。燃え盛って絶えず、永遠に不滅。あらゆる邪祟と汚穢を焼き尽くし、世の万悪を浄化できる。", 韩文="혼돈에서 태어난 천지불멸의 신화. 끊임없이 타오르며 영원히 꺼지지 않는다. 모든 사악하고 더러운 것을 태워 없애고 세상의 모든 악을 정화할 수 있다.", 泰文="ไฟเทพอมตะที่กำเนิดจากความว่างเปล่า ลุกโชนไม่รู้สิ้นและไม่มีวันดับ สามารถเผาความชั่วร้ายและสิ่งสกปรกทั้งปวงให้สิ้น และชำระความชั่วทุกอย่างในโลก" } },
        { 城墙道具Type.混沌磐石, new 语言Key(){ 简体中文="天地未开时混沌中诞生的远古之石，万法不破，亘古长存，永世不朽，乃万物之根基所在。", 繁体中文="天地未開時混沌中誕生的遠古之石，萬法不破，亙古長存，永世不朽，乃萬物之根基所在。", 英文="An ancient stone born from chaos before heaven and earth were formed. Unbreakable by any art, it has existed since time immemorial, forever immortal, and is the foundation of all things.", 日文="天地がまだ開けぬ時、混沌から生まれた太古の石。いかなる法でも破れず、亘古より存続し、永世に朽ちない。万物の根幹なり。", 韩文="천지가 열리기 전 혼돈에서 태어난 태고의 돌. 어떤 법으로도 깨뜨릴 수 없고 태고부터 존재하며 영원히 썩지 않는다. 만물의 근간이 되는 존재다.", 泰文="ศิลาโบราณที่กำเนิดจากความว่างเปล่าก่อนฟ้าดินเกิด ไม่มีวิชาใดทำลายได้ ดำรงอยู่ยั่งยืนและไม่เน่าสลายตลอดกาล เป็นรากฐานของสรรพสิ่ง" } },
        { 城墙道具Type.灵兽骨粉, new 语言Key(){ 简体中文="上古异兽灵骨精心研磨而成，蕴含兽魂怨力，可守护一方安宁，震慑万妖，诸邪莫敢侵犯。", 繁体中文="上古異獸靈骨精心研磨而成，蘊含獸魂怨力，可守護一方安寧，震懾萬妖，諸邪莫敢侵犯。", 英文="Finely ground from the spiritual bones of ancient exotic beasts. Imbued with the resentment of beast souls, it can guard a peaceful realm, deter all demons, and keep every evil from trespassing.", 日文="上古の異獣の霊骨を丹念に研いで作った骨粉。獣魂の怨力を秘め、一方の安寧を守り、万妖を畏れさせ、あらゆる邪気の侵犯を防ぐ。", 韩文="태고 이수의 영골을 정성껏 갈아 만든 골분. 짐승 혼령의 원한이 깃들어 한쪽의 평안을 지키고 만요를 위압하며, 어떤 사악한 것도 감히 침범하지 못하게 한다.", 泰文="บดอย่างประณีตจากกระดูกวิญญาณของสัตว์ประหลาดโบราณ อัดแน่นด้วยพลังแค้นของวิญญาณอสูร ปกป้องความสงบของดินแดน ข่มขวัญปีศาจนับหมื่น และไม่ให้ความชั่วร้ายรุกราน" } },
        { 城墙道具Type.灵石尘, new 语言Key(){ 简体中文="极品灵石风化后的细微碎末，虽微末却蕴含精纯灵气，聚沙成塔积少成多，可滋养万物生灵。", 繁体中文="極品靈石風化後的細微碎末，雖微末卻蘊含精純靈氣，聚沙成塔積少成多，可滋養萬物生靈。", 英文="Fine dust weathered from supreme spirit stones. Though tiny, it contains pure spiritual energy. Many grains make a tower, little by little accumulating enough to nourish all living beings.", 日文="極品の霊石が風化した微細な粉末。わずかでも精純な霊気を秘め、砂を集めて塔となし、少しずつ積み重なり、万物の生霊を養える。", 韩文="극품 영석이 풍화되어 생긴 미세한 가루. 보잘것없어 보여도 정순한 영기를 품고 있다. 모래가 모여 탑을 이루듯 조금씩 쌓여 만물 생령을 자양할 수 있다.", 泰文="ฝุ่นละเอียดจากหินวิญญาณชั้นยอดที่ผุกร่อน แม้เล็กน้อยแต่เต็มด้วยพลังวิญญาณบริสุทธิ์ เม็ดทรายรวมกันเป็นหอคอย สะสมทีละน้อยจนสามารถหล่อเลี้ยงสรรพชีวิตได้" } },
        { 城墙道具Type.灵藤蔓, new 语言Key(){ 简体中文="上古灵藤的坚韧藤蔓，柔韧不屈，可缠绕束缚万千敌，令其寸步难行，插翅亦难逃脱束缚。", 繁体中文="上古靈藤的堅韌藤蔓，柔韌不屈，可纏繞束縛萬千敵，令其寸步難行，插翅亦難逃脫束縛。", 英文="Tough vines from an ancient spirit vine, supple and unyielding. They can entangle and bind countless foes, leaving them unable to move and unable to escape even with wings.", 日文="上古の霊藤の強靭な蔓。柔軟にして屈せず、無数の敵を絡めて束縛し、一歩も動けなくする。翼があっても、その束縛から逃れるのは難しい。", 韩文="태고 영등의 질긴 덩굴. 유연하면서도 꺾이지 않으며 수많은 적을 휘감아 묶어 한 걸음도 움직이지 못하게 한다. 날개가 있어도 속박에서 벗어나기 어렵다.", 泰文="เถาวัลย์แข็งแรงจากเถาวัลย์วิญญาณโบราณ เหนียวและไม่ยอมแพ้ รัดมัดข้าศึกนับไม่ถ้วนจนก้าวไม่ได้ แม้มีปีกก็หนีพันธนาการไม่พ้น" } },
        { 城墙道具Type.玄武石, new 语言Key(){ 简体中文="玄武神龟的远古背甲所化，天下至坚之物，可御万般攻击，稳如磐石，万古不动不可摧。", 繁体中文="玄武神龜的遠古背甲所化，天下至堅之物，可禦萬般攻擊，穩如磐石，萬古不動不可摧。", 英文="Formed from the ancient carapace of the Black Tortoise, the hardest substance under heaven. It withstands all attacks, stands firm as bedrock, and remains immovable and indestructible through the ages.", 日文="玄武神亀の太古の背甲が化した、天下で最も堅い物。あらゆる攻撃を防ぎ、盤石のごとく揺るがず、万古を通じて動かず、破壊できない。", 韩文="현무 신거북의 태고 등갑이 화한 천하에서 가장 단단한 물질. 온갖 공격을 막아 낼 수 있고 반석처럼 굳건하며, 만고를 거쳐도 꿈쩍하지 않고 파괴되지 않는다.", 泰文="ก่อจากเปลือกหลังโบราณของเต่าเทพเสวียนอู่ เป็นสิ่งที่แข็งที่สุดใต้ฟ้า ต้านทุกการโจมตี มั่นคงดั่งศิลา ไม่ขยับและไม่ถูกทำลายตลอดกาล" } },
        { 城墙道具Type.玄黄之气, new 语言Key(){ 简体中文="开天辟地时的玄黄母气，可演化万物，乃天地之根基，万物之始源，玄妙无穷造化无尽。", 繁体中文="開天闢地時的玄黃母氣，可演化萬物，乃天地之根基，萬物之始源，玄妙無窮造化無盡。", 英文="The primordial Mystic Yellow Qi from the creation of heaven and earth. It can evolve all things and is the foundation of the cosmos and the origin of all existence, endlessly mysterious and boundlessly creative.", 日文="開天闢地の時の玄黄の母気。万物を化育し、天地の根幹、万物の始源である。玄妙無窮にして造化無尽。", 韩文="개천벽지 때의 현황 모기. 만물을 연출할 수 있으며 천지의 근간이자 만물의 시작이다. 현묘함이 무궁하고 조화가 무진하다.", 泰文="ปราณมารดรเหวียนหวงจากยามสร้างฟ้าดิน ก่อกำเนิดสรรพสิ่ง เป็นรากฐานของฟ้าดินและจุดเริ่มต้นของทุกสิ่ง ลี้ลับไม่รู้จบและสร้างสรรค์ไม่สิ้นสุด" } },
        { 城墙道具Type.百年桃木, new 语言Key(){ 简体中文="历经百年风雨的桃木，可驱邪避煞，镇守一方平安，邪祟莫敢近之，乃辟邪安宅之良材。", 繁体中文="歷經百年風雨的桃木，可驅邪避煞，鎮守一方平安，邪祟莫敢近之，乃辟邪安宅之良材。", 英文="Peachwood that has weathered a century of wind and rain. It wards off evil and misfortune, guarding peace in its domain. No evil dares approach, making it a fine material for protecting homes.", 日文="百年の風雨を経た桃木。邪気を祓い災いを避け、一方の平安を鎮守する。邪祟は近づくこともできず、邪気祓いと家の守護に適した良材である。", 韩文="백 년의 비바람을 견뎌 낸 복숭아나무. 사악한 기운과 액을 쫓고 한쪽의 평안을 지킨다. 사악한 존재가 감히 접근하지 못하며, 액을 쫓고 집을 지키는 좋은 재료다.", 泰文="ไม้ท้อที่ผ่านลมฝนมาร้อยปี ขับไล่ความชั่วร้ายและภัย ปกป้องความสงบของดินแดน สิ่งชั่วร้ายไม่กล้าเข้าใกล้ เป็นวัสดุชั้นดีสำหรับป้องกันภูตผีและคุ้มครองบ้านเรือน" } },
        { 城墙道具Type.蛟龙骨, new 语言Key(){ 简体中文="千年蛟龙褪下的远古遗骨，蕴含龙威，百兽见之莫不震慑，俯首称臣，尽显万兽之王威严。", 繁体中文="千年蛟龍褪下的遠古遺骨，蘊含龍威，百獸見之莫不震懾，俯首稱臣，盡顯萬獸之王威嚴。", 英文="Ancient remains shed by a millennium-old flood dragon, imbued with draconic majesty. All beasts tremble at its sight and bow in submission, displaying the might of the king of beasts.", 日文="千年の蛟龍が脱いだ太古の遺骨。龍の威光を秘め、百獣はこれを見て震え伏し、頭を垂れて臣従する。万獣の王の威厳を余すところなく示す。", 韩文="천년 교룡이 남긴 태고의 유골. 용의 위엄을 품고 있어 모든 짐승이 보면 두려워 떨고 머리를 조아려 복종하며, 만수의 왕다운 위엄을 드러낸다.", 泰文="โครงกระดูกโบราณที่มังกรเจียวอายุพันปีทิ้งไว้ อัดแน่นด้วยบารมีมังกร สัตว์ทั้งปวงพบเห็นแล้วหวาดกลัว ก้มศีรษะยอมจำนน แสดงพลังอำนาจของราชาแห่งสัตว์ทั้งมวล" } },
        { 城墙道具Type.血琥珀, new 语言Key(){ 简体中文="上古神兽精血滴落石化而成，历经万载方成此至宝，蕴藏神兽血脉之力，珍贵稀有举世罕见。", 繁体中文="上古神獸精血滴落石化而成，歷經萬載方成此至寶，蘊藏神獸血脈之力，珍貴稀有舉世罕見。", 英文="Formed when the essence blood of an ancient divine beast fell and fossilized, taking ten thousand years to become this treasure. Imbued with the power of the divine beast's bloodline, it is precious, rare, and scarcely seen in the world.", 日文="上古の神獣の精血が滴り、石化してできた至宝。万載の歳月を経て完成し、神獣の血脈の力を秘めている。貴重かつ稀有で、世にも珍しい。", 韩文="태고 신수의 정혈이 떨어져 석화되어 만들어진 보물. 만 년의 세월을 거쳐 완성되었으며 신수 혈맥의 힘을 품고 있다. 귀하고 희소하여 세상에서 보기 드물다.", 泰文="เกิดจากหยดเลือดบริสุทธิ์ของสัตว์เทพโบราณที่ตกลงมาและกลายเป็นหิน ใช้เวลาหมื่นปีจึงกลายเป็นสมบัตินี้ อัดแน่นด้วยพลังสายเลือดสัตว์เทพ ล้ำค่าและหายากอย่างยิ่ง" } },
        { 城墙道具Type.轮回印记, new 语言Key(){ 简体中文="烙印了轮回之力的神秘印记，生死转换，可获重生，轮回不止不息，生灭循环永不断绝。", 繁体中文="烙印了輪迴之力的神秘印記，生死轉換，可獲重生，輪迴不止不息，生滅循環永不斷絕。", 英文="A mysterious mark branded with the power of reincarnation. Through the transition of life and death, it grants rebirth. Reincarnation never ceases, and the cycle of birth and death continues forever.", 日文="輪廻の力が刻まれた神秘の印記。生死の転換により再生を得る。輪廻は止まることなく続き、生滅の循環は永遠に絶えない。", 韩文="윤회의 힘이 새겨진 신비한 인장. 생사의 전환을 통해 다시 태어날 수 있다. 윤회가 끊임없이 이어지고 생멸의 순환은 영원히 끊어지지 않는다.", 泰文="ตราลึกลับที่ฝังพลังแห่งการเวียนว่ายตายเกิด เปลี่ยนผ่านระหว่างชีวิตและความตายเพื่อเกิดใหม่ การเวียนว่ายไม่หยุดยั้ง และวัฏจักรแห่งการเกิดดับดำเนินตลอดนิรันดร์" } },
        { 城墙道具Type.雷击木, new 语言Key(){ 简体中文="遭受天雷轰击而不毁灭的神木，蕴含天地雷霆威严，可震慑世间一切邪祟，雷光所至万恶伏诛。", 繁体中文="遭受天雷轟擊而不毀滅的神木，蘊含天地雷霆威嚴，可震懾世間一切邪祟，雷光所至萬惡伏誅。", 英文="Sacred wood that survived a heavenly lightning strike without being destroyed. Imbued with the majesty of heaven's thunder, it deters all evil in the world; wherever its lightning reaches, all wickedness is vanquished.", 日文="天雷の直撃を受けても滅びなかった神木。天地の雷霆の威厳を秘め、世のあらゆる邪祟を畏れさせる。雷光が及ぶ所、万悪は伏して誅せられる。", 韩文="천뢰의 공격을 받고도 파괴되지 않은 신목. 천지 뇌정의 위엄을 품고 세상의 모든 사악한 존재를 위압한다. 뇌광이 닿는 곳마다 모든 악이 복종하고 멸한다.", 泰文="ไม้ศักดิ์สิทธิ์ที่รอดจากสายฟ้าสวรรค์โดยไม่ถูกทำลาย อัดแน่นด้วยบารมีอัสนีแห่งฟ้าดิน ข่มขวัญความชั่วร้ายทั้งปวงในโลก แสงสายฟ้าไปถึงที่ใด ความชั่วทั้งมวลย่อมพ่ายแพ้" } },
        { 城墙道具Type.鸿蒙灵根, new 语言Key(){ 简体中文="鸿蒙初判时诞生的先天灵根，蕴藏无穷生机与造化，乃万灵之根源，天地之始万物之母。", 繁体中文="鴻蒙初判時誕生的先天靈根，蘊藏無窮生機與造化，乃萬靈之根源，天地之始萬物之母。", 英文="An innate spirit root born when Hongmeng first separated, containing boundless vitality and creation. It is the source of all spirits, the beginning of heaven and earth, and the mother of all things.", 日文="鴻蒙が初めて分かれた時に生まれた先天の霊根。無窮の生機と造化を秘め、万霊の根源にして、天地の始まり、万物の母である。", 韩文="홍몽이 처음 갈라질 때 태어난 선천 영근. 무궁한 생기와 조화를 품고 있으며, 만령의 근원이자 천지의 시작이고 만물의 어머니다.", 泰文="รากวิญญาณกำเนิดแต่แรกที่ถือกำเนิดเมื่อหงเหมิงแยกตัวครั้งแรก อัดแน่นด้วยชีวิตและการก่อกำเนิดไม่สิ้นสุด เป็นต้นกำเนิดของวิญญาณทั้งมวล จุดเริ่มต้นของฟ้าดิน และมารดาแห่งสรรพสิ่ง" } },
    };

    private static readonly Dictionary<语言Type, Dictionary<城墙道具Type, string>> 多语言城墙道具介绍缓存
        = new Dictionary<语言Type, Dictionary<城墙道具Type, string>>();

    /// <summary>城墙道具介绍：按当前语言即时返回；简中直接返回原表，其他语言构建后缓存。</summary>
    public static Dictionary<城墙道具Type, string> 多语言城墙道具介绍Dic
    {
        get
        {
            var lang = PlayerData.S.当前语言;
            if (lang == 语言Type.简体中文) return 城墙道具介绍Dic;
            if (!多语言城墙道具介绍缓存.TryGetValue(lang, out var dict))
            {
                dict = new Dictionary<城墙道具Type, string>();
                foreach (var kv in 城墙道具介绍Dic)
                    dict[kv.Key] = 城墙道具介绍多语言原文.TryGetValue(kv.Key, out var key) ? 取多语言(key) : kv.Value;
                多语言城墙道具介绍缓存[lang] = dict;
            }
            return dict;
        }
    }

    public static Dictionary<城墙道具Type, string> 城墙道具介绍Dic = new Dictionary<城墙道具Type, string>()
{
    { 城墙道具Type.None, "无" },
    { 城墙道具Type.不动明王阵, "佛门无上护法大阵，金光普照十方世界，万邪不侵，固若金汤，稳如泰山，巍然不动。" },
    { 城墙道具Type.不周山柱, "上古擎天之柱的远古残骸，坚不可摧，力可撑起一方天地之重，镇压万古，无人可撼。" },
    { 城墙道具Type.不朽魂晶, "蕴含上古大能不朽意志的传奇结晶，纵使身死道消，英魂亦不灭，永世长存，万古流芳。" },
    { 城墙道具Type.不死木, "枯而不朽的太古神木，蕴藏不死真意，死而复生，生生不息，轮回不止，永恒不灭。" },
    { 城墙道具Type.不灭玄石, "历经万劫雷火反复淬炼而不灭，亘古永存，坚硬至极，万法不可破，诸邪不可侵。" },
    { 城墙道具Type.九曲黄河阵, "暗合天地杀机的九曲大阵，蜿蜒十八弯，困敌于无形之中，杀机四伏，入者必陷其中。" },
    { 城墙道具Type.初源露, "天地初开时混沌中凝聚的第一滴灵露，蕴藏万物本源生机，一滴可润苍生，复苏天地万物。" },
    { 城墙道具Type.厚土珠, "大地之精所化的无上灵珠，厚德载物，可承万钧冲击之力，稳若大地，不可动摇分毫。" },
    { 城墙道具Type.不灭岩, "历经九重天雷地火反复淬炼而不碎，世间至坚，万古不灭，无可摧之，永世长存不朽。" },
    { 城墙道具Type.周天星斗大阵, "引周天三百六十五颗星辰之力，化漫天星斗为不灭守护屏障，笼罩八荒，镇压十方邪祟。" },
    { 城墙道具Type.土灵珠, "土元之力高度凝聚的先天灵珠，与大地深层共鸣，防御固若金汤，不可破，稳如泰山磐石。" },
    { 城墙道具Type.地髓晶, "大地深处精华凝结的万年晶石，蕴藏浑厚磅礴地脉之力，取之不尽用之不竭，源源不绝。" },
    { 城墙道具Type.大道本源, "万物运行之始，天地法则之源，一缕气息可定天地乾坤，演化无穷造化，玄妙不可言说。" },
    { 城墙道具Type.天命罗盘, "掌天命定吉凶祸福，可于绝境之中逆转一线天机，夺天地之造化生机，逆天改命扭转乾坤。" },
    { 城墙道具Type.天机石, "蕴含命运大道之力的远古异石，可窥探未来一线渺茫天机，料敌于先机，未卜先知洞察一切。" },
    { 城墙道具Type.天罡石, "三十六天罡星力凝结的无上神石，护体神光照耀十方，万法不侵，邪魔退避，诸恶莫敢近之。" },
    { 城墙道具Type.山河阵盘, "以山河为阵基天地为阵盘，可困锁镇压一方虚空世界，令万物不得出，鬼神亦难逃此阵。" },
    { 城墙道具Type.星辰沙, "九天星河碎裂后的远古沙砾，聚散无常，却可筑不灭之壁，御万般攻击，守护一方安宁净土。" },
    { 城墙道具Type.星辰铁, "星辰核心历经万载淬炼的玄铁，坚逾金刚，凡间神兵不可伤其分毫，至坚至硬无物可断。" },
    { 城墙道具Type.永恒之火, "混沌中诞生的天地不灭神火，生生不息，永恒不灭，可焚尽一切邪祟污秽，净化世间万恶。" },
    { 城墙道具Type.混沌磐石, "天地未开时混沌中诞生的远古之石，万法不破，亘古长存，永世不朽，乃万物之根基所在。" },
    { 城墙道具Type.灵兽骨粉, "上古异兽灵骨精心研磨而成，蕴含兽魂怨力，可守护一方安宁，震慑万妖，诸邪莫敢侵犯。" },
    { 城墙道具Type.灵石尘, "极品灵石风化后的细微碎末，虽微末却蕴含精纯灵气，聚沙成塔积少成多，可滋养万物生灵。" },
    { 城墙道具Type.灵藤蔓, "上古灵藤的坚韧藤蔓，柔韧不屈，可缠绕束缚万千敌，令其寸步难行，插翅亦难逃脱束缚。" },
    { 城墙道具Type.玄武石, "玄武神龟的远古背甲所化，天下至坚之物，可御万般攻击，稳如磐石，万古不动不可摧。" },
    { 城墙道具Type.玄黄之气, "开天辟地时的玄黄母气，可演化万物，乃天地之根基，万物之始源，玄妙无穷造化无尽。" },
    { 城墙道具Type.百年桃木, "历经百年风雨的桃木，可驱邪避煞，镇守一方平安，邪祟莫敢近之，乃辟邪安宅之良材。" },
    { 城墙道具Type.蛟龙骨, "千年蛟龙褪下的远古遗骨，蕴含龙威，百兽见之莫不震慑，俯首称臣，尽显万兽之王威严。" },
    { 城墙道具Type.血琥珀, "上古神兽精血滴落石化而成，历经万载方成此至宝，蕴藏神兽血脉之力，珍贵稀有举世罕见。" },
    { 城墙道具Type.轮回印记, "烙印了轮回之力的神秘印记，生死转换，可获重生，轮回不止不息，生灭循环永不断绝。" },
    { 城墙道具Type.雷击木, "遭受天雷轰击而不毁灭的神木，蕴含天地雷霆威严，可震慑世间一切邪祟，雷光所至万恶伏诛。" },
    { 城墙道具Type.鸿蒙灵根, "鸿蒙初判时诞生的先天灵根，蕴藏无穷生机与造化，乃万灵之根源，天地之始万物之母。" },
};
    public static List<int>城墙道具升级List = new List<int>(){3,6,10,15,25};
    private static Dictionary<城墙道具属性Type, List<string>> 构建多语言城墙道具属性升级Info()
    {
        string F(语言Key key, params object[] args) => string.Format(取多语言(key), args);

        var 重生恢复 = new 语言Key(){ 简体中文="重生时恢复{0}的最大生命值", 繁体中文="重生時恢復{0}的最大生命值", 英文="Restores {0} of max HP on revival", 日文="復活時に最大HPの{0}を回復", 韩文="부활 시 최대 생명력의 {0} 회복", 泰文="ฟื้นคืนชีพและฟื้นฟู {0} ของ HP สูงสุด" };
        var 重生无敌 = new 语言Key(){ 简体中文="重生时无敌时间增加{0}", 繁体中文="重生時無敵時間增加{0}", 英文="Invincibility duration on revival +{0}", 日文="復活時の無敵時間+{0}", 韩文="부활 시 무적 시간+{0}", 泰文="เพิ่มเวลาอมตะเมื่อฟื้นคืนชีพ +{0}" };
        var 每关重生 = new 语言Key(){ 简体中文="每关重生次数+1", 繁体中文="每關重生次數+1", 英文="Revivals per stage +1", 日文="ステージごとの復活回数+1", 韩文="스테이지당 부활 횟수+1", 泰文="จำนวนฟื้นคืนชีพต่อด่าน +1" };
        var 减速效果 = new 语言Key(){ 简体中文="减速效果提升至{0}", 繁体中文="減速效果提升至{0}", 英文="Slow effect increased to {0}", 日文="鈍足効果が{0}に上昇", 韩文="감속 효과 {0}로 증가", 泰文="เพิ่มผลชะลอเป็น {0}" };
        var 减速范围 = new 语言Key(){ 简体中文="减速范围增加{0}", 繁体中文="減速範圍增加{0}", 英文="Slow range +{0}", 日文="鈍足範囲+{0}", 韩文="감속 범위+{0}", 泰文="เพิ่มระยะชะลอ +{0}" };
        var 冻结时间 = new 语言Key(){ 简体中文="冻结时间增加{0}", 繁体中文="凍結時間增加{0}", 英文="Freeze duration +{0}", 日文="凍結時間+{0}", 韩文="빙결 시간+{0}", 泰文="เพิ่มเวลาแช่แข็ง +{0}" };
        var 间隔缩短 = new 语言Key(){ 简体中文="间隔时间缩短{0}", 繁体中文="間隔時間縮短{0}", 英文="Interval reduced by {0}", 日文="発動間隔-{0}", 韩文="발동 간격-{0}", 泰文="ลดช่วงเวลาลง {0}" };
        var 杀怪回血 = new 语言Key(){ 简体中文="击杀敌人恢复效果增加{0}", 繁体中文="擊殺敵人恢復效果增加{0}", 英文="Kill healing effect +{0}", 日文="敵撃破時の回復効果+{0}", 韩文="적 처치 시 회복 효과+{0}", 泰文="เพิ่มผลฟื้นฟูเมื่อสังหาร +{0}" };
        var 杀怪增伤 = new 语言Key(){ 简体中文="击杀敌人增伤效果增加{0}", 繁体中文="擊殺敵人增傷效果增加{0}", 英文="Kill damage bonus +{0}", 日文="敵撃破時のダメージ増加効果+{0}", 韩文="적 처치 시 피해 증가 효과+{0}", 泰文="เพิ่มผลโบนัสความเสียหายเมื่อสังหาร +{0}" };
        var 无敌时间 = new 语言Key(){ 简体中文="无敌时间增加{0}", 繁体中文="無敵時間增加{0}", 英文="Invincibility duration +{0}", 日文="無敵時間+{0}", 韩文="무적 시간+{0}", 泰文="เพิ่มเวลาอมตะ +{0}" };
        var 城墙减伤 = new 语言Key(){ 简体中文="城墙获得{0}的伤害减免", 繁体中文="城牆獲得{0}的傷害減免", 英文="Wall gains {0} damage reduction", 日文="城壁が{0}のダメージ軽減を獲得", 韩文="성벽이 {0}의 피해 감소 획득", 泰文="กำแพงได้รับลดความเสียหาย {0}" };
        var 护盾效果 = new 语言Key(){ 简体中文="护盾效果增加{0}", 繁体中文="護盾效果增加{0}", 英文="Shield effect +{0}", 日文="シールド効果+{0}", 韩文="보호막 효과+{0}", 泰文="เพิ่มผลโล่ +{0}" };
        var 低血触发 = new 语言Key(){ 简体中文="城墙血量低于{0}时,就可触发效果", 繁体中文="城牆血量低於{0}時,就可觸發效果", 英文="Activates when wall HP is below {0}", 日文="城壁のHPが{0}未満で発動", 韩文="성벽 생명력이 {0} 미만일 때 발동", 泰文="เปิดใช้เมื่อ HP กำแพงต่ำกว่า {0}" };
        var 伤害增加 = new 语言Key(){ 简体中文="伤害增加{0}", 繁体中文="傷害增加{0}", 英文="Damage +{0}", 日文="ダメージ+{0}", 韩文="피해량+{0}", 泰文="เพิ่มความเสียหาย +{0}" };
        var 减伤增加 = new 语言Key(){ 简体中文="伤害减免增加{0}", 繁体中文="傷害減免增加{0}", 英文="Damage reduction +{0}", 日文="ダメージ軽減+{0}", 韩文="피해 감소+{0}", 泰文="เพิ่มการลดความเสียหาย +{0}" };
        var 高血触发 = new 语言Key(){ 简体中文="城墙血量高于{0}时,就可触发效果", 繁体中文="城牆血量高於{0}時,就可觸發效果", 英文="Activates when wall HP is above {0}", 日文="城壁のHPが{0}を超えると発動", 韩文="성벽 생명력이 {0} 초과일 때 발동", 泰文="เปิดใช้เมื่อ HP กำแพงสูงกว่า {0}" };
        var 每秒回血 = new 语言Key(){ 简体中文="每秒回血增加{0}的最大生命值", 繁体中文="每秒回血增加{0}的最大生命值", 英文="Regenerates an additional {0} of max HP per second", 日文="毎秒最大HPの{0}を追加回復", 韩文="초당 최대 생명력의 {0} 추가 회복", 泰文="เพิ่มการฟื้นฟู {0} ของ HP สูงสุดต่อวินาที" };
        var 开局护盾 = new 语言Key(){ 简体中文="开局获得{0}最大生命值的护盾", 繁体中文="開局獲得{0}最大生命值的護盾", 英文="Gain a shield equal to {0} of max HP at battle start", 日文="開始時に最大HPの{0}のシールドを獲得", 韩文="시작 시 최대 생명력 {0}의 보호막 획득", 泰文="ได้รับโล่ {0} ของ HP สูงสุดเมื่อเริ่มต่อสู้" };

        return new Dictionary<城墙道具属性Type, List<string>>()
        {
            { 城墙道具属性Type.涅槃, new List<string>(){ F(重生恢复, HeroConfig.Get技能伤害string(50, 1)), F(重生无敌, HeroConfig.Get技能伤害string(1, 2)), F(每关重生), F(重生恢复, HeroConfig.Get技能伤害string(80, 1)), F(每关重生) } },
            { 城墙道具属性Type.泥沼, new List<string>(){ F(减速效果, HeroConfig.Get技能伤害string(40, 1)), F(减速范围, HeroConfig.Get技能伤害string(30, 1)), F(减速效果, HeroConfig.Get技能伤害string(50, 1)), F(减速范围, HeroConfig.Get技能伤害string(60, 1)), F(减速范围, HeroConfig.Get技能伤害string(100, 1)) } },
            { 城墙道具属性Type.冰冻, new List<string>(){ F(冻结时间, HeroConfig.Get技能伤害string(0.3f, 2)), F(间隔缩短, HeroConfig.Get技能伤害string(2, 2)), F(冻结时间, HeroConfig.Get技能伤害string(0.3f, 2)), F(间隔缩短, HeroConfig.Get技能伤害string(2, 2)), F(冻结时间, HeroConfig.Get技能伤害string(0.4f, 2)) } },
            { 城墙道具属性Type.杀怪回血, new List<string>(){ F(杀怪回血, HeroConfig.Get技能伤害string(10, 1)), F(杀怪回血, HeroConfig.Get技能伤害string(25, 1)), F(杀怪回血, HeroConfig.Get技能伤害string(45, 1)), F(杀怪回血, HeroConfig.Get技能伤害string(80, 1)), F(杀怪回血, HeroConfig.Get技能伤害string(120, 1)) } },
            { 城墙道具属性Type.杀怪增伤, new List<string>(){ F(杀怪增伤, HeroConfig.Get技能伤害string(10, 1)), F(杀怪增伤, HeroConfig.Get技能伤害string(25, 1)), F(杀怪增伤, HeroConfig.Get技能伤害string(45, 1)), F(杀怪增伤, HeroConfig.Get技能伤害string(80, 1)), F(杀怪增伤, HeroConfig.Get技能伤害string(120, 1)) } },
            { 城墙道具属性Type.无敌, new List<string>(){ F(间隔缩短, HeroConfig.Get技能伤害string(1, 2)), F(无敌时间, HeroConfig.Get技能伤害string(0.2f, 2)), F(间隔缩短, HeroConfig.Get技能伤害string(1, 2)), F(无敌时间, HeroConfig.Get技能伤害string(0.3f, 2)), F(间隔缩短, HeroConfig.Get技能伤害string(1, 2)) } },
            { 城墙道具属性Type.伤害减免, new List<string>(){ F(城墙减伤, HeroConfig.Get技能伤害string(22, 1)), F(城墙减伤, HeroConfig.Get技能伤害string(25, 1)), F(城墙减伤, HeroConfig.Get技能伤害string(28, 1)), F(城墙减伤, HeroConfig.Get技能伤害string(33, 1)), F(城墙减伤, HeroConfig.Get技能伤害string(40, 1)) } },
            { 城墙道具属性Type.每段时间护盾, new List<string>(){ F(护盾效果, HeroConfig.Get技能伤害string(10, 1)), F(间隔缩短, HeroConfig.Get技能伤害string(2, 2)), F(护盾效果, HeroConfig.Get技能伤害string(25, 1)), F(间隔缩短, HeroConfig.Get技能伤害string(2, 2)), F(护盾效果, HeroConfig.Get技能伤害string(50, 1)) } },
            { 城墙道具属性Type.低血量增伤, new List<string>(){ F(低血触发, HeroConfig.Get技能伤害string(35, 1)), F(伤害增加, HeroConfig.Get技能伤害string(40, 1)), F(低血触发, HeroConfig.Get技能伤害string(40, 1)), F(伤害增加, HeroConfig.Get技能伤害string(50, 1)), F(低血触发, HeroConfig.Get技能伤害string(50, 1)) } },
            { 城墙道具属性Type.低血量伤害减免, new List<string>(){ F(低血触发, HeroConfig.Get技能伤害string(35, 1)), F(减伤增加, HeroConfig.Get技能伤害string(30, 1)), F(低血触发, HeroConfig.Get技能伤害string(40, 1)), F(减伤增加, HeroConfig.Get技能伤害string(40, 1)), F(低血触发, HeroConfig.Get技能伤害string(50, 1)) } },
            { 城墙道具属性Type.高血量增伤, new List<string>(){ F(高血触发, HeroConfig.Get技能伤害string(65, 1)), F(伤害增加, HeroConfig.Get技能伤害string(40, 1)), F(高血触发, HeroConfig.Get技能伤害string(60, 1)), F(伤害增加, HeroConfig.Get技能伤害string(50, 1)), F(高血触发, HeroConfig.Get技能伤害string(50, 1)) } },
            { 城墙道具属性Type.高血量伤害减免, new List<string>(){ F(高血触发, HeroConfig.Get技能伤害string(65, 1)), F(减伤增加, HeroConfig.Get技能伤害string(30, 1)), F(高血触发, HeroConfig.Get技能伤害string(60, 1)), F(减伤增加, HeroConfig.Get技能伤害string(40, 1)), F(高血触发, HeroConfig.Get技能伤害string(50, 1)) } },
            { 城墙道具属性Type.每秒回血, new List<string>(){ F(每秒回血, HeroConfig.Get技能伤害string(0.1f, 1)), F(每秒回血, HeroConfig.Get技能伤害string(0.2f, 1)), F(每秒回血, HeroConfig.Get技能伤害string(0.3f, 1)), F(每秒回血, HeroConfig.Get技能伤害string(0.4f, 1)), F(每秒回血, HeroConfig.Get技能伤害string(0.5f, 1)) } },
            { 城墙道具属性Type.免疫护盾, new List<string>(){ F(间隔缩短, HeroConfig.Get技能伤害string(0.5f, 2)), F(间隔缩短, HeroConfig.Get技能伤害string(0.5f, 2)), F(间隔缩短, HeroConfig.Get技能伤害string(0.5f, 2)), F(间隔缩短, HeroConfig.Get技能伤害string(0.5f, 2)), F(间隔缩短, HeroConfig.Get技能伤害string(0.5f, 2)) } },
            { 城墙道具属性Type.开局护盾, new List<string>(){ F(开局护盾, HeroConfig.Get技能伤害string(35, 1)), F(开局护盾, HeroConfig.Get技能伤害string(40, 1)), F(开局护盾, HeroConfig.Get技能伤害string(50, 1)), F(开局护盾, HeroConfig.Get技能伤害string(60, 1)), F(开局护盾, HeroConfig.Get技能伤害string(80, 1)) } },
        };
    }

    private static readonly Dictionary<语言Type, Dictionary<城墙道具属性Type, List<string>>> 多语言城墙道具属性升级Info缓存
        = new Dictionary<语言Type, Dictionary<城墙道具属性Type, List<string>>>();

    /// <summary>城墙道具属性升级信息：按当前语言即时返回；简中直接返回原表，其他语言构建后缓存。</summary>
    public static Dictionary<城墙道具属性Type, List<string>> 多语言城墙道具属性升级Info
    {
        get
        {
            var lang = PlayerData.S.当前语言;
            if (lang == 语言Type.简体中文) return 城墙道具属性升级Info;
            if (!多语言城墙道具属性升级Info缓存.TryGetValue(lang, out var dict))
            {
                dict = 构建多语言城墙道具属性升级Info();
                多语言城墙道具属性升级Info缓存[lang] = dict;
            }
            return dict;
        }
    }

    public static Dictionary<城墙道具属性Type, List<string>> 城墙道具属性升级Info = new Dictionary<城墙道具属性Type, List<string>>()
    {
        { 
            城墙道具属性Type.涅槃, 
            new List<string>()
            {
                $"重生时恢复{HeroConfig.Get技能伤害string(50, 1)}的最大生命值",
                $"重生时无敌时间增加{HeroConfig.Get技能伤害string(1, 2)}",
                "每关重生次数+1",
                $"重生时恢复{HeroConfig.Get技能伤害string(80, 1)}的最大生命值",
                "每关重生次数+1"
            } 
        },
        { 
            城墙道具属性Type.泥沼, 
            new List<string>()
            {
                $"减速效果提升至{HeroConfig.Get技能伤害string(40, 1)}",
                $"减速范围增加{HeroConfig.Get技能伤害string(30, 1)}",
                $"减速效果提升至{HeroConfig.Get技能伤害string(50, 1)}",
                $"减速范围增加{HeroConfig.Get技能伤害string(60, 1)}",
                $"减速范围增加{HeroConfig.Get技能伤害string(100, 1)}"
            } 
        },
        { 
            城墙道具属性Type.冰冻, 
            new List<string>()
            {
                $"冻结时间增加{HeroConfig.Get技能伤害string(0.3f, 2)}",
                $"间隔时间缩短{HeroConfig.Get技能伤害string(2, 2)}",
                $"冻结时间增加{HeroConfig.Get技能伤害string(0.3f, 2)}",
                $"间隔时间缩短{HeroConfig.Get技能伤害string(2, 2)}",
                $"冻结时间增加{HeroConfig.Get技能伤害string(0.4f, 2)}",
            } 
        },
        
        { 
            城墙道具属性Type.杀怪回血 , 
            new List<string>()
            {
                $"击杀敌人恢复效果增加{HeroConfig.Get技能伤害string(10, 1)}",
                $"击杀敌人恢复效果增加{HeroConfig.Get技能伤害string(25, 1)}",
                $"击杀敌人恢复效果增加{HeroConfig.Get技能伤害string(45, 1)}",
                $"击杀敌人恢复效果增加{HeroConfig.Get技能伤害string(80, 1)}",
                $"击杀敌人恢复效果增加{HeroConfig.Get技能伤害string(120, 1)}",
            } 
        },
        { 
            城墙道具属性Type.杀怪增伤 , 
            new List<string>()
            {
                $"击杀敌人增伤效果增加{HeroConfig.Get技能伤害string(10, 1)}",
                $"击杀敌人增伤效果增加{HeroConfig.Get技能伤害string(25, 1)}",
                $"击杀敌人增伤效果增加{HeroConfig.Get技能伤害string(45, 1)}",
                $"击杀敌人增伤效果增加{HeroConfig.Get技能伤害string(80, 1)}",
                $"击杀敌人增伤效果增加{HeroConfig.Get技能伤害string(120, 1)}",
            } 
        },
        
        { 
            城墙道具属性Type.无敌 , 
            new List<string>()
            {
                $"间隔时间缩短{HeroConfig.Get技能伤害string(1, 2)}",
                $"无敌时间增加{HeroConfig.Get技能伤害string(0.2f, 2)}",
                $"间隔时间缩短{HeroConfig.Get技能伤害string(1, 2)}",
                $"无敌时间增加{HeroConfig.Get技能伤害string(0.3f, 2)}",
                $"间隔时间缩短{HeroConfig.Get技能伤害string(1, 2)}",
            } 
        },
        { 
            城墙道具属性Type.伤害减免 , 
            new List<string>()
            {
                $"城墙获得{HeroConfig.Get技能伤害string(22, 1)}的伤害减免",
                $"城墙获得{HeroConfig.Get技能伤害string(25, 1)}的伤害减免",
                $"城墙获得{HeroConfig.Get技能伤害string(28, 1)}的伤害减免",
                $"城墙获得{HeroConfig.Get技能伤害string(33, 1)}的伤害减免",
                $"城墙获得{HeroConfig.Get技能伤害string(40, 1)}的伤害减免",
            } 
        },
        { 
            城墙道具属性Type.每段时间护盾 , 
            new List<string>()
            {
                $"护盾效果增加{HeroConfig.Get技能伤害string(10, 1)}",
                $"间隔时间缩短{HeroConfig.Get技能伤害string(2, 2)}",
                $"护盾效果增加{HeroConfig.Get技能伤害string(25, 1)}",
                $"间隔时间缩短{HeroConfig.Get技能伤害string(2, 2)}",
                $"护盾效果增加{HeroConfig.Get技能伤害string(50, 1)}",
            } 
        },
        
        { 
            城墙道具属性Type.低血量增伤 , 
            new List<string>()
            {
                $"城墙血量低于{HeroConfig.Get技能伤害string(35, 1)}时,就可触发效果",
                $"伤害增加{HeroConfig.Get技能伤害string(40, 1)}",
                $"城墙血量低于{HeroConfig.Get技能伤害string(40, 1)}时,就可触发效果",
                $"伤害增加{HeroConfig.Get技能伤害string(50, 1)}",
                $"城墙血量低于{HeroConfig.Get技能伤害string(50, 1)}时,就可触发效果",
            } 
        },
        
        { 
            城墙道具属性Type.低血量伤害减免 , 
            new List<string>()
            {
                $"城墙血量低于{HeroConfig.Get技能伤害string(35, 1)}时,就可触发效果",
                $"伤害减免增加{HeroConfig.Get技能伤害string(30, 1)}",
                $"城墙血量低于{HeroConfig.Get技能伤害string(40, 1)}时,就可触发效果",
                $"伤害减免增加{HeroConfig.Get技能伤害string(40, 1)}",
                $"城墙血量低于{HeroConfig.Get技能伤害string(50, 1)}时,就可触发效果",
            } 
        },
        
        
        { 
            城墙道具属性Type.高血量增伤 , 
            new List<string>()
            {
                $"城墙血量高于{HeroConfig.Get技能伤害string(65, 1)}时,就可触发效果",
                $"伤害增加{HeroConfig.Get技能伤害string(40, 1)}",
                $"城墙血量高于{HeroConfig.Get技能伤害string(60, 1)}时,就可触发效果",
                $"伤害增加{HeroConfig.Get技能伤害string(50, 1)}",
                $"城墙血量高于{HeroConfig.Get技能伤害string(50, 1)}时,就可触发效果",
            } 
        },
        
        { 
            城墙道具属性Type.高血量伤害减免 , 
            new List<string>()
            {
                $"城墙血量高于{HeroConfig.Get技能伤害string(65, 1)}时,就可触发效果",
                $"伤害减免增加{HeroConfig.Get技能伤害string(30, 1)}",
                $"城墙血量高于{HeroConfig.Get技能伤害string(60, 1)}时,就可触发效果",
                $"伤害减免增加{HeroConfig.Get技能伤害string(40, 1)}",
                $"城墙血量高于{HeroConfig.Get技能伤害string(50, 1)}时,就可触发效果",
            } 
        },
        
        { 
            城墙道具属性Type.每秒回血 , 
            new List<string>()
            {
                $"每秒回血增加{HeroConfig.Get技能伤害string(0.1f, 1)}的最大生命值",
                $"每秒回血增加{HeroConfig.Get技能伤害string(0.2f, 1)}的最大生命值",
                $"每秒回血增加{HeroConfig.Get技能伤害string(0.3f, 1)}的最大生命值",
                $"每秒回血增加{HeroConfig.Get技能伤害string(0.4f, 1)}的最大生命值",
                $"每秒回血增加{HeroConfig.Get技能伤害string(0.5f, 1)}的最大生命值",
            } 
        },
        { 
            城墙道具属性Type.免疫护盾 , 
            new List<string>()
            {
                $"间隔时间减少{HeroConfig.Get技能伤害string(0.5f, 2)}",
                $"间隔时间减少{HeroConfig.Get技能伤害string(0.5f, 2)}",
                $"间隔时间减少{HeroConfig.Get技能伤害string(0.5f, 2)}",
                $"间隔时间减少{HeroConfig.Get技能伤害string(0.5f, 2)}",
                $"间隔时间减少{HeroConfig.Get技能伤害string(0.5f, 2)}",
            } 
        },
        { 
            城墙道具属性Type.开局护盾 , 
            new List<string>()
            {
                $"开局获得{HeroConfig.Get技能伤害string(35, 1)}最大生命值的护盾",
                $"开局获得{HeroConfig.Get技能伤害string(40, 1)}最大生命值的护盾",
                $"开局获得{HeroConfig.Get技能伤害string(50, 1)}最大生命值的护盾",
                $"开局获得{HeroConfig.Get技能伤害string(60, 1)}最大生命值的护盾",
                $"开局获得{HeroConfig.Get技能伤害string(80, 1)}最大生命值的护盾",
            } 
        },
    };
    private static Dictionary<城墙道具属性Type, string> 构建多语言城墙道具属性Info()
    {
        string F(语言Key key, params object[] args) => string.Format(取多语言(key), args);

        return new Dictionary<城墙道具属性Type, string>()
        {
            { 城墙道具属性Type.涅槃, F(new 语言Key(){ 简体中文="城墙血量低于0时,可重生一次,恢复{0}的最大生命值,并无敌{1}", 繁体中文="城牆血量低於0時,可重生一次,恢復{0}的最大生命值,並無敵{1}", 英文="When wall HP falls below 0, revive once, restoring {0} of max HP and becoming invincible for {1}", 日文="城壁のHPが0未満になった時、1度復活し、最大HPの{0}を回復して{1}無敵になる", 韩文="성벽 생명력이 0 미만이 되면 한 번 부활하여 최대 생명력의 {0}를 회복하고 {1} 동안 무적이 됨", 泰文="เมื่อ HP กำแพงต่ำกว่า 0 จะฟื้นคืนชีพหนึ่งครั้ง ฟื้นฟู {0} ของ HP สูงสุด และเป็นอมตะ {1}" }, HeroConfig.Get技能伤害string(30, 1), HeroConfig.Get技能伤害string(2, 2)) },
            { 城墙道具属性Type.泥沼, F(new 语言Key(){ 简体中文="敌人靠近城墙时,降低敌人{0}的移动速度", 繁体中文="敵人靠近城牆時,降低敵人{0}的移動速度", 英文="When enemies approach the wall, reduces their movement speed by {0}", 日文="敵が城壁に近づくと、敵の移動速度を{0}低下", 韩文="적이 성벽에 접근하면 적의 이동 속도를 {0} 감소", 泰文="เมื่อข้าศึกเข้าใกล้กำแพง ลดความเร็วเคลื่อนที่ของข้าศึก {0}" }, HeroConfig.Get技能伤害string(30, 1)) },
            { 城墙道具属性Type.冰冻, F(new 语言Key(){ 简体中文="每隔{0}冻结所有敌人{1}", 繁体中文="每隔{0}凍結所有敵人{1}", 英文="Every {0}, freezes all enemies for {1}", 日文="{0}ごとに、すべての敵を{1}凍結", 韩文="{0}마다 모든 적을 {1} 동안 빙결", 泰文="ทุก {0} แช่แข็งข้าศึกทั้งหมดเป็นเวลา {1}" }, HeroConfig.Get技能伤害string(10, 2), HeroConfig.Get技能伤害string(0.5f, 1)) },
            { 城墙道具属性Type.杀怪回血, F(new 语言Key(){ 简体中文="每击杀一个敌人,城墙恢复{0}的最大生命值", 繁体中文="每擊殺一個敵人,城牆恢復{0}的最大生命值", 英文="For each enemy killed, the wall restores {0} of max HP", 日文="敵を1体撃破するたび、城壁の最大HPの{0}を回復", 韩文="적을 한 마리 처치할 때마다 성벽이 최대 생명력의 {0} 회복", 泰文="ทุกครั้งที่สังหารข้าศึกหนึ่งตัว กำแพงฟื้นฟู {0} ของ HP สูงสุด" }, HeroConfig.Get技能伤害string(1, 1)) },
            { 城墙道具属性Type.杀怪增伤, F(new 语言Key(){ 简体中文="每击杀一个敌人,增加{0}的英雄伤害", 繁体中文="每擊殺一個敵人,增加{0}的英雄傷害", 英文="For each enemy killed, increases hero damage by {0}", 日文="敵を1体撃破するたび、英雄のダメージが{0}増加", 韩文="적을 한 마리 처치할 때마다 영웅 피해량 {0} 증가", 泰文="ทุกครั้งที่สังหารข้าศึกหนึ่งตัว เพิ่มความเสียหายของฮีโร่ {0}" }, HeroConfig.Get技能伤害string(0.5f, 1)) },
            { 城墙道具属性Type.无敌, F(new 语言Key(){ 简体中文="每间隔{0},城墙无敌{1}", 繁体中文="每間隔{0},城牆無敵{1}", 英文="Every {0}, the wall becomes invincible for {1}", 日文="{0}ごとに、城壁が{1}無敵になる", 韩文="{0}마다 성벽이 {1} 동안 무적이 됨", 泰文="ทุก {0} กำแพงจะเป็นอมตะเป็นเวลา {1}" }, HeroConfig.Get技能伤害string(10, 2), HeroConfig.Get技能伤害string(1, 2)) },
            { 城墙道具属性Type.伤害减免, F(new 语言Key(){ 简体中文="城墙获得{0}的伤害减免", 繁体中文="城牆獲得{0}的傷害減免", 英文="The wall gains {0} damage reduction", 日文="城壁が{0}のダメージ軽減を獲得", 韩文="성벽이 {0}의 피해 감소 획득", 泰文="กำแพงได้รับการลดความเสียหาย {0}" }, HeroConfig.Get技能伤害string(20, 1)) },
            { 城墙道具属性Type.每段时间护盾, F(new 语言Key(){ 简体中文="每间隔{0},城墙获得{1}最大生命值的护盾", 繁体中文="每間隔{0},城牆獲得{1}最大生命值的護盾", 英文="Every {0}, the wall gains a shield equal to {1} of max HP", 日文="{0}ごとに、城壁が最大HPの{1}のシールドを獲得", 韩文="{0}마다 성벽이 최대 생명력 {1}의 보호막 획득", 泰文="ทุก {0} กำแพงได้รับโล่ {1} ของ HP สูงสุด" }, HeroConfig.Get技能伤害string(10, 2), HeroConfig.Get技能伤害string(10, 1)) },
            { 城墙道具属性Type.低血量增伤, F(new 语言Key(){ 简体中文="城墙血量低于{0}时,增加{1}的英雄伤害", 繁体中文="城牆血量低於{0}時,增加{1}的英雄傷害", 英文="When wall HP is below {0}, increases hero damage by {1}", 日文="城壁のHPが{0}未満の時、英雄のダメージが{1}増加", 韩文="성벽 생명력이 {0} 미만일 때 영웅 피해량 {1} 증가", 泰文="เมื่อ HP กำแพงต่ำกว่า {0} เพิ่มความเสียหายของฮีโร่ {1}" }, HeroConfig.Get技能伤害string(30, 1), HeroConfig.Get技能伤害string(30, 1)) },
            { 城墙道具属性Type.低血量伤害减免, F(new 语言Key(){ 简体中文="城墙血量低于{0}时,城墙获得{1}的伤害减免", 繁体中文="城牆血量低於{0}時,城牆獲得{1}的傷害減免", 英文="When wall HP is below {0}, the wall gains {1} damage reduction", 日文="城壁のHPが{0}未満の時、城壁が{1}のダメージ軽減を獲得", 韩文="성벽 생명력이 {0} 미만일 때 성벽이 {1}의 피해 감소 획득", 泰文="เมื่อ HP กำแพงต่ำกว่า {0} กำแพงได้รับการลดความเสียหาย {1}" }, HeroConfig.Get技能伤害string(30, 1), HeroConfig.Get技能伤害string(25, 1)) },
            { 城墙道具属性Type.高血量增伤, F(new 语言Key(){ 简体中文="城墙血量高于{0}时,增加{1}的英雄伤害", 繁体中文="城牆血量高於{0}時,增加{1}的英雄傷害", 英文="When wall HP is above {0}, increases hero damage by {1}", 日文="城壁のHPが{0}を超える時、英雄のダメージが{1}増加", 韩文="성벽 생명력이 {0} 초과일 때 영웅 피해량 {1} 증가", 泰文="เมื่อ HP กำแพงสูงกว่า {0} เพิ่มความเสียหายของฮีโร่ {1}" }, HeroConfig.Get技能伤害string(70, 1), HeroConfig.Get技能伤害string(30, 1)) },
            { 城墙道具属性Type.高血量伤害减免, F(new 语言Key(){ 简体中文="城墙血量高于{0}时,城墙获得{1}的伤害减免", 繁体中文="城牆血量高於{0}時,城牆獲得{1}的傷害減免", 英文="When wall HP is above {0}, the wall gains {1} damage reduction", 日文="城壁のHPが{0}を超える時、城壁が{1}のダメージ軽減を獲得", 韩文="성벽 생명력이 {0} 초과일 때 성벽이 {1}의 피해 감소 획득", 泰文="เมื่อ HP กำแพงสูงกว่า {0} กำแพงได้รับการลดความเสียหาย {1}" }, HeroConfig.Get技能伤害string(70, 1), HeroConfig.Get技能伤害string(25, 1)) },
            { 城墙道具属性Type.每秒回血, F(new 语言Key(){ 简体中文="城墙每秒恢复{0}的最大生命值", 繁体中文="城牆每秒恢復{0}的最大生命值", 英文="The wall restores {0} of max HP every second", 日文="城壁は毎秒最大HPの{0}を回復", 韩文="성벽이 매초 최대 생명력의 {0} 회복", 泰文="กำแพงฟื้นฟู {0} ของ HP สูงสุดทุกวินาที" }, HeroConfig.Get技能伤害string(0.5f, 1)) },
            { 城墙道具属性Type.免疫护盾, F(new 语言Key(){ 简体中文="每间隔{0}的获得一个免疫伤害的护盾,可叠加", 繁体中文="每間隔{0}的獲得一個免疫傷害的護盾,可疊加", 英文="Every {0}, gains a damage-immunity shield; stacks", 日文="{0}ごとにダメージ無効のシールドを1つ獲得。重複可能", 韩文="{0}마다 피해 면역 보호막 1개 획득, 중첩 가능", 泰文="ทุก {0} ได้รับโล่ป้องกันความเสียหายหนึ่งชั้น สามารถซ้อนทับได้" }, HeroConfig.Get技能伤害string(5, 2)) },
            { 城墙道具属性Type.开局护盾, F(new 语言Key(){ 简体中文="每关开局城墙获得{0}的最大生命值护盾", 繁体中文="每關開局城牆獲得{0}的最大生命值護盾", 英文="At the start of each stage, the wall gains a shield equal to {0} of max HP", 日文="各ステージ開始時、城壁が最大HPの{0}のシールドを獲得", 韩文="매 스테이지 시작 시 성벽이 최대 생명력 {0}의 보호막 획득", 泰文="เมื่อเริ่มแต่ละด่าน กำแพงได้รับโล่ {0} ของ HP สูงสุด" }, HeroConfig.Get技能伤害string(30, 1)) },
        };
    }

    private static readonly Dictionary<语言Type, Dictionary<城墙道具属性Type, string>> 多语言城墙道具属性Info缓存
        = new Dictionary<语言Type, Dictionary<城墙道具属性Type, string>>();

    /// <summary>城墙道具属性信息：按当前语言即时返回；简中直接返回原表，其他语言构建后缓存。</summary>
    public static Dictionary<城墙道具属性Type, string> 多语言城墙道具属性Info
    {
        get
        {
            var lang = PlayerData.S.当前语言;
            if (lang == 语言Type.简体中文) return 城墙道具属性Info;
            if (!多语言城墙道具属性Info缓存.TryGetValue(lang, out var dict))
            {
                dict = 构建多语言城墙道具属性Info();
                多语言城墙道具属性Info缓存[lang] = dict;
            }
            return dict;
        }
    }

    public static Dictionary<城墙道具属性Type, string> 城墙道具属性Info = new Dictionary<城墙道具属性Type, string>()
    {
        { 城墙道具属性Type.涅槃 ,$"城墙血量低于0时,可重生一次,恢复{HeroConfig.Get技能伤害string(30,1)}的最大生命值,并无敌{HeroConfig.Get技能伤害string(2,2)}"},
        { 城墙道具属性Type.泥沼 ,$"敌人靠近城墙时,降低敌人{HeroConfig.Get技能伤害string(30,1)}的移动速度"},
        { 城墙道具属性Type.冰冻 ,$"每隔{HeroConfig.Get技能伤害string(10,2)}冻结所有敌人{HeroConfig.Get技能伤害string(0.5f,1)}"},

        { 城墙道具属性Type.杀怪回血 ,$"每击杀一个敌人,城墙恢复{HeroConfig.Get技能伤害string(1,1)}的最大生命值"},
        { 城墙道具属性Type.杀怪增伤 ,$"每击杀一个敌人,增加{HeroConfig.Get技能伤害string(0.5f,1)}的英雄伤害"},
        { 城墙道具属性Type.无敌 ,$"每间隔{HeroConfig.Get技能伤害string(10,2)},城墙无敌{HeroConfig.Get技能伤害string(1,2)}"},
        { 城墙道具属性Type.伤害减免 ,$"城墙获得{HeroConfig.Get技能伤害string(20,1)}的伤害减免"},
        { 城墙道具属性Type.每段时间护盾 ,$"每间隔{HeroConfig.Get技能伤害string(10,2)},城墙获得{HeroConfig.Get技能伤害string(10,1)}最大生命值的护盾"},

        { 城墙道具属性Type.低血量增伤 ,$"城墙血量低于{HeroConfig.Get技能伤害string(30,1)}时,增加{HeroConfig.Get技能伤害string(30,1)}的英雄伤害"},
        { 城墙道具属性Type.低血量伤害减免 ,$"城墙血量低于{HeroConfig.Get技能伤害string(30,1)}时,城墙获得{HeroConfig.Get技能伤害string(25,1)}的伤害减免"},
        { 城墙道具属性Type.高血量增伤 ,$"城墙血量高于{HeroConfig.Get技能伤害string(70,1)}时,增加{HeroConfig.Get技能伤害string(30,1)}的英雄伤害"},
        { 城墙道具属性Type.高血量伤害减免 ,$"城墙血量高于{HeroConfig.Get技能伤害string(70,1)}时,城墙获得{HeroConfig.Get技能伤害string(25,1)}的伤害减免"},
        { 城墙道具属性Type.每秒回血 ,$"城墙每秒恢复{HeroConfig.Get技能伤害string(0.5f,1)}的最大生命值"},
        { 城墙道具属性Type.免疫护盾 ,$"每间隔{HeroConfig.Get技能伤害string(5,2)}的获得一个免疫伤害的护盾,可叠加"},
        { 城墙道具属性Type.开局护盾 ,$"每关开局城墙获得{HeroConfig.Get技能伤害string(30,1)}的最大生命值护盾"},
    };
    public static Dictionary<城墙道具Type, 城墙道具属性Type> 城墙道具属性Dic = new Dictionary<城墙道具Type, 城墙道具属性Type>()
    {
        { 城墙道具Type.混沌磐石, 城墙道具属性Type.涅槃 },
        { 城墙道具Type.大道本源, 城墙道具属性Type.泥沼 },
        { 城墙道具Type.鸿蒙灵根, 城墙道具属性Type.冰冻 },

        { 城墙道具Type.轮回印记, 城墙道具属性Type.杀怪回血 },
        { 城墙道具Type.永恒之火, 城墙道具属性Type.杀怪增伤 },
        { 城墙道具Type.玄黄之气, 城墙道具属性Type.无敌 },
        { 城墙道具Type.不周山柱, 城墙道具属性Type.伤害减免 },
        { 城墙道具Type.不朽魂晶, 城墙道具属性Type.每段时间护盾 },

        { 城墙道具Type.周天星斗大阵, 城墙道具属性Type.低血量增伤 },
        { 城墙道具Type.天命罗盘, 城墙道具属性Type.低血量伤害减免 },
        { 城墙道具Type.九曲黄河阵, 城墙道具属性Type.高血量增伤 },
        { 城墙道具Type.不动明王阵, 城墙道具属性Type.高血量伤害减免 },
        { 城墙道具Type.天罡石, 城墙道具属性Type.每秒回血 },
        { 城墙道具Type.土灵珠, 城墙道具属性Type.免疫护盾 },
        { 城墙道具Type.不灭玄石, 城墙道具属性Type.开局护盾 },
    };
    
    public static Dictionary<城墙道具属性Type, 城墙道具Type> 城墙道具属性ToDic = new Dictionary<城墙道具属性Type, 城墙道具Type>()
    {
        { 城墙道具属性Type.涅槃, 城墙道具Type.混沌磐石 },
        { 城墙道具属性Type.泥沼, 城墙道具Type.大道本源 },
        { 城墙道具属性Type.冰冻, 城墙道具Type.鸿蒙灵根 },

        { 城墙道具属性Type.杀怪回血, 城墙道具Type.轮回印记 },
        { 城墙道具属性Type.杀怪增伤, 城墙道具Type.永恒之火 },
        { 城墙道具属性Type.无敌, 城墙道具Type.玄黄之气 },
        { 城墙道具属性Type.伤害减免, 城墙道具Type.不周山柱 },
        { 城墙道具属性Type.每段时间护盾, 城墙道具Type.不朽魂晶 },

        { 城墙道具属性Type.低血量增伤, 城墙道具Type.周天星斗大阵 },
        { 城墙道具属性Type.低血量伤害减免, 城墙道具Type.天命罗盘 },
        { 城墙道具属性Type.高血量增伤, 城墙道具Type.九曲黄河阵 },
        { 城墙道具属性Type.高血量伤害减免, 城墙道具Type.不动明王阵 },
        { 城墙道具属性Type.每秒回血, 城墙道具Type.天罡石 },
        { 城墙道具属性Type.免疫护盾, 城墙道具Type.土灵珠 },
        { 城墙道具属性Type.开局护盾, 城墙道具Type.不灭玄石 },
    };
    public static Dictionary<QualityType, int> 城墙解锁等级Dic = new Dictionary<QualityType, int>()
    {
        { QualityType.黄品 ,10},
        { QualityType.玄品 ,20},
        { QualityType.地品 ,30},
        { QualityType.天品 ,40},
        { QualityType.宇品 ,50},
        { QualityType.宙品 ,60},
        { QualityType.洪品 ,70},
        { QualityType.荒品 ,80},

    };

    public static QualityType Get城墙Quality()
    {
        if (PlayerData.S.城墙等级 <= 10)
        {
            return QualityType.黄品;
        }
        else if (PlayerData.S.城墙等级 <= 20)
        {
            return QualityType.玄品;
        }else if (PlayerData.S.城墙等级 <= 30)
        {
            return QualityType.地品;
        }else if (PlayerData.S.城墙等级 <= 40)
        {
            return QualityType.天品;
        }else if (PlayerData.S.城墙等级 <= 50)
        {
            return QualityType.宇品;
        }else if (PlayerData.S.城墙等级 <= 60)
        {
            return QualityType.宙品;
        }else if (PlayerData.S.城墙等级 <= 70)
        {
            return QualityType.洪品;
        }else
        {
            return QualityType.荒品;
        }
    }

    public static string Get城墙名()
    {
        if (PlayerData.S.城墙等级 <= 10)
        {
            return 城墙名Dic[QualityType.黄品];
        }
        else if (PlayerData.S.城墙等级 <= 20)
        {
            return 城墙名Dic[QualityType.玄品];
        }else if (PlayerData.S.城墙等级 <= 30)
        {
            return 城墙名Dic[QualityType.地品];
        }else if (PlayerData.S.城墙等级 <= 40)
        {
            return 城墙名Dic[QualityType.天品];
        }else if (PlayerData.S.城墙等级 <= 50)
        {
            return 城墙名Dic[QualityType.宇品];
        }else if (PlayerData.S.城墙等级 <= 60)
        {
            return 城墙名Dic[QualityType.宙品];
        }else if (PlayerData.S.城墙等级 <= 70)
        {
            return 城墙名Dic[QualityType.洪品];
        }else
        {
            return 城墙名Dic[QualityType.荒品];
        }
    }
    
    public static Dictionary<QualityType, string> 城墙名Dic = new Dictionary<QualityType, string>()
    {
        { QualityType.黄品 ,"白石垒"},
        { QualityType.玄品 ,"木灵墙"},
        { QualityType.地品 ,"青冥壁"},
        { QualityType.天品 ,"紫府玄关"},
        { QualityType.宇品 ,"古烬垣"},
        { QualityType.宙品 ,"血月赤垣"},
        { QualityType.洪品 ,"无极寂垒"},
        { QualityType.荒品 ,"太初遗垣"},

    };
    public static int Get城墙升级灵气()
    {
        if (PlayerData.S.城墙等级 < 10)
        {
            return 300;
        }else if (PlayerData.S.城墙等级 < 20)
        {
            return 1000;
        }else if (PlayerData.S.城墙等级 < 30)
        {
            return 3000;
        }else if (PlayerData.S.城墙等级 < 40)
        {
            return 12000;
        }else if (PlayerData.S.城墙等级 < 50)
        {
            return 50000;
        }else if (PlayerData.S.城墙等级 < 60)
        {
            return 200000;
        }else if (PlayerData.S.城墙等级 < 70)
        {
            return 1000000;
        }else
        {
            return 5000000;
        }
    }

    // 等级高了以后 100000*(等级-80) 会超出 int 上限，必须用 long 计算，否则血量变成负数
    public static long Get城墙基础血量()
    {
        if (PlayerData.S.城墙等级 <= 80)
        {
            return (long)城墙基础血量Dic[PlayerData.S.城墙等级]*2;
        }
        else
        {
            return (long)城墙基础血量Dic[80]*2+100000L*(PlayerData.S.城墙等级 - 80);
        }
    }
    
    public static long Get城墙基础防御()
    {
        if (PlayerData.S.城墙等级 <= 80)
        {
            return (long)城墙基础防御Dic[PlayerData.S.城墙等级]*2;
        }
        else 
        {
            return (long)城墙基础血量Dic[80]*2+1000L*(PlayerData.S.城墙等级 - 80);
        }
    }
    public static Dictionary<int, int> 城墙基础血量Dic = new Dictionary<int, int>()
    {
        {1,1000},
        {2,1200},
        {3,1400},
        {4,1600},
        {5,1800},
        {6,2000},
        {7,2200},
        {8,2400},
        {9,2600},
        {10,3000},
    
        {11,3500},
        {12,4000},
        {13,4500},
        {14,5000},
        {15,5500},
        {16,6000},
        {17,6500},
        {18,7000},
        {19,7500},
        {20,8000},
    
        {21,10000},
        {22,12000},
        {23,14000},
        {24,16000},
        {25,18000},
        {26,20000},
        {27,22000},
        {28,24000},
        {29,26000},
        {30,30000},
    
        {31,35000},
        {32,40000},
        {33,45000},
        {34,50000},
        {35,55000},
        {36,60000},
        {37,65000},
        {38,70000},
        {39,75000},
        {40,80000},
    
        {41,100000},
        {42,120000},
        {43,140000},
        {44,160000},
        {45,180000},
        {46,200000},
        {47,220000},
        {48,240000},
        {49,260000},
        {50,300000},
    
        {51,350000},
        {52,400000},
        {53,450000},
        {54,500000},
        {55,550000},
        {56,600000},
        {57,650000},
        {58,700000},
        {59,750000},
        {60,800000},
    
        {61,1000000},
        {62,1200000},
        {63,1400000},
        {64,1600000},
        {65,1800000},
        {66,2000000},
        {67,2200000},
        {68,2400000},
        {69,2600000},
        {70,3000000},
    
        {71,3500000},
        {72,4000000},
        {73,4500000},
        {74,5000000},
        {75,5500000},
        {76,6000000},
        {77,6500000},
        {78,7000000},
        {79,7500000},
        {80,8000000},
    };
    
    public static Dictionary<int, int> 城墙基础防御Dic = new Dictionary<int, int>()
    {
        {1,1},
        {2,2},
        {3,3},
        {4,4},
        {5,5},
        {6,6},
        {7,7},
        {8,8},
        {9,9},
        {10,10},
        
        {11,13},
        {12,16},
        {13,19},
        {14,22},
        {15,25},
        {16,28},
        {17,31},
        {18,34},
        {19,37},
        {20,40},
        
        {21,50},
        {22,60},
        {23,70},
        {24,80},
        {25,90},
        {26,100},
        {27,110},
        {28,120},
        {29,130},
        {30,140},
        
        {31,170},
        {32,200},
        {33,230},
        {34,260},
        {35,290},
        {36,320},
        {37,350},
        {38,380},
        {39,410},
        {40,440},
        
        {41,500},
        {42,600},
        {43,700},
        {44,800},
        {45,900},
        {46,1000},
        {47,1100},
        {48,1200},
        {49,1300},
        {50,1400},
        
        {51,1700},
        {52,2000},
        {53,2300},
        {54,2600},
        {55,2900},
        {56,3200},
        {57,3500},
        {58,3800},
        {59,4100},
        {60,4400},
        
        {61,5000},
        {62,6000},
        {63,7000},
        {64,8000},
        {65,9000},
        {66,10000},
        {67,11000},
        {68,12000},
        {69,13000},
        {70,14000},
        
        {71,17000},
        {72,20000},
        {73,23000},
        {74,26000},
        {75,29000},
        {76,32000},
        {77,35000},
        {78,38000},
        {79,41000},
        {80,44000},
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

    private static readonly Dictionary<城墙道具Type, 语言Key> 城墙道具名多语言原文 = new Dictionary<城墙道具Type, 语言Key>()
    {
        { 城墙道具Type.不动明王阵, new 语言Key(){ 简体中文="不动明王阵", 繁体中文="不動明王陣", 英文="Acala Formation", 日文="不動明王陣", 韩文="부동명왕진", 泰文="ค่ายพระอจละ" } },
        { 城墙道具Type.不周山柱, new 语言Key(){ 简体中文="不周山柱", 繁体中文="不周山柱", 英文="Buzhou Mountain Pillar", 日文="不周山柱", 韩文="부주산주", 泰文="เสาภูเขาปู้โจว" } },
        { 城墙道具Type.不朽魂晶, new 语言Key(){ 简体中文="不朽魂晶", 繁体中文="不朽魂晶", 英文="Immortal Soul Crystal", 日文="不朽魂晶", 韩文="불후혼정", 泰文="ผลึกวิญญาณอมตะ" } },
        { 城墙道具Type.不死木, new 语言Key(){ 简体中文="不死木", 繁体中文="不死木", 英文="Undying Wood", 日文="不死木", 韩文="불사목", 泰文="ไม้อมตะ" } },
        { 城墙道具Type.不灭玄石, new 语言Key(){ 简体中文="不灭玄石", 繁体中文="不滅玄石", 英文="Indestructible Mystic Stone", 日文="不滅玄石", 韩文="불멸현석", 泰文="ศิลาลึกลับไม่รู้สูญ" } },
        { 城墙道具Type.九曲黄河阵, new 语言Key(){ 简体中文="九曲黄河阵", 繁体中文="九曲黃河陣", 英文="Nine-Bend Yellow River Formation", 日文="九曲黄河陣", 韩文="구곡황하진", 泰文="ค่ายแม่น้ำเหลืองเก้าโค้ง" } },
        { 城墙道具Type.初源露, new 语言Key(){ 简体中文="初源露", 繁体中文="初源露", 英文="Primal Dew", 日文="初源露", 韩文="초원로", 泰文="น้ำค้างต้นกำเนิด" } },
        { 城墙道具Type.厚土珠, new 语言Key(){ 简体中文="厚土珠", 繁体中文="厚土珠", 英文="Thick Earth Pearl", 日文="厚土珠", 韩文="후토주", 泰文="ไข่มุกปฐพี" } },
        { 城墙道具Type.不灭岩, new 语言Key(){ 简体中文="反伤岩", 繁体中文="反傷岩", 英文="Retaliation Rock", 日文="反傷岩", 韩文="반상암", 泰文="หินสะท้อนความเสียหาย" } },
        { 城墙道具Type.周天星斗大阵, new 语言Key(){ 简体中文="周天星斗大阵", 繁体中文="周天星斗大陣", 英文="Heavenly Star Formation", 日文="周天星斗大陣", 韩文="주천성두대진", 泰文="ค่ายดาราสวรรค์" } },
        { 城墙道具Type.土灵珠, new 语言Key(){ 简体中文="土灵珠", 繁体中文="土靈珠", 英文="Earth Spirit Pearl", 日文="土霊珠", 韩文="토령주", 泰文="ไข่มุกวิญญาณดิน" } },
        { 城墙道具Type.地髓晶, new 语言Key(){ 简体中文="地髓晶", 繁体中文="地髓晶", 英文="Earth Marrow Crystal", 日文="地髄晶", 韩文="지수정", 泰文="ผลึกแก่นดิน" } },
        { 城墙道具Type.大道本源, new 语言Key(){ 简体中文="大道本源", 繁体中文="大道本源", 英文="Great Dao Origin", 日文="大道本源", 韩文="대도본원", 泰文="ต้นกำเนิดมหาเต๋า" } },
        { 城墙道具Type.天命罗盘, new 语言Key(){ 简体中文="天命罗盘", 繁体中文="天命羅盤", 英文="Destiny Compass", 日文="天命羅盤", 韩文="천명나반", 泰文="เข็มทิศโชคชะตา" } },
        { 城墙道具Type.天机石, new 语言Key(){ 简体中文="天机石", 繁体中文="天機石", 英文="Heavenly Secret Stone", 日文="天機石", 韩文="천기석", 泰文="ศิลาความลับสวรรค์" } },
        { 城墙道具Type.天罡石, new 语言Key(){ 简体中文="天罡石", 繁体中文="天罡石", 英文="Tiangang Stone", 日文="天罡石", 韩文="천강석", 泰文="ศิลาเทียนกัง" } },
        { 城墙道具Type.山河阵盘, new 语言Key(){ 简体中文="山河阵盘", 繁体中文="山河陣盤", 英文="Mountain-River Formation Disk", 日文="山河陣盤", 韩文="산하진반", 泰文="แผ่นค่ายภูผาสายน้ำ" } },
        { 城墙道具Type.星辰沙, new 语言Key(){ 简体中文="星辰沙", 繁体中文="星辰沙", 英文="Star Sand", 日文="星辰沙", 韩文="성신사", 泰文="ทรายดวงดาว" } },
        { 城墙道具Type.星辰铁, new 语言Key(){ 简体中文="星辰铁", 繁体中文="星辰鐵", 英文="Star Iron", 日文="星辰鉄", 韩文="성신철", 泰文="เหล็กดวงดาว" } },
        { 城墙道具Type.永恒之火, new 语言Key(){ 简体中文="永恒之火", 繁体中文="永恆之火", 英文="Eternal Flame", 日文="永恆之火", 韩文="영원지화", 泰文="ไฟนิรันดร์" } },
        { 城墙道具Type.混沌磐石, new 语言Key(){ 简体中文="混沌磐石", 繁体中文="混沌磐石", 英文="Chaos Bedrock", 日文="混沌磐石", 韩文="혼돈반석", 泰文="ศิลาหุนดุน" } },
        { 城墙道具Type.灵兽骨粉, new 语言Key(){ 简体中文="灵兽骨粉", 繁体中文="靈獸骨粉", 英文="Spirit Beast Bone Powder", 日文="霊獣骨粉", 韩文="영수골분", 泰文="ผงกระดูกสัตว์วิญญาณ" } },
        { 城墙道具Type.灵石尘, new 语言Key(){ 简体中文="灵石尘", 繁体中文="靈石塵", 英文="Spirit Stone Dust", 日文="霊石塵", 韩文="영석진", 泰文="ฝุ่นหินวิญญาณ" } },
        { 城墙道具Type.灵藤蔓, new 语言Key(){ 简体中文="灵藤蔓", 繁体中文="靈藤蔓", 英文="Spirit Vine", 日文="霊藤蔓", 韩文="영등만", 泰文="เถาวัลย์วิญญาณ" } },
        { 城墙道具Type.玄武石, new 语言Key(){ 简体中文="玄武石", 繁体中文="玄武石", 英文="Black Tortoise Stone", 日文="玄武石", 韩文="현무석", 泰文="ศิลาเต่าดำ" } },
        { 城墙道具Type.玄黄之气, new 语言Key(){ 简体中文="玄黄之气", 繁体中文="玄黃之氣", 英文="Mystic Yellow Qi", 日文="玄黄之気", 韩文="현황지기", 泰文="ปราณเหวียนหวง" } },
        { 城墙道具Type.百年桃木, new 语言Key(){ 简体中文="百年桃木", 繁体中文="百年桃木", 英文="Century Peachwood", 日文="百年桃木", 韩文="백년도목", 泰文="ไม้ท้อร้อยปี" } },
        { 城墙道具Type.蛟龙骨, new 语言Key(){ 简体中文="蛟龙骨", 繁体中文="蛟龍骨", 英文="Flood Dragon Bone", 日文="蛟龍骨", 韩文="교룡골", 泰文="กระดูกมังกรเจียว" } },
        { 城墙道具Type.血琥珀, new 语言Key(){ 简体中文="血琥珀", 繁体中文="血琥珀", 英文="Blood Amber", 日文="血琥珀", 韩文="혈호박", 泰文="อำพันเลือด" } },
        { 城墙道具Type.轮回印记, new 语言Key(){ 简体中文="轮回印记", 繁体中文="輪迴印記", 英文="Reincarnation Mark", 日文="輪廻印記", 韩文="윤회인기", 泰文="ตราแห่งการเวียนว่ายตายเกิด" } },
        { 城墙道具Type.雷击木, new 语言Key(){ 简体中文="雷击木", 繁体中文="雷擊木", 英文="Lightning-Struck Wood", 日文="雷撃木", 韩文="뇌격목", 泰文="ไม้ถูกสายฟ้า" } },
        { 城墙道具Type.鸿蒙灵根, new 语言Key(){ 简体中文="鸿蒙灵根", 繁体中文="鴻蒙靈根", 英文="Hongmeng Spirit Root", 日文="鴻蒙霊根", 韩文="홍몽영근", 泰文="รากวิญญาณหงเหมิง" } },
    };

    private static readonly Dictionary<语言Type, Dictionary<城墙道具Type, string>> 多语言城墙道具名缓存
        = new Dictionary<语言Type, Dictionary<城墙道具Type, string>>();

    /// <summary>城墙道具名：按当前语言即时返回；简中直接返回原表，其他语言构建后缓存。</summary>
    public static Dictionary<城墙道具Type, string> 多语言城墙道具名Dic
    {
        get
        {
            var lang = PlayerData.S.当前语言;
            if (lang == 语言Type.简体中文) return 城墙道具名Dic;
            if (!多语言城墙道具名缓存.TryGetValue(lang, out var dict))
            {
                dict = new Dictionary<城墙道具Type, string>();
                foreach (var kv in 城墙道具名Dic)
                    dict[kv.Key] = 城墙道具名多语言原文.TryGetValue(kv.Key, out var key) ? 取多语言(key) : kv.Value;
                多语言城墙道具名缓存[lang] = dict;
            }
            return dict;
        }
    }

    public static Dictionary<城墙道具Type, string> 城墙道具名Dic = new Dictionary<城墙道具Type, string>()
    {
        { 城墙道具Type.不动明王阵, "不动明王阵" },
        { 城墙道具Type.不周山柱, "不周山柱" },
        { 城墙道具Type.不朽魂晶, "不朽魂晶" },
        { 城墙道具Type.不死木, "不死木" },
        { 城墙道具Type.不灭玄石, "不灭玄石" },
        { 城墙道具Type.九曲黄河阵, "九曲黄河阵" },
        { 城墙道具Type.初源露, "初源露" },
        { 城墙道具Type.厚土珠, "厚土珠" },
        { 城墙道具Type.不灭岩, "反伤岩" },
        { 城墙道具Type.周天星斗大阵, "周天星斗大阵" },
        { 城墙道具Type.土灵珠, "土灵珠" },
        { 城墙道具Type.地髓晶, "地髓晶" },
        { 城墙道具Type.大道本源, "大道本源" },
        { 城墙道具Type.天命罗盘, "天命罗盘" },
        { 城墙道具Type.天机石, "天机石" },
        { 城墙道具Type.天罡石, "天罡石" },
        { 城墙道具Type.山河阵盘, "山河阵盘" },
        { 城墙道具Type.星辰沙, "星辰沙" },
        { 城墙道具Type.星辰铁, "星辰铁" },
        { 城墙道具Type.永恒之火, "永恒之火" },
        { 城墙道具Type.混沌磐石, "混沌磐石" },
        { 城墙道具Type.灵兽骨粉, "灵兽骨粉" },
        { 城墙道具Type.灵石尘, "灵石尘" },
        { 城墙道具Type.灵藤蔓, "灵藤蔓" },
        { 城墙道具Type.玄武石, "玄武石" },
        { 城墙道具Type.玄黄之气, "玄黄之气" },
        { 城墙道具Type.百年桃木, "百年桃木" },
        { 城墙道具Type.蛟龙骨, "蛟龙骨" },
        { 城墙道具Type.血琥珀, "血琥珀" },
        { 城墙道具Type.轮回印记, "轮回印记" },
        { 城墙道具Type.雷击木, "雷击木" },
        { 城墙道具Type.鸿蒙灵根, "鸿蒙灵根" },
    };

    public static Dictionary<道宝Quality, List<城墙道具Type>> 城墙道具列表Dic = new Dictionary<道宝Quality, List<城墙道具Type>>()
    {
        {
            道宝Quality.混沌至宝, new List<城墙道具Type>
            {
                城墙道具Type.混沌磐石,
                城墙道具Type.大道本源,
                城墙道具Type.鸿蒙灵根,
            }
        },
        {
            道宝Quality.先天至宝, new List<城墙道具Type>
            {
                城墙道具Type.轮回印记,
                城墙道具Type.永恒之火,
                城墙道具Type.玄黄之气,
                城墙道具Type.不周山柱,
                城墙道具Type.不朽魂晶,
            }
        },
        {
            道宝Quality.功德至宝, new List<城墙道具Type>
            {
                城墙道具Type.周天星斗大阵,
                城墙道具Type.天命罗盘,
                城墙道具Type.九曲黄河阵,
                城墙道具Type.不动明王阵,
                城墙道具Type.天罡石,
                城墙道具Type.土灵珠,
                城墙道具Type.不灭玄石,
            }
        },
        {
            道宝Quality.先天灵宝, new List<城墙道具Type>
            {
                城墙道具Type.初源露,
                城墙道具Type.不死木,
                城墙道具Type.厚土珠,
                城墙道具Type.天机石,
                城墙道具Type.山河阵盘,
                城墙道具Type.星辰沙,
                城墙道具Type.星辰铁,
            }
        },
        {
            道宝Quality.后天法宝, new List<城墙道具Type>
            {
                城墙道具Type.雷击木,
                城墙道具Type.血琥珀,
                城墙道具Type.蛟龙骨,
                城墙道具Type.百年桃木,
                城墙道具Type.玄武石,
                城墙道具Type.灵藤蔓,
                城墙道具Type.灵石尘,
                城墙道具Type.灵兽骨粉,
                城墙道具Type.地髓晶,
                城墙道具Type.不灭岩,
            }
        },
    };
    public static Dictionary<城墙道具Type, QualityType> 城墙道具QualityDic = new Dictionary<城墙道具Type, QualityType>()
    {
        { 城墙道具Type.None ,QualityType.黄品},

        { 城墙道具Type.混沌磐石 ,QualityType.荒品},
        { 城墙道具Type.大道本源 ,QualityType.荒品},
        { 城墙道具Type.鸿蒙灵根 ,QualityType.荒品},
        
        { 城墙道具Type.轮回印记 ,QualityType.洪品},
        { 城墙道具Type.永恒之火 ,QualityType.洪品},
        { 城墙道具Type.玄黄之气 ,QualityType.洪品},
        { 城墙道具Type.不周山柱 ,QualityType.洪品},
        { 城墙道具Type.不朽魂晶 ,QualityType.洪品},

        { 城墙道具Type.周天星斗大阵 ,QualityType.宙品},
        { 城墙道具Type.天命罗盘 ,QualityType.宙品},
        { 城墙道具Type.九曲黄河阵 ,QualityType.宙品},
        { 城墙道具Type.不动明王阵,QualityType.宙品},
        { 城墙道具Type.天罡石 ,QualityType.宙品},
        { 城墙道具Type.土灵珠 ,QualityType.宙品},
        { 城墙道具Type.不灭玄石 ,QualityType.宙品},

        { 城墙道具Type.初源露 ,QualityType.宇品},
        { 城墙道具Type.不死木 ,QualityType.宇品},
        { 城墙道具Type.厚土珠 ,QualityType.宇品},
        { 城墙道具Type.天机石 ,QualityType.宇品},
        { 城墙道具Type.山河阵盘 ,QualityType.宇品},
        { 城墙道具Type.星辰沙 ,QualityType.宇品},
        { 城墙道具Type.星辰铁 ,QualityType.宇品},

        { 城墙道具Type.雷击木 ,QualityType.天品},
        { 城墙道具Type.血琥珀 ,QualityType.天品},
        { 城墙道具Type.蛟龙骨 ,QualityType.天品},
        { 城墙道具Type.百年桃木 ,QualityType.天品},
        { 城墙道具Type.玄武石 ,QualityType.天品},
        { 城墙道具Type.灵藤蔓 ,QualityType.天品},
        { 城墙道具Type.灵石尘 ,QualityType.天品},
        { 城墙道具Type.灵兽骨粉 ,QualityType.天品},
        { 城墙道具Type.地髓晶 ,QualityType.天品},
        { 城墙道具Type.不灭岩 ,QualityType.天品},
    };

    public static Dictionary<QualityType, float> 城墙道具升级奖励Dic = new Dictionary<QualityType, float>()
    {
        { QualityType.荒品,300f},
        { QualityType.洪品,100},
        { QualityType.宙品,30f},
        { QualityType.宇品,10f},
        { QualityType.天品,3f},
    };

    public static double Get城墙最大生命值()
    {
        double value = (double)Get城墙基础血量()*属性config.总属性.城墙血量增幅;
        float count = 0;
        foreach (var item in PlayerData.S.城墙道具等级Dic)
        {
            count += 城墙道具升级奖励Dic[城墙道具QualityDic[item.Key]]/100f * item.Value;
        }

        foreach (var item in PlayerData.S.当前装备城墙道具Dic)
        {
            if (城墙道具QualityDic[item.Value] == QualityType.天品)
            {
                if (PlayerData.S.城墙道具等级Dic[item.Value] >= 城墙道具升级List[0])
                {
                    count += 紫橙色道具升级奖励List[0]/100f;
                }
                if (PlayerData.S.城墙道具等级Dic[item.Value] >= 城墙道具升级List[1])
                {
                    count += 紫橙色道具升级奖励List[1]/100f;
                }
                if (PlayerData.S.城墙道具等级Dic[item.Value] >= 城墙道具升级List[2])
                {
                    count += 紫橙色道具升级奖励List[2]/100f;
                }
                if (PlayerData.S.城墙道具等级Dic[item.Value] >= 城墙道具升级List[3])
                {
                    count += 紫橙色道具升级奖励List[3]/100f;
                }
                if (PlayerData.S.城墙道具等级Dic[item.Value] >= 城墙道具升级List[4])
                {
                    count += 紫橙色道具升级奖励List[4]/100f;
                }
            }
        }

        // 城墙最大生命值：float 直返，避免 (int) 在血量超过 21.47 亿时溢出为负
        return value * (1 + count);
    }

    public static long Get城墙防御()
    {
        double value = Get城墙基础防御();
        float count = 0;

        foreach (var item in PlayerData.S.当前装备城墙道具Dic)
        {
            if (城墙道具QualityDic[item.Value] == QualityType.宇品)
            {
                if (PlayerData.S.城墙道具等级Dic[item.Value] >= 城墙道具升级List[0])
                {
                    count += 紫橙色道具升级奖励List[0]/100f;
                }
                if (PlayerData.S.城墙道具等级Dic[item.Value] >= 城墙道具升级List[1])
                {
                    count += 紫橙色道具升级奖励List[1]/100f;
                }
                if (PlayerData.S.城墙道具等级Dic[item.Value] >= 城墙道具升级List[2])
                {
                    count += 紫橙色道具升级奖励List[2]/100f;
                }
                if (PlayerData.S.城墙道具等级Dic[item.Value] >= 城墙道具升级List[3])
                {
                    count += 紫橙色道具升级奖励List[3]/100f;
                }
                if (PlayerData.S.城墙道具等级Dic[item.Value] >= 城墙道具升级List[4])
                {
                    count += 紫橙色道具升级奖励List[4]/100f;
                }
            }
        }

        // 灵植城墙防御增幅：独立乘区
        return (long)(value * (1 + count) * (1f + 属性config.灵植总属性.城墙防御 / 100f));
    }

    public static List<float> 紫橙色道具升级奖励List = new List<float>()
    {
        0.5f,
        1f,
        2f,
        3f,
        5f,
    };
    private static readonly 语言Key 紫色城墙道具升级Info多语言原文 = new 语言Key()
    {
        简体中文="城墙最大生命值增加{0}", 繁体中文="城牆最大生命值增加{0}", 英文="Increases wall max HP by {0}",
        日文="城壁の最大HPが{0}増加", 韩文="성벽 최대 생명력 {0} 증가", 泰文="เพิ่ม HP สูงสุดของกำแพง {0}"
    };

    private static List<string> 构建多语言紫橙色城墙道具升级Info(语言Key key)
    {
        string text = 取多语言(key);
        return new List<string>()
        {
            string.Format(text, HeroConfig.Get技能伤害string(紫橙色道具升级奖励List[0], 1)),
            string.Format(text, HeroConfig.Get技能伤害string(紫橙色道具升级奖励List[1], 1)),
            string.Format(text, HeroConfig.Get技能伤害string(紫橙色道具升级奖励List[2], 1)),
            string.Format(text, HeroConfig.Get技能伤害string(紫橙色道具升级奖励List[3], 1)),
            string.Format(text, HeroConfig.Get技能伤害string(紫橙色道具升级奖励List[4], 1)),
        };
    }

    private static readonly Dictionary<语言Type, List<string>> 多语言紫色城墙道具升级Info缓存
        = new Dictionary<语言Type, List<string>>();

    /// <summary>紫色城墙道具升级信息：按当前语言即时返回；简中直接返回原表，其他语言构建后缓存。</summary>
    public static List<string> 多语言紫色城墙道具升级Info
    {
        get
        {
            var lang = PlayerData.S.当前语言;
            if (lang == 语言Type.简体中文) return 紫色城墙道具升级Info;
            if (!多语言紫色城墙道具升级Info缓存.TryGetValue(lang, out var list))
            {
                list = 构建多语言紫橙色城墙道具升级Info(紫色城墙道具升级Info多语言原文);
                多语言紫色城墙道具升级Info缓存[lang] = list;
            }
            return list;
        }
    }

    public static List<string> 紫色城墙道具升级Info = new List<string>()
    {
        { $"城墙最大生命值增加{HeroConfig.Get技能伤害string(紫橙色道具升级奖励List[0], 1)}" },
        { $"城墙最大生命值增加{HeroConfig.Get技能伤害string(紫橙色道具升级奖励List[1], 1)}" },
        { $"城墙最大生命值增加{HeroConfig.Get技能伤害string(紫橙色道具升级奖励List[2], 1)}" },
        { $"城墙最大生命值增加{HeroConfig.Get技能伤害string(紫橙色道具升级奖励List[3], 1)}" },
        { $"城墙最大生命值增加{HeroConfig.Get技能伤害string(紫橙色道具升级奖励List[4], 1)}" },
    };
    private static readonly 语言Key 橙色城墙道具升级Info多语言原文 = new 语言Key()
    {
        简体中文="城墙防御值增加{0}", 繁体中文="城牆防禦值增加{0}", 英文="Increases wall defense by {0}",
        日文="城壁の防御力が{0}増加", 韩文="성벽 방어력 {0} 증가", 泰文="เพิ่มค่าป้องกันของกำแพง {0}"
    };

    private static readonly Dictionary<语言Type, List<string>> 多语言橙色城墙道具升级Info缓存
        = new Dictionary<语言Type, List<string>>();

    /// <summary>橙色城墙道具升级信息：按当前语言即时返回；简中直接返回原表，其他语言构建后缓存。</summary>
    public static List<string> 多语言橙色城墙道具升级Info
    {
        get
        {
            var lang = PlayerData.S.当前语言;
            if (lang == 语言Type.简体中文) return 橙色城墙道具升级Info;
            if (!多语言橙色城墙道具升级Info缓存.TryGetValue(lang, out var list))
            {
                list = 构建多语言紫橙色城墙道具升级Info(橙色城墙道具升级Info多语言原文);
                多语言橙色城墙道具升级Info缓存[lang] = list;
            }
            return list;
        }
    }

    public static List<string> 橙色城墙道具升级Info = new List<string>()
    {
        { $"城墙防御值增加{HeroConfig.Get技能伤害string(紫橙色道具升级奖励List[0], 1)}" },
        { $"城墙防御值增加{HeroConfig.Get技能伤害string(紫橙色道具升级奖励List[1], 1)}" },
        { $"城墙防御值增加{HeroConfig.Get技能伤害string(紫橙色道具升级奖励List[2], 1)}" },
        { $"城墙防御值增加{HeroConfig.Get技能伤害string(紫橙色道具升级奖励List[3], 1)}" },
        { $"城墙防御值增加{HeroConfig.Get技能伤害string(紫橙色道具升级奖励List[4], 1)}" },
    };
}
