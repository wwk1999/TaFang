using System.Collections.Generic;

namespace Config
{
    public class HeroData
    {
        public int 技能点;
        public int 神通等级;
        public int Level;
        public int 元神;
        public bool 派遣;
        public 功法Type 功法Type;
        public int 功法等级;
        public float  功法经验;
        public int 功法星级;
        public int 境界;
        public 法器 武器 = null;
        public 法器 衣服 = null;
        public 法器 头盔 = null;
        public 法器 鞋子 = null;
        public 灵兽 灵兽 = null;
    }

    public class HeroZhiYeYuanSu
    {
        public ZhiYeType zhiYeType;
        public YuanSuType yuanSuType;
    }

    public enum YuanSuType
    {
        None,
        冰,
        物理,
        火,
        黑暗,
        电
    }

    public enum ZhiYeType
    {
        None,
        战士,
        射手,
        辅助,
        控制,
        法师,
    }


    public enum HeroType
    {
        None,
        丹童,
        土地,
        河伯,
        瑶池仙女,

        石敢当,
        玄女,
        龟丞相,
        太白金星,

        多闻天王,
        广目天王,
        雷震子,
        月老,

        嫦娥,
        杨戬,
        妲己,
        牛魔王,

        哪吒,
        孙悟空,
        碧霄,
        琼霄,

        羲和,
        常羲,
        后羿,
        云霄,
        
        女娲,
        老子,
        通天,
        元始,

        鸿钧,
        盘古
    }

    public class HeroExp
    {
        public int 元神;
        public int Exp;
    }

    public class HeroSkill
    {
        public List<攻击特效Type> 攻击特效List;
        public List<PengType> PengList;
    }

    public class 英雄神通配置Item
    {
        public float cd;
        public float 能量;
        public float damage;
        public string name;
    }
    
    
    public class HeroConfig
    {
        public static string Get多语言职业(ZhiYeType zhiye)
        {
            if (多语言职业名Dic.TryGetValue(zhiye, out var key)) return 取多语言(key);
            return Get职业Name(zhiye) ?? "";
        }

        public static string Get多语言元素(YuanSuType yuanSuType)
        {
            switch (yuanSuType)
            {
                case YuanSuType.火: return "<color=red>" + 取多语言(元素名_火) + "</color>";
                case YuanSuType.冰: return "<color=blue>" + 取多语言(元素名_冰) + "</color>";
                case YuanSuType.黑暗: return "<color=purple>" + 取多语言(元素名_黑暗) + "</color>";
                case YuanSuType.物理: return "<color=grey>" + 取多语言(元素名_物理) + "</color>";
                case YuanSuType.电: return "<color=yellow>" + 取多语言(元素名_电) + "</color>";
            }

            return null;
        }

        private static readonly 语言Key 元素名_火 = new 语言Key(){ 简体中文="火焰", 繁体中文="火焰", 英文="Fire", 日文="火炎", 韩文="화염", 泰文="เพลิง" };
        private static readonly 语言Key 元素名_冰 = new 语言Key(){ 简体中文="冰霜", 繁体中文="冰霜", 英文="Frost", 日文="氷霜", 韩文="빙상", 泰文="น้ำแข็ง" };
        private static readonly 语言Key 元素名_黑暗 = new 语言Key(){ 简体中文="黑暗", 繁体中文="黑暗", 英文="Darkness", 日文="闇", 韩文="암흑", 泰文="ความมืด" };
        private static readonly 语言Key 元素名_物理 = new 语言Key(){ 简体中文="物理", 繁体中文="物理", 英文="Physical", 日文="物理", 韩文="물리", 泰文="กายภาพ" };
        private static readonly 语言Key 元素名_电 = new 语言Key(){ 简体中文="雷电", 繁体中文="雷電", 英文="Lightning", 日文="雷電", 韩文="뇌전", 泰文="สายฟ้า" };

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

        public static Dictionary<ZhiYeType, 语言Key> 多语言职业名Dic = new Dictionary<ZhiYeType, 语言Key>()
        {
            { ZhiYeType.战士, new 语言Key(){ 简体中文 = "战士", 繁体中文 = "戰士", 英文 = "Warrior", 日文 = "戦士", 韩文 = "전사", 泰文 = "นักรบ" } },
            { ZhiYeType.射手, new 语言Key(){ 简体中文 = "射手", 繁体中文 = "射手", 英文 = "Archer", 日文 = "射手", 韩文 = "궁수", 泰文 = "นักธนู" } },
            { ZhiYeType.辅助, new 语言Key(){ 简体中文 = "辅助", 繁体中文 = "輔助", 英文 = "Support", 日文 = "補助", 韩文 = "보조", 泰文 = "สนับสนุน" } },
            { ZhiYeType.控制, new 语言Key(){ 简体中文 = "控制", 繁体中文 = "控制", 英文 = "Control", 日文 = "制御", 韩文 = "제어", 泰文 = "ควบคุม" } },
            { ZhiYeType.法师, new 语言Key(){ 简体中文 = "法师", 繁体中文 = "法師", 英文 = "Mage", 日文 = "法師", 韩文 = "법사", 泰文 = "นายมายา" } },
        };

        public static Dictionary<QualityType, int> 英雄基础真灵 = new Dictionary<QualityType, int>()
        {
            { QualityType.黄品 ,100},
            { QualityType.玄品 ,102},
            { QualityType.地品 ,105},
            { QualityType.天品 ,110},
            { QualityType.宇品 ,120},
            { QualityType.宙品 ,150},
            { QualityType.洪品 ,200},
            { QualityType.荒品 ,300},

        };
        public static Dictionary<QualityType, int> 英雄提升境界经验值Dic = new Dictionary<QualityType, int>()
        {
            { QualityType.黄品 ,200},
            { QualityType.玄品 ,500},
            { QualityType.地品 ,1500},
            { QualityType.天品 ,6000},
            { QualityType.宇品 ,30000},
            { QualityType.宙品 ,200000},
            { QualityType.洪品 ,1200000},
            { QualityType.荒品 ,10000000},

        };
        public static HeroExp Get升星材料(QualityType qualityType, int xj)
        {
            HeroExp heroExp = new HeroExp();
            switch (qualityType)
            {
                case QualityType.黄品:
                    switch (xj)
                    {
                        case -1:
                            heroExp.Exp = 0;
                            heroExp.元神 = 1;
                            break;
                        case 0:
                            heroExp.Exp = 100;
                            heroExp.元神 = 1;
                            break;
                        case 1:
                            heroExp.Exp = 300;
                            heroExp.元神 = 2;
                            break;
                        case 2:
                            heroExp.Exp = 600;
                            heroExp.元神 = 3;
                            break;
                        case 3:
                            heroExp.Exp = 1000;
                            heroExp.元神 = 4;
                            break;
                        case 4:
                            heroExp.Exp = 1500;
                            heroExp.元神 = 5;
                            break;
                    }
                    break;
                
                case QualityType.玄品:
                    switch (xj)
                    {
                        case -1:
                            heroExp.Exp = 0;
                            heroExp.元神 = 1;
                            break;
                        case 0:
                            heroExp.Exp = 300;
                            heroExp.元神 = 1;
                            break;
                        case 1:
                            heroExp.Exp = 900;
                            heroExp.元神 = 2;
                            break;
                        case 2:
                            heroExp.Exp = 1800;
                            heroExp.元神 = 3;
                            break;
                        case 3:
                            heroExp.Exp = 3000;
                            heroExp.元神 = 4;
                            break;
                        case 4:
                            heroExp.Exp = 5000;
                            heroExp.元神 = 5;
                            break;
                    }
                    break;
                
                case QualityType.地品:
                    switch (xj)
                    {
                        case -1:
                            heroExp.Exp = 0;
                            heroExp.元神 = 1;
                            break;
                        case 0:
                            heroExp.Exp = 1000;
                            heroExp.元神 = 1;
                            break;
                        case 1:
                            heroExp.Exp = 3000;
                            heroExp.元神 = 2;
                            break;
                        case 2:
                            heroExp.Exp = 6000;
                            heroExp.元神 = 3;
                            break;
                        case 3:
                            heroExp.Exp = 10000;
                            heroExp.元神 = 4;
                            break;
                        case 4:
                            heroExp.Exp = 15000;
                            heroExp.元神 = 5;
                            break;
                    }
                    break;
                
                case QualityType.天品:
                    switch (xj)
                    {
                        case -1:
                            heroExp.Exp = 0;
                            heroExp.元神 = 1;
                            break;
                        case 0:
                            heroExp.Exp = 2000;
                            heroExp.元神 = 1;
                            break;
                        case 1:
                            heroExp.Exp = 6000;
                            heroExp.元神 = 2;
                            break;
                        case 2:
                            heroExp.Exp = 15000;
                            heroExp.元神 = 3;
                            break;
                        case 3:
                            heroExp.Exp = 30000;
                            heroExp.元神 = 4;
                            break;
                        case 4:
                            heroExp.Exp = 100000;
                            heroExp.元神 = 5;
                            break;
                    }
                    break;
                
                case QualityType.宇品:
                    switch (xj)
                    {
                        case -1:
                            heroExp.Exp = 0;
                            heroExp.元神 = 1;
                            break;
                        case 0:
                            heroExp.Exp = 5000;
                            heroExp.元神 = 1;
                            break;
                        case 1:
                            heroExp.Exp = 15000;
                            heroExp.元神 = 2;
                            break;
                        case 2:
                            heroExp.Exp = 40000;
                            heroExp.元神 = 3;
                            break;
                        case 3:
                            heroExp.Exp = 100000;
                            heroExp.元神 = 4;
                            break;
                        case 4:
                            heroExp.Exp = 300000;
                            heroExp.元神 = 5;
                            break;
                    }
                    break;
                
                case QualityType.宙品:
                    switch (xj)
                    {
                        case -1:
                            heroExp.Exp = 0;
                            heroExp.元神 = 1;
                            break;
                        case 0:
                            heroExp.Exp = 10000;
                            heroExp.元神 = 1;
                            break;
                        case 1:
                            heroExp.Exp = 30000;
                            heroExp.元神 = 2;
                            break;
                        case 2:
                            heroExp.Exp = 100000;
                            heroExp.元神 = 3;
                            break;
                        case 3:
                            heroExp.Exp = 300000;
                            heroExp.元神 = 4;
                            break;
                        case 4:
                            heroExp.Exp = 1000000;
                            heroExp.元神 = 5;
                            break;
                    }
                    break;
                
                case QualityType.洪品:
                    switch (xj)
                    {
                        case -1:
                            heroExp.Exp = 0;
                            heroExp.元神 = 1;
                            break;
                        case 0:
                            heroExp.Exp = 30000;
                            heroExp.元神 = 1;
                            break;
                        case 1:
                            heroExp.Exp = 100000;
                            heroExp.元神 = 2;
                            break;
                        case 2:
                            heroExp.Exp = 300000;
                            heroExp.元神 = 3;
                            break;
                        case 3:
                            heroExp.Exp = 1000000;
                            heroExp.元神 = 4;
                            break;
                        case 4:
                            heroExp.Exp = 5000000;
                            heroExp.元神 = 5;
                            break;
                    }
                    break;
                
                case QualityType.荒品:
                    switch (xj)
                    {
                        case -1:
                            heroExp.Exp = 0;
                            heroExp.元神 = 1;
                            break;
                        case 0:
                            heroExp.Exp = 100000;
                            heroExp.元神 = 1;
                            break;
                        case 1:
                            heroExp.Exp = 500000;
                            heroExp.元神 = 2;
                            break;
                        case 2:
                            heroExp.Exp = 2000000;
                            heroExp.元神 = 3;
                            break;
                        case 3:
                            heroExp.Exp = 10000000;
                            heroExp.元神 = 4;
                            break;
                        case 4:
                            heroExp.Exp = 50000000;
                            heroExp.元神 = 5;
                            break;
                    }
                    break;
            }

            return heroExp;
        }

        public static Dictionary<QualityType, float> 神通升级奖励Dic = new Dictionary<QualityType, float>()
        {
            { QualityType.黄品, 0.5f },
            { QualityType.玄品, 1f },
            { QualityType.地品, 2f },
            { QualityType.天品, 5f },
            { QualityType.宇品, 10f },
            { QualityType.宙品, 20f },
            { QualityType.洪品, 50f },
            { QualityType.荒品, 100f },
        };
        public static Dictionary<QualityType, float> 升星奖励Dic = new Dictionary<QualityType, float>()
        {
            { QualityType.黄品, 1f },
            { QualityType.玄品, 2f },
            { QualityType.地品, 5f },
            { QualityType.天品, 10f },
            { QualityType.宇品, 20f },
            { QualityType.宙品, 50f },
            { QualityType.洪品, 100f },
            { QualityType.荒品, 300f },
        };
        public static string Get技能伤害string(float count, int addPercent = 0)
        {
            string numStr = count.ToString(); // 如 "0.3"
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            foreach (char c in numStr)
            {
                sb.Append(c);
                sb.Append('\u200B'); // 每位后加零宽空格
            }
            // 若想去掉末尾多余的零宽空格，可加：if (sb.Length > 0) sb.Length--;

            // 根据参数决定是否追加百分号
            string suffix = "";
            switch (addPercent)
            {
                case 1:
                    suffix = "%";
                    break;
                case 2:
                    suffix = "S";
                    break;
            }

            return $"<color=#338119>{sb}{suffix}</color>";
        }

        public static string Get伤害str(string str)
        {
            return "<color=#338119>" + str + "</color>";
        }

        public static string Get元素string(YuanSuType type)
        {
            switch (type)
            {
                case YuanSuType.火:
                    return "<color=red>火焰</color>";
                case YuanSuType.冰:
                    return "<color=blue>冰霜</color>";
                case YuanSuType.黑暗:
                    return "<color=purple>黑暗</color>";
                case YuanSuType.物理:
                    return "<color=grey>物理</color>";
                case YuanSuType.电:
                    return "<color=yellow>雷电</color>";
            }

            return null;
        }

        public static string Get职业Name(ZhiYeType type)
        {
            switch (type)
            {
                case ZhiYeType.射手:
                    return "射手";
                case ZhiYeType.战士:
                    return "战士";
                case ZhiYeType.控制:
                    return "控制";
                case ZhiYeType.法师:
                    return "法师";
                case ZhiYeType.辅助:
                    return "辅助";
            }

            return null;
        }

