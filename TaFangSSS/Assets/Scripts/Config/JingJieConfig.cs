using System;
using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using Config;
using UnityEngine;

public enum JingJieType
{
    None,
    练气,
    筑基,
    金丹,
    元婴,
    化神,
    合体,
    大乘,
    天仙,
    玄仙,
    金仙,
    太乙金仙,
    大罗金仙,
    准圣,
    圣人,
    天道圣人,    
    大道圣人,
    混元圣人,
    鸿蒙,
}


public class JingJieConfig : MonoBehaviour
{
    public static float Get破限灵魂(JingJieType jingJieType, int 破限次数)
    {
        float 基础 = 破限灵魂[jingJieType];
        基础 *= 破限次数灵魂倍数列表[破限次数];
        return 基础;
    }

    public static float Get总破限真灵倍数()
    {
        float value = 1;
        for (int i = 1; i <= (int)JingJieType.混元圣人; i++)
        {
            if (PlayerData.S.破限次数[(JingJieType)i] != 0)
            {
                value *= 破限真灵倍数列表[PlayerData.S.破限次数[(JingJieType)i]];
            }
        }
        return value;
    }
    public static List<int> 破限荒品次数列表 = new List<int>() {1,3,6,10,15,22,35,50,70,100};
    public static List<float> 破限真灵倍数列表 = new List<float>() {1,1.2f,1.5f,2,2.8f,4,5.7f,8,11f,15,20};
    public static List<float> 破限次数灵魂倍数列表 = new List<float>() {1,2,3,5,8,12,18,25,35,50};
    public static Dictionary<JingJieType, float> 破限灵魂 = new Dictionary<JingJieType, float>()
    {
        { JingJieType.练气, 10000 },
        { JingJieType.筑基, 20000 },
        { JingJieType.金丹, 30000 },
        { JingJieType.元婴, 40000 },
        { JingJieType.化神, 50000 },
        { JingJieType.合体, 70000 },
        { JingJieType.大乘, 100000 },
        { JingJieType.天仙, 150000 },
        { JingJieType.玄仙, 200000 },
        { JingJieType.金仙, 250000 },
        { JingJieType.太乙金仙, 300000 },
        { JingJieType.大罗金仙, 400000 },
        { JingJieType.准圣, 500000 },
        { JingJieType.圣人, 700000 },
        { JingJieType.天道圣人, 1000000 },
        { JingJieType.大道圣人, 1500000 },
        { JingJieType.混元圣人, 2000000 },
    };
    public static Dictionary<JingJieType, int> 轮回消耗Dic =
        new Dictionary<JingJieType, int>()
        {
            { JingJieType.合体,50},
            { JingJieType.大乘,100},
            { JingJieType.天仙,150},
            { JingJieType.玄仙,200},
            { JingJieType.金仙,250},
            { JingJieType.太乙金仙,1000},
            { JingJieType.大罗金仙,5000},
            { JingJieType.准圣,8000},
            { JingJieType.圣人,12000},
            { JingJieType.天道圣人,20000},
            { JingJieType.大道圣人,30000},
            { JingJieType.混元圣人,50000},
            { JingJieType.鸿蒙,100000},
        };
    
