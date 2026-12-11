using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 建筑item : MonoBehaviour
{
   public Button bg;
   public Image icon;
   public TextMeshProUGUI name;
   public TextMeshProUGUI 等级;
   [NonSerialized] public bool 亮;
   [NonSerialized] public 建筑Type 建筑Type;

   private void Start()
   {
      bg.onClick.AddListener(() =>
      {
         HeroWindowController.S.当前显示建筑Type = 建筑Type;
         ObserverModuleManager.S.SendEvent("刷新领主府");
      });
   }

   public void SetItem()
   {
      icon.sprite = ResourcesConfig.Get道场建筑Sprite(建筑Type);
      if (!亮)
      {
         bg.image.sprite = ResourcesConfig.建筑item暗;
      }
      else
      {
         bg.image.sprite = ResourcesConfig.建筑item亮;
      }
      
      name.text = 道场Config.Get多语言道场建筑名(建筑Type);
      等级.text=多语言Config.Get多语言(312)+PlayerData.S.建筑等级Dic[建筑Type];
   }
}
