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
   public GameObject ActiveMask;
   [NonSerialized] public bool IsSend = false;

   [NonSerialized]public Vector3 MousePos;
   [NonSerialized] public float 进度条当前时间=0;
   [NonSerialized] public float 进度条显示时间=0.2f;
   [NonSerialized] public float 进度条总时间=0.2f;

   public Image 圆环;
   public GameObject 选中光框;
   [NonSerialized] public bool 已解锁;

   static readonly Color 未解锁icon色 = new Color(0.25f, 0.25f, 0.25f, 1f);
   // 黄品卡底偏亮，字用深墨绿；其余品质卡底偏暗，字用浅米金
   static readonly Color32 黄品字色 = new Color32(0x40, 0x56, 0x4C, 0xFF);
   static readonly Color32 常规字色 = new Color32(0xFF, 0xF2, 0xD6, 0xFF);

   public void OnPointerDown(PointerEventData eventData)
   {
      if (!已解锁) return;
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

      if (已解锁 && Input.GetMouseButton(0)&&Input.mousePosition==MousePos)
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
         if (!已解锁) return;
         if (PlayerData.S.是否首次进入英雄界面 == true)
         {
            ObserverModuleManager.S.SendEvent("SendUIToast","请先完成新手引导，上阵一名英雄");
            return;
         }
         ObserverModuleManager.S.SendEvent("英雄详情界面",heroType);
      });
      合成mask.onClick.AddListener(() =>
      {
         // 遮罩覆盖整张卡，只有真的可合成时才响应，否则未解锁卡会被误点成 1 级
         if (!合成Obj.activeSelf) return;
         HeroData 数据 = PlayerData.S.HeroDataDic[heroType];
         if (数据.元神 <= 0) return;
         数据.元神 -= 1;
         数据.Level = 1;
         // 解锁即 1 级，并给一个初始技能点
         if (数据.境界 < 1)
         {
            数据.境界 = 1;
            数据.技能点 += 1;
         }
         SetItem();
      });

      // 「可合成」提示框不能挡住点击，否则可合成卡片点了没反应
      foreach (Image 提示图 in 合成Obj.GetComponentsInChildren<Image>(true))
      {
         提示图.raycastTarget = false;
      }
   }

   public void SetItem()
   {
      int level = PlayerData.S.HeroDataDic[heroType].Level;
      int exp = PlayerData.S.HeroDataDic[heroType].元神;
      已解锁 = level > 0;
      image.sprite=ResourcesConfig.Get英雄平台Sprite(heroType);
      // 未解锁英雄只显示置黑头像，点击与长按都不响应
      image.color = 已解锁 ? Color.white : 未解锁icon色;
      Name.text=HeroConfig.多语言HeroNameDic[heroType];
      Level.text=$"Lv.{PlayerData.S.HeroDataDic[heroType].境界} · {HeroConfig.Get多语言职业(HeroConfig.HeroZhiYeDic[heroType].zhiYeType)}";
     QualityType qualityType=HeroConfig.HeroQualityDic[heroType];
     Color32 字色 = qualityType == QualityType.黄品 ? 黄品字色 : 常规字色;
     Name.color = 字色;
     Level.color = 字色;
      bool 可合成 = level == 0 && exp >= HeroConfig.Get升星材料(HeroConfig.HeroQualityDic[heroType], PlayerData.S.HeroDataDic[heroType].Level-1).元神;
      合成Obj.gameObject.SetActive(可合成);

      if (level == 0)
      {
         ActiveMask.SetActive(true);
      }
      else
      {
         ActiveMask.SetActive(false);
      }

      // 未解锁卡不给悬停/按压提亮，只有可合成时遮罩才允许有反馈
      UI提亮 卡面提亮 = bg.GetComponent<UI提亮>();
      if (卡面提亮 != null) 卡面提亮.enabled = 已解锁;
      UI提亮 遮罩提亮 = 合成mask.GetComponent<UI提亮>();
      if (遮罩提亮 != null) 遮罩提亮.enabled = !已解锁 && 可合成;
      出战icon.gameObject.SetActive(false);
      foreach (var item in PlayerData.S.出战英雄List[PlayerData.S.当前出战编队-1])
      {
         if (item == heroType)
         {
            出战icon.gameObject.SetActive(true);
         }
      }

      bg.image.sprite = ResourcesConfig.Get英雄编队卡框(HeroConfig.HeroQualityDic[heroType]);
      职业icon.sprite = ResourcesConfig.Get职业icon(HeroConfig.HeroZhiYeDic[heroType].zhiYeType);
      职业icon.gameObject.SetActive(false);
   }
}
