using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 自动种植灵植item : MonoBehaviour
{
   [NonSerialized]public 灵植Type 灵植Type;
   public TextMeshProUGUI name;
   public Button btn;

   public void SetItem()
   {
      btn.image.sprite = (PlayerData.S.自动种植灵植 == 灵植Type && 灵植Type != 灵植Type.None)
         ? ResourcesConfig.灵矿场勾选框亮
         : ResourcesConfig.灵矿场勾选框暗;
      name.text = 灵植园Config.多语言灵植名[灵植Type];
   }

   public void 自动种植灵植点击(object[] obj)
   {
      SetItem();
   }

   private void OnDestroy()
   {
      ObserverModuleManager.S.UnRegisterEvent("自动种植灵植点击",自动种植灵植点击);
   }

   private void Start()
   {
      ObserverModuleManager.S.RegisterEvent("自动种植灵植点击",自动种植灵植点击);
      btn.onClick.AddListener(() =>
      {
         if (灵植Type == PlayerData.S.自动种植灵植)
         {
            PlayerData.S.自动种植灵植 = 灵植Type.None;
         }
         else
         {
            PlayerData.S.自动种植灵植 = 灵植Type;
         }
          ObserverModuleManager.S.SendEvent("自动种植灵植点击");
      });
   }
}
