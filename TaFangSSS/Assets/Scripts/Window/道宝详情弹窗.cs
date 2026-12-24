using System;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 道宝详情弹窗 : MonoBehaviour
{
    public Button maskButton;
    public Button exitButton;

    public Image 品质框;
    public Image image;
    public TextMeshProUGUI name;
    public TextMeshProUGUI level;
    public Image 品质标签;
    public TextMeshProUGUI 品质字;
    public TextMeshProUGUI info;

    public TextMeshProUGUI 当前效果;
    public TextMeshProUGUI 升级奖励;

    [NonSerialized] public 道宝Type 道宝Type;

    private void Awake()
    {
        exitButton.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });
        maskButton.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });
    }

    private void OnEnable()
    {
        Show();
    }

    public void Show()
    {
        QualityType quality = 道宝Config.道宝QualityToQuality[道宝Config.道宝品质Dic[道宝Type]];
        品质框.sprite = 道宝资源.品质框(quality);
        image.sprite = ResourcesConfig.Get道宝Sprite(道宝Type);
        name.text = 道宝Config.多语言道宝NameDic[道宝Type];
        name.colorGradientPreset = ResourcesConfig.Get品质TMP(quality);
        level.text = "Lv. " + PlayerData.S.道宝LevelDic[道宝Type];
        品质标签.sprite = 道宝资源.品质标签(quality);
        品质字.text = 多语言Config.Get多语言品质(quality);
        info.text = 道宝Config.多语言道宝InfoDic[道宝Type];

        float 单件 = 道宝Config.单件升级奖励Dic[(int)quality - 4];
        当前效果.text = 多语言Config.Get多语言(140) + " +" + 单件 * PlayerData.S.道宝LevelDic[道宝Type] + "%";
        升级奖励.text = 多语言Config.Get多语言(325) + 单件 + "%" + 多语言Config.Get多语言(140);
    }
}
