using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 招募商店兑换弹窗 : MonoBehaviour
{
   public TextMeshProUGUI Name;
   /// <summary>名底上的小号英雄名</summary>
   public TextMeshProUGUI 名字底;
   public TextMeshProUGUI Description;
   public Button Jia;
   public Button Jian;
   /// <summary>单价数值</summary>
   public TextMeshProUGUI JiFen;
   public TextMeshProUGUI Count;
   /// <summary>合计数值（单价×数量）</summary>
   public TextMeshProUGUI 合计;
   /// <summary>标题栏上的招募积分余额</summary>
   public TextMeshProUGUI 积分;
   /// <summary>品质标签文字</summary>
   public TextMeshProUGUI 品质;
   public Button 最大;
   public Button 取消;
   public Image bg;
   public Image image;
   public Button DuiHuanButton;
   [NonSerialized] public PropType Type;
   public Button mask;
   /// <summary>标题栏右上角的关闭图标</summary>
   public Button 关闭;
   private int count = 1;
   public TextMeshProUGUI 职业;

   /// <summary>当前类型的单价，Type 未设置时返回 0</summary>
   private int 单价
   {
      get
      {
         if (Type == PropType.None || !ZhaoMuConfig.招募商店价格Dic.ContainsKey(Type))
         {
            return 0;
         }
         return ZhaoMuConfig.招募商店价格Dic[Type];
      }
   }

   public void DuiHuan()
   {
      if (PlayerData.S.招募积分 < 单价*count)
      {
         ObserverModuleManager.S.SendEvent("播放音效",音效Type.错误);
         ObserverModuleManager.S.SendEvent("SendUIToast","招募积分不足");
         return;
      }

      PlayerData.S.招募积分 -= 单价*count;
      ObserverModuleManager.S.SendEvent("播放音效",音效Type.成功);

      PlayerData.S.HeroDataDic[PropConfig.PropToHeroDic[Type]].元神+=count;
      ObserverModuleManager.S.SendEvent("SendUIToast","兑换成功");
      ObserverModuleManager.S.SendEvent("刷新招募界面");
      gameObject.SetActive(false);
   }

   private void Start()
   {
      if (Jia != null)
      {
         Jia.onClick.AddListener(() =>
         {
            count++;
            刷新价格();
         });
      }

      if (Jian != null)
      {
         Jian.onClick.AddListener(() =>
         {
            count--;
            count=Math.Max(count,1);
            刷新价格();
         });
      }

      if (最大 != null)
      {
         最大.onClick.AddListener(() =>
         {
            count = 单价 > 0 ? Math.Max(PlayerData.S.招募积分 / 单价, 1) : 1;
            刷新价格();
         });
      }

      if (DuiHuanButton != null)
      {
         DuiHuanButton.onClick.AddListener(() =>
         {
            DuiHuan();
         });
      }

      if (取消 != null)
      {
         取消.onClick.AddListener(() =>
         {
            gameObject.SetActive(false);
         });
      }

      if (mask != null)
      {
         mask.onClick.AddListener(() =>
         {
            gameObject.SetActive(false);
         });
      }

      if (关闭 != null)
      {
         关闭.onClick.AddListener(() =>
         {
            gameObject.SetActive(false);
         });
      }
   }

   private void OnEnable()
   {
      count = 1;
      刷新积分();
      刷新价格();
   }

   /// <summary>刷新数量/单价/合计三个数值</summary>
   private void 刷新价格()
   {
      if (Count != null) Count.text = count.ToString();
      if (JiFen != null) JiFen.text = 单价.ToString();
      if (合计 != null) 合计.text = (单价 * count).ToString("N0");
   }

   private void 刷新积分()
   {
      if (积分 != null) 积分.text = PlayerData.S.招募积分.ToString("N0");
   }

   public void SetItem()
   {
      string 英雄名 = HeroConfig.多语言HeroNameDic[PropConfig.PropToHeroDic[Type]];
      职业.text=HeroConfig.Get多语言职业(HeroConfig.HeroZhiYeDic[PropConfig.PropToHeroDic[Type]].zhiYeType);
      Name.text=英雄名;
      if (名字底 != null)
      {
         名字底.text=英雄名;
      }
      Description.text=HeroConfig.多语言HeroDescDic[PropConfig.PropToHeroDic[Type]];
      image.sprite = ResourcesConfig.GetHeroSprite(PropConfig.PropToHeroDic[Type]);
      if (品质 != null)
      {
         品质.text = PropConfig.多语言QualityNameDic[PropConfig.GetProp品质(Type)];
      }
      count = 1;
      刷新积分();
      刷新价格();
      switch (PropConfig.GetProp品质(Type))
      {
         case QualityType.黄品:
            bg.sprite = ResourcesConfig.道具背景框白;
            break;
         case QualityType.玄品:
            bg.sprite = ResourcesConfig.道具背景框绿;
            break;
         case QualityType.地品:
            bg.sprite = ResourcesConfig.道具背景框蓝;
            break;
         case QualityType.天品:
            bg.sprite = ResourcesConfig.道具背景框紫;
            break;
         case QualityType.宇品:
            bg.sprite = ResourcesConfig.道具背景框橙;
            break;
         case QualityType.宙品:
            bg.sprite = ResourcesConfig.道具背景框粉;
            break;
         case QualityType.洪品:
            bg.sprite = ResourcesConfig.道具背景框红;
            break;
         case QualityType.荒品:
            bg.sprite = ResourcesConfig.道具背景框彩;
            break;
      }
   }
}
