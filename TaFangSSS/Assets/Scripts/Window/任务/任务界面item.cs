using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 任务界面item : MonoBehaviour
{
    public GameObject 已完成;
    public GameObject 箭头;
    public TextMeshProUGUI name;
    public TextMeshProUGUI desc;
    public TextMeshProUGUI 标签字;
    public TextMeshProUGUI 已完成字;
    public Image 标签底;
    public GameObject 选中底;
    public GameObject 常态底;
    public Sprite 主线标签;
    public Sprite 支线标签;
    public Button bg;
    [NonSerialized] public 任务Type 任务Type;

    public void 任务界面item点击(object[] obj)
    {
        SetItem();
    }

    private void OnDestroy()
    {
        ObserverModuleManager.S.UnRegisterEvent("任务界面item点击",任务界面item点击);
    }

    private void Start()
    {
        ObserverModuleManager.S.RegisterEvent("任务界面item点击",任务界面item点击);
        bg.onClick.AddListener(() =>
        {
            HeroWindowController.S.当前显示任务Type = 任务Type;
            ObserverModuleManager.S.SendEvent("任务界面item点击");
        });
    }

    public void SetItem()
    {
        bool 已完成状态 = PlayerData.S.任务完成字典[任务Type];
        已完成.SetActive(已完成状态);
        箭头.SetActive(!已完成状态);
        任务类型 任务类型 = 任务Config.任务配置[任务Type].任务类型;
        bool 主线 = 任务类型 == 任务类型.主线任务;
        标签底.sprite = 主线 ? 主线标签 : 支线标签;
        标签字.text = 任务Config.Get多语言类型名(主线 ? 任务类型.主线任务 : 任务类型.支线任务);
        标签字.color = 主线 ? new Color32(244, 237, 216, 255) : new Color32(176, 64, 47, 255);
        name.text = 任务Config.Get多语言任务名(任务Type);
        desc.text = 任务Config.Get多语言任务目标(任务Type);
        bool 选中 = 任务Type == HeroWindowController.S.当前显示任务Type;
        选中底.SetActive(选中);
        常态底.SetActive(!选中);
        name.color = 选中 ? new Color32(25, 47, 44, 255) : new Color32(244, 237, 216, 255);
        desc.color = 选中 ? new Color32(49, 66, 60, 255) : new Color32(217, 208, 184, 255);
        if (已完成字 != null)
        {
            已完成字.text = 多语言Config.Get多语言(751);
            已完成字.color = 选中 ? new Color32(107, 122, 114, 255) : new Color32(207, 199, 176, 255);
        }
    }
}
