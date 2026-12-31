using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using UnityEngine;
using UnityEngine.UI;

public class 洞天掉落Item : MonoBehaviour
{
    [NonSerialized]public PropType PropType=PropType.None;
    [NonSerialized]public QualityType QualityType;
    public Image bg;
    public Image image;

    public void SetItem()
    {
        if (PropType==PropType.None)
        {
            image.sprite = ResourcesConfig.Get突破灵物(PlayerData.S.当前轮回境界, QualityType);
            bg.sprite = 关卡新图.方格底(QualityType);
        }
        else
        {
            image.sprite = ResourcesConfig.GetPropSprite(PropType);
            bg.sprite = 关卡新图.方格底(PropConfig.GetProp品质(PropType));
        }
    }
}
