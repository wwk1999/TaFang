﻿using System.Collections;
using System.Collections.Generic;
using Config;
using Newtonsoft.Json;
using System.Linq;
using UnityEngine;

public class StoreDefine : XSingleton<StoreController>
{
    public class StoreData
    {
        public PlayData Player = new PlayData();
    }

    public class PlayData
    {
        public bool 自动释放神通 = true;
        public bool 是否解锁破限 = false;
        
        public bool 法器打造自动分解白;
        public bool 法器打造自动分解绿;
        public bool 法器打造自动分解蓝;
        public bool 法器打造自动分解紫;
        public bool 法器打造自动分解橙;
        public bool 法器打造自动分解粉;
        public bool 法器打造自动分解红;
        public bool 法器打造自动分解彩;
    
        public bool 矿工装备自动分解白;
        public bool 矿工装备自动分解蓝;
        public bool 矿工装备自动分解橙;
        public bool 矿工装备自动分解红;
        public bool 矿工装备自动分解彩;
        
        
        public Dictionary<JingJieType, int> 破限次数 = new Dictionary<JingJieType, int>()
        {
            { JingJieType.练气 ,0},
            { JingJieType.筑基 ,0},
            { JingJieType.金丹 ,0},
            { JingJieType.元婴 ,0},
            { JingJieType.化神 ,0},
            { JingJieType.合体 ,0},
            { JingJieType.大乘 ,0},
            { JingJieType.天仙 ,0},
            { JingJieType.玄仙 ,0},
            { JingJieType.金仙 ,0},
            { JingJieType.太乙金仙 ,0},
            { JingJieType.大罗金仙 ,0},
            { JingJieType.准圣 ,0},
            { JingJieType.圣人 ,0},
            { JingJieType.天道圣人 ,0},
            { JingJieType.大道圣人 ,0},
            { JingJieType.混元圣人 ,0},
        };
        public Dictionary<JingJieType, int> 荒品突破次数 = new Dictionary<JingJieType, int>()
        {
            { JingJieType.练气 ,0},
            { JingJieType.筑基 ,0},
            { JingJieType.金丹 ,0},
            { JingJieType.元婴 ,0},
            { JingJieType.化神 ,0},
            { JingJieType.合体 ,0},
            { JingJieType.大乘 ,0},
            { JingJieType.天仙 ,0},
            { JingJieType.玄仙 ,0},
            { JingJieType.金仙 ,0},
            { JingJieType.太乙金仙 ,0},
            { JingJieType.大罗金仙 ,0},
            { JingJieType.准圣 ,0},
            { JingJieType.圣人 ,0},
            { JingJieType.天道圣人 ,0},
            { JingJieType.大道圣人 ,0},
            { JingJieType.混元圣人 ,0},
        };
        public bool 是否首次进入游戏 = true;
        public bool 是否首次进入英雄界面 = true;
        public bool 是否首次进入储物袋 = true;
        public bool 是否首次进入灵矿场 = true;
        public bool 是否首次进入领主府 = true;
        public float 宝物碎片;
        public float 矿工碎片;//矿工分解
        public bool 锁体质=true;

        public Dictionary<int, int> 宝物佩戴格子等级 = new Dictionary<int, int>()
        {
            { 1, 0 }, { 2, 0 }, { 3, 0 }, { 4, 0 }, { 5, 0 }, { 6, 0 }, { 7, 0 }, { 8, 0 }, { 9, 0 }, { 10, 0 },
        };
        public float 矿工粉尘;
        public bool[] 装备分解品质筛选 = new bool[5];
        public bool[] 装备分解阶数筛选 = new bool[10];

        public bool 自动解雇白;
        public bool 自动解雇蓝;
        public bool 自动解雇橙;
        public bool 自动解雇红;
        public bool 自动解雇彩;
        public bool 自动招募白;
        public bool 自动招募蓝;
        public bool 自动招募橙;
        public bool 自动招募红;
        public bool 自动招募彩;
        
        public bool 自动招募疾行;
        public bool 自动招募多宝;
        public bool 自动招募全脉;
        public bool 自动招募秀灵;
        public bool 自动招募守脉;
    
        public float 自动招募挖掘速度 = 0;
        public float 自动招募固定收益 = 0;
        public float 自动招募挖宝速度 = 0;
        public float 自动招募成长速度 = 0;
        public List<矿工词条类型> 自动招募矿工词条 = new List<矿工词条类型>();
        public List<矿工> 当前招募矿工列表 = new List<矿工>();   
        public float 当前米数;
    public List<矿工> 矿工列表 = new List<矿工>();
    public int 矿洞矿工人数等级 = 1;
    public int 矿洞矿工阶数等级 = 1;
    public int 矿洞宝箱品质概率等级 = 1;
    public int 矿洞宝物佩戴上限 = 1;
    public int 矿洞矿工招募概率等级 = 1;
    public Dictionary<string, int> 灵矿Dic = new Dictionary<string, int>()
    {
        {"1_黄品",0},{"1_地品",0},{"1_宇品",0},{"1_红品",0},{"1_荒品",0},
        {"2_黄品",0},{"2_地品",0},{"2_宇品",0},{"2_红品",0},{"2_荒品",0},
        {"3_黄品",0},{"3_地品",0},{"3_宇品",0},{"3_红品",0},{"3_荒品",0},
        {"4_黄品",0},{"4_地品",0},{"4_宇品",0},{"4_红品",0},{"4_荒品",0},
        {"5_黄品",0},{"5_地品",0},{"5_宇品",0},{"5_红品",0},{"5_荒品",0},
        {"6_黄品",0},{"6_地品",0},{"6_宇品",0},{"6_红品",0},{"6_荒品",0},
        {"7_黄品",0},{"7_地品",0},{"7_宇品",0},{"7_红品",0},{"7_荒品",0},
        {"8_黄品",0},{"8_地品",0},{"8_宇品",0},{"8_红品",0},{"8_荒品",0},
        {"9_黄品",0},{"9_地品",0},{"9_宇品",0},{"9_红品",0},{"9_荒品",0},
        {"10_黄品",0},{"10_地品",0},{"10_宇品",0},{"10_红品",0},{"10_荒品",0},
    };

    public List<矿工装备> 矿工装备列表 = new List<矿工装备>();

    public Dictionary<宝箱品质, int> 宝箱Dic = new Dictionary<宝箱品质, int>()
    {
        { 宝箱品质.普通, 0 },
        { 宝箱品质.卓越, 0 },
        { 宝箱品质.至尊, 0 },
    };

    public Dictionary<int, 宝物> 当前宝物 = new Dictionary<int, 宝物>()
    {
        { 1, null },{ 2, null },{ 3, null },{ 4, null },{ 5, null },{ 6, null },{ 7, null },{ 8, null },{ 9, null },{ 10, null },
    };
    
    public int 当前宝物方案 = 1;
    public bool 宝物兼容 = false;
    public string 宝物方案一名 = "方案一";
    public string 宝物方案二名 = "方案二";
    public string 宝物方案三名 = "方案三";
    public string 宝物方案四名 = "方案四";
    public Dictionary<int, 宝物> 方案一宝物 = new Dictionary<int, 宝物>()
    {
        { 1, null },{ 2, null },{ 3, null },{ 4, null },{ 5, null },{ 6, null },{ 7, null },{ 8, null },{ 9, null },{ 10, null },
    };
    
    public Dictionary<int, 宝物> 方案二宝物 = new Dictionary<int, 宝物>()
    {
        { 1, null },{ 2, null },{ 3, null },{ 4, null },{ 5, null },{ 6, null },{ 7, null },{ 8, null },{ 9, null },{ 10, null },
    };
    
    public Dictionary<int, 宝物> 方案三宝物 = new Dictionary<int, 宝物>()
    {
        { 1, null },{ 2, null },{ 3, null },{ 4, null },{ 5, null },{ 6, null },{ 7, null },{ 8, null },{ 9, null },{ 10, null },
    };
    
    public Dictionary<int, 宝物> 方案四宝物 = new Dictionary<int, 宝物>()
    {
        { 1, null },{ 2, null },{ 3, null },{ 4, null },{ 5, null },{ 6, null },{ 7, null },{ 8, null },{ 9, null },{ 10, null },
    };

    public Dictionary<string, int> 宝物列表 = new Dictionary<string, int>()
    {
        // ---- 通用类 ----
        {"加挖掘速度_黄品", 0}, {"加挖掘速度_地品", 0}, {"加挖掘速度_宇品", 0}, {"加挖掘速度_红品", 0}, {"加挖掘速度_荒品", 0},
        {"加固定收益_黄品", 0}, {"加固定收益_地品", 0}, {"加固定收益_宇品", 0}, {"加固定收益_红品", 0}, {"加固定收益_荒品", 0},
        {"加挖宝速度_黄品", 0}, {"加挖宝速度_地品", 0}, {"加挖宝速度_宇品", 0}, {"加挖宝速度_红品", 0}, {"加挖宝速度_荒品", 0},
        {"加成长速度_黄品", 0}, {"加成长速度_地品", 0}, {"加成长速度_宇品", 0}, {"加成长速度_红品", 0}, {"加成长速度_荒品", 0},

        // ---- 矿工专属类 ----
        {"加秀灵矿工成长速度_黄品", 0}, {"加秀灵矿工成长速度_地品", 0}, {"加秀灵矿工成长速度_宇品", 0}, {"加秀灵矿工成长速度_红品", 0}, {"加秀灵矿工成长速度_荒品", 0},
        {"加多宝矿工挖宝时间_黄品", 0}, {"加多宝矿工挖宝时间_地品", 0}, {"加多宝矿工挖宝时间_宇品", 0}, {"加多宝矿工挖宝时间_红品", 0}, {"加多宝矿工挖宝时间_荒品", 0},
        {"加守脉矿工固定收益_黄品", 0}, {"加守脉矿工固定收益_地品", 0}, {"加守脉矿工固定收益_宇品", 0}, {"加守脉矿工固定收益_红品", 0}, {"加守脉矿工固定收益_荒品", 0},
        {"加疾行矿工挖掘速度_黄品", 0}, {"加疾行矿工挖掘速度_地品", 0}, {"加疾行矿工挖掘速度_宇品", 0}, {"加疾行矿工挖掘速度_红品", 0}, {"加疾行矿工挖掘速度_荒品", 0},

        // ---- 特殊类 ----
        {"挖宝概率两个白_黄品", 0}, {"挖宝概率两个白_地品", 0}, {"挖宝概率两个白_宇品", 0}, {"挖宝概率两个白_红品", 0}, {"挖宝概率两个白_荒品", 0},
        {"灵矿价格上涨_黄品", 0}, {"灵矿价格上涨_地品", 0}, {"灵矿价格上涨_宇品", 0}, {"灵矿价格上涨_红品", 0}, {"灵矿价格上涨_荒品", 0},
        {"装备效果_黄品", 0}, {"装备效果_地品", 0}, {"装备效果_宇品", 0}, {"装备效果_红品", 0}, {"装备效果_荒品", 0},
        {"刷新价格降低_黄品", 0}, {"刷新价格降低_地品", 0}, {"刷新价格降低_宇品", 0}, {"刷新价格降低_红品", 0}, {"刷新价格降低_荒品", 0},
        {"装备分解增多_黄品", 0}, {"装备分解增多_地品", 0}, {"装备分解增多_宇品", 0}, {"装备分解增多_红品", 0}, {"装备分解增多_荒品", 0},
        {"解雇增多_黄品", 0}, {"解雇增多_地品", 0}, {"解雇增多_宇品", 0}, {"解雇增多_红品", 0}, {"解雇增多_荒品", 0},
    };
        
        
    public 语言Type 当前语言 = 语言Type.简体中文;

        public bool 是否自动下一关=true;
        public bool 是否第一次游戏=true;
        public bool 消耗传道次数=true;
        public bool 传道所有=false;

        public bool 显示伤害数字=true;
        public int 坊市等级 = 1;
        public bool 是否加入愿望单 = false;
        public 符文之地Type 符文之地最大关卡 = 符文之地Type.青木林;

        public 神物Type 最大神物关卡 = 神物Type.最终伤害;
        public 主页地图Type 主页地图Type = 主页地图Type.东胜神州;

        public string Name = "叶凡";
        // 反作弊标记：读到被修改过的存档时置为 true，随存档一起保存，不再回落
        public bool 是否作弊 = false;
        public JingJieType 历史最高境界 = JingJieType.练气;
        public JingJieType 当前轮回境界 = JingJieType.练气;
        public Dictionary<int, 孵化池> 孵化池列表 = new Dictionary<int, 孵化池>()
        {
            {1,new 孵化池(){index = 1}}
        };
        
        public Dictionary<灵植Type, int> 种子Dic = new Dictionary<灵植Type, int>()
        {
            { 灵植Type.紫云英, 0 },
            { 灵植Type.曜日葵, 0 },
            { 灵植Type.幻音铃, 0 },
            { 灵植Type.幻紫玫, 0 },
            { 灵植Type.九幽紫, 0 },
            { 灵植Type.赤焰百合, 0 },
            { 灵植Type.碧海螺, 0 },
            { 灵植Type.粉面佛莲, 0 },
            { 灵植Type.紫幽草, 0 },
            { 灵植Type.三生花, 0 },
            { 灵植Type.向阳花, 0 },
            { 灵植Type.白玉玲, 0 },
            { 灵植Type.赤阳花, 0 },
            { 灵植Type.寒星兰, 0 },
            { 灵植Type.赤霞花, 0 },
            { 灵植Type.惊雷子, 0 },
            { 灵植Type.幽兰铃, 0 },
            { 灵植Type.空谷幽兰, 0 },
            { 灵植Type.醉仙球, 0 },
            { 灵植Type.醉仙菌, 0 },
            { 灵植Type.太素花, 0 },
            { 灵植Type.灵犀铃, 0 },
            { 灵植Type.血菩提, 0 },
            { 灵植Type.紫晶铃, 0 },
            { 灵植Type.招财草, 0 },
            { 灵植Type.粉霞仙, 0 },
            { 灵植Type.黄龙掌, 0 },
            { 灵植Type.玄冰魄, 0 },
            { 灵植Type.修罗花, 0 },
            { 灵植Type.金乌葵, 0 },
            { 灵植Type.幻樱木, 0 },
            { 灵植Type.白玉莲, 0 },
        };
        public bool 一键种植 = false;
        public bool 一键施肥 = false;
        public 灵植Type 自动种植灵植 = 灵植Type.None;
        public QualityType 自动种植催生肥品质 = QualityType.None;
        public QualityType 自动种植增产肥品质 = QualityType.None;
        public QualityType 自动种植延时肥品质 = QualityType.None;
        public QualityType 自动种植异化肥品质 = QualityType.None;

        public int 灵植园等级=1;
        public float 灵植园经验=0;
        public Dictionary<灵植Type, float> 普通收获Dic = new Dictionary<灵植Type, float>()
        {
            { 灵植Type.紫云英, 0 },
            { 灵植Type.曜日葵, 0 },
            { 灵植Type.幻音铃, 0 },
            { 灵植Type.幻紫玫, 0 },
            { 灵植Type.九幽紫, 0 },
            { 灵植Type.赤焰百合, 0 },
            { 灵植Type.碧海螺, 0 },
            { 灵植Type.粉面佛莲, 0 },
            { 灵植Type.紫幽草, 0 },
            { 灵植Type.三生花, 0 },
            { 灵植Type.向阳花, 0 },
            { 灵植Type.白玉玲, 0 },
            { 灵植Type.赤阳花, 0 },
            { 灵植Type.寒星兰, 0 },
            { 灵植Type.赤霞花, 0 },
            { 灵植Type.惊雷子, 0 },
            { 灵植Type.幽兰铃, 0 },
            { 灵植Type.空谷幽兰, 0 },
            { 灵植Type.醉仙球, 0 },
            { 灵植Type.醉仙菌, 0 },
            { 灵植Type.太素花, 0 },
            { 灵植Type.灵犀铃, 0 },
            { 灵植Type.血菩提, 0 },
            { 灵植Type.紫晶铃, 0 },
            { 灵植Type.招财草, 0 },
            { 灵植Type.粉霞仙, 0 },
            { 灵植Type.黄龙掌, 0 },
            { 灵植Type.玄冰魄, 0 },
            { 灵植Type.修罗花, 0 },
            { 灵植Type.金乌葵, 0 },
            { 灵植Type.幻樱木, 0 },
            { 灵植Type.白玉莲, 0 },
        };
        public Dictionary<灵植Type, float> 变异收获Dic = new Dictionary<灵植Type, float>()
        {
            { 灵植Type.紫云英, 0 },
            { 灵植Type.曜日葵, 0 },
            { 灵植Type.幻音铃, 0 },
            { 灵植Type.幻紫玫, 0 },
            { 灵植Type.九幽紫, 0 },
            { 灵植Type.赤焰百合, 0 },
            { 灵植Type.碧海螺, 0 },
            { 灵植Type.粉面佛莲, 0 },
            { 灵植Type.紫幽草, 0 },
            { 灵植Type.三生花, 0 },
            { 灵植Type.向阳花, 0 },
            { 灵植Type.白玉玲, 0 },
            { 灵植Type.赤阳花, 0 },
            { 灵植Type.寒星兰, 0 },
            { 灵植Type.赤霞花, 0 },
            { 灵植Type.惊雷子, 0 },
            { 灵植Type.幽兰铃, 0 },
            { 灵植Type.空谷幽兰, 0 },
            { 灵植Type.醉仙球, 0 },
            { 灵植Type.醉仙菌, 0 },
            { 灵植Type.太素花, 0 },
            { 灵植Type.灵犀铃, 0 },
            { 灵植Type.血菩提, 0 },
            { 灵植Type.紫晶铃, 0 },
            { 灵植Type.招财草, 0 },
            { 灵植Type.粉霞仙, 0 },
            { 灵植Type.黄龙掌, 0 },
            { 灵植Type.玄冰魄, 0 },
            { 灵植Type.修罗花, 0 },
            { 灵植Type.金乌葵, 0 },
            { 灵植Type.幻樱木, 0 },
            { 灵植Type.白玉莲, 0 },
        };
        public Dictionary<灵植Type, int> 普通服用次数Dic = 灵植园Config.创建服用次数Dic();
        public Dictionary<灵植Type, int> 变异服用次数Dic = 灵植园Config.创建服用次数Dic();
        public float 青石 = 0;
        public Dictionary<string, int> 肥料数量Dic = new Dictionary<string, int>()
        {
            { "提速_黄品", 0 },
            { "提速_玄品", 0 },
            { "提速_地品", 0 },
            { "提速_天品", 0 },
            { "提速_宇品", 0 },
            { "提速_宙品", 0 },
            { "提速_洪品", 0 },
            { "提速_荒品", 0 },
        
            { "增产_黄品", 0 },
            { "增产_玄品", 0 },
            { "增产_地品", 0 },
            { "增产_天品", 0 },
            { "增产_宇品", 0 },
            { "增产_宙品", 0 },
            { "增产_洪品", 0 },
            { "增产_荒品", 0 },
        
            { "延时_黄品", 0 },
            { "延时_玄品", 0 },
            { "延时_地品", 0 },
            { "延时_天品", 0 },
            { "延时_宇品", 0 },
            { "延时_宙品", 0 },
            { "延时_洪品", 0 },
            { "延时_荒品", 0 },
        
            { "异化_黄品", 0 },
            { "异化_玄品", 0 },
            { "异化_地品", 0 },
            { "异化_天品", 0 },
            { "异化_宇品", 0 },
            { "异化_宙品", 0 },
            { "异化_洪品", 0 },
            { "异化_荒品", 0 },
        };
        public 大道Type 当前参悟大道Type;
        public 大道Type 当前前置参悟大道Type;
public List<任务Type> 当前任务列表 = new List<任务Type>();

