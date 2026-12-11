using System.Collections.Generic;
using Config;
using UnityEngine;

public enum 灵兽Type
{
    None,
    火1,
    火2,
    火3,
    火4,
    火5,
    火6,
    火7,
    火8,
    
    暗1,
    暗2,
    暗3,
    暗4,
    暗5,
    暗6,
    暗7,
    暗8,
    
    物1,
    物2,
    物3,
    物4,
    物5,
    物6,
    物7,
    物8,
    
    冰1,
    冰2,
    冰3,
    冰4,
    冰5,
    冰6,
    冰7,
    冰8,
    
    电1,
    电2,
    电3,
    电4,
    电5,
    电6,
    电7,
    电8,
}

public enum 性别
{
    None,
    公,
    母,
}

public enum 血脉Type
{
    None,
    凡品,
    良品,
    上品,
    变异,
    卓越,
    完美,
    绝品,
    至尊
}
public enum 阶段Type
{
    None,
    幼生期,
    成长期,
    完全体,
    脱变期,
    灵化期,
    归元体,
    通神体,
    本源体
}

public class 孵化池
{
    public int index;
    public float 当前道年;
    public float 需要道年;
    public 灵兽 父;
    public 灵兽 母;
    public bool 孵化中;
}
public class 灵兽
{
    public 灵兽Type 灵兽Type;
    public QualityType QualityType;
    public YuanSuType 元素Type;
    public 性别 性别;
    public 血脉Type 血脉Type;
    public 阶段Type 阶段Type;
    public BigDouble 道龄;
    public bool 最终伤害无暇 = false;
    public bool 暴击伤害无暇 = false;
    public bool 元素伤害无暇 = false;
    public float 最终伤害;
    public float 暴击伤害;
    public float 元素伤害;
    public bool 最终伤害锁;
    public bool 暴击伤害锁;
    public bool 元素伤害锁;
    public bool 锁;
    public HeroType HeroType;
    public bool 是否在孵化;
}
public class 灵兽坊Config
{
    public static float 默认分解黄品数量=10000;
    public static float 默认分解玄品数量=20000;
    public static float 默认分解地品数量=50000;
    public static float 默认分解天品数量=100000;
    public static float 默认分解宇品数量=300000;
    public static float 默认分解宙品数量=1000000;
    public static float 默认分解洪品数量=10000000;
    public static List<float> 阶段倍数 = new List<float>() { 1,2,5,10,20,50,200,1500};
    public static List<float> 血脉倍数 = new List<float>() { 1,2,5,10,20,50,200,1500};

    public static BigDouble Get灵兽最终伤害总增幅(灵兽 灵兽)
    { 
        BigDouble value = (BigDouble)灵兽.最终伤害 * 灵兽.道龄 * 血脉倍数[(int)(灵兽.血脉Type - 1)]
                 * (1f + 属性config.仙子总属性.灵兽增幅 / 100f);
        return value;
    }
    public static BigDouble Get灵兽暴击伤害总增幅(灵兽 灵兽)
    {
        return (BigDouble)灵兽.暴击伤害 * 灵兽.道龄 * 血脉倍数[(int)(灵兽.血脉Type - 1)]
            * (1f + 属性config.仙子总属性.灵兽增幅 / 100f);
    }
    public static BigDouble Get灵兽元素伤害总增幅(灵兽 灵兽)
    {
        return (BigDouble)灵兽.元素伤害 * 灵兽.道龄 * 血脉倍数[(int)(灵兽.血脉Type - 1)]
            * (1f + 属性config.仙子总属性.灵兽增幅 / 100f);
    }
    public static float Get灵兽孵化时间(灵兽 a,灵兽 b)
    {
        QualityType qualityType = a.QualityType;
        血脉Type 血脉1 = a.血脉Type;
        血脉Type 血脉2 = b.血脉Type;
        float 时间=品级孵化时间[qualityType];
        float scale = 血脉孵化时间基础倍数[血脉1] + 血脉孵化时间基础倍数[血脉2];
        float value=时间 * scale;
        value/=(1f+道场Config.供奉总属性.灵兽坊孵化速度/100f);
        return value;
    }

