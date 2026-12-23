using System;
using System.Collections.Generic;
using Config;
using Random = UnityEngine.Random;


public class 坊市物品
{
    public 法器Type 法器Type;
    public 仙石Type 仙石Type;
    public 丹药Type 丹药Type;
    public 丹药Type 丹方Type;
    public int 阶数=1;
    public QualityType QualityType;
    public bool 是否被购买 = false;
}
public class 坊市Config
{
    /// <summary>阶数→品质固定映射（法器与仙石共用，每个阶数只出现对应品质）</summary>
    public static Dictionary<int, QualityType> 坊市阶数品质Dic = new Dictionary<int, QualityType>()
    {
        { 1, QualityType.黄品 },
        { 2, QualityType.玄品 },
        { 3, QualityType.地品 },
        { 4, QualityType.天品 },
        { 5, QualityType.宇品 },
        { 6, QualityType.宙品 },
        { 7, QualityType.洪品 },
        { 8, QualityType.荒品 },
    };

    
    public static Dictionary<int, float> 法器价格Dic = new Dictionary<int, float>()
    {
        { 1, 200 },
        { 2, 500 },
        { 3, 2000 },
        { 4, 6000 },
        { 5, 50000 },
        { 6, 1000000 },
        { 7, 20000000 },
        { 8, 100000000 },
        { 9, 200000000 },
        { 10, 400000000 },
        { 11, 800000000 },
        { 12, 1600000000 },
        { 13, 3200000000 },
        { 14, 6400000000 },
        { 15, 12800000000 },
        { 16, 25600000000 },
    };
    
    /// <summary>仙石售价 = 阶数基础价 × 品质倍数 × 2（与分解产出同口径，高阶自然拉开）</summary>
    public static float Get仙石价格(int 阶数, QualityType qualityType)
    {
        return 仙石Config.Get仙石分解精华(阶数, qualityType) * 2;
    }

    // ============ 新增：丹药/丹方的阶数×品质价格系统 ============

    /// <summary>丹药按阶数的基础价（1-16阶，按丹药类型区分）</summary>
    public static Dictionary<丹药类型, Dictionary<int, float>> 丹药阶数价格Dic = new Dictionary<丹药类型, Dictionary<int, float>>
    {
        { 丹药类型.战斗丹药, new Dictionary<int, float>
            { {1,100},{2,300},{3,1500},{4,10000},{5,80000},{6,500000},{7,5000000},{8,50000000},{9,500000000},{10,80000},{11,160000},{12,320000},{13,640000},{14,1280000},{15,2560000},{16,5120000}, } },
        { 丹药类型.辅助丹药, new Dictionary<int, float>
            { {1,200},{2,600},{3,3000},{4,20000},{5,150000},{6,1000000},{7,10000000},{8,100000000},{9,1000000000},{10,160000},{11,320000},{12,640000},{13,1280000},{14,2560000},{15,5120000},{16,10240000},} },
        { 丹药类型.根基丹药, new Dictionary<int, float>
            { {1,500},{2,1500},{3,6000},{4,50000},{5,300000},{6,2500000},{7,25000000},{8,250000000},{9,2500000000},{10,400000},{11,800000},{12,1600000},{13,3200000},{14,6400000},{15,12800000},{16,25600000},} },
        { 丹药类型.造化丹药, new Dictionary<int, float>
            { {1,2000},{2,6000},{3,20000},{4,200000},{5,1200000},{6,10000000},{7,100000000},{8,1000000000},{9,10000000000},{10,1600000},{11,3200000},{12,6400000},{13,12800000},{14,25600000},{15,51200000},{16,102400000},} },
    };

