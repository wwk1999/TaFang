using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;

public class 材料信息弹窗 : MonoBehaviour
{
   [NonSerialized]public 道具信息Type Type;
   public TextMeshProUGUI text;

   public void SetItem()
   {
      text.text=PropConfig.多语言道具来源InfoDic[Type];
   }
}
