using System.Collections.Generic;
using Config;

public class 洞天怪物Item
{
    public JingJieType JingJieType { get; set; }

    public MonsterType MonsterType { get; set; }

    public override bool Equals(object obj)
    {
        if (obj == null || GetType() != obj.GetType())
            return false;
        洞天怪物Item other = (洞天怪物Item)obj;
        return JingJieType == other.JingJieType && MonsterType == other.MonsterType;
    }

    // Dictionary 查找时必须先通过 GetHashCode() 定位桶，再用 Equals() 比较；
    // 只重写 Equals 不重写 GetHashCode 会导致值相同的两个 new 对象哈希不同，
    // Dictionary 认为是不同 Key，抛 KeyNotFoundException。
    public override int GetHashCode()
    {
        unchecked
        {
            int hash = 17;
            hash = hash * 31 + JingJieType.GetHashCode();
            hash = hash * 31 + MonsterType.GetHashCode();
            return hash;
        }
    }
}

public class 洞天关卡Item
{
    public JingJieType JingJieType { get; set; }

    public QualityType qualityType { get; set; }

    public override bool Equals(object obj)
    {
        if (obj == null || GetType() != obj.GetType())
            return false;
        洞天关卡Item other = (洞天关卡Item)obj;
        return JingJieType == other.JingJieType && qualityType == other.qualityType;
    }

    // 同上：GetHashCode 必须与 Equals 保持一致，使用同样的字段做哈希。
    public override int GetHashCode()
    {
        unchecked
        {
            int hash = 17;
            hash = hash * 31 + JingJieType.GetHashCode();
            hash = hash * 31 + qualityType.GetHashCode();
            return hash;
        }
    }
}

public class 灵物item
{
    public JingJieType JingJieType;
    public QualityType QualityType;
}

