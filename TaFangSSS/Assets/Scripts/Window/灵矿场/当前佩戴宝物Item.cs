using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 当前佩戴宝物Item : MonoBehaviour
{
   public TextMeshProUGUI 等级;
   public GameObject nameobj;
   public TextMeshProUGUI name;
   public Button bg;
   public Image icon;
   public GameObject 锁;
   public Button 强化button;
   public TextMeshProUGUI 强化count;
   // 新美术：已佩戴/可佩戴/未开启 三态分组，圆托与等级牌按品质换图
   public GameObject 满;
   public GameObject 空位;
   public Image 圆托;
   public Image 等级牌;
   public TextMeshProUGUI 品质名;

   [NonSerialized] public int index;
   [NonSerialized] public Dictionary<int, 宝物> 宝物数据;

   public void SetItem()
   {
      var 数据 = 宝物数据;
      宝物 当前宝物 = null;
      if (数据 != null) 数据.TryGetValue(index, out 当前宝物);

      if (index > 灵矿场Config.宝物佩戴上限配置[PlayerData.S.矿洞宝物佩戴上限].个数)
      {
         锁.gameObject.SetActive(true);
         满.SetActive(false);
         空位.SetActive(false);
      }
      else
      {
         锁.gameObject.SetActive(false);
         强化count.text = 灵矿场Config.Get宝物格子升级碎片(PlayerData.S.宝物佩戴格子等级[index]).ToString();
         等级.text="LV."+PlayerData.S.宝物佩戴格子等级[index];

         bool 有宝物 = 当前宝物 != null;
         满.SetActive(有宝物);
         空位.SetActive(!有宝物);
         nameobj.gameObject.SetActive(有宝物);
         icon.gameObject.SetActive(有宝物);

         if (有宝物)
         {
            宝物Type 宝物Type = 当前宝物.宝物Type;
            QualityType qualityType = 当前宝物.QualityType;
            name.text = 灵矿场Config.多语言宝物名[宝物Type];
            品质名.text = 灵矿场Config.Get多语言品质显示名(qualityType);
            圆托.sprite = ResourcesConfig.Get灵矿场宝物佩戴圆托(qualityType);
            等级牌.sprite = ResourcesConfig.Get灵矿场宝物等级牌(qualityType);
            icon.sprite = ResourcesConfig.Get宝物Sprite(宝物Type);
         }
      }
   }

   private void Start()
   {
      强化button.onClick.AddListener(() =>
      {
         float value = 灵矿场Config.Get宝物格子升级碎片(PlayerData.S.宝物佩戴格子等级[index]);
         if (PlayerData.S.宝物碎片 < value)
         {
            ObserverModuleManager.S.SendEvent("SendUIToast","宝物碎片不足");
            return;
         }

         PlayerData.S.宝物碎片 -= value;
         PlayerData.S.宝物佩戴格子等级[index]++;
         ObserverModuleManager.S.SendEvent("SendUIToast","升级成功");
         ObserverModuleManager.S.SendEvent("升级宝物格子","升级成功");

         SetItem();
      });
   }
}
