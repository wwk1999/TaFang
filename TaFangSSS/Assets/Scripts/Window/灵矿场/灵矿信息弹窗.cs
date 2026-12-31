using System;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 灵矿信息弹窗 : MonoBehaviour
{
    public Image bg;
    public Image 图片;
    public TextMeshProUGUI name;
    public TextMeshProUGUI 品质;
    public TextMeshProUGUI info;
    public TextMeshProUGUI 灵石;
    public TextMeshProUGUI 提示;

    [NonSerialized] public int 阶数;
    [NonSerialized] public QualityType 品质Type;

    public void SetItem()
    {
        bg.sprite = ResourcesConfig.Get灵植背包格子(品质Type);
        var 灵矿配置 = 灵矿场Config.灵矿配置表[Mathf.Clamp(阶数, 1, 10)];
        图片.sprite = ResourcesConfig.Get灵矿Sprite(阶数, 品质Type);
        name.text = 灵矿场Config.Get多语言灵矿名称(阶数);
        switch (品质Type)
        {
            case QualityType.黄品:
                品质.text = 多语言Config.Get多语言(174);
                break;
            case QualityType.地品:
                品质.text = 多语言Config.Get多语言(175);
                break;
            case QualityType.宇品:
                品质.text = 多语言Config.Get多语言(176);
                break;
            case QualityType.洪品:
                品质.text = 多语言Config.Get多语言(177);
                break;
            case QualityType.荒品:
                品质.text = 多语言Config.Get多语言(178);
                break;
        }
        info.text = 灵矿场Config.Get多语言灵矿介绍(阶数);
        灵石.text = 多语言Config.Get多语言(179)+PlayerData.S.格式化数字(灵矿场Config.Get灵矿价格(阶数, 品质Type));
        提示.text = 多语言Config.Get多语言(938);
        适配高度();
    }

    // 弹窗高度随介绍文字行数变化
    private void 适配高度()
    {
        float 顶部 = 排布文本(info, 148f) + 10f;
        var 灵石Rect = (RectTransform)灵石.transform;
        灵石Rect.anchoredPosition = new Vector2(灵石Rect.anchoredPosition.x, -顶部);
        顶部 += 24f;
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
