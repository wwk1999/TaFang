using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;

public class 矿工词条信息弹窗 : MonoBehaviour
{
    public TextMeshProUGUI text;
    [NonSerialized] public 矿工词条类型 矿工词条类型;
    [NonSerialized]public QualityType Quality;

    public void SetItem()
    {
        text.text = 灵矿场Config.Get矿工词条效果(矿工词条类型, Quality);
    }
}