    public Dictionary<任务Type, bool> 任务完成字典 = new Dictionary<任务Type, bool>()
    {
        // 主线关卡
        {任务Type.花果山,false},
        {任务Type.水帘洞,false},
        {任务Type.蓬莱仙岛,false},
        {任务Type.五行山,false},
        {任务Type.傲来国,false},
        {任务Type.高老庄,false},
        {任务Type.女儿国,false},
        {任务Type.小雷音寺,false},
        {任务Type.平顶山,false},
        {任务Type.火焰山,false},
        {任务Type.芭蕉洞,false},
        {任务Type.流沙河,false},
        {任务Type.狮驼岭,false},
        {任务Type.东海龙宫,false},
        {任务Type.冥府,false},
        {任务Type.南天门,false},
        {任务Type.瑶池仙境,false},
        {任务Type.斩妖台,false},
        {任务Type.御马监,false},
        {任务Type.蟠桃园,false},
        {任务Type.兜率宫,false},
        {任务Type.紫微宫,false},
        {任务Type.昊天殿,false},

        // 三十三重天
        {任务Type.三十三重天50层,false},
        {任务Type.三十三重天150层,false},
        {任务Type.三十三重天300层,false},
        {任务Type.三十三重天600层,false},
        {任务Type.三十三重天1000层,false},

        // 境界突破
        {任务Type.筑基,false},
        {任务Type.金丹,false},
        {任务Type.元婴,false},
        {任务Type.化神,false},
        {任务Type.合体,false},
        {任务Type.大乘,false},
        {任务Type.天仙,false},
        {任务Type.玄仙,false},
        {任务Type.金仙,false},
        {任务Type.太乙金仙,false},
        {任务Type.大罗金仙,false},
        {任务Type.准圣,false},
        {任务Type.圣人,false},
        {任务Type.天道圣人,false},
        {任务Type.大道圣人,false},
        {任务Type.混元圣人,false},
        {任务Type.鸿蒙,false},

        // 秘境寻宝
        {任务Type.通天塔寻宝,false},
        {任务Type.九幽血海寻宝,false},
        {任务Type.世界树寻宝,false},
        {任务Type.远古遗迹掉落神物,false},
        {任务Type.通关一次符文之地,false},

        // 领主装备
        {任务Type.领主装备强化,false},
        {任务Type.领主装备洗练,false},

        // 轮回
        {任务Type.轮回,false},

        // 支线
        {任务Type.招募,false},
        {任务Type.坊市购买物品,false},
        {任务Type.获取一本功法,false},
        {任务Type.上场供奉,false},
        {任务Type.升级矿场,false},
        {任务Type.升级地脉,false},
        {任务Type.升级玄铁,false},
        {任务Type.升级功德碑,false},
        {任务Type.打造一件法器,false},
        {任务Type.洗练一次法器,false},
        {任务Type.分解一次法器,false},
        {任务Type.装备一件法器,false},
        {任务Type.镶嵌仙石,false},
        {任务Type.仙石洗练,false},
        {任务Type.符文附魔,false},
        {任务Type.符文重铸,false},
        {任务Type.符文融合,false},
        {任务Type.符文洗练,false},
        {任务Type.炼制丹药,false},
        {任务Type.种植一个灵植,false},
        {任务Type.施一次肥,false},
        {任务Type.收获一次,false},
        {任务Type.收获一次变异灵植,false},
        {任务Type.赠送灵植,false},
        {任务Type.解锁上等大道,false},
        {任务Type.解锁至尊大道,false},
        {任务Type.开灵兽蛋,false},
        {任务Type.灵兽孵化,false},
        
        {任务Type.招募矿工,false},
        {任务Type.开宝箱,false},
        {任务Type.洗练矿工装备,false},
        {任务Type.升级矿洞,false},
        {任务Type.佩戴宝物,false},
    };
        public Dictionary<大道Type, 大道> 大道配置 = new Dictionary<大道Type, 大道>()
    {
        // 基础
        { 大道Type.火焰, new 大道(){ 大道Type = 大道Type.火焰, 等级 = 1, 经验 = 0 } },
        { 大道Type.冰霜, new 大道(){ 大道Type = 大道Type.冰霜, 等级 = 1, 经验 = 0 } },
        { 大道Type.黑暗, new 大道(){ 大道Type = 大道Type.黑暗, 等级 = 1, 经验 = 0 } },
        { 大道Type.雷电, new 大道(){ 大道Type = 大道Type.雷电, 等级 = 1, 经验 = 0 } },
        { 大道Type.物理, new 大道(){ 大道Type = 大道Type.物理, 等级 = 1, 经验 = 0 } },
        { 大道Type.战士, new 大道(){ 大道Type = 大道Type.战士, 等级 = 1, 经验 = 0 } },
        { 大道Type.控制, new 大道(){ 大道Type = 大道Type.控制, 等级 = 1, 经验 = 0 } },
        { 大道Type.射手, new 大道(){ 大道Type = 大道Type.射手, 等级 = 1, 经验 = 0 } },
        { 大道Type.法师, new 大道(){ 大道Type = 大道Type.法师, 等级 = 1, 经验 = 0 } },
        { 大道Type.辅助, new 大道(){ 大道Type = 大道Type.辅助, 等级 = 1, 经验 = 0 } },
        // 上等
        { 大道Type.法器, new 大道(){ 大道Type = 大道Type.法器, 等级 = 0, 经验 = 0 } },
        { 大道Type.丹药, new 大道(){ 大道Type = 大道Type.丹药, 等级 = 0, 经验 = 0 } },
        { 大道Type.符文, new 大道(){ 大道Type = 大道Type.符文, 等级 = 0, 经验 = 0 } },
        { 大道Type.灵兽, new 大道(){ 大道Type = 大道Type.灵兽, 等级 = 0, 经验 = 0 } },
        { 大道Type.仙女, new 大道(){ 大道Type = 大道Type.仙女, 等级 = 0, 经验 = 0 } },
        { 大道Type.灵植, new 大道(){ 大道Type = 大道Type.灵植, 等级 = 0, 经验 = 0 } },
        { 大道Type.领主装备, new 大道(){ 大道Type = 大道Type.领主装备, 等级 = 0, 经验 = 0 } },
        { 大道Type.功法, new 大道(){ 大道Type = 大道Type.功法, 等级 = 0, 经验 = 0 } },
        { 大道Type.元素, new 大道(){ 大道Type = 大道Type.元素, 等级 = 0, 经验 = 0 } },
        { 大道Type.职业, new 大道(){ 大道Type = 大道Type.职业, 等级 = 0, 经验 = 0 } },
        { 大道Type.最终伤害, new 大道(){ 大道Type = 大道Type.最终伤害, 等级 = 0, 经验 = 0 } },
        { 大道Type.暴击伤害, new 大道(){ 大道Type = 大道Type.暴击伤害, 等级 = 0, 经验 = 0 } },
        // 至尊
        { 大道Type.掉宝, new 大道(){ 大道Type = 大道Type.掉宝, 等级 = 0, 经验 = 0 } },
        { 大道Type.时间流速, new 大道(){ 大道Type = 大道Type.时间流速, 等级 = 0, 经验 = 0 } },
        { 大道Type.轮回, new 大道(){ 大道Type = 大道Type.轮回, 等级 = 0, 经验 = 0 } },
        { 大道Type.悟道, new 大道(){ 大道Type = 大道Type.悟道, 等级 = 0, 经验 = 0 } },
        { 大道Type.长生, new 大道(){ 大道Type = 大道Type.长生, 等级 = 0, 经验 = 0 } },
        // 本源
        { 大道Type.力, new 大道(){ 大道Type = 大道Type.力, 等级 = 0, 经验 = 0 } },
    };

        public Dictionary<int, 土地> 灵植土地列表 = new Dictionary<int, 土地>()
    {
        {1,new 土地(){index = 1,土地Type =土地Type.普通土地,灵植Type = 灵植Type.None,当前time=0,所需time = 9999999}},
        {2,new 土地(){index = 2,土地Type =土地Type.未解锁,灵植Type = 灵植Type.None,当前time=0,所需time = 9999999}},
        {3,new 土地(){index = 3,土地Type =土地Type.未解锁,灵植Type = 灵植Type.None,当前time=0,所需time = 9999999}},
        {4,new 土地(){index = 4,土地Type =土地Type.未解锁,灵植Type = 灵植Type.None,当前time=0,所需time = 9999999}},
        {5,new 土地(){index = 5,土地Type =土地Type.未解锁,灵植Type = 灵植Type.None,当前time=0,所需time = 9999999}},
        {6,new 土地(){index = 6,土地Type =土地Type.未解锁,灵植Type = 灵植Type.None,当前time=0,所需time = 9999999}},
        {7,new 土地(){index = 7,土地Type =土地Type.未解锁,灵植Type = 灵植Type.None,当前time=0,所需time = 9999999}},
        {8,new 土地(){index = 8,土地Type =土地Type.未解锁,灵植Type = 灵植Type.None,当前time=0,所需time = 9999999}},
        {9,new 土地(){index = 9,土地Type =土地Type.未解锁,灵植Type = 灵植Type.None,当前time=0,所需time = 9999999}},
        {10,new 土地(){index = 10,土地Type =土地Type.未解锁,灵植Type = 灵植Type.None,当前time=0,所需time = 9999999}},
        {11,new 土地(){index = 11,土地Type =土地Type.未解锁,灵植Type = 灵植Type.None,当前time=0,所需time = 9999999}},
        {12,new 土地(){index = 12,土地Type =土地Type.未解锁,灵植Type = 灵植Type.None,当前time=0,所需time = 9999999}},
        {13,new 土地(){index = 13,土地Type =土地Type.未解锁,灵植Type = 灵植Type.None,当前time=0,所需time = 9999999}},
        {14,new 土地(){index = 14,土地Type =土地Type.未解锁,灵植Type = 灵植Type.None,当前time=0,所需time = 9999999}},
        {15,new 土地(){index = 15,土地Type =土地Type.未解锁,灵植Type = 灵植Type.None,当前time=0,所需time = 9999999}},
        {16,new 土地(){index = 16,土地Type =土地Type.未解锁,灵植Type = 灵植Type.None,当前time=0,所需time = 9999999}},
        {17,new 土地(){index = 17,土地Type =土地Type.未解锁,灵植Type = 灵植Type.None,当前time=0,所需time = 9999999}},
        {18,new 土地(){index = 18,土地Type =土地Type.未解锁,灵植Type = 灵植Type.None,当前time=0,所需time = 9999999}},
        {19,new 土地(){index = 19,土地Type =土地Type.未解锁,灵植Type = 灵植Type.None,当前time=0,所需time = 9999999}},
        {20,new 土地(){index = 20,土地Type =土地Type.未解锁,灵植Type = 灵植Type.None,当前time=0,所需time = 9999999}},

    };
        public float Exp;
        
        public bool 灵兽自动分解黄品=false;
        public bool 灵兽自动分解玄品=false;
        public bool 灵兽自动分解地品=false;
        public bool 灵兽自动分解天品=false;
        public bool 灵兽自动分解宇品=false;
        public bool 灵兽自动分解宙品=false;
        public bool 灵兽自动分解洪品=false;
        public bool 灵兽自动分解荒品=false;
        
        public float 功德时间倍速 = 1;
        public 功德时间倍速Type 功德时间倍速Type = 功德时间倍速Type.T1;

        public bool 灵兽分解性别所有 = false;
        public bool 灵兽分解性别公 = false;
        public bool 灵兽分解性别母 = false;
    
        public bool 灵兽分解元素所有 = false;
        public bool 灵兽分解元素火 = false;
        public bool 灵兽分解元素冰 = false;
        public bool 灵兽分解元素电 = false;
        public bool 灵兽分解元素物 = false;
        public bool 灵兽分解元素暗 = false;


        public bool 灵兽分解阶段所有 = false;
        public bool 灵兽分解阶段1 = false;
        public bool 灵兽分解阶段2 = false;
        public bool 灵兽分解阶段3 = false;
        public bool 灵兽分解阶段4 = false;
        public bool 灵兽分解阶段5 = false;
        public bool 灵兽分解阶段6 = false;
        public bool 灵兽分解阶段7 = false;
        public bool 灵兽分解阶段8 = false;
    
        public bool 灵兽分解品级所有 = false;
        public bool 灵兽分解品级1 = false;
        public bool 灵兽分解品级2 = false;
        public bool 灵兽分解品级3 = false;
        public bool 灵兽分解品级4 = false;
        public bool 灵兽分解品级5 = false;
        public bool 灵兽分解品级6 = false;
        public bool 灵兽分解品级7 = false;
        public bool 灵兽分解品级8 = false;
    
    
        public bool 灵兽分解血脉所有 = false;
        public bool 灵兽分解血脉1 = false;
        public bool 灵兽分解血脉2 = false;
        public bool 灵兽分解血脉3 = false;
        public bool 灵兽分解血脉4 = false;
        public bool 灵兽分解血脉5 = false;
        public bool 灵兽分解血脉6 = false;
        public bool 灵兽分解血脉7 = false;
        public bool 灵兽分解血脉8 = false;
        // Replace：反序列化时用存档里的列表整体替换，而不是往字段默认值[丹童]里追加
        // （Newtonsoft 默认 Auto 会复用初始化器创建的集合并 Add，导致丹童每次读档都被加回来）
        [JsonProperty(ObjectCreationHandling = ObjectCreationHandling.Replace)]
        public List<HeroType>神通配置List=new List<HeroType>()
        {
            HeroType.丹童
        };
        public bool 是否首次配置神通 = false;
        public float 灵兽蛋数量 = 5;
        public int CurrentBianDui = 1;
        public float 道龄S = 0;
        public int 道龄年;
        public BigDouble 初始跟脚 = 1;
        public 体质Type 当前体质 = 体质Type.凡体;
        public int 轮回次数 = 0;
        public bool 是否首次进入主页面 = true;
        public bool 是否招募所有 = false;
        
        public List<供奉> 当前供奉列表=new List<供奉>();
        public List<供奉> 供奉申请列表=new List<供奉>();
        public List<供奉> 供奉保留列表=new List<供奉>();
        public bool 供奉招募词条包含所有 = true;

        public QualityType 供奉招募最低品质=QualityType.黄品;

        
        public float 供奉招募最低矿 = 0;
        public float 供奉招募最低铁 = 0;
        public float 供奉招募最低玉 = 0;
        public float 供奉招募最低德 = 0;
        public float 供奉招募最低贤 = 0;
        public float 供奉招募最低器 = 0;
        public float 供奉招募最低丹 = 0;
        public float 供奉招募最低兽 = 0;

        public List<供奉特性Type> 供奉招募词条List = new List<供奉特性Type>();
        
        
        public bool 领主荒无暇提示 = true;
        public bool 领主洪无暇提示 = true;
        public bool 领主宙无暇提示 = true;
        public bool 领主宇无暇提示 = true;
        public bool 领主天无暇提示 = true;
        public bool 领主地无暇提示 = true;
        public bool 领主玄无暇提示 = true;
    
    public Dictionary<法器Type, bool> 坊市自动购买法器配置 = new Dictionary<法器Type, bool>()
{
    { 法器Type.None, false },

    // ============== 1. 战士 ==============
    { 法器Type.战士武器, false },
    { 法器Type.战士头盔, false },
    { 法器Type.战士衣服, false },
    { 法器Type.战士鞋子, false },

    // ============== 2. 控制 ==============
    { 法器Type.控制武器, false },
    { 法器Type.控制头盔, false },
    { 法器Type.控制衣服, false },
    { 法器Type.控制鞋子, false },

    // ============== 3. 辅助 ==============
    { 法器Type.辅助武器, false },
    { 法器Type.辅助头盔, false },
    { 法器Type.辅助衣服, false },
    { 法器Type.辅助鞋子, false },

    // ============== 4. 射手 ==============
    { 法器Type.射手武器, false },
    { 法器Type.射手头盔, false },
    { 法器Type.射手衣服, false },
    { 法器Type.射手鞋子, false },

    // ============== 5. 法师 ==============
    { 法器Type.法师武器, false },
    { 法器Type.法师头盔, false },
    { 法器Type.法师衣服, false },
    { 法器Type.法师鞋子, false },
};
public Dictionary<丹药Type, bool> 坊市自动购买丹药配置1 = new Dictionary<丹药Type, bool>()
{
    // 火焰伤害
    {丹药Type.火焰伤害, false},
    // 冰霜伤害
    {丹药Type.冰霜伤害, false},
    // 雷电伤害
    {丹药Type.雷电伤害, false},
    // 黑暗伤害
    {丹药Type.黑暗伤害, false},
    // 物理伤害
    {丹药Type.物理伤害, false},
    // 战士伤害
    {丹药Type.战士伤害, false},
    // 法师伤害
    {丹药Type.法师伤害, false},
    // 射手伤害
    {丹药Type.射手伤害, false},
    // 控制伤害
    {丹药Type.控制伤害, false},
    // 最终伤害
    {丹药Type.最终伤害, false},
    // 修炼速度
    {丹药Type.修炼速度, false},
    // 掉宝率
    {丹药Type.掉宝率, false},
    // 英雄暴击伤害
    {丹药Type.英雄暴击伤害, false},
    // 加跟脚
    {丹药Type.加跟脚, false},
    // 英雄火焰伤害
    {丹药Type.英雄火焰伤害, false},
    // 英雄冰霜伤害
    {丹药Type.英雄冰霜伤害, false},
    // 英雄雷电伤害
    {丹药Type.英雄雷电伤害, false},
    // 英雄黑暗伤害
    {丹药Type.英雄黑暗伤害, false},
    // 英雄物理伤害
    {丹药Type.英雄物理伤害, false},
    // 英雄最终伤害
    {丹药Type.英雄最终伤害, false},
};

public Dictionary<丹药Type, bool> 坊市自动购买丹方配置1 = new Dictionary<丹药Type, bool>()
{
    // 火焰伤害
    {丹药Type.火焰伤害, false},
    // 冰霜伤害
    {丹药Type.冰霜伤害, false},
    // 雷电伤害
    {丹药Type.雷电伤害, false},
    // 黑暗伤害
    {丹药Type.黑暗伤害, false},
    // 物理伤害
    {丹药Type.物理伤害, false},
    // 战士伤害
    {丹药Type.战士伤害, false},
    // 法师伤害
    {丹药Type.法师伤害, false},
    // 射手伤害
    {丹药Type.射手伤害, false},
    // 控制伤害
    {丹药Type.控制伤害, false},
    // 最终伤害
    {丹药Type.最终伤害, false},
    // 修炼速度
    {丹药Type.修炼速度, false},
    // 掉宝率
    {丹药Type.掉宝率, false},
    // 英雄暴击伤害
    {丹药Type.英雄暴击伤害, false},
    // 加跟脚
    {丹药Type.加跟脚, false},
    // 英雄火焰伤害
    {丹药Type.英雄火焰伤害, false},
    // 英雄冰霜伤害
    {丹药Type.英雄冰霜伤害, false},
    // 英雄雷电伤害
    {丹药Type.英雄雷电伤害, false},
    // 英雄黑暗伤害
    {丹药Type.英雄黑暗伤害, false},
    // 英雄物理伤害
    {丹药Type.英雄物理伤害, false},
    // 英雄最终伤害
    {丹药Type.英雄最终伤害, false},
};

public Dictionary<仙石Type, bool> 坊市自动购买仙石配置 = new Dictionary<仙石Type, bool>()
{
    { 仙石Type.None, false },
    { 仙石Type.赤阳石, false },
    { 仙石Type.太虚石, false },
    { 仙石Type.清心玉, false },
    { 仙石Type.玄冥石, false },
    { 仙石Type.玄灵晶, false },
    { 仙石Type.天罡石, false },
};
        
        public List<法器打造Item> 打造List=new List<法器打造Item>();
        public List<丹药炼制Item> 丹药炼制List=new List<丹药炼制Item>();

