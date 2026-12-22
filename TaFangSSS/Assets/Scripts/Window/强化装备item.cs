using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 强化装备item : MonoBehaviour
{
   public Button bg;
   public Image image;
   public TextMeshProUGUI level;
   public GameObject 选中光晕;
   public GameObject 选中菱形;
   [NonSerialized]public EquipType equipType;
   [NonSerialized]public EquipType clickType;


   public void 强化弹窗装备点击(object[] obj)
   {
      EquipType Type = (EquipType)obj[0];
      设置选中(Type == equipType);
   }

   private void Awake()
   {
      ObserverModuleManager.S.RegisterEvent("强化弹窗装备点击",强化弹窗装备点击);
      bg.onClick.AddListener(() =>
      {
         ObserverModuleManager.S.SendEvent("播放音效",音效Type.按钮点击);
         ObserverModuleManager.S.SendEvent("强化装备Item点击",equipType);
      });
   }

   public void SetItem()
   {
      level.text="+"+PlayerData.S.EquipLevelDic[equipType];
      设置选中(equipType == clickType);
      bg.image.sprite=ResourcesConfig.Get道具背景框SpriteByQuality(EquipConfig.GetEquipQuality(equipType));
      image.sprite=ResourcesConfig.GetEquipSprite(equipType,EquipConfig.GetEquipQuality(equipType));
   }

   private void 设置选中(bool 选中)
   {
      if (选中光晕 != null) 选中光晕.SetActive(选中);
      if (选中菱形 != null) 选中菱形.SetActive(选中);
   }
}
