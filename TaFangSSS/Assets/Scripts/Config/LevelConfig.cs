using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using UnityEngine;
using Random = UnityEngine.Random;

public enum 关卡类型
{
    None,
    主线关卡,
    洞天秘境,//突破灵物
    远古遗迹,
    符文之地,
}
public enum 主线关卡Type
{
    None,
    花果山,
    水帘洞,
    蓬莱仙岛,
    五行山,
    
    傲来国,
    高老庄, 
    女儿国,
    小雷音寺,
    
    平顶山,
    火焰山, 
    芭蕉洞,
    流沙河,
    
    狮驼岭,
    东海龙宫,
    冥府,
    
    南天门,
    瑶池仙境,
    斩妖台,
    御马监,
    蟠桃园,
    兜率宫,
    紫微宫,
    昊天殿,
    
    登天路,//24
    欲界天,
    色界天,
    无色天,
    四梵天,
    上清境禹余天,
    玉清境清微天,
    太清境大赤天,
    大罗天,
    
    混沌虚空,
    
    须弥宫,
    娲皇宫,
    碧游宫,
    玉虚宫,
    八景宫,
}
public class LevelDiaoLuo
{
    public long maxCount;
    public long minCount;
    public PropType PropType;
}

public class minmax
{
    public float min;
    public float max;
}

public class SmallLevelInfo
{
    public int NormalMonsterCount;
    public float CreateNormalMonsterTime;
    public int EliteMonsterCount;
}

public class 洞天关卡胜利奖励
{
    public long 灵魂;
    public List<灵物item> List;
}
public class 普通关卡胜利奖励
{
    public long 灵魂;
    public long 射手经验值;
    public long 法师经验值;
    public long 战士经验值;
    public long 辅助经验值;
    public long 控制经验值;
    public long 衣服锻造石;
    public long 鞋子锻造石;
    public long 头盔锻造石;
    public long 项链锻造石;
    public long 戒指锻造石;
    public long 护手锻造石;
    public long 高级招募卷;
    public long 招募卷;
    public long 洗练石;
}

public enum 秘境type
{
    None,
    洞天福地,
    通天塔,
    紫霄宫,
    九幽血海,
    世界树,
    远古遗迹,
    符文之地,
    三十三重天,
}
public class 主线关卡掉落
{
    public float 洗练石;
    public float 招募卷;
    public float 高级招募卷;
    public float 职业经验;
    public float 锻造石;
    public int 法器材料阶数;//法器材料和仙石默认掉落1个
    public float 法器材料数量;
    public int 仙石掉落阶数;
    public int 仙石掉落数量;
    public float 轮回石数量;
    public float 气运;
    public float 灵魂;
}
public class LevelConfig : MonoBehaviour
{
    public static 主线关卡掉落 Get主线关卡掉落(主线关卡Type 主线关卡Type,int 层数)
    {
        主线关卡掉落 主线关卡掉落 = new 主线关卡掉落();
        主线关卡掉落.洗练石 = Get主线关卡洗练石(主线关卡Type,层数);
        主线关卡掉落.招募卷 = Get主线关卡招募卷数量();
        主线关卡掉落.高级招募卷 = 1;
        主线关卡掉落.职业经验 = Get主线关卡职业经验(主线关卡Type,层数);
        主线关卡掉落.法器材料阶数 = Get主线法器仙石阶数(主线关卡Type,层数);
        主线关卡掉落.法器材料数量 = Get主线法器材料数量(主线关卡Type,层数);
        主线关卡掉落.仙石掉落阶数 = Get主线法器仙石阶数(主线关卡Type,层数);
        主线关卡掉落.仙石掉落数量 = Get主线关卡仙石数量();
        主线关卡掉落.轮回石数量 = Get主线关卡轮回石(主线关卡Type,层数);
        主线关卡掉落.气运 = Get主线关卡气运(主线关卡Type,层数);
        主线关卡掉落.灵魂 = Get主线灵魂数量(主线关卡Type, 层数);
        主线关卡掉落.锻造石 = Get主线关卡锻造石(主线关卡Type, 层数);
        主线关卡掉落.高级招募卷 = Get主线关卡高级招募卷数量();
        return 主线关卡掉落;
    }
    public static 关卡类型 当前关卡类型 = 关卡类型.主线关卡;
    public static 主线关卡Type 当前主线关卡Type = 主线关卡Type.花果山;
    public static QualityType 当前洞天QualityType = QualityType.黄品;
    public static 神物Type 当前神物Type = 神物Type.最终伤害;
    public static 符文之地Type 当前符文之地Type = 符文之地Type.青木林;


    public static int 战斗混沌虚空层数 = 1;
    public static int 战斗须弥宫层数 = 1;
    public static int 战斗娲皇宫层数 = 1;
    public static int 战斗八景宫层数 = 1;
    public static int 战斗玉虚宫层数 = 1;
    public static int 战斗碧游宫层数 = 1;


