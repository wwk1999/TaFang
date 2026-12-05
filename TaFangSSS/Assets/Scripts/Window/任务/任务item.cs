using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class 任务item : MonoBehaviour,IPointerEnterHandler,IPointerExitHandler
{
    public Button bg;
    public TextMeshProUGUI name;
    public TextMeshProUGUI 类别;
    public TextMeshProUGUI desc;
    public GameObject 勾;
    public GameObject mask;
    [NonSerialized] public 任务Type 任务Type;
    public void SetItem()
    {
        任务类型 任务类型 = 任务Config.任务配置[任务Type].任务类型;
        string str = 任务类型 == 任务类型.主线任务 ? "["+任务Config.Get多语言类型名(任务类型.主线任务)+"]" : "["+任务Config.Get多语言类型名(任务类型.支线任务)+"]";
        类别.text= str;
        name.text = 任务Config.Get多语言任务名(任务Type);
        desc.text = 任务Config.Get多语言任务目标(任务Type);
        勾.SetActive(PlayerData.S.任务完成字典[任务Type]);
    }

    public void 切换语言(object[] obj)
    {
        SetItem();
    }

    private void OnDestroy()
    {
        ObserverModuleManager.S.UnRegisterEvent("切换语言",切换语言);
    }

    private void Start()
    {
        ObserverModuleManager.S.RegisterEvent("切换语言",切换语言);
        bg.onClick.AddListener(() =>
        {
            HeroWindowController.S.当前显示任务Type = 任务Type;
            WindowController.S.打开窗口(WindowController.S.任务Window);
        });
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        mask.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        mask.SetActive(false);
    }
}
