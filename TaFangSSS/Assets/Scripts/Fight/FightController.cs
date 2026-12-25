using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Config;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class 英雄伤害item
{
    public BigDouble 总伤害;
    public BigDouble 神通伤害;
    public BigDouble 技能伤害;
}

public class 献祭属性
{
    public int index;
    public float count;
}

// 英雄战斗静态数据缓存：职业/技能树/符文/法器/根基丹药在整场战斗中不变，
// Hurt 一次命中原本要重复索引这些 Dictionary 几十次，改为开战懒加载一次引用
public class 英雄战斗缓存
{
    public HeroType heroType;
    public HeroZhiYeYuanSu 职业;
    public 技能树属性 技能树;
    public 符文属性 符文;
    public 法器属性 法器;
    public 英雄根基丹药属性 根基丹药;
}

public class FightController : XSingleton<FightController>
{
    public int 不同职业个数 = 0;
    public int 不同元素个数 = 0;
    [NonSerialized] public Dictionary<ZhiYeType, int> 出战职业个数 = new Dictionary<ZhiYeType, int>
    {
        {ZhiYeType.射手,0},
        {ZhiYeType.战士,0},{ZhiYeType.控制,0},{ZhiYeType.法师,0},{ZhiYeType.辅助,0},
    };

    [NonSerialized] public Dictionary<YuanSuType, int> 出战元素个数 = new Dictionary<YuanSuType, int>
    {
        {YuanSuType.冰,0},
        {YuanSuType.黑暗,0},
        {YuanSuType.火,0},
        {YuanSuType.电,0},
        {YuanSuType.物理,0},
    };
    
    [NonSerialized] public Dictionary<HeroType, int> 英雄辅助印记数量 = new Dictionary<HeroType, int>();
    [NonSerialized] public Dictionary<HeroType,int>出战英雄编号=new Dictionary<HeroType,int>();
    [NonSerialized] public Dictionary<int,float>献祭英雄增加伤害=new Dictionary<int,float>();
    [NonSerialized] public List<献祭属性>献祭英雄列表=new List<献祭属性>();
    [NonSerialized] public Dictionary<HeroType, 符文属性> 英雄符文属性 = new Dictionary<HeroType, 符文属性>();
    // 战斗内不变量缓存：城墙最大生命值（原每次受击都要遍历两份字典计算）、当前体质总属性、英雄静态数据
    [NonSerialized] public BigDouble 缓存城墙最大生命值;
    [NonSerialized] public 体质总属性 缓存体质总属性;
    [NonSerialized] public Dictionary<HeroType, 英雄战斗缓存> 英雄战斗缓存Dic = new Dictionary<HeroType, 英雄战斗缓存>();
    [NonSerialized] public float 领主暴击率 = 0;
    [NonSerialized] public BigDouble 领主总攻击力 = 0 ;
    [NonSerialized] public float 技能树总所有英雄伤害 = 0;

    [NonSerialized] public int 丹童穿透数量 = 0 ;
    [NonSerialized] public int 月老穿透数量 = 0 ;
    [NonSerialized] public int 多闻天王穿透数量 = 0 ;
    [NonSerialized] public int 太白金星穿透数量 = 0 ;
    [NonSerialized] public int 杨戬穿透数量 = 0 ;
    [NonSerialized] public int 通天穿透数量 = 0 ;
    [NonSerialized] public int 后羿穿透数量 = 0 ;
    
    [NonSerialized] public int 丹童分裂数量 = 0 ;
    [NonSerialized] public int 月老分裂数量 = 0 ;
    [NonSerialized] public int 多闻天王分裂数量 = 0 ;
    [NonSerialized] public int 太白金星分裂数量 = 0 ;
    [NonSerialized] public int 杨戬分裂数量 = 0 ;
    [NonSerialized] public int 云霄穿透数量 = 0 ;
    [NonSerialized] public int 云霄分裂数量 = 0 ;
    [NonSerialized] public int 通天分裂数量 = 0 ;
    [NonSerialized] public int 后羿分裂数量 = 0 ;
    

    [NonSerialized] public Dictionary<HeroType, 技能树属性> 英雄技能树属性 = new Dictionary<HeroType, 技能树属性>();

    // 技能树/符文加成本来由 Entrance.InitRenWu 写入，一旦战斗中途单例被重建（字典变空），
    // 英雄item 每帧查询就会抛 KeyNotFoundException。这里按最新存档数据惰性补齐。
    public 技能树属性 Get英雄技能树(HeroType heroType)
    {
        if (!英雄技能树属性.TryGetValue(heroType, out var 属性))
        {
            属性 = 英雄技能树Config.Get英雄技能树属性(heroType);
            英雄技能树属性[heroType] = 属性;
        }
        return 属性;
    }

    public 符文属性 Get英雄符文(HeroType heroType)
    {
        if (!英雄符文属性.TryGetValue(heroType, out var 属性))
        {
            属性 = 符文Config.Get英雄符文属性(heroType);
            英雄符文属性[heroType] = 属性;
        }
        return 属性;
    }

    public 法器属性 Get英雄法器(HeroType heroType)
    {
        if (!英雄法器属性Dic.TryGetValue(heroType, out var 属性))
        {
            属性 = 法器Config.Get英雄法器属性(heroType);
            英雄法器属性Dic[heroType] = 属性;
        }
        return 属性;
    }

    public 英雄根基丹药属性 Get英雄根基丹药(HeroType heroType)
    {
        if (!英雄根基丹药属性Dic.TryGetValue(heroType, out var 属性))
        {
            属性 = 丹药Config.Get英雄根基丹药属性(heroType);
            英雄根基丹药属性Dic[heroType] = 属性;
        }
        return 属性;
    }

    // 伤害统计字典在伤害结算热路径上直接下标读写，实例被重建后为空会 KeyNotFoundException；
    // 这里缺失时建一个空统计项，调用方每次受击仍只做一次查找。
    public 英雄伤害item Get英雄伤害(HeroType heroType)
    {
        if (!当前英雄伤害Dic.TryGetValue(heroType, out var 伤害))
        {
            伤害 = new 英雄伤害item();
            当前英雄伤害Dic[heroType] = 伤害;
        }
        return 伤害;
    }

    // 受击热路径用：献祭英雄按栏位号查增伤，任一环缺键都按 0 处理（等价于没有献祭加成）。
    // TryGetValue 与原来的两层下标同为一次哈希查找，不增加每击开销，但绝不会抛异常。
    public float Get献祭英雄增伤(HeroType heroType)
    {
        if (!出战英雄编号.TryGetValue(heroType, out int index)) return 0f;
        return 献祭英雄增加伤害.TryGetValue(index, out float value) ? value : 0f;
    }

    // 单例可能在 Entrance.InitRenWu 之前就被预加载/池化特效创建，InitRenWu 写入的加成会随
    // 那个旧实例一起销毁。战斗内（伤害结算、灼烧、辅助加成、各特效）全部是 heroType 直接下标
    // 读这四个字典，字典一旦为空就 KeyNotFoundException。这里在 Awake 一次性补齐全英雄，
    // 让热路径保持原来的下标访问，不增加每次受击/每帧的任何判断。
    private static readonly HeroType[] 全部英雄Type = (HeroType[])System.Enum.GetValues(typeof(HeroType));

    private void 补齐英雄战斗数据()
    {
        var (ok, pd) = PlayerData.TryGet();
        if (!ok) return;
        foreach (var hero in 全部英雄Type)
        {
            if (hero == HeroType.None) continue;
            if (!英雄符文属性.ContainsKey(hero)) 英雄符文属性[hero] = 符文Config.Get英雄符文属性(hero);
            if (!英雄技能树属性.ContainsKey(hero)) 英雄技能树属性[hero] = 英雄技能树Config.Get英雄技能树属性(hero);
            if (!英雄法器属性Dic.ContainsKey(hero)) 英雄法器属性Dic[hero] = 法器Config.Get英雄法器属性(hero);
            if (!英雄根基丹药属性Dic.ContainsKey(hero)) 英雄根基丹药属性Dic[hero] = 丹药Config.Get英雄根基丹药属性(hero);
        }

        // 献祭增伤表按位置 1~5 恒有值，不依赖存档，先无条件补齐
        for (int i = 1; i <= 5; i++)
        {
            if (!献祭英雄增加伤害.ContainsKey(i)) 献祭英雄增加伤害[i] = 0;
        }

        // 出战编号/伤害统计同样是每帧受击时直接用下标读的，缺键会 KeyNotFoundException；
        // 这里按当前出战编队补一次（只赋值，不做累加，InitRenWu/Init伤害面板 后续写入的值一致）。
        int 编队 = pd.当前出战编队 - 1;
        if (编队 < 0 || 编队 >= pd.出战英雄List.Count) return;
        int index = 1;
        foreach (var hero in pd.出战英雄List[编队])
        {
            if (hero != HeroType.None)
            {
                // 与 Init伤害面板 保持一致：出战栏位里的英雄都建一份统计，缺了面板就看不到该英雄伤害
                if (!当前英雄伤害Dic.ContainsKey(hero)) 当前英雄伤害Dic[hero] = new 英雄伤害item();
                // 献祭英雄不参与出战编号（与 InitRenWu 一致），其余按栏位号 1~5
                if (英雄符文属性[hero].献祭自身加强相邻英雄 <= 0 && !出战英雄编号.ContainsKey(hero))
                {
                    出战英雄编号[hero] = index;
                }
            }
            index++;
        }
    }

    [NonSerialized] public int 当前神通index = 0;
    [NonSerialized] public float 英雄之间神通间隔时间 = 1;
    [NonSerialized] public float 当前英雄之间神通间隔时间 = 1;
    [NonSerialized] public float 当前神通能量;
    [NonSerialized] public Dictionary<HeroType, 英雄根基丹药属性> 英雄根基丹药属性Dic = new Dictionary<HeroType, 英雄根基丹药属性>();
    [NonSerialized] public 丹药属性 战斗丹药属性 = new 丹药属性();
    [NonSerialized] public float 丹药物理伤害 = 0;
    [NonSerialized] public float 丹药冰霜伤害 = 0;
    [NonSerialized] public float 丹药火焰伤害 = 0;
    [NonSerialized] public float 丹药雷电伤害 = 0;
    [NonSerialized] public float 丹药黑暗伤害 =0;
    [NonSerialized] public float 丹药最终伤害 = 0;
    [NonSerialized] public float 丹药射手伤害 = 0;
    [NonSerialized] public float 丹药战士伤害 = 0;
    [NonSerialized] public float 丹药控制伤害 = 0;
    [NonSerialized] public float 丹药法师伤害 = 0;
    
    
    [NonSerialized] public float 物理伤害;
    [NonSerialized] public float 冰霜伤害;
    [NonSerialized] public float 火焰伤害;
    [NonSerialized] public float 雷电伤害;
    [NonSerialized] public float 黑暗伤害;
    
    [NonSerialized] public float 射手伤害;
    [NonSerialized] public float 战士伤害;
    [NonSerialized] public float 控制伤害;
    [NonSerialized] public float 法师伤害;

    [NonSerialized] public Dictionary<HeroType, 法器属性> 英雄法器属性Dic = new Dictionary<HeroType, 法器属性>();
    //伤害面板
    [NonSerialized] public int 关卡游戏时长 = 0;
    [NonSerialized]public Dictionary<HeroType,英雄伤害item>当前英雄伤害Dic = new Dictionary<HeroType, 英雄伤害item>();
    [NonSerialized]public float 伤害面板刷新间隔 = 0.5f;
    [NonSerialized]public float 当前伤害面板刷新时间 = 0f;

    // 表现层开关：FightScene 不是活跃场景（挂在 UIScene 后台）时为 false，
    // 伤害数字/命中特效/伤害面板等纯表现直接跳过，伤害结算照常进行。
    // 挂机整晚时伤害数字字符串格式化是托管分配碎片化的最大源头，
    // 后台砍掉后返回战斗不再因大块分配卡顿。
    public static bool 表现层激活 = true;
    
    //法则
    [NonSerialized]public int 元始数量;

    
    
    [NonSerialized]public float 免疫护盾间隔时间 = 0;
    [NonSerialized]public int 免疫护盾次数;
    [NonSerialized]public float 每段时间护盾间隔时间 = 0;
    [NonSerialized]public float 城墙护盾值;
    [NonSerialized] public float 当前冰冻间隔 = 0;
    [NonSerialized] public int 涅槃次数;
    [NonSerialized] public float 城墙无敌Time = 0;
    [NonSerialized] public float 每秒回血Time = 0;
    [NonSerialized] public float 无敌间隔Time = 0;
    [NonSerialized] public BigDouble 城墙当前生命值;
    [NonSerialized] public HashSet<MonsterBase>当前怪物Set = new HashSet<MonsterBase>();
    [NonSerialized] public float CreateMonsterTime = 1f;
    [NonSerialized] public float 当前创建普通怪物时间 = 0;
    [NonSerialized] public float 总杀怪增伤 = 0;

    private int NormalMonsterCount = 0;
    public int EliteMonsterCount = 0;
    [NonSerialized]public int KillMonsterCount = 0;
    [NonSerialized] public Dictionary<HeroType, 人物item> 人物items = new Dictionary<HeroType, 人物item>();

    [NonSerialized] public bool 战斗结束 = false;

    [NonSerialized] public Dictionary<int, HashSet<MonsterBase>> Monster分区Dic = new Dictionary<int, HashSet<MonsterBase>>()
    {
        { 1, new HashSet<MonsterBase>() },
        { 2, new HashSet<MonsterBase>() },
        { 3, new HashSet<MonsterBase>() },
        { 4, new HashSet<MonsterBase>() },
        { 5, new HashSet<MonsterBase>() },
        { 6, new HashSet<MonsterBase>() },
        { 7, new HashSet<MonsterBase>() },
    };

    public void 刷新伤害面板()
    {
        // 后台挂机时伤害面板不可见，跳过 List 分配与事件装箱
        if (!表现层激活) return;
        List<伤害item> value = new List<伤害item>();
        BigDouble 总伤害 = 0;
        foreach (var item in 当前英雄伤害Dic)
        {
            总伤害+=item.Value.总伤害;
        }

        if (总伤害 != 0)
        {
            foreach (var item in 当前英雄伤害Dic)
            {
                // 分母是"该英雄自己的总伤害"：辅助英雄或刚开场时它是 0，0/0 要抛除零异常，先判掉
                BigDouble heroDamage = item.Value.总伤害;
                value.Add(new 伤害item(){heroType = item.Key,damage = heroDamage,总比例 = (float)(heroDamage / 总伤害),神通比例 = heroDamage != 0 ? (float)(item.Value.神通伤害 / heroDamage) : 0,技能比例 = heroDamage != 0 ? (float)(item.Value.技能伤害 / heroDamage) : 0});
            }
        }
        else
        {
            foreach (var item in 当前英雄伤害Dic)
            {
                value.Add(new 伤害item(){heroType = item.Key,damage = 0,总比例 = 0,技能比例 = 0,神通比例 = 0});
            }
        }
        
        ObserverModuleManager.S.SendEvent("刷新伤害面板",value);
    }

    /// <summary>
    /// 城墙血量比例（0~1）。当前生命值是 BigDouble，如果先各自转 float 再相除，
    /// 后期数值双双溢出成 Infinity，Infinity/Infinity 会得到 NaN，写进 fillAmount /
    /// RectTransform 后 UI 合批生成 NaN 顶点，打包版在原生层按非法长度申请内存直接闪退。
    /// 这里保持在 BigDouble 域内相除，只在结果上转 float。
    /// </summary>
    public float 城墙血量比例()
    {
        if (缓存城墙最大生命值 <= 0) return 0f;
        float value = (float)(double)(城墙当前生命值 / 缓存城墙最大生命值);
        if (float.IsNaN(value)) return 0f;
        return Mathf.Clamp01(value);
    }

    // 血量/护盾比例统一收敛到 [0,1]：缓存最大生命值为 0 或数值异常时，
    // BigDouble 相除会算出天文数字（实测出现过 6.3e29），写进 RectTransform 后
    // UI 合批按巨大坐标计算会溢出成非法长度，打包版直接闪退
    private double 城墙血量占比()
    {
        if (缓存城墙最大生命值 <= 0) return 1;
        double value = (double)(城墙当前生命值 / 缓存城墙最大生命值);
        if (double.IsNaN(value)) return 1;
        if (value < 0) return 0;
        if (value > 1) return 1;
        return value;
    }

    private float 城墙护盾占比()
    {
        if (缓存城墙最大生命值 <= 0) return 0;
        float value = (float)(城墙护盾值 / 缓存城墙最大生命值);
        if (float.IsNaN(value) || value < 0) return 0;
        return Mathf.Clamp01(value);
    }

    public double Get护盾Left()
    {
        double 血量value = 城墙血量占比();
        float 护盾比例 = 城墙护盾占比();
        if (护盾比例 >= 1)
        {
            return 0;
        }
        else if(血量value+护盾比例<=1)
        {
            return 147.6d * 血量value;
        }
        else
        {
            return 147.6f *(1f-护盾比例);
        }
    }
    
    public double Get护盾Right()
    {
        double 血量value = 城墙血量占比();
        float 护盾比例 = 城墙护盾占比();
        if (护盾比例 >= 1)
        {
            return 0;
        }
        else if(血量value+护盾比例<=1)
        {
            return 147.6f * (1-血量value-护盾比例);
        }
        else
        {
            return 0;
        }
    }

    // 分区残留清理每帧最多一次（原本每个英雄每帧各扫 7 个分区，9 个英雄 = 63 次/帧）
    private int _分区清理帧 = -1;

    public MonsterBase GetAttackMonster()
    {
        if (_分区清理帧 != Time.frameCount)
        {
            _分区清理帧 = Time.frameCount;
            for (int i = 1; i <= 7; i++)
            {
                var set = Monster分区Dic[i];
                // 清理死亡/已销毁残留：死怪若因 Die() 异常未退场，不能让它一直占着全局目标，
                // 否则所有战斗英雄因“目标不在自身攻击范围”集体停攻
                set.RemoveWhere(m => m == null || m.isDead);
            }
        }
        for (int i = 1; i <= 7; i++)
        {
            var set = Monster分区Dic[i];
            // foreach 取首个元素走 HashSet 结构体枚举器，避免 LINQ First() 的装箱分配
            foreach (var m in set)
            {
                return m;
            }
        }

        return null;
    }

