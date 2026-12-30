using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 符文融合信息弹窗 : MonoBehaviour
{
    public Image bg;
    public Image icon;
    public TextMeshProUGUI name;
    public TextMeshProUGUI 品质;
    public TextMeshProUGUI 效果1;
    public TextMeshProUGUI 数值1;
    public TextMeshProUGUI 无暇1;
    
    public TextMeshProUGUI 效果2;
    public TextMeshProUGUI 数值2;
    public TextMeshProUGUI 无暇2;

    [NonSerialized] public 符文 符文;

    public void SetItem()
    {
        无暇1.gameObject.SetActive(符文.无暇);
        无暇1.colorGradientPreset = ResourcesConfig.Get品质TMP(符文.quality);
        bg.sprite = ResourcesConfig.Get道具背景框SpriteByQuality(符文.quality);
        icon.sprite = ResourcesConfig.Get符文Sprite(符文.type, 符文.quality);
        name.text = 符文Config.多语言符文名Dic[符文.type];
        品质.text=多语言Config.Get多语言品质(符文.quality);
        品质.colorGradientPreset = ResourcesConfig.Get品质TMP(符文.quality);
        效果1.text=符文Config.Get多语言符文描述(符文.type);
        if (符文.type == 符文Type.击杀怪物获得神通能量)
        {
            数值1.text = 符文.count.ToString("F2");
        }
        else
        {
            数值1.text = 符文.count.ToString("F1")+"%";
        }
        
        无暇2.gameObject.SetActive(符文.融合无暇);
        无暇2.colorGradientPreset = ResourcesConfig.Get品质TMP(符文.quality);
        效果2.text=符文Config.Get多语言符文描述(符文.融合type);
        if (符文.type == 符文Type.击杀怪物获得神通能量)
        {
            数值2.text = 符文.融合count.ToString("F2");
        }
        else
        {
            数值2.text = 符文.融合count.ToString("F1")+"%";
        }
        适配高度();
    }

    // 弹窗高度随两段符文描述的行数变化
    private void 适配高度()
    {
        float 顶部 = 排布文本(效果1, 148f) + 2f;
        摆行(数值1, 顶部);
        摆行(无暇1, 顶部);
        顶部 += 22f + 10f;

        顶部 = 排布文本(效果2, 顶部) + 2f;
        摆行(数值2, 顶部);
        摆行(无暇2, 顶部);
        顶部 += 22f;

        ((RectTransform)transform).sizeDelta = new Vector2(弹窗宽, 顶部 + 底部留白);
    }

    // 数值与无暇标记同一行，只改变纵向位置
    private void 摆行(TextMeshProUGUI 文本, float 顶部)
    {
        var rect = (RectTransform)文本.transform;
        rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, -顶部);
    }

    // 按实际行数排布多行文字，返回其底部偏移
    private float 排布文本(TextMeshProUGUI 文本, float 顶部)
    {
        文本.ForceMeshUpdate();
        float 高 = Mathf.Max(20f, Mathf.Ceil(文本.preferredHeight) + 2f);
        var rect = (RectTransform)文本.transform;
        rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, -顶部);
        rect.sizeDelta = new Vector2(文本宽, 高);
        return 顶部 + 高;
    }

    // 保证弹窗完整显示在父级（Canvas）范围内，避免贴边超出界面
    private void LateUpdate()
    {
        TipBoundsClamp.Clamp((RectTransform)transform);
    }

    private const float 弹窗宽 = 461f;
    private const float 文本宽 = 296f;
    private const float 底部留白 = 17f;
}
