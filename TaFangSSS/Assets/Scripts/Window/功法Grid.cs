using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 功法Grid : MonoBehaviour
{
    public Image bg;
    public TextMeshProUGUI count;
    public Image icon;
    [NonSerialized] public 功法Type 功法Type;
    public TextMeshProUGUI name;

    // 右键分解由 功法GridImage（和 bg 的光标目标同物体）转发，见 功法GridImage.OnPointerClick

    public void SetItem()
    {
        name.text = 功法Config.功法名Dic[功法Type];
        bg.sprite = ResourcesConfig.Get道具背景框SpriteByQuality(功法Config.功法TypeQualityDic[功法Type]);
        count.text=PlayerData.S.功法数量Dic[功法Type].ToString();
        icon.sprite = ResourcesConfig.Get功法Sprite(功法Type);
    }
}