        public static Dictionary<HeroType, List<string>> 英雄升星信息Dic = new Dictionary<HeroType, List<string>>()
        {
            {
                HeroType.丹童,
                new List<string>()
                {
                    $"技能伤害增加{Get伤害str("10%")}", 
                    $"技能冷却缩减增加{Get伤害str("10%")}", 
                    $"技能伤害增加{Get伤害str("15%")}", 
                    $"技能冷却缩减增加{Get伤害str("20%")}", 
                    $"技能伤害增加{Get伤害str("25%")}", 
                }
            },
            
            {
                HeroType.土地,
                new List<string>()
                {
                    $"技能击退距离增加{Get伤害str("10%")}", 
                    $"技能冷却缩减增加{Get伤害str("10%")}", 
                    $"技能伤害增加{Get伤害str("15%")}", 
                    $"技能冷却缩减增加{Get伤害str("20%")}", 
                    $"技能击退距离增加{Get伤害str("25%")}", 
                }
            },
            
            {
                HeroType.河伯,
                new List<string>()
                {
                    $"伤害增加{Get伤害str("10%")}", 
                    $"冷却缩减增加{Get伤害str("10%")}", 
                    $"伤害增加{Get伤害str("15%")}", 
                    $"冷却缩减增加{Get伤害str("20%")}", 
                    $"效果范围增加{Get伤害str("25%")}", 
                }
            },
            
            {
                HeroType.瑶池仙女,
                new List<string>()
                {
                    $"减速效果增加{Get伤害str("5%")}", 
                    $"冷却缩减增加{Get伤害str("10%")}", 
                    $"效果持续时间增加{Get伤害str("1S")}", 
                    $"减速效果增加{Get伤害str("10%")}", 
                    $"冷却缩减增加{Get伤害str("20%")}", 
                }
            },
            
            {
                HeroType.石敢当,
                new List<string>()
                {
                    $"破天锤伤害增加{Get伤害str("10%")}", 
                    $"破天锤冷却缩减增加{Get伤害str("10%")}", 
                    $"破天锤伤害增加{Get伤害str("15%")}", 
                    $"破天锤冷却缩减增加{Get伤害str("15%")}", 
                    $"破天锤效果范围增加{Get伤害str("20%")}", 
                }
            },
            
            {
                HeroType.玄女,
                new List<string>()
                {
                    $"七星连珠伤害增加{Get伤害str("10%")}", 
                    $"七星连珠冷却缩减增加{Get伤害str("10%")}", 
                    $"七星连珠伤害增加{Get伤害str("15%")}", 
                    $"七星连珠冷却缩减增加{Get伤害str("15%")}", 
                    $"七星连珠效果范围增加{Get伤害str("20%")}", 
                }
            },
            
            {
                HeroType.龟丞相,
                new List<string>()
                {
                    $"碎冰伤害增加{Get伤害str("10%")}", 
                    $"碎冰冷却缩减增加{Get伤害str("10%")}", 
                    $"碎冰减速效果增加{Get伤害str("5%")}", 
                    $"碎冰冷却缩减增加{Get伤害str("15%")}", 
                    $"碎冰减速效果增加{Get伤害str("10%")}", 
                }
            },
            
            {
                HeroType.太白金星,
                new List<string>()
                {
                    $"金星电闪伤害增加{Get伤害str("10%")}", 
                    $"金星电闪冷却缩减增加{Get伤害str("10%")}", 
                    $"金星电闪伤害增加{Get伤害str("15%")}", 
                    $"金星电闪冷却缩减增加{Get伤害str("15%")}", 
                    $"金星电闪伤害增加{Get伤害str("20%")}", 
                }
            },
            
            {
                HeroType.广目天王,
                new List<string>()
                {
                    $"暗影爪伤害增加{Get伤害str("10%")}", 
                    $"暗影爪冷却缩减增加{Get伤害str("15%")}", 
                    $"暗影爪伤害增加{Get伤害str("15%")}", 
                    $"暗影爪冷却缩减增加{Get伤害str("15%")}", 
                    $"暗影爪效果范围增加{Get伤害str("20%")}", 
                }
            },
            
            
            {
                HeroType.多闻天王,
                new List<string>()
                {
                    $"暗夜星矢伤害增加{Get伤害str("10%")}", 
                    $"暗夜星矢冷却缩减增加{Get伤害str("15%")}", 
                    $"暗夜星矢伤害增加{Get伤害str("15%")}", 
                    $"暗夜星矢冷却缩减增加{Get伤害str("20%")}", 
                    $"暗夜星矢伤害增加{Get伤害str("20%")}", 
                }
            },
            
            {
                HeroType.雷震子,
                new List<string>()
                {
                    $"雷霆万钧伤害增加{Get伤害str("10%")}", 
                    $"雷霆万钧冷却缩减增加{Get伤害str("15%")}", 
                    $"雷霆万钧伤害增加{Get伤害str("15%")}", 
                    $"雷霆万钧冷却缩减增加{Get伤害str("20%")}", 
                    $"雷霆万钧效果范围增加{Get伤害str("20%")}", 
                }
            },
            
            {
                HeroType.月老,
                new List<string>()
                {
                    $"红莲箭伤害增加{Get伤害str("10%")}", 
                    $"红莲箭冷却缩减增加{Get伤害str("15%")}", 
                    $"红莲箭伤害增加{Get伤害str("15%")}", 
                    $"红莲箭冷却缩减增加{Get伤害str("20%")}", 
                    $"红莲箭伤害增加{Get伤害str("25%")}", 
                }
            },
            
            {
                HeroType.嫦娥,
                new List<string>()
                {
                    $"月华雷殛伤害增加{Get伤害str("10%")}", 
                    $"月华雷殛冷却缩减增加{Get伤害str("15%")}", 
                    $"月华雷殛伤害增加{Get伤害str("15%")}", 
                    $"月华雷殛冷却缩减增加{Get伤害str("20%")}", 
                    $"月华雷殛效果范围增加{Get伤害str("20%")}", 
                }
            },
            
            {
                HeroType.杨戬,
                new List<string>()
                {
                    $"天眼电破伤害增加{Get伤害str("10%")}", 
                    $"天眼电破冷却缩减增加{Get伤害str("15%")}", 
                    $"天眼电破伤害增加{Get伤害str("15%")}", 
                    $"天眼电破冷却缩减增加{Get伤害str("20%")}", 
                    $"天眼电破数量增加{Get伤害str("1")},但伤害减少{Get伤害str("30%")}", 
                }
            },
            
            {
                HeroType.妲己,
                new List<string>()
                {
                    $"惑心魅惑效果增加{Get伤害str("5%")}", 
                    $"惑心魅惑冷却缩减增加{Get伤害str("15%")}", 
                    $"惑心魅惑持续时间增加{Get伤害str("1S")}", 
                    $"惑心魅惑冷却缩减增加{Get伤害str("20%")}", 
                    $"惑心魅惑效果增加{Get伤害str("10%")}", 
                }
            },
            
            {
                HeroType.牛魔王,
                new List<string>()
                {
                    $"蛮牛破伤害增加{Get伤害str("10%")}", 
                    $"蛮牛破冷却缩减增加{Get伤害str("15%")}", 
                    $"蛮牛破伤害增加{Get伤害str("15%")}", 
                    $"蛮牛破冷却缩减增加{Get伤害str("20%")}", 
                    $"蛮牛破效果范围增加{Get伤害str("20%")}", 
                }
            },
            
            {
                HeroType.哪吒,
                new List<string>()
                {
                    $"三味真火伤害增加{Get伤害str("10%")}", 
                    $"三味真火冷却缩减增加{Get伤害str("15%")}", 
                    $"三味真火伤害增加{Get伤害str("15%")}", 
                    $"三味真火冷却缩减增加{Get伤害str("20%")}", 
                    $"三味真火效果范围增加{Get伤害str("20%")}", 
                }
            },
            
            {
                HeroType.孙悟空,
                new List<string>()
                {
                    $"如意金箍棒伤害增加{Get伤害str("10%")}", 
                    $"如意金箍棒冷却缩减增加{Get伤害str("15%")}", 
                    $"如意金箍棒伤害增加{Get伤害str("15%")}", 
                    $"如意金箍棒挥棒次数增加{Get伤害str("1")}", 
                    $"如意金箍棒效果范围增加{Get伤害str("20%")}", 
                }
            },
            
            {
                HeroType.碧霄,
                new List<string>()
                {
                    $"冰龙啸天伤害增加{Get伤害str("10%")}", 
                    $"冰龙啸天冷却缩减增加{Get伤害str("15%")}", 
                    $"冰龙啸天伤害增加{Get伤害str("15%")}", 
                    $"冰龙啸天冷却缩减增加{Get伤害str("15%")}", 
                    $"冰龙啸天效果范围增加{Get伤害str("20%")}", 
                }
            },
            
            {
                HeroType.琼霄,
                new List<string>()
                {
                    $"暗影定身符伤害增加{Get伤害str("10%")}", 
                    $"暗影定身符冷却缩减增加{Get伤害str("10%")}", 
                    $"暗影定身符效果范围增加{Get伤害str("15%")}", 
                    $"暗影定身符伤害增加{Get伤害str("20%")}", 
                    $"暗影定身符定身时长增加{Get伤害str("0.5f")}", 
                }
            },
            
            {
                HeroType.羲和,
                new List<string>()
                {
                    $"烈日灼心阵伤害增加{Get伤害str("10%")}", 
                    $"烈日灼心阵冷却缩减增加{Get伤害str("10%")}", 
                    $"烈日灼心阵效果范围增加{Get伤害str("15%")}", 
                    $"烈日灼心阵伤害增加{Get伤害str("20%")}", 
                    $"烈日灼心阵灼烧伤害增加{Get伤害str("100%")}", 
                }
            },
            
            {
                HeroType.常羲,
                new List<string>()
                {
                    $"月华冰封阵伤害增加{Get伤害str("10%")}", 
                    $"月华冰封阵冷却缩减增加{Get伤害str("10%")}", 
                    $"月华冰封阵效果范围增加{Get伤害str("15%")}", 
                    $"月华冰封阵伤害增加{Get伤害str("20%")}", 
                    $"月华冰封阵减速效果增加{Get伤害str("15%")}", 
                }
            },
            
            {
                HeroType.后羿,
                new List<string>()
                {
                    $"射日神箭伤害增加{Get伤害str("10%")}", 
                    $"射日神箭冷却缩减增加{Get伤害str("15%")}", 
                    $"射日神箭数量增加{Get伤害str("1")}", 
                    $"射日神箭伤害增加{Get伤害str("20%")}", 
                    $"射日神箭数量增加{Get伤害str("1")}", 
                }
            },
            
            {
                HeroType.云霄,
                new List<string>()
                {
                    $"冰矢破空伤害增加{Get伤害str("10%")}", 
                    $"冰矢破空冷却缩减增加{Get伤害str("15%")}", 
                    $"冰矢破空伤害增加{Get伤害str("15%")}", 
                    $"冰矢破空冷却缩减增加{Get伤害str("20%")}", 
                    $"冰矢破空效果范围增加{Get伤害str("20%")}", 
                }
            },
            
            {
                HeroType.女娲,
                new List<string>()
                {
                    $"补天净化咒效果增加{Get伤害str("5%")}", 
                    $"补天净化咒冷却缩减增加{Get伤害str("15%")}", 
                    $"补天净化咒效果增加{Get伤害str("10%")}", 
                    $"补天净化咒冷却缩减增加{Get伤害str("15%")}", 
                    $"补天净化咒持续时间增加{Get伤害str("1S")}", 
                }
            },
            
            {
                HeroType.元始,
                new List<string>()
                {
                    $"鸿蒙火种伤害增加{Get伤害str("15%")}", 
                    $"鸿蒙火种持续时间增加{Get伤害str("1S")}", 
                    $"鸿蒙火种数量增加{Get伤害str("1")}", 
                    $"鸿蒙火种伤害增加{Get伤害str("20%")}", 
                    $"鸿蒙火种旋转速度增加{Get伤害str("25%")}", 
                }
            },
            
            {
                HeroType.老子,
                new List<string>()
                {
                    $"太清玄冰风伤害增加{Get伤害str("15%")}", 
                    $"太清玄冰风冷却缩减增加{Get伤害str("20%")}", 
                    $"太清玄冰风弹道速度减少{Get伤害str("20%")}", 
                    $"太清玄冰风伤害增加{Get伤害str("25%")}", 
                    $"太清玄冰风每秒增长速度增加{Get伤害str("5%")}", 
                }
            },
            
            {
                HeroType.通天,
                new List<string>()
                {
                    $"戮仙暗矢伤害增加{Get伤害str("15%")}", 
                    $"戮仙暗矢冷却缩减增加{Get伤害str("20%")}", 
                    $"戮仙暗矢数量增加{Get伤害str("1")}", 
                    $"戮仙暗矢伤害增加{Get伤害str("20%")}", 
                    $"戮仙暗矢数量增加{Get伤害str("1")}", 
                }
            },
            
            {
                HeroType.鸿钧,
                new List<string>()
                {
                    $"无极天火伤害增加{Get伤害str("20%")}", 
                    $"无极天火冷却缩减增加{Get伤害str("25%")}", 
                    $"无极天火数量增加{Get伤害str("1")}", 
                    $"无极天火效果范围增加{Get伤害str("20%")}", 
                    $"无极天火数量增加{Get伤害str("2")}", 
                }
            },
            
            {
                HeroType.盘古,
                new List<string>()
                {
                    $"混沌开天拳伤害增加{Get伤害str("20%")}", 
                    $"混沌开天拳冷却缩减增加{Get伤害str("20%")}", 
                    $"混沌开天拳出拳数量增加{Get伤害str("1")}", 
                    $"混沌开天拳伤害增加{Get伤害str("25%")}", 
                    $"混沌开天拳出拳数量增加{Get伤害str("2")}", 
                }
            },
        };
        private static readonly Dictionary<HeroType, 语言Key> SkillName多语言原文 = new Dictionary<HeroType, 语言Key>
        {
            { HeroType.None, new 语言Key(){ 简体中文="无", 繁体中文="無", 英文="None", 日文="なし", 韩文="없음", 泰文="ไม่มี" } },
            { HeroType.丹童, new 语言Key(){ 简体中文="丹火流星", 繁体中文="丹火流星", 英文="Dan Fire Meteor", 日文="丹火流星", 韩文="단화유성", 泰文="ดาวตกเพลิงยา" } },
            { HeroType.土地, new 语言Key(){ 简体中文="暗影弹", 繁体中文="暗影彈", 英文="Shadow Bolt", 日文="暗影弾", 韩文="암영탄", 泰文="ลูกธนูเงา" } },
            { HeroType.河伯, new 语言Key(){ 简体中文="冰锥刺", 繁体中文="冰錐刺", 英文="Ice Spike", 日文="氷錐刺", 韩文="빙추자", 泰文="แทงน้ำแข็ง" } },
            { HeroType.瑶池仙女, new 语言Key(){ 简体中文="瑶池冰露", 繁体中文="瑤池冰露", 英文="Jade Pool Dew", 日文="瑤池氷露", 韩文="요지빙로", 泰文="น้ำค้างหยก" } },
            { HeroType.石敢当, new 语言Key(){ 简体中文="石破天惊", 繁体中文="石破天驚", 英文="Stone Shatter", 日文="石破天驚", 韩文="석파천경", 泰文="ศิลาแตกฟ้า" } },
            { HeroType.玄女, new 语言Key(){ 简体中文="七星连珠", 繁体中文="七星連珠", 英文="Seven Stars", 日文="七星連珠", 韩文="칠성연주", 泰文="ดาวเจ็ดดวง" } },
            { HeroType.龟丞相, new 语言Key(){ 简体中文="碎冰", 繁体中文="碎冰", 英文="Shatter Ice", 日文="砕氷", 韩文="쇄빙", 泰文="น้ำแข็งแตก" } },
            { HeroType.太白金星, new 语言Key(){ 简体中文="金星电闪", 繁体中文="金星電閃", 英文="Venus Flash", 日文="金星電閃", 韩文="금성전섬", 泰文="ประกายศุกร์" } },
            { HeroType.多闻天王, new 语言Key(){ 简体中文="暗夜星矢", 繁体中文="暗夜星矢", 英文="Night Star Arrow", 日文="暗夜星矢", 韩文="암야성시", 泰文="ลูกศรดาวรัตติกาล" } },
            { HeroType.广目天王, new 语言Key(){ 简体中文="暗影爪", 繁体中文="暗影爪", 英文="Shadow Claw", 日文="暗影爪", 韩文="암영조", 泰文="กรงเล็บเงา" } },
            { HeroType.雷震子, new 语言Key(){ 简体中文="雷霆万钧", 繁体中文="雷霆萬鈞", 英文="Thunder Quake", 日文="雷霆万鈞", 韩文="뇌정만균", 泰文="สายฟ้าสะท้าน" } },
            { HeroType.月老, new 语言Key(){ 简体中文="红莲箭", 繁体中文="紅蓮箭", 英文="Red Lotus Arrow", 日文="紅蓮箭", 韩文="홍련전", 泰文="ลูกศรบัวแดง" } },
            { HeroType.嫦娥, new 语言Key(){ 简体中文="月华雷殛", 繁体中文="月華雷殛", 英文="Moon Thunder", 日文="月華雷殛", 韩文="월화뇌극", 泰文="จันทราเพลิงฟ้า" } },
            { HeroType.杨戬, new 语言Key(){ 简体中文="天眼电破", 繁体中文="天眼電破", 英文="Sky Eye Break", 日文="天眼電破", 韩文="천안전파", 泰文="ตาที่สามผ่าสายฟ้า" } },
            { HeroType.妲己, new 语言Key(){ 简体中文="惑心魅惑", 繁体中文="惑心魅惑", 英文="Heart Charm", 日文="惑心魅惑", 韩文="혹심미혹", 泰文="เสน่ห์ล่อใจ" } },
            { HeroType.牛魔王, new 语言Key(){ 简体中文="蛮牛破", 繁体中文="蠻牛破", 英文="Bull Charge", 日文="蛮牛破", 韩文="만우파", 泰文="กระทิงพังทลาย" } },
            { HeroType.哪吒, new 语言Key(){ 简体中文="三昧真火", 繁体中文="三昧真火", 英文="Samadhi Flame", 日文="三昧真火", 韩文="삼매진화", 泰文="ไฟสัจจะ" } },
            { HeroType.孙悟空, new 语言Key(){ 简体中文="如意金箍棒", 繁体中文="如意金箍棒", 英文="Ruyi Staff", 日文="如意金箍棒", 韩文="여의금고봉", 泰文="กระบองทอง" } },
            { HeroType.碧霄, new 语言Key(){ 简体中文="冰龙啸天", 繁体中文="冰龍嘯天", 英文="Ice Dragon Roar", 日文="氷龍嘯天", 韩文="빙룡소천", 泰文="มังกรน้ำแข็งคำราม" } },
            { HeroType.琼霄, new 语言Key(){ 简体中文="暗影定身符", 繁体中文="暗影定身符", 英文="Shadow Bind", 日文="暗影定身符", 韩文="암영정신부", 泰文="ยันต์ตรึงเงา" } },
            { HeroType.羲和, new 语言Key(){ 简体中文="烈日灼心阵", 繁体中文="烈日灼心陣", 英文="Blazing Sun Array", 日文="烈日灼心陣", 韩文="열일작심진", 泰文="ค่ายตะวันเพลิงเผาใจ" } },
            { HeroType.常羲, new 语言Key(){ 简体中文="月华冰封阵", 繁体中文="月華冰封陣", 英文="Moon Ice Seal", 日文="月華氷封陣", 韩文="월화빙봉진", 泰文="ค่ายน้ำแข็งจันทรา" } },
            { HeroType.后羿, new 语言Key(){ 简体中文="射日神箭", 繁体中文="射日神箭", 英文="Sun-Shooting Arrow", 日文="射日神箭", 韩文="사일신전", 泰文="ลูกศรยิงตะวัน" } },
            { HeroType.云霄, new 语言Key(){ 简体中文="冰矢破空", 繁体中文="冰矢破空", 英文="Ice Arrow", 日文="冰矢破空", 韩文="빙시파공", 泰文="ลูกศรน้ำแข็งผ่าฟ้า" } },
            { HeroType.女娲, new 语言Key(){ 简体中文="补天净化咒", 繁体中文="補天淨化咒", 英文="Sky-Mending Charm", 日文="補天浄化呪", 韩文="보천정화주", 泰文="คาถาซ่อมฟ้าบริสุทธิ์" } },
            { HeroType.老子, new 语言Key(){ 简体中文="太清玄冰风", 繁体中文="太清玄冰風", 英文="Taiqing Ice Wind", 日文="太清玄氷風", 韩文="태청현빙풍", 泰文="ลมน้ำแข็งไท่ชิง" } },
            { HeroType.元始, new 语言Key(){ 简体中文="鸿蒙火种", 繁体中文="鴻蒙火種", 英文="Primal Fire Seed", 日文="鴻蒙火種", 韩文="홍몽화종", 泰文="เมล็ดไฟบรรพกาล" } },
            { HeroType.通天, new 语言Key(){ 简体中文="戮仙暗矢", 繁体中文="戮仙暗矢", 英文="Immortal-Slaying Bolt", 日文="戮仙暗矢", 韩文="육선암시", 泰文="ลูกธนูสังหารเซียน" } },
            { HeroType.鸿钧, new 语言Key(){ 简体中文="无极天火", 繁体中文="無極天火", 英文="Limitless Heaven Fire", 日文="無極天火", 韩文="무극천화", 泰文="ไฟสวรรค์ไร้ขีด" } },
            { HeroType.盘古, new 语言Key(){ 简体中文="混沌开天拳", 繁体中文="混沌開天拳", 英文="Chaos Sky-Splitting Fist", 日文="混沌開天拳", 韩文="혼돈개천권", 泰文="หมัดแยกฟ้าบรรพกาล" } },
        };

        private static readonly Dictionary<语言Type, Dictionary<HeroType, string>> 多语言SkillName缓存
            = new Dictionary<语言Type, Dictionary<HeroType, string>>();

        /// <summary>英雄技能名：按当前语言即时返回；简中直接返回原表，其他语言构建后缓存。</summary>
        public static Dictionary<HeroType, string> 多语言SkillNameDic
        {
            get
            {
                var lang = PlayerData.S.当前语言;
                if (lang == 语言Type.简体中文) return SkillNameDic;
                if (!多语言SkillName缓存.TryGetValue(lang, out var dict))
                {
                    dict = new Dictionary<HeroType, string>();
                    foreach (var kv in SkillNameDic)
                        dict[kv.Key] = SkillName多语言原文.TryGetValue(kv.Key, out var key) ? 取多语言(key) : kv.Value;
                    多语言SkillName缓存[lang] = dict;
                }
                return dict;
            }
        }