         public Dictionary<建筑Type, int> 建筑等级Dic = new Dictionary<建筑Type, int>()
    {
        { 建筑Type.领主府, 0 },
        { 建筑Type.矿场, 0 },
        { 建筑Type.玄铁洞, 0 },
        { 建筑Type.地脉, 0 },
        { 建筑Type.功德碑, 0 },
        { 建筑Type.炼丹室, 0 },
        { 建筑Type.炼器室, 1 },
        { 建筑Type.聚贤阁, 0 },
        { 建筑Type.坊市, 0 },
        { 建筑Type.灵兽坊, 0 },
        { 建筑Type.仙女阁, 0 },
        { 建筑Type.灵植园, 0 },
        { 建筑Type.赌坊, 0 },
        { 建筑Type.悟道崖, 0 },
    };

        public Dictionary<仙子Type, 仙女> 仙女Dic = 阴阳殿Config.创建默认仙女Dic();

      
        
        public List<符文> 符文黄品List = new List<符文>();
        public List<符文> 符文玄品List = new List<符文>();
        public List<符文> 符文地品List = new List<符文>();
        public List<符文> 符文天品List = new List<符文>();
        public List<符文> 符文宇品List = new List<符文>();
        public List<符文> 符文宙品List = new List<符文>();
        public List<符文> 符文洪品List = new List<符文>();
        public List<符文> 符文荒品List = new List<符文>();
        
        
        public Dictionary<HeroType, List<List<int>>> 英雄技能树Dic = new Dictionary<HeroType, List<List<int>>>()
{
    {
        HeroType.丹童,
        new List<List<int>>()
        {
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
        }
    },
    {
        HeroType.土地,
        new List<List<int>>()
        {
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
        }
    },
    {
        HeroType.河伯,
        new List<List<int>>()
        {
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
        }
    },
    {
        HeroType.瑶池仙女,
        new List<List<int>>()
        {
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
        }
    },
    {
        HeroType.石敢当,
        new List<List<int>>()
        {
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
        }
    },
    {
        HeroType.玄女,
        new List<List<int>>()
        {
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
        }
    },
    {
        HeroType.龟丞相,
        new List<List<int>>()
        {
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
        }
    },
    {
        HeroType.太白金星,
        new List<List<int>>()
        {
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
        }
    },
    {
        HeroType.多闻天王,
        new List<List<int>>()
        {
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
        }
    },
    {
        HeroType.广目天王,
        new List<List<int>>()
        {
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
        }
    },
    {
        HeroType.雷震子,
        new List<List<int>>()
        {
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
        }
    },
    {
        HeroType.月老,
        new List<List<int>>()
        {
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
        }
    },
    {
        HeroType.嫦娥,
        new List<List<int>>()
        {
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
        }
    },
    {
        HeroType.杨戬,
        new List<List<int>>()
        {
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
        }
    },
    {
        HeroType.妲己,
        new List<List<int>>()
        {
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
        }
    },
    {
        HeroType.牛魔王,
        new List<List<int>>()
        {
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
        }
    },
    {
        HeroType.哪吒,
        new List<List<int>>()
        {
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
        }
    },
    {
        HeroType.孙悟空,
        new List<List<int>>()
        {
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
        }
    },
    {
        HeroType.碧霄,
        new List<List<int>>()
        {
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
        }
    },
    {
        HeroType.琼霄,
        new List<List<int>>()
        {
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
        }
    },
    {
        HeroType.羲和,
        new List<List<int>>()
        {
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
        }
    },
    {
        HeroType.常羲,
        new List<List<int>>()
        {
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
        }
    },
    {
        HeroType.后羿,
        new List<List<int>>()
        {
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
        }
    },
    {
        HeroType.云霄,
        new List<List<int>>()
        {
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
        }
    },
    {
        HeroType.女娲,
        new List<List<int>>()
        {
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
        }
    },
    {
        HeroType.老子,
        new List<List<int>>()
        {
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
        }
    },
    {
        HeroType.通天,
        new List<List<int>>()
        {
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
        }
    },
    {
        HeroType.元始,
        new List<List<int>>()
        {
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
        }
    },
    {
        HeroType.鸿钧,
        new List<List<int>>()
        {
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
        }
    },
    {
        HeroType.盘古,
        new List<List<int>>()
        {
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
            new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0 },
        }
    },
};
        public 主线关卡Type 最大主线关卡=主线关卡Type.花果山;
        public int 混沌虚空最大层数 = 1;
        public int 城墙等级 = 1;
        public int 招募积分 = 0;
        public float 关卡倍速 = 1;
        public bool 是否招募十次 = false;
        public bool 重复挑战 = false;
        public float 关卡修炼速度加成 = 0;
        public float BGM音量 = 1;
        public float 音效音量 = 1;
        public float 分辨率X = 1920;
        public float 分辨率Y = 1080;
        public bool 是否窗口 = true;
        public int 剩余传道次数 = 3;
        public int 坊市刷新次数 = 0;
        public List<坊市物品> 坊市物品列表 = new List<坊市物品>();
        public List<法器> 法器列表 = new List<法器>();
        public List<仙石> 仙石列表 = new List<仙石>();
        public Dictionary<分解类型, 分解筛选存档> 分解筛选存档Dic = new Dictionary<分解类型, 分解筛选存档>();
        public 赌坊存档 赌坊存档 = new 赌坊存档();
        public Dictionary<藏品Type, int> 藏品仓库Dic = new Dictionary<藏品Type, int>();
        public List<灵兽> 灵兽列表 = new List<灵兽>();
        public int 炼丹等级 = 1;
        public float 炼丹经验 = 0;
        public int 长生道体年数 = 0;

        public 丹药Type 当前炼制丹药Type = 丹药Type.None;
        public int 剩余炼制数量;
        public float 当前炼制秒数;
        public Dictionary<QualityType, bool> 丹药灵药筛选Dic = new Dictionary<QualityType, bool>()
        {
            { QualityType.黄品 ,false},
            { QualityType.玄品 ,false},
            { QualityType.地品 ,false},
            { QualityType.天品 ,false},
            { QualityType.宇品 ,false},
            { QualityType.宙品 ,false},
            { QualityType.洪品 ,false},
            { QualityType.荒品 ,false},
        };
        public Dictionary<string, int> 灵药Dic = new Dictionary<string, int>();
        public QualityType 当前炼制丹药品质;
        public List<QualityType>造化丹药List = new List<QualityType>();
        public List<int> 造化丹药阶段List = new List<int>();
        public QualityType 当前轮回造化丹药QualityType = QualityType.None;
        
        
        public Dictionary<string, int> 辅助丹药BuffDic = new Dictionary<string, int>(); 
        public Dictionary<int, 丹药> 战斗选择丹药Dic = new Dictionary<int, 丹药>()
        {
            { 1, new 丹药() { 丹药Type = 丹药Type.None, QualityType = QualityType.None } },
            { 2, new 丹药() { 丹药Type = 丹药Type.None, QualityType = QualityType.None } },
            { 3, new 丹药() { 丹药Type = 丹药Type.None, QualityType = QualityType.None } },
        };
        public Dictionary<string, int> 英雄根基丹药服用Dic = new Dictionary<string, int>();
         public Dictionary<string, int> 丹药Dic = new Dictionary<string, int>()
{
    // 火焰伤害
    {"火焰伤害_黄品", 0},
    {"火焰伤害_玄品", 0},
    {"火焰伤害_地品", 0},
    {"火焰伤害_天品", 0},
    {"火焰伤害_宇品", 0},
    {"火焰伤害_宙品", 0},
    {"火焰伤害_洪品", 0},
    {"火焰伤害_荒品", 0},
    
    // 冰霜伤害
    {"冰霜伤害_黄品", 0},
    {"冰霜伤害_玄品", 0},
    {"冰霜伤害_地品", 0},
    {"冰霜伤害_天品", 0},
    {"冰霜伤害_宇品", 0},
    {"冰霜伤害_宙品", 0},
    {"冰霜伤害_洪品", 0},
    {"冰霜伤害_荒品", 0},
    
    // 雷电伤害
    {"雷电伤害_黄品", 0},
    {"雷电伤害_玄品", 0},
    {"雷电伤害_地品", 0},
    {"雷电伤害_天品", 0},
    {"雷电伤害_宇品", 0},
    {"雷电伤害_宙品", 0},
    {"雷电伤害_洪品", 0},
    {"雷电伤害_荒品", 0},
    
    // 黑暗伤害
    {"黑暗伤害_黄品", 0},
    {"黑暗伤害_玄品", 0},
    {"黑暗伤害_地品", 0},
    {"黑暗伤害_天品", 0},
    {"黑暗伤害_宇品", 0},
    {"黑暗伤害_宙品", 0},
    {"黑暗伤害_洪品", 0},
    {"黑暗伤害_荒品", 0},
    
    // 物理伤害
    {"物理伤害_黄品", 0},
    {"物理伤害_玄品", 0},
    {"物理伤害_地品", 0},
    {"物理伤害_天品", 0},
    {"物理伤害_宇品", 0},
    {"物理伤害_宙品", 0},
    {"物理伤害_洪品", 0},
    {"物理伤害_荒品", 0},
    
    // 战士伤害
    {"战士伤害_黄品", 0},
    {"战士伤害_玄品", 0},
    {"战士伤害_地品", 0},
    {"战士伤害_天品", 0},
    {"战士伤害_宇品", 0},
    {"战士伤害_宙品", 0},
    {"战士伤害_洪品", 0},
    {"战士伤害_荒品", 0},
    
    // 法师伤害
    {"法师伤害_黄品", 0},
    {"法师伤害_玄品", 0},
    {"法师伤害_地品", 0},
    {"法师伤害_天品", 0},
    {"法师伤害_宇品", 0},
    {"法师伤害_宙品", 0},
    {"法师伤害_洪品", 0},
    {"法师伤害_荒品", 0},
    
    // 射手伤害
    {"射手伤害_黄品", 0},
    {"射手伤害_玄品", 0},
    {"射手伤害_地品", 0},
    {"射手伤害_天品", 0},
    {"射手伤害_宇品", 0},
    {"射手伤害_宙品", 0},
    {"射手伤害_洪品", 0},
    {"射手伤害_荒品", 0},
    
    // 控制伤害
    {"控制伤害_黄品", 0},
    {"控制伤害_玄品", 0},
    {"控制伤害_地品", 0},
    {"控制伤害_天品", 0},
    {"控制伤害_宇品", 0},
    {"控制伤害_宙品", 0},
    {"控制伤害_洪品", 0},
    {"控制伤害_荒品", 0},
    
    // 辅助伤害
    {"辅助伤害_黄品", 0},
    {"辅助伤害_玄品", 0},
    {"辅助伤害_地品", 0},
    {"辅助伤害_天品", 0},
    {"辅助伤害_宇品", 0},
    {"辅助伤害_宙品", 0},
    {"辅助伤害_洪品", 0},
    {"辅助伤害_荒品", 0},
    
    // 最终伤害
    {"最终伤害_黄品", 0},
    {"最终伤害_玄品", 0},
    {"最终伤害_地品", 0},
    {"最终伤害_天品", 0},
    {"最终伤害_宇品", 0},
    {"最终伤害_宙品", 0},
    {"最终伤害_洪品", 0},
    {"最终伤害_荒品", 0},
    
    // 修炼速度
    {"修炼速度_黄品", 0},
    {"修炼速度_玄品", 0},
    {"修炼速度_地品", 0},
    {"修炼速度_天品", 0},
    {"修炼速度_宇品", 0},
    {"修炼速度_宙品", 0},
    {"修炼速度_洪品", 0},
    {"修炼速度_荒品", 0},
    
    // 掉宝率
    {"掉宝率_黄品", 0},
    {"掉宝率_玄品", 0},
    {"掉宝率_地品", 0},
    {"掉宝率_天品", 0},
    {"掉宝率_宇品", 0},
    {"掉宝率_宙品", 0},
    {"掉宝率_洪品", 0},
    {"掉宝率_荒品", 0},
    
    // 英雄暴击伤害
    {"英雄暴击伤害_黄品", 0},
    {"英雄暴击伤害_玄品", 0},
    {"英雄暴击伤害_地品", 0},
    {"英雄暴击伤害_天品", 0},
    {"英雄暴击伤害_宇品", 0},
    {"英雄暴击伤害_宙品", 0},
    {"英雄暴击伤害_洪品", 0},
    {"英雄暴击伤害_荒品", 0},
    
    // 加跟脚
    {"加跟脚_黄品", 0},
    {"加跟脚_玄品", 0},
    {"加跟脚_地品", 0},
    {"加跟脚_天品", 0},
    {"加跟脚_宇品", 0},
    {"加跟脚_宙品", 0},
    {"加跟脚_洪品", 0},
    {"加跟脚_荒品", 0},
    
    // 英雄火焰伤害
    {"英雄火焰伤害_黄品", 0},
    {"英雄火焰伤害_玄品", 0},
    {"英雄火焰伤害_地品", 0},
    {"英雄火焰伤害_天品", 0},
    {"英雄火焰伤害_宇品", 0},
    {"英雄火焰伤害_宙品", 0},
    {"英雄火焰伤害_洪品", 0},
    {"英雄火焰伤害_荒品", 0},
    
    // 英雄冰霜伤害
    {"英雄冰霜伤害_黄品", 0},
    {"英雄冰霜伤害_玄品", 0},
    {"英雄冰霜伤害_地品", 0},
    {"英雄冰霜伤害_天品", 0},
    {"英雄冰霜伤害_宇品", 0},
    {"英雄冰霜伤害_宙品", 0},
    {"英雄冰霜伤害_洪品", 0},
    {"英雄冰霜伤害_荒品", 0},
    
    // 英雄雷电伤害
    {"英雄雷电伤害_黄品", 0},
    {"英雄雷电伤害_玄品", 0},
    {"英雄雷电伤害_地品", 0},
    {"英雄雷电伤害_天品", 0},
    {"英雄雷电伤害_宇品", 0},
    {"英雄雷电伤害_宙品", 0},
    {"英雄雷电伤害_洪品", 0},
    {"英雄雷电伤害_荒品", 0},
    
    // 英雄黑暗伤害
    {"英雄黑暗伤害_黄品", 0},
    {"英雄黑暗伤害_玄品", 0},
    {"英雄黑暗伤害_地品", 0},
    {"英雄黑暗伤害_天品", 0},
    {"英雄黑暗伤害_宇品", 0},
    {"英雄黑暗伤害_宙品", 0},
    {"英雄黑暗伤害_洪品", 0},
    {"英雄黑暗伤害_荒品", 0},
    
    // 英雄物理伤害
    {"英雄物理伤害_黄品", 0},
    {"英雄物理伤害_玄品", 0},
    {"英雄物理伤害_地品", 0},
    {"英雄物理伤害_天品", 0},
    {"英雄物理伤害_宇品", 0},
    {"英雄物理伤害_宙品", 0},
    {"英雄物理伤害_洪品", 0},
    {"英雄物理伤害_荒品", 0},
    
    // 英雄战士伤害
    {"英雄战士伤害_黄品", 0},
    {"英雄战士伤害_玄品", 0},
    {"英雄战士伤害_地品", 0},
    {"英雄战士伤害_天品", 0},
    {"英雄战士伤害_宇品", 0},
    {"英雄战士伤害_宙品", 0},
    {"英雄战士伤害_洪品", 0},
    {"英雄战士伤害_荒品", 0},
    
    // 英雄法师伤害
    {"英雄法师伤害_黄品", 0},
    {"英雄法师伤害_玄品", 0},
    {"英雄法师伤害_地品", 0},
    {"英雄法师伤害_天品", 0},
    {"英雄法师伤害_宇品", 0},
    {"英雄法师伤害_宙品", 0},
    {"英雄法师伤害_洪品", 0},
    {"英雄法师伤害_荒品", 0},
    
    // 英雄射手伤害
    {"英雄射手伤害_黄品", 0},
    {"英雄射手伤害_玄品", 0},
    {"英雄射手伤害_地品", 0},
    {"英雄射手伤害_天品", 0},
    {"英雄射手伤害_宇品", 0},
    {"英雄射手伤害_宙品", 0},
    {"英雄射手伤害_洪品", 0},
    {"英雄射手伤害_荒品", 0},
    
    // 英雄控制伤害
    {"英雄控制伤害_黄品", 0},
    {"英雄控制伤害_玄品", 0},
    {"英雄控制伤害_地品", 0},
    {"英雄控制伤害_天品", 0},
    {"英雄控制伤害_宇品", 0},
    {"英雄控制伤害_宙品", 0},
    {"英雄控制伤害_洪品", 0},
    {"英雄控制伤害_荒品", 0},
    
    // 英雄辅助伤害
    {"英雄辅助伤害_黄品", 0},
    {"英雄辅助伤害_玄品", 0},
    {"英雄辅助伤害_地品", 0},
    {"英雄辅助伤害_天品", 0},
    {"英雄辅助伤害_宇品", 0},
    {"英雄辅助伤害_宙品", 0},
    {"英雄辅助伤害_洪品", 0},
    {"英雄辅助伤害_荒品", 0},
    
    // 英雄最终伤害
    {"英雄最终伤害_黄品", 0},
    {"英雄最终伤害_玄品", 0},
    {"英雄最终伤害_地品", 0},
    {"英雄最终伤害_天品", 0},
    {"英雄最终伤害_宇品", 0},
    {"英雄最终伤害_宙品", 0},
    {"英雄最终伤害_洪品", 0},
    {"英雄最终伤害_荒品", 0},
};
    