    /// <summary>丹方按阶数的基础价（1-16阶）</summary>
    public static Dictionary<丹药类型, Dictionary<int, float>> 丹方阶数价格Dic = new Dictionary<丹药类型, Dictionary<int, float>>
    {
        { 丹药类型.战斗丹药, new Dictionary<int, float>
            { {1,1000},{2,3000},{3,15000},{4,100000},{5,800000},{6,5000000},{7,50000000},{8,500000000},{9,5000000000},{10,80000},{11,160000},{12,320000},{13,640000},{14,1280000},{15,2560000},{16,5120000}, } },
        { 丹药类型.辅助丹药, new Dictionary<int, float>
            { {1,2000},{2,6000},{3,30000},{4,200000},{5,1500000},{6,10000000},{7,100000000},{8,1000000000},{9,10000000000},{10,160000},{11,320000},{12,640000},{13,1280000},{14,2560000},{15,5120000},{16,10240000},} },
        { 丹药类型.根基丹药, new Dictionary<int, float>
            { {1,5000},{2,15000},{3,60000},{4,500000},{5,3000000},{6,25000000},{7,250000000},{8,2500000000},{9,25000000000},{10,400000},{11,800000},{12,1600000},{13,3200000},{14,6400000},{15,12800000},{16,25600000},} },
        { 丹药类型.造化丹药, new Dictionary<int, float>
            { {1,20000},{2,60000},{3,200000},{4,2000000},{5,12000000},{6,100000000},{7,1000000000},{8,10000000000},{9,100000000000},{10,1600000},{11,3200000},{12,6400000},{13,12800000},{14,25600000},{15,51200000},{16,102400000},} },
    };

    /// <summary>品质价格系数（丹药品质不固定时，丹药价格需×品质系数；丹方无品质概念所以不用）</summary>
    public static Dictionary<QualityType, float> 丹方品质系数Dic = new Dictionary<QualityType, float>
    {
        { QualityType.黄品, 1 },
        { QualityType.玄品, 1.5f },
        { QualityType.地品, 2.5f },
        { QualityType.天品, 4 },
        { QualityType.宇品, 6 },
        { QualityType.宙品, 10 },
        { QualityType.洪品, 20 },
        { QualityType.荒品, 50 },
    };
    
    /// <summary>丹药售价 = 阶数基础价 × 品质系数</summary>
    public static float Get丹药阶数价格(丹药Type type, int 阶数, QualityType qualityType)
    {
        丹药类型 丹药类型 = 丹药Config.丹药类型Dic[type];
        if (丹药阶数价格Dic.TryGetValue(丹药类型, out var 阶数Dic) && 阶数Dic.TryGetValue(阶数, out float 基础价))
        {
            丹方品质系数Dic.TryGetValue(qualityType, out float 系数);
            return 基础价 * Math.Max(1, 系数);
        }
        return 0;
    }

    /// <summary>丹方售价 = 阶数基础价（丹方无品质概念）</summary>
    public static float Get丹方阶数价格(丹药Type type, int 阶数)
    {
        丹药类型 丹药类型 = 丹药Config.丹药类型Dic[type];
        if (丹方阶数价格Dic.TryGetValue(丹药类型, out var 阶数Dic) && 阶数Dic.TryGetValue(阶数, out float 基础价))
            return 基础价;
        return 0;
    }

    /// <summary>当前坊市等级→唯一阶数：1-3级=1阶，4-6级=2阶，每3级升一阶</summary>
    public static int 随机丹方阶数()
    {
        int 等级 = PlayerData.S.坊市等级;
        return Math.Min(8, 等级);
    }

    

    /// <summary>坊市丹药品质随机：按当前坊市等级段取权重（最高天品）</summary>
    public static QualityType 随机丹药品质()
    {
        return QualityType.黄品;
    }

    /// <summary>当前坊市等级可购买的法器最高阶数（1~16），46级起可购买16阶</summary>
    public static int Get法器最高购买阶数()
    {
        int 等级 = PlayerData.S.建筑等级Dic[建筑Type.坊市];
        if (道场Config.坊市配置.TryGetValue(等级, out var 配置))
        {
            return Math.Min(8, Math.Max(1, 配置.最高购买阶数));
        }
        return 1;
    }

    /// <summary>法器售价（按阶数计价）</summary>
    public static float Get法器价格(int 阶数)
    {
        阶数 = Math.Min(16, Math.Max(1, 阶数));
        if (法器价格Dic.TryGetValue(阶数, out var value)) return value;
        return 法器价格Dic[1];
    }