        public static readonly Dictionary<HeroType, string> SkillNameDic = new Dictionary<HeroType, string>
        {
            { HeroType.None, "无" },

            // ---- 下界 / 初级仙灵 ----
            { HeroType.丹童, "丹火流星" }, // 射手·火
            { HeroType.土地, "暗影弹" }, // 控制·黑暗
            { HeroType.河伯, "冰锥刺" }, // 法师·冰
            { HeroType.瑶池仙女, "瑶池冰露" }, // 辅助·冰

            // ---- 地仙 / 散仙 ----
            { HeroType.石敢当, "石破天惊" }, // 战士·物理
            { HeroType.玄女, "七星连珠" }, // 法师·电
            { HeroType.龟丞相, "碎冰" }, // 控制·冰
            { HeroType.太白金星, "金星电闪" }, // 射手·电

            // ---- 天王 / 星官 ----
            { HeroType.多闻天王, "暗夜星矢" }, // 射手·黑暗
            { HeroType.广目天王, "暗影爪" }, // 战士·黑暗
            { HeroType.雷震子, "雷霆万钧" }, // 法师·电
            { HeroType.月老, "红莲箭" }, // 射手·火

            // ---- 大能 / 妖族 ----
            { HeroType.嫦娥, "月华雷殛" }, // 法师·电
            { HeroType.杨戬, "天眼电破" }, // 射手·电
            { HeroType.妲己, "惑心魅惑" }, // 辅助·黑暗
            { HeroType.牛魔王, "蛮牛破" }, // 战士·物理

            // ---- 封神 / 斗士 ----
            { HeroType.哪吒, "三昧真火" }, // 战士·火
            { HeroType.孙悟空, "如意金箍棒" }, // 战士·物理
            { HeroType.碧霄, "冰龙啸天" }, // 法师·冰
            { HeroType.琼霄, "暗影定身符" }, // 控制·黑暗
    
            // ---- 上古神明 ----
            { HeroType.羲和, "烈日灼心阵" }, // 法师·火（日母）
            { HeroType.常羲, "月华冰封阵" }, // 控制·冰（月母）
            { HeroType.后羿, "射日神箭" }, // 射手·物理
            { HeroType.云霄, "冰矢破空" }, // 射手·冰

            // ---- 创世 / 圣贤 ----
            { HeroType.女娲, "补天净化咒" }, // 辅助·电（炼石补天，雷电交加）
            { HeroType.老子, "太清玄冰风" }, // 法师·冰（炼丹紫气，玄冰为引）
            { HeroType.元始, "鸿蒙火种" }, // 战士·火（开天辟地之初火）
            { HeroType.通天, "戮仙暗矢" }, // 射手·黑暗（诛仙剑阵化箭）

            // ---- 天道 / 终极 ----
            { HeroType.鸿钧, "无极天火" }, // 法师·火（天道化身，万火之源）
            { HeroType.盘古, "混沌开天拳" } // 战士·物理（至强之力，宇宙创生）
        };
        public static Dictionary<HeroType, List<float>> HeroSkillDamageDic = new Dictionary<HeroType, List<float>>()
        {
            { HeroType.丹童, new List<float>() { 70 } },
            { HeroType.土地, new List<float>() { 50, 0.3f } },
            { HeroType.河伯, new List<float>() { 90 } },
            { HeroType.瑶池仙女, new List<float>() { 15, 2 } },

            { HeroType.石敢当, new List<float>() { 100 } },
            { HeroType.玄女, new List<float>() { 150 } },
            { HeroType.龟丞相, new List<float>() { 100, 15 } },
            { HeroType.太白金星, new List<float>() { 100 } },

            { HeroType.多闻天王, new List<float>() { 130 } },
            { HeroType.广目天王, new List<float>() { 150 } },
            { HeroType.雷震子, new List<float>() { 200 } },
            { HeroType.月老, new List<float>() { 130 } },

            { HeroType.嫦娥, new List<float>() { 260 } },
            { HeroType.杨戬, new List<float>() { 140 } },
            { HeroType.妲己, new List<float>() { 20, 2 } },
            { HeroType.牛魔王, new List<float>() { 300 } },

            { HeroType.哪吒, new List<float>() { 210 } },
            { HeroType.孙悟空, new List<float>() { 250 } },
            { HeroType.碧霄, new List<float>() { 350 } },
            { HeroType.琼霄, new List<float>() { 250, 1 } },

            { HeroType.羲和, new List<float>() { 500, 100, 3 } },
            { HeroType.常羲, new List<float>() { 500, 20, 2 } },
            { HeroType.后羿, new List<float>() { 500 } },
            { HeroType.云霄, new List<float>() { 500 } },

            { HeroType.女娲, new List<float>() { 20, 3 } },
            { HeroType.老子, new List<float>() { 3000 ,5} },
            { HeroType.元始, new List<float>() { 3000 ,3} },
            { HeroType.通天, new List<float>() { 1000 } },

            { HeroType.鸿钧, new List<float>() { 20000 } },
            { HeroType.盘古, new List<float>() { 20000 } },

        };
        private static readonly Dictionary<HeroType, 语言Key> HeroSkillInfo多语言模板 = new Dictionary<HeroType, 语言Key>()
        {
            { HeroType.丹童, new 语言Key(){ 简体中文="{0}", 繁体中文="向怪物發出火焰彈，造成{0}的火焰傷害", 英文="Fires a fire bolt at monsters, dealing {0} Fire damage", 日文="怪物に火炎弾を放ち、{0}の火炎ダメージを与える", 韩文="몬스터에게 화염탄을 발사해 {0}의 화염 피해를 준다", 泰文="ยิงลูกไฟใส่ศัตรู สร้างความเสียหายเพลิง {0}" } },
            { HeroType.土地, new 语言Key(){ 简体中文="{0}", 繁体中文="向怪物發出暗影彈，造成{0}的黑暗傷害，並擊退敵人{1}", 英文="Fires a shadow bolt, dealing {0} Darkness damage and knocking enemies back {1}", 日文="怪物に暗影弾を放ち、{0}の暗黒ダメージを与え、敵を{1}ノックバック", 韩文="몬스터에게 암영탄을 발사해 {0}의 암흑 피해를 주고 적을 {1} 밀어낸다", 泰文="ยิงลูกเงาใส่ศัตรู สร้างความเสียหายความมืด {0} และผลักศัตรู {1}" } },
            { HeroType.河伯, new 语言Key(){ 简体中文="{0}", 繁体中文="向怪物發出冰刺衝擊，造成2段傷害，每段{0}的冰霜傷害", 英文="Fires an ice spike, dealing 2 hits of {0} Frost damage each", 日文="怪物に氷刺衝撃を放ち、2段の{0}氷霜ダメージを与える", 韩文="몬스터에게 빙추 충격을 보내 2회에 걸쳐 각각 {0}의 빙상 피해를 준다", 泰文="ยิงหนามน้ำแข็งใส่ศัตรู สร้างความเสียหายน้ำแข็ง 2 ครั้ง ครั้งละ {0}" } },
            { HeroType.瑶池仙女, new 语言Key(){ 简体中文="{0}", 繁体中文="給隨機一位英雄添加持續{0}的冰霜印記，攜帶印記的英雄攻擊造成{1}的減速效果，持續{2}", 英文="Grants a random hero a Frost Mark for {0}; marked heroes slow enemies by {1} for {2}", 日文="ランダムな英雄1人に{0}持続の氷霜印を付与し、印を持つ英雄の攻撃は{1}の減速効果を与え、{2}持続", 韩文="무작위 영웅 1명에게 {0} 지속 빙상 표식을 부여, 표식 보유 영웅 공격 시 {1} 감속 효과, {2} 지속", 泰文="มอบตราน้ำแข็งนาน {0} ให้ฮีโร่สุ่ม 1 คน ฮีโร่ที่มีตราจะชะลอศัตรู {1} นาน {2}" } },
            { HeroType.石敢当, new 语言Key(){ 简体中文="{0}", 繁体中文="向怪物投擲破天錘，對命中的敵人造成{0}的物理傷害", 英文="Hurls a sky-breaking hammer, dealing {0} Physical damage", 日文="破天鎚を投げ、命中した敵に{0}の物理ダメージ", 韩文="파천추를 던져 명중한 적에게 {0}의 물리 피해", 泰文="ขว้างค้อนทลายฟ้า สร้างความเสียหายกายภาพ {0}" } },
            { HeroType.玄女, new 语言Key(){ 简体中文="{0}", 繁体中文="對怪物釋放七星陣，對命中的敵人造成{0}的雷電傷害", 英文="Casts the Seven-Star Array, dealing {0} Lightning damage", 日文="七星陣を放ち、命中した敵に{0}の雷電ダメージ", 韩文="칠성진을 펼쳐 명중한 적에게 {0}의 뇌전 피해", 泰文="ปล่อยค่ายดาวเจ็ดดวง สร้างความเสียหายสายฟ้า {0}" } },
            { HeroType.龟丞相, new 语言Key(){ 简体中文="{0}", 繁体中文="對怪物釋放碎冰術，對命中的敵人造成{0}的冰霜傷害，並附加{1}的減速效果，持續{2}", 英文="Casts Shatter Ice, dealing {0} Frost damage and slowing enemies by {1} for {2}", 日文="砕氷術を放ち、命中した敵に{0}の氷霜ダメージと{1}の減速効果を付与、{2}持続", 韩文="쇄빙술을 펼쳐 명중한 적에게 {0}의 빙상 피해와 {1} 감속 효과를 부여, {2} 지속", 泰文="ปล่อยวิชาน้ำแข็งแตก สร้างความเสียหายน้ำแข็ง {0} และชะลอ {1} นาน {2}" } },
            { HeroType.太白金星, new 语言Key(){ 简体中文="{0}", 繁体中文="向怪物發出雷霆彈，造成{0}的雷電傷害", 英文="Fires a thunder bolt, dealing {0} Lightning damage", 日文="雷霆弾を放ち、{0}の雷電ダメージ", 韩文="뇌정탄을 발사해 {0}의 뇌전 피해", 泰文="ยิงลูกสายฟ้า สร้างความเสียหายสายฟ้า {0}" } },
            { HeroType.广目天王, new 语言Key(){ 简体中文="{0}", 繁体中文="下場靠近怪物，釋放暗影爪，造成2段傷害，每段{0}的黑暗傷害", 英文="Enters battle and casts Shadow Claw, dealing 2 hits of {0} Darkness damage each", 日文="出陣して怪物に近づき暗影爪を放ち、2段の{0}暗黒ダメージ", 韩文="출전해 몬스터에 접근, 암영조를 펼쳐 2회 각각 {0}의 암흑 피해", 泰文="ลงสนามใกล้ศัตรู ปล่อยกรงเล็บเงา สร้างความเสียหาย 2 ครั้ง ครั้งละ {0} ความมืด" } },
            { HeroType.多闻天王, new 语言Key(){ 简体中文="{0}", 繁体中文="向怪物發出暗影彈，造成{0}的黑暗傷害", 英文="Fires a shadow bolt, dealing {0} Darkness damage", 日文="暗影弾を放ち、{0}の暗黒ダメージ", 韩文="암영탄을 발사해 {0}의 암흑 피해", 泰文="ยิงลูกเงา สร้างความเสียหายความมืด {0}" } },
            { HeroType.雷震子, new 语言Key(){ 简体中文="{0}", 繁体中文="對怪物釋放天雷，對命中的敵人造成{0}的雷電傷害", 英文="Calls heavenly thunder, dealing {0} Lightning damage", 日文="天雷を放ち、命中した敵に{0}の雷電ダメージ", 韩文="천뢰를 내려 명중한 적에게 {0}의 뇌전 피해", 泰文="ปล่อยสายฟ้าสวรรค์ สร้างความเสียหายสายฟ้า {0}" } },
            { HeroType.月老, new 语言Key(){ 简体中文="{0}", 繁体中文="對怪物釋放紅蓮箭，對命中的敵人造成{0}的火焰傷害", 英文="Fires a red lotus arrow, dealing {0} Fire damage", 日文="紅蓮箭を放ち、命中した敵に{0}の火炎ダメージ", 韩文="홍련전을 쏘아 명중한 적에게 {0}의 화염 피해", 泰文="ยิงลูกศรบัวแดง สร้างความเสียหายเพลิง {0}" } },
            { HeroType.嫦娥, new 语言Key(){ 简体中文="{0}", 繁体中文="對怪物釋放月華雷，對命中的敵人造成{0}的雷電傷害", 英文="Casts Moon Thunder, dealing {0} Lightning damage", 日文="月華雷を放ち、命中した敵に{0}の雷電ダメージ", 韩文="월화뢰를 내려 명중한 적에게 {0}의 뇌전 피해", 泰文="ปล่อยจันทราเพลิงฟ้า สร้างความเสียหายสายฟ้า {0}" } },
            { HeroType.杨戬, new 语言Key(){ 简体中文="{0}", 繁体中文="向怪物釋放天眼破並穿透一個敵人，對命中的敵人造成{0}的雷電傷害", 英文="Casts Sky Eye Break, piercing one enemy and dealing {0} Lightning damage", 日文="天眼破を放ち敵1体を貫通、命中した敵に{0}の雷電ダメージ", 韩文="천안파를 쏘아 적 1명 관통, 명중한 적에게 {0}의 뇌전 피해", 泰文="ปล่อยตาที่สามผ่า ทะลุศัตรู 1 ตัว สร้างความเสียหายสายฟ้า {0}" } },
            { HeroType.妲己, new 语言Key(){ 简体中文="{0}", 繁体中文="對隨機一名英雄施加魅惑，提升該英雄{0}的傷害，並持續{1}", 英文="Charms a random hero, raising their damage by {0} for {1}", 日文="ランダムな英雄1人を魅惑し、その英雄のダメージを{0}上昇、{1}持続", 韩文="무작위 영웅 1명을 매혹해 해당 영웅의 피해를 {0} 증가, {1} 지속", 泰文="เสน่ห์ฮีโร่สุ่ม 1 คน เพิ่มดาเมจฮีโร่นั้น {0} นาน {1}" } },
            { HeroType.牛魔王, new 语言Key(){ 简体中文="{0}", 繁体中文="下場靠近怪物，釋放蠻牛爆，對命中敵人造成{0}的物理傷害", 英文="Enters battle and casts Bull Burst, dealing {0} Physical damage", 日文="出陣して怪物に近づき蛮牛爆を放ち、{0}の物理ダメージ", 韩文="출전해 몬스터에 접근, 만우폭을 펼쳐 {0}의 물리 피해", 泰文="ลงสนามใกล้ศัตรู ปล่อยกระทิงระเบิด สร้างความเสียหายกายภาพ {0}" } },
            { HeroType.哪吒, new 语言Key(){ 简体中文="{0}", 繁体中文="下場靠近怪物，吐出三昧真火，對命中敵人造成4段{0}的火焰傷害", 英文="Enters battle and breathes Samadhi Flame, dealing 4 hits of {0} Fire damage", 日文="出陣して怪物に近づき三昧真火を吐き、4段の{0}火炎ダメージ", 韩文="출전해 몬스터에 접근, 삼매진화를 내뿜어 4회 {0}의 화염 피해", 泰文="ลงสนามใกล้ศัตรู พ่นไฟสัจจะ สร้างความเสียหาย 4 ครั้ง {0} เพลิง" } },
            { HeroType.孙悟空, new 语言Key(){ 简体中文="{0}", 繁体中文="下場靠近怪物，揮動如意金箍棒，對命中敵人造成2段{0}的物理傷害", 英文="Enters battle and swings the Ruyi Staff, dealing 2 hits of {0} Physical damage", 日文="出陣して怪物に近づき如意金箍棒を振るい、2段の{0}物理ダメージ", 韩文="출전해 몬스터에 접근, 여의금고봉을 휘둘러 2회 {0}의 물리 피해", 泰文="ลงสนามใกล้ศัตรู ฟาดกระบองทอง สร้างความเสียหาย 2 ครั้ง {0} กายภาพ" } },
            { HeroType.碧霄, new 语言Key(){ 简体中文="{0}", 繁体中文="向怪物釋放冰龍嘯天，對命中的敵人造成{0}的冰霜傷害", 英文="Casts Ice Dragon Roar, dealing {0} Frost damage", 日文="氷龍嘯天を放ち、命中した敵に{0}の氷霜ダメージ", 韩文="빙룡소천을 펼쳐 명중한 적에게 {0}의 빙상 피해", 泰文="ปล่อยมังกรน้ำแข็งคำราม สร้างความเสียหายน้ำแข็ง {0}" } },
            { HeroType.琼霄, new 语言Key(){ 简体中文="{0}", 繁体中文="向怪物釋放暗影定身符，對命中的敵人造成{0}的黑暗傷害，並定身敵人{1}，對相同敵人的定身時間每次衰減10%", 英文="Casts Shadow Bind, dealing {0} Darkness damage and rooting enemies for {1}; root time decays 10% per repeat", 日文="暗影定身符を放ち、{0}の暗黒ダメージを与え敵を{1}定身、同一敵への定身時間は毎回10%減衰", 韩文="암영정신부를 펼쳐 {0}의 암흑 피해를 주고 적을 {1} 속박, 같은 적에게는 속박 시간이 매번 10% 감소", 泰文="ปล่อยยันต์ตรึงเงา สร้างความเสียหายความมืด {0} ตรึงศัตรู {1} เวลาตรึงซ้ำลดลงครั้งละ 10%" } },
            { HeroType.羲和, new 语言Key(){ 简体中文="{0}", 繁体中文="向怪物釋放烈日灼心陣，對命中的敵人造成{0}的火焰傷害，並施加灼燒效果，每秒對敵人造成{1}的火焰傷害，持續{2}", 英文="Casts Blazing Sun Array, dealing {0} Fire damage and burning enemies for {1} Fire damage per second for {2}", 日文="烈日灼心陣を放ち、{0}の火炎ダメージと灼焼効果を付与、毎秒{1}の火炎ダメージ、{2}持続", 韩文="열일작심진을 펼쳐 {0}의 화염 피해와 작열 효과를 부여, 매초 {1}의 화염 피해, {2} 지속", 泰文="ปล่อยค่ายตะวันเพลิงเผาใจ สร้างความเสียหายเพลิง {0} และเผาไหม้ทุกวินาที {1} นาน {2}" } },
            { HeroType.常羲, new 语言Key(){ 简体中文="{0}", 繁体中文="向怪物釋放月華冰封陣，對命中的敵人造成{0}的冰霜傷害，並施加{1}的減速效果，持續{2}", 英文="Casts Moon Ice Seal, dealing {0} Frost damage and slowing enemies by {1} for {2}", 日文="月華氷封陣を放ち、{0}の氷霜ダメージと{1}の減速効果、{2}持続", 韩文="월화빙봉진을 펼쳐 {0}의 빙상 피해와 {1} 감속 효과, {2} 지속", 泰文="ปล่อยค่ายน้ำแข็งจันทรา สร้างความเสียหายน้ำแข็ง {0} และชะลอ {1} นาน {2}" } },
            { HeroType.后羿, new 语言Key(){ 简体中文="{0}", 繁体中文="向怪物發射2支射日箭並穿透一個敵人，對命中的敵人造成{0}的物理傷害", 英文="Fires 2 sun-shooting arrows that pierce one enemy, dealing {0} Physical damage", 日文="射日箭を2本放ち敵1体を貫通、命中した敵に{0}の物理ダメージ", 韩文="사일전 2발을 쏘아 적 1명 관통, 명중한 적에게 {0}의 물리 피해", 泰文="ยิงลูกศรยิงตะวัน 2 ดอก ทะลุศัตรู 1 ตัว สร้างความเสียหายกายภาพ {0}" } },
            { HeroType.云霄, new 语言Key(){ 简体中文="{0}", 繁体中文="向怪物發射冰矢劍氣並穿透敵人，對命中的敵人造成{0}的冰霜傷害", 英文="Fires ice arrow qi, piercing enemies and dealing {0} Frost damage", 日文="氷矢剣気を放ち敵を貫通、命中した敵に{0}の氷霜ダメージ", 韩文="빙시 검기를 쏘아 적을 관통, 명중한 적에게 {0}의 빙상 피해", 泰文="ยิงลูกศรน้ำแข็งทะลุศัตรู สร้างความเสียหายน้ำแข็ง {0}" } },
            { HeroType.女娲, new 语言Key(){ 简体中文="{0}", 繁体中文="對所有英雄施加補天淨化咒，提高所有英雄{0}的冷卻縮減，持續{1}", 英文="Casts Sky-Mending Charm on all heroes, granting {0} cooldown reduction for {1}", 日文="全英雄に補天浄化呪をかけ、全英雄のクールダウン短縮を{0}上昇、{1}持続", 韩文="모든 영웅에게 보천정화주를 걸어 모든 영웅의 재사용 대기시간 감소 {0} 증가, {1} 지속", 泰文="ร่ายคาถาซ่อมฟ้าบริสุทธิ์ให้ฮีโร่ทุกคน ลดคูลดาวน์ {0} นาน {1}" } },
            { HeroType.老子, new 语言Key(){ 简体中文="{0}", 繁体中文="向怪物釋放太清玄冰風，對命中的敵人造成{0}的冰霜傷害，並每秒體積增加{1}", 英文="Casts Taiqing Ice Wind, dealing {0} Frost damage and growing {1} per second", 日文="太清玄氷風を放ち、{0}の氷霜ダメージ、毎秒体積+{1}", 韩文="태청현빙풍을 펼쳐 {0}의 빙상 피해, 매초 크기 +{1}", 泰文="ปล่อยลมน้ำแข็งไท่ชิง สร้างความเสียหายน้ำแข็ง {0} ขนาดเพิ่ม {1} ต่อวินาที" } },
            { HeroType.元始, new 语言Key(){ 简体中文="{0}", 繁体中文="下場靠近怪物，釋放鴻蒙火種圍繞自身，對命中敵人造成{0}的火焰傷害", 英文="Enters battle and summons Primal Fire Seeds around itself, dealing {0} Fire damage", 日文="出陣して怪物に近づき鴻蒙火種を自身の周囲に放ち、{0}の火炎ダメージ", 韩文="출전해 몬스터에 접근, 홍몽화종을 자신 주위에 펼쳐 {0}의 화염 피해", 泰文="ลงสนามใกล้ศัตรู ปล่อยเมล็ดไฟบรรพกาลรอบตัวเอง สร้างความเสียหายเพลิง {0}" } },
            { HeroType.通天, new 语言Key(){ 简体中文="{0}", 繁体中文="向怪物釋放2道戮仙暗矢並穿透2個敵人，對命中敵人造成{0}的黑暗傷害", 英文="Fires 2 immortal-slaying bolts that pierce 2 enemies, dealing {0} Darkness damage", 日文="戮仙暗矢を2道放ち敵2体を貫通、命中した敵に{0}の暗黒ダメージ", 韩文="육선암시 2발을 쏘아 적 2명 관통, 명중한 적에게 {0}의 암흑 피해", 泰文="ยิงลูกธนูสังหารเซียน 2 ดอก ทะลุศัตรู 2 ตัว สร้างความเสียหายความมืด {0}" } },
            { HeroType.鸿钧, new 语言Key(){ 简体中文="{0}", 繁体中文="召喚3道無極天火，對命中敵人造成{0}的火焰傷害", 英文="Summons 3 Limitless Heaven Fires, dealing {0} Fire damage", 日文="無極天火を3道召喚し、命中した敵に{0}の火炎ダメージ", 韩文="무극천화 3개를 소환해 명중한 적에게 {0}의 화염 피해", 泰文="เรียกไฟสวรรค์ไร้ขีด 3 ดวง สร้างความเสียหายเพลิง {0}" } },
            { HeroType.盘古, new 语言Key(){ 简体中文="{0}", 繁体中文="下場靠近怪物，施放2道混沌開天拳，對命中敵人造成{0}的物理傷害", 英文="Enters battle and unleashes 2 Chaos Sky-Splitting Fists, dealing {0} Physical damage", 日文="出陣して怪物に近づき混沌開天拳を2道放ち、{0}の物理ダメージ", 韩文="출전해 몬스터에 접근, 혼돈개천권 2발을 날려 {0}의 물리 피해", 泰文="ลงสนามใกล้ศัตรู ปล่อยหมัดแยกฟ้าบรรพกาล 2 ครั้ง สร้างความเสียหายกายภาพ {0}" } },
        };

        private static readonly Dictionary<语言Type, Dictionary<HeroType, string>> 多语言HeroSkillInfo缓存
            = new Dictionary<语言Type, Dictionary<HeroType, string>>();

        /// <summary>英雄技能介绍：按当前语言即时返回；简中直接返回原表，其他语言用模板+当前数值构建并缓存。</summary>
        public static Dictionary<HeroType, string> 多语言HeroSkillInfoDic
        {
            get
            {
                var lang = PlayerData.S.当前语言;
                if (lang == 语言Type.简体中文) return HeroSkillInfoDic;
                if (多语言HeroSkillInfo缓存.TryGetValue(lang, out var dict)) return dict;

                var D = HeroSkillDamageDic;
                string 伤害(HeroType h, int i, int p = 0) => Get技能伤害string(D[h][i], p);
                string 填(HeroType h, params string[] args) =>
                    HeroSkillInfo多语言模板.TryGetValue(h, out var tpl) ? string.Format(取多语言(tpl), args) : HeroSkillInfoDic[h];

                dict = new Dictionary<HeroType, string>
                {
                    { HeroType.丹童, 填(HeroType.丹童, 伤害(HeroType.丹童, 0, 1)) },
                    { HeroType.土地, 填(HeroType.土地, 伤害(HeroType.土地, 0, 1), 伤害(HeroType.土地, 1)) },
                    { HeroType.河伯, 填(HeroType.河伯, 伤害(HeroType.河伯, 0, 1)) },
                    { HeroType.瑶池仙女, 填(HeroType.瑶池仙女, 伤害(HeroType.瑶池仙女, 1, 2), 伤害(HeroType.瑶池仙女, 0, 1), Get技能伤害string(2, 2)) },
                    { HeroType.石敢当, 填(HeroType.石敢当, 伤害(HeroType.石敢当, 0, 1)) },
                    { HeroType.玄女, 填(HeroType.玄女, 伤害(HeroType.玄女, 0, 1)) },
                    { HeroType.龟丞相, 填(HeroType.龟丞相, 伤害(HeroType.龟丞相, 0, 1), 伤害(HeroType.龟丞相, 1, 1), Get技能伤害string(2, 2)) },
                    { HeroType.太白金星, 填(HeroType.太白金星, 伤害(HeroType.太白金星, 0, 1)) },
                    { HeroType.广目天王, 填(HeroType.广目天王, 伤害(HeroType.广目天王, 0, 1)) },
                    { HeroType.多闻天王, 填(HeroType.多闻天王, 伤害(HeroType.多闻天王, 0, 1)) },
                    { HeroType.雷震子, 填(HeroType.雷震子, 伤害(HeroType.雷震子, 0, 1)) },
                    { HeroType.月老, 填(HeroType.月老, 伤害(HeroType.月老, 0, 1)) },
                    { HeroType.嫦娥, 填(HeroType.嫦娥, 伤害(HeroType.嫦娥, 0, 1)) },
                    { HeroType.杨戬, 填(HeroType.杨戬, 伤害(HeroType.杨戬, 0, 1)) },
                    { HeroType.妲己, 填(HeroType.妲己, 伤害(HeroType.妲己, 0, 1), 伤害(HeroType.妲己, 1, 2)) },
                    { HeroType.牛魔王, 填(HeroType.牛魔王, 伤害(HeroType.牛魔王, 0, 1)) },
                    { HeroType.哪吒, 填(HeroType.哪吒, 伤害(HeroType.哪吒, 0, 1)) },
                    { HeroType.孙悟空, 填(HeroType.孙悟空, 伤害(HeroType.孙悟空, 0, 1)) },
                    { HeroType.碧霄, 填(HeroType.碧霄, 伤害(HeroType.碧霄, 0, 1)) },
                    { HeroType.琼霄, 填(HeroType.琼霄, 伤害(HeroType.琼霄, 0, 1), 伤害(HeroType.琼霄, 1, 2)) },
                    { HeroType.羲和, 填(HeroType.羲和, 伤害(HeroType.羲和, 0, 1), 伤害(HeroType.羲和, 1, 1), 伤害(HeroType.羲和, 2, 2)) },
                    { HeroType.常羲, 填(HeroType.常羲, 伤害(HeroType.常羲, 0, 1), 伤害(HeroType.羲和, 1, 1), 伤害(HeroType.羲和, 2, 2)) },
                    { HeroType.后羿, 填(HeroType.后羿, 伤害(HeroType.后羿, 0, 1)) },
                    { HeroType.云霄, 填(HeroType.云霄, 伤害(HeroType.云霄, 0, 1)) },
                    { HeroType.女娲, 填(HeroType.女娲, 伤害(HeroType.女娲, 0, 1), 伤害(HeroType.女娲, 1, 2)) },
                    { HeroType.老子, 填(HeroType.老子, 伤害(HeroType.老子, 0, 1), 伤害(HeroType.老子, 1, 1)) },
                    { HeroType.元始, 填(HeroType.元始, 伤害(HeroType.元始, 0, 1)) },
                    { HeroType.通天, 填(HeroType.通天, 伤害(HeroType.通天, 0, 1)) },
                    { HeroType.鸿钧, 填(HeroType.鸿钧, 伤害(HeroType.鸿钧, 0, 1)) },
                    { HeroType.盘古, 填(HeroType.盘古, 伤害(HeroType.盘古, 0, 1)) },
                };
                多语言HeroSkillInfo缓存[lang] = dict;
                return dict;
            }
        }

