using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 破限境界item : MonoBehaviour
{
    public Button bg;
    public TextMeshProUGUI name;
    public GameObject 左纹饰;
    public GameObject 右纹饰;
    [NonSerialized]public JingJieType jingJieType;

    public void SetItem()
    {
        name.text = JingJieConfig.JingJieNameDic[jingJieType];
        刷新选中态();
    }

    void 刷新选中态()
    {
        bool 选中 = HeroWindowController.S.破限弹窗境界 == jingJieType;
        bg.image.sprite = 选中 ? ResourcesConfig.破限境界条亮 : ResourcesConfig.破限境界条暗;
        if (左纹饰 != null) 左纹饰.SetActive(选中);
        if (右纹饰 != null) 右纹饰.SetActive(选中);
    }

    public void 破限境界item点击(object[] obj)
    {
        刷新选中态();
    }

    private void OnDestroy()
    {
        ObserverModuleManager.S.UnRegisterEvent("破限境界item点击",破限境界item点击);
    }

    private void Start()
    {
        ObserverModuleManager.S.RegisterEvent("破限境界item点击",破限境界item点击);
        bg.onClick.AddListener(() =>
        {
            HeroWindowController.S.破限弹窗境界=jingJieType;
            ObserverModuleManager.S.SendEvent("破限境界item点击");
        });
    }
}
