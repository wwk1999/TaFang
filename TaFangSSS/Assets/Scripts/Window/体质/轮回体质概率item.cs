using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;

public class 轮回体质概率item : MonoBehaviour
{
    public TextMeshProUGUI text;
    [NonSerialized] public QualityType QualityType;
    [NonSerialized] public int count;


    public void SetItem()
    {
        switch (QualityType)
        {
            case QualityType.黄品:
                text.text = "凡体：" + count + "%";
                break;
            case QualityType.地品:
                text.text = "灵体：" + count + "%";
                break;
            case QualityType.宇品:
                text.text = "仙体：" + count + "%";
                break;
            case QualityType.洪品:
                text.text = "圣体：" + count + "%";
                break;
            case QualityType.荒品:
                text.text = "道体：" + count + "%";
                break;
        }
    }
}
