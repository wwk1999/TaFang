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
        { 血脉Type.凡品, new 语言Key(){ 简体中文="凡品", 繁体中文="凡品", 英文="Base", 日文="凡品", 韩文="범품", 泰文="สามัญ" } },
        { 血脉Type.良品, new 语言Key(){ 简体中文="良品", 繁体中文="良品", 英文="Fine", 日文="良品", 韩文="양품", 泰文="ดี" } },
        { 血脉Type.上品, new 语言Key(){ 简体中文="上品", 繁体中文="上品", 英文="High", 日文="上品", 韩文="상품", 泰文="สูง" } },
        { 血脉Type.变异, new 语言Key(){ 简体中文="变异", 繁体中文="變異", 英文="Mutant", 日文="変異", 韩文="변이", 泰文="กลาย" } },
        { 血脉Type.卓越, new 语言Key(){ 简体中文="卓越", 繁体中文="卓越", 英文="Elite", 日文="卓越", 韩文="탁월", 泰文="เด่น" } },
        { 血脉Type.完美, new 语言Key(){ 简体中文="完美", 繁体中文="完美", 英文="Pure", 日文="完美", 韩文="완벽", 泰文="สมบูรณ์" } },
        { 血脉Type.绝品, new 语言Key(){ 简体中文="绝品", 繁体中文="絕品", 英文="Epic", 日文="絶品", 韩文="절품", 泰文="เลิศ" } },
        { 血脉Type.至尊, new 语言Key(){ 简体中文="至尊", 繁体中文="至尊", 英文="Apex", 日文="至尊", 韩文="지존", 泰文="สูงสุด" } },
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

    private static readonly Dictionary<阶段Type, 语言Key> 阶段名多语言原文 = new Dictionary<阶段Type, 语言Key>()
    {
        { 阶段Type.幼生期, new 语言Key(){ 简体中文="幼生期", 繁体中文="幼生期", 英文="Young", 日文="幼生期", 韩文="유생기", 泰文="วัยอ่อน" } },
        { 阶段Type.成长期, new 语言Key(){ 简体中文="成长期", 繁体中文="成長期", 英文="Growth", 日文="成長期", 韩文="성장기", 泰文="วัยโต" } },
        { 阶段Type.完全体, new 语言Key(){ 简体中文="完全体", 繁体中文="完全體", 英文="Adult", 日文="完全体", 韩文="완전체", 泰文="เต็มวัย" } },
        { 阶段Type.脱变期, new 语言Key(){ 简体中文="脱变期", 繁体中文="脫變期", 英文="Molt", 日文="脱皮期", 韩文="탈피기", 泰文="ลอกคราบ" } },
        { 阶段Type.灵化期, new 语言Key(){ 简体中文="灵化期", 繁体中文="靈化期", 英文="Spirit", 日文="霊化期", 韩文="영화기", 泰文="วิญญาณ" } },
        { 阶段Type.归元体, new 语言Key(){ 简体中文="归元体", 繁体中文="歸元體", 英文="Origin", 日文="帰元体", 韩文="귀원체", 泰文="คืนต้น" } },
        { 阶段Type.通神体, new 语言Key(){ 简体中文="通神体", 繁体中文="通神體", 英文="Divine", 日文="通神体", 韩文="통신체", 泰文="เทพ" } },
        { 阶段Type.本源体, new 语言Key(){ 简体中文="本源体", 繁体中文="本源體", 英文="Source", 日文="本源体", 韩文="본원체", 泰文="ต้นตอ" } },
    };

    private static readonly Dictionary<语言Type, Dictionary<阶段Type, string>> 多语言阶段名缓存
        = new Dictionary<语言Type, Dictionary<阶段Type, string>>();

    public static Dictionary<阶段Type, string> 多语言阶段Name
    {
        get
        {
            var lang = PlayerData.S.当前语言;
            if (lang == 语言Type.简体中文) return 阶段Name;
            if (!多语言阶段名缓存.TryGetValue(lang, out var dict))
            {
                dict = new Dictionary<阶段Type, string>();
                foreach (var kv in 阶段Name)
                    dict[kv.Key] = 阶段名多语言原文.TryGetValue(kv.Key, out var key) ? 取多语言(key) : kv.Value;
                多语言阶段名缓存[lang] = dict;
            }
            return dict;
        }
    }

    // ================= 灵兽介绍 =================
    private static readonly Dictionary<灵兽Type, 语言Key> 灵兽介绍多语言原文 = new Dictionary<灵兽Type, 语言Key>()
    {
        // 火焰系
        { 灵兽Type.火1, new 语言Key(){ 简体中文="栖息于火山灰中的小巧鼠类，尾尖常年燃着一簇火苗，受惊时会喷出火星吓退敌人。", 繁体中文="棲息於火山灰中的小巧鼠類，尾尖常年燃著一簇火苗，受驚時會噴出火星嚇退敵人。", 英文="An ash-dwelling mouse whose flaming tail sprays sparks when startled.", 日文="火山灰に棲む小さな鼠。尾の炎で火星を飛ばし、敵を驚かせて追い払う。", 韩文="화산재에 사는 작은 쥐. 놀라면 불타는 꼬리에서 불꽃을 튀겨 적을 쫓는다.", 泰文="หนูตัวเล็กในครอกไฟ หางเพลิงพ่นประกายไล่ศัตรูเมื่อตกใจ" } },
        { 灵兽Type.火2, new 语言Key(){ 简体中文="通体赤红的狐形灵兽，三条尾巴各燃一色火焰，擅长以幻火迷惑猎物，性情狡黠而忠诚。", 繁体中文="通體赤紅的狐形靈獸，三條尾巴各燃一色火焰，擅長以幻火迷惑獵物，性情狡黠而忠誠。", 英文="A cunning, loyal crimson fox whose three flame tails weave illusions.", 日文="三本尾に異なる炎を宿す赤狐。幻火で獲物を惑わす、狡黠で忠実な霊獣。", 韩文="세 꼬리에 서로 다른 불꽃을 품은 붉은 여우. 환영의 불로 사냥감을 현혹하며 영리하고 충성스럽다.", 泰文="จิ้งจอกแดงสามหางไฟ ใช้เพลิงมายาล่อเหยื่อ ทั้งเจ้าเล่ห์และซื่อสัตย์" } },
        { 灵兽Type.火3, new 语言Key(){ 简体中文="背覆熔岩甲壳的巨蜥，行走时足下石土焦裂，怒时脊背喷涌岩浆，是火山地带的霸主。", 繁体中文="背覆熔岩甲殼的巨蜥，行走時足下石土焦裂，怒時脊背噴湧岩漿，是火山地帶的霸主。", 英文="A lava-armored giant lizard that scorches the ground and erupts magma when enraged.", 日文="溶岩の甲羅をまとう巨蜥。歩く跡を焦がし、怒ると背中からマグマを噴き出す火山の覇者。", 韩文="용암 갑옷을 두른 거대 도마뱀. 지나는 땅을 태우고 분노하면 등에서 마그마를 뿜는 화산의 지배자다.", 泰文="กิ้งก่ายักษ์เกราะลาวา ย่างเผาพื้นและพ่นแมกมาเมื่อโกรธ เป็นเจ้าแห่งภูเขาไฟ" } },
        { 灵兽Type.火4, new 语言Key(){ 简体中文="羽翎如焰的飞禽，振翅时洒落点点火羽，鸣声清越可引燃枯林，被视为火之吉兆。", 繁体中文="羽翎如焰的飛禽，振翅時灑落點點火羽，鳴聲清越可引燃枯林，被視為火之吉兆。", 英文="A fire-feathered bird that scatters sparks and ignites dead woods with its cry.", 日文="炎の羽をまとう霊鳥。羽ばたきで火の粉をまき、清らかな鳴き声で枯れ林を燃やす火の吉兆。", 韩文="불꽃 깃털을 가진 새. 날갯짓으로 불티를 흩뿌리고 맑은 울음으로 마른 숲을 태우는 불의 길조다.", 泰文="นกขนเพลิง สะบัดปีกพ่นประกายและเผาป่าแห่งด้วยเสียงร้อง เป็นลางดีแห่งไฟ" } },
        { 灵兽Type.火5, new 语言Key(){ 简体中文="额生赤纹的猛虎，咆哮之声震得山石崩裂，浑身皮毛如熔铁般滚烫，一击可焚尽林木。", 繁体中文="額生赤紋的猛虎，咆哮之聲震得山石崩裂，渾身皮毛如熔鐵般滾燙，一擊可焚盡林木。", 英文="A molten-furred tiger whose roar splits stone and whose strike can burn a forest.", 日文="額に赤紋を持つ猛虎。咆哮は岩を裂き、溶鉄の毛並みと一撃で林を焼き尽くす。", 韩文="이마에 붉은 무늬를 지닌 맹호. 포효는 바위를 갈라내고 녹은 쇠 같은 털과 일격으로 숲을 태운다.", 泰文="เสือขนร้อนดั่งเหล็กหลอม เสียงคำรามผ่าหินและการโจมตีเผาผลาญป่า" } },
        { 灵兽Type.火6, new 语言Key(){ 简体中文="传说中驮负九日而行的火麟兽，鳞甲映出九曜星光，蹄落之处地火翻涌，非大机缘者不可驯服。", 繁体中文="傳說中馱負九日而行的火麟獸，鱗甲映出九曜星光，蹄落之處地火翻湧，非大機緣者不可馴服。", 英文="A nine-sun qilin whose starry scales and blazing hooves answer only to the destined.", 日文="九日を背負う伝説の火麟。鱗に九曜の星を映し、蹄の跡に地火を呼ぶ。大縁ある者のみ従う。", 韩文="아홉 태양을 짊어진 전설의 화린. 비늘엔 별빛이 비치고 발굽마다 지화가 솟는다. 큰 인연만이 길들일 수 있다.", 泰文="กิเลนไฟแบกเก้าดวงอาทิตย์ เกล็ดสะท้อนดาวและกีบเรียกไฟใต้พื้น ยอมเชื่องเฉพาะผู้มีวาสนา" } },
        { 灵兽Type.火7, new 语言Key(){ 简体中文="生有赤色龙角的焚天蛟龙，腾空时云层尽染朱霞，吐息可熔金断岳，为火系蛟属之至尊。", 繁体中文="生有赤色龍角的焚天蛟龍，騰空時雲層盡染朱霞，吐息可熔金斷嶽，為火系蛟屬之至尊。", 英文="A red-horned fire jiao whose breath melts gold and splits mountains; lord of its kind.", 日文="赤い龍角を持つ焚天蛟。朱霞を呼び、吐息で金を熔かし山を断つ、火蛟の至尊。", 韩文="붉은 용뿔을 가진 분천교. 하늘을 붉게 물들이고 숨결로 금을 녹이고 산을 끊는 화계 교룡의 지존이다.", 泰文="มังกรเพลิงเขาแดง ลมหายใจหลอมทองและผ่าภูเขา เป็นจอมมังกรไฟ" } },
        { 灵兽Type.火8, new 语言Key(){ 简体中文="自太初离火中涅槃而生的神凰，万火之祖，展翼则天穹赤透，其焰可焚尽诸天浊气，唯传说中可见。", 繁体中文="自太初離火中涅槃而生的神凰，萬火之祖，展翼則天穹赤透，其焰可焚盡諸天濁氣，唯傳說中可見。", 英文="Primal phoenix of Li Fire; its wings redden heaven and its flames purge all realms.", 日文="太初離火から生まれた神凰にして万火の祖。翼は天を赤く染め、炎は諸天の穢れを焼き尽くす。", 韩文="태초 이화에서 태어난 만불의 조상 신황. 날개는 하늘을 붉게 물들이고 불꽃은 모든 세계의 탁기를 태운다.", 泰文="ฟีนิกซ์ศักดิ์สิทธิ์จากไฟหลี่ปฐมกาล บรรพบุรุษแห่งเปลวไฟ ปีกย้อมฟ้าและเผาสิ่งเศร้าหมองทั่วจักรวาล" } },

        // 黑暗系
        { 灵兽Type.暗1, new 语言Key(){ 简体中文="藏身于墙隙阴影中的小鼠，能短距遁入暗影，以恐惧为食，越是在幽暗处越难捕捉。", 繁体中文="藏身於牆隙陰影中的小鼠，能短距遁入暗影，以恐懼為食，越是在幽暗處越難捕捉。", 英文="A fear-eating mouse that slips through shadows and grows elusive in darkness.", 日文="壁の隙間の影に潜む鼠。恐怖を糧に闇を渡り、暗がりほど捕らえ難い。", 韩文="벽 틈의 그림자에 사는 쥐. 공포를 먹고 어둠을 짧게 넘나들며 어두울수록 잡기 어렵다.", 泰文="หนูเงาในซอกผนัง กินความกลัวและล่องผ่านความมืด ยิ่งมืดยิ่งจับยาก" } },
        { 灵兽Type.暗2, new 语言Key(){ 简体中文="双瞳如夜的黑猫，可在黑暗中视物如昼，其瞳中所映之影可令敌人陷入短暂梦魇。", 繁体中文="雙瞳如夜的黑貓，可在黑暗中視物如晝，其瞳中所映之影可令敵人陷入短暫夢魘。", 英文="A night-eyed black cat whose reflected shadows trap foes in brief nightmares.", 日文="夜の瞳を持つ黒猫。闇を昼のように見通し、瞳に映る影で敵を短い悪夢に陥れる。", 韩文="밤빛 눈동자의 검은 고양이. 어둠도 대낮처럼 보고 눈에 비친 그림자로 적을 짧은 악몽에 빠뜨린다.", 泰文="แมวดำตาราตรี มองเห็นในความมืดและใช้เงาในดวงตาขังศัตรูในฝันร้ายชั่วครู่" } },
        { 灵兽Type.暗3, new 语言Key(){ 简体中文="结网于古墓幽穴的暗影蜘蛛，蛛丝无色无光，触之则被拖入影中，悄无声息。", 繁体中文="結網於古墓幽穴的暗影蜘蛛，蛛絲無色無光，觸之則被拖入影中，悄無聲息。", 英文="A tomb spider with invisible silk that silently drags victims into shadow.", 日文="古墓に巣を張る影蜘蛛。無色の糸に触れた獲物を、音もなく影へ引きずり込む。", 韩文="고분에 거미줄을 치는 그림자 거미. 무색의 실에 닿은 상대를 소리 없이 그림자로 끌어들인다.", 泰文="แมงมุมเงาในสุสาน ใยไร้สีลากเหยื่อเข้าสู่เงาอย่างเงียบเชียบ" } },
        { 灵兽Type.暗4, new 语言Key(){ 简体中文="通体墨黑的冥界之鸦，栖息于枯枝坟头，其啼鸣可引来阴风，能穿梭阴阳两界传讯。", 繁体中文="通體墨黑的冥界之鴉，棲息於枯枝墳頭，其啼鳴可引來陰風，能穿梭陰陽兩界傳訊。", 英文="A nether raven that calls chill winds and bears messages between life and death.", 日文="枯枝や墓に棲む冥界の鴉。鳴き声で陰風を呼び、陰陽を渡って消息を届ける。", 韩文="마른 가지와 묘지에 사는 저승 까마귀. 울음으로 음풍을 부르고 생사의 경계를 넘어 소식을 전한다.", 泰文="อีกาแห่งยมโลก เสียงร้องเรียกลมหนาวและส่งสารข้ามโลกคนเป็นกับคนตาย" } },
        { 灵兽Type.暗5, new 语言Key(){ 简体中文="游弋于暗渊的巨蛇，鳞片能吞噬光线，所过之处尽成墨色，被其缠绕者神魂俱沉。", 繁体中文="游弋於暗淵的巨蛇，鱗片能吞噬光線，所過之處盡成墨色，被其纏繞者神魂俱沉。", 英文="An abyssal serpent whose scales swallow light and whose coils sink both body and soul.", 日文="暗淵を泳ぐ巨蛇。鱗は光を呑み、通った跡を墨に変え、絡まれた者の魂を沈める。", 韩文="어두운 심연의 거대 뱀. 비늘이 빛을 삼키고 지나간 자리를 검게 물들이며 휘감긴 자의 혼을 가라앉힌다.", 泰文="งูยักษ์แห่งเหวมืด เกล็ดกลืนแสงและทำทางมืดดำ ผู้ถูกรัดจะจมทั้งกายและวิญญาณ" } },
        { 灵兽Type.暗6, new 语言Key(){ 简体中文="出没于幽都梦境中的貘兽，以噩梦为食，亦可吞噬敌人的记忆与斗志，令人恍惚失神。", 繁体中文="出沒於幽都夢境中的貘獸，以噩夢為食，亦可吞噬敵人的記憶與鬥志，令人恍惚失神。", 英文="A dream tapir that devours nightmares, memories, and fighting spirit, leaving foes dazed.", 日文="幽都の夢に現れる貘。悪夢を食べ、敵の記憶と闘志も呑んで恍惚とさせる。", 韩文="유도의 꿈속에 나타나는 맥. 악몽뿐 아니라 적의 기억과 투지도 삼켜 정신을 아득하게 한다.", 泰文="ตัวสมเสร็จในฝันแห่งยมโลก กินฝันร้าย ความทรงจำ และขวัญกำลังใจจนศัตรูพร่าเลือน" } },
        { 灵兽Type.暗7, new 语言Key(){ 简体中文="盘踞九幽之底的噬魂蛟，龙身覆满幽焰，所噬之魂皆化为自身之力，为冥河守门之凶物。", 繁体中文="盤踞九幽之底的噬魂蛟，龍身覆滿幽焰，所噬之魂皆化為自身之力，為冥河守門之凶物。", 英文="A soul-devouring jiao guarding the nether river, turning every consumed soul into power.", 日文="九幽の底に巣食う噬魂蛟。幽炎をまとい、喰らった魂を力に変える冥河の門番。", 韩文="구유 밑바닥의 서혼교. 유령 불꽃을 두르고 삼킨 혼을 힘으로 바꾸는 명하의 문지기다.", 泰文="มังกรกินวิญญาณใต้เก้านรก เปลวมืดล้อมกายและเปลี่ยนวิญญาณเป็นพลัง เฝ้าแม่น้ำยมโลก" } },
        { 灵兽Type.暗8, new 语言Key(){ 简体中文="太虚之中沉浮于冥河源头的烛龙，睁眼为昼闭眼为夜，吞吐幽冥之气，万魂之主，传说见之者不入轮回。", 繁体中文="太虛之中沉浮於冥河源頭的燭龍，睜眼為晝閉眼為夜，吞吐幽冥之氣，萬魂之主，傳說見之者不入輪迴。", 英文="Void dragon and lord of souls; its eyes govern day and night, and its gaze bars rebirth.", 日文="冥河の源に沈浮する太虚の燭龍。開眼で昼、閉眼で夜を呼ぶ万魂の主。見た者は輪廻を外れるという。", 韩文="명하의 근원에 머무는 태허 촉룡. 눈을 뜨면 낮, 감으면 밤이 되는 만혼의 주인. 본 자는 윤회에서 벗어난다고 한다.", 泰文="มังกรเทียนแห่งสุญญตา ปกครองวิญญาณและกำหนดกลางวันกลางคืนด้วยดวงตา ผู้พบจะหลุดจากวัฏสงสาร" } },

        // 物理系
        { 灵兽Type.物1, new 语言Key(){ 简体中文="外壳坚如岩石的小虫，平时蜷缩如卵石，受击时以硬化甲壳反弹伤害，是天然的活盾。", 繁体中文="外殼堅如岩石的小蟲，平時蜷縮如卵石，受擊時以硬化甲殼反彈傷害，是天然的活盾。", 英文="A rock-shelled beetle that curls into stone and reflects blows like a living shield.", 日文="岩の甲殻を持つ小虫。丸まって石と化し、硬化した甲羅で攻撃を跳ね返す天然の盾。", 韩文="바위 같은 등껍질의 작은 벌레. 몸을 둥글게 말고 단단한 갑각으로 피해를 반사하는 천연 방패다.", 泰文="ด้วงเกราะหิน ขดตัวดั่งก้อนศิลาและสะท้อนความเสียหายด้วยเกราะแข็ง เป็นโล่มีชีวิต" } },
        { 灵兽Type.物2, new 语言Key(){ 简体中文="前爪覆铁般坚硬的獾类，善掘地筑巢，一爪可裂石板，性情执拗，认准的猎物绝不放弃。", 繁体中文="前爪覆鐵般堅硬的獾類，善掘地築巢，一爪可裂石板，性情執拗，認準的獵物絕不放棄。", 英文="A stubborn iron-clawed badger that digs swiftly, splits stone, and never quits its prey.", 日文="鉄の前爪を持つ獾。地を掘り石板を裂き、執拗に獲物を追い続ける。", 韩文="쇠 같은 앞발톱의 오소리. 땅을 잘 파고 석판을 가르며 고집 세게 끝까지 사냥감을 추적한다.", 泰文="แบดเจอร์เล็บเหล็ก ขุดดินเก่งและผ่าแผ่นหิน ดื้อรั้นไม่ยอมปล่อยเหยื่อ" } },
        { 灵兽Type.物3, new 语言Key(){ 简体中文="臂力惊人的巨猿，能徒手掰断合抱巨木、掀翻山岩，性情暴躁，领地意识极强。", 繁体中文="臂力驚人的巨猿，能徒手掰斷合抱巨木、掀翻山巖，性情暴躁，領地意識極強。", 英文="A mighty ape that snaps great trees and hurls boulders; violent and fiercely territorial.", 日文="大木をへし折り岩を投げる力持ちの巨猿。気性が荒く、縄張り意識が強い。", 韩文="큰 나무를 꺾고 바위를 뒤엎는 힘센 거대 유인원. 성격이 난폭하고 영역 의식이 강하다.", 泰文="ลิงยักษ์พลังมหาศาล หักต้นไม้และขว้างหิน อารมณ์รุนแรงและหวงถิ่นมาก" } },
        { 灵兽Type.物4, new 语言Key(){ 简体中文="前肢化为风刃的螳形灵兽，挥刃快如疾风，可斩落飞叶于半空，一击断石而不留痕。", 繁体中文="前肢化為風刃的螳形靈獸，揮刃快如疾風，可斬落飛葉於半空，一擊斷石而不留痕。", 英文="A mantis with wind-blade forelegs that cut leaves midair and slice stone without a trace.", 日文="前肢が風刃と化した螳螂。疾風の斬撃で落葉を切り、石を跡形もなく断つ。", 韩文="앞다리가 바람 칼날인 사마귀. 질풍처럼 휘둘러 날는 잎을 베고 돌을 흔적 없이 자른다.", 泰文="ตั๊กแตนแขนคมลม ฟันใบไม้กลางอากาศและผ่าหินโดยไร้ร่องรอย" } },
        { 灵兽Type.物5, new 语言Key(){ 简体中文="体型如小山般的巨犀，独角可撞塌城垣，四蹄踏地山岳震动，冲锋之势无可阻挡。", 繁体中文="體型如小山般的巨犀，獨角可撞塌城垣，四蹄踏地山嶽震動，衝鋒之勢無可阻擋。", 英文="A mountain-sized rhino whose horn breaches walls and whose unstoppable charge shakes mountains.", 日文="小山のような巨犀。角は城壁を崩し、蹄は山を揺るがす。止まらぬ突進を誇る。", 韩文="작은 산 같은 거대 코뿔소. 뿔로 성벽을 부수고 발굽으로 산을 흔들며 막을 수 없이 돌진한다.", 泰文="แรดใหญ่ดั่งภูเขา เขาพังกำแพงและฝีเท้าสั่นสะเทือนภูผา การพุ่งชนหยุดยาก" } },
        { 灵兽Type.物6, new 语言Key(){ 简体中文="身披金鳞的狻猊灵兽，拳掌可碎金石，吼声可震慑百兽，兼有金刚不坏之躯与狮王之威。", 繁体中文="身披金鱗的狻猊靈獸，拳掌可碎金石，吼聲可震懾百獸，兼有金剛不壞之軀與獅王之威。", 英文="A golden suanni with an unbreakable body, crushing paws, and a beast-taming roar.", 日文="金鱗の狻猊。掌は金石を砕き、吼声は百獣を鎮める。不壊の体と獅子王の威を併せ持つ。", 韩文="금비늘 산예. 주먹은 금석을 부수고 포효는 온갖 짐승을 억누른다. 불괴의 몸과 사자왕의 위엄을 지녔다.", 泰文="สิงห์ซวนหนีเกล็ดทอง กายไม่วอดวาย อุ้งเท้าบดหินและเสียงคำรามข่มสัตว์ทั้งป่า" } },
        { 灵兽Type.物7, new 语言Key(){ 简体中文="羽翼如天罡利刃的巨鹏，一翅可裂长空，俯冲之时如陨星坠地，以纯粹之力破开万法。", 繁体中文="羽翼如天罡利刃的巨鵬，一翅可裂長空，俯衝之時如隕星墜地，以純粹之力破開萬法。", 英文="A giant blade-feathered roc whose sky-splitting dives break all arts by sheer force.", 日文="天罡刃の翼を持つ巨鹏。羽ばたきで空を裂き、隕石の急降下と純粋な力で万法を破る。", 韩文="천강 칼날 깃의 거대 붕새. 날갯짓으로 창공을 가르고 운석처럼 곤두박질쳐 순수한 힘으로 만법을 깬다.", 泰文="ร็อคยักษ์ขนคมดั่งคันตน ปีกผ่าฟ้าและพุ่งดิ่งดั่งอุกกาบาต ทำลายวิชาด้วยพลังล้วน" } },
        { 灵兽Type.物8, new 语言Key(){ 简体中文="传说中开天辟地之猿，肩可扛岳、掌可裂空，一怒则山河易形，为物理系灵兽之极。", 繁体中文="傳說中開天闢地之猿，肩可扛嶽、掌可裂空，一怒則山河易形，為物理系靈獸之極。", 英文="A creation ape that bears mountains and splits space, reshaping the world in its rage.", 日文="開天闢地の伝説の神猿。肩に山を担ぎ掌で空を裂き、怒りで山河を変える物理系の極み。", 韩文="개천벽지의 전설적 신원. 어깨로 산을 메고 손바닥으로 공간을 가르며 분노로 산하를 바꾸는 물리계의 극치다.", 泰文="วานรศักดิ์สิทธิ์ผู้ก่อกำเนิดโลก แบกภูเขาและผ่ามิติ เมื่อโกรธจะเปลี่ยนพสุธา สุดยอดสายกายภาพ" } },

        // 冰霜系
        { 灵兽Type.冰1, new 语言Key(){ 简体中文="毛茸茸如雪团的兔形灵兽，所过之处凝起薄霜，受惊时蹦跳逃窜，留下一路冰晶脚印。", 繁体中文="毛茸茸如雪團的兔形靈獸，所過之處凝起薄霜，受驚時蹦跳逃竄，留下一路冰晶腳印。", 英文="A snowball-furred rabbit that leaves frost and crystal footprints as it bounds away.", 日文="雪玉のような兎。通った跡に霜を置き、驚いて跳ね逃げると氷晶の足跡が続く。", 韩文="눈덩이 같은 토끼. 지나는 곳에 서리가 맺히고 놀라 달아나면 얼음 결정 발자국이 이어진다.", 泰文="กระต่ายขนดั่งก้อนหิมะ ทิ้งน้ำค้างแข็งและรอยเท้าผลึกเมื่อตกใจกระโดดหนี" } },
        { 灵兽Type.冰2, new 语言Key(){ 简体中文="皮毛下隐现冰棱的貂类，行动敏捷如风，吐息可瞬间冻结猎物，性喜寒潭深谷。", 繁体中文="皮毛下隱現冰稜的貂類，行動敏捷如風，吐息可瞬間凍結獵物，性喜寒潭深谷。", 英文="A swift ice-marten whose breath freezes prey instantly and whose fur hides icy spikes.", 日文="毛皮に氷稜を潜ませた貂。風のように素早く、吐息で獲物を一瞬に凍らせ、寒潭を好む。", 韩文="털 아래 얼음 가시를 숨긴 족제비. 바람처럼 빠르고 숨결로 사냥감을 즉시 얼리며 차가운 연못을 좋아한다.", 泰文="พังพอนขนซ่อนหนามน้ำแข็ง ว่องไวดั่งลมและลมหายใจแช่แข็งเหยื่อทันที ชอบหุบเขาหนาว" } },
        { 灵兽Type.冰3, new 语言Key(){ 简体中文="羽白如雪、翩然起舞的仙鹤，翼间寒气缭绕，飞过之处飘落霜羽，被视为冰之祥瑞。", 繁体中文="羽白如雪、翩然起舞的仙鶴，翼間寒氣繚繞，飛過之處飄落霜羽，被視為冰之祥瑞。", 英文="A snow-white crane wreathed in cold mist, scattering frost feathers as an omen of ice.", 日文="雪の白羽を持つ仙鶴。翼から冷気を漂わせ、霜の羽をまきながら舞う氷の祥瑞。", 韩文="눈처럼 흰 선학. 날개에 한기를 두르고 서리 깃털을 흩날리며 나는 얼음의 상서로운 새다.", 泰文="นกกระเรียนขาวหมอกหนาวล้อมปีก โปรยขนน้ำค้างขณะบิน เป็นลางดีแห่งน้ำแข็ง" } },
        { 灵兽Type.冰4, new 语言Key(){ 简体中文="龟甲覆满寒潭之冰的巨龟，行动虽缓却坚不可摧，甲壳所凝之冰可反弹法术，寿元极长。", 繁体中文="龜甲覆滿寒潭之冰的巨龜，行動雖緩卻堅不可摧，甲殼所凝之冰可反彈法術，壽元極長。", 英文="A long-lived turtle with an ice-armored shell that reflects spells and resists all harm.", 日文="寒潭の氷をまとう巨亀。動きは遅いが堅固で、甲羅の氷は術を跳ね返す。寿命も長い。", 韩文="차가운 연못의 얼음으로 뒤덮인 거북. 느리지만 견고하고 등껍질 얼음은 주술을 반사하며 수명이 길다.", 泰文="เต่ายักษ์เกราะน้ำแข็ง ช้าแต่แข็งแกร่ง เกราะสะท้อนเวทและมีอายุยืนยาว" } },
        { 灵兽Type.冰5, new 语言Key(){ 简体中文="通体银白的玄冰之狼，群居于雪原极地，嚎叫可引来暴风雪，獠牙所触之处尽结冰霜。", 繁体中文="通體銀白的玄冰之狼，群居於雪原極地，嚎叫可引來暴風雪，獠牙所觸之處盡結冰霜。", 英文="A silver polar wolf whose howl summons blizzards and whose fangs freeze their mark.", 日文="銀白の玄氷狼。極地に群れ、遠吠えで吹雪を呼び、牙の触れた万物を凍らせる。", 韩文="은백색 현빙 늑대. 극지에서 무리 생활을 한다. 울음은 폭설을 부르고 송곳니가 닿은 곳을 얼린다.", 泰文="หมาป่าน้ำแข็งสีเงินแห่งขั้วโลก เสียงหอนเรียกพายุหิมะและเขี้ยวแช่แข็งทุกสิ่ง" } },
        { 灵兽Type.冰6, new 语言Key(){ 简体中文="凛冬之地的熊形魁兽，肩背覆着万年玄冰，一掌拍下可冻结方圆数丈，冬眠时化为冰川。", 繁体中文="凜冬之地的熊形魁獸，肩背覆著萬年玄冰，一掌拍下可凍結方圓數丈，冬眠時化為冰川。", 英文="A winter bear armored in ancient ice; its slam freezes the land and its sleep forms glaciers.", 日文="万年玄氷を背負う冬の熊魁。掌撃は周囲を凍らせ、冬眠中は氷河と化す。", 韩文="만년 현빙을 등에 진 겨울 곰 괴수. 장타로 주변을 얼리고 동면 중에는 빙하가 된다.", 泰文="หมีเหมันต์เกราะน้ำแข็งหมื่นปี ฝ่ามือแช่แข็งรอบตัวและกลายเป็นธารน้ำแข็งขณะจำศีล" } },
        { 灵兽Type.冰7, new 语言Key(){ 简体中文="游于极寒霜渊之底的鲲形巨兽，身躯横亘如岛屿，摆尾可掀起滔天冰浪，沉浮皆引极寒。", 繁体中文="游於極寒霜淵之底的鯤形巨獸，身軀橫亙如島嶼，擺尾可掀起滔天冰浪，沉浮皆引極寒。", 英文="An island-sized kun of the frozen abyss whose tail raises towering ice waves and bitter cold.", 日文="極寒霜淵に潜む島ほどの鲲。尾を振れば巨大な氷波が起こり、浮沈のたび極寒を呼ぶ。", 韩文="극한 상연에 사는 섬만 한 곤. 꼬리로 거대한 얼음 파도를 일으키고 움직일 때마다 혹한을 부른다.", 泰文="กุนยักษ์ใหญ่ดั่งเกาะใต้เหวน้ำแข็ง หางปัดคลื่นน้ำแข็งสูงและเรียกความหนาวทุกการเคลื่อนไหว" } },
        { 灵兽Type.冰8, new 语言Key(){ 简体中文="太阴之气孕育的玄冰真龙，鳞甲皆为永冻之晶，吐息可冰封千里，为冰霜系之至尊。", 繁体中文="太陰之氣孕育的玄冰真龍，鱗甲皆為永凍之晶，吐息可冰封千里，為冰霜系之至尊。", 英文="A lunar ice dragon with eternal crystal scales whose breath seals a thousand miles in frost.", 日文="太陰の気から生まれた玄氷真龍。永凍晶の鱗を持ち、吐息で千里を氷結する氷霜系の至尊。", 韩文="태음의 기운에서 태어난 현빙 진룡. 영구 결정 비늘을 두르고 숨결로 천 리를 얼리는 빙상계의 지존이다.", 泰文="มังกรน้ำแข็งจันทรา เกล็ดผลึกเยือกแข็งนิรันดร์ ลมหายใจแช่แข็งพันลี้ เป็นจอมสายน้ำแข็ง" } },

        // 雷电系
        { 灵兽Type.电1, new 语言Key(){ 简体中文="腹部储有微弱电流的小虫，成群时能放出连锁电光，常于雷雨前伏于叶背充电。", 繁体中文="腹部儲有微弱電流的小蟲，成群時能放出連鎖電光，常於雷雨前伏於葉背充電。", 英文="A tiny charged bug whose swarms chain lightning and gather under leaves before storms.", 日文="微弱な電気を蓄える小虫。群れで連鎖電光を放ち、雷雨前に葉裏で充電する。", 韩文="미약한 전류를 저장하는 작은 벌레. 무리는 연쇄 전광을 방출하고 뇌우 전 잎 뒤에서 충전한다.", 泰文="แมลงเล็กสะสมกระแสไฟ ฝูงปล่อยสายฟ้าลูกโซ่และเกาะใต้ใบไม้ชาร์จก่อนฝนฟ้าคะนอง" } },
        { 灵兽Type.电2, new 语言Key(){ 简体中文="皮毛间隐现紫纹的貂类，奔跑时带起细碎电弧，尾尖放电可击昏小型猎物，行动迅如闪电。", 繁体中文="皮毛間隱現紫紋的貂類，奔跑時帶起細碎電弧，尾尖放電可擊昏小型獵物，行動迅如閃電。", 英文="A purple-marked marten that trails electric arcs and stuns prey with its charged tail.", 日文="紫紋をまとう貂。疾走で電弧をまき、尾の放電で小動物を気絶させる。雷のように速い。", 韩文="자색 무늬 족제비. 달릴 때 전호를 일으키고 꼬리의 방전으로 작은 사냥감을 기절시킨다. 번개처럼 빠르다.", 泰文="พังพอนลายม่วง วิ่งปล่อยอาร์คไฟฟ้าและช็อตเหยื่อด้วยหาง ว่องไวดั่งสายฟ้า" } },
        { 灵兽Type.电3, new 语言Key(){ 简体中文="鸣声如雷的蛙形灵兽，背上纹路天然成雷符，鼓噪之时可引落小股天雷，雨夜尤盛。", 繁体中文="鳴聲如雷的蛙形靈獸，背上紋路天然成雷符，鼓噪之時可引落小股天雷，雨夜尤盛。", 英文="A thunder-voiced frog whose rune-marked back calls small bolts, strongest on rainy nights.", 日文="雷鳴の声を持つ蛙。背の雷紋から小天雷を呼び、雨夜にその力が高まる。", 韩文="천둥 같은 울음의 개구리. 등의 천연 뢰부로 작은 벼락을 부르며 비 오는 밤에 더 강해진다.", 泰文="กบเสียงคำรามดั่งฟ้าร้อง ลายหลังเป็นคาถาอัสนี เรียกสายฟ้าเล็กและแข็งแกร่งในคืนฝน" } },
        { 灵兽Type.电4, new 语言Key(){ 简体中文="翼展带电的紫电之鹰，俯冲时双翼划出电弧，可从高空引雷击地，视野所及皆在其雷霆之下。", 繁体中文="翼展帶電的紫電之鷹，俯衝時雙翼劃出電弧，可從高空引雷擊地，視野所及皆在其雷霆之下。", 英文="A violet eagle whose diving wings arc lightning and whose gaze commands storms from above.", 日文="紫電をまとう鷲。急降下で両翼に電弧を描き、高空から雷を落とす。視界の敵を雷で制す。", 韩文="자색 번개의 독수리. 곤두박질치며 날개로 전호를 그리고 상공에서 벼락을 내린다. 시야 안은 모두 뇌전 아래 놓인다.", 泰文="อินทรีม่วงไฟฟ้า พุ่งดิ่งลากอาร์คจากปีกและเรียกสายฟ้าจากฟ้า ทุกสิ่งในสายตาอยู่ใต้อัสนี" } },
        { 灵兽Type.电5, new 语言Key(){ 简体中文="身法如雷的豹形灵兽，奔跑时化作一道电光，足下雷纹迸发，瞬息之间可越数十丈。", 繁体中文="身法如雷的豹形靈獸，奔跑時化作一道電光，足下雷紋迸發，瞬息之間可越數十丈。", 英文="A lightning leopard that becomes a streak of light and crosses vast distances instantly.", 日文="疾雷の豹。疾走すれば電光と化し、足元の雷紋とともに数十丈を一瞬で駆ける。", 韩文="번개처럼 빠른 표범. 달리면 전광이 되고 발밑의 뢰문과 함께 순식간에 수십 장을 달린다.", 泰文="เสือดาวสายฟ้า วิ่งกลายเป็นแถบแสงและข้ามระยะไกลในพริบตา พร้อมลายอัสนีใต้เท้า" } },
        { 灵兽Type.电6, new 语言Key(){ 简体中文="栖息于雷泽的巨犀，独角如引雷之针，雷雨之时周身缠绕电网，冲撞间电光炸裂。", 繁体中文="棲息於雷澤的巨犀，獨角如引雷之針，雷雨之時周身纏繞電網，衝撞間電光炸裂。", 英文="A storm rhino whose horn calls lightning and whose charging body crackles with electric nets.", 日文="雷沢の巨犀。角は避雷針のように雷を引き、雷雨では電網をまとい、突進で電光を炸裂させる。", 韩文="뢰택의 거대 코뿔소. 뿔은 벼락을 끌고 뇌우 중 전기망을 두른 채 돌진해 전광을 폭발시킨다.", 泰文="แรดแห่งบึงอัสนี เขาดึงฟ้าผ่าและล้อมตัวด้วยตาข่ายไฟฟ้า พุ่งชนระเบิดแสงอัสนี" } },
        { 灵兽Type.电7, new 语言Key(){ 简体中文="翱翔于九霄之上的雷鹏，双翼招引天雷，鸣叫之声伴滚滚雷音，一落则万雷随行。", 繁体中文="翱翔於九霄之上的雷鵬，雙翼招引天雷，鳴叫之聲伴滾滾雷音，一落則萬雷隨行。", 英文="A celestial roc whose wings summon thunder and whose descent brings ten thousand bolts.", 日文="九霄を翔ける雷鹏。翼は天雷を招き、鳴き声に雷鳴が伴い、舞い降りれば万雷が従う。", 韩文="구소를 나는 뢰붕. 날개가 천뢰를 부르고 울음에 뇌명이 따르며 날아내리면 만뢰가 뒤따른다.", 泰文="ร็อคอัสนีเหนือเก้าชั้นฟ้า ปีกเรียกสายฟ้าและเสียงร้องก้องฟ้าร้อง เมื่อลงมามีอัสนีนับหมื่นตาม" } },
        { 灵兽Type.电8, new 语言Key(){ 简体中文="混沌紫雷所化的麒麟圣兽，踏雷而行、角放紫电，其所至之处雷云自聚，为雷电系之极致。", 繁体中文="混沌紫雷所化的麒麟聖獸，踏雷而行、角放紫電，其所至之處雷雲自聚，為雷電系之極致。", 英文="A chaos qilin that walks on thunder and casts violet lightning, gathering storms wherever it goes.", 日文="混沌紫雷から生まれた麒麟。雷を踏み、角から紫電を放ち、行く先に雷雲を集める雷系の極み。", 韩文="혼돈 자뢰에서 태어난 신성한 기린. 번개를 밟고 뿔에서 자전을 발하며 지나는 곳에 뇌운을 모으는 뇌전계의 극치다.", 泰文="กิเลนศักดิ์สิทธิ์จากสายฟ้าโกลาหล เหยียบอัสนีและปล่อยสายม่วงจากเขา เรียกเมฆฝนทุกที่ที่ไป" } },
    };

    private static readonly Dictionary<语言Type, Dictionary<灵兽Type, string>> 多语言灵兽介绍缓存
        = new Dictionary<语言Type, Dictionary<灵兽Type, string>>();

    public static Dictionary<灵兽Type, string> 多语言灵兽介绍
    {
        get
        {
            var lang = PlayerData.S.当前语言;
            if (lang == 语言Type.简体中文) return 灵兽介绍;
            if (!多语言灵兽介绍缓存.TryGetValue(lang, out var dict))
            {
                dict = new Dictionary<灵兽Type, string>();
                foreach (var kv in 灵兽介绍)
                    dict[kv.Key] = 灵兽介绍多语言原文.TryGetValue(kv.Key, out var key) ? 取多语言(key) : kv.Value;
                多语言灵兽介绍缓存[lang] = dict;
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
