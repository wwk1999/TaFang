using System;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 宝箱信息弹窗 : MonoBehaviour
{
    public Image bg;
    public Image 图片;
    public TextMeshProUGUI name;
    public TextMeshProUGUI 品质;
    public TextMeshProUGUI info;
    public TextMeshProUGUI 提示;

    [NonSerialized] public 宝箱品质 宝箱品质;

    public void SetItem()
    {
        switch (宝箱品质)
        {
            case 宝箱品质.普通:
                bg.sprite = ResourcesConfig.Get灵植背包格子(QualityType.地品);
                break;
            case 宝箱品质.卓越:
                bg.sprite = ResourcesConfig.Get灵植背包格子(QualityType.洪品);
                break;
            case 宝箱品质.至尊:
                bg.sprite = ResourcesConfig.Get灵植背包格子(QualityType.荒品);
                break;
        }
        

        图片.sprite = ResourcesConfig.Get宝箱Sprite(宝箱品质);
        name.text = 灵矿场Config.Get多语言宝箱品质(宝箱品质) + 多语言Config.Get多语言(157);
        品质.text = 灵矿场Config.Get多语言宝箱品质(宝箱品质);
        info.text = 灵矿场Config.多语言宝箱介绍[宝箱品质];
        提示.text = 多语言Config.Get多语言(937);
        适配高度();
    }

    // 弹窗高度随介绍文字行数变化
    private void 适配高度()
    {
        float 顶部 = 排布文本(info, 148f) + 提示间距;
        顶部 = 排布文本(提示, 顶部);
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
