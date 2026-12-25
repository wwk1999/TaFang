using System;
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

   // 选中态是浅金底，文字要转深；常态是墨绿底，文字用浅金
   static readonly Color32 名称常态色 = new Color32(255, 242, 214, 255);
   static readonly Color32 名称选中色 = new Color32(34, 57, 48, 255);
   static readonly Color32 等级常态色 = new Color32(215, 188, 131, 255);
   static readonly Color32 等级选中色 = new Color32(136, 93, 40, 255);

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
      var 缩略图 = ResourcesConfig.Get领主府建筑缩略图(建筑Type);
      icon.sprite = 缩略图;
      if (缩略图 != null)
      {
         // 新美术的缩略图按原图尺寸贴左下角；没做新图的建筑退回旧立绘，尺寸差很大，等比缩到卡片内
         var 宽 = 缩略图.rect.width;
         var 高 = 缩略图.rect.height;
         if (宽 > 200)
         {
            var 缩放 = Mathf.Min(164f / 宽, 110f / 高);
            宽 *= 缩放;
            高 *= 缩放;
         }
         icon.rectTransform.sizeDelta = new Vector2(宽, 高);
      }

      // 常态 341x115；选中换成更大的金底并向左、向上各扩，超出条目范围 10/7 像素
      var bgRect = bg.image.rectTransform;
      if (亮)
      {
         bg.image.sprite = ResourcesConfig.领主府建筑选项选中;
         bgRect.sizeDelta = new Vector2(361, 135);
         bgRect.anchoredPosition = new Vector2(-10, 7);
      }
      else
      {
         bg.image.sprite = ResourcesConfig.领主府建筑选项常态;
         bgRect.sizeDelta = new Vector2(341, 115);
         bgRect.anchoredPosition = Vector2.zero;
      }

      name.color = 亮 ? 名称选中色 : 名称常态色;
      等级.color = 亮 ? 等级选中色 : 等级常态色;
      name.text = 道场Config.Get多语言道场建筑名(建筑Type);
      等级.text = PlayerData.S.建筑等级Dic[建筑Type] + " " + 多语言Config.Get多语言(794);
   }
}
