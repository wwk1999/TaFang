using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 符文之地掉落Item : MonoBehaviour
{
    [NonSerialized]public PropType PropType;
    [NonSerialized]public QualityType QualityType;
    public Image bg;
    public Image image;
    public TextMeshProUGUI name;

    public void SetItem()
    {
        if (PropType == PropType.None)
        {
            bg.sprite = 关卡新图.方格底(QualityType);
            name.text = QualityType.ToString();
        }
        else
        {
            bg.sprite = 关卡新图.方格底(PropConfig.GetProp品质(PropType));
            image.sprite = ResourcesConfig.GetPropSprite(PropType);
            name.text = PropConfig.Get多语言PropName(PropType);
        }
    }
}