public class 灵物突破Config
{
    public static Dictionary<洞天怪物Item, MonsterAttribute> 洞天怪物属性Dic = new Dictionary<洞天怪物Item, MonsterAttribute>()
    {
        {
            new 洞天怪物Item() { JingJieType = JingJieType.练气, MonsterType = MonsterType.Normal },
            new MonsterAttribute() { Hp = 50, Attack = 6, Defense = 5, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },
        {
            new 洞天怪物Item() { JingJieType = JingJieType.练气, MonsterType = MonsterType.Elite },
            new MonsterAttribute()
                { Hp = 500, Attack = 12, Defense = 12, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },
        {
            new 洞天怪物Item() { JingJieType = JingJieType.练气, MonsterType = MonsterType.Boss },
            new MonsterAttribute()
                { Hp = 5000, Attack = 30, Defense = 30, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },



        {
            new 洞天怪物Item() { JingJieType = JingJieType.筑基, MonsterType = MonsterType.Normal },
            new MonsterAttribute() { Hp = 150, Attack = 15, Defense = 5, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },
        {
            new 洞天怪物Item() { JingJieType = JingJieType.筑基, MonsterType = MonsterType.Elite },
            new MonsterAttribute()
                { Hp = 1500, Attack = 50, Defense = 15, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },
        {
            new 洞天怪物Item() { JingJieType = JingJieType.筑基, MonsterType = MonsterType.Boss },
            new MonsterAttribute()
                { Hp = 15000, Attack = 120, Defense = 50, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },


        {
            new 洞天怪物Item() { JingJieType = JingJieType.金丹, MonsterType = MonsterType.Normal },
            new MonsterAttribute()
                { Hp = 600, Attack = 80, Defense = 40, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },
        {
            new 洞天怪物Item() { JingJieType = JingJieType.金丹, MonsterType = MonsterType.Elite },
            new MonsterAttribute()
                { Hp = 6000, Attack = 160, Defense = 80, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },
        {
            new 洞天怪物Item() { JingJieType = JingJieType.金丹, MonsterType = MonsterType.Boss },
            new MonsterAttribute()
                { Hp = 40000, Attack = 400, Defense = 100, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },


        {
            new 洞天怪物Item() { JingJieType = JingJieType.元婴, MonsterType = MonsterType.Normal },
            new MonsterAttribute()
                { Hp = 3000, Attack = 200, Defense = 100, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },
        {
            new 洞天怪物Item() { JingJieType = JingJieType.元婴, MonsterType = MonsterType.Elite },
            new MonsterAttribute()
                { Hp = 30000, Attack = 400, Defense = 200, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },
        {
            new 洞天怪物Item() { JingJieType = JingJieType.元婴, MonsterType = MonsterType.Boss },
            new MonsterAttribute()
                { Hp = 300000, Attack = 8000, Defense = 300, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },


        {
            new 洞天怪物Item() { JingJieType = JingJieType.化神, MonsterType = MonsterType.Normal },
            new MonsterAttribute()
                { Hp = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Normal}].Hp, Attack = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Normal}].Attack, Defense = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Normal}].Defense, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },
        {
            new 洞天怪物Item() { JingJieType = JingJieType.化神, MonsterType = MonsterType.Elite },
            new MonsterAttribute()
                { Hp = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Elite}].Hp, Attack = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Elite}].Attack, Defense = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Elite}].Defense, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },
        {
            new 洞天怪物Item() { JingJieType = JingJieType.化神, MonsterType = MonsterType.Boss },
            new MonsterAttribute()
                { Hp = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Boss}].Hp, Attack = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Boss}].Attack, Defense = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Boss}].Defense, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },


        {
            new 洞天怪物Item() { JingJieType = JingJieType.合体, MonsterType = MonsterType.Normal },
            new MonsterAttribute()
                { Hp = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.芭蕉洞,MonsterType = MonsterType.Normal}].Hp, Attack = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.芭蕉洞,MonsterType = MonsterType.Normal}].Attack, Defense = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.芭蕉洞,MonsterType = MonsterType.Normal}].Defense, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },
        {
            new 洞天怪物Item() { JingJieType = JingJieType.合体, MonsterType = MonsterType.Elite },
            new MonsterAttribute()
                { Hp = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.芭蕉洞,MonsterType = MonsterType.Elite}].Hp, Attack = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.芭蕉洞,MonsterType = MonsterType.Elite}].Attack, Defense = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.芭蕉洞,MonsterType = MonsterType.Elite}].Defense, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },
        {
            new 洞天怪物Item() { JingJieType = JingJieType.合体, MonsterType = MonsterType.Boss },
            new MonsterAttribute()
                { Hp = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.芭蕉洞,MonsterType = MonsterType.Boss}].Hp, Attack = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.芭蕉洞,MonsterType = MonsterType.Boss}].Attack, Defense = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.芭蕉洞,MonsterType = MonsterType.Boss}].Defense, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },


        {
            new 洞天怪物Item() { JingJieType = JingJieType.大乘, MonsterType = MonsterType.Normal },
            new MonsterAttribute()
                { Hp = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.狮驼岭,MonsterType = MonsterType.Normal}].Hp, Attack = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.狮驼岭,MonsterType = MonsterType.Normal}].Attack, Defense = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.狮驼岭,MonsterType = MonsterType.Normal}].Defense, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },
        {
            new 洞天怪物Item() { JingJieType = JingJieType.大乘, MonsterType = MonsterType.Elite },
            new MonsterAttribute()
                { Hp = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.狮驼岭,MonsterType = MonsterType.Elite}].Hp, Attack = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.狮驼岭,MonsterType = MonsterType.Elite}].Attack, Defense = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.狮驼岭,MonsterType = MonsterType.Elite}].Defense, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },
        {
            new 洞天怪物Item() { JingJieType = JingJieType.大乘, MonsterType = MonsterType.Boss },
            new MonsterAttribute()
                { Hp = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.狮驼岭,MonsterType = MonsterType.Boss}].Hp, Attack = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.狮驼岭,MonsterType = MonsterType.Boss}].Attack, Defense = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.狮驼岭,MonsterType = MonsterType.Boss}].Defense, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },

        
        {
            new 洞天怪物Item() { JingJieType = JingJieType.天仙, MonsterType = MonsterType.Normal },
            new MonsterAttribute()
                { Hp = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.南天门,MonsterType = MonsterType.Normal}].Hp, Attack = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.南天门,MonsterType = MonsterType.Normal}].Attack, Defense = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.南天门,MonsterType = MonsterType.Normal}].Defense, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },
        {
            new 洞天怪物Item() { JingJieType = JingJieType.天仙, MonsterType = MonsterType.Elite },
            new MonsterAttribute()
                { Hp = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.南天门,MonsterType = MonsterType.Elite}].Hp, Attack = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.南天门,MonsterType = MonsterType.Elite}].Attack, Defense = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.南天门,MonsterType = MonsterType.Elite}].Defense, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },
        {
            new 洞天怪物Item() { JingJieType = JingJieType.天仙, MonsterType = MonsterType.Boss },
            new MonsterAttribute()
                { Hp = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.南天门,MonsterType = MonsterType.Boss}].Hp, Attack = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.南天门,MonsterType = MonsterType.Boss}].Attack, Defense = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.南天门,MonsterType = MonsterType.Boss}].Defense, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },


        
        {
            new 洞天怪物Item() { JingJieType = JingJieType.玄仙, MonsterType = MonsterType.Normal },
            new MonsterAttribute()
                { Hp = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.御马监,MonsterType = MonsterType.Normal}].Hp, Attack = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.御马监,MonsterType = MonsterType.Normal}].Attack, Defense = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.御马监,MonsterType = MonsterType.Normal}].Defense, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },
        {
            new 洞天怪物Item() { JingJieType = JingJieType.玄仙, MonsterType = MonsterType.Elite },
            new MonsterAttribute()
                { Hp = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.御马监,MonsterType = MonsterType.Elite}].Hp, Attack = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.御马监,MonsterType = MonsterType.Elite}].Attack, Defense = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.御马监,MonsterType = MonsterType.Elite}].Defense, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },
        {
            new 洞天怪物Item() { JingJieType = JingJieType.玄仙, MonsterType = MonsterType.Boss },
            new MonsterAttribute() { Hp = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.御马监,MonsterType = MonsterType.Boss}].Hp, Attack = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.御马监,MonsterType = MonsterType.Boss}].Attack, Defense = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.御马监,MonsterType = MonsterType.Boss}].Defense, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },
        
        


        {
            new 洞天怪物Item() { JingJieType = JingJieType.金仙, MonsterType = MonsterType.Normal },
            new MonsterAttribute()
                { Hp = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.兜率宫,MonsterType = MonsterType.Normal}].Hp, Attack = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.兜率宫,MonsterType = MonsterType.Normal}].Attack, Defense = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.兜率宫,MonsterType = MonsterType.Normal}].Defense, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },
        {
            new 洞天怪物Item() { JingJieType = JingJieType.金仙, MonsterType = MonsterType.Elite },
            new MonsterAttribute()
                { Hp = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.兜率宫,MonsterType = MonsterType.Elite}].Hp, Attack = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.兜率宫,MonsterType = MonsterType.Elite}].Attack, Defense = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.兜率宫,MonsterType = MonsterType.Elite}].Defense, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },
        {
            new 洞天怪物Item() { JingJieType = JingJieType.金仙, MonsterType = MonsterType.Boss },
            new MonsterAttribute()
                { Hp = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.兜率宫,MonsterType = MonsterType.Boss}].Hp, Attack = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.兜率宫,MonsterType = MonsterType.Boss}].Attack, Defense = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.兜率宫,MonsterType = MonsterType.Boss}].Defense, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },



        {
            new 洞天怪物Item() { JingJieType = JingJieType.太乙金仙, MonsterType = MonsterType.Normal },
            new MonsterAttribute()
                { Hp = MonsterConfig.Get三十三重天怪物属性(1000,MonsterType.Normal).Hp, Attack = MonsterConfig.Get三十三重天怪物属性(200,MonsterType.Normal).Attack, Defense = MonsterConfig.Get三十三重天怪物属性(200,MonsterType.Normal).Defense, 物理抗性 = 90, 冰霜抗性 = 90, 火焰抗性 = 90, 黑暗抗性 = 90, 雷电抗性 = 90 }
        },
        {
            new 洞天怪物Item() { JingJieType = JingJieType.太乙金仙, MonsterType = MonsterType.Elite },
            new MonsterAttribute()
                { Hp = MonsterConfig.Get三十三重天怪物属性(1000,MonsterType.Elite).Hp, Attack = MonsterConfig.Get三十三重天怪物属性(200,MonsterType.Elite).Attack, Defense = MonsterConfig.Get三十三重天怪物属性(200,MonsterType.Elite).Defense, 物理抗性 = 90, 冰霜抗性 = 90, 火焰抗性 = 90, 黑暗抗性 = 90, 雷电抗性 = 90 }
        },
        {
            new 洞天怪物Item() { JingJieType = JingJieType.太乙金仙, MonsterType = MonsterType.Boss },
            new MonsterAttribute()
                { Hp = MonsterConfig.Get三十三重天怪物属性(1000,MonsterType.Boss).Hp, Attack = MonsterConfig.Get三十三重天怪物属性(200,MonsterType.Boss).Attack, Defense = MonsterConfig.Get三十三重天怪物属性(200,MonsterType.Boss).Defense, 物理抗性 = 90, 冰霜抗性 = 90, 火焰抗性 = 90, 黑暗抗性 = 90, 雷电抗性 = 90 }
        },


        {
            new 洞天怪物Item() { JingJieType = JingJieType.大罗金仙, MonsterType = MonsterType.Normal },
            new MonsterAttribute()
                { Hp = MonsterConfig.Get三十三重天怪物属性(5000,MonsterType.Normal).Hp, Attack = MonsterConfig.Get三十三重天怪物属性(1000,MonsterType.Normal).Attack, Defense = MonsterConfig.Get三十三重天怪物属性(1000,MonsterType.Normal).Defense, 物理抗性 = 90, 冰霜抗性 = 90, 火焰抗性 = 90, 黑暗抗性 = 90, 雷电抗性 = 90 }
        },
        {
            new 洞天怪物Item() { JingJieType = JingJieType.大罗金仙, MonsterType = MonsterType.Elite },
            new MonsterAttribute()
                { Hp = MonsterConfig.Get三十三重天怪物属性(5000,MonsterType.Elite).Hp, Attack = MonsterConfig.Get三十三重天怪物属性(1000,MonsterType.Elite).Attack, Defense = MonsterConfig.Get三十三重天怪物属性(1000,MonsterType.Elite).Defense, 物理抗性 = 90, 冰霜抗性 = 90, 火焰抗性 = 90, 黑暗抗性 = 90, 雷电抗性 = 90 }
        },
        {
            new 洞天怪物Item() { JingJieType = JingJieType.大罗金仙, MonsterType = MonsterType.Boss },
            new MonsterAttribute()
                { Hp = MonsterConfig.Get三十三重天怪物属性(5000,MonsterType.Boss).Hp, Attack = MonsterConfig.Get三十三重天怪物属性(1000,MonsterType.Boss).Attack, Defense = MonsterConfig.Get三十三重天怪物属性(1000,MonsterType.Boss).Defense, 物理抗性 = 90, 冰霜抗性 = 90, 火焰抗性 = 90, 黑暗抗性 = 90, 雷电抗性 = 90 }
        },
        
        
        

        {
            new 洞天怪物Item() { JingJieType = JingJieType.准圣, MonsterType = MonsterType.Normal },
            new MonsterAttribute()
                { Hp = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Normal}].Hp, Attack = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Normal}].Attack, Defense = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Normal}].Defense, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },
        {
            new 洞天怪物Item() { JingJieType = JingJieType.准圣, MonsterType = MonsterType.Elite },
            new MonsterAttribute()
                { Hp = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Elite}].Hp*10, Attack = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Elite}].Attack, Defense = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Elite}].Defense, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },
        {
            new 洞天怪物Item() { JingJieType = JingJieType.准圣, MonsterType = MonsterType.Boss },
            new MonsterAttribute()
                { Hp = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Boss}].Hp*100, Attack = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Boss}].Attack, Defense = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Boss}].Defense, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },


        
        {
            new 洞天怪物Item() { JingJieType = JingJieType.圣人, MonsterType = MonsterType.Normal },
            new MonsterAttribute()
                { Hp = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Normal}].Hp, Attack = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Normal}].Attack, Defense = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Normal}].Defense, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },
        {
            new 洞天怪物Item() { JingJieType = JingJieType.圣人, MonsterType = MonsterType.Elite },
            new MonsterAttribute()
                { Hp = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Elite}].Hp*10, Attack = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Elite}].Attack, Defense = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Elite}].Defense, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },
        {
            new 洞天怪物Item() { JingJieType = JingJieType.圣人, MonsterType = MonsterType.Boss },
            new MonsterAttribute()
                { Hp = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Boss}].Hp*100, Attack = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Boss}].Attack, Defense = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Boss}].Defense, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },



        {
            new 洞天怪物Item() { JingJieType = JingJieType.天道圣人, MonsterType = MonsterType.Normal },
            new MonsterAttribute()
                { Hp = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Normal}].Hp, Attack = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Normal}].Attack, Defense = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Normal}].Defense, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },
        {
            new 洞天怪物Item() { JingJieType = JingJieType.天道圣人, MonsterType = MonsterType.Elite },
            new MonsterAttribute()
                { Hp = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Elite}].Hp*10, Attack = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Elite}].Attack, Defense = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Elite}].Defense, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },
        {
            new 洞天怪物Item() { JingJieType = JingJieType.天道圣人, MonsterType = MonsterType.Boss },
            new MonsterAttribute()
                { Hp = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Boss}].Hp*100, Attack = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Boss}].Attack, Defense = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Boss}].Defense, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },



        {
            new 洞天怪物Item() { JingJieType = JingJieType.大道圣人, MonsterType = MonsterType.Normal },
            new MonsterAttribute()
                { Hp = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Normal}].Hp, Attack = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Normal}].Attack, Defense = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Normal}].Defense, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },
        {
            new 洞天怪物Item() { JingJieType = JingJieType.大道圣人, MonsterType = MonsterType.Elite },
            new MonsterAttribute()
                { Hp = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Elite}].Hp*10, Attack = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Elite}].Attack, Defense = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Elite}].Defense, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },
        {
            new 洞天怪物Item() { JingJieType = JingJieType.大道圣人, MonsterType = MonsterType.Boss },
            new MonsterAttribute()
                { Hp = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Boss}].Hp*100, Attack = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Boss}].Attack, Defense = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Boss}].Defense, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },


        {
            new 洞天怪物Item() { JingJieType = JingJieType.混元圣人, MonsterType = MonsterType.Normal },
            new MonsterAttribute()
                { Hp = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Normal}].Hp, Attack = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Normal}].Attack, Defense = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Normal}].Defense, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },
        {
            new 洞天怪物Item() { JingJieType = JingJieType.混元圣人, MonsterType = MonsterType.Elite },
            new MonsterAttribute()
                { Hp = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Elite}].Hp*10, Attack = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Elite}].Attack, Defense = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Elite}].Defense, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },
        {
            new 洞天怪物Item() { JingJieType = JingJieType.混元圣人, MonsterType = MonsterType.Boss },
            new MonsterAttribute()
                { Hp = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Boss}].Hp*100, Attack = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Boss}].Attack, Defense = MonsterConfig.主线关卡怪物属性Dic[new 主线关卡怪物Item(){主线关卡Type = 主线关卡Type.平顶山,MonsterType = MonsterType.Boss}].Defense, 物理抗性 = 0, 冰霜抗性 = 0, 火焰抗性 = 0, 黑暗抗性 = 0, 雷电抗性 = 0 }
        },
    };

    public static Dictionary<QualityType, float> 洞天品质倍数Dic = new Dictionary<QualityType, float>()
    {
        { QualityType.黄品, 1 },
        { QualityType.玄品, 3 },
        { QualityType.地品, 10 },
        { QualityType.天品, 50 },
        { QualityType.宇品, 300 },
        { QualityType.宙品, 3000 },
        { QualityType.洪品, 100000 },
        { QualityType.荒品, 3000000 },
    };

    public static string Get多语言灵物(JingJieType JingJieType)
    {
        if (多语言突破灵物Dic.TryGetValue(JingJieType, out var key)) return 取多语言(key);
        return 突破灵物名Dic.TryGetValue(JingJieType, out var name) ? name : "";
    }

    /// <summary>突破灵物说明：突破到下一境界的核心材料提示（{0} 为境界名）。</summary>
    public static string Get多语言灵物描述(JingJieType JingJieType)
    {
        var next = JingJieType + 1;
        string 境界名 = JingJieConfig.Get多语言JingJieName(next);
        if (string.IsNullOrEmpty(境界名)) 境界名 = JingJieConfig.JingJieNameDic.TryGetValue(next, out var n) ? n : "";
        return string.Format(取多语言(突破灵物描述格式), 境界名);
    }

    public static readonly 语言Key 突破灵物描述格式 = new 语言Key()
    {
        简体中文 = "突破{0}境界的核心材料,建议三十三重天200层后再去追求荒品突破，否则掉宝不够",
        繁体中文 = "突破{0}境界的核心材料，建議三十三重天200層後再去追求荒品突破，否則掉寶不夠",
        英文 = "Core material for breaking through to the {0} realm. It is recommended to reach floor 200 of the Thirty-Three Heavens before pursuing Desolate-grade breakthroughs, or your loot drops won't be enough.",
        日文 = "{0}境界突破の核心素材。荒品突破は三十三重天200層以降に狙うことを推奨。それ以前ではドロップが足りない。",
        韩文 = "{0} 경지 돌파의 핵심 재료. 황급 돌파는 삼십삼중천 200층 이후에 노리는 것을 권장한다. 그 전에는 드롭이 부족하다.",
        泰文 = "วัสดุหลักสำหรับฝ่าก้าวสู่ระดับ {0} แนะนำให้ผ่านชั้น 200 ของสวรรค์สามสิบสามก่อนแล้วค่อยไล่ล่าการฝ่าก้าวระดับฮวง ไม่งั้นของดรอปจะไม่พอ",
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

    public static Dictionary<JingJieType, 语言Key> 多语言突破灵物Dic = new Dictionary<JingJieType, 语言Key>()
    {
        { JingJieType.练气, new 语言Key(){ 简体中文 = "筑基果", 繁体中文 = "築基果", 英文 = "Foundation Fruit", 日文 = "築基果", 韩文 = "기초과", 泰文 = "ผลก่อฐาน" } },
        { JingJieType.筑基, new 语言Key(){ 简体中文 = "凝气草", 繁体中文 = "凝氣草", 英文 = "Condensing Grass", 日文 = "凝気草", 韩文 = "응기초", 泰文 = "หญ้าเก็บวิญญาณ" } },
        { JingJieType.金丹, new 语言Key(){ 简体中文 = "空冥石", 繁体中文 = "空冥石", 英文 = "Void Stone", 日文 = "空冥石", 韩文 = "공명석", 泰文 = "หินสุญญะ" } },
        { JingJieType.元婴, new 语言Key(){ 简体中文 = "虚空尘", 繁体中文 = "虛空塵", 英文 = "Void Dust", 日文 = "虚空塵", 韩文 = "허공진", 泰文 = "ฝุ่นสุญญะ" } },
        { JingJieType.化神, new 语言Key(){ 简体中文 = "月华晶", 繁体中文 = "月華晶", 英文 = "Moonlight Crystal", 日文 = "月華晶", 韩文 = "월화정", 泰文 = "ผลึกแสงจันทร์" } },
        { JingJieType.合体, new 语言Key(){ 简体中文 = "琉璃珠", 繁体中文 = "琉璃珠", 英文 = "Glaze Bead", 日文 = "瑠璃珠", 韩文 = "유리주", 泰文 = "ลูกปัดคริสตัล" } },
        { JingJieType.大乘, new 语言Key(){ 简体中文 = "天一水", 繁体中文 = "天一水", 英文 = "Heaven Water", 日文 = "天一水", 韩文 = "천일수", 泰文 = "น้ำสวรรค์" } },
        { JingJieType.天仙, new 语言Key(){ 简体中文 = "神府液", 繁体中文 = "神府液", 英文 = "Spirit Nectar", 日文 = "神府液", 韩文 = "신부액", 泰文 = "น้ำวิญญาณ" } },
        { JingJieType.玄仙, new 语言Key(){ 简体中文 = "天青石", 繁体中文 = "天青石", 英文 = "Celestine", 日文 = "天青石", 韩文 = "천청석", 泰文 = "หินสวรรค์" } },
        { JingJieType.金仙, new 语言Key(){ 简体中文 = "造化果", 繁体中文 = "造化果", 英文 = "Creation Fruit", 日文 = "造化果", 韩文 = "조화과", 泰文 = "ผลสร้างสรรค์" } },
        { JingJieType.太乙金仙, new 语言Key(){ 简体中文 = "玄黄母气", 繁体中文 = "玄黃母氣", 英文 = "Primordial Qi", 日文 = "玄黄母気", 韩文 = "현황모기", 泰文 = "ก๊าซบรรพกาล" } },
        { JingJieType.大罗金仙, new 语言Key(){ 简体中文 = "宇宙尘", 繁体中文 = "宇宙塵", 英文 = "Cosmic Dust", 日文 = "宇宙塵", 韩文 = "우주진", 泰文 = "ฝุ่นจักรวาล" } },
        { JingJieType.准圣, new 语言Key(){ 简体中文 = "鸿蒙紫气", 繁体中文 = "鴻蒙紫氣", 英文 = "Hongmeng Purple Qi", 日文 = "鸿蒙紫気", 韩文 = "홍몽자기", 泰文 = "พลังสีม่วง" } },
        { JingJieType.圣人, new 语言Key(){ 简体中文 = "轮回沙", 繁体中文 = "輪迴沙", 英文 = "Samsara Sand", 日文 = "輪廻沙", 韩文 = "윤회사", 泰文 = "ทรายเวียนว่าย" } },
        { JingJieType.天道圣人, new 语言Key(){ 简体中文 = "太初本源", 繁体中文 = "太初本源", 英文 = "Primordial Origin", 日文 = "太初本源", 韩文 = "태초본원", 泰文 = "ต้นกำเนิดแรก" } },
        { JingJieType.大道圣人, new 语言Key(){ 简体中文 = "永恒莲心", 繁体中文 = "永恆蓮心", 英文 = "Eternal Lotus Heart", 日文 = "永遠蓮心", 韩文 = "영원련심", 泰文 = "หัวใจบัวนิรันดร์" } },
        { JingJieType.混元圣人, new 语言Key(){ 简体中文 = "混沌石", 繁体中文 = "混沌石", 英文 = "Chaos Stone", 日文 = "混沌石", 韩文 = "혼돈석", 泰文 = "หินความโกลาหล" } },
    };

    public static Dictionary<JingJieType, string> 突破灵物名Dic = new Dictionary<JingJieType, string>()
    {
        { JingJieType.练气, "筑基果" },
        { JingJieType.筑基, "凝气草" },
        { JingJieType.金丹, "空冥石" },
        { JingJieType.元婴, "虚空尘" },
        { JingJieType.化神, "月华晶" },
        { JingJieType.合体, "琉璃珠" },
        { JingJieType.大乘, "天一水" },
        { JingJieType.天仙, "神府液" },
        { JingJieType.玄仙, "天青石" },
        { JingJieType.金仙, "造化果" },
        { JingJieType.太乙金仙, "玄黄母气" },
        { JingJieType.大罗金仙, "宇宙尘" },
        { JingJieType.准圣, "鸿蒙紫气" },
        { JingJieType.圣人, "轮回沙" },
        { JingJieType.天道圣人, "太初本源" },
        { JingJieType.大道圣人, "永恒莲心" },
        { JingJieType.混元圣人, "混沌石" },
    };

    public static Dictionary<洞天关卡Item, List<LevelDiaoLuo>> 洞天普通掉落Dic =
    new Dictionary<洞天关卡Item, List<LevelDiaoLuo>>()
    {
        // ==================== 练气 ====================
        {
            new 洞天关卡Item() { JingJieType = JingJieType.练气, qualityType = QualityType.黄品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 100, maxCount = 150, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.练气, qualityType = QualityType.玄品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 150, maxCount = 200, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.练气, qualityType = QualityType.地品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 200, maxCount = 300, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.练气, qualityType = QualityType.天品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 300, maxCount = 400, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.练气, qualityType = QualityType.宇品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 400, maxCount = 500, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.练气, qualityType = QualityType.宙品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 500, maxCount = 700, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.练气, qualityType = QualityType.洪品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 700, maxCount = 1000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.练气, qualityType = QualityType.荒品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 1000, maxCount = 1500, PropType = PropType.灵魂 },
            }
        },

        // ==================== 筑基 ====================
       {
            new 洞天关卡Item() { JingJieType = JingJieType.筑基, qualityType = QualityType.黄品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 150, maxCount = 200, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.筑基, qualityType = QualityType.玄品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 200, maxCount = 250, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.筑基, qualityType = QualityType.地品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 250, maxCount = 350, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.筑基, qualityType = QualityType.天品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 350, maxCount = 500, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.筑基, qualityType = QualityType.宇品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 500, maxCount = 600, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.筑基, qualityType = QualityType.宙品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 600, maxCount = 800, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.筑基, qualityType = QualityType.洪品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 800, maxCount = 1200, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.筑基, qualityType = QualityType.荒品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 1200, maxCount = 1800, PropType = PropType.灵魂 },
            }
        },

        // ==================== 金丹 ====================
        {
            new 洞天关卡Item() { JingJieType = JingJieType.金丹, qualityType = QualityType.黄品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 200, maxCount = 300, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.金丹, qualityType = QualityType.玄品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 300, maxCount = 400, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.金丹, qualityType = QualityType.地品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 400, maxCount = 500, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.金丹, qualityType = QualityType.天品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 500, maxCount = 600, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.金丹, qualityType = QualityType.宇品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 600, maxCount = 800, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.金丹, qualityType = QualityType.宙品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 800, maxCount = 1000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.金丹, qualityType = QualityType.洪品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 1000, maxCount = 1500, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.金丹, qualityType = QualityType.荒品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 1500, maxCount = 2200, PropType = PropType.灵魂 },
            }
        },

        // ==================== 元婴 ====================
        {
            new 洞天关卡Item() { JingJieType = JingJieType.元婴, qualityType = QualityType.黄品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 300, maxCount = 400, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.元婴, qualityType = QualityType.玄品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 400, maxCount = 500, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.元婴, qualityType = QualityType.地品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 500, maxCount = 600, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.元婴, qualityType = QualityType.天品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 600, maxCount = 800, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.元婴, qualityType = QualityType.宇品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 800, maxCount = 1000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.元婴, qualityType = QualityType.宙品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 1000, maxCount = 1200, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.元婴, qualityType = QualityType.洪品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 1200, maxCount = 1800, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.元婴, qualityType = QualityType.荒品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 1800, maxCount = 2500, PropType = PropType.灵魂 },
            }
        },

        // ==================== 化神 ====================
       {
            new 洞天关卡Item() { JingJieType = JingJieType.化神, qualityType = QualityType.黄品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 400, maxCount = 500, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.化神, qualityType = QualityType.玄品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 500, maxCount = 600, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.化神, qualityType = QualityType.地品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 600, maxCount = 800, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.化神, qualityType = QualityType.天品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 800, maxCount = 1000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.化神, qualityType = QualityType.宇品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 1000, maxCount = 1200, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.化神, qualityType = QualityType.宙品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 1200, maxCount = 1500, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.化神, qualityType = QualityType.洪品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 1500, maxCount = 2200, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.化神, qualityType = QualityType.荒品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 2200, maxCount = 3000, PropType = PropType.灵魂 },
            }
        },

        // ==================== 合体 ====================
        {
            new 洞天关卡Item() { JingJieType = JingJieType.合体, qualityType = QualityType.黄品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 500, maxCount = 600, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.合体, qualityType = QualityType.玄品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 600, maxCount = 800, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.合体, qualityType = QualityType.地品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 800, maxCount = 1000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.合体, qualityType = QualityType.天品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 1000, maxCount = 1200, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.合体, qualityType = QualityType.宇品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 1200, maxCount = 1500, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.合体, qualityType = QualityType.宙品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 1500, maxCount = 2000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.合体, qualityType = QualityType.洪品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 2000, maxCount = 2500, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.合体, qualityType = QualityType.荒品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 2500, maxCount = 3500, PropType = PropType.灵魂 },
            }
        },
        // ==================== 大乘 ====================
        {
            new 洞天关卡Item() { JingJieType = JingJieType.大乘, qualityType = QualityType.黄品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 600, maxCount = 800, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.大乘, qualityType = QualityType.玄品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 800, maxCount = 1000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.大乘, qualityType = QualityType.地品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 1000, maxCount = 1200, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.大乘, qualityType = QualityType.天品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 1200, maxCount = 1500, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.大乘, qualityType = QualityType.宇品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 1500, maxCount = 1800, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.大乘, qualityType = QualityType.宙品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 1800, maxCount = 2300, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.大乘, qualityType = QualityType.洪品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 2300, maxCount = 3000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.大乘, qualityType = QualityType.荒品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 3000, maxCount = 4000, PropType = PropType.灵魂 },
            }
        },

        // ==================== 天仙 ====================
       
        {
            new 洞天关卡Item() { JingJieType = JingJieType.天仙, qualityType = QualityType.黄品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 800, maxCount = 1000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.天仙, qualityType = QualityType.玄品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 1000, maxCount = 1200, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.天仙, qualityType = QualityType.地品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 1200, maxCount = 1500, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.天仙, qualityType = QualityType.天品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 1500, maxCount = 2000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.天仙, qualityType = QualityType.宇品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 2000, maxCount = 2500, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.天仙, qualityType = QualityType.宙品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 2500, maxCount = 3000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.天仙, qualityType = QualityType.洪品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 3000, maxCount = 4000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.天仙, qualityType = QualityType.荒品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 4000, maxCount = 5000, PropType = PropType.灵魂 },
            }
        },
        // ==================== 玄仙 ====================
        {
            new 洞天关卡Item() { JingJieType = JingJieType.玄仙, qualityType = QualityType.黄品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 1000, maxCount = 1200, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.玄仙, qualityType = QualityType.玄品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 1200, maxCount = 1500, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.玄仙, qualityType = QualityType.地品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 1500, maxCount = 1800, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.玄仙, qualityType = QualityType.天品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 1800, maxCount = 2300, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.玄仙, qualityType = QualityType.宇品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 2300, maxCount = 3000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.玄仙, qualityType = QualityType.宙品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 3000, maxCount = 4000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.玄仙, qualityType = QualityType.洪品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 4000, maxCount = 5000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.玄仙, qualityType = QualityType.荒品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 5000, maxCount = 6000, PropType = PropType.灵魂 },
            }
        },

        // ==================== 金仙 ====================
         {
            new 洞天关卡Item() { JingJieType = JingJieType.金仙, qualityType = QualityType.黄品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 1200, maxCount = 1500, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.金仙, qualityType = QualityType.玄品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 1500, maxCount = 1800, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.金仙, qualityType = QualityType.地品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 1800, maxCount = 2200, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.金仙, qualityType = QualityType.天品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 2200, maxCount = 2800, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.金仙, qualityType = QualityType.宇品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 2800, maxCount = 3500, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.金仙, qualityType = QualityType.宙品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 3500, maxCount = 4500, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.金仙, qualityType = QualityType.洪品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 4500, maxCount = 5500, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.金仙, qualityType = QualityType.荒品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 5500, maxCount = 7000, PropType = PropType.灵魂 },
            }
        },

        // ==================== 太乙金仙 ====================
        {
            new 洞天关卡Item() { JingJieType = JingJieType.太乙金仙, qualityType = QualityType.黄品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 100000000, maxCount = 200000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.太乙金仙, qualityType = QualityType.玄品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 200000000, maxCount = 500000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.太乙金仙, qualityType = QualityType.地品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 500000000, maxCount = 1000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.太乙金仙, qualityType = QualityType.天品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 1000000000, maxCount = 2000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.太乙金仙, qualityType = QualityType.宇品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 2000000000, maxCount = 5000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.太乙金仙, qualityType = QualityType.宙品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 5000000000, maxCount = 10000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.太乙金仙, qualityType = QualityType.洪品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 10000000000, maxCount = 20000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.太乙金仙, qualityType = QualityType.荒品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 20000000000, maxCount = 50000000000, PropType = PropType.灵魂 },
            }
        },

        // ==================== 大罗金仙 ====================
        {
            new 洞天关卡Item() { JingJieType = JingJieType.大罗金仙, qualityType = QualityType.黄品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 500000000, maxCount = 1000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.大罗金仙, qualityType = QualityType.玄品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 1000000000, maxCount = 2000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.大罗金仙, qualityType = QualityType.地品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 2000000000, maxCount = 5000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.大罗金仙, qualityType = QualityType.天品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 5000000000, maxCount = 10000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.大罗金仙, qualityType = QualityType.宇品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 10000000000, maxCount = 20000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.大罗金仙, qualityType = QualityType.宙品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 20000000000, maxCount = 50000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.大罗金仙, qualityType = QualityType.洪品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 50000000000, maxCount = 100000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.大罗金仙, qualityType = QualityType.荒品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 100000000000, maxCount = 200000000000, PropType = PropType.灵魂 },
            }
        },

        // ==================== 准圣 ====================
        {
            new 洞天关卡Item() { JingJieType = JingJieType.准圣, qualityType = QualityType.黄品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 2000000000, maxCount = 5000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.准圣, qualityType = QualityType.玄品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 5000000000, maxCount = 10000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.准圣, qualityType = QualityType.地品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 10000000000, maxCount = 20000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.准圣, qualityType = QualityType.天品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 20000000000, maxCount = 50000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.准圣, qualityType = QualityType.宇品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 50000000000, maxCount = 100000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.准圣, qualityType = QualityType.宙品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 100000000000, maxCount = 200000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.准圣, qualityType = QualityType.洪品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 200000000000, maxCount = 500000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.准圣, qualityType = QualityType.荒品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 500000000000, maxCount = 1000000000000, PropType = PropType.灵魂 },
            }
        },

        // ==================== 圣人 ====================
        {
            new 洞天关卡Item() { JingJieType = JingJieType.圣人, qualityType = QualityType.黄品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 10000000000, maxCount = 20000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.圣人, qualityType = QualityType.玄品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 20000000000, maxCount = 50000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.圣人, qualityType = QualityType.地品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 50000000000, maxCount = 100000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.圣人, qualityType = QualityType.天品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 100000000000, maxCount = 200000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.圣人, qualityType = QualityType.宇品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 200000000000, maxCount = 500000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.圣人, qualityType = QualityType.宙品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 500000000000, maxCount = 1000000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.圣人, qualityType = QualityType.洪品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 1000000000000, maxCount = 2000000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.圣人, qualityType = QualityType.荒品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 2000000000000, maxCount = 5000000000000, PropType = PropType.灵魂 },
            }
        },

        // ==================== 天道圣人 ====================
        {
            new 洞天关卡Item() { JingJieType = JingJieType.天道圣人, qualityType = QualityType.黄品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 50000000000, maxCount = 100000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.天道圣人, qualityType = QualityType.玄品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 100000000000, maxCount = 200000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.天道圣人, qualityType = QualityType.地品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 200000000000, maxCount = 500000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.天道圣人, qualityType = QualityType.天品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 500000000000, maxCount = 1000000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.天道圣人, qualityType = QualityType.宇品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 1000000000000, maxCount = 2000000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.天道圣人, qualityType = QualityType.宙品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 2000000000000, maxCount = 5000000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.天道圣人, qualityType = QualityType.洪品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 5000000000000, maxCount = 10000000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.天道圣人, qualityType = QualityType.荒品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 10000000000000, maxCount = 20000000000000, PropType = PropType.灵魂 },
            }
        },

        // ==================== 大道圣人 ====================
        {
            new 洞天关卡Item() { JingJieType = JingJieType.大道圣人, qualityType = QualityType.黄品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 200000000000, maxCount = 500000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.大道圣人, qualityType = QualityType.玄品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 500000000000, maxCount = 1000000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.大道圣人, qualityType = QualityType.地品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 1000000000000, maxCount = 2000000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.大道圣人, qualityType = QualityType.天品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 2000000000000, maxCount = 5000000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.大道圣人, qualityType = QualityType.宇品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 5000000000000, maxCount = 10000000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.大道圣人, qualityType = QualityType.宙品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 10000000000000, maxCount = 20000000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.大道圣人, qualityType = QualityType.洪品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 20000000000000, maxCount = 50000000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.大道圣人, qualityType = QualityType.荒品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 50000000000000, maxCount = 100000000000000, PropType = PropType.灵魂 },
            }
        },

        // ==================== 混元圣人 ====================
        {
            new 洞天关卡Item() { JingJieType = JingJieType.混元圣人, qualityType = QualityType.黄品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 1000000000000, maxCount = 2000000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.混元圣人, qualityType = QualityType.玄品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 2000000000000, maxCount = 5000000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.混元圣人, qualityType = QualityType.地品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 5000000000000, maxCount = 10000000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.混元圣人, qualityType = QualityType.天品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 10000000000000, maxCount = 20000000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.混元圣人, qualityType = QualityType.宇品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 20000000000000, maxCount = 50000000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.混元圣人, qualityType = QualityType.宙品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 50000000000000, maxCount = 100000000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.混元圣人, qualityType = QualityType.洪品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 100000000000000, maxCount = 200000000000000, PropType = PropType.灵魂 },
            }
        },
        {
            new 洞天关卡Item() { JingJieType = JingJieType.混元圣人, qualityType = QualityType.荒品 },
            new List<LevelDiaoLuo>()
            {
                new LevelDiaoLuo() { minCount = 200000000000000, maxCount = 500000000000000, PropType = PropType.灵魂 },
            }
        },
    };
    public static Dictionary<JingJieType, float> 灵物掉落倍率 = new Dictionary<JingJieType, float>()
    {
        { JingJieType.练气, 1 },
        { JingJieType.筑基, 0.9f },
        { JingJieType.金丹, 0.8f },
        { JingJieType.元婴, 0.7f },
        { JingJieType.化神, 0.55f },
        { JingJieType.合体, 0.4f },
        { JingJieType.大乘, 0.25f },
        { JingJieType.天仙, 0.15f },
        { JingJieType.玄仙, 0.1f },
        { JingJieType.金仙, 0.05f },
        { JingJieType.太乙金仙, 0.1f },
        { JingJieType.大罗金仙, 0.05f },
        { JingJieType.准圣, 0.02f },
        { JingJieType.圣人, 700000 },
        { JingJieType.天道圣人, 1000000 },
        { JingJieType.大道圣人, 1500000 },
        { JingJieType.混元圣人, 2000000 },
    };
    public static Dictionary<QualityType, List<float>> 灵物基础掉落概率Dic = new Dictionary<QualityType, List<float>>()
    {
        { QualityType.黄品, new List<float>() { 70, 0, 0, 0, 0, 0, 0, 0 } },
        { QualityType.玄品, new List<float>() { 70, 30, 0, 0, 0, 0, 0, 0 } },
        { QualityType.地品, new List<float>() { 80, 50, 25, 0, 0, 0, 0, 0 } },
        { QualityType.天品, new List<float>() { 90, 60, 40, 20, 0, 0, 0, 0 } },
        { QualityType.宇品, new List<float>() { 100, 70, 40, 30, 15, 0, 0, 0 } },
        { QualityType.宙品, new List<float>() { 120, 80, 50, 30, 25, 10, 0, 0 } },
        { QualityType.洪品, new List<float>() { 150, 100, 60, 40, 40, 20, 5, 0 } },
        { QualityType.荒品, new List<float>() { 200, 120, 80, 60f, 50, 30, 10, 1f } },
    };
}