    public static Dictionary<JingJieType, List<long>> 突破材料Dic = new Dictionary<JingJieType, List<long>>()
    {
        { JingJieType.练气, new List<long>() { 300, 500, 800, 1200, 2000, 3000, 5000, 10000 } },
        { JingJieType.筑基, new List<long>() { 1000, 2000, 3000, 5000, 10000, 20000, 30000, 50000 } },
        { JingJieType.金丹, new List<long>() { 3000, 5000, 8000, 12000, 20000, 30000, 50000, 100000 } },
        { JingJieType.元婴, new List<long>() { 6000, 10000, 15000, 20000, 30000, 50000, 80000, 120000 } },
        { JingJieType.化神, new List<long>() { 10000, 15000, 20000, 30000, 50000, 80000, 120000, 180000 } },
        { JingJieType.合体, new List<long>() { 15000, 20000, 30000, 50000, 80000, 120000, 180000, 250000 } },
        { JingJieType.大乘, new List<long>() { 20000, 30000, 50000, 80000, 120000, 180000, 250000, 350000 } },
        { JingJieType.天仙, new List<long>() { 30000, 50000, 80000, 120000, 180000, 250000, 350000, 500000 } },
        { JingJieType.玄仙, new List<long>() { 50000, 80000, 120000, 180000, 250000, 350000, 500000, 800000 } },
        { JingJieType.金仙, new List<long>() { 80000, 120000, 180000, 250000, 350000, 500000, 800000, 1200000 } },
        { JingJieType.太乙金仙, new List<long>() { 30000000, 50000000, 80000000, 120000000, 200000000, 300000000, 500000000, 1000000000 } },
        { JingJieType.大罗金仙, new List<long>() { 100000000, 200000000, 300000000, 500000000, 1000000000, 2000000000, 3000000000, 5000000000 } },
        { JingJieType.准圣, new List<long>() { 300000000, 500000000, 800000000, 1200000000, 2000000000, 3000000000, 5000000000, 10000000000 } },
        { JingJieType.圣人, new List<long>() { 1000000000, 2000000000, 3000000000, 5000000000, 10000000000, 20000000000, 30000000000, 50000000000 } },
        { JingJieType.天道圣人, new List<long>() { 3000000000, 5000000000, 8000000000, 12000000000, 20000000000, 30000000000, 50000000000, 100000000000 } },
        { JingJieType.大道圣人, new List<long>() { 10000000000, 20000000000, 30000000000, 50000000000, 100000000000, 200000000000, 300000000000, 500000000000 } },
        { JingJieType.混元圣人, new List<long>() { 30000000000, 50000000000, 80000000000, 120000000000, 200000000000, 300000000000, 500000000000, 1000000000000 } },
    };
    public static Dictionary<QualityType, float> 突破跟脚Dic = new Dictionary<QualityType, float>()
    {
        { QualityType.黄品, 1f },
        { QualityType.玄品, 1.1f },
        { QualityType.地品, 1.2f },
        { QualityType.天品, 1.3f },
        { QualityType.宇品, 1.5f },
        { QualityType.宙品, 1.8f },
        { QualityType.洪品, 2.2f },
        { QualityType.荒品, 3f },
    };
    public static Dictionary<JingJieType, float> JingJieAttributeDic =
        new Dictionary<JingJieType, float>()

    {
        { JingJieType.练气,50},
        { JingJieType.筑基,80},
        { JingJieType.金丹,150},
        { JingJieType.元婴,300},
        { JingJieType.化神,600},
        { JingJieType.合体,1500},
        { JingJieType.大乘,5000},
        { JingJieType.天仙,20000},
        { JingJieType.玄仙,100000},
        { JingJieType.金仙,1000000},
        { JingJieType.太乙金仙,300000000},
        { JingJieType.大罗金仙,300000000000},
        { JingJieType.准圣,3000000000000000},
        { JingJieType.圣人,12000},
        { JingJieType.天道圣人,20000},
        { JingJieType.大道圣人,30000},
        { JingJieType.混元圣人,50000},
        { JingJieType.鸿蒙,100000},
    };

    public static BigDouble 跟脚 => Get跟脚();
    public static BigDouble Get跟脚()
    {
        BigDouble value = PlayerData.S.初始跟脚;
        value *= (1f + 丹药Config.Get造化丹药总值() / 100f);
        // 灵植跟脚增幅：独立乘区
        value *= (1f + 属性config.灵植总属性.跟脚 / 100f);
        foreach (var item in PlayerData.S.当前轮回突破Dic)
        {
            if (item.Value != QualityType.None)
            {
                value*=突破跟脚Dic[item.Value];
            }
        }
        value*=(1+赌坊Config.Get藏品总跟脚倍数加成() / 100f);
        value*= 天外天Config.秘宝总跟脚;
        value*=(1+道宝Config.羁绊功德/100f);
        return value;
    }
    public static Dictionary<JingJieType, float> 每年秒数Dic = new Dictionary<JingJieType, float>()
    {
        { JingJieType.练气,600f},
        { JingJieType.筑基,550f},
        { JingJieType.金丹,500f},
        { JingJieType.元婴,450f},
        { JingJieType.化神,400f},
        { JingJieType.合体,350f},
        { JingJieType.大乘,300f},
        { JingJieType.天仙,250f},
        { JingJieType.玄仙,220f},
        { JingJieType.金仙,180f},
        { JingJieType.太乙金仙,150f},
        { JingJieType.大罗金仙,120f},
        { JingJieType.准圣,100f},
        { JingJieType.圣人,80f},
        { JingJieType.天道圣人,60f},
        { JingJieType.大道圣人,45f},
        { JingJieType.混元圣人,30f},
        { JingJieType.鸿蒙,20f},
    }; 
    public static float 每年基础修为 = 200f;
    public static float Get每秒增加修为()
    {
        return MathF.Round(每年基础修为*(属性config.总修炼速度加成) / 属性config.每年秒数, 1);
    }

