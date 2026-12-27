using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class KaPaiItem : MonoBehaviour,IPointerDownHandler
{
   [NonSerialized]public HeroType heroType;

   public TextMeshProUGUI Level;
   public Button bg;
   public GameObject 出战icon;
   public Image 职业icon;
   public Image image;
   public TextMeshProUGUI Name;
   public GameObject 合成Obj;
   public Button 合成mask;
   public GameObject 升级Obj;
   public GameObject ActiveMask;
   [NonSerialized] public bool IsSend = false;

   [NonSerialized]public Vector3 MousePos;
   [NonSerialized] public float 进度条当前时间=0;
   [NonSerialized] public float 进度条显示时间=0.2f;
   [NonSerialized] public float 进度条总时间=0.2f;

   public Image 圆环;
   public GameObject 选中光框;
   
   
   public void OnPointerDown(PointerEventData eventData)
   {
      MousePos=Input.mousePosition;
   }

   IEnumerator DelaySetJiaoHuan()
   {
      yield return null;
      HeroWindowController.S.DragHero = HeroType.None;
      HeroWindowController.S.IsJiaoHuan=false;
   }

   private void Update()
   {
      if (选中光框 != null)
      {
         选中光框.SetActive(HeroWindowController.S.IsDrag && HeroWindowController.S.DragHero == heroType);
      }

      if (Input.GetMouseButton(0)&&Input.mousePosition==MousePos)
      {
         进度条当前时间+=Time.deltaTime;
         圆环.fillAmount = (进度条当前时间-进度条显示时间) / 进度条总时间;
      }
      else
      {
         IsSend=false;
         进度条当前时间 = 0;
      }

      if (Input.GetMouseButtonUp(0))
      {
         HeroWindowController.S.IsDrag=false;
         StartCoroutine(DelaySetJiaoHuan());      
      }

      if (进度条当前时间 == 0||进度条当前时间>进度条显示时间+进度条总时间)
      {
         圆环.gameObject.SetActive(false);
      }
      else
      {
         圆环.gameObject.SetActive(true);
      }

      if (进度条当前时间 > 进度条显示时间 + 进度条总时间 && !IsSend)
      {
         HeroWindowController.S.IsDrag=true;
         HeroWindowController.S.DragHero = heroType;
         IsSend = true;
      }
   }
   private void Start()
   {
      bg.onClick.AddListener(() =>
      {
         if (PlayerData.S.是否首次进入英雄界面 == true)
         {
            ObserverModuleManager.S.SendEvent("SendUIToast","请先完成新手引导，上阵一名英雄");
            return;
         }
         ObserverModuleManager.S.SendEvent("英雄详情界面",heroType);
      });
      合成mask.onClick.AddListener(() =>
      {
         PlayerData.S.HeroDataDic[heroType].元神 -= 1;
         PlayerData.S.HeroDataDic[heroType].Level = 1;
         SetItem();
      });
      
   }

   public void SetItem()
   {
      int level = PlayerData.S.HeroDataDic[heroType].Level;
      int exp = PlayerData.S.HeroDataDic[heroType].元神;
      image.sprite=ResourcesConfig.Get英雄平台Sprite(heroType);
      Name.text=HeroConfig.多语言HeroNameDic[heroType];
      Level.text=$"Lv.{PlayerData.S.HeroDataDic[heroType].境界} · {HeroConfig.Get多语言职业(HeroConfig.HeroZhiYeDic[heroType].zhiYeType)}";
      if (level<6&&level > 0 && exp >= HeroConfig.Get升星材料(HeroConfig.HeroQualityDic[heroType], PlayerData.S.HeroDataDic[heroType].Level-1).元神)
      {
         升级Obj.SetActive(true);    
      }
      else
      {
         升级Obj.SetActive(false);
      }
      if (level == 0 && exp >= HeroConfig.Get升星材料(HeroConfig.HeroQualityDic[heroType], PlayerData.S.HeroDataDic[heroType].Level-1).元神)
      {
         合成Obj.gameObject.SetActive(true);
      }
      else
      {
         合成Obj.gameObject.SetActive(false);
      }

      if (level == 0)
      {
         ActiveMask.SetActive(true);
      }
      else
      {
         ActiveMask.SetActive(false);
      }
      出战icon.gameObject.SetActive(false);
      foreach (var item in PlayerData.S.出战英雄List[PlayerData.S.当前出战编队-1])
      {
         if (item == heroType)
         {
            出战icon.gameObject.SetActive(true);
         }
      }

      bg.image.sprite = ResourcesConfig.Get英雄编队卡框(heroType);
      职业icon.sprite = ResourcesConfig.Get职业icon(HeroConfig.HeroZhiYeDic[heroType].zhiYeType);
      职业icon.gameObject.SetActive(false);
   }
}