     public Dictionary<string, int> 丹方Dic = new Dictionary<string, int>()
{
    // 火焰伤害
    {"火焰伤害_黄品", 0},
    {"火焰伤害_玄品", 0},
    {"火焰伤害_地品", 0},
    {"火焰伤害_天品", 0},
    {"火焰伤害_宇品", 0},
    {"火焰伤害_宙品", 0},
    {"火焰伤害_洪品", 0},
    {"火焰伤害_荒品", 0},
    
    // 冰霜伤害
    {"冰霜伤害_黄品", 0},
    {"冰霜伤害_玄品", 0},
    {"冰霜伤害_地品", 0},
    {"冰霜伤害_天品", 0},
    {"冰霜伤害_宇品", 0},
    {"冰霜伤害_宙品", 0},
    {"冰霜伤害_洪品", 0},
    {"冰霜伤害_荒品", 0},
    
    // 雷电伤害
    {"雷电伤害_黄品", 0},
    {"雷电伤害_玄品", 0},
    {"雷电伤害_地品", 0},
    {"雷电伤害_天品", 0},
    {"雷电伤害_宇品", 0},
    {"雷电伤害_宙品", 0},
    {"雷电伤害_洪品", 0},
    {"雷电伤害_荒品", 0},
    
    // 黑暗伤害
    {"黑暗伤害_黄品", 0},
    {"黑暗伤害_玄品", 0},
    {"黑暗伤害_地品", 0},
    {"黑暗伤害_天品", 0},
    {"黑暗伤害_宇品", 0},
    {"黑暗伤害_宙品", 0},
    {"黑暗伤害_洪品", 0},
    {"黑暗伤害_荒品", 0},
    
    // 物理伤害
    {"物理伤害_黄品", 0},
    {"物理伤害_玄品", 0},
    {"物理伤害_地品", 0},
    {"物理伤害_天品", 0},
    {"物理伤害_宇品", 0},
    {"物理伤害_宙品", 0},
    {"物理伤害_洪品", 0},
    {"物理伤害_荒品", 0},
    
    // 战士伤害
    {"战士伤害_黄品", 0},
    {"战士伤害_玄品", 0},
    {"战士伤害_地品", 0},
    {"战士伤害_天品", 0},
    {"战士伤害_宇品", 0},
    {"战士伤害_宙品", 0},
    {"战士伤害_洪品", 0},
    {"战士伤害_荒品", 0},
    
    // 法师伤害
    {"法师伤害_黄品", 0},
    {"法师伤害_玄品", 0},
    {"法师伤害_地品", 0},
    {"法师伤害_天品", 0},
    {"法师伤害_宇品", 0},
    {"法师伤害_宙品", 0},
    {"法师伤害_洪品", 0},
    {"法师伤害_荒品", 0},
    
    // 射手伤害
    {"射手伤害_黄品", 0},
    {"射手伤害_玄品", 0},
    {"射手伤害_地品", 0},
    {"射手伤害_天品", 0},
    {"射手伤害_宇品", 0},
    {"射手伤害_宙品", 0},
    {"射手伤害_洪品", 0},
    {"射手伤害_荒品", 0},
    
    // 控制伤害
    {"控制伤害_黄品", 0},
    {"控制伤害_玄品", 0},
    {"控制伤害_地品", 0},
    {"控制伤害_天品", 0},
    {"控制伤害_宇品", 0},
    {"控制伤害_宙品", 0},
    {"控制伤害_洪品", 0},
    {"控制伤害_荒品", 0},
    
    // 辅助伤害
    {"辅助伤害_黄品", 0},
    {"辅助伤害_玄品", 0},
    {"辅助伤害_地品", 0},
    {"辅助伤害_天品", 0},
    {"辅助伤害_宇品", 0},
    {"辅助伤害_宙品", 0},
    {"辅助伤害_洪品", 0},
    {"辅助伤害_荒品", 0},
    
    // 最终伤害
    {"最终伤害_黄品", 0},
    {"最终伤害_玄品", 0},
    {"最终伤害_地品", 0},
    {"最终伤害_天品", 0},
    {"最终伤害_宇品", 0},
    {"最终伤害_宙品", 0},
    {"最终伤害_洪品", 0},
    {"最终伤害_荒品", 0},
    
    // 修炼速度
    {"修炼速度_黄品", 0},
    {"修炼速度_玄品", 0},
    {"修炼速度_地品", 0},
    {"修炼速度_天品", 0},
    {"修炼速度_宇品", 0},
    {"修炼速度_宙品", 0},
    {"修炼速度_洪品", 0},
    {"修炼速度_荒品", 0},
    
    // 掉宝率
    {"掉宝率_黄品", 0},
    {"掉宝率_玄品", 0},
    {"掉宝率_地品", 0},
    {"掉宝率_天品", 0},
    {"掉宝率_宇品", 0},
    {"掉宝率_宙品", 0},
    {"掉宝率_洪品", 0},
    {"掉宝率_荒品", 0},
    
    // 英雄暴击伤害
    {"英雄暴击伤害_黄品", 0},
    {"英雄暴击伤害_玄品", 0},
    {"英雄暴击伤害_地品", 0},
    {"英雄暴击伤害_天品", 0},
    {"英雄暴击伤害_宇品", 0},
    {"英雄暴击伤害_宙品", 0},
    {"英雄暴击伤害_洪品", 0},
    {"英雄暴击伤害_荒品", 0},
    
    // 加跟脚
    {"加跟脚_黄品", 0},
    {"加跟脚_玄品", 0},
    {"加跟脚_地品", 0},
    {"加跟脚_天品", 0},
    {"加跟脚_宇品", 0},
    {"加跟脚_宙品", 0},
    {"加跟脚_洪品", 0},
    {"加跟脚_荒品", 0},
    
    // 英雄火焰伤害
    {"英雄火焰伤害_黄品", 0},
    {"英雄火焰伤害_玄品", 0},
    {"英雄火焰伤害_地品", 0},
    {"英雄火焰伤害_天品", 0},
    {"英雄火焰伤害_宇品", 0},
    {"英雄火焰伤害_宙品", 0},
    {"英雄火焰伤害_洪品", 0},
    {"英雄火焰伤害_荒品", 0},
    
    // 英雄冰霜伤害
    {"英雄冰霜伤害_黄品", 0},
    {"英雄冰霜伤害_玄品", 0},
    {"英雄冰霜伤害_地品", 0},
    {"英雄冰霜伤害_天品", 0},
    {"英雄冰霜伤害_宇品", 0},
    {"英雄冰霜伤害_宙品", 0},
    {"英雄冰霜伤害_洪品", 0},
    {"英雄冰霜伤害_荒品", 0},
    
    // 英雄雷电伤害
    {"英雄雷电伤害_黄品", 0},
    {"英雄雷电伤害_玄品", 0},
    {"英雄雷电伤害_地品", 0},
    {"英雄雷电伤害_天品", 0},
    {"英雄雷电伤害_宇品", 0},
    {"英雄雷电伤害_宙品", 0},
    {"英雄雷电伤害_洪品", 0},
    {"英雄雷电伤害_荒品", 0},
    
    // 英雄黑暗伤害
    {"英雄黑暗伤害_黄品", 0},
    {"英雄黑暗伤害_玄品", 0},
    {"英雄黑暗伤害_地品", 0},
    {"英雄黑暗伤害_天品", 0},
    {"英雄黑暗伤害_宇品", 0},
    {"英雄黑暗伤害_宙品", 0},
    {"英雄黑暗伤害_洪品", 0},
    {"英雄黑暗伤害_荒品", 0},
    
    // 英雄物理伤害
    {"英雄物理伤害_黄品", 0},
    {"英雄物理伤害_玄品", 0},
    {"英雄物理伤害_地品", 0},
    {"英雄物理伤害_天品", 0},
    {"英雄物理伤害_宇品", 0},
    {"英雄物理伤害_宙品", 0},
    {"英雄物理伤害_洪品", 0},
    {"英雄物理伤害_荒品", 0},
    
    // 英雄战士伤害
    {"英雄战士伤害_黄品", 0},
    {"英雄战士伤害_玄品", 0},
    {"英雄战士伤害_地品", 0},
    {"英雄战士伤害_天品", 0},
    {"英雄战士伤害_宇品", 0},
    {"英雄战士伤害_宙品", 0},
    {"英雄战士伤害_洪品", 0},
    {"英雄战士伤害_荒品", 0},
    
    // 英雄法师伤害
    {"英雄法师伤害_黄品", 0},
    {"英雄法师伤害_玄品", 0},
    {"英雄法师伤害_地品", 0},
    {"英雄法师伤害_天品", 0},
    {"英雄法师伤害_宇品", 0},
    {"英雄法师伤害_宙品", 0},
    {"英雄法师伤害_洪品", 0},
    {"英雄法师伤害_荒品", 0},
    
    // 英雄射手伤害
    {"英雄射手伤害_黄品", 0},
    {"英雄射手伤害_玄品", 0},
    {"英雄射手伤害_地品", 0},
    {"英雄射手伤害_天品", 0},
    {"英雄射手伤害_宇品", 0},
    {"英雄射手伤害_宙品", 0},
    {"英雄射手伤害_洪品", 0},
    {"英雄射手伤害_荒品", 0},
    
    // 英雄控制伤害
    {"英雄控制伤害_黄品", 0},
    {"英雄控制伤害_玄品", 0},
    {"英雄控制伤害_地品", 0},
    {"英雄控制伤害_天品", 0},
    {"英雄控制伤害_宇品", 0},
    {"英雄控制伤害_宙品", 0},
    {"英雄控制伤害_洪品", 0},
    {"英雄控制伤害_荒品", 0},
    
    // 英雄辅助伤害
    {"英雄辅助伤害_黄品", 0},
    {"英雄辅助伤害_玄品", 0},
    {"英雄辅助伤害_地品", 0},
    {"英雄辅助伤害_天品", 0},
    {"英雄辅助伤害_宇品", 0},
    {"英雄辅助伤害_宙品", 0},
    {"英雄辅助伤害_洪品", 0},
    {"英雄辅助伤害_荒品", 0},
    
    // 英雄最终伤害
    {"英雄最终伤害_黄品", 0},
    {"英雄最终伤害_玄品", 0},
    {"英雄最终伤害_地品", 0},
    {"英雄最终伤害_天品", 0},
    {"英雄最终伤害_宇品", 0},
    {"英雄最终伤害_宙品", 0},
    {"英雄最终伤害_洪品", 0},
    {"英雄最终伤害_荒品", 0},
};
     public Dictionary<string, int> 丹方解锁Dic = new Dictionary<string, int>()
{
    // 火焰伤害
    {"火焰伤害_黄品", 1},
    {"火焰伤害_玄品", 1},
    {"火焰伤害_地品", 1},
    {"火焰伤害_天品", 1},
    {"火焰伤害_宇品", 0},
    {"火焰伤害_宙品", 0},
    {"火焰伤害_洪品", 0},
    {"火焰伤害_荒品", 0},
    
    // 冰霜伤害
    {"冰霜伤害_黄品", 0},
    {"冰霜伤害_玄品", 0},
    {"冰霜伤害_地品", 0},
    {"冰霜伤害_天品", 0},
    {"冰霜伤害_宇品", 0},
    {"冰霜伤害_宙品", 0},
    {"冰霜伤害_洪品", 0},
    {"冰霜伤害_荒品", 0},
    
    // 雷电伤害
    {"雷电伤害_黄品", 0},
    {"雷电伤害_玄品", 0},
    {"雷电伤害_地品", 0},
    {"雷电伤害_天品", 0},
    {"雷电伤害_宇品", 0},
    {"雷电伤害_宙品", 0},
    {"雷电伤害_洪品", 0},
    {"雷电伤害_荒品", 0},
    
    // 黑暗伤害
    {"黑暗伤害_黄品", 0},
    {"黑暗伤害_玄品", 0},
    {"黑暗伤害_地品", 0},
    {"黑暗伤害_天品", 0},
    {"黑暗伤害_宇品", 0},
    {"黑暗伤害_宙品", 0},
    {"黑暗伤害_洪品", 0},
    {"黑暗伤害_荒品", 0},
    
    // 物理伤害
    {"物理伤害_黄品", 0},
    {"物理伤害_玄品", 0},
    {"物理伤害_地品", 0},
    {"物理伤害_天品", 0},
    {"物理伤害_宇品", 0},
    {"物理伤害_宙品", 0},
    {"物理伤害_洪品", 0},
    {"物理伤害_荒品", 0},
    
    // 战士伤害
    {"战士伤害_黄品", 0},
    {"战士伤害_玄品", 0},
    {"战士伤害_地品", 0},
    {"战士伤害_天品", 0},
    {"战士伤害_宇品", 0},
    {"战士伤害_宙品", 0},
    {"战士伤害_洪品", 0},
    {"战士伤害_荒品", 0},
    
    // 法师伤害
    {"法师伤害_黄品", 0},
    {"法师伤害_玄品", 0},
    {"法师伤害_地品", 0},
    {"法师伤害_天品", 0},
    {"法师伤害_宇品", 0},
    {"法师伤害_宙品", 0},
    {"法师伤害_洪品", 0},
    {"法师伤害_荒品", 0},
    
    // 射手伤害
    {"射手伤害_黄品", 0},
    {"射手伤害_玄品", 0},
    {"射手伤害_地品", 0},
    {"射手伤害_天品", 0},
    {"射手伤害_宇品", 0},
    {"射手伤害_宙品", 0},
    {"射手伤害_洪品", 0},
    {"射手伤害_荒品", 0},
    
    // 控制伤害
    {"控制伤害_黄品", 0},
    {"控制伤害_玄品", 0},
    {"控制伤害_地品", 0},
    {"控制伤害_天品", 0},
    {"控制伤害_宇品", 0},
    {"控制伤害_宙品", 0},
    {"控制伤害_洪品", 0},
    {"控制伤害_荒品", 0},
    
    // 辅助伤害
    {"辅助伤害_黄品", 0},
    {"辅助伤害_玄品", 0},
    {"辅助伤害_地品", 0},
    {"辅助伤害_天品", 0},
    {"辅助伤害_宇品", 0},
    {"辅助伤害_宙品", 0},
    {"辅助伤害_洪品", 0},
    {"辅助伤害_荒品", 0},
    
    // 最终伤害
    {"最终伤害_黄品", 0},
    {"最终伤害_玄品", 0},
    {"最终伤害_地品", 0},
    {"最终伤害_天品", 0},
    {"最终伤害_宇品", 0},
    {"最终伤害_宙品", 0},
    {"最终伤害_洪品", 0},
    {"最终伤害_荒品", 0},
    
    // 修炼速度
    {"修炼速度_黄品", 0},
    {"修炼速度_玄品", 0},
    {"修炼速度_地品", 0},
    {"修炼速度_天品", 0},
    {"修炼速度_宇品", 0},
    {"修炼速度_宙品", 0},
    {"修炼速度_洪品", 0},
    {"修炼速度_荒品", 0},
    
    // 掉宝率
    {"掉宝率_黄品", 0},
    {"掉宝率_玄品", 0},
    {"掉宝率_地品", 0},
    {"掉宝率_天品", 0},
    {"掉宝率_宇品", 0},
    {"掉宝率_宙品", 0},
    {"掉宝率_洪品", 0},
    {"掉宝率_荒品", 0},
    
    // 英雄暴击伤害
    {"英雄暴击伤害_黄品", 0},
    {"英雄暴击伤害_玄品", 0},
    {"英雄暴击伤害_地品", 0},
    {"英雄暴击伤害_天品", 0},
    {"英雄暴击伤害_宇品", 0},
    {"英雄暴击伤害_宙品", 0},
    {"英雄暴击伤害_洪品", 0},
    {"英雄暴击伤害_荒品", 0},
    
    // 加跟脚
    {"加跟脚_黄品", 0},
    {"加跟脚_玄品", 0},
    {"加跟脚_地品", 0},
    {"加跟脚_天品", 0},
    {"加跟脚_宇品", 0},
    {"加跟脚_宙品", 0},
    {"加跟脚_洪品", 0},
    {"加跟脚_荒品", 0},
    
    // 英雄火焰伤害
    {"英雄火焰伤害_黄品", 0},
    {"英雄火焰伤害_玄品", 0},
    {"英雄火焰伤害_地品", 0},
    {"英雄火焰伤害_天品", 0},
    {"英雄火焰伤害_宇品", 0},
    {"英雄火焰伤害_宙品", 0},
    {"英雄火焰伤害_洪品", 0},
    {"英雄火焰伤害_荒品", 0},
    
    // 英雄冰霜伤害
    {"英雄冰霜伤害_黄品", 0},
    {"英雄冰霜伤害_玄品", 0},
    {"英雄冰霜伤害_地品", 0},
    {"英雄冰霜伤害_天品", 0},
    {"英雄冰霜伤害_宇品", 0},
    {"英雄冰霜伤害_宙品", 0},
    {"英雄冰霜伤害_洪品", 0},
    {"英雄冰霜伤害_荒品", 0},
    
    // 英雄雷电伤害
    {"英雄雷电伤害_黄品", 0},
    {"英雄雷电伤害_玄品", 0},
    {"英雄雷电伤害_地品", 0},
    {"英雄雷电伤害_天品", 0},
    {"英雄雷电伤害_宇品", 0},
    {"英雄雷电伤害_宙品", 0},
    {"英雄雷电伤害_洪品", 0},
    {"英雄雷电伤害_荒品", 0},
    
    // 英雄黑暗伤害
    {"英雄黑暗伤害_黄品", 0},
    {"英雄黑暗伤害_玄品", 0},
    {"英雄黑暗伤害_地品", 0},
    {"英雄黑暗伤害_天品", 0},
    {"英雄黑暗伤害_宇品", 0},
    {"英雄黑暗伤害_宙品", 0},
    {"英雄黑暗伤害_洪品", 0},
    {"英雄黑暗伤害_荒品", 0},
    
    // 英雄物理伤害
    {"英雄物理伤害_黄品", 0},
    {"英雄物理伤害_玄品", 0},
    {"英雄物理伤害_地品", 0},
    {"英雄物理伤害_天品", 0},
    {"英雄物理伤害_宇品", 0},
    {"英雄物理伤害_宙品", 0},
    {"英雄物理伤害_洪品", 0},
    {"英雄物理伤害_荒品", 0},
    
    // 英雄战士伤害
    {"英雄战士伤害_黄品", 0},
    {"英雄战士伤害_玄品", 0},
    {"英雄战士伤害_地品", 0},
    {"英雄战士伤害_天品", 0},
    {"英雄战士伤害_宇品", 0},
    {"英雄战士伤害_宙品", 0},
    {"英雄战士伤害_洪品", 0},
    {"英雄战士伤害_荒品", 0},
    
    // 英雄法师伤害
    {"英雄法师伤害_黄品", 0},
    {"英雄法师伤害_玄品", 0},
    {"英雄法师伤害_地品", 0},
    {"英雄法师伤害_天品", 0},
    {"英雄法师伤害_宇品", 0},
    {"英雄法师伤害_宙品", 0},
    {"英雄法师伤害_洪品", 0},
    {"英雄法师伤害_荒品", 0},
    
    // 英雄射手伤害
    {"英雄射手伤害_黄品", 0},
    {"英雄射手伤害_玄品", 0},
    {"英雄射手伤害_地品", 0},
    {"英雄射手伤害_天品", 0},
    {"英雄射手伤害_宇品", 0},
    {"英雄射手伤害_宙品", 0},
    {"英雄射手伤害_洪品", 0},
    {"英雄射手伤害_荒品", 0},
    
    // 英雄控制伤害
    {"英雄控制伤害_黄品", 0},
    {"英雄控制伤害_玄品", 0},
    {"英雄控制伤害_地品", 0},
    {"英雄控制伤害_天品", 0},
    {"英雄控制伤害_宇品", 0},
    {"英雄控制伤害_宙品", 0},
    {"英雄控制伤害_洪品", 0},
    {"英雄控制伤害_荒品", 0},
    
    // 英雄辅助伤害
    {"英雄辅助伤害_黄品", 0},
    {"英雄辅助伤害_玄品", 0},
    {"英雄辅助伤害_地品", 0},
    {"英雄辅助伤害_天品", 0},
    {"英雄辅助伤害_宇品", 0},
    {"英雄辅助伤害_宙品", 0},
    {"英雄辅助伤害_洪品", 0},
    {"英雄辅助伤害_荒品", 0},
    
    // 英雄最终伤害
    {"英雄最终伤害_黄品", 0},
    {"英雄最终伤害_玄品", 0},
    {"英雄最终伤害_地品", 0},
    {"英雄最终伤害_天品", 0},
    {"英雄最终伤害_宇品", 0},
    {"英雄最终伤害_宙品", 0},
    {"英雄最终伤害_洪品", 0},
    {"英雄最终伤害_荒品", 0},
};
        public Dictionary<神物Type, bool> 神物获得Dic = new Dictionary<神物Type, bool>()
        {
            { 神物Type.最终伤害, false },
            { 神物Type.冷却缩减, false },
            { 神物Type.全元素增伤, false },
            { 神物Type.元素穿透溢出, false },
            { 神物Type.元素我为人人, false },
            { 神物Type.全职业增伤, false },
            { 神物Type.职业我为人人, false },
            { 神物Type.暴击率溢出, false },
            { 神物Type.暴击爆伤, false },
            { 神物Type.二次暴击, false },
            { 神物Type.轮回次数加伤, false },
            { 神物Type.轮回系数, false },
            { 神物Type.时间流速加快, false },
        };
        public Dictionary<string, int> 突破灵物Dic = new Dictionary<string, int>()
{
    // 增加百分比攻击力
    { "练气_黄品", 0 },
    { "练气_玄品", 0 },
    { "练气_地品", 0 },
    { "练气_天品", 0 },
    { "练气_宇品", 0 },
    { "练气_宙品", 0 },
    { "练气_洪品", 0 },
    { "练气_荒品", 0 },

    { "筑基_黄品", 0 },
    { "筑基_玄品", 0 },
    { "筑基_地品", 0 },
    { "筑基_天品", 0 },
    { "筑基_宇品", 0 },
    { "筑基_宙品", 0 },
    { "筑基_洪品", 0 },
    { "筑基_荒品", 0 },

    { "金丹_黄品", 0 },
    { "金丹_玄品", 0 },
    { "金丹_地品", 0 },
    { "金丹_天品", 0 },
    { "金丹_宇品", 0 },
    { "金丹_宙品", 0 },
    { "金丹_洪品", 0 },
    { "金丹_荒品", 0 },

    { "元婴_黄品", 0 },
    { "元婴_玄品", 0 },
    { "元婴_地品", 0 },
    { "元婴_天品", 0 },
    { "元婴_宇品", 0 },
    { "元婴_宙品", 0 },
    { "元婴_洪品", 0 },
    { "元婴_荒品", 0 },

    { "化神_黄品", 0 },
    { "化神_玄品", 0 },
    { "化神_地品", 0 },
    { "化神_天品", 0 },
    { "化神_宇品", 0 },
    { "化神_宙品", 0 },
    { "化神_洪品", 0 },
    { "化神_荒品", 0 },

    { "合体_黄品", 0 },
    { "合体_玄品", 0 },
    { "合体_地品", 0 },
    { "合体_天品", 0 },
    { "合体_宇品", 0 },
    { "合体_宙品", 0 },
    { "合体_洪品", 0 },
    { "合体_荒品", 0 },

    { "大乘_黄品", 0 },
    { "大乘_玄品", 0 },
    { "大乘_地品", 0 },
    { "大乘_天品", 0 },
    { "大乘_宇品", 0 },
    { "大乘_宙品", 0 },
    { "大乘_洪品", 0 },
    { "大乘_荒品", 0 },

    { "天仙_黄品", 0 },
    { "天仙_玄品", 0 },
    { "天仙_地品", 0 },
    { "天仙_天品", 0 },
    { "天仙_宇品", 0 },
    { "天仙_宙品", 0 },
    { "天仙_洪品", 0 },
    { "天仙_荒品", 0 },

    { "玄仙_黄品", 0 },
    { "玄仙_玄品", 0 },
    { "玄仙_地品", 0 },
    { "玄仙_天品", 0 },
    { "玄仙_宇品", 0 },
    { "玄仙_宙品", 0 },
    { "玄仙_洪品", 0 },
    { "玄仙_荒品", 0 },

    { "金仙_黄品", 0 },
    { "金仙_玄品", 0 },
    { "金仙_地品", 0 },
    { "金仙_天品", 0 },
    { "金仙_宇品", 0 },
    { "金仙_宙品", 0 },
    { "金仙_洪品", 0 },
    { "金仙_荒品", 0 },

    { "太乙金仙_黄品", 0 },
    { "太乙金仙_玄品", 0 },
    { "太乙金仙_地品", 0 },
    { "太乙金仙_天品", 0 },
    { "太乙金仙_宇品", 0 },
    { "太乙金仙_宙品", 0 },
    { "太乙金仙_洪品", 0 },
    { "太乙金仙_荒品", 0 },

    { "大罗金仙_黄品", 0 },
    { "大罗金仙_玄品", 0 },
    { "大罗金仙_地品", 0 },
    { "大罗金仙_天品", 0 },
    { "大罗金仙_宇品", 0 },
    { "大罗金仙_宙品", 0 },
    { "大罗金仙_洪品", 0 },
    { "大罗金仙_荒品", 0 },

    { "准圣_黄品", 0 },
    { "准圣_玄品", 0 },
    { "准圣_地品", 0 },
    { "准圣_天品", 0 },
    { "准圣_宇品", 0 },
    { "准圣_宙品", 0 },
    { "准圣_洪品", 0 },
    { "准圣_荒品", 0 },

    { "圣人_黄品", 0 },
    { "圣人_玄品", 0 },
    { "圣人_地品", 0 },
    { "圣人_天品", 0 },
    { "圣人_宇品", 0 },
    { "圣人_宙品", 0 },
    { "圣人_洪品", 0 },
    { "圣人_荒品", 0 },

    { "天道圣人_黄品", 0 },
    { "天道圣人_玄品", 0 },
    { "天道圣人_地品", 0 },
    { "天道圣人_天品", 0 },
    { "天道圣人_宇品", 0 },
    { "天道圣人_宙品", 0 },
    { "天道圣人_洪品", 0 },
    { "天道圣人_荒品", 0 },

    { "大道圣人_黄品", 0 },
    { "大道圣人_玄品", 0 },
    { "大道圣人_地品", 0 },
    { "大道圣人_天品", 0 },
    { "大道圣人_宇品", 0 },
    { "大道圣人_宙品", 0 },
    { "大道圣人_洪品", 0 },
    { "大道圣人_荒品", 0 },

    { "混元圣人_黄品", 0 },
    { "混元圣人_玄品", 0 },
    { "混元圣人_地品", 0 },
    { "混元圣人_天品", 0 },
    { "混元圣人_宇品", 0 },
    { "混元圣人_宙品", 0 },
    { "混元圣人_洪品", 0 },
    { "混元圣人_荒品", 0 },

    { "鸿蒙_黄品", 0 },
    { "鸿蒙_玄品", 0 },
    { "鸿蒙_地品", 0 },
    { "鸿蒙_天品", 0 },
    { "鸿蒙_宇品", 0 },
    { "鸿蒙_宙品", 0 },
    { "鸿蒙_洪品", 0 },
    { "鸿蒙_荒品", 0 },
};

