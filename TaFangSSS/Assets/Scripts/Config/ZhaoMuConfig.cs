using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Config
{
    public class ZhaoMuItem
    {
        public QualityType type;
        public int count;
    }

    public class ZhaoMuConfig
    {
        public static Dictionary<PropType, int> 招募商店价格Dic = new Dictionary<PropType, int>()
        {
            // 黄品价格 = 5
            { PropType.丹童元神, 10 },
            { PropType.土地元神, 10 },
            { PropType.河伯元神, 10 },
            { PropType.瑶池仙女元神, 10 },

            // 玄品价格 = 10
            { PropType.石敢当元神, 30 },
            { PropType.玄女元神, 30 },
            { PropType.龟丞相元神, 30 },
            { PropType.太白金星元神, 30 },

            // 地品价格 = 20
            { PropType.多闻天王元神, 100 },
            { PropType.广目天王元神, 100 },
            { PropType.雷震子元神, 100 },
            { PropType.月老元神, 100 },

            // 天品价格 = 40
            { PropType.嫦娥元神, 300 },
            { PropType.杨戬元神, 300 },
            { PropType.妲己元神, 300 },
            { PropType.牛魔王元神, 300 },

            // 宇品价格 = 80
            { PropType.哪吒元神, 1000 },
            { PropType.孙悟空元神, 1000 },
            { PropType.碧霄元神, 1000 },
            { PropType.琼霄元神, 1000 },

            // 宙品价格 = 160
            { PropType.羲和元神, 5000 },
            { PropType.常羲元神, 5000 },
            { PropType.后羿元神, 5000 },
            { PropType.云霄元神, 5000 },

            // 洪品价格 = 320
            { PropType.女娲元神, 15000 },
            { PropType.老子元神, 15000 },
            { PropType.通天元神, 15000 },
            { PropType.元始元神, 15000 },
            
            { PropType.盘古元神, 100000 },
            { PropType.鸿钧元神, 100000 },
        };
        
        public static Dictionary<JingJieType, List<ZhaoMuItem>> ZhaoMuGaiLvNormalDic =
            new Dictionary<JingJieType, List<ZhaoMuItem>>()
            {
                {
                    JingJieType.练气,
                    new List<ZhaoMuItem>()
                    {
                        new ZhaoMuItem() { type = QualityType.黄品, count = 75 },
                        new ZhaoMuItem() { type = QualityType.玄品, count = 25 }
                    }
                },

                {
                    JingJieType.筑基,
                    new List<ZhaoMuItem>()
                    {
                        new ZhaoMuItem() { type = QualityType.黄品, count = 60 },
                        new ZhaoMuItem() { type = QualityType.玄品, count = 40 }
                    }
                },

                {
                    JingJieType.金丹,
                    new List<ZhaoMuItem>()
                    {
                        new ZhaoMuItem() { type = QualityType.黄品, count = 40 },
                        new ZhaoMuItem() { type = QualityType.玄品, count = 60 },
                    }
                },

                {
                    JingJieType.元婴,
                    new List<ZhaoMuItem>()
                    {
                        new ZhaoMuItem() { type = QualityType.黄品, count = 40 },
                        new ZhaoMuItem() { type = QualityType.玄品, count = 45 },
                        new ZhaoMuItem() { type = QualityType.地品, count = 15 }
                    }
                },

                {
                    JingJieType.化神,
                    new List<ZhaoMuItem>()
                    {
                        new ZhaoMuItem() { type = QualityType.黄品, count = 30 },
                        new ZhaoMuItem() { type = QualityType.玄品, count = 50 },
                        new ZhaoMuItem() { type = QualityType.地品, count = 20 }
                    }
                },

                {
                    JingJieType.合体,
                    new List<ZhaoMuItem>()
                    {
                        new ZhaoMuItem() { type = QualityType.黄品, count = 25 },
                        new ZhaoMuItem() { type = QualityType.玄品, count = 50 },
                        new ZhaoMuItem() { type = QualityType.地品, count = 20 },
                        new ZhaoMuItem() { type = QualityType.天品, count = 5 }
                    }
                },

                {
                    JingJieType.大乘,
                    new List<ZhaoMuItem>()
                    {
                        new ZhaoMuItem() { type = QualityType.黄品, count = 20 },
                        new ZhaoMuItem() { type = QualityType.玄品, count = 45 },
                        new ZhaoMuItem() { type = QualityType.地品, count = 25 },
                        new ZhaoMuItem() { type = QualityType.天品, count = 10 }
                    }
                },

                {
                    JingJieType.天仙,
                    new List<ZhaoMuItem>()
                    {
                        new ZhaoMuItem() { type = QualityType.黄品, count = 15 },
                        new ZhaoMuItem() { type = QualityType.玄品, count = 40 },
                        new ZhaoMuItem() { type = QualityType.地品, count = 30 },
                        new ZhaoMuItem() { type = QualityType.天品, count = 15 }
                    }
                },

                {
                    JingJieType.玄仙,
                    new List<ZhaoMuItem>()
                    {
                        new ZhaoMuItem() { type = QualityType.黄品, count = 10 },
                        new ZhaoMuItem() { type = QualityType.玄品, count = 35 },
                        new ZhaoMuItem() { type = QualityType.地品, count = 35 },
                        new ZhaoMuItem() { type = QualityType.天品, count = 20 }
                    }
                },

                {
                    JingJieType.金仙,
                    new List<ZhaoMuItem>()
                    {
                        new ZhaoMuItem() { type = QualityType.黄品, count = 10 },
                        new ZhaoMuItem() { type = QualityType.玄品, count = 32 },
                        new ZhaoMuItem() { type = QualityType.地品, count = 35 },
                        new ZhaoMuItem() { type = QualityType.天品, count = 20 },
                        new ZhaoMuItem() { type = QualityType.宇品, count = 3 }
                    }
                },

                {
                    JingJieType.太乙金仙,
                    new List<ZhaoMuItem>()
                    {
                        new ZhaoMuItem() { type = QualityType.黄品, count = 10 },
                        new ZhaoMuItem() { type = QualityType.玄品, count = 20 },
                        new ZhaoMuItem() { type = QualityType.地品, count = 40 },
                        new ZhaoMuItem() { type = QualityType.天品, count = 25 },
                        new ZhaoMuItem() { type = QualityType.宇品, count = 5 }
                    }
                },

                {
                    JingJieType.大罗金仙,
                    new List<ZhaoMuItem>()
                    {
                        new ZhaoMuItem() { type = QualityType.黄品, count = 5 },
                        new ZhaoMuItem() { type = QualityType.玄品, count = 15 },
                        new ZhaoMuItem() { type = QualityType.地品, count = 42 },
                        new ZhaoMuItem() { type = QualityType.天品, count = 30 },
                        new ZhaoMuItem() { type = QualityType.宇品, count = 8 }
                    }
                },

                {
                    JingJieType.准圣,
                    new List<ZhaoMuItem>()
                    {
                        new ZhaoMuItem() { type = QualityType.黄品, count = 3 },
                        new ZhaoMuItem() { type = QualityType.玄品, count = 10 },
                        new ZhaoMuItem() { type = QualityType.地品, count = 40 },
                        new ZhaoMuItem() { type = QualityType.天品, count = 35 },
                        new ZhaoMuItem() { type = QualityType.宇品, count = 12 }
                    }
                },

                {
                    JingJieType.圣人,
                    new List<ZhaoMuItem>()
                    {
                        new ZhaoMuItem() { type = QualityType.黄品, count = 3 },
                        new ZhaoMuItem() { type = QualityType.玄品, count = 10 },
                        new ZhaoMuItem() { type = QualityType.地品, count = 25 },
                        new ZhaoMuItem() { type = QualityType.天品, count = 45 },
                        new ZhaoMuItem() { type = QualityType.宇品, count = 16 },
                        new ZhaoMuItem() { type = QualityType.宙品, count = 1 },
                    }
                },

                {
                    JingJieType.天道圣人,
                    new List<ZhaoMuItem>()
                    {
                        new ZhaoMuItem() { type = QualityType.黄品, count = 2 },
                        new ZhaoMuItem() { type = QualityType.玄品, count = 10 },
                        new ZhaoMuItem() { type = QualityType.地品, count = 20 },
                        new ZhaoMuItem() { type = QualityType.天品, count = 45 },
                        new ZhaoMuItem() { type = QualityType.宇品, count = 20 },
                        new ZhaoMuItem() { type = QualityType.宙品, count = 3 },
                    }
                },

                {
                    JingJieType.大道圣人,
                    new List<ZhaoMuItem>()
                    {
                        new ZhaoMuItem() { type = QualityType.黄品, count = 2 },
                        new ZhaoMuItem() { type = QualityType.玄品, count = 8 },
                        new ZhaoMuItem() { type = QualityType.地品, count = 16 },
                        new ZhaoMuItem() { type = QualityType.天品, count = 45 },
                        new ZhaoMuItem() { type = QualityType.宇品, count = 24 },
                        new ZhaoMuItem() { type = QualityType.宙品, count = 5 },
                    }
                },

                {
                    JingJieType.混元圣人,
                    new List<ZhaoMuItem>()
                    {
                        new ZhaoMuItem() { type = QualityType.黄品, count = 1 },
                        new ZhaoMuItem() { type = QualityType.玄品, count = 4 },
                        new ZhaoMuItem() { type = QualityType.地品, count = 12 },
                        new ZhaoMuItem() { type = QualityType.天品, count = 45 },
                        new ZhaoMuItem() { type = QualityType.宇品, count = 30 },
                        new ZhaoMuItem() { type = QualityType.宙品, count = 8 },
                    }
                },
                
                {
                    JingJieType.鸿蒙,
                    new List<ZhaoMuItem>()
                    {
                        new ZhaoMuItem() { type = QualityType.黄品, count = 1 },
                        new ZhaoMuItem() { type = QualityType.玄品, count = 2 },
                        new ZhaoMuItem() { type = QualityType.地品, count = 5 },
                        new ZhaoMuItem() { type = QualityType.天品, count = 45 },
                        new ZhaoMuItem() { type = QualityType.宇品, count = 35 },
                        new ZhaoMuItem() { type = QualityType.宙品, count = 12 },
                    }
                },
            };







        public static Dictionary<JingJieType, List<ZhaoMuItem>> ZhaoMuGaiLvGaoJiDic =
            new Dictionary<JingJieType, List<ZhaoMuItem>>()
            {
                {
                    JingJieType.练气,
                    new List<ZhaoMuItem>()
                    {
                        new ZhaoMuItem() { type = QualityType.黄品, count = 25 },
                        new ZhaoMuItem() { type = QualityType.玄品, count = 50 },
                        new ZhaoMuItem() { type = QualityType.地品, count = 25 },
                    }
                },

                {
                    JingJieType.筑基,
                    new List<ZhaoMuItem>()
                    {
                        new ZhaoMuItem() { type = QualityType.黄品, count = 20 },
                        new ZhaoMuItem() { type = QualityType.玄品, count = 45 },
                        new ZhaoMuItem() { type = QualityType.地品, count = 40 },
                    }
                },

                {
                    JingJieType.金丹,
                    new List<ZhaoMuItem>()
                    {
                        new ZhaoMuItem() { type = QualityType.黄品, count = 15 },
                        new ZhaoMuItem() { type = QualityType.玄品, count = 40 },
                        new ZhaoMuItem() { type = QualityType.地品, count = 30 },
                        new ZhaoMuItem() { type = QualityType.天品, count = 15 }
                    }
                },

                {
                    JingJieType.元婴,
                    new List<ZhaoMuItem>()
                    {
                        new ZhaoMuItem() { type = QualityType.黄品, count = 10 },
                        new ZhaoMuItem() { type = QualityType.玄品, count = 35 },
                        new ZhaoMuItem() { type = QualityType.地品, count = 35 },
                        new ZhaoMuItem() { type = QualityType.天品, count = 20 }
                    }
                },

                {
                    JingJieType.化神,
                    new List<ZhaoMuItem>()
                    {
                        new ZhaoMuItem() { type = QualityType.黄品, count = 10 },
                        new ZhaoMuItem() { type = QualityType.玄品, count = 32 },
                        new ZhaoMuItem() { type = QualityType.地品, count = 35 },
                        new ZhaoMuItem() { type = QualityType.天品, count = 20 },
                        new ZhaoMuItem() { type = QualityType.宇品, count = 3 }
                    }
                },

                {
                    JingJieType.合体,
                    new List<ZhaoMuItem>()
                    {
                        new ZhaoMuItem() { type = QualityType.黄品, count = 10 },
                        new ZhaoMuItem() { type = QualityType.玄品, count = 20 },
                        new ZhaoMuItem() { type = QualityType.地品, count = 40 },
                        new ZhaoMuItem() { type = QualityType.天品, count = 25 },
                        new ZhaoMuItem() { type = QualityType.宇品, count = 5 }
                    }
                },

                {
                    JingJieType.大乘,
                    new List<ZhaoMuItem>()
                    {
                        new ZhaoMuItem() { type = QualityType.黄品, count = 5 },
                        new ZhaoMuItem() { type = QualityType.玄品, count = 15 },
                        new ZhaoMuItem() { type = QualityType.地品, count = 42 },
                        new ZhaoMuItem() { type = QualityType.天品, count = 30 },
                        new ZhaoMuItem() { type = QualityType.宇品, count = 8 }
                    }
                },

                {
                    JingJieType.天仙,
                    new List<ZhaoMuItem>()
                    {
                        new ZhaoMuItem() { type = QualityType.黄品, count = 3 },
                        new ZhaoMuItem() { type = QualityType.玄品, count = 10 },
                        new ZhaoMuItem() { type = QualityType.地品, count = 40 },
                        new ZhaoMuItem() { type = QualityType.天品, count = 35 },
                        new ZhaoMuItem() { type = QualityType.宇品, count = 12 }
                    }
                },

                {
                    JingJieType.玄仙,
                    new List<ZhaoMuItem>()
                    {
                        new ZhaoMuItem() { type = QualityType.黄品, count = 3 },
                        new ZhaoMuItem() { type = QualityType.玄品, count = 10 },
                        new ZhaoMuItem() { type = QualityType.地品, count = 25 },
                        new ZhaoMuItem() { type = QualityType.天品, count = 45 },
                        new ZhaoMuItem() { type = QualityType.宇品, count = 16 },
                        new ZhaoMuItem() { type = QualityType.宙品, count = 1 },
                    }
                },

                {
                    JingJieType.金仙,
                    new List<ZhaoMuItem>()
                    {
                        new ZhaoMuItem() { type = QualityType.黄品, count = 2 },
                        new ZhaoMuItem() { type = QualityType.玄品, count = 10 },
                        new ZhaoMuItem() { type = QualityType.地品, count = 20 },
                        new ZhaoMuItem() { type = QualityType.天品, count = 45 },
                        new ZhaoMuItem() { type = QualityType.宇品, count = 20 },
                        new ZhaoMuItem() { type = QualityType.宙品, count = 3 },
                    }
                },

                {
                    JingJieType.太乙金仙,
                    new List<ZhaoMuItem>()
                    {
                        new ZhaoMuItem() { type = QualityType.黄品, count = 2 },
                        new ZhaoMuItem() { type = QualityType.玄品, count = 8 },
                        new ZhaoMuItem() { type = QualityType.地品, count = 16 },
                        new ZhaoMuItem() { type = QualityType.天品, count = 45 },
                        new ZhaoMuItem() { type = QualityType.宇品, count = 24 },
                        new ZhaoMuItem() { type = QualityType.宙品, count = 5 },
                    }
                },

                {
                    JingJieType.大罗金仙,
                    new List<ZhaoMuItem>()
                    {
                        new ZhaoMuItem() { type = QualityType.黄品, count = 1 },
                        new ZhaoMuItem() { type = QualityType.玄品, count = 4 },
                        new ZhaoMuItem() { type = QualityType.地品, count = 12 },
                        new ZhaoMuItem() { type = QualityType.天品, count = 45 },
                        new ZhaoMuItem() { type = QualityType.宇品, count = 30 },
                        new ZhaoMuItem() { type = QualityType.宙品, count = 8 },
                    }
                },

                {
                    JingJieType.准圣,
                    new List<ZhaoMuItem>()
                    {
                        new ZhaoMuItem() { type = QualityType.黄品, count = 1 },
                        new ZhaoMuItem() { type = QualityType.玄品, count = 4 },
                        new ZhaoMuItem() { type = QualityType.地品, count = 13 },
                        new ZhaoMuItem() { type = QualityType.天品, count = 35 },
                        new ZhaoMuItem() { type = QualityType.宇品, count = 35 },
                        new ZhaoMuItem() { type = QualityType.宙品, count = 12 },
                    }
                },

                {
                    JingJieType.圣人,
                    new List<ZhaoMuItem>()
                    {
                        new ZhaoMuItem() { type = QualityType.黄品, count = 1 },
                        new ZhaoMuItem() { type = QualityType.玄品, count = 4 },
                        new ZhaoMuItem() { type = QualityType.地品, count = 13 },
                        new ZhaoMuItem() { type = QualityType.天品, count = 30 },
                        new ZhaoMuItem() { type = QualityType.宇品, count = 35 },
                        new ZhaoMuItem() { type = QualityType.宙品, count = 15 },
                        new ZhaoMuItem() { type = QualityType.洪品, count = 2 },
                    }
                },

                {
                    JingJieType.天道圣人,
                    new List<ZhaoMuItem>()
                    {
                        new ZhaoMuItem() { type = QualityType.黄品, count = 1 },
                        new ZhaoMuItem() { type = QualityType.玄品, count = 4 },
                        new ZhaoMuItem() { type = QualityType.地品, count = 13 },
                        new ZhaoMuItem() { type = QualityType.天品, count = 25 },
                        new ZhaoMuItem() { type = QualityType.宇品, count = 35 },
                        new ZhaoMuItem() { type = QualityType.宙品, count = 18 },
                        new ZhaoMuItem() { type = QualityType.洪品, count = 4 },
                    }
                },

                {
                    JingJieType.大道圣人,
                    new List<ZhaoMuItem>()
                    {
                        new ZhaoMuItem() { type = QualityType.黄品, count = 1 },
                        new ZhaoMuItem() { type = QualityType.玄品, count = 2 },
                        new ZhaoMuItem() { type = QualityType.地品, count = 10 },
                        new ZhaoMuItem() { type = QualityType.天品, count = 30 },
                        new ZhaoMuItem() { type = QualityType.宇品, count = 30 },
                        new ZhaoMuItem() { type = QualityType.宙品, count = 21 },
                        new ZhaoMuItem() { type = QualityType.洪品, count = 6 },
                    }
                },

                {
                    JingJieType.混元圣人,
                    new List<ZhaoMuItem>()
                    {
                        new ZhaoMuItem() { type = QualityType.黄品, count = 1 },
                        new ZhaoMuItem() { type = QualityType.玄品, count = 2 },
                        new ZhaoMuItem() { type = QualityType.地品, count = 9 },
                        new ZhaoMuItem() { type = QualityType.天品, count = 25 },
                        new ZhaoMuItem() { type = QualityType.宇品, count = 30 },
                        new ZhaoMuItem() { type = QualityType.宙品, count = 24 },
                        new ZhaoMuItem() { type = QualityType.洪品, count = 8 },
                        new ZhaoMuItem() { type = QualityType.荒品, count = 1 },
                    }
                },
                
                
                {
                    JingJieType.鸿蒙,
                    new List<ZhaoMuItem>()
                    {
                        new ZhaoMuItem() { type = QualityType.黄品, count = 1 },
                        new ZhaoMuItem() { type = QualityType.玄品, count = 2 },
                        new ZhaoMuItem() { type = QualityType.地品, count = 4 },
                        new ZhaoMuItem() { type = QualityType.天品, count = 15 },
                        new ZhaoMuItem() { type = QualityType.宇品, count = 30 },
                        new ZhaoMuItem() { type = QualityType.宙品, count = 35 },
                        new ZhaoMuItem() { type = QualityType.洪品, count = 10 },
                        new ZhaoMuItem() { type = QualityType.荒品, count = 3 },
                    }
                },
            };


        /// <summary>
        /// 按概率表抽品质：随机区间取实际总和（不再固定 0~100），跳过 0 概率档，
        /// 总和不足或档位越界时兜底到最后一个有效档位，避免取到不存在的品质而崩溃
        /// </summary>
        private static QualityType 按概率表取品质(List<float> 概率表)
        {
            float 总概率 = 0f;
            int 最后非零档 = -1;
            for (int i = 0; i < 概率表.Count; i++)
            {
                if (概率表[i] <= 0f) continue;
                总概率 += 概率表[i];
                最后非零档 = i;
            }
            // 整张表都是 0，只能给最低品质兜底
            if (最后非零档 < 0) return QualityType.黄品;
            // 品质档位上限为荒品（索引 7），多填的档位不再参与抽取
            int 上限档 = (int)QualityType.荒品 - 1;
            if (最后非零档 > 上限档) 最后非零档 = 上限档;

            float random = Random.Range(0f, 总概率);
            float 累计 = 0f;
            for (int i = 0; i <= 最后非零档; i++)
            {
                if (概率表[i] <= 0f) continue;
                累计 += 概率表[i];
                if (random < 累计) return (QualityType)(i + 1);
            }
            // 浮点累加误差导致 random 落在累计值之外，兜底到最后一档
            return (QualityType)(最后非零档 + 1);
        }

        public static PropType NormalZhaoMu()
        {
            var list = 道场Config.聚贤阁配置[PlayerData.S.建筑等级Dic[建筑Type.聚贤阁]].普通招募概率;
            QualityType qualityType = 按概率表取品质(list);
            List<HeroType> herolist=HeroConfig.QualityHeroDic[qualityType].ToList();
            HeroType randomHero = herolist[Random.Range(0, herolist.Count)];
            return HeroConfig.HeroToPropDic[randomHero];
        }
        
        
        public static PropType GaoJiZhaoMu()
        {
            var list = 道场Config.聚贤阁配置[PlayerData.S.建筑等级Dic[建筑Type.聚贤阁]].高级招募概率;
            QualityType qualityType = 按概率表取品质(list);
            List<HeroType> herolist=HeroConfig.QualityHeroDic[qualityType].ToList();
            HeroType randomHero = herolist[Random.Range(0, herolist.Count)];
            return HeroConfig.HeroToPropDic[randomHero];
        }
    }
}