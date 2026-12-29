using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 自动种植灵植item : MonoBehaviour
{
   [NonSerialized]public 灵植Type 灵植Type;
   public Image 底;
   public Image 方框;
   public TextMeshProUGUI name;
   public Button btn;
   public Image icon;

   public void SetItem()
   {
      bool 选中 = PlayerData.S.自动种植灵植 == 灵植Type && 灵植Type != 灵植Type.None;
      底.sprite = 选中 ? 灵植园新图.灵植选项选中底 : 灵植园新图.灵植选项默认底;
      方框.sprite = 选中 ? 灵植园新图.已选方框 : 灵植园新图.未选方框;
      name.text = 灵植园Config.多语言灵植名[灵植Type];
      icon.sprite = ResourcesConfig.Get灵植成熟Sprite(灵植Type);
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
