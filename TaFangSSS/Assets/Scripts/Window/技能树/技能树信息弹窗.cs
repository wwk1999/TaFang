using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;

public class 技能树信息弹窗 : MonoBehaviour
{
    public TextMeshProUGUI name;
    public TextMeshProUGUI 当前等级Text;
    public TextMeshProUGUI 最大等级Text;
    public TextMeshProUGUI info;
    [NonSerialized] public HeroType HeroType;
    [NonSerialized] public 技能Type 技能Type;
    [NonSerialized] public int 最大等级;
    [NonSerialized] public int 当前等级;

    public void SetItem()
    {
        name.text = 英雄技能树Config.多语言技能名Dic[技能Type];
        当前等级Text.text=当前等级.ToString();
        最大等级Text.text=最大等级.ToString();
        info.text = 英雄技能树Config.Get多语言技能info(HeroType, 技能Type);
        适配高度();
    }

    // 弹窗高度随技能说明文字行数变化
    private void 适配高度()
    {
        float 顶部 = 排布文本(info, 140f);
        ((RectTransform)transform).sizeDelta = new Vector2(弹窗宽, 顶部 + 底部留白);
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
    private const float 文本宽 = 413f;
    private const float 底部留白 = 17f;
}
