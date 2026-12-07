using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 符文之地道具信息弹窗 : MonoBehaviour
{
    public Image bg;
    public Image icon;
    public TextMeshProUGUI name;
    public TextMeshProUGUI desc;
    public TextMeshProUGUI 品质;
    [NonSerialized]public PropType  propType;
    [NonSerialized]public QualityType  QualityType;

    private void FollowMouse()
    {
        Vector2 mousePos = Input.mousePosition;
        Vector2 targetPos = mousePos ;
        transform.position = targetPos;
    }

    private void Update()
    {
        FollowMouse();
    }

    public void SetItem()
    {
        if (propType == PropType.None)
        {
            bg.sprite = ResourcesConfig.Get道具背景框SpriteByQuality(QualityType);
            icon.sprite = ResourcesConfig.问号;
            name.text = 多语言Config.Get多语言品质(QualityType)+多语言Config.Get多语言(68);
            desc.text = 多语言Config.Get多语言(189)+多语言Config.Get多语言品质(QualityType)+多语言Config.Get多语言(68);
            品质.text = 多语言Config.Get多语言(90)+":" + 多语言Config.Get多语言品质(QualityType);
        }
        else
        {
            bg.sprite = ResourcesConfig.Get道具背景框Sprite(propType);
            icon.sprite=ResourcesConfig.GetPropSprite(propType);            
            icon.sprite = ResourcesConfig.问号;
            name.text = PropConfig.Get多语言PropName(propType);
            desc.text = PropConfig.Get多语言道具信息Info(PropConfig.PropTypeTo道具信息[propType]);
            var list=符文之地Config.符文之地掉落Dic[HeroWindowController.S.当前符文之地Type];
            foreach (var item in list)
            {
                if (item.PropType == propType)
                {
                    品质.text = 多语言Config.Get多语言(172) + item.minCount + "-" + item.maxCount;
                }
            }
        }
    }
}
