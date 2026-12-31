using System;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 矿工装备Grid : MonoBehaviour
{
    public Button bg;
    public Image icon;
    public Image 品质图框;
    public Image 名称条;
    public TextMeshProUGUI 阶数;
    public TextMeshProUGUI name;
    public GameObject 选中;
    public GameObject 锁;
    public GameObject 矿工名;
    public TextMeshProUGUI 矿工name;

    [NonSerialized] public 矿工装备 矿工装备;

    public void SetItem()
    {
        锁.SetActive(矿工装备.锁);
        bg.image.sprite = ResourcesConfig.Get灵植背包格子(矿工装备.QualityType);
        if (品质图框 != null) 品质图框.sprite = ResourcesConfig.Get灵矿场物品品质图框(矿工装备.QualityType);
        if (名称条 != null) 名称条.sprite = ResourcesConfig.Get灵矿场物品名称条(矿工装备.QualityType);
        icon.sprite = ResourcesConfig.Get矿工装备Sprite(矿工装备.矿工装备Type, 矿工装备.阶数);
        阶数.text = 多语言Config.Get多语言阶数(矿工装备.阶数);
        阶数.colorGradientPreset = ResourcesConfig.Get品质TMP(矿工装备.QualityType);
        name.text = 灵矿场Config.Get多语言装备名称(矿工装备.矿工装备Type, 矿工装备.阶数);
        name.colorGradientPreset = ResourcesConfig.Get品质TMP(矿工装备.QualityType);
        选中.SetActive(false);
        矿工名.SetActive(矿工装备.矿工!=null);
        if (矿工装备.矿工 != null)
        {
            矿工name.text = 矿工装备.矿工.name;
        }
    }

    private void Start()
    {
        ObserverModuleManager.S.RegisterEvent("矿工装备Grid点击", 矿工装备Grid点击);
        bg.onClick.AddListener(() => ObserverModuleManager.S.SendEvent("矿工装备Grid点击", this));
    }

    private void 矿工装备Grid点击(object[] obj)
    {
        矿工装备Grid item = obj[0] as 矿工装备Grid;
        选中.SetActive(item == this);
    }

    private void OnDestroy()
    {
        ObserverModuleManager.S.UnRegisterEvent("矿工装备Grid点击", 矿工装备Grid点击);
    }
}