    public IEnumerator 后羿连射(HeroType hero,Vector2 shotpos,Vector2 dir,BigDouble damage,float 瑶池冰辅助,float 黑暗辅助,bool 女娲电辅助,bool 瑶池神通,bool 妲己神通,bool 女娲神通)
    {
        float 概率 = 英雄星级属性.后羿连射概率;
        float random = Random.Range(0, 100);
        if (random > 概率)
        {
            后羿基础射击(hero,shotpos,dir,damage,瑶池冰辅助,黑暗辅助,女娲电辅助,瑶池神通,妲己神通,女娲神通);
        }
        else
        {
            后羿基础射击(hero,shotpos,dir,damage,瑶池冰辅助,黑暗辅助,女娲电辅助,瑶池神通,妲己神通,女娲神通);
            yield return new WaitForSeconds(0.1f);
            后羿基础射击(hero,shotpos,dir,damage,瑶池冰辅助,黑暗辅助,女娲电辅助,瑶池神通,妲己神通,女娲神通);
        }
    }

    public void 后羿神通(Vector2 shotpos, Vector2 dir, BigDouble damage, float 瑶池冰辅助, float 黑暗辅助, bool 女娲电辅助, bool 瑶池神通,
        bool 妲己神通,bool 女娲神通)
    {
        ObserverModuleManager.S.SendEvent("播放人物音效",战斗音效Type.后羿);
        Shot普通魔法弹(攻击特效Type.物理箭, shotpos, GetDirectionOffset(dir, -10, true), damage, 15,瑶池冰辅助,黑暗辅助,100,女娲电辅助,HeroType.后羿,瑶池神通,妲己神通,女娲神通,true);
        Shot普通魔法弹(攻击特效Type.物理箭, shotpos, GetDirectionOffset(dir, -8, true), damage, 15,瑶池冰辅助,黑暗辅助,100,女娲电辅助,HeroType.后羿,瑶池神通,妲己神通,女娲神通,true);
        Shot普通魔法弹(攻击特效Type.物理箭, shotpos, GetDirectionOffset(dir, -6, true), damage, 15,瑶池冰辅助,黑暗辅助,100,女娲电辅助,HeroType.后羿,瑶池神通,妲己神通,女娲神通,true);
        Shot普通魔法弹(攻击特效Type.物理箭, shotpos, GetDirectionOffset(dir, -4, true), damage, 15,瑶池冰辅助,黑暗辅助,100,女娲电辅助,HeroType.后羿,瑶池神通,妲己神通,女娲神通,true);
        Shot普通魔法弹(攻击特效Type.物理箭, shotpos, GetDirectionOffset(dir, -2, true), damage, 15,瑶池冰辅助,黑暗辅助,100,女娲电辅助,HeroType.后羿,瑶池神通,妲己神通,女娲神通,true);
        Shot普通魔法弹(攻击特效Type.物理箭, shotpos, GetDirectionOffset(dir, 10, true), damage, 15,瑶池冰辅助,黑暗辅助,100,女娲电辅助,HeroType.后羿,瑶池神通,妲己神通,女娲神通,true);
        Shot普通魔法弹(攻击特效Type.物理箭, shotpos, GetDirectionOffset(dir, 8, true), damage, 15,瑶池冰辅助,黑暗辅助,100,女娲电辅助,HeroType.后羿,瑶池神通,妲己神通,女娲神通,true);
        Shot普通魔法弹(攻击特效Type.物理箭, shotpos, GetDirectionOffset(dir, 6, true), damage, 15,瑶池冰辅助,黑暗辅助,100,女娲电辅助,HeroType.后羿,瑶池神通,妲己神通,女娲神通,true);
        Shot普通魔法弹(攻击特效Type.物理箭, shotpos, GetDirectionOffset(dir, 4, true), damage, 15,瑶池冰辅助,黑暗辅助,100,女娲电辅助,HeroType.后羿,瑶池神通,妲己神通,女娲神通,true);
        Shot普通魔法弹(攻击特效Type.物理箭, shotpos, GetDirectionOffset(dir, 2, false), damage, 15,瑶池冰辅助,黑暗辅助,100,女娲电辅助,HeroType.后羿,瑶池神通,妲己神通,女娲神通,true);
        Shot普通魔法弹(攻击特效Type.物理箭, shotpos, dir, damage, 15,瑶池冰辅助,黑暗辅助,100,女娲电辅助,HeroType.后羿, 瑶池神通,妲己神通,女娲神通,true);
    }
    public void 后羿基础射击(HeroType hero,Vector2 shotpos,Vector2 dir,BigDouble damage,float 瑶池冰辅助,float 黑暗辅助,bool 女娲电辅助,bool 瑶池神通,bool 妲己神通,bool 女娲神通)
    {
        ObserverModuleManager.S.SendEvent("播放人物音效",战斗音效Type.后羿);

        if (英雄星级属性.后羿攻击数量 == 2)
        {
            Shot普通魔法弹(攻击特效Type.物理箭,shotpos,GetDirectionOffset(dir,3,true),damage,10,瑶池冰辅助,黑暗辅助,后羿穿透数量,女娲电辅助,HeroType.后羿,瑶池神通,妲己神通,女娲神通,false);
            Shot普通魔法弹(攻击特效Type.物理箭,shotpos,GetDirectionOffset(dir,3,false),damage,10,瑶池冰辅助,黑暗辅助,后羿穿透数量,女娲电辅助,HeroType.后羿,瑶池神通,妲己神通,女娲神通,false);
        }

        if (英雄星级属性.后羿攻击数量 == 3)
        {
            Shot普通魔法弹(攻击特效Type.物理箭, shotpos, GetDirectionOffset(dir, 3, true), damage, 10,瑶池冰辅助,黑暗辅助,后羿穿透数量,女娲电辅助,HeroType.后羿,瑶池神通,妲己神通,女娲神通,false);
            Shot普通魔法弹(攻击特效Type.物理箭, shotpos, GetDirectionOffset(dir, 3, false), damage, 10,瑶池冰辅助,黑暗辅助,后羿穿透数量,女娲电辅助,HeroType.后羿,瑶池神通,妲己神通,女娲神通,false);
            Shot普通魔法弹(攻击特效Type.物理箭, shotpos, dir, damage, 10,瑶池冰辅助,黑暗辅助,后羿穿透数量,女娲电辅助,HeroType.后羿, 瑶池神通,妲己神通,女娲神通,false);
        }
                
        if (英雄星级属性.后羿攻击数量 == 4)
        {
            Shot普通魔法弹(攻击特效Type.物理箭,shotpos,GetDirectionOffset(dir,4,true),damage,10,瑶池冰辅助,黑暗辅助,后羿穿透数量,女娲电辅助,HeroType.后羿,瑶池神通,妲己神通,女娲神通,false);
            Shot普通魔法弹(攻击特效Type.物理箭,shotpos,GetDirectionOffset(dir,4,false),damage,10,瑶池冰辅助,黑暗辅助,后羿穿透数量,女娲电辅助,HeroType.后羿,瑶池神通,妲己神通,女娲神通,false);
            Shot普通魔法弹(攻击特效Type.物理箭,shotpos,GetDirectionOffset(dir,2,true),damage,10,瑶池冰辅助,黑暗辅助,后羿穿透数量,女娲电辅助,HeroType.后羿,瑶池神通,妲己神通,女娲神通,false);
            Shot普通魔法弹(攻击特效Type.物理箭,shotpos,GetDirectionOffset(dir,2,false),damage,10,瑶池冰辅助,黑暗辅助,后羿穿透数量,女娲电辅助,HeroType.后羿,瑶池神通,妲己神通,女娲神通,false);
        }
    }

    public void 人物神通(HeroType hero, Vector2 shotpos, Vector2 dir, Vector2 targetPos, float 瑶池冰辅助, float 黑暗辅助,
        float 女娲电辅助,float 瑶池神通,float 妲己神通, float 女娲神通,int count = 0)
    {
        BigDouble damage = HeroConfig.英雄神通配置Dic[hero].damage/100f * 属性config.总属性.总攻击力;
        switch (hero)
        {
            case HeroType.丹童:
                Shot普通魔法弹(攻击特效Type.丹童神通,shotpos,dir,damage,13,瑶池冰辅助,黑暗辅助,100,女娲电辅助>0,HeroType.丹童,瑶池神通>0,妲己神通>0,女娲神通>0,true);
                break;
            case HeroType.太白金星:
                Shot普通魔法弹(攻击特效Type.太白金星神通, shotpos, GetDirectionOffset(dir, 3, true), damage,
                    10, 瑶池冰辅助, 黑暗辅助, 100,女娲电辅助>0,HeroType.太白金星,瑶池神通>0,妲己神通>0,女娲神通>0,true);
                Shot普通魔法弹(攻击特效Type.太白金星神通, shotpos, GetDirectionOffset(dir, 3, false), damage,
                    10, 瑶池冰辅助, 黑暗辅助, 100,女娲电辅助>0,HeroType.太白金星,瑶池神通>0,妲己神通>0,女娲神通>0,true);
                Shot普通魔法弹(攻击特效Type.太白金星神通, shotpos, dir, damage, 10, 瑶池冰辅助,
                    黑暗辅助, 100,女娲电辅助>0,HeroType.太白金星,瑶池神通>0,妲己神通>0,女娲神通>0,true);               
                break;
            case HeroType.土地:
                一次伤害技能(攻击特效Type.土地神通, targetPos,瑶池冰辅助>0,黑暗辅助>0,女娲电辅助>0,瑶池神通>0,妲己神通>0,女娲神通>0);           
                break;
            case HeroType.广目天王:
                一次伤害技能(攻击特效Type.广木天王神通, targetPos,瑶池冰辅助>0,黑暗辅助>0,女娲电辅助>0,瑶池神通>0,妲己神通>0,女娲神通>0);           
                break;
            case HeroType.常羲:
                一次伤害技能(攻击特效Type.常曦神通, targetPos,瑶池冰辅助>0,黑暗辅助>0,女娲电辅助>0,瑶池神通>0,妲己神通>0,女娲神通>0);           
                break;
            case HeroType.河伯:
                一次伤害技能(攻击特效Type.河伯神通, targetPos,瑶池冰辅助>0,黑暗辅助>0,女娲电辅助>0,瑶池神通>0,妲己神通>0,女娲神通>0);           
                break;
            case HeroType.嫦娥:
                一次伤害技能(攻击特效Type.嫦娥神通, targetPos,瑶池冰辅助>0,黑暗辅助>0,女娲电辅助>0,瑶池神通>0,妲己神通>0,女娲神通>0);           
                break;
            case HeroType.多闻天王:
                一次伤害技能(攻击特效Type.多闻天王神通, targetPos,瑶池冰辅助>0,黑暗辅助>0,女娲电辅助>0,瑶池神通>0,妲己神通>0,女娲神通>0);           
                break;
            case HeroType.盘古:
                一次伤害技能(攻击特效Type.盘古神通, targetPos,瑶池冰辅助>0,黑暗辅助>0,女娲电辅助>0,瑶池神通>0,妲己神通>0,女娲神通>0);           
                break;
            case HeroType.鸿钧:
                一次伤害技能(攻击特效Type.鸿钧神通, targetPos,瑶池冰辅助>0,黑暗辅助>0,女娲电辅助>0,瑶池神通>0,妲己神通>0,女娲神通>0);           
                break;
            case HeroType.龟丞相:
                一次伤害技能(攻击特效Type.龟丞相神通, targetPos,瑶池冰辅助>0,黑暗辅助>0,女娲电辅助>0,瑶池神通>0,妲己神通>0,女娲神通>0);           
                break;
            case HeroType.孙悟空:
                一次伤害技能(攻击特效Type.孙悟空神通, targetPos,瑶池冰辅助>0,黑暗辅助>0,女娲电辅助>0,瑶池神通>0,妲己神通>0,女娲神通>0);           
                break;
        }
    }

