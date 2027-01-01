using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 宝物背包item : MonoBehaviour
{
   public Button bg;
   public TextMeshProUGUI name;
   public Image icon;
   public TextMeshProUGUI count;
   public GameObject 选中;
   // 新美术：品质底/品质角标/品质名
   public Image 品质底;
   public Image 品质角标;
   public TextMeshProUGUI 品质名;
   [NonSerialized] public 宝物Type 宝物Type;
   [NonSerialized] public QualityType QualityType;
   private Image 选中图;

   public void SetItem()
   {
      选中.gameObject.SetActive(false);
      bg.image.sprite = ResourcesConfig.Get灵植背包格子(QualityType);
      if (品质底 != null) 品质底.sprite = ResourcesConfig.Get灵矿场宝物品质底(QualityType);
      if (品质角标 != null) 品质角标.sprite = ResourcesConfig.Get灵矿场宝物品质角标(QualityType);
      if (选中图 == null) 选中图 = 选中.GetComponent<Image>();
      if (选中图 != null) 选中图.sprite = ResourcesConfig.Get灵矿场宝物品质底选中(QualityType);
      if (品质名 != null) 品质名.text = 灵矿场Config.Get多语言品质显示名(QualityType);
      name.text = 灵矿场Config.多语言宝物名[宝物Type];
      icon.sprite = ResourcesConfig.Get宝物Sprite(宝物Type);
      count.text = PlayerData.S.Get宝物数量(宝物Type, QualityType).ToString();
   }

   public void 宝物背包item点击(object[] obj)
   {
      宝物Type 宝物Type1 = (宝物Type)obj[0];
      QualityType QualityType1= (QualityType)obj[1];
      选中.gameObject.SetActive(宝物Type==宝物Type1&&QualityType==QualityType1);
   }

   private void OnDestroy()
   {
      ObserverModuleManager.S.UnRegisterEvent("宝物背包item点击",宝物背包item点击);
   }

   private void Start()
   {
      ObserverModuleManager.S.RegisterEvent("宝物背包item点击",宝物背包item点击);
      bg.onClick.AddListener(() =>
      {
         ObserverModuleManager.S.SendEvent("宝物背包item点击",宝物Type, QualityType);
      });
   }
}
