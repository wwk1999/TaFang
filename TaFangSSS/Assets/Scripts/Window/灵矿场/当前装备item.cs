using System;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class 当前装备item : MonoBehaviour, IPointerClickHandler
{
    public Image bg;
    public Image icon;
    public TextMeshProUGUI 阶数;
    public TextMeshProUGUI name;
    [NonSerialized] public 矿工装备Type 矿工装备Type;
    [NonSerialized] public 矿工 矿工;
    [NonSerialized] public 矿工装备 矿工装备;

    private static readonly Dictionary<矿工装备Type, 语言Key> 装备类型多语言原文 = new Dictionary<矿工装备Type, 语言Key>()
    {
        { 矿工装备Type.稿子, new 语言Key(){ 简体中文="稿子", 繁体中文="稿子", 英文="Pickaxe", 日文="ピッケル", 韩文="곡괭이", 泰文="อีเต้อ" } },
        { 矿工装备Type.衣服, new 语言Key(){ 简体中文="衣服", 繁体中文="衣服", 英文="Robe", 日文="服", 韩文="옷", 泰文="เสื้อผ้า" } },
        { 矿工装备Type.护手, new 语言Key(){ 简体中文="护手", 繁体中文="護手", 英文="Gloves", 日文="手甲", 韩文="장갑", 泰文="ถุงมือ" } },
        { 矿工装备Type.罗盘, new 语言Key(){ 简体中文="罗盘", 繁体中文="羅盤", 英文="Compass", 日文="羅針盤", 韩文="나침반", 泰文="เข็มทิศ" } },
    };

    /// <summary>矿工装备类型名：按当前语言返回，简中与原枚举名一致。</summary>
    public static string Get多语言矿工装备Type(矿工装备Type 矿工装备Type)
    {
        if (!装备类型多语言原文.TryGetValue(矿工装备Type, out var key))
            return 矿工装备Type.ToString();
        switch (PlayerData.S.当前语言)
        {
            case 语言Type.繁体中文: return key.繁体中文;
            case 语言Type.英文: return key.英文;
            case 语言Type.日文: return key.日文;
            case 语言Type.韩文: return key.韩文;
            case 语言Type.泰文: return key.泰文;
            default: return key.简体中文;
        }
    }
    public void SetItem()
    {
        if (矿工装备 == null)
        {
            bg.sprite = ResourcesConfig.灵植背包格子空;
            icon.gameObject.SetActive(false);
            阶数.gameObject.SetActive(false);
            name.text = Get多语言矿工装备Type(矿工装备Type);
            return;
        }

        bg.sprite = ResourcesConfig.Get灵植背包格子(矿工装备.QualityType);
        icon.sprite = ResourcesConfig.Get矿工装备Sprite(矿工装备.矿工装备Type,矿工装备.阶数);
        阶数.text = 多语言Config.Get多语言阶数(矿工装备.阶数);
        name.text = Get多语言矿工装备Type(矿工装备.矿工装备Type);
        name.colorGradientPreset = ResourcesConfig.Get品质TMP(矿工装备.QualityType);
        icon.gameObject.SetActive(true);
        阶数.gameObject.SetActive(true);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Right && 矿工 != null && 矿工装备 != null)
        {
            ObserverModuleManager.S.SendEvent("卸下矿工装备", 矿工, 矿工装备);
        }
    }
}