        public Dictionary<功法Type, int> 功法数量Dic = new Dictionary<功法Type, int>()
        {
            // 战士系列
            { 功法Type.战士白, 0 },
            { 功法Type.战士绿, 0 },
            { 功法Type.战士蓝, 0 },
            { 功法Type.战士紫, 0 },
            { 功法Type.战士粉, 0 },
            { 功法Type.战士红, 0 },
            { 功法Type.战士橙, 0 },
            { 功法Type.战士彩, 0 },

            // 射手系列
            { 功法Type.射手白, 0 },
            { 功法Type.射手绿, 0 },
            { 功法Type.射手蓝, 0 },
            { 功法Type.射手紫, 0 },
            { 功法Type.射手粉, 0 },
            { 功法Type.射手红, 0 },
            { 功法Type.射手橙, 0 },
            { 功法Type.射手彩, 0 },

            // 控制系列
            { 功法Type.控制白, 0 },
            { 功法Type.控制绿, 0 },
            { 功法Type.控制蓝, 0 },
            { 功法Type.控制紫, 0 },
            { 功法Type.控制粉, 0 },
            { 功法Type.控制红, 0 },
            { 功法Type.控制橙, 0 },
            { 功法Type.控制彩, 0 },

            // 辅助系列
            { 功法Type.辅助白, 0 },
            { 功法Type.辅助绿, 0 },
            { 功法Type.辅助蓝, 0 },
            { 功法Type.辅助紫, 0 },
            { 功法Type.辅助粉, 0 },
            { 功法Type.辅助红, 0 },
            { 功法Type.辅助橙, 0 },
            { 功法Type.辅助彩, 0 },

            // 法师系列
            { 功法Type.法师白, 0 },
            { 功法Type.法师绿, 0 },
            { 功法Type.法师蓝, 0 },
            { 功法Type.法师紫, 0 },
            { 功法Type.法师粉, 0 },
            { 功法Type.法师红, 0 },
            { 功法Type.法师橙, 0 },
            { 功法Type.法师彩, 0 },
        };
        public Dictionary<int, 不周山秘境寻宝Item> 不周山寻宝Dic = new Dictionary<int, 不周山秘境寻宝Item>()
        {
            {1,new 不周山秘境寻宝Item(){寻宝=false,time = 0,重复=false,list=new List<寻宝法则道具item>()}},
            {2,new 不周山秘境寻宝Item(){寻宝=false,time = 0,重复=false,list=new List<寻宝法则道具item>()}},
            {3,new 不周山秘境寻宝Item(){寻宝=false,time = 0,重复=false,list=new List<寻宝法则道具item>()}},
            {4,new 不周山秘境寻宝Item(){寻宝=false,time = 0,重复=false,list=new List<寻宝法则道具item>()}},
            {5,new 不周山秘境寻宝Item(){寻宝=false,time = 0,重复=false,list=new List<寻宝法则道具item>()}},
            {6,new 不周山秘境寻宝Item(){寻宝=false,time = 0,重复=false,list=new List<寻宝法则道具item>()}},
            {7,new 不周山秘境寻宝Item(){寻宝=false,time = 0,重复=false,list=new List<寻宝法则道具item>()}},
            {8,new 不周山秘境寻宝Item(){寻宝=false,time = 0,重复=false,list=new List<寻宝法则道具item>()}},
            {9,new 不周山秘境寻宝Item(){寻宝=false,time = 0,重复=false,list=new List<寻宝法则道具item>()}},
        };
        public Dictionary<int, List<HeroType>> 不周山英雄派遣Dic = new Dictionary<int, List<HeroType>>()
        {
            { 1, new List<HeroType>() { HeroType.None ,HeroType.None,HeroType.None}},
            { 2, new List<HeroType>() { HeroType.None ,HeroType.None,HeroType.None}},
            { 3, new List<HeroType>() { HeroType.None ,HeroType.None,HeroType.None,HeroType.None}},
            { 4, new List<HeroType>() { HeroType.None ,HeroType.None,HeroType.None,HeroType.None}},
            { 5, new List<HeroType>() { HeroType.None ,HeroType.None,HeroType.None,HeroType.None}},
            { 6, new List<HeroType>() { HeroType.None ,HeroType.None,HeroType.None,HeroType.None}},
            { 7, new List<HeroType>() { HeroType.None ,HeroType.None,HeroType.None,HeroType.None}},
            { 8, new List<HeroType>() { HeroType.None ,HeroType.None,HeroType.None,HeroType.None}},
        };
        
        public Dictionary<int, 血海秘境寻宝Item> 血海寻宝Dic = new Dictionary<int, 血海秘境寻宝Item>()
        {
            {1,new 血海秘境寻宝Item(){寻宝=false,time = 0,重复=false,list=new List<寻宝灵药道具item>()}},
            {2,new 血海秘境寻宝Item(){寻宝=false,time = 0,重复=false,list=new List<寻宝灵药道具item>()}},
            {3,new 血海秘境寻宝Item(){寻宝=false,time = 0,重复=false,list=new List<寻宝灵药道具item>()}},
            {4,new 血海秘境寻宝Item(){寻宝=false,time = 0,重复=false,list=new List<寻宝灵药道具item>()}},
            {5,new 血海秘境寻宝Item(){寻宝=false,time = 0,重复=false,list=new List<寻宝灵药道具item>()}},
            {6,new 血海秘境寻宝Item(){寻宝=false,time = 0,重复=false,list=new List<寻宝灵药道具item>()}},
            {7,new 血海秘境寻宝Item(){寻宝=false,time = 0,重复=false,list=new List<寻宝灵药道具item>()}},
            {8,new 血海秘境寻宝Item(){寻宝=false,time = 0,重复=false,list=new List<寻宝灵药道具item>()}},
            {9,new 血海秘境寻宝Item(){寻宝=false,time = 0,重复=false,list=new List<寻宝灵药道具item>()}},
        };
        public Dictionary<int, List<HeroType>> 血海英雄派遣Dic = new Dictionary<int, List<HeroType>>()
        {
            { 1, new List<HeroType>() { HeroType.None ,HeroType.None}},
            { 2, new List<HeroType>() { HeroType.None ,HeroType.None,HeroType.None}},
            { 3, new List<HeroType>() { HeroType.None ,HeroType.None,HeroType.None}},
            { 4, new List<HeroType>() { HeroType.None ,HeroType.None,HeroType.None,HeroType.None}},
            { 5, new List<HeroType>() { HeroType.None ,HeroType.None,HeroType.None,HeroType.None}},
            { 6, new List<HeroType>() { HeroType.None ,HeroType.None,HeroType.None,HeroType.None}},
            { 7, new List<HeroType>() { HeroType.None ,HeroType.None,HeroType.None,HeroType.None}},
            { 8, new List<HeroType>() { HeroType.None ,HeroType.None,HeroType.None,HeroType.None}},
            { 9, new List<HeroType>() { HeroType.None ,HeroType.None,HeroType.None,HeroType.None}},
        };
        
        public Dictionary<int, 世界树秘境寻宝Item> 世界树寻宝Dic = new Dictionary<int, 世界树秘境寻宝Item>()
        {
            {1,new 世界树秘境寻宝Item(){寻宝=false,time = 0,重复=false,list=new List<寻宝道宝道具item>()}},
            {2,new 世界树秘境寻宝Item(){寻宝=false,time = 0,重复=false,list=new List<寻宝道宝道具item>()}},
            {3,new 世界树秘境寻宝Item(){寻宝=false,time = 0,重复=false,list=new List<寻宝道宝道具item>()}},
            {4,new 世界树秘境寻宝Item(){寻宝=false,time = 0,重复=false,list=new List<寻宝道宝道具item>()}},
            {5,new 世界树秘境寻宝Item(){寻宝=false,time = 0,重复=false,list=new List<寻宝道宝道具item>()}},
            {6,new 世界树秘境寻宝Item(){寻宝=false,time = 0,重复=false,list=new List<寻宝道宝道具item>()}},
            {7,new 世界树秘境寻宝Item(){寻宝=false,time = 0,重复=false,list=new List<寻宝道宝道具item>()}},
            {8,new 世界树秘境寻宝Item(){寻宝=false,time = 0,重复=false,list=new List<寻宝道宝道具item>()}},
            {9,new 世界树秘境寻宝Item(){寻宝=false,time = 0,重复=false,list=new List<寻宝道宝道具item>()}},
        };
        public Dictionary<int, List<HeroType>> 世界树英雄派遣Dic = new Dictionary<int, List<HeroType>>()
        {
            { 1, new List<HeroType>() { HeroType.None ,HeroType.None}},
            { 2, new List<HeroType>() { HeroType.None ,HeroType.None,HeroType.None}},
            { 3, new List<HeroType>() { HeroType.None ,HeroType.None,HeroType.None}},
            { 4, new List<HeroType>() { HeroType.None ,HeroType.None,HeroType.None,HeroType.None}},
            { 5, new List<HeroType>() { HeroType.None ,HeroType.None,HeroType.None,HeroType.None}},
            { 6, new List<HeroType>() { HeroType.None ,HeroType.None,HeroType.None,HeroType.None}},
            { 7, new List<HeroType>() { HeroType.None ,HeroType.None,HeroType.None,HeroType.None}},
            { 8, new List<HeroType>() { HeroType.None ,HeroType.None,HeroType.None,HeroType.None}},
            { 9, new List<HeroType>() { HeroType.None ,HeroType.None}},
        };
        
        public Dictionary<int, 秘境寻宝Item> 通天塔寻宝Dic = new Dictionary<int, 秘境寻宝Item>()
        {
            {1,new 秘境寻宝Item(){寻宝=false,time = 0,重复=false,list=new List<寻宝城墙道具item>()}},
            {2,new 秘境寻宝Item(){寻宝=false,time = 0,重复=false,list=new List<寻宝城墙道具item>()}},
            {3,new 秘境寻宝Item(){寻宝=false,time = 0,重复=false,list=new List<寻宝城墙道具item>()}},
            {4,new 秘境寻宝Item(){寻宝=false,time = 0,重复=false,list=new List<寻宝城墙道具item>()}},
            {5,new 秘境寻宝Item(){寻宝=false,time = 0,重复=false,list=new List<寻宝城墙道具item>()}},
            {6,new 秘境寻宝Item(){寻宝=false,time = 0,重复=false,list=new List<寻宝城墙道具item>()}},
            {7,new 秘境寻宝Item(){寻宝=false,time = 0,重复=false,list=new List<寻宝城墙道具item>()}},
            {8,new 秘境寻宝Item(){寻宝=false,time = 0,重复=false,list=new List<寻宝城墙道具item>()}},
            {9,new 秘境寻宝Item(){寻宝=false,time = 0,重复=false,list=new List<寻宝城墙道具item>()}},
            {10,new 秘境寻宝Item(){寻宝=false,time = 0,重复=false,list=new List<寻宝城墙道具item>()}},
        };
        public Dictionary<int, List<HeroType>> 通天塔英雄派遣Dic = new Dictionary<int, List<HeroType>>()
        {
            { 1, new List<HeroType>() { HeroType.None ,HeroType.None}},
            { 2, new List<HeroType>() { HeroType.None ,HeroType.None}},
            { 3, new List<HeroType>() { HeroType.None ,HeroType.None,HeroType.None}},
            { 4, new List<HeroType>() { HeroType.None ,HeroType.None,HeroType.None}},
            { 5, new List<HeroType>() { HeroType.None ,HeroType.None,HeroType.None,HeroType.None}},
            { 6, new List<HeroType>() { HeroType.None ,HeroType.None,HeroType.None,HeroType.None}},
            { 7, new List<HeroType>() { HeroType.None ,HeroType.None,HeroType.None,HeroType.None}},
            { 8, new List<HeroType>() { HeroType.None ,HeroType.None,HeroType.None,HeroType.None}},
            { 9, new List<HeroType>() { HeroType.None ,HeroType.None,HeroType.None,HeroType.None}},
            { 10, new List<HeroType>() { HeroType.None ,HeroType.None}},
        };

        public Dictionary<QualityType, 城墙道具Type> 当前装备城墙道具Dic = new Dictionary<QualityType, 城墙道具Type>()
        {
            { QualityType.黄品 ,城墙道具Type.None},
            { QualityType.玄品 ,城墙道具Type.None},
            { QualityType.地品 ,城墙道具Type.None},
            { QualityType.天品 ,城墙道具Type.None},
            { QualityType.宇品 ,城墙道具Type.None},
            { QualityType.宙品 ,城墙道具Type.None},
            { QualityType.洪品 ,城墙道具Type.None},
            { QualityType.荒品 ,城墙道具Type.None},
        };
        
        public Dictionary<城墙道具Type, int> 城墙道具等级Dic = new Dictionary<城墙道具Type, int>()
        {
            { 城墙道具Type.不动明王阵, 0 },
            { 城墙道具Type.不周山柱, 0 },
            { 城墙道具Type.不朽魂晶, 0 },
            { 城墙道具Type.不死木, 0 },
            { 城墙道具Type.不灭玄石, 0 },
            { 城墙道具Type.九曲黄河阵, 0 },
            { 城墙道具Type.初源露, 0 },
            { 城墙道具Type.厚土珠, 0 },
            { 城墙道具Type.不灭岩, 0 },
            { 城墙道具Type.周天星斗大阵, 0 },
            { 城墙道具Type.土灵珠, 0 },
            { 城墙道具Type.地髓晶, 0 },
            { 城墙道具Type.大道本源, 0 },
            { 城墙道具Type.天命罗盘, 0 },
            { 城墙道具Type.天机石, 0 },
            { 城墙道具Type.天罡石, 0 },
            { 城墙道具Type.山河阵盘, 0 },
            { 城墙道具Type.星辰沙, 0 },
            { 城墙道具Type.星辰铁, 0 },
            { 城墙道具Type.永恒之火, 0 },
            { 城墙道具Type.混沌磐石, 0 },
            { 城墙道具Type.灵兽骨粉, 0 },
            { 城墙道具Type.灵石尘, 0 },
            { 城墙道具Type.灵藤蔓, 0 },
            { 城墙道具Type.玄武石, 0 },
            { 城墙道具Type.玄黄之气, 0 },
            { 城墙道具Type.百年桃木, 0 },
            { 城墙道具Type.蛟龙骨, 0 },
            { 城墙道具Type.血琥珀, 0 },
            { 城墙道具Type.轮回印记, 0 },
            { 城墙道具Type.雷击木, 0 },
            { 城墙道具Type.鸿蒙灵根, 0 },
        };
        
