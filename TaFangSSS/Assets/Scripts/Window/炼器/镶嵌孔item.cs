using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class 镶嵌孔item : MonoBehaviour
{
    [NonSerialized] public 仙石 仙石;
    [NonSerialized] public int index = 0;
    public Image bg;
    public Image icon;
    public TextMeshProUGUI name;
    public Sprite 空孔Sprite;
    public Sprite[] 品质框Sprite = new Sprite[8];
    
    public void SetItem()
    {
        if (仙石.type == 仙石Type.None)
        {
            bg.sprite = 空孔Sprite;
            icon.gameObject.SetActive(false);
            name.gameObject.SetActive(false);
        }
        else
        {
            bg.sprite = 品质框Sprite[(int)仙石.quality - 1];
            icon.gameObject.SetActive(true);
            name.gameObject.SetActive(true);
            icon.sprite=ResourcesConfig.Get仙石Sprite(仙石.type,仙石.阶数);
            name.text=仙石Config.Get多语言仙石Name(仙石.type);
        }
    }
}