    public static Dictionary<秘境type, 主线关卡Type> 秘境解锁Dic = new Dictionary<秘境type, 主线关卡Type>()
    {
        { 秘境type.洞天福地, 主线关卡Type.花果山 },
        { 秘境type.紫霄宫, 主线关卡Type.水帘洞 },
        { 秘境type.通天塔, 主线关卡Type.五行山 },
        { 秘境type.九幽血海, 主线关卡Type.火焰山 },
        { 秘境type.世界树, 主线关卡Type.女儿国 },
        { 秘境type.远古遗迹, 主线关卡Type.流沙河 },
        { 秘境type.符文之地, 主线关卡Type.东海龙宫 },
        { 秘境type.三十三重天, 主线关卡Type.昊天殿 },
    };
    public static Dictionary<主线关卡Type, int> 主线关卡通关奖励Dic = new Dictionary<主线关卡Type, int>()
    {
        { 主线关卡Type.花果山, 5 },
        { 主线关卡Type.水帘洞, 5 },
        { 主线关卡Type.蓬莱仙岛, 10 },
        { 主线关卡Type.五行山, 10 },
        { 主线关卡Type.傲来国, 15 },
        { 主线关卡Type.高老庄, 15 },
        { 主线关卡Type.女儿国, 20 },
        { 主线关卡Type.小雷音寺, 20 },
        { 主线关卡Type.平顶山, 25 },
        { 主线关卡Type.火焰山, 25 },
        { 主线关卡Type.芭蕉洞, 30 },
        { 主线关卡Type.流沙河, 30 },
        { 主线关卡Type.狮驼岭, 35 },
        { 主线关卡Type.东海龙宫,35 },
        { 主线关卡Type.冥府,40 },
        { 主线关卡Type.南天门, 40 },
        { 主线关卡Type.瑶池仙境, 40 },
        { 主线关卡Type.斩妖台, 45 },
        { 主线关卡Type.御马监, 45 },
        { 主线关卡Type.蟠桃园, 50 },
        { 主线关卡Type.兜率宫, 50 },
        { 主线关卡Type.紫微宫, 55 },
        { 主线关卡Type.昊天殿, 55 },
        
        { 主线关卡Type.登天路, 60 },
        { 主线关卡Type.欲界天, 60 },
        { 主线关卡Type.色界天, 65 },
        { 主线关卡Type.无色天, 65 },
        { 主线关卡Type.四梵天, 65 },
        { 主线关卡Type.玉清境清微天, 70 },
        { 主线关卡Type.上清境禹余天, 70 },
        { 主线关卡Type.太清境大赤天, 70 },
        { 主线关卡Type.大罗天, 80 },
        { 主线关卡Type.混沌虚空, 0 },
        { 主线关卡Type.娲皇宫, 0 },
        { 主线关卡Type.须弥宫, 0 },
        { 主线关卡Type.碧游宫, 0 },
        { 主线关卡Type.八景宫, 0 },
        { 主线关卡Type.玉虚宫, 0 },
    };
    public static Dictionary<主线关卡Type, JingJieType> 主线关卡境界Dic = new Dictionary<主线关卡Type, JingJieType>()
    {
        { 主线关卡Type.花果山, JingJieType.练气 },
        { 主线关卡Type.水帘洞, JingJieType.练气 }, 
        { 主线关卡Type.蓬莱仙岛, JingJieType.筑基 },
        { 主线关卡Type.五行山, JingJieType.筑基 },
        { 主线关卡Type.傲来国, JingJieType.金丹 },
        { 主线关卡Type.高老庄, JingJieType.金丹 },
        { 主线关卡Type.女儿国, JingJieType.元婴 },
        { 主线关卡Type.小雷音寺, JingJieType.元婴 },
        { 主线关卡Type.平顶山, JingJieType.化神 },
        { 主线关卡Type.火焰山, JingJieType.化神 },
        { 主线关卡Type.芭蕉洞, JingJieType.合体 },
        { 主线关卡Type.流沙河, JingJieType.合体 },
        { 主线关卡Type.狮驼岭, JingJieType.大乘 },
        { 主线关卡Type.东海龙宫,JingJieType.大乘 },
        { 主线关卡Type.冥府, JingJieType.大乘 },
        
        { 主线关卡Type.南天门, JingJieType.天仙 },
        { 主线关卡Type.瑶池仙境, JingJieType.天仙 },
        { 主线关卡Type.斩妖台, JingJieType.天仙 },
        
        
        { 主线关卡Type.御马监, JingJieType.玄仙 },
        { 主线关卡Type.蟠桃园, JingJieType.玄仙 },
        
        
        { 主线关卡Type.兜率宫, JingJieType.金仙 },
        { 主线关卡Type.紫微宫, JingJieType.金仙 },
        { 主线关卡Type.昊天殿, JingJieType.金仙 },
        
        { 主线关卡Type.登天路, JingJieType.太乙金仙 },
        { 主线关卡Type.欲界天, JingJieType.太乙金仙 },
        { 主线关卡Type.色界天, JingJieType.大罗金仙 },
        { 主线关卡Type.无色天, JingJieType.大罗金仙 },
        { 主线关卡Type.四梵天, JingJieType.大罗金仙 },
        { 主线关卡Type.玉清境清微天, JingJieType.准圣 },
        { 主线关卡Type.上清境禹余天, JingJieType.准圣 },
        { 主线关卡Type.太清境大赤天, JingJieType.准圣 },
        { 主线关卡Type.大罗天, JingJieType.圣人 },
        { 主线关卡Type.混沌虚空, JingJieType.太乙金仙 },
        
        { 主线关卡Type.须弥宫, JingJieType.大罗金仙 },
        { 主线关卡Type.娲皇宫, JingJieType.大罗金仙 },
        { 主线关卡Type.碧游宫, JingJieType.准圣 },
        { 主线关卡Type.玉虚宫, JingJieType.准圣 },
        { 主线关卡Type.八景宫, JingJieType.准圣 },
    };
    public static Dictionary<主线关卡Type, float> 主线关卡灵魂Dic = new Dictionary<主线关卡Type, float>()
    {
        { 主线关卡Type.花果山, 100 },
        { 主线关卡Type.水帘洞, 120 }, 
        { 主线关卡Type.蓬莱仙岛, 150 },
        { 主线关卡Type.五行山, 180 },
        { 主线关卡Type.傲来国, 230 },
        { 主线关卡Type.高老庄, 280 },
        { 主线关卡Type.女儿国, 350 },
        { 主线关卡Type.小雷音寺, 420 },
        { 主线关卡Type.平顶山, 500 },
        { 主线关卡Type.火焰山, 600 },
        { 主线关卡Type.芭蕉洞, 700 },
        { 主线关卡Type.流沙河, 850 },
        { 主线关卡Type.狮驼岭, 1000 },
        { 主线关卡Type.东海龙宫,1200 },
        { 主线关卡Type.冥府, 1400 },
        
        { 主线关卡Type.南天门, 1600 },
        { 主线关卡Type.瑶池仙境, 1800 },
        { 主线关卡Type.斩妖台, 2000 },
        
        
        { 主线关卡Type.御马监, 2300 },
        { 主线关卡Type.蟠桃园, 2600 },
        
        
        { 主线关卡Type.兜率宫, 3000 },
        { 主线关卡Type.紫微宫, 3500 },
        { 主线关卡Type.昊天殿, 4000 },
    };
    public static Dictionary<主线关卡Type, float> 主线关卡法器材料数量Dic = new Dictionary<主线关卡Type, float>()
    {
        { 主线关卡Type.花果山, 1 },
        { 主线关卡Type.水帘洞, 2 }, 
        { 主线关卡Type.蓬莱仙岛, 3 },
        { 主线关卡Type.五行山, 4 },
        { 主线关卡Type.傲来国, 1 },
        { 主线关卡Type.高老庄, 2 },
        { 主线关卡Type.女儿国, 3 },
        { 主线关卡Type.小雷音寺, 4 },
        { 主线关卡Type.平顶山, 1 },
        { 主线关卡Type.火焰山, 2 },
        { 主线关卡Type.芭蕉洞, 3 },
        { 主线关卡Type.流沙河, 4 },
        { 主线关卡Type.狮驼岭, 1 },
        { 主线关卡Type.东海龙宫,2 },
        { 主线关卡Type.冥府, 3 },
        
        { 主线关卡Type.南天门, 4 },
        { 主线关卡Type.瑶池仙境, 5 },
        { 主线关卡Type.斩妖台, 6 },
        
        
        { 主线关卡Type.御马监, 1 },
        { 主线关卡Type.蟠桃园, 2 },
        
        
        { 主线关卡Type.兜率宫, 3 },
        { 主线关卡Type.紫微宫, 4 },
        { 主线关卡Type.昊天殿, 5 },
    };
   public static Dictionary<主线关卡Type, string> 主线关卡介绍Dic = new Dictionary<主线关卡Type, string>()
{
    { 主线关卡Type.花果山, "美猴王诞生之地，十洲之祖脉，三岛之来龙。群山叠翠，灵猴嬉戏，仙气缭绕，孕育天地灵根之处。" },
    { 主线关卡Type.水帘洞, "花果山福地，水帘洞洞天。飞瀑倒挂，隐有石室，乃齐天大圣昔日称王之所，内有石桌石椅，别有洞天。" },
    { 主线关卡Type.蓬莱仙岛, "东海三仙山之一，琼楼玉宇，遍地灵芝。岛上白鹤飞舞，仙雾弥漫，乃海外仙人聚居修行的清静圣地。" },
    { 主线关卡Type.五行山, "如来五指所化神山，分金木水火土五形。山下压有神猴，仅露头颅，山势险峻，上有镇压封印之贴。" },
    { 主线关卡Type.傲来国, "东胜神洲海外小国，花果山近邻。国中百姓以渔猎为生，市井喧嚣，常闻海上仙山奇闻异事。" },
    { 主线关卡Type.高老庄, "乌斯藏国富庶庄园，庄主高太公宅邸。良田千顷，屋舍俨然，因猪妖入赘一事而名扬四海。" },
    { 主线关卡Type.女儿国, "西梁女国，一国尽是红粉。城中街道繁华，女子当政，民风奇特，城外有子母河，饮者皆孕。" },
    { 主线关卡Type.小雷音寺, "黄眉怪幻化之小西天，庙宇巍峨，禅音阵阵，实则处处陷阱。内有金铙、人种袋等佛门法宝。" },
    { 主线关卡Type.平顶山, "山脉连绵，峰峦如削，山上松柏苍翠，山中藏有莲花洞。金角银角二妖据守此山，拦路索宝。" },
    { 主线关卡Type.火焰山, "八百里火焰，无春无秋，四季皆热。赤地千里，寸草不生，唯有铁扇公主之宝扇可灭此烈火。" },
    { 主线关卡Type.芭蕉洞, "翠云山深处幽洞，铁扇公主修炼洞府。洞前芭蕉茂密，洞内阴凉幽静，藏有先天至宝芭蕉扇。" },
    { 主线关卡Type.流沙河, "八百余里宽，鹅毛浮不起，芦花定底沉。弱水三千，汹涌澎湃，河中隐有妖魔兴风作浪。" },
    { 主线关卡Type.狮驼岭, "八百里狮驼岭，白骨嶙峋，妖气冲天。青狮、白象、大鹏三魔在此结盟，为西天路上最凶险之地。" },
    { 主线关卡Type.东海龙宫, "水晶宫中明珠闪烁，珊瑚成林。龙王敖广坐镇于此，藏有如意金箍棒定海神针，虾兵蟹将无数。" },
    { 主线关卡Type.冥府, "幽暗地界，阴风阵阵，鬼门关后便是幽冥地府。内有判官生死簿，十殿阎罗执掌生死轮回。" },

    // ==================== 天庭篇（凌霄宝殿十大关） ====================
    { 主线关卡Type.南天门, "天庭正南门户，巍峨凌云，金瓦流光。四大天王分守四方，门内瑞气千条，门外红尘万丈，凡圣自此隔绝。" },
    { 主线关卡Type.瑶池仙境, "王母娘娘瑶池胜境，碧波万顷，莲开并蒂。蟠桃灵根遍植园中，三千年一熟，霞光瑞霭，仙乐飘飘。" },
    { 主线关卡Type.斩妖台, "天庭刑戮之地，阴煞之气凝而不散。台上悬刀斧剑戟，诛仙斩妖，昔日齐天大圣曾被缚于此，雷霆加身而不灭。" },
    { 主线关卡Type.御马监, "天马监养之所，槽枥整齐，草料丰足。千匹天马膘肥体壮，行空踏云，乃天庭骑兵之根本，昔有齐天大圣任弼马温。" },
    { 主线关卡Type.蟠桃园, "瑶池畔千株蟠桃灵树，枝繁叶茂，桃实累累。前中后三园各分品级，九千年一熟者食之可与天地同寿。" },
    { 主线关卡Type.兜率宫, "离恨天太上老君炼丹圣宫，八卦炉中六丁神火日夜不熄。宫中藏有紫金红葫芦、羊脂玉净瓶等先天灵宝。" },
    { 主线关卡Type.紫微宫, "中天北极紫微大帝之宫阙，星辉万点，紫气盘绕。宫内壁画周天星斗图，暗合星辰运转之玄机。" },
    { 主线关卡Type.昊天殿, "玉皇大帝御前正殿，九龙金柱撑天而立，牌匾高悬昊天金阙。殿内威严赫赫，乃三界权力中枢所在。" },

    // ==================== 登天路 & 六重天/四重天/三清境/大罗天 ====================
    { 主线关卡Type.登天路, "凡间通往天庭的玄虚天梯，九千九百九十九级石阶，直插云霄。沿路云雾翻滚，罡风凛冽，时有雷劫降下，考验登天者道心。" },

    { 主线关卡Type.欲界天, "六重天之下第一层天，众生欲念交织所化。云霞之中隐现琼台楼阁，但声色犬马之幻象丛生，心境不坚者易沉沦其中。" },
    { 主线关卡Type.色界天, "六重天之中层天域，形色具足而离欲清净。天光流彩，宝树成行，居住于此者已断粗重烦恼，唯余微细色相执著。" },
    { 主线关卡Type.无色天, "六重天之极高处，无形无色，空寂玄妙。四维上下唯有虚明灵光，身处其中如入太虚，需凭纯粹定力方可立足。" },
    { 主线关卡Type.四梵天, "超越六重天之上的四层圣境，分别为无烦天、无热天、善见天、善现天。此间天人已近解脱，身光自照，寿量极长。" },

    { 主线关卡Type.上清境禹余天, "三清境之首，灵宝天尊道场。余气化为紫霞，仙鹤衔芝，灵兽奔走，道法自然演化万物生机。" },
    { 主线关卡Type.玉清境清微天, "三清境之中，元始天尊所居。元气未分，混沌初开之象，玄光流转不息。此地无形无相，唯有大道真意弥漫。" },
    { 主线关卡Type.太清境大赤天, "三清境之末，圣人老子治所。赤光笼罩，丹气缭绕，天地炉鼎隐现其中，万物皆在此炼化归真。" },

    { 主线关卡Type.大罗天, "三界最高之玄境，包罗万象，超越一切时空。弥罗宫屹立于虚无之中，金光万道，乃圣贤最终归宿，得道者方至之地。" },
    
    { 主线关卡Type.混沌虚空, "大罗天外至深至玄之境，非天非地，非有非无。此处无光无暗，无始无终，只有一片原初的混沌之气翻涌不息。" },
    
    { 主线关卡Type.娲皇宫, "圣母遗迹，五色神石补天处。造化之气氤氲不散，万物在此孕生。入宫者可见天裂旧痕，得造化之力者能塑灵造物。" },
    { 主线关卡Type.须弥宫, "佛门至高圣地，藏纳亿万经卷于须弥芥子之间。梵音洗心，莲台证道，一念顿悟可登菩提，亦可视作佛国入口。" },
    { 主线关卡Type.玉虚宫, "阐教祖庭，玉清仙光照彻寰宇。三宝如意高悬演算天机，宫中玉阶千级，登顶者方可聆听元始真言，习得阐教正统仙法。" },
    { 主线关卡Type.碧游宫, "截教道场，万仙来朝听讲大道。宫门大开，有教无类，无论披毛戴角皆可入内。截一线生机于绝境，悟者可得通天教主真传。" },
    { 主线关卡Type.八景宫, "道祖清修之道场，八景玄光映照诸天万象。宫中无岁月，一炷香间可参无为大道，悟透者得道祖一缕玄机。" },
};

public static Dictionary<洞天关卡Item, SmallLevelInfo> 洞天LevelInfos = new Dictionary<洞天关卡Item, SmallLevelInfo>()
{
    {
        new 洞天关卡Item() { JingJieType = JingJieType.练气, qualityType = QualityType.黄品 },
        new SmallLevelInfo() { NormalMonsterCount = 30, CreateNormalMonsterTime = 1.5f, EliteMonsterCount = 1 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.练气, qualityType = QualityType.玄品 },
        new SmallLevelInfo() { NormalMonsterCount = 50, CreateNormalMonsterTime = 1.2f, EliteMonsterCount = 1 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.练气, qualityType = QualityType.地品 },
        new SmallLevelInfo() { NormalMonsterCount = 80, CreateNormalMonsterTime = 1f, EliteMonsterCount = 1 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.练气, qualityType = QualityType.天品 },
        new SmallLevelInfo() { NormalMonsterCount = 120, CreateNormalMonsterTime = 0.8f, EliteMonsterCount = 1 }
    },
    
    {
        new 洞天关卡Item() { JingJieType = JingJieType.练气, qualityType = QualityType.宇品 },
        new SmallLevelInfo() { NormalMonsterCount = 180, CreateNormalMonsterTime = 0.6f, EliteMonsterCount = 1 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.练气, qualityType = QualityType.宙品 },
        new SmallLevelInfo() { NormalMonsterCount = 250, CreateNormalMonsterTime = 0.4f, EliteMonsterCount = 1 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.练气, qualityType = QualityType.洪品 },
        new SmallLevelInfo() { NormalMonsterCount = 350, CreateNormalMonsterTime = 0.25f, EliteMonsterCount = 1 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.练气, qualityType = QualityType.荒品 },
        new SmallLevelInfo() { NormalMonsterCount = 500, CreateNormalMonsterTime = 0.15f, EliteMonsterCount = 1 }
    },
    
    
    
   
    {
        new 洞天关卡Item() { JingJieType = JingJieType.筑基, qualityType = QualityType.黄品 },
        new SmallLevelInfo() { NormalMonsterCount = 50, CreateNormalMonsterTime = 1.2f, EliteMonsterCount = 1 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.筑基, qualityType = QualityType.玄品 },
        new SmallLevelInfo() { NormalMonsterCount = 80, CreateNormalMonsterTime = 1.1f, EliteMonsterCount = 2 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.筑基, qualityType = QualityType.地品 },
        new SmallLevelInfo() { NormalMonsterCount = 120, CreateNormalMonsterTime = 1f, EliteMonsterCount = 3 }
    },
    
    {
        new 洞天关卡Item() { JingJieType = JingJieType.筑基, qualityType = QualityType.天品 },
        new SmallLevelInfo() { NormalMonsterCount = 180, CreateNormalMonsterTime = 0.8f, EliteMonsterCount = 4 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.筑基, qualityType = QualityType.宇品 },
        new SmallLevelInfo() { NormalMonsterCount = 250, CreateNormalMonsterTime = 0.5f, EliteMonsterCount = 5 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.筑基, qualityType = QualityType.宙品 },
        new SmallLevelInfo() { NormalMonsterCount = 350, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 6 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.筑基, qualityType = QualityType.洪品 },
        new SmallLevelInfo() { NormalMonsterCount = 450, CreateNormalMonsterTime = 0.2f, EliteMonsterCount = 7 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.筑基, qualityType = QualityType.荒品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.15f, EliteMonsterCount = 8 }
    },
    
    
    
    {
        new 洞天关卡Item() { JingJieType = JingJieType.金丹, qualityType = QualityType.黄品 },
        new SmallLevelInfo() { NormalMonsterCount = 80, CreateNormalMonsterTime = 1f, EliteMonsterCount = 2 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.金丹, qualityType = QualityType.玄品 },
        new SmallLevelInfo() { NormalMonsterCount = 120, CreateNormalMonsterTime = 0.8f, EliteMonsterCount = 3 }
    },
    
    {
        new 洞天关卡Item() { JingJieType = JingJieType.金丹, qualityType = QualityType.地品 },
        new SmallLevelInfo() { NormalMonsterCount = 180, CreateNormalMonsterTime = 0.7f, EliteMonsterCount = 4 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.金丹, qualityType = QualityType.天品 },
        new SmallLevelInfo() { NormalMonsterCount = 250, CreateNormalMonsterTime = 0.4f, EliteMonsterCount = 5 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.金丹, qualityType = QualityType.宇品 },
        new SmallLevelInfo() { NormalMonsterCount = 350, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 6 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.金丹, qualityType = QualityType.宙品 },
        new SmallLevelInfo() { NormalMonsterCount = 450, CreateNormalMonsterTime = 0.25f, EliteMonsterCount = 7 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.金丹, qualityType = QualityType.洪品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.15f, EliteMonsterCount = 8 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.金丹, qualityType = QualityType.荒品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.15f, EliteMonsterCount = 9 }
    },
    
    
    
    {
        new 洞天关卡Item() { JingJieType = JingJieType.元婴, qualityType = QualityType.黄品 },
        new SmallLevelInfo() { NormalMonsterCount = 120, CreateNormalMonsterTime = 0.8f, EliteMonsterCount = 3 }
    },
    
    {
        new 洞天关卡Item() { JingJieType = JingJieType.元婴, qualityType = QualityType.玄品 },
        new SmallLevelInfo() { NormalMonsterCount = 180, CreateNormalMonsterTime = 0.7f, EliteMonsterCount = 4 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.元婴, qualityType = QualityType.地品 },
        new SmallLevelInfo() { NormalMonsterCount = 250, CreateNormalMonsterTime = 0.4f, EliteMonsterCount = 5 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.元婴, qualityType = QualityType.天品 },
        new SmallLevelInfo() { NormalMonsterCount = 350, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 6 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.元婴, qualityType = QualityType.宇品 },
        new SmallLevelInfo() { NormalMonsterCount = 450, CreateNormalMonsterTime = 0.25f, EliteMonsterCount = 7 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.元婴, qualityType = QualityType.宙品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.2f, EliteMonsterCount = 8 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.元婴, qualityType = QualityType.洪品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.15f, EliteMonsterCount = 9 }
    },
    
    {
        new 洞天关卡Item() { JingJieType = JingJieType.元婴, qualityType = QualityType.荒品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.15f, EliteMonsterCount = 10 }
    },
    
    
    
    
    
    
    
    {
        new 洞天关卡Item() { JingJieType = JingJieType.化神, qualityType = QualityType.黄品 },
        new SmallLevelInfo() { NormalMonsterCount = 180, CreateNormalMonsterTime = 0.6f, EliteMonsterCount = 4 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.化神, qualityType = QualityType.玄品 },
        new SmallLevelInfo() { NormalMonsterCount = 250, CreateNormalMonsterTime = 0.5f, EliteMonsterCount = 5 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.化神, qualityType = QualityType.地品 },
        new SmallLevelInfo() { NormalMonsterCount = 350, CreateNormalMonsterTime = 0.4f, EliteMonsterCount = 6 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.化神, qualityType = QualityType.天品 },
        new SmallLevelInfo() { NormalMonsterCount = 450, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 7 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.化神, qualityType = QualityType.宇品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.25f, EliteMonsterCount = 8 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.化神, qualityType = QualityType.宙品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.2f, EliteMonsterCount = 9 }
    },
    
    {
        new 洞天关卡Item() { JingJieType = JingJieType.化神, qualityType = QualityType.洪品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.15f, EliteMonsterCount = 10 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.化神, qualityType = QualityType.荒品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.15f, EliteMonsterCount = 11 }
    },
    
    
    
    
    
    
    {
        new 洞天关卡Item() { JingJieType = JingJieType.合体, qualityType = QualityType.黄品 },
        new SmallLevelInfo() { NormalMonsterCount = 250, CreateNormalMonsterTime = 0.5f, EliteMonsterCount = 5 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.合体, qualityType = QualityType.玄品 },
        new SmallLevelInfo() { NormalMonsterCount = 350, CreateNormalMonsterTime = 0.4f, EliteMonsterCount = 6 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.合体, qualityType = QualityType.地品 },
        new SmallLevelInfo() { NormalMonsterCount = 450, CreateNormalMonsterTime = 0.4f, EliteMonsterCount = 7 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.合体, qualityType = QualityType.天品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 8 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.合体, qualityType = QualityType.宇品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.25f, EliteMonsterCount = 9 }
    },
    
    {
        new 洞天关卡Item() { JingJieType = JingJieType.合体, qualityType = QualityType.宙品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.2f, EliteMonsterCount = 10 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.合体, qualityType = QualityType.洪品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.15f, EliteMonsterCount = 11 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.合体, qualityType = QualityType.荒品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.15f, EliteMonsterCount = 12 }
    },
    
    
    
    
    
    
    
    {
        new 洞天关卡Item() { JingJieType = JingJieType.大乘, qualityType = QualityType.黄品 },
        new SmallLevelInfo() { NormalMonsterCount = 350, CreateNormalMonsterTime = 0.4f, EliteMonsterCount = 6 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.大乘, qualityType = QualityType.玄品 },
        new SmallLevelInfo() { NormalMonsterCount = 450, CreateNormalMonsterTime = 0.4f, EliteMonsterCount = 7 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.大乘, qualityType = QualityType.地品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 8 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.大乘, qualityType = QualityType.天品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 9 }
    },
    
    {
        new 洞天关卡Item() { JingJieType = JingJieType.大乘, qualityType = QualityType.宇品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.25f, EliteMonsterCount = 10 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.大乘, qualityType = QualityType.宙品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.2f, EliteMonsterCount = 11 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.大乘, qualityType = QualityType.洪品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.15f, EliteMonsterCount = 12 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.大乘, qualityType = QualityType.荒品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.15f, EliteMonsterCount = 13 }
    },
    
    
    
    
    
    {
        new 洞天关卡Item() { JingJieType = JingJieType.天仙, qualityType = QualityType.黄品 },
        new SmallLevelInfo() { NormalMonsterCount = 450, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 7 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.天仙, qualityType = QualityType.玄品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 8 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.天仙, qualityType = QualityType.地品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 9 }
    },
    
    {
        new 洞天关卡Item() { JingJieType = JingJieType.天仙, qualityType = QualityType.天品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 10 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.天仙, qualityType = QualityType.宇品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.25f, EliteMonsterCount = 11 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.天仙, qualityType = QualityType.宙品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.2f, EliteMonsterCount = 12 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.天仙, qualityType = QualityType.洪品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.15f, EliteMonsterCount = 13 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.天仙, qualityType = QualityType.荒品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.15f, EliteMonsterCount = 14 }
    },
    
    
    
    
    
    
    {
        new 洞天关卡Item() { JingJieType = JingJieType.玄仙, qualityType = QualityType.黄品 },
        new SmallLevelInfo() { NormalMonsterCount = 450, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 7 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.玄仙, qualityType = QualityType.玄品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 8 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.玄仙, qualityType = QualityType.地品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 9 }
    },
    
    {
        new 洞天关卡Item() { JingJieType = JingJieType.玄仙, qualityType = QualityType.天品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.2f, EliteMonsterCount = 10 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.玄仙, qualityType = QualityType.宇品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.15f, EliteMonsterCount = 11 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.玄仙, qualityType = QualityType.宙品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.15f, EliteMonsterCount = 12 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.玄仙, qualityType = QualityType.洪品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.15f, EliteMonsterCount = 13 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.玄仙, qualityType = QualityType.荒品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.15f, EliteMonsterCount = 14 }
    },
    
    
    
    
    
    {
        new 洞天关卡Item() { JingJieType = JingJieType.金仙, qualityType = QualityType.黄品 },
        new SmallLevelInfo() { NormalMonsterCount = 450, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 7 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.金仙, qualityType = QualityType.玄品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 8 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.金仙, qualityType = QualityType.地品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.2f, EliteMonsterCount = 9 }
    },
    
    {
        new 洞天关卡Item() { JingJieType = JingJieType.金仙, qualityType = QualityType.天品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.15f, EliteMonsterCount = 10 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.金仙, qualityType = QualityType.宇品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.15f, EliteMonsterCount = 11 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.金仙, qualityType = QualityType.宙品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.15f, EliteMonsterCount = 12 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.金仙, qualityType = QualityType.洪品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.15f, EliteMonsterCount = 13 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.金仙, qualityType = QualityType.荒品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.15f, EliteMonsterCount = 14 }
    },
    
    
    
    
    {
        new 洞天关卡Item() { JingJieType = JingJieType.太乙金仙, qualityType = QualityType.黄品 },
        new SmallLevelInfo() { NormalMonsterCount = 450, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 7 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.太乙金仙, qualityType = QualityType.玄品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 8 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.太乙金仙, qualityType = QualityType.地品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 9 }
    },
    
    {
        new 洞天关卡Item() { JingJieType = JingJieType.太乙金仙, qualityType = QualityType.天品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 10 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.太乙金仙, qualityType = QualityType.宇品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 11 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.太乙金仙, qualityType = QualityType.宙品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 12 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.太乙金仙, qualityType = QualityType.洪品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 13 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.太乙金仙, qualityType = QualityType.荒品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 14 }
    },
    
    
    
    
    {
        new 洞天关卡Item() { JingJieType = JingJieType.大罗金仙, qualityType = QualityType.黄品 },
        new SmallLevelInfo() { NormalMonsterCount = 450, CreateNormalMonsterTime = 0.4f, EliteMonsterCount = 7 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.大罗金仙, qualityType = QualityType.玄品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 8 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.大罗金仙, qualityType = QualityType.地品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 9 }
    },
    
    {
        new 洞天关卡Item() { JingJieType = JingJieType.大罗金仙, qualityType = QualityType.天品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 10 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.大罗金仙, qualityType = QualityType.宇品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 11 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.大罗金仙, qualityType = QualityType.宙品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 12 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.大罗金仙, qualityType = QualityType.洪品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 13 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.大罗金仙, qualityType = QualityType.荒品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 14 }
    },
    
    
    
    
    
    
    {
        new 洞天关卡Item() { JingJieType = JingJieType.准圣, qualityType = QualityType.黄品 },
        new SmallLevelInfo() { NormalMonsterCount = 450, CreateNormalMonsterTime = 0.4f, EliteMonsterCount = 7 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.准圣, qualityType = QualityType.玄品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 8 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.准圣, qualityType = QualityType.地品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 9 }
    },
    
    {
        new 洞天关卡Item() { JingJieType = JingJieType.准圣, qualityType = QualityType.天品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 10 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.准圣, qualityType = QualityType.宇品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 11 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.准圣, qualityType = QualityType.宙品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 12 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.准圣, qualityType = QualityType.洪品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 13 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.准圣, qualityType = QualityType.荒品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 14 }
    },
    
    
    
    
    
    {
        new 洞天关卡Item() { JingJieType = JingJieType.圣人, qualityType = QualityType.黄品 },
        new SmallLevelInfo() { NormalMonsterCount = 450, CreateNormalMonsterTime = 0.4f, EliteMonsterCount = 7 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.圣人, qualityType = QualityType.玄品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 8 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.圣人, qualityType = QualityType.地品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 9 }
    },
    
    {
        new 洞天关卡Item() { JingJieType = JingJieType.圣人, qualityType = QualityType.天品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 10 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.圣人, qualityType = QualityType.宇品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 11 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.圣人, qualityType = QualityType.宙品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 12 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.圣人, qualityType = QualityType.洪品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 13 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.圣人, qualityType = QualityType.荒品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 14 }
    },
    
    
    
    
    
    
    {
        new 洞天关卡Item() { JingJieType = JingJieType.天道圣人, qualityType = QualityType.黄品 },
        new SmallLevelInfo() { NormalMonsterCount = 450, CreateNormalMonsterTime = 0.4f, EliteMonsterCount = 7 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.天道圣人, qualityType = QualityType.玄品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 8 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.天道圣人, qualityType = QualityType.地品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 9 }
    },
    
    {
        new 洞天关卡Item() { JingJieType = JingJieType.天道圣人, qualityType = QualityType.天品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 10 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.天道圣人, qualityType = QualityType.宇品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 11 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.天道圣人, qualityType = QualityType.宙品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 12 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.天道圣人, qualityType = QualityType.洪品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 13 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.天道圣人, qualityType = QualityType.荒品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 14 }
    },
    
    
    
    
    
    
    {
        new 洞天关卡Item() { JingJieType = JingJieType.大道圣人, qualityType = QualityType.黄品 },
        new SmallLevelInfo() { NormalMonsterCount = 450, CreateNormalMonsterTime = 0.4f, EliteMonsterCount = 7 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.大道圣人, qualityType = QualityType.玄品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 8 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.大道圣人, qualityType = QualityType.地品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 9 }
    },
    
    {
        new 洞天关卡Item() { JingJieType = JingJieType.大道圣人, qualityType = QualityType.天品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 10 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.大道圣人, qualityType = QualityType.宇品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 11 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.大道圣人, qualityType = QualityType.宙品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 12 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.大道圣人, qualityType = QualityType.洪品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 13 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.大道圣人, qualityType = QualityType.荒品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 14 }
    },
    
    
    
    
    
    
    {
        new 洞天关卡Item() { JingJieType = JingJieType.混元圣人, qualityType = QualityType.黄品 },
        new SmallLevelInfo() { NormalMonsterCount = 450, CreateNormalMonsterTime = 0.4f, EliteMonsterCount = 7 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.混元圣人, qualityType = QualityType.玄品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 8 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.混元圣人, qualityType = QualityType.地品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 9 }
    },
    
    {
        new 洞天关卡Item() { JingJieType = JingJieType.混元圣人, qualityType = QualityType.天品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 10 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.混元圣人, qualityType = QualityType.宇品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 11 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.混元圣人, qualityType = QualityType.宙品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 12 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.混元圣人, qualityType = QualityType.洪品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 13 }
    },
    {
        new 洞天关卡Item() { JingJieType = JingJieType.混元圣人, qualityType = QualityType.荒品 },
        new SmallLevelInfo() { NormalMonsterCount = 600, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 14 }
    },
    
};
    public static Dictionary<主线关卡Type, SmallLevelInfo> LevelInfos = new Dictionary<主线关卡Type, SmallLevelInfo>()
{
    { 主线关卡Type.花果山, new SmallLevelInfo() { NormalMonsterCount = 20, CreateNormalMonsterTime = 1.5f, EliteMonsterCount = 1} },
    { 主线关卡Type.水帘洞, new SmallLevelInfo() { NormalMonsterCount = 30, CreateNormalMonsterTime = 1.5f, EliteMonsterCount = 1 } },
    { 主线关卡Type.傲来国, new SmallLevelInfo() { NormalMonsterCount = 40, CreateNormalMonsterTime = 1.4f, EliteMonsterCount = 1} },
    { 主线关卡Type.东海龙宫, new SmallLevelInfo() { NormalMonsterCount = 50, CreateNormalMonsterTime = 1.4f, EliteMonsterCount = 1} },
    { 主线关卡Type.蓬莱仙岛, new SmallLevelInfo() { NormalMonsterCount = 60, CreateNormalMonsterTime = 1.3f, EliteMonsterCount = 2 } },
    { 主线关卡Type.五行山, new SmallLevelInfo() { NormalMonsterCount = 70, CreateNormalMonsterTime = 1.3f, EliteMonsterCount = 2 } },
    { 主线关卡Type.高老庄, new SmallLevelInfo() { NormalMonsterCount = 80, CreateNormalMonsterTime = 1.2f, EliteMonsterCount = 2 } },
    { 主线关卡Type.平顶山, new SmallLevelInfo() { NormalMonsterCount = 90, CreateNormalMonsterTime = 1.2f, EliteMonsterCount = 2 } },
    { 主线关卡Type.女儿国, new SmallLevelInfo() { NormalMonsterCount = 100, CreateNormalMonsterTime = 1f, EliteMonsterCount = 3 } },
    { 主线关卡Type.火焰山, new SmallLevelInfo() { NormalMonsterCount = 110, CreateNormalMonsterTime = 1f, EliteMonsterCount = 3} },
    { 主线关卡Type.狮驼岭, new SmallLevelInfo() { NormalMonsterCount = 120, CreateNormalMonsterTime = 0.9f, EliteMonsterCount = 3 } },
    { 主线关卡Type.芭蕉洞, new SmallLevelInfo() { NormalMonsterCount = 130, CreateNormalMonsterTime = 0.9f, EliteMonsterCount = 3 } },
    { 主线关卡Type.流沙河, new SmallLevelInfo() { NormalMonsterCount = 150, CreateNormalMonsterTime = 0.8f, EliteMonsterCount = 4 } },
    { 主线关卡Type.小雷音寺, new SmallLevelInfo() { NormalMonsterCount = 160, CreateNormalMonsterTime = 0.8f, EliteMonsterCount = 4 } },
    { 主线关卡Type.冥府, new SmallLevelInfo() { NormalMonsterCount = 170, CreateNormalMonsterTime = 0.8f, EliteMonsterCount = 4 } },
    { 主线关卡Type.南天门, new SmallLevelInfo() { NormalMonsterCount = 180, CreateNormalMonsterTime = 0.8f, EliteMonsterCount = 4 } },
    { 主线关卡Type.瑶池仙境, new SmallLevelInfo() { NormalMonsterCount = 190, CreateNormalMonsterTime = 0.7f, EliteMonsterCount = 5 } },
    { 主线关卡Type.斩妖台, new SmallLevelInfo() { NormalMonsterCount = 200, CreateNormalMonsterTime = 0.7f, EliteMonsterCount = 5 } },
    { 主线关卡Type.御马监, new SmallLevelInfo() { NormalMonsterCount = 210, CreateNormalMonsterTime = 0.7f, EliteMonsterCount = 5 } },
    { 主线关卡Type.蟠桃园, new SmallLevelInfo() { NormalMonsterCount = 220, CreateNormalMonsterTime = 0.6f, EliteMonsterCount = 5 } },
    { 主线关卡Type.兜率宫, new SmallLevelInfo() { NormalMonsterCount = 230, CreateNormalMonsterTime = 0.6f, EliteMonsterCount = 6 } },
    { 主线关卡Type.紫微宫, new SmallLevelInfo() { NormalMonsterCount = 240, CreateNormalMonsterTime = 0.5f, EliteMonsterCount = 6 } },
    { 主线关卡Type.昊天殿, new SmallLevelInfo() { NormalMonsterCount = 250, CreateNormalMonsterTime = 0.5f, EliteMonsterCount = 6 } },

    { 主线关卡Type.登天路, new SmallLevelInfo() { NormalMonsterCount = 300, CreateNormalMonsterTime = 0.45f, EliteMonsterCount = 6 } },
    { 主线关卡Type.欲界天, new SmallLevelInfo() { NormalMonsterCount = 320, CreateNormalMonsterTime = 0.45f, EliteMonsterCount = 7 } },
    { 主线关卡Type.色界天, new SmallLevelInfo() { NormalMonsterCount = 340, CreateNormalMonsterTime = 0.45f, EliteMonsterCount = 7 } },
    { 主线关卡Type.无色天, new SmallLevelInfo() { NormalMonsterCount = 360, CreateNormalMonsterTime = 0.40f, EliteMonsterCount = 7 } },
    { 主线关卡Type.四梵天, new SmallLevelInfo() { NormalMonsterCount = 380, CreateNormalMonsterTime = 0.40f, EliteMonsterCount = 7 } },
    { 主线关卡Type.上清境禹余天, new SmallLevelInfo() { NormalMonsterCount = 400, CreateNormalMonsterTime = 0.40f, EliteMonsterCount = 8 } },
    { 主线关卡Type.玉清境清微天, new SmallLevelInfo() { NormalMonsterCount = 420, CreateNormalMonsterTime = 0.35f, EliteMonsterCount = 8 } },
    { 主线关卡Type.太清境大赤天, new SmallLevelInfo() { NormalMonsterCount = 440, CreateNormalMonsterTime = 0.35f, EliteMonsterCount = 8 } },
    { 主线关卡Type.大罗天, new SmallLevelInfo() { NormalMonsterCount = 460, CreateNormalMonsterTime = 0.35f, EliteMonsterCount = 8 } },
    { 主线关卡Type.混沌虚空, new SmallLevelInfo() { NormalMonsterCount = 500, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 10 } },
    { 主线关卡Type.娲皇宫, new SmallLevelInfo() { NormalMonsterCount = 500, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 10 } },
    { 主线关卡Type.须弥宫, new SmallLevelInfo() { NormalMonsterCount = 500, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 10 } },
    { 主线关卡Type.玉虚宫, new SmallLevelInfo() { NormalMonsterCount = 500, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 10 } },
    { 主线关卡Type.碧游宫, new SmallLevelInfo() { NormalMonsterCount = 500, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 10 } },
    { 主线关卡Type.八景宫, new SmallLevelInfo() { NormalMonsterCount = 500, CreateNormalMonsterTime = 0.3f, EliteMonsterCount = 10 } },

};
    
