using System;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 城墙装备item : MonoBehaviour
{
    [NonSerialized] public QualityType 城墙装备QualityType;
    [NonSerialized] public 城墙道具Type 城墙道具Type;

    public Image bg;
    public GameObject content;
    public Image 品质框;
    public Image icon;
    public TextMeshProUGUI Name;
    public TextMeshProUGUI level;
    public Image 品质标签;
    public TextMeshProUGUI 品质字;
    public GameObject suo;
    public TextMeshProUGUI SuoText;

    public void SetItem()
    {
        int 解锁等级 = 城墙Config.城墙解锁等级Dic[城墙装备QualityType];
        if (PlayerData.S.城墙等级 < 解锁等级)
        {
            content.gameObject.SetActive(false);
            suo.gameObject.SetActive(true);
            // 空槽/未解锁也要显示本槽自己的品质框，否则八个槽看起来一模一样，分不清该放哪个品质
            品质框.sprite = 城墙资源.品质框(城墙装备QualityType);
            SuoText.text = "Lv." + 解锁等级 + 多语言Config.Get多语言(319);
        }
        else
        {
            suo.gameObject.SetActive(false);
            if (城墙道具Type == 城墙道具Type.None)
            {
                content.gameObject.SetActive(false);
                品质框.sprite = 城墙资源.品质框(城墙装备QualityType);
            }
            else
            {
                content.gameObject.SetActive(true);
                QualityType quality = 城墙Config.城墙道具QualityDic[城墙道具Type];
                品质框.sprite = 城墙资源.品质框(quality);
                icon.sprite = ResourcesConfig.Get城墙Sprite(城墙道具Type);
                Name.text = 城墙Config.多语言城墙道具名Dic[城墙道具Type];
                level.text = "Lv. " + PlayerData.S.城墙道具等级Dic[城墙道具Type];
                品质标签.sprite = 城墙资源.品质标签(quality);
                品质字.text = 多语言Config.Get多语言(城墙资源.品质Key(quality));
                品质字.colorGradientPreset = ResourcesConfig.Get品质TMP(quality);
            }
        }
    }
}
