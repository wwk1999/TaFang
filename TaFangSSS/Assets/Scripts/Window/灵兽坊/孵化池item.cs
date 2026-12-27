using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 孵化池item : MonoBehaviour
{
    public Button button;
    public GameObject 孵化中OBj;
    public TextMeshProUGUI 池名称;
    public TextMeshProUGUI 状态;
    private static readonly string[] 池序号 = { "零", "一", "二", "三", "四", "五", "六", "七", "八", "九" };
    public TextMeshProUGUI 父血脉;
    public TextMeshProUGUI 父名字;
    public GameObject 父Content;

    public TextMeshProUGUI 母血脉;
    public TextMeshProUGUI 母名字;
    public GameObject 母Content;


    public Image 进度条;
    public TextMeshProUGUI count;
    [NonSerialized] public 孵化池 孵化池;

    public void 孵化池点击(object[] obj)
    {
        SetItem();
    }

    public void 灵兽孵化(object[] obj)
    {
        SetItem();
    }

    private void OnDestroy()
    {
        ObserverModuleManager.S.UnRegisterEvent("灵兽孵化",灵兽孵化);
        ObserverModuleManager.S.UnRegisterEvent("孵化池点击",孵化池点击);
    }

    private void Start()
    {
        ObserverModuleManager.S.RegisterEvent("灵兽孵化",灵兽孵化);
        ObserverModuleManager.S.RegisterEvent("孵化池点击",孵化池点击);
        button.onClick.AddListener(() =>
            {
                if (!孵化池.孵化中)
                {
                    孵化池.父 = null;
                    孵化池.母 = null;
                }
                HeroWindowController.S.当前选择孵化池 = 孵化池;
                ObserverModuleManager.S.SendEvent("孵化池点击",孵化池);
            }
        );
    }

    public void SetItem()
    {
        bool 选中 = HeroWindowController.S.当前选择孵化池 != null && HeroWindowController.S.当前选择孵化池.index == 孵化池.index;
        string 背景 = !选中 ? "孵化池行_常态_427x188" : 孵化池.孵化中 ? "孵化池行_选中_427x188" : "孵化池行_选中空闲_427x188";
        button.image.sprite = Resources.Load<Sprite>("Sprite/灵兽坊新/" + 背景);
        池名称.text = "孵化池 " + (孵化池.index > 0 && 孵化池.index < 池序号.Length ? 池序号[孵化池.index] : 孵化池.index.ToString());
        孵化中OBj.SetActive(true);
        状态.text = 孵化池.孵化中 ? "孵化中" : "空闲";
        if (孵化池.需要道年 == 0)
        {
            进度条.fillAmount = 0;
            count.text = "0%";
        }
        else
        {
            进度条.fillAmount = 孵化池.当前道年 / 孵化池.需要道年;
            count.text = (孵化池.当前道年 / 孵化池.需要道年 * 100f).ToString("F1") + "%";
        }

        父Content.SetActive(true);
        父名字.text = 孵化池.父 == null ? "—" : 灵兽坊Config.多语言灵兽名[孵化池.父.灵兽Type];
        if (孵化池.父 != null) 父血脉.text = 灵兽坊Config.多语言血脉Name[孵化池.父.血脉Type];

        母Content.SetActive(true);
        母名字.text = 孵化池.母 == null ? "—" : 灵兽坊Config.多语言灵兽名[孵化池.母.灵兽Type];
        if (孵化池.母 != null) 母血脉.text = 灵兽坊Config.多语言血脉Name[孵化池.母.血脉Type];
    }
}
