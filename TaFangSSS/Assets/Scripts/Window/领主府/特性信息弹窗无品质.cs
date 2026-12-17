using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class 特性信息弹窗无品质 : MonoBehaviour
{
    public TextMeshProUGUI text;
    [NonSerialized]public 供奉特性Type  供奉特性Type;

    public void SetItem()
    {
        text.text = 道场Config.多语言无品质供奉特性Info[供奉特性Type];
    }
}
