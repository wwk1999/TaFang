using System;
using System.Collections.Generic;
using Config;
using UnityEngine;
using Random = UnityEngine.Random;

public enum 仙石Type
{
    None,
    赤阳石,
    太虚石,
    清心玉,
    玄冥石,
    玄灵晶,
    天罡石,
}
public class 仙石
{
    public QualityType quality;
    public 仙石Type type;
    // 1~16阶，与法器一致；默认1阶避免旧数据/空数据落到0阶
    public int 阶数 = 1;
    public List<法器附加属性值> list=new List<法器附加属性值>();
}
public class 仙石Config
{
    public static Dictionary<仙石Type, string> 仙石名Dic = new Dictionary<仙石Type, string>()
    {
        { 仙石Type.赤阳石, "赤阳石" },
        { 仙石Type.太虚石, "太虚石" },
        { 仙石Type.清心玉, "清心玉" },
        { 仙石Type.玄冥石, "玄冥石" },
        { 仙石Type.玄灵晶, "玄灵晶" },
        { 仙石Type.天罡石, "天罡石" },
    };
    
    public static Dictionary<仙石Type, string> 仙石DescDic = new Dictionary<仙石Type, string>()
    {
        { 仙石Type.None, "无" },
        { 仙石Type.赤阳石, "上古金乌离火之精凝结，焰光灼灼，内蕴焚天煮海的毁灭之力。" },
        { 仙石Type.太虚石, "域外破碎星辰坠落的星辉结晶，内含微缩宇宙，能洞察寰宇。" },
        { 仙石Type.清心玉, "西方极乐净土伴生之玉，纯净无瑕，可辟万邪护灵台清明。" },
        { 仙石Type.玄冥石, "北海极渊万载玄冰髓晶，触之刺骨，蕴藏冰封万物的极寒本源。" },
        { 仙石Type.玄灵晶, "瑶池仙境万载花魂凝结，散发着玄奥灵光，可治愈万物。" },
        { 仙石Type.天罡石, "雷云深处历经千载孕育的紫核，引动九天雷霆，势不可挡。" },
    };
   

    public static List<float> 仙石重铸品质倍数List = new List<float>() { 1, 1.5f, 2, 3, 5, 8, 12, 20 };
    public static Dictionary<int, float> 仙石重铸消耗Dic = new Dictionary<int, float>()
    {
        { 1 ,100},
        { 2 ,300},
        { 3 ,1000},
        { 4 ,3000},
        { 5 ,10000},
        { 6 ,30000},
        { 7 ,100000},
        { 8 ,300000},
        { 9 ,1000000},
        { 10 ,3000000},
        { 11 ,10000000},
        { 12 ,30000000},
        { 13 ,100000000},
        { 14 ,3000000000},
        { 15 ,10000000000},
        { 16 ,300000000000},
    };
    public static Dictionary<JingJieType, List<float>> 仙石掉落概率Dic = new Dictionary<JingJieType, List<float>>()
    {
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
        { JingJieType.太乙金仙 , new List<float>(){0,00,00,70,30,0,0,0,0,0,0,0,0,0,0,0}},
        { JingJieType.大罗金仙 , new List<float>(){0,0,15,40,40,5,0,0,0,0,0,0,0,0,0,0}},
        { JingJieType.准圣 , new List<float>(){0,0,10,30,50,10,0,0,0,0,0,0,0,0,0,0}},
        { JingJieType.圣人 , new List<float>(){0,0,0,25,60,15,0,0,0,0,0,0,0,0,0,0}},
        { JingJieType.天道圣人 , new List<float>(){0,0,0,0,62,35,3,0,0,0,0,0,0,0,0,0}},
        { JingJieType.大道圣人 , new List<float>(){0,0,0,0,44,50,6,0,0,0,0,0,0,0,0,0}},
        { JingJieType.混元圣人 , new List<float>(){0,0,0,0,25,65,10,0,0,0,0,0,0,0,0,0}},
        { JingJieType.鸿蒙 , new List<float>(){0,0,0,0,14,70,15,1,0,0,0,0,0,0,0,0}},
    };