        public static Dictionary<HeroType, string> HeroSkillInfoDic = new Dictionary<HeroType, string>()
        {
            {
                HeroType.丹童,
                "向怪物发出火焰弹，造成" + Get技能伤害string(HeroSkillDamageDic[HeroType.丹童][0], 1) + "的" + Get元素string(YuanSuType.火) +
                "伤害"
            },
            {
                HeroType.土地,
                "向怪物发出暗影弹，造成" + Get技能伤害string(HeroSkillDamageDic[HeroType.土地][0], 1) + "的" +
                Get元素string(YuanSuType.黑暗) + "伤害,并击退敌人" + Get技能伤害string(HeroSkillDamageDic[HeroType.土地][1])
            },
            {
                HeroType.河伯,
                "向怪物发出冰刺冲击，造成2段伤害,每段" + Get技能伤害string(HeroSkillDamageDic[HeroType.河伯][0], 1) + "的" +
                Get元素string(YuanSuType.冰) + "伤害"
            },
            {
                HeroType.瑶池仙女,
                "给随机一位英雄添加持续" + Get技能伤害string(HeroSkillDamageDic[HeroType.瑶池仙女][1], 2) + "的冰霜印记,携带冰霜印记的英雄攻击造成" +
                Get技能伤害string(HeroSkillDamageDic[HeroType.瑶池仙女][0], 1) + "的减速效果,持续" +
                Get技能伤害string(2, 2)
            },

            {
                HeroType.石敢当,
                "向怪物投掷破天锤,对命中的敌人造成" + Get技能伤害string(HeroSkillDamageDic[HeroType.石敢当][0], 1) + "的" +
                Get元素string(YuanSuType.物理) + "伤害"
            },
            {
                HeroType.玄女,
                "对怪物释放七星阵,对命中的敌人造成" + Get技能伤害string(HeroSkillDamageDic[HeroType.玄女][0], 1) + "的" +
                Get元素string(YuanSuType.电) + "伤害"
            },
            {
                HeroType.龟丞相,
                "对怪物释放碎冰术,对命中的敌人造成" + Get技能伤害string(HeroSkillDamageDic[HeroType.龟丞相][0], 1) + "的" +
                Get元素string(YuanSuType.冰) + "伤害,并附加" + Get技能伤害string(HeroSkillDamageDic[HeroType.龟丞相][1], 1) +
                "的减速效果,持续" + Get技能伤害string(2, 2)
            },
            {
                HeroType.太白金星,
                "向怪物发出雷霆弹，造成" + Get技能伤害string(HeroSkillDamageDic[HeroType.太白金星][0], 1) + "的" +
                Get元素string(YuanSuType.电) + "伤害"
            },

            {
                HeroType.广目天王,
                "下场靠近怪物,释放暗影爪,造成2段伤害,每段造成" + Get技能伤害string(HeroSkillDamageDic[HeroType.广目天王][0], 1) + "的" +
                Get元素string(YuanSuType.黑暗) + "伤害"
            },
            {
                HeroType.多闻天王,
                "向怪物发出暗影弹,造成" + Get技能伤害string(HeroSkillDamageDic[HeroType.多闻天王][0], 1) + "的" +
                Get元素string(YuanSuType.黑暗) + "伤害"
            },
            {
                HeroType.雷震子,
                "对怪物释放天雷,对命中的敌人造成" + Get技能伤害string(HeroSkillDamageDic[HeroType.雷震子][0], 1) + "的" +
                Get元素string(YuanSuType.电) + "伤害"
            },
            {
                HeroType.月老,
                "对怪物释放红莲箭,对命中的敌人造成" + Get技能伤害string(HeroSkillDamageDic[HeroType.月老][0], 1) + "的" +
                Get元素string(YuanSuType.火) + "伤害"
            },

            {
                HeroType.嫦娥,
                "对怪物释放月华雷,对命中的敌人造成" + Get技能伤害string(HeroSkillDamageDic[HeroType.嫦娥][0], 1) + "的" +
                Get元素string(YuanSuType.电) + "伤害"
            },
            {
                HeroType.杨戬,
                "向怪物释放天眼破并穿透一个敌人,对命中的敌人造成" + Get技能伤害string(HeroSkillDamageDic[HeroType.杨戬][0], 1) + "的" +
                Get元素string(YuanSuType.电) + "伤害"
            },
            {
                HeroType.妲己,
                "对随机一名英雄施加魅惑,提升该英雄" + Get技能伤害string(HeroSkillDamageDic[HeroType.妲己][0], 1) + "的伤害,并持续" +
                Get技能伤害string(HeroSkillDamageDic[HeroType.妲己][1], 2)
            },
            {
                HeroType.牛魔王,
                "下场靠近怪物,释放蛮牛爆,对命中敌人造成" + Get技能伤害string(HeroSkillDamageDic[HeroType.牛魔王][0], 1) + "的" +
                Get元素string(YuanSuType.物理) + "伤害"
            },

            {
                HeroType.哪吒,
                "下场靠近怪物,吐出三味真火,对命中敌人造成4段" + Get技能伤害string(HeroSkillDamageDic[HeroType.哪吒][0], 1) + "的" +
                Get元素string(YuanSuType.火) + "伤害"
            },
            {
                HeroType.孙悟空,
                "下场靠近怪物,挥动如意金箍棒,对命中敌人造成2段" + Get技能伤害string(HeroSkillDamageDic[HeroType.孙悟空][0], 1) + "的" +
                Get元素string(YuanSuType.物理) + "伤害"
            },
            {
                HeroType.碧霄,
                "向怪物释放冰龙啸天,对命中的敌人造成" + Get技能伤害string(HeroSkillDamageDic[HeroType.碧霄][0], 1) + "的" +
                Get元素string(YuanSuType.冰) + "伤害"
            },
            {
                HeroType.琼霄,
                "向怪物释放暗影定身符,对命中的敌人造成" + Get技能伤害string(HeroSkillDamageDic[HeroType.琼霄][0], 1) + "的" +
                Get元素string(YuanSuType.黑暗) + "伤害,并定身敌人" + Get技能伤害string(HeroSkillDamageDic[HeroType.琼霄][1], 2)+",对相同敌人的定身时间每次衰减10%"
            },

            {
                HeroType.羲和,
                "向怪物释放烈日灼心阵,对命中的敌人造成" + Get技能伤害string(HeroSkillDamageDic[HeroType.羲和][0], 1) + "的" +
                Get元素string(YuanSuType.火) + "伤害,并施加灼烧效果，每秒对敌人造成" +
                Get技能伤害string(HeroSkillDamageDic[HeroType.羲和][1], 1) + "的" + Get元素string(YuanSuType.火) + "伤害,持续" +
                Get技能伤害string(HeroSkillDamageDic[HeroType.羲和][2], 2)
            },
            {
                HeroType.常羲,
                "向怪物释放月华冰封阵,对命中的敌人造成" + Get技能伤害string(HeroSkillDamageDic[HeroType.常羲][0], 1) + "的" +
                Get元素string(YuanSuType.冰) + "伤害,并施加" + Get技能伤害string(HeroSkillDamageDic[HeroType.羲和][1], 1) +
                "的减速效果，持续" + Get技能伤害string(HeroSkillDamageDic[HeroType.羲和][2], 2)
            },
            {
                HeroType.后羿,
                "向怪物发射2支射日箭并穿透一个敌人,对命中的敌人造成" + Get技能伤害string(HeroSkillDamageDic[HeroType.后羿][0], 1) + "的" +
                Get元素string(YuanSuType.物理) + "伤害"
            },
            {
                HeroType.云霄,
                "向怪物发射冰矢剑气并穿透敌人,对命中的敌人造成" + Get技能伤害string(HeroSkillDamageDic[HeroType.云霄][0], 1) + "的" +
                Get元素string(YuanSuType.冰) + "伤害"
            },

            {
                HeroType.女娲,
                "对所有英雄施加补天净化咒，提高所有英雄" + Get技能伤害string(HeroSkillDamageDic[HeroType.女娲][0], 1) + "的冷却缩减,持续" +
                Get技能伤害string(HeroSkillDamageDic[HeroType.女娲][1], 2)
            },
            {
                HeroType.老子,
                "向怪物释放太清玄冰风,对命中的敌人造成" + Get技能伤害string(HeroSkillDamageDic[HeroType.老子][0], 1) + "的" +
                Get元素string(YuanSuType.冰) + "伤害,并每秒体积增加" + Get技能伤害string(HeroSkillDamageDic[HeroType.老子][1], 1)
            },
            {
                HeroType.元始,
                "下场靠近怪物,释放鸿蒙火种围绕自身,对命中敌人造成" + Get技能伤害string(HeroSkillDamageDic[HeroType.元始][0], 1) + "的" +
                Get元素string(YuanSuType.火) + "伤害"
            },
            {
                HeroType.通天,
                "向怪物释放2道戮仙暗矢并穿透2个敌人,对命中敌人造成" + Get技能伤害string(HeroSkillDamageDic[HeroType.通天][0], 1) + "的" +
                Get元素string(YuanSuType.黑暗) + "伤害"
            },

            {
                HeroType.鸿钧,
                "召唤3道无极天火,对命中敌人造成" + Get技能伤害string(HeroSkillDamageDic[HeroType.鸿钧][0], 1) + "的" +
                Get元素string(YuanSuType.火) + "伤害"
            },
            {
                HeroType.盘古,
                "下场靠近怪物,施放2道混沌开天拳,对命中敌人造成" + Get技能伤害string(HeroSkillDamageDic[HeroType.盘古][0], 1) + "的" +
                Get元素string(YuanSuType.物理) + "伤害"
            },
        };

        private static readonly Dictionary<HeroType, 语言Key> 神通名多语言原文 = new Dictionary<HeroType, 语言Key>()
        {
            { HeroType.丹童, new 语言Key(){ 简体中文="焚天狮吼", 繁体中文="焚天獅吼", 英文="Burning Sky Lion Roar", 日文="焚天獅吼", 韩文="분천사후", 泰文="คำรามสิงห์เผาฟ้า" } },
            { HeroType.土地, new 语言Key(){ 简体中文="无相暗影杀", 繁体中文="無相暗影殺", 英文="Formless Shadow Kill", 日文="無相暗影殺", 韩文="무상암영살", 泰文="สังหารเงาไร้รูป" } },
            { HeroType.河伯, new 语言Key(){ 简体中文="玄冥冰河落", 繁体中文="玄冥冰河落", 英文="Mystic Frozen River", 日文="玄冥氷河落", 韩文="현명빙하락", 泰文="ธารน้ำแข็งเวิ้งว้าง" } },
            { HeroType.瑶池仙女, new 语言Key(){ 简体中文="九天霜华阵", 繁体中文="九天霜華陣", 英文="Ninth Heaven Frost Array", 日文="九天霜華陣", 韩文="구천상화진", 泰文="ค่ายน้ำค้างเก้าฟ้า" } },
            { HeroType.石敢当, new 语言Key(){ 简体中文="石破惊天", 繁体中文="石破驚天", 英文="Stone Breaks Heaven", 日文="石破驚天", 韩文="석파경천", 泰文="ศิลาแตกสะท้านฟ้า" } },
            { HeroType.玄女, new 语言Key(){ 简体中文="金雷灭世劫", 繁体中文="金雷滅世劫", 英文="Golden Thunder Calamity", 日文="金雷滅世劫", 韩文="금뢰멸세겁", 泰文="ภัยสายฟ้าทองล้างโลก" } },
            { HeroType.龟丞相, new 语言Key(){ 简体中文="极冰坠落", 繁体中文="極冰墜落", 英文="Absolute Ice Fall", 日文="極氷墜落", 韩文="극빙추락", 泰文="น้ำแข็งนิรันดร์ถล่ม" } },
            { HeroType.太白金星, new 语言Key(){ 简体中文="紫霄神雷矢", 繁体中文="紫霄神雷矢", 英文="Purple Heaven Thunder Arrow", 日文="紫霄神雷矢", 韩文="자소신뢰시", 泰文="ลูกศรสายฟ้าสวรรค์ม่วง" } },
            { HeroType.多闻天王, new 语言Key(){ 简体中文="寂灭魔冲", 繁体中文="寂滅魔衝", 英文="Silent Demon Charge", 日文="寂滅魔衝", 韩文="적멸마충", 泰文="พุ่งสังหารมาร" } },
            { HeroType.广目天王, new 语言Key(){ 简体中文="紫极魔斩", 繁体中文="紫極魔斬", 英文="Purple Pole Demon Slash", 日文="紫極魔斬", 韩文="자극마참", 泰文="ฟันมารขั้วม่วง" } },
            { HeroType.雷震子, new 语言Key(){ 简体中文="九霄雷落", 繁体中文="九霄雷落", 英文="Thunder Falls from Heaven", 日文="九霄雷落", 韩文="구소뢰락", 泰文="สายฟ้าตกจากเก้าฟ้า" } },
            { HeroType.月老, new 语言Key(){ 简体中文="天火燎原", 繁体中文="天火燎原", 英文="Heavenly Fire Spreads", 日文="天火燎原", 韩文="천화요원", 泰文="ไฟสวรรค์ลามทุ่ง" } },
            { HeroType.嫦娥, new 语言Key(){ 简体中文="九天神雷引", 繁体中文="九天神雷引", 英文="Divine Thunder Call", 日文="九天神雷引", 韩文="구천신뢰인", 泰文="เรียกสายฟ้าสวรรค์" } },
            { HeroType.杨戬, new 语言Key(){ 简体中文="九天雷引", 繁体中文="九天雷引", 英文="Heaven Thunder Call", 日文="九天雷引", 韩文="구천뢰인", 泰文="เรียกสายฟ้าเก้าฟ้า" } },
            { HeroType.妲己, new 语言Key(){ 简体中文="幽冥护佑", 繁体中文="幽冥護佑", 英文="Nether Protection", 日文="幽冥護佑", 韩文="유명호우", 泰文="พิทักษ์ยมโลก" } },
            { HeroType.牛魔王, new 语言Key(){ 简体中文="裂天震罡", 繁体中文="裂天震罡", 英文="Sky-Rending Quake", 日文="裂天震罡", 韩文="열천진강", 泰文="สะท้านฟ้าฉีก" } },
            { HeroType.哪吒, new 语言Key(){ 简体中文="八荒炎灭", 繁体中文="八荒炎滅", 英文="Eight Realms Flame", 日文="八荒炎滅", 韩文="팔황염멸", 泰文="เพลิงเผาแปดทิศ" } },
            { HeroType.孙悟空, new 语言Key(){ 简体中文="齐天憾地棍", 繁体中文="齊天憾地棍", 英文="Heaven-Shaking Staff", 日文="齊天憾地棍", 韩文="제천감지곤", 泰文="กระบองสะท้านฟ้าดิน" } },
            { HeroType.碧霄, new 语言Key(){ 简体中文="太阴冰轮阵", 繁体中文="太陰冰輪陣", 英文="Lunar Ice Wheel Array", 日文="太陰氷輪陣", 韩文="태음빙륜진", 泰文="ค่ายวงน้ำแข็งจันทรา" } },
            { HeroType.琼霄, new 语言Key(){ 简体中文="封天锁地", 繁体中文="封天鎖地", 英文="Seal Heaven and Earth", 日文="封天鎖地", 韩文="봉천쇄지", 泰文="ผนึกฟ้าล็อกดิน" } },
            { HeroType.羲和, new 语言Key(){ 简体中文="九天炎符阵", 繁体中文="九天炎符陣", 英文="Ninth Heaven Flame Array", 日文="九天炎符陣", 韩文="구천염부진", 泰文="ค่ายยันต์เพลิงเก้าฟ้า" } },
            { HeroType.常羲, new 语言Key(){ 简体中文="万里冰封", 繁体中文="萬里冰封", 英文="Ten Thousand Li Ice Seal", 日文="万里氷封", 韩文="만리빙봉", 泰文="น้ำแข็งผนึกหมื่นลี้" } },
            { HeroType.后羿, new 语言Key(){ 简体中文="诛天神矢", 繁体中文="誅天神矢", 英文="God-Slaying Arrow", 日文="誅天神矢", 韩文="주천신시", 泰文="ลูกศรสังหารเทพ" } },
            { HeroType.云霄, new 语言Key(){ 简体中文="太一寒光斩", 繁体中文="太一寒光斬", 英文="Taiyi Cold Light Slash", 日文="太一寒光斬", 韩文="태일한광참", 泰文="ฟันแสงหนาวไท่อี" } },
            { HeroType.女娲, new 语言Key(){ 简体中文="诸天净世阵", 繁体中文="諸天淨世陣", 英文="World-Cleansing Array", 日文="諸天浄世陣", 韩文="제천정세진", 泰文="ค่ายชำระโลก" } },
            { HeroType.老子, new 语言Key(){ 简体中文="太清玄冰域", 繁体中文="太清玄冰域", 英文="Taiqing Ice Domain", 日文="太清玄氷域", 韩文="태청현빙역", 泰文="แดนน้ำแข็งไท่ชิง" } },
            { HeroType.通天, new 语言Key(){ 简体中文="诛仙剑阵", 繁体中文="誅仙劍陣", 英文="Immortal-Slaying Sword Array", 日文="誅仙剣陣", 韩文="주선검진", 泰文="ค่ายดาบสังหารเซียน" } },
            { HeroType.元始, new 语言Key(){ 简体中文="焚天九曜光", 繁体中文="焚天九曜光", 英文="Burning Nine Luminaries", 日文="焚天九曜光", 韩文="분천구요광", 泰文="แสงเก้าดาราเผาฟ้า" } },
            { HeroType.盘古, new 语言Key(){ 简体中文="开天辟地", 繁体中文="開天闢地", 英文="World Creation", 日文="開天闢地", 韩文="개천벽지", 泰文="แยกฟ้าเปิดดิน" } },
            { HeroType.鸿钧, new 语言Key(){ 简体中文="混沌灭世炎", 繁体中文="混沌滅世炎", 英文="Chaos World-Ending Flame", 日文="混沌滅世炎", 韩文="혼돈멸세염", 泰文="เปลวบรรพกาลล้างโลก" } },
        };

