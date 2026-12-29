using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class 传道item : MonoBehaviour
{
    public Image bg;
    public Image 题饰;
    public Image 品阶图;
    public Image 环;
    public Image icon;
    public Image 边;
    public TextMeshProUGUI 功德count;
    public Button 传道Button;
    // 八品卡面切图，索引 0~7 对应 黄、玄、地、天、宇、宙、洪、荒
    public Sprite[] 卡底;
    public Sprite[] 卡饰;
    public Sprite[] 卡环;
    public Sprite[] 卡边;
    public Sprite[] 卡按钮;
    public Sprite[] 卡预选;
    public Sprite[] 卡按下;
    public Sprite 卡禁用;
    public Sprite[] 阶字;
    [NonSerialized]public QualityType qualityType;
    // 单次传道的次数上限：防止功德极大时一次传几亿次（循环卡死、功法数量int溢出）
    private const long 单次传道上限 = 10000;

    private void Start()
    {
        传道Button.onClick.AddListener(() =>
            {
                if (PlayerData.S.消耗传道次数)
                {
                    if (PlayerData.S.剩余传道次数 <= 0)
                    {
                        ObserverModuleManager.S.SendEvent("SendUIToast", "传道次数不足");
                        return;
                    }
                    if (PlayerData.S.PropListDic[PropType.功德] < 功法Config.Get传道消耗(qualityType))
                    {
                        ObserverModuleManager.S.SendEvent("SendUIToast", "功德不足");
                        return;
                    }
                    PlayerData.S.任务完成字典[任务Type.获取一本功法] = true;
                    ObserverModuleManager.S.SendEvent("刷新任务栏");


                    long 传道次数 = 1;
                    if (PlayerData.S.传道所有)
                    {
                        传道次数 = (long)Math.Min(PlayerData.S.剩余传道次数,
                            PlayerData.S.PropListDic[PropType.功德] / 功法Config.Get传道消耗(qualityType));
                    }

                    StartCoroutine(传道(传道次数));
                    ObserverModuleManager.S.SendEvent("刷新主页面");
                    ObserverModuleManager.S.SendEvent("刷新传道界面");
                }
                else
                {
                    if (PlayerData.S.PropListDic[PropType.功德] < 功法Config.Get传道消耗(qualityType)*3)
                    {
                        ObserverModuleManager.S.SendEvent("SendUIToast", "功德不足");
                        return;
                    }
                    long 传道次数 = 1;
                    if (PlayerData.S.传道所有)
                    {
                        // 功德后期是 10^17+ 的大数，除出来的次数远超 int 范围：
                        // (int) 强转溢出会得到 int.MinValue（负数）→ 功法不发、功德几乎不动，
                        // 这就是"勾了传道所有却不消耗功德"的原因。必须用 long 承接
                        传道次数 = (long)(PlayerData.S.PropListDic[PropType.功德] / (功法Config.Get传道消耗(qualityType)*3));
                        if (传道次数 > 单次传道上限)
                        {
                            传道次数 = 单次传道上限;
                            ObserverModuleManager.S.SendEvent("SendUIToast", "功德过多，本次最多传道" + 单次传道上限 + "次");
                        }
                    }
                    PlayerData.S.任务完成字典[任务Type.获取一本功法] = true;
                    ObserverModuleManager.S.SendEvent("刷新任务栏");


                    StartCoroutine(传道(传道次数));
                    ObserverModuleManager.S.SendEvent("刷新主页面");
                    ObserverModuleManager.S.SendEvent("刷新传道界面");
                }
            }
        );
    }

    IEnumerator 传道(long count)
    {
        Dictionary<功法Type, int> list = new Dictionary<功法Type, int>();
        for (int i = 0; i < count; i++)
        {
            功法Type type = 功法Config.传道(qualityType);
            if (list.ContainsKey(type))
            {
                list[type]++;
            }
            else
            {
                list[type] = 1;
            }
            PlayerData.S.功法数量Dic[type]++;

            if (Random.Range(0f, 100f) < 属性config.仙子总属性.加荒品功法概率)
            {
                功法Type 荒品 = 功法Config.传道(QualityType.荒品);
                if (荒品 != 功法Type.None)
                {
                    if (list.ContainsKey(荒品)) list[荒品]++;
                    else list[荒品] = 1;
                    PlayerData.S.功法数量Dic[荒品]++;
                }
            }
        }
        if (PlayerData.S.消耗传道次数)
        {
            PlayerData.S.剩余传道次数-=(int)count;   // 该分支 count ≤ 剩余传道次数，截断无损
            PlayerData.S.PropListDic[PropType.功德] -= 功法Config.Get传道消耗(qualityType)*count;
        }
        else
        {
            PlayerData.S.PropListDic[PropType.功德] -= 功法Config.Get传道消耗(qualityType)*3*count;
        }

        foreach (var item in list)
        {
            ZhiYeType zhiye = 功法Config.功法职业Dic[item.Key];
            ObserverModuleManager.S.SendEvent("SendUIToast",
                HeroConfig.Get职业Name(zhiye) + "·" + 功法Config.功法名Dic[item.Key], 功法Config.功法TypeQualityDic[item.Key], item.Value);
            yield return new WaitForSeconds(0.1f);
        }
    }
    public void SetItem()
    {
        // 黄品=1 … 荒品=8，统一换算成切图索引 0~7
        int 品序 = Mathf.Clamp((int)qualityType - 1, 0, 7);
        Color32 品质色 = qualityType switch
        {
            QualityType.黄品 => new Color32(107, 103, 92, 255),
            QualityType.玄品 => new Color32(85, 122, 61, 255),
            QualityType.地品 => new Color32(75, 113, 145, 255),
            QualityType.天品 => new Color32(128, 96, 143, 255),
            QualityType.宇品 => new Color32(177, 131, 50, 255),
            QualityType.宙品 => new Color32(166, 83, 126, 255),
            QualityType.洪品 => new Color32(169, 79, 61, 255),
            QualityType.荒品 => new Color32(62, 131, 125, 255),
            _ => new Color32(107, 103, 92, 255),
        };
        品阶图.color = 品质色;
        题饰.color = 品质色;
        边.color = 品质色;
        bg.sprite = 卡底[品序];
        题饰.sprite = 卡饰[品序];
        品阶图.sprite = 阶字[品序];
        环.sprite = 卡环[品序];
        边.sprite = 卡边[品序];
        icon.sprite = ResourcesConfig.Get传道icon(qualityType);
        传道Button.image.sprite = 卡按钮[品序];
        传道Button.spriteState = new SpriteState
        {
            highlightedSprite = 卡预选[品序],
            pressedSprite = 卡按下[品序],
            disabledSprite = 卡禁用,
        };
        if (PlayerData.S.消耗传道次数)
        {
            功德count.text=功法Config.Get传道消耗(qualityType).ToString(); 
        }
        else
        {
            功德count.text=(功法Config.Get传道消耗(qualityType)*3).ToString(); 
        }
    }
}
