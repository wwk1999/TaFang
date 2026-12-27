using System;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HeroItem : MonoBehaviour
{
   [NonSerialized]public bool IsSuo=false;
   [NonSerialized]public HeroType HeroType=HeroType.None;
   [NonSerialized] public int Index = 0;
   public GameObject 箭头;
   public GameObject 交换;
   public GameObject 锁;
   public Image image;
   public TextMeshProUGUI tip;
   public TextMeshProUGUI Name;
   public Image 底座;
   public Image 铭牌;
   public Sprite 底座常态;
   public Sprite 底座换位;
   public Sprite 铭牌常态;
   public Sprite 铭牌可放置;

   private static readonly Color 名字常态色 = new Color32(255, 234, 189, 255);
   private static readonly Color 名字可放置色 = new Color32(91, 61, 25, 255);

   private void Update()
   {
      更新阵位外观();
   }

   private void 更新阵位外观()
   {
      bool 拖动中 = !IsSuo && HeroWindowController.S.IsDrag;
      bool 换位中 = 拖动中 && HeroWindowController.S.IsJiaoHuan && HeroWindowController.S.交换HeroItem == this;
      箭头.SetActive(拖动中 && !换位中);
      交换.SetActive(换位中);

      底座.sprite = 换位中 ? 底座换位 : 底座常态;
      RectTransform 底座Rect = 底座.rectTransform;
      底座Rect.anchoredPosition = 换位中 ? new Vector2(-29, -228) : new Vector2(2, -275);
      底座Rect.sizeDelta = 换位中 ? new Vector2(377, 151) : new Vector2(315, 86);
      铭牌.sprite = 拖动中 ? 铭牌可放置 : 铭牌常态;
      Name.color = 拖动中 ? 名字可放置色 : 名字常态色;
   }

   public void SetItem()
   {
      箭头.gameObject.SetActive(false);
      交换.gameObject.SetActive(false);
      锁.SetActive(IsSuo);
      image.gameObject.SetActive(!IsSuo);
      if (HeroType == HeroType.None)
      {
         Name.gameObject.SetActive(false);
         image.color=new Color32(255, 255, 255, 0);
      }
      else
      {
         Name.text = HeroConfig.多语言HeroNameDic[HeroType];
         Name.gameObject.SetActive(true);
         image.color=new Color32(255, 255, 255, 255);
      }
      if (!IsSuo)
      {
         tip.gameObject.SetActive(false);
         image.sprite=ResourcesConfig.Get英雄平台Sprite(HeroType);
      }
      else
      {
         tip.gameObject.SetActive(true);
         tip.text = HeroConfig.多语言SuoTipDic[Index];
      }
      更新阵位外观();
   }
}