        public static string Get多语言神通名(HeroType HeroType)
        {
            if (神通名多语言原文.TryGetValue(HeroType, out var key)) return 取多语言(key);
            return 英雄神通配置Dic.TryGetValue(HeroType, out var 配置) ? 配置.name : "";
        }
         public static Dictionary<HeroType, 英雄神通配置Item> 英雄神通配置Dic = new Dictionary<HeroType, 英雄神通配置Item>()
        {
            { HeroType.丹童, new 英雄神通配置Item(){cd = 10,能量 = 10,damage = 100,name="焚天狮吼"} },
            { HeroType.土地, new 英雄神通配置Item(){cd = 10,能量 = 10,damage = 120,name="无相暗影杀"} },
            { HeroType.河伯, new 英雄神通配置Item(){cd = 10,能量 = 10,damage = 120,name="玄冥冰河落"} },
            { HeroType.瑶池仙女, new 英雄神通配置Item(){cd = 10,能量 = 10,damage = 20,name="九天霜华阵"} },

            { HeroType.石敢当, new 英雄神通配置Item(){cd = 12,能量 = 12,damage = 200,name="石破惊天"} },
            { HeroType.玄女, new 英雄神通配置Item(){cd = 12,能量 = 12,damage = 220,name="金雷灭世劫"} },
            { HeroType.龟丞相,new 英雄神通配置Item(){cd = 12,能量 = 12,damage = 250,name="极冰坠落"} },
            { HeroType.太白金星, new 英雄神通配置Item(){cd = 12,能量 = 12,damage = 180,name="紫霄神雷矢"} },

            { HeroType.多闻天王, new 英雄神通配置Item(){cd = 15,能量 = 15,damage = 250,name="寂灭魔冲"} },
            { HeroType.广目天王, new 英雄神通配置Item(){cd = 15,能量 = 15,damage = 250,name="紫极魔斩"} },
            { HeroType.雷震子, new 英雄神通配置Item(){cd = 12,能量 = 12,damage = 300,name="九霄雷落"} },
            { HeroType.月老, new 英雄神通配置Item(){cd = 12,能量 = 12,damage = 300,name="天火燎原"} },

            { HeroType.嫦娥, new 英雄神通配置Item(){cd = 15,能量 = 15,damage = 350,name="九天神雷引"} },
            { HeroType.杨戬, new 英雄神通配置Item(){cd = 15,能量 = 15,damage = 300,name="九天雷引"} },
            { HeroType.妲己, new 英雄神通配置Item(){cd = 15,能量 = 15,damage = 50,name="幽冥护佑"} },
            { HeroType.牛魔王, new 英雄神通配置Item(){cd = 15,能量 = 15,damage = 380,name="裂天震罡"} },

            { HeroType.哪吒, new 英雄神通配置Item(){cd = 18,能量 = 20,damage = 500,name="八荒炎灭"} },
            { HeroType.孙悟空, new 英雄神通配置Item(){cd = 15,能量 = 18,damage = 600,name="齐天憾地棍"} },
            { HeroType.碧霄, new 英雄神通配置Item(){cd = 15,能量 = 18,damage = 500,name="太阴冰轮阵"} },
            { HeroType.琼霄, new 英雄神通配置Item(){cd = 15,能量 = 18,damage = 350,name="封天锁地"} },

            { HeroType.羲和, new 英雄神通配置Item(){cd = 18,能量 = 20,damage = 2500,name="九天炎符阵"} },
            { HeroType.常羲, new 英雄神通配置Item(){cd = 25,能量 = 25,damage = 2500,name="万里冰封"} },
            { HeroType.后羿, new 英雄神通配置Item(){cd = 18,能量 = 18,damage = 1000,name="诛天神矢"} },
            { HeroType.云霄, new 英雄神通配置Item(){cd = 18,能量 = 20,damage = 3000,name="太一寒光斩"} },

            { HeroType.女娲, new 英雄神通配置Item(){cd = 18,能量 = 20,damage = 100,name="诸天净世阵"} },
            { HeroType.老子, new 英雄神通配置Item(){cd = 18,能量 = 20,damage = 12000,name="太清玄冰域"} },
            { HeroType.通天, new 英雄神通配置Item(){cd = 18,能量 = 20,damage = 15000,name="诛仙剑阵"} },
            { HeroType.元始, new 英雄神通配置Item(){cd = 25,能量 = 25,damage = 12000,name="焚天九曜光"}},

            { HeroType.盘古, new 英雄神通配置Item(){cd = 30,能量 = 30,damage = 100000,name="开天辟地"} },
            { HeroType.鸿钧, new 英雄神通配置Item(){cd = 25,能量 = 20,damage = 100000,name="混沌灭世炎"} },

        };
        private static readonly Dictionary<HeroType, 语言Key> Hero神通Info多语言模板 = new Dictionary<HeroType, 语言Key>()
        {
            { HeroType.丹童, new 语言Key(){ 简体中文="{0}", 繁体中文="向怪物釋放焚天獅吼，造成{0}的火焰傷害", 英文="Casts Burning Sky Lion Roar, dealing {0} Fire damage", 日文="焚天獅吼を放ち、{0}の火炎ダメージ", 韩文="분천사후를 펼쳐 {0}의 화염 피해", 泰文="ปล่อยคำรามสิงห์เผาฟ้า สร้างความเสียหายเพลิง {0}" } },
            { HeroType.土地, new 语言Key(){ 简体中文="{0}", 繁体中文="向怪物召喚數條暗影蛇王，每段造成{0}的黑暗傷害", 英文="Summons shadow snake kings, each hit dealing {0} Darkness damage", 日文="暗影蛇王を数体召喚し、每段{0}の暗黒ダメージ", 韩文="암영사왕을 여러 마리 소환해 매 타격 {0}의 암흑 피해", 泰文="เรียกงูเงาหลายตัว แต่ละครั้งสร้างความเสียหายความมืด {0}" } },
            { HeroType.河伯, new 语言Key(){ 简体中文="{0}", 繁体中文="向怪物召喚數條冰晶冥蛇，每段造成{0}的冰霜傷害", 英文="Summons ice crystal snakes, each hit dealing {0} Frost damage", 日文="氷晶冥蛇を数体召喚し、每段{0}の氷霜ダメージ", 韩文="빙정명사를 여러 마리 소환해 매 타격 {0}의 빙상 피해", 泰文="เรียกงูน้ำแข็งหลายตัว แต่ละครั้งสร้างความเสียหายน้ำแข็ง {0}" } },
            { HeroType.瑶池仙女, new 语言Key(){ 简体中文="{0}", 繁体中文="給隨機一位英雄釋放玄冰陣，該英雄造成傷害時有{0}機率凍結敵人", 英文="Grants a random hero the Ice Array; their hits have {0} chance to freeze enemies", 日文="ランダムな英雄1人に玄氷陣を付与、与ダメージ時に{0}の確率で敵を凍結", 韩文="무작위 영웅 1명에게 현빙진을 부여, 피해 시 {0} 확률로 적 빙결", 泰文="มอบค่ายน้ำแข็งให้ฮีโร่สุ่ม 1 คน มีโอกาส {0} แช่แข็งศัตรูเมื่อสร้างความเสียหาย" } },
            { HeroType.石敢当, new 语言Key(){ 简体中文="{0}", 繁体中文="積攢力量衝向敵人，造成{0}的物理範圍傷害", 英文="Charges at enemies, dealing {0} Physical area damage", 日文="力を溜めて敵に突進し、{0}の物理範囲ダメージ", 韩文="힘을 모아 적에게 돌진해 {0}의 물리 범위 피해", 泰文="สะสมพลังพุ่งเข้าหาศัตรู สร้างความเสียหายกายภาพพื้นที่ {0}" } },
            { HeroType.玄女, new 语言Key(){ 简体中文="{0}", 繁体中文="召喚數道滅世金雷，每道造成{0}的雷電傷害", 英文="Summons golden thunderbolts, each dealing {0} Lightning damage", 日文="滅世金雷を数道召喚し、每道{0}の雷電ダメージ", 韩文="멸세금뢰를 여러 개 소환해 매번 {0}의 뇌전 피해", 泰文="เรียกสายฟ้าทองล้างโลกหลายสาย แต่ละสายสร้างความเสียหายสายฟ้า {0}" } },
            { HeroType.龟丞相, new 语言Key(){ 简体中文="{0}", 繁体中文="對怪物釋放冰刺陣，每段造成{0}的冰霜傷害", 英文="Casts the Ice Spike Array, each hit dealing {0} Frost damage", 日文="氷刺陣を放ち、每段{0}の氷霜ダメージ", 韩文="빙자진을 펼쳐 매 타격 {0}의 빙상 피해", 泰文="ปล่อยค่ายหนามน้ำแข็ง แต่ละครั้งสร้างความเสียหายน้ำแข็ง {0}" } },
            { HeroType.太白金星, new 语言Key(){ 简体中文="{0}", 繁体中文="向怪物發射3道紫霄神雷矢，穿透敵人並造成{0}的雷電傷害", 英文="Fires 3 purple thunder arrows, piercing enemies for {0} Lightning damage", 日文="紫霄神雷矢を3道放ち敵を貫通、{0}の雷電ダメージ", 韩文="자소신뢰시 3발을 쏘아 적을 관통, {0}의 뇌전 피해", 泰文="ยิงลูกศรสายฟ้าสวรรค์ม่วง 3 ดอก ทะลุศัตรู สร้างความเสียหายสายฟ้า {0}" } },
            { HeroType.广目天王, new 语言Key(){ 简体中文="{0}", 繁体中文="向怪物釋放紫極魔斬，每段造成{0}的黑暗傷害", 英文="Casts Purple Pole Demon Slash, each hit dealing {0} Darkness damage", 日文="紫極魔斬を放ち、每段{0}の暗黒ダメージ", 韩文="자극마참을 펼쳐 매 타격 {0}의 암흑 피해", 泰文="ปล่อยฟันมารขั้วม่วง แต่ละครั้งสร้างความเสียหายความมืด {0}" } },
            { HeroType.多闻天王, new 语言Key(){ 简体中文="{0}", 繁体中文="釋放寂滅魔衝，每段造成{0}的黑暗傷害", 英文="Casts Silent Demon Charge, each hit dealing {0} Darkness damage", 日文="寂滅魔衝を放ち、每段{0}の暗黒ダメージ", 韩文="적멸마충을 펼쳐 매 타격 {0}의 암흑 피해", 泰文="ปล่อยพุ่งสังหารมาร แต่ละครั้งสร้างความเสียหายความมืด {0}" } },
            { HeroType.雷震子, new 语言Key(){ 简体中文="{0}", 繁体中文="召喚數道紫霄天雷，每道對命中的敵人造成{0}的雷電傷害", 英文="Summons purple heavenly thunder, each dealing {0} Lightning damage", 日文="紫霄天雷を数道召喚し、每道{0}の雷電ダメージ", 韩文="자소천뢰를 여러 개 소환해 매번 {0}의 뇌전 피해", 泰文="เรียกสายฟ้าสวรรค์ม่วงหลายสาย แต่ละสายสร้างความเสียหายสายฟ้า {0}" } },
            { HeroType.月老, new 语言Key(){ 简体中文="{0}", 繁体中文="召喚數道天火，每道對命中的敵人造成{0}的火焰傷害", 英文="Summons heavenly fires, each dealing {0} Fire damage", 日文="天火を数道召喚し、每道{0}の火炎ダメージ", 韩文="천화를 여러 개 소환해 매번 {0}의 화염 피해", 泰文="เรียกไฟสวรรค์หลายดวง แต่ละดวงสร้างความเสียหายเพลิง {0}" } },
            { HeroType.嫦娥, new 语言Key(){ 简体中文="{0}", 繁体中文="召喚數道九霄神雷劍斬擊4次，每次對命中的敵人造成{0}的雷電傷害", 英文="Summons thunder swords that strike 4 times, each dealing {0} Lightning damage", 日文="九霄神雷剣を召喚し4回斬撃、毎回{0}の雷電ダメージ", 韩文="구소신뢰검을 소환해 4회 베어 매번 {0}의 뇌전 피해", 泰文="เรียกดาบสายฟ้า 4 ครั้ง แต่ละครั้งสร้างความเสียหายสายฟ้า {0}" } },
            { HeroType.杨戬, new 语言Key(){ 简体中文="{0}", 繁体中文="召喚九天雷引，造成多段傷害，每段對命中的敵人造成{0}的雷電傷害", 英文="Casts Heaven Thunder Call, each hit dealing {0} Lightning damage", 日文="九天雷引を召喚し多段ダメージ、每段{0}の雷電ダメージ", 韩文="구천뢰인을 소환해 다단 피해, 매 타격 {0}의 뇌전 피해", 泰文="เรียกสายฟ้าเก้าฟ้า สร้างความเสียหายหลายครั้ง ครั้งละ {0} สายฟ้า" } },
            { HeroType.妲己, new 语言Key(){ 简体中文="{0}", 繁体中文="對隨機一名英雄施加幽冥護佑，提升該英雄{0}的暴擊率和暴擊傷害，持續{1}", 英文="Grants a random hero Nether Protection, raising crit rate and crit damage by {0} for {1}", 日文="ランダムな英雄1人に幽冥護佑を付与、その英雄の会心率と会心ダメージを{0}上昇、{1}持続", 韩文="무작위 영웅 1명에게 유명호우를 부여, 치명타율과 치명타 피해 {0} 증가, {1} 지속", 泰文="มอบพิทักษ์ยมโลกให้ฮีโร่สุ่ม 1 คน เพิ่มอัตราคริและดาเมจคริ {0} นาน {1}" } },
            { HeroType.牛魔王, new 语言Key(){ 简体中文="{0}", 繁体中文="下場衝向怪物，釋放3次裂天震罡，對命中敵人造成{0}的物理傷害", 英文="Charges in and casts Sky-Rending Quake 3 times, dealing {0} Physical damage", 日文="出陣して敵に突進、裂天震罡を3回放ち{0}の物理ダメージ", 韩文="출전해 적에게 돌진, 열천진강을 3회 펼쳐 {0}의 물리 피해", 泰文="ลงสนามพุ่งเข้าหาศัตรู ปล่อยสะท้านฟ้าฉีก 3 ครั้ง สร้างความเสียหายกายภาพ {0}" } },
            { HeroType.哪吒, new 语言Key(){ 简体中文="{0}", 繁体中文="召喚數道幽冥鬼火，對命中敵人造成{0}的火焰傷害", 英文="Summons nether ghost fires, dealing {0} Fire damage", 日文="幽冥鬼火を数道召喚し、{0}の火炎ダメージ", 韩文="유명귀화를 여러 개 소환해 {0}의 화염 피해", 泰文="เรียกไฟผีلودหลายดวง สร้างความเสียหายเพลิง {0}" } },
            { HeroType.孙悟空, new 语言Key(){ 简体中文="{0}", 繁体中文="揮動如意金箍棒釋放全部力量，崩天裂地，造成{0}的物理傷害", 英文="Unleashes the Ruyi Staff's full power, shattering heaven and earth for {0} Physical damage", 日文="如意金箍棒を振るい全力を解放、天地を砕き{0}の物理ダメージ", 韩文="여의금고봉을 휘둘러 전력을 해방, 천지를 부수어 {0}의 물리 피해", 泰文="ฟาดกระบองทองปลดปล่อยพลังเต็ม สะท้านฟ้าดิน สร้างความเสียหายกายภาพ {0}" } },
            { HeroType.碧霄, new 语言Key(){ 简体中文="{0}", 繁体中文="向怪物釋放數道太陰冰，對命中的敵人造成{0}的冰霜傷害", 英文="Casts lunar ice, dealing {0} Frost damage", 日文="太陰氷を数道放ち、{0}の氷霜ダメージ", 韩文="태음빙을 여러 개 날려 {0}의 빙상 피해", 泰文="ปล่อยน้ำแข็งจันทรา สร้างความเสียหายน้ำแข็ง {0}" } },
            { HeroType.琼霄, new 语言Key(){ 简体中文="{0}", 繁体中文="向怪物釋放封天鎖地陣，對命中的敵人造成{0}的黑暗傷害，並定身敵人{1}", 英文="Casts Seal Heaven and Earth, dealing {0} Darkness damage and rooting enemies for {1}", 日文="封天鎖地陣を放ち、{0}の暗黒ダメージを与え敵を{1}定身", 韩文="봉천쇄지진을 펼쳐 {0}의 암흑 피해를 주고 적을 {1} 속박", 泰文="ปล่อยค่ายผนึกฟ้าล็อกดิน สร้างความเสียหายความมืด {0} ตรึงศัตรู {1}" } },
            { HeroType.羲和, new 语言Key(){ 简体中文="{0}", 繁体中文="向怪物釋放3道九天炎符陣，對命中的敵人造成{0}的火焰傷害", 英文="Casts 3 Ninth Heaven Flame Arrays, dealing {0} Fire damage", 日文="九天炎符陣を3道放ち、{0}の火炎ダメージ", 韩文="구천염부진 3개를 펼쳐 {0}의 화염 피해", 泰文="ปล่อยค่ายยันต์เพลิงเก้าฟ้า 3 ค่าย สร้างความเสียหายเพลิง {0}" } },
            { HeroType.常羲, new 语言Key(){ 简体中文="{0}", 繁体中文="向怪物釋放大範圍絕對冰封，對命中的敵人造成{0}的冰霜傷害", 英文="Casts a wide Absolute Ice Seal, dealing {0} Frost damage", 日文="大範囲の絶対氷封を放ち、{0}の氷霜ダメージ", 韩文="광범위 절대빙봉을 펼쳐 {0}의 빙상 피해", 泰文="ปล่อยน้ำแข็งผนึกสัมบูรณ์วงกว้าง สร้างความเสียหายน้ำแข็ง {0}" } },
            { HeroType.后羿, new 语言Key(){ 简体中文="{0}", 繁体中文="向怪物急速發射大量射日箭並穿透敵人，對命中的敵人造成{0}的物理傷害", 英文="Rapidly fires many sun-shooting arrows that pierce enemies for {0} Physical damage", 日文="射日箭を大量に速射し敵を貫通、{0}の物理ダメージ", 韩文="사일전을 빠르게 다수 발사해 적을 관통, {0}의 물리 피해", 泰文="ยิงลูกศรยิงตะวันจำนวนมากทะลุศัตรู สร้างความเสียหายกายภาพ {0}" } },
            { HeroType.云霄, new 语言Key(){ 简体中文="{0}", 繁体中文="向怪物釋放3道太一劍斬擊4次，對命中的敵人造成{0}的冰霜傷害", 英文="Casts 3 Taiyi sword strikes 4 times, dealing {0} Frost damage", 日文="太一剣を3道放ち4回斬撃、{0}の氷霜ダメージ", 韩文="태일검 3개를 4회 베어 {0}의 빙상 피해", 泰文="ปล่อยดาบไท่อี 3 ดอก ฟัน 4 ครั้ง สร้างความเสียหายน้ำแข็ง {0}" } },
            { HeroType.女娲, new 语言Key(){ 简体中文="{0}", 繁体中文="對所有英雄施加諸天淨世陣，提高所有英雄{0}的神通傷害，持續{1}", 英文="Grants all heroes World-Cleansing Array, raising their divine skill damage by {0} for {1}", 日文="全英雄に諸天浄世陣をかけ、全英雄の神通ダメージを{0}上昇、{1}持続", 韩文="모든 영웅에게 제천정세진을 걸어 모든 영웅의 신통 피해 {0} 증가, {1} 지속", 泰文="มอบค่ายชำระโลกให้ฮีโร่ทุกคน เพิ่มดาเมจวิชาสวรรค์ {0} นาน {1}" } },
            { HeroType.老子, new 语言Key(){ 简体中文="{0}", 繁体中文="向怪物釋放太清玄冰域，對命中的敵人持續造成{0}的冰霜傷害", 英文="Casts Taiqing Ice Domain, continuously dealing {0} Frost damage", 日文="太清玄氷域を放ち、{0}の氷霜ダメージを継続的に与える", 韩文="태청현빙역을 펼쳐 지속적으로 {0}의 빙상 피해", 泰文="ปล่อยแดนน้ำแข็งไท่ชิง สร้างความเสียหายน้ำแข็ง {0} ต่อเนื่อง" } },
            { HeroType.元始, new 语言Key(){ 简体中文="{0}", 繁体中文="向怪物釋放焚天九曜光，對命中的敵人持續造成{0}的火焰傷害", 英文="Casts Burning Nine Luminaries, continuously dealing {0} Fire damage", 日文="焚天九曜光を放ち、{0}の火炎ダメージを継続的に与える", 韩文="분천구요광을 펼쳐 지속적으로 {0}의 화염 피해", 泰文="ปล่อยแสงเก้าดาราเผาฟ้า สร้างความเสียหายเพลิง {0} ต่อเนื่อง" } },
            { HeroType.通天, new 语言Key(){ 简体中文="{0}", 繁体中文="向怪物釋放誅仙劍陣，對命中敵人造成{0}的黑暗傷害", 英文="Casts Immortal-Slaying Sword Array, dealing {0} Darkness damage", 日文="誅仙剣陣を放ち、{0}の暗黒ダメージ", 韩文="주선검진을 펼쳐 {0}의 암흑 피해", 泰文="ปล่อยค่ายดาบสังหารเซียน สร้างความเสียหายความมืด {0}" } },
            { HeroType.鸿钧, new 语言Key(){ 简体中文="{0}", 繁体中文="向怪物釋放混沌滅世炎，對命中敵人持續造成{0}的火焰傷害", 英文="Casts Chaos World-Ending Flame, continuously dealing {0} Fire damage", 日文="混沌滅世炎を放ち、{0}の火炎ダメージを継続的に与える", 韩文="혼돈멸세염을 펼쳐 지속적으로 {0}의 화염 피해", 泰文="ปล่อยเปลวบรรพกาลล้างโลก สร้างความเสียหายเพลิง {0} ต่อเนื่อง" } },
            { HeroType.盘古, new 语言Key(){ 简体中文="{0}", 繁体中文="向怪物釋放開天闢地，對命中敵人持續造成{0}的物理傷害", 英文="Casts World Creation, continuously dealing {0} Physical damage", 日文="開天闢地を放ち、{0}の物理ダメージを継続的に与える", 韩文="개천벽지를 펼쳐 지속적으로 {0}의 물리 피해", 泰文="ปล่อยแยกฟ้าเปิดดิน สร้างความเสียหายกายภาพ {0} ต่อเนื่อง" } },
        };

