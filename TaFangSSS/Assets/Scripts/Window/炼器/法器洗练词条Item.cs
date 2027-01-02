using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 法器洗练词条Item : MonoBehaviour
{ 
    public TextMeshProUGUI 无暇;
   public TextMeshProUGUI text;
   public TextMeshProUGUI 数值;
   public Button 锁;
   public GameObject 锁定图标;
   public GameObject 解锁图标;
   // 行底三态：常态 / 替换 / 提升 / 降低，由与洗练前同序号词条对比得出
   public Image 行底;
   public GameObject 提升箭头;
   public Sprite 常态底Sprite;
   public Sprite 替换底Sprite;
   public Sprite 提升底Sprite;
   public Sprite 降低底Sprite;
   [NonSerialized] public 法器附加属性值 法器附加属性值;
   [NonSerialized] public 法器附加属性值 对照;
   [NonSerialized] public 仙石Type 仙石Type=仙石Type.None;
   [NonSerialized] public bool 是否有锁=false;
   [NonSerialized] public QualityType QualityType;
   // 仙石词条使用仙石自身品质倍数，法器词条使用法器品质倍率
   [NonSerialized] public bool 是仙石;

   /// <summary>按对照词条刷新行底：属性种类变了算替换，同属性数值变大算提升，变小算降低</summary>
   private void 刷新行底()
   {
      bool 显示箭头 = false;
      Sprite 底 = 常态底Sprite;
      if (对照 != null && 法器附加属性值 != null)
      {
         if (对照.法器附加属性Type != 法器附加属性值.法器附加属性Type)
         {
            底 = 替换底Sprite;
         }
         else if (法器附加属性值.count > 对照.count)
         {
            底 = 提升底Sprite;
            显示箭头 = true;
         }
         else if (法器附加属性值.count < 对照.count)
         {
            底 = 降低底Sprite;
         }
      }
      if (行底 != null && 底 != null) 行底.sprite = 底;
      if (提升箭头 != null) 提升箭头.SetActive(显示箭头);
   }

   public void SetItem()
   {
       锁.gameObject.SetActive(是否有锁);
       if (法器附加属性值 != null)
       {
           无暇.gameObject.SetActive(法器附加属性值.无暇);
           无暇.colorGradientPreset = ResourcesConfig.Get品质TMP(QualityType);
           锁定图标.SetActive(法器附加属性值.锁);
           解锁图标.SetActive(!法器附加属性值.锁);
       }
       if (仙石Type != 仙石Type.None)
       {
           无暇.gameObject.SetActive(false);
           text.text =多语言Config.Get多语言(500)+ 仙石Config.Get多语言仙石Name(仙石Type);
           数值.text = "";
           return;
       }
      // 词条存的是基础值，展示时需乘品质倍率，与法器信息弹窗口径保持一致
      float 倍率 = 1f;
      if (是仙石)
      {
          倍率 = 法器Config.Get品质倍数(仙石Config.仙石品质倍数List, QualityType);
      }
      else if (法器Config.法器品质倍率.TryGetValue(QualityType, out var 品质倍率))
      {
          倍率 = 品质倍率;
      }
      text.text = 法器Config.法器附加属性多语言Desc[法器附加属性值.法器附加属性Type];
      数值.text = "+" + (法器附加属性值.count * 倍率).ToString("F1") + "%";
      刷新行底();
   }

   private void Start()
   {
       锁.onClick.AddListener(() =>
       {
           法器附加属性值.锁 = !法器附加属性值.锁;
           锁定图标.SetActive(法器附加属性值.锁);
           解锁图标.SetActive(!法器附加属性值.锁);
           ObserverModuleManager.S.SendEvent("法器词条洗练锁");
       });
   }
}