    public static Dictionary<JingJieType, List<MonsterTypeName>> 洞天MonsterDic =
    new Dictionary<JingJieType, List<MonsterTypeName>>()
    {
      {
        JingJieType.练气, new List<MonsterTypeName>()
        {
          MonsterTypeName.仙鹤, MonsterTypeName.灵芝童
        }
      },
      // 筑基 · 青木秘境
      {
        JingJieType.筑基, new List<MonsterTypeName>()
        {
          MonsterTypeName.青木狼, MonsterTypeName.铁背龟, MonsterTypeName.荆棘猿
        }
      },
      
      // 金丹 · 赤焰谷
      {
        JingJieType.金丹, new List<MonsterTypeName>()
        {
          MonsterTypeName.熔岩蜥, MonsterTypeName.火鸦, MonsterTypeName.炎晶巨人, MonsterTypeName.地火蛟
        }
      },

      // 元婴 · 幽冥渊
      {
        JingJieType.元婴, new List<MonsterTypeName>()
        {
          MonsterTypeName.怨魂蝶, MonsterTypeName.食骨鳄, MonsterTypeName.无面鬼, MonsterTypeName.九幽尸王
        }
      },

      // 化神 · 裂天峡
      {
        JingJieType.化神, new List<MonsterTypeName>()
        {
          MonsterTypeName.罡风鹫, MonsterTypeName.裂空蝎, MonsterTypeName.虚影兽, MonsterTypeName.双首海蛇
        }
      },

      // 合体 · 万象海
      {
        JingJieType.合体, new List<MonsterTypeName>()
        {
          MonsterTypeName.幻鳞鱼, MonsterTypeName.铁钳蟹, MonsterTypeName.万象鲸, MonsterTypeName.饕餮
        }
      },

      // 大乘 · 天外天
      {
        JingJieType.大乘, new List<MonsterTypeName>()
        {
          MonsterTypeName.云纹兽, MonsterTypeName.星光蝶, MonsterTypeName.朱雀, MonsterTypeName.白虎
        }
      },

      // 天仙 · 瑶光仙境
      {
        JingJieType.天仙, new List<MonsterTypeName>()
        {
          MonsterTypeName.仙灵鹤, MonsterTypeName.玉兔精, MonsterTypeName.朱厌, MonsterTypeName.应龙
        }
      },

      // 玄仙 · 归墟海
      {
        JingJieType.玄仙, new List<MonsterTypeName>()
        {
          MonsterTypeName.虚空兽, MonsterTypeName.混沌兽, MonsterTypeName.归墟古凤, MonsterTypeName.归墟古龙
        }
      },

      // 金仙 · 太初宫
      {
        JingJieType.金仙, new List<MonsterTypeName>()
        {
          MonsterTypeName.道纹甲虫, MonsterTypeName.混沌蝠, MonsterTypeName.梼杌, MonsterTypeName.霸下
        }
      },

      // 太乙金仙 · 混元界
      {
        JingJieType.太乙金仙, new List<MonsterTypeName>()
        {
          MonsterTypeName.玄黄蜉蝣, MonsterTypeName.剑齿虎, MonsterTypeName.混元兽, MonsterTypeName.道胎灵童
        }
      },

      // 大罗金仙 · 无何有之乡
      {
        JingJieType.大罗金仙, new List<MonsterTypeName>()
        {
          MonsterTypeName.青丘白狐, MonsterTypeName.青丘黑狐, MonsterTypeName.白泽, MonsterTypeName.九尾狐
        }
      },

      // 准圣 · 道海
      {
        JingJieType.准圣, new List<MonsterTypeName>()
        {
          MonsterTypeName.远古巨兽, MonsterTypeName.法则之兽, MonsterTypeName.凤凰, MonsterTypeName.真龙
        }
      },

      // 圣人/天道圣人 · 紫霄宫
      {
        JingJieType.圣人, new List<MonsterTypeName>()
        {
          MonsterTypeName.远古凶兽, MonsterTypeName.远古大蛇, MonsterTypeName.穷奇, MonsterTypeName.麒麟
        }
      },

      // 大道圣人 · 混沌海
      {
        JingJieType.大道圣人, new List<MonsterTypeName>()
        {
          MonsterTypeName.先天魔神, MonsterTypeName.混沌巨兽, MonsterTypeName.劫兽, MonsterTypeName.混沌之眼
        }
      },

      // 混元圣人 · 永恒之门
      {
        JingJieType.混元圣人, new List<MonsterTypeName>()
        {
          MonsterTypeName.归墟古兽, MonsterTypeName.时空扭曲者, MonsterTypeName.混沌古兽, MonsterTypeName.永恒之门
        }
      },
    };
   public static Dictionary<主线关卡Type, List<MonsterTypeName>> LevelMonsterDic =
    new Dictionary<主线关卡Type, List<MonsterTypeName>>()
    {
        // 花果山
        { 主线关卡Type.花果山, new List<MonsterTypeName>() { 
            MonsterTypeName.猴精, MonsterTypeName.山魈 } },
        // 水帘洞
        { 主线关卡Type.水帘洞, new List<MonsterTypeName>() { 
            MonsterTypeName.水虱精, MonsterTypeName.蝙蝠精 } },
        // 傲来国
        { 主线关卡Type.傲来国, new List<MonsterTypeName>() { 
            MonsterTypeName.傲来民兵, MonsterTypeName.猎户, MonsterTypeName.傲来偏将, MonsterTypeName.傲来国师 } },
        // 东海龙宫
        { 主线关卡Type.东海龙宫, new List<MonsterTypeName>() { 
            MonsterTypeName.虾兵, MonsterTypeName.蟹将, MonsterTypeName.龟丞相, MonsterTypeName.东海龙王 } },
        // 蓬莱仙岛
        { 主线关卡Type.蓬莱仙岛, new List<MonsterTypeName>() { 
            MonsterTypeName.仙鹤, MonsterTypeName.灵芝童, MonsterTypeName.蓬莱剑仙 } },
        // 五行山
        { 主线关卡Type.五行山, new List<MonsterTypeName>() { 
            MonsterTypeName.山石精, MonsterTypeName.土蝼, MonsterTypeName.五行山神 } },
        // 高老庄
        { 主线关卡Type.高老庄, new List<MonsterTypeName>() { 
            MonsterTypeName.野猪精, MonsterTypeName.高才, MonsterTypeName.高太公, MonsterTypeName.猪刚鬣 } },
        // 平顶山
        { 主线关卡Type.平顶山, new List<MonsterTypeName>() { 
            MonsterTypeName.莲花洞小妖, MonsterTypeName.狐阿七, MonsterTypeName.银角大王, MonsterTypeName.金角大王 } },
        // 女儿国
        { 主线关卡Type.女儿国, new List<MonsterTypeName>() { 
            MonsterTypeName.女儿国兵, MonsterTypeName.女儿国将, MonsterTypeName.女儿国太师, MonsterTypeName.女儿国国王 } },
        // 火焰山
        { 主线关卡Type.火焰山, new List<MonsterTypeName>() { 
            MonsterTypeName.火焰精, MonsterTypeName.赤蛇, MonsterTypeName.红孩儿, MonsterTypeName.牛魔王 } },
        // 芭蕉洞
        { 主线关卡Type.芭蕉洞, new List<MonsterTypeName>() { 
            MonsterTypeName.芭蕉精, MonsterTypeName.火焰童, MonsterTypeName.铁扇侍女, MonsterTypeName.铁扇公主 } },
        // 流沙河
        { 主线关卡Type.流沙河, new List<MonsterTypeName>() { 
            MonsterTypeName.流沙精, MonsterTypeName.水鬼, MonsterTypeName.水蛇妖, MonsterTypeName.沙和尚 } },
        // 小雷音寺
        { 主线关卡Type.小雷音寺, new List<MonsterTypeName>() { 
            MonsterTypeName.假罗汉, MonsterTypeName.假金刚, MonsterTypeName.黄眉童子, MonsterTypeName.黄眉老祖 } },
        // 狮驼岭
        { 主线关卡Type.狮驼岭, new List<MonsterTypeName>() { 
            MonsterTypeName.青狮精手下, MonsterTypeName.白象精手下, MonsterTypeName.大鹏金翅雕, MonsterTypeName.青狮精 } },
        // 冥府
        { 主线关卡Type.冥府, new List<MonsterTypeName>() { 
            MonsterTypeName.牛头, MonsterTypeName.马面, MonsterTypeName.判官, MonsterTypeName.阎罗王 } },

        // ==================== 天庭篇（凌霄宝殿十大关） ====================
        // 南天门
        { 主线关卡Type.南天门, new List<MonsterTypeName>() { 
            MonsterTypeName.天兵, MonsterTypeName.天将, MonsterTypeName.守卫统领, MonsterTypeName.巨灵王 } },
        // 瑶池仙境
        { 主线关卡Type.瑶池仙境, new List<MonsterTypeName>() { 
            MonsterTypeName.瑶池仙女, MonsterTypeName.瑶池守卫, MonsterTypeName.仙女首领, MonsterTypeName.西王母 } },
        // 斩妖台
        { 主线关卡Type.斩妖台, new List<MonsterTypeName>() { 
            MonsterTypeName.执法天兵, MonsterTypeName.执法天将, MonsterTypeName.斩妖剑侍, MonsterTypeName.天刑星君 } },
        // 御马监
        { 主线关卡Type.御马监, new List<MonsterTypeName>() { 
            MonsterTypeName.天马精, MonsterTypeName.监丞侍卫, MonsterTypeName.弼马温, MonsterTypeName.天马星君 } },
        // 蟠桃园
        { 主线关卡Type.蟠桃园, new List<MonsterTypeName>() { 
            MonsterTypeName.桃园力士, MonsterTypeName.桃园仙女, MonsterTypeName.蟠桃守卫, MonsterTypeName.蟠桃树精 } },
        // 兜率宫
        { 主线关卡Type.兜率宫, new List<MonsterTypeName>() { 
            MonsterTypeName.炼丹道童, MonsterTypeName.烧火道童, MonsterTypeName.兜率宫侍卫, MonsterTypeName.太上老君 } },
        // 紫微宫
        { 主线关卡Type.紫微宫, new List<MonsterTypeName>() { 
            MonsterTypeName.紫微星侍, MonsterTypeName.天罡星卒, MonsterTypeName.北极星君, MonsterTypeName.紫微大帝 } },
        // 昊天殿
        { 主线关卡Type.昊天殿, new List<MonsterTypeName>() { 
            MonsterTypeName.镇殿守卫, MonsterTypeName.镇殿天将, MonsterTypeName.九龙神卫, MonsterTypeName.玉皇大帝 } },

        // ==================== 登天路 & 六重天/四重天/三清境/大罗天 ====================
        // 登天路
        { 主线关卡Type.登天路, new List<MonsterTypeName>() { 
            MonsterTypeName.登天石傀, MonsterTypeName.罡风精, MonsterTypeName.雷劫之灵, MonsterTypeName.守天路神将 } },
        // 欲界天
        { 主线关卡Type.欲界天, new List<MonsterTypeName>() { 
            MonsterTypeName.欲念魅妖, MonsterTypeName.幻音雀, MonsterTypeName.贪欲魔, MonsterTypeName.欲界天魔王 } },
        // 色界天
        { 主线关卡Type.娲皇宫, new List<MonsterTypeName>() { 
            MonsterTypeName.色相天女, MonsterTypeName.光音天众, MonsterTypeName.形色尊者, MonsterTypeName.色界天主 } },
        // 无色天
        { 主线关卡Type.无色天, new List<MonsterTypeName>() { 
            MonsterTypeName.虚灵, MonsterTypeName.空无影, MonsterTypeName.太虚之魂, MonsterTypeName.无色天祖 } },
        // 四梵天
        { 主线关卡Type.须弥宫, new List<MonsterTypeName>() { 
            MonsterTypeName.梵天守卫, MonsterTypeName.净居天人, MonsterTypeName.善现尊者, MonsterTypeName.四梵天王 } },
        // 玉清境清微天
        { 主线关卡Type.碧游宫, new List<MonsterTypeName>() { 
            MonsterTypeName.清微仙童, MonsterTypeName.玄光玉女, MonsterTypeName.玉清道卫, MonsterTypeName.魔元始天尊 } },
        // 上清境禹余天
        { 主线关卡Type.玉虚宫, new List<MonsterTypeName>() { 
            MonsterTypeName.禹余灵官, MonsterTypeName.紫霞仙鹤, MonsterTypeName.上清剑侍, MonsterTypeName.魔灵宝天尊 } },
        // 太清境大赤天
        { 主线关卡Type.八景宫, new List<MonsterTypeName>() { 
            MonsterTypeName.大赤丹童, MonsterTypeName.炉火精, MonsterTypeName.太清护卫, MonsterTypeName.魔老子 } },
        // 大罗天
        { 主线关卡Type.大罗天, new List<MonsterTypeName>() { 
            MonsterTypeName.弥罗侍卫, MonsterTypeName.弥罗宫卫, MonsterTypeName.混元道兵, MonsterTypeName.魔鸿钧 } },
        // 大罗天
        { 主线关卡Type.混沌虚空, new List<MonsterTypeName>() { 
            MonsterTypeName.弥罗侍卫, MonsterTypeName.弥罗宫卫, MonsterTypeName.混元道兵, MonsterTypeName.魔鸿钧 } },
    };

