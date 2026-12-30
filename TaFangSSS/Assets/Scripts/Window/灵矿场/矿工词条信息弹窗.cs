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
        适配高度();
    }

    // 弹窗高度随词条文字行数变化
    private void 适配高度()
    {
        float 顶部 = 排布文本(text, 70f);
        ((RectTransform)transform).sizeDelta = new Vector2(弹窗宽, 顶部 + 底部留白);
    }

    // 按实际行数排布正文，返回其底部偏移
    private float 排布文本(TextMeshProUGUI 文本, float 顶部)
    {
        文本.ForceMeshUpdate();
        float 高 = Mathf.Max(22f, Mathf.Ceil(文本.preferredHeight) + 2f);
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