        private static readonly Dictionary<语言Type, Dictionary<HeroType, string>> 多语言Hero神通Info缓存
            = new Dictionary<语言Type, Dictionary<HeroType, string>>();

        /// <summary>英雄神通介绍：按当前语言即时返回；简中直接返回原表，其他语言用模板+当前数值构建并缓存。</summary>
        public static Dictionary<HeroType, string> 多语言Hero神通InfoDic
        {
            get
            {
                var lang = PlayerData.S.当前语言;
                if (lang == 语言Type.简体中文) return Hero神通InfoDic;
                if (多语言Hero神通Info缓存.TryGetValue(lang, out var dict)) return dict;

                var D = 英雄神通配置Dic;
                string 伤害(HeroType h) => Get技能伤害string(D[h].damage, 1);
                string 填(HeroType h, params string[] args) =>
                    Hero神通Info多语言模板.TryGetValue(h, out var tpl) ? string.Format(取多语言(tpl), args) : Hero神通InfoDic[h];

                dict = new Dictionary<HeroType, string>
                {
                    { HeroType.丹童, 填(HeroType.丹童, 伤害(HeroType.丹童)) },
                    { HeroType.土地, 填(HeroType.土地, 伤害(HeroType.土地)) },
                    { HeroType.河伯, 填(HeroType.河伯, 伤害(HeroType.河伯)) },
                    { HeroType.瑶池仙女, 填(HeroType.瑶池仙女, 伤害(HeroType.瑶池仙女)) },
                    { HeroType.石敢当, 填(HeroType.石敢当, 伤害(HeroType.石敢当)) },
                    { HeroType.玄女, 填(HeroType.玄女, 伤害(HeroType.玄女)) },
                    { HeroType.龟丞相, 填(HeroType.龟丞相, 伤害(HeroType.龟丞相)) },
                    { HeroType.太白金星, 填(HeroType.太白金星, 伤害(HeroType.太白金星)) },
                    { HeroType.广目天王, 填(HeroType.广目天王, 伤害(HeroType.广目天王)) },
                    { HeroType.多闻天王, 填(HeroType.多闻天王, 伤害(HeroType.多闻天王)) },
                    { HeroType.雷震子, 填(HeroType.雷震子, 伤害(HeroType.雷震子)) },
                    { HeroType.月老, 填(HeroType.月老, 伤害(HeroType.月老)) },
                    { HeroType.嫦娥, 填(HeroType.嫦娥, 伤害(HeroType.嫦娥)) },
                    { HeroType.杨戬, 填(HeroType.杨戬, 伤害(HeroType.杨戬)) },
                    { HeroType.妲己, 填(HeroType.妲己, 伤害(HeroType.妲己), Get技能伤害string(5, 2)) },
                    { HeroType.牛魔王, 填(HeroType.牛魔王, 伤害(HeroType.牛魔王)) },
                    { HeroType.哪吒, 填(HeroType.哪吒, 伤害(HeroType.哪吒)) },
                    { HeroType.孙悟空, 填(HeroType.孙悟空, 伤害(HeroType.孙悟空)) },
                    { HeroType.碧霄, 填(HeroType.碧霄, 伤害(HeroType.碧霄)) },
                    { HeroType.琼霄, 填(HeroType.琼霄, 伤害(HeroType.琼霄), Get技能伤害string(1, 2)) },
                    { HeroType.羲和, 填(HeroType.羲和, 伤害(HeroType.羲和)) },
                    { HeroType.常羲, 填(HeroType.常羲, 伤害(HeroType.羲和)) },
                    { HeroType.后羿, 填(HeroType.后羿, 伤害(HeroType.后羿)) },
                    { HeroType.云霄, 填(HeroType.云霄, 伤害(HeroType.云霄)) },
                    { HeroType.女娲, 填(HeroType.女娲, 伤害(HeroType.女娲), Get技能伤害string(5, 2)) },
                    { HeroType.老子, 填(HeroType.老子, 伤害(HeroType.老子)) },
                    { HeroType.元始, 填(HeroType.元始, 伤害(HeroType.元始)) },
                    { HeroType.通天, 填(HeroType.通天, 伤害(HeroType.通天)) },
                    { HeroType.鸿钧, 填(HeroType.鸿钧, 伤害(HeroType.鸿钧)) },
                    { HeroType.盘古, 填(HeroType.盘古, 伤害(HeroType.盘古)) },
                };
                多语言Hero神通Info缓存[lang] = dict;
                return dict;
            }
        }

        public static Dictionary<HeroType, string> Hero神通InfoDic = new Dictionary<HeroType, string>()
        {
            {
                HeroType.丹童,
                "向怪物释放焚天狮吼，造成" + Get技能伤害string(英雄神通配置Dic[HeroType.丹童].damage, 1) + "的" + Get元素string(YuanSuType.火) +
                "伤害"
            },
            {
                HeroType.土地,
                "向怪物召唤数条暗影蛇王，每段伤害造成" + Get技能伤害string(英雄神通配置Dic[HeroType.土地].damage, 1) + "的" +
                Get元素string(YuanSuType.黑暗) + "伤害" 
            },
            {
                HeroType.河伯,
                "向怪物召唤数条冰晶冥蛇，每段伤害造成" + Get技能伤害string(英雄神通配置Dic[HeroType.河伯].damage, 1) + "的" +
                Get元素string(YuanSuType.冰) + "伤害"
            },
            {
                HeroType.瑶池仙女,
                "给随机一位英雄释放玄冰阵，该英雄造成伤害时有" + Get技能伤害string(英雄神通配置Dic[HeroType.瑶池仙女].damage, 1) + "的概率冻结敌人" 
            },

            {
                HeroType.石敢当,
                "积攒力量冲向敌人，造成" + Get技能伤害string(英雄神通配置Dic[HeroType.石敢当].damage, 1) + "的" +
                Get元素string(YuanSuType.物理) + "范围伤害"
            },
            {
                HeroType.玄女,
                "召唤数道灭世金雷，每道造成" + Get技能伤害string(英雄神通配置Dic[HeroType.玄女].damage, 1) + "的" +
                Get元素string(YuanSuType.电) + "伤害"
            },
            {
                HeroType.龟丞相,
                "对怪物释放冰刺阵，每段伤害造成" + Get技能伤害string(英雄神通配置Dic[HeroType.龟丞相].damage, 1) + "的" +
                Get元素string(YuanSuType.冰) + "伤害" 
            },
            {
                HeroType.太白金星,
                "向怪物发射3道紫霄神雷矢，穿透敌人并造成" + Get技能伤害string(英雄神通配置Dic[HeroType.太白金星].damage, 1) + "的" +
                Get元素string(YuanSuType.电) + "伤害"
            },

            {
                HeroType.广目天王,
                "向怪物释放紫极魔斩，每段造成" + Get技能伤害string(英雄神通配置Dic[HeroType.广目天王].damage, 1) + "的" +
                Get元素string(YuanSuType.黑暗) + "伤害"
            },
            {
                HeroType.多闻天王,
                "释放寂灭魔冲,每段造成" + Get技能伤害string(英雄神通配置Dic[HeroType.多闻天王].damage, 1) + "的" +
                Get元素string(YuanSuType.黑暗) + "伤害"
            },
            {
                HeroType.雷震子,
                "召唤数道紫霄天雷,每道对命中的敌人造成" + Get技能伤害string(英雄神通配置Dic[HeroType.雷震子].damage, 1) + "的" +
                Get元素string(YuanSuType.电) + "伤害"
            },
            {
                HeroType.月老,
                "召唤数道天火,每道对命中的敌人造成" + Get技能伤害string(英雄神通配置Dic[HeroType.月老].damage, 1) + "的" +
                Get元素string(YuanSuType.火) + "伤害"
            },

            {
                HeroType.嫦娥,
                "召唤数道九霄神雷剑斩击4次,每次对命中的敌人造成" + Get技能伤害string(英雄神通配置Dic[HeroType.嫦娥].damage, 1) + "的" +
                Get元素string(YuanSuType.电) + "伤害"
            },
            {
                HeroType.杨戬,
                "召唤九天雷引,造成多段伤害，每段对命中的敌人造成" + Get技能伤害string(英雄神通配置Dic[HeroType.杨戬].damage, 1) + "的" +
                Get元素string(YuanSuType.电) + "伤害"
            },
            {
                HeroType.妲己,
                "对随机一名英雄施加幽冥护佑,提升该英雄" + Get技能伤害string(英雄神通配置Dic[HeroType.妲己].damage, 1) + "的暴击率和暴击伤害，持续" +
                Get技能伤害string(5, 2)
            },
            {
                HeroType.牛魔王,
                "下场冲向怪物,释放3次裂天震罡,对命中敌人造成" + Get技能伤害string(英雄神通配置Dic[HeroType.牛魔王].damage, 1) + "的" +
                Get元素string(YuanSuType.物理) + "伤害"
            },

            {
                HeroType.哪吒,
                "召唤数道幽冥鬼火,对命中敌人造成" + Get技能伤害string(英雄神通配置Dic[HeroType.哪吒].damage, 1) + "的" +
                Get元素string(YuanSuType.火) + "伤害"
            },
            {
                HeroType.孙悟空,
                "挥动如意金箍棒释放全部力量,崩天裂地，造成" + Get技能伤害string(英雄神通配置Dic[HeroType.孙悟空].damage, 1) + "的" +
                Get元素string(YuanSuType.物理) + "伤害"
            },
            {
                HeroType.碧霄,
                "向怪物释放数道太阴冰,对命中的敌人造成" + Get技能伤害string(英雄神通配置Dic[HeroType.碧霄].damage, 1) + "的" +
                Get元素string(YuanSuType.冰) + "伤害"
            },
            {
                HeroType.琼霄,
                "向怪物释放封天锁地阵,对命中的敌人造成" + Get技能伤害string(英雄神通配置Dic[HeroType.琼霄].damage, 1) + "的" +
                Get元素string(YuanSuType.黑暗) + "伤害,并定身敌人" + Get技能伤害string(1, 2)
            },

            {
                HeroType.羲和,
                "向怪物释放3道九天炎符阵,对命中的敌人造成" + Get技能伤害string(英雄神通配置Dic[HeroType.羲和].damage, 1) + "的" +
                Get元素string(YuanSuType.火) + "伤害"
            },
            {
                HeroType.常羲,
                "向怪物释放大范围绝对冰封,对命中的敌人造成" + Get技能伤害string(英雄神通配置Dic[HeroType.羲和].damage, 1) + "的" +
                Get元素string(YuanSuType.冰) + "伤害" 
            },
            {
                HeroType.后羿,
                "向怪物急速发射大量射日箭并穿透敌人,对命中的敌人造成" + Get技能伤害string(英雄神通配置Dic[HeroType.后羿].damage, 1) + "的" +
                Get元素string(YuanSuType.物理) + "伤害"
            },
            {
                HeroType.云霄,
                "向怪物释放3道太一剑斩击4次，对命中的敌人造成" + Get技能伤害string(英雄神通配置Dic[HeroType.云霄].damage, 1) + "的" +
                Get元素string(YuanSuType.冰) + "伤害"
            },

            {
                HeroType.女娲,
                "对所有英雄施加诸天净世阵，提高所有英雄" + Get技能伤害string(英雄神通配置Dic[HeroType.女娲].damage, 1) + "的神通伤害,持续" +
                Get技能伤害string(5, 2)
            },
            {
                HeroType.老子,
                "向怪物释放太清玄冰域,对命中的敌人持续造成" + Get技能伤害string(英雄神通配置Dic[HeroType.老子].damage, 1) + "的" +
                Get元素string(YuanSuType.冰) + "伤害" 
            },
            {
                HeroType.元始,
                "向怪物释放焚天九曜光,对命中的敌人持续造成" + Get技能伤害string(英雄神通配置Dic[HeroType.元始].damage, 1) + "的" +
                Get元素string(YuanSuType.火) + "伤害"
            },
            {
                HeroType.通天,
                "向怪物释放诛仙剑阵,对命中敌人造成" + Get技能伤害string(英雄神通配置Dic[HeroType.通天].damage, 1) + "的" +
                Get元素string(YuanSuType.黑暗) + "伤害"
            },

            {
                HeroType.鸿钧,
                "向怪物释放混沌灭世炎,对命中敌人持续造成" + Get技能伤害string(英雄神通配置Dic[HeroType.鸿钧].damage, 1) + "的" +
                Get元素string(YuanSuType.火) + "伤害"
            },
            {
                HeroType.盘古,
                "向怪物释放开天辟地,对命中敌人持续造成" + Get技能伤害string(英雄神通配置Dic[HeroType.盘古].damage, 1) + "的" +
                Get元素string(YuanSuType.物理) + "伤害"
            },
        };
        
        
        

        public static Dictionary<HeroType, float> HeroAttackTimeDic = new Dictionary<HeroType, float>()
        {
            { HeroType.丹童, 1.5f },
            { HeroType.土地, 1.5f },
            { HeroType.河伯, 3 },
            { HeroType.瑶池仙女, 5 },

            { HeroType.石敢当, 2 },
            { HeroType.玄女, 3 },
            { HeroType.龟丞相, 3 },
            { HeroType.太白金星, 1.5f },

            { HeroType.多闻天王, 1 },
            { HeroType.广目天王, 1f },
            { HeroType.雷震子, 3 },
            { HeroType.月老, 1.5f },

            { HeroType.嫦娥, 3 },
            { HeroType.杨戬, 1.5f },
            { HeroType.妲己, 5 },
            { HeroType.牛魔王, 1.2f },

            { HeroType.哪吒, 1f },
            { HeroType.孙悟空, 1f },
            { HeroType.碧霄, 3 },
            { HeroType.琼霄, 3 },

            { HeroType.羲和, 3 },
            { HeroType.常羲, 3 },
            { HeroType.后羿, 1.5f },
            { HeroType.云霄, 3f },

            { HeroType.女娲, 6 },
            { HeroType.老子, 2 },
            { HeroType.通天, 1.5f },
            { HeroType.元始, 1f },

            { HeroType.盘古, 1f },
            { HeroType.鸿钧, 3 },
        };
        
       

        public static Dictionary<HeroType, HeroSkill> HeroSkillDic = new Dictionary<HeroType, HeroSkill>()
        {
            {
                HeroType.丹童, new HeroSkill()
                {
                    攻击特效List = new List<攻击特效Type>() { 攻击特效Type.普通火魔法弹,攻击特效Type.丹童神通 },
                    PengList = new List<PengType>() { PengType.火虎魔法弹Peng,PengType.丹童神通Peng }
                }
            },
            {
                HeroType.土地, new HeroSkill()
                {
                    攻击特效List = new List<攻击特效Type>() { 攻击特效Type.黑暗魔法弹,攻击特效Type.土地神通 },
                    PengList = new List<PengType>() { PengType.黑暗魔法弹Peng }
                }
            },

            {
                HeroType.河伯, new HeroSkill()
                {
                    攻击特效List = new List<攻击特效Type>() { 攻击特效Type.冰刺,攻击特效Type.河伯神通 },
                    PengList = new List<PengType>()
                }
            },

            {
                HeroType.瑶池仙女, new HeroSkill()
                {
                    攻击特效List = new List<攻击特效Type>() { 攻击特效Type.瑶池冰辅助 },
                    PengList = new List<PengType>()
                }
            },
            {
                HeroType.石敢当, new HeroSkill()
                {
                    攻击特效List = new List<攻击特效Type>() { 攻击特效Type.石敢当锤子 },
                    PengList = new List<PengType>()
                }
            },
            {
                HeroType.玄女, new HeroSkill()
                {
                    攻击特效List = new List<攻击特效Type>() { 攻击特效Type.玄女技能 ,攻击特效Type.玄女神通},
                    PengList = new List<PengType>()
                }
            },
            {
                HeroType.龟丞相, new HeroSkill()
                {
                    攻击特效List = new List<攻击特效Type>() { 攻击特效Type.龟丞相技能 ,攻击特效Type.龟丞相神通},
                    PengList = new List<PengType>()
                }
            },
            {
                HeroType.太白金星, new HeroSkill()
                {
                    攻击特效List = new List<攻击特效Type>() { 攻击特效Type.电魔法弹 ,攻击特效Type.太白金星神通},
                    PengList = new List<PengType>() { PengType.电魔法弹Peng,PengType.电龙魔法弹Peng }
                }
            },
            {
                HeroType.多闻天王, new HeroSkill()
                {
                    攻击特效List = new List<攻击特效Type>() { 攻击特效Type.黑暗花魔法弹 ,攻击特效Type.多闻天王神通},
                    PengList = new List<PengType>() { PengType.黑暗花魔法弹Peng }
                }
            },
            {
                HeroType.广目天王, new HeroSkill()
                {
                    攻击特效List = new List<攻击特效Type>() { 攻击特效Type.广木天王神通 },
                    PengList = new List<PengType>() { PengType.黑暗花魔法弹Peng }
                }
            },
            {
                HeroType.雷震子, new HeroSkill()
                {
                    攻击特效List = new List<攻击特效Type>() { 攻击特效Type.落雷 ,攻击特效Type.雷震子神通},
                    PengList = new List<PengType>() { }
                }
            },
            {
                HeroType.月老, new HeroSkill()
                {
                    攻击特效List = new List<攻击特效Type>() { 攻击特效Type.火虎魔法弹 ,攻击特效Type.月老神通},
                    PengList = new List<PengType>() { PengType.火虎魔法弹Peng }
                }
            },
            {
                HeroType.嫦娥, new HeroSkill()
                {
                    攻击特效List = new List<攻击特效Type>() { 攻击特效Type.嫦娥技能 ,攻击特效Type.嫦娥神通},
                    PengList = new List<PengType>() { }
                }
            },
            {
                HeroType.杨戬, new HeroSkill()
                {
                    攻击特效List = new List<攻击特效Type>() { 攻击特效Type.电龙魔法弹 ,攻击特效Type.杨戬神通},
                    PengList = new List<PengType>() { PengType.电龙魔法弹Peng }
                }
            },
            {
                HeroType.妲己, new HeroSkill()
                {
                    攻击特效List = new List<攻击特效Type>() { 攻击特效Type.黑暗辅助 },
                    PengList = new List<PengType>() { }
                }
            },
            {
                HeroType.牛魔王, new HeroSkill()
                {
                    攻击特效List = new List<攻击特效Type>() { 攻击特效Type.牛魔王技能 ,攻击特效Type.牛魔王神通},
                    PengList = new List<PengType>() { }
                }
            },
            {
                HeroType.哪吒, new HeroSkill()
                {
                    攻击特效List = new List<攻击特效Type>() { 攻击特效Type.喷火 ,攻击特效Type.哪吒神通},
                    PengList = new List<PengType>() { }
                }
            },
            {
                HeroType.孙悟空, new HeroSkill()
                {
                    攻击特效List = new List<攻击特效Type>() { 攻击特效Type.孙悟空棒子 ,攻击特效Type.孙悟空神通},
                    PengList = new List<PengType>() { PengType.火虎魔法弹Peng }
                }
            },
            {
                HeroType.碧霄, new HeroSkill()
                {
                    攻击特效List = new List<攻击特效Type>() { 攻击特效Type.冰龙 ,攻击特效Type.碧霄神通},
                    PengList = new List<PengType>() { }
                }
            },
            {
                HeroType.琼霄, new HeroSkill()
                {
                    攻击特效List = new List<攻击特效Type>() { 攻击特效Type.黑暗符 ,攻击特效Type.琼霄神通},
                    PengList = new List<PengType>() { }
                }
            },
            {
                HeroType.后羿, new HeroSkill()
                {
                    攻击特效List = new List<攻击特效Type>() { 攻击特效Type.物理箭 ,攻击特效Type.后羿神通},
                    PengList = new List<PengType>() { PengType.物理箭Peng }
                }
            },
            {
                HeroType.常羲, new HeroSkill()
                {
                    攻击特效List = new List<攻击特效Type>() { 攻击特效Type.冰符 ,攻击特效Type.常曦神通},
                    PengList = new List<PengType>() { }
                }
            },
            {
                HeroType.羲和, new HeroSkill()
                {
                    攻击特效List = new List<攻击特效Type>() { 攻击特效Type.火符 ,攻击特效Type.羲和神通},
                    PengList = new List<PengType>() { }
                }
            },
            {
                HeroType.云霄, new HeroSkill()
                {
                    攻击特效List = new List<攻击特效Type>() { 攻击特效Type.冰剑气 ,攻击特效Type.云霄神通},
                    PengList = new List<PengType>() { PengType.冰大魔法弹Peng }
                }
            },
            {
                HeroType.老子, new HeroSkill()
                {
                    攻击特效List = new List<攻击特效Type>() { 攻击特效Type.冰旋风 ,攻击特效Type.老子神通},
                    PengList = new List<PengType>() { PengType.冰大魔法弹Peng }
                }
            },

            {
                HeroType.元始, new HeroSkill()
                {
                    攻击特效List = new List<攻击特效Type>() { 攻击特效Type.火球 ,攻击特效Type.元始神通},
                    PengList = new List<PengType>() { PengType.火虎魔法弹Peng }
                }
            },

            {
                HeroType.通天, new HeroSkill()
                {
                    攻击特效List = new List<攻击特效Type>() { 攻击特效Type.黑暗剑气 ,攻击特效Type.通天神通},
                    PengList = new List<PengType>() { PengType.黑暗剑气Peng }
                }
            },

            {
                HeroType.盘古, new HeroSkill()
                {
                    攻击特效List = new List<攻击特效Type>() { 攻击特效Type.盘古拳 ,攻击特效Type.盘古神通},
                    PengList = new List<PengType>() { }
                }
            },

            {
                HeroType.鸿钧, new HeroSkill()
                {
                    攻击特效List = new List<攻击特效Type>() { 攻击特效Type.陨石 ,攻击特效Type.鸿钧神通},
                    PengList = new List<PengType>() { }
                }
            },
        };

