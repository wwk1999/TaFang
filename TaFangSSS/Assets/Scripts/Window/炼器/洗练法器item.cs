using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 洗练法器item : MonoBehaviour
{
    [NonSerialized] public 法器 法器 = null;
    public Button bg;
    public Image icon;
    public TextMeshProUGUI name;
    public GameObject gou;
    public GameObject 出战;
    public GameObject 头像;
    public Image 英雄头像;
    public Sprite[] 品质框 = new Sprite[8];
    public void SetItem()
    {
        头像.SetActive(法器.HeroType!=HeroType.None);
        英雄头像.sprite = ResourcesConfig.GetHeroSprite(法器.HeroType);
        出战.SetActive(法器.HeroType!=HeroType.None);
        if (法器.品质 != QualityType.None)
            bg.image.sprite = 品质框[(int)法器.品质 - 1];
        icon.sprite = ResourcesConfig.Get法器Sprite(法器.法器Type, 法器.阶数);
        name.text = 法器Config.Get多语言法器Name(法器.法器Type, 法器.阶数);
        gou.SetActive(HeroWindowController.S.洗练panel当前法器==法器);
    }
    
    

    private void Start()
    {
        bg.onClick.AddListener(() =>
            {
                HeroWindowController.S.洗练panel当前法器 = 法器;
                ObserverModuleManager.S.SendEvent("洗练法器点击",法器);
            }
        );
    }
}