    public static void Get孵化灵兽(灵兽 a, 灵兽 b)
    {
        灵兽 灵兽 = new 灵兽();
        灵兽.灵兽Type = a.灵兽Type;
        灵兽.QualityType = 灵兽品质[灵兽.灵兽Type];
        if (Random.Range(0f, 100f) < 属性config.仙子总属性.灵兽蛋荒品概率增加)
        {
            灵兽.QualityType = QualityType.荒品;
        }
        灵兽.元素Type = 灵兽元素[灵兽.灵兽Type];
        int 性别random = Random.Range(0, 2);
        if (性别random == 1)
        {
            灵兽.性别 = 性别.公;
        }
        else
        {
            灵兽.性别 = 性别.母;
        }
        灵兽.血脉Type = Get孵化血脉Type(a, b);
        灵兽.阶段Type = 阶段Type.幼生期;
        灵兽.道龄 = 0;
        float 最大资质 = 品级最大资质[灵兽.QualityType] * 血脉倍数[(int)(灵兽.血脉Type - 1)];
        灵兽.最终伤害 = Random.Range(0f, 最大资质);
        灵兽.元素伤害 = Random.Range(0f, 最大资质);
        灵兽.暴击伤害 = Random.Range(0f, 最大资质);
        float 最终伤害无暇random = Random.Range(0, 100f);
        float 暴击伤害无暇random = Random.Range(0, 100f);
        float 元素伤害无暇random = Random.Range(0, 100f);
        if (最终伤害无暇random < 1f * (1f + 属性config.仙子总属性.灵兽洗练无暇概率增加 / 100f))
        {
            灵兽.最终伤害无暇 = true;
            灵兽.最终伤害 = 最大资质;
        }
        if (暴击伤害无暇random < 1f * (1f + 属性config.仙子总属性.灵兽洗练无暇概率增加 / 100f))
        {
            灵兽.暴击伤害无暇 = true;
            灵兽.暴击伤害 = 最大资质;
        }
        if (元素伤害无暇random < 1f * (1f + 属性config.仙子总属性.灵兽洗练无暇概率增加 / 100f))
        {
            灵兽.元素伤害无暇 = true;
            灵兽.元素伤害 = 最大资质;
        }
        PlayerData.S.灵兽列表.Add(灵兽);
    }
    public static 血脉Type Get孵化血脉Type(灵兽 a,灵兽 b)
    {
        血脉Type 血脉1 = a.血脉Type;
        血脉Type 血脉2 = b.血脉Type;
        float count = (血脉孵化基础倍数[血脉1] + 血脉孵化基础倍数[血脉2])/2f;
        float random = Random.Range(0.5f, 2f);
        float value = random * count;
        if (value > 血脉孵化基础倍数[血脉Type.至尊])
        {
            return 血脉Type.至尊;
        }else  if (value > 血脉孵化基础倍数[血脉Type.绝品])
        {
            return 血脉Type.绝品;
        }
        else  if (value > 血脉孵化基础倍数[血脉Type.完美])
        {
            return 血脉Type.完美;
        }
        else  if (value > 血脉孵化基础倍数[血脉Type.卓越])
        {
            return 血脉Type.卓越;
        }
        else  if (value > 血脉孵化基础倍数[血脉Type.变异])
        {
            return 血脉Type.变异;
        }
        else  if (value > 血脉孵化基础倍数[血脉Type.上品])
        {
            return 血脉Type.上品;
        }
        else  if (value > 血脉孵化基础倍数[血脉Type.良品])
        {
            return 血脉Type.良品;
        }
        else 
        {
            return 血脉Type.凡品;
        }
    }
    public static Dictionary<血脉Type, float> 血脉孵化基础倍数 = new Dictionary<血脉Type, float>()
    {
        { 血脉Type.凡品, 10f },
        { 血脉Type.良品, 20f },
        { 血脉Type.上品, 30f },
        { 血脉Type.变异, 50f },
        { 血脉Type.卓越, 80f },
        { 血脉Type.完美, 120f },
        { 血脉Type.绝品, 200f },
        { 血脉Type.至尊, 400f },
    };
    public static Dictionary<血脉Type, float> 血脉孵化时间基础倍数 = new Dictionary<血脉Type, float>()
    {
        { 血脉Type.凡品 ,1f},
        { 血脉Type.良品 ,1.2f},
        { 血脉Type.上品 ,1.5f},
        { 血脉Type.变异 ,2f},
        { 血脉Type.卓越 ,5f},
        { 血脉Type.完美 ,30f},
        { 血脉Type.绝品 ,300f},
        { 血脉Type.至尊 ,10000f},
    };
    public static Dictionary<QualityType, float> 品级孵化时间 = new Dictionary<QualityType, float>()
    {
        { QualityType.黄品 ,0.1f},
        { QualityType.玄品 ,0.2f},
        { QualityType.地品 ,0.4f},
        { QualityType.天品 ,1f},
        { QualityType.宇品 ,3f},
        { QualityType.宙品 ,15f},
        { QualityType.洪品 ,100f},
        { QualityType.荒品 ,1000f},
    };
    public static Dictionary<血脉Type, string> 血脉Name = new Dictionary<血脉Type, string>()
    {
        { 血脉Type.凡品 ,"凡品"},
        { 血脉Type.良品 ,"良品"},
        { 血脉Type.上品 ,"上品"},
        { 血脉Type.变异 ,"变异"},
        { 血脉Type.卓越 ,"卓越"},
        { 血脉Type.完美 ,"完美"},
        { 血脉Type.绝品 ,"绝品"},
        { 血脉Type.至尊 ,"至尊"},
    };
    
    public static Dictionary<阶段Type, string> 阶段Name = new Dictionary<阶段Type, string>()
    {
        { 阶段Type.幼生期 ,"幼生期"},
        { 阶段Type.成长期 ,"成长期"},
        { 阶段Type.完全体 ,"完全体"},
        { 阶段Type.脱变期 ,"脱变期"},
        { 阶段Type.灵化期 ,"灵化期"},
        { 阶段Type.归元体 ,"归元体"},
        { 阶段Type.通神体 ,"通神体"},
        { 阶段Type.本源体 ,"本源体"},
    };

    public static float Get灵兽洗髓消耗(QualityType qualityType, 阶段Type 阶段Type)
    {
        return 品级洗髓消耗[qualityType] * 阶段洗髓倍数[阶段Type];
    }
    
    public static float Get灵兽进化消耗(QualityType qualityType, 阶段Type 阶段Type)
    {
        return 品级进化消耗[qualityType] * 阶段进化倍数[阶段Type];
    }

    public static Dictionary<QualityType, float> 品级洗髓消耗 = new Dictionary<QualityType, float>()
    {
        { QualityType.黄品, 10 },
        { QualityType.玄品 ,20},
        { QualityType.地品 ,40},
        { QualityType.天品 ,80},
        { QualityType.宇品 ,150},
        { QualityType.宙品 ,400},
        { QualityType.洪品 ,1200},
        { QualityType.荒品 ,10000},
    };
    public static Dictionary<QualityType, float> 灵兽分解 = new Dictionary<QualityType, float>()
    {
        { QualityType.黄品, 10 },
        { QualityType.玄品 ,20},
        { QualityType.地品 ,40},
        { QualityType.天品 ,80},
        { QualityType.宇品 ,150},
        { QualityType.宙品 ,400},
        { QualityType.洪品 ,1200},
        { QualityType.荒品 ,10000},
    };
    public static Dictionary<阶段Type, float> 阶段洗髓倍数 = new Dictionary<阶段Type, float>()
    {
        { 阶段Type.幼生期, 1 },
        { 阶段Type.成长期 ,2},
        { 阶段Type.完全体 ,4},
        { 阶段Type.脱变期 ,8},
        { 阶段Type.灵化期 ,15},
        { 阶段Type.归元体 ,40},
        { 阶段Type.通神体 ,120},
        { 阶段Type.本源体 ,1000},
    };
    