    public static int Get法器仙石数量(法器 法器, 仙石Type type)
    {
        int count = 0;
        foreach (var item in 法器.仙石list)
        {
            if(item.type==type)
            {
                count++;
            }
        }
        return count;
    }

    public static float Get法器仙石效果(法器 法器)
    {
        float value = 0;
        float 赤阳石数量 = 0;
        float 太虚石数量 = 0;
        float 清心玉数量 = 0;
        float 玄冥石数量 = 0;
        float 玄灵晶数量 = 0;
        float 天罡石数量 = 0;
        foreach (var item in 法器.仙石list)
        {
            switch (item.type)
            {
                case 仙石Type.天罡石:
                    天罡石数量++;
                    break;
                case 仙石Type.赤阳石:
                    赤阳石数量++;
                    break;
                case 仙石Type.太虚石:
                    太虚石数量++;
                    break;
                case 仙石Type.清心玉:
                    清心玉数量++;
                    break;
                case 仙石Type.玄冥石:
                    玄冥石数量++;
                    break;
                case 仙石Type.玄灵晶:
                    玄灵晶数量++;
                    break;
            }
        }
        if (天罡石数量 > 4) value += 仙石羁绊效果Dic[4];
        if (天罡石数量 > 6) value += 仙石羁绊效果Dic[6];
        if (天罡石数量 > 8) value += 仙石羁绊效果Dic[8];
            
        if (赤阳石数量 > 4) value += 仙石羁绊效果Dic[4];
        if (赤阳石数量 > 6) value += 仙石羁绊效果Dic[6];
        if (赤阳石数量 > 8) value += 仙石羁绊效果Dic[8];
            
        if (玄灵晶数量 > 4) value += 仙石羁绊效果Dic[4];
        if (玄灵晶数量 > 6) value += 仙石羁绊效果Dic[6];
        if (玄灵晶数量 > 8) value += 仙石羁绊效果Dic[8];
            
        if (太虚石数量 > 4) value += 仙石羁绊效果Dic[4];
        if (太虚石数量 > 6) value += 仙石羁绊效果Dic[6];
        if (太虚石数量 > 8) value += 仙石羁绊效果Dic[8];
            
        if (清心玉数量 > 4) value += 仙石羁绊效果Dic[4];
        if (清心玉数量 > 6) value += 仙石羁绊效果Dic[6];
        if (清心玉数量 > 8) value += 仙石羁绊效果Dic[8];
            
        if (玄冥石数量 > 4) value += 仙石羁绊效果Dic[4];
        if (玄冥石数量 > 6) value += 仙石羁绊效果Dic[6];
        if (玄冥石数量 > 8) value += 仙石羁绊效果Dic[8];
        return value;
    }
    public static Dictionary<int, float> 仙石羁绊效果Dic = new Dictionary<int, float>()
    {
        { 4, 50 },
        { 6, 100 },
        { 8, 300 },
    };
    
