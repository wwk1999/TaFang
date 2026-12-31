using System;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 宝物信息弹窗 : MonoBehaviour
{
    public Image bg;
    public Image 图片;
    public TextMeshProUGUI name;
    public TextMeshProUGUI 品质;
    public TextMeshProUGUI info;
    public TextMeshProUGUI 效果标签;
    public TextMeshProUGUI 效果;
    public TextMeshProUGUI 提示;

    [NonSerialized] public 宝物 宝物;

    public void SetItem()
    {
        if (宝物 == null || 宝物.宝物Type == 宝物Type.None)
        {
            gameObject.SetActive(false);
            return;
        }

        bg.sprite = ResourcesConfig.Get灵植背包格子(宝物.QualityType);
        图片.sprite = ResourcesConfig.Get宝物Sprite(宝物.宝物Type);
        name.text = 灵矿场Config.多语言宝物名[宝物.宝物Type];
        品质.text = 灵矿场Config.Get多语言品质显示名(宝物.QualityType);
        info.text = 灵矿场Config.多语言宝物描述[宝物.宝物Type];
        效果.text = 灵矿场Config.Get多语言宝物效果(宝物.宝物Type, 宝物.QualityType);
        提示.text = 多语言Config.Get多语言(938);
        适配高度();
    }

    // 弹窗高度随描述与效果文字行数变化
    private void 适配高度()
    {
        float 顶部 = 排布文本(info, 148f) + 10f;
        var 标签Rect = (RectTransform)效果标签.transform;
        标签Rect.anchoredPosition = new Vector2(标签Rect.anchoredPosition.x, -顶部);
        顶部 += 22f;
        顶部 = 排布文本(效果, 顶部);
        顶部 = 排布文本(提示, 顶部 + 提示间距);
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
    private const float 文本宽 = 296f;
    private const float 底部留白 = 17f;
    private const float 提示间距 = 6f;
}
