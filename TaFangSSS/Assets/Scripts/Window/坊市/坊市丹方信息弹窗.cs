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
      丹药名.text = $"{丹药Config.多语言丹药名Dic[丹药Type]}·{多语言Config.Get多语言阶数(阶数)}";
      丹药介绍.text = 丹药Config.Get多语言丹药Desc(丹药Type, QualityType.黄品,阶数);
   }
}
