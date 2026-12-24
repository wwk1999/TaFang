using System;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 城墙法宝item : MonoBehaviour
{
    [NonSerialized] public 城墙道具Type type;
    /// <summary>是否已解锁：未解锁的单击、长按都不响应。</summary>
    [NonSerialized] public bool 已解锁;

    public Image 品质框;
    public Button img;
    public Image icon;
    public GameObject 等级底;
    public TextMeshProUGUI level;
    public TextMeshProUGUI name;
    public GameObject 未解锁;
    public GameObject 已装配;

    private void Start()
    {
        img.onClick.AddListener(() =>
        {
            if (!已解锁) return;
            ObserverModuleManager.S.SendEvent("显示城墙法宝详情弹窗", type);
        });
    }

    public void SetItem()
    {
        QualityType quality = 城墙Config.城墙道具QualityDic[type];
        品质框.sprite = 城墙资源.品质框(quality);
        icon.sprite = ResourcesConfig.Get城墙Sprite(type);
        name.text = 城墙Config.多语言城墙道具名Dic[type];

        int 等级 = PlayerData.S.城墙道具等级Dic[type];
        已解锁 = 等级 > 0;
        未解锁.SetActive(!已解锁);
        等级底.SetActive(已解锁);
        if (已解锁)
        {
            level.text = "Lv. " + 等级;
        }

        bool 已装备 = false;
        foreach (var kv in PlayerData.S.当前装备城墙道具Dic)
        {
            if (kv.Value == type)
            {
                已装备 = true;
                break;
            }
        }
        已装配.SetActive(已解锁 && 已装备);
    }
}
