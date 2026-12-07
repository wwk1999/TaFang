 using System;
 using System.Collections.Generic;
 using Config;
 using UnityEngine;
 using Random = UnityEngine.Random;

 public enum EquipType
 {
  None,
  衣服,
  头盔,
  鞋子,
  护手,
  戒指,
  项链,
 }

 public class 附加属性Item
 {
     public QualityType Type;
     public float minCount;
     public float maxCount;
 }
 public class 附加属性
 {
     public 附加属性Type 附加属性Type;
     public QualityType  QualityType;
     public float count;
     public bool IsSuo;
     public bool 无暇;
 }
 public enum 附加属性Type
 {
     None,
     最终伤害,
     装备基础属性增幅,
     射手伤害增幅,
     法师伤害增幅,
     控制伤害增幅,
     战士伤害增幅,
     普通怪伤害增幅,
     精英怪伤害增幅,
     首领伤害增幅,
     暴击率,
     物理伤害,
     火焰伤害,
     冰霜伤害,
     雷电伤害,
     黑暗伤害,
     城墙血量,
 }

 public class 材料Item
 {
     public float 材料数量;
     public float 灵气数量;
 }

 public class 词条Item
 {
     public QualityType QualityType;
     public 附加属性Type 附加属性Type;
     public float count;
     public bool 无暇;
 }

 public class EquipConfig
 {
     public static float 无暇词条加成 = 300;
     public static float 无暇套装加成1 = 50;
     public static float 无暇套装加成2 = 100;
     public static float 无暇套装加成3 = 300;
     private static readonly Dictionary<附加属性Type, 语言Key> 排序String多语言原文 = new Dictionary<附加属性Type, 语言Key>()
     {
         { 附加属性Type.None, new 语言Key(){ 简体中文="无排序", 繁体中文="無排序", 英文="No Sorting", 日文="並べ替えなし", 韩文="정렬 없음", 泰文="ไม่เรียงลำดับ" } },
         { 附加属性Type.最终伤害, new 语言Key(){ 简体中文="按最终伤害排序", 繁体中文="按最終傷害排序", 英文="Sort by Final DMG", 日文="最終ダメージで並べ替え", 韩文="최종 피해순 정렬", 泰文="เรียงตามความเสียหายสุดท้าย" } },
         { 附加属性Type.装备基础属性增幅, new 语言Key(){ 简体中文="按装备增幅排序", 繁体中文="按裝備增幅排序", 英文="Sort by Equip Boost", 日文="装備増幅で並べ替え", 韩文="장비 증폭순 정렬", 泰文="เรียงตามเพิ่มพลังอุปกรณ์" } },
         { 附加属性Type.射手伤害增幅, new 语言Key(){ 简体中文="按射手增幅排序", 繁体中文="按射手增幅排序", 英文="Sort by Marksman Boost", 日文="射手増幅で並べ替え", 韩文="사수 증폭순 정렬", 泰文="เรียงตามเพิ่มพลังพลธนู" } },
         { 附加属性Type.法师伤害增幅, new 语言Key(){ 简体中文="按法师增幅排序", 繁体中文="按法師增幅排序", 英文="Sort by Mage Boost", 日文="法師増幅で並べ替え", 韩文="법사 증폭순 정렬", 泰文="เรียงตามเพิ่มพลังจอมเวท" } },
         { 附加属性Type.控制伤害增幅, new 语言Key(){ 简体中文="按控制增幅排序", 繁体中文="按控制增幅排序", 英文="Sort by Control Boost", 日文="制御増幅で並べ替え", 韩文="제어 증폭순 정렬", 泰文="เรียงตามเพิ่มพลังควบคุม" } },
         { 附加属性Type.战士伤害增幅, new 语言Key(){ 简体中文="按战士增幅排序", 繁体中文="按戰士增幅排序", 英文="Sort by Warrior Boost", 日文="戦士増幅で並べ替え", 韩文="전사 증폭순 정렬", 泰文="เรียงตามเพิ่มพลังนักรบ" } },
         { 附加属性Type.普通怪伤害增幅, new 语言Key(){ 简体中文="按普通怪增幅排序", 繁体中文="按普通怪增幅排序", 英文="Sort by Normal Boost", 日文="通常敵増幅で並べ替え", 韩文="일반몹 증폭순 정렬", 泰文="เรียงตามเพิ่มพลังมอนธรรมดา" } },
         { 附加属性Type.精英怪伤害增幅, new 语言Key(){ 简体中文="按精英怪增幅排序", 繁体中文="按精英怪增幅排序", 英文="Sort by Elite Boost", 日文="精鋭敵増幅で並べ替え", 韩文="정예몹 증폭순 정렬", 泰文="เรียงตามเพิ่มพลังมอนชั้นสูง" } },
         { 附加属性Type.首领伤害增幅, new 语言Key(){ 简体中文="按首领增幅排序", 繁体中文="按首領增幅排序", 英文="Sort by Boss Boost", 日文="ボス増幅で並べ替え", 韩文="보스 증폭순 정렬", 泰文="เรียงตามเพิ่มพลังบอส" } },
         { 附加属性Type.暴击率, new 语言Key(){ 简体中文="按暴击率排序", 繁体中文="按暴擊率排序", 英文="Sort by Crit Rate", 日文="会心率で並べ替え", 韩文="치명타율순 정렬", 泰文="เรียงตามอัตราคริ" } },
         { 附加属性Type.物理伤害, new 语言Key(){ 简体中文="按物理伤害排序", 繁体中文="按物理傷害排序", 英文="Sort by Physical DMG", 日文="物理ダメージで並べ替え", 韩文="물리 피해순 정렬", 泰文="เรียงตามความเสียหายกายภาพ" } },
         { 附加属性Type.火焰伤害, new 语言Key(){ 简体中文="按火焰伤害排序", 繁体中文="按火焰傷害排序", 英文="Sort by Fire DMG", 日文="火炎ダメージで並べ替え", 韩文="화염 피해순 정렬", 泰文="เรียงตามความเสียหายเพลิง" } },
         { 附加属性Type.冰霜伤害, new 语言Key(){ 简体中文="按冰霜伤害排序", 繁体中文="按冰霜傷害排序", 英文="Sort by Frost DMG", 日文="氷霜ダメージで並べ替え", 韩文="빙상 피해순 정렬", 泰文="เรียงตามความเสียหายน้ำแข็ง" } },
         { 附加属性Type.雷电伤害, new 语言Key(){ 简体中文="按雷电伤害排序", 繁体中文="按雷電傷害排序", 英文="Sort by Lightning DMG", 日文="雷電ダメージで並べ替え", 韩文="뇌전 피해순 정렬", 泰文="เรียงตามความเสียหายสายฟ้า" } },
         { 附加属性Type.黑暗伤害, new 语言Key(){ 简体中文="按黑暗伤害排序", 繁体中文="按黑暗傷害排序", 英文="Sort by Dark DMG", 日文="暗黒ダメージで並べ替え", 韩文="암흑 피해순 정렬", 泰文="เรียงตามความเสียหายความมืด" } },
         { 附加属性Type.城墙血量, new 语言Key(){ 简体中文="按城墙血量排序", 繁体中文="按城牆血量排序", 英文="Sort by Wall HP", 日文="城壁HPで並べ替え", 韩文="성벽 체력순 정렬", 泰文="เรียงตามพลังกำแพง" } },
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

     public static string Get多语言排序String(附加属性Type type)
     {
         if (排序String多语言原文.TryGetValue(type, out var key)) return 取多语言(key);
         return 取多语言(new 语言Key(){ 简体中文="未知排序", 繁体中文="未知排序", 英文="Unknown", 日文="不明", 韩文="알 수 없음", 泰文="ไม่ทราบ" });
     }

     public static string Get排序String(附加属性Type type)
     {
         switch (type)
         {
             case 附加属性Type.None:
                 return "无排序";
             case 附加属性Type.最终伤害:
                 return "按最终伤害排序";
             case 附加属性Type.装备基础属性增幅:
                 return "按装备增幅排序";
             case 附加属性Type.射手伤害增幅:
                 return "按射手增幅排序";
             case 附加属性Type.法师伤害增幅:
                 return "按法师增幅排序";
             case 附加属性Type.控制伤害增幅:
                 return "按控制增幅排序";
             case 附加属性Type.战士伤害增幅:
                 return "按战士增幅排序";
             case 附加属性Type.普通怪伤害增幅:
                 return "按普通怪增幅排序";
             case 附加属性Type.精英怪伤害增幅:
                 return "按精英怪增幅排序";
             case 附加属性Type.首领伤害增幅:
                 return "按首领增幅排序";
             case 附加属性Type.暴击率:
                 return "按暴击率排序";
             case 附加属性Type.物理伤害:
                 return "按物理伤害排序";
             case 附加属性Type.火焰伤害:
                 return "按火焰伤害排序";
             case 附加属性Type.冰霜伤害:
                 return "按冰霜伤害排序";
             case 附加属性Type.雷电伤害:
                 return "按雷电伤害排序";
             case 附加属性Type.黑暗伤害:
                 return "按黑暗伤害排序";
             case 附加属性Type.城墙血量:
                 return "按城墙血量排序";
             default:
                 return "未知排序";
         }
     }
     public static 词条Item Get词条(QualityType qualityType)
     {
         List<float> list = 强化词条概率Dic[qualityType];
         float random=Random.Range(0f, 100f);
         float count = 0;
         int value = 0;
         foreach (var item in list)
         {
             count += item;
             if (random > count)
             {
                 value++;
             }
             else
             {
                 break;
             }
         }
         QualityType quality=(QualityType)(value+2);
         float 无暇random=Random.Range(0f, 100f);
         bool 无暇 = false;
         int random1=Random.Range(1, Enum.GetValues(typeof(附加属性Type)).Length);
         附加属性Type 附加属性Type = (附加属性Type)random1;
         float randomcount = Random.Range(附加属性数值Dic[附加属性Type][(int)(quality - 2)].minCount,
             附加属性数值Dic[附加属性Type][(int)(quality - 2)].maxCount);
         if (无暇random < 1f * (1f + 属性config.仙子总属性.无暇洗练概率增加 / 100f))
         {
             无暇 = true;
             randomcount = 附加属性数值Dic[附加属性Type][(int)(quality - 2)].maxCount;
         }
         return new 词条Item() { 附加属性Type = 附加属性Type, QualityType = quality,count=randomcount,无暇= 无暇};
     }
     public static Dictionary<QualityType, List<float>> 强化词条概率Dic = new Dictionary<QualityType, List<float>>()
     {
         { QualityType.玄品, new List<float>() { 100 } },
         { QualityType.地品, new List<float>() { 60,40 } },
         { QualityType.天品, new List<float>() { 30,50,20 } },
         { QualityType.宇品, new List<float>() { 0,55,25,20 } },
         { QualityType.宙品, new List<float>() { 0,0,55,30,15} },
         { QualityType.洪品, new List<float>() { 0,0,0,55,30,15} },
         { QualityType.荒品, new List<float>() { 0,0,0,45,20,25,10} },
     };

     public static float Get洗练灵气(float 基础灵气)
     {
          // 必须保持float运算，不能RoundToInt：高等级灵气远超int上限，转int会溢出成负数
          return 基础灵气 * (1f - Mathf.Clamp(属性config.仙子总属性.洗练灵气消耗减少, 0f, 100f) / 100f);
     }

     public static 材料Item Get强化材料(int level)
     {
         材料Item 材料Item = new 材料Item();
         if (level <= 10)
         {
             材料Item.材料数量 = 2;
             材料Item.灵气数量 = 200;
         }else if (level <= 20)
         {
             材料Item.材料数量 = 5;
             材料Item.灵气数量 = 1000;
         }
         else if (level <= 30)
         {
             材料Item.材料数量 = 20;
             材料Item.灵气数量 = 10000;
         }
         else if (level <= 40)
         {
             材料Item.材料数量 = 60;
             材料Item.灵气数量 = 100000;
         }
         else if (level <= 50)
         {
             材料Item.材料数量 = 120;
             材料Item.灵气数量 = 1000000;
         }
         else if (level <= 60)
         {
             材料Item.材料数量 = 200;
             材料Item.灵气数量 = 30000000;
         }
         else if (level <= 70)
         {
             材料Item.材料数量 = 300;
             材料Item.灵气数量 = 1000000000;
         }else if (level <= 80)
         {
             材料Item.材料数量 = 500;
             材料Item.灵气数量 = 100000000000f;
         }
         else if (level <= 90)
         {
             材料Item.材料数量 = 800;
             材料Item.灵气数量 = 10000000000000f;
         }
         else 
         {
             材料Item.材料数量 = 1200;
             材料Item.灵气数量 = 100000000000000f;
         }

         // 必须保持float运算，不能RoundToInt：高等级灵气远超int上限，转int会溢出成负数
         材料Item.灵气数量 = 材料Item.灵气数量 * (1f - Mathf.Clamp(属性config.仙子总属性.强化灵气消耗减少, 0f, 100f) / 100f);
         return 材料Item;
     }
     public static Dictionary<QualityType, 材料Item> 洗练材料Dic = new Dictionary<QualityType, 材料Item>()
     {
         { QualityType.黄品 ,new 材料Item(){材料数量 = 0,灵气数量=0}},
         { QualityType.玄品 ,new 材料Item(){材料数量 = 1,灵气数量=500}},
         { QualityType.地品 ,new 材料Item(){材料数量 = 2,灵气数量=1500}},
         { QualityType.天品 ,new 材料Item(){材料数量 = 3,灵气数量=5000}},
         { QualityType.宇品 ,new 材料Item(){材料数量 = 4,灵气数量=30000}},
         { QualityType.宙品 ,new 材料Item(){材料数量 = 5,灵气数量=100000}},
         { QualityType.洪品 ,new 材料Item(){材料数量 = 6,灵气数量=500000}},
         { QualityType.荒品 ,new 材料Item(){材料数量 = 7,灵气数量=3000000}},

     };
     public static Dictionary<EquipType, List<string>> EquipNameDic = new Dictionary<EquipType, List<string>>()
     {
         {
             EquipType.衣服,
             new List<string>
             {
                 "凡尘衣",      // 白
                 "竹影甲",      // 绿
                 "沧浪袍",      // 蓝
                 "星陨袍",      // 紫
                 "烈阳战袍",    // 橙
                 "幻梦霓裳",    // 粉
                 "至尊圣甲",    // 红
                 "混沌无极袍"   // 彩
             }
         },
         {
             EquipType.头盔,
             new List<string>
             {
                 "束发巾",      // 白
                 "木灵冠",      // 绿
                 "天澜冠",      // 蓝
                 "幽夜盔",      // 紫
                 "烈阳冠",      // 橙
                 "幻月盔",      // 粉
                 "焚天冠",      // 红
                 "太初玄天冠"   // 彩
             }
         },
         {
             EquipType.鞋子,
             new List<string>
             {
                 "踏云履",      // 白
                 "林风靴",      // 绿
                 "沧浪靴",      // 蓝
                 "星霄靴",      // 紫
                 "烈炎靴",      // 橙
                 "幻蝶靴",      // 粉
                 "业火靴",      // 红
                 "星辰逐风履"   // 彩
             }
         },
         {
             EquipType.护手,
             new List<string>
             {
                 "云袖",        // 白
                 "灵藤护臂",    // 绿
                 "霜钢护手",    // 蓝
                 "星晶护臂",    // 紫
                 "炎金护手",    // 橙
                 "幻玉护手",    // 粉
                 "血魔护手",    // 红
                 "混沌护天臂"   // 彩
             }
         },
         {
             EquipType.戒指,
             new List<string>
             {
                 "凡木戒",      // 白
                 "玄铜戒",      // 绿
                 "寒玉戒",      // 蓝
                 "星金戒",      // 紫
                 "烈阳戒",      // 橙
                 "幻晶戒",      // 粉
                 "业火戒",      // 红
                 "洪荒至尊戒"   // 彩
             }
         },
         {
             EquipType.项链,
             new List<string>
             {
                 "陨石链",      // 白
                 "灵石链",      // 绿
                 "冰晶链",      // 蓝
                 "星玉链",      // 紫
                 "火金链",      // 橙
                 "幻贝链",      // 粉
                 "炎龙链",      // 红
                 "混沌星云链"   // 彩
             }
         }
     };
     public static QualityType GetEquipQuality(EquipType type)
     {
         int level = PlayerData.S.EquipLevelDic[type];
         if (level <= 10)
         {
             return QualityType.黄品;
         }else if (level <= 20)
         {
             return QualityType.玄品;
         }
         else if (level <= 30)
         {
             return QualityType.地品;
         }
         else if (level <= 40)
         {
             return QualityType.天品;
         }
         else if (level <= 50)
         {
             return QualityType.宇品;
         }
         else if (level <= 60)
         {
             return QualityType.宙品;
         }
         else if (level <= 70)
         {
             return QualityType.洪品;
         }
         else
         {
             return QualityType.荒品;
         }
     }
     public static Dictionary<附加属性Type, string> 附加属性NameDic = new Dictionary<附加属性Type, string>()
     {
         { 附加属性Type.最终伤害, "最终伤害" },
         { 附加属性Type.装备基础属性增幅, "装备基础属性增幅" },
         { 附加属性Type.射手伤害增幅, "射手伤害增幅" },
         { 附加属性Type.法师伤害增幅, "法师伤害增幅" },
         { 附加属性Type.控制伤害增幅, "控制伤害增幅" },
         { 附加属性Type.战士伤害增幅, "战士伤害增幅" },
         { 附加属性Type.普通怪伤害增幅, "普通怪伤害增幅" },
         { 附加属性Type.精英怪伤害增幅, "精英怪伤害增幅" },
         { 附加属性Type.首领伤害增幅, "首领伤害增幅" },
         { 附加属性Type.暴击率, "暴击率" },
         { 附加属性Type.物理伤害, "物理伤害" },
         { 附加属性Type.火焰伤害, "火焰伤害" },
         { 附加属性Type.冰霜伤害, "冰霜伤害" },
         { 附加属性Type.雷电伤害, "雷电伤害" },
         { 附加属性Type.黑暗伤害, "黑暗伤害" },
         { 附加属性Type.城墙血量, "城墙血量" },
     };

     public static Dictionary<附加属性Type, Func<float>> 装备附加属性数值Dic = new Dictionary<附加属性Type, Func<float>>()
     {
         { 附加属性Type.装备基础属性增幅, () => Get装备附加属性数值(附加属性Type.装备基础属性增幅) },
         { 附加属性Type.射手伤害增幅, () => Get装备附加属性数值(附加属性Type.射手伤害增幅) },
         { 附加属性Type.法师伤害增幅, () => Get装备附加属性数值(附加属性Type.法师伤害增幅) },
         { 附加属性Type.控制伤害增幅, () => Get装备附加属性数值(附加属性Type.控制伤害增幅) },
         { 附加属性Type.战士伤害增幅, () => Get装备附加属性数值(附加属性Type.战士伤害增幅) },
         { 附加属性Type.普通怪伤害增幅, () => Get装备附加属性数值(附加属性Type.普通怪伤害增幅) },
         { 附加属性Type.精英怪伤害增幅, () => Get装备附加属性数值(附加属性Type.精英怪伤害增幅) },
         { 附加属性Type.首领伤害增幅, () => Get装备附加属性数值(附加属性Type.首领伤害增幅) },
         { 附加属性Type.暴击率, () => Get装备附加属性数值(附加属性Type.暴击率) },
         { 附加属性Type.最终伤害, () => Get装备附加属性数值(附加属性Type.最终伤害) },
         { 附加属性Type.物理伤害, () => Get装备附加属性数值(附加属性Type.物理伤害) },
         { 附加属性Type.火焰伤害, () => Get装备附加属性数值(附加属性Type.火焰伤害) },
         { 附加属性Type.冰霜伤害, () => Get装备附加属性数值(附加属性Type.冰霜伤害) },
         { 附加属性Type.雷电伤害, () => Get装备附加属性数值(附加属性Type.雷电伤害) },
         { 附加属性Type.黑暗伤害, () => Get装备附加属性数值(附加属性Type.黑暗伤害) },
         { 附加属性Type.城墙血量, () => Get装备附加属性数值(附加属性Type.城墙血量) },
     };

     public static float 装备每等级词条效果 = 2;
     public static float Get装备附加属性数值(附加属性Type type)
     {
         float count = 0;
         int 头盔无暇count = 0;
         int 护手无暇count = 0;
         int 衣服无暇count = 0;
         int 鞋子无暇count = 0;
         int 项链无暇count = 0;
         int 戒指无暇count = 0;
         foreach (var item in PlayerData.S.装备附加属性Dic[EquipType.头盔])
         {
             if (item.无暇)
             {
                 头盔无暇count +=1;
             }
         }
         
         foreach (var item in PlayerData.S.装备附加属性Dic[EquipType.衣服])
         {
             if (item.无暇)
             {
                 衣服无暇count +=1;
             }
         }
         
         foreach (var item in PlayerData.S.装备附加属性Dic[EquipType.鞋子])
         {
             if (item.无暇)
             {
                 鞋子无暇count +=1;
             }
         }
         
         foreach (var item in PlayerData.S.装备附加属性Dic[EquipType.戒指])
         {
             if (item.无暇)
             {
                 戒指无暇count +=1;
             }
         }
         
         foreach (var item in PlayerData.S.装备附加属性Dic[EquipType.项链])
         {
             if (item.无暇)
             {
                 项链无暇count +=1;
             }
         }
         
         foreach (var item in PlayerData.S.装备附加属性Dic[EquipType.护手])
         {
             if (item.无暇)
             {
                 护手无暇count +=1;
             }
         }
         foreach (var item in PlayerData.S.装备附加属性Dic[EquipType.头盔])
         {
             if (item.附加属性Type == type)
             {
                 float value = item.count / 100f;
                 value *= (1f + PlayerData.S.EquipLevelDic[EquipType.头盔]*装备每等级词条效果 / 100f);
                 if (item.无暇)
                 {
                     value *= (1+无暇词条加成 / 100f);
                 }
                 if (头盔无暇count >= 7)
                 {
                     value *= (1f+无暇套装加成3/100f);
                 }else if (头盔无暇count >= 5)
                 {
                     value *= (1f+无暇套装加成2/100f);
                 }else if (头盔无暇count >= 3)
                 {
                     value *= (1f+无暇套装加成1/100f);
                 }
                 count += value;
             }
         }
         foreach (var item in PlayerData.S.装备附加属性Dic[EquipType.戒指])
         {
             if (item.附加属性Type == type)
             {
                 float value = item.count / 100f;
                 value *= (1f + PlayerData.S.EquipLevelDic[EquipType.戒指]*装备每等级词条效果 / 100f);
                 if (item.无暇)
                 {
                     value *= (1f+无暇词条加成/100f);
                 }
                 if (戒指无暇count >= 7)
                 {
                     value *= (1f + 无暇套装加成3 / 100f);
                 }else if (戒指无暇count >= 5)
                 {
                     value *= (1f + 无暇套装加成2 / 100f);
                 }else if (戒指无暇count >= 3)
                 {
                     value *= (1f + 无暇套装加成1 / 100f);
                 }
                 count += value;
             }
         }
         
         
         
         foreach (var item in PlayerData.S.装备附加属性Dic[EquipType.项链])
         {
             if (item.附加属性Type == type)
             {
                 float value = item.count / 100f;
                 value *= (1f + PlayerData.S.EquipLevelDic[EquipType.项链]*装备每等级词条效果 / 100f);
                 if (item.无暇)
                 {
                     value *= (1f + 无暇词条加成 / 100f);
                 }
                 if (项链无暇count >= 7)
                 {
                     value *= (1f + 无暇套装加成3 / 100f);
                 }else if (项链无暇count >= 5)
                 {
                     value *= (1f + 无暇套装加成2 / 100f);
                 }else if (项链无暇count >= 3)
                 {
                     value *= (1f + 无暇套装加成1 / 100f);
                 }
                 count += value;
             }
         }
         
         
         
         foreach (var item in PlayerData.S.装备附加属性Dic[EquipType.鞋子])
         {
             if (item.附加属性Type == type)
             {
                 float value = item.count / 100f;
                 value *= (1f + PlayerData.S.EquipLevelDic[EquipType.鞋子]*装备每等级词条效果 / 100f);

                 if (item.无暇)
                 {
                     value *= (1f + 无暇词条加成 / 100f);
                 }
                 if (鞋子无暇count >= 7)
                 {
                     value *= (1f + 无暇套装加成3 / 100f);
                 }else if (鞋子无暇count >= 5)
                 {
                     value *= (1f + 无暇套装加成2 / 100f);
                 }else if (鞋子无暇count >= 3)
                 {
                     value *= (1f + 无暇套装加成1 / 100f);
                 }
                 count += value;
             }
         }
         
         
         
         foreach (var item in PlayerData.S.装备附加属性Dic[EquipType.护手])
         {
             if (item.附加属性Type == type)
             {
                 float value = item.count / 100f;
                 value *= (1f + PlayerData.S.EquipLevelDic[EquipType.护手]*装备每等级词条效果 / 100f);

                 if (item.无暇)
                 {
                     value *= (1f + 无暇词条加成 / 100f);
                 }
                 if (护手无暇count >= 7)
                 {
                     value *= (1f + 无暇套装加成3 / 100f);
                 }else if (护手无暇count >= 5)
                 {
                     value *= (1f + 无暇套装加成2 / 100f);
                 }else if (护手无暇count >= 3)
                 {
                     value *= (1f + 无暇套装加成1 / 100f);
                 }
                 count += value;
             }
         }
         
         
         foreach (var item in PlayerData.S.装备附加属性Dic[EquipType.衣服])
         {
             if (item.附加属性Type == type)
             {
                 float value = item.count / 100f;
                 value *= (1f + PlayerData.S.EquipLevelDic[EquipType.衣服]*装备每等级词条效果 / 100f);

                 if (item.无暇)
                 {
                     value *= (1f + 无暇词条加成 / 100f);
                 }
                 if (衣服无暇count >= 7)
                 {
                     value *= (1f + 无暇套装加成3 / 100f);
                 }else if (衣服无暇count >= 5)
                 {
                     value *= (1f + 无暇套装加成2 / 100f);
                 }else if (衣服无暇count >= 3)
                 {
                     value *= (1f + 无暇套装加成1 / 100f);
                 }
                 count += value;
             }
         }

         return count * (1f + 属性config.仙子总属性.领主装备词条效果增加 / 100f)
              * (1f + 属性config.仙子总属性.领主装备所有效果 / 100f);
     }
     public static Dictionary<附加属性Type, List<附加属性Item>> 附加属性数值Dic = new Dictionary<附加属性Type, List<附加属性Item>>()
     {
         {
             附加属性Type.装备基础属性增幅,
             new List<附加属性Item>()
             {
                 new 附加属性Item() { Type = QualityType.玄品, minCount = 5f,maxCount = 10f },
                 new 附加属性Item() { Type = QualityType.地品, minCount = 10f,maxCount = 20f },
                 new 附加属性Item() { Type = QualityType.天品, minCount = 30f,maxCount = 60f },
                 new 附加属性Item() { Type = QualityType.宇品, minCount = 100f,maxCount = 200f },
                 new 附加属性Item() { Type = QualityType.宙品, minCount = 300f,maxCount = 1000f },
                 new 附加属性Item() { Type = QualityType.洪品, minCount = 1000f,maxCount = 3000f},
                 new 附加属性Item() { Type = QualityType.荒品, minCount = 10000,maxCount = 30000f},

             }
         },
         
         {
             附加属性Type.射手伤害增幅,
             new List<附加属性Item>()
             {
                 new 附加属性Item() { Type = QualityType.玄品, minCount = 10f,maxCount = 20f },
                 new 附加属性Item() { Type = QualityType.地品, minCount = 30f,maxCount = 60f },
                 new 附加属性Item() { Type = QualityType.天品, minCount = 100f,maxCount = 200f },
                 new 附加属性Item() { Type = QualityType.宇品, minCount = 500f,maxCount = 1000f },
                 new 附加属性Item() { Type = QualityType.宙品, minCount = 3000f,maxCount = 10000f },
                 new 附加属性Item() { Type = QualityType.洪品, minCount = 20000f,maxCount = 50000f},
                 new 附加属性Item() { Type = QualityType.荒品, minCount = 100000,maxCount = 300000f},
             }
         },
         
         {
             附加属性Type.战士伤害增幅,
             new List<附加属性Item>()
             {
                 new 附加属性Item() { Type = QualityType.玄品, minCount = 10f,maxCount = 20f },
                 new 附加属性Item() { Type = QualityType.地品, minCount = 30f,maxCount = 60f },
                 new 附加属性Item() { Type = QualityType.天品, minCount = 100f,maxCount = 200f },
                 new 附加属性Item() { Type = QualityType.宇品, minCount = 500f,maxCount = 1000f },
                 new 附加属性Item() { Type = QualityType.宙品, minCount = 3000f,maxCount = 10000f },
                 new 附加属性Item() { Type = QualityType.洪品, minCount = 20000f,maxCount = 50000f},
                 new 附加属性Item() { Type = QualityType.荒品, minCount = 100000,maxCount = 300000f},
             }
         },
         
         {
             附加属性Type.控制伤害增幅,
             new List<附加属性Item>()
             {
                 new 附加属性Item() { Type = QualityType.玄品, minCount = 10f,maxCount = 20f },
                 new 附加属性Item() { Type = QualityType.地品, minCount = 30f,maxCount = 60f },
                 new 附加属性Item() { Type = QualityType.天品, minCount = 100f,maxCount = 200f },
                 new 附加属性Item() { Type = QualityType.宇品, minCount = 500f,maxCount = 1000f },
                 new 附加属性Item() { Type = QualityType.宙品, minCount = 3000f,maxCount = 10000f },
                 new 附加属性Item() { Type = QualityType.洪品, minCount = 20000f,maxCount = 50000f},
                 new 附加属性Item() { Type = QualityType.荒品, minCount = 100000,maxCount = 300000f},
             }
         },
         
         {
             附加属性Type.法师伤害增幅,
             new List<附加属性Item>()
             {
                 new 附加属性Item() { Type = QualityType.玄品, minCount = 10f,maxCount = 20f },
                 new 附加属性Item() { Type = QualityType.地品, minCount = 30f,maxCount = 60f },
                 new 附加属性Item() { Type = QualityType.天品, minCount = 100f,maxCount = 200f },
                 new 附加属性Item() { Type = QualityType.宇品, minCount = 500f,maxCount = 1000f },
                 new 附加属性Item() { Type = QualityType.宙品, minCount = 3000f,maxCount = 10000f },
                 new 附加属性Item() { Type = QualityType.洪品, minCount = 20000f,maxCount = 50000f},
                 new 附加属性Item() { Type = QualityType.荒品, minCount = 100000,maxCount = 300000f},
             }
         },
         
         {
             附加属性Type.暴击率,
             new List<附加属性Item>()
             {
                 new 附加属性Item() { Type = QualityType.玄品, minCount = 5f,maxCount = 10f},
                 new 附加属性Item() { Type = QualityType.地品, minCount = 10f,maxCount = 20f },
                 new 附加属性Item() { Type = QualityType.天品, minCount = 20f,maxCount = 35f },
                 new 附加属性Item() { Type = QualityType.宇品, minCount = 40f,maxCount = 100f },
                 new 附加属性Item() { Type = QualityType.宙品, minCount = 200f,maxCount = 500f },
                 new 附加属性Item() { Type = QualityType.洪品, minCount = 1000f,maxCount = 2000f },
                 new 附加属性Item() { Type = QualityType.荒品, minCount = 5000f,maxCount = 10000f},
             }
         },

         
         {
             附加属性Type.普通怪伤害增幅,
             new List<附加属性Item>()
             {
                 new 附加属性Item() { Type = QualityType.玄品, minCount = 10f,maxCount = 20f },
                 new 附加属性Item() { Type = QualityType.地品, minCount = 30f,maxCount = 60f },
                 new 附加属性Item() { Type = QualityType.天品, minCount = 100f,maxCount = 200f },
                 new 附加属性Item() { Type = QualityType.宇品, minCount = 500f,maxCount = 1000f },
                 new 附加属性Item() { Type = QualityType.宙品, minCount = 3000f,maxCount = 10000f },
                 new 附加属性Item() { Type = QualityType.洪品, minCount = 20000f,maxCount = 50000f},
                 new 附加属性Item() { Type = QualityType.荒品, minCount = 100000,maxCount = 300000f},
             }
         },
         
         {
             附加属性Type.最终伤害,
             new List<附加属性Item>()
             {
                 new 附加属性Item() { Type = QualityType.玄品, minCount = 10f,maxCount = 20f },
                 new 附加属性Item() { Type = QualityType.地品, minCount = 30f,maxCount = 60f },
                 new 附加属性Item() { Type = QualityType.天品, minCount = 100f,maxCount = 200f },
                 new 附加属性Item() { Type = QualityType.宇品, minCount = 500f,maxCount = 1000f },
                 new 附加属性Item() { Type = QualityType.宙品, minCount = 3000f,maxCount = 10000f },
                 new 附加属性Item() { Type = QualityType.洪品, minCount = 20000f,maxCount = 50000f},
                 new 附加属性Item() { Type = QualityType.荒品, minCount = 100000,maxCount = 300000f},
             }
         },
         
         {
             附加属性Type.精英怪伤害增幅,
             new List<附加属性Item>()
             {
                 new 附加属性Item() { Type = QualityType.玄品, minCount = 10f,maxCount = 20f },
                 new 附加属性Item() { Type = QualityType.地品, minCount = 30f,maxCount = 60f },
                 new 附加属性Item() { Type = QualityType.天品, minCount = 100f,maxCount = 200f },
                 new 附加属性Item() { Type = QualityType.宇品, minCount = 500f,maxCount = 1000f },
                 new 附加属性Item() { Type = QualityType.宙品, minCount = 3000f,maxCount = 10000f },
                 new 附加属性Item() { Type = QualityType.洪品, minCount = 20000f,maxCount = 50000f},
                 new 附加属性Item() { Type = QualityType.荒品, minCount = 100000,maxCount = 300000f},
             }
         },
         
         {
             附加属性Type.首领伤害增幅,
             new List<附加属性Item>()
             {
                 new 附加属性Item() { Type = QualityType.玄品, minCount = 10f,maxCount = 20f },
                 new 附加属性Item() { Type = QualityType.地品, minCount = 30f,maxCount = 60f },
                 new 附加属性Item() { Type = QualityType.天品, minCount = 100f,maxCount = 200f },
                 new 附加属性Item() { Type = QualityType.宇品, minCount = 500f,maxCount = 1000f },
                 new 附加属性Item() { Type = QualityType.宙品, minCount = 3000f,maxCount = 10000f },
                 new 附加属性Item() { Type = QualityType.洪品, minCount = 20000f,maxCount = 50000f},
                 new 附加属性Item() { Type = QualityType.荒品, minCount = 100000,maxCount = 300000f},
             }
         },
         
         {
             附加属性Type.物理伤害,
             new List<附加属性Item>()
             {
                 new 附加属性Item() { Type = QualityType.玄品, minCount = 10f,maxCount = 20f },
                 new 附加属性Item() { Type = QualityType.地品, minCount = 30f,maxCount = 60f },
                 new 附加属性Item() { Type = QualityType.天品, minCount = 100f,maxCount = 200f },
                 new 附加属性Item() { Type = QualityType.宇品, minCount = 500f,maxCount = 1000f },
                 new 附加属性Item() { Type = QualityType.宙品, minCount = 3000f,maxCount = 10000f },
                 new 附加属性Item() { Type = QualityType.洪品, minCount = 20000f,maxCount = 50000f},
                 new 附加属性Item() { Type = QualityType.荒品, minCount = 100000,maxCount = 300000f},
             }
         },
         
         {
             附加属性Type.火焰伤害,
             new List<附加属性Item>()
             {
                 new 附加属性Item() { Type = QualityType.玄品, minCount = 10f,maxCount = 20f },
                 new 附加属性Item() { Type = QualityType.地品, minCount = 30f,maxCount = 60f },
                 new 附加属性Item() { Type = QualityType.天品, minCount = 100f,maxCount = 200f },
                 new 附加属性Item() { Type = QualityType.宇品, minCount = 500f,maxCount = 1000f },
                 new 附加属性Item() { Type = QualityType.宙品, minCount = 3000f,maxCount = 10000f },
                 new 附加属性Item() { Type = QualityType.洪品, minCount = 20000f,maxCount = 50000f},
                 new 附加属性Item() { Type = QualityType.荒品, minCount = 100000,maxCount = 300000f},
             }
         },
         
         {
             附加属性Type.冰霜伤害,
             new List<附加属性Item>()
             {
                 new 附加属性Item() { Type = QualityType.玄品, minCount = 10f,maxCount = 20f },
                 new 附加属性Item() { Type = QualityType.地品, minCount = 30f,maxCount = 60f },
                 new 附加属性Item() { Type = QualityType.天品, minCount = 100f,maxCount = 200f },
                 new 附加属性Item() { Type = QualityType.宇品, minCount = 500f,maxCount = 1000f },
                 new 附加属性Item() { Type = QualityType.宙品, minCount = 3000f,maxCount = 10000f },
                 new 附加属性Item() { Type = QualityType.洪品, minCount = 20000f,maxCount = 50000f},
                 new 附加属性Item() { Type = QualityType.荒品, minCount = 100000,maxCount = 300000f},
             }
         },
         
         {
             附加属性Type.雷电伤害,
             new List<附加属性Item>()
             {
                 new 附加属性Item() { Type = QualityType.玄品, minCount = 10f,maxCount = 20f },
                 new 附加属性Item() { Type = QualityType.地品, minCount = 30f,maxCount = 60f },
                 new 附加属性Item() { Type = QualityType.天品, minCount = 100f,maxCount = 200f },
                 new 附加属性Item() { Type = QualityType.宇品, minCount = 500f,maxCount = 1000f },
                 new 附加属性Item() { Type = QualityType.宙品, minCount = 3000f,maxCount = 10000f },
                 new 附加属性Item() { Type = QualityType.洪品, minCount = 20000f,maxCount = 50000f},
                 new 附加属性Item() { Type = QualityType.荒品, minCount = 100000,maxCount = 300000f},
             }
         },
         
         {
             附加属性Type.黑暗伤害,
             new List<附加属性Item>()
             {
                 new 附加属性Item() { Type = QualityType.玄品, minCount = 10f,maxCount = 20f },
                 new 附加属性Item() { Type = QualityType.地品, minCount = 30f,maxCount = 60f },
                 new 附加属性Item() { Type = QualityType.天品, minCount = 100f,maxCount = 200f },
                 new 附加属性Item() { Type = QualityType.宇品, minCount = 500f,maxCount = 1000f },
                 new 附加属性Item() { Type = QualityType.宙品, minCount = 3000f,maxCount = 10000f },
                 new 附加属性Item() { Type = QualityType.洪品, minCount = 20000f,maxCount = 50000f},
                 new 附加属性Item() { Type = QualityType.荒品, minCount = 100000,maxCount = 300000f},
             }
         },
         
         {
             附加属性Type.城墙血量,
             new List<附加属性Item>()
             {
                 new 附加属性Item() { Type = QualityType.玄品, minCount = 10f,maxCount = 20f },
                 new 附加属性Item() { Type = QualityType.地品, minCount = 30f,maxCount = 60f },
                 new 附加属性Item() { Type = QualityType.天品, minCount = 100f,maxCount = 200f },
                 new 附加属性Item() { Type = QualityType.宇品, minCount = 500f,maxCount = 1000f },
                 new 附加属性Item() { Type = QualityType.宙品, minCount = 3000f,maxCount = 10000f },
                 new 附加属性Item() { Type = QualityType.洪品, minCount = 20000f,maxCount = 50000f},
                 new 附加属性Item() { Type = QualityType.荒品, minCount = 100000,maxCount = 300000f},
             }
         },
         
     };


     public static float Get装备基础攻击力(int level)
     {
         if (level <= 100)
         {
             return 装备基础攻击1Dic[level];
         }
         else
         {
             // 等级超过100后每级+1000万；必须用float运算，否则level很高时int相乘会溢出变成负数
             return 装备基础攻击1Dic[100] + (level - 100) * 10000000f;
         }
     }
     public static Dictionary<int, float> 装备基础攻击1Dic = new Dictionary<int, float>()
     {
         {1, 1},
         {2, 2},
         {3, 3},
         {4, 4},
         {5, 5},
         {6, 6},
         {7, 7},
         {8, 8},
         {9, 9},
         {10, 10},
         {11, 13},
         {12, 16},
         {13, 19},
         {14, 22},
         {15, 25},
         {16, 28},
         {17, 31},
         {18, 34},
         {19, 37},
         {20, 40},
         {21, 50},
         {22, 60},
         {23, 70},
         {24, 80},
         {25, 90},
         {26, 100},
         {27, 110},
         {28, 120},
         {29, 130},
         {30, 150},
         {31, 200},
         {32, 250},
         {33, 300},
         {34, 350},
         {35, 400},
         {36, 450},
         {37, 500},
         {38, 550},
         {39, 600},
         {40, 700},
         {41, 1000},
         {42, 1300},
         {43, 1600},
         {44, 1900},
         {45, 2200},
         {46, 2500},
         {47, 2800},
         {48, 3100},
         {49, 3400},
         {50, 4000},
         {51, 5000},
         {52, 6000},
         {53, 7000},
         {54, 8000},
         {55, 9000},
         {56, 10000},
         {57, 11000},
         {58, 12000},
         {59, 13000},
         {60, 15000},
         {61, 20000},
         {62, 25000},
         {63, 30000},
         {64, 35000},
         {65, 40000},
         {66, 45000},
         {67, 50000},
         {68, 55000},
         {69, 60000},
         {70, 100000},
         {71, 150000},
         {72, 200000},
         {73, 250000},
         {74, 300000},
         {75, 350000},
         {76, 400000},
         {77, 450000},
         {78, 500000},
         {79, 550000},
         {80, 600000},
         
         {81, 1000000},
         {82, 2000000},
         {83, 3000000},
         {84, 4000000},
         {85, 5000000},
         {86, 6000000},
         {87, 7000000},
         {88, 8000000},
         {89, 9000000},
         {90, 10000000},
         
         {91, 20000000},
         {92, 30000000},
         {93, 40000000},
         {94, 50000000},
         {95, 60000000},
         {96, 70000000},
         {97, 80000000},
         {98, 90000000},
         {99, 100000000},
         {100, 110000000},
     };

     

     
     public static QualityType GetEquipQuality(int level)
     {
         if (level <= 10)
         {
             return QualityType.黄品;
         }
         else if (level <= 20)
         {
             return QualityType.玄品;
         }
         else if (level <= 30)
         {
             return QualityType.地品;
         }
         else if (level <= 40)
         {
             return QualityType.天品;
         }
         else if (level <= 50)
         {
             return QualityType.宇品;
         }
         else if (level <= 60)
         {
             return QualityType.宙品;
         }
         else if (level <= 70)
         {
             return QualityType.洪品;
         }
         else 
         {
             return QualityType.荒品;
         }

         return QualityType.None;
     }
 }