        public Dictionary<道宝Type, int> 道宝LevelDic = new Dictionary<道宝Type, int>()
        {
            // ==================== 混沌至宝 ====================
            { 道宝Type.混沌青莲,   0 },
            { 道宝Type.造化玉碟,   0 },
            { 道宝Type.混沌珠,     0 },
            { 道宝Type.开天斧,     0 },

            // ==================== 先天至宝 ====================
            { 道宝Type.盘古幡,     0 },
            { 道宝Type.混沌钟,     0 },
            { 道宝Type.诛仙剑,     0 },
            { 道宝Type.戮仙剑,     0 },
            { 道宝Type.陷仙剑,     0 },
            { 道宝Type.绝仙剑,     0 },

            // ==================== 功德至宝 ====================
            { 道宝Type.玲珑塔,     0 },
            { 道宝Type.轩辕剑,     0 },
            { 道宝Type.女娲石,     0 },
            { 道宝Type.炼妖壶,     0 },
            { 道宝Type.玉净瓶,     0 },
            { 道宝Type.乾坤鼎,     0 },
            { 道宝Type.菩提妙树,   0 },
            { 道宝Type.风火轮,     0 },

            // ==================== 先天灵宝 ====================
            { 道宝Type.山河社稷图, 0 },
            { 道宝Type.七宝妙树,   0 },
            { 道宝Type.天书,       0 },
            { 道宝Type.地书,       0 },
            { 道宝Type.冥书,       0 },
            { 道宝Type.弑神枪,     0 },
            { 道宝Type.定海神珠,   0 },
            { 道宝Type.河图洛书,   0 },

            // ==================== 后天法宝 ====================
            { 道宝Type.翻天印,     0 },
            { 道宝Type.紫金葫芦,   0 },
            { 道宝Type.金蛟剪,     0 },
            { 道宝Type.斩仙飞刀,   0 },
            { 道宝Type.五色神光,   0 },
            { 道宝Type.宝莲灯,     0 },
            { 道宝Type.落宝金钱,   0 },
            { 道宝Type.先天五方旗, 0 },
            { 道宝Type.照妖镜,     0 },
            { 道宝Type.如意金箍棒, 0 },
        };

        public Dictionary<HeroType, int> 英雄法则等级Dic = new Dictionary<HeroType, int>()
        {
            { HeroType.哪吒, 0 },
            { HeroType.孙悟空, 0 },
            { HeroType.碧霄, 0 },
            { HeroType.琼霄, 0 },

            { HeroType.云霄, 0 },
            { HeroType.后羿, 0 },
            { HeroType.常羲, 0 },
            { HeroType.羲和, 0 },

            { HeroType.女娲, 0 },
            { HeroType.通天, 0 },
            { HeroType.元始, 0 },
            { HeroType.老子, 0 },

            { HeroType.盘古, 0 },
            { HeroType.鸿钧, 0 },
        };

        public Dictionary<JingJieType, QualityType> 当前轮回突破Dic = new Dictionary<JingJieType, QualityType>()
        {
            { JingJieType.练气, QualityType.None },
            { JingJieType.筑基, QualityType.None },
            { JingJieType.金丹, QualityType.None },
            { JingJieType.元婴, QualityType.None },
            { JingJieType.化神, QualityType.None },
            { JingJieType.合体, QualityType.None },
            { JingJieType.大乘, QualityType.None },
            { JingJieType.天仙, QualityType.None },
            { JingJieType.玄仙, QualityType.None },
            { JingJieType.金仙, QualityType.None },
            { JingJieType.太乙金仙, QualityType.None },
            { JingJieType.大罗金仙, QualityType.None },
            { JingJieType.准圣, QualityType.None },
            { JingJieType.圣人, QualityType.None },
            { JingJieType.天道圣人, QualityType.None },
            { JingJieType.大道圣人, QualityType.None },
            { JingJieType.混元圣人, QualityType.None },
        };

        public Dictionary<EquipType, List<附加属性>> 装备附加属性Dic = new Dictionary<EquipType, List<附加属性>>()
    {
        {
            EquipType.头盔,
            new List<附加属性>()
            {
                new 附加属性() { 附加属性Type = 附加属性Type.None, QualityType = QualityType.None,count = 0,IsSuo = false,无暇 = false},
                new 附加属性() { 附加属性Type = 附加属性Type.None, QualityType = QualityType.None ,count = 0,IsSuo = false,无暇 = false},
                new 附加属性() { 附加属性Type = 附加属性Type.None, QualityType = QualityType.None ,count = 0,IsSuo = false,无暇 = false},
                new 附加属性() { 附加属性Type = 附加属性Type.None, QualityType = QualityType.None ,count = 0,IsSuo = false,无暇 = false},
                new 附加属性() { 附加属性Type = 附加属性Type.None, QualityType = QualityType.None ,count = 0,IsSuo = false,无暇 = false},
                new 附加属性() { 附加属性Type = 附加属性Type.None, QualityType = QualityType.None ,count = 0,IsSuo = false,无暇 = false},
                new 附加属性() { 附加属性Type = 附加属性Type.None, QualityType = QualityType.None ,count = 0,IsSuo = false,无暇 = false},
            }
        },
        {
            EquipType.护手,
            new List<附加属性>()
            {
                new 附加属性() { 附加属性Type = 附加属性Type.None, QualityType = QualityType.None,count = 0,IsSuo = false,无暇 = false},
                new 附加属性() { 附加属性Type = 附加属性Type.None, QualityType = QualityType.None ,count = 0,IsSuo = false,无暇 = false},
                new 附加属性() { 附加属性Type = 附加属性Type.None, QualityType = QualityType.None ,count = 0,IsSuo = false,无暇 = false},
                new 附加属性() { 附加属性Type = 附加属性Type.None, QualityType = QualityType.None ,count = 0,IsSuo = false,无暇 = false},
                new 附加属性() { 附加属性Type = 附加属性Type.None, QualityType = QualityType.None ,count = 0,IsSuo = false,无暇 = false},
                new 附加属性() { 附加属性Type = 附加属性Type.None, QualityType = QualityType.None ,count = 0,IsSuo = false,无暇 = false},
                new 附加属性() { 附加属性Type = 附加属性Type.None, QualityType = QualityType.None ,count = 0,IsSuo = false,无暇 = false},
            }
        },
        {
            EquipType.衣服,
            new List<附加属性>()
            {
                new 附加属性() { 附加属性Type = 附加属性Type.None, QualityType = QualityType.None,count = 0,IsSuo = false,无暇 = false},
                new 附加属性() { 附加属性Type = 附加属性Type.None, QualityType = QualityType.None ,count = 0,IsSuo = false,无暇 = false},
                new 附加属性() { 附加属性Type = 附加属性Type.None, QualityType = QualityType.None ,count = 0,IsSuo = false,无暇 = false},
                new 附加属性() { 附加属性Type = 附加属性Type.None, QualityType = QualityType.None ,count = 0,IsSuo = false,无暇 = false},
                new 附加属性() { 附加属性Type = 附加属性Type.None, QualityType = QualityType.None ,count = 0,IsSuo = false,无暇 = false},
                new 附加属性() { 附加属性Type = 附加属性Type.None, QualityType = QualityType.None ,count = 0,IsSuo = false,无暇 = false},
                new 附加属性() { 附加属性Type = 附加属性Type.None, QualityType = QualityType.None ,count = 0,IsSuo = false,无暇 = false},
            }
        },
        {
            EquipType.鞋子,
            new List<附加属性>()
            {
                new 附加属性() { 附加属性Type = 附加属性Type.None, QualityType = QualityType.None,count = 0,IsSuo = false,无暇 = false},
                new 附加属性() { 附加属性Type = 附加属性Type.None, QualityType = QualityType.None ,count = 0,IsSuo = false,无暇 = false},
                new 附加属性() { 附加属性Type = 附加属性Type.None, QualityType = QualityType.None ,count = 0,IsSuo = false,无暇 = false},
                new 附加属性() { 附加属性Type = 附加属性Type.None, QualityType = QualityType.None ,count = 0,IsSuo = false,无暇 = false},
                new 附加属性() { 附加属性Type = 附加属性Type.None, QualityType = QualityType.None ,count = 0,IsSuo = false,无暇 = false},
                new 附加属性() { 附加属性Type = 附加属性Type.None, QualityType = QualityType.None ,count = 0,IsSuo = false,无暇 = false},
                new 附加属性() { 附加属性Type = 附加属性Type.None, QualityType = QualityType.None ,count = 0,IsSuo = false,无暇 = false},
            }
        },
        {
            EquipType.项链,
            new List<附加属性>()
            {
                new 附加属性() { 附加属性Type = 附加属性Type.None, QualityType = QualityType.None,count = 0,IsSuo = false,无暇 = false},
                new 附加属性() { 附加属性Type = 附加属性Type.None, QualityType = QualityType.None ,count = 0,IsSuo = false,无暇 = false},
                new 附加属性() { 附加属性Type = 附加属性Type.None, QualityType = QualityType.None ,count = 0,IsSuo = false,无暇 = false},
                new 附加属性() { 附加属性Type = 附加属性Type.None, QualityType = QualityType.None ,count = 0,IsSuo = false,无暇 = false},
                new 附加属性() { 附加属性Type = 附加属性Type.None, QualityType = QualityType.None ,count = 0,IsSuo = false,无暇 = false},
                new 附加属性() { 附加属性Type = 附加属性Type.None, QualityType = QualityType.None ,count = 0,IsSuo = false,无暇 = false},
                new 附加属性() { 附加属性Type = 附加属性Type.None, QualityType = QualityType.None ,count = 0,IsSuo = false,无暇 = false},
            }
        },
        {
            EquipType.戒指,
            new List<附加属性>()
            {
                new 附加属性() { 附加属性Type = 附加属性Type.None, QualityType = QualityType.None,count = 0,IsSuo = false,无暇 = false},
                new 附加属性() { 附加属性Type = 附加属性Type.None, QualityType = QualityType.None ,count = 0,IsSuo = false,无暇 = false},
                new 附加属性() { 附加属性Type = 附加属性Type.None, QualityType = QualityType.None ,count = 0,IsSuo = false,无暇 = false},
                new 附加属性() { 附加属性Type = 附加属性Type.None, QualityType = QualityType.None ,count = 0,IsSuo = false,无暇 = false},
                new 附加属性() { 附加属性Type = 附加属性Type.None, QualityType = QualityType.None ,count = 0,IsSuo = false,无暇 = false},
                new 附加属性() { 附加属性Type = 附加属性Type.None, QualityType = QualityType.None ,count = 0,IsSuo = false,无暇 = false},
                new 附加属性() { 附加属性Type = 附加属性Type.None, QualityType = QualityType.None ,count = 0,IsSuo = false,无暇 = false},
            }
        },
    };

        public Dictionary<EquipType, int> EquipLevelDic = new Dictionary<EquipType, int>()
        {
            { EquipType.头盔, 1 },
            { EquipType.护手, 1 },
            { EquipType.鞋子, 1 },
            { EquipType.戒指, 1 },
            { EquipType.项链, 1 },
            { EquipType.衣服, 1 },
        };

        public Dictionary<int, List<HeroType>> 出战英雄List = new Dictionary<int, List<HeroType>>()
        {
            { 0, new List<HeroType>() { HeroType.丹童, HeroType.None, HeroType.None, HeroType.None, HeroType.None } },
            { 1, new List<HeroType>() { HeroType.None, HeroType.None, HeroType.None, HeroType.None, HeroType.None } },
            { 2, new List<HeroType>() { HeroType.None, HeroType.None, HeroType.None, HeroType.None, HeroType.None } },
            { 3, new List<HeroType>() { HeroType.None, HeroType.None, HeroType.None, HeroType.None, HeroType.None } },
        };

        public Dictionary<int, string> 编队名List = new Dictionary<int, string>()
        {
            { 0, "" },
            { 1, "" },
            { 2, "" },
            { 3, "" },
        };

        public Dictionary<HeroType, HeroData> HeroDataDic = new Dictionary<HeroType, HeroData>()
        {
            { HeroType.丹童, new HeroData() { Level = 1, 境界 = 1, 技能点 = 1, 元神 = 0 } },
            { HeroType.土地, new HeroData() { Level = 0, 元神 = 0 } },
            { HeroType.河伯, new HeroData() { Level = 0, 元神 = 0 } },
            { HeroType.瑶池仙女, new HeroData() { Level = 0, 元神 = 0 } },
            { HeroType.石敢当, new HeroData() { Level = 0, 元神 = 0 } },
            { HeroType.玄女, new HeroData() { Level = 0, 元神 = 0 } },
            { HeroType.龟丞相, new HeroData() { Level = 0, 元神 = 0 } },
            { HeroType.太白金星, new HeroData() { Level = 0, 元神 = 0 } },
            { HeroType.多闻天王, new HeroData() { Level = 0, 元神 = 0 } },
            { HeroType.广目天王, new HeroData() { Level = 0, 元神 = 0 } },
            { HeroType.雷震子, new HeroData() { Level = 0, 元神 = 0 } },
            { HeroType.月老, new HeroData() { Level = 0, 元神 = 0 } },
            { HeroType.嫦娥, new HeroData() { Level = 0, 元神 = 0 } },
            { HeroType.杨戬, new HeroData() { Level = 0, 元神 = 0 } },
            { HeroType.妲己, new HeroData() { Level = 0, 元神 = 0 } },
            { HeroType.牛魔王, new HeroData() { Level = 0, 元神 = 0 } },
            { HeroType.哪吒, new HeroData() { Level = 0, 元神 = 0 } },
            { HeroType.孙悟空, new HeroData() { Level = 0, 元神 = 0 } },
            { HeroType.碧霄, new HeroData() { Level = 0, 元神 = 0 } },
            { HeroType.琼霄, new HeroData() { Level = 0, 元神 = 0 } },
            { HeroType.羲和, new HeroData() { Level = 0, 元神 = 0 } },
            { HeroType.常羲, new HeroData() { Level = 0, 元神 = 0 } },
            { HeroType.后羿, new HeroData() { Level = 0, 元神 = 0 } },
            { HeroType.云霄, new HeroData() { Level = 0, 元神 = 0 } },
            { HeroType.女娲, new HeroData() { Level = 0, 元神 = 0 } },
            { HeroType.老子, new HeroData() { Level = 0, 元神 = 0 } },
            { HeroType.通天, new HeroData() { Level = 0, 元神 = 0 } },
            { HeroType.元始, new HeroData() { Level = 0, 元神 = 0 } },
            { HeroType.盘古, new HeroData() { Level = 0, 元神 = 0 } },
            { HeroType.鸿钧, new HeroData() { Level = 0, 元神 = 0 } },

        };

       public Dictionary<PropType, float> PropListDic = new Dictionary<PropType, float>()
    {
        { PropType.全职业经验值, 0 },
        { PropType.功德, 0 },
        { PropType.头盔锻造石, 0 },
        { PropType.射手经验值, 0 },
        { PropType.戒指锻造石, 0 },
        { PropType.战士经验值, 0 },
        { PropType.护手锻造石, 0 },
        { PropType.招募卷, 0 },
        { PropType.控制经验值, 0 },
        { PropType.法师经验值, 0 },
        { PropType.洗练石, 0 },
        { PropType.灵魂, 0 },
        { PropType.灵石, 0 },
        { PropType.衣服锻造石, 0 },
        { PropType.辅助经验值, 0 },
        { PropType.鞋子锻造石, 0 },
        { PropType.项链锻造石, 0 },
        { PropType.高级招募卷, 0 },
        
        { PropType.火之法则 ,0},
        { PropType.剑之法则 ,0},
        { PropType.冰之法则 ,0},
        { PropType.力之法则 ,0},
        { PropType.原始法则 ,0},
        { PropType.斗之法则 ,0},
        { PropType.日之法则 ,0},
        { PropType.月之法则 ,0},
        { PropType.禁之法则 ,0},
        { PropType.箭之法则 ,0},
        { PropType.诛仙法则 ,0},
        { PropType.造化法则 ,0},
        { PropType.道之法则 ,0},
        { PropType.鸿蒙法则 ,0},
        { PropType.功法经验 ,0},
        { PropType.仙石精华 ,0},
        { PropType.符箓 ,0},
        { PropType.法器粉尘 ,0},
        
        { PropType.矿石 ,0},
        { PropType.玄铁 ,0},
        { PropType.玉髓 ,0},
        
        { PropType.石1, 0 },
        { PropType.石2, 0 },
        { PropType.石3, 0 },
        { PropType.石4, 0 },
        { PropType.石5, 0 },
        { PropType.石6, 0 },
        { PropType.石7, 0 },
        { PropType.石8, 0 },
        { PropType.石9, 0 },
        { PropType.石10, 0 },
        { PropType.石11, 0 },
        { PropType.石12, 0 },
        { PropType.石13, 0 },
        { PropType.石14, 0 },
        { PropType.石15, 0 },
        { PropType.石16, 0 },

        { PropType.铁1, 0 },
        { PropType.铁2, 0 },
        { PropType.铁3, 0 },
        { PropType.铁4, 0 },
        { PropType.铁5, 0 },
        { PropType.铁6, 0 },
        { PropType.铁7, 0 },
        { PropType.铁8, 0 },
        { PropType.铁9, 0 },
        { PropType.铁10, 0 },
        { PropType.铁11, 0 },
        { PropType.铁12, 0 },
        { PropType.铁13, 0 },
        { PropType.铁14, 0 },
        { PropType.铁15, 0 },
        { PropType.铁16, 0 },

        { PropType.羽1, 0 },
        { PropType.羽2, 0 },
        { PropType.羽3, 0 },
        { PropType.羽4, 0 },
        { PropType.羽5, 0 },
        { PropType.羽6, 0 },
        { PropType.羽7, 0 },
        { PropType.羽8, 0 },
        { PropType.羽9, 0 },
        { PropType.羽10, 0 },
        { PropType.羽11, 0 },
        { PropType.羽12, 0 },
        { PropType.羽13, 0 },
        { PropType.羽14, 0 },
        { PropType.羽15, 0 },
        { PropType.羽16, 0 },

        { PropType.砂1, 0 },
        { PropType.砂2, 0 },
        { PropType.砂3, 0 },
        { PropType.砂4, 0 },
        { PropType.砂5, 0 },
        { PropType.砂6, 0 },
        { PropType.砂7, 0 },
        { PropType.砂8, 0 },
        { PropType.砂9, 0 },
        { PropType.砂10, 0 },
        { PropType.砂11, 0 },
        { PropType.砂12, 0 },
        { PropType.砂13, 0 },
        { PropType.砂14, 0 },
        { PropType.砂15, 0 },
        { PropType.砂16, 0 },
        { PropType.轮回石, 0 },
        { PropType.血晶, 0 }, 
        
        { PropType.须弥气运, 0 }, 
        { PropType.娲皇气运, 0 },  
        { PropType.玉虚气运, 0 },
        { PropType.八景气运, 0 },
        { PropType.碧游气运, 0 },

    };
       

