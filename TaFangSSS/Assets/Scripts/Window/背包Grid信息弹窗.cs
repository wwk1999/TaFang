using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 背包Grid信息弹窗 : MonoBehaviour
{
    public Image bg;
    public Image icon;
    public TextMeshProUGUI name;
    public TextMeshProUGUI quality;
    public TextMeshProUGUI info;
    public TextMeshProUGUI 分解Tip;

    [NonSerialized] public PropType PropType;
    [NonSerialized] public QualityType QualityType;
    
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
        分解Tip.gameObject.SetActive(PropConfig.Prop是否为法器材料(PropType));
        bg.sprite=ResourcesConfig.Get道具背景框SpriteByQuality(QualityType);
        icon.sprite=ResourcesConfig.GetPropSprite(PropType);
        name.text = PropConfig.Get多语言PropName(PropType);
        quality.text=PropConfig.QualityNameDic[QualityType];
        quality.colorGradientPreset=ResourcesConfig.Get品质TMP(QualityType);
        info.text = PropConfig.Get道具信息Info(PropConfig.PropTypeTo道具信息[PropType]);
    }
}