    public static Dictionary<QualityType, float> 品级进化消耗 = new Dictionary<QualityType, float>()
    {
        { QualityType.黄品, 1000},
        { QualityType.玄品 ,2000},
        { QualityType.地品 ,4000},
        { QualityType.天品 ,8000},
        { QualityType.宇品 ,15000},
        { QualityType.宙品 ,40000},
        { QualityType.洪品 ,120000},
        { QualityType.荒品 ,1000000},
    };
    public static Dictionary<阶段Type, float> 阶段进化倍数 = new Dictionary<阶段Type, float>()
    {
        { 阶段Type.幼生期, 1 },
        { 阶段Type.成长期 ,2},
        { 阶段Type.完全体 ,4},
        { 阶段Type.脱变期 ,8},
        { 阶段Type.灵化期 ,15},
        { 阶段Type.归元体 ,40},
        { 阶段Type.通神体 ,120},
        { 阶段Type.本源体 ,1000},
    };
    public static 灵兽 砸蛋获得灵兽(QualityType qualityType)
    {
        灵兽 灵兽 = new 灵兽();
        var 灵兽typeList = 灵兽品质List[qualityType];
        灵兽.灵兽Type = 灵兽typeList[Random.Range(0, 灵兽typeList.Count)];
        灵兽.QualityType=灵兽品质[灵兽.灵兽Type];
        灵兽.元素Type = 灵兽元素[灵兽.灵兽Type];
        int 性别random = Random.Range(0, 2);
        if (性别random == 1)
        {
            灵兽.性别 = 性别.公;
        }
        else
        {
            灵兽.性别 = 性别.母;
        }

        var 血脉list = 灵兽血脉概率[qualityType];
        float count = 0;
        int index = 0;
        float 血脉random = Random.Range(0, 100f);
        血脉Type 血脉Type = 血脉Type.None;
        foreach (var item in 血脉list)
        {
            count += item;
            if (血脉random < count)
            {
                血脉Type = (血脉Type)(index + 1);
                break;
            }
            index++;
        }
        灵兽.血脉Type = 血脉Type;
        灵兽.阶段Type = 阶段Type.幼生期;
        灵兽.道龄 = 0;
        float 最大资质 = 品级最大资质[qualityType] * 血脉倍数[(int)(灵兽.血脉Type - 1)];
        灵兽.最终伤害 = Random.Range(0f, 最大资质);
        灵兽.元素伤害 = Random.Range(0f, 最大资质);
        灵兽.暴击伤害 = Random.Range(0f, 最大资质);
        float 最终伤害无暇random = Random.Range(0, 100f);
        float 暴击伤害无暇random = Random.Range(0, 100f);
        float 元素伤害无暇random = Random.Range(0, 100f);
        if (最终伤害无暇random < 1f * (1f + 属性config.仙子总属性.灵兽洗练无暇概率增加 / 100f))
        {
            灵兽.最终伤害无暇 = true;
            灵兽.最终伤害 = 最大资质;
        }
        if (暴击伤害无暇random < 1f * (1f + 属性config.仙子总属性.灵兽洗练无暇概率增加 / 100f))
        {
            灵兽.暴击伤害无暇 = true;
            灵兽.暴击伤害 = 最大资质;
        }
        if (元素伤害无暇random < 1f * (1f + 属性config.仙子总属性.灵兽洗练无暇概率增加 / 100f))
        {
            灵兽.元素伤害无暇 = true;
            灵兽.元素伤害 = 最大资质;
        }
        return 灵兽;
    }
   