   public static 洞天关卡胜利奖励 Get洞天关卡胜利奖励()
   {
       洞天关卡Item item = new 洞天关卡Item()
           { JingJieType = PlayerData.S.当前轮回境界, qualityType = 当前洞天QualityType };
       var list = 灵物突破Config.洞天普通掉落Dic[item];
       洞天关卡胜利奖励 value = new 洞天关卡胜利奖励();
       List<灵物item> 灵物list = new List<灵物item>();
       value.灵魂=(long)Random.Range(list[0].minCount,list[0].maxCount);
       var 灵物概率列表 = 灵物突破Config.灵物基础掉落概率Dic[当前洞天QualityType];
       for (int index = 0; index < 灵物概率列表.Count; index++)
       {
           float prob = 灵物概率列表[index];
           float random = Random.Range(0, 100f);
           if (random < prob*属性config.总掉宝率*灵物突破Config.灵物掉落倍率[PlayerData.S.当前轮回境界])
           {
               灵物item 灵物item = new 灵物item();
               灵物item.JingJieType = PlayerData.S.当前轮回境界;
               灵物item.QualityType = (QualityType)(index + 1);
               灵物list.Add(灵物item);
           }
       }

       value.List = 灵物list;
       return value;
   }
   

  

 public static float Get主线关卡洗练石(主线关卡Type 主线关卡Type,int 层数)
 {
     JingJieType jingJieType = 主线关卡境界Dic[主线关卡Type];
     int value = 0;
     if (主线关卡Type < 主线关卡Type.混沌虚空)
     {
         value = (int)(jingJieType );
     }
     else
     {
         if (主线关卡Type == 主线关卡Type.混沌虚空)
         {
             value += 10 + 层数 / 50;
         }else if (主线关卡Type == 主线关卡Type.须弥宫)
         {
             value += 30 + 层数 / 50;
         }else if (主线关卡Type == 主线关卡Type.娲皇宫)
         {
             value += 50 + 层数 / 50;
         }else if (主线关卡Type == 主线关卡Type.碧游宫)
         {
             value += 70 + 层数 / 50;
         }else if (主线关卡Type == 主线关卡Type.玉虚宫)
         {
             value += 90 + 层数 / 50;
         }else if (主线关卡Type == 主线关卡Type.八景宫)
         {
             value += 110 + 层数 / 50;
         }
     }

     return value;
 }
 
