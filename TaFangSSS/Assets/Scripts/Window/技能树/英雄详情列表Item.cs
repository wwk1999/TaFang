using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 英雄详情列表Item : MonoBehaviour
{
    public GameObject 上阵中;
    public Button bg;
    public Image image;
    public TextMeshProUGUI name;
    public TextMeshProUGUI 职业;
    public TextMeshProUGUI 元素;
    public TextMeshProUGUI 境界;
    public Sprite 洪品行;
    public Sprite 荒品行;
    public Sprite 黄品行;
    public Sprite 选中图;

    [NonSerialized] public HeroType HeroType;
    [NonSerialized] public bool 选中;

    private void Start()
    {
        bg.onClick.AddListener(() =>
        {
            HeroWindowController.S.英雄详情界面当前选择法器 = null;
            ObserverModuleManager.S.SendEvent("英雄详情英雄点击",HeroType);
        });
    }

    public void SetItem()
    {
        bool flag = false;
        foreach (var item in PlayerData.S.出战英雄List[PlayerData.S.当前出战编队-1])
        {
            if (item == HeroType)
            {
                flag = true;
            }
        }
        上阵中.gameObject.SetActive(flag);
        刷新选中状态();
        image.sprite=ResourcesConfig.GetHeroSprite(HeroType);
        name.text = HeroConfig.多语言HeroNameDic[HeroType];
        职业.text = HeroConfig.Get多语言职业(HeroConfig.HeroZhiYeDic[HeroType].zhiYeType);
        境界.text = 英雄技能树Config.Get多语言英雄境界String(英雄技能树Config.Get英雄境界Type(PlayerData.S.HeroDataDic[HeroType].境界));
        switch (HeroConfig.HeroZhiYeDic[HeroType].yuanSuType)
        {
            case YuanSuType.冰:
                元素.text = 多语言Config.Get多语言(304);
                break;
            case YuanSuType.黑暗:
                元素.text = 多语言Config.Get多语言(305);
                break;
            case YuanSuType.火:
                元素.text = 多语言Config.Get多语言(308);
                break;
            case YuanSuType.物理:
                元素.text = 多语言Config.Get多语言(306);
                break;
            case YuanSuType.电:
                元素.text = 多语言Config.Get多语言(307);
                break;
        }
    }

    /// <summary>只刷新底框：当前选中的英雄用选中态，其余按品级选行框</summary>
    public void 刷新选中状态()
    {
        if (选中 && 选中图 != null)
        {
            bg.image.sprite = 选中图;
            return;
        }
        switch (HeroConfig.HeroQualityDic[HeroType])
        {
            case QualityType.荒品:
            case QualityType.宙品:
            case QualityType.洪品:
                bg.image.sprite = 洪品行;
                break;
            case QualityType.地品:
            case QualityType.天品:
            case QualityType.宇品:
                bg.image.sprite = 荒品行;
                break;
            default:
                bg.image.sprite = 黄品行;
                break;
        }
    }
}