    public static Dictionary<QualityType, float> 品级最大资质 = new Dictionary<QualityType, float>()
    {
        { QualityType.黄品, 10 },
        { QualityType.玄品, 20 },
        { QualityType.地品, 40 },
        { QualityType.天品, 80 },
        { QualityType.宇品, 200 },
        { QualityType.宙品, 500 },
        { QualityType.洪品, 1500 },
        { QualityType.荒品, 10000 },
    };
    public static Dictionary<QualityType, List<float>> 灵兽血脉概率 = new Dictionary<QualityType, List<float>>()
    {
        { QualityType.黄品 ,new List<float>(){100,0,0,0,0,0,0,0}},
        { QualityType.玄品 ,new List<float>(){70,30,0,0,0,0,0,0}},
        { QualityType.地品 ,new List<float>(){30,70,0,0,0,0,0,0}},
        { QualityType.天品 ,new List<float>(){10,70,20,0,0,0,0,0}},
        { QualityType.宇品 ,new List<float>(){0,50,50,0,0,0,0,0}},
        { QualityType.宙品 ,new List<float>(){0,20,70,10,0,0,0,0}},
        { QualityType.洪品 ,new List<float>(){0,0,80,20,0,0,0,0}},
        { QualityType.荒品 ,new List<float>(){0,0,55,40,5,0,0,0}},
    };
public static Dictionary<灵兽Type, string> 灵兽介绍 = new Dictionary<灵兽Type, string>()
{
    // 火焰系
    { 灵兽Type.火1, "栖息于火山灰中的小巧鼠类，尾尖常年燃着一簇火苗，受惊时会喷出火星吓退敌人。" },
    { 灵兽Type.火2, "通体赤红的狐形灵兽，三条尾巴各燃一色火焰，擅长以幻火迷惑猎物，性情狡黠而忠诚。" },
    { 灵兽Type.火3, "背覆熔岩甲壳的巨蜥，行走时足下石土焦裂，怒时脊背喷涌岩浆，是火山地带的霸主。" },
    { 灵兽Type.火4, "羽翎如焰的飞禽，振翅时洒落点点火羽，鸣声清越可引燃枯林，被视为火之吉兆。" },
    { 灵兽Type.火5, "额生赤纹的猛虎，咆哮之声震得山石崩裂，浑身皮毛如熔铁般滚烫，一击可焚尽林木。" },
    { 灵兽Type.火6, "传说中驮负九日而行的火麟兽，鳞甲映出九曜星光，蹄落之处地火翻涌，非大机缘者不可驯服。" },
    { 灵兽Type.火7, "生有赤色龙角的焚天蛟龙，腾空时云层尽染朱霞，吐息可熔金断岳，为火系蛟属之至尊。" },
    { 灵兽Type.火8, "自太初离火中涅槃而生的神凰，万火之祖，展翼则天穹赤透，其焰可焚尽诸天浊气，唯传说中可见。" },

    // 黑暗系
    { 灵兽Type.暗1, "藏身于墙隙阴影中的小鼠，能短距遁入暗影，以恐惧为食，越是在幽暗处越难捕捉。" },
    { 灵兽Type.暗2, "双瞳如夜的黑猫，可在黑暗中视物如昼，其瞳中所映之影可令敌人陷入短暂梦魇。" },
    { 灵兽Type.暗3, "结网于古墓幽穴的暗影蜘蛛，蛛丝无色无光，触之则被拖入影中，悄无声息。" },
    { 灵兽Type.暗4, "通体墨黑的冥界之鸦，栖息于枯枝坟头，其啼鸣可引来阴风，能穿梭阴阳两界传讯。" },
    { 灵兽Type.暗5, "游弋于暗渊的巨蛇，鳞片能吞噬光线，所过之处尽成墨色，被其缠绕者神魂俱沉。" },
    { 灵兽Type.暗6, "出没于幽都梦境中的貘兽，以噩梦为食，亦可吞噬敌人的记忆与斗志，令人恍惚失神。" },
    { 灵兽Type.暗7, "盘踞九幽之底的噬魂蛟，龙身覆满幽焰，所噬之魂皆化为自身之力，为冥河守门之凶物。" },
    { 灵兽Type.暗8, "太虚之中沉浮于冥河源头的烛龙，睁眼为昼闭眼为夜，吞吐幽冥之气，万魂之主，传说见之者不入轮回。" },

    // 物理系
    { 灵兽Type.物1, "外壳坚如岩石的小虫，平时蜷缩如卵石，受击时以硬化甲壳反弹伤害，是天然的活盾。" },
    { 灵兽Type.物2, "前爪覆铁般坚硬的獾类，善掘地筑巢，一爪可裂石板，性情执拗，认准的猎物绝不放弃。" },
    { 灵兽Type.物3, "臂力惊人的巨猿，能徒手掰断合抱巨木、掀翻山岩，性情暴躁，领地意识极强。" },
    { 灵兽Type.物4, "前肢化为风刃的螳形灵兽，挥刃快如疾风，可斩落飞叶于半空，一击断石而不留痕。" },
    { 灵兽Type.物5, "体型如小山般的巨犀，独角可撞塌城垣，四蹄踏地山岳震动，冲锋之势无可阻挡。" },
    { 灵兽Type.物6, "身披金鳞的狻猊灵兽，拳掌可碎金石，吼声可震慑百兽，兼有金刚不坏之躯与狮王之威。" },
    { 灵兽Type.物7, "羽翼如天罡利刃的巨鹏，一翅可裂长空，俯冲之时如陨星坠地，以纯粹之力破开万法。" },
    { 灵兽Type.物8, "传说中开天辟地之猿，肩可扛岳、掌可裂空，一怒则山河易形，为物理系灵兽之极。" },
    
    // 冰霜系
    { 灵兽Type.冰1, "毛茸茸如雪团的兔形灵兽，所过之处凝起薄霜，受惊时蹦跳逃窜，留下一路冰晶脚印。" },
    { 灵兽Type.冰2, "皮毛下隐现冰棱的貂类，行动敏捷如风，吐息可瞬间冻结猎物，性喜寒潭深谷。" },
    { 灵兽Type.冰3, "羽白如雪、翩然起舞的仙鹤，翼间寒气缭绕，飞过之处飘落霜羽，被视为冰之祥瑞。" },
    { 灵兽Type.冰4, "龟甲覆满寒潭之冰的巨龟，行动虽缓却坚不可摧，甲壳所凝之冰可反弹法术，寿元极长。" },    { 灵兽Type.冰5, "通体银白的玄冰之狼，群居于雪原极地，嚎叫可引来暴风雪，獠牙所触之处尽结冰霜。" },
    { 灵兽Type.冰6, "凛冬之地的熊形魁兽，肩背覆着万年玄冰，一掌拍下可冻结方圆数丈，冬眠时化为冰川。" },
    { 灵兽Type.冰7, "游于极寒霜渊之底的鲲形巨兽，身躯横亘如岛屿，摆尾可掀起滔天冰浪，沉浮皆引极寒。" },
    { 灵兽Type.冰8, "太阴之气孕育的玄冰真龙，鳞甲皆为永冻之晶，吐息可冰封千里，为冰霜系之至尊。" },

    // 雷电系
    { 灵兽Type.电1, "腹部储有微弱电流的小虫，成群时能放出连锁电光，常于雷雨前伏于叶背充电。" },
    { 灵兽Type.电2, "皮毛间隐现紫纹的貂类，奔跑时带起细碎电弧，尾尖放电可击昏小型猎物，行动迅如闪电。" },
    { 灵兽Type.电3, "鸣声如雷的蛙形灵兽，背上纹路天然成雷符，鼓噪之时可引落小股天雷，雨夜尤盛。" },
    { 灵兽Type.电4, "翼展带电的紫电之鹰，俯冲时双翼划出电弧，可从高空引雷击地，视野所及皆在其雷霆之下。" },
    { 灵兽Type.电5, "身法如雷的豹形灵兽，奔跑时化作一道电光，足下雷纹迸发，瞬息之间可越数十丈。" },
    { 灵兽Type.电6, "栖息于雷泽的巨犀，独角如引雷之针，雷雨之时周身缠绕电网，冲撞间电光炸裂。" },
    { 灵兽Type.电7, "翱翔于九霄之上的雷鹏，双翼招引天雷，鸣叫之声伴滚滚雷音，一落则万雷随行。" },
    { 灵兽Type.电8, "混沌紫雷所化的麒麟圣兽，踏雷而行、角放紫电，其所至之处雷云自聚，为雷电系之极致。" },
};
    public static Dictionary<灵兽Type, string> 灵兽名 = new Dictionary<灵兽Type, string>()
    {
        // 火焰系
        { 灵兽Type.火1, "火绒鼠" },
        { 灵兽Type.火2, "赤焰狐" },
        { 灵兽Type.火3, "熔岩蜥" },
        { 灵兽Type.火4, "炎翎雀" },
        { 灵兽Type.火5, "焚山虎" },
        { 灵兽Type.火6, "九曜火麟" },
        { 灵兽Type.火7, "赤霄焚天蛟" },
        { 灵兽Type.火8, "太初离火神凰" },

        // 黑暗系
        { 灵兽Type.暗1, "影隙鼠" },
        { 灵兽Type.暗2, "夜瞳猫" },
        { 灵兽Type.暗3, "蚀影蛛" },
        { 灵兽Type.暗4, "冥鸦" },
        { 灵兽Type.暗5, "暗渊蛇" },
        { 灵兽Type.暗6, "幽都梦貘" },
        { 灵兽Type.暗7, "九幽噬魂蛟" },
        { 灵兽Type.暗8, "太虚冥河烛龙" },

        // 物理系
        { 灵兽Type.物1, "石甲虫" },
        { 灵兽Type.物2, "铁爪獾" },
        { 灵兽Type.物3, "裂山猿" },
        { 灵兽Type.物4, "风刃螳" },
        { 灵兽Type.物5, "撼岳犀" },
        { 灵兽Type.物6, "金身狻猊" },
        { 灵兽Type.物7, "天罡裂空鹏" },
        { 灵兽Type.物8, "盘古开岳神猿" },

        // 冰霜系
        { 灵兽Type.冰1, "霜团兔" },
        { 灵兽Type.冰2, "冰棱貂" },
        { 灵兽Type.冰3, "雪羽鹤" },
        { 灵兽Type.冰4, "寒潭龟" },
        { 灵兽Type.冰5, "玄冰狼" },
        { 灵兽Type.冰6, "凛冬熊魁" },
        { 灵兽Type.冰7, "极寒霜渊鲲" },
        { 灵兽Type.冰8, "太阴玄冰龙" },

        // 雷电系
        { 灵兽Type.电1, "电光虫" },
        { 灵兽Type.电2, "雷纹貂" },
        { 灵兽Type.电3, "鸣雷蛙" },
        { 灵兽Type.电4, "紫电鹰" },
        { 灵兽Type.电5, "奔雷豹" },
        { 灵兽Type.电6, "雷泽犀" },
        { 灵兽Type.电7, "九霄雷鹏" },
        { 灵兽Type.电8, "混沌紫雷麒麟" },
    };
    public static Dictionary<灵兽Type, YuanSuType> 灵兽元素 = new Dictionary<灵兽Type, YuanSuType>()
    {
        // 火焰系
        { 灵兽Type.火1, YuanSuType.火 },
        { 灵兽Type.火2, YuanSuType.火 },
        { 灵兽Type.火3, YuanSuType.火 },
        { 灵兽Type.火4, YuanSuType.火 },
        { 灵兽Type.火5, YuanSuType.火 },
        { 灵兽Type.火6, YuanSuType.火 },
        { 灵兽Type.火7, YuanSuType.火 },
        { 灵兽Type.火8, YuanSuType.火 },

        // 黑暗系
        { 灵兽Type.暗1, YuanSuType.黑暗 },
        { 灵兽Type.暗2, YuanSuType.黑暗 },
        { 灵兽Type.暗3, YuanSuType.黑暗 },
        { 灵兽Type.暗4, YuanSuType.黑暗 },
        { 灵兽Type.暗5, YuanSuType.黑暗 },
        { 灵兽Type.暗6, YuanSuType.黑暗 },
        { 灵兽Type.暗7, YuanSuType.黑暗 },
        { 灵兽Type.暗8, YuanSuType.黑暗 },

        // 物理系
        { 灵兽Type.物1, YuanSuType.物理 },
        { 灵兽Type.物2, YuanSuType.物理 },
        { 灵兽Type.物3, YuanSuType.物理 },
        { 灵兽Type.物4, YuanSuType.物理 },
        { 灵兽Type.物5, YuanSuType.物理 },
        { 灵兽Type.物6, YuanSuType.物理 },
        { 灵兽Type.物7, YuanSuType.物理 },
        { 灵兽Type.物8, YuanSuType.物理 },

        // 冰霜系
        { 灵兽Type.冰1, YuanSuType.冰 },
        { 灵兽Type.冰2, YuanSuType.冰 },
        { 灵兽Type.冰3, YuanSuType.冰 },
        { 灵兽Type.冰4, YuanSuType.冰 },
        { 灵兽Type.冰5, YuanSuType.冰 },
        { 灵兽Type.冰6, YuanSuType.冰 },
        { 灵兽Type.冰7, YuanSuType.冰 },
        { 灵兽Type.冰8, YuanSuType.冰 },

        // 雷电系
        { 灵兽Type.电1, YuanSuType.电 },
        { 灵兽Type.电2, YuanSuType.电 },
        { 灵兽Type.电3, YuanSuType.电 },
        { 灵兽Type.电4, YuanSuType.电 },
        { 灵兽Type.电5, YuanSuType.电 },
        { 灵兽Type.电6, YuanSuType.电 },
        { 灵兽Type.电7, YuanSuType.电 },
        { 灵兽Type.电8, YuanSuType.电 },
    };
    public static Dictionary<QualityType, List<灵兽Type>> 灵兽品质List = new Dictionary<QualityType, List<灵兽Type>>()
    {
        {
            QualityType.黄品, new List<灵兽Type>()
            {
                灵兽Type.火1, 灵兽Type.暗1, 灵兽Type.物1, 灵兽Type.冰1, 灵兽Type.电1
            }
        },
        {
            QualityType.玄品, new List<灵兽Type>()
            {
                灵兽Type.火2, 灵兽Type.暗2, 灵兽Type.物2, 灵兽Type.冰2, 灵兽Type.电2
            }
        },
        {
            QualityType.地品, new List<灵兽Type>()
            {
                灵兽Type.火3, 灵兽Type.暗3, 灵兽Type.物3, 灵兽Type.冰3, 灵兽Type.电3
            }
        },
        {
            QualityType.天品, new List<灵兽Type>()
            {
                灵兽Type.火4, 灵兽Type.暗4, 灵兽Type.物4, 灵兽Type.冰4, 灵兽Type.电4
            }
        },
        {
            QualityType.宇品, new List<灵兽Type>()
            {
                灵兽Type.火5, 灵兽Type.暗5, 灵兽Type.物5, 灵兽Type.冰5, 灵兽Type.电5
            }
        },
        {
            QualityType.宙品, new List<灵兽Type>()
            {
                灵兽Type.火6, 灵兽Type.暗6, 灵兽Type.物6, 灵兽Type.冰6, 灵兽Type.电6
            }
        },
        {
            QualityType.洪品, new List<灵兽Type>()
            {
                灵兽Type.火7, 灵兽Type.暗7, 灵兽Type.物7, 灵兽Type.冰7, 灵兽Type.电7
            }
        },
        {
            QualityType.荒品, new List<灵兽Type>()
            {
                灵兽Type.火8, 灵兽Type.暗8, 灵兽Type.物8, 灵兽Type.冰8, 灵兽Type.电8
            }
        },
    };