 public static float Get主线关卡锻造石(主线关卡Type 主线关卡Type,int 层数)
 {
     JingJieType jingJieType = 主线关卡境界Dic[主线关卡Type];
     int value = 0;
     if (主线关卡Type < 主线关卡Type.混沌虚空)
     {
         value = (int)(jingJieType);
     }
     else
     {
         if (主线关卡Type == 主线关卡Type.混沌虚空)
         {
             value += 10 + 层数 / 50;
         }else if (主线关卡Type == 主线关卡Type.须弥宫)
         {
             value += 30 + 层数 / 50;
         }else if (主线关卡Type == 主线关卡Type.娲皇宫)
         {
             value += 50 + 层数 / 50;
         }else if (主线关卡Type == 主线关卡Type.碧游宫)
         {
             value += 70 + 层数 / 50;
         }else if (主线关卡Type == 主线关卡Type.玉虚宫)
         {
             value += 90 + 层数 / 50;
         }else if (主线关卡Type == 主线关卡Type.八景宫)
         {
             value += 110 + 层数 / 50;
         }
     }

     return value;
 }
 
 
 
 public static float Get主线关卡职业经验(主线关卡Type 主线关卡Type,int 层数)
 {
     JingJieType jingJieType = 主线关卡境界Dic[主线关卡Type];
     int value = 0;
     if (主线关卡Type < 主线关卡Type.混沌虚空)
     {
         value = (int)(jingJieType)*150;
     }
     else
     {
         if (主线关卡Type == 主线关卡Type.混沌虚空)
         {
             value += 1500+ 层数 * 30;
         }else if (主线关卡Type == 主线关卡Type.须弥宫)
         {
             value += 32000 + 层数 * 30;
         }else if (主线关卡Type == 主线关卡Type.娲皇宫)
         {
             value += 65000 + 层数 * 30;
         }else if (主线关卡Type == 主线关卡Type.碧游宫)
         {
             value += 100000 + 层数 * 30;
         }else if (主线关卡Type == 主线关卡Type.玉虚宫)
         {
             value += 130000 + 层数 * 30;
         }else if (主线关卡Type == 主线关卡Type.八景宫)
         {
             value += 160000 + 层数 * 30;
         }
     }

     return value;
 }
 
