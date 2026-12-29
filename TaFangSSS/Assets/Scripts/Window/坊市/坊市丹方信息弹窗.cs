using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 坊市丹方信息弹窗 : MonoBehaviour
{
   [NonSerialized] public 丹药Type 丹药Type;
   [NonSerialized] public int 阶数;
   public Image bg;
   public Image icon;
   public TextMeshProUGUI name;
   public TextMeshProUGUI 类型;
   public TextMeshProUGUI info;
   public TextMeshProUGUI 等级;
   public TextMeshProUGUI 丹药名;
   public TextMeshProUGUI 丹药介绍;

   public void SetItem()
   {
      QualityType 丹方品质 = 丹药Config.Get丹方品质(阶数);
      bg.sprite = ResourcesConfig.Get道具背景框SpriteByQuality(丹方品质);
      icon.sprite = ResourcesConfig.Get丹方icon(丹药Type, 阶数); // 丹方icon按阶数取
      name.text = $"{丹药Config.Get多语言丹方名(丹药Type)}·{多语言Config.Get多语言阶数(阶数)}";
      name.colorGradientPreset = ResourcesConfig.Get品质TMP(丹方品质);
      类型.text = 丹药Config.多语言丹药类型String[丹药Config.丹药类型Dic[丹药Type]];
      info.text = 丹药Config.多语言丹方DescDic[丹药Type];
      等级.text = $"{多语言Config.Get多语言(128)}Lv{丹药Config.Get炼丹等级要求(丹药Type, 阶数)}";
      丹药名.text = $"{丹药Config.Get多语言丹药名(丹药Type)}·{多语言Config.Get多语言阶数(阶数)}";
      丹药介绍.text = 丹药Config.Get多语言丹药Desc(丹药Type, QualityType.黄品,阶数);
      适配高度();
   }

   // 弹窗高度随丹方介绍/丹药介绍的行数变化
   private void 适配高度()
   {
      float 顶部 = 排布文本(info, 146f) + 8f;

      var 名Rect = (RectTransform)丹药名.transform;
      名Rect.anchoredPosition = new Vector2(名Rect.anchoredPosition.x, -顶部);
      顶部 += 名Rect.sizeDelta.y + 4f;

      顶部 = 排布文本(丹药介绍, 顶部);

      ((RectTransform)transform).sizeDelta = new Vector2(461f, 顶部 + 11f);
   }

   // 按实际行数排布多行文字，返回其底部偏移
   private float 排布文本(TextMeshProUGUI 文本, float 顶部)
   {
      文本.ForceMeshUpdate();
      float 高 = Mathf.Max(20f, Mathf.Ceil(文本.preferredHeight) + 2f);
      var rect = (RectTransform)文本.transform;
      rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, -顶部);
      rect.sizeDelta = new Vector2(292f, 高);
      return 顶部 + 高;
   }

   // 保证弹窗完整显示在父级（Canvas）范围内，避免贴边超出界面
   private void LateUpdate()
   {
      TipBoundsClamp.Clamp((RectTransform)transform);
   }
}
