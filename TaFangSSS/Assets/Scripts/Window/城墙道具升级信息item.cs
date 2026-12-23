using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 城墙道具升级信息item : MonoBehaviour
{
    static readonly Color 已达成色 = new Color32(44, 57, 50, 255);
    static readonly Color 未达成色 = new Color32(139, 136, 124, 255);

    public TextMeshProUGUI level;
    public TextMeshProUGUI info;
    public Image 对勾;
    [NonSerialized] public 城墙道具Type 城墙道具Type;
    [NonSerialized] public int 解锁level;

    public void SetItem()
    {
        int 等级 = PlayerData.S.城墙道具等级Dic[城墙道具Type];
        bool 解锁 = 等级 >= 解锁level;
        level.text = "Lv." + 解锁level;
        switch (解锁level)
        {
            case 3:
                info.text = 城墙Config.多语言城墙道具属性升级Info[城墙Config.城墙道具属性Dic[城墙道具Type]][0];
                break;
            case 6:
                info.text = 城墙Config.多语言城墙道具属性升级Info[城墙Config.城墙道具属性Dic[城墙道具Type]][1];
                break;
            case 10:
                info.text = 城墙Config.多语言城墙道具属性升级Info[城墙Config.城墙道具属性Dic[城墙道具Type]][2];
                break;
            case 15:
                info.text = 城墙Config.多语言城墙道具属性升级Info[城墙Config.城墙道具属性Dic[城墙道具Type]][3];
                break;
            case 25:
                info.text = 城墙Config.多语言城墙道具属性升级Info[城墙Config.城墙道具属性Dic[城墙道具Type]][4];
                break;
        }

        level.color = 解锁 ? 已达成色 : 未达成色;
        info.color = 解锁 ? 已达成色 : 未达成色;
        对勾.gameObject.SetActive(解锁);
    }
}