 public static float Get主线关卡轮回石(主线关卡Type 主线关卡Type,int 层数)
 {
     int value = 0;
     if (主线关卡Type < 主线关卡Type.混沌虚空)
     {
         value = 1;
     }
     else
     {
         if (主线关卡Type == 主线关卡Type.混沌虚空)
         {
             if (战斗混沌虚空层数 < 100)
             {
                 value = 1;
             }else if (战斗混沌虚空层数 < 300)
             {
                 value = 2;
             }else if (战斗混沌虚空层数 < 600)
             {
                 value = 3;
             }else if (战斗混沌虚空层数 < 1000)
             {
                 value = 4;
             }
             else
             {
                 value = 5 + (战斗混沌虚空层数 - 1000) / 1000;
             }
         }else if (主线关卡Type == 主线关卡Type.须弥宫)
         {
             value = 5+ 层数  / 1000;
         }else if (主线关卡Type == 主线关卡Type.娲皇宫)
         {
             value = 6+ 层数  / 1000;
         }else if (主线关卡Type == 主线关卡Type.碧游宫)
         {
             value = 7+ 层数  / 1000;
         }else if (主线关卡Type == 主线关卡Type.玉虚宫)
         {
             value = 8+ 层数  / 1000;
         }else if (主线关卡Type == 主线关卡Type.八景宫)
         {
             value = 9+ 层数  / 1000;
         }
     }

     return value;
 }
 