        public void CopyFromRuntime(PlayerData runtime)
        {
            法器打造自动分解白 = runtime.法器打造自动分解白;
            法器打造自动分解绿 = runtime.法器打造自动分解绿;
            法器打造自动分解蓝 = runtime.法器打造自动分解蓝;
            法器打造自动分解紫 = runtime.法器打造自动分解紫;
            法器打造自动分解橙 = runtime.法器打造自动分解橙;
            法器打造自动分解粉 = runtime.法器打造自动分解粉;
            法器打造自动分解红 = runtime.法器打造自动分解红;
            法器打造自动分解彩 = runtime.法器打造自动分解彩;

            矿工装备自动分解白 = runtime.矿工装备自动分解白;
            矿工装备自动分解蓝 = runtime.矿工装备自动分解蓝;
            矿工装备自动分解橙 = runtime.矿工装备自动分解橙;
            矿工装备自动分解红 = runtime.矿工装备自动分解红;
            矿工装备自动分解彩 = runtime.矿工装备自动分解彩;
            
            
            供奉招募词条包含所有 = runtime.供奉招募词条包含所有;
            锁体质 = runtime.锁体质;
            当前语言 = runtime.当前语言;
            功德时间倍速Type = runtime.功德时间倍速Type;
            功德时间倍速 = runtime.功德时间倍速;
            供奉招募最低品质 = runtime.供奉招募最低品质;
            供奉招募最低矿 = runtime.供奉招募最低矿;
            供奉招募最低铁 = runtime.供奉招募最低铁;
            供奉招募最低玉 = runtime.供奉招募最低玉;
            供奉招募最低德 = runtime.供奉招募最低德;
            供奉招募最低贤 = runtime.供奉招募最低贤;
            供奉招募最低丹 = runtime.供奉招募最低丹;
            供奉招募最低器 = runtime.供奉招募最低器;
            供奉招募最低兽 = runtime.供奉招募最低兽;
            供奉招募词条List = runtime.供奉招募词条List;
            
            
            灵兽自动分解黄品 = runtime.灵兽自动分解黄品;
            灵兽自动分解玄品 = runtime.灵兽自动分解玄品;
            灵兽自动分解地品 = runtime.灵兽自动分解地品;
            灵兽自动分解天品 = runtime.灵兽自动分解天品;
            灵兽自动分解宇品 = runtime.灵兽自动分解宇品;
            灵兽自动分解宙品 = runtime.灵兽自动分解宙品;
            灵兽自动分解洪品 = runtime.灵兽自动分解洪品;
            灵兽自动分解荒品 = runtime.灵兽自动分解荒品;

            
            自动释放神通 = runtime.自动释放神通;
            是否解锁破限 = runtime.是否解锁破限;
            破限次数 = runtime.破限次数;
            荒品突破次数 = runtime.荒品突破次数;
            是否首次进入领主府 = runtime.是否首次进入领主府;
            是否首次进入储物袋 = runtime.是否首次进入储物袋;
            是否首次进入灵矿场 = runtime.是否首次进入灵矿场;
            是否首次进入游戏 = runtime.是否首次进入游戏;
            是否首次进入英雄界面 = runtime.是否首次进入英雄界面;
            当前宝物方案 = runtime.当前宝物方案;
            宝物兼容 = runtime.宝物兼容;
            宝物方案一名 = runtime.宝物方案一名;
            宝物方案二名 = runtime.宝物方案二名;
            宝物方案三名 = runtime.宝物方案三名;
            宝物方案四名 = runtime.宝物方案四名;

            方案一宝物 = runtime.方案一宝物;
            方案二宝物 = runtime.方案二宝物;
            方案三宝物 = runtime.方案三宝物;
            方案四宝物 = runtime.方案四宝物;
            宝物佩戴格子等级 = runtime.宝物佩戴格子等级;
            自动招募白 = runtime.自动招募白;
            自动招募蓝 = runtime.自动招募蓝;
            自动招募橙 = runtime.自动招募橙;
            自动招募红 = runtime.自动招募红;
            自动招募彩 = runtime.自动招募彩;
            自动解雇白 = runtime.自动解雇白;
            自动解雇蓝 = runtime.自动解雇蓝;
            自动解雇橙 = runtime.自动解雇橙;
            自动解雇红 = runtime.自动解雇红;
            自动解雇彩 = runtime.自动解雇彩;
            自动招募疾行 = runtime.自动招募疾行;
            自动招募多宝 = runtime.自动招募多宝;
            自动招募守脉 = runtime.自动招募守脉;
            自动招募全脉 = runtime.自动招募全脉;
            自动招募秀灵 = runtime.自动招募秀灵;
            
            自动招募挖掘速度 = runtime.自动招募挖掘速度;
            自动招募固定收益 = runtime.自动招募固定收益;
            自动招募成长速度 = runtime.自动招募成长速度;
            自动招募挖宝速度 = runtime.自动招募挖宝速度;
            自动招募矿工词条 = runtime.自动招募矿工词条;
            当前招募矿工列表 = runtime.当前招募矿工列表;


        当前米数=runtime.灵矿场当前米数;
        矿工列表=runtime.矿工列表;
        矿洞矿工人数等级=runtime.矿洞矿工人数等级;
        矿洞矿工阶数等级=runtime.矿洞矿工阶数等级;
        矿洞宝箱品质概率等级=runtime.矿洞宝箱品质概率等级;
        矿洞宝物佩戴上限=runtime.矿洞宝物佩戴上限;
        矿洞矿工招募概率等级=runtime.矿洞矿工招募概率等级;
        灵矿Dic = runtime.灵矿Dic;
        当前宝物 = runtime.当前宝物;
        宝物列表 = runtime.宝物列表;
        矿工装备列表 = runtime.矿工装备列表;
        宝箱Dic = runtime.宝箱Dic;
        
        
            Name = runtime.Name;
            是否作弊 = runtime.是否作弊;
            历史最高境界 = runtime.历史最高境界;
            当前轮回境界 = runtime.当前轮回境界;
            Exp = runtime.Exp;
            PropListDic = runtime.PropListDic;
            HeroDataDic = runtime.HeroDataDic;
            出战英雄List = runtime.出战英雄List;
            编队名List = runtime.编队名List;
            CurrentBianDui = runtime.当前出战编队;
            EquipLevelDic = runtime.EquipLevelDic;
            当前轮回突破Dic = runtime.当前轮回突破Dic;
            装备附加属性Dic = runtime.装备附加属性Dic;
            英雄法则等级Dic = runtime.英雄法则等级Dic;
            道宝LevelDic = runtime.道宝LevelDic;
            道龄S = runtime.道龄S;
            道龄年 = runtime.道龄年;
            最大主线关卡 = runtime.最大主线关卡;
            混沌虚空最大层数 = runtime.混沌虚空最大层数;
            城墙道具等级Dic = runtime.城墙道具等级Dic;
            当前装备城墙道具Dic = runtime.当前装备城墙道具Dic;
            城墙等级 = runtime.城墙等级;
            通天塔英雄派遣Dic = runtime.通天塔英雄派遣Dic;
            通天塔寻宝Dic = runtime.通天塔寻宝Dic;
            世界树英雄派遣Dic = runtime.世界树英雄派遣Dic;
            世界树寻宝Dic = runtime.世界树寻宝Dic;
            不周山英雄派遣Dic = runtime.不周山英雄派遣Dic;
            不周山寻宝Dic = runtime.不周山寻宝Dic;
            血海英雄派遣Dic = runtime.血海英雄派遣Dic;
            血海寻宝Dic = runtime.血海寻宝Dic;
            招募积分 = runtime.招募积分;
            关卡倍速 = runtime.关卡倍速;
            是否招募十次 = runtime.是否招募十次;
            重复挑战 = runtime.重复挑战;
            关卡修炼速度加成 = runtime.关卡修炼速度加成;
            BGM音量 = runtime.BGM音量;
            音效音量 = runtime.音效音量;
            分辨率X = runtime.分辨率.x;
            分辨率Y = runtime.分辨率.y;
            是否窗口 = runtime.是否窗口;
            剩余传道次数 = runtime.剩余传道次数;
            功法数量Dic = runtime.功法数量Dic;
            突破灵物Dic = runtime.突破灵物Dic;
            法器列表 = runtime.法器列表;
            仙石列表 = runtime.仙石列表;
            分解筛选存档Dic = runtime.分解筛选存档Dic;
            赌坊存档 = runtime.赌坊存档;
            藏品仓库Dic = runtime.藏品仓库Dic;
            最大神物关卡 = runtime.最大神物关卡;
            神物获得Dic = runtime.神物获得Dic;
            坊市物品列表 = runtime.坊市物品列表;
            坊市刷新次数 = runtime.坊市刷新次数;
            丹方Dic = runtime.丹方Dic;
            丹药Dic = runtime.丹药Dic;
            丹方解锁Dic = runtime.丹方解锁Dic;
            炼丹等级 = runtime.炼丹等级;
            炼丹经验 = runtime.炼丹经验;
            剩余炼制数量 = runtime.剩余炼制数量;
            当前炼制秒数 = runtime.当前炼制秒数;
            丹药灵药筛选Dic = runtime.丹药灵药筛选Dic;
            灵药Dic = runtime.灵药Dic;
            英雄根基丹药服用Dic = runtime.英雄根基丹药服用Dic;
            造化丹药List = runtime.造化丹药List;
            造化丹药阶段List = runtime.造化丹药阶段List;
            当前轮回造化丹药QualityType =runtime.当前轮回造化丹药QualityType;
            初始跟脚 = runtime.初始跟脚;
            当前体质 =  runtime.当前体质;
            轮回次数 = runtime.轮回次数;
            战斗选择丹药Dic = runtime.战斗选择丹药Dic;
            辅助丹药BuffDic = runtime.辅助丹药BuffDic;
            长生道体年数 = runtime.长生道体年数;
        
            神通配置List = runtime.神通配置List;
            英雄技能树Dic = runtime.英雄技能树Dic;
            主页地图Type = runtime.主页地图Type;
            符文之地最大关卡 = runtime.符文之地最大关卡;
            符文黄品List = runtime.符文黄品List;
            符文玄品List = runtime.符文玄品List;
            符文地品List = runtime.符文地品List;
            符文天品List = runtime.符文天品List;
            符文宇品List = runtime.符文宇品List;
            符文宙品List = runtime.符文宙品List;
            符文洪品List = runtime.符文洪品List;
            符文荒品List = runtime.符文荒品List;
            当前供奉列表 = runtime.当前供奉列表;
            供奉申请列表 = runtime.供奉申请列表;
            供奉保留列表 = runtime.供奉保留列表;
            建筑等级Dic = runtime.建筑等级Dic;
            仙女Dic = runtime.仙女Dic;
            打造List = runtime.打造List;
            是否加入愿望单 =runtime.是否加入愿望单;
            坊市等级 = runtime.坊市等级;
            显示伤害数字 = runtime.显示伤害数字;
            是否自动下一关 = runtime.是否自动下一关;
            是否招募所有 = runtime.是否招募所有;
            是否第一次游戏 = runtime.是否第一次游戏; 
            坊市自动购买丹方配置1 = runtime.坊市自动购买丹方配置1;
            坊市自动购买丹药配置1 = runtime.坊市自动购买丹药配置1;
            坊市自动购买仙石配置 = runtime.坊市自动购买仙石配置;
            坊市自动购买法器配置 = runtime.坊市自动购买法器配置;
            
         

            消耗传道次数 =  runtime.消耗传道次数;
            传道所有 =  runtime.传道所有;
            丹药炼制List = runtime.丹药炼制List;
            
            领主荒无暇提示 = runtime.领主荒无暇提示;
            领主洪无暇提示 = runtime.领主洪无暇提示;
            领主宙无暇提示 = runtime.领主宙无暇提示;
            领主宇无暇提示 = runtime.领主宇无暇提示;
            领主天无暇提示 = runtime.领主天无暇提示;
            领主地无暇提示 = runtime.领主地无暇提示;
            领主玄无暇提示 = runtime.领主玄无暇提示;
            灵兽蛋数量 = runtime.灵兽蛋数量;
            灵兽列表 = runtime.灵兽列表;
            灵兽分解性别所有 = runtime.灵兽分解性别所有;
            灵兽分解性别公 = runtime.灵兽分解性别公;
            灵兽分解性别母 = runtime.灵兽分解性别母;
            灵兽分解元素所有 = runtime.灵兽分解元素所有;
            灵兽分解元素火 = runtime.灵兽分解元素火;
            灵兽分解元素冰 = runtime.灵兽分解元素冰;
            灵兽分解元素电 = runtime.灵兽分解元素电;
            灵兽分解元素物 = runtime.灵兽分解元素物;
            灵兽分解元素暗 = runtime.灵兽分解元素暗;
            灵兽分解阶段所有 = runtime.灵兽分解阶段所有;
            灵兽分解阶段1 = runtime.灵兽分解阶段1;
            灵兽分解阶段2 = runtime.灵兽分解阶段2;
            灵兽分解阶段3 = runtime.灵兽分解阶段3;
            灵兽分解阶段4 = runtime.灵兽分解阶段4;
            灵兽分解阶段5 = runtime.灵兽分解阶段5;
            灵兽分解阶段6 = runtime.灵兽分解阶段6;
            灵兽分解阶段7 = runtime.灵兽分解阶段7;
            灵兽分解阶段8 = runtime.灵兽分解阶段8;
            灵兽分解品级所有 = runtime.灵兽分解品级所有;
            灵兽分解品级1 = runtime.灵兽分解品级1;
            灵兽分解品级2 = runtime.灵兽分解品级2;
            灵兽分解品级3 = runtime.灵兽分解品级3;
            灵兽分解品级4 = runtime.灵兽分解品级4;
            灵兽分解品级5 = runtime.灵兽分解品级5;
            灵兽分解品级6 = runtime.灵兽分解品级6;
            灵兽分解品级7 = runtime.灵兽分解品级7;
            灵兽分解品级8 = runtime.灵兽分解品级8;
            灵兽分解血脉所有 = runtime.灵兽分解血脉所有;
            灵兽分解血脉1 = runtime.灵兽分解血脉1;
            灵兽分解血脉2 = runtime.灵兽分解血脉2;
            灵兽分解血脉3 = runtime.灵兽分解血脉3;
            灵兽分解血脉4 = runtime.灵兽分解血脉4;
            灵兽分解血脉5 = runtime.灵兽分解血脉5;
            灵兽分解血脉6 = runtime.灵兽分解血脉6;
            灵兽分解血脉7 = runtime.灵兽分解血脉7;
            灵兽分解血脉8 = runtime.灵兽分解血脉8;
            孵化池列表 =runtime.孵化池列表;
            灵植土地列表 = runtime.灵植土地列表;
            种子Dic = runtime.种子Dic;
            普通收获Dic = runtime.普通收获Dic;
            变异收获Dic = runtime.变异收获Dic;
            普通服用次数Dic = runtime.普通服用次数Dic ?? 灵植园Config.创建服用次数Dic();
            变异服用次数Dic = runtime.变异服用次数Dic ?? 灵植园Config.创建服用次数Dic();
            肥料数量Dic = runtime.肥料数量Dic;
            青石 = runtime.青石;
            一键种植 = runtime.一键种植;
            一键施肥 = runtime.一键施肥;
            自动种植灵植 = runtime.自动种植灵植;
            自动种植催生肥品质 = runtime.自动种植催生肥品质;
            自动种植增产肥品质 = runtime.自动种植增产肥品质;
            自动种植延时肥品质 = runtime.自动种植延时肥品质;
            自动种植异化肥品质 = runtime.自动种植异化肥品质;

            灵植园等级=runtime.灵植园等级;
            灵植园经验=runtime.灵植园经验;
            大道配置 = runtime.大道配置;
            当前参悟大道Type = runtime.当前参悟大道Type;
            当前前置参悟大道Type = runtime.当前前置参悟大道Type;
            当前任务列表 = runtime.当前任务列表;
            任务完成字典 = runtime.任务完成字典;
            当前招募矿工列表 = runtime.当前招募矿工列表;
            矿工粉尘 = runtime.矿工粉尘;
            装备分解品质筛选 = (bool[])runtime.装备分解品质筛选.Clone();
            装备分解阶数筛选 = (bool[])runtime.装备分解阶数筛选.Clone();
            宝物碎片 = runtime.宝物碎片;
            矿工碎片 = runtime.矿工碎片;
        }

        private void 修复宝物方案数据()
        {
            if (当前宝物 == null) 当前宝物 = new Dictionary<int, 宝物>();
            if (方案一宝物 == null) 方案一宝物 = new Dictionary<int, 宝物>();
            if (方案二宝物 == null) 方案二宝物 = new Dictionary<int, 宝物>();
            if (方案三宝物 == null) 方案三宝物 = new Dictionary<int, 宝物>();
            if (方案四宝物 == null) 方案四宝物 = new Dictionary<int, 宝物>();

            for (int i = 1; i <= 10; i++)
            {
                if (!当前宝物.ContainsKey(i)) 当前宝物[i] = null;
                if (!方案一宝物.ContainsKey(i)) 方案一宝物[i] = null;
                if (!方案二宝物.ContainsKey(i)) 方案二宝物[i] = null;
                if (!方案三宝物.ContainsKey(i)) 方案三宝物[i] = null;
                if (!方案四宝物.ContainsKey(i)) 方案四宝物[i] = null;
            }

            if (当前宝物方案 < 1 || 当前宝物方案 > 4) 当前宝物方案 = 1;

            // 旧存档只有 当前宝物，没有多方案字段；方案一为空时把当前佩戴迁到方案一
            // 不能只看 宝物兼容：中途可能因为卸下/异常存盘把方案一清空，但兼容标记已经是 true
            bool 方案一为空 = true;
            bool 当前有宝物 = false;
            for (int i = 1; i <= 10; i++)
            {
                if (方案一宝物[i] != null) 方案一为空 = false;
                if (当前宝物[i] != null) 当前有宝物 = true;
            }

            if (!宝物兼容 || (方案一为空 && 当前有宝物))
            {
                for (int i = 1; i <= 10; i++)
                {
                    方案一宝物[i] = 当前宝物[i];
                }
                宝物兼容 = true;
            }
        }

