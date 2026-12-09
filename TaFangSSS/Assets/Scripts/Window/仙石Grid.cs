using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 仙石Grid : MonoBehaviour
{
    [NonSerialized] public 仙石 仙石;
    public Image bg;
    public Image icon;
    public Image 艺术字;
    public TextMeshProUGUI name;

    public void SetItem()
    {
        bg.sprite = ResourcesConfig.Get道具背景框SpriteByQuality(仙石.quality);
        icon.sprite = ResourcesConfig.Get仙石Sprite(仙石.type,仙石.阶数);
        艺术字.sprite = ResourcesConfig.Get艺术字(仙石.quality);
        name.text = $"<color=green>{PlayerData.S.Get阶数string(仙石.阶数)}·</color>"+仙石Config.Get仙石Name(仙石.type, 仙石.阶数);
    }
}
