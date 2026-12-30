using System;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class 矿工装备背包item : MonoBehaviour
{
    public Button bg;
    public Image icon;
    public Image 品质图框;
    public Image 名称条;
    public TextMeshProUGUI 阶数;
    public GameObject 选中;
    public TextMeshProUGUI name;
    [NonSerialized] public 矿工装备 矿工装备;
    public GameObject 矿工;
    public TextMeshProUGUI 矿工名;

    public void SetItem()
    {
        if (矿工装备.矿工 == null)
        {
            矿工.gameObject.SetActive(false);
        }
        else
        {
            矿工.gameObject.SetActive(true);
            矿工名.text = 矿工装备.矿工.name;
        }
        name.text = 灵矿场Config.Get多语言装备名称(矿工装备.矿工装备Type, 矿工装备.阶数);
        bg.image.sprite = ResourcesConfig.Get灵矿场物品底框(矿工装备.QualityType);
        if (品质图框 != null) 品质图框.sprite = ResourcesConfig.Get灵矿场物品品质图框(矿工装备.QualityType);
        if (名称条 != null) 名称条.sprite = ResourcesConfig.Get灵矿场物品名称条(矿工装备.QualityType);
        icon.sprite = ResourcesConfig.Get矿工装备Sprite(矿工装备.矿工装备Type, 矿工装备.阶数);
        阶数.text = 多语言Config.Get多语言阶数(矿工装备.阶数);
        阶数.colorGradientPreset = ResourcesConfig.Get品质TMP(矿工装备.QualityType);
        选中.SetActive(false);
    }

    private void Start()
    {
        ObserverModuleManager.S.RegisterEvent("矿工装备背包Item点击", 矿工装备背包Item点击);
        bg.onClick.AddListener(() =>
        {
            // Shift+左键分解，普通左键佩戴
            if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
            {
                ObserverModuleManager.S.SendEvent("分解矿工装备", 矿工装备);
                return;
            }

            ObserverModuleManager.S.SendEvent("佩戴矿工装备", 矿工装备);
            ObserverModuleManager.S.SendEvent("矿工装备背包Item点击", 矿工装备);
        });
    }
    

    public void 矿工装备背包Item点击(object[] obj)
    {
        矿工装备 item = obj[0] as 矿工装备;
        选中.SetActive(item == 矿工装备);
    }

    private void OnDestroy()
    {
        ObserverModuleManager.S.UnRegisterEvent("矿工装备背包Item点击", 矿工装备背包Item点击);
    }
}