    public static Dictionary<灵兽Type, QualityType> 灵兽品质 = new Dictionary<灵兽Type, QualityType>()
    {
        // 火焰系
        { 灵兽Type.火1, QualityType.黄品 },
        { 灵兽Type.火2, QualityType.玄品 },
        { 灵兽Type.火3, QualityType.地品 },
        { 灵兽Type.火4, QualityType.天品 },
        { 灵兽Type.火5, QualityType.宇品 },
        { 灵兽Type.火6, QualityType.宙品 },
        { 灵兽Type.火7, QualityType.洪品 },
        { 灵兽Type.火8, QualityType.荒品 },

        // 黑暗系
        { 灵兽Type.暗1, QualityType.黄品 },
        { 灵兽Type.暗2, QualityType.玄品 },
        { 灵兽Type.暗3, QualityType.地品 },
        { 灵兽Type.暗4, QualityType.天品 },
        { 灵兽Type.暗5, QualityType.宇品 },
        { 灵兽Type.暗6, QualityType.宙品 },
        { 灵兽Type.暗7, QualityType.洪品 },
        { 灵兽Type.暗8, QualityType.荒品 },

        // 物理系
        { 灵兽Type.物1, QualityType.黄品 },
        { 灵兽Type.物2, QualityType.玄品 },
        { 灵兽Type.物3, QualityType.地品 },
        { 灵兽Type.物4, QualityType.天品 },
        { 灵兽Type.物5, QualityType.宇品 },
        { 灵兽Type.物6, QualityType.宙品 },
        { 灵兽Type.物7, QualityType.洪品 },
        { 灵兽Type.物8, QualityType.荒品 },

        // 冰霜系
        { 灵兽Type.冰1, QualityType.黄品 },
        { 灵兽Type.冰2, QualityType.玄品 },
        { 灵兽Type.冰3, QualityType.地品 },
        { 灵兽Type.冰4, QualityType.天品 },
        { 灵兽Type.冰5, QualityType.宇品 },
        { 灵兽Type.冰6, QualityType.宙品 },
        { 灵兽Type.冰7, QualityType.洪品 },
        { 灵兽Type.冰8, QualityType.荒品 },

        // 雷电系
        { 灵兽Type.电1, QualityType.黄品 },
        { 灵兽Type.电2, QualityType.玄品 },
        { 灵兽Type.电3, QualityType.地品 },
        { 灵兽Type.电4, QualityType.天品 },
        { 灵兽Type.电5, QualityType.宇品 },
        { 灵兽Type.电6, QualityType.宙品 },
        { 灵兽Type.电7, QualityType.洪品 },
        { 灵兽Type.电8, QualityType.荒品 },
    };

