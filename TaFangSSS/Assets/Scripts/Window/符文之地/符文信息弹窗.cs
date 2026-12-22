using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 符文信息弹窗 : MonoBehaviour
{
    public Image bg;
    public Image icon;
    public TextMeshProUGUI name;
    public TextMeshProUGUI 品质;
    public TextMeshProUGUI 效果;
    public TextMeshProUGUI 数值;
    public TextMeshProUGUI 无暇;

    [NonSerialized] public 符文 符文;

    // 保证弹窗完整显示在父级（Canvas）范围内
    private void LateUpdate()
    {
        TipBoundsClamp.Clamp((RectTransform)transform);
    }

    public void SetItem()
    {
        无暇.gameObject.SetActive(符文.无暇);
        无暇.colorGradientPreset = ResourcesConfig.Get品质TMP(符文.quality);
        bg.sprite = ResourcesConfig.Get道具背景框SpriteByQuality(符文.quality);
        icon.sprite = ResourcesConfig.Get符文Sprite(符文.type, 符文.quality);
        name.text = 符文Config.多语言符文名Dic[符文.type];
        品质.text=多语言Config.Get多语言品质(符文.quality);
        品质.colorGradientPreset = ResourcesConfig.Get品质TMP(符文.quality);
        效果.text=符文Config.Get多语言符文效果(符文.type,符文.count);
        if (符文.type == 符文Type.击杀怪物获得神通能量)
        {
            数值.text = 符文.count.ToString("F2");
        }
        else
        {
            数值.text = 符文.count.ToString("F1")+"%";
        }
    }
}

