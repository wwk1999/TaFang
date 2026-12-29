using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using UnityEngine;
using UnityEngine.UI;

public class 自动种植详情弹窗 : MonoBehaviour
{
   public GameObject 灵植Content;
   public GameObject 催生肥Content;
   public GameObject 增产肥Content;
   public GameObject 异化肥Content;
   public GameObject 延时肥Content;
   public Button maskButton;
   public Button 种植Button;
   public Button 关闭按钮;
   public Image[] 肥料行图标;

   private const string 灵植预制体 = "Prefabs/Window/灵植园/自动种植灵植item";
   private const string 催生肥预制体 = "Prefabs/Window/灵植园/自动种植催生肥item";
   private const string 增产肥预制体 = "Prefabs/Window/灵植园/自动种植增产肥item";
   private const string 异化肥预制体 = "Prefabs/Window/灵植园/自动种植异化肥item";
   private const string 延时肥预制体 = "Prefabs/Window/灵植园/自动种植延时肥item";

   private void OnEnable()
   {
      //生成所有的item
      Show灵植();
      Show催生肥();
      Show增产肥();
      Show异化肥();
      Show延时肥();
   }

   private void Start()
   {
      初始化肥料行图标();

      maskButton.onClick.AddListener(() =>
      {
         gameObject.SetActive(false);
      });
      关闭按钮.onClick.AddListener(() => gameObject.SetActive(false));
      种植Button.onClick.AddListener(() =>
      {
         if (PlayerData.S.自动种植灵植 == 灵植Type.None)
         {
            ObserverModuleManager.S.SendEvent("SendUIToast", "请先选择自动种植的灵植");
            return;
         }

         int 已种数量 = StoreController.S.一键自动种植(out int 空地数量);
         if (空地数量 <= 0)
         {
            ObserverModuleManager.S.SendEvent("SendUIToast", "没有空余土地");
            return;
         }
         if (已种数量 <= 0)
         {
            ObserverModuleManager.S.SendEvent("SendUIToast", "种子数量不足");
            return;
         }

         ObserverModuleManager.S.SendEvent("刷新灵植园");
         ObserverModuleManager.S.SendEvent("SendUIToast", "已自动种植 " + 已种数量 + " 株");
      });
   }

   private static void 清空(GameObject content)
   {
      foreach (Transform item in content.transform)
      {
         Destroy(item.gameObject);
      }
   }

   /// <summary>四行肥料抬头图标沿用旧版肥料图标（取宙品那档）</summary>
   private void 初始化肥料行图标()
   {
      if (肥料行图标 == null) return;
      var 类型 = new[] { 肥料Type.提速, 肥料Type.增产, 肥料Type.异化, 肥料Type.延时 };
      for (int i = 0; i < 肥料行图标.Length && i < 类型.Length; i++)
      {
         if (肥料行图标[i] != null) 肥料行图标[i].sprite = ResourcesConfig.Get肥料Icon(类型[i], QualityType.宙品);
      }
   }

   private void Show灵植()
   {
      清空(灵植Content);
      foreach (灵植Type type in Enum.GetValues(typeof(灵植Type)))
      {
         if (type == 灵植Type.None) continue;
         var item = Instantiate(Resources.Load<GameObject>(灵植预制体), 灵植Content.transform)
            .GetComponent<自动种植灵植item>();
         item.灵植Type = type;
         item.SetItem();
      }
   }

   private void Show催生肥()
   {
      清空(催生肥Content);
      for (int i = (int)QualityType.黄品; i <= (int)QualityType.荒品; i++)
      {
         var item = Instantiate(Resources.Load<GameObject>(催生肥预制体), 催生肥Content.transform)
            .GetComponent<自动种植催生肥item>();
         item.QualityType = (QualityType)i;
         item.SetItem();
      }
   }

   private void Show增产肥()
   {
      清空(增产肥Content);
      for (int i = (int)QualityType.黄品; i <= (int)QualityType.荒品; i++)
      {
         var item = Instantiate(Resources.Load<GameObject>(增产肥预制体), 增产肥Content.transform)
            .GetComponent<自动种植增产肥item>();
         item.QualityType = (QualityType)i;
         item.SetItem();
      }
   }

   private void Show异化肥()
   {
      清空(异化肥Content);
      for (int i = (int)QualityType.黄品; i <= (int)QualityType.荒品; i++)
      {
         var item = Instantiate(Resources.Load<GameObject>(异化肥预制体), 异化肥Content.transform)
            .GetComponent<自动种植异化肥item>();
         item.QualityType = (QualityType)i;
         item.SetItem();
      }
   }

   private void Show延时肥()
   {
      清空(延时肥Content);
      for (int i = (int)QualityType.黄品; i <= (int)QualityType.荒品; i++)
      {
         var item = Instantiate(Resources.Load<GameObject>(延时肥预制体), 延时肥Content.transform)
            .GetComponent<自动种植延时肥item>();
         item.QualityType = (QualityType)i;
         item.SetItem();
      }
   }
}