    public static Dictionary<int, List<float>>仙石品质掉落概率 = new Dictionary<int, List<float>>()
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
        { 11, new List<float>() { 10000, 10000, 10000, 4000, 1000, 250, 0, 0 } },
        { 12, new List<float>() { 10000, 10000, 10000, 5000, 1400, 350, 20, 0 } },
        { 13, new List<float>() { 10000, 10000, 10000, 6000, 1800, 500, 50, 0 } },
        { 14, new List<float>() { 10000, 10000, 10000, 10000, 2200, 800, 100, 0 } },
        { 15, new List<float>() { 10000, 10000, 10000, 10000, 2600, 1200, 200, 10 } },
        { 16, new List<float>() { 10000, 10000, 10000, 10000, 3000, 1600, 300, 20 } },
    };
    public static List<float> 仙石品质倍数List = new List<float>() { 1, 1.5f, 2, 3, 5, 8, 12, 20 };

    public static List<float> 仙石分解品质倍数List = new List<float>() { 1, 1.5f, 2, 3, 5, 8, 12, 20 };

    public static Dictionary<int, float> 仙石分解Dic = new Dictionary<int, float>()
    {
        { 1 ,50},
        { 2 ,150},
        { 3 ,500},
        { 4 ,1500},
        { 5 ,5000},
        { 6 ,15000},
        { 7 ,50000},
        { 8 ,150000},
        { 9 ,500000},
        { 10 ,1500000},
        { 11 ,5000000},
        { 12 ,15000000},
        { 13 ,50000000},
        { 14 ,1500000000},
        { 15 ,5000000000},
        { 16 ,150000000000},
    };
    /// <summary>
    /// 按品质确定词条数量（黄品1条…荒品8条），按阶数取Minmaxes基础值；
    /// 词条存基础值，品质倍率在Get法器属性中统一乘算
    /// </summary>
    public static List<法器附加属性值> Get仙石附加属性(int 阶数, QualityType qualityType)
    {
        List<法器附加属性值> list = new List<法器附加属性值>();
        int 数量 = 3;
        阶数 = Mathf.Clamp(阶数, 1, 16);
        for (int i = 0; i < 数量; i++)
        {
            int type = Random.Range(1, Enum.GetValues(typeof(法器附加属性Type)).Length);
            法器附加属性Type 附加属性Type = (法器附加属性Type)type;
            var key = new 法器附加属性品质type() { 法器附加属性Type = 附加属性Type, 阶数 = 阶数 };
            float min = 法器Config.法器Minmaxes[key].min;
            float max = 法器Config.法器Minmaxes[key].max;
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
            法器附加属性值.法器附加属性Type = (法器附加属性Type)type;
            list.Add(法器附加属性值);
        }
        return list;
    }

    public static 仙石 Get坊市仙石(仙石Type type, QualityType qualityType, int 阶数)
    {
        仙石 仙石 = new 仙石();
        仙石.quality = qualityType;
        仙石.type = type;
        仙石.阶数 = Mathf.Clamp(阶数, 1, 16);
        仙石.list = Get仙石附加属性(仙石.阶数, qualityType);
        return 仙石;
    }
    public static 仙石 单次仙石掉落(主线关卡掉落 主线关卡掉落)
    {
        // 先按境界抽阶数（掉落概率表每个境界16档，索引0=1阶），再按阶数抽品质
        int 掉落阶数 = 主线关卡掉落.仙石掉落阶数;
        QualityType 掉落品质 = LevelConfig.Get仙石品质();
        仙石 仙石 = new 仙石();
        仙石.阶数 = 掉落阶数;
        仙石.quality = 掉落品质;
        仙石.type = (仙石Type)Random.Range(1, Enum.GetValues(typeof(仙石Type)).Length);
        仙石.list = Get仙石附加属性(掉落阶数, 掉落品质);
        return 仙石;
    }
    public static List<仙石> Get关卡仙石掉落(主线关卡掉落 主线关卡掉落)
    {
        int 掉落数量 = 主线关卡掉落.仙石掉落数量;
        List<仙石> list = new List<仙石>();
        for (int i = 0; i < 掉落数量; i++)
        {
            list.Add(单次仙石掉落(主线关卡掉落));
        }
        return list;
    }

    public static string Get多语言仙石Name(仙石Type type, int 阶数)
    {
        if (多语言仙石名Dic.TryGetValue(type, out var key)) return 取多语言(key) + "·" + 取阶数后缀(阶数);
        return Get仙石Name(type, 阶数);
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

    /// <summary>阶数后缀（含数字），简体中文与 Get仙石Name 的「N阶」完全一致。</summary>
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

    public static Dictionary<仙石Type, 语言Key> 多语言仙石名Dic = new Dictionary<仙石Type, 语言Key>()
    {
        { 仙石Type.赤阳石, new 语言Key(){ 简体中文 = "赤阳石", 繁体中文 = "赤陽石", 英文 = "Red Sun Stone", 日文 = "赤陽石", 韩文 = "적양석", 泰文 = "หินตะวันแดง" } },
        { 仙石Type.太虚石, new 语言Key(){ 简体中文 = "太虚石", 繁体中文 = "太虛石", 英文 = "Void Stone", 日文 = "太虚石", 韩文 = "태허석", 泰文 = "หินสุญญะ" } },
        { 仙石Type.清心玉, new 语言Key(){ 简体中文 = "清心玉", 繁体中文 = "清心玉", 英文 = "Clear Heart Jade", 日文 = "清心玉", 韩文 = "청심옥", 泰文 = "หยกใจสงบ" } },
        { 仙石Type.玄冥石, new 语言Key(){ 简体中文 = "玄冥石", 繁体中文 = "玄冥石", 英文 = "Nether Stone", 日文 = "玄冥石", 韩文 = "현명석", 泰文 = "หินนรก" } },
        { 仙石Type.玄灵晶, new 语言Key(){ 简体中文 = "玄灵晶", 繁体中文 = "玄靈晶", 英文 = "Spirit Crystal", 日文 = "玄霊晶", 韩文 = "현령정", 泰文 = "ผลึกวิญญาณ" } },
        { 仙石Type.天罡石, new 语言Key(){ 简体中文 = "天罡石", 繁体中文 = "天罡石", 英文 = "Tiangang Stone", 日文 = "天罡石", 韩文 = "천강석", 泰文 = "หินเทียนกัง" } },
    };

    /// <summary>仙石显示名：赤阳石·3阶</summary>
    public static string Get仙石Name(仙石Type type, int 阶数)
    {
        string name = 仙石名Dic.TryGetValue(type, out var value) ? value : type.ToString();
        return name + "·" + Mathf.Clamp(阶数, 1, 16) + "阶";
    }

    /// <summary>按阶数抽取品质（概率为万分比，索引0=黄品…7=荒品）</summary>
    public static QualityType Random品质(int 阶数)
    {
        阶数 = Mathf.Clamp(阶数, 1, 16);
        if (!仙石品质掉落概率.TryGetValue(阶数, out var 概率表) || 概率表 == null || 概率表.Count == 0)
            return QualityType.黄品;
        float random = Random.Range(0f, 10000f);
        for (int i = 概率表.Count - 1; i >= 0; i--)
        {
            if (random < 概率表[i]) return (QualityType)(i + 1);
        }
        return QualityType.黄品;
    }

    /// <summary>仙石重铸消耗 = 阶数基础值 × 重铸品质倍数</summary>
    public static float Get仙石重铸消耗(仙石 仙石)
    {
        return Get仙石重铸消耗(仙石.阶数, 仙石.quality);
    }

    public static float Get仙石重铸消耗(int 阶数, QualityType qualityType)
    {
        阶数 = Mathf.Clamp(阶数, 1, 16);
        float 基础 = 仙石重铸消耗Dic.TryGetValue(阶数, out var value) ? value : 仙石重铸消耗Dic[1];
        return 基础 * 法器Config.Get品质倍数(仙石重铸品质倍数List, qualityType);
    }

    /// <summary>仙石分解精华 = 阶数基础值 × 分解品质倍数</summary>
    public static float Get仙石分解精华(仙石 仙石)
    {
        return Get仙石分解精华(仙石.阶数, 仙石.quality);
    }

    public static float Get仙石分解精华(int 阶数, QualityType qualityType)
    {
        阶数 = Mathf.Clamp(阶数, 1, 16);
        float 基础 = 仙石分解Dic.TryGetValue(阶数, out var value) ? value : 仙石分解Dic[1];
        return 基础 * 法器Config.Get品质倍数(仙石分解品质倍数List, qualityType);
    }
}
