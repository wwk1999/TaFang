using System;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 道宝item : MonoBehaviour
{
    [NonSerialized] public 道宝Type 道宝Type;

    public Image 品质框;
    public Image icon;
    public GameObject 等级墨底;
    public TextMeshProUGUI level;
    public TextMeshProUGUI name;
    public GameObject 未解锁;
    public Button bg;

    private void Start()
    {
        bg.onClick.AddListener(() =>
        {
            ObserverModuleManager.S.SendEvent("显示道宝详情弹窗", 道宝Type);
        });
    }

    public void SetItem()
    {
        QualityType quality = 道宝Config.道宝QualityToQuality[道宝Config.道宝品质Dic[道宝Type]];
        品质框.sprite = 道宝资源.品质框(quality);
        icon.sprite = ResourcesConfig.Get道宝Sprite(道宝Type);
        name.text = 道宝Config.多语言道宝NameDic[道宝Type];
        name.colorGradientPreset = ResourcesConfig.Get品质TMP(quality);

        int 等级 = PlayerData.S.道宝LevelDic[道宝Type];
        bool 已解锁 = 等级 > 0;
        未解锁.SetActive(!已解锁);
        等级墨底.SetActive(已解锁);
        level.gameObject.SetActive(已解锁);
        level.text = "Lv." + 等级;
    }
}