    public static string Get大数值(float i)
    {
        float value = i;
        if (value > 10000)
        {
            value /= 1000;
            return value+"K";
        }
        return value.ToString();
    }
   
    public static float 每秒增加修为 => Get每秒增加修为();
    
    public static Dictionary<JingJieType, float> 升级需要年数Dic = new Dictionary<JingJieType, float>()
    {
        { JingJieType.练气,0.5f},
        { JingJieType.筑基,1},
        { JingJieType.金丹,3},
        { JingJieType.元婴,10},
        { JingJieType.化神,25},
        { JingJieType.合体,100},
        { JingJieType.大乘,250},
        { JingJieType.天仙,800},
        { JingJieType.玄仙,3000},
        { JingJieType.金仙,10000},
        { JingJieType.太乙金仙,100000},
        { JingJieType.大罗金仙,50000},
        { JingJieType.准圣,500},
        { JingJieType.圣人,1000},
        { JingJieType.天道圣人,2000},
        { JingJieType.大道圣人,5000},
        { JingJieType.混元圣人,10000},
        { JingJieType.鸿蒙,30000},
    };

    
    public static Dictionary<JingJieType, string> JingJieNameDic = 
        new Dictionary<JingJieType, string>()
        {
            { JingJieType.练气, "练气" },
            { JingJieType.筑基, "筑基" },
            { JingJieType.金丹, "金丹" },
            { JingJieType.元婴, "元婴" },
            { JingJieType.化神, "化神" },
            { JingJieType.合体, "合体" },
            { JingJieType.大乘, "大乘" },
            { JingJieType.天仙, "天仙" },
            { JingJieType.玄仙, "玄仙" },
            { JingJieType.金仙, "金仙" },
            { JingJieType.太乙金仙, "太乙金仙" },
            { JingJieType.大罗金仙, "大罗金仙" },
            { JingJieType.准圣, "准圣" },
            { JingJieType.圣人, "圣人" },
            { JingJieType.天道圣人, "天道圣人" },
            { JingJieType.大道圣人, "大道圣人" },
            { JingJieType.混元圣人, "混元圣人" },
            { JingJieType.鸿蒙, "鸿蒙" }
        };