 public static int Get主线法器仙石阶数(主线关卡Type 主线关卡Type,int 层数)
 {
     JingJieType jingJieType = 主线关卡境界Dic[主线关卡Type];
     int value = 0;
     if (主线关卡Type < 主线关卡Type.混沌虚空)
     {
         value = 1 + ((int)jingJieType - 1) / 2;
     }
     else
     {
         if (主线关卡Type == 主线关卡Type.混沌虚空)
         {
             if (战斗混沌虚空层数 < 150)
             {
                 value = 6;
             }else if (战斗混沌虚空层数 < 400)
             {
                 value = 7;
             }else if (战斗混沌虚空层数 < 700)
             {
                 value = 8;
             }
             else if (战斗混沌虚空层数 < 1200)
             {
                 value = 9;
             }
             else
             {
                 value = 10 + (战斗混沌虚空层数 - 1200) / 800;
             }
         }else if (主线关卡Type == 主线关卡Type.须弥宫)
         {
             value = 10+层数/800;
         }else if (主线关卡Type == 主线关卡Type.娲皇宫)
         {
             value = 11+层数/800;
         }else if (主线关卡Type == 主线关卡Type.碧游宫)
         {
             value = 12+层数/800;
         }else if (主线关卡Type == 主线关卡Type.玉虚宫)
         {
             value = 13+层数/800;
         }else if (主线关卡Type == 主线关卡Type.八景宫)
         {
             value = 14+层数/800;
         }
     }

     return Mathf.Clamp(value, 1, 16);
 }
 public static float Get主线关卡高级招募卷数量()
 {
     float value = 0;
     float 高级招募卷random=Random.Range(0f, 100f);
     if (高级招募卷random < 10 * (1f+道场Config.供奉总属性.高级招募卷掉率 / 100f))
     {
         float 获得两个招募卷random=Random.Range(0f, 100f);
         if (获得两个招募卷random < 道场Config.供奉总属性.概率获得两个高级招募卷)
         {
             value= 2;
         }
         else
         {
             value=1;
         }
     }
     return  value;
 }
 public static int Get主线关卡仙石数量()
 {
     return 1;
 }

 public static float Get主线关卡招募卷数量()
 {
     return 2;
 }

 public static float Get主线关卡气运(主线关卡Type 主线关卡Type,int 层数)
 {
     if (主线关卡Type < 主线关卡Type.须弥宫) return 0;
     if (主线关卡Type == 主线关卡Type.须弥宫)
     {
         return 100 + (层数-1) * 10;
     }
     if (主线关卡Type == 主线关卡Type.娲皇宫)
     {
         return 100 + (层数-1) * 10;
     }
     if (主线关卡Type == 主线关卡Type.碧游宫)
     {
         return 100 + (层数-1) * 10;
     }
     if (主线关卡Type == 主线关卡Type.玉虚宫)
     {
         return 100 + (层数-1) * 10;
     }
     if (主线关卡Type == 主线关卡Type.八景宫)
     {
         return 100 + (层数-1) * 10;
     }

     return 0;
 }
 public static List<float> 仙石品质基础概率 = new List<float>() {7688.89f,2000,250,50,10,1f,0.1f,0.01f};

 public static QualityType Get仙石品质()
 {
     float random = Random.Range(0, 10000);
     random /= 属性config.总掉宝率;
     if (random < 仙石品质基础概率[7])
     {
         return QualityType.荒品;
     }
     if (random < 仙石品质基础概率[6])
     {
         return QualityType.洪品;
     }
     if (random < 仙石品质基础概率[5])
     {
         return QualityType.宙品;
     }
     if (random < 仙石品质基础概率[4])
     {
         return QualityType.宇品;
     }
     if (random < 仙石品质基础概率[3])
     {
         return QualityType.天品;
     }
     if (random < 仙石品质基础概率[2])
     {
         return QualityType.地品;
     }
     if (random < 仙石品质基础概率[1])
     {
         return QualityType.玄品;
     }
     
     return QualityType.黄品;
 }
 public static float Get主线法器材料数量(主线关卡Type 主线关卡Type,int 层数)
 {
     JingJieType jingJieType = 主线关卡境界Dic[主线关卡Type];
     float value = 0;
     if (主线关卡Type < 主线关卡Type.混沌虚空)
     {
         value= 主线关卡法器材料数量Dic[主线关卡Type];
     }
     else
     {
         value = 2;
     }
     return value;
 }
 
 public static float Get主线灵魂数量(主线关卡Type 主线关卡Type,int 层数)
 {
     JingJieType jingJieType = 主线关卡境界Dic[主线关卡Type];
     float value = 0;
     if (主线关卡Type < 主线关卡Type.混沌虚空)
     {
         value= 主线关卡灵魂Dic[主线关卡Type];
     }
     else
     {
         if (主线关卡Type == 主线关卡Type.混沌虚空)
         {
             value = 4000+(层数 - 1) * 50;
         }
         if (主线关卡Type == 主线关卡Type.须弥宫)
         {
             value = 45000+(层数 - 1) * 50;
         }
         if (主线关卡Type == 主线关卡Type.娲皇宫)
         {
             value = 100000+(层数 - 1) * 50;
         }
         if (主线关卡Type == 主线关卡Type.碧游宫)
         {
             value = 150000+(层数 - 1) * 50;
         }
         if (主线关卡Type == 主线关卡Type.玉虚宫)
         {
             value = 200000+(层数 - 1) * 50;
         }
         if (主线关卡Type == 主线关卡Type.八景宫)
         {
             value = 250000+(层数 - 1) * 50;
         }
     }
     return value*(1f+属性config.灵气增幅);
 }

 public static string Get多语言主线关卡名(主线关卡Type 主线关卡Type)
 {
     switch (PlayerData.S.当前语言)
     {
         case 语言Type.简体中文:
             return 多语言主线关卡Dic[主线关卡Type].简体中文;
         case 语言Type.繁体中文:
             return 多语言主线关卡Dic[主线关卡Type].繁体中文;
         case 语言Type.英文:
             return 多语言主线关卡Dic[主线关卡Type].英文;
         case 语言Type.日文:
             return 多语言主线关卡Dic[主线关卡Type].日文;
         case 语言Type.韩文:
             return 多语言主线关卡Dic[主线关卡Type].韩文;
         case 语言Type.泰文:
             return 多语言主线关卡Dic[主线关卡Type].泰文;
     }
     return 多语言主线关卡Dic[主线关卡Type].简体中文;
 }
   

