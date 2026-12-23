using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class 供奉保留item : MonoBehaviour
{
    public Image icon;
    public TextMeshProUGUI name;
    public Image 品质bg;
    public TextMeshProUGUI 品质name;
    public GameObject 数值Content;
    public GameObject 特性Content;
    public Button 删除按钮;
    public Button 同意按钮;

    [NonSerialized] public 供奉 供奉;

    // 预制体静态缓存：每条保留要建 8 个数值子项，循环内逐条 Resources.Load 是打开面板卡顿的一部分
    private static GameObject _数值itemprefab;

    public void SetItem()
    {
        if (_数值itemprefab == null) _数值itemprefab = Resources.Load<GameObject>("Prefabs/Window/领主府/供奉数值item");
        icon.sprite = ResourcesConfig.Get女供奉Sprite(供奉.供奉头像id);
        name.text = 道场Config.Get多语言供奉名(供奉);
        品质bg.sprite = ResourcesConfig.Get供奉品质标签(供奉.供奉品质Type);
        
        foreach (Transform item in 数值Content.transform)
        {
            Destroy(item.gameObject);
        }
        foreach (Transform item in 特性Content.transform)
        {
            Destroy(item.gameObject);
        }
        var 矿 = Instantiate(_数值itemprefab, 数值Content.transform)
            .GetComponent<供奉数值item>();
        矿.建筑Type = 建筑Type.矿场;
        矿.count = 供奉.矿;
        矿.显示黄 = false;
        矿.SetItem();
        
        var 铁 = Instantiate(_数值itemprefab, 数值Content.transform)
            .GetComponent<供奉数值item>();
        铁.建筑Type = 建筑Type.玄铁洞;
        铁.count = 供奉.铁;
        铁.显示黄 = false;

        铁.SetItem();
        
        var 玉 = Instantiate(_数值itemprefab, 数值Content.transform)
            .GetComponent<供奉数值item>();
        玉.建筑Type = 建筑Type.地脉;
        玉.count = 供奉.玉;
        玉.显示黄 = false;

        玉.SetItem();
        
        var 德 = Instantiate(_数值itemprefab, 数值Content.transform)
            .GetComponent<供奉数值item>();
        德.建筑Type = 建筑Type.功德碑;
        德.count = 供奉.德;
        德.显示黄 = false;

        德.SetItem();
        
        var 贤 = Instantiate(_数值itemprefab, 数值Content.transform)
            .GetComponent<供奉数值item>();
        贤.建筑Type = 建筑Type.聚贤阁;
        贤.count = 供奉.贤;
        贤.显示黄 = false;

        贤.SetItem();
        
        var 丹 = Instantiate(_数值itemprefab, 数值Content.transform)
            .GetComponent<供奉数值item>();
        丹.建筑Type = 建筑Type.炼丹室;
        丹.count = 供奉.丹;
        丹.显示黄 = false;

        丹.SetItem();
        
        var 器 = Instantiate(_数值itemprefab, 数值Content.transform)
            .GetComponent<供奉数值item>();
        器.建筑Type = 建筑Type.炼器室;
        器.count = 供奉.器;
        器.显示黄 = false;

        器.SetItem();
        
        var 兽 = Instantiate(_数值itemprefab, 数值Content.transform)
            .GetComponent<供奉数值item>();
        兽.建筑Type = 建筑Type.灵兽坊;
        兽.count = 供奉.兽;
        兽.显示黄 = false;

        兽.SetItem();

        if (供奉.特性list != null)
        {
            foreach (var item in 供奉.特性list)
            {
                // 跳过旧存档中可能存在的 None 特性（无对应名字配置）
                if (item.供奉特性Type == 供奉特性Type.None) continue;
                var 特性 = Instantiate(Resources.Load("Prefabs/Window/领主府/特性item"), 特性Content.transform)
                    .GetComponent<特性item>();
                特性.供奉品质Type = item.供奉品质Type;
                特性.供奉特性Type = item.供奉特性Type;
                特性.SetItem();
            }
        }

        switch (供奉.供奉品质Type)
        {
            case 供奉品质Type.凡:
                品质name.text = 多语言Config.Get多语言(587);
                break;
            case 供奉品质Type.灵:
                品质name.text = 多语言Config.Get多语言(588);
                break;
            case 供奉品质Type.仙:
                品质name.text = 多语言Config.Get多语言(589);
                break;
            case 供奉品质Type.圣:
                品质name.text = 多语言Config.Get多语言(591);
                break;
            case 供奉品质Type.道:
                品质name.text = 多语言Config.Get多语言(592);
                break;
        }
    }

    private void Start()
    {
        删除按钮.onClick.AddListener(() =>
        {
            PlayerData.S.供奉保留列表.Remove(供奉);
            ObserverModuleManager.S.SendEvent("刷新领主府");
            ObserverModuleManager.S.SendEvent("SendUIToast","删除供奉成功,已灭口");
        });
        同意按钮.onClick.AddListener(() =>
        {
            if (PlayerData.S.当前供奉列表.Count >= 道场Config.领主府配置[PlayerData.S.建筑等级Dic[建筑Type.领主府]].供奉个数)
            {
                ObserverModuleManager.S.SendEvent("SendUIToast","当前上场供奉数量已满");
                return;
            }
            PlayerData.S.供奉保留列表.Remove(供奉);
            PlayerData.S.当前供奉列表.Add(供奉);
            道场Config.更新供奉总属性();
            PlayerData.S.任务完成字典[任务Type.上场供奉] = true;
            ObserverModuleManager.S.SendEvent("刷新任务栏");

            ObserverModuleManager.S.SendEvent("刷新领主府");
            ObserverModuleManager.S.SendEvent("SendUIToast","上场供奉成功");
        });
    }
}
