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
   public Button 锁;
   [NonSerialized] public 法器附加属性值 法器附加属性值;
   [NonSerialized] public 仙石Type 仙石Type=仙石Type.None;
   [NonSerialized] public bool 是否有锁=false;
   [NonSerialized] public QualityType QualityType;
   // 仙石词条使用仙石自身品质倍数，法器词条使用法器品质倍率
   [NonSerialized] public bool 是仙石;
   public void SetItem()
   {
       锁.gameObject.SetActive(是否有锁);
       if (法器附加属性值 != null)
       {
           无暇.gameObject.SetActive(法器附加属性值.无暇);
           无暇.colorGradientPreset = ResourcesConfig.Get品质TMP(QualityType);
            if (法器附加属性值.锁)
            { 
                锁.image.sprite = ResourcesConfig.锁;
            }
            else
            {
                锁.image.sprite = ResourcesConfig.解锁;
            }
       }
       if (仙石Type != 仙石Type.None)
       {
           无暇.gameObject.SetActive(false);
           text.text =多语言Config.Get多语言(500)+ 仙石Config.Get多语言仙石Name(仙石Type);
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
      text.text = 法器Config.法器附加属性多语言Desc[法器附加属性值.法器附加属性Type] + "+" +
                  $"<color=green>{(法器附加属性值.count * 倍率).ToString("F1")}%</color>";
   }

   private void Start()
   {
       锁.onClick.AddListener(() =>
       {
           法器附加属性值.锁 = !法器附加属性值.锁;
           if (法器附加属性值.锁)
           {
               锁.image.sprite = ResourcesConfig.锁;
           }
           else
           {
               锁.image.sprite = ResourcesConfig.解锁;
           }
           ObserverModuleManager.S.SendEvent("法器词条洗练锁");
       });
   }
}