        public static Dictionary<ZhiYeType, float> 攻击范围Dic = new Dictionary<ZhiYeType, float>()
        {
            { ZhiYeType.战士, 10 },
            { ZhiYeType.法师, 12 },
            { ZhiYeType.辅助, 10 },
            { ZhiYeType.控制, 12 },
            { ZhiYeType.射手, 14 },
        };
        private static readonly Dictionary<int, 语言Key> SuoTip多语言原文 = new Dictionary<int, 语言Key>()
        {
            { 2, new 语言Key(){ 简体中文="筑基解锁", 繁体中文="築基解鎖", 英文="Unlock at Foundation", 日文="築基で解放", 韩文="축기에서 해금", 泰文="ปลดล็อกที่สร้างรากฐาน" } },
            { 3, new 语言Key(){ 简体中文="金丹解锁", 繁体中文="金丹解鎖", 英文="Unlock at Golden Core", 日文="金丹で解放", 韩文="금단에서 해금", 泰文="ปลดล็อกที่แกนทอง" } },
            { 4, new 语言Key(){ 简体中文="元婴解锁", 繁体中文="元嬰解鎖", 英文="Unlock at Nascent Soul", 日文="元嬰で解放", 韩文="원영에서 해금", 泰文="ปลดล็อกที่วิญญาณอ่อน" } },
            { 5, new 语言Key(){ 简体中文="化神解锁", 繁体中文="化神解鎖", 英文="Unlock at Soul Transformation", 日文="化神で解放", 韩文="화신에서 해금", 泰文="ปลดล็อกที่แปรวิญญาณ" } },
        };

        private static readonly Dictionary<语言Type, Dictionary<int, string>> 多语言SuoTip缓存
            = new Dictionary<语言Type, Dictionary<int, string>>();

        /// <summary>英雄解锁提示：按当前语言即时返回；简中直接返回原表，其他语言构建后缓存。</summary>
        public static Dictionary<int, string> 多语言SuoTipDic
        {
            get
            {
                var lang = PlayerData.S.当前语言;
                if (lang == 语言Type.简体中文) return SuoTipDic;
                if (!多语言SuoTip缓存.TryGetValue(lang, out var dict))
                {
                    dict = new Dictionary<int, string>();
                    foreach (var kv in SuoTipDic)
                        dict[kv.Key] = SuoTip多语言原文.TryGetValue(kv.Key, out var key) ? 取多语言(key) : kv.Value;
                    多语言SuoTip缓存[lang] = dict;
                }
                return dict;
            }
        }

        public static Dictionary<int, string> SuoTipDic = new Dictionary<int, string>()
        {
            { 2, "筑基解锁" },
            { 3, "金丹解锁" },
            { 4, "元婴解锁" },
            { 5, "化神解锁" },
        };
        private static readonly Dictionary<HeroType, 语言Key> HeroName多语言原文 = new Dictionary<HeroType, 语言Key>()
        {
            { HeroType.None, new 语言Key(){ 简体中文="无", 繁体中文="無", 英文="None", 日文="なし", 韩文="없음", 泰文="ไม่มี" } },
            { HeroType.丹童, new 语言Key(){ 简体中文="丹童", 繁体中文="丹童", 英文="Alchemy Boy", 日文="丹童", 韩文="단동", 泰文="เด็กปรุงยา" } },
            { HeroType.土地, new 语言Key(){ 简体中文="土地", 繁体中文="土地", 英文="Earth Lord", 日文="土地", 韩文="토지", 泰文="เทพดิน" } },
            { HeroType.河伯, new 语言Key(){ 简体中文="河伯", 繁体中文="河伯", 英文="River Lord", 日文="河伯", 韩文="하백", 泰文="เทพแม่น้ำ" } },
            { HeroType.瑶池仙女, new 语言Key(){ 简体中文="瑶池仙女", 繁体中文="瑤池仙女", 英文="Jade Pool Fairy", 日文="瑤池仙女", 韩文="요지선녀", 泰文="นางฟ้าสระหยก" } },
            { HeroType.石敢当, new 语言Key(){ 简体中文="石敢当", 繁体中文="石敢當", 英文="Shi Gandang", 日文="石敢當", 韩文="석감당", 泰文="ศิลาค้ำฟ้า" } },
            { HeroType.玄女, new 语言Key(){ 简体中文="玄女", 繁体中文="玄女", 英文="Mystic Maiden", 日文="玄女", 韩文="현녀", 泰文="เทพธิดาลึกลับ" } },
            { HeroType.龟丞相, new 语言Key(){ 简体中文="龟丞相", 繁体中文="龜丞相", 英文="Turtle Chancellor", 日文="亀丞相", 韩文="귀승상", 泰文="อำมาตย์เต่า" } },
            { HeroType.太白金星, new 语言Key(){ 简体中文="太白金星", 繁体中文="太白金星", 英文="Venus Star Lord", 日文="太白金星", 韩文="태백금성", 泰文="ดาวศุกร์" } },
            { HeroType.多闻天王, new 语言Key(){ 简体中文="多闻天王", 繁体中文="多聞天王", 英文="Heavenly King Duowen", 日文="多聞天王", 韩文="다문천왕", 泰文="ท้าวสวรรค์ตั๋วเหวิน" } },
            { HeroType.广目天王, new 语言Key(){ 简体中文="广目天王", 繁体中文="廣目天王", 英文="Heavenly King Guangmu", 日文="広目天王", 韩文="광목천왕", 泰文="ท้าวสวรรค์กวงมู่" } },
            { HeroType.雷震子, new 语言Key(){ 简体中文="雷震子", 繁体中文="雷震子", 英文="Thunder Child", 日文="雷震子", 韩文="뇌진자", 泰文="เทพบุตรสายฟ้า" } },
            { HeroType.月老, new 语言Key(){ 简体中文="月老", 繁体中文="月老", 英文="Moon Lord", 日文="月老", 韩文="월로", 泰文="เทพจันทรา" } },
            { HeroType.嫦娥, new 语言Key(){ 简体中文="嫦娥", 繁体中文="嫦娥", 英文="Chang'e", 日文="嫦娥", 韩文="항아", 泰文="ฉางเอ๋อ" } },
            { HeroType.杨戬, new 语言Key(){ 简体中文="杨戬", 繁体中文="楊戩", 英文="Yang Jian", 日文="楊戩", 韩文="양전", 泰文="หยางเจี่ยน" } },
            { HeroType.妲己, new 语言Key(){ 简体中文="妲己", 繁体中文="妲己", 英文="Daji", 日文="妲己", 韩文="달기", 泰文="ต๋าจี" } },
            { HeroType.牛魔王, new 语言Key(){ 简体中文="牛魔王", 繁体中文="牛魔王", 英文="Bull Demon King", 日文="牛魔王", 韩文="우마왕", 泰文="ราชามารกระทิง" } },
            { HeroType.哪吒, new 语言Key(){ 简体中文="哪吒", 繁体中文="哪吒", 英文="Nezha", 日文="哪吒", 韩文="나타", 泰文="เนจา" } },
            { HeroType.孙悟空, new 语言Key(){ 简体中文="孙悟空", 繁体中文="孫悟空", 英文="Sun Wukong", 日文="孫悟空", 韩文="손오공", 泰文="ซุนหงอคง" } },
            { HeroType.碧霄, new 语言Key(){ 简体中文="碧霄", 繁体中文="碧霄", 英文="Bixiao", 日文="碧霄", 韩文="벽소", 泰文="ปี้เซียว" } },
            { HeroType.琼霄, new 语言Key(){ 简体中文="琼霄", 繁体中文="瓊霄", 英文="Qiongxiao", 日文="瓊霄", 韩文="경소", 泰文="ฉงเซียว" } },
            { HeroType.羲和, new 语言Key(){ 简体中文="羲和", 繁体中文="羲和", 英文="Xihe", 日文="羲和", 韩文="희화", 泰文="ซีเหอ" } },
            { HeroType.常羲, new 语言Key(){ 简体中文="常羲", 繁体中文="常羲", 英文="Changxi", 日文="常羲", 韩文="상희", 泰文="ฉางซี" } },
            { HeroType.后羿, new 语言Key(){ 简体中文="后羿", 繁体中文="后羿", 英文="Houyi", 日文="后羿", 韩文="후예", 泰文="โฮ่วอี้" } },
            { HeroType.云霄, new 语言Key(){ 简体中文="云霄", 繁体中文="雲霄", 英文="Yunxiao", 日文="雲霄", 韩文="운소", 泰文="อวิ๋นเซียว" } },
            { HeroType.女娲, new 语言Key(){ 简体中文="女娲", 繁体中文="女媧", 英文="Nuwa", 日文="女媧", 韩文="여와", 泰文="นฺหวี่วา" } },
            { HeroType.老子, new 语言Key(){ 简体中文="老子", 繁体中文="老子", 英文="Laozi", 日文="老子", 韩文="노자", 泰文="เล่าจื๊อ" } },
            { HeroType.通天, new 语言Key(){ 简体中文="通天", 繁体中文="通天", 英文="Tongtian", 日文="通天", 韩文="통천", 泰文="ทงเทียน" } },
            { HeroType.元始, new 语言Key(){ 简体中文="元始", 繁体中文="元始", 英文="Yuanshi", 日文="元始", 韩文="원시", 泰文="หยวนสือ" } },
            { HeroType.盘古, new 语言Key(){ 简体中文="盘古", 繁体中文="盤古", 英文="Pangu", 日文="盤古", 韩文="반고", 泰文="ผานกู่" } },
            { HeroType.鸿钧, new 语言Key(){ 简体中文="鸿钧", 繁体中文="鴻鈞", 英文="Hongjun", 日文="鴻鈞", 韩文="홍균", 泰文="หงจวิน" } },
        };

        private static readonly Dictionary<语言Type, Dictionary<HeroType, string>> 多语言HeroName缓存
            = new Dictionary<语言Type, Dictionary<HeroType, string>>();

        /// <summary>英雄名：按当前语言即时返回；简中直接返回原表，其他语言构建后缓存。</summary>
        public static Dictionary<HeroType, string> 多语言HeroNameDic
        {
            get
            {
                var lang = PlayerData.S.当前语言;
                if (lang == 语言Type.简体中文) return HeroNameDic;
                if (!多语言HeroName缓存.TryGetValue(lang, out var dict))
                {
                    dict = new Dictionary<HeroType, string>();
                    foreach (var kv in HeroNameDic)
                        dict[kv.Key] = HeroName多语言原文.TryGetValue(kv.Key, out var key) ? 取多语言(key) : kv.Value;
                    多语言HeroName缓存[lang] = dict;
                }
                return dict;
            }
        }

        public static Dictionary<HeroType, string> HeroNameDic = new Dictionary<HeroType, string>()
        {
            { HeroType.丹童, "丹童" },
            { HeroType.土地, "土地" },
            { HeroType.河伯, "河伯" },
            { HeroType.瑶池仙女, "瑶池仙女" },
            { HeroType.石敢当, "石敢当" },
            { HeroType.玄女, "玄女" },
            { HeroType.龟丞相, "龟丞相" },
            { HeroType.太白金星, "太白金星" },
            { HeroType.多闻天王, "多闻天王" },
            { HeroType.广目天王, "广目天王" },
            { HeroType.雷震子, "雷震子" },
            { HeroType.月老, "月老" },
            { HeroType.嫦娥, "嫦娥" },
            { HeroType.杨戬, "杨戬" },
            { HeroType.妲己, "妲己" },
            { HeroType.牛魔王, "牛魔王" },
            { HeroType.哪吒, "哪吒" },
            { HeroType.孙悟空, "孙悟空" },
            { HeroType.碧霄, "碧霄" },
            { HeroType.琼霄, "琼霄" },
            { HeroType.羲和, "羲和" },
            { HeroType.常羲, "常羲" },
            { HeroType.后羿, "后羿" },
            { HeroType.云霄, "云霄" },
            { HeroType.女娲, "女娲" },
            { HeroType.老子, "老子" },
            { HeroType.通天, "通天" },
            { HeroType.元始, "元始" },
            { HeroType.盘古, "盘古" },
            { HeroType.鸿钧, "鸿钧" },
        };



        public static Dictionary<HeroType, PropType> HeroToPropDic = new Dictionary<HeroType, PropType>()
        {
            { HeroType.丹童, PropType.丹童元神 },
            { HeroType.土地, PropType.土地元神 },
            { HeroType.河伯, PropType.河伯元神 },
            { HeroType.瑶池仙女, PropType.瑶池仙女元神 },
            { HeroType.石敢当, PropType.石敢当元神 },
            { HeroType.玄女, PropType.玄女元神 },
            { HeroType.龟丞相, PropType.龟丞相元神 },
            { HeroType.太白金星, PropType.太白金星元神 },
            { HeroType.多闻天王, PropType.多闻天王元神 },
            { HeroType.广目天王, PropType.广目天王元神 },
            { HeroType.雷震子, PropType.雷震子元神 },
            { HeroType.月老, PropType.月老元神 },
            { HeroType.嫦娥, PropType.嫦娥元神 },
            { HeroType.杨戬, PropType.杨戬元神 },
            { HeroType.妲己, PropType.妲己元神 },
            { HeroType.牛魔王, PropType.牛魔王元神 },
            { HeroType.哪吒, PropType.哪吒元神 },
            { HeroType.孙悟空, PropType.孙悟空元神 },
            { HeroType.碧霄, PropType.碧霄元神 },
            { HeroType.琼霄, PropType.琼霄元神 },
            { HeroType.羲和, PropType.羲和元神 },
            { HeroType.常羲, PropType.常羲元神 },
            { HeroType.后羿, PropType.后羿元神 },
            { HeroType.云霄, PropType.云霄元神 },
            { HeroType.女娲, PropType.女娲元神 },
            { HeroType.老子, PropType.老子元神 },
            { HeroType.通天, PropType.通天元神 },
            { HeroType.元始, PropType.元始元神 },
            { HeroType.盘古, PropType.盘古元神 },
            { HeroType.鸿钧, PropType.鸿钧元神 },

        };

        public static Dictionary<HeroType, HeroZhiYeYuanSu> HeroZhiYeDic = new Dictionary<HeroType, HeroZhiYeYuanSu>()
        {
            { HeroType.丹童, new HeroZhiYeYuanSu { zhiYeType = ZhiYeType.射手, yuanSuType = YuanSuType.火 } },
            { HeroType.土地, new HeroZhiYeYuanSu { zhiYeType = ZhiYeType.控制, yuanSuType = YuanSuType.黑暗 } }, // 大地之力
            { HeroType.河伯, new HeroZhiYeYuanSu { zhiYeType = ZhiYeType.法师, yuanSuType = YuanSuType.冰 } }, // 水神
            { HeroType.瑶池仙女, new HeroZhiYeYuanSu { zhiYeType = ZhiYeType.辅助, yuanSuType = YuanSuType.冰 } }, // 瑶池之水

            { HeroType.石敢当, new HeroZhiYeYuanSu { zhiYeType = ZhiYeType.战士, yuanSuType = YuanSuType.物理 } },
            { HeroType.玄女, new HeroZhiYeYuanSu { zhiYeType = ZhiYeType.法师, yuanSuType = YuanSuType.电 } }, // 九天玄女，火
            { HeroType.龟丞相, new HeroZhiYeYuanSu { zhiYeType = ZhiYeType.控制, yuanSuType = YuanSuType.冰 } }, // 水族
            { HeroType.太白金星, new HeroZhiYeYuanSu { zhiYeType = ZhiYeType.射手, yuanSuType = YuanSuType.电 } }, // 金星属金

            { HeroType.多闻天王, new HeroZhiYeYuanSu { zhiYeType = ZhiYeType.射手, yuanSuType = YuanSuType.黑暗 } }, // 北方属水
            { HeroType.广目天王, new HeroZhiYeYuanSu { zhiYeType = ZhiYeType.战士, yuanSuType = YuanSuType.黑暗 } }, // 西方属风，归为电
            { HeroType.雷震子, new HeroZhiYeYuanSu { zhiYeType = ZhiYeType.法师, yuanSuType = YuanSuType.电 } }, // 雷
            { HeroType.月老, new HeroZhiYeYuanSu { zhiYeType = ZhiYeType.射手, yuanSuType = YuanSuType.火 } }, // 姻缘火

            { HeroType.嫦娥, new HeroZhiYeYuanSu { zhiYeType = ZhiYeType.法师, yuanSuType = YuanSuType.电 } }, // 月宫寒
            { HeroType.杨戬, new HeroZhiYeYuanSu { zhiYeType = ZhiYeType.射手, yuanSuType = YuanSuType.电 } }, // 武力
            { HeroType.妲己, new HeroZhiYeYuanSu { zhiYeType = ZhiYeType.辅助, yuanSuType = YuanSuType.黑暗 } }, // 狐妖
            { HeroType.牛魔王, new HeroZhiYeYuanSu { zhiYeType = ZhiYeType.战士, yuanSuType = YuanSuType.物理 } }, // 力量

            { HeroType.哪吒, new HeroZhiYeYuanSu { zhiYeType = ZhiYeType.战士, yuanSuType = YuanSuType.火 } }, // 风火轮
            { HeroType.孙悟空, new HeroZhiYeYuanSu { zhiYeType = ZhiYeType.战士, yuanSuType = YuanSuType.物理 } }, // 金箍棒
            { HeroType.碧霄, new HeroZhiYeYuanSu { zhiYeType = ZhiYeType.法师, yuanSuType = YuanSuType.冰 } }, // 三霄属水
            { HeroType.琼霄, new HeroZhiYeYuanSu { zhiYeType = ZhiYeType.控制, yuanSuType = YuanSuType.黑暗 } },

            { HeroType.后羿, new HeroZhiYeYuanSu { zhiYeType = ZhiYeType.射手, yuanSuType = YuanSuType.物理 } }, // 射日
            { HeroType.常羲, new HeroZhiYeYuanSu { zhiYeType = ZhiYeType.控制, yuanSuType = YuanSuType.冰 } }, // 月母
            { HeroType.羲和, new HeroZhiYeYuanSu { zhiYeType = ZhiYeType.法师, yuanSuType = YuanSuType.火 } }, // 日母
            { HeroType.云霄, new HeroZhiYeYuanSu { zhiYeType = ZhiYeType.射手, yuanSuType = YuanSuType.冰 } }, // 三霄

            { HeroType.女娲, new HeroZhiYeYuanSu { zhiYeType = ZhiYeType.辅助, yuanSuType = YuanSuType.电 } }, // 炼石补天
            { HeroType.老子, new HeroZhiYeYuanSu { zhiYeType = ZhiYeType.法师, yuanSuType = YuanSuType.冰 } }, // 炼丹
            { HeroType.元始, new HeroZhiYeYuanSu { zhiYeType = ZhiYeType.战士, yuanSuType = YuanSuType.火 } }, // 盘古元神，力量
            { HeroType.通天, new HeroZhiYeYuanSu { zhiYeType = ZhiYeType.射手, yuanSuType = YuanSuType.黑暗 } },

            { HeroType.鸿钧, new HeroZhiYeYuanSu { zhiYeType = ZhiYeType.法师, yuanSuType = YuanSuType.火 } }, // 天道雷霆
            { HeroType.盘古, new HeroZhiYeYuanSu { zhiYeType = ZhiYeType.战士, yuanSuType = YuanSuType.物理 } } // 开天辟地，纯粹力量
        };

        

