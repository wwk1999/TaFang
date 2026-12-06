using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 体质属性item : MonoBehaviour
{
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI countText;
    [NonSerialized] public string name;
    [NonSerialized] public float count;
    public void SetItem()
    {
        nameText.text = 体质Config.Get多语言体质属性名(name);
        countText.text = count+"%";
    }
}
