using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 坊市仙石信息弹窗 : MonoBehaviour
{
    [NonSerialized] public 仙石Type 仙石Type;
    [NonSerialized] public QualityType 仙石QualityType;
    [NonSerialized] public int 阶数 = 1;
    public Image bg;
    public Image icon;
    public TextMeshProUGUI name;
    public TextMeshProUGUI 品质;
    public TextMeshProUGUI desc;

    public void SetItem()
    {
        bg.sprite = ResourcesConfig.Get道具背景框SpriteByQuality(仙石QualityType);
        icon.sprite = ResourcesConfig.Get仙石Sprite(仙石Type, 阶数);
        name.text = 仙石Config.Get多语言仙石Name(仙石Type);
        name.colorGradientPreset = ResourcesConfig.Get品质TMP(仙石QualityType);
        品质.text = 多语言Config.Get多语言品质(仙石QualityType);
        desc.text = 仙石Config.仙石多语言DescDic[仙石Type];
        适配高度();
    }

    // 弹窗高度随描述文字行数变化
    private void 适配高度()
    {
        desc.ForceMeshUpdate();
        float 高 = Mathf.Max(42f, Mathf.Ceil(desc.preferredHeight) + 2f);
        ((RectTransform)desc.transform).sizeDelta = new Vector2(296f, 高);
        ((RectTransform)transform).sizeDelta = new Vector2(461f, 148f + 高 + 17f);
    }

    // 保证弹窗完整显示在父级（Canvas）范围内，避免贴边超出界面
    private void LateUpdate()
    {
        TipBoundsClamp.Clamp((RectTransform)transform);
    }
}