    /// <summary>法器对应品质（按阶数查表，坊市法器固定品质）</summary>
    public static QualityType Get法器品质(int 阶数)
    {
        return QualityType.黄品;
    }

    /// <summary>仙石对应品质（与法器共用阶数→品质映射，坊市仙石固定品质）</summary>
    public static QualityType Get仙石品质(int 阶数)
    {
        return QualityType.黄品;
    }

    public static void 刷新坊市列表()
    {
        PlayerData.S.坊市物品列表.Clear();
        for (int i = 0; i < 12; i++)
        {
            var item = Get坊市物品();
            PlayerData.S.坊市物品列表.Add(item);
        }

        for (int i = 0; i < PlayerData.S.坊市物品列表.Count; i++)
        {
            if (PlayerData.S.坊市物品列表[i].法器Type != 法器Type.None)
            {
                if (PlayerData.S.Get坊市法器自动购买(PlayerData.S.坊市物品列表[i].法器Type))
                {
                    var item = PlayerData.S.坊市物品列表[i];
                    float value = Get法器价格(item.阶数);
                    if (PlayerData.S.PropListDic[PropType.灵石] < value)
                    {
                        ObserverModuleManager.S.SendEvent("SendUIToat","灵石不足,自动购买失败");
                        return;
                    }

                    PlayerData.S.PropListDic[PropType.灵石] -= value;
                    法器 法器 = 法器Config.Get坊市法器(item.法器Type, item.QualityType, item.阶数);
                    PlayerData.S.法器列表.Add(法器);
                    PlayerData.S.坊市物品列表[i].是否被购买 = true;
                    ObserverModuleManager.S.SendEvent("SendUIToast",法器Config.Get法器Name(item.法器Type, item.阶数), item.QualityType, 1);
                }
            }
            
            if (PlayerData.S.坊市物品列表[i].仙石Type != 仙石Type.None)
            {
                if (PlayerData.S.Get坊市仙石自动购买(PlayerData.S.坊市物品列表[i].仙石Type))
                {
                    float value =Get仙石价格(PlayerData.S.坊市物品列表[i].阶数, PlayerData.S.坊市物品列表[i].QualityType);
                    if (PlayerData.S.PropListDic[PropType.灵石] < value)
                    {
                        ObserverModuleManager.S.SendEvent("SendUIToat","灵石不足,自动购买失败");
                        return;
                    }

                    PlayerData.S.PropListDic[PropType.灵石] -= value;
                    仙石 仙石 = 仙石Config.Get坊市仙石(PlayerData.S.坊市物品列表[i].仙石Type,PlayerData.S.坊市物品列表[i].QualityType,PlayerData.S.坊市物品列表[i].阶数);
                    PlayerData.S.仙石列表.Add(仙石);
                    PlayerData.S.坊市物品列表[i].是否被购买 = true;
                    ObserverModuleManager.S.SendEvent("SendUIToast",仙石Config.Get多语言仙石Name(PlayerData.S.坊市物品列表[i].仙石Type),PlayerData.S.坊市物品列表[i].QualityType,1);

                }
            }

            if (PlayerData.S.坊市物品列表[i].丹药Type != 丹药Type.None)
            {
                if (PlayerData.S.Get坊市丹药自动购买(PlayerData.S.坊市物品列表[i].丹药Type,PlayerData.S.坊市物品列表[i].QualityType))
                {
                    float 价格 = Get丹药阶数价格(PlayerData.S.坊市物品列表[i].丹药Type, PlayerData.S.坊市物品列表[i].阶数, PlayerData.S.坊市物品列表[i].QualityType) ;
                    if (PlayerData.S.PropListDic[PropType.灵石] < 价格)
                    {
                        ObserverModuleManager.S.SendEvent("SendUIToat","灵石不足,自动购买失败");
                        return;
                    }

                    PlayerData.S.PropListDic[PropType.灵石] -= 价格;
                    var 丹药物品 = PlayerData.S.坊市物品列表[i];
                    PlayerData.S.Set丹药数量(丹药物品.丹药Type, 丹药物品.QualityType,
                        PlayerData.S.Get丹药数量(丹药物品.丹药Type, 丹药物品.QualityType, 丹药物品.阶数) + 1, 丹药物品.阶数);
                    PlayerData.S.坊市物品列表[i].是否被购买 = true;
                    ObserverModuleManager.S.SendEvent("SendUIToast", 丹药Config.丹药名Dic[PlayerData.S.坊市物品列表[i].丹药Type] + $"·{PlayerData.S.坊市物品列表[i].阶数}阶", PlayerData.S.坊市物品列表[i].QualityType, 1);

                }
            }

            if (PlayerData.S.坊市物品列表[i].丹方Type != 丹药Type.None&&!PlayerData.S.Get丹方解锁(PlayerData.S.坊市物品列表[i].丹方Type,PlayerData.S.坊市物品列表[i].阶数)&&PlayerData.S.Get丹方数量(PlayerData.S.坊市物品列表[i].丹方Type,PlayerData.S.坊市物品列表[i].阶数)<=0)
            {
                if (PlayerData.S.Get坊市丹方自动购买(PlayerData.S.坊市物品列表[i].丹方Type))
                {
                    float 价格 = Get丹方阶数价格(PlayerData.S.坊市物品列表[i].丹方Type, PlayerData.S.坊市物品列表[i].阶数) ;
                    if (PlayerData.S.PropListDic[PropType.灵石] < 价格)
                    {
                        ObserverModuleManager.S.SendEvent("SendUIToat","灵石不足,自动购买失败");
                        return;
                    }

                    PlayerData.S.PropListDic[PropType.灵石] -= 价格;
                    PlayerData.S.Set丹方数量(PlayerData.S.坊市物品列表[i].丹方Type, PlayerData.S.坊市物品列表[i].阶数, PlayerData.S.Get丹方数量(PlayerData.S.坊市物品列表[i].丹方Type, PlayerData.S.坊市物品列表[i].阶数) + 1);
                    PlayerData.S.坊市物品列表[i].是否被购买 = true;
                    ObserverModuleManager.S.SendEvent("SendUIToast", 丹药Config.丹方名Dic[PlayerData.S.坊市物品列表[i].丹方Type] + $"·{PlayerData.S.坊市物品列表[i].阶数}阶", QualityType.None, 1);
                }
            }
        }
        
    }

