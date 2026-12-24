using System;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>羁绊弹窗右侧「羁绊成员」的一张道宝卡，纯展示。</summary>
public class 道宝羁绊成员卡 : MonoBehaviour
{
    [NonSerialized] public 道宝Type 道宝Type;

    public Image 品质框;
    public Image icon;
    public TextMeshProUGUI name;
    public TextMeshProUGUI level;
    public GameObject 最低等级组;
    public GameObject 连接菱形;

    public void SetItem(int 羁绊最低等级)
    {
        int 等级 = PlayerData.S.道宝LevelDic[道宝Type];
        QualityType 品质 = 道宝Config.道宝QualityToQuality[道宝Config.道宝品质Dic[道宝Type]];

        品质框.sprite = 道宝资源.品质框(品质);
        icon.sprite = ResourcesConfig.Get道宝Sprite(道宝Type);
        icon.color = icon.sprite != null ? Color.white : new Color(1, 1, 1, 0);
        name.text = 道宝Config.多语言道宝NameDic[道宝Type];
        name.colorGradientPreset = ResourcesConfig.Get品质TMP(品质);
        level.text = "Lv." + 等级;

        // 等级等于羁绊等级的成员就是决定羁绊等级的那几个，挂「最低等级」标签
        最低等级组.SetActive(等级 == 羁绊最低等级);
    }
}
