using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 英雄详情灵兽item : MonoBehaviour
{
   public Button bg;
   public Image icon;
   public TextMeshProUGUI name;
   public TextMeshProUGUI 阶段;
   public TextMeshProUGUI 血脉;
   public GameObject 头像;
   public Image 头像icon;
   public Sprite 洪品卡;
   public Sprite 荒品卡;
   public Sprite 宇品卡;
   [NonSerialized] public 灵兽 灵兽;
   [NonSerialized] public HeroType HeroType;

   private void Start()
   {
      bg.onClick.AddListener(() =>
      {
         if (灵兽 == null) return;

            // 记录该灵兽原先佩戴的英雄，用于后续解除其佩戴状态
            HeroType 原佩戴英雄 = 灵兽.HeroType;

            // 一个英雄只能携带一只灵兽：先把当前英雄已装备的灵兽卸下
            var 灵兽列表 = PlayerData.S.灵兽列表;
            for (int i = 0; i < 灵兽列表.Count; i++)
            {
               if (灵兽列表[i].HeroType == HeroType)
               {
                  灵兽列表[i].HeroType = HeroType.None;
               }
            }

            // 一只灵兽只能被一名英雄佩戴：若已被其他英雄佩戴，则解除原英雄的佩戴
            if (原佩戴英雄 != HeroType.None && 原佩戴英雄 != HeroType
                && PlayerData.S.HeroDataDic.TryGetValue(原佩戴英雄, out var 原英雄数据)
                && 原英雄数据.灵兽 == 灵兽)
            {
               原英雄数据.灵兽 = null;
            }

            灵兽.HeroType = HeroType;
            PlayerData.S.HeroDataDic[HeroType].灵兽 = 灵兽;
         ObserverModuleManager.S.SendEvent("刷新英雄详情界面");
      });
   }

   public void SetItem()
   {
      头像.SetActive(灵兽.HeroType != HeroType.None);
      if (灵兽.HeroType != HeroType.None)
      {
         头像icon.sprite = ResourcesConfig.GetHeroSprite(灵兽.HeroType);
      }
      switch (灵兽.QualityType)
      {
          case QualityType.洪品:
              bg.image.sprite = 洪品卡 != null ? 洪品卡 : ResourcesConfig.Get道具背景框SpriteByQuality(灵兽.QualityType);
              break;
          case QualityType.荒品:
              bg.image.sprite = 荒品卡 != null ? 荒品卡 : ResourcesConfig.Get道具背景框SpriteByQuality(灵兽.QualityType);
              break;
          case QualityType.宇品:
              bg.image.sprite = 宇品卡 != null ? 宇品卡 : ResourcesConfig.Get道具背景框SpriteByQuality(灵兽.QualityType);
              break;
          default:
              bg.image.sprite = ResourcesConfig.Get道具背景框SpriteByQuality(灵兽.QualityType);
              break;
      }
      icon.sprite = ResourcesConfig.Get灵兽Sprite(灵兽.灵兽Type);
      name.text = 灵兽坊Config.灵兽名[灵兽.灵兽Type];
      name.colorGradientPreset = ResourcesConfig.Get品质TMP(灵兽.QualityType);
      阶段.text = 灵兽坊Config.多语言阶段Name[灵兽.阶段Type];
      血脉.text = 灵兽坊Config.多语言血脉Name[灵兽.血脉Type];
   }
}