        public void ApplyToRuntime(PlayerData runtime)
        {
            修复宝物方案数据();
            runtime.法器打造自动分解白 = 法器打造自动分解白;
            runtime.法器打造自动分解绿 = 法器打造自动分解绿;
            runtime.法器打造自动分解蓝 = 法器打造自动分解蓝;
            runtime.法器打造自动分解紫 = 法器打造自动分解紫;
            runtime.法器打造自动分解橙 = 法器打造自动分解橙;
            runtime.法器打造自动分解粉 = 法器打造自动分解粉;
            runtime.法器打造自动分解红 =法器打造自动分解红;
            runtime.法器打造自动分解彩 = 法器打造自动分解彩;

            runtime.矿工装备自动分解白 = 矿工装备自动分解白;
            runtime.矿工装备自动分解蓝 = 矿工装备自动分解蓝;
            runtime.矿工装备自动分解橙 =矿工装备自动分解橙;
            runtime.矿工装备自动分解红 = 矿工装备自动分解红;
            runtime.矿工装备自动分解彩 = 矿工装备自动分解彩;
            
            runtime.供奉招募词条包含所有 = 供奉招募词条包含所有;
            runtime.锁体质 = 锁体质;
            runtime.当前语言 = 当前语言;
            runtime.功德时间倍速 = 功德时间倍速;
            runtime.功德时间倍速Type = 功德时间倍速Type;
            runtime.供奉招募最低品质 =供奉招募最低品质;
            runtime.供奉招募最低矿 = 供奉招募最低矿;
            runtime.供奉招募最低铁 = 供奉招募最低铁;
            runtime.供奉招募最低玉 = 供奉招募最低玉;
            runtime.供奉招募最低德 = 供奉招募最低德;
            runtime.供奉招募最低贤 = 供奉招募最低贤;
            runtime.供奉招募最低丹 = 供奉招募最低丹;
            runtime.供奉招募最低器 = 供奉招募最低器;
            runtime.供奉招募最低兽 = 供奉招募最低兽;
            runtime.供奉招募词条List = 供奉招募词条List;
            
            runtime.灵兽自动分解黄品 = 灵兽自动分解黄品;
            runtime.灵兽自动分解玄品 = 灵兽自动分解玄品;
            runtime.灵兽自动分解地品 = 灵兽自动分解地品;
            runtime.灵兽自动分解天品 = 灵兽自动分解天品;
            runtime.灵兽自动分解宇品 = 灵兽自动分解宇品;
            runtime.灵兽自动分解宙品 = 灵兽自动分解宙品;
            runtime.灵兽自动分解洪品 = 灵兽自动分解洪品;
            runtime.灵兽自动分解荒品 = 灵兽自动分解荒品;
            
            runtime.自动释放神通 =自动释放神通;
            runtime.是否解锁破限 = 是否解锁破限;
            runtime.破限次数 = 破限次数;
            runtime.荒品突破次数 = 荒品突破次数;
            runtime.矿工碎片 = 矿工碎片;
            runtime.是否首次进入领主府 = 是否首次进入领主府;
            runtime.是否首次进入储物袋 = 是否首次进入储物袋;
            runtime.是否首次进入灵矿场 = 是否首次进入灵矿场;
            runtime.是否首次进入游戏 = 是否首次进入游戏;
            runtime.是否首次进入英雄界面 = 是否首次进入英雄界面;
            runtime.宝物碎片 = 宝物碎片;
            runtime.宝物佩戴格子等级 = 宝物佩戴格子等级;
            runtime.矿工粉尘 = 矿工粉尘;
            runtime.装备分解品质筛选 = (bool[])装备分解品质筛选.Clone();
            runtime.装备分解阶数筛选 = (bool[])装备分解阶数筛选.Clone();
            runtime.自动招募白 = 自动招募白;
            runtime.自动招募蓝 = 自动招募蓝;
            runtime.自动招募橙 = 自动招募橙;
            runtime.自动招募红 = 自动招募红;
            runtime.自动招募彩 = 自动招募彩;
            
            runtime.自动解雇白 = 自动解雇白;
            runtime.自动解雇蓝 = 自动解雇蓝;
            runtime.自动解雇橙 = 自动解雇橙;
            runtime.自动解雇红 = 自动解雇红;
            runtime.自动解雇彩 = 自动解雇彩;
            
            runtime.自动招募疾行 = 自动招募疾行;
            runtime.自动招募多宝 = 自动招募多宝;
            runtime.自动招募守脉 = 自动招募守脉;
            runtime.自动招募全脉 = 自动招募全脉;
            runtime.自动招募秀灵 = 自动招募秀灵;
            
            runtime.自动招募挖掘速度 = 自动招募挖掘速度;
            runtime.自动招募固定收益 = 自动招募固定收益;
            runtime.自动招募成长速度 = 自动招募成长速度;
            runtime.自动招募挖宝速度 = 自动招募挖宝速度;
            runtime.自动招募矿工词条 = 自动招募矿工词条;
            runtime.当前招募矿工列表 = 当前招募矿工列表;
            
            runtime.当前招募矿工列表 = 当前招募矿工列表;
            runtime.灵矿场当前米数=当前米数;
            runtime.矿工列表=矿工列表;
            //历史存档修复：把矿工星级限制在对应阶数的最大星级内
            if (runtime.矿工列表 != null)
            {
                foreach (var 存档矿工 in runtime.矿工列表)
                {
                    if (存档矿工 == null) continue;
                    int 最大星级;
                    if (!灵矿场Config.矿工最大星级.TryGetValue(存档矿工.阶数, out 最大星级)) continue;
                    if (存档矿工.星级 > 最大星级) 存档矿工.星级 = 最大星级;
                    if (存档矿工.星级 < 0) 存档矿工.星级 = 0;
                }
            }
            runtime.矿洞矿工人数等级=矿洞矿工人数等级;
            runtime.矿洞矿工阶数等级=矿洞矿工阶数等级;
            runtime.矿洞宝箱品质概率等级=矿洞宝箱品质概率等级;
            runtime.矿洞宝物佩戴上限=矿洞宝物佩戴上限;
            runtime.矿洞矿工招募概率等级=矿洞矿工招募概率等级;
            runtime.灵矿Dic = 灵矿Dic;
            runtime.当前宝物 = 当前宝物;
            runtime.宝物列表 = 宝物列表;
            runtime.宝物兼容 = 宝物兼容;
            runtime.宝物方案一名 = 宝物方案一名;
            runtime.宝物方案二名 = 宝物方案二名;
            runtime.宝物方案三名 = 宝物方案三名;
            runtime.宝物方案四名 = 宝物方案四名;
            runtime.当前宝物方案 = 当前宝物方案;
            runtime.方案一宝物 = 方案一宝物;
            runtime.方案二宝物 = 方案二宝物;
            runtime.方案三宝物 = 方案三宝物;
            runtime.方案四宝物 = 方案四宝物;
            runtime.矿工装备列表 = 矿工装备列表;
            runtime.宝箱Dic = 宝箱Dic;
            
            
            
            runtime.是否自动下一关 = 是否自动下一关;
            runtime.Name = Name;
            runtime.是否作弊 = 是否作弊;
            runtime.历史最高境界 = 历史最高境界;
            runtime.当前轮回境界 = 当前轮回境界;            
            runtime.Exp = Exp;
            runtime.PropListDic = PropListDic;
            // 读档自愈：旧版本分解符文时按int累加会溢出成负数，这里把负的符箓兜底归零
            if (runtime.PropListDic.TryGetValue(PropType.符箓, out float 符箓数) && 符箓数 < 0)
                runtime.PropListDic[PropType.符箓] = 0;
            runtime.HeroDataDic = HeroDataDic;
            runtime.出战英雄List = 出战英雄List;
            runtime.编队名List = 编队名List;
            runtime.当前出战编队 = CurrentBianDui;
            runtime.EquipLevelDic = EquipLevelDic;
            runtime.当前轮回突破Dic = 当前轮回突破Dic;
            runtime.装备附加属性Dic = 装备附加属性Dic;
            runtime.英雄法则等级Dic = 英雄法则等级Dic;
            runtime.道宝LevelDic = 道宝LevelDic;
            runtime.道龄S = 道龄S;
            runtime.道龄年 = 道龄年;
            runtime.最大主线关卡 = 最大主线关卡;
            runtime.混沌虚空最大层数 = 混沌虚空最大层数;
            runtime.城墙道具等级Dic = 城墙道具等级Dic;
            runtime.当前装备城墙道具Dic = 当前装备城墙道具Dic;
            runtime.城墙等级 = 城墙等级;
            // 读档自愈：城墙等级被异常数据污染成非正数时兜底为1，避免查城墙基础血量Dic越界
            if (runtime.城墙等级 < 1)
                runtime.城墙等级 = 1;
            runtime.通天塔英雄派遣Dic = 通天塔英雄派遣Dic;
            runtime.通天塔寻宝Dic = 通天塔寻宝Dic;
            runtime.世界树英雄派遣Dic = 世界树英雄派遣Dic;
            runtime.世界树寻宝Dic = 世界树寻宝Dic;
            runtime.不周山英雄派遣Dic = 不周山英雄派遣Dic;
            runtime.不周山寻宝Dic = 不周山寻宝Dic;
            runtime.血海英雄派遣Dic = 血海英雄派遣Dic;
            runtime.血海寻宝Dic = 血海寻宝Dic;
            runtime.招募积分 = 招募积分;
            runtime.关卡倍速 = 关卡倍速;
            runtime.是否招募十次 = 是否招募十次;
            runtime.重复挑战 = 重复挑战;
            runtime.关卡修炼速度加成 = 关卡修炼速度加成;
            runtime.BGM音量 = BGM音量;
            runtime.音效音量 = 音效音量;
            runtime.分辨率 = new Vector2(分辨率X, 分辨率Y);
            runtime.是否窗口 = 是否窗口;
            runtime.剩余传道次数 = 剩余传道次数;
            runtime.功法数量Dic = 功法数量Dic;
            runtime.突破灵物Dic = 突破灵物Dic;
            runtime.法器列表 = 法器列表;
            runtime.仙石列表 = 仙石列表;
            runtime.分解筛选存档Dic = 分解筛选存档Dic;
            runtime.赌坊存档 = 赌坊存档 ?? new 赌坊存档();
            runtime.藏品仓库Dic = 藏品仓库Dic ?? new Dictionary<藏品Type, int>();
            runtime.最大神物关卡 = 最大神物关卡;
            runtime.神物获得Dic = 神物获得Dic;
            runtime.坊市物品列表 = 坊市物品列表;
            runtime.坊市刷新次数 = 坊市刷新次数;
            runtime.丹方Dic = 丹方Dic;
            runtime.丹药Dic = 丹药Dic;
            runtime.丹方解锁Dic = 丹方解锁Dic;
            runtime.炼丹等级 = 炼丹等级;
            runtime.炼丹经验 = 炼丹经验;
            runtime.剩余炼制数量 = 剩余炼制数量;
            runtime.当前炼制秒数 = 当前炼制秒数;
            runtime.丹药灵药筛选Dic = 丹药灵药筛选Dic;
            runtime.灵药Dic = 灵药Dic;
            runtime.英雄根基丹药服用Dic = 英雄根基丹药服用Dic;
            runtime.造化丹药List = 造化丹药List;
            runtime.造化丹药阶段List = 造化丹药阶段List ?? new List<int>();
            runtime.当前轮回造化丹药QualityType = 当前轮回造化丹药QualityType;
            runtime.初始跟脚 = 初始跟脚;
            runtime.当前体质 = 当前体质;
            runtime.轮回次数 = 轮回次数;
            runtime.战斗选择丹药Dic = 战斗选择丹药Dic;
            runtime.辅助丹药BuffDic = 辅助丹药BuffDic;
            runtime.长生道体年数 = 长生道体年数;
         
            runtime.灵植土地列表 = 灵植土地列表;
            // 保序去重：清理旧版本因 Newtonsoft Auto 追加 bug 已存进存档的重复英雄（如多个丹童）
            var 去重神通List = new List<HeroType>();
            var 已存在神通 = new HashSet<HeroType>();
            if (神通配置List != null)
            {
                foreach (var hero in 神通配置List)
                {
                    if (已存在神通.Add(hero))
                        去重神通List.Add(hero);
                }
            }
            runtime.神通配置List = 去重神通List;
            runtime.英雄技能树Dic = 英雄技能树Dic;
            runtime.主页地图Type = 主页地图Type;
            runtime.符文之地最大关卡 = 符文之地最大关卡;
            runtime.符文黄品List = 符文黄品List;
            runtime.符文玄品List = 符文玄品List;
            runtime.符文地品List = 符文地品List;
            runtime.符文天品List = 符文天品List;
            runtime.符文宇品List = 符文宇品List;
            runtime.符文宙品List = 符文宙品List;
            runtime.符文洪品List = 符文洪品List;
            runtime.符文荒品List = 符文荒品List;
            // 过滤存档中可能残留的 null 供奉，避免下游渲染/属性统计空引用
            runtime.当前供奉列表 = 过滤null供奉(当前供奉列表);
            runtime.供奉申请列表 = 过滤null供奉(供奉申请列表);
            runtime.供奉保留列表 = 过滤null供奉(供奉保留列表);
            runtime.建筑等级Dic = 建筑等级Dic;
            if (runtime.建筑等级Dic[建筑Type.坊市] >= 8)
            {
                runtime.建筑等级Dic[建筑Type.坊市] = 8;
            }
            if (runtime.建筑等级Dic[建筑Type.炼器室] >= 32)
            {
                runtime.建筑等级Dic[建筑Type.炼器室] = 32;
            }
            runtime.仙女Dic = 仙女Dic ?? 阴阳殿Config.创建默认仙女Dic();
            runtime.打造List = 打造List;
            runtime.是否加入愿望单 = 是否加入愿望单;
            runtime.坊市等级 = 坊市等级;
            runtime.显示伤害数字 = 显示伤害数字;
            runtime.是否招募所有 = 是否招募所有;
            runtime.是否第一次游戏 = 是否第一次游戏;
            runtime.坊市自动购买丹方配置1 = 坊市自动购买丹方配置1;
            runtime.坊市自动购买丹药配置1 = 坊市自动购买丹药配置1;
            runtime.坊市自动购买仙石配置 = 坊市自动购买仙石配置;
            runtime.坊市自动购买法器配置 = 坊市自动购买法器配置;
        
            runtime.消耗传道次数 = 消耗传道次数;
            runtime.传道所有 =  传道所有;
            runtime.丹药炼制List = 丹药炼制List;
            
            runtime.领主荒无暇提示 = 领主荒无暇提示;
            runtime.领主洪无暇提示 = 领主洪无暇提示;
            runtime.领主宙无暇提示 = 领主宙无暇提示;
            runtime.领主宇无暇提示 = 领主宇无暇提示;
            runtime.领主天无暇提示 = 领主天无暇提示;
            runtime.领主地无暇提示 = 领主地无暇提示;
            runtime.领主玄无暇提示 = 领主玄无暇提示;
            runtime.灵兽蛋数量 = 灵兽蛋数量;
            runtime.灵兽列表 = 灵兽列表;
            runtime.灵兽分解性别所有 = 灵兽分解性别所有;
            runtime.灵兽分解性别公 = 灵兽分解性别公;
            runtime.灵兽分解性别母 = 灵兽分解性别母;
            runtime.灵兽分解元素所有 = 灵兽分解元素所有;
            runtime.灵兽分解元素火 = 灵兽分解元素火;
            runtime.灵兽分解元素冰 = 灵兽分解元素冰;
            runtime.灵兽分解元素电 = 灵兽分解元素电;
            runtime.灵兽分解元素物 = 灵兽分解元素物;
            runtime.灵兽分解元素暗 = 灵兽分解元素暗;
            runtime.灵兽分解阶段所有 = 灵兽分解阶段所有;
            runtime.灵兽分解阶段1 = 灵兽分解阶段1;
            runtime.灵兽分解阶段2 = 灵兽分解阶段2;
            runtime.灵兽分解阶段3 = 灵兽分解阶段3;
            runtime.灵兽分解阶段4 = 灵兽分解阶段4;
            runtime.灵兽分解阶段5 = 灵兽分解阶段5;
            runtime.灵兽分解阶段6 = 灵兽分解阶段6;
            runtime.灵兽分解阶段7 = 灵兽分解阶段7;
            runtime.灵兽分解阶段8 = 灵兽分解阶段8;
            runtime.灵兽分解品级所有 = 灵兽分解品级所有;
            runtime.灵兽分解品级1 = 灵兽分解品级1;
            runtime.灵兽分解品级2 = 灵兽分解品级2;
            runtime.灵兽分解品级3 = 灵兽分解品级3;
            runtime.灵兽分解品级4 = 灵兽分解品级4;
            runtime.灵兽分解品级5 = 灵兽分解品级5;
            runtime.灵兽分解品级6 = 灵兽分解品级6;
            runtime.灵兽分解品级7 = 灵兽分解品级7;
            runtime.灵兽分解品级8 = 灵兽分解品级8;
            runtime.灵兽分解血脉所有 = 灵兽分解血脉所有;
            runtime.灵兽分解血脉1 = 灵兽分解血脉1;
            runtime.灵兽分解血脉2 = 灵兽分解血脉2;
            runtime.灵兽分解血脉3 = 灵兽分解血脉3;
            runtime.灵兽分解血脉4 = 灵兽分解血脉4;
            runtime.灵兽分解血脉5 = 灵兽分解血脉5;
            runtime.灵兽分解血脉6 = 灵兽分解血脉6;
            runtime.灵兽分解血脉7 = 灵兽分解血脉7;
            runtime.灵兽分解血脉8 = 灵兽分解血脉8;
            runtime.孵化池列表 = 孵化池列表;
            runtime.种子Dic = 种子Dic;
            runtime.普通收获Dic = 普通收获Dic;
            runtime.变异收获Dic = 变异收获Dic;
            runtime.普通服用次数Dic = 普通服用次数Dic ?? 灵植园Config.创建服用次数Dic();
            runtime.变异服用次数Dic = 变异服用次数Dic ?? 灵植园Config.创建服用次数Dic();
            runtime.肥料数量Dic = 肥料数量Dic;
            runtime.青石 = 青石;
            runtime.一键种植 = 一键种植;
            runtime.一键施肥 = 一键施肥;
            runtime.自动种植灵植 = 自动种植灵植;
            runtime.自动种植催生肥品质 = 自动种植催生肥品质;
            runtime.自动种植增产肥品质 = 自动种植增产肥品质;
            runtime.自动种植延时肥品质 = 自动种植延时肥品质;
            runtime.自动种植异化肥品质 = 自动种植异化肥品质;
            runtime.灵植园等级=灵植园等级;
            runtime.灵植园经验=灵植园经验;
            runtime.大道配置 = 大道配置;
            runtime.当前参悟大道Type = 当前参悟大道Type;
            runtime.当前前置参悟大道Type = 当前前置参悟大道Type;
            runtime.当前任务列表 = 当前任务列表;
            runtime.任务完成字典 = 任务完成字典;
            // 读档自愈：清理解析不出丹药类型的脏 key（旧版坊市丹方自动购买 bug 用丹药Type=None
            // 写入的 "None_黄品" 等），防止分解弹窗遍历时查 丹药类型Dic[None] 抛 KeyNotFoundException
            foreach (var key in 丹药Dic.Keys.Where(k => runtime.Get丹药Type(k) == 丹药Type.None).ToList())
            {
                丹药Dic.Remove(key);
            }
            foreach (var key in 丹方Dic.Keys.Where(k => runtime.Get丹药Type(k) == 丹药Type.None).ToList())
            {
                丹方Dic.Remove(key);
            }
            foreach (var key in 丹方解锁Dic.Keys.Where(k => runtime.Get丹药Type(k) == 丹药Type.None).ToList())
            {
                丹方解锁Dic.Remove(key);
            }

            // 读档迁移：旧版丹药库存 key 为「类型_品质」两段格式，数量统一并入 1 阶
            //（新格式为「类型_品质_N阶」三段，坊市与炼丹产出的丹药默认就是 1 阶）
            foreach (var key in 丹药Dic.Keys.Where(k => k.Split('_').Length == 2).ToList())
            {
                int 数量 = 丹药Dic[key];
                丹药Dic.Remove(key);
                string 新key = key + "_1阶";
                丹药Dic[新key] = (丹药Dic.TryGetValue(新key, out int 已有) ? 已有 : 0) + 数量;
            }

            // 读档自愈：补齐新版新增的阶段 key（旧档只有 1 阶，2~9 阶缺省补 0）
            foreach (var kv in PlayerData.生成丹药Dic())
            {
                if (!丹药Dic.ContainsKey(kv.Key))
                {
                    丹药Dic.Add(kv.Key, 0);
                }
            }

            // 读档迁移：辅助丹药Buff 旧 key 为「类型_品质」两段格式，层数并入 1 阶
            foreach (var key in 辅助丹药BuffDic.Keys.Where(k => k.Split('_').Length == 2).ToList())
            {
                int 层数 = 辅助丹药BuffDic[key];
                辅助丹药BuffDic.Remove(key);
                string 新key = key + "_1阶";
                辅助丹药BuffDic[新key] = (辅助丹药BuffDic.TryGetValue(新key, out int 已有) ? 已有 : 0) + 层数;
            }

            // 读档迁移：英雄根基丹药服用 旧 key 为「英雄_类型_品质」三段格式，次数并入 1 阶
            foreach (var key in 英雄根基丹药服用Dic.Keys.Where(k => k.Split('_').Length == 3).ToList())
            {
                int 次数 = 英雄根基丹药服用Dic[key];
                英雄根基丹药服用Dic.Remove(key);
                string 新key = key + "_1阶";
                英雄根基丹药服用Dic[新key] = (英雄根基丹药服用Dic.TryGetValue(新key, out int 已有) ? 已有 : 0) + 次数;
            }

            // 读档迁移：旧档造化丹药只有品质没有阶段记录，按 1 阶补齐
            if (造化丹药阶段List == null) 造化丹药阶段List = new List<int>();
            while (造化丹药阶段List.Count < 造化丹药List.Count)
            {
                造化丹药阶段List.Add(1);
            }

            // 读档自愈：功法数量钳制不为负。旧版装备弹窗无库存检查，
            // 重复装备会把数量扣成负数，而背包只显示 >0 的功法——
            // 负数会让玩家"重新抽到同一本也看不见"（-1+1=0 仍不显示）
            foreach (var key in 功法数量Dic.Keys.Where(k => 功法数量Dic[k] < 0).ToList())
            {
                功法数量Dic[key] = 0;
            }

            // 读档自愈：丹药数量钳制不为负。旧版服用弹窗数量滑条沿用上一次的服用数量，
            // 背包剩 1 颗时会按旧数量扣成负数（吃 1 颗橙色按 60 颗扣成 -59）
            foreach (var key in 丹药Dic.Keys.Where(k => 丹药Dic[k] < 0).ToList())
            {
                丹药Dic[key] = 0;
            }

            // 读档自愈：好感度经验钳制不为负。旧版用 int 存储且由 float 强转，
            // 后期单级需求超过 int 上限后溢出成负数，需把已污染的存档修回来
            if (仙女Dic != null)
            {
                foreach (var 仙女 in 仙女Dic.Values)
                {
                    if (仙女 != null && 仙女.好感度经验 < 0) 仙女.好感度经验 = 0;
                }
            }

            // 读档自愈：根据仙女殿等级同步仙女解锁状态，解锁后默认好感度等级为1
            阴阳殿Config.同步仙女解锁();
        }

        private static List<供奉> 过滤null供奉(List<供奉> list)
        {
            var 结果 = new List<供奉>();
            if (list == null) return 结果;
            foreach (var item in list)
            {
                if (item != null) 结果.Add(item);
            }
            return 结果;
        }
    }
}
 
