using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 赌坊道具信息弹窗 : MonoBehaviour
{
    public Image bg;
    public Image icon;
    public TextMeshProUGUI name;
    public TextMeshProUGUI 效果;
    public TextMeshProUGUI count;
    public RectTransform 价格行;
    [NonSerialized] public 赌坊道具Type Type;

    public void SetItem()
    {
        bg.sprite=ResourcesConfig.Get灵植背包格子(赌坊Config.道具配置[Type].QualityType);
        icon.sprite = ResourcesConfig.Get赌坊道具Sprite(赌坊Config.道具图标索引[Type]);
        name.text = 赌坊Config.Get多语言道具名(Type);
        count.text = PlayerData.S.格式化数字(赌坊Config.道具配置[Type].价格);
        效果.text=赌坊Config.Get多语言道具效果(Type);
        适配高度();
    }

    // 弹窗高度随效果文字行数变化
    private void 适配高度()
    {
        float 顶部 = 排布文本(效果, 120f) + 8f;
        价格行.anchoredPosition = new Vector2(价格行.anchoredPosition.x, -顶部);
        顶部 += 价格行.sizeDelta.y;
        ((RectTransform)transform).sizeDelta = new Vector2(弹窗宽, 顶部 + 底部留白);
    }

    // 按实际行数排布多行文字，返回其底部偏移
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
    private const float 文本宽 = 296f;
    private const float 底部留白 = 17f;
}
