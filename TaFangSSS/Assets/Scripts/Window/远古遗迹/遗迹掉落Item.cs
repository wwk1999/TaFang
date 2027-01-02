using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 遗迹掉落Item : MonoBehaviour
{
    [NonSerialized]public PropType PropType=PropType.None;
    [NonSerialized]public 神物Type 神物Type;
    public Image bg;
    public Image image;
    public TextMeshProUGUI name;

    public void SetItem()
    {
        if (PropType==PropType.None)
        {
            image.sprite = ResourcesConfig.Get神物Icon(神物Type);
            bg.sprite = 关卡新图.方格底(QualityType.宇品);
            name.text = 神物Config.神物名Dic[神物Type];
        }
        else
        {
            image.sprite = ResourcesConfig.GetPropSprite(PropType);
            bg.sprite = 关卡新图.方格底(PropConfig.GetProp品质(PropType));
            name.text = PropConfig.Get多语言PropName(PropType);
        }
    }
}