    public static List<float> 灵兽蛋概率 = new List<float>()
    {
        7688.89f,2000,250,50,10,1f,0.1f,0.01f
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

    // ================= 血脉名 =================
    private static readonly Dictionary<血脉Type, 语言Key> 血脉名多语言原文 = new Dictionary<血脉Type, 语言Key>()
    {
        { 血脉Type.凡品, new 语言Key(){ 简体中文="凡品", 繁体中文="凡品", 英文="Mortal", 日文="凡品", 韩文="범품", 泰文="สามัญ" } },
        { 血脉Type.良品, new 语言Key(){ 简体中文="良品", 繁体中文="良品", 英文="Fine", 日文="良品", 韩文="양품", 泰文="ดี" } },
        { 血脉Type.上品, new 语言Key(){ 简体中文="上品", 繁体中文="上品", 英文="Superior", 日文="上品", 韩文="상품", 泰文="ชั้นสูง" } },
        { 血脉Type.变异, new 语言Key(){ 简体中文="变异", 繁体中文="變異", 英文="Mutant", 日文="変異", 韩文="변이", 泰文="กลายพันธุ์" } },
        { 血脉Type.卓越, new 语言Key(){ 简体中文="卓越", 繁体中文="卓越", 英文="Elite", 日文="卓越", 韩文="탁월", 泰文="ยอดเยี่ยม" } },
        { 血脉Type.完美, new 语言Key(){ 简体中文="完美", 繁体中文="完美", 英文="Perfect", 日文="完美", 韩文="완벽", 泰文="สมบูรณ์" } },
        { 血脉Type.绝品, new 语言Key(){ 简体中文="绝品", 繁体中文="絕品", 英文="Peerless", 日文="絶品", 韩文="절품", 泰文="เลิศ" } },
        { 血脉Type.至尊, new 语言Key(){ 简体中文="至尊", 繁体中文="至尊", 英文="Sovereign", 日文="至尊", 韩文="지존", 泰文="สูงสุด" } },
    };

    private static readonly Dictionary<语言Type, Dictionary<血脉Type, string>> 多语言血脉名缓存
        = new Dictionary<语言Type, Dictionary<血脉Type, string>>();

    /// <summary>血脉名：按当前语言即时返回；简中直接返回原表，其余语言构建后按语言缓存。</summary>
    public static Dictionary<血脉Type, string> 多语言血脉Name
    {
        get
        {
            var lang = PlayerData.S.当前语言;
            if (lang == 语言Type.简体中文) return 血脉Name;
            if (!多语言血脉名缓存.TryGetValue(lang, out var dict))
            {
                dict = new Dictionary<血脉Type, string>();
                foreach (var kv in 血脉Name)
                    dict[kv.Key] = 血脉名多语言原文.TryGetValue(kv.Key, out var key) ? 取多语言(key) : kv.Value;
                多语言血脉名缓存[lang] = dict;
            }
            return dict;
        }
    }

    // ================= 灵兽名 =================
    private static readonly Dictionary<灵兽Type, 语言Key> 灵兽名多语言原文 = new Dictionary<灵兽Type, 语言Key>()
    {
        // 火焰系
        { 灵兽Type.火1, new 语言Key(){ 简体中文="火绒鼠", 繁体中文="火絨鼠", 英文="Fire Mouse", 日文="火絨鼠", 韩文="화융서", 泰文="หนูไฟ" } },
        { 灵兽Type.火2, new 语言Key(){ 简体中文="赤焰狐", 繁体中文="赤焰狐", 英文="Flame Fox", 日文="赤炎狐", 韩文="적염호", 泰文="จิ้งจอกไฟ" } },
        { 灵兽Type.火3, new 语言Key(){ 简体中文="熔岩蜥", 繁体中文="熔岩蜥", 英文="Lava Lizard", 日文="熔岩蜥", 韩文="용암석", 泰文="กิ้งก่าลาวา" } },
        { 灵兽Type.火4, new 语言Key(){ 简体中文="炎翎雀", 繁体中文="炎翎雀", 英文="Ember Sparrow", 日文="炎翎雀", 韩文="염령작", 泰文="นกเพลิง" } },
        { 灵兽Type.火5, new 语言Key(){ 简体中文="焚山虎", 繁体中文="焚山虎", 英文="Blaze Tiger", 日文="焚山虎", 韩文="분산호", 泰文="เสือเพลิง" } },
        { 灵兽Type.火6, new 语言Key(){ 简体中文="九曜火麟", 繁体中文="九曜火麟", 英文="Fire Qilin", 日文="九曜火麟", 韩文="구요화린", 泰文="กิเลนไฟ" } },
        { 灵兽Type.火7, new 语言Key(){ 简体中文="赤霄焚天蛟", 繁体中文="赤霄焚天蛟", 英文="Crimson Python", 日文="赤霄焚天蛟", 韩文="적소분천교", 泰文="มังกรเพลิง" } },
        { 灵兽Type.火8, new 语言Key(){ 简体中文="太初离火神凰", 繁体中文="太初離火神凰", 英文="Primal Phoenix", 日文="太初離火神凰", 韩文="태초리화신황", 泰文="ฟีนิกซ์ปฐม" } },

        // 黑暗系
        { 灵兽Type.暗1, new 语言Key(){ 简体中文="影隙鼠", 繁体中文="影隙鼠", 英文="Shadow Rat", 日文="影隙鼠", 韩文="영극서", 泰文="หนูเงา" } },
        { 灵兽Type.暗2, new 语言Key(){ 简体中文="夜瞳猫", 繁体中文="夜瞳貓", 英文="Night Cat", 日文="夜瞳猫", 韩文="야동묘", 泰文="แมวราตรี" } },
        { 灵兽Type.暗3, new 语言Key(){ 简体中文="蚀影蛛", 繁体中文="蝕影蛛", 英文="Shade Spider", 日文="蝕影蛛", 韩文="식영주", 泰文="แมงมุมเงา" } },
        { 灵兽Type.暗4, new 语言Key(){ 简体中文="冥鸦", 繁体中文="冥鴉", 英文="Dark Raven", 日文="冥鴉", 韩文="명아", 泰文="อีกาสวรรค์" } },
        { 灵兽Type.暗5, new 语言Key(){ 简体中文="暗渊蛇", 繁体中文="暗淵蛇", 英文="Abyss Snake", 日文="暗淵蛇", 韩文="암연사", 泰文="งูเหวนรก" } },
        { 灵兽Type.暗6, new 语言Key(){ 简体中文="幽都梦貘", 繁体中文="幽都夢貘", 英文="Dream Tapir", 日文="幽都夢貘", 韩文="유도몽맥", 泰文="สมเสร็จฝัน" } },
        { 灵兽Type.暗7, new 语言Key(){ 简体中文="九幽噬魂蛟", 繁体中文="九幽噬魂蛟", 英文="Soul Devourer", 日文="九幽噬魂蛟", 韩文="구유서혼교", 泰文="มังกรกินวิญญาณ" } },
        { 灵兽Type.暗8, new 语言Key(){ 简体中文="太虚冥河烛龙", 繁体中文="太虛冥河燭龍", 英文="Void Dragon", 日文="太虛冥河燭龍", 韩文="태허명하촉룡", 泰文="มังกรสุญญตา" } },

        // 物理系
        { 灵兽Type.物1, new 语言Key(){ 简体中文="石甲虫", 繁体中文="石甲蟲", 英文="Stone Beetle", 日文="石甲蟲", 韩文="석갑충", 泰文="ด้วงหิน" } },
        { 灵兽Type.物2, new 语言Key(){ 简体中文="铁爪獾", 繁体中文="鐵爪獾", 英文="Iron Badger", 日文="鉄爪獾", 韩文="철조환", 泰文="แบดเจอร์เหล็ก" } },
        { 灵兽Type.物3, new 语言Key(){ 简体中文="裂山猿", 繁体中文="裂山猿", 英文="Mountain Ape", 日文="裂山猿", 韩文="열산원", 泰文="ลิงเขา" } },
        { 灵兽Type.物4, new 语言Key(){ 简体中文="风刃螳", 繁体中文="風刃螳", 英文="Wind Mantis", 日文="風刃螳", 韩文="풍인당", 泰文="ตั๊กแตนลม" } },
        { 灵兽Type.物5, new 语言Key(){ 简体中文="撼岳犀", 繁体中文="撼嶽犀", 英文="Quake Rhino", 日文="撼嶽犀", 韩文="감악서", 泰文="แรดสะเทือน" } },
        { 灵兽Type.物6, new 语言Key(){ 简体中文="金身狻猊", 繁体中文="金身狻猊", 英文="Golden Lion", 日文="金身狻猊", 韩文="금신산예", 泰文="สิงห์ทอง" } },
        { 灵兽Type.物7, new 语言Key(){ 简体中文="天罡裂空鹏", 繁体中文="天罡裂空鵬", 英文="Sky Roc", 日文="天罡裂空鵬", 韩文="천강열공붕", 泰文="ร็อคสวรรค์" } },
        { 灵兽Type.物8, new 语言Key(){ 简体中文="盘古开岳神猿", 繁体中文="盤古開岳神猿", 英文="Pangu Ape", 日文="盤古開岳神猿", 韩文="반고개악신원", 泰文="วานรปังกู" } },

        // 冰霜系
        { 灵兽Type.冰1, new 语言Key(){ 简体中文="霜团兔", 繁体中文="霜團兔", 英文="Frost Rabbit", 日文="霜団兎", 韩文="상단토", 泰文="กระต่ายน้ำค้าง" } },
        { 灵兽Type.冰2, new 语言Key(){ 简体中文="冰棱貂", 繁体中文="冰稜貂", 英文="Ice Marten", 日文="氷稜貂", 韩文="빙릉초", 泰文="พังพอนน้ำแข็ง" } },
        { 灵兽Type.冰3, new 语言Key(){ 简体中文="雪羽鹤", 繁体中文="雪羽鶴", 英文="Snow Crane", 日文="雪羽鶴", 韩文="설우학", 泰文="นกกระเรียนหิมะ" } },
        { 灵兽Type.冰4, new 语言Key(){ 简体中文="寒潭龟", 繁体中文="寒潭龜", 英文="Cold Turtle", 日文="寒潭亀", 韩文="한담귀", 泰文="เต่าหนาว" } },
        { 灵兽Type.冰5, new 语言Key(){ 简体中文="玄冰狼", 繁体中文="玄冰狼", 英文="Frost Wolf", 日文="玄氷狼", 韩文="현빙랑", 泰文="หมาป่าน้ำแข็ง" } },
        { 灵兽Type.冰6, new 语言Key(){ 简体中文="凛冬熊魁", 繁体中文="凜冬熊魁", 英文="Winter Bear", 日文="凛冬熊魁", 韩文="늠동웅괴", 泰文="หมีเหมันต์" } },
        { 灵兽Type.冰7, new 语言Key(){ 简体中文="极寒霜渊鲲", 繁体中文="極寒霜淵鯤", 英文="Frost Kun", 日文="極寒霜淵鯤", 韩文="극한상연곤", 泰文="กุนน้ำแข็ง" } },
        { 灵兽Type.冰8, new 语言Key(){ 简体中文="太阴玄冰龙", 繁体中文="太陰玄冰龍", 英文="Lunar Dragon", 日文="太陰玄氷龍", 韩文="태음현빙룡", 泰文="มังกรจันทรา" } },

        // 雷电系
        { 灵兽Type.电1, new 语言Key(){ 简体中文="电光虫", 繁体中文="電光蟲", 英文="Spark Bug", 日文="電光虫", 韩文="전광충", 泰文="ด้วงไฟฟ้า" } },
        { 灵兽Type.电2, new 语言Key(){ 简体中文="雷纹貂", 繁体中文="雷紋貂", 英文="Thunder Marten", 日文="雷紋貂", 韩文="뇌문초", 泰文="พังพอนสายฟ้า" } },
        { 灵兽Type.电3, new 语言Key(){ 简体中文="鸣雷蛙", 繁体中文="鳴雷蛙", 英文="Thunder Frog", 日文="鳴雷蛙", 韩文="명뢰와", 泰文="กบสายฟ้า" } },
        { 灵兽Type.电4, new 语言Key(){ 简体中文="紫电鹰", 繁体中文="紫電鷹", 英文="Violet Eagle", 日文="紫電鷹", 韩文="자전응", 泰文="อินทรีม่วง" } },
        { 灵兽Type.电5, new 语言Key(){ 简体中文="奔雷豹", 繁体中文="奔雷豹", 英文="Thunder Leopard", 日文="奔雷豹", 韩文="분뢰표", 泰文="เสือดาวสายฟ้า" } },
        { 灵兽Type.电6, new 语言Key(){ 简体中文="雷泽犀", 繁体中文="雷澤犀", 英文="Thunder Rhino", 日文="雷沢犀", 韩文="뇌택서", 泰文="แรดสายฟ้า" } },
        { 灵兽Type.电7, new 语言Key(){ 简体中文="九霄雷鹏", 繁体中文="九霄雷鵬", 英文="Sky Thunder Roc", 日文="九霄雷鵬", 韩文="구소뢰붕", 泰文="ร็อคสายฟ้า" } },
        { 灵兽Type.电8, new 语言Key(){ 简体中文="混沌紫雷麒麟", 繁体中文="混沌紫雷麒麟", 英文="Chaos Qilin", 日文="混沌紫雷麒麟", 韩文="혼돈자뢰기린", 泰文="กิเลนสายฟ้า" } },
    };

    private static readonly Dictionary<语言Type, Dictionary<灵兽Type, string>> 多语言灵兽名缓存
        = new Dictionary<语言Type, Dictionary<灵兽Type, string>>();

    /// <summary>灵兽名：按当前语言即时返回；简中直接返回原表，其余语言构建后按语言缓存。</summary>
    public static Dictionary<灵兽Type, string> 多语言灵兽名
    {
        get
        {
            var lang = PlayerData.S.当前语言;
            if (lang == 语言Type.简体中文) return 灵兽名;
            if (!多语言灵兽名缓存.TryGetValue(lang, out var dict))
            {
                dict = new Dictionary<灵兽Type, string>();
                foreach (var kv in 灵兽名)
                    dict[kv.Key] = 灵兽名多语言原文.TryGetValue(kv.Key, out var key) ? 取多语言(key) : kv.Value;
                多语言灵兽名缓存[lang] = dict;
            }
            return dict;
        }
    }

}
