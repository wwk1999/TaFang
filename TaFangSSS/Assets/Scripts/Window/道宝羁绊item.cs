using System;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>道宝界面右侧「已激活羁绊」卡片。</summary>
public class 道宝羁绊item : MonoBehaviour
{
    [NonSerialized] public 羁绊Type 羁绊Type;

    public Image icon;
    public TextMeshProUGUI name;
    public TextMeshProUGUI level;
    public TextMeshProUGUI 效果;
    public Button bg;

    private void Start()
    {
        bg.onClick.AddListener(() =>
        {
            ObserverModuleManager.S.SendEvent("显示道宝羁绊弹窗", 羁绊Type);
        });
    }

    public void SetItem()
    {
        icon.sprite = ResourcesConfig.Get羁绊Sprite(羁绊Type);
        name.text = 道宝Config.Get多语言羁绊名(羁绊Type);
        name.colorGradientPreset = ResourcesConfig.Get品质TMP(道宝Config.道宝QualityToQuality[道宝Config.羁绊配置[羁绊Type].品质]);
        level.text = "Lv." + 道宝Config.Get羁绊Level(羁绊Type);
        效果.text = 道宝Config.Get多语言羁绊效果描述(羁绊Type);
    }
}