    public float 射手攻击速度 = 15;
    public void 人物攻击(HeroType hero,Vector2 shotpos,Vector2 dir,Vector2 targetPos,float 瑶池冰辅助,float 黑暗辅助,float 女娲电辅助,float 瑶池神通,float 妲己神通time,float 女娲神通time)
    {
        BigDouble damage = 英雄星级属性.Get英雄攻击数值(hero)/100f * 属性config.总属性.总攻击力;
        switch (hero)
        {
            case HeroType.丹童:
                ObserverModuleManager.S.SendEvent("播放人物音效",战斗音效Type.丹童);
                switch (丹童分裂数量)
                {
                    case 0:
                        Shot普通魔法弹(攻击特效Type.普通火魔法弹,shotpos,GetDirectionOffset(dir,0,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,丹童穿透数量,女娲电辅助>0,HeroType.丹童,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        break;
                    case 1:
                        Shot普通魔法弹(攻击特效Type.普通火魔法弹,shotpos,GetDirectionOffset(dir,2,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,丹童穿透数量,女娲电辅助>0,HeroType.丹童,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.普通火魔法弹,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,丹童穿透数量,女娲电辅助>0,HeroType.丹童,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        break;
                    case 2:
                        Shot普通魔法弹(攻击特效Type.普通火魔法弹,shotpos,GetDirectionOffset(dir,0,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,丹童穿透数量,女娲电辅助>0,HeroType.丹童,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.普通火魔法弹,shotpos,GetDirectionOffset(dir,2,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,丹童穿透数量,女娲电辅助>0,HeroType.丹童,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.普通火魔法弹,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,丹童穿透数量,女娲电辅助>0,HeroType.丹童,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        break;
                    case 3:
                        Shot普通魔法弹(攻击特效Type.普通火魔法弹,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,丹童穿透数量,女娲电辅助>0,HeroType.丹童,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.普通火魔法弹,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,丹童穿透数量,女娲电辅助>0,HeroType.丹童,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.普通火魔法弹,shotpos,GetDirectionOffset(dir,4,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,丹童穿透数量,女娲电辅助>0,HeroType.丹童,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.普通火魔法弹,shotpos,GetDirectionOffset(dir,4,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,丹童穿透数量,女娲电辅助>0,HeroType.丹童,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        break;
                    case 4:
                        Shot普通魔法弹(攻击特效Type.普通火魔法弹,shotpos,GetDirectionOffset(dir,0,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,丹童穿透数量,女娲电辅助>0,HeroType.丹童,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.普通火魔法弹,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,丹童穿透数量,女娲电辅助>0,HeroType.丹童,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.普通火魔法弹,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,丹童穿透数量,女娲电辅助>0,HeroType.丹童,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.普通火魔法弹,shotpos,GetDirectionOffset(dir,4,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,丹童穿透数量,女娲电辅助>0,HeroType.丹童,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.普通火魔法弹,shotpos,GetDirectionOffset(dir,4,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,丹童穿透数量,女娲电辅助>0,HeroType.丹童,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        break;
                    case 5:
                        Shot普通魔法弹(攻击特效Type.普通火魔法弹,shotpos,GetDirectionOffset(dir,6,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,丹童穿透数量,女娲电辅助>0,HeroType.丹童,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.普通火魔法弹,shotpos,GetDirectionOffset(dir,6,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,丹童穿透数量,女娲电辅助>0,HeroType.丹童,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.普通火魔法弹,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,丹童穿透数量,女娲电辅助>0,HeroType.丹童,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.普通火魔法弹,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,丹童穿透数量,女娲电辅助>0,HeroType.丹童,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.普通火魔法弹,shotpos,GetDirectionOffset(dir,4,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,丹童穿透数量,女娲电辅助>0,HeroType.丹童,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.普通火魔法弹,shotpos,GetDirectionOffset(dir,4,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,丹童穿透数量,女娲电辅助>0,HeroType.丹童,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        break;
                }                
                break;
            case HeroType.土地:
                ObserverModuleManager.S.SendEvent("播放人物音效",战斗音效Type.土地);
                Shot普通魔法弹(攻击特效Type.黑暗魔法弹,shotpos,dir,damage,射手攻击速度,瑶池冰辅助,黑暗辅助,0,女娲电辅助>0,HeroType.土地,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                break;
            case HeroType.河伯:
                一次伤害技能(攻击特效Type.冰刺, targetPos,瑶池冰辅助>0,黑暗辅助>0,女娲电辅助>0,瑶池神通>0,妲己神通time>0,女娲神通time>0);           
                break;
            case HeroType.瑶池仙女:
                ObserverModuleManager.S.SendEvent("播放人物音效",战斗音效Type.瑶池);
                瑶池冰辅助技能();
                break;
            case HeroType.石敢当:
                ObserverModuleManager.S.SendEvent("播放人物音效",战斗音效Type.石敢当);
                石敢当技能(dir,shotpos,瑶池冰辅助>0,黑暗辅助>0,女娲电辅助>0,瑶池神通>0,妲己神通time>0,女娲神通time>0);
                break;
            case HeroType.玄女:
                一次伤害技能(攻击特效Type.玄女技能, targetPos,瑶池冰辅助>0,黑暗辅助>0,女娲电辅助>0,瑶池神通>0,妲己神通time>0,女娲神通time>0);           
                break;
            case HeroType.龟丞相:
                一次伤害技能(攻击特效Type.龟丞相技能, targetPos,瑶池冰辅助>0,黑暗辅助>0,女娲电辅助>0,瑶池神通>0,妲己神通time>0,女娲神通time>0);           
                break;
            case HeroType.太白金星:
                ObserverModuleManager.S.SendEvent("播放人物音效",战斗音效Type.太白金星);
                switch (太白金星分裂数量)
                {
                    case 0:
                        Shot普通魔法弹(攻击特效Type.电魔法弹,shotpos,GetDirectionOffset(dir,0,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,太白金星穿透数量,女娲电辅助>0,HeroType.太白金星,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        break;
                    case 1:
                        Shot普通魔法弹(攻击特效Type.电魔法弹,shotpos,GetDirectionOffset(dir,2,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,太白金星穿透数量,女娲电辅助>0,HeroType.太白金星,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.电魔法弹,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,太白金星穿透数量,女娲电辅助>0,HeroType.太白金星,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        break;
                    case 2:
                        Shot普通魔法弹(攻击特效Type.电魔法弹,shotpos,GetDirectionOffset(dir,0,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,太白金星穿透数量,女娲电辅助>0,HeroType.太白金星,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.电魔法弹,shotpos,GetDirectionOffset(dir,2,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,太白金星穿透数量,女娲电辅助>0,HeroType.太白金星,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.电魔法弹,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,太白金星穿透数量,女娲电辅助>0,HeroType.太白金星,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        break;
                    case 3:
                        Shot普通魔法弹(攻击特效Type.电魔法弹,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,太白金星穿透数量,女娲电辅助>0,HeroType.太白金星,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.电魔法弹,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,太白金星穿透数量,女娲电辅助>0,HeroType.太白金星,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.电魔法弹,shotpos,GetDirectionOffset(dir,4,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,太白金星穿透数量,女娲电辅助>0,HeroType.太白金星,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.电魔法弹,shotpos,GetDirectionOffset(dir,4,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,太白金星穿透数量,女娲电辅助>0,HeroType.太白金星,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        break;
                    case 4:
                        Shot普通魔法弹(攻击特效Type.电魔法弹,shotpos,GetDirectionOffset(dir,0,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,太白金星穿透数量,女娲电辅助>0,HeroType.太白金星,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.电魔法弹,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,太白金星穿透数量,女娲电辅助>0,HeroType.太白金星,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.电魔法弹,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,太白金星穿透数量,女娲电辅助>0,HeroType.太白金星,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.电魔法弹,shotpos,GetDirectionOffset(dir,4,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,太白金星穿透数量,女娲电辅助>0,HeroType.太白金星,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.电魔法弹,shotpos,GetDirectionOffset(dir,4,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,太白金星穿透数量,女娲电辅助>0,HeroType.太白金星,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        break;
                    case 5:
                        Shot普通魔法弹(攻击特效Type.电魔法弹,shotpos,GetDirectionOffset(dir,6,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,太白金星穿透数量,女娲电辅助>0,HeroType.太白金星,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.电魔法弹,shotpos,GetDirectionOffset(dir,6,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,太白金星穿透数量,女娲电辅助>0,HeroType.太白金星,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.电魔法弹,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,太白金星穿透数量,女娲电辅助>0,HeroType.太白金星,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.电魔法弹,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,太白金星穿透数量,女娲电辅助>0,HeroType.太白金星,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.电魔法弹,shotpos,GetDirectionOffset(dir,4,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,太白金星穿透数量,女娲电辅助>0,HeroType.太白金星,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.电魔法弹,shotpos,GetDirectionOffset(dir,4,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,太白金星穿透数量,女娲电辅助>0,HeroType.太白金星,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        break;
                }
                break;
            case HeroType.多闻天王:
                ObserverModuleManager.S.SendEvent("播放人物音效",战斗音效Type.多闻天王);
                switch (多闻天王分裂数量)
                {
                    case 0:
                        Shot普通魔法弹(攻击特效Type.黑暗花魔法弹,shotpos,GetDirectionOffset(dir,0,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,多闻天王穿透数量,女娲电辅助>0,HeroType.多闻天王,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        break;
                    case 1:
                        Shot普通魔法弹(攻击特效Type.黑暗花魔法弹,shotpos,GetDirectionOffset(dir,2,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,多闻天王穿透数量,女娲电辅助>0,HeroType.多闻天王,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.黑暗花魔法弹,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,多闻天王穿透数量,女娲电辅助>0,HeroType.多闻天王,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        break;
                    case 2:
                        Shot普通魔法弹(攻击特效Type.黑暗花魔法弹,shotpos,GetDirectionOffset(dir,0,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,多闻天王穿透数量,女娲电辅助>0,HeroType.多闻天王,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.黑暗花魔法弹,shotpos,GetDirectionOffset(dir,2,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,多闻天王穿透数量,女娲电辅助>0,HeroType.多闻天王,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.黑暗花魔法弹,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,多闻天王穿透数量,女娲电辅助>0,HeroType.多闻天王,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        break;
                    case 3:
                        Shot普通魔法弹(攻击特效Type.黑暗花魔法弹,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,多闻天王穿透数量,女娲电辅助>0,HeroType.多闻天王,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.黑暗花魔法弹,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,多闻天王穿透数量,女娲电辅助>0,HeroType.多闻天王,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.黑暗花魔法弹,shotpos,GetDirectionOffset(dir,4,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,多闻天王穿透数量,女娲电辅助>0,HeroType.多闻天王,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.黑暗花魔法弹,shotpos,GetDirectionOffset(dir,4,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,多闻天王穿透数量,女娲电辅助>0,HeroType.多闻天王,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        break;
                    case 4:
                        Shot普通魔法弹(攻击特效Type.黑暗花魔法弹,shotpos,GetDirectionOffset(dir,0,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,多闻天王穿透数量,女娲电辅助>0,HeroType.多闻天王,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.黑暗花魔法弹,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,多闻天王穿透数量,女娲电辅助>0,HeroType.多闻天王,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.黑暗花魔法弹,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,多闻天王穿透数量,女娲电辅助>0,HeroType.多闻天王,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.黑暗花魔法弹,shotpos,GetDirectionOffset(dir,4,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,多闻天王穿透数量,女娲电辅助>0,HeroType.多闻天王,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.黑暗花魔法弹,shotpos,GetDirectionOffset(dir,4,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,多闻天王穿透数量,女娲电辅助>0,HeroType.多闻天王,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        break;
                    case 5:
                        Shot普通魔法弹(攻击特效Type.黑暗花魔法弹,shotpos,GetDirectionOffset(dir,6,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,多闻天王穿透数量,女娲电辅助>0,HeroType.多闻天王,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.黑暗花魔法弹,shotpos,GetDirectionOffset(dir,6,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,多闻天王穿透数量,女娲电辅助>0,HeroType.多闻天王,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.黑暗花魔法弹,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,多闻天王穿透数量,女娲电辅助>0,HeroType.多闻天王,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.黑暗花魔法弹,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,多闻天王穿透数量,女娲电辅助>0,HeroType.多闻天王,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.黑暗花魔法弹,shotpos,GetDirectionOffset(dir,4,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,多闻天王穿透数量,女娲电辅助>0,HeroType.多闻天王,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.黑暗花魔法弹,shotpos,GetDirectionOffset(dir,4,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,多闻天王穿透数量,女娲电辅助>0,HeroType.多闻天王,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        break;
                }
                break;
            case HeroType.雷震子:
                一次伤害技能(攻击特效Type.落雷, targetPos,瑶池冰辅助>0,黑暗辅助>0,女娲电辅助>0,瑶池神通>0,妲己神通time>0,女娲神通time>0);           
                break;
            case HeroType.月老:
                ObserverModuleManager.S.SendEvent("播放人物音效",战斗音效Type.月老);
                switch (月老分裂数量)
                {
                    case 0:
                        Shot普通魔法弹(攻击特效Type.火虎魔法弹,shotpos,GetDirectionOffset(dir,0,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,月老穿透数量,女娲电辅助>0,HeroType.月老,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        break;
                    case 1:
                        Shot普通魔法弹(攻击特效Type.火虎魔法弹,shotpos,GetDirectionOffset(dir,2,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,月老穿透数量,女娲电辅助>0,HeroType.月老,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.火虎魔法弹,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,月老穿透数量,女娲电辅助>0,HeroType.月老,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        break;
                    case 2:
                        Shot普通魔法弹(攻击特效Type.火虎魔法弹,shotpos,GetDirectionOffset(dir,0,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,月老穿透数量,女娲电辅助>0,HeroType.月老,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.火虎魔法弹,shotpos,GetDirectionOffset(dir,2,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,月老穿透数量,女娲电辅助>0,HeroType.月老,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.火虎魔法弹,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,月老穿透数量,女娲电辅助>0,HeroType.月老,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        break;
                    case 3:
                        Shot普通魔法弹(攻击特效Type.火虎魔法弹,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,月老穿透数量,女娲电辅助>0,HeroType.月老,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.火虎魔法弹,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,月老穿透数量,女娲电辅助>0,HeroType.月老,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.火虎魔法弹,shotpos,GetDirectionOffset(dir,4,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,月老穿透数量,女娲电辅助>0,HeroType.月老,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.火虎魔法弹,shotpos,GetDirectionOffset(dir,4,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,月老穿透数量,女娲电辅助>0,HeroType.月老,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        break;
                    case 4:
                        Shot普通魔法弹(攻击特效Type.火虎魔法弹,shotpos,GetDirectionOffset(dir,0,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,月老穿透数量,女娲电辅助>0,HeroType.月老,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.火虎魔法弹,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,月老穿透数量,女娲电辅助>0,HeroType.月老,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.火虎魔法弹,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,月老穿透数量,女娲电辅助>0,HeroType.月老,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.火虎魔法弹,shotpos,GetDirectionOffset(dir,4,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,月老穿透数量,女娲电辅助>0,HeroType.月老,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.火虎魔法弹,shotpos,GetDirectionOffset(dir,4,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,月老穿透数量,女娲电辅助>0,HeroType.月老,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        break;
                    case 5:
                        Shot普通魔法弹(攻击特效Type.火虎魔法弹,shotpos,GetDirectionOffset(dir,6,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,月老穿透数量,女娲电辅助>0,HeroType.月老,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.火虎魔法弹,shotpos,GetDirectionOffset(dir,6,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,月老穿透数量,女娲电辅助>0,HeroType.月老,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.火虎魔法弹,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,月老穿透数量,女娲电辅助>0,HeroType.月老,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.火虎魔法弹,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,月老穿透数量,女娲电辅助>0,HeroType.月老,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.火虎魔法弹,shotpos,GetDirectionOffset(dir,4,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,月老穿透数量,女娲电辅助>0,HeroType.月老,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.火虎魔法弹,shotpos,GetDirectionOffset(dir,4,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,月老穿透数量,女娲电辅助>0,HeroType.月老,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        break;
                }
                break;
            case HeroType.嫦娥:
                一次伤害技能(攻击特效Type.嫦娥技能, targetPos,瑶池冰辅助>0,黑暗辅助>0,女娲电辅助>0,瑶池神通>0,妲己神通time>0,女娲神通time>0);           
                break;
            case HeroType.杨戬:
                ObserverModuleManager.S.SendEvent("播放人物音效",战斗音效Type.杨戬);

               switch (杨戬分裂数量)
                {
                    case 0:
                        Shot普通魔法弹(攻击特效Type.电龙魔法弹,shotpos,GetDirectionOffset(dir,0,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,杨戬穿透数量,女娲电辅助>0,HeroType.杨戬,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        break;
                    case 1:
                        Shot普通魔法弹(攻击特效Type.电龙魔法弹,shotpos,GetDirectionOffset(dir,2,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,杨戬穿透数量,女娲电辅助>0,HeroType.杨戬,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.电龙魔法弹,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,杨戬穿透数量,女娲电辅助>0,HeroType.杨戬,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        break;
                    case 2:
                        Shot普通魔法弹(攻击特效Type.电龙魔法弹,shotpos,GetDirectionOffset(dir,0,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,杨戬穿透数量,女娲电辅助>0,HeroType.杨戬,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.电龙魔法弹,shotpos,GetDirectionOffset(dir,2,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,杨戬穿透数量,女娲电辅助>0,HeroType.杨戬,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.电龙魔法弹,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,杨戬穿透数量,女娲电辅助>0,HeroType.杨戬,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        break;
                    case 3:
                        Shot普通魔法弹(攻击特效Type.电龙魔法弹,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,杨戬穿透数量,女娲电辅助>0,HeroType.杨戬,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.电龙魔法弹,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,杨戬穿透数量,女娲电辅助>0,HeroType.杨戬,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.电龙魔法弹,shotpos,GetDirectionOffset(dir,4,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,杨戬穿透数量,女娲电辅助>0,HeroType.杨戬,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.电龙魔法弹,shotpos,GetDirectionOffset(dir,4,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,杨戬穿透数量,女娲电辅助>0,HeroType.杨戬,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        break;
                    case 4:
                        Shot普通魔法弹(攻击特效Type.电龙魔法弹,shotpos,GetDirectionOffset(dir,0,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,杨戬穿透数量,女娲电辅助>0,HeroType.杨戬,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.电龙魔法弹,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,杨戬穿透数量,女娲电辅助>0,HeroType.杨戬,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.电龙魔法弹,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,杨戬穿透数量,女娲电辅助>0,HeroType.杨戬,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.电龙魔法弹,shotpos,GetDirectionOffset(dir,4,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,杨戬穿透数量,女娲电辅助>0,HeroType.杨戬,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.电龙魔法弹,shotpos,GetDirectionOffset(dir,4,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,杨戬穿透数量,女娲电辅助>0,HeroType.杨戬,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        break;
                    case 5:
                        Shot普通魔法弹(攻击特效Type.电龙魔法弹,shotpos,GetDirectionOffset(dir,6,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,杨戬穿透数量,女娲电辅助>0,HeroType.杨戬,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.电龙魔法弹,shotpos,GetDirectionOffset(dir,6,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,杨戬穿透数量,女娲电辅助>0,HeroType.杨戬,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.电龙魔法弹,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,杨戬穿透数量,女娲电辅助>0,HeroType.杨戬,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.电龙魔法弹,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,杨戬穿透数量,女娲电辅助>0,HeroType.杨戬,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.电龙魔法弹,shotpos,GetDirectionOffset(dir,4,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,杨戬穿透数量,女娲电辅助>0,HeroType.杨戬,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.电龙魔法弹,shotpos,GetDirectionOffset(dir,4,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,杨戬穿透数量,女娲电辅助>0,HeroType.杨戬,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        break;
                }
                break;
            case HeroType.妲己:
                ObserverModuleManager.S.SendEvent("播放人物音效",战斗音效Type.瑶池);

                妲己黑暗辅助技能();
                break;
            case HeroType.碧霄:
                一次伤害技能(攻击特效Type.冰龙, targetPos,瑶池冰辅助>0,黑暗辅助>0,女娲电辅助>0,瑶池神通>0,妲己神通time>0,女娲神通time>0);
                break;
            case HeroType.琼霄:
                一次伤害技能(攻击特效Type.黑暗符, targetPos,瑶池冰辅助>0,黑暗辅助>0,女娲电辅助>0,瑶池神通>0,妲己神通time>0,女娲神通time>0);           
                break;
            case HeroType.后羿:
                ObserverModuleManager.S.SendEvent("播放人物音效",战斗音效Type.后羿);
                switch (后羿分裂数量)
                {
                    case 0:
                        Shot普通魔法弹(攻击特效Type.物理箭,shotpos,GetDirectionOffset(dir,2,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,后羿穿透数量,女娲电辅助>0,HeroType.后羿,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.物理箭,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,后羿穿透数量,女娲电辅助>0,HeroType.后羿,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        break;
                    case 1:
                        Shot普通魔法弹(攻击特效Type.物理箭,shotpos,GetDirectionOffset(dir,0,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,后羿穿透数量,女娲电辅助>0,HeroType.后羿,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.物理箭,shotpos,GetDirectionOffset(dir,2,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,后羿穿透数量,女娲电辅助>0,HeroType.后羿,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.物理箭,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,后羿穿透数量,女娲电辅助>0,HeroType.后羿,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        break;
                    case 2:
                        Shot普通魔法弹(攻击特效Type.物理箭,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,后羿穿透数量,女娲电辅助>0,HeroType.后羿,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.物理箭,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,后羿穿透数量,女娲电辅助>0,HeroType.后羿,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.物理箭,shotpos,GetDirectionOffset(dir,4,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,后羿穿透数量,女娲电辅助>0,HeroType.后羿,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.物理箭,shotpos,GetDirectionOffset(dir,4,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,后羿穿透数量,女娲电辅助>0,HeroType.后羿,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        break;
                    case 3:
                        Shot普通魔法弹(攻击特效Type.物理箭,shotpos,GetDirectionOffset(dir,0,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,后羿穿透数量,女娲电辅助>0,HeroType.后羿,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.物理箭,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,后羿穿透数量,女娲电辅助>0,HeroType.后羿,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.物理箭,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,后羿穿透数量,女娲电辅助>0,HeroType.后羿,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.物理箭,shotpos,GetDirectionOffset(dir,4,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,后羿穿透数量,女娲电辅助>0,HeroType.后羿,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.物理箭,shotpos,GetDirectionOffset(dir,4,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,后羿穿透数量,女娲电辅助>0,HeroType.后羿,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        break;
                    case 4:
                        Shot普通魔法弹(攻击特效Type.物理箭,shotpos,GetDirectionOffset(dir,6,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,后羿穿透数量,女娲电辅助>0,HeroType.后羿,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.物理箭,shotpos,GetDirectionOffset(dir,6,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,后羿穿透数量,女娲电辅助>0,HeroType.后羿,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.物理箭,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,后羿穿透数量,女娲电辅助>0,HeroType.后羿,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.物理箭,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,后羿穿透数量,女娲电辅助>0,HeroType.后羿,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.物理箭,shotpos,GetDirectionOffset(dir,4,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,后羿穿透数量,女娲电辅助>0,HeroType.后羿,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.物理箭,shotpos,GetDirectionOffset(dir,4,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,后羿穿透数量,女娲电辅助>0,HeroType.后羿,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        break;
                    case 5:
                        Shot普通魔法弹(攻击特效Type.物理箭,shotpos,GetDirectionOffset(dir,6,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,后羿穿透数量,女娲电辅助>0,HeroType.后羿,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.物理箭,shotpos,GetDirectionOffset(dir,6,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,后羿穿透数量,女娲电辅助>0,HeroType.后羿,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.物理箭,shotpos,GetDirectionOffset(dir,0,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,后羿穿透数量,女娲电辅助>0,HeroType.后羿,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.物理箭,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,后羿穿透数量,女娲电辅助>0,HeroType.后羿,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.物理箭,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,后羿穿透数量,女娲电辅助>0,HeroType.后羿,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.物理箭,shotpos,GetDirectionOffset(dir,4,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,后羿穿透数量,女娲电辅助>0,HeroType.后羿,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.物理箭,shotpos,GetDirectionOffset(dir,4,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,后羿穿透数量,女娲电辅助>0,HeroType.后羿,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        break;
                }
                //StartCoroutine(后羿连射(hero, shotpos, dir, damage, 瑶池冰辅助, 黑暗辅助,女娲电辅助>0,瑶池神通>0,妲己神通time>0,女娲神通time>0));
                break;
            case HeroType.常羲:
                一次伤害技能(攻击特效Type.冰符, targetPos,瑶池冰辅助>0,黑暗辅助>0,女娲电辅助>0,瑶池神通>0,妲己神通time>0,女娲神通time>0);           
                break;
            case HeroType.羲和:
                一次伤害技能(攻击特效Type.火符, targetPos,瑶池冰辅助>0,黑暗辅助>0,女娲电辅助>0,瑶池神通>0,妲己神通time>0,女娲神通time>0);           
                break;
            case HeroType.云霄:
                ObserverModuleManager.S.SendEvent("播放人物音效",战斗音效Type.云霄);
                switch (云霄分裂数量)
                {
                    case 0:
                        Shot普通魔法弹(攻击特效Type.冰剑气,shotpos,dir,damage,射手攻击速度,瑶池冰辅助,黑暗辅助,100,女娲电辅助>0,HeroType.云霄,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        break;
                    case 1:
                        Shot普通魔法弹(攻击特效Type.冰剑气,shotpos,GetDirectionOffset(dir,2,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,100,女娲电辅助>0,HeroType.云霄,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.冰剑气,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,100,女娲电辅助>0,HeroType.云霄,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        break;
                    case 2:
                        Shot普通魔法弹(攻击特效Type.冰剑气,shotpos,GetDirectionOffset(dir,0,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,100,女娲电辅助>0,HeroType.云霄,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.冰剑气,shotpos,GetDirectionOffset(dir,2,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,100,女娲电辅助>0,HeroType.云霄,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.冰剑气,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,100,女娲电辅助>0,HeroType.云霄,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        break;
                    case 3:
                        Shot普通魔法弹(攻击特效Type.冰剑气,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,100,女娲电辅助>0,HeroType.云霄,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.冰剑气,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,100,女娲电辅助>0,HeroType.云霄,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.冰剑气,shotpos,GetDirectionOffset(dir,4,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,100,女娲电辅助>0,HeroType.云霄,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        Shot普通魔法弹(攻击特效Type.冰剑气,shotpos,GetDirectionOffset(dir,4,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,100,女娲电辅助>0,HeroType.云霄,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                        break;
                }
                break;
            case HeroType.女娲:
                ObserverModuleManager.S.SendEvent("播放人物音效",战斗音效Type.女娲);
                女娲电辅助技能();
                break;
            case HeroType.老子:
                ObserverModuleManager.S.SendEvent("播放人物音效",战斗音效Type.老子);
                循环伤害技能(攻击特效Type.冰旋风,shotpos,dir,damage,HeroConfig.HeroZhiYeDic[hero].yuanSuType,1.5f,瑶池冰辅助,黑暗辅助,女娲电辅助>0,瑶池神通>0,妲己神通time>0,女娲神通time>0);
                break;
            case HeroType.通天:
                ObserverModuleManager.S.SendEvent("播放人物音效",战斗音效Type.通天);

                if (通天分裂数量==0)
                {
                    Shot普通魔法弹(攻击特效Type.黑暗剑气,shotpos,GetDirectionOffset(dir,2,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,通天穿透数量,女娲电辅助>0,HeroType.通天,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                    Shot普通魔法弹(攻击特效Type.黑暗剑气,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,通天穿透数量,女娲电辅助>0,HeroType.通天,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                }

                if (通天分裂数量==1)
                {
                    Shot普通魔法弹(攻击特效Type.黑暗剑气, shotpos, GetDirectionOffset(dir, 2, true), damage,
                        射手攻击速度, 瑶池冰辅助, 黑暗辅助, 通天穿透数量,女娲电辅助>0,HeroType.通天,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                    Shot普通魔法弹(攻击特效Type.黑暗剑气, shotpos, GetDirectionOffset(dir, 2, false), damage,
                        射手攻击速度, 瑶池冰辅助, 黑暗辅助, 通天穿透数量,女娲电辅助>0,HeroType.通天,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                    Shot普通魔法弹(攻击特效Type.黑暗剑气, shotpos, dir, damage, 射手攻击速度, 瑶池冰辅助,
                        黑暗辅助, 通天穿透数量,女娲电辅助>0,HeroType.通天,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                }
                
                if (通天分裂数量==2)
                {
                    Shot普通魔法弹(攻击特效Type.黑暗剑气,shotpos,GetDirectionOffset(dir,2,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,通天穿透数量,女娲电辅助>0,HeroType.通天,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                    Shot普通魔法弹(攻击特效Type.黑暗剑气,shotpos,GetDirectionOffset(dir,4,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,通天穿透数量,女娲电辅助>0,HeroType.通天,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                    Shot普通魔法弹(攻击特效Type.黑暗剑气,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,通天穿透数量,女娲电辅助>0,HeroType.通天,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                    Shot普通魔法弹(攻击特效Type.黑暗剑气,shotpos,GetDirectionOffset(dir,4,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,通天穿透数量,女娲电辅助>0,HeroType.通天,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                }
                
                if (通天分裂数量==3)
                {
                    Shot普通魔法弹(攻击特效Type.黑暗剑气,shotpos,GetDirectionOffset(dir,2,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,通天穿透数量,女娲电辅助>0,HeroType.通天,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                    Shot普通魔法弹(攻击特效Type.黑暗剑气,shotpos,GetDirectionOffset(dir,4,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,通天穿透数量,女娲电辅助>0,HeroType.通天,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                    Shot普通魔法弹(攻击特效Type.黑暗剑气,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,通天穿透数量,女娲电辅助>0,HeroType.通天,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                    Shot普通魔法弹(攻击特效Type.黑暗剑气,shotpos,GetDirectionOffset(dir,4,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,通天穿透数量,女娲电辅助>0,HeroType.通天,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                    Shot普通魔法弹(攻击特效Type.黑暗剑气,shotpos,GetDirectionOffset(dir,0,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,通天穿透数量,女娲电辅助>0,HeroType.通天,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                }
                
                if (通天分裂数量==4)
                {
                    Shot普通魔法弹(攻击特效Type.黑暗剑气,shotpos,GetDirectionOffset(dir,1,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,通天穿透数量,女娲电辅助>0,HeroType.通天,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                    Shot普通魔法弹(攻击特效Type.黑暗剑气,shotpos,GetDirectionOffset(dir,3,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,通天穿透数量,女娲电辅助>0,HeroType.通天,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                    Shot普通魔法弹(攻击特效Type.黑暗剑气,shotpos,GetDirectionOffset(dir,5,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,通天穿透数量,女娲电辅助>0,HeroType.通天,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                    Shot普通魔法弹(攻击特效Type.黑暗剑气,shotpos,GetDirectionOffset(dir,1,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,通天穿透数量,女娲电辅助>0,HeroType.通天,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                    Shot普通魔法弹(攻击特效Type.黑暗剑气,shotpos,GetDirectionOffset(dir,3,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,通天穿透数量,女娲电辅助>0,HeroType.通天,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                    Shot普通魔法弹(攻击特效Type.黑暗剑气,shotpos,GetDirectionOffset(dir,5,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,通天穿透数量,女娲电辅助>0,HeroType.通天,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                }
                
                if (通天分裂数量==5)
                {
                    Shot普通魔法弹(攻击特效Type.黑暗剑气,shotpos,GetDirectionOffset(dir,2,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,通天穿透数量,女娲电辅助>0,HeroType.通天,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                    Shot普通魔法弹(攻击特效Type.黑暗剑气,shotpos,GetDirectionOffset(dir,4,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,通天穿透数量,女娲电辅助>0,HeroType.通天,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                    Shot普通魔法弹(攻击特效Type.黑暗剑气,shotpos,GetDirectionOffset(dir,6,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,通天穿透数量,女娲电辅助>0,HeroType.通天,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                    Shot普通魔法弹(攻击特效Type.黑暗剑气,shotpos,GetDirectionOffset(dir,0,true),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,通天穿透数量,女娲电辅助>0,HeroType.通天,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                    Shot普通魔法弹(攻击特效Type.黑暗剑气,shotpos,GetDirectionOffset(dir,2,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,通天穿透数量,女娲电辅助>0,HeroType.通天,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                    Shot普通魔法弹(攻击特效Type.黑暗剑气,shotpos,GetDirectionOffset(dir,4,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,通天穿透数量,女娲电辅助>0,HeroType.通天,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                    Shot普通魔法弹(攻击特效Type.黑暗剑气,shotpos,GetDirectionOffset(dir,6,false),damage,射手攻击速度,瑶池冰辅助,黑暗辅助,通天穿透数量,女娲电辅助>0,HeroType.通天,瑶池神通>0,妲己神通time>0,女娲神通time>0,false);
                }
                break;
            case HeroType.鸿钧:
                int count1 =  英雄星级属性.鸿钧攻击数量+(int)英雄技能树属性[HeroType.鸿钧].无极天火数量;
                StartCoroutine(Spine一次伤害技能(攻击特效Type.陨石, targetPos,瑶池冰辅助>0,黑暗辅助>0,女娲电辅助>0,瑶池神通>0,妲己神通time>0,count1));           
                break;
        }
    }
    public Vector3 GetDirectionOffset(Vector3 dir, float angleDegrees, bool isUp)
    {
        // 计算旋转轴：垂直于 dir 和 world up 的方向 => 局部右向量
        Vector3 axis = Vector3.Cross(dir, Vector3.up);
    
        // 如果 dir 与世界 up 对齐，叉积为零，则回退到 world right
        if (axis.magnitude < 0.001f)
        {
            axis = Vector3.right; 
        }
        else
        {
            axis.Normalize();
        }

        float sign = isUp ? 1f : -1f;
        Quaternion rotation = Quaternion.AngleAxis(sign * angleDegrees, axis);
        return rotation * dir;
    }

    // 特效池判空出队：池空返回 null，调用方直接跳过这发特效（纯表现损失）。
    // 不能让 Dequeue 在空池上抛 InvalidOperationException——这些调用发生在 DOTween 回调/高频攻击循环里，
    // 每次异常都会分配异常对象+整条堆栈字符串，是挂机内存只涨不还的分配源之一
    private static T DequeueOrNull<T>(Queue<T> queue) where T : class
    {
        return queue.Count > 0 ? queue.Dequeue() : null;
    }

    public void 石敢当技能(Vector2 dir,Vector2 shotpos,bool 瑶池冰辅助,bool 黑暗辅助,bool 女娲电辅助,bool 瑶池神通,bool 妲己神通,bool 女娲神通)
    {
        // 池空跳过这发锤子
        if (QueueController.S.石敢当锤子Queue.Count == 0)
        {
            return;
        }
        var item = DequeueOrNull(QueueController.S.石敢当锤子Queue);
        item.dir = dir;
        item.speed = 12*(1f+英雄技能树属性[HeroType.石敢当].石敢当锤子速度/100f);
        item.transform.position = shotpos;
        item.瑶池冰辅助 = 瑶池冰辅助;
        item.黑暗辅助 = 黑暗辅助;
        item.妲己神通 = 妲己神通;
        item.女娲神通 = 女娲神通;

        item.女娲电辅助 = 女娲电辅助;
        item.瑶池神通 = 瑶池神通;

        item.gameObject.SetActive(true);
    }
    
    public void 瑶池冰神通()
    {
        // <= 1：没有可选目标（含单例被重建后 人物items 为空）时直接返回，避免 Random.Range(0,0) 后越界
        if (人物items.Count <= 1)
        {
            return;
        }
        var random=Random.Range(0,人物items.Count);
        HeroType[] keysArray = 人物items.Keys.ToArray();
        HeroType randomKey = keysArray[random];
        人物item randomValue = 人物items[randomKey];
        while (randomValue.heroType==HeroType.瑶池仙女)
        {
            random=Random.Range(0,人物items.Count);
            randomKey = keysArray[random];
            randomValue = 人物items[randomKey];
        }

        randomValue.瑶池神通time = 英雄星级属性.瑶池仙女持续时间*2;
        
        HeroType heroType = randomValue.heroType;
        if (英雄辅助印记数量.TryGetValue(heroType, out int count))
        {
            英雄辅助印记数量[heroType] = count + 1;
        }
        else
        {
            英雄辅助印记数量[heroType] = 1;  // 首次出现，从 1 开始
        }    
    }
    public void 瑶池冰辅助技能()
    {
        // <= 1：没有可选目标（含单例被重建后 人物items 为空）时直接返回，避免 Random.Range(0,0) 后越界
        if (人物items.Count <= 1)
        {
            return;
        }
        var random=Random.Range(0,人物items.Count);
        HeroType[] keysArray = 人物items.Keys.ToArray();
        HeroType randomKey = keysArray[random];
        人物item randomValue = 人物items[randomKey];
        while (randomValue.heroType==HeroType.瑶池仙女)
        {
            random=Random.Range(0,人物items.Count);
            randomKey = keysArray[random];
            randomValue = 人物items[randomKey];
        }
        HeroType heroType = randomValue.heroType;
        if (英雄辅助印记数量.TryGetValue(heroType, out int count))
        {
            英雄辅助印记数量[heroType] = count + 1;
        }
        else
        {
            英雄辅助印记数量[heroType] = 1;  // 首次出现，从 1 开始
        }    
        randomValue.瑶池冰辅助 = 英雄星级属性.瑶池仙女持续时间*(1f+英雄技能树属性[HeroType.瑶池仙女].瑶池持续时间/100f);
    }
    public void 女娲电辅助技能()
    {
        foreach (var item in 人物items)
        {
            if (item.Key != HeroType.女娲)
            {
                item.Value.女娲电辅助 = 英雄星级属性.女娲持续时间;
                HeroType heroType = item.Value.heroType;
                if (英雄辅助印记数量.TryGetValue(heroType, out int count))
                {
                    英雄辅助印记数量[heroType] = count + 1;
                }
                else
                {
                    英雄辅助印记数量[heroType] = 1;  // 首次出现，从 1 开始
                }                }
        }
    }
    
    public void 女娲神通()
    {
        foreach (var item in 人物items)
        {
            if (item.Key != HeroType.女娲)
            {
                HeroType heroType = item.Value.heroType;
                if (英雄辅助印记数量.TryGetValue(heroType, out int count))
                {
                    英雄辅助印记数量[heroType] = count + 1;
                }
                else
                {
                    英雄辅助印记数量[heroType] = 1;  // 首次出现，从 1 开始
                }    
                item.Value.女娲神通time = 5f*(1f+英雄技能树属性[HeroType.女娲].女娲持续时间/100f);
            }
        }
    }

    public bool 攻击特效是否神通(攻击特效Type type)
    {
        return type > 攻击特效Type.黑暗印记爆炸;
    }
    public void 妲己黑暗辅助技能()
    {
        // <= 1：没有可选目标（含单例被重建后 人物items 为空）时直接返回，避免 Random.Range(0,0) 后越界
        if (人物items.Count <= 1)
        {
            return;
        }
        var random=Random.Range(0,人物items.Count);
        HeroType[] keysArray = 人物items.Keys.ToArray();
        HeroType randomKey = keysArray[random];
        人物item randomValue = 人物items[randomKey];
        while (randomValue.heroType==HeroType.妲己)
        {
            random=Random.Range(0,人物items.Count);
            randomKey = keysArray[random];
            randomValue = 人物items[randomKey];
        }
        HeroType heroType = randomValue.heroType;
        if (英雄辅助印记数量.TryGetValue(heroType, out int count))
        {
            英雄辅助印记数量[heroType] = count + 1;
        }
        else
        {
            英雄辅助印记数量[heroType] = 1;  // 首次出现，从 1 开始
        }    
        randomValue.妲己黑暗辅助 = 英雄星级属性.妲己持续时间*(1f+英雄技能树属性[HeroType.妲己].妲己持续时间/100f);
    }
    
    public void 妲己神通()
    {
        // <= 1：没有可选目标（含单例被重建后 人物items 为空）时直接返回，避免 Random.Range(0,0) 后越界
        if (人物items.Count <= 1)
        {
            return;
        }
        var random=Random.Range(0,人物items.Count);
        HeroType[] keysArray = 人物items.Keys.ToArray();
        HeroType randomKey = keysArray[random];
        人物item randomValue = 人物items[randomKey];
        while (randomValue.heroType==HeroType.妲己)
        {
            random=Random.Range(0,人物items.Count);
            randomKey = keysArray[random];
            randomValue = 人物items[randomKey];
        }
        randomValue.妲己神通time = 英雄星级属性.妲己持续时间;
        HeroType heroType = randomValue.heroType;
        if (英雄辅助印记数量.TryGetValue(heroType, out int count))
        {
            英雄辅助印记数量[heroType] = count + 1;
        }
        else
        {
            英雄辅助印记数量[heroType] = 1;  // 首次出现，从 1 开始
        }
    }

    public IEnumerator Spine一次伤害技能(攻击特效Type 攻击特效Type, Vector2 pos, bool 瑶池冰辅助, bool 黑暗辅助,bool 女娲电辅助,bool 瑶池神通,bool 妲己神通,int count=0)
    {
        BigDouble damage = 属性config.总属性.总攻击力;
        switch (攻击特效Type)
        {
            case 攻击特效Type.陨石:
                while (count>0)
                {
                     count--;
                     float randomx=Random.Range(-1.0f, 1.0f);
                     float randomy=Random.Range(-1.0f, 1.0f);
                     Vector2 randomdir=new Vector2(randomx,randomy).normalized;
                     Vector2 randompos=pos+randomdir*1.5f;
                     if (randompos.y < -4)
                     {
                         randompos.y = -4+Random.Range(0, 0.5f);
                     }
                     if (randompos.y > 4)
                     {
                         randompos.y = 4-Random.Range(0, 0.5f);
                     }
                     if (randompos.x < -5)
                     {
                         randompos.y = -5+Random.Range(0, 1f);
                     }
                     // 对象池耗尽时跳过这一颗（纯表现），不能抛异常中断整段施法协程
                     if (QueueController.S.陨石Queue.Count == 0)
                     {
                         yield return  new WaitForSeconds(0.1f/(count/5f));
                         continue;
                     }
                     var 陨石 = DequeueOrNull(QueueController.S.陨石Queue);
                     if (陨石 == null) break;
                     陨石.transform.position = randompos;
                     陨石.瑶池冰辅助 = 瑶池冰辅助;
                     陨石.黑暗辅助 = 黑暗辅助;
                     陨石.妲己神通 = 妲己神通;
                     陨石.女娲电辅助 = 女娲电辅助;
                     陨石.瑶池神通 = 瑶池神通;
                     陨石.damage = damage * 英雄星级属性.鸿钧攻击数值 / 100f;
                     陨石.HeroType = HeroType.鸿钧;
                     陨石.gameObject.SetActive(true);
                     yield return  new WaitForSeconds(0.1f/(count/5f));
                }
                break;
        }
    }


    public void 一次伤害技能(攻击特效Type 攻击特效Type, Vector2 pos,bool 瑶池冰辅助,bool 黑暗辅助,bool 女娲电辅助,bool 瑶池神通,bool 妲己神通,bool 女娲神通)
    {
        BigDouble damage = 属性config.总属性.总攻击力;
        
        switch (攻击特效Type)
        {
            case 攻击特效Type.多闻天王神通:
                var 多闻天王神通 = DequeueOrNull(QueueController.S.多闻天王神通Queue);
                if (多闻天王神通 == null) break;
                多闻天王神通.transform.position = pos;
                多闻天王神通.脚本.瑶池冰辅助 = 瑶池冰辅助;
                多闻天王神通.脚本.黑暗辅助 = 黑暗辅助;
                多闻天王神通.脚本.妲己神通 = 妲己神通;
                多闻天王神通.脚本.女娲神通 = 女娲神通;
                多闻天王神通.脚本.女娲电辅助 = 女娲电辅助;
                多闻天王神通.脚本.瑶池神通 = 瑶池神通;
                多闻天王神通.脚本.是否神通 = true;
                多闻天王神通.脚本.damage = damage * HeroConfig.英雄神通配置Dic[HeroType.多闻天王].damage/100f;
                多闻天王神通.脚本.HeroType = HeroType.多闻天王;
                多闻天王神通.gameObject.SetActive(true);
                break;
            
            case 攻击特效Type.广木天王神通:
                var 广木天王神通 = DequeueOrNull(QueueController.S.广木天王神通Queue);
                if (广木天王神通 == null) break;
                广木天王神通.transform.position = pos;
                广木天王神通.脚本.瑶池冰辅助 = 瑶池冰辅助;
                广木天王神通.脚本.黑暗辅助 = 黑暗辅助;
                广木天王神通.脚本.妲己神通 = 妲己神通;
                广木天王神通.脚本.女娲神通 = 女娲神通;
                广木天王神通.脚本.女娲电辅助 = 女娲电辅助;
                广木天王神通.脚本.瑶池神通 = 瑶池神通;
                广木天王神通.脚本.是否神通 = true;
                广木天王神通.脚本.damage = damage * HeroConfig.英雄神通配置Dic[HeroType.广目天王].damage/100f;
                广木天王神通.脚本.HeroType = HeroType.广目天王;
                广木天王神通.gameObject.SetActive(true);
                break;
            
            case 攻击特效Type.盘古神通:
                var 盘古神通 = DequeueOrNull(QueueController.S.盘古神通Queue);
                if (盘古神通 == null) break;
                盘古神通.transform.position = pos;
                盘古神通.脚本.瑶池冰辅助 = 瑶池冰辅助;
                盘古神通.脚本.黑暗辅助 = 黑暗辅助;
                盘古神通.脚本.妲己神通 = 妲己神通;
                盘古神通.脚本.女娲神通 = 女娲神通;
                盘古神通.脚本.女娲电辅助 = 女娲电辅助;
                盘古神通.脚本.瑶池神通 = 瑶池神通;
                盘古神通.脚本.是否神通 = true;
                盘古神通.脚本.damage = damage * HeroConfig.英雄神通配置Dic[HeroType.盘古].damage/100f;
                盘古神通.脚本.HeroType = HeroType.盘古;
                盘古神通.gameObject.SetActive(true);
                break;
            
            case 攻击特效Type.鸿钧神通:
                var 鸿钧神通 = DequeueOrNull(QueueController.S.鸿钧神通Queue);
                if (鸿钧神通 == null) break;
                鸿钧神通.transform.position = pos;
                鸿钧神通.脚本.瑶池冰辅助 = 瑶池冰辅助;
                鸿钧神通.脚本.黑暗辅助 = 黑暗辅助;
                鸿钧神通.脚本.妲己神通 = 妲己神通;
                鸿钧神通.脚本.女娲神通 = 女娲神通;
                鸿钧神通.脚本.女娲电辅助 = 女娲电辅助;
                鸿钧神通.脚本.瑶池神通 = 瑶池神通;
                鸿钧神通.脚本.是否神通 = true;
                鸿钧神通.脚本.damage = damage * HeroConfig.英雄神通配置Dic[HeroType.鸿钧].damage/100f;
                鸿钧神通.脚本.HeroType = HeroType.鸿钧;
                鸿钧神通.gameObject.SetActive(true);
                break;
            
            case 攻击特效Type.元始神通:
                var 元始神通 = DequeueOrNull(QueueController.S.元始神通Queue);
                if (元始神通 == null) break;
                元始神通.transform.position = pos;
                元始神通.脚本.瑶池冰辅助 = 瑶池冰辅助;
                元始神通.脚本.黑暗辅助 = 黑暗辅助;
                元始神通.脚本.妲己神通 = 妲己神通;
                元始神通.脚本.女娲神通 = 女娲神通;
                元始神通.脚本.女娲电辅助 = 女娲电辅助;
                元始神通.脚本.瑶池神通 = 瑶池神通;
                元始神通.脚本.是否神通 = true;
                元始神通.脚本.damage = damage * HeroConfig.英雄神通配置Dic[HeroType.元始].damage/100f;
                元始神通.脚本.HeroType = HeroType.元始;
                元始神通.gameObject.SetActive(true);
                break;
            
            case 攻击特效Type.老子神通:
                var 老子神通 = DequeueOrNull(QueueController.S.老子神通Queue);
                if (老子神通 == null) break;
                老子神通.transform.position = pos;
                老子神通.脚本.瑶池冰辅助 = 瑶池冰辅助;
                老子神通.脚本.黑暗辅助 = 黑暗辅助;
                老子神通.脚本.妲己神通 = 妲己神通;
                老子神通.脚本.女娲神通 = 女娲神通;
                老子神通.脚本.女娲电辅助 = 女娲电辅助;
                老子神通.脚本.瑶池神通 = 瑶池神通;
                老子神通.脚本.是否神通 = true;
                老子神通.脚本.damage = damage * HeroConfig.英雄神通配置Dic[HeroType.老子].damage/100f;
                老子神通.脚本.HeroType = HeroType.老子;
                老子神通.gameObject.SetActive(true);
                break;
            
            case 攻击特效Type.常曦神通:
                var 常曦神通 = DequeueOrNull(QueueController.S.常曦神通Queue);
                if (常曦神通 == null) break;
                常曦神通.transform.position = pos;
                常曦神通.脚本.瑶池冰辅助 = 瑶池冰辅助;
                常曦神通.脚本.黑暗辅助 = 黑暗辅助;
                常曦神通.脚本.妲己神通 = 妲己神通;
                常曦神通.脚本.女娲神通 = 女娲神通;

                常曦神通.脚本.女娲电辅助 = 女娲电辅助;
                常曦神通.脚本.瑶池神通 = 瑶池神通;
                常曦神通.脚本.是否神通 = true;
                常曦神通.脚本.damage = damage * HeroConfig.英雄神通配置Dic[HeroType.常羲].damage/100f;
                常曦神通.脚本.HeroType = HeroType.常羲;
                常曦神通.gameObject.SetActive(true);
                break;
            case 攻击特效Type.玄女神通:
                var 玄女神通 = DequeueOrNull(QueueController.S.玄女神通Queue);
                if (玄女神通 == null) break;
                玄女神通.transform.position = pos;
                玄女神通.脚本.瑶池冰辅助 = 瑶池冰辅助;
                玄女神通.脚本.黑暗辅助 = 黑暗辅助;
                玄女神通.脚本.妲己神通 = 妲己神通;
                玄女神通.脚本.女娲神通 = 女娲神通;

                玄女神通.脚本.女娲电辅助 = 女娲电辅助;
                玄女神通.脚本.瑶池神通 = 瑶池神通;
                玄女神通.脚本.是否神通 = true;
                玄女神通.脚本.damage = damage * HeroConfig.英雄神通配置Dic[HeroType.玄女].damage/100f;
                玄女神通.脚本.HeroType = HeroType.玄女;
                玄女神通.gameObject.SetActive(true);
                break;
            
            case 攻击特效Type.碧霄神通:
                var 碧霄神通 = DequeueOrNull(QueueController.S.碧霄神通Queue);
                if (碧霄神通 == null) break;
                碧霄神通.transform.position = pos;
                碧霄神通.脚本.瑶池冰辅助 = 瑶池冰辅助;
                碧霄神通.脚本.黑暗辅助 = 黑暗辅助;
                碧霄神通.脚本.妲己神通 = 妲己神通;
                碧霄神通.脚本.女娲神通 = 女娲神通;

                碧霄神通.脚本.女娲电辅助 = 女娲电辅助;
                碧霄神通.脚本.瑶池神通 = 瑶池神通;
                碧霄神通.脚本.是否神通 = true;
                碧霄神通.脚本.damage = damage * HeroConfig.英雄神通配置Dic[HeroType.碧霄].damage/100f;
                碧霄神通.脚本.HeroType = HeroType.碧霄;
                碧霄神通.gameObject.SetActive(true);
                break;
            case 攻击特效Type.哪吒神通:
                var 哪吒神通 = DequeueOrNull(QueueController.S.哪吒神通Queue);
                if (哪吒神通 == null) break;
                哪吒神通.transform.position = pos;
                哪吒神通.脚本.瑶池冰辅助 = 瑶池冰辅助;
                哪吒神通.脚本.黑暗辅助 = 黑暗辅助;
                哪吒神通.脚本.妲己神通 = 妲己神通;
                哪吒神通.脚本.女娲神通 = 女娲神通;

                哪吒神通.脚本.女娲电辅助 = 女娲电辅助;
                哪吒神通.脚本.瑶池神通 = 瑶池神通;
                哪吒神通.脚本.是否神通 = true;
                哪吒神通.脚本.damage = damage * HeroConfig.英雄神通配置Dic[HeroType.哪吒].damage/100f;
                哪吒神通.脚本.HeroType = HeroType.哪吒;
                哪吒神通.gameObject.SetActive(true);
                break;
            case 攻击特效Type.杨戬神通:
                var 杨戬神通 = DequeueOrNull(QueueController.S.杨戬神通Queue);
                if (杨戬神通 == null) break;
                杨戬神通.transform.position = pos;
                杨戬神通.脚本.瑶池冰辅助 = 瑶池冰辅助;
                杨戬神通.脚本.黑暗辅助 = 黑暗辅助;
                杨戬神通.脚本.妲己神通 = 妲己神通;
                杨戬神通.脚本.女娲神通 = 女娲神通;

                杨戬神通.脚本.女娲电辅助 = 女娲电辅助;
                杨戬神通.脚本.瑶池神通 = 瑶池神通;
                杨戬神通.脚本.是否神通 = true;
                杨戬神通.脚本.damage = damage * HeroConfig.英雄神通配置Dic[HeroType.杨戬].damage/100f;
                杨戬神通.脚本.HeroType = HeroType.杨戬;
                杨戬神通.gameObject.SetActive(true);
                break;
            
            case 攻击特效Type.月老神通:
                var 月老神通 = DequeueOrNull(QueueController.S.月老神通Queue);
                if (月老神通 == null) break;
                月老神通.transform.position = pos;
                月老神通.脚本.瑶池冰辅助 = 瑶池冰辅助;
                月老神通.脚本.黑暗辅助 = 黑暗辅助;
                月老神通.脚本.妲己神通 = 妲己神通;
                月老神通.脚本.女娲神通 = 女娲神通;

                月老神通.脚本.女娲电辅助 = 女娲电辅助;
                月老神通.脚本.瑶池神通 = 瑶池神通;
                月老神通.脚本.是否神通 = true;
                月老神通.脚本.damage = damage * HeroConfig.英雄神通配置Dic[HeroType.月老].damage/100f;
                月老神通.脚本.HeroType = HeroType.月老;
                月老神通.gameObject.SetActive(true);
                break;
            case 攻击特效Type.雷震子神通:
                var 雷震子神通 = DequeueOrNull(QueueController.S.雷震子神通Queue);
                if (雷震子神通 == null) break;
                雷震子神通.transform.position = pos;
                雷震子神通.脚本.瑶池冰辅助 = 瑶池冰辅助;
                雷震子神通.脚本.黑暗辅助 = 黑暗辅助;
                雷震子神通.脚本.妲己神通 = 妲己神通;
                雷震子神通.脚本.女娲神通 = 女娲神通;

                雷震子神通.脚本.女娲电辅助 = 女娲电辅助;
                雷震子神通.脚本.瑶池神通 = 瑶池神通;
                雷震子神通.脚本.是否神通 = true;
                雷震子神通.脚本.damage = damage * HeroConfig.英雄神通配置Dic[HeroType.雷震子].damage/100f;
                雷震子神通.脚本.HeroType = HeroType.雷震子;
                雷震子神通.gameObject.SetActive(true);
                break;
            case 攻击特效Type.嫦娥技能:
                var 嫦娥技能 = DequeueOrNull(QueueController.S.嫦娥技能Queue);
                if (嫦娥技能 == null) break;
                嫦娥技能.transform.position = pos;
                嫦娥技能.脚本.瑶池冰辅助 = 瑶池冰辅助;
                嫦娥技能.脚本.黑暗辅助 = 黑暗辅助;
                嫦娥技能.脚本.妲己神通 = 妲己神通;
                嫦娥技能.脚本.女娲神通 = 女娲神通;

                嫦娥技能.脚本.女娲电辅助 = 女娲电辅助;
                嫦娥技能.脚本.瑶池神通 = 瑶池神通;
                嫦娥技能.脚本.是否神通 = false;

                嫦娥技能.脚本.damage = damage * 英雄星级属性.Get英雄攻击数值(HeroType.嫦娥)/100f;
                嫦娥技能.脚本.HeroType = HeroType.嫦娥;
                嫦娥技能.gameObject.SetActive(true);
                break;
            case 攻击特效Type.冰刺:
                var item = DequeueOrNull(QueueController.S.冰刺Queue);
                if (item == null) break;
                item.transform.position = pos;
                item.脚本.瑶池冰辅助 = 瑶池冰辅助;
                item.脚本.黑暗辅助 = 黑暗辅助;
                item.脚本.妲己神通 = 妲己神通;
                item.脚本.女娲神通 = 女娲神通;

                item.脚本.女娲电辅助 = 女娲电辅助;
                item.脚本.瑶池神通 = 瑶池神通;
                item.脚本.是否神通 = false;

                item.脚本.damage = damage * 英雄星级属性.Get英雄攻击数值(HeroType.河伯)/100f;
                item.脚本.HeroType = HeroType.河伯;
                item.gameObject.SetActive(true);
                break;
            case 攻击特效Type.玄女技能:
                var 玄女技能 = DequeueOrNull(QueueController.S.玄女技能Queue);
                if (玄女技能 == null) break;
                玄女技能.transform.position = pos;
                玄女技能.脚本.瑶池冰辅助 = 瑶池冰辅助;
                玄女技能.脚本.黑暗辅助 = 黑暗辅助;
                玄女技能.脚本.妲己神通 = 妲己神通;
                玄女技能.脚本.女娲神通 = 女娲神通;

                玄女技能.脚本.瑶池神通 = 瑶池神通;
                玄女技能.脚本.是否神通 = false;

                玄女技能.脚本.女娲电辅助 = 女娲电辅助;
                玄女技能.脚本.damage = damage * 英雄星级属性.Get英雄攻击数值(HeroType.玄女)/100f;
                玄女技能.脚本.HeroType = HeroType.玄女;
                玄女技能.gameObject.SetActive(true);
                break;
            case 攻击特效Type.龟丞相技能:
                var 龟丞相技能 = DequeueOrNull(QueueController.S.龟丞相技能Queue);
                if (龟丞相技能 == null) break;
                龟丞相技能.transform.position = pos;
                龟丞相技能.脚本.瑶池冰辅助 = 瑶池冰辅助;
                龟丞相技能.脚本.黑暗辅助 = 黑暗辅助;
                龟丞相技能.脚本.妲己神通 = 妲己神通;
                龟丞相技能.脚本.女娲神通 = 女娲神通;

                龟丞相技能.脚本.女娲电辅助 = 女娲电辅助;
                龟丞相技能.脚本.瑶池神通 = 瑶池神通;
                龟丞相技能.脚本.是否神通 = false;

                龟丞相技能.脚本.damage = damage * 英雄星级属性.Get英雄攻击数值(HeroType.龟丞相)/100f;
                龟丞相技能.脚本.HeroType = HeroType.龟丞相;
                龟丞相技能.gameObject.SetActive(true);
                break;
            case 攻击特效Type.落雷:
                var 落雷 = DequeueOrNull(QueueController.S.落雷Queue);
                if (落雷 == null) break;
                落雷.transform.position = pos;
                落雷.脚本.瑶池冰辅助 = 瑶池冰辅助;
                落雷.脚本.黑暗辅助 = 黑暗辅助;
                落雷.脚本.妲己神通 = 妲己神通;
                落雷.脚本.女娲神通 = 女娲神通;

                落雷.脚本.女娲电辅助 = 女娲电辅助;
                落雷.脚本.瑶池神通 = 瑶池神通;
                落雷.脚本.是否神通 = false;

                落雷.脚本.damage = damage * 英雄星级属性.Get英雄攻击数值(HeroType.雷震子)/100f;
                落雷.脚本.HeroType = HeroType.雷震子;
                落雷.gameObject.SetActive(true);
                break;
            case 攻击特效Type.冰龙:
                var 冰龙 = DequeueOrNull(QueueController.S.冰龙Queue);
                if (冰龙 == null) break;
                冰龙.transform.position = pos;
                冰龙.脚本.瑶池冰辅助 = 瑶池冰辅助;
                冰龙.脚本.黑暗辅助 = 黑暗辅助;
                冰龙.脚本.妲己神通 = 妲己神通;
                冰龙.脚本.女娲神通 = 女娲神通;

                冰龙.脚本.女娲电辅助 = 女娲电辅助;
                冰龙.脚本.瑶池神通 = 瑶池神通;
                冰龙.脚本.是否神通 = false;

                冰龙.脚本.damage = damage * 英雄星级属性.Get英雄攻击数值(HeroType.碧霄)/100f;
                冰龙.脚本.HeroType = HeroType.碧霄;
                冰龙.gameObject.SetActive(true);
                break;
            case 攻击特效Type.黑暗符:
                var 黑暗符 = DequeueOrNull(QueueController.S.黑暗符Queue);
                if (黑暗符 == null) break;
                黑暗符.transform.position = pos;
                黑暗符.脚本.瑶池冰辅助 = 瑶池冰辅助;
                黑暗符.脚本.黑暗辅助 = 黑暗辅助;
                黑暗符.脚本.妲己神通 = 妲己神通;
                黑暗符.脚本.女娲神通 = 女娲神通;

                黑暗符.脚本.女娲电辅助 = 女娲电辅助;
                黑暗符.脚本.瑶池神通 = 瑶池神通;
                黑暗符.脚本.是否神通 = false;

                黑暗符.脚本.damage = damage * 英雄星级属性.Get英雄攻击数值(HeroType.琼霄)/100f;
                黑暗符.脚本.HeroType = HeroType.琼霄;
                黑暗符.gameObject.SetActive(true);
                break;
            case 攻击特效Type.冰符:
                var 冰符 = DequeueOrNull(QueueController.S.冰符Queue);
                if (冰符 == null) break;
                冰符.transform.position = pos;
                冰符.脚本.瑶池冰辅助 = 瑶池冰辅助;
                冰符.脚本.黑暗辅助 = 黑暗辅助;
                冰符.脚本.妲己神通 = 妲己神通;
                冰符.脚本.女娲神通 = 女娲神通;

                冰符.脚本.女娲电辅助 = 女娲电辅助;
                冰符.脚本.瑶池神通 = 瑶池神通;

                冰符.脚本.HeroType = HeroType.常羲;
                冰符.脚本.damage = damage * 英雄星级属性.Get英雄攻击数值(HeroType.常羲)/100f;
                冰符.gameObject.SetActive(true);
                break;
            
            case 攻击特效Type.通天神通:
                var 通天神通 = DequeueOrNull(QueueController.S.通天神通Queue);
                if (通天神通 == null) break;
                通天神通.transform.position = pos;
                通天神通.脚本.瑶池冰辅助 = 瑶池冰辅助;
                通天神通.脚本.黑暗辅助 = 黑暗辅助;
                通天神通.脚本.妲己神通 = 妲己神通;
                通天神通.脚本.女娲神通 = 女娲神通;

                通天神通.脚本.女娲电辅助 = 女娲电辅助;
                通天神通.脚本.瑶池神通 = 瑶池神通;

                通天神通.脚本.HeroType = HeroType.通天;
                通天神通.脚本.damage = damage * HeroConfig.英雄神通配置Dic[HeroType.通天].damage/100f;
                通天神通.gameObject.SetActive(true);
                break;
            case 攻击特效Type.火符:
                var 火符 = DequeueOrNull(QueueController.S.火符Queue);
                if (火符 == null) break;
                火符.transform.position = pos;
                火符.脚本.瑶池冰辅助 = 瑶池冰辅助;
                火符.脚本.黑暗辅助 = 黑暗辅助;
                火符.脚本.女娲电辅助 = 女娲电辅助;
                火符.脚本.瑶池神通 = 瑶池神通;
                火符.脚本.妲己神通 = 妲己神通;
                火符.脚本.女娲神通 = 女娲神通;

                火符.脚本.damage = damage * 英雄星级属性.Get英雄攻击数值(HeroType.羲和)/100f;
                火符.脚本.HeroType = HeroType.羲和;
                火符.gameObject.SetActive(true);
                break;
            
            case 攻击特效Type.土地神通:
                var 土地神通 = DequeueOrNull(QueueController.S.土地神通Queue);
                if (土地神通 == null) break;
                土地神通.transform.position = pos;
                土地神通.脚本.瑶池冰辅助 = 瑶池冰辅助;
                土地神通.脚本.黑暗辅助 = 黑暗辅助;
                土地神通.脚本.女娲电辅助 = 女娲电辅助;
                土地神通.脚本.瑶池神通 = 瑶池神通;
                土地神通.脚本.妲己神通 = 妲己神通;
                土地神通.脚本.女娲神通 = 女娲神通;

                土地神通.脚本.damage = damage * HeroConfig.英雄神通配置Dic[HeroType.土地].damage/100f;
                土地神通.脚本.HeroType = HeroType.土地;
                土地神通.gameObject.SetActive(true);
                break;
            
            
            case 攻击特效Type.羲和神通:
                var 羲和神通 = DequeueOrNull(QueueController.S.羲和神通Queue);
                if (羲和神通 == null) break;
                羲和神通.transform.position = pos;
                羲和神通.脚本.瑶池冰辅助 = 瑶池冰辅助;
                羲和神通.脚本.黑暗辅助 = 黑暗辅助;
                羲和神通.脚本.女娲电辅助 = 女娲电辅助;
                羲和神通.脚本.瑶池神通 = 瑶池神通;
                羲和神通.脚本.妲己神通 = 妲己神通;
                羲和神通.脚本.女娲神通 = 女娲神通;

                羲和神通.脚本.damage = damage * HeroConfig.英雄神通配置Dic[HeroType.羲和].damage/100f;
                羲和神通.脚本.HeroType = HeroType.羲和;
                羲和神通.gameObject.SetActive(true);
                break;
            
            case 攻击特效Type.琼霄神通:
                var 琼霄神通 = DequeueOrNull(QueueController.S.琼霄神通Queue);
                if (琼霄神通 == null) break;
                琼霄神通.transform.position = pos;
                琼霄神通.脚本.瑶池冰辅助 = 瑶池冰辅助;
                琼霄神通.脚本.黑暗辅助 = 黑暗辅助;
                琼霄神通.脚本.女娲电辅助 = 女娲电辅助;
                琼霄神通.脚本.瑶池神通 = 瑶池神通;
                琼霄神通.脚本.妲己神通 = 妲己神通;
                琼霄神通.脚本.女娲神通 = 女娲神通;

                琼霄神通.脚本.damage = damage * HeroConfig.英雄神通配置Dic[HeroType.琼霄].damage/100f;
                琼霄神通.脚本.HeroType = HeroType.琼霄;
                琼霄神通.gameObject.SetActive(true);
                break;
            
            case 攻击特效Type.孙悟空神通:
                var 孙悟空神通 = DequeueOrNull(QueueController.S.孙悟空神通Queue);
                if (孙悟空神通 == null) break;
                孙悟空神通.transform.position = pos;
                孙悟空神通.脚本.瑶池冰辅助 = 瑶池冰辅助;
                孙悟空神通.脚本.黑暗辅助 = 黑暗辅助;
                孙悟空神通.脚本.女娲电辅助 = 女娲电辅助;
                孙悟空神通.脚本.瑶池神通 = 瑶池神通;
                孙悟空神通.脚本.妲己神通 = 妲己神通;
                孙悟空神通.脚本.女娲神通 = 女娲神通;

                孙悟空神通.脚本.damage = damage * HeroConfig.英雄神通配置Dic[HeroType.孙悟空].damage/100f;
                孙悟空神通.脚本.HeroType = HeroType.孙悟空;
                孙悟空神通.gameObject.SetActive(true);
                break;
            
            case 攻击特效Type.嫦娥神通:
                var 嫦娥神通 = DequeueOrNull(QueueController.S.嫦娥神通Queue);
                if (嫦娥神通 == null) break;
                嫦娥神通.transform.position = pos;
                嫦娥神通.脚本.瑶池冰辅助 = 瑶池冰辅助;
                嫦娥神通.脚本.黑暗辅助 = 黑暗辅助;
                嫦娥神通.脚本.女娲电辅助 = 女娲电辅助;
                嫦娥神通.脚本.瑶池神通 = 瑶池神通;
                嫦娥神通.脚本.妲己神通 = 妲己神通;
                嫦娥神通.脚本.女娲神通 = 女娲神通;

                嫦娥神通.脚本.damage = damage * HeroConfig.英雄神通配置Dic[HeroType.嫦娥].damage/100f;
                嫦娥神通.脚本.HeroType = HeroType.嫦娥;
                嫦娥神通.gameObject.SetActive(true);
                break;
            
            case 攻击特效Type.云霄神通:
                var 云霄神通 = DequeueOrNull(QueueController.S.云霄神通Queue);
                if (云霄神通 == null) break;
                云霄神通.transform.position = pos;
                云霄神通.脚本.瑶池冰辅助 = 瑶池冰辅助;
                云霄神通.脚本.黑暗辅助 = 黑暗辅助;
                云霄神通.脚本.女娲电辅助 = 女娲电辅助;
                云霄神通.脚本.瑶池神通 = 瑶池神通;
                云霄神通.脚本.妲己神通 = 妲己神通;
                云霄神通.脚本.女娲神通 = 女娲神通;

                云霄神通.脚本.damage = damage * HeroConfig.英雄神通配置Dic[HeroType.云霄].damage/100f;
                云霄神通.脚本.HeroType = HeroType.云霄;
                云霄神通.gameObject.SetActive(true);
                break;
            
            case 攻击特效Type.龟丞相神通:
                var 龟丞相神通 = DequeueOrNull(QueueController.S.龟丞相神通Queue);
                if (龟丞相神通 == null) break;
                龟丞相神通.transform.position = pos;
                龟丞相神通.脚本.瑶池冰辅助 = 瑶池冰辅助;
                龟丞相神通.脚本.黑暗辅助 = 黑暗辅助;
                龟丞相神通.脚本.女娲电辅助 = 女娲电辅助;
                龟丞相神通.脚本.瑶池神通 = 瑶池神通;
                龟丞相神通.脚本.妲己神通 = 妲己神通;
                龟丞相神通.脚本.女娲神通 = 女娲神通;

                龟丞相神通.脚本.damage = damage * HeroConfig.英雄神通配置Dic[HeroType.龟丞相].damage/100f;
                龟丞相神通.脚本.HeroType = HeroType.龟丞相;
                龟丞相神通.gameObject.SetActive(true);
                break;
            
            case 攻击特效Type.河伯神通:
                var 河伯神通 = DequeueOrNull(QueueController.S.河伯神通Queue);
                if (河伯神通 == null) break;
                河伯神通.transform.position = pos;
                河伯神通.脚本.瑶池冰辅助 = 瑶池冰辅助;
                河伯神通.脚本.黑暗辅助 = 黑暗辅助;
                河伯神通.脚本.女娲电辅助 = 女娲电辅助;
                河伯神通.脚本.瑶池神通 = 瑶池神通;
                河伯神通.脚本.妲己神通 = 妲己神通;
                河伯神通.脚本.女娲神通 = 女娲神通;

                河伯神通.脚本.damage = damage * HeroConfig.英雄神通配置Dic[HeroType.河伯].damage/100f;
                河伯神通.脚本.HeroType = HeroType.河伯;
                河伯神通.gameObject.SetActive(true);
                break;
        }
    }

    public void 循环伤害技能(攻击特效Type 攻击特效Type, Vector2 shotPos, Vector2 dir, BigDouble damage, YuanSuType yuanSuType,
        float speed, float 瑶池冰辅助, float 黑暗辅助,bool 女娲电辅助,bool 瑶池神通,bool 妲己神通,bool 女娲神通)
    {
        循环伤害技能 魔法弹 = null;
        switch (攻击特效Type) // 请将“攻击特效类型变量”替换为实际的变量名
        {
            case 攻击特效Type.冰旋风:
                魔法弹 = DequeueOrNull(QueueController.S.冰旋风Queue);
                if (魔法弹 == null)
                {
                    return;
                }
                魔法弹.HeroType=HeroType.老子;
                break;
        }
       
        魔法弹.transform.position = shotPos;
        魔法弹.damage = damage;
        魔法弹.MoveDirection = dir;
        魔法弹.MoveSpeed = speed;
        魔法弹.HeroType = HeroType.老子;
        魔法弹.瑶池冰辅助 = 瑶池冰辅助>0;
        魔法弹.黑暗辅助 = 黑暗辅助>0;
        魔法弹.妲己神通 = 妲己神通;
        魔法弹.女娲神通 = 女娲神通;

        魔法弹.女娲电辅助 = 女娲电辅助;
        魔法弹.瑶池神通 = 瑶池神通;
        魔法弹.gameObject.SetActive(true);
    }


    public void Shot普通魔法弹(攻击特效Type 攻击特效Type,Vector2 shotPos, Vector2 dir, BigDouble damage, float speed,float 瑶池冰辅助,float 黑暗辅助,int 穿透,bool 女娲电辅助,HeroType heroType,bool 瑶池神通,bool 妲己神通,bool 女娲神通,bool 是否神通)
    {
        普通魔法弹带peng 魔法弹 = null;
        try
        {
        switch (攻击特效Type) // 请将“攻击特效类型变量”替换为实际的变量名
        {
            case 攻击特效Type.丹童神通:
                魔法弹 = QueueController.S.丹童神通Queue.Dequeue();
                break;
            case 攻击特效Type.太白金星神通:
                魔法弹 = QueueController.S.太白金星神通Queue.Dequeue();
                break;
            case 攻击特效Type.电魔法弹:
                魔法弹 = QueueController.S.电魔法弹Queue.Dequeue();
                break;
            case 攻击特效Type.黑暗飞箭:
                魔法弹 = QueueController.S.黑暗飞箭Queue.Dequeue();
                break;
            case 攻击特效Type.黑暗剑气:
                魔法弹 = QueueController.S.黑暗剑气Queue.Dequeue();
                break;
            case 攻击特效Type.物理箭:
                魔法弹 = QueueController.S.物理箭Queue.Dequeue();
                break;
            case 攻击特效Type.紫鬼弹:
                魔法弹 = QueueController.S.紫鬼弹Queue.Dequeue();
                break;
            case 攻击特效Type.黑暗花魔法弹:
                魔法弹 = QueueController.S.黑暗花魔法弹Queue.Dequeue();
                break;
            case 攻击特效Type.冰爆气魔法弹:
                魔法弹 = QueueController.S.冰爆气魔法弹Queue.Dequeue();
                break;
            case 攻击特效Type.电龙魔法弹:
                魔法弹 = QueueController.S.电龙魔法弹Queue.Dequeue();
                break;
            case 攻击特效Type.电爆气魔法弹:
                魔法弹 = QueueController.S.电爆气魔法弹Queue.Dequeue();
                break;
            case 攻击特效Type.冰大魔法弹:
                魔法弹 = QueueController.S.冰大魔法弹Queue.Dequeue();
                break;
            case 攻击特效Type.火虎魔法弹:
                魔法弹 = QueueController.S.火虎魔法弹Queue.Dequeue();
                break;
            case 攻击特效Type.黑暗魔法弹:
                魔法弹 = QueueController.S.黑暗魔法弹Queue.Dequeue();
                break;
            case 攻击特效Type.普通火魔法弹:
                魔法弹 = QueueController.S.普通火魔法弹Queue.Dequeue();
                break;
            case 攻击特效Type.冰剑气:
                魔法弹 = QueueController.S.冰剑气Queue.Dequeue();
                break;
        }

       
        魔法弹.transform.position = shotPos;
        魔法弹.damage = damage;
        魔法弹.MoveDirection = dir;
        魔法弹.MoveSpeed = speed;
        魔法弹.HeroType = heroType;
        魔法弹.瑶池冰辅助 = 瑶池冰辅助>0;
        魔法弹.黑暗辅助 = 黑暗辅助>0;
        魔法弹.女娲电辅助 = 女娲电辅助;
        魔法弹.是否神通 = 是否神通;
        魔法弹.瑶池神通 = 瑶池神通;
        魔法弹.妲己神通 = 妲己神通;
        魔法弹.女娲神通 = 女娲神通;
        魔法弹.穿透 = 穿透;
        魔法弹.gameObject.SetActive(true);
        }
        catch
        {
            // 对象池耗尽等异常：跳过这发弹幕即可（纯表现损失）。
            // 绝不能让异常沿调用链上抛到 DOTween 回调——SafeMode 会杀掉整个序列，
            // 英雄的 上场/是否在神通 标志将永久卡死不再出手
        }
    }
    // 英雄静态战斗数据懒加载缓存：字典在 Entrance 出战初始化时已全部填好，战斗内不变
    public 英雄战斗缓存 Get英雄战斗缓存(HeroType heroType)
    {
        if (!英雄战斗缓存Dic.TryGetValue(heroType, out var ctx))
        {
            ctx = new 英雄战斗缓存
            {
                heroType = heroType,
                职业 = HeroConfig.HeroZhiYeDic[heroType],
                技能树 = Get英雄技能树(heroType),
                符文 = Get英雄符文(heroType),
                法器 = Get英雄法器(heroType),
                根基丹药 = Get英雄根基丹药(heroType),
            };
            英雄战斗缓存Dic[heroType] = ctx;
        }
        return ctx;
    }

    public 序列纯显示一次 GetPeng(攻击特效Type type)
    {
        // 后台挂机时不播放命中特效，调用方均已处理 null
        if (!表现层激活) return null;
        switch (type)
        {
            case 攻击特效Type.冰旋风:
            case 攻击特效Type.冰剑气:
                return QueueController.S.冰大魔法弹PengQueue.Count > 0 ? QueueController.S.冰大魔法弹PengQueue.Dequeue() : null;
            case 攻击特效Type.孙悟空棒子:
            case 攻击特效Type.火球:
                return QueueController.S.火虎魔法弹PengQueue.Count > 0 ? QueueController.S.火虎魔法弹PengQueue.Dequeue() : null;
            case 攻击特效Type.电魔法弹:
                return QueueController.S.电魔法弹PengQueue.Count > 0 ? QueueController.S.电魔法弹PengQueue.Dequeue() : null;
            case 攻击特效Type.黑暗飞箭:
                return QueueController.S.黑暗飞箭PengQueue.Count > 0 ? QueueController.S.黑暗飞箭PengQueue.Dequeue() : null;
            case 攻击特效Type.黑暗剑气:
                return QueueController.S.黑暗剑气PengQueue.Count > 0 ? QueueController.S.黑暗剑气PengQueue.Dequeue() : null;
            case 攻击特效Type.物理箭:
                return QueueController.S.物理箭PengQueue.Count > 0 ? QueueController.S.物理箭PengQueue.Dequeue() : null;
            case 攻击特效Type.紫鬼弹:
                return QueueController.S.紫鬼弹PengQueue.Count > 0 ? QueueController.S.紫鬼弹PengQueue.Dequeue() : null;
            case 攻击特效Type.黑暗花魔法弹:
                return QueueController.S.黑暗花魔法弹PengQueue.Count > 0 ? QueueController.S.黑暗花魔法弹PengQueue.Dequeue() : null;
            case 攻击特效Type.冰爆气魔法弹:
                return QueueController.S.冰爆气魔法弹PengQueue.Count > 0 ? QueueController.S.冰爆气魔法弹PengQueue.Dequeue() : null;
            case 攻击特效Type.电龙魔法弹:
            case 攻击特效Type.太白金星神通:
                return QueueController.S.电龙魔法弹PengQueue.Count > 0 ? QueueController.S.电龙魔法弹PengQueue.Dequeue() : null;
            case 攻击特效Type.电爆气魔法弹:
                return QueueController.S.电爆气魔法弹PengQueue.Count > 0 ? QueueController.S.电爆气魔法弹PengQueue.Dequeue() : null;
            case 攻击特效Type.冰大魔法弹:
                return QueueController.S.冰大魔法弹PengQueue.Count > 0 ? QueueController.S.冰大魔法弹PengQueue.Dequeue() : null;
            case 攻击特效Type.火虎魔法弹:
                return QueueController.S.火虎魔法弹PengQueue.Count > 0 ? QueueController.S.火虎魔法弹PengQueue.Dequeue() : null;
            case 攻击特效Type.黑暗魔法弹:
                return QueueController.S.黑暗魔法弹PengQueue.Count > 0 ? QueueController.S.黑暗魔法弹PengQueue.Dequeue() : null;
            case 攻击特效Type.普通火魔法弹:
                return QueueController.S.火虎魔法弹PengQueue.Count > 0 ? QueueController.S.火虎魔法弹PengQueue.Dequeue() : null;
            case 攻击特效Type.丹童神通:
                return QueueController.S.丹童神通PengQueue.Count > 0 ? QueueController.S.丹童神通PengQueue.Dequeue() : null;
            default:
                return null;
        }
    }
    
    public void 普通魔法弹Hide(普通魔法弹带peng 普通魔法弹带peng, 攻击特效Type type, GameObject gameObject)
    {
        switch (type) {
            case 攻击特效Type.太白金星神通:
                QueueController.S.太白金星神通Queue.Enqueue(普通魔法弹带peng);
                break;
            case 攻击特效Type.丹童神通:
                QueueController.S.丹童神通Queue.Enqueue(普通魔法弹带peng);
                break;
            case 攻击特效Type.电魔法弹:
                QueueController.S.电魔法弹Queue.Enqueue(普通魔法弹带peng);
                break;
            case 攻击特效Type.黑暗飞箭:
                QueueController.S.黑暗飞箭Queue.Enqueue(普通魔法弹带peng);
                break;
            case 攻击特效Type.黑暗剑气:
                QueueController.S.黑暗剑气Queue.Enqueue(普通魔法弹带peng);
                break;
            case 攻击特效Type.物理箭:
                QueueController.S.物理箭Queue.Enqueue(普通魔法弹带peng);
                break;
            case 攻击特效Type.紫鬼弹:
                QueueController.S.紫鬼弹Queue.Enqueue(普通魔法弹带peng);
                break;
            case 攻击特效Type.黑暗花魔法弹:
                QueueController.S.黑暗花魔法弹Queue.Enqueue(普通魔法弹带peng);
                break;
            case 攻击特效Type.冰爆气魔法弹:
                QueueController.S.冰爆气魔法弹Queue.Enqueue(普通魔法弹带peng);
                break;
            case 攻击特效Type.电龙魔法弹:
                QueueController.S.电龙魔法弹Queue.Enqueue(普通魔法弹带peng);
                break;
            case 攻击特效Type.电爆气魔法弹:
                QueueController.S.电爆气魔法弹Queue.Enqueue(普通魔法弹带peng);
                break;
            case 攻击特效Type.冰大魔法弹:
                QueueController.S.冰大魔法弹Queue.Enqueue(普通魔法弹带peng);
                break;
            case 攻击特效Type.火虎魔法弹:
                QueueController.S.火虎魔法弹Queue.Enqueue(普通魔法弹带peng);
                break;
            case 攻击特效Type.黑暗魔法弹:
                QueueController.S.黑暗魔法弹Queue.Enqueue(普通魔法弹带peng);
                break;
            case 攻击特效Type.普通火魔法弹:
                QueueController.S.普通火魔法弹Queue.Enqueue(普通魔法弹带peng);
                break;
            case 攻击特效Type.冰剑气:
                QueueController.S.冰剑气Queue.Enqueue(普通魔法弹带peng);
                break;
            case 攻击特效Type.None:
            default:
                // None 或未知类型不处理，或者可加入默认逻辑
                break;
        }
        gameObject.SetActive(false);
    }
    
    public void 序列纯显示一次Hide(序列纯显示一次 序列纯显示一次, PengType type, GameObject gameObject)
    {
        switch (type)
        {
            case PengType.丹童神通Peng:
                QueueController.S.丹童神通PengQueue.Enqueue(序列纯显示一次);
                break;
            case PengType.电魔法弹Peng:
                QueueController.S.电魔法弹PengQueue.Enqueue(序列纯显示一次);
                break;
            case PengType.黑暗飞箭Peng:
                QueueController.S.黑暗飞箭PengQueue.Enqueue(序列纯显示一次);
                break;
            case PengType.黑暗剑气Peng:
                QueueController.S.黑暗剑气PengQueue.Enqueue(序列纯显示一次);
                break;
            case PengType.物理箭Peng:
                QueueController.S.物理箭PengQueue.Enqueue(序列纯显示一次);
                break;
            case PengType.紫鬼弹Peng:
                QueueController.S.紫鬼弹PengQueue.Enqueue(序列纯显示一次);
                break;
            case PengType.黑暗花魔法弹Peng:
                QueueController.S.黑暗花魔法弹PengQueue.Enqueue(序列纯显示一次);
                break;
            case PengType.冰爆气魔法弹Peng:
                QueueController.S.冰爆气魔法弹PengQueue.Enqueue(序列纯显示一次);
                break;
            case PengType.电龙魔法弹Peng:
                QueueController.S.电龙魔法弹PengQueue.Enqueue(序列纯显示一次);
                break;
            case PengType.电爆气魔法弹Peng:
                QueueController.S.电爆气魔法弹PengQueue.Enqueue(序列纯显示一次);
                break;
            case PengType.冰大魔法弹Peng:
                QueueController.S.冰大魔法弹PengQueue.Enqueue(序列纯显示一次);
                break;
            case PengType.火虎魔法弹Peng:
                QueueController.S.火虎魔法弹PengQueue.Enqueue(序列纯显示一次);
                break;
            case PengType.黑暗魔法弹Peng:
                QueueController.S.黑暗魔法弹PengQueue.Enqueue(序列纯显示一次);
                break;
            
            default:
                // 可选的默认处理，比如抛出异常或忽略
                break;
        }
        gameObject.SetActive(false);
    }
    
    public void Spine纯显示一次Hide(Spine纯显示一次 Spine纯显示一次,特效Type type,GameObject gameObject)
    {
        switch (type)
        {
            case 特效Type.普通怪死亡:
                QueueController.S.普通怪死亡Queue.Enqueue(Spine纯显示一次);
                break;
            case 特效Type.精英怪死亡:
                QueueController.S.精英怪死亡Queue.Enqueue(Spine纯显示一次);
                break;
            case 特效Type.首领怪死亡:
                QueueController.S.首领怪死亡Queue.Enqueue(Spine纯显示一次);
                break;
        }
        gameObject.SetActive(false);
    }
    /// <summary>
    /// 战斗开场快照：全局元素/职业乘区、体质总属性、城墙血量整场战斗不变，只抓一次。
    /// 进场帧单例可能被销毁重建（对象池预热提前创建，此时 FightScene 还没 loaded，Awake 走自毁分支，
    /// 而 Destroy 到帧末才生效，Entrance.InitRenWu 会把数据写进这个即将销毁的旧实例），
    /// 新实例只跑 Awake，InitRenWu 里那批出战数据会整场丢失。
    /// 因此出战全局乘区也放进这里整体重算（见 初始化全局战斗乘区），实例重建后可自愈；
    /// Entrance.Start 在 InitRenWu 之后（数据已就绪）再调一次覆盖。
    /// </summary>
    public void 初始化战斗属性()
    {
        当前神通能量 = 属性config.总属性.神通最大值;
        物理伤害 = 属性config.总属性.物理伤害增幅;
        冰霜伤害 = 属性config.总属性.冰霜伤害增幅;
        火焰伤害 = 属性config.总属性.火焰伤害增幅;
        雷电伤害 = 属性config.总属性.雷电伤害增幅;
        黑暗伤害 = 属性config.总属性.黑暗伤害增幅;
        射手伤害 = 属性config.总属性.射手增幅;
        战士伤害 = 属性config.总属性.战士增幅;
        控制伤害 = 属性config.总属性.控制增幅;
        法师伤害 = 属性config.总属性.法师增幅;
        // 城墙最大生命值/体质属性整场战斗不变，缓存一次供 Hurt 热路径直接读
        缓存城墙最大生命值 = 城墙Config.Get城墙最大生命值();
        缓存体质总属性 = 体质Config.当前体质总属性;
        涅槃次数 = 城墙Config.涅槃次数;
        // 数据未就绪时不要用 0 覆盖，等 Entrance.Start 用就绪数据再校准
        if (缓存城墙最大生命值 > 0)
        {
            城墙当前生命值 = 缓存城墙最大生命值;
            城墙护盾值 = (float)(城墙Config.开局护盾值 / 100f * 缓存城墙最大生命值);
        }
        初始化全局战斗乘区();
    }

    /// <summary>
    /// 出战全局乘区：领主攻击/暴击、战斗丹药、出战元素与职业计数、不同元素/职业个数、
    /// 献祭增伤、众仙总伤害。全部整体重算后赋值（不累加），
    /// Hurt 热路径仍只读字段，实例被销毁重建时也不会丢乘区。
    /// </summary>
    public void 初始化全局战斗乘区()
    {
        var (ok, pd) = PlayerData.TryGet();
        if (!ok || pd == null) return;

        领主总攻击力 = 属性config.总属性.总攻击力;
        领主暴击率 = 属性config.总属性.暴击率 * 100;

        战斗丹药属性 = 丹药Config.Get战斗丹药属性();
        丹药物理伤害 = 战斗丹药属性.物理伤害;
        丹药黑暗伤害 = 战斗丹药属性.黑暗伤害;
        丹药火焰伤害 = 战斗丹药属性.火焰伤害;
        丹药雷电伤害 = 战斗丹药属性.雷电伤害;
        丹药冰霜伤害 = 战斗丹药属性.冰霜伤害;
        丹药战士伤害 = 战斗丹药属性.战士伤害;
        丹药法师伤害 = 战斗丹药属性.法师伤害;
        丹药控制伤害 = 战斗丹药属性.控制伤害;
        丹药射手伤害 = 战斗丹药属性.射手伤害;
        丹药最终伤害 = 战斗丹药属性.最终伤害;

        出战元素个数[YuanSuType.冰] = 0;
        出战元素个数[YuanSuType.黑暗] = 0;
        出战元素个数[YuanSuType.火] = 0;
        出战元素个数[YuanSuType.物理] = 0;
        出战元素个数[YuanSuType.电] = 0;
        出战职业个数[ZhiYeType.射手] = 0;
        出战职业个数[ZhiYeType.战士] = 0;
        出战职业个数[ZhiYeType.控制] = 0;
        出战职业个数[ZhiYeType.法师] = 0;
        出战职业个数[ZhiYeType.辅助] = 0;
        献祭英雄列表.Clear();
        不同元素个数 = 0;
        不同职业个数 = 0;
        // 分裂/穿透数量、元始火球数量同样只在 InitRenWu 里算过一次，
        // 实例被销毁重建后会归 0（元始没火球、通天只射 1 发），这里一并重算
        丹童分裂数量 = 0;
        丹童穿透数量 = 0;
        太白金星分裂数量 = 0;
        太白金星穿透数量 = 0;
        月老分裂数量 = 0;
        月老穿透数量 = 0;
        多闻天王分裂数量 = 0;
        多闻天王穿透数量 = 0;
        杨戬分裂数量 = 0;
        杨戬穿透数量 = 0;
        后羿分裂数量 = 0;
        后羿穿透数量 = 0;
        云霄分裂数量 = 0;
        云霄穿透数量 = 0;
        通天分裂数量 = 0;
        通天穿透数量 = 0;
        元始数量 = 0;

        int 编队 = pd.当前出战编队 - 1;
        if (编队 >= 0 && 编队 < pd.出战英雄List.Count)
        {
            int index = 1;
            foreach (var hero in pd.出战英雄List[编队])
            {
                if (hero != HeroType.None)
                {
                    float 献祭 = Get英雄符文(hero).献祭自身加强相邻英雄;
                    if (献祭 > 0)
                    {
                        // 献祭英雄不上场，也不计入元素/职业个数
                        献祭英雄列表.Add(new 献祭属性() { index = index, count = 献祭 });
                        index++;
                        continue;
                    }
                    if (HeroConfig.HeroZhiYeDic.TryGetValue(hero, out var 职业属性))
                    {
                        switch (职业属性.yuanSuType)
                        {
                            case YuanSuType.冰: 出战元素个数[YuanSuType.冰]++; break;
                            case YuanSuType.黑暗: 出战元素个数[YuanSuType.黑暗]++; break;
                            case YuanSuType.火: 出战元素个数[YuanSuType.火]++; break;
                            case YuanSuType.物理: 出战元素个数[YuanSuType.物理]++; break;
                            case YuanSuType.电: 出战元素个数[YuanSuType.电]++; break;
                        }
                        switch (职业属性.zhiYeType)
                        {
                            case ZhiYeType.射手: 出战职业个数[ZhiYeType.射手]++; break;
                            case ZhiYeType.战士: 出战职业个数[ZhiYeType.战士]++; break;
                            case ZhiYeType.控制: 出战职业个数[ZhiYeType.控制]++; break;
                            case ZhiYeType.法师: 出战职业个数[ZhiYeType.法师]++; break;
                            case ZhiYeType.辅助: 出战职业个数[ZhiYeType.辅助]++; break;
                        }
                        switch (hero)
                        {
                            case HeroType.丹童:
                                丹童分裂数量 = Get丹童分裂数量();
                                丹童穿透数量 = Get丹童穿透数量();
                                break;
                            case HeroType.太白金星:
                                太白金星分裂数量 = Get太白金星分裂数量();
                                太白金星穿透数量 = Get太白金星穿透数量();
                                break;
                            case HeroType.月老:
                                月老分裂数量 = Get月老分裂数量();
                                月老穿透数量 = Get月老穿透数量();
                                break;
                            case HeroType.多闻天王:
                                多闻天王分裂数量 = Get多闻天王分裂数量();
                                多闻天王穿透数量 = Get多闻天王穿透数量();
                                break;
                            case HeroType.杨戬:
                                杨戬分裂数量 = Get杨戬分裂数量();
                                杨戬穿透数量 = Get杨戬穿透数量();
                                break;
                            case HeroType.后羿:
                                后羿分裂数量 = Get后羿分裂数量();
                                后羿穿透数量 = Get后羿穿透数量();
                                break;
                            case HeroType.云霄:
                                云霄分裂数量 = Get云霄分裂数量();
                                云霄穿透数量 = Get云霄穿透数量();
                                break;
                            case HeroType.通天:
                                通天分裂数量 = Get通天分裂数量();
                                通天穿透数量 = Get通天穿透数量();
                                break;
                            case HeroType.元始:
                                元始数量 = 英雄星级属性.元始攻击数量 + (int)Get英雄技能树(hero).元始火种个数;
                                break;
                        }
                    }
                }
                index++;
            }
        }
        foreach (var item in 出战元素个数)
            if (item.Value > 0) 不同元素个数++;
        foreach (var item in 出战职业个数)
            if (item.Value > 0) 不同职业个数++;
        for (int i = 1; i <= 5; i++)
        {
            float value = 0;
            foreach (var item in 献祭英雄列表)
                if (item.index == i - 1 || item.index == i + 1) value += item.count;
            献祭英雄增加伤害[i] = value;
        }
        技能树总所有英雄伤害 = 0;
        foreach (var item in HeroConfig.HeroNameDic)
            技能树总所有英雄伤害 += 英雄技能树Config.Get英雄技能树属性(item.Key).增加所有英雄伤害;
    }

    public void 重置场景()
    {
        英雄辅助印记数量.Clear();
        当前神通能量 = 属性config.总属性.神通最大值;
        关卡游戏时长 = 0;
        foreach (var item in 当前英雄伤害Dic)
        {
            item.Value.总伤害 = 0;
            item.Value.技能伤害 = 0;
            item.Value.神通伤害 = 0;
        }
        免疫护盾次数 = 0;
        涅槃次数 = 0;
        当前冰冻间隔 = 0;
        城墙无敌Time = 0;
        城墙当前生命值 = 缓存城墙最大生命值;
        城墙护盾值 = (float)(城墙Config.开局护盾值 / 100f * 缓存城墙最大生命值);
        总杀怪增伤 = 0;
        NormalMonsterCount = 0;
        EliteMonsterCount = 0;
        KillMonsterCount = 0;
        战斗结束 = false;
        // 原地重开（重复挑战）不会重载 FightScene，血条不会走 Entrance.Start 初始化，
        // 必须主动通知刷新，否则血条仍停在上一次战斗结束时的血量
        ObserverModuleManager.S.SendEvent("刷新城墙血条");
        // 临时诊断：原地重置后连续几帧打印帧首/画布刷新，定位崩溃发生在哪一步
        QueueController.诊断剩余帧 = 6;
        Debug.Log("[诊断] 重置场景 结束 frame=" + Time.frameCount);
    }

    public void CreateNormalMonster()
    {
        // 对象池耗尽（怪未及时回收等）时跳过本次生成，避免每帧抛异常
        if (QueueController.S.普通怪Queue.Count == 0) return;
        if (QueueController.诊断剩余帧 > 0) Debug.Log("[诊断] CreateNormalMonster 开始 frame=" + Time.frameCount);
        float x = 10f;
        float y = Random.Range(-4f, 4f);
        var monster=QueueController.S.普通怪Queue.Dequeue();
        NormalMonsterCount++; // Dequeue 成功才扣配额：与精英怪写法对齐，池空跳过不烧配额
        当前怪物Set.Add(monster);
        monster.transform.position = new Vector3(x,y,0);
        List<MonsterTypeName> list = null;
        if (LevelConfig.当前关卡类型 == 关卡类型.主线关卡)
        {
            list = LevelConfig.LevelMonsterDic[LevelConfig.当前主线关卡Type];
        }
        else if (LevelConfig.当前关卡类型 == 关卡类型.洞天秘境)
        {
            list = LevelConfig.洞天MonsterDic[PlayerData.S.当前轮回境界];
        }else if (LevelConfig.当前关卡类型 == 关卡类型.远古遗迹)
        {
            list = 神物Config.遗迹怪物列表[LevelConfig.当前神物Type];
        }else if (LevelConfig.当前关卡类型 == 关卡类型.符文之地)
        {
            list = 符文之地Config.符文之地怪物列表[LevelConfig.当前符文之地Type];
        }
        int random=Random.Range(0,2);
        monster.MonsterTypeName = list[random];
        if (QueueController.诊断剩余帧 > 0) Debug.Log("[诊断] 激活怪物 前 frame=" + Time.frameCount + " type=" + monster.MonsterTypeName);
        monster.gameObject.SetActive(true);
        if (QueueController.诊断剩余帧 > 0) Debug.Log("[诊断] 激活怪物 后 frame=" + Time.frameCount);
    }
    
    public void CreateEliteMonster()
    {
        if (LevelConfig.当前关卡类型==关卡类型.主线关卡&&LevelConfig.当前主线关卡Type <= 主线关卡Type.水帘洞)
        {
            return;
        }
        if (LevelConfig.当前关卡类型==关卡类型.洞天秘境&&PlayerData.S.当前轮回境界 < JingJieType.筑基)
        {
            return;
        }
        // 对象池耗尽时跳过本次生成，避免每帧抛异常
        if (QueueController.S.精英怪Queue.Count == 0) return;
        EliteMonsterCount++;
        float x = 10f;
        float y = Random.Range(-4f, 4f);
        var monster=QueueController.S.精英怪Queue.Dequeue();
        当前怪物Set.Add(monster);
        monster.transform.position = new Vector3(x,y,0);
        List<MonsterTypeName> list = null;
        if (LevelConfig.当前关卡类型 == 关卡类型.主线关卡)
        {
            list = LevelConfig.LevelMonsterDic[LevelConfig.当前主线关卡Type];
        }
        else if (LevelConfig.当前关卡类型 == 关卡类型.洞天秘境)
        {
            list = LevelConfig.洞天MonsterDic[PlayerData.S.当前轮回境界];
        }else if (LevelConfig.当前关卡类型 == 关卡类型.远古遗迹)
        {
            list = 神物Config.遗迹怪物列表[LevelConfig.当前神物Type];
        }  else if (LevelConfig.当前关卡类型 == 关卡类型.符文之地)
        {
            list = 符文之地Config.符文之地怪物列表[LevelConfig.当前符文之地Type];
        }         
        monster.MonsterTypeName = list[2];
        monster.gameObject.SetActive(true);
    }
    
    public void CreateBossMonster()
    {
        if (LevelConfig.当前关卡类型==关卡类型.主线关卡&&LevelConfig.当前主线关卡Type <= 主线关卡Type.五行山)
        {
            return;
        }
        if (LevelConfig.当前关卡类型==关卡类型.洞天秘境&&PlayerData.S.当前轮回境界<JingJieType.金丹)
        {
            return;
        }
        // 对象池耗尽时跳过，避免抛异常且空播首领出现事件
        if (QueueController.S.首领怪Queue.Count == 0) return;
        ObserverModuleManager.S.SendEvent("首领出现");
        ObserverModuleManager.S.SendEvent("播放人物音效",战斗音效Type.首领出现);
        float x = 10f;
        float y = 0;
        var monster=QueueController.S.首领怪Queue.Dequeue();
        当前怪物Set.Add(monster);
        monster.transform.position = new Vector3(x,y,0);
        List<MonsterTypeName> list = null;
        if (LevelConfig.当前关卡类型 == 关卡类型.主线关卡)
        {
            list = LevelConfig.LevelMonsterDic[LevelConfig.当前主线关卡Type];
        }
        else if (LevelConfig.当前关卡类型 == 关卡类型.洞天秘境)
        {
            list = LevelConfig.洞天MonsterDic[PlayerData.S.当前轮回境界];
        }   else if (LevelConfig.当前关卡类型 == 关卡类型.远古遗迹)
        {
            list = 神物Config.遗迹怪物列表[LevelConfig.当前神物Type];
        }      else if (LevelConfig.当前关卡类型 == 关卡类型.符文之地)
        {
            list = 符文之地Config.符文之地怪物列表[LevelConfig.当前符文之地Type];
        }      
        monster.MonsterTypeName = list[3];
        monster.gameObject.SetActive(true);
    }

    protected override void Awake()
    {
        Debug.Log("[诊断] FightController.Awake 开始 frame=" + Time.frameCount + " scene=" + gameObject.scene.name);
        // XSingleton.S 在找不到实例时会自动 new GameObject，战斗对象的 DOTween 延迟回调等
        // 可能在回到 UIScene 后误访问 FightController.S，从而在 UIScene 里凭空创建一个
        // FightController（会刷怪、弹伤害数字，且下次进战斗变成双实例、残留旧怪）。
        // 合法实例只可能存在于 FightScene。注意进场瞬间 FightScene 已加载但还没被设为
        // active scene（LoadWindow 在场景激活后才 SetActiveScene），此时 new GameObject 会
        // 落在 LoadScene/UIScene 下。若直接自毁，Entrance.InitRenWu 写进去的
        // 英雄技能树属性/英雄符文属性等全部随该实例一起销毁，下一帧单例重建为空字典，
        // 人物item.Update 就会 KeyNotFoundException（'盘古'等）。
        // 因此：FightScene 已加载就把实例挪进去保留状态，只有对方场景已卸载才自毁。
        if (gameObject.scene.name != "FightScene")
        {
            Scene fightScene = SceneManager.GetSceneByName("FightScene");
            if (fightScene.IsValid() && fightScene.isLoaded)
            {
                SceneManager.MoveGameObjectToScene(gameObject, fightScene);
            }
            else
            {
                // Destroy 要到帧末才生效，同一帧后续 FightController.S 仍会拿到这个空壳实例
                // （乘区全 0、缓存体质总属性为 null，受击链路会直接 NRE），先填一处最小可用值
                缓存体质总属性 = 体质Config.当前体质总属性;
                Destroy(gameObject);
                return;
            }
        }

        // 清理上一次退出战斗时漏网、残留在 UIScene/DontDestroyOnLoad 的 FightController
        foreach (var other in FindObjectsOfType<FightController>())
        {
            if (other != this && other.gameObject.scene.name != "FightScene")
                Destroy(other.gameObject);
        }

        base.Awake();
        // 进战斗必然先切活跃场景，静态字段跨场景存活，这里兜底重置
        表现层激活 = true;
        补齐英雄战斗数据();
        // 字段初始化器里不能调单例/Config(构造函数阶段禁止 FindObjectOfType),挪到 Awake
        初始化战斗属性();
        ObserverModuleManager.S.RegisterEvent("关卡重置",重置关卡);

        ObserverModuleManager.S.RegisterEvent("刷新主页面",游戏时长);
        Debug.Log("[诊断] FightController.Awake 结束 frame=" + Time.frameCount);
    }

    public void 重置关卡(object[] obj)
    {
        重置场景();
    }
    private void OnDestroy()
    {
        ObserverModuleManager.S.UnRegisterEvent("关卡重置",重置关卡);
        ObserverModuleManager.S.UnRegisterEvent("刷新主页面",游戏时长);
    }

    public void 游戏时长(object[] obj)
    {
        关卡游戏时长++;
    }

    public void 冰冻所有怪物()
    {
        foreach (var item in 当前怪物Set)
        {
            item.冰冻time = 城墙Config.冰冻时间;
        }
    }
    private void Update()
    {
        // 每帧一次原生调用，给所有表现层热路径提供 O(1) 开关
        表现层激活 = SceneManager.GetActiveScene() == gameObject.scene;
        当前英雄之间神通间隔时间+=Time.deltaTime;
        当前伤害面板刷新时间+=Time.deltaTime;
        免疫护盾间隔时间 += Time.deltaTime;
        每段时间护盾间隔时间 += Time.deltaTime;
        无敌间隔Time+=Time.deltaTime;
        每秒回血Time+=Time.deltaTime;
        城墙无敌Time-=Time.deltaTime;
        当前创建普通怪物时间+=Time.deltaTime;
        当前冰冻间隔+=Time.deltaTime;
        if (当前伤害面板刷新时间 > 伤害面板刷新间隔)
        {
            当前伤害面板刷新时间 = 0;
            刷新伤害面板();
        }
        if (免疫护盾间隔时间 > 城墙Config.免疫护盾间隔时间)
        {
            免疫护盾间隔时间 = 0;
            免疫护盾次数++;
        }
        if (每秒回血Time > 1)
        {
            当前神通能量 += 属性config.总属性.神通能量恢复速度;
            当前神通能量 = Math.Min(属性config.总属性.神通最大值, 当前神通能量);
            每秒回血Time = 0;
            BigDouble 回血值 = 城墙Config.每秒回血值/ 100f * 缓存城墙最大生命值;
            BigDouble value = 缓存城墙最大生命值 - 城墙当前生命值;
            if (value == 0)
            {
                return;
            }
            BigDouble 真实回血值 = 0;
            if (value > 回血值)
            {
                真实回血值 = 回血值;
            }
            else
            {
                真实回血值 = value;
            }

            if (真实回血值 > 0)
            {
                Show伤害数字(真实回血值,YuanSuType.None,new Vector2(-5,0),true);
                城墙当前生命值 += 真实回血值;
                城墙当前生命值 = BigDouble.Min(缓存城墙最大生命值, 城墙当前生命值);
                ObserverModuleManager.S.SendEvent("设置护盾");
            }
        }
        if (每段时间护盾间隔时间 > 城墙Config.护盾间隔时间)
        {
            每段时间护盾间隔时间 = 0;
            城墙护盾值 += (float)(缓存城墙最大生命值 * 城墙Config.每段时间护盾值 / 100f);
            ObserverModuleManager.S.SendEvent("设置护盾");
        }
        if (无敌间隔Time > 城墙Config.无敌间隔时间)
        {
            无敌间隔Time = 0;
            if (城墙无敌Time > 0)
            {
                城墙无敌Time += 城墙Config.无敌时间;
            }
            else
            {
                城墙无敌Time = 城墙Config.无敌时间;
            }
        }
        if (当前冰冻间隔 >= 城墙Config.冰冻间隔)
        {
            当前冰冻间隔 = 0;
            冰冻所有怪物();
        }

        float 普通怪物Time = 1;
        int 普通怪物最大数量 = 100;
        if (LevelConfig.当前关卡类型==关卡类型.主线关卡)
        {
            普通怪物Time = LevelConfig.LevelInfos[LevelConfig.当前主线关卡Type].CreateNormalMonsterTime;
            普通怪物最大数量=LevelConfig.LevelInfos[LevelConfig.当前主线关卡Type].NormalMonsterCount;
            if (LevelConfig.当前主线关卡Type == 主线关卡Type.混沌虚空)
            {
                普通怪物Time = LevelConfig.LevelInfos[主线关卡Type.混沌虚空].CreateNormalMonsterTime-(int)(LevelConfig.战斗混沌虚空层数 / 10) * 0.1f;
                普通怪物Time = MathF.Max(0.15f, 普通怪物Time);
            }
        }else if (LevelConfig.当前关卡类型 == 关卡类型.洞天秘境)
        {
            普通怪物Time = LevelConfig.洞天LevelInfos[new 洞天关卡Item(){JingJieType = PlayerData.S.当前轮回境界,qualityType = LevelConfig.当前洞天QualityType}].CreateNormalMonsterTime;
            普通怪物最大数量=LevelConfig.洞天LevelInfos[new 洞天关卡Item(){JingJieType = PlayerData.S.当前轮回境界,qualityType = LevelConfig.当前洞天QualityType}].NormalMonsterCount;
        }
        else if (LevelConfig.当前关卡类型 == 关卡类型.远古遗迹)
        {
            普通怪物Time = 神物Config.遗迹关卡信息Dic[LevelConfig.当前神物Type].CreateNormalMonsterTime;
            普通怪物最大数量=神物Config.遗迹关卡信息Dic[LevelConfig.当前神物Type].NormalMonsterCount;
        }else if (LevelConfig.当前关卡类型 == 关卡类型.符文之地)
        {
            普通怪物Time = 符文之地Config.符文之地信息Dic[LevelConfig.当前符文之地Type].CreateNormalMonsterTime;
            普通怪物最大数量=符文之地Config.符文之地信息Dic[LevelConfig.当前符文之地Type].NormalMonsterCount;
        }
        // 战斗结束（胜利/失败）后停止刷怪：挂机时胜利后仍无限出怪被击杀，
        // 每杀触发胜利检查+事件链，整晚托管分配碎片化堆积导致返回战斗时 OOM 闪退
        if (!战斗结束 && 当前创建普通怪物时间 >= 普通怪物Time&&NormalMonsterCount<普通怪物最大数量)
        {
            // 配额在 CreateNormalMonster 内部 Dequeue 成功后才扣：
            // 原来先 ++ 再生成，对象池空时生成被跳过但配额白扣，
            // 本关实出怪数 < 配额 → 击杀永远凑不够总数 → 不出怪也不胜利，卡死
            CreateNormalMonster();
            当前创建普通怪物时间 = 0;
        }
    }

    // 伤害数字池保护：池空直接跳过（纯表现，不影响伤害），每帧总量封顶防止 AOE 同帧打爆对象池
    private int _伤害数字帧标记 = -1;
    private int _伤害数字本帧数量;
    private const int _每帧伤害数字上限 = 40;

    // 参数改传 BigDouble：拦截判断发生在字符串格式化之前，
    // 后台挂机时连 格式化数字 的分配都不会产生
    public void Show伤害数字(BigDouble 最终伤害, YuanSuType yuanSuType,Vector2 pos,bool is回血=false,bool is暴击=false)
    {
        if (QueueController.诊断剩余帧 > 0) Debug.Log("[诊断] Show伤害数字 frame=" + Time.frameCount + " 伤害=" + 最终伤害 + " 回血=" + is回血);
        // 后台挂机时跳过伤害数字，避免海量字符串格式化造成托管堆碎片化
        if (!表现层激活||!PlayerData.S.显示伤害数字) return;
        if (QueueController.S.伤害数字Queue.Count == 0) return;
        if (_伤害数字帧标记 != Time.frameCount)
        {
            _伤害数字帧标记 = Time.frameCount;
            _伤害数字本帧数量 = 0;
        }
        if (_伤害数字本帧数量 >= _每帧伤害数字上限) return;
        _伤害数字本帧数量++;
        var item=QueueController.S.伤害数字Queue.Dequeue();
        item.在池中 = false;
        item.text = PlayerData.S.格式化数字(最终伤害);
        item.is回血 = is回血;
        item.is暴击 = is暴击;
        item.YuanSuType = yuanSuType;
        item.transform.position = pos;
        item.gameObject.SetActive(true);
    }
    
    
    public int Get丹童穿透数量()
    {
        int value = 0;
        value += (int)英雄技能树属性[HeroType.丹童].射手穿透;
        return value;
    }
    public int Get太白金星穿透数量()
    {
        int value = 0;
        value += (int)英雄技能树属性[HeroType.太白金星].射手穿透;
        return value;
    }
    
    public int Get多闻天王穿透数量()
    {
        int value = 0;
        value += (int)英雄技能树属性[HeroType.多闻天王].射手穿透;
        return value;
    }
    
    public int Get月老穿透数量()
    {
        int value = 0;
        value += (int)英雄技能树属性[HeroType.月老].射手穿透;
        return value;
    }
    
    public int Get杨戬穿透数量()
    {
        int value = 1;
        value += (int)英雄技能树属性[HeroType.杨戬].射手穿透;
        return value;
    }
    
    public int Get后羿穿透数量()
    {
        int value = 1;
        value += (int)英雄技能树属性[HeroType.后羿].射手穿透;
        return value;
    }
    
    public int Get云霄穿透数量()
    {
        return 100;
    }
    
    public int Get通天穿透数量()
    {
        int value = 2;
        value += (int)英雄技能树属性[HeroType.通天].射手穿透;
        return value;
    }
    
    
    
    public int Get丹童分裂数量()
    {
        int value = 0;
        value += (int)英雄技能树属性[HeroType.丹童].射手分裂;
        return value;
    }
    public int Get太白金星分裂数量()
    {
        int value = 0;
        value += (int)英雄技能树属性[HeroType.太白金星].射手分裂;
        return value;
    }
    
    public int Get多闻天王分裂数量()
    {
        int value = 0;
        value += (int)英雄技能树属性[HeroType.多闻天王].射手分裂;
        return value;
    }
    
    public int Get月老分裂数量()
    {
        int value = 0;
        value += (int)英雄技能树属性[HeroType.月老].射手分裂;
        return value;
    }
    
    public int Get杨戬分裂数量()
    {
        int value = 0;
        value += (int)英雄技能树属性[HeroType.杨戬].射手分裂;
        return value;
    }
    
    public int Get后羿分裂数量()
    {
        int value = 1;
        value += (int)英雄技能树属性[HeroType.后羿].射手分裂;
        return value;
    }
    
    public int Get云霄分裂数量()
    {
        return 0;
    }
    
    public int Get通天分裂数量()
    {
        int value = 1;
        value += (int)英雄技能树属性[HeroType.通天].射手分裂;
        return value;
    }
}
