using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 供奉数值item : MonoBehaviour
{
   [NonSerialized] public bool 显示黄 = true;
   [NonSerialized] public 建筑Type 建筑Type;
   [NonSerialized] public float count;
   public TextMeshProUGUI name;
   public Image icon;
   public Image icon1;

   public TextMeshProUGUI countText;
   public TextMeshProUGUI countText绿;

   public void SetItem()
   {
      name.text = 道场Config.Get多语言领主数值string(建筑Type);
      icon.sprite = ResourcesConfig.Get领主数值icon(建筑Type);
      icon1.sprite = ResourcesConfig.Get领主数值icon(建筑Type);
      countText.text = count.ToString("F0");
      countText绿.text = count.ToString("F0");
      countText.gameObject.SetActive(显示黄);
      countText绿.gameObject.SetActive(!显示黄);
   }
}
