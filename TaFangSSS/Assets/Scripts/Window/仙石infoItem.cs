using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 仙石infoItem : MonoBehaviour
{
    [NonSerialized] public 仙石Type 仙石Type;
    [NonSerialized] public QualityType QualityType;
    [NonSerialized] public int 阶数 = 1;
    public Image bg;
    public Image icon;
    public TextMeshProUGUI name;
    public TextMeshProUGUI desc;
    public TextMeshProUGUI 职业;
    public void SetItem()
    {
        bg.sprite = ResourcesConfig.Get道具背景框SpriteByQuality(QualityType);
        icon.sprite = ResourcesConfig.Get仙石Sprite(仙石Type, 阶数);
        name.text = 仙石Config.Get多语言仙石Name(仙石Type, 阶数);
        name.colorGradientPreset = ResourcesConfig.Get品质TMP(QualityType);
        desc.text=仙石Config.仙石多语言DescDic[仙石Type];
        职业.text=多语言Config.Get多语言品质(QualityType);
    }
}
