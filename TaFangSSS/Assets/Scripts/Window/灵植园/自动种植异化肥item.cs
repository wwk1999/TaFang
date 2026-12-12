using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 自动种植异化肥item : MonoBehaviour
{
    [NonSerialized]public QualityType QualityType;
    public TextMeshProUGUI name;
    public Button btn;

    public void SetItem()
    {
        btn.image.sprite = (PlayerData.S.自动种植异化肥品质 == QualityType && QualityType != QualityType.None)
            ? ResourcesConfig.灵矿场勾选框亮
            : ResourcesConfig.灵矿场勾选框暗;
        name.text = PropConfig.多语言QualityNameDic[QualityType];
    }

    public void 自动种植灵植点击(object[] obj)
    {
        SetItem();
    }

    private void OnDestroy()
    {
        ObserverModuleManager.S.UnRegisterEvent("自动种植异化肥",自动种植灵植点击);
    }

    private void Start()
    {
        ObserverModuleManager.S.RegisterEvent("自动种植异化肥",自动种植灵植点击);
        btn.onClick.AddListener(() =>
        {
            if (QualityType == PlayerData.S.自动种植异化肥品质)
                    {
                        PlayerData.S.自动种植异化肥品质 = QualityType.None;
                    }
                    else
                    {
                        PlayerData.S.自动种植异化肥品质 = QualityType;
                    }ObserverModuleManager.S.SendEvent("自动种植异化肥");
        });
        
        
    }
}


