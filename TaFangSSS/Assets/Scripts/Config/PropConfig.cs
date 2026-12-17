﻿using System.Collections.Generic;
using UnityEngine;

namespace Config
{
    public enum 道具信息Type
    {
        None,
        功德,
        灵魂,
        灵石,
        头盔锻造石,
        护手锻造石,
        鞋子锻造石,
        项链锻造石,
        戒指锻造石,
        衣服锻造石,
        
        射手经验值,
        战士经验值,
        控制经验值,
        法师经验值,
        辅助经验值,
        
        招募卷,
        高级招募卷,
        
        洗练石,
        
        
        
        
        道宝紫,
        道宝橙,
        道宝粉,
        道宝红,
        道宝彩,
        
        法则橙,
        法则粉,
        法则红,
        法则彩,
        
        城墙紫,
        城墙橙,
        城墙粉,
        城墙红,
        城墙彩,
        
        灵药白,
        灵药绿,
        灵药蓝,
        灵药紫,
        灵药橙,
        灵药粉,
        灵药红,
        灵药彩,
        
        火之法则,
        斗之法则,
        冰之法则,
        禁之法则,
        剑之法则,
        日之法则,
        月之法则,
        箭之法则,
        造化法则,
        原始法则,
        诛仙法则,
        道之法则,
        鸿蒙法则,
        力之法则,
        功法经验,
        法器粉尘,
        仙石精华,
        符箓,
        
        矿石,
        玄铁,
        玉髓,
        
        石1, 石2, 石3, 石4, 石5, 石6, 石7, 石8, 石9, 石10, 石11, 石12, 石13, 石14, 石15, 石16,
        铁1, 铁2, 铁3, 铁4, 铁5, 铁6, 铁7, 铁8, 铁9, 铁10, 铁11, 铁12, 铁13, 铁14, 铁15, 铁16,
        羽1, 羽2, 羽3, 羽4, 羽5, 羽6, 羽7, 羽8, 羽9, 羽10, 羽11, 羽12, 羽13, 羽14, 羽15, 羽16,
        砂1, 砂2, 砂3, 砂4, 砂5, 砂6, 砂7, 砂8, 砂9, 砂10, 砂11, 砂12, 砂13, 砂14, 砂15, 砂16,
        
        轮回石,
        血晶,
        
        须弥气运,
        娲皇气运,
        八景气运,
        玉虚气运,
        碧游气运,
        
        锻造石,
        职业经验,
        
        法器1,法器2,法器3,法器4,法器5,法器6,法器7,法器8,法器9,法器10,法器11,法器12,法器13,法器14,法器15,法器16,
        仙石1,仙石2,仙石3,仙石4,仙石5,仙石6,仙石7,仙石8,仙石9,仙石10,仙石11,仙石12,仙石13,仙石14,仙石15,仙石16,
        
        法器精华,
        矿工精华,
        矿工精魄,
    }
    public enum PropType
    {
        None,
        全职业经验值,
        功德,
        头盔锻造石,
        射手经验值,
        戒指锻造石,
        战士经验值,
        护手锻造石,
        招募卷,
        控制经验值,
        法师经验值,
        洗练石,
        灵魂,
        灵石,
        衣服锻造石,
        辅助经验值,
        鞋子锻造石,
        项链锻造石,
        高级招募卷,

        //元神
        丹童元神,
        土地元神,
        河伯元神,
        瑶池仙女元神,
        
        石敢当元神,
        玄女元神,
        龟丞相元神,
        太白金星元神,
        
        多闻天王元神,
        广目天王元神,
        雷震子元神,
        月老元神,
        
        嫦娥元神,
        杨戬元神,
        妲己元神,
        牛魔王元神,
        
        哪吒元神,
        孙悟空元神,
        碧霄元神,
        琼霄元神,
        
        羲和元神,
        常羲元神,
        后羿元神,
        云霄元神,
        
        女娲元神,
        老子元神,
        通天元神,
        元始元神,
        
        盘古元神,
        鸿钧元神,
        
        
        //法则
        火之法则,
        斗之法则,
        冰之法则,
        禁之法则,
        剑之法则,
        日之法则,
        月之法则,
        箭之法则,
        造化法则,
        原始法则,
        诛仙法则,
        道之法则,
        鸿蒙法则,
        力之法则,
        功法经验,
        
        法器粉尘,
        仙石精华,
        符箓,
        
        矿石,
        玄铁,
        玉髓,
        
        石1, 石2, 石3, 石4, 石5, 石6, 石7, 石8, 石9, 石10, 石11, 石12, 石13, 石14, 石15, 石16,
        铁1, 铁2, 铁3, 铁4, 铁5, 铁6, 铁7, 铁8, 铁9, 铁10, 铁11, 铁12, 铁13, 铁14, 铁15, 铁16,
        羽1, 羽2, 羽3, 羽4, 羽5, 羽6, 羽7, 羽8, 羽9, 羽10, 羽11, 羽12, 羽13, 羽14, 羽15, 羽16,
        砂1, 砂2, 砂3, 砂4, 砂5, 砂6, 砂7, 砂8, 砂9, 砂10, 砂11, 砂12, 砂13, 砂14, 砂15, 砂16,
        
        轮回石,
        血晶,
        
        须弥气运,
        娲皇气运,
        八景气运,
        玉虚气运,
        碧游气运,
        
        锻造石,
        职业经验,
        
        法器1,法器2,法器3,法器4,法器5,法器6,法器7,法器8,法器9,法器10,法器11,法器12,法器13,法器14,法器15,法器16,
        仙石1,仙石2,仙石3,仙石4,仙石5,仙石6,仙石7,仙石8,仙石9,仙石10,仙石11,仙石12,仙石13,仙石14,仙石15,仙石16,
        
        法器精华,
        矿工精华,
        矿工精魄,
    }

    public enum QualityType
    {
        None,
        黄品,
        玄品,
        地品,
        天品,
        宇品,
        宙品,
        洪品,
        荒品,
    }
    
    public class PropConfig : MonoBehaviour
    {
        public static 法器材料Type GetProp法器材料Type(PropType Type)
        {
            string name = Type.ToString();
            if (name.StartsWith("石")) return 法器材料Type.石;
            if (name.StartsWith("铁")) return 法器材料Type.铁;
            if (name.StartsWith("羽")) return 法器材料Type.羽;
            if (name.StartsWith("砂")) return 法器材料Type.砂;
            return 法器材料Type.None;
        }
        public static bool Prop是否为法器材料(PropType propType)
        {
            // 法器材料命名固定为"前缀+阶数"（如 石16、铁3、羽7、砂12），
            // 必须整串校验，否则"石敢当元神"这类以"石"开头的人物道具会被误判为材料
            string name = propType.ToString();
            if (name.Length < 2) return false;
            char 前缀 = name[0];
            if (前缀 != '石' && 前缀 != '铁' && 前缀 != '羽' && 前缀 != '砂') return false;
            for (int i = 1; i < name.Length; i++)
            {
                if (!char.IsDigit(name[i])) return false;
            }
            return true;
        }

        /// <summary>
        /// 从PropType名字解析阶数（如"石16" → 16）
        /// </summary>
        public static int GetProp阶数(PropType propType)
        {
            string name = propType.ToString();
            for (int i = name.Length - 1; i >= 0; i--)
            {
                if (char.IsDigit(name[i])) continue;
                if (i == name.Length - 1) return 0;
                return int.Parse(name.Substring(i + 1));
            }
            return 0;
        }

