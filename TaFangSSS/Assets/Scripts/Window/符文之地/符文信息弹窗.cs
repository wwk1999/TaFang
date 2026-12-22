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
        // 数值直接以绿色嵌在描述句子里，不再单独显示在右下角
        效果.text = 符文Config.Get多语言符文效果(符文.type, 符文.count);
        数值.gameObject.SetActive(false);
        Set高度();
    }

    // 描述行数随文案变化，窗口高度跟着自适应（120 为描述顶部偏移，30 为底部留给角花）
    private void Set高度()
    {
        float 文本高 = Mathf.Max(效果.GetPreferredValues(效果.text, 296f, 0f).y, 20f);
        var 效果rt = (RectTransform)效果.transform;
        效果rt.sizeDelta = new Vector2(效果rt.sizeDelta.x, 文本高);
        ((RectTransform)transform).sizeDelta = new Vector2(461f, Mathf.Clamp(120f + 文本高 + 30f, 205f, 340f));
    }
}