   public static Dictionary<主线关卡Type,语言Key>多语言主线关卡Dic=new Dictionary<主线关卡Type, 语言Key>()
   {
       { 主线关卡Type.花果山, new 语言Key(){ 简体中文 = "花果山", 繁体中文 = "花果山", 英文 = "Mount Huaguo", 日文 = "花果山", 韩文 = "화과산", 泰文 = "ภูเขาฮวากว่อ" } },
       { 主线关卡Type.水帘洞, new 语言Key(){ 简体中文 = "水帘洞", 繁体中文 = "水簾洞", 英文 = "Water Curtain Cave", 日文 = "水簾洞", 韩文 = "수렴동", 泰文 = "ถ้ำม่านน้ำ" } },
       { 主线关卡Type.蓬莱仙岛, new 语言Key(){ 简体中文 = "蓬莱仙岛", 繁体中文 = "蓬萊仙島", 英文 = "Penglai Isle", 日文 = "蓬莱仙島", 韩文 = "봉래선도", 泰文 = "เกาะเผิงไหล" } },
       { 主线关卡Type.五行山, new 语言Key(){ 简体中文 = "五行山", 繁体中文 = "五行山", 英文 = "Five Elements Mountain", 日文 = "五行山", 韩文 = "오행산", 泰文 = "ภูเขาห้าธาตุ" } },
       { 主线关卡Type.傲来国, new 语言Key(){ 简体中文 = "傲来国", 繁体中文 = "傲來國", 英文 = "Aolai Kingdom", 日文 = "傲来国", 韩文 = "오래국", 泰文 = "อาณาจักรเอ๋าไหล" } },
       { 主线关卡Type.高老庄, new 语言Key(){ 简体中文 = "高老庄", 繁体中文 = "高老莊", 英文 = "Gaolao Manor", 日文 = "高老荘", 韩文 = "고로장", 泰文 = "คฤหาสน์เกาเหล่า" } },
       { 主线关卡Type.女儿国, new 语言Key(){ 简体中文 = "女儿国", 繁体中文 = "女兒國", 英文 = "Women's Kingdom", 日文 = "女人国", 韩文 = "여아국", 泰文 = "อาณาจักรสตรี" } },
       { 主线关卡Type.小雷音寺, new 语言Key(){ 简体中文 = "小雷音寺", 繁体中文 = "小雷音寺", 英文 = "Little Thunder Temple", 日文 = "小雷音寺", 韩文 = "소뢰음사", 泰文 = "วัดเสียงฟ้าน้อย" } },
       { 主线关卡Type.平顶山, new 语言Key(){ 简体中文 = "平顶山", 繁体中文 = "平頂山", 英文 = "Pingding Mountain", 日文 = "平頂山", 韩文 = "평정산", 泰文 = "ภูเขาผิงติ่ง" } },
       { 主线关卡Type.火焰山, new 语言Key(){ 简体中文 = "火焰山", 繁体中文 = "火焰山", 英文 = "Flaming Mountain", 日文 = "火焔山", 韩文 = "화염산", 泰文 = "ภูเขาเพลิง" } },
       { 主线关卡Type.芭蕉洞, new 语言Key(){ 简体中文 = "芭蕉洞", 繁体中文 = "芭蕉洞", 英文 = "Banana Cave", 日文 = "芭蕉洞", 韩文 = "파초동", 泰文 = "ถ้ำต้นกล้วย" } },
       { 主线关卡Type.流沙河, new 语言Key(){ 简体中文 = "流沙河", 繁体中文 = "流沙河", 英文 = "Flowing Sands River", 日文 = "流沙河", 韩文 = "유사하", 泰文 = "แม่น้ำทรายไหล" } },
       { 主线关卡Type.狮驼岭, new 语言Key(){ 简体中文 = "狮驼岭", 繁体中文 = "獅駝嶺", 英文 = "Lion Camel Ridge", 日文 = "獅駝嶺", 韩文 = "사타령", 泰文 = "ช่องเขาสิงห์โต" } },
       { 主线关卡Type.东海龙宫, new 语言Key(){ 简体中文 = "通天河", 繁体中文 = "通天河", 英文 = "Tongtian River", 日文 = "通天河", 韩文 = "통천하", 泰文 = "แม่น้ำทงเทียน" } },
       { 主线关卡Type.冥府, new 语言Key(){ 简体中文 = "冥府", 繁体中文 = "冥府", 英文 = "Underworld", 日文 = "冥府", 韩文 = "명부", 泰文 = "นรกภูมิ" } },

       { 主线关卡Type.南天门, new 语言Key(){ 简体中文 = "南天门", 繁体中文 = "南天門", 英文 = "Southern Gate", 日文 = "南天門", 韩文 = "남천문", 泰文 = "ประตูสวรรค์ใต้" } },
       { 主线关卡Type.瑶池仙境, new 语言Key(){ 简体中文 = "瑶池仙境", 繁体中文 = "瑤池仙境", 英文 = "Jade Pool Paradise", 日文 = "瑶池仙境", 韩文 = "요지선경", 泰文 = "แดนสวรรค์สระหยก" } },
       { 主线关卡Type.斩妖台, new 语言Key(){ 简体中文 = "斩妖台", 繁体中文 = "斬妖台", 英文 = "Demon Slaying Altar", 日文 = "斬妖台", 韩文 = "참요대", 泰文 = "แท่นสังหารปีศาจ" } },
       { 主线关卡Type.御马监, new 语言Key(){ 简体中文 = "御马监", 繁体中文 = "御馬監", 英文 = "Imperial Stables", 日文 = "御馬監", 韩文 = "어마감", 泰文 = "กองอัศวบาล" } },
       { 主线关卡Type.蟠桃园, new 语言Key(){ 简体中文 = "蟠桃园", 繁体中文 = "蟠桃園", 英文 = "Peach Garden", 日文 = "蟠桃園", 韩文 = "반도원", 泰文 = "สวนท้อสวรรค์" } },
       { 主线关卡Type.兜率宫, new 语言Key(){ 简体中文 = "兜率宫", 繁体中文 = "兜率宮", 英文 = "Tushita Palace", 日文 = "兜率宮", 韩文 = "도솔궁", 泰文 = "วังโตวซ่วย" } },
       { 主线关卡Type.紫微宫, new 语言Key(){ 简体中文 = "紫微宫", 繁体中文 = "紫微宮", 英文 = "Ziwei Palace", 日文 = "紫微宮", 韩文 = "자미궁", 泰文 = "วังจื่อเวย" } },
       { 主线关卡Type.昊天殿, new 语言Key(){ 简体中文 = "昊天殿", 繁体中文 = "昊天殿", 英文 = "Haotian Hall", 日文 = "昊天殿", 韩文 = "호천전", 泰文 = "ตำหนักห้าวเทียน" } },

       { 主线关卡Type.登天路, new 语言Key(){ 简体中文 = "登天路", 繁体中文 = "登天路", 英文 = "Road to Heaven", 日文 = "登天路", 韩文 = "등천로", 泰文 = "ทางขึ้นสวรรค์" } },
       { 主线关卡Type.欲界天, new 语言Key(){ 简体中文 = "欲界天", 繁体中文 = "欲界天", 英文 = "Desire Realm", 日文 = "欲界天", 韩文 = "욕계천", 泰文 = "สวรรค์กามภพ" } },
       { 主线关卡Type.色界天, new 语言Key(){ 简体中文 = "色界天", 繁体中文 = "色界天", 英文 = "Form Realm", 日文 = "色界天", 韩文 = "색계천", 泰文 = "สวรรค์รูปภพ" } },
       { 主线关卡Type.无色天, new 语言Key(){ 简体中文 = "无色天", 繁体中文 = "無色天", 英文 = "Formless Realm", 日文 = "無色天", 韩文 = "무색천", 泰文 = "สวรรค์อรูปภพ" } },
       { 主线关卡Type.四梵天, new 语言Key(){ 简体中文 = "四梵天", 繁体中文 = "四梵天", 英文 = "Four Brahma Heavens", 日文 = "四梵天", 韩文 = "사범천", 泰文 = "สวรรค์พรหมสี่" } },
       { 主线关卡Type.上清境禹余天, new 语言Key(){ 简体中文 = "上清境禹余天", 繁体中文 = "上清境禹餘天", 英文 = "Shangqing Yuyu Heaven", 日文 = "上清境禹余天", 韩文 = "상청경우여천", 泰文 = "ชั้นสวรรค์ซางชิงอวี๋หยู" } },
       { 主线关卡Type.玉清境清微天, new 语言Key(){ 简体中文 = "玉清境清微天", 繁体中文 = "玉清境清微天", 英文 = "Yuqing Qingwei Heaven", 日文 = "玉清境清微天", 韩文 = "옥청경청미천", 泰文 = "ชั้นสวรรค์อวี้ชิงชิงเวย" } },
       { 主线关卡Type.太清境大赤天, new 语言Key(){ 简体中文 = "太清境大赤天", 繁体中文 = "太清境大赤天", 英文 = "Taiqing Dachi Heaven", 日文 = "太清境大赤天", 韩文 = "태청경대적천", 泰文 = "ชั้นสวรรค์ไท่ชิงต้าเช่อ" } },
       { 主线关卡Type.大罗天, new 语言Key(){ 简体中文 = "大罗天", 繁体中文 = "大羅天", 英文 = "Daluo Heaven", 日文 = "大羅天", 韩文 = "대라천", 泰文 = "สวรรค์ต้าหลัว" } },
       { 主线关卡Type.混沌虚空, new 语言Key(){ 简体中文 = "三十三重天", 繁体中文 = "三十三重天", 英文 = "Primordial Void", 日文 = "混沌虚無", 韩文 = "혼돈 허공", 泰文 = "ความว่างดึกดำบรรพ์" } },
       { 主线关卡Type.须弥宫, new 语言Key(){ 简体中文 = "须弥宫", 繁体中文 = "須彌宮", 英文 = "Sumeru Palace", 日文 = "須弥宮", 韩文 = "수미궁", 泰文 = "วังซูเมรุ" } },
       { 主线关卡Type.娲皇宫, new 语言Key(){ 简体中文 = "娲皇宫", 繁体中文 = "媧皇宮", 英文 = "Nüwa Palace", 日文 = "媧皇宮", 韩文 = "와황궁", 泰文 = "วังหนี่วา" } },
       { 主线关卡Type.碧游宫, new 语言Key(){ 简体中文 = "碧游宫", 繁体中文 = "碧遊宮", 英文 = "Biyou Palace", 日文 = "碧遊宮", 韩文 = "벽유궁", 泰文 = "วังปี้โหยว" } },
       { 主线关卡Type.玉虚宫, new 语言Key(){ 简体中文 = "玉虚宫", 繁体中文 = "玉虛宮", 英文 = "Yuxu Palace", 日文 = "玉虛宮", 韩文 = "옥허궁", 泰文 = "วังอวี้ซวี" } },
       { 主线关卡Type.八景宫, new 语言Key(){ 简体中文 = "八景宫", 繁体中文 = "八景宮", 英文 = "Bajing Palace", 日文 = "八景宮", 韩文 = "팔경궁", 泰文 = "วังปาจิ่ง" } },
   };

   
}