        public static Dictionary<QualityType, List<HeroType>> QualityHeroDic =
            new Dictionary<QualityType, List<HeroType>>()
            {
                {
                    QualityType.黄品,
                    new List<HeroType>()
                        { HeroType.丹童, HeroType.土地, HeroType.河伯, HeroType.瑶池仙女 }
                },
                {
                    QualityType.玄品,
                    new List<HeroType>()
                        { HeroType.石敢当, HeroType.玄女, HeroType.龟丞相, HeroType.太白金星 }
                },
                {
                    QualityType.地品,
                    new List<HeroType>()
                        { HeroType.多闻天王, HeroType.广目天王, HeroType.雷震子, HeroType.月老 }
                },
                {
                    QualityType.天品,
                    new List<HeroType>() { HeroType.嫦娥, HeroType.杨戬, HeroType.妲己, HeroType.牛魔王 }
                },
                {
                    QualityType.宇品,
                    new List<HeroType>() { HeroType.哪吒, HeroType.孙悟空, HeroType.碧霄, HeroType.琼霄 }
                },
                {
                    QualityType.宙品,
                    new List<HeroType>() { HeroType.羲和, HeroType.常羲, HeroType.后羿, HeroType.云霄 }
                },
                { QualityType.洪品, new List<HeroType>() { HeroType.女娲, HeroType.老子, HeroType.通天, HeroType.元始 } },
                { QualityType.荒品, new List<HeroType>() { HeroType.盘古, HeroType.鸿钧 } },
            };
        // 英雄描述多语言原文：简中与 HeroDescDic 逐字一致
        private static readonly Dictionary<HeroType, 语言Key> HeroDesc多语言原文 = new Dictionary<HeroType, 语言Key>()
        {
            // 黄品
            { HeroType.丹童, new 语言Key(){ 简体中文="太上老君座下丹童，掌炉火，识百草之性。", 繁体中文="太上老君座下丹童，掌爐火，識百草之性。", 英文="Laozi's furnace boy, knows all herbs.", 日文="太上老君の丹童、炉火を司り薬草に通ず。", 韩文="태상노군의 단동, 화로를 다루고 약초에 통달.", 泰文="เด็กหม้อยาไท่ชาง รู้สรรพคุณสมุนไพร" } },
            { HeroType.土地, new 语言Key(){ 简体中文="一方社稷之灵，位卑而乐善，知地脉走向。", 繁体中文="一方社稷之靈，位卑而樂善，知地脈走向。", 英文="Local earth spirit, kind, knows leylines.", 日文="土地の霊、位卑しくも善心、地脈を知る。", 韩文="토지신, 낮은 자리지만 선량하고 지맥을 안다.", 泰文="ภูตแห่งแผ่นดิน ใจดี รู้แนวเส้นแร่" } },
            { HeroType.河伯, new 语言Key(){ 简体中文="黄河水伯，冯夷得道，性温而司水。", 繁体中文="黃河水伯，馮夷得道，性溫而司水。", 英文="Yellow River lord, gentle, rules water.", 日文="黄河の水伯、馮夷、温和で水を司る。", 韩文="황하의 수백 풍이, 온화하며 물을 다스린다.", 泰文="เจ้าแม่น้ำเหลือง อ่อนโยน คุมน้ำ" } },
            { HeroType.瑶池仙女, new 语言Key(){ 简体中文="昆仑瑶池之侍女，善歌舞，以仙乐娱宾。", 繁体中文="崑崙瑤池之侍女，善歌舞，以仙樂娛賓。", 英文="Kunlun maid, sings and dances for guests.", 日文="崑崙瑶池の侍女、歌舞を善くし仙楽を奏す。", 韩文="곤륜 요지의 시녀, 가무와 선악에 능하다.", 泰文="นางกำนัลเขาคุนหลุน ร้องรำให้แขก" } },

            // 玄品
            { HeroType.石敢当, new 语言Key(){ 简体中文="泰山灵石所化，刚直不阿，专克邪祟。", 繁体中文="泰山靈石所化，剛直不阿，專剋邪祟。", 英文="Living Taishan stone, upright, anti-evil.", 日文="泰山の霊石の化身、剛直で邪を克す。", 韩文="태산의 영석이 화한 존재, 강직하고 사악을 제압.", 泰文="หินศักดิ์สิทธิ์ไท่ซาน ตรง ร้ายไม่กล้ำกราย" } },
            { HeroType.玄女, new 语言Key(){ 简体中文="九天玄女之门徒，通符箓，善兵法战阵。", 繁体中文="九天玄女之門徒，通符籙，善兵法戰陣。", 英文="Xuannv's pupil, master of talismans and war.", 日文="九天玄女の門徒、符籙と兵法に通ず。", 韩文="구천현녀의 제자, 부적과 병법에 능하다.", 泰文="ศิษย์เสวียนหนี่ เชี่ยวชาญยันต์และพิชัย" } },
            { HeroType.龟丞相, new 语言Key(){ 简体中文="东海龙宫之老臣，万年灵龟，稳重多智。", 繁体中文="東海龍宮之老臣，萬年靈龜，穩重多智。", 英文="Old dragon-court turtle, wise and steady.", 日文="東海龍宮の老臣、万年霊亀、稳重多智。", 韩文="동해 용궁의 노신, 만년 영구, 침착다지.", 泰文="เต่าแก่ราชสำนักมังกร ใจเย็น เฉลียวฉลาด" } },
            { HeroType.太白金星, new 语言Key(){ 简体中文="长庚星君，天庭重臣，性慈而善调解。", 繁体中文="長庚星君，天庭重臣，性慈而善調解。", 英文="Venus star lord, kind heavenly mediator.", 日文="長庚星君、天庭の重臣、慈愛深く調停役。", 韩文="장경성군, 천정의 중신, 자애롭고 중재를 잘함.", 泰文="เทพดาวศุกร์ ผู้ไกล่เกลี่ยใจดีแห่งสวรรค์" } },

            // 地品
            { HeroType.多闻天王, new 语言Key(){ 简体中文="四大天王之一，持混元伞，镇守北洲。", 繁体中文="四大天王之一，持混元傘，鎮守北洲。", 英文="Heavenly King, holds the umbrella, guards north.", 日文="四天王の一、混元傘を持ち北洲を守る。", 韩文="사천왕의 하나, 혼원산을 들고 북주를 지킨다.", 泰文="หนึ่งในสี่เทพราชัน ถือร่ม คุมทิศเหนือ" } },
            { HeroType.广目天王, new 语言Key(){ 简体中文="四大天王之一，缠赤龙，慧眼观三界。", 繁体中文="四大天王之一，纏赤龍，慧眼觀三界。", 英文="Heavenly King, red dragon, sees all realms.", 日文="四天王の一、赤龍を纏い三界を見る。", 韩文="사천왕의 하나, 적룡을 휘감고 삼계를 본다.", 泰文="หนึ่งในสี่เทพราชัน ผูกมังกรแดง มองสามภพ" } },
            { HeroType.雷震子, new 语言Key(){ 简体中文="云中子之徒，食杏实生翼，性烈忠义。", 繁体中文="雲中子之徒，食杏實生翼，性烈忠義。", 英文="Yunzhongzi's winged pupil, fierce and loyal.", 日文="雲中子の弟子、杏を食し翼を得る、忠義。", 韩文="운중자의 제자, 살구를 먹고 날개가 생김, 충의.", 泰文="ศิษย์ยุนจงจื่อ มีปีก เดือดร้อนภักดี" } },
            { HeroType.月老, new 语言Key(){ 简体中文="司姻缘之神，隐于月宫，喜牵红线。", 繁体中文="司姻緣之神，隱於月宮，喜牽紅線。", 英文="Matchmaker god, ties red threads of fate.", 日文="縁結びの神、月宮に隠れ紅線を結ぶ。", 韩文="인연의 신, 월궁에 숨어 홍선을 잇는다.", 泰文="เทพแห่งเนื้อคู่ ซ่อนในวังจันทรา ผูกด้ายแดง" } },

            // 天品
            { HeroType.嫦娥, new 语言Key(){ 简体中文="后羿之妻，服不死药，独居广寒。", 繁体中文="后羿之妻，服不死藥，獨居廣寒。", 英文="Houyi's wife, took elixir, lives on moon.", 日文="后羿の妻、不死薬を服し広寒に独居。", 韩文="후예의 아내, 불사약을 먹고 광한궁에 홀로.", 泰文="ภรรยาของโฮวอี้ กินยาอมตะ อยู่จันทราเดียว" } },
            { HeroType.杨戬, new 语言Key(){ 简体中文="玉帝外甥，玉鼎真人徒，开天眼，心傲。", 繁体中文="玉帝外甥，玉鼎真人徒，開天眼，心傲。", 英文="Jade Emperor's nephew, third eye, proud.", 日文="玉帝の甥、玉鼎真人の弟子、天眼開く、傲慢。", 韩文="옥제의 조카, 옥정진인의 제자, 천안을 열고 오만.", 泰文="หลานของหยกตี้ ตาที่สาม เปิดได้ หยิ่ง" } },
            { HeroType.妲己, new 语言Key(){ 简体中文="冀州苏护之女，狐妖附体，绝世妖妃。", 繁体中文="冀州蘇護之女，狐妖附體，絕世妖妃。", 英文="Fox spirit in a beauty, peerless demon queen.", 日文="冀州蘇護の娘、狐妖憑依、絶世の妖妃。", 韩文="기주 소호의 딸, 호요가 들러붙은 절세 요비.", 泰文="บุตรีซูฮู่ หมาจิ้งจอกเข้าสิง ปีศาจงามที่สุด" } },
            { HeroType.牛魔王, new 语言Key(){ 简体中文="积雷山平天大圣，力大无穷，惧内。", 繁体中文="積雷山平天大聖，力大無窮，懼內。", 英文="Bull Demon King, mighty but henpecked.", 日文="積雷山の平天大聖、怪力無双、恐妻家。", 韩文="적뢰산 평천대성, 괴력무쌍, 공처가.", 泰文="มหาเทพวัวกระทิง กำลังมหาศาล กลัวเมีย" } },

            // 宇品
            { HeroType.哪吒, new 语言Key(){ 简体中文="陈塘关李靖之子，太乙之徒，叛逆重义。", 繁体中文="陳塘關李靖之子，太乙之徒，叛逆重義。", 英文="Li Jing's son, Taiyi's pupil, rebel with honor.", 日文="陳塘関李靖の子、太乙の弟子、反骨の義人。", 韩文="진당관 이정의 아들, 태을의 제자, 반항과 의리.", 泰文="บุตรหลี่จิ้ง ศิษย์ไทอี่ ดื้อแต่มีน้ำใจ" } },
            { HeroType.孙悟空, new 语言Key(){ 简体中文="花果山灵石所化，菩提之徒，齐天大圣。", 繁体中文="花果山靈石所化，菩提之徒，齊天大聖。", 英文="Stone-born Monkey King, Bodhi's pupil.", 日文="花果山の霊石の化身、菩提の弟子、斉天大聖。", 韩文="화과산 영석이 화한 존재, 보리 제자, 제천대성.", 泰文="หงอคงเกิดจากหิน ศิษย์โพธิ์ ราชาวานร" } },
            { HeroType.碧霄, new 语言Key(){ 简体中文="截教门人，赵公明之妹，性烈，姊妹情深。", 繁体中文="截教門人，趙公明之妹，性烈，姊妹情深。", 英文="Jie sect disciple, fierce, loves her sisters.", 日文="截教の門人、趙公明の妹、烈しく姉妹思い。", 韩文="절교 문인, 조공명의 누이, 열정적이고 자매애.", 泰文="ศิษย์ลัทธิเจี๋ย น้องสาวเจากงหมิง ร้ายแต่รักพี่น้อง" } },
            { HeroType.琼霄, new 语言Key(){ 简体中文="截教门人，与碧霄同修，善使金蛟剪。", 繁体中文="截教門人，與碧霄同修，善使金蛟剪。", 英文="Jie sect disciple, wields the golden scissors.", 日文="截教の門人、碧霄と同門、金蛟剪を操る。", 韩文="절교 문인, 벽소와 동문, 금교전을 잘 쓴다.", 泰文="ศิษย์ลัทธิเจี๋ย ใช้กรรไกรทองได้เก่ง" } },

            // 宙品
            { HeroType.羲和, new 语言Key(){ 简体中文="帝俊之妻，太阳女神，驭日车巡天。", 繁体中文="帝俊之妻，太陽女神，馭日車巡天。", 英文="Sun goddess, drives the sun chariot.", 日文="帝俊の妻、太陽の女神、日車を駆る。", 韩文="제준의 아내, 태양 여신, 일거를 몰고 하늘을 순행.", 泰文="เทพีสุริยะ ขับรถสุริยะท่องฟ้า" } },
            { HeroType.常羲, new 语言Key(){ 简体中文="帝俊之妻，月亮女神，主十二月之阴晴。", 繁体中文="帝俊之妻，月亮女神，主十二月之陰晴。", 英文="Moon goddess, rules the twelve months.", 日文="帝俊の妻、月の女神、十二月を司る。", 韩文="제준의 아내, 달 여신, 열두 달을 주관.", 泰文="เทพีจันทรา คุมสิบสองเดือน" } },
            { HeroType.后羿, new 语言Key(){ 简体中文="尧时射日英雄，力能挽弓，思妻郁郁。", 繁体中文="堯時射日英雄，力能挽弓，思妻鬱鬱。", 英文="Archer who shot the suns, pines for his wife.", 日文="堯の時代の射日英雄、弓を挽き妻を思う。", 韩文="요 임금 시절의 사일 영웅, 활을 당기고 아내를 그리워함.", 泰文="วีรบุรุษยิงดวงอาทิตย์ คิดถึงภรรยา" } },
            { HeroType.云霄, new 语言Key(){ 简体中文="三霄之首，摆黄河阵，心善而护短。", 繁体中文="三霄之首，擺黃河陣，心善而護短。", 英文="Eldest of the Sanxiao, kind but protective.", 日文="三霄の長、黄河陣を敷く、心優しく仲間思い。", 韩文="삼소의 우두머리, 황하진을 펼침, 마음 착하고 식구를 감쌈.", 泰文="พี่ใหญ่ซานเซียว ตั้งทัพหวงเหอ ใจดีแต่หวงพวกพ้อง" } },

            // 洪品
            { HeroType.女娲, new 语言Key(){ 简体中文="抟土造人，炼石补天，万物之母，圣德无疆。", 繁体中文="摶土造人，煉石補天，萬物之母，聖德無疆。", 英文="Made mankind, mended heaven, mother of all.", 日文="土を捏ね人を造り天を補う、万物の母。", 韩文="흙을 빚어 사람을 만들고 돌을 다려 하늘을 메움, 만물의 어머니.", 泰文="ปั้นมนุษย์ ซ่อมฟ้า มารดาแห่งสรรพสิ่ง" } },
            { HeroType.老子, new 语言Key(){ 简体中文="太上老君，三清之首，人教教主，无为而化。", 繁体中文="太上老君，三清之首，人教教主，無為而化。", 英文="Taiqing, head of the Three Pure Ones.", 日文="太上老君、三清の首、人教の教主、無為。", 韩文="태상노군, 삼청의 수장, 인교 교주, 무위.", 泰文="ไท่ชิง หัวหน้าสามสุทธิ์" } },
            { HeroType.通天, new 语言Key(){ 简体中文="通天教主，截教教主，有教无类，率性而为。", 繁体中文="通天教主，截教教主，有教無類，率性而為。", 英文="Tongtian, Jie sect leader, teaches all.", 日文="通天教主、截教の教主、有教無類。", 韩文="통천교주, 절교 교주, 유교무류.", 泰文="เจ้าลัทธิเจี๋ย สอนไม่แบ่งชั้น" } },
            { HeroType.元始, new 语言Key(){ 简体中文="元始天尊，阐教教主，盘古元神，万法之源。", 繁体中文="元始天尊，闡教教主，盤古元神，萬法之源。", 英文="Yuanshi Tianzun, source of all dharma.", 日文="元始天尊、闡教の教主、盤古の元神。", 韩文="원시천존, 천교 교주, 반고의 원신.", 泰文="หยวนสือเทียนจุน ต้นกำเนิดธรรมทั้งปวง" } },

            // 荒品
            { HeroType.盘古, new 语言Key(){ 简体中文="开天辟地，身化万物，创世元灵，功盖寰宇。", 繁体中文="開天闢地，身化萬物，創世元靈，功蓋寰宇。", 英文="Split heaven and earth, became the world.", 日文="天地を開き万物と化す、創世の元霊。", 韩文="천지를 열고 만물이 되다, 창세의 원령.", 泰文="เปิดฟ้าแยกดิน กลายเป็นโลก" } },
            { HeroType.鸿钧, new 语言Key(){ 简体中文="鸿钧道祖，天道化身，传道三清，万法归宗。", 繁体中文="鴻鈞道祖，天道化身，傳道三清，萬法歸宗。", 英文="Hongjun, Dao's avatar, taught the Three Pure Ones.", 日文="鴻鈞道祖、天道の化身、三清に道を伝う。", 韩文="홍균도조, 천도의 화신, 삼청에게 도를 전함.", 泰文="หงจุน อาจารย์เต๋า สอนสามสุทธิ์" } },
        };

        private static readonly Dictionary<语言Type, Dictionary<HeroType, string>> 多语言HeroDescDic缓存
            = new Dictionary<语言Type, Dictionary<HeroType, string>>();

        /// <summary>英雄描述：按当前语言即时返回；简中直接返回原表，其他语言构建后缓存。</summary>
        public static Dictionary<HeroType, string> 多语言HeroDescDic
        {
            get
            {
                var lang = PlayerData.S.当前语言;
                if (lang == 语言Type.简体中文) return HeroDescDic;
                if (!多语言HeroDescDic缓存.TryGetValue(lang, out var dict))
                {
                    dict = new Dictionary<HeroType, string>();
                    foreach (var kv in HeroDescDic)
                        dict[kv.Key] = HeroDesc多语言原文.TryGetValue(kv.Key, out var key) ? 取多语言(key) : kv.Value;
                    多语言HeroDescDic缓存[lang] = dict;
                }
                return dict;
            }
        }

        public static Dictionary<HeroType, string> HeroDescDic = new Dictionary<HeroType, string>()
        {
            // 白色（黄品）
            { HeroType.丹童, "太上老君座下丹童，掌炉火，识百草之性。" },
            { HeroType.土地, "一方社稷之灵，位卑而乐善，知地脉走向。" },
            { HeroType.河伯, "黄河水伯，冯夷得道，性温而司水。" },
            { HeroType.瑶池仙女, "昆仑瑶池之侍女，善歌舞，以仙乐娱宾。" },

            // 绿色（玄品）
            { HeroType.石敢当, "泰山灵石所化，刚直不阿，专克邪祟。" },
            { HeroType.玄女, "九天玄女之门徒，通符箓，善兵法战阵。" },
            { HeroType.龟丞相, "东海龙宫之老臣，万年灵龟，稳重多智。" },
            { HeroType.太白金星, "长庚星君，天庭重臣，性慈而善调解。" },

            // 蓝色（地品）
            { HeroType.多闻天王, "四大天王之一，持混元伞，镇守北洲。" },
            { HeroType.广目天王, "四大天王之一，缠赤龙，慧眼观三界。" },
            { HeroType.雷震子, "云中子之徒，食杏实生翼，性烈忠义。" },
            { HeroType.月老, "司姻缘之神，隐于月宫，喜牵红线。" },

            // 紫色（天品）
            { HeroType.嫦娥, "后羿之妻，服不死药，独居广寒。" },
            { HeroType.杨戬, "玉帝外甥，玉鼎真人徒，开天眼，心傲。" },
            { HeroType.妲己, "冀州苏护之女，狐妖附体，绝世妖妃。" },
            { HeroType.牛魔王, "积雷山平天大圣，力大无穷，惧内。" },

            // 橙色（宇品）
            { HeroType.哪吒, "陈塘关李靖之子，太乙之徒，叛逆重义。" },
            { HeroType.孙悟空, "花果山灵石所化，菩提之徒，齐天大圣。" },
            { HeroType.碧霄, "截教门人，赵公明之妹，性烈，姊妹情深。" },
            { HeroType.琼霄, "截教门人，与碧霄同修，善使金蛟剪。" },

            // 粉色（宙品）
            { HeroType.羲和, "帝俊之妻，太阳女神，驭日车巡天。" },
            { HeroType.常羲, "帝俊之妻，月亮女神，主十二月之阴晴。" },
            { HeroType.后羿, "尧时射日英雄，力能挽弓，思妻郁郁。" },
            { HeroType.云霄, "三霄之首，摆黄河阵，心善而护短。" },

            // 红色（洪品）
            { HeroType.女娲, "抟土造人，炼石补天，万物之母，圣德无疆。" },
            { HeroType.老子, "太上老君，三清之首，人教教主，无为而化。" },
            { HeroType.通天, "通天教主，截教教主，有教无类，率性而为。" },
            { HeroType.元始, "元始天尊，阐教教主，盘古元神，万法之源。" },
            // 彩色（荒品）
            { HeroType.盘古, "开天辟地，身化万物，创世元灵，功盖寰宇。" },
            { HeroType.鸿钧, "鸿钧道祖，天道化身，传道三清，万法归宗。" }

        };

        public static Dictionary<HeroType, QualityType> HeroQualityDic = new Dictionary<HeroType, QualityType>()
        {

            // 白色 -> 黄
            { HeroType.丹童, QualityType.黄品 },
            { HeroType.土地, QualityType.黄品 },
            { HeroType.河伯, QualityType.黄品 },
            { HeroType.瑶池仙女, QualityType.黄品 },

            // 绿色 -> 玄
            { HeroType.石敢当, QualityType.玄品 },
            { HeroType.玄女, QualityType.玄品 },
            { HeroType.龟丞相, QualityType.玄品 },
            { HeroType.太白金星, QualityType.玄品 },

            // 蓝色 -> 地
            { HeroType.多闻天王, QualityType.地品 },
            { HeroType.广目天王, QualityType.地品 },
            { HeroType.雷震子, QualityType.地品 },
            { HeroType.月老, QualityType.地品 },

            // 紫色 -> 天
            { HeroType.嫦娥, QualityType.天品 },
            { HeroType.杨戬, QualityType.天品 },
            { HeroType.妲己, QualityType.天品 },
            { HeroType.牛魔王, QualityType.天品 },

            // 橙色 -> 宇
            { HeroType.哪吒, QualityType.宇品 },
            { HeroType.孙悟空, QualityType.宇品 },
            { HeroType.碧霄, QualityType.宇品 },
            { HeroType.琼霄, QualityType.宇品 },

            // 粉色 -> 宙
            { HeroType.羲和, QualityType.宙品 },
            { HeroType.常羲, QualityType.宙品 },
            { HeroType.后羿, QualityType.宙品 },
            { HeroType.云霄, QualityType.宙品 },

            // 红色 -> 洪
            { HeroType.女娲, QualityType.洪品 },
            { HeroType.老子, QualityType.洪品 },
            { HeroType.通天, QualityType.洪品 },
            { HeroType.元始, QualityType.洪品 },
            // 彩色 -> 荒
            { HeroType.盘古, QualityType.荒品 },
            { HeroType.鸿钧, QualityType.荒品 },

        };
    }
}