        /// <summary>
        /// 从道具信息Type名字解析阶数
        /// </summary>
        public static int Get道具信息阶数(道具信息Type type)
        {
            string name = type.ToString();
            for (int i = name.Length - 1; i >= 0; i--)
            {
                if (char.IsDigit(name[i])) continue;
                if (i == name.Length - 1) return 0;
                return int.Parse(name.Substring(i + 1));
            }
            return 0;
        }
        public static Sprite Get道具信息Sprite(道具信息Type Type)
{
    switch (Type)
    {
        case 道具信息Type.功德:
            return ResourcesConfig.功德;
        case 道具信息Type.头盔锻造石:
            return ResourcesConfig.头盔锻造石;
        case 道具信息Type.射手经验值:
            return ResourcesConfig.射手经验值;
        case 道具信息Type.戒指锻造石:
            return ResourcesConfig.戒指锻造石;
        case 道具信息Type.战士经验值:
            return ResourcesConfig.战士经验值;
        case 道具信息Type.护手锻造石:
            return ResourcesConfig.护手锻造石;
        case 道具信息Type.招募卷:
            return ResourcesConfig.招募卷;
        case 道具信息Type.控制经验值:
            return ResourcesConfig.控制经验值;
        case 道具信息Type.法师经验值:
            return ResourcesConfig.法师经验值;
        case 道具信息Type.洗练石:
            return ResourcesConfig.洗练石;
        case 道具信息Type.灵魂:
            return ResourcesConfig.灵魂;
        case 道具信息Type.灵石:
            return ResourcesConfig.灵石;
        case 道具信息Type.衣服锻造石:
            return ResourcesConfig.衣服锻造石;
        case 道具信息Type.辅助经验值:
            return ResourcesConfig.辅助经验值;
        case 道具信息Type.鞋子锻造石:
            return ResourcesConfig.鞋子锻造石;
        case 道具信息Type.项链锻造石:
            return ResourcesConfig.项链锻造石;
        case 道具信息Type.高级招募卷:
            return ResourcesConfig.高级招募卷;
        case 道具信息Type.功法经验:
            return ResourcesConfig.功法经验;
        case 道具信息Type.仙石精华:
            return ResourcesConfig.仙石精华;
        case 道具信息Type.符箓:
            return ResourcesConfig.符箓;
        case 道具信息Type.法器粉尘:
            return ResourcesConfig.法器粉尘;
        case 道具信息Type.矿石:
            return ResourcesConfig.矿石;
        case 道具信息Type.玄铁:
            return ResourcesConfig.玄铁;
        case 道具信息Type.玉髓:
            return ResourcesConfig.玉髓;
        case 道具信息Type.石1:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.石, 1);
        case 道具信息Type.石2:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.石, 2);
        case 道具信息Type.石3:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.石, 3);
        case 道具信息Type.石4:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.石, 4);
        case 道具信息Type.石5:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.石, 5);
        case 道具信息Type.石6:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.石, 6);
        case 道具信息Type.石7:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.石, 7);
        case 道具信息Type.石8:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.石, 8);
        case 道具信息Type.石9:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.石, 9);
        case 道具信息Type.石10:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.石, 10);
        case 道具信息Type.石11:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.石, 11);
        case 道具信息Type.石12:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.石, 12);
        case 道具信息Type.石13:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.石, 13);
        case 道具信息Type.石14:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.石, 14);
        case 道具信息Type.石15:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.石, 15);
        case 道具信息Type.石16:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.石, 16);

        case 道具信息Type.铁1:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.铁, 1);
        case 道具信息Type.铁2:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.铁, 2);
        case 道具信息Type.铁3:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.铁, 3);
        case 道具信息Type.铁4:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.铁, 4);
        case 道具信息Type.铁5:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.铁, 5);
        case 道具信息Type.铁6:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.铁, 6);
        case 道具信息Type.铁7:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.铁, 7);
        case 道具信息Type.铁8:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.铁, 8);
        case 道具信息Type.铁9:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.铁, 9);
        case 道具信息Type.铁10:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.铁, 10);
        case 道具信息Type.铁11:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.铁, 11);
        case 道具信息Type.铁12:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.铁, 12);
        case 道具信息Type.铁13:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.铁, 13);
        case 道具信息Type.铁14:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.铁, 14);
        case 道具信息Type.铁15:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.铁, 15);
        case 道具信息Type.铁16:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.铁, 16);

        case 道具信息Type.羽1:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.羽, 1);
        case 道具信息Type.羽2:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.羽, 2);
        case 道具信息Type.羽3:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.羽, 3);
        case 道具信息Type.羽4:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.羽, 4);
        case 道具信息Type.羽5:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.羽, 5);
        case 道具信息Type.羽6:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.羽, 6);
        case 道具信息Type.羽7:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.羽, 7);
        case 道具信息Type.羽8:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.羽, 8);
        case 道具信息Type.羽9:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.羽, 9);
        case 道具信息Type.羽10:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.羽, 10);
        case 道具信息Type.羽11:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.羽, 11);
        case 道具信息Type.羽12:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.羽, 12);
        case 道具信息Type.羽13:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.羽, 13);
        case 道具信息Type.羽14:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.羽, 14);
        case 道具信息Type.羽15:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.羽, 15);
        case 道具信息Type.羽16:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.羽, 16);

        case 道具信息Type.砂1:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.砂, 1);
        case 道具信息Type.砂2:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.砂, 2);
        case 道具信息Type.砂3:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.砂, 3);
        case 道具信息Type.砂4:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.砂, 4);
        case 道具信息Type.砂5:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.砂, 5);
        case 道具信息Type.砂6:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.砂, 6);
        case 道具信息Type.砂7:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.砂, 7);
        case 道具信息Type.砂8:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.砂, 8);
        case 道具信息Type.砂9:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.砂, 9);
        case 道具信息Type.砂10:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.砂, 10);
        case 道具信息Type.砂11:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.砂, 11);
        case 道具信息Type.砂12:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.砂, 12);
        case 道具信息Type.砂13:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.砂, 13);
        case 道具信息Type.砂14:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.砂, 14);
        case 道具信息Type.砂15:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.砂, 15);
        case 道具信息Type.砂16:
            return ResourcesConfig.Get法器材料Sprite(法器材料Type.砂, 16);

        case 道具信息Type.轮回石:
            return ResourcesConfig.轮回石;
        case 道具信息Type.血晶:
            return ResourcesConfig.血晶;
        case 道具信息Type.须弥气运:
            return ResourcesConfig.须弥气运;
        case 道具信息Type.娲皇气运:
            return ResourcesConfig.娲皇气运;
        case 道具信息Type.玉虚气运:
            return ResourcesConfig.玉虚气运;
        case 道具信息Type.八景气运:
            return ResourcesConfig.八景气运;
        case 道具信息Type.碧游气运:
            return ResourcesConfig.碧游气运;
        case 道具信息Type.锻造石:
            return ResourcesConfig.锻造石;
        case 道具信息Type.职业经验:
            return ResourcesConfig.职业经验;
        case 道具信息Type.法器精华:
            return ResourcesConfig.法器精华;
        case 道具信息Type.矿工精华:
            return ResourcesConfig.矿工精华;
        case 道具信息Type.矿工精魄:
            return ResourcesConfig.矿工精魄;
        case 道具信息Type.法器1:
            return ResourcesConfig.Get通用法器材料(1);
        case 道具信息Type.法器2:
            return ResourcesConfig.Get通用法器材料(2);
        case 道具信息Type.法器3:
            return ResourcesConfig.Get通用法器材料(3);
        case 道具信息Type.法器4:
            return ResourcesConfig.Get通用法器材料(4);
        case 道具信息Type.法器5:
            return ResourcesConfig.Get通用法器材料(5);
        case 道具信息Type.法器6:
            return ResourcesConfig.Get通用法器材料(6);
        case 道具信息Type.法器7:
            return ResourcesConfig.Get通用法器材料(7);
        case 道具信息Type.法器8:
            return ResourcesConfig.Get通用法器材料(8);
        case 道具信息Type.法器9:
            return ResourcesConfig.Get通用法器材料(9);
        case 道具信息Type.法器10:
            return ResourcesConfig.Get通用法器材料(10);
        case 道具信息Type.法器11:
            return ResourcesConfig.Get通用法器材料(11);
        case 道具信息Type.法器12:
            return ResourcesConfig.Get通用法器材料(12);
        case 道具信息Type.法器13:
            return ResourcesConfig.Get通用法器材料(13);
        case 道具信息Type.法器14:
            return ResourcesConfig.Get通用法器材料(14);
        case 道具信息Type.法器15:
            return ResourcesConfig.Get通用法器材料(15);
        case 道具信息Type.法器16:
            return ResourcesConfig.Get通用法器材料(16);
        case 道具信息Type.仙石1:
            return ResourcesConfig.Get通用仙石(1);
        case 道具信息Type.仙石2:
            return ResourcesConfig.Get通用仙石(2);
        case 道具信息Type.仙石3:
            return ResourcesConfig.Get通用仙石(3);
        case 道具信息Type.仙石4:
            return ResourcesConfig.Get通用仙石(4);
        case 道具信息Type.仙石5:
            return ResourcesConfig.Get通用仙石(5);
        case 道具信息Type.仙石6:
            return ResourcesConfig.Get通用仙石(6);
        case 道具信息Type.仙石7:
            return ResourcesConfig.Get通用仙石(7);
        case 道具信息Type.仙石8:
            return ResourcesConfig.Get通用仙石(8);
        case 道具信息Type.仙石9:
            return ResourcesConfig.Get通用仙石(9);
        case 道具信息Type.仙石10:
            return ResourcesConfig.Get通用仙石(10);
        case 道具信息Type.仙石11:
            return ResourcesConfig.Get通用仙石(11);
        case 道具信息Type.仙石12:
            return ResourcesConfig.Get通用仙石(12);
        case 道具信息Type.仙石13:
            return ResourcesConfig.Get通用仙石(13);
        case 道具信息Type.仙石14:
            return ResourcesConfig.Get通用仙石(14);
        case 道具信息Type.仙石15:
            return ResourcesConfig.Get通用仙石(15);
        case 道具信息Type.仙石16:
            return ResourcesConfig.Get通用仙石(16);
        case 道具信息Type.道宝紫:
        case 道具信息Type.道宝橙:
        case 道具信息Type.道宝粉:
        case 道具信息Type.道宝红:
        case 道具信息Type.道宝彩:
        case 道具信息Type.灵药白:
        case 道具信息Type.灵药绿:
        case 道具信息Type.灵药蓝:
        case 道具信息Type.灵药紫:
        case 道具信息Type.灵药橙:
        case 道具信息Type.灵药粉:
        case 道具信息Type.灵药红:
        case 道具信息Type.灵药彩:
        case 道具信息Type.法则橙:
        case 道具信息Type.法则粉:
        case 道具信息Type.法则红:
        case 道具信息Type.法则彩:
        case 道具信息Type.城墙紫:
        case 道具信息Type.城墙橙:
        case 道具信息Type.城墙粉:
        case 道具信息Type.城墙红:
        case 道具信息Type.城墙彩:
            return ResourcesConfig.问号;
        default:
            return ResourcesConfig.问号;
    }
}
        public static Dictionary<道具信息Type, QualityType> 道具信息品质Dic = new Dictionary<道具信息Type, QualityType>()
        {
            { 道具信息Type.功法经验, QualityType.地品 },
            { 道具信息Type.法器粉尘, QualityType.地品 },
            { 道具信息Type.仙石精华, QualityType.地品 },
            { 道具信息Type.符箓, QualityType.地品 },
            { 道具信息Type.矿石, QualityType.地品 },
            { 道具信息Type.玄铁, QualityType.地品 },
            { 道具信息Type.玉髓, QualityType.地品 },
            // 法器材料不再按品质分，而是按阶数分，品质Dic中不再包含材料项
            // 道具信息Type.石1~石16、铁1~铁16、羽1~羽16、砂1~砂16 均不在此字典中
            { 道具信息Type.轮回石, QualityType.地品 },
            { 道具信息Type.须弥气运, QualityType.地品 },
            { 道具信息Type.娲皇气运, QualityType.宇品 },
            { 道具信息Type.玉虚气运, QualityType.宇品 },
            { 道具信息Type.八景气运, QualityType.宇品 },
            { 道具信息Type.碧游气运, QualityType.宇品 },
            { 道具信息Type.锻造石, QualityType.地品 },
            { 道具信息Type.职业经验, QualityType.地品 },
            { 道具信息Type.血晶, QualityType.宇品 },
            { 道具信息Type.功德, QualityType.宇品 },
            { 道具信息Type.头盔锻造石, QualityType.地品 },
            { 道具信息Type.射手经验值, QualityType.地品 },
            { 道具信息Type.戒指锻造石, QualityType.地品 },
            { 道具信息Type.战士经验值, QualityType.地品 },
            { 道具信息Type.护手锻造石, QualityType.地品 },
            { 道具信息Type.招募卷, QualityType.地品 },
            { 道具信息Type.控制经验值, QualityType.地品 },
            { 道具信息Type.法师经验值, QualityType.地品 },
            { 道具信息Type.洗练石, QualityType.地品 },
            { 道具信息Type.灵魂, QualityType.地品 },
            { 道具信息Type.灵石, QualityType.地品 },
            { 道具信息Type.衣服锻造石, QualityType.地品 },
            { 道具信息Type.辅助经验值, QualityType.地品 },
            { 道具信息Type.鞋子锻造石, QualityType.地品 },
            { 道具信息Type.项链锻造石, QualityType.地品 },
            { 道具信息Type.高级招募卷, QualityType.宇品 },
            { 道具信息Type.道宝紫, QualityType.天品 },
            { 道具信息Type.道宝橙, QualityType.宇品 },
            { 道具信息Type.道宝粉, QualityType.宙品 },
            { 道具信息Type.道宝红, QualityType.洪品 },
            { 道具信息Type.道宝彩, QualityType.荒品 },
            { 道具信息Type.灵药白, QualityType.黄品 },
            { 道具信息Type.灵药绿, QualityType.玄品 },
            { 道具信息Type.灵药蓝, QualityType.地品 },
            { 道具信息Type.灵药紫,QualityType.天品 },
            { 道具信息Type.灵药橙, QualityType.宇品 },
            { 道具信息Type.灵药粉, QualityType.宙品 },
            { 道具信息Type.灵药红, QualityType.洪品 },
            { 道具信息Type.灵药彩, QualityType.荒品 },

            { 道具信息Type.法则橙, QualityType.宇品},
            { 道具信息Type.法则粉, QualityType.宙品 },
            { 道具信息Type.法则红, QualityType.洪品 },
            { 道具信息Type.法则彩, QualityType.荒品 },
            { 道具信息Type.城墙紫, QualityType.天品 },
            { 道具信息Type.城墙橙, QualityType.宇品 },
            { 道具信息Type.城墙粉, QualityType.宙品 },
            { 道具信息Type.城墙红, QualityType.洪品 },
            { 道具信息Type.城墙彩, QualityType.荒品 },

            // 通用法器/通用仙石：与法器共用同一张阶数→品质表（每2阶一个品质档位）
            { 道具信息Type.法器1, QualityType.黄品 },
            { 道具信息Type.法器2, QualityType.黄品 },
            { 道具信息Type.法器3, QualityType.玄品 },
            { 道具信息Type.法器4, QualityType.玄品 },
            { 道具信息Type.法器5, QualityType.地品 },
            { 道具信息Type.法器6, QualityType.地品 },
            { 道具信息Type.法器7, QualityType.天品 },
            { 道具信息Type.法器8, QualityType.天品 },
            { 道具信息Type.法器9, QualityType.宇品 },
            { 道具信息Type.法器10, QualityType.宇品 },
            { 道具信息Type.法器11, QualityType.宙品 },
            { 道具信息Type.法器12, QualityType.宙品 },
            { 道具信息Type.法器13, QualityType.洪品 },
            { 道具信息Type.法器14, QualityType.洪品 },
            { 道具信息Type.法器15, QualityType.荒品 },
            { 道具信息Type.法器16, QualityType.荒品 },
            { 道具信息Type.仙石1, QualityType.黄品 },
            { 道具信息Type.仙石2, QualityType.黄品 },
            { 道具信息Type.仙石3, QualityType.玄品 },
            { 道具信息Type.仙石4, QualityType.玄品 },
            { 道具信息Type.仙石5, QualityType.地品 },
            { 道具信息Type.仙石6, QualityType.地品 },
            { 道具信息Type.仙石7, QualityType.天品 },
            { 道具信息Type.仙石8, QualityType.天品 },
            { 道具信息Type.仙石9, QualityType.宇品 },
            { 道具信息Type.仙石10, QualityType.宇品 },
            { 道具信息Type.仙石11, QualityType.宙品 },
            { 道具信息Type.仙石12, QualityType.宙品 },
            { 道具信息Type.仙石13, QualityType.洪品 },
            { 道具信息Type.仙石14, QualityType.洪品 },
            { 道具信息Type.仙石15, QualityType.荒品 },
            { 道具信息Type.仙石16, QualityType.荒品 },
        };
        
        public static Dictionary<道具信息Type, PropType> 道具信息ToPropType = new Dictionary<道具信息Type, PropType>()
        {
            { 道具信息Type.None, PropType.None },

            { 道具信息Type.功德, PropType.功德 },
            { 道具信息Type.头盔锻造石, PropType.头盔锻造石 },
            { 道具信息Type.射手经验值, PropType.射手经验值 },
            { 道具信息Type.戒指锻造石, PropType.戒指锻造石 },
            { 道具信息Type.战士经验值, PropType.战士经验值 },
            { 道具信息Type.护手锻造石, PropType.护手锻造石 },
            { 道具信息Type.招募卷, PropType.招募卷 },
            { 道具信息Type.控制经验值, PropType.控制经验值 },
            { 道具信息Type.法师经验值, PropType.法师经验值 },
            { 道具信息Type.洗练石, PropType.洗练石 },
            { 道具信息Type.灵魂, PropType.灵魂 },
            { 道具信息Type.灵石, PropType.灵石 },
            { 道具信息Type.衣服锻造石, PropType.衣服锻造石 },
            { 道具信息Type.辅助经验值, PropType.辅助经验值 },
            { 道具信息Type.鞋子锻造石, PropType.鞋子锻造石 },
            { 道具信息Type.项链锻造石, PropType.项链锻造石 },
            { 道具信息Type.高级招募卷, PropType.高级招募卷 },
            { 道具信息Type.功法经验, PropType.功法经验 },
            { 道具信息Type.法器粉尘, PropType.法器粉尘 },
            { 道具信息Type.仙石精华, PropType.仙石精华 },
            { 道具信息Type.符箓, PropType.符箓 },
            { 道具信息Type.矿石, PropType.矿石 },
            { 道具信息Type.玄铁, PropType.玄铁 },
            { 道具信息Type.玉髓, PropType.玉髓 },
            
            // 法器材料 (石/铁/羽/砂 × 阶数1~16)，共64条
            { 道具信息Type.石1, PropType.石1 },
            { 道具信息Type.石2, PropType.石2 },
            { 道具信息Type.石3, PropType.石3 },
            { 道具信息Type.石4, PropType.石4 },
            { 道具信息Type.石5, PropType.石5 },
            { 道具信息Type.石6, PropType.石6 },
            { 道具信息Type.石7, PropType.石7 },
            { 道具信息Type.石8, PropType.石8 },
            { 道具信息Type.石9, PropType.石9 },
            { 道具信息Type.石10, PropType.石10 },
            { 道具信息Type.石11, PropType.石11 },
            { 道具信息Type.石12, PropType.石12 },
            { 道具信息Type.石13, PropType.石13 },
            { 道具信息Type.石14, PropType.石14 },
            { 道具信息Type.石15, PropType.石15 },
            { 道具信息Type.石16, PropType.石16 },
            { 道具信息Type.铁1, PropType.铁1 },
            { 道具信息Type.铁2, PropType.铁2 },
            { 道具信息Type.铁3, PropType.铁3 },
            { 道具信息Type.铁4, PropType.铁4 },
            { 道具信息Type.铁5, PropType.铁5 },
            { 道具信息Type.铁6, PropType.铁6 },
            { 道具信息Type.铁7, PropType.铁7 },
            { 道具信息Type.铁8, PropType.铁8 },
            { 道具信息Type.铁9, PropType.铁9 },
            { 道具信息Type.铁10, PropType.铁10 },
            { 道具信息Type.铁11, PropType.铁11 },
            { 道具信息Type.铁12, PropType.铁12 },
            { 道具信息Type.铁13, PropType.铁13 },
            { 道具信息Type.铁14, PropType.铁14 },
            { 道具信息Type.铁15, PropType.铁15 },
            { 道具信息Type.铁16, PropType.铁16 },
            { 道具信息Type.羽1, PropType.羽1 },
            { 道具信息Type.羽2, PropType.羽2 },
            { 道具信息Type.羽3, PropType.羽3 },
            { 道具信息Type.羽4, PropType.羽4 },
            { 道具信息Type.羽5, PropType.羽5 },
            { 道具信息Type.羽6, PropType.羽6 },
            { 道具信息Type.羽7, PropType.羽7 },
            { 道具信息Type.羽8, PropType.羽8 },
            { 道具信息Type.羽9, PropType.羽9 },
            { 道具信息Type.羽10, PropType.羽10 },
            { 道具信息Type.羽11, PropType.羽11 },
            { 道具信息Type.羽12, PropType.羽12 },
            { 道具信息Type.羽13, PropType.羽13 },
            { 道具信息Type.羽14, PropType.羽14 },
            { 道具信息Type.羽15, PropType.羽15 },
            { 道具信息Type.羽16, PropType.羽16 },
            { 道具信息Type.砂1, PropType.砂1 },
            { 道具信息Type.砂2, PropType.砂2 },
            { 道具信息Type.砂3, PropType.砂3 },
            { 道具信息Type.砂4, PropType.砂4 },
            { 道具信息Type.砂5, PropType.砂5 },
            { 道具信息Type.砂6, PropType.砂6 },
            { 道具信息Type.砂7, PropType.砂7 },
            { 道具信息Type.砂8, PropType.砂8 },
            { 道具信息Type.砂9, PropType.砂9 },
            { 道具信息Type.砂10, PropType.砂10 },
            { 道具信息Type.砂11, PropType.砂11 },
            { 道具信息Type.砂12, PropType.砂12 },
            { 道具信息Type.砂13, PropType.砂13 },
            { 道具信息Type.砂14, PropType.砂14 },
            { 道具信息Type.砂15, PropType.砂15 },
            { 道具信息Type.砂16, PropType.砂16 },
            { 道具信息Type.轮回石, PropType.轮回石 },
            { 道具信息Type.血晶, PropType.血晶 },
            
            { 道具信息Type.须弥气运, PropType.须弥气运 },
            { 道具信息Type.娲皇气运, PropType.娲皇气运 },
            { 道具信息Type.玉虚气运, PropType.玉虚气运 },
            { 道具信息Type.碧游气运, PropType.碧游气运 },
            { 道具信息Type.八景气运, PropType.八景气运 },
            { 道具信息Type.锻造石, PropType.锻造石 },
            { 道具信息Type.职业经验, PropType.职业经验 },
            // 通用法器 (1~16阶) 与 通用仙石 (1~16阶)
            { 道具信息Type.法器1, PropType.法器1 },
            { 道具信息Type.法器2, PropType.法器2 },
            { 道具信息Type.法器3, PropType.法器3 },
            { 道具信息Type.法器4, PropType.法器4 },
            { 道具信息Type.法器5, PropType.法器5 },
            { 道具信息Type.法器6, PropType.法器6 },
            { 道具信息Type.法器7, PropType.法器7 },
            { 道具信息Type.法器8, PropType.法器8 },
            { 道具信息Type.法器9, PropType.法器9 },
            { 道具信息Type.法器10, PropType.法器10 },
            { 道具信息Type.法器11, PropType.法器11 },
            { 道具信息Type.法器12, PropType.法器12 },
            { 道具信息Type.法器13, PropType.法器13 },
            { 道具信息Type.法器14, PropType.法器14 },
            { 道具信息Type.法器15, PropType.法器15 },
            { 道具信息Type.法器16, PropType.法器16 },
            { 道具信息Type.仙石1, PropType.仙石1 },
            { 道具信息Type.仙石2, PropType.仙石2 },
            { 道具信息Type.仙石3, PropType.仙石3 },
            { 道具信息Type.仙石4, PropType.仙石4 },
            { 道具信息Type.仙石5, PropType.仙石5 },
            { 道具信息Type.仙石6, PropType.仙石6 },
            { 道具信息Type.仙石7, PropType.仙石7 },
            { 道具信息Type.仙石8, PropType.仙石8 },
            { 道具信息Type.仙石9, PropType.仙石9 },
            { 道具信息Type.仙石10, PropType.仙石10 },
            { 道具信息Type.仙石11, PropType.仙石11 },
            { 道具信息Type.仙石12, PropType.仙石12 },
            { 道具信息Type.仙石13, PropType.仙石13 },
            { 道具信息Type.仙石14, PropType.仙石14 },
            { 道具信息Type.仙石15, PropType.仙石15 },
            { 道具信息Type.仙石16, PropType.仙石16 },
        };
        
        public static Dictionary<PropType, 道具信息Type> PropTypeTo道具信息 = new Dictionary<PropType, 道具信息Type>()
        {
            { PropType.None, 道具信息Type.None },

            { PropType.功德, 道具信息Type.功德 },
            { PropType.头盔锻造石, 道具信息Type.头盔锻造石 },
            { PropType.射手经验值, 道具信息Type.射手经验值 },
            { PropType.戒指锻造石, 道具信息Type.戒指锻造石 },
            { PropType.战士经验值, 道具信息Type.战士经验值 },
            { PropType.护手锻造石, 道具信息Type.护手锻造石 },
            { PropType.招募卷, 道具信息Type.招募卷 },
            { PropType.控制经验值, 道具信息Type.控制经验值 },
            { PropType.法师经验值, 道具信息Type.法师经验值 },
            { PropType.洗练石, 道具信息Type.洗练石 },
            { PropType.灵魂, 道具信息Type.灵魂 },
            { PropType.灵石, 道具信息Type.灵石 },
            { PropType.衣服锻造石, 道具信息Type.衣服锻造石 },
            { PropType.辅助经验值, 道具信息Type.辅助经验值 },
            { PropType.鞋子锻造石, 道具信息Type.鞋子锻造石 },
            { PropType.项链锻造石, 道具信息Type.项链锻造石 },
            { PropType.高级招募卷, 道具信息Type.高级招募卷 },
            
            { PropType.力之法则, 道具信息Type.力之法则 },
            { PropType.禁之法则, 道具信息Type.禁之法则 },
            { PropType.鸿蒙法则, 道具信息Type.鸿蒙法则 },
            { PropType.冰之法则, 道具信息Type.冰之法则 },
            { PropType.剑之法则, 道具信息Type.剑之法则 },
            { PropType.原始法则, 道具信息Type.原始法则 },
            { PropType.斗之法则, 道具信息Type.斗之法则 },
            { PropType.日之法则, 道具信息Type.日之法则 },
            { PropType.月之法则, 道具信息Type.月之法则 },
            { PropType.火之法则, 道具信息Type.火之法则 },
            { PropType.箭之法则, 道具信息Type.箭之法则 },
            { PropType.诛仙法则, 道具信息Type.诛仙法则 },
            { PropType.造化法则, 道具信息Type.造化法则 },
            { PropType.道之法则, 道具信息Type.道之法则 },
            { PropType.功法经验, 道具信息Type.功法经验 },
            { PropType.法器粉尘, 道具信息Type.法器粉尘 },
            { PropType.仙石精华, 道具信息Type.仙石精华 },
            { PropType.符箓, 道具信息Type.符箓 },
            { PropType.矿石, 道具信息Type.矿石 },
            { PropType.玄铁, 道具信息Type.玄铁 },
            { PropType.玉髓, 道具信息Type.玉髓 },
            
            // 法器材料 (石/铁/羽/砂 × 阶数1~16)，共64条
            { PropType.石1, 道具信息Type.石1 },
            { PropType.石2, 道具信息Type.石2 },
            { PropType.石3, 道具信息Type.石3 },
            { PropType.石4, 道具信息Type.石4 },
            { PropType.石5, 道具信息Type.石5 },
            { PropType.石6, 道具信息Type.石6 },
            { PropType.石7, 道具信息Type.石7 },
            { PropType.石8, 道具信息Type.石8 },
            { PropType.石9, 道具信息Type.石9 },
            { PropType.石10, 道具信息Type.石10 },
            { PropType.石11, 道具信息Type.石11 },
            { PropType.石12, 道具信息Type.石12 },
            { PropType.石13, 道具信息Type.石13 },
            { PropType.石14, 道具信息Type.石14 },
            { PropType.石15, 道具信息Type.石15 },
            { PropType.石16, 道具信息Type.石16 },
            { PropType.铁1, 道具信息Type.铁1 },
            { PropType.铁2, 道具信息Type.铁2 },
            { PropType.铁3, 道具信息Type.铁3 },
            { PropType.铁4, 道具信息Type.铁4 },
            { PropType.铁5, 道具信息Type.铁5 },
            { PropType.铁6, 道具信息Type.铁6 },
            { PropType.铁7, 道具信息Type.铁7 },
            { PropType.铁8, 道具信息Type.铁8 },
            { PropType.铁9, 道具信息Type.铁9 },
            { PropType.铁10, 道具信息Type.铁10 },
            { PropType.铁11, 道具信息Type.铁11 },
            { PropType.铁12, 道具信息Type.铁12 },
            { PropType.铁13, 道具信息Type.铁13 },
            { PropType.铁14, 道具信息Type.铁14 },
            { PropType.铁15, 道具信息Type.铁15 },
            { PropType.铁16, 道具信息Type.铁16 },
            { PropType.羽1, 道具信息Type.羽1 },
            { PropType.羽2, 道具信息Type.羽2 },
            { PropType.羽3, 道具信息Type.羽3 },
            { PropType.羽4, 道具信息Type.羽4 },
            { PropType.羽5, 道具信息Type.羽5 },
            { PropType.羽6, 道具信息Type.羽6 },
            { PropType.羽7, 道具信息Type.羽7 },
            { PropType.羽8, 道具信息Type.羽8 },
            { PropType.羽9, 道具信息Type.羽9 },
            { PropType.羽10, 道具信息Type.羽10 },
            { PropType.羽11, 道具信息Type.羽11 },
            { PropType.羽12, 道具信息Type.羽12 },
            { PropType.羽13, 道具信息Type.羽13 },
            { PropType.羽14, 道具信息Type.羽14 },
            { PropType.羽15, 道具信息Type.羽15 },
            { PropType.羽16, 道具信息Type.羽16 },
            { PropType.砂1, 道具信息Type.砂1 },
            { PropType.砂2, 道具信息Type.砂2 },
            { PropType.砂3, 道具信息Type.砂3 },
            { PropType.砂4, 道具信息Type.砂4 },
            { PropType.砂5, 道具信息Type.砂5 },
            { PropType.砂6, 道具信息Type.砂6 },
            { PropType.砂7, 道具信息Type.砂7 },
            { PropType.砂8, 道具信息Type.砂8 },
            { PropType.砂9, 道具信息Type.砂9 },
            { PropType.砂10, 道具信息Type.砂10 },
            { PropType.砂11, 道具信息Type.砂11 },
            { PropType.砂12, 道具信息Type.砂12 },
            { PropType.砂13, 道具信息Type.砂13 },
            { PropType.砂14, 道具信息Type.砂14 },
            { PropType.砂15, 道具信息Type.砂15 },
            { PropType.砂16, 道具信息Type.砂16 },
            { PropType.轮回石, 道具信息Type.轮回石 },
            { PropType.血晶, 道具信息Type.血晶 },
            { PropType.须弥气运, 道具信息Type.须弥气运 },
            { PropType.娲皇气运, 道具信息Type.娲皇气运 },
            { PropType.八景气运, 道具信息Type.八景气运 },
            { PropType.玉虚气运, 道具信息Type.玉虚气运 },
            { PropType.碧游气运, 道具信息Type.碧游气运 },
            
            { PropType.锻造石, 道具信息Type.锻造石 },
            { PropType.职业经验, 道具信息Type.职业经验 },

            // 通用法器 (1~16阶) 与 通用仙石 (1~16阶)
            { PropType.法器1, 道具信息Type.法器1 },
            { PropType.法器2, 道具信息Type.法器2 },
            { PropType.法器3, 道具信息Type.法器3 },
            { PropType.法器4, 道具信息Type.法器4 },
            { PropType.法器5, 道具信息Type.法器5 },
            { PropType.法器6, 道具信息Type.法器6 },
            { PropType.法器7, 道具信息Type.法器7 },
            { PropType.法器8, 道具信息Type.法器8 },
            { PropType.法器9, 道具信息Type.法器9 },
            { PropType.法器10, 道具信息Type.法器10 },
            { PropType.法器11, 道具信息Type.法器11 },
            { PropType.法器12, 道具信息Type.法器12 },
            { PropType.法器13, 道具信息Type.法器13 },
            { PropType.法器14, 道具信息Type.法器14 },
            { PropType.法器15, 道具信息Type.法器15 },
            { PropType.法器16, 道具信息Type.法器16 },
            { PropType.仙石1, 道具信息Type.仙石1 },
            { PropType.仙石2, 道具信息Type.仙石2 },
            { PropType.仙石3, 道具信息Type.仙石3 },
            { PropType.仙石4, 道具信息Type.仙石4 },
            { PropType.仙石5, 道具信息Type.仙石5 },
            { PropType.仙石6, 道具信息Type.仙石6 },
            { PropType.仙石7, 道具信息Type.仙石7 },
            { PropType.仙石8, 道具信息Type.仙石8 },
            { PropType.仙石9, 道具信息Type.仙石9 },
            { PropType.仙石10, 道具信息Type.仙石10 },
            { PropType.仙石11, 道具信息Type.仙石11 },
            { PropType.仙石12, 道具信息Type.仙石12 },
            { PropType.仙石13, 道具信息Type.仙石13 },
            { PropType.仙石14, 道具信息Type.仙石14 },
            { PropType.仙石15, 道具信息Type.仙石15 },
            { PropType.仙石16, 道具信息Type.仙石16 },
        };

        public static Dictionary<道具信息Type, string> 道具信息NameDic = new Dictionary<道具信息Type, string>()
        {
            { 道具信息Type.None, "无" },
            { 道具信息Type.功法经验, "功法经验" },
            { 道具信息Type.仙石精华, "仙石精华" },
            { 道具信息Type.符箓, "符箓" },
            { 道具信息Type.矿石, "矿石" },
            { 道具信息Type.玄铁, "玄铁" },
            { 道具信息Type.玉髓, "玉髓" },
            // 法器材料名字 (石1~石16, 铁1~铁16, 羽1~羽16, 砂1~砂16)
            // 通过 法器Config.Get法器材料Name(法器材料Type type, int 阶数) 动态获取，不再在此字典中硬编码
            { 道具信息Type.轮回石, "轮回石" },
            { 道具信息Type.血晶, "血晶" },
            { 道具信息Type.须弥气运, "须弥气运" },
            { 道具信息Type.娲皇气运, "娲皇气运" },
            { 道具信息Type.八景气运, "八景气运" },
            { 道具信息Type.玉虚气运, "玉虚气运" },
            { 道具信息Type.碧游气运, "碧游气运" },
            { 道具信息Type.锻造石, "锻造石" },
            { 道具信息Type.职业经验, "职业经验" },
            { 道具信息Type.法器粉尘, "法器粉尘" },
            { 道具信息Type.功德, "功德" },
            { 道具信息Type.头盔锻造石, "头盔锻造石" },
            { 道具信息Type.射手经验值, "射手经验值" },
            { 道具信息Type.戒指锻造石, "戒指锻造石" },
            { 道具信息Type.战士经验值, "战士经验值" },
            { 道具信息Type.护手锻造石, "护手锻造石" },
            { 道具信息Type.招募卷, "招募卷" },
            { 道具信息Type.控制经验值, "控制经验值" },
            { 道具信息Type.法师经验值, "法师经验值" },
            { 道具信息Type.洗练石, "洗练石" },
            { 道具信息Type.灵魂, "灵魂" },
            { 道具信息Type.灵石, "灵石" },
            { 道具信息Type.衣服锻造石, "衣服锻造石" },
            { 道具信息Type.辅助经验值, "辅助经验值" },
            { 道具信息Type.鞋子锻造石, "鞋子锻造石" },
            { 道具信息Type.项链锻造石, "项链锻造石" },
            { 道具信息Type.高级招募卷, "高级招募卷" },
            { 道具信息Type.道宝紫, "天品道宝" },
            { 道具信息Type.道宝橙, "宇品道宝" },
            { 道具信息Type.道宝粉, "宙品道宝" },
            { 道具信息Type.道宝红, "洪品道宝" },
            { 道具信息Type.道宝彩, "荒品道宝" },
            { 道具信息Type.灵药白, "黄品灵药" },
            { 道具信息Type.灵药绿, "玄品灵药" },
            { 道具信息Type.灵药蓝, "地品灵药" },
            { 道具信息Type.灵药紫, "天品灵药" },
            { 道具信息Type.灵药橙, "宇品灵药" },
            { 道具信息Type.灵药粉, "宙品灵药" },
            { 道具信息Type.灵药红, "洪品灵药" },
            { 道具信息Type.灵药彩, "荒品灵药" },

            { 道具信息Type.法则橙, "宇品法则" },
            { 道具信息Type.法则粉, "宙品法则" },
            { 道具信息Type.法则红, "洪品法则" },
            { 道具信息Type.法则彩, "荒品法则" },
            { 道具信息Type.城墙紫, "天品城墙法宝" },
            { 道具信息Type.城墙橙, "宇品城墙法宝" },
            { 道具信息Type.城墙粉, "宙品城墙法宝" },
            { 道具信息Type.城墙红, "洪品城墙法宝" },
            { 道具信息Type.城墙彩, "荒品城墙法宝" },

            // 通用法器
            { 道具信息Type.法器1, "一阶法器" },
            { 道具信息Type.法器2, "二阶法器" },
            { 道具信息Type.法器3, "三阶法器" },
            { 道具信息Type.法器4, "四阶法器" },
            { 道具信息Type.法器5, "五阶法器" },
            { 道具信息Type.法器6, "六阶法器" },
            { 道具信息Type.法器7, "七阶法器" },
            { 道具信息Type.法器8, "八阶法器" },
            { 道具信息Type.法器9, "九阶法器" },
            { 道具信息Type.法器10, "十阶法器" },
            { 道具信息Type.法器11, "十一阶法器" },
            { 道具信息Type.法器12, "十二阶法器" },
            { 道具信息Type.法器13, "十三阶法器" },
            { 道具信息Type.法器14, "十四阶法器" },
            { 道具信息Type.法器15, "十五阶法器" },
            { 道具信息Type.法器16, "十六阶法器" },
            // 通用仙石
            { 道具信息Type.仙石1, "一阶仙石" },
            { 道具信息Type.仙石2, "二阶仙石" },
            { 道具信息Type.仙石3, "三阶仙石" },
            { 道具信息Type.仙石4, "四阶仙石" },
            { 道具信息Type.仙石5, "五阶仙石" },
            { 道具信息Type.仙石6, "六阶仙石" },
            { 道具信息Type.仙石7, "七阶仙石" },
            { 道具信息Type.仙石8, "八阶仙石" },
            { 道具信息Type.仙石9, "九阶仙石" },
            { 道具信息Type.仙石10, "十阶仙石" },
            { 道具信息Type.仙石11, "十一阶仙石" },
            { 道具信息Type.仙石12, "十二阶仙石" },
            { 道具信息Type.仙石13, "十三阶仙石" },
            { 道具信息Type.仙石14, "十四阶仙石" },
            { 道具信息Type.仙石15, "十五阶仙石" },
            { 道具信息Type.仙石16, "十六阶仙石" },
        };
        
           public static Dictionary<道具信息Type, string> 道具用途InfoDic = new Dictionary<道具信息Type, string>()
        {
            { 道具信息Type.None, "无" },
            { 道具信息Type.功德, "突破境界,紫霄宫传道,时间加速时核心材料" },
            { 道具信息Type.头盔锻造石, "用于升级领主头盔装备的必备锻造材料" },
            { 道具信息Type.射手经验值, "提升射手英雄星级等级的关键材料" },
            { 道具信息Type.戒指锻造石, "用于升级领主戒指装备的必备锻造材料" },
            { 道具信息Type.战士经验值, "提升战士英雄星级等级的关键材料" },
            { 道具信息Type.护手锻造石, "用于升级领主护手装备的必备锻造材料" },
            { 道具信息Type.招募卷, "招募普通英雄的必备消耗品" },
            { 道具信息Type.控制经验值, "提升控制英雄星级等级的关键材料" },
            { 道具信息Type.法师经验值, "提升法师英雄星级等级的关键材料" },
            { 道具信息Type.洗练石, "用于洗练重置领主装备附加词条的核心材料" },
            { 道具信息Type.灵魂, "升级灵矿场的关键材料" },
            { 道具信息Type.灵石, "用途广泛,洪荒世界的通用货币" },
            { 道具信息Type.衣服锻造石, "用于升级领主衣服装备的必备锻造材料" },
            { 道具信息Type.辅助经验值, "提升辅助英雄星级等级的关键材料" },
            { 道具信息Type.鞋子锻造石, "用于升级领主鞋子装备的必备锻造材料" },
            { 道具信息Type.项链锻造石, "用于升级领主项链装备的必备锻造材料" },
            { 道具信息Type.高级招募卷, "招募高级稀有英雄的珍贵消耗品" },
            
            { 道具信息Type.功法经验, "提升英雄功法等级的关键材料" },
            { 道具信息Type.法器粉尘, "洗练法器词条的关键材料" },
            { 道具信息Type.仙石精华, "重铸仙石的关键材料" },
            { 道具信息Type.符箓, "符文洗练需要的关键材料" },
            { 道具信息Type.矿石, "升级道场建筑的关键材料" },
            { 道具信息Type.玄铁, "升级道场建筑的关键材料" },
            { 道具信息Type.玉髓, "升级道场建筑的关键材料" },

            // 法器材料描述 (石1~石16, 铁1~铁16, 羽1~羽16, 砂1~砂16)
            // 通过 法器Config.Get法器材料Info() 动态获取，不再在此字典中硬编码

            { 道具信息Type.轮回石, "轮回转世的关键材料" },
            { 道具信息Type.血晶, "灵兽洗髓和进化的关键材料" },
            
            { 道具信息Type.须弥气运, "须弥宫气运之力,可兑换气运秘宝" },
            { 道具信息Type.娲皇气运, "须弥宫气运之力,可兑换气运秘宝" },
            { 道具信息Type.八景气运, "须弥宫气运之力,可兑换气运秘宝" },
            { 道具信息Type.玉虚气运, "须弥宫气运之力,可兑换气运秘宝" },
            { 道具信息Type.碧游气运, "须弥宫气运之力,可兑换气运秘宝" },
            { 道具信息Type.锻造石, "领主装备锻造石,可用来强化领主装备" },
            { 道具信息Type.职业经验, "提升英雄境界的必须物品" },

            // 通用法器
            { 道具信息Type.法器1, "打造一阶法器的必备材料" },
            { 道具信息Type.法器2, "打造二阶法器的必备材料" },
            { 道具信息Type.法器3, "打造三阶法器的必备材料" },
            { 道具信息Type.法器4, "打造四阶法器的必备材料" },
            { 道具信息Type.法器5, "打造五阶法器的必备材料" },
            { 道具信息Type.法器6, "打造六阶法器的必备材料" },
            { 道具信息Type.法器7, "打造七阶法器的必备材料" },
            { 道具信息Type.法器8, "打造八阶法器的必备材料" },
            { 道具信息Type.法器9, "打造九阶法器的必备材料" },
            { 道具信息Type.法器10, "打造十阶法器的必备材料" },
            { 道具信息Type.法器11, "打造十一阶法器的必备材料" },
            { 道具信息Type.法器12, "打造十二阶法器的必备材料" },
            { 道具信息Type.法器13, "打造十三阶法器的必备材料" },
            { 道具信息Type.法器14, "打造十四阶法器的必备材料" },
            { 道具信息Type.法器15, "打造十五阶法器的必备材料" },
            { 道具信息Type.法器16, "打造十六阶法器的必备材料" },
            // 通用仙石
            { 道具信息Type.仙石1, "一阶仙石，可以镶嵌在法器上" },
            { 道具信息Type.仙石2, "二阶仙石，可以镶嵌在法器上" },
            { 道具信息Type.仙石3, "三阶仙石，可以镶嵌在法器上" },
            { 道具信息Type.仙石4, "四阶仙石，可以镶嵌在法器上" },
            { 道具信息Type.仙石5, "五阶仙石，可以镶嵌在法器上" },
            { 道具信息Type.仙石6, "六阶仙石，可以镶嵌在法器上" },
            { 道具信息Type.仙石7, "七阶仙石，可以镶嵌在法器上" },
            { 道具信息Type.仙石8, "八阶仙石，可以镶嵌在法器上" },
            { 道具信息Type.仙石9, "九阶仙石，可以镶嵌在法器上" },
            { 道具信息Type.仙石10, "十阶仙石，可以镶嵌在法器上" },
            { 道具信息Type.仙石11, "十一阶仙石，可以镶嵌在法器上" },
            { 道具信息Type.仙石12, "十二阶仙石，可以镶嵌在法器上" },
            { 道具信息Type.仙石13, "十三阶仙石，可以镶嵌在法器上" },
            { 道具信息Type.仙石14, "十四阶仙石，可以镶嵌在法器上" },
            { 道具信息Type.仙石15, "十五阶仙石，可以镶嵌在法器上" },
            { 道具信息Type.仙石16, "十六阶仙石，可以镶嵌在法器上" },
        };
        // ===== 道具用途 多语言原文（覆盖 道具用途InfoDic 的全部 key，作为翻译依据）=====
        private static readonly Dictionary<道具信息Type, 语言Key> 道具用途Info多语言原文 = new Dictionary<道具信息Type, 语言Key>()
        {
            { 道具信息Type.None, new 语言Key(){ 简体中文="无", 繁体中文="無", 英文="None", 日文="なし", 韩文="없음", 泰文="ไม่มี" } },
            { 道具信息Type.功德, new 语言Key(){ 简体中文="突破境界,紫霄宫传道,时间加速时核心材料", 繁体中文="突破境界,紫霄宮傳道,時間加速時核心材料", 英文="Core material for breakthroughs, sermons and time boost", 日文="境界突破・紫霄宮説法・時間加速の核心素材", 韩文="경지 돌파, 자소궁 설법, 시간 가속의 핵심 재료", 泰文="วัสดุหลักสำหรับฝ่าก้าวระดับ เทศนาต้าซือ และเร่งเวลา" } },
            { 道具信息Type.头盔锻造石, new 语言Key(){ 简体中文="用于升级领主头盔装备的必备锻造材料", 繁体中文="用於升級領主頭盔裝備的必備鍛造材料", 英文="Required forge material to upgrade lord helmets", 日文="領主兜の強化に必須の鍛造素材", 韩文="영주 투구 강화에 필수인 단조 재료", 泰文="วัสดุหลอมจำเป็นสำหรับอัปเกรดหมวกเจ้าเมือง" } },
            { 道具信息Type.射手经验值, new 语言Key(){ 简体中文="提升射手英雄星级等级的关键材料", 繁体中文="提升射手英雄星級等級的關鍵材料", 英文="Key material to raise Archer hero stars", 日文="射手英雄の星レベルを上げる鍵素材", 韩文="사수 영웅 별 레벨을 올리는 핵심 재료", 泰文="วัสดุสำคัญเพิ่มดาวฮีโร่นักธนู" } },
            { 道具信息Type.戒指锻造石, new 语言Key(){ 简体中文="用于升级领主戒指装备的必备锻造材料", 繁体中文="用於升級領主戒指裝備的必備鍛造材料", 英文="Required forge material to upgrade lord rings", 日文="領主指輪の強化に必須の鍛造素材", 韩文="영주 반지 강화에 필수인 단조 재료", 泰文="วัสดุหลอมจำเป็นสำหรับอัปเกรดแหวนเจ้าเมือง" } },
            { 道具信息Type.战士经验值, new 语言Key(){ 简体中文="提升战士英雄星级等级的关键材料", 繁体中文="提升戰士英雄星級等級的關鍵材料", 英文="Key material to raise Warrior hero stars", 日文="戦士英雄の星レベルを上げる鍵素材", 韩文="전사 영웅 별 레벨을 올리는 핵심 재료", 泰文="วัสดุสำคัญเพิ่มดาวฮีโร่นักรบ" } },
            { 道具信息Type.护手锻造石, new 语言Key(){ 简体中文="用于升级领主护手装备的必备锻造材料", 繁体中文="用於升級領主護手裝備的必備鍛造材料", 英文="Required forge material to upgrade lord gauntlets", 日文="領主籠手の強化に必須の鍛造素材", 韩文="영주 장갑 강화에 필수인 단조 재료", 泰文="วัสดุหลอมจำเป็นสำหรับอัปเกรดสนับมือเจ้าเมือง" } },
            { 道具信息Type.招募卷, new 语言Key(){ 简体中文="招募普通英雄的必备消耗品", 繁体中文="招募普通英雄的必備消耗品", 英文="Required item to recruit normal heroes", 日文="普通英雄の招募に必要な消耗品", 韩文="일반 영웅 모집에 필요한 소모품", 泰文="ไอเทมจำเป็นสำหรับรับสมัครฮีโร่ทั่วไป" } },
            { 道具信息Type.控制经验值, new 语言Key(){ 简体中文="提升控制英雄星级等级的关键材料", 繁体中文="提升控制英雄星級等級的關鍵材料", 英文="Key material to raise Control hero stars", 日文="制御英雄の星レベルを上げる鍵素材", 韩文="제어 영웅 별 레벨을 올리는 핵심 재료", 泰文="วัสดุสำคัญเพิ่มดาวฮีโร่ควบคุม" } },
            { 道具信息Type.法师经验值, new 语言Key(){ 简体中文="提升法师英雄星级等级的关键材料", 繁体中文="提升法師英雄星級等級的關鍵材料", 英文="Key material to raise Mage hero stars", 日文="法師英雄の星レベルを上げる鍵素材", 韩文="법사 영웅 별 레벨을 올리는 핵심 재료", 泰文="วัสดุสำคัญเพิ่มดาวฮีโร่จอมเวทย์" } },
            { 道具信息Type.洗练石, new 语言Key(){ 简体中文="用于洗练重置领主装备附加词条的核心材料", 繁体中文="用於洗練重置領主裝備附加詞條的核心材料", 英文="Core material to reroll lord gear affixes", 日文="領主装備の追加詞条を洗練する核心素材", 韩文="영주 장비 추가 옵션을 세련하는 핵심 재료", 泰文="วัสดุหลักรีโรลแอฟฟิกซ์อุปกรณ์เจ้าเมือง" } },
            { 道具信息Type.灵魂, new 语言Key(){ 简体中文="升级灵矿场的关键材料", 繁体中文="升級靈礦場的關鍵材料", 英文="Key material to upgrade the Spirit Mine", 日文="霊鉱場の強化に必要な鍵素材", 韩文="영광장 업그레이드에 필요한 핵심 재료", 泰文="วัสดุสำคัญอัปเกรดเหมืองวิญญาณ" } },
            { 道具信息Type.灵石, new 语言Key(){ 简体中文="用途广泛,洪荒世界的通用货币", 繁体中文="用途廣泛,洪荒世界的通用貨幣", 英文="Widely used; common currency of the Primordial World", 日文="用途が広く、洪荒世界の共通通貨", 韩文="용도가 넓은 홍황 세계의 공용 화폐", 泰文="ใช้ได้กว้าง เป็นเงินตราทั่วไปของโลก홍황" } },
            { 道具信息Type.衣服锻造石, new 语言Key(){ 简体中文="用于升级领主衣服装备的必备锻造材料", 繁体中文="用於升級領主衣服裝備的必備鍛造材料", 英文="Required forge material to upgrade lord armor", 日文="領主衣服の強化に必須の鍛造素材", 韩文="영주 의복 강화에 필수인 단조 재료", 泰文="วัสดุหลอมจำเป็นสำหรับอัปเกรดเสื้อเจ้าเมือง" } },
            { 道具信息Type.辅助经验值, new 语言Key(){ 简体中文="提升辅助英雄星级等级的关键材料", 繁体中文="提升輔助英雄星級等級的關鍵材料", 英文="Key material to raise Support hero stars", 日文="補助英雄の星レベルを上げる鍵素材", 韩文="지원 영웅 별 레벨을 올리는 핵심 재료", 泰文="วัสดุสำคัญเพิ่มดาวฮีโร่สนับสนุน" } },
            { 道具信息Type.鞋子锻造石, new 语言Key(){ 简体中文="用于升级领主鞋子装备的必备锻造材料", 繁体中文="用於升級領主鞋子裝備的必備鍛造材料", 英文="Required forge material to upgrade lord boots", 日文="領主靴の強化に必須の鍛造素材", 韩文="영주 신발 강화에 필수인 단조 재료", 泰文="วัสดุหลอมจำเป็นสำหรับอัปเกรดรองเท้าเจ้าเมือง" } },
            { 道具信息Type.项链锻造石, new 语言Key(){ 简体中文="用于升级领主项链装备的必备锻造材料", 繁体中文="用於升級領主項鍊裝備的必備鍛造材料", 英文="Required forge material to upgrade lord necklaces", 日文="領主首飾りの強化に必須の鍛造素材", 韩文="영주 목걸이 강화에 필수인 단조 재료", 泰文="วัสดุหลอมจำเป็นสำหรับอัปเกรดสร้อยคอเจ้าเมือง" } },
            { 道具信息Type.高级招募卷, new 语言Key(){ 简体中文="招募高级稀有英雄的珍贵消耗品", 繁体中文="招募高級稀有英雄的珍貴消耗品", 英文="Precious item to recruit rare advanced heroes", 日文="上級レア英雄の招募に使う貴重な消耗品", 韩文="고급 희귀 영웅 모집에 쓰는 귀중한 소모품", 泰文="ไอเทมล้ำค่าสำหรับรับสมัครฮีโร่หายากขั้นสูง" } },

            { 道具信息Type.功法经验, new 语言Key(){ 简体中文="提升英雄功法等级的关键材料", 繁体中文="提升英雄功法等級的關鍵材料", 英文="Key material to raise hero Art levels", 日文="英雄の功法レベルを上げる鍵素材", 韩文="영웅 공법 레벨을 올리는 핵심 재료", 泰文="วัสดุสำคัญเพิ่มระดับวิชาฮีโร่" } },
            { 道具信息Type.法器粉尘, new 语言Key(){ 简体中文="洗练法器词条的关键材料", 繁体中文="洗練法器詞條的關鍵材料", 英文="Key material to reroll artifact affixes", 日文="法器の詞条を洗練する鍵素材", 韩文="법기 옵션을 세련하는 핵심 재료", 泰文="วัสดุสำคัญรีโรลแอฟฟิกซ์อาวุธวิเศษ" } },
            { 道具信息Type.仙石精华, new 语言Key(){ 简体中文="重铸仙石的关键材料", 繁体中文="重鑄仙石的關鍵材料", 英文="Key material to recast immortal stones", 日文="仙石を重錬する鍵素材", 韩文="선석을 재주조하는 핵심 재료", 泰文="วัสดุสำคัญหล่อหินเซียนใหม่" } },
            { 道具信息Type.符箓, new 语言Key(){ 简体中文="符文洗练需要的关键材料", 繁体中文="符文洗練需要的關鍵材料", 英文="Key material needed for rune rerolls", 日文="符文の洗練に必要な鍵素材", 韩文="룬 세련에 필요한 핵심 재료", 泰文="วัสดุสำคัญที่ต้องใช้รีโรลรูน" } },
            { 道具信息Type.矿石, new 语言Key(){ 简体中文="升级道场建筑的关键材料", 繁体中文="升級道場建築的關鍵材料", 英文="Key material to upgrade Dojo buildings", 日文="道場建築の強化に必要な鍵素材", 韩文="도량 건물 업그레이드에 필요한 핵심 재료", 泰文="วัสดุสำคัญอัปเกรดสิ่งปลูกสร้างสำนักเต๋า" } },
            { 道具信息Type.玄铁, new 语言Key(){ 简体中文="升级道场建筑的关键材料", 繁体中文="升級道場建築的關鍵材料", 英文="Key material to upgrade Dojo buildings", 日文="道場建築の強化に必要な鍵素材", 韩文="도량 건물 업그레이드에 필요한 핵심 재료", 泰文="วัสดุสำคัญอัปเกรดสิ่งปลูกสร้างสำนักเต๋า" } },
            { 道具信息Type.玉髓, new 语言Key(){ 简体中文="升级道场建筑的关键材料", 繁体中文="升級道場建築的關鍵材料", 英文="Key material to upgrade Dojo buildings", 日文="道場建築の強化に必要な鍵素材", 韩文="도량 건물 업그레이드에 필요한 핵심 재료", 泰文="วัสดุสำคัญอัปเกรดสิ่งปลูกสร้างสำนักเต๋า" } },

            { 道具信息Type.轮回石, new 语言Key(){ 简体中文="轮回转世的关键材料", 繁体中文="輪迴轉世的關鍵材料", 英文="Key material for reincarnation", 日文="輪廻転生の鍵素材", 韩文="윤회전생의 핵심 재료", 泰文="วัสดุสำคัญสำหรับเวียนว่ายเกิดใหม่" } },
            { 道具信息Type.血晶, new 语言Key(){ 简体中文="灵兽洗髓和进化的关键材料", 繁体中文="靈獸洗髓和進化的關鍵材料", 英文="Key material for beast cleansing and evolution", 日文="霊獣の洗髄と進化の鍵素材", 韩文="영수 세수와 진화의 핵심 재료", 泰文="วัสดุสำคัญล้างไขกระดูกและวิวัฒน์อสูรวิญญาณ" } },

            { 道具信息Type.须弥气运, new 语言Key(){ 简体中文="须弥宫气运之力,可兑换气运秘宝", 繁体中文="須彌宮氣運之力,可兌換氣運秘寶", 英文="Fortune power of Sumeru Palace; tradeable for treasures", 日文="須弥宮の気運の力。秘宝と交換できる", 韩文="수미궁의 기운. 비보로 교환할 수 있다", 泰文="พลังวาสนาวังสุเมรุ แลกสมบัติลับได้" } },
            { 道具信息Type.娲皇气运, new 语言Key(){ 简体中文="须弥宫气运之力,可兑换气运秘宝", 繁体中文="須彌宮氣運之力,可兌換氣運秘寶", 英文="Fortune power of Sumeru Palace; tradeable for treasures", 日文="須弥宮の気運の力。秘宝と交換できる", 韩文="수미궁의 기운. 비보로 교환할 수 있다", 泰文="พลังวาสนาวังสุเมรุ แลกสมบัติลับได้" } },
            { 道具信息Type.八景气运, new 语言Key(){ 简体中文="须弥宫气运之力,可兑换气运秘宝", 繁体中文="須彌宮氣運之力,可兌換氣運秘寶", 英文="Fortune power of Sumeru Palace; tradeable for treasures", 日文="須弥宮の気運の力。秘宝と交換できる", 韩文="수미궁의 기운. 비보로 교환할 수 있다", 泰文="พลังวาสนาวังสุเมรุ แลกสมบัติลับได้" } },
            { 道具信息Type.玉虚气运, new 语言Key(){ 简体中文="须弥宫气运之力,可兑换气运秘宝", 繁体中文="須彌宮氣運之力,可兌換氣運秘寶", 英文="Fortune power of Sumeru Palace; tradeable for treasures", 日文="須弥宮の気運の力。秘宝と交換できる", 韩文="수미궁의 기운. 비보로 교환할 수 있다", 泰文="พลังวาสนาวังสุเมรุ แลกสมบัติลับได้" } },
            { 道具信息Type.碧游气运, new 语言Key(){ 简体中文="须弥宫气运之力,可兑换气运秘宝", 繁体中文="須彌宮氣運之力,可兌換氣運秘寶", 英文="Fortune power of Sumeru Palace; tradeable for treasures", 日文="須弥宮の気運の力。秘宝と交換できる", 韩文="수미궁의 기운. 비보로 교환할 수 있다", 泰文="พลังวาสนาวังสุเมรุ แลกสมบัติลับได้" } },
            { 道具信息Type.锻造石, new 语言Key(){ 简体中文="领主装备锻造石,可用来强化领主装备", 繁体中文="領主裝備鍛造石,可用來強化領主裝備", 英文="Lord gear forge stone; used to enhance lord gear", 日文="領主装備の鍛造石。領主装備の強化に使う", 韩文="영주 장비 단조석. 영주 장비 강화에 쓴다", 泰文="หินหลอมอุปกรณ์เจ้าเมือง ใช้เสริมแกร่งอุปกรณ์เจ้าเมือง" } },
            { 道具信息Type.职业经验, new 语言Key(){ 简体中文="提升英雄境界的必须物品", 繁体中文="提升英雄境界的必須物品", 英文="Required item to raise a hero's realm", 日文="英雄の境界を上げる必須アイテム", 韩文="영웅 경지를 올리는 필수 아이템", 泰文="ไอเทมจำเป็นเพิ่มระดับฮีโร่" } },

            // 通用法器
            { 道具信息Type.法器1, new 语言Key(){ 简体中文="打造一阶法器的必备材料", 繁体中文="打造一階法器的必備材料", 英文="Required material to forge tier-1 artifacts", 日文="1段法器の制作に必須の素材", 韩文="1단계 법기 제작에 필수인 재료", 泰文="วัสดุจำเป็นหลอมอาวุธวิเศษขั้น 1" } },
            { 道具信息Type.法器2, new 语言Key(){ 简体中文="打造二阶法器的必备材料", 繁体中文="打造二階法器的必備材料", 英文="Required material to forge tier-2 artifacts", 日文="2段法器の制作に必須の素材", 韩文="2단계 법기 제작에 필수인 재료", 泰文="วัสดุจำเป็นหลอมอาวุธวิเศษขั้น 2" } },
            { 道具信息Type.法器3, new 语言Key(){ 简体中文="打造三阶法器的必备材料", 繁体中文="打造三階法器的必備材料", 英文="Required material to forge tier-3 artifacts", 日文="3段法器の制作に必須の素材", 韩文="3단계 법기 제작에 필수인 재료", 泰文="วัสดุจำเป็นหลอมอาวุธวิเศษขั้น 3" } },
            { 道具信息Type.法器4, new 语言Key(){ 简体中文="打造四阶法器的必备材料", 繁体中文="打造四階法器的必備材料", 英文="Required material to forge tier-4 artifacts", 日文="4段法器の制作に必須の素材", 韩文="4단계 법기 제작에 필수인 재료", 泰文="วัสดุจำเป็นหลอมอาวุธวิเศษขั้น 4" } },
            { 道具信息Type.法器5, new 语言Key(){ 简体中文="打造五阶法器的必备材料", 繁体中文="打造五階法器的必備材料", 英文="Required material to forge tier-5 artifacts", 日文="5段法器の制作に必須の素材", 韩文="5단계 법기 제작에 필수인 재료", 泰文="วัสดุจำเป็นหลอมอาวุธวิเศษขั้น 5" } },
            { 道具信息Type.法器6, new 语言Key(){ 简体中文="打造六阶法器的必备材料", 繁体中文="打造六階法器的必備材料", 英文="Required material to forge tier-6 artifacts", 日文="6段法器の制作に必須の素材", 韩文="6단계 법기 제작에 필수인 재료", 泰文="วัสดุจำเป็นหลอมอาวุธวิเศษขั้น 6" } },
            { 道具信息Type.法器7, new 语言Key(){ 简体中文="打造七阶法器的必备材料", 繁体中文="打造七階法器的必備材料", 英文="Required material to forge tier-7 artifacts", 日文="7段法器の制作に必須の素材", 韩文="7단계 법기 제작에 필수인 재료", 泰文="วัสดุจำเป็นหลอมอาวุธวิเศษขั้น 7" } },
            { 道具信息Type.法器8, new 语言Key(){ 简体中文="打造八阶法器的必备材料", 繁体中文="打造八階法器的必備材料", 英文="Required material to forge tier-8 artifacts", 日文="8段法器の制作に必須の素材", 韩文="8단계 법기 제작에 필수인 재료", 泰文="วัสดุจำเป็นหลอมอาวุธวิเศษขั้น 8" } },
            { 道具信息Type.法器9, new 语言Key(){ 简体中文="打造九阶法器的必备材料", 繁体中文="打造九階法器的必備材料", 英文="Required material to forge tier-9 artifacts", 日文="9段法器の制作に必須の素材", 韩文="9단계 법기 제작에 필수인 재료", 泰文="วัสดุจำเป็นหลอมอาวุธวิเศษขั้น 9" } },
            { 道具信息Type.法器10, new 语言Key(){ 简体中文="打造十阶法器的必备材料", 繁体中文="打造十階法器的必備材料", 英文="Required material to forge tier-10 artifacts", 日文="10段法器の制作に必須の素材", 韩文="10단계 법기 제작에 필수인 재료", 泰文="วัสดุจำเป็นหลอมอาวุธวิเศษขั้น 10" } },
            { 道具信息Type.法器11, new 语言Key(){ 简体中文="打造十一阶法器的必备材料", 繁体中文="打造十一階法器的必備材料", 英文="Required material to forge tier-11 artifacts", 日文="11段法器の制作に必須の素材", 韩文="11단계 법기 제작에 필수인 재료", 泰文="วัสดุจำเป็นหลอมอาวุธวิเศษขั้น 11" } },
            { 道具信息Type.法器12, new 语言Key(){ 简体中文="打造十二阶法器的必备材料", 繁体中文="打造十二階法器的必備材料", 英文="Required material to forge tier-12 artifacts", 日文="12段法器の制作に必須の素材", 韩文="12단계 법기 제작에 필수인 재료", 泰文="วัสดุจำเป็นหลอมอาวุธวิเศษขั้น 12" } },
            { 道具信息Type.法器13, new 语言Key(){ 简体中文="打造十三阶法器的必备材料", 繁体中文="打造十三階法器的必備材料", 英文="Required material to forge tier-13 artifacts", 日文="13段法器の制作に必須の素材", 韩文="13단계 법기 제작에 필수인 재료", 泰文="วัสดุจำเป็นหลอมอาวุธวิเศษขั้น 13" } },
            { 道具信息Type.法器14, new 语言Key(){ 简体中文="打造十四阶法器的必备材料", 繁体中文="打造十四階法器的必備材料", 英文="Required material to forge tier-14 artifacts", 日文="14段法器の制作に必須の素材", 韩文="14단계 법기 제작에 필수인 재료", 泰文="วัสดุจำเป็นหลอมอาวุธวิเศษขั้น 14" } },
            { 道具信息Type.法器15, new 语言Key(){ 简体中文="打造十五阶法器的必备材料", 繁体中文="打造十五階法器的必備材料", 英文="Required material to forge tier-15 artifacts", 日文="15段法器の制作に必須の素材", 韩文="15단계 법기 제작에 필수인 재료", 泰文="วัสดุจำเป็นหลอมอาวุธวิเศษขั้น 15" } },
            { 道具信息Type.法器16, new 语言Key(){ 简体中文="打造十六阶法器的必备材料", 繁体中文="打造十六階法器的必備材料", 英文="Required material to forge tier-16 artifacts", 日文="16段法器の制作に必須の素材", 韩文="16단계 법기 제작에 필수인 재료", 泰文="วัสดุจำเป็นหลอมอาวุธวิเศษขั้น 16" } },

            // 通用仙石
            { 道具信息Type.仙石1, new 语言Key(){ 简体中文="一阶仙石，可以镶嵌在法器上", 繁体中文="一階仙石，可以鑲嵌在法器上", 英文="Tier-1 immortal stone; socketable into artifacts", 日文="1段仙石。法器にはめ込める", 韩文="1단계 선석. 법기에 장착할 수 있다", 泰文="หินเซียนขั้น 1 ฝังลงอาวุธวิเศษได้" } },
            { 道具信息Type.仙石2, new 语言Key(){ 简体中文="二阶仙石，可以镶嵌在法器上", 繁体中文="二階仙石，可以鑲嵌在法器上", 英文="Tier-2 immortal stone; socketable into artifacts", 日文="2段仙石。法器にはめ込める", 韩文="2단계 선석. 법기에 장착할 수 있다", 泰文="หินเซียนขั้น 2 ฝังลงอาวุธวิเศษได้" } },
            { 道具信息Type.仙石3, new 语言Key(){ 简体中文="三阶仙石，可以镶嵌在法器上", 繁体中文="三階仙石，可以鑲嵌在法器上", 英文="Tier-3 immortal stone; socketable into artifacts", 日文="3段仙石。法器にはめ込める", 韩文="3단계 선석. 법기에 장착할 수 있다", 泰文="หินเซียนขั้น 3 ฝังลงอาวุธวิเศษได้" } },
            { 道具信息Type.仙石4, new 语言Key(){ 简体中文="四阶仙石，可以镶嵌在法器上", 繁体中文="四階仙石，可以鑲嵌在法器上", 英文="Tier-4 immortal stone; socketable into artifacts", 日文="4段仙石。法器にはめ込める", 韩文="4단계 선석. 법기에 장착할 수 있다", 泰文="หินเซียนขั้น 4 ฝังลงอาวุธวิเศษได้" } },
            { 道具信息Type.仙石5, new 语言Key(){ 简体中文="五阶仙石，可以镶嵌在法器上", 繁体中文="五階仙石，可以鑲嵌在法器上", 英文="Tier-5 immortal stone; socketable into artifacts", 日文="5段仙石。法器にはめ込める", 韩文="5단계 선석. 법기에 장착할 수 있다", 泰文="หินเซียนขั้น 5 ฝังลงอาวุธวิเศษได้" } },
            { 道具信息Type.仙石6, new 语言Key(){ 简体中文="六阶仙石，可以镶嵌在法器上", 繁体中文="六階仙石，可以鑲嵌在法器上", 英文="Tier-6 immortal stone; socketable into artifacts", 日文="6段仙石。法器にはめ込める", 韩文="6단계 선석. 법기에 장착할 수 있다", 泰文="หินเซียนขั้น 6 ฝังลงอาวุธวิเศษได้" } },
            { 道具信息Type.仙石7, new 语言Key(){ 简体中文="七阶仙石，可以镶嵌在法器上", 繁体中文="七階仙石，可以鑲嵌在法器上", 英文="Tier-7 immortal stone; socketable into artifacts", 日文="7段仙石。法器にはめ込める", 韩文="7단계 선석. 법기에 장착할 수 있다", 泰文="หินเซียนขั้น 7 ฝังลงอาวุธวิเศษได้" } },
            { 道具信息Type.仙石8, new 语言Key(){ 简体中文="八阶仙石，可以镶嵌在法器上", 繁体中文="八階仙石，可以鑲嵌在法器上", 英文="Tier-8 immortal stone; socketable into artifacts", 日文="8段仙石。法器にはめ込める", 韩文="8단계 선석. 법기에 장착할 수 있다", 泰文="หินเซียนขั้น 8 ฝังลงอาวุธวิเศษได้" } },
            { 道具信息Type.仙石9, new 语言Key(){ 简体中文="九阶仙石，可以镶嵌在法器上", 繁体中文="九階仙石，可以鑲嵌在法器上", 英文="Tier-9 immortal stone; socketable into artifacts", 日文="9段仙石。法器にはめ込める", 韩文="9단계 선석. 법기에 장착할 수 있다", 泰文="หินเซียนขั้น 9 ฝังลงอาวุธวิเศษได้" } },
            { 道具信息Type.仙石10, new 语言Key(){ 简体中文="十阶仙石，可以镶嵌在法器上", 繁体中文="十階仙石，可以鑲嵌在法器上", 英文="Tier-10 immortal stone; socketable into artifacts", 日文="10段仙石。法器にはめ込める", 韩文="10단계 선석. 법기에 장착할 수 있다", 泰文="หินเซียนขั้น 10 ฝังลงอาวุธวิเศษได้" } },
            { 道具信息Type.仙石11, new 语言Key(){ 简体中文="十一阶仙石，可以镶嵌在法器上", 繁体中文="十一階仙石，可以鑲嵌在法器上", 英文="Tier-11 immortal stone; socketable into artifacts", 日文="11段仙石。法器にはめ込める", 韩文="11단계 선석. 법기에 장착할 수 있다", 泰文="หินเซียนขั้น 11 ฝังลงอาวุธวิเศษได้" } },
            { 道具信息Type.仙石12, new 语言Key(){ 简体中文="十二阶仙石，可以镶嵌在法器上", 繁体中文="十二階仙石，可以鑲嵌在法器上", 英文="Tier-12 immortal stone; socketable into artifacts", 日文="12段仙石。法器にはめ込める", 韩文="12단계 선석. 법기에 장착할 수 있다", 泰文="หินเซียนขั้น 12 ฝังลงอาวุธวิเศษได้" } },
            { 道具信息Type.仙石13, new 语言Key(){ 简体中文="十三阶仙石，可以镶嵌在法器上", 繁体中文="十三階仙石，可以鑲嵌在法器上", 英文="Tier-13 immortal stone; socketable into artifacts", 日文="13段仙石。法器にはめ込める", 韩文="13단계 선석. 법기에 장착할 수 있다", 泰文="หินเซียนขั้น 13 ฝังลงอาวุธวิเศษได้" } },
            { 道具信息Type.仙石14, new 语言Key(){ 简体中文="十四阶仙石，可以镶嵌在法器上", 繁体中文="十四階仙石，可以鑲嵌在法器上", 英文="Tier-14 immortal stone; socketable into artifacts", 日文="14段仙石。法器にはめ込める", 韩文="14단계 선석. 법기에 장착할 수 있다", 泰文="หินเซียนขั้น 14 ฝังลงอาวุธวิเศษได้" } },
            { 道具信息Type.仙石15, new 语言Key(){ 简体中文="十五阶仙石，可以镶嵌在法器上", 繁体中文="十五階仙石，可以鑲嵌在法器上", 英文="Tier-15 immortal stone; socketable into artifacts", 日文="15段仙石。法器にはめ込める", 韩文="15단계 선석. 법기에 장착할 수 있다", 泰文="หินเซียนขั้น 15 ฝังลงอาวุธวิเศษได้" } },
            { 道具信息Type.仙石16, new 语言Key(){ 简体中文="十六阶仙石，可以镶嵌在法器上", 繁体中文="十六階仙石，可以鑲嵌在法器上", 英文="Tier-16 immortal stone; socketable into artifacts", 日文="16段仙石。法器にはめ込める", 韩文="16단계 선석. 법기에 장착할 수 있다", 泰文="หินเซียนขั้น 16 ฝังลงอาวุธวิเศษได้" } },
        };

        private static readonly Dictionary<语言Type, Dictionary<道具信息Type, string>> 多语言道具用途InfoDic缓存
            = new Dictionary<语言Type, Dictionary<道具信息Type, string>>();

        /// <summary>道具用途描述：按当前语言返回；简中直接返回原表，其他语言构建后缓存。</summary>
        public static Dictionary<道具信息Type, string> 多语言道具用途InfoDic
        {
            get
            {
                var lang = PlayerData.S.当前语言;
                if (lang == 语言Type.简体中文) return 道具用途InfoDic;
                if (!多语言道具用途InfoDic缓存.TryGetValue(lang, out var dict))
                {
                    dict = new Dictionary<道具信息Type, string>();
                    foreach (var kv in 道具用途InfoDic)
                    {
                        string 文本 = kv.Value;
                        if (道具用途Info多语言原文.TryGetValue(kv.Key, out var key) && key != null)
                        {
                            string 译文 = 取多语言Prop(key);
                            if (!string.IsNullOrEmpty(译文)) 文本 = 译文;
                        }
                        dict[kv.Key] = 文本;
                    }
                    多语言道具用途InfoDic缓存[lang] = dict;
                }
                return dict;
            }
        }

        // ===== 道具来源 多语言原文（覆盖 道具来源InfoDic 的全部 key，作为翻译依据）=====
        private static readonly Dictionary<道具信息Type, 语言Key> 道具来源Info多语言原文 = new Dictionary<道具信息Type, 语言Key>()
        {
            { 道具信息Type.None, new 语言Key(){ 简体中文="无", 繁体中文="無", 英文="None", 日文="なし", 韩文="없음", 泰文="ไม่มี" } },
            { 道具信息Type.功德, new 语言Key(){ 简体中文="在道场的领主府升级功德碑,按道年时间获得", 繁体中文="在道場的領主府升級功德碑,按道年時間獲得", 英文="Upgrade the Merit Stele in the Dojo; gained over Dao years", 日文="道場の領主府で功徳碑を強化。道年時間で獲得", 韩文="도량 영주부에서 공덕비 강화. 도년 시간으로 획득", 泰文="อัปเกรดศิลาบุญที่จวนเจ้าเมืองสำนักเต๋า ได้ตามปีเต๋า" } },
            { 道具信息Type.头盔锻造石, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },
            { 道具信息Type.射手经验值, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },
            { 道具信息Type.戒指锻造石, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },
            { 道具信息Type.战士经验值, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },
            { 道具信息Type.护手锻造石, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },
            { 道具信息Type.招募卷, new 语言Key(){ 简体中文="主线关卡掉落,每个关卡固定掉落2", 繁体中文="主線關卡掉落,每個關卡固定掉落2", 英文="Main stage drop; 2 fixed per stage", 日文="メインステージでドロップ。各ステージ固定2個", 韩文="메인 스테이지 드롭. 스테이지마다 고정 2개", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก ด่านละคงที่ 2 ชิ้น" } },
            { 道具信息Type.控制经验值, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },
            { 道具信息Type.法师经验值, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },
            { 道具信息Type.洗练石, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },
            { 道具信息Type.灵魂, new 语言Key(){ 简体中文="所有关卡掉落", 繁体中文="所有關卡掉落", 英文="Drops from all stages", 日文="すべてのステージでドロップ", 韩文="모든 스테이지에서 드롭", 泰文="ดรอปจากทุกด่าน" } },
            { 道具信息Type.灵石, new 语言Key(){ 简体中文="灵矿场获得", 繁体中文="靈礦場獲得", 英文="Obtained from the Spirit Mine", 日文="霊鉱場で入手", 韩文="영광장에서 획득", 泰文="ได้จากเหมืองวิญญาณ" } },
            { 道具信息Type.衣服锻造石, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },
            { 道具信息Type.辅助经验值, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },
            { 道具信息Type.鞋子锻造石, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },
            { 道具信息Type.项链锻造石, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },
            { 道具信息Type.高级招募卷, new 语言Key(){ 简体中文="主线关卡掉落,基础10%掉落", 繁体中文="主線關卡掉落,基礎10%掉落", 英文="Main stage drop; base 10% rate", 日文="メインステージでドロップ。基礎10%の確率", 韩文="메인 스테이지 드롭. 기본 10% 확률", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก อัตราพื้นฐาน 10%" } },

            { 道具信息Type.功法经验, new 语言Key(){ 简体中文="分解功法获得", 繁体中文="分解功法獲得", 英文="Obtained by dismantling arts", 日文="功法を分解して入手", 韩文="공법을 분해해 획득", 泰文="ได้จากการหลอมวิชา" } },
            { 道具信息Type.法器粉尘, new 语言Key(){ 简体中文="分解法器获得", 繁体中文="分解法器獲得", 英文="Obtained by dismantling artifacts", 日文="法器を分解して入手", 韩文="법기를 분해해 획득", 泰文="ได้จากการหลอมอาวุธวิเศษ" } },
            { 道具信息Type.仙石精华, new 语言Key(){ 简体中文="分解仙石获得", 繁体中文="分解仙石獲得", 英文="Obtained by dismantling immortal stones", 日文="仙石を分解して入手", 韩文="선석을 분해해 획득", 泰文="ได้จากการหลอมหินเซียน" } },
            { 道具信息Type.符箓, new 语言Key(){ 简体中文="分解符文获得", 繁体中文="分解符文獲得", 英文="Obtained by dismantling runes", 日文="符文を分解して入手", 韩文="룬을 분해해 획득", 泰文="ได้จากการหลอมรูน" } },
            { 道具信息Type.矿石, new 语言Key(){ 简体中文="在道场的领主府升级矿洞,按道年时间获得", 繁体中文="在道場的領主府升級礦洞,按道年時間獲得", 英文="Upgrade the Ore Cave in the Dojo; gained over Dao years", 日文="道場の領主府で鉱洞を強化。道年時間で獲得", 韩文="도량 영주부에서 광동 강화. 도년 시간으로 획득", 泰文="อัปเกรดถ้ำแร่ที่จวนเจ้าเมืองสำนักเต๋า ได้ตามปีเต๋า" } },
            { 道具信息Type.玄铁, new 语言Key(){ 简体中文="在道场的领主府升级玄铁洞,按道年时间获得", 繁体中文="在道場的領主府升級玄鐵洞,按道年時間獲得", 英文="Upgrade the Mystic Iron Cave in the Dojo; gained over Dao years", 日文="道場の領主府で玄鉄洞を強化。道年時間で獲得", 韩文="도량 영주부에서 현철동 강화. 도년 시간으로 획득", 泰文="อัปเกรดถ้ำเหล็กวิเศษที่จวนเจ้าเมืองสำนักเต๋า ได้ตามปีเต๋า" } },
            { 道具信息Type.玉髓, new 语言Key(){ 简体中文="在道场的领主府升级地脉,按道年时间获得", 繁体中文="在道場的領主府升級地脈,按道年時間獲得", 英文="Upgrade the Leyline in the Dojo; gained over Dao years", 日文="道場の領主府で地脈を強化。道年時間で獲得", 韩文="도량 영주부에서 지맥 강화. 도년 시간으로 획득", 泰文="อัปเกรดเลย์ไลน์ที่จวนเจ้าเมืองสำนักเต๋า ได้ตามปีเต๋า" } },

            { 道具信息Type.轮回石, new 语言Key(){ 简体中文="所有关卡所得", 繁体中文="所有關卡所得", 英文="Obtained in all stages", 日文="すべてのステージで入手", 韩文="모든 스테이지에서 획득", 泰文="ได้จากทุกด่าน" } },
            { 道具信息Type.血晶, new 语言Key(){ 简体中文="分解灵兽获得", 繁体中文="分解靈獸獲得", 英文="Obtained by dismantling spirit beasts", 日文="霊獣を分解して入手", 韩文="영수를 분해해 획득", 泰文="ได้จากการหลอมอสูรวิญญาณ" } },

            { 道具信息Type.须弥气运, new 语言Key(){ 简体中文="须弥宫关卡掉落", 繁体中文="須彌宮關卡掉落", 英文="Sumeru Palace stage drop", 日文="須弥宮ステージでドロップ", 韩文="수미궁 스테이지에서 드롭", 泰文="ดรอปจากด่านวังสุเมรุ" } },
            { 道具信息Type.娲皇气运, new 语言Key(){ 简体中文="娲皇宫关卡掉落", 繁体中文="媧皇宮關卡掉落", 英文="Nuwa Palace stage drop", 日文="媧皇宮ステージでドロップ", 韩文="와황궁 스테이지에서 드롭", 泰文="ดรอปจากด่านวังหนี่วาหวง" } },
            { 道具信息Type.八景气运, new 语言Key(){ 简体中文="八景宫关卡掉落", 繁体中文="八景宮關卡掉落", 英文="Bajing Palace stage drop", 日文="八景宮ステージでドロップ", 韩文="팔경궁 스테이지에서 드롭", 泰文="ดรอปจากด่านวังแปดทิวทัศน์" } },
            { 道具信息Type.玉虚气运, new 语言Key(){ 简体中文="玉虚宫关卡掉落", 繁体中文="玉虛宮關卡掉落", 英文="Yuxu Palace stage drop", 日文="玉虚宮ステージでドロップ", 韩文="옥허궁 스테이지에서 드롭", 泰文="ดรอปจากด่านวังอวี้ซวี" } },
            { 道具信息Type.碧游气运, new 语言Key(){ 简体中文="碧游宫关卡掉落", 繁体中文="碧遊宮關卡掉落", 英文="Biyou Palace stage drop", 日文="碧遊宮ステージでドロップ", 韩文="벽유궁 스테이지에서 드롭", 泰文="ดรอปจากด่านวังปี้โหยว" } },
            { 道具信息Type.锻造石, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },
            { 道具信息Type.职业经验, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },

            // 通用法器
            { 道具信息Type.法器1, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },
            { 道具信息Type.法器2, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },
            { 道具信息Type.法器3, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },
            { 道具信息Type.法器4, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },
            { 道具信息Type.法器5, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },
            { 道具信息Type.法器6, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },
            { 道具信息Type.法器7, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },
            { 道具信息Type.法器8, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },
            { 道具信息Type.法器9, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },
            { 道具信息Type.法器10, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },
            { 道具信息Type.法器11, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },
            { 道具信息Type.法器12, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },
            { 道具信息Type.法器13, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },
            { 道具信息Type.法器14, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },
            { 道具信息Type.法器15, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },
            { 道具信息Type.法器16, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },

            // 通用仙石
            { 道具信息Type.仙石1, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },
            { 道具信息Type.仙石2, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },
            { 道具信息Type.仙石3, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },
            { 道具信息Type.仙石4, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },
            { 道具信息Type.仙石5, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },
            { 道具信息Type.仙石6, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },
            { 道具信息Type.仙石7, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },
            { 道具信息Type.仙石8, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },
            { 道具信息Type.仙石9, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },
            { 道具信息Type.仙石10, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },
            { 道具信息Type.仙石11, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },
            { 道具信息Type.仙石12, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },
            { 道具信息Type.仙石13, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },
            { 道具信息Type.仙石14, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },
            { 道具信息Type.仙石15, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },
            { 道具信息Type.仙石16, new 语言Key(){ 简体中文="主线关卡掉落", 繁体中文="主線關卡掉落", 英文="Main stage drop", 日文="メインステージでドロップ", 韩文="메인 스테이지에서 드롭", 泰文="ดรอปจากด่านเนื้อเรื่องหลัก" } },
        };

        private static readonly Dictionary<语言Type, Dictionary<道具信息Type, string>> 多语言道具来源InfoDic缓存
            = new Dictionary<语言Type, Dictionary<道具信息Type, string>>();

        /// <summary>道具来源描述：按当前语言返回；简中直接返回原表，其他语言构建后缓存。</summary>
        public static Dictionary<道具信息Type, string> 多语言道具来源InfoDic
        {
            get
            {
                var lang = PlayerData.S.当前语言;
                if (lang == 语言Type.简体中文) return 道具来源InfoDic;
                if (!多语言道具来源InfoDic缓存.TryGetValue(lang, out var dict))
                {
                    dict = new Dictionary<道具信息Type, string>();
                    foreach (var kv in 道具来源InfoDic)
                    {
                        string 文本 = kv.Value;
                        if (道具来源Info多语言原文.TryGetValue(kv.Key, out var key) && key != null)
                        {
                            string 译文 = 取多语言Prop(key);
                            if (!string.IsNullOrEmpty(译文)) 文本 = 译文;
                        }
                        dict[kv.Key] = 文本;
                    }
                    多语言道具来源InfoDic缓存[lang] = dict;
                }
                return dict;
            }
        }

        public static Dictionary<道具信息Type, string> 道具来源InfoDic = new Dictionary<道具信息Type, string>()
        {
            { 道具信息Type.None, "无" },
            { 道具信息Type.功德, "在道场的领主府升级功德碑,按道年时间获得" },
            { 道具信息Type.头盔锻造石, "主线关卡掉落" },
            { 道具信息Type.射手经验值, "主线关卡掉落" },
            { 道具信息Type.戒指锻造石, "主线关卡掉落" },
            { 道具信息Type.战士经验值, "主线关卡掉落" },
            { 道具信息Type.护手锻造石, "主线关卡掉落" },
            { 道具信息Type.招募卷, "主线关卡掉落,每个关卡固定掉落2" },
            { 道具信息Type.控制经验值, "主线关卡掉落" },
            { 道具信息Type.法师经验值, "主线关卡掉落" },
            { 道具信息Type.洗练石, "主线关卡掉落" },
            { 道具信息Type.灵魂, "所有关卡掉落" },
            { 道具信息Type.灵石, "灵矿场获得" },
            { 道具信息Type.衣服锻造石, "主线关卡掉落" },
            { 道具信息Type.辅助经验值, "主线关卡掉落" },
            { 道具信息Type.鞋子锻造石, "主线关卡掉落" },
            { 道具信息Type.项链锻造石, "主线关卡掉落" },
            { 道具信息Type.高级招募卷, "主线关卡掉落,基础10%掉落" },
            
            { 道具信息Type.功法经验, "分解功法获得" },
            { 道具信息Type.法器粉尘, "分解法器获得" },
            { 道具信息Type.仙石精华, "分解仙石获得" },
            { 道具信息Type.符箓, "分解符文获得" },
            { 道具信息Type.矿石, "在道场的领主府升级矿洞,按道年时间获得" },
            { 道具信息Type.玄铁, "在道场的领主府升级玄铁洞,按道年时间获得" },
            { 道具信息Type.玉髓, "在道场的领主府升级地脉,按道年时间获得" },

            // 法器材料描述 (石1~石16, 铁1~铁16, 羽1~羽16, 砂1~砂16)
            // 通过 法器Config.Get法器材料Info() 动态获取，不再在此字典中硬编码

            { 道具信息Type.轮回石, "所有关卡所得" },
            { 道具信息Type.血晶, "分解灵兽获得" },
            
            { 道具信息Type.须弥气运, "须弥宫关卡掉落" },
            { 道具信息Type.娲皇气运, "娲皇宫关卡掉落" },
            { 道具信息Type.八景气运, "八景宫关卡掉落" },
            { 道具信息Type.玉虚气运, "玉虚宫关卡掉落," },
            { 道具信息Type.碧游气运, "碧游宫关卡掉落" },
            { 道具信息Type.锻造石, "主线关卡掉落" },
            { 道具信息Type.职业经验, "主线关卡掉落" },

            // 通用法器
            { 道具信息Type.法器1, "主线关卡掉落" },
            { 道具信息Type.法器2, "主线关卡掉落" },
            { 道具信息Type.法器3, "主线关卡掉落" },
            { 道具信息Type.法器4, "主线关卡掉落" },
            { 道具信息Type.法器5, "主线关卡掉落" },
            { 道具信息Type.法器6, "主线关卡掉落" },
            { 道具信息Type.法器7, "主线关卡掉落" },
            { 道具信息Type.法器8, "主线关卡掉落" },
            { 道具信息Type.法器9, "主线关卡掉落" },
            { 道具信息Type.法器10, "主线关卡掉落" },
            { 道具信息Type.法器11, "主线关卡掉落" },
            { 道具信息Type.法器12, "主线关卡掉落" },
            { 道具信息Type.法器13, "主线关卡掉落" },
            { 道具信息Type.法器14, "主线关卡掉落" },
            { 道具信息Type.法器15, "主线关卡掉落" },
            { 道具信息Type.法器16, "主线关卡掉落" },
            // 通用仙石
            { 道具信息Type.仙石1, "主线关卡掉落" },
            { 道具信息Type.仙石2, "主线关卡掉落" },
            { 道具信息Type.仙石3, "主线关卡掉落" },
            { 道具信息Type.仙石4, "主线关卡掉落" },
            { 道具信息Type.仙石5, "主线关卡掉落" },
            { 道具信息Type.仙石6, "主线关卡掉落" },
            { 道具信息Type.仙石7, "主线关卡掉落" },
            { 道具信息Type.仙石8, "主线关卡掉落" },
            { 道具信息Type.仙石9, "主线关卡掉落" },
            { 道具信息Type.仙石10, "主线关卡掉落" },
            { 道具信息Type.仙石11, "主线关卡掉落" },
            { 道具信息Type.仙石12, "主线关卡掉落" },
            { 道具信息Type.仙石13, "主线关卡掉落" },
            { 道具信息Type.仙石14, "主线关卡掉落" },
            { 道具信息Type.仙石15, "主线关卡掉落" },
            { 道具信息Type.仙石16, "主线关卡掉落" },
        };
        
        public static Dictionary<道具信息Type, string> 道具信息InfoDic = new Dictionary<道具信息Type, string>()
        {
            { 道具信息Type.None, "无" },
            { 道具信息Type.功德, "突破境界时不可或缺的核心材料,在领主府升级功德碑可以加速生成" },
            { 道具信息Type.头盔锻造石, "用于升级头盔装备的必备锻造材料,主线关卡掉落" },
            { 道具信息Type.射手经验值, "提升射手英雄星级等级的关键材料,主线关卡掉落" },
            { 道具信息Type.戒指锻造石, "用于升级戒指装备的必备锻造材料,主线关卡掉落" },
            { 道具信息Type.战士经验值, "提升战士英雄星级等级的关键材料,主线关卡掉落" },
            { 道具信息Type.护手锻造石, "用于升级护手装备的必备锻造材料,主线关卡掉落" },
            { 道具信息Type.招募卷, "用于招募普通英雄的必备消耗品,主线关卡掉落" },
            { 道具信息Type.控制经验值, "提升控制英雄星级等级的关键材料,主线关卡掉落" },
            { 道具信息Type.法师经验值, "提升法师英雄星级等级的关键材料,主线关卡掉落" },
            { 道具信息Type.洗练石, "用于洗练重置装备附加词条的核心材料,主线关卡掉落" },
            { 道具信息Type.灵魂, "升级灵矿场的关键材料,所有关卡掉落" },
            { 道具信息Type.灵石, "用途广泛,洪荒世界的通用货币" },
            { 道具信息Type.衣服锻造石, "用于升级衣服装备的必备锻造材料,主线关卡掉落" },
            { 道具信息Type.辅助经验值, "提升辅助英雄星级等级的关键材料,主线关卡掉落" },
            { 道具信息Type.鞋子锻造石, "用于升级鞋子装备的必备锻造材料,主线关卡掉落" },
            { 道具信息Type.项链锻造石, "用于升级项链装备的必备锻造材料,主线关卡掉落" },
            { 道具信息Type.高级招募卷, "用于招募高级稀有英雄的珍贵消耗品,所有关卡掉落,基础10%掉率" },
            { 道具信息Type.道宝紫, "随机获得一件天品品质的道宝,在道宝界面查看" },
            { 道具信息Type.道宝橙, "随机获得一件宇品品质的道宝,在道宝界面查看" },
            { 道具信息Type.道宝粉, "随机获得一件宙品品质的道宝,在道宝界面查看" },
            { 道具信息Type.道宝红, "随机获得一件洪品品质的道宝,在道宝界面查看" },
            { 道具信息Type.道宝彩, "随机获得一件荒品品质的道宝,在道宝界面查看" },
            { 道具信息Type.灵药白, "随机获得一件黄品品质的灵药,炼制丹药所需" },
            { 道具信息Type.灵药绿, "随机获得一件玄品品质的灵药,炼制丹药所需" },
            { 道具信息Type.灵药蓝, "随机获得一件地品品质的灵药,炼制丹药所需" },
            { 道具信息Type.灵药紫, "随机获得一件天品品质的灵药,炼制丹药所需" },
            { 道具信息Type.灵药橙, "随机获得一件宇品品质的灵药,炼制丹药所需" },
            { 道具信息Type.灵药粉, "随机获得一件宙品品质的灵药,炼制丹药所需" },
            { 道具信息Type.灵药红, "随机获得一件洪品品质的灵药,炼制丹药所需" },
            { 道具信息Type.灵药彩, "随机获得一件荒品品质的灵药,炼制丹药所需" },
            { 道具信息Type.法则橙, "随机获得一件宇品品质的法则" },
            { 道具信息Type.法则粉, "随机获得一件宙品品质的法则" },
            { 道具信息Type.法则红, "随机获得一件洪品品质的法则" },
            { 道具信息Type.法则彩, "随机获得一件荒品品质的法则" },
            { 道具信息Type.城墙紫, "随机获得一件天品品质的城墙法宝" },
            { 道具信息Type.城墙橙, "随机获得一件宇品品质的城墙法宝" },
            { 道具信息Type.城墙粉, "随机获得一件宙品品质的城墙法宝" },
            { 道具信息Type.城墙红, "随机获得一件洪品品质的城墙法宝" },
            { 道具信息Type.城墙彩, "随机获得一件荒品品质的城墙法宝" },
            
            { 道具信息Type.力之法则, "提升盘古法则等级的关键材料" },
            { 道具信息Type.禁之法则, "提升琼霄法则等级的关键材料" },
            { 道具信息Type.鸿蒙法则, "提升鸿钧法则等级的关键材料" },
            { 道具信息Type.冰之法则, "提升碧霄法则等级的关键材料" },
            { 道具信息Type.剑之法则, "提升云霄法则等级的关键材料" },
            { 道具信息Type.原始法则, "提升原始法则等级的关键材料"},
            { 道具信息Type.日之法则, "提升羲和法则等级的关键材料" },
            { 道具信息Type.月之法则, "提升常羲法则等级的关键材料" },
            { 道具信息Type.火之法则, "提升哪吒法则等级的关键材料" },
            { 道具信息Type.箭之法则, "提升后羿法则等级的关键材料" },
            { 道具信息Type.道之法则, "提升老子法则等级的关键材料" },
            { 道具信息Type.斗之法则, "提升孙悟空法则等级的关键材料" },
            { 道具信息Type.诛仙法则, "提升通天法则等级的关键材料" },
            { 道具信息Type.造化法则, "提升女娲法则等级的关键材料" },
            { 道具信息Type.功法经验, "提升英雄功法等级的关键材料" },
            { 道具信息Type.法器粉尘, "洗练法器词条的关键材料,分解法器获得" },
            { 道具信息Type.仙石精华, "重铸仙石的关键材料,分解仙石获得" },
            { 道具信息Type.符箓, "符文洗练需要的关键材料,分解符文获得" },
            { 道具信息Type.矿石, "升级道场建筑的关键材料" },
            { 道具信息Type.玄铁, "升级道场建筑的关键材料" },
            { 道具信息Type.玉髓, "升级道场建筑的关键材料" },

            // 法器材料描述 (石1~石16, 铁1~铁16, 羽1~羽16, 砂1~砂16)
            // 通过 法器Config.Get法器材料Info() 动态获取，不再在此字典中硬编码

            { 道具信息Type.轮回石, "轮回转世的关键材料,主线,符文,神物关卡掉落,三十三重天100层掉落2,300层3,600层4,1000层5,后续每1000层+1" },
            { 道具信息Type.血晶, "灵兽洗髓和进化的关键材料,分解灵兽获得" },
            
            { 道具信息Type.须弥气运, "须弥宫气运之力,须弥宫获得,可兑换气运秘宝" },
            { 道具信息Type.娲皇气运, "须弥宫气运之力,娲皇宫获得,可兑换气运秘宝" },
            { 道具信息Type.八景气运, "须弥宫气运之力,八景宫获得,可兑换气运秘宝" },
            { 道具信息Type.玉虚气运, "须弥宫气运之力,玉虚宫获得,可兑换气运秘宝" },
            { 道具信息Type.碧游气运, "须弥宫气运之力,碧游宫获得,可兑换气运秘宝" },
            { 道具信息Type.锻造石, "领主装备锻造石,可用来强化领主装备" },
            { 道具信息Type.职业经验, "提升英雄境界的必须物品" },

            // 通用法器
            { 道具信息Type.法器1, "一阶法器材料，可以用来打造一阶法器" },
            { 道具信息Type.法器2, "二阶法器材料，可以用来打造二阶法器" },
            { 道具信息Type.法器3, "三阶法器材料，可以用来打造三阶法器" },
            { 道具信息Type.法器4, "四阶法器材料，可以用来打造四阶法器" },
            { 道具信息Type.法器5, "五阶法器材料，可以用来打造五阶法器" },
            { 道具信息Type.法器6, "六阶法器材料，可以用来打造六阶法器" },
            { 道具信息Type.法器7, "七阶法器材料，可以用来打造七阶法器" },
            { 道具信息Type.法器8, "八阶法器材料，可以用来打造八阶法器" },
            { 道具信息Type.法器9, "九阶法器材料，可以用来打造九阶法器" },
            { 道具信息Type.法器10, "十阶法器材料，可以用来打造十阶法器" },
            { 道具信息Type.法器11, "十一阶法器材料，可以用来打造十一阶法器" },
            { 道具信息Type.法器12, "十二阶法器材料，可以用来打造十二阶法器" },
            { 道具信息Type.法器13, "十三阶法器材料，可以用来打造十三阶法器" },
            { 道具信息Type.法器14, "十四阶法器材料，可以用来打造十四阶法器" },
            { 道具信息Type.法器15, "十五阶法器材料，可以用来打造十五阶法器" },
            { 道具信息Type.法器16, "十六阶法器材料，可以用来打造十六阶法器" },
            // 通用仙石
            { 道具信息Type.仙石1, "一阶仙石，可以镶嵌在法器上" },
            { 道具信息Type.仙石2, "二阶仙石，可以镶嵌在法器上" },
            { 道具信息Type.仙石3, "三阶仙石，可以镶嵌在法器上" },
            { 道具信息Type.仙石4, "四阶仙石，可以镶嵌在法器上" },
            { 道具信息Type.仙石5, "五阶仙石，可以镶嵌在法器上" },
            { 道具信息Type.仙石6, "六阶仙石，可以镶嵌在法器上" },
            { 道具信息Type.仙石7, "七阶仙石，可以镶嵌在法器上" },
            { 道具信息Type.仙石8, "八阶仙石，可以镶嵌在法器上" },
            { 道具信息Type.仙石9, "九阶仙石，可以镶嵌在法器上" },
            { 道具信息Type.仙石10, "十阶仙石，可以镶嵌在法器上" },
            { 道具信息Type.仙石11, "十一阶仙石，可以镶嵌在法器上" },
            { 道具信息Type.仙石12, "十二阶仙石，可以镶嵌在法器上" },
            { 道具信息Type.仙石13, "十三阶仙石，可以镶嵌在法器上" },
            { 道具信息Type.仙石14, "十四阶仙石，可以镶嵌在法器上" },
            { 道具信息Type.仙石15, "十五阶仙石，可以镶嵌在法器上" },
            { 道具信息Type.仙石16, "十六阶仙石，可以镶嵌在法器上" },
        };

        private static readonly Dictionary<语言Type, Dictionary<QualityType, string>> 多语言QualityNameDic缓存
            = new Dictionary<语言Type, Dictionary<QualityType, string>>();

        /// <summary>品质名：按当前语言即时返回；简中直接返回原表，其他语言构建后缓存。</summary>
        public static Dictionary<QualityType, string> 多语言QualityNameDic
        {
            get
            {
                var lang = PlayerData.S.当前语言;
                if (lang == 语言Type.简体中文) return QualityNameDic;
                if (!多语言QualityNameDic缓存.TryGetValue(lang, out var dict))
                {
                    dict = new Dictionary<QualityType, string>();
                    foreach (var kv in QualityNameDic)
                        dict[kv.Key] = 多语言Config.Get多语言品质(kv.Key);
                    多语言QualityNameDic缓存[lang] = dict;
                }
                return dict;
            }
        }

        public static Dictionary<QualityType, string> QualityNameDic = new Dictionary<QualityType, string>()
        {
            { QualityType.黄品, "黄品" },
            { QualityType.玄品, "玄品" },
            { QualityType.地品, "地品" },
            { QualityType.天品, "天品" },
            { QualityType.宇品, "宇品" },
            { QualityType.宙品, "宙品" },
            { QualityType.洪品, "洪品" },
            { QualityType.荒品, "荒品" }
        };
        public static Sprite GetPropSprite(PropType propType)
        {
            switch (propType)
            {
                // 基础道具
                case PropType.功法经验:
                    return ResourcesConfig.功法经验;
                case PropType.仙石精华:
                    return ResourcesConfig.仙石精华;
                case PropType.符箓:
                    return ResourcesConfig.符箓;
                case PropType.矿石:
                    return ResourcesConfig.矿石;
                case PropType.玄铁:
                    return ResourcesConfig.玄铁;
                case PropType.玉髓:
                    return ResourcesConfig.玉髓;
                case PropType.石1:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.石, 1);
                case PropType.石2:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.石, 2);
                case PropType.石3:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.石, 3);
                case PropType.石4:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.石, 4);
                case PropType.石5:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.石, 5);
                case PropType.石6:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.石, 6);
                case PropType.石7:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.石, 7);
                case PropType.石8:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.石, 8);
                case PropType.石9:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.石, 9);
                case PropType.石10:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.石, 10);
                case PropType.石11:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.石, 11);
                case PropType.石12:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.石, 12);
                case PropType.石13:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.石, 13);
                case PropType.石14:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.石, 14);
                case PropType.石15:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.石, 15);
                case PropType.石16:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.石, 16);

                case PropType.铁1:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.铁, 1);
                case PropType.铁2:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.铁, 2);
                case PropType.铁3:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.铁, 3);
                case PropType.铁4:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.铁, 4);
                case PropType.铁5:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.铁, 5);
                case PropType.铁6:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.铁, 6);
                case PropType.铁7:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.铁, 7);
                case PropType.铁8:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.铁, 8);
                case PropType.铁9:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.铁, 9);
                case PropType.铁10:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.铁, 10);
                case PropType.铁11:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.铁, 11);
                case PropType.铁12:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.铁, 12);
                case PropType.铁13:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.铁, 13);
                case PropType.铁14:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.铁, 14);
                case PropType.铁15:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.铁, 15);
                case PropType.铁16:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.铁, 16);

                case PropType.羽1:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.羽, 1);
                case PropType.羽2:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.羽, 2);
                case PropType.羽3:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.羽, 3);
                case PropType.羽4:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.羽, 4);
                case PropType.羽5:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.羽, 5);
                case PropType.羽6:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.羽, 6);
                case PropType.羽7:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.羽, 7);
                case PropType.羽8:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.羽, 8);
                case PropType.羽9:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.羽, 9);
                case PropType.羽10:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.羽, 10);
                case PropType.羽11:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.羽, 11);
                case PropType.羽12:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.羽, 12);
                case PropType.羽13:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.羽, 13);
                case PropType.羽14:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.羽, 14);
                case PropType.羽15:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.羽, 15);
                case PropType.羽16:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.羽, 16);

                case PropType.砂1:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.砂, 1);
                case PropType.砂2:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.砂, 2);
                case PropType.砂3:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.砂, 3);
                case PropType.砂4:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.砂, 4);
                case PropType.砂5:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.砂, 5);
                case PropType.砂6:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.砂, 6);
                case PropType.砂7:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.砂, 7);
                case PropType.砂8:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.砂, 8);
                case PropType.砂9:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.砂, 9);
                case PropType.砂10:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.砂, 10);
                case PropType.砂11:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.砂, 11);
                case PropType.砂12:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.砂, 12);
                case PropType.砂13:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.砂, 13);
                case PropType.砂14:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.砂, 14);
                case PropType.砂15:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.砂, 15);
                case PropType.砂16:
                    return ResourcesConfig.Get法器材料Sprite(法器材料Type.砂, 16);

                case PropType.轮回石:
                    return ResourcesConfig.轮回石;
                case PropType.血晶:
                    return ResourcesConfig.血晶;
                case PropType.须弥气运:
                    return ResourcesConfig.须弥气运;
                case PropType.娲皇气运:
                    return ResourcesConfig.娲皇气运;
                case PropType.玉虚气运:
                    return ResourcesConfig.玉虚气运;
                case PropType.八景气运:
                    return ResourcesConfig.八景气运;
                case PropType.碧游气运:
                    return ResourcesConfig.碧游气运;
                case PropType.锻造石:
                    return ResourcesConfig.锻造石;
                case PropType.职业经验:
                    return ResourcesConfig.职业经验;
                case PropType.法器粉尘:
                    return ResourcesConfig.法器粉尘;
                case PropType.全职业经验值:
                    return ResourcesConfig.全职业经验值;
                case PropType.功德:
                    return ResourcesConfig.功德;
                case PropType.头盔锻造石:
                    return ResourcesConfig.头盔锻造石;
                case PropType.射手经验值:
                    return ResourcesConfig.射手经验值;
                case PropType.戒指锻造石:
                    return ResourcesConfig.戒指锻造石;
                case PropType.战士经验值:
                    return ResourcesConfig.战士经验值;
                case PropType.护手锻造石:
                    return ResourcesConfig.护手锻造石;
                case PropType.招募卷:
                    return ResourcesConfig.招募卷;
                case PropType.控制经验值:
                    return ResourcesConfig.控制经验值;
                case PropType.法师经验值:
                    return ResourcesConfig.法师经验值;
                case PropType.洗练石:
                    return ResourcesConfig.洗练石;
                case PropType.灵魂:
                    return ResourcesConfig.灵魂;
                case PropType.灵石:
                    return ResourcesConfig.灵石;
                case PropType.衣服锻造石:
                    return ResourcesConfig.衣服锻造石;
                case PropType.辅助经验值:
                    return ResourcesConfig.辅助经验值;
                case PropType.鞋子锻造石:
                    return ResourcesConfig.鞋子锻造石;
                case PropType.项链锻造石:
                    return ResourcesConfig.项链锻造石;
                case PropType.高级招募卷:
                    return ResourcesConfig.高级招募卷;

                // 白色品质元神 -> 对应人物 Sprite（白）
                case PropType.丹童元神:
                    return ResourcesConfig.丹童平台;
               
                case PropType.土地元神:
                    return ResourcesConfig.土地平台;
                case PropType.河伯元神:
                    return ResourcesConfig.河伯平台;
                case PropType.瑶池仙女元神:
                    return ResourcesConfig.瑶池仙女平台;
              

                // 绿色品质元神 -> 对应人物 Sprite（绿）
                case PropType.石敢当元神:
                    return ResourcesConfig.石敢当平台;
                case PropType.玄女元神:
                    return ResourcesConfig.玄女平台;
                case PropType.龟丞相元神:
                    return ResourcesConfig.龟丞相平台;
                case PropType.太白金星元神:
                    return ResourcesConfig.太白金星平台;
              

                // 蓝色品质元神 -> 对应人物 Sprite（蓝）
                case PropType.多闻天王元神:
                    return ResourcesConfig.多闻天王平台;
               
                case PropType.广目天王元神:
                    return ResourcesConfig.广目天王平台;
               
                case PropType.雷震子元神:
                    return ResourcesConfig.雷震子平台;
                case PropType.月老元神:
                    return ResourcesConfig.月老平台;

                // 紫色品质元神 -> 对应人物 Sprite（紫）
                case PropType.嫦娥元神:
                    return ResourcesConfig.嫦娥平台;
               
                case PropType.杨戬元神:
                    return ResourcesConfig.杨戬平台;
                case PropType.妲己元神:
                    return ResourcesConfig.妲己平台;
                case PropType.牛魔王元神:
                    return ResourcesConfig.牛魔王平台;

                // 橙色品质元神 -> 对应人物 Sprite（橙）
                case PropType.哪吒元神:
                    return ResourcesConfig.哪吒平台;
                case PropType.孙悟空元神:
                    return ResourcesConfig.孙悟空平台;
                
                case PropType.碧霄元神:
                    return ResourcesConfig.碧霄平台;
                case PropType.琼霄元神:
                    return ResourcesConfig.琼霄平台;

                // 粉色品质元神 -> 对应人物 Sprite（粉）
               
                case PropType.羲和元神:
                    return ResourcesConfig.羲和平台;
                case PropType.常羲元神:
                    return ResourcesConfig.常羲平台;
                case PropType.后羿元神:
                    return ResourcesConfig.后羿平台;
                case PropType.云霄元神:
                    return ResourcesConfig.云霄平台;

                // 红色品质元神 -> 对应人物 Sprite（红）
                case PropType.女娲元神:
                    return ResourcesConfig.女娲平台;
                // 彩色品质元神 -> 对应人物 Sprite（彩）
                case PropType.老子元神:
                    return ResourcesConfig.老子平台;
                case PropType.通天元神:
                    return ResourcesConfig.通天平台;
                case PropType.元始元神:
                    return ResourcesConfig.元始平台;
                case PropType.鸿钧元神:
                    return ResourcesConfig.鸿钧平台;
                case PropType.盘古元神:
                    return ResourcesConfig.盘古平台;

                // 通用法器 (1~16阶)
                case PropType.法器1:
                    return ResourcesConfig.Get通用法器材料(1);
                case PropType.法器2:
                    return ResourcesConfig.Get通用法器材料(2);
                case PropType.法器3:
                    return ResourcesConfig.Get通用法器材料(3);
                case PropType.法器4:
                    return ResourcesConfig.Get通用法器材料(4);
                case PropType.法器5:
                    return ResourcesConfig.Get通用法器材料(5);
                case PropType.法器6:
                    return ResourcesConfig.Get通用法器材料(6);
                case PropType.法器7:
                    return ResourcesConfig.Get通用法器材料(7);
                case PropType.法器8:
                    return ResourcesConfig.Get通用法器材料(8);
                case PropType.法器9:
                    return ResourcesConfig.Get通用法器材料(9);
                case PropType.法器10:
                    return ResourcesConfig.Get通用法器材料(10);
                case PropType.法器11:
                    return ResourcesConfig.Get通用法器材料(11);
                case PropType.法器12:
                    return ResourcesConfig.Get通用法器材料(12);
                case PropType.法器13:
                    return ResourcesConfig.Get通用法器材料(13);
                case PropType.法器14:
                    return ResourcesConfig.Get通用法器材料(14);
                case PropType.法器15:
                    return ResourcesConfig.Get通用法器材料(15);
                case PropType.法器16:
                    return ResourcesConfig.Get通用法器材料(16);

                // 通用仙石 (1~16阶)
                case PropType.仙石1:
                    return ResourcesConfig.Get通用仙石(1);
                case PropType.仙石2:
                    return ResourcesConfig.Get通用仙石(2);
                case PropType.仙石3:
                    return ResourcesConfig.Get通用仙石(3);
                case PropType.仙石4:
                    return ResourcesConfig.Get通用仙石(4);
                case PropType.仙石5:
                    return ResourcesConfig.Get通用仙石(5);
                case PropType.仙石6:
                    return ResourcesConfig.Get通用仙石(6);
                case PropType.仙石7:
                    return ResourcesConfig.Get通用仙石(7);
                case PropType.仙石8:
                    return ResourcesConfig.Get通用仙石(8);
                case PropType.仙石9:
                    return ResourcesConfig.Get通用仙石(9);
                case PropType.仙石10:
                    return ResourcesConfig.Get通用仙石(10);
                case PropType.仙石11:
                    return ResourcesConfig.Get通用仙石(11);
                case PropType.仙石12:
                    return ResourcesConfig.Get通用仙石(12);
                case PropType.仙石13:
                    return ResourcesConfig.Get通用仙石(13);
                case PropType.仙石14:
                    return ResourcesConfig.Get通用仙石(14);
                case PropType.仙石15:
                    return ResourcesConfig.Get通用仙石(15);
                case PropType.仙石16:
                    return ResourcesConfig.Get通用仙石(16);

                case PropType.None:
                default:
                    return null;
            }
        }

        public static Dictionary<PropType, HeroType> PropToHeroDic = new Dictionary<PropType, HeroType>()
        {
            { PropType.丹童元神, HeroType.丹童 },
            { PropType.土地元神, HeroType.土地 },
            { PropType.河伯元神, HeroType.河伯 },
            { PropType.瑶池仙女元神, HeroType.瑶池仙女 },
            { PropType.石敢当元神, HeroType.石敢当 },
            { PropType.玄女元神, HeroType.玄女 },
            { PropType.龟丞相元神, HeroType.龟丞相 },
            { PropType.太白金星元神, HeroType.太白金星 },
            { PropType.多闻天王元神, HeroType.多闻天王 },
            { PropType.广目天王元神, HeroType.广目天王 },
            { PropType.雷震子元神, HeroType.雷震子 },
            { PropType.月老元神, HeroType.月老 },
            { PropType.嫦娥元神, HeroType.嫦娥 },
            { PropType.杨戬元神, HeroType.杨戬 },
            { PropType.妲己元神, HeroType.妲己 },
            { PropType.牛魔王元神, HeroType.牛魔王 },
            { PropType.哪吒元神, HeroType.哪吒 },
            { PropType.孙悟空元神, HeroType.孙悟空 },
            { PropType.碧霄元神, HeroType.碧霄 },
            { PropType.琼霄元神, HeroType.琼霄 },
            { PropType.羲和元神, HeroType.羲和 },
            { PropType.常羲元神, HeroType.常羲 },
            { PropType.后羿元神, HeroType.后羿 },
            { PropType.云霄元神, HeroType.云霄 },
            { PropType.女娲元神, HeroType.女娲 },
            { PropType.老子元神, HeroType.老子 },
            { PropType.通天元神, HeroType.通天 },
            { PropType.元始元神, HeroType.元始 },
            { PropType.盘古元神, HeroType.盘古 },
            { PropType.鸿钧元神, HeroType.鸿钧 },

        };

        public static Dictionary<PropType, string> PropNameDic = new Dictionary<PropType, string>()
        {
            { PropType.None, "" },
            { PropType.全职业经验值, "全职业经验值" },
            { PropType.功德, "功德" },
            { PropType.头盔锻造石, "头盔锻造石" },
            { PropType.射手经验值, "射手经验值" },
            { PropType.戒指锻造石, "戒指锻造石" },
            { PropType.战士经验值, "战士经验值" },
            { PropType.护手锻造石, "护手锻造石" },
            { PropType.招募卷, "招募卷" },
            { PropType.控制经验值, "控制经验值" },
            { PropType.法师经验值, "法师经验值" },
            { PropType.洗练石, "洗练石" },
            { PropType.灵魂, "灵魂" },
            { PropType.灵石, "灵石" },
            { PropType.衣服锻造石, "衣服锻造石" },
            { PropType.辅助经验值, "辅助经验值" },
            { PropType.鞋子锻造石, "鞋子锻造石" },
            { PropType.项链锻造石, "项链锻造石" },
            { PropType.高级招募卷, "高级招募卷" },
            { PropType.丹童元神, "丹童元神" },
            { PropType.土地元神, "土地元神" },
            { PropType.河伯元神, "河伯元神" },
            { PropType.瑶池仙女元神, "瑶池仙女元神" },
            { PropType.石敢当元神, "石敢当元神" },
            { PropType.玄女元神, "玄女元神" },
            { PropType.龟丞相元神, "龟丞相元神" }, // 注意枚举中为桂承相元神
            { PropType.太白金星元神, "太白金星元神" },
            { PropType.多闻天王元神, "多闻天王元神" },
            { PropType.广目天王元神, "广目天王元神" },
            { PropType.雷震子元神, "雷震子元神" },
            { PropType.月老元神, "月老元神" },
            { PropType.嫦娥元神, "嫦娥元神" },
            { PropType.杨戬元神, "杨戬元神" },
            { PropType.妲己元神, "妲己元神" },
            { PropType.牛魔王元神, "牛魔王元神" },
            { PropType.哪吒元神, "哪吒元神" },
            { PropType.孙悟空元神, "孙悟空元神" },
            { PropType.碧霄元神, "碧霄元神" },
            { PropType.琼霄元神, "琼霄元神" },
            { PropType.羲和元神, "羲和元神" },
            { PropType.常羲元神, "常羲元神" },
            { PropType.后羿元神, "后羿元神" },
            { PropType.云霄元神, "云霄元神" },
            { PropType.女娲元神, "女娲元神" },
            { PropType.老子元神, "老子元神" },
            { PropType.通天元神, "通天元神" },
            { PropType.元始元神, "元始元神" },
            { PropType.盘古元神, "盘古元神" },
            { PropType.鸿钧元神, "鸿钧元神" },

            { PropType.鸿蒙法则, "鸿蒙法则" },
            { PropType.力之法则, "力之法则" },
            { PropType.冰之法则, "冰之法则" },
            { PropType.剑之法则, "剑之法则" },
            { PropType.原始法则, "原始法则" },
            { PropType.斗之法则, "斗之法则" },
            { PropType.日之法则, "日之法则" },
            { PropType.月之法则, "月之法则" },
            { PropType.火之法则, "火之法则" },
            { PropType.禁之法则, "禁之法则" },
            { PropType.箭之法则, "箭之法则" },
            { PropType.诛仙法则, "诛仙法则" },
            { PropType.造化法则, "造化法则" },
            { PropType.道之法则, "道之法则" },
            { PropType.功法经验, "功法经验" },
            { PropType.法器粉尘, "法器粉尘" },
            { PropType.仙石精华, "仙石精华" },
            { PropType.符箓, "符箓" },
            { PropType.矿石, "矿石" },
            { PropType.玄铁, "玄铁" },
            { PropType.玉髓, "玉髓" },

            // 法器材料名字 (石1~石16, 铁1~铁16, 羽1~羽16, 砂1~砂16)
            // 通过 法器Config.Get法器材料Name(法器材料Type type, int 阶数) 动态获取，不再在此字典中硬编码

            { PropType.轮回石, "轮回石" },
            { PropType.血晶, "血晶" },
            
            { PropType.须弥气运, "须弥气运" },
            { PropType.娲皇气运, "娲皇气运" },
            { PropType.玉虚气运, "玉虚气运" },
            { PropType.八景气运, "八景气运" },
            { PropType.碧游气运, "碧游气运" },
            { PropType.锻造石, "锻造石" },
            { PropType.职业经验, "职业经验" },
            // 通用法器
            { PropType.法器1, "一阶法器材料" },
            { PropType.法器2, "二阶法器材料" },
            { PropType.法器3, "三阶法器材料" },
            { PropType.法器4, "四阶法器材料" },
            { PropType.法器5, "五阶法器材料" },
            { PropType.法器6, "六阶法器材料" },
            { PropType.法器7, "七阶法器材料" },
            { PropType.法器8, "八阶法器材料" },
            { PropType.法器9, "九阶法器材料" },
            { PropType.法器10, "十阶法器材料" },
            { PropType.法器11, "十一阶法器材料" },
            { PropType.法器12, "十二阶法器材料" },
            { PropType.法器13, "十三阶法器材料" },
            { PropType.法器14, "十四阶法器材料" },
            { PropType.法器15, "十五阶法器材料" },
            { PropType.法器16, "十六阶法器材料" },
            // 通用仙石
            { PropType.仙石1, "一阶仙石" },
            { PropType.仙石2, "二阶仙石" },
            { PropType.仙石3, "三阶仙石" },
            { PropType.仙石4, "四阶仙石" },
            { PropType.仙石5, "五阶仙石" },
            { PropType.仙石6, "六阶仙石" },
            { PropType.仙石7, "七阶仙石" },
            { PropType.仙石8, "八阶仙石" },
            { PropType.仙石9, "九阶仙石" },
            { PropType.仙石10, "十阶仙石" },
            { PropType.仙石11, "十一阶仙石" },
            { PropType.仙石12, "十二阶仙石" },
            { PropType.仙石13, "十三阶仙石" },
            { PropType.仙石14, "十四阶仙石" },
            { PropType.仙石15, "十五阶仙石" },
            { PropType.仙石16, "十六阶仙石" },
        };

        public static Dictionary<PropType, QualityType> PropQualityDic = new Dictionary<PropType, QualityType>()
        {
            { PropType.None, QualityType.None },
            { PropType.功法经验, QualityType.地品 },
            { PropType.仙石精华, QualityType.地品 },
            { PropType.符箓, QualityType.地品 },
            { PropType.矿石, QualityType.地品 },
            { PropType.玄铁, QualityType.地品 },
            { PropType.玉髓, QualityType.地品 },
            { PropType.轮回石, QualityType.地品 },
            { PropType.血晶, QualityType.地品 },
            
            { PropType.须弥气运, QualityType.宇品 },
            { PropType.娲皇气运, QualityType.宇品 },
            { PropType.八景气运, QualityType.宇品 },
            { PropType.玉虚气运, QualityType.宇品 },
            { PropType.碧游气运, QualityType.宇品 },

            { PropType.锻造石, QualityType.地品 },
            { PropType.职业经验, QualityType.地品 },
            // 法器材料品质 (石1~石16, 铁1~铁16, 羽1~羽16, 砂1~砂16)
            // 法器材料不再按品质分，而是按阶数分，PropQualityDic中不再包含材料项

            { PropType.法器粉尘, QualityType.地品 },
            { PropType.洗练石, QualityType.地品 },
            { PropType.全职业经验值, QualityType.天品 },
            { PropType.射手经验值, QualityType.地品 },
            { PropType.战士经验值, QualityType.地品 },
            { PropType.辅助经验值, QualityType.地品 },
            { PropType.控制经验值, QualityType.地品 },
            { PropType.法师经验值, QualityType.地品 },
            { PropType.衣服锻造石, QualityType.地品 },
            { PropType.鞋子锻造石, QualityType.地品 },
            { PropType.头盔锻造石, QualityType.地品 },
            { PropType.护手锻造石, QualityType.地品 },
            { PropType.项链锻造石, QualityType.地品 },
            { PropType.戒指锻造石, QualityType.地品 },
            { PropType.招募卷, QualityType.地品 },
            { PropType.高级招募卷, QualityType.宇品 },
            { PropType.灵魂, QualityType.地品 },
            { PropType.灵石, QualityType.地品 },
            { PropType.功德, QualityType.宇品 },
            // 白色 -> 黄
            { PropType.丹童元神, QualityType.黄品 },
            { PropType.土地元神, QualityType.黄品 },
            { PropType.河伯元神, QualityType.黄品 },
            { PropType.瑶池仙女元神, QualityType.黄品 },

            // 绿色 -> 玄
            { PropType.石敢当元神, QualityType.玄品 },
            { PropType.玄女元神, QualityType.玄品 },
            { PropType.龟丞相元神, QualityType.玄品 },
            { PropType.太白金星元神, QualityType.玄品 },

            // 蓝色 -> 地
            { PropType.多闻天王元神, QualityType.地品 },
            { PropType.广目天王元神, QualityType.地品 },
            { PropType.雷震子元神, QualityType.地品 },
            { PropType.月老元神, QualityType.地品 },

            // 紫色 -> 天
            { PropType.嫦娥元神, QualityType.天品 },
            { PropType.杨戬元神, QualityType.天品 },
            { PropType.妲己元神, QualityType.天品 },
            { PropType.牛魔王元神, QualityType.天品 },

            // 橙色 -> 宇
            { PropType.哪吒元神, QualityType.宇品 },
            { PropType.孙悟空元神, QualityType.宇品 },
            { PropType.碧霄元神, QualityType.宇品 },
            { PropType.琼霄元神, QualityType.宇品 },

            // 粉色 -> 宙
            { PropType.羲和元神, QualityType.宙品 },
            { PropType.常羲元神, QualityType.宙品 },
            { PropType.后羿元神, QualityType.宙品 },
            { PropType.云霄元神, QualityType.宙品 },

            // 红色 -> 洪
            { PropType.女娲元神, QualityType.洪品 },
            { PropType.老子元神, QualityType.洪品 },
            { PropType.通天元神, QualityType.洪品 },
            { PropType.元始元神, QualityType.洪品 },
            // 彩色 -> 荒
            { PropType.鸿钧元神, QualityType.荒品 },
            { PropType.盘古元神, QualityType.荒品 },
            
            { PropType.火之法则, QualityType.宇品 },
            { PropType.斗之法则, QualityType.宇品 },
            { PropType.冰之法则, QualityType.宇品 },
            { PropType.禁之法则, QualityType.宇品 },
            
            { PropType.剑之法则, QualityType.宙品 },
            { PropType.日之法则, QualityType.宙品 },
            { PropType.月之法则, QualityType.宙品 },
            { PropType.箭之法则, QualityType.宙品 },
            
            { PropType.造化法则, QualityType.洪品 },
            { PropType.原始法则, QualityType.洪品 },
            { PropType.诛仙法则, QualityType.洪品 },
            { PropType.道之法则, QualityType.洪品 },
            
            { PropType.鸿蒙法则, QualityType.荒品 },
            { PropType.力之法则, QualityType.荒品 },

            // 通用法器：1~2阶黄品、3~4阶玄品…15~16阶荒品
            { PropType.法器1, QualityType.黄品 },
            { PropType.法器2, QualityType.黄品 },
            { PropType.法器3, QualityType.玄品 },
            { PropType.法器4, QualityType.玄品 },
            { PropType.法器5, QualityType.地品 },
            { PropType.法器6, QualityType.地品 },
            { PropType.法器7, QualityType.天品 },
            { PropType.法器8, QualityType.天品 },
            { PropType.法器9, QualityType.宇品 },
            { PropType.法器10, QualityType.宇品 },
            { PropType.法器11, QualityType.宙品 },
            { PropType.法器12, QualityType.宙品 },
            { PropType.法器13, QualityType.洪品 },
            { PropType.法器14, QualityType.洪品 },
            { PropType.法器15, QualityType.荒品 },
            { PropType.法器16, QualityType.荒品 },
            // 通用仙石：与法器同一套阶数→品质
            { PropType.仙石1, QualityType.黄品 },
            { PropType.仙石2, QualityType.黄品 },
            { PropType.仙石3, QualityType.玄品 },
            { PropType.仙石4, QualityType.玄品 },
            { PropType.仙石5, QualityType.地品 },
            { PropType.仙石6, QualityType.地品 },
            { PropType.仙石7, QualityType.天品 },
            { PropType.仙石8, QualityType.天品 },
            { PropType.仙石9, QualityType.宇品 },
            { PropType.仙石10, QualityType.宇品 },
            { PropType.仙石11, QualityType.宙品 },
            { PropType.仙石12, QualityType.宙品 },
            { PropType.仙石13, QualityType.洪品 },
            { PropType.仙石14, QualityType.洪品 },
            { PropType.仙石15, QualityType.荒品 },
            { PropType.仙石16, QualityType.荒品 },
        };

        private static string 取多语言Prop(语言Key key)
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

        private static readonly Dictionary<PropType, 语言Key> PropName多语言原文 = new Dictionary<PropType, 语言Key>()
        {
            { PropType.None, new 语言Key(){ 简体中文="", 繁体中文="", 英文="", 日文="", 韩文="", 泰文="" } },
            { PropType.全职业经验值, new 语言Key(){ 简体中文="全职业经验值", 繁体中文="全職業經驗值", 英文="All-Class EXP", 日文="全職業経験値", 韩文="전 직업 경험치", 泰文="ค่าประสบการณ์ทุกอาชีพ" } },
            { PropType.功德, new 语言Key(){ 简体中文="功德", 繁体中文="功德", 英文="Merit", 日文="功徳", 韩文="공덕", 泰文="บุญบารมี" } },
            { PropType.头盔锻造石, new 语言Key(){ 简体中文="头盔锻造石", 繁体中文="頭盔鍛造石", 英文="Helmet Forge Stone", 日文="兜鍛造石", 韩文="투구 단조석", 泰文="หินหลอมหมวก" } },
            { PropType.射手经验值, new 语言Key(){ 简体中文="射手经验值", 繁体中文="射手經驗值", 英文="Marksman EXP", 日文="射手経験値", 韩文="사수 경험치", 泰文="ค่าประสบการณ์พลธนู" } },
            { PropType.戒指锻造石, new 语言Key(){ 简体中文="戒指锻造石", 繁体中文="戒指鍛造石", 英文="Ring Forge Stone", 日文="指輪鍛造石", 韩文="반지 단조석", 泰文="หินหลอมแหวน" } },
            { PropType.战士经验值, new 语言Key(){ 简体中文="战士经验值", 繁体中文="戰士經驗值", 英文="Warrior EXP", 日文="戦士経験値", 韩文="전사 경험치", 泰文="ค่าประสบการณ์นักรบ" } },
            { PropType.护手锻造石, new 语言Key(){ 简体中文="护手锻造石", 繁体中文="護手鍛造石", 英文="Glove Forge Stone", 日文="小手鍛造石", 韩文="장갑 단조석", 泰文="หินหลอมถุงมือ" } },
            { PropType.招募卷, new 语言Key(){ 简体中文="招募卷", 繁体中文="招募卷", 英文="Recruit Scroll", 日文="招募券", 韩文="모집권", 泰文="ม้วนสรรหา" } },
            { PropType.控制经验值, new 语言Key(){ 简体中文="控制经验值", 繁体中文="控制經驗值", 英文="Controller EXP", 日文="制御経験値", 韩文="제어 경험치", 泰文="ค่าประสบการณ์ควบคุม" } },
            { PropType.法师经验值, new 语言Key(){ 简体中文="法师经验值", 繁体中文="法師經驗值", 英文="Mage EXP", 日文="法師経験値", 韩文="법사 경험치", 泰文="ค่าประสบการณ์จอมเวท" } },
            { PropType.洗练石, new 语言Key(){ 简体中文="洗练石", 繁体中文="洗練石", 英文="Refine Stone", 日文="洗練石", 韩文="세련석", 泰文="หินปรับแต่ง" } },
            { PropType.灵魂, new 语言Key(){ 简体中文="灵魂", 繁体中文="靈魂", 英文="Soul", 日文="魂", 韩文="영혼", 泰文="วิญญาณ" } },
            { PropType.灵石, new 语言Key(){ 简体中文="灵石", 繁体中文="靈石", 英文="Spirit Stone", 日文="霊石", 韩文="영석", 泰文="หินวิญญาณ" } },
            { PropType.衣服锻造石, new 语言Key(){ 简体中文="衣服锻造石", 繁体中文="衣服鍛造石", 英文="Armor Forge Stone", 日文="服鍛造石", 韩文="의복 단조석", 泰文="หินหลอมเสื้อ" } },
            { PropType.辅助经验值, new 语言Key(){ 简体中文="辅助经验值", 繁体中文="輔助經驗值", 英文="Support EXP", 日文="補助経験値", 韩文="보조 경험치", 泰文="ค่าประสบการณ์สนับสนุน" } },
            { PropType.鞋子锻造石, new 语言Key(){ 简体中文="鞋子锻造石", 繁体中文="鞋子鍛造石", 英文="Boot Forge Stone", 日文="靴鍛造石", 韩文="신발 단조석", 泰文="หินหลอมรองเท้า" } },
            { PropType.项链锻造石, new 语言Key(){ 简体中文="项链锻造石", 繁体中文="項鍊鍛造石", 英文="Necklace Forge Stone", 日文="首飾り鍛造石", 韩文="목걸이 단조석", 泰文="หินหลอมสร้อยคอ" } },
            { PropType.高级招募卷, new 语言Key(){ 简体中文="高级招募卷", 繁体中文="高級招募卷", 英文="Advanced Recruit Scroll", 日文="上級招募券", 韩文="고급 모집권", 泰文="ม้วนสรรหาชั้นสูง" } },
            { PropType.丹童元神, new 语言Key(){ 简体中文="丹童元神", 繁体中文="丹童元神", 英文="Dantong Soul", 日文="丹童元神", 韩文="단동 원신", 泰文="วิญญาณตานถง" } },
            { PropType.土地元神, new 语言Key(){ 简体中文="土地元神", 繁体中文="土地元神", 英文="Tudi Soul", 日文="土地元神", 韩文="토지 원신", 泰文="วิญญาณถู่ตี้" } },
            { PropType.河伯元神, new 语言Key(){ 简体中文="河伯元神", 繁体中文="河伯元神", 英文="Hebo Soul", 日文="河伯元神", 韩文="하백 원신", 泰文="วิญญาณเหอป๋อ" } },
            { PropType.瑶池仙女元神, new 语言Key(){ 简体中文="瑶池仙女元神", 繁体中文="瑤池仙女元神", 英文="Yaochi Fairy Soul", 日文="瑶池仙女元神", 韩文="요지 선녀 원신", 泰文="วิญญาณนางฟ้าเหยาฉือ" } },
            { PropType.石敢当元神, new 语言Key(){ 简体中文="石敢当元神", 繁体中文="石敢當元神", 英文="Shigandang Soul", 日文="石敢当元神", 韩文="석감당 원신", 泰文="วิญญาณสือกันตัง" } },
            { PropType.玄女元神, new 语言Key(){ 简体中文="玄女元神", 繁体中文="玄女元神", 英文="Xuannv Soul", 日文="玄女元神", 韩文="현녀 원신", 泰文="วิญญาณเสวียนหนี่ว์" } },
            { PropType.龟丞相元神, new 语言Key(){ 简体中文="龟丞相元神", 繁体中文="龜丞相元神", 英文="Turtle Minister Soul", 日文="亀丞相元神", 韩文="귀승상 원신", 泰文="วิญญาณเต่าอัครเสนาบดี" } },
            { PropType.太白金星元神, new 语言Key(){ 简体中文="太白金星元神", 繁体中文="太白金星元神", 英文="Taibai Jinxing Soul", 日文="太白金星元神", 韩文="태백금성 원신", 泰文="วิญญาณไท่ไป๋จินซิง" } },
            { PropType.多闻天王元神, new 语言Key(){ 简体中文="多闻天王元神", 繁体中文="多聞天王元神", 英文="Duowen King Soul", 日文="多聞天王元神", 韩文="다문천왕 원신", 泰文="วิญญาณท้าวตัวเหวิน" } },
            { PropType.广目天王元神, new 语言Key(){ 简体中文="广目天王元神", 繁体中文="廣目天王元神", 英文="Guangmu King Soul", 日文="広目天王元神", 韩文="광목천왕 원신", 泰文="วิญญาณท้าวกวงมู่" } },
            { PropType.雷震子元神, new 语言Key(){ 简体中文="雷震子元神", 繁体中文="雷震子元神", 英文="Leizhenzi Soul", 日文="雷震子元神", 韩文="뇌진자 원신", 泰文="วิญญาณเหลยเจิ้นจื่อ" } },
            { PropType.月老元神, new 语言Key(){ 简体中文="月老元神", 繁体中文="月老元神", 英文="Yue Lao Soul", 日文="月老元神", 韩文="월로 원신", 泰文="วิญญาณเยว่เหล่า" } },
            { PropType.嫦娥元神, new 语言Key(){ 简体中文="嫦娥元神", 繁体中文="嫦娥元神", 英文="Chang'e Soul", 日文="嫦娥元神", 韩文="항아 원신", 泰文="วิญญาณฉางเอ๋อ" } },
            { PropType.杨戬元神, new 语言Key(){ 简体中文="杨戬元神", 繁体中文="楊戩元神", 英文="Yang Jian Soul", 日文="楊戩元神", 韩文="양전 원신", 泰文="วิญญาณหยางเจี่ยน" } },
            { PropType.妲己元神, new 语言Key(){ 简体中文="妲己元神", 繁体中文="妲己元神", 英文="Daji Soul", 日文="妲己元神", 韩文="달기 원신", 泰文="วิญญาณต๋าจี" } },
            { PropType.牛魔王元神, new 语言Key(){ 简体中文="牛魔王元神", 繁体中文="牛魔王元神", 英文="Bull Demon King Soul", 日文="牛魔王元神", 韩文="우마왕 원신", 泰文="วิญญาณราชาปีศาจวัว" } },
            { PropType.哪吒元神, new 语言Key(){ 简体中文="哪吒元神", 繁体中文="哪吒元神", 英文="Nezha Soul", 日文="哪吒元神", 韩文="나타 원신", 泰文="วิญญาณนาจา" } },
            { PropType.孙悟空元神, new 语言Key(){ 简体中文="孙悟空元神", 繁体中文="孫悟空元神", 英文="Sun Wukong Soul", 日文="孫悟空元神", 韩文="손오공 원신", 泰文="วิญญาณซุนหงอคง" } },
            { PropType.碧霄元神, new 语言Key(){ 简体中文="碧霄元神", 繁体中文="碧霄元神", 英文="Bixiao Soul", 日文="碧霄元神", 韩文="벽소 원신", 泰文="วิญญาณปี้เซียว" } },
            { PropType.琼霄元神, new 语言Key(){ 简体中文="琼霄元神", 繁体中文="瓊霄元神", 英文="Qiongxiao Soul", 日文="瓊霄元神", 韩文="경소 원신", 泰文="วิญญาณฉงเซียว" } },
            { PropType.羲和元神, new 语言Key(){ 简体中文="羲和元神", 繁体中文="羲和元神", 英文="Xihe Soul", 日文="羲和元神", 韩文="희화 원신", 泰文="วิญญาณซีเหอ" } },
            { PropType.常羲元神, new 语言Key(){ 简体中文="常羲元神", 繁体中文="常羲元神", 英文="Changxi Soul", 日文="常羲元神", 韩文="상희 원신", 泰文="วิญญาณฉางซี" } },
            { PropType.后羿元神, new 语言Key(){ 简体中文="后羿元神", 繁体中文="后羿元神", 英文="Houyi Soul", 日文="后羿元神", 韩文="후예 원신", 泰文="วิญญาณโฮ่วอี้" } },
            { PropType.云霄元神, new 语言Key(){ 简体中文="云霄元神", 繁体中文="雲霄元神", 英文="Yunxiao Soul", 日文="雲霄元神", 韩文="운소 원신", 泰文="วิญญาณอวิ๋นเซียว" } },
            { PropType.女娲元神, new 语言Key(){ 简体中文="女娲元神", 繁体中文="女媧元神", 英文="Nuwa Soul", 日文="女媧元神", 韩文="여와 원신", 泰文="วิญญาณหนี่วา" } },
            { PropType.老子元神, new 语言Key(){ 简体中文="老子元神", 繁体中文="老子元神", 英文="Laozi Soul", 日文="老子元神", 韩文="노자 원신", 泰文="วิญญาณเล่าจื่อ" } },
            { PropType.通天元神, new 语言Key(){ 简体中文="通天元神", 繁体中文="通天元神", 英文="Tongtian Soul", 日文="通天元神", 韩文="통천 원신", 泰文="วิญญาณทงเทียน" } },
            { PropType.元始元神, new 语言Key(){ 简体中文="元始元神", 繁体中文="元始元神", 英文="Yuanshi Soul", 日文="元始元神", 韩文="원시 원신", 泰文="วิญญาณหยวนสือ" } },
            { PropType.盘古元神, new 语言Key(){ 简体中文="盘古元神", 繁体中文="盤古元神", 英文="Pangu Soul", 日文="盤古元神", 韩文="반고 원신", 泰文="วิญญาณผานกู่" } },
            { PropType.鸿钧元神, new 语言Key(){ 简体中文="鸿钧元神", 繁体中文="鴻鈞元神", 英文="Hongjun Soul", 日文="鴻鈞元神", 韩文="홍균 원신", 泰文="วิญญาณหงจวิน" } },
            { PropType.鸿蒙法则, new 语言Key(){ 简体中文="鸿蒙法则", 繁体中文="鴻蒙法則", 英文="Hongmeng Law", 日文="鴻蒙法則", 韩文="홍몽 법칙", 泰文="กฎหงเหมิง" } },
            { PropType.力之法则, new 语言Key(){ 简体中文="力之法则", 繁体中文="力之法則", 英文="Law of Force", 日文="力の法則", 韩文="힘의 법칙", 泰文="กฎแห่งพลัง" } },
            { PropType.冰之法则, new 语言Key(){ 简体中文="冰之法则", 繁体中文="冰之法則", 英文="Law of Ice", 日文="氷の法則", 韩文="얼음의 법칙", 泰文="กฎแห่งน้ำแข็ง" } },
            { PropType.剑之法则, new 语言Key(){ 简体中文="剑之法则", 繁体中文="劍之法則", 英文="Law of Sword", 日文="剣の法則", 韩文="검의 법칙", 泰文="กฎแห่งดาบ" } },
            { PropType.原始法则, new 语言Key(){ 简体中文="原始法则", 繁体中文="原始法則", 英文="Primordial Law", 日文="原始法則", 韩文="원시 법칙", 泰文="กฎบรรพกาล" } },
            { PropType.斗之法则, new 语言Key(){ 简体中文="斗之法则", 繁体中文="鬥之法則", 英文="Law of Battle", 日文="闘の法則", 韩文="투쟁의 법칙", 泰文="กฎแห่งการต่อสู้" } },
            { PropType.日之法则, new 语言Key(){ 简体中文="日之法则", 繁体中文="日之法則", 英文="Law of Sun", 日文="日の法則", 韩文="태양의 법칙", 泰文="กฎแห่งตะวัน" } },
            { PropType.月之法则, new 语言Key(){ 简体中文="月之法则", 繁体中文="月之法則", 英文="Law of Moon", 日文="月の法則", 韩文="달의 법칙", 泰文="กฎแห่งจันทร์" } },
            { PropType.火之法则, new 语言Key(){ 简体中文="火之法则", 繁体中文="火之法則", 英文="Law of Fire", 日文="火の法則", 韩文="불의 법칙", 泰文="กฎแห่งไฟ" } },
            { PropType.禁之法则, new 语言Key(){ 简体中文="禁之法则", 繁体中文="禁之法則", 英文="Law of Seal", 日文="禁の法則", 韩文="금지의 법칙", 泰文="กฎแห่งผนึก" } },
            { PropType.箭之法则, new 语言Key(){ 简体中文="箭之法则", 繁体中文="箭之法則", 英文="Law of Arrow", 日文="矢の法則", 韩文="화살의 법칙", 泰文="กฎแห่งศร" } },
            { PropType.诛仙法则, new 语言Key(){ 简体中文="诛仙法则", 繁体中文="誅仙法則", 英文="Immortal-Slaying Law", 日文="誅仙法則", 韩文="주선 법칙", 泰文="กฎสังหารเซียน" } },
            { PropType.造化法则, new 语言Key(){ 简体中文="造化法则", 繁体中文="造化法則", 英文="Creation Law", 日文="造化法則", 韩文="조화 법칙", 泰文="กฎแห่งสรรสร้าง" } },
            { PropType.道之法则, new 语言Key(){ 简体中文="道之法则", 繁体中文="道之法則", 英文="Law of Dao", 日文="道の法則", 韩文="도의 법칙", 泰文="กฎแห่งเต๋า" } },
            { PropType.功法经验, new 语言Key(){ 简体中文="功法经验", 繁体中文="功法經驗", 英文="Technique EXP", 日文="功法経験値", 韩文="공법 경험치", 泰文="ค่าประสบการณ์วิชา" } },
            { PropType.法器粉尘, new 语言Key(){ 简体中文="法器粉尘", 繁体中文="法器粉塵", 英文="Artifact Dust", 日文="法器の粉塵", 韩文="법기 가루", 泰文="ฝุ่นเวท" } },
            { PropType.仙石精华, new 语言Key(){ 简体中文="仙石精华", 繁体中文="仙石精華", 英文="Immortal Stone Essence", 日文="仙石の精華", 韩文="선석 정화", 泰文="แก่นหินเซียน" } },
            { PropType.符箓, new 语言Key(){ 简体中文="符箓", 繁体中文="符籙", 英文="Talisman", 日文="符籙", 韩文="부록", 泰文="ยันต์" } },
            { PropType.矿石, new 语言Key(){ 简体中文="矿石", 繁体中文="礦石", 英文="Ore", 日文="鉱石", 韩文="광석", 泰文="แร่" } },
            { PropType.玄铁, new 语言Key(){ 简体中文="玄铁", 繁体中文="玄鐵", 英文="Mystic Iron", 日文="玄鉄", 韩文="현철", 泰文="เหล็กวิเศษ" } },
            { PropType.玉髓, new 语言Key(){ 简体中文="玉髓", 繁体中文="玉髓", 英文="Jade Marrow", 日文="玉髄", 韩文="옥수", 泰文="แก่นหยก" } },
            { PropType.轮回石, new 语言Key(){ 简体中文="轮回石", 繁体中文="輪迴石", 英文="Reincarnation Stone", 日文="輪廻石", 韩文="윤회석", 泰文="หินเวียนว่าย" } },
            { PropType.血晶, new 语言Key(){ 简体中文="血晶", 繁体中文="血晶", 英文="Blood Crystal", 日文="血晶", 韩文="혈정", 泰文="ผลึกเลือด" } },
            { PropType.须弥气运, new 语言Key(){ 简体中文="须弥气运", 繁体中文="須彌氣運", 英文="Sumeru Fortune", 日文="須弥気運", 韩文="수미 기운", 泰文="วาสนาสุเมรุ" } },
            { PropType.娲皇气运, new 语言Key(){ 简体中文="娲皇气运", 繁体中文="媧皇氣運", 英文="Nuwa Fortune", 日文="媧皇気運", 韩文="와황 기운", 泰文="วาสนาหนี่วา" } },
            { PropType.玉虚气运, new 语言Key(){ 简体中文="玉虚气运", 繁体中文="玉虛氣運", 英文="Jade Void Fortune", 日文="玉虚気運", 韩文="옥허 기운", 泰文="วาสนาหยกสุญญตา" } },
            { PropType.八景气运, new 语言Key(){ 简体中文="八景气运", 繁体中文="八景氣運", 英文="Bajing Fortune", 日文="八景気運", 韩文="팔경 기운", 泰文="วาสนาแปดทิวทัศน์" } },
            { PropType.碧游气运, new 语言Key(){ 简体中文="碧游气运", 繁体中文="碧遊氣運", 英文="Biyou Fortune", 日文="碧遊気運", 韩文="벽유 기운", 泰文="วาสนาปี้โหยว" } },
            { PropType.锻造石, new 语言Key(){ 简体中文="锻造石", 繁体中文="鍛造石", 英文="Forge Stone", 日文="鍛造石", 韩文="단조석", 泰文="หินหลอม" } },
            { PropType.职业经验, new 语言Key(){ 简体中文="职业经验", 繁体中文="職業經驗", 英文="Class EXP", 日文="職業経験値", 韩文="직업 경험치", 泰文="ค่าประสบการณ์อาชีพ" } },
        };

        /// <summary>取道具名：按当前语言即时返回；简中与原实现完全一致。</summary>
        public static string Get多语言PropName(PropType propType)
        {
            if (PlayerData.S.当前语言 == 语言Type.简体中文) return GetPropName(propType);
            if (Prop是否为法器材料(propType))
                return 法器Config.Get多语言法器材料Name(GetProp法器材料Type(propType), GetProp阶数(propType));

            // 通用法器/仙石：阶数 + 本地化后缀
            int v = (int)propType;
            if (v >= (int)PropType.法器1 && v <= (int)PropType.法器16)
            {
                string 阶 = 多语言Config.Get多语言阶数(v - (int)PropType.法器1 + 1);
                switch (PlayerData.S.当前语言)
                {
                    case 语言Type.繁体中文: return 阶 + "法器材料";
                    case 语言Type.英文: return 阶 + " Artifact Material";
                    case 语言Type.日文: return 阶 + "法器材料";
                    case 语言Type.韩文: return 阶 + " 법기 재료";
                    case 语言Type.泰文: return 阶 + " วัสดุเวท";
                }
            }
            if (v >= (int)PropType.仙石1 && v <= (int)PropType.仙石16)
            {
                string 阶 = 多语言Config.Get多语言阶数(v - (int)PropType.仙石1 + 1);
                switch (PlayerData.S.当前语言)
                {
                    case 语言Type.繁体中文: return 阶 + "仙石";
                    case 语言Type.英文: return 阶 + " Immortal Stone";
                    case 语言Type.日文: return 阶 + "仙石";
                    case 语言Type.韩文: return 阶 + " 선석";
                    case 语言Type.泰文: return 阶 + " หินเซียน";
                }
            }

            if (PropName多语言原文.TryGetValue(propType, out var key) && key != null)
            {
                string name = 取多语言Prop(key);
                if (!string.IsNullOrEmpty(name)) return name;
            }
            return GetPropName(propType);
        }

        public static string GetPropName(PropType propType)
        {
            if (Prop是否为法器材料(propType)) return 法器Config.Get法器材料Name(GetProp法器材料Type(propType), GetProp阶数(propType));
            if (PropNameDic.TryGetValue(propType, out var name)) return name;
            return string.Empty;
        }

        /// <summary>
        /// 取道具的品质：法器材料按阶数折算品质档位，其余按PropQualityDic查表
        /// </summary>
        public static QualityType GetProp品质(PropType propType)
        {
            if (Prop是否为法器材料(propType)) return 法器Config.Get阶数对应品质(GetProp阶数(propType));
            if (PropQualityDic.TryGetValue(propType, out var quality)) return quality;
            return QualityType.None;
        }

        /// <summary>
        /// 取道具信息品质：法器材料按阶数折算，其余查品质Dic，缺省按地品显示
        /// </summary>
        public static QualityType Get道具信息品质(道具信息Type type)
        {
            if (道具信息品质Dic.TryGetValue(type, out var quality)) return quality;
            if (道具信息ToPropType.TryGetValue(type, out var propType)) return GetProp品质(propType);
            return QualityType.地品;
        }

        public static string Get多语言道具信息Name(道具信息Type type)
        {
            if (多语言道具信息NameDic.TryGetValue(type, out var key)) return 取多语言(key);
            if (道具信息NameDic.TryGetValue(type, out var name) && !string.IsNullOrEmpty(name)) return name;
            if (道具信息ToPropType.TryGetValue(type, out var propType) && Prop是否为法器材料(propType))
            {
                return 法器Config.Get多语言法器材料Name(GetProp法器材料Type(propType), GetProp阶数(propType));
            }
            return string.Empty;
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

        public static Dictionary<道具信息Type, 语言Key> 多语言道具信息NameDic = new Dictionary<道具信息Type, 语言Key>()
        {
            { 道具信息Type.None, new 语言Key(){ 简体中文 = "无", 繁体中文 = "無", 英文 = "None", 日文 = "なし", 韩文 = "없음", 泰文 = "ไม่มี" } },
            { 道具信息Type.功法经验, new 语言Key(){ 简体中文 = "功法经验", 繁体中文 = "功法經驗", 英文 = "Art EXP", 日文 = "功法経験値", 韩文 = "공법 경험치", 泰文 = "ประสบการณ์วิชา" } },
            { 道具信息Type.仙石精华, new 语言Key(){ 简体中文 = "仙石精华", 繁体中文 = "仙石精華", 英文 = "Spirit Stone Essence", 日文 = "仙石精華", 韩文 = "선석 정수", 泰文 = "เอสเซนส์หินวิญญาณ" } },
            { 道具信息Type.符箓, new 语言Key(){ 简体中文 = "符箓", 繁体中文 = "符籙", 英文 = "Talisman", 日文 = "符籙", 韩文 = "부적", 泰文 = "ยันต์" } },
            { 道具信息Type.矿石, new 语言Key(){ 简体中文 = "矿石", 繁体中文 = "礦石", 英文 = "Ore", 日文 = "鉱石", 韩文 = "광석", 泰文 = "แร่" } },
            { 道具信息Type.玄铁, new 语言Key(){ 简体中文 = "玄铁", 繁体中文 = "玄鐵", 英文 = "Mystic Iron", 日文 = "玄鉄", 韩文 = "현철", 泰文 = "เหล็กลี้ลับ" } },
            { 道具信息Type.玉髓, new 语言Key(){ 简体中文 = "玉髓", 繁体中文 = "玉髓", 英文 = "Jade Marrow", 日文 = "玉髄", 韩文 = "옥수", 泰文 = "ไขหยก" } },
            { 道具信息Type.轮回石, new 语言Key(){ 简体中文 = "轮回石", 繁体中文 = "輪迴石", 英文 = "Reincarnation Stone", 日文 = "輪廻石", 韩文 = "윤회석", 泰文 = "หินเวียนว่าย" } },
            { 道具信息Type.血晶, new 语言Key(){ 简体中文 = "血晶", 繁体中文 = "血晶", 英文 = "Blood Crystal", 日文 = "血晶", 韩文 = "혈정", 泰文 = "ผลึกเลือด" } },
            { 道具信息Type.须弥气运, new 语言Key(){ 简体中文 = "须弥气运", 繁体中文 = "須彌氣運", 英文 = "Sumeru Fortune", 日文 = "須弥気運", 韩文 = "수미 기운", 泰文 = "วาสนาสุเมรุ" } },
            { 道具信息Type.娲皇气运, new 语言Key(){ 简体中文 = "娲皇气运", 繁体中文 = "媧皇氣運", 英文 = "Nuwa Fortune", 日文 = "媧皇気運", 韩文 = "와황 기운", 泰文 = "วาสนาหนี่วาหวง" } },
            { 道具信息Type.八景气运, new 语言Key(){ 简体中文 = "八景气运", 繁体中文 = "八景氣運", 英文 = "Bajing Fortune", 日文 = "八景気運", 韩文 = "팔경 기운", 泰文 = "วาสนาแปดทิวทัศน์" } },
            { 道具信息Type.玉虚气运, new 语言Key(){ 简体中文 = "玉虚气运", 繁体中文 = "玉虛氣運", 英文 = "Yuxu Fortune", 日文 = "玉虚気運", 韩文 = "옥허 기운", 泰文 = "วาสนาอวี้ซวี" } },
            { 道具信息Type.碧游气运, new 语言Key(){ 简体中文 = "碧游气运", 繁体中文 = "碧遊氣運", 英文 = "Biyou Fortune", 日文 = "碧遊気運", 韩文 = "벽유 기운", 泰文 = "วาสนาปี้โหยว" } },
            { 道具信息Type.锻造石, new 语言Key(){ 简体中文 = "锻造石", 繁体中文 = "鍛造石", 英文 = "Forge Stone", 日文 = "鍛造石", 韩文 = "단조석", 泰文 = "หินหลอม" } },
            { 道具信息Type.职业经验, new 语言Key(){ 简体中文 = "职业经验", 繁体中文 = "職業經驗", 英文 = "Class EXP", 日文 = "職業経験値", 韩文 = "직업 경험치", 泰文 = "ประสบการณ์อาชีพ" } },
            { 道具信息Type.法器粉尘, new 语言Key(){ 简体中文 = "法器粉尘", 繁体中文 = "法器粉塵", 英文 = "Artifact Dust", 日文 = "法器粉塵", 韩文 = "법기 가루", 泰文 = "ผงอาวุธวิเศษ" } },
            { 道具信息Type.功德, new 语言Key(){ 简体中文 = "功德", 繁体中文 = "功德", 英文 = "Merit", 日文 = "功徳", 韩文 = "공덕", 泰文 = "อานิสงส์" } },
            { 道具信息Type.头盔锻造石, new 语言Key(){ 简体中文 = "头盔锻造石", 繁体中文 = "頭盔鍛造石", 英文 = "Helm Forge Stone", 日文 = "兜鍛造石", 韩文 = "투구 단조석", 泰文 = "หินหลอมหมวก" } },
            { 道具信息Type.射手经验值, new 语言Key(){ 简体中文 = "射手经验值", 繁体中文 = "射手經驗值", 英文 = "Archer EXP", 日文 = "射手経験値", 韩文 = "사수 경험치", 泰文 = "ประสบการณ์นักธนู" } },
            { 道具信息Type.戒指锻造石, new 语言Key(){ 简体中文 = "戒指锻造石", 繁体中文 = "戒指鍛造石", 英文 = "Ring Forge Stone", 日文 = "指輪鍛造石", 韩文 = "반지 단조석", 泰文 = "หินหลอมแหวน" } },
            { 道具信息Type.战士经验值, new 语言Key(){ 简体中文 = "战士经验值", 繁体中文 = "戰士經驗值", 英文 = "Warrior EXP", 日文 = "戦士経験値", 韩文 = "전사 경험치", 泰文 = "ประสบการณ์นักรบ" } },
            { 道具信息Type.护手锻造石, new 语言Key(){ 简体中文 = "护手锻造石", 繁体中文 = "護手鍛造石", 英文 = "Gauntlet Forge Stone", 日文 = "籠手鍛造石", 韩文 = "장갑 단조석", 泰文 = "หินหลอมสนับมือ" } },
            { 道具信息Type.招募卷, new 语言Key(){ 简体中文 = "招募卷", 繁体中文 = "招募卷", 英文 = "Recruit Scroll", 日文 = "招募巻物", 韩文 = "모집 두루마리", 泰文 = "ม้วนรับสมัคร" } },
            { 道具信息Type.控制经验值, new 语言Key(){ 简体中文 = "控制经验值", 繁体中文 = "控制經驗值", 英文 = "Control EXP", 日文 = "制御経験値", 韩文 = "제어 경험치", 泰文 = "ประสบการณ์ควบคุม" } },
            { 道具信息Type.法师经验值, new 语言Key(){ 简体中文 = "法师经验值", 繁体中文 = "法師經驗值", 英文 = "Mage EXP", 日文 = "法師経験値", 韩文 = "법사 경험치", 泰文 = "ประสบการณ์จอมเวทย์" } },
            { 道具信息Type.洗练石, new 语言Key(){ 简体中文 = "洗练石", 繁体中文 = "洗練石", 英文 = "Reroll Stone", 日文 = "洗練石", 韩文 = "세련석", 泰文 = "หินรีโรล" } },
            { 道具信息Type.灵魂, new 语言Key(){ 简体中文 = "灵魂", 繁体中文 = "靈魂", 英文 = "Soul", 日文 = "魂", 韩文 = "영혼", 泰文 = "วิญญาณ" } },
            { 道具信息Type.灵石, new 语言Key(){ 简体中文 = "灵石", 繁体中文 = "靈石", 英文 = "Spirit Stone", 日文 = "霊石", 韩文 = "영석", 泰文 = "หินวิญญาณ" } },
            { 道具信息Type.衣服锻造石, new 语言Key(){ 简体中文 = "衣服锻造石", 繁体中文 = "衣服鍛造石", 英文 = "Armor Forge Stone", 日文 = "衣服鍛造石", 韩文 = "옷 단조석", 泰文 = "หินหลอมเสื้อ" } },
            { 道具信息Type.辅助经验值, new 语言Key(){ 简体中文 = "辅助经验值", 繁体中文 = "輔助經驗值", 英文 = "Support EXP", 日文 = "補助経験値", 韩文 = "지원 경험치", 泰文 = "ประสบการณ์สนับสนุน" } },
            { 道具信息Type.鞋子锻造石, new 语言Key(){ 简体中文 = "鞋子锻造石", 繁体中文 = "鞋子鍛造石", 英文 = "Boot Forge Stone", 日文 = "靴鍛造石", 韩文 = "신발 단조석", 泰文 = "หินหลอมรองเท้า" } },
            { 道具信息Type.项链锻造石, new 语言Key(){ 简体中文 = "项链锻造石", 繁体中文 = "項鍊鍛造石", 英文 = "Necklace Forge Stone", 日文 = "首飾り鍛造石", 韩文 = "목걸이 단조석", 泰文 = "หินหลอมสร้อยคอ" } },
            { 道具信息Type.高级招募卷, new 语言Key(){ 简体中文 = "高级招募卷", 繁体中文 = "高級招募卷", 英文 = "Advanced Recruit Scroll", 日文 = "上級招募巻物", 韩文 = "고급 모집 두루마리", 泰文 = "ม้วนรับสมัครขั้นสูง" } },

            // ===== 道宝 =====
            { 道具信息Type.道宝紫, new 语言Key(){ 简体中文 = "天品道宝", 繁体中文 = "天品道寶", 英文 = "Heaven Dao Treasure", 日文 = "天品道宝", 韩文 = "천품 도보", 泰文 = "สมบัติเต๋าเทียน" } },
            { 道具信息Type.道宝橙, new 语言Key(){ 简体中文 = "宇品道宝", 繁体中文 = "宇品道寶", 英文 = "Universe Dao Treasure", 日文 = "宇品道宝", 韩文 = "우품 도보", 泰文 = "สมบัติเต๋าอวี่" } },
            { 道具信息Type.道宝粉, new 语言Key(){ 简体中文 = "宙品道宝", 繁体中文 = "宙品道寶", 英文 = "Cosmos Dao Treasure", 日文 = "宙品道宝", 韩文 = "주품 도보", 泰文 = "สมบัติเต๋าโจว" } },
            { 道具信息Type.道宝红, new 语言Key(){ 简体中文 = "洪品道宝", 繁体中文 = "洪品道寶", 英文 = "Hong Dao Treasure", 日文 = "洪品道宝", 韩文 = "홍품 도보", 泰文 = "สมบัติเต๋าหง" } },
            { 道具信息Type.道宝彩, new 语言Key(){ 简体中文 = "荒品道宝", 繁体中文 = "荒品道寶", 英文 = "Desolate Dao Treasure", 日文 = "荒品道宝", 韩文 = "황품 도보", 泰文 = "สมบัติเต๋าฮวง" } },

            // ===== 灵药 =====
            { 道具信息Type.灵药白, new 语言Key(){ 简体中文 = "黄品灵药", 繁体中文 = "黃品靈藥", 英文 = "Yellow Spirit Herb", 日文 = "黄品霊薬", 韩文 = "황품 영약", 泰文 = "ยาวิญญาณหวง" } },
            { 道具信息Type.灵药绿, new 语言Key(){ 简体中文 = "玄品灵药", 繁体中文 = "玄品靈藥", 英文 = "Mystic Spirit Herb", 日文 = "玄品霊薬", 韩文 = "현품 영약", 泰文 = "ยาวิญญาณเสวียน" } },
            { 道具信息Type.灵药蓝, new 语言Key(){ 简体中文 = "地品灵药", 繁体中文 = "地品靈藥", 英文 = "Earth Spirit Herb", 日文 = "地品霊薬", 韩文 = "지품 영약", 泰文 = "ยาวิญญาณตี้" } },
            { 道具信息Type.灵药紫, new 语言Key(){ 简体中文 = "天品灵药", 繁体中文 = "天品靈藥", 英文 = "Heaven Spirit Herb", 日文 = "天品霊薬", 韩文 = "천품 영약", 泰文 = "ยาวิญญาณเทียน" } },
            { 道具信息Type.灵药橙, new 语言Key(){ 简体中文 = "宇品灵药", 繁体中文 = "宇品靈藥", 英文 = "Universe Spirit Herb", 日文 = "宇品霊薬", 韩文 = "우품 영약", 泰文 = "ยาวิญญาณอวี่" } },
            { 道具信息Type.灵药粉, new 语言Key(){ 简体中文 = "宙品灵药", 繁体中文 = "宙品靈藥", 英文 = "Cosmos Spirit Herb", 日文 = "宙品霊薬", 韩文 = "주품 영약", 泰文 = "ยาวิญญาณโจว" } },
            { 道具信息Type.灵药红, new 语言Key(){ 简体中文 = "洪品灵药", 繁体中文 = "洪品靈藥", 英文 = "Hong Spirit Herb", 日文 = "洪品霊薬", 韩文 = "홍품 영약", 泰文 = "ยาวิญญาณหง" } },
            { 道具信息Type.灵药彩, new 语言Key(){ 简体中文 = "荒品灵药", 繁体中文 = "荒品靈藥", 英文 = "Desolate Spirit Herb", 日文 = "荒品霊薬", 韩文 = "황품 영약", 泰文 = "ยาวิญญาณฮวง" } },

            // ===== 法则 =====
            { 道具信息Type.法则橙, new 语言Key(){ 简体中文 = "宇品法则", 繁体中文 = "宇品法則", 英文 = "Universe Law", 日文 = "宇品法則", 韩文 = "우품 법칙", 泰文 = "กฎอวี่" } },
            { 道具信息Type.法则粉, new 语言Key(){ 简体中文 = "宙品法则", 繁体中文 = "宙品法則", 英文 = "Cosmos Law", 日文 = "宙品法則", 韩文 = "주품 법칙", 泰文 = "กฎโจว" } },
            { 道具信息Type.法则红, new 语言Key(){ 简体中文 = "洪品法则", 繁体中文 = "洪品法則", 英文 = "Hong Law", 日文 = "洪品法則", 韩文 = "홍품 법칙", 泰文 = "กฎหง" } },
            { 道具信息Type.法则彩, new 语言Key(){ 简体中文 = "荒品法则", 繁体中文 = "荒品法則", 英文 = "Desolate Law", 日文 = "荒品法則", 韩文 = "황품 법칙", 泰文 = "กฎฮวง" } },

            // ===== 城墙法宝 =====
            { 道具信息Type.城墙紫, new 语言Key(){ 简体中文 = "天品城墙法宝", 繁体中文 = "天品城牆法寶", 英文 = "Heaven Wall Artifact", 日文 = "天品城壁法宝", 韩文 = "천품 성벽 법보", 泰文 = "อาวุธวิเศษกำแพงเทียน" } },
            { 道具信息Type.城墙橙, new 语言Key(){ 简体中文 = "宇品城墙法宝", 繁体中文 = "宇品城牆法寶", 英文 = "Universe Wall Artifact", 日文 = "宇品城壁法宝", 韩文 = "우품 성벽 법보", 泰文 = "อาวุธวิเศษกำแพงอวี่" } },
            { 道具信息Type.城墙粉, new 语言Key(){ 简体中文 = "宙品城墙法宝", 繁体中文 = "宙品城牆法寶", 英文 = "Cosmos Wall Artifact", 日文 = "宙品城壁法宝", 韩文 = "주품 성벽 법보", 泰文 = "อาวุธวิเศษกำแพงโจว" } },
            { 道具信息Type.城墙红, new 语言Key(){ 简体中文 = "洪品城墙法宝", 繁体中文 = "洪品城牆法寶", 英文 = "Hong Wall Artifact", 日文 = "洪品城壁法宝", 韩文 = "홍품 성벽 법보", 泰文 = "อาวุธวิเศษกำแพงหง" } },
            { 道具信息Type.城墙彩, new 语言Key(){ 简体中文 = "荒品城墙法宝", 繁体中文 = "荒品城牆法寶", 英文 = "Desolate Wall Artifact", 日文 = "荒品城壁法宝", 韩文 = "황품 성벽 법보", 泰文 = "อาวุธวิเศษกำแพงฮวง" } },

            // ===== 通用法器（1-16 阶）=====
            { 道具信息Type.法器1, new 语言Key(){ 简体中文 = "一阶法器", 繁体中文 = "一階法器", 英文 = "Tier 1 Artifact", 日文 = "1段法器", 韩文 = "1단계 법기", 泰文 = "อาวุธวิเศษขั้นที่ 1" } },
            { 道具信息Type.法器2, new 语言Key(){ 简体中文 = "二阶法器", 繁体中文 = "二階法器", 英文 = "Tier 2 Artifact", 日文 = "2段法器", 韩文 = "2단계 법기", 泰文 = "อาวุธวิเศษขั้นที่ 2" } },
            { 道具信息Type.法器3, new 语言Key(){ 简体中文 = "三阶法器", 繁体中文 = "三階法器", 英文 = "Tier 3 Artifact", 日文 = "3段法器", 韩文 = "3단계 법기", 泰文 = "อาวุธวิเศษขั้นที่ 3" } },
            { 道具信息Type.法器4, new 语言Key(){ 简体中文 = "四阶法器", 繁体中文 = "四階法器", 英文 = "Tier 4 Artifact", 日文 = "4段法器", 韩文 = "4단계 법기", 泰文 = "อาวุธวิเศษขั้นที่ 4" } },
            { 道具信息Type.法器5, new 语言Key(){ 简体中文 = "五阶法器", 繁体中文 = "五階法器", 英文 = "Tier 5 Artifact", 日文 = "5段法器", 韩文 = "5단계 법기", 泰文 = "อาวุธวิเศษขั้นที่ 5" } },
            { 道具信息Type.法器6, new 语言Key(){ 简体中文 = "六阶法器", 繁体中文 = "六階法器", 英文 = "Tier 6 Artifact", 日文 = "6段法器", 韩文 = "6단계 법기", 泰文 = "อาวุธวิเศษขั้นที่ 6" } },
            { 道具信息Type.法器7, new 语言Key(){ 简体中文 = "七阶法器", 繁体中文 = "七階法器", 英文 = "Tier 7 Artifact", 日文 = "7段法器", 韩文 = "7단계 법기", 泰文 = "อาวุธวิเศษขั้นที่ 7" } },
            { 道具信息Type.法器8, new 语言Key(){ 简体中文 = "八阶法器", 繁体中文 = "八階法器", 英文 = "Tier 8 Artifact", 日文 = "8段法器", 韩文 = "8단계 법기", 泰文 = "อาวุธวิเศษขั้นที่ 8" } },
            { 道具信息Type.法器9, new 语言Key(){ 简体中文 = "九阶法器", 繁体中文 = "九階法器", 英文 = "Tier 9 Artifact", 日文 = "9段法器", 韩文 = "9단계 법기", 泰文 = "อาวุธวิเศษขั้นที่ 9" } },
            { 道具信息Type.法器10, new 语言Key(){ 简体中文 = "十阶法器", 繁体中文 = "十階法器", 英文 = "Tier 10 Artifact", 日文 = "10段法器", 韩文 = "10단계 법기", 泰文 = "อาวุธวิเศษขั้นที่ 10" } },
            { 道具信息Type.法器11, new 语言Key(){ 简体中文 = "十一阶法器", 繁体中文 = "十一階法器", 英文 = "Tier 11 Artifact", 日文 = "11段法器", 韩文 = "11단계 법기", 泰文 = "อาวุธวิเศษขั้นที่ 11" } },
            { 道具信息Type.法器12, new 语言Key(){ 简体中文 = "十二阶法器", 繁体中文 = "十二階法器", 英文 = "Tier 12 Artifact", 日文 = "12段法器", 韩文 = "12단계 법기", 泰文 = "อาวุธวิเศษขั้นที่ 12" } },
            { 道具信息Type.法器13, new 语言Key(){ 简体中文 = "十三阶法器", 繁体中文 = "十三階法器", 英文 = "Tier 13 Artifact", 日文 = "13段法器", 韩文 = "13단계 법기", 泰文 = "อาวุธวิเศษขั้นที่ 13" } },
            { 道具信息Type.法器14, new 语言Key(){ 简体中文 = "十四阶法器", 繁体中文 = "十四階法器", 英文 = "Tier 14 Artifact", 日文 = "14段法器", 韩文 = "14단계 법기", 泰文 = "อาวุธวิเศษขั้นที่ 14" } },
            { 道具信息Type.法器15, new 语言Key(){ 简体中文 = "十五阶法器", 繁体中文 = "十五階法器", 英文 = "Tier 15 Artifact", 日文 = "15段法器", 韩文 = "15단계 법기", 泰文 = "อาวุธวิเศษขั้นที่ 15" } },
            { 道具信息Type.法器16, new 语言Key(){ 简体中文 = "十六阶法器", 繁体中文 = "十六階法器", 英文 = "Tier 16 Artifact", 日文 = "16段法器", 韩文 = "16단계 법기", 泰文 = "อาวุธวิเศษขั้นที่ 16" } },

            // ===== 通用仙石（1-16 阶）=====
            { 道具信息Type.仙石1, new 语言Key(){ 简体中文 = "一阶仙石", 繁体中文 = "一階仙石", 英文 = "Tier 1 Spirit Stone", 日文 = "1段仙石", 韩文 = "1단계 선석", 泰文 = "หินวิญญาณขั้นที่ 1" } },
            { 道具信息Type.仙石2, new 语言Key(){ 简体中文 = "二阶仙石", 繁体中文 = "二階仙石", 英文 = "Tier 2 Spirit Stone", 日文 = "2段仙石", 韩文 = "2단계 선석", 泰文 = "หินวิญญาณขั้นที่ 2" } },
            { 道具信息Type.仙石3, new 语言Key(){ 简体中文 = "三阶仙石", 繁体中文 = "三階仙石", 英文 = "Tier 3 Spirit Stone", 日文 = "3段仙石", 韩文 = "3단계 선석", 泰文 = "หินวิญญาณขั้นที่ 3" } },
            { 道具信息Type.仙石4, new 语言Key(){ 简体中文 = "四阶仙石", 繁体中文 = "四階仙石", 英文 = "Tier 4 Spirit Stone", 日文 = "4段仙石", 韩文 = "4단계 선석", 泰文 = "หินวิญญาณขั้นที่ 4" } },
            { 道具信息Type.仙石5, new 语言Key(){ 简体中文 = "五阶仙石", 繁体中文 = "五階仙石", 英文 = "Tier 5 Spirit Stone", 日文 = "5段仙石", 韩文 = "5단계 선석", 泰文 = "หินวิญญาณขั้นที่ 5" } },
            { 道具信息Type.仙石6, new 语言Key(){ 简体中文 = "六阶仙石", 繁体中文 = "六階仙石", 英文 = "Tier 6 Spirit Stone", 日文 = "6段仙石", 韩文 = "6단계 선석", 泰文 = "หินวิญญาณขั้นที่ 6" } },
            { 道具信息Type.仙石7, new 语言Key(){ 简体中文 = "七阶仙石", 繁体中文 = "七階仙石", 英文 = "Tier 7 Spirit Stone", 日文 = "7段仙石", 韩文 = "7단계 선석", 泰文 = "หินวิญญาณขั้นที่ 7" } },
            { 道具信息Type.仙石8, new 语言Key(){ 简体中文 = "八阶仙石", 繁体中文 = "八階仙石", 英文 = "Tier 8 Spirit Stone", 日文 = "8段仙石", 韩文 = "8단계 선석", 泰文 = "หินวิญญาณขั้นที่ 8" } },
            { 道具信息Type.仙石9, new 语言Key(){ 简体中文 = "九阶仙石", 繁体中文 = "九階仙石", 英文 = "Tier 9 Spirit Stone", 日文 = "9段仙石", 韩文 = "9단계 선석", 泰文 = "หินวิญญาณขั้นที่ 9" } },
            { 道具信息Type.仙石10, new 语言Key(){ 简体中文 = "十阶仙石", 繁体中文 = "十階仙石", 英文 = "Tier 10 Spirit Stone", 日文 = "10段仙石", 韩文 = "10단계 선석", 泰文 = "หินวิญญาณขั้นที่ 10" } },
            { 道具信息Type.仙石11, new 语言Key(){ 简体中文 = "十一阶仙石", 繁体中文 = "十一階仙石", 英文 = "Tier 11 Spirit Stone", 日文 = "11段仙石", 韩文 = "11단계 선석", 泰文 = "หินวิญญาณขั้นที่ 11" } },
            { 道具信息Type.仙石12, new 语言Key(){ 简体中文 = "十二阶仙石", 繁体中文 = "十二階仙石", 英文 = "Tier 12 Spirit Stone", 日文 = "12段仙石", 韩文 = "12단계 선석", 泰文 = "หินวิญญาณขั้นที่ 12" } },
            { 道具信息Type.仙石13, new 语言Key(){ 简体中文 = "十三阶仙石", 繁体中文 = "十三階仙石", 英文 = "Tier 13 Spirit Stone", 日文 = "13段仙石", 韩文 = "13단계 선석", 泰文 = "หินวิญญาณขั้นที่ 13" } },
            { 道具信息Type.仙石14, new 语言Key(){ 简体中文 = "十四阶仙石", 繁体中文 = "十四階仙石", 英文 = "Tier 14 Spirit Stone", 日文 = "14段仙石", 韩文 = "14단계 선석", 泰文 = "หินวิญญาณขั้นที่ 14" } },
            { 道具信息Type.仙石15, new 语言Key(){ 简体中文 = "十五阶仙石", 繁体中文 = "十五階仙石", 英文 = "Tier 15 Spirit Stone", 日文 = "15段仙石", 韩文 = "15단계 선석", 泰文 = "หินวิญญาณขั้นที่ 15" } },
            { 道具信息Type.仙石16, new 语言Key(){ 简体中文 = "十六阶仙石", 繁体中文 = "十六階仙石", 英文 = "Tier 16 Spirit Stone", 日文 = "16段仙石", 韩文 = "16단계 선석", 泰文 = "หินวิญญาณขั้นที่ 16" } },
        };

        public static string Get道具信息Name(道具信息Type type)
        {
            if (道具信息NameDic.TryGetValue(type, out var name) && !string.IsNullOrEmpty(name)) return name;
            if (道具信息ToPropType.TryGetValue(type, out var propType) && Prop是否为法器材料(propType))
            {
                return 法器Config.Get多语言法器材料Name(GetProp法器材料Type(propType), GetProp阶数(propType));
            }
            return string.Empty;
        }

        public static string Get多语言道具信息Info(道具信息Type type)
        {
            if (多语言道具信息InfoDic.TryGetValue(type, out var key)) return 取多语言(key);
            if (道具信息InfoDic.TryGetValue(type, out var info) && !string.IsNullOrEmpty(info)) return info;
            if (道具信息ToPropType.TryGetValue(type, out var propType) && Prop是否为法器材料(propType))
            {
                return 法器Config.Get多语言法器材料描述(GetProp法器材料Type(propType), GetProp阶数(propType));
            }
            return string.Empty;
        }

        private static 语言Key K(string 简, string 繁, string 英, string 日, string 韩, string 泰)
            => new 语言Key() { 简体中文 = 简, 繁体中文 = 繁, 英文 = 英, 日文 = 日, 韩文 = 韩, 泰文 = 泰 };

        /// <summary>道具说明文本的多语言版本；未收录的 type 回退到 道具信息InfoDic 中文原文。</summary>
        public static Dictionary<道具信息Type, 语言Key> 多语言道具信息InfoDic = new Dictionary<道具信息Type, 语言Key>()
        {
            { 道具信息Type.None, K("无", "無", "None", "なし", "없음", "ไม่มี") },

            { 道具信息Type.功德, K("突破境界时不可或缺的核心材料,在领主府升级功德碑可以加速生成",
                "突破境界時不可或缺的核心材料，在領主府升級功德碑可以加速生成",
                "Indispensable core material for realm breakthroughs; upgrade the Merit Stele at the Lord's Manor to generate it faster.",
                "境界突破に欠かせない核心素材。領主府で功徳碑を強化すると生成が速くなる。",
                "경지 돌파에 없어서는 안 될 핵심 재료. 영주부에서 공덕비를 업그레이드하면 생성이 빨라진다.",
                "วัสดุหลักที่ขาดไม่ได้ในการฝ่าก้าวระดับ อัปเกรดศิลาอานิสงส์ที่จวนเจ้าเมืองเพื่อให้เกิดเร็วขึ้น") },
            { 道具信息Type.头盔锻造石, K("用于升级头盔装备的必备锻造材料,主线关卡掉落",
                "用於升級頭盔裝備的必備鍛造材料，主線關卡掉落",
                "Essential forging material for upgrading helms; drops from main-story stages.",
                "兜装備の強化に必須の鍛造素材。メインステージでドロップ。",
                "투구 장비 강화에 필수인 단조 재료. 메인 스테이지에서 드롭.",
                "วัสดุหลอมจำเป็นสำหรับอัปเกรดหมวก ดรอปจากด่านเนื้อเรื่องหลัก") },
            { 道具信息Type.射手经验值, K("提升射手英雄星级等级的关键材料,主线关卡掉落",
                "提升射手英雄星級等級的關鍵材料，主線關卡掉落",
                "Key material for raising Archer heroes' star level; drops from main-story stages.",
                "射手英雄の星レベルを上げる鍵となる素材。メインステージでドロップ。",
                "사수 영웅의 별 레벨을 올리는 핵심 재료. 메인 스테이지에서 드롭.",
                "วัสดุสำคัญในการเพิ่มระดับดาวของฮีโร่นักธนู ดรอปจากด่านเนื้อเรื่องหลัก") },
            { 道具信息Type.戒指锻造石, K("用于升级戒指装备的必备锻造材料,主线关卡掉落",
                "用於升級戒指裝備的必備鍛造材料，主線關卡掉落",
                "Essential forging material for upgrading rings; drops from main-story stages.",
                "指輪装備の強化に必須の鍛造素材。メインステージでドロップ。",
                "반지 장비 강화에 필수인 단조 재료. 메인 스테이지에서 드롭.",
                "วัสดุหลอมจำเป็นสำหรับอัปเกรดแหวน ดรอปจากด่านเนื้อเรื่องหลัก") },
            { 道具信息Type.战士经验值, K("提升战士英雄星级等级的关键材料,主线关卡掉落",
                "提升戰士英雄星級等級的關鍵材料，主線關卡掉落",
                "Key material for raising Warrior heroes' star level; drops from main-story stages.",
                "戦士英雄の星レベルを上げる鍵となる素材。メインステージでドロップ。",
                "전사 영웅의 별 레벨을 올리는 핵심 재료. 메인 스테이지에서 드롭.",
                "วัสดุสำคัญในการเพิ่มระดับดาวของฮีโร่นักรบ ดรอปจากด่านเนื้อเรื่องหลัก") },
            { 道具信息Type.护手锻造石, K("用于升级护手装备的必备锻造材料,主线关卡掉落",
                "用於升級護手裝備的必備鍛造材料，主線關卡掉落",
                "Essential forging material for upgrading gauntlets; drops from main-story stages.",
                "籠手装備の強化に必須の鍛造素材。メインステージでドロップ。",
                "장갑 장비 강화에 필수인 단조 재료. 메인 스테이지에서 드롭.",
                "วัสดุหลอมจำเป็นสำหรับอัปเกรดสนับมือ ดรอปจากด่านเนื้อเรื่องหลัก") },
            { 道具信息Type.招募卷, K("用于招募普通英雄的必备消耗品,主线关卡掉落",
                "用於招募普通英雄的必備消耗品，主線關卡掉落",
                "Required consumable for recruiting normal heroes; drops from main-story stages.",
                "普通英雄の招募に必要な消耗品。メインステージでドロップ。",
                "일반 영웅 모집에 필요한 소모품. 메인 스테이지에서 드롭.",
                "ไอเทมใช้สอยจำเป็นสำหรับรับสมัครฮีโร่ทั่วไป ดรอปจากด่านเนื้อเรื่องหลัก") },
            { 道具信息Type.控制经验值, K("提升控制英雄星级等级的关键材料,主线关卡掉落",
                "提升控制英雄星級等級的關鍵材料，主線關卡掉落",
                "Key material for raising Control heroes' star level; drops from main-story stages.",
                "制御英雄の星レベルを上げる鍵となる素材。メインステージでドロップ。",
                "제어 영웅의 별 레벨을 올리는 핵심 재료. 메인 스테이지에서 드롭.",
                "วัสดุสำคัญในการเพิ่มระดับดาวของฮีโร่ควบคุม ดรอปจากด่านเนื้อเรื่องหลัก") },
            { 道具信息Type.法师经验值, K("提升法师英雄星级等级的关键材料,主线关卡掉落",
                "提升法師英雄星級等級的關鍵材料，主線關卡掉落",
                "Key material for raising Mage heroes' star level; drops from main-story stages.",
                "法師英雄の星レベルを上げる鍵となる素材。メインステージでドロップ。",
                "법사 영웅의 별 레벨을 올리는 핵심 재료. 메인 스테이지에서 드롭.",
                "วัสดุสำคัญในการเพิ่มระดับดาวของฮีโร่จอมเวทย์ ดรอปจากด่านเนื้อเรื่องหลัก") },
            { 道具信息Type.洗练石, K("用于洗练重置装备附加词条的核心材料,主线关卡掉落",
                "用於洗練重置裝備附加詞條的核心材料，主線關卡掉落",
                "Core material for rerolling equipment affixes; drops from main-story stages.",
                "装備の追加詞条を洗練リセットする核心素材。メインステージでドロップ。",
                "장비 추가 옵션을 세련 초기화하는 핵심 재료. 메인 스테이지에서 드롭.",
                "วัสดุหลักสำหรับรีโรลแอฟฟิกซ์อุปกรณ์ ดรอปจากด่านเนื้อเรื่องหลัก") },
            { 道具信息Type.灵魂, K("升级灵矿场的关键材料,所有关卡掉落",
                "升級靈礦場的關鍵材料，所有關卡掉落",
                "Key material for upgrading the Spirit Mine; drops from all stages.",
                "霊鉱場の強化に必要な鍵素材。すべてのステージでドロップ。",
                "영광장 업그레이드에 필요한 핵심 재료. 모든 스테이지에서 드롭.",
                "วัสดุสำคัญสำหรับอัปเกรดเหมืองวิญญาณ ดรอปจากทุกด่าน") },
            { 道具信息Type.灵石, K("用途广泛,洪荒世界的通用货币",
                "用途廣泛，洪荒世界的通用貨幣",
                "Widely used; the common currency of the Primordial Realm.",
                "用途が広く、洪荒世界の共通通貨。",
                "용도가 넓은 홍황 세계의 공용 화폐.",
                "ใช้ได้กว้างขวาง เป็นเงินตราทั่วไปของโลก홍황") },
            { 道具信息Type.衣服锻造石, K("用于升级衣服装备的必备锻造材料,主线关卡掉落",
                "用於升級衣服裝備的必備鍛造材料，主線關卡掉落",
                "Essential forging material for upgrading armor; drops from main-story stages.",
                "衣服装備の強化に必須の鍛造素材。メインステージでドロップ。",
                "옷 장비 강화에 필수인 단조 재료. 메인 스테이지에서 드롭.",
                "วัสดุหลอมจำเป็นสำหรับอัปเกรดเสื้อเกราะ ดรอปจากด่านเนื้อเรื่องหลัก") },
            { 道具信息Type.辅助经验值, K("提升辅助英雄星级等级的关键材料,主线关卡掉落",
                "提升輔助英雄星級等級的關鍵材料，主線關卡掉落",
                "Key material for raising Support heroes' star level; drops from main-story stages.",
                "補助英雄の星レベルを上げる鍵となる素材。メインステージでドロップ。",
                "지원 영웅의 별 레벨을 올리는 핵심 재료. 메인 스테이지에서 드롭.",
                "วัสดุสำคัญในการเพิ่มระดับดาวของฮีโร่สนับสนุน ดรอปจากด่านเนื้อเรื่องหลัก") },
            { 道具信息Type.鞋子锻造石, K("用于升级鞋子装备的必备锻造材料,主线关卡掉落",
                "用於升級鞋子裝備的必備鍛造材料，主線關卡掉落",
                "Essential forging material for upgrading boots; drops from main-story stages.",
                "靴装備の強化に必須の鍛造素材。メインステージでドロップ。",
                "신발 장비 강화에 필수인 단조 재료. 메인 스테이지에서 드롭.",
                "วัสดุหลอมจำเป็นสำหรับอัปเกรดรองเท้า ดรอปจากด่านเนื้อเรื่องหลัก") },
            { 道具信息Type.项链锻造石, K("用于升级项链装备的必备锻造材料,主线关卡掉落",
                "用於升級項鍊裝備的必備鍛造材料，主線關卡掉落",
                "Essential forging material for upgrading necklaces; drops from main-story stages.",
                "首飾り装備の強化に必須の鍛造素材。メインステージでドロップ。",
                "목걸이 장비 강화에 필수인 단조 재료. 메인 스테이지에서 드롭.",
                "วัสดุหลอมจำเป็นสำหรับอัปเกรดสร้อยคอ ดรอปจากด่านเนื้อเรื่องหลัก") },
            { 道具信息Type.高级招募卷, K("用于招募高级稀有英雄的珍贵消耗品,所有关卡掉落,基础10%掉率",
                "用於招募高級稀有英雄的珍貴消耗品，所有關卡掉落，基礎10%掉率",
                "Precious consumable for recruiting advanced rare heroes; drops from all stages with a base 10% rate.",
                "上級レア英雄の招募に使う貴重な消耗品。全ステージでドロップ、基礎10%の確率。",
                "고급 희귀 영웅 모집에 쓰는 귀중한 소모품. 모든 스테이지에서 드롭, 기본 10% 확률.",
                "ไอเทมใช้สอยล้ำค่าสำหรับรับสมัครฮีโร่หายากขั้นสูง ดรอปจากทุกด่าน อัตราพื้นฐาน 10%") },

            // ===== 道宝 =====
            { 道具信息Type.道宝紫, K("随机获得一件天品品质的道宝,在道宝界面查看", "隨機獲得一件天品品質的道寶，在道寶界面查看", "Randomly obtain one Heaven-quality Dao Treasure; view it on the Dao Treasure screen.", "天品品質の道宝をランダムに1つ獲得。道宝画面で確認できる。", "천품 품질의 도보 1개를 무작위로 획득. 도보 화면에서 확인.", "สุ่มรับสมบัติเต๋าคุณภาพเทียน 1 ชิ้น ดูได้ที่หน้าสมบัติเต๋า") },
            { 道具信息Type.道宝橙, K("随机获得一件宇品品质的道宝,在道宝界面查看", "隨機獲得一件宇品品質的道寶，在道寶界面查看", "Randomly obtain one Universe-quality Dao Treasure; view it on the Dao Treasure screen.", "宇品品質の道宝をランダムに1つ獲得。道宝画面で確認できる。", "우품 품질의 도보 1개를 무작위로 획득. 도보 화면에서 확인.", "สุ่มรับสมบัติเต๋าคุณภาพอวี่ 1 ชิ้น ดูได้ที่หน้าสมบัติเต๋า") },
            { 道具信息Type.道宝粉, K("随机获得一件宙品品质的道宝,在道宝界面查看", "隨機獲得一件宙品品質的道寶，在道寶界面查看", "Randomly obtain one Cosmos-quality Dao Treasure; view it on the Dao Treasure screen.", "宙品品質の道宝をランダムに1つ獲得。道宝画面で確認できる。", "주품 품질의 도보 1개를 무작위로 획득. 도보 화면에서 확인.", "สุ่มรับสมบัติเต๋าคุณภาพโจว 1 ชิ้น ดูได้ที่หน้าสมบัติเต๋า") },
            { 道具信息Type.道宝红, K("随机获得一件洪品品质的道宝,在道宝界面查看", "隨機獲得一件洪品品質的道寶，在道寶界面查看", "Randomly obtain one Hong-quality Dao Treasure; view it on the Dao Treasure screen.", "洪品品質の道宝をランダムに1つ獲得。道宝画面で確認できる。", "홍품 품질의 도보 1개를 무작위로 획득. 도보 화면에서 확인.", "สุ่มรับสมบัติเต๋าคุณภาพหง 1 ชิ้น ดูได้ที่หน้าสมบัติเต๋า") },
            { 道具信息Type.道宝彩, K("随机获得一件荒品品质的道宝,在道宝界面查看", "隨機獲得一件荒品品質的道寶，在道寶界面查看", "Randomly obtain one Desolate-quality Dao Treasure; view it on the Dao Treasure screen.", "荒品品質の道宝をランダムに1つ獲得。道宝画面で確認できる。", "황품 품질의 도보 1개를 무작위로 획득. 도보 화면에서 확인.", "สุ่มรับสมบัติเต๋าคุณภาพฮวง 1 ชิ้น ดูได้ที่หน้าสมบัติเต๋า") },

            // ===== 灵药 =====
            { 道具信息Type.灵药白, K("随机获得一件黄品品质的灵药,炼制丹药所需", "隨機獲得一件黃品品質的靈藥，煉製丹藥所需", "Randomly obtain one Yellow-quality Spirit Herb, used for refining pills.", "黄品品質の霊薬をランダムに1つ獲得。丹薬の錬製に必要。", "황품 품질의 영약 1개를 무작위로 획득. 단약 연단에 필요.", "สุ่มรับยาวิญญาณคุณภาพหวง 1 ชิ้น ใช้ปรุงยาตำนาน") },
            { 道具信息Type.灵药绿, K("随机获得一件玄品品质的灵药,炼制丹药所需", "隨機獲得一件玄品品質的靈藥，煉製丹藥所需", "Randomly obtain one Mystic-quality Spirit Herb, used for refining pills.", "玄品品質の霊薬をランダムに1つ獲得。丹薬の錬製に必要。", "현품 품질의 영약 1개를 무작위로 획득. 단약 연단에 필요.", "สุ่มรับยาวิญญาณคุณภาพเสวียน 1 ชิ้น ใช้ปรุงยาตำนาน") },
            { 道具信息Type.灵药蓝, K("随机获得一件地品品质的灵药,炼制丹药所需", "隨機獲得一件地品品質的靈藥，煉製丹藥所需", "Randomly obtain one Earth-quality Spirit Herb, used for refining pills.", "地品品質の霊薬をランダムに1つ獲得。丹薬の錬製に必要。", "지품 품질의 영약 1개를 무작위로 획득. 단약 연단에 필요.", "สุ่มรับยาวิญญาณคุณภาพตี้ 1 ชิ้น ใช้ปรุงยาตำนาน") },
            { 道具信息Type.灵药紫, K("随机获得一件天品品质的灵药,炼制丹药所需", "隨機獲得一件天品品質的靈藥，煉製丹藥所需", "Randomly obtain one Heaven-quality Spirit Herb, used for refining pills.", "天品品質の霊薬をランダムに1つ獲得。丹薬の錬製に必要。", "천품 품질의 영약 1개를 무작위로 획득. 단약 연단에 필요.", "สุ่มรับยาวิญญาณคุณภาพเทียน 1 ชิ้น ใช้ปรุงยาตำนาน") },
            { 道具信息Type.灵药橙, K("随机获得一件宇品品质的灵药,炼制丹药所需", "隨機獲得一件宇品品質的靈藥，煉製丹藥所需", "Randomly obtain one Universe-quality Spirit Herb, used for refining pills.", "宇品品質の霊薬をランダムに1つ獲得。丹薬の錬製に必要。", "우품 품질의 영약 1개를 무작위로 획득. 단약 연단에 필요.", "สุ่มรับยาวิญญาณคุณภาพอวี่ 1 ชิ้น ใช้ปรุงยาตำนาน") },
            { 道具信息Type.灵药粉, K("随机获得一件宙品品质的灵药,炼制丹药所需", "隨機獲得一件宙品品質的靈藥，煉製丹藥所需", "Randomly obtain one Cosmos-quality Spirit Herb, used for refining pills.", "宙品品質の霊薬をランダムに1つ獲得。丹薬の錬製に必要。", "주품 품질의 영약 1개를 무작위로 획득. 단약 연단에 필요.", "สุ่มรับยาวิญญาณคุณภาพโจว 1 ชิ้น ใช้ปรุงยาตำนาน") },
            { 道具信息Type.灵药红, K("随机获得一件洪品品质的灵药,炼制丹药所需", "隨機獲得一件洪品品質的靈藥，煉製丹藥所需", "Randomly obtain one Hong-quality Spirit Herb, used for refining pills.", "洪品品質の霊薬をランダムに1つ獲得。丹薬の錬製に必要。", "홍품 품질의 영약 1개를 무작위로 획득. 단약 연단에 필요.", "สุ่มรับยาวิญญาณคุณภาพหง 1 ชิ้น ใช้ปรุงยาตำนาน") },
            { 道具信息Type.灵药彩, K("随机获得一件荒品品质的灵药,炼制丹药所需", "隨機獲得一件荒品品質的靈藥，煉製丹藥所需", "Randomly obtain one Desolate-quality Spirit Herb, used for refining pills.", "荒品品質の霊薬をランダムに1つ獲得。丹薬の錬製に必要。", "황품 품질의 영약 1개를 무작위로 획득. 단약 연단에 필요.", "สุ่มรับยาวิญญาณคุณภาพฮวง 1 ชิ้น ใช้ปรุงยาตำนาน") },

            // ===== 法则（品质）=====
            { 道具信息Type.法则橙, K("随机获得一件宇品品质的法则", "隨機獲得一件宇品品質的法則", "Randomly obtain one Universe-quality Law.", "宇品品質の法則をランダムに1つ獲得。", "우품 품질의 법칙 1개를 무작위로 획득.", "สุ่มรับกฎคุณภาพอวี่ 1 ชิ้น") },
            { 道具信息Type.法则粉, K("随机获得一件宙品品质的法则", "隨機獲得一件宙品品質的法則", "Randomly obtain one Cosmos-quality Law.", "宙品品質の法則をランダムに1つ獲得。", "주품 품질의 법칙 1개를 무작위로 획득.", "สุ่มรับกฎคุณภาพโจว 1 ชิ้น") },
            { 道具信息Type.法则红, K("随机获得一件洪品品质的法则", "隨機獲得一件洪品品質的法則", "Randomly obtain one Hong-quality Law.", "洪品品質の法則をランダムに1つ獲得。", "홍품 품질의 법칙 1개를 무작위로 획득.", "สุ่มรับกฎคุณภาพหง 1 ชิ้น") },
            { 道具信息Type.法则彩, K("随机获得一件荒品品质的法则", "隨機獲得一件荒品品質的法則", "Randomly obtain one Desolate-quality Law.", "荒品品質の法則をランダムに1つ獲得。", "황품 품질의 법칙 1개를 무작위로 획득.", "สุ่มรับกฎคุณภาพฮวง 1 ชิ้น") },

            // ===== 城墙法宝 =====
            { 道具信息Type.城墙紫, K("随机获得一件天品品质的城墙法宝", "隨機獲得一件天品品質的城牆法寶", "Randomly obtain one Heaven-quality Wall Artifact.", "天品品質の城壁法宝をランダムに1つ獲得。", "천품 품질의 성벽 법보 1개를 무작위로 획득.", "สุ่มรับอาวุธวิเศษกำแพงคุณภาพเทียน 1 ชิ้น") },
            { 道具信息Type.城墙橙, K("随机获得一件宇品品质的城墙法宝", "隨機獲得一件宇品品質的城牆法寶", "Randomly obtain one Universe-quality Wall Artifact.", "宇品品質の城壁法宝をランダムに1つ獲得。", "우품 품질의 성벽 법보 1개를 무작위로 획득.", "สุ่มรับอาวุธวิเศษกำแพงคุณภาพอวี่ 1 ชิ้น") },
            { 道具信息Type.城墙粉, K("随机获得一件宙品品质的城墙法宝", "隨機獲得一件宙品品質的城牆法寶", "Randomly obtain one Cosmos-quality Wall Artifact.", "宙品品質の城壁法宝をランダムに1つ獲得。", "주품 품질의 성벽 법보 1개를 무작위로 획득.", "สุ่มรับอาวุธวิเศษกำแพงคุณภาพโจว 1 ชิ้น") },
            { 道具信息Type.城墙红, K("随机获得一件洪品品质的城墙法宝", "隨機獲得一件洪品品質的城牆法寶", "Randomly obtain one Hong-quality Wall Artifact.", "洪品品質の城壁法宝をランダムに1つ獲得。", "홍품 품질의 성벽 법보 1개를 무작위로 획득.", "สุ่มรับอาวุธวิเศษกำแพงคุณภาพหง 1 ชิ้น") },
            { 道具信息Type.城墙彩, K("随机获得一件荒品品质的城墙法宝", "隨機獲得一件荒品品質的城牆法寶", "Randomly obtain one Desolate-quality Wall Artifact.", "荒品品質の城壁法宝をランダムに1つ獲得。", "황품 품질의 성벽 법보 1개를 무작위로 획득.", "สุ่มรับอาวุธวิเศษกำแพงคุณภาพฮวง 1 ชิ้น") },

            // ===== 英雄法则 =====
            { 道具信息Type.力之法则, K("提升盘古法则等级的关键材料", "提升盤古法則等級的關鍵材料", "Key material for raising Pangu's Law level.", "盤古の法則レベルを上げる鍵となる素材。", "반고 법칙 레벨을 올리는 핵심 재료.", "วัสดุสำคัญในการเพิ่มระดับกฎของผานกู่") },
            { 道具信息Type.禁之法则, K("提升琼霄法则等级的关键材料", "提升瓊霄法則等級的關鍵材料", "Key material for raising Qiongxiao's Law level.", "瓊霄の法則レベルを上げる鍵となる素材。", "경소 법칙 레벨을 올리는 핵심 재료.", "วัสดุสำคัญในการเพิ่มระดับกฎของฉงเซียว") },
            { 道具信息Type.鸿蒙法则, K("提升鸿钧法则等级的关键材料", "提升鴻鈞法則等級的關鍵材料", "Key material for raising Hongjun's Law level.", "鴻鈞の法則レベルを上げる鍵となる素材。", "홍균 법칙 레벨을 올리는 핵심 재료.", "วัสดุสำคัญในการเพิ่มระดับกฎของหงจวิน") },
            { 道具信息Type.冰之法则, K("提升碧霄法则等级的关键材料", "提升碧霄法則等級的關鍵材料", "Key material for raising Bixiao's Law level.", "碧霄の法則レベルを上げる鍵となる素材。", "벽소 법칙 레벨을 올리는 핵심 재료.", "วัสดุสำคัญในการเพิ่มระดับกฎของปี้เซียว") },
            { 道具信息Type.剑之法则, K("提升云霄法则等级的关键材料", "提升雲霄法則等級的關鍵材料", "Key material for raising Yunxiao's Law level.", "雲霄の法則レベルを上げる鍵となる素材。", "운소 법칙 레벨을 올리는 핵심 재료.", "วัสดุสำคัญในการเพิ่มระดับกฎของอวิ๋นเซียว") },
            { 道具信息Type.原始法则, K("提升原始法则等级的关键材料", "提升原始法則等級的關鍵材料", "Key material for raising Yuanshi's Law level.", "原始の法則レベルを上げる鍵となる素材。", "원시 법칙 레벨을 올리는 핵심 재료.", "วัสดุสำคัญในการเพิ่มระดับกฎของหยวนสือ") },
            { 道具信息Type.日之法则, K("提升羲和法则等级的关键材料", "提升羲和法則等級的關鍵材料", "Key material for raising Xihe's Law level.", "羲和の法則レベルを上げる鍵となる素材。", "희화 법칙 레벨을 올리는 핵심 재료.", "วัสดุสำคัญในการเพิ่มระดับกฎของซีเหอ") },
            { 道具信息Type.月之法则, K("提升常羲法则等级的关键材料", "提升常羲法則等級的關鍵材料", "Key material for raising Changxi's Law level.", "常羲の法則レベルを上げる鍵となる素材。", "상희 법칙 레벨을 올리는 핵심 재료.", "วัสดุสำคัญในการเพิ่มระดับกฎของฉางซี") },
            { 道具信息Type.火之法则, K("提升哪吒法则等级的关键材料", "提升哪吒法則等級的關鍵材料", "Key material for raising Nezha's Law level.", "哪吒の法則レベルを上げる鍵となる素材。", "나타 법칙 레벨을 올리는 핵심 재료.", "วัสดุสำคัญในการเพิ่มระดับกฎของเน่อจา") },
            { 道具信息Type.箭之法则, K("提升后羿法则等级的关键材料", "提升后羿法則等級的關鍵材料", "Key material for raising Houyi's Law level.", "后羿の法則レベルを上げる鍵となる素材。", "후예 법칙 레벨을 올리는 핵심 재료.", "วัสดุสำคัญในการเพิ่มระดับกฎของโฮ่วอี้") },
            { 道具信息Type.道之法则, K("提升老子法则等级的关键材料", "提升老子法則等級的關鍵材料", "Key material for raising Laozi's Law level.", "老子の法則レベルを上げる鍵となる素材。", "노자 법칙 레벨을 올리는 핵심 재료.", "วัสดุสำคัญในการเพิ่มระดับกฎของเหล่าจื่อ") },
            { 道具信息Type.斗之法则, K("提升孙悟空法则等级的关键材料", "提升孫悟空法則等級的關鍵材料", "Key material for raising Sun Wukong's Law level.", "孫悟空の法則レベルを上げる鍵となる素材。", "손오공 법칙 레벨을 올리는 핵심 재료.", "วัสดุสำคัญในการเพิ่มระดับกฎของซุนหงอคง") },
            { 道具信息Type.诛仙法则, K("提升通天法则等级的关键材料", "提升通天法則等級的關鍵材料", "Key material for raising Tongtian's Law level.", "通天の法則レベルを上げる鍵となる素材。", "통천 법칙 레벨을 올리는 핵심 재료.", "วัสดุสำคัญในการเพิ่มระดับกฎของทงเทียน") },
            { 道具信息Type.造化法则, K("提升女娲法则等级的关键材料", "提升女媧法則等級的關鍵材料", "Key material for raising Nuwa's Law level.", "女媧の法則レベルを上げる鍵となる素材。", "여와 법칙 레벨을 올리는 핵심 재료.", "วัสดุสำคัญในการเพิ่มระดับกฎของหนี่วา") },

            // ===== 其他材料 =====
            { 道具信息Type.功法经验, K("提升英雄功法等级的关键材料", "提升英雄功法等級的關鍵材料", "Key material for raising a hero's Art level.", "英雄の功法レベルを上げる鍵となる素材。", "영웅 공법 레벨을 올리는 핵심 재료.", "วัสดุสำคัญในการเพิ่มระดับวิชาของฮีโร่") },
            { 道具信息Type.法器粉尘, K("洗练法器词条的关键材料,分解法器获得", "洗練法器詞條的關鍵材料，分解法器獲得", "Key material for rerolling artifact affixes; obtained by dismantling artifacts.", "法器の詞条を洗練する鍵素材。法器を分解して入手。", "법기 옵션을 세련하는 핵심 재료. 법기를 분해해 획득.", "วัสดุสำคัญสำหรับรีโรลแอฟฟิกซ์อาวุธวิเศษ ได้จากการหลอมอาวุธวิเศษ") },
            { 道具信息Type.仙石精华, K("重铸仙石的关键材料,分解仙石获得", "重鑄仙石的關鍵材料，分解仙石獲得", "Key material for recasting spirit stones; obtained by dismantling them.", "仙石を重錬する鍵素材。仙石を分解して入手。", "선석을 재주조하는 핵심 재료. 선석을 분해해 획득.", "วัสดุสำคัญสำหรับหล่อหินวิญญาณใหม่ ได้จากการหลอมหินวิญญาณ") },
            { 道具信息Type.符箓, K("符文洗练需要的关键材料,分解符文获得", "符文洗練需要的關鍵材料，分解符文獲得", "Key material for rune rerolls; obtained by dismantling runes.", "符文の洗練に必要な鍵素材。符文を分解して入手。", "룬 세련에 필요한 핵심 재료. 룬을 분해해 획득.", "วัสดุสำคัญสำหรับรีโรลรูน ได้จากการหลอมรูน") },
            { 道具信息Type.矿石, K("升级道场建筑的关键材料", "升級道場建築的關鍵材料", "Key material for upgrading Dojo buildings.", "道場建築の強化に必要な鍵素材。", "도량 건물 업그레이드에 필요한 핵심 재료.", "วัสดุสำคัญสำหรับอัปเกรดสิ่งปลูกสร้างสำนักเต๋า") },
            { 道具信息Type.玄铁, K("升级道场建筑的关键材料", "升級道場建築的關鍵材料", "Key material for upgrading Dojo buildings.", "道場建築の強化に必要な鍵素材。", "도량 건물 업그레이드에 필요한 핵심 재료.", "วัสดุสำคัญสำหรับอัปเกรดสิ่งปลูกสร้างสำนักเต๋า") },
            { 道具信息Type.玉髓, K("升级道场建筑的关键材料", "升級道場建築的關鍵材料", "Key material for upgrading Dojo buildings.", "道場建築の強化に必要な鍵素材。", "도량 건물 업그레이드에 필요한 핵심 재료.", "วัสดุสำคัญสำหรับอัปเกรดสิ่งปลูกสร้างสำนักเต๋า") },

            { 道具信息Type.轮回石, K("轮回转世的关键材料,主线,符文,神物关卡掉落,三十三重天100层掉落2,300层3,600层4,1000层5,后续每1000层+1",
                "輪迴轉世的關鍵材料，主線、符文、神物關卡掉落，三十三重天100層掉落2,300層3,600層4,1000層5,後續每1000層+1",
                "Key material for reincarnation; drops from main-story, rune and divine-item stages. Thirty-Three Heavens: floor 100 → 2, 300 → 3, 600 → 4, 1000 → 5, +1 every 1000 floors thereafter.",
                "輪廻転生の鍵素材。メイン・符文・神物ステージでドロップ。三十三重天は100層で2、300層で3、600層で4、1000層で5、以降1000層ごとに+1。",
                "윤회전생의 핵심 재료. 메인, 룬, 신물 스테이지에서 드롭. 삼십삼중천은 100층 2개, 300층 3개, 600층 4개, 1000층 5개, 이후 1000층마다 +1.",
                "วัสดุสำคัญสำหรับเวียนว่ายเกิดใหม่ ดรอปจากด่านเนื้อเรื่อง รูน และสิ่งศักดิ์สิทธิ์ สวรรค์สามสิบสาม: ชั้น 100 ได้ 2, 300 ได้ 3, 600 ได้ 4, 1000 ได้ 5, ชั้นละ +1 ทุก 1000 ชั้นหลังจากนั้น") },
            { 道具信息Type.血晶, K("灵兽洗髓和进化的关键材料,分解灵兽获得", "靈獸洗髓和進化的關鍵材料，分解靈獸獲得", "Key material for beast marrow cleansing and evolution; obtained by dismantling beasts.", "霊獣の洗髄と進化の鍵素材。霊獣を分解して入手。", "영수 세수와 진화의 핵심 재료. 영수를 분해해 획득.", "วัสดุสำคัญสำหรับล้างไขกระดูกและวิวัฒน์อสูรวิญญาณ ได้จากการหลอมอสูรวิญญาณ") },

            { 道具信息Type.须弥气运, K("须弥宫气运之力,须弥宫获得,可兑换气运秘宝", "須彌宮氣運之力，須彌宮獲得，可兌換氣運秘寶", "Fortune power of Sumeru Palace, obtained there; exchangeable for Fortune Treasures.", "須弥宮の気運の力。須弥宮で入手し、気運の秘宝と交換できる。", "수미궁의 기운. 수미궁에서 얻으며 기운 비보로 교환할 수 있다.", "พลังวาสนาแห่งวังสุเมรุ ได้จากวังสุเมรุ แลกสมบัติลับวาสนาได้") },
            { 道具信息Type.娲皇气运, K("须弥宫气运之力,娲皇宫获得,可兑换气运秘宝", "須彌宮氣運之力，媧皇宮獲得，可兌換氣運秘寶", "Fortune power of Sumeru Palace, obtained at Nuwa Palace; exchangeable for Fortune Treasures.", "須弥宮の気運の力。媧皇宮で入手し、気運の秘宝と交換できる。", "수미궁의 기운. 와황궁에서 얻으며 기운 비보로 교환할 수 있다.", "พลังวาสนาแห่งวังสุเมรุ ได้จากวังหนี่วาหวง แลกสมบัติลับวาสนาได้") },
            { 道具信息Type.八景气运, K("须弥宫气运之力,八景宫获得,可兑换气运秘宝", "須彌宮氣運之力，八景宮獲得，可兌換氣運秘寶", "Fortune power of Sumeru Palace, obtained at Bajing Palace; exchangeable for Fortune Treasures.", "須弥宮の気運の力。八景宮で入手し、気運の秘宝と交換できる。", "수미궁의 기운. 팔경궁에서 얻으며 기운 비보로 교환할 수 있다.", "พลังวาสนาแห่งวังสุเมรุ ได้จากวังแปดทิวทัศน์ แลกสมบัติลับวาสนาได้") },
            { 道具信息Type.玉虚气运, K("须弥宫气运之力,玉虚宫获得,可兑换气运秘宝", "須彌宮氣運之力，玉虛宮獲得，可兌換氣運秘寶", "Fortune power of Sumeru Palace, obtained at Yuxu Palace; exchangeable for Fortune Treasures.", "須弥宮の気運の力。玉虚宮で入手し、気運の秘宝と交換できる。", "수미궁의 기운. 옥허궁에서 얻으며 기운 비보로 교환할 수 있다.", "พลังวาสนาแห่งวังสุเมรุ ได้จากวังอวี้ซวี แลกสมบัติลับวาสนาได้") },
            { 道具信息Type.碧游气运, K("须弥宫气运之力,碧游宫获得,可兑换气运秘宝", "須彌宮氣運之力，碧遊宮獲得，可兌換氣運秘寶", "Fortune power of Sumeru Palace, obtained at Biyou Palace; exchangeable for Fortune Treasures.", "須弥宮の気運の力。碧遊宮で入手し、気運の秘宝と交換できる。", "수미궁의 기운. 벽유궁에서 얻으며 기운 비보로 교환할 수 있다.", "พลังวาสนาแห่งวังสุเมรุ ได้จากวังปี้โหยว แลกสมบัติลับวาสนาได้") },
            { 道具信息Type.锻造石, K("领主装备锻造石,可用来强化领主装备", "領主裝備鍛造石，可用來強化領主裝備", "Lord equipment forge stone, used to strengthen lord equipment.", "領主装備の鍛造石。領主装備の強化に使える。", "영주 장비 단조석. 영주 장비 강화에 쓴다.", "หินหลอมอุปกรณ์เจ้าเมือง ใช้เสริมแกร่งอุปกรณ์เจ้าเมือง") },
            { 道具信息Type.职业经验, K("提升英雄境界的必须物品", "提升英雄境界的必須物品", "Required item for raising a hero's realm.", "英雄の境界を上げる必須アイテム。", "영웅 경지를 올리는 필수 아이템.", "ไอเทมจำเป็นสำหรับเพิ่มระดับฮีโร่") },

            // ===== 通用法器 =====
            { 道具信息Type.法器1, K("一阶法器材料，可以用来打造一阶法器", "一階法器材料，可以用來打造一階法器", "Tier-1 artifact material, used to forge tier-1 artifacts.", "1段法器の材料。1段法器の打造に使える。", "1단계 법기 재료. 1단계 법기 제작에 쓴다.", "วัสดุอาวุธวิเศษขั้นที่ 1 ใช้หลอมอาวุธวิเศษขั้นที่ 1") },
            { 道具信息Type.法器2, K("二阶法器材料，可以用来打造二阶法器", "二階法器材料，可以用來打造二階法器", "Tier-2 artifact material, used to forge tier-2 artifacts.", "2段法器の材料。2段法器の打造に使える。", "2단계 법기 재료. 2단계 법기 제작에 쓴다.", "วัสดุอาวุธวิเศษขั้นที่ 2 ใช้หลอมอาวุธวิเศษขั้นที่ 2") },
            { 道具信息Type.法器3, K("三阶法器材料，可以用来打造三阶法器", "三階法器材料，可以用來打造三階法器", "Tier-3 artifact material, used to forge tier-3 artifacts.", "3段法器の材料。3段法器の打造に使える。", "3단계 법기 재료. 3단계 법기 제작에 쓴다.", "วัสดุอาวุธวิเศษขั้นที่ 3 ใช้หลอมอาวุธวิเศษขั้นที่ 3") },
            { 道具信息Type.法器4, K("四阶法器材料，可以用来打造四阶法器", "四階法器材料，可以用來打造四階法器", "Tier-4 artifact material, used to forge tier-4 artifacts.", "4段法器の材料。4段法器の打造に使える。", "4단계 법기 재료. 4단계 법기 제작에 쓴다.", "วัสดุอาวุธวิเศษขั้นที่ 4 ใช้หลอมอาวุธวิเศษขั้นที่ 4") },
            { 道具信息Type.法器5, K("五阶法器材料，可以用来打造五阶法器", "五階法器材料，可以用來打造五階法器", "Tier-5 artifact material, used to forge tier-5 artifacts.", "5段法器の材料。5段法器の打造に使える。", "5단계 법기 재료. 5단계 법기 제작에 쓴다.", "วัสดุอาวุธวิเศษขั้นที่ 5 ใช้หลอมอาวุธวิเศษขั้นที่ 5") },
            { 道具信息Type.法器6, K("六阶法器材料，可以用来打造六阶法器", "六階法器材料，可以用來打造六階法器", "Tier-6 artifact material, used to forge tier-6 artifacts.", "6段法器の材料。6段法器の打造に使える。", "6단계 법기 재료. 6단계 법기 제작에 쓴다.", "วัสดุอาวุธวิเศษขั้นที่ 6 ใช้หลอมอาวุธวิเศษขั้นที่ 6") },
            { 道具信息Type.法器7, K("七阶法器材料，可以用来打造七阶法器", "七階法器材料，可以用來打造七階法器", "Tier-7 artifact material, used to forge tier-7 artifacts.", "7段法器の材料。7段法器の打造に使える。", "7단계 법기 재료. 7단계 법기 제작에 쓴다.", "วัสดุอาวุธวิเศษขั้นที่ 7 ใช้หลอมอาวุธวิเศษขั้นที่ 7") },
            { 道具信息Type.法器8, K("八阶法器材料，可以用来打造八阶法器", "八階法器材料，可以用來打造八階法器", "Tier-8 artifact material, used to forge tier-8 artifacts.", "8段法器の材料。8段法器の打造に使える。", "8단계 법기 재료. 8단계 법기 제작에 쓴다.", "วัสดุอาวุธวิเศษขั้นที่ 8 ใช้หลอมอาวุธวิเศษขั้นที่ 8") },
            { 道具信息Type.法器9, K("九阶法器材料，可以用来打造九阶法器", "九階法器材料，可以用來打造九階法器", "Tier-9 artifact material, used to forge tier-9 artifacts.", "9段法器の材料。9段法器の打造に使える。", "9단계 법기 재료. 9단계 법기 제작에 쓴다.", "วัสดุอาวุธวิเศษขั้นที่ 9 ใช้หลอมอาวุธวิเศษขั้นที่ 9") },
            { 道具信息Type.法器10, K("十阶法器材料，可以用来打造十阶法器", "十階法器材料，可以用來打造十階法器", "Tier-10 artifact material, used to forge tier-10 artifacts.", "10段法器の材料。10段法器の打造に使える。", "10단계 법기 재료. 10단계 법기 제작에 쓴다.", "วัสดุอาวุธวิเศษขั้นที่ 10 ใช้หลอมอาวุธวิเศษขั้นที่ 10") },
            { 道具信息Type.法器11, K("十一阶法器材料，可以用来打造十一阶法器", "十一階法器材料，可以用來打造十一階法器", "Tier-11 artifact material, used to forge tier-11 artifacts.", "11段法器の材料。11段法器の打造に使える。", "11단계 법기 재료. 11단계 법기 제작에 쓴다.", "วัสดุอาวุธวิเศษขั้นที่ 11 ใช้หลอมอาวุธวิเศษขั้นที่ 11") },
            { 道具信息Type.法器12, K("十二阶法器材料，可以用来打造十二阶法器", "十二階法器材料，可以用來打造十二階法器", "Tier-12 artifact material, used to forge tier-12 artifacts.", "12段法器の材料。12段法器の打造に使える。", "12단계 법기 재료. 12단계 법기 제작에 쓴다.", "วัสดุอาวุธวิเศษขั้นที่ 12 ใช้หลอมอาวุธวิเศษขั้นที่ 12") },
            { 道具信息Type.法器13, K("十三阶法器材料，可以用来打造十三阶法器", "十三階法器材料，可以用來打造十三階法器", "Tier-13 artifact material, used to forge tier-13 artifacts.", "13段法器の材料。13段法器の打造に使える。", "13단계 법기 재료. 13단계 법기 제작에 쓴다.", "วัสดุอาวุธวิเศษขั้นที่ 13 ใช้หลอมอาวุธวิเศษขั้นที่ 13") },
            { 道具信息Type.法器14, K("十四阶法器材料，可以用来打造十四阶法器", "十四階法器材料，可以用來打造十四階法器", "Tier-14 artifact material, used to forge tier-14 artifacts.", "14段法器の材料。14段法器の打造に使える。", "14단계 법기 재료. 14단계 법기 제작에 쓴다.", "วัสดุอาวุธวิเศษขั้นที่ 14 ใช้หลอมอาวุธวิเศษขั้นที่ 14") },
            { 道具信息Type.法器15, K("十五阶法器材料，可以用来打造十五阶法器", "十五階法器材料，可以用來打造十五階法器", "Tier-15 artifact material, used to forge tier-15 artifacts.", "15段法器の材料。15段法器の打造に使える。", "15단계 법기 재료. 15단계 법기 제작에 쓴다.", "วัสดุอาวุธวิเศษขั้นที่ 15 ใช้หลอมอาวุธวิเศษขั้นที่ 15") },
            { 道具信息Type.法器16, K("十六阶法器材料，可以用来打造十六阶法器", "十六階法器材料，可以用來打造十六階法器", "Tier-16 artifact material, used to forge tier-16 artifacts.", "16段法器の材料。16段法器の打造に使える。", "16단계 법기 재료. 16단계 법기 제작에 쓴다.", "วัสดุอาวุธวิเศษขั้นที่ 16 ใช้หลอมอาวุธวิเศษขั้นที่ 16") },

            // ===== 通用仙石 =====
            { 道具信息Type.仙石1, K("一阶仙石，可以镶嵌在法器上", "一階仙石，可以鑲嵌在法器上", "Tier-1 spirit stone; can be socketed into artifacts.", "1段仙石。法器にはめ込める。", "1단계 선석. 법기에 장착할 수 있다.", "หินวิญญาณขั้นที่ 1 ฝังลงอาวุธวิเศษได้") },
            { 道具信息Type.仙石2, K("二阶仙石，可以镶嵌在法器上", "二階仙石，可以鑲嵌在法器上", "Tier-2 spirit stone; can be socketed into artifacts.", "2段仙石。法器にはめ込める。", "2단계 선석. 법기에 장착할 수 있다.", "หินวิญญาณขั้นที่ 2 ฝังลงอาวุธวิเศษได้") },
            { 道具信息Type.仙石3, K("三阶仙石，可以镶嵌在法器上", "三階仙石，可以鑲嵌在法器上", "Tier-3 spirit stone; can be socketed into artifacts.", "3段仙石。法器にはめ込める。", "3단계 선석. 법기에 장착할 수 있다.", "หินวิญญาณขั้นที่ 3 ฝังลงอาวุธวิเศษได้") },
            { 道具信息Type.仙石4, K("四阶仙石，可以镶嵌在法器上", "四階仙石，可以鑲嵌在法器上", "Tier-4 spirit stone; can be socketed into artifacts.", "4段仙石。法器にはめ込める。", "4단계 선석. 법기에 장착할 수 있다.", "หินวิญญาณขั้นที่ 4 ฝังลงอาวุธวิเศษได้") },
            { 道具信息Type.仙石5, K("五阶仙石，可以镶嵌在法器上", "五階仙石，可以鑲嵌在法器上", "Tier-5 spirit stone; can be socketed into artifacts.", "5段仙石。法器にはめ込める。", "5단계 선석. 법기에 장착할 수 있다.", "หินวิญญาณขั้นที่ 5 ฝังลงอาวุธวิเศษได้") },
            { 道具信息Type.仙石6, K("六阶仙石，可以镶嵌在法器上", "六階仙石，可以鑲嵌在法器上", "Tier-6 spirit stone; can be socketed into artifacts.", "6段仙石。法器にはめ込める。", "6단계 선석. 법기에 장착할 수 있다.", "หินวิญญาณขั้นที่ 6 ฝังลงอาวุธวิเศษได้") },
            { 道具信息Type.仙石7, K("七阶仙石，可以镶嵌在法器上", "七階仙石，可以鑲嵌在法器上", "Tier-7 spirit stone; can be socketed into artifacts.", "7段仙石。法器にはめ込める。", "7단계 선석. 법기에 장착할 수 있다.", "หินวิญญาณขั้นที่ 7 ฝังลงอาวุธวิเศษได้") },
            { 道具信息Type.仙石8, K("八阶仙石，可以镶嵌在法器上", "八階仙石，可以鑲嵌在法器上", "Tier-8 spirit stone; can be socketed into artifacts.", "8段仙石。法器にはめ込める。", "8단계 선석. 법기에 장착할 수 있다.", "หินวิญญาณขั้นที่ 8 ฝังลงอาวุธวิเศษได้") },
            { 道具信息Type.仙石9, K("九阶仙石，可以镶嵌在法器上", "九階仙石，可以鑲嵌在法器上", "Tier-9 spirit stone; can be socketed into artifacts.", "9段仙石。法器にはめ込める。", "9단계 선석. 법기에 장착할 수 있다.", "หินวิญญาณขั้นที่ 9 ฝังลงอาวุธวิเศษได้") },
            { 道具信息Type.仙石10, K("十阶仙石，可以镶嵌在法器上", "十階仙石，可以鑲嵌在法器上", "Tier-10 spirit stone; can be socketed into artifacts.", "10段仙石。法器にはめ込める。", "10단계 선석. 법기에 장착할 수 있다.", "หินวิญญาณขั้นที่ 10 ฝังลงอาวุธวิเศษได้") },
            { 道具信息Type.仙石11, K("十一阶仙石，可以镶嵌在法器上", "十一階仙石，可以鑲嵌在法器上", "Tier-11 spirit stone; can be socketed into artifacts.", "11段仙石。法器にはめ込める。", "11단계 선석. 법기에 장착할 수 있다.", "หินวิญญาณขั้นที่ 11 ฝังลงอาวุธวิเศษได้") },
            { 道具信息Type.仙石12, K("十二阶仙石，可以镶嵌在法器上", "十二階仙石，可以鑲嵌在法器上", "Tier-12 spirit stone; can be socketed into artifacts.", "12段仙石。法器にはめ込める。", "12단계 선석. 법기에 장착할 수 있다.", "หินวิญญาณขั้นที่ 12 ฝังลงอาวุธวิเศษได้") },
            { 道具信息Type.仙石13, K("十三阶仙石，可以镶嵌在法器上", "十三階仙石，可以鑲嵌在法器上", "Tier-13 spirit stone; can be socketed into artifacts.", "13段仙石。法器にはめ込める。", "13단계 선석. 법기에 장착할 수 있다.", "หินวิญญาณขั้นที่ 13 ฝังลงอาวุธวิเศษได้") },
            { 道具信息Type.仙石14, K("十四阶仙石，可以镶嵌在法器上", "十四階仙石，可以鑲嵌在法器上", "Tier-14 spirit stone; can be socketed into artifacts.", "14段仙石。法器にはめ込める。", "14단계 선석. 법기에 장착할 수 있다.", "หินวิญญาณขั้นที่ 14 ฝังลงอาวุธวิเศษได้") },
            { 道具信息Type.仙石15, K("十五阶仙石，可以镶嵌在法器上", "十五階仙石，可以鑲嵌在法器上", "Tier-15 spirit stone; can be socketed into artifacts.", "15段仙石。法器にはめ込める。", "15단계 선석. 법기에 장착할 수 있다.", "หินวิญญาณขั้นที่ 15 ฝังลงอาวุธวิเศษได้") },
            { 道具信息Type.仙石16, K("十六阶仙石，可以镶嵌在法器上", "十六階仙石，可以鑲嵌在法器上", "Tier-16 spirit stone; can be socketed into artifacts.", "16段仙石。法器にはめ込める。", "16단계 선석. 법기에 장착할 수 있다.", "หินวิญญาณขั้นที่ 16 ฝังลงอาวุธวิเศษได้") },
        };

        public static string Get道具信息Info(道具信息Type type)
        {
            if (道具信息InfoDic.TryGetValue(type, out var info) && !string.IsNullOrEmpty(info)) return info;
            if (道具信息ToPropType.TryGetValue(type, out var propType) && Prop是否为法器材料(propType))
            {
                return 法器Config.Get多语言法器材料描述(GetProp法器材料Type(propType), GetProp阶数(propType));
            }
            return string.Empty;
        }
    }
}