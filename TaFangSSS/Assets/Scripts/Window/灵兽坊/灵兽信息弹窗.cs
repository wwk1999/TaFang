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
    }
}
