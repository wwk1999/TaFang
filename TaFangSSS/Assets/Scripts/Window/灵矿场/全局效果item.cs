using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class 全局效果item : MonoBehaviour
{
   public TextMeshProUGUI name;
   public TextMeshProUGUI desc;
   [NonSerialized] public 宝物Type 宝物Type;
   [NonSerialized] public 宝物属性 属性;

   public void SetItem()
   {
      name.text = 灵矿场Config.多语言宝物效果名[宝物Type];
      desc.text = 属性 != null
         ? 灵矿场Config.Get多语言总宝物效果(宝物Type, 属性)
         : 灵矿场Config.Get多语言总宝物效果(宝物Type);
   }
}
