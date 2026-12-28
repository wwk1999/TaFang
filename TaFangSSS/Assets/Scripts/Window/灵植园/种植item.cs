using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 种植item : MonoBehaviour
{
    public Button bg;
    public Image icon;
    public Image 品级签;
    public TextMeshProUGUI 品级字;
    public TextMeshProUGUI name;
    public TextMeshProUGUI count;
    [NonSerialized] public 灵植Type 灵植Tyep;

    private void Start()
    {
        bg.onClick.AddListener(() =>
        {
            if (PlayerData.S.一键种植)
            {
                一键种植空地();
            }
            else
            {
                 HeroWindowController.S.当前选择灵植 = 灵植Tyep;
                 HeroWindowController.S.是否铲除 = false;
                 HeroWindowController.设置光标(icon.sprite);
            }
            GetComponentInParent<种植窗口>()?.gameObject.SetActive(false);
        });
    }

    /// <summary>一键种植：把所有已解锁的空地都种上当前灵植，种子不足时剩余空地不种</summary>
    private void 一键种植空地()
    {
         int 剩余种子 = PlayerData.S.种子Dic[灵植Tyep];
         if (剩余种子 <= 0)
         {
            ObserverModuleManager.S.SendEvent("SendUIToast", "种子数量不足");
            return;
         }

         int 空地块数 = 0;
         foreach (var 地块 in PlayerData.S.灵植土地列表.Values)
         {
            if (地块.土地Type != 土地Type.未解锁 && 地块.灵植Type == 灵植Type.None)
            {
               空地块数++;
            }
         }

         if (空地块数 <= 0)
         {
            ObserverModuleManager.S.SendEvent("SendUIToast", "没有可以种植的空地");
            return;
         }

         int 种植数量 = 0;
         foreach (var 地块 in PlayerData.S.灵植土地列表.Values)
         {
            if (剩余种子 <= 0) break;
            if (地块.土地Type == 土地Type.未解锁 || 地块.灵植Type != 灵植Type.None) continue;

            地块.灵植Type = 灵植Tyep;
            地块.植物成长阶段Type = 植物成长阶段Type.播种;
            地块.当前time = 0;
            地块.所需time = 灵植园Config.灵植成熟时间Dic[灵植Tyep];
            地块.变异 = false;
            剩余种子--;
            种植数量++;
         }

         PlayerData.S.种子Dic[灵植Tyep] = 剩余种子;

         if (种植数量 > 0)
         {
            PlayerData.S.任务完成字典[任务Type.种植一个灵植] = true;
            ObserverModuleManager.S.SendEvent("刷新任务栏");
            ObserverModuleManager.S.SendEvent("SendUIToast", $"播种成功·{灵植园Config.多语言灵植名[灵植Tyep]}×{种植数量}");
            GetComponentInParent<灵植园界面>()?.刷新土地();
         }

         if (剩余种子 <= 0 && 种植数量 < 空地块数)
         {
            ObserverModuleManager.S.SendEvent("SendUIToast", "种子数量不足，剩余空地未种植");
         }
    }

    public void SetItem()
    {
        QualityType 品质 = 灵植园Config.灵植品质Dic[灵植Tyep];
        bg.image.sprite = 灵植园新图.品质底格(品质);
        品级签.sprite = 灵植园新图.品级签(品质);
        品级字.text = 灵植园新图.品级字(品质);
        icon.sprite = ResourcesConfig.Get灵植种子Sprite(灵植Tyep);
        name.text = 灵植园Config.多语言灵植名[灵植Tyep];
        count.text = PlayerData.S.种子Dic[灵植Tyep].ToString();
    }
}
