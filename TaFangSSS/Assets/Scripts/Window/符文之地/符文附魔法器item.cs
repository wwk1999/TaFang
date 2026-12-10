using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 符文附魔法器item : MonoBehaviour
{
   public Button bg;
   public Image icon;
   public TextMeshProUGUI name;
   public GameObject gou;
   public GameObject 出战;
   [NonSerialized] public 法器 法器;
   public GameObject 头像;
   public Image 英雄头像;

   private void Start()
   {
      bg.onClick.AddListener(() =>
      {
         HeroWindowController.S.当前符文附魔法器 = 法器;
         // 身上的符文只做展示，不能当作附魔材料；空法器时清空选择
         HeroWindowController.S.当前符文附魔符文 =
            法器.符文 != null && 法器.符文.type != 符文Type.None ? 法器.符文 : null;
         ObserverModuleManager.S.SendEvent("刷新符文附魔Panel");
      });
   }

   public void SetItem()
   {
      头像.SetActive(法器.HeroType!=HeroType.None);
      英雄头像.sprite = ResourcesConfig.GetHeroSprite(法器.HeroType);
      bg.image.sprite = ResourcesConfig.Get道具背景框SpriteByQuality(法器.品质);
      icon.sprite = ResourcesConfig.Get法器Sprite(法器.法器Type, 法器.阶数);
      name.text = 法器Config.Get多语言法器Name(法器.法器Type, 法器.阶数);
      name.colorGradientPreset = ResourcesConfig.Get品质TMP(法器.品质);
      gou.SetActive(false);
      出战.SetActive(法器.HeroType!=HeroType.None);
   }
}
