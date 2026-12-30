using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 灵兽信息弹窗 : MonoBehaviour
{
    public Image icon;
    public Image bg;
    public TextMeshProUGUI name;
    public TextMeshProUGUI desc;
    public TextMeshProUGUI 道龄;
    public TextMeshProUGUI 血脉;
    public RectTransform 资质组;
    public RectTransform 总加成组;
    public TextMeshProUGUI 最终伤害资质;
    public TextMeshProUGUI 元素伤害资质;
    public TextMeshProUGUI 暴击伤害资质;
    public TextMeshProUGUI 最终伤害总加成;
    public TextMeshProUGUI 元素伤害总加成;
    public TextMeshProUGUI 暴击伤害总加成;
    [NonSerialized] public 灵兽 灵兽;

    public void SetItem()
    {
        if (灵兽 == null) return;
        bg.sprite = ResourcesConfig.Get道具背景框SpriteByQuality(灵兽.QualityType);
        icon.sprite = ResourcesConfig.Get灵兽Sprite(灵兽.灵兽Type);
        name.text = 灵兽坊Config.多语言阶段Name[灵兽.阶段Type] + "·" + 灵兽坊Config.多语言灵兽名[灵兽.灵兽Type];
        name.colorGradientPreset = ResourcesConfig.Get品质TMP(灵兽.QualityType);
        desc.text = 灵兽坊Config.多语言灵兽介绍[灵兽.灵兽Type];
        道龄.text = PlayerData.S.格式化数字(灵兽.道龄) + "年";
        血脉.text = 灵兽坊Config.多语言血脉Name[灵兽.血脉Type];
        最终伤害资质.text = PlayerData.S.格式化数字(灵兽.最终伤害);
        元素伤害资质.text = PlayerData.S.格式化数字(灵兽.元素伤害);
        暴击伤害资质.text = PlayerData.S.格式化数字(灵兽.暴击伤害);
        最终伤害总加成.text =  PlayerData.S.格式化数字(灵兽坊Config.Get灵兽最终伤害总增幅(灵兽)) + "%";
        元素伤害总加成.text = PlayerData.S.格式化数字(灵兽坊Config.Get灵兽元素伤害总增幅(灵兽)) + "%";
        暴击伤害总加成.text = PlayerData.S.格式化数字(灵兽坊Config.Get灵兽暴击伤害总增幅(灵兽)) + "%";
        适配高度();
    }

    // 弹窗高度随介绍行数变化，资质与总加成两组跟随下移
    private void 适配高度()
    {
        float 顶部 = 排布文本(desc, 150f) + 8f;
        资质组.anchoredPosition = new Vector2(资质组.anchoredPosition.x, -顶部);
        顶部 += 资质组.sizeDelta.y + 8f;
        总加成组.anchoredPosition = new Vector2(总加成组.anchoredPosition.x, -顶部);
        顶部 += 总加成组.sizeDelta.y;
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
}
