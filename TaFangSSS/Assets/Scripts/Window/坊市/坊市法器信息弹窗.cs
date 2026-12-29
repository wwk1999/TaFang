using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 坊市法器信息弹窗 : MonoBehaviour
{
   [NonSerialized] public 法器Type 法器Type;
   [NonSerialized] public QualityType 品质;
   [NonSerialized] public int 阶数;
   public Image bg;
   public Image icon;
   public TextMeshProUGUI name;
   public TextMeshProUGUI 职业;
   public TextMeshProUGUI desc;

   public void SetItem()
   {
      bg.sprite = ResourcesConfig.Get道具背景框SpriteByQuality(品质);
      icon.sprite = ResourcesConfig.Get法器Sprite(法器Type, 阶数);
      name.text = 法器Config.Get多语言法器Name(法器Type, 阶数);
      name.colorGradientPreset = ResourcesConfig.Get品质TMP(品质);
      职业.text = HeroConfig.Get多语言职业(法器Config.法器职业Dic[法器Type]);
      desc.text = 法器Config.多语言法器descDic[法器Type];
      适配高度();
   }

   // 弹窗高度随描述文字行数变化
   private void 适配高度()
   {
      desc.ForceMeshUpdate();
      float 高 = Mathf.Max(42f, Mathf.Ceil(desc.preferredHeight) + 2f);
      ((RectTransform)desc.transform).sizeDelta = new Vector2(296f, 高);
      ((RectTransform)transform).sizeDelta = new Vector2(461f, 148f + 高 + 17f);
   }

   // 保证弹窗完整显示在父级（Canvas）范围内，避免贴边超出界面
   private void LateUpdate()
   {
      TipBoundsClamp.Clamp((RectTransform)transform);
   }
}
