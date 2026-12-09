using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BagGrid : MonoBehaviour
{
    public Image image;
    public TextMeshProUGUI count;
    public TextMeshProUGUI name;
    public Image bg;
    [NonSerialized]public PropType propType;

    public void SetItem()
    {
        name.text=PropConfig.GetPropName(propType);
        image.sprite = ResourcesConfig.GetPropSprite(propType);
        bg.sprite = ResourcesConfig.Get道具背景框SpriteByQuality(PropConfig.GetProp品质(propType));
        count.text = PlayerData.S.格式化数字(PlayerData.S.PropListDic[propType]);
    }
}