    public static string Get多语言JingJieName(JingJieType type)
    {
        if (多语言境界名Dic.TryGetValue(type, out var key)) return 取多语言(key);
        return JingJieNameDic.TryGetValue(type, out var name) ? name : "";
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

    public static Dictionary<JingJieType, 语言Key> 多语言境界名Dic = new Dictionary<JingJieType, 语言Key>()
    {
        { JingJieType.练气, new 语言Key(){ 简体中文 = "练气", 繁体中文 = "練氣", 英文 = "Qi Refining", 日文 = "錬気", 韩文 = "연기", 泰文 = "ฝึกปราณ" } },
        { JingJieType.筑基, new 语言Key(){ 简体中文 = "筑基", 繁体中文 = "築基", 英文 = "Foundation", 日文 = "築基", 韩文 = "축기", 泰文 = "สร้างรากฐาน" } },
        { JingJieType.金丹, new 语言Key(){ 简体中文 = "金丹", 繁体中文 = "金丹", 英文 = "Golden Core", 日文 = "金丹", 韩文 = "금단", 泰文 = "แกนทอง" } },
        { JingJieType.元婴, new 语言Key(){ 简体中文 = "元婴", 繁体中文 = "元嬰", 英文 = "Nascent Soul", 日文 = "元嬰", 韩文 = "원영", 泰文 = "วิญญาณอ่อน" } },
        { JingJieType.化神, new 语言Key(){ 简体中文 = "化神", 繁体中文 = "化神", 英文 = "Soul Transformation", 日文 = "化神", 韩文 = "화신", 泰文 = "แปรวิญญาณ" } },
        { JingJieType.合体, new 语言Key(){ 简体中文 = "合体", 繁体中文 = "合體", 英文 = "Fusion", 日文 = "合体", 韩文 = "합체", 泰文 = "หลอมรวม" } },
        { JingJieType.大乘, new 语言Key(){ 简体中文 = "大乘", 繁体中文 = "大乘", 英文 = "Great Vehicle", 日文 = "大乗", 韩文 = "대승", 泰文 = "มหายาน" } },
        { JingJieType.天仙, new 语言Key(){ 简体中文 = "天仙", 繁体中文 = "天仙", 英文 = "Heavenly Immortal", 日文 = "天仙", 韩文 = "천선", 泰文 = "เซียนสวรรค์" } },
        { JingJieType.玄仙, new 语言Key(){ 简体中文 = "玄仙", 繁体中文 = "玄仙", 英文 = "Mystic Immortal", 日文 = "玄仙", 韩文 = "현선", 泰文 = "เซียนลี้ลับ" } },
        { JingJieType.金仙, new 语言Key(){ 简体中文 = "金仙", 繁体中文 = "金仙", 英文 = "Golden Immortal", 日文 = "金仙", 韩文 = "금선", 泰文 = "เซียนทอง" } },
        { JingJieType.太乙金仙, new 语言Key(){ 简体中文 = "太乙金仙", 繁体中文 = "太乙金仙", 英文 = "Taiyi Golden Immortal", 日文 = "太乙金仙", 韩文 = "태을금선", 泰文 = "ไท่อี่จินเซียน" } },
        { JingJieType.大罗金仙, new 语言Key(){ 简体中文 = "大罗金仙", 繁体中文 = "大羅金仙", 英文 = "Great Luo Golden Immortal", 日文 = "大羅金仙", 韩文 = "대라금선", 泰文 = "ต้าหลัวจินเซียน" } },
        { JingJieType.准圣, new 语言Key(){ 简体中文 = "准圣", 繁体中文 = "準聖", 英文 = "Quasi-Saint", 日文 = "準聖", 韩文 = "준성", 泰文 = "กึ่งนักบุญ" } },
        { JingJieType.圣人, new 语言Key(){ 简体中文 = "圣人", 繁体中文 = "聖人", 英文 = "Saint", 日文 = "聖人", 韩文 = "성인", 泰文 = "นักบุญ" } },
        { JingJieType.天道圣人, new 语言Key(){ 简体中文 = "天道圣人", 繁体中文 = "天道聖人", 英文 = "Heavenly Dao Saint", 日文 = "天道聖人", 韩文 = "천도성인", 泰文 = "นักบุญเต๋าสวรรค์" } },
        { JingJieType.大道圣人, new 语言Key(){ 简体中文 = "大道圣人", 繁体中文 = "大道聖人", 英文 = "Great Dao Saint", 日文 = "大道聖人", 韩文 = "대도성인", 泰文 = "นักบุญมหาเต๋า" } },
        { JingJieType.混元圣人, new 语言Key(){ 简体中文 = "混元圣人", 繁体中文 = "混元聖人", 英文 = "Primordial Saint", 日文 = "混元聖人", 韩文 = "혼원성인", 泰文 = "นักบุญหุนหยวน" } },
        { JingJieType.鸿蒙, new 语言Key(){ 简体中文 = "鸿蒙", 繁体中文 = "鴻蒙", 英文 = "Hongmeng", 日文 = "鴻蒙", 韩文 = "홍몽", 泰文 = "หงเหมิง" } },
    };
}
