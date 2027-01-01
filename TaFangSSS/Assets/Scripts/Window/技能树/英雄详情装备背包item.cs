using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 英雄详情装备背包item : MonoBehaviour
{
    public Button bg;
    public Image icon;
    public GameObject gou;
    public GameObject 已装备icon;
    public GameObject 头像;
    public Image 英雄icon;
    public Sprite 格位常态;
    public TextMeshProUGUI name;
    [NonSerialized] public 法器 法器;
    [NonSerialized] public bool 已装备;

    public void SetItem()
    {
        name.text = 多语言Config.Get多语言阶数(法器.阶数) + "·" + 法器Config.多语言法器阶数名Dic[法器.法器Type][法器.阶数-1];
        头像.SetActive(法器.HeroType!=HeroType.None);
        英雄icon.sprite=ResourcesConfig.GetHeroSprite(法器.HeroType);
        已装备icon.SetActive(法器.HeroType!=HeroType.None);
        gou.SetActive(false);
        bg.image.sprite = ResourcesConfig.Get道具背景框SpriteByQuality(法器.品质);
        icon.sprite = ResourcesConfig.Get法器Sprite(法器.法器Type, 法器.阶数);
    }

    public void 英雄详情界面装备点击(object[] obj)
    {
        法器 item = obj[0] as 法器;
        gou.SetActive(法器==item);
    }

    private void OnDestroy()
    {
        ObserverModuleManager.S.UnRegisterEvent("英雄详情界面装备点击",英雄详情界面装备点击);
    }

    private void Start()
    {
        ObserverModuleManager.S.RegisterEvent("英雄详情界面装备点击",英雄详情界面装备点击);
        bg.onClick.AddListener(() =>
        {
            HeroWindowController.S.英雄详情界面当前选择法器 = 法器;
            ObserverModuleManager.S.SendEvent("英雄详情界面装备点击",法器);
        });
    }
}
