using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 全局效果item : MonoBehaviour
{
   public TextMeshProUGUI name;
   public TextMeshProUGUI desc;
   // 新美术：右侧数值单独展示，desc 只保留效果描述部分
   public TextMeshProUGUI 数值;
   public Image icon;
   public TextMeshProUGUI 数量;
   [NonSerialized] public 宝物Type 宝物Type;
   [NonSerialized] public 宝物属性 属性;
   [NonSerialized] public int 件数;

   public void SetItem()
   {
      name.text = 灵矿场Config.多语言宝物名[宝物Type];
      icon.sprite = ResourcesConfig.Get宝物Sprite(宝物Type);
      数量.text = "×" + 件数;
      string 全文 = 属性 != null
         ? 灵矿场Config.Get多语言总宝物效果(宝物Type, 属性)
         : 灵矿场Config.Get多语言总宝物效果(宝物Type);

      string 描述 = 全文;
      string 数 = null;
      int 分隔 = 全文.LastIndexOfAny(new[] { '+', '-' });
      if (分隔 > 0 && 分隔 < 全文.Length - 1 && char.IsDigit(全文[分隔 + 1]))
      {
         描述 = 全文.Substring(0, 分隔);
         数 = 全文.Substring(分隔);
      }

      desc.text = 描述;
      if (数值 != null)
      {
         数值.text = 数 ?? string.Empty;
         数值.gameObject.SetActive(数 != null);
      }
   }
}