    /// <summary>当前坊市等级→阶数，直接取坊市等级本身，限制在1~16</summary>
    public static int Get坊市阶数()
    {
        return Math.Min(16, Math.Max(1, PlayerData.S.坊市等级));
    }

    public static 坊市物品 Get坊市物品()
    {
        int 物品类型 = Random.Range(1, 5);
        int 固定阶数 = Get坊市阶数();
        坊市物品 坊市物品 = new 坊市物品();
        switch (物品类型)
        {
            case 1:
                坊市物品.法器Type = (法器Type)Random.Range(1, Enum.GetValues(typeof(法器Type)).Length);
                坊市物品.阶数 = 固定阶数;
                坊市物品.QualityType = QualityType.黄品;
                break;
            case 2:
                坊市物品.阶数 = 固定阶数;
                坊市物品.QualityType = QualityType.黄品;
                坊市物品.仙石Type = (仙石Type)Random.Range(1, Enum.GetValues(typeof(仙石Type)).Length);
                break;
            case 3:
                坊市物品.丹药Type = (丹药Type)Random.Range(1, Enum.GetValues(typeof(丹药Type)).Length);
                坊市物品.阶数 = 固定阶数;
                坊市物品.QualityType = QualityType.黄品;
                break;
            case 4:
                坊市物品.丹方Type = (丹药Type)Random.Range(1, Enum.GetValues(typeof(丹药Type)).Length);
                坊市物品.阶数 = 固定阶数;
                坊市物品.QualityType = QualityType.None;
                break;
        }

        return 坊市物品;
    }
    
}
