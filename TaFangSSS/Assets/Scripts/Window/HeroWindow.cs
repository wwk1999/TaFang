using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using Button = UnityEngine.UI.Button;
using Image = UnityEngine.UI.Image;

public class HeroWindow : MonoBehaviour
{
   public Button 详情Button;
   public GameObject 详情界面;
   public 功法装备弹窗 功法装备弹窗;
   public GameObject 对话框;
   public TextMeshProUGUI 对话框Text;
   public Button 引导Button;
   public GameObject 引导小手;
   public Transform 拖动trans;
   public 功法选择弹窗 功法选择弹窗;
   public 功法确认装备弹窗 功法确认装备弹窗;
   public Button ExitButton;
   public GameObject HeroPanelContent;
   public Button JiBanButton;
   public Button ShouJiButton;
   public TextMeshProUGUI 暴击伤害Text;
   public GameObject HeroListContent;
   [NonSerialized]public Dictionary<HeroType,KaPaiItem> HeroList = new Dictionary<HeroType, KaPaiItem>();
   public Image 鼠标Image;
   public RectTransform canvasRectTransform;
   public ScrollRect  ScrollView;
   public 英雄详情弹窗 英雄详情弹窗;
   public 英雄详情界面 英雄详情界面;
   public Button 英雄详情Button;
   public Button 上一页Button;
   public Button 下一页Button;
   public Image 上一页Image;
   public Image 下一页Image;
   public TextMeshProUGUI 当前页Text;
   public TextMeshProUGUI 总页数Text;
   public Sprite 上一页常态;
   public Sprite 上一页禁用;
   public Sprite 下一页常态;
   public Sprite 下一页禁用;
   private const int 每页英雄数量 = 15;
   private int 当前页 = 1;
   private static readonly float[] 卡片列X = { 0, 365, 731, 1096, 1462 };
   private static readonly float[] 卡片行Y = { 0, -145, -290 };
   private int 引导count = 0;
   
   public void 交换英雄(object[] obj)
   {
      HeroWindowController.S.IsDrag = false;
      HeroWindowController.S.IsJiaoHuan = false;
      ResetHeroPanel();
      List<HeroType> list = new List<HeroType>();
      list=(List<HeroType>)obj[0];
      foreach (var item in list)
      {
         if (item != HeroType.None)
         {
             HeroList[item].SetItem();
         }
      }

    
      SetHeroListOrder();
   }
   public void ResetHeroPanel()
   {
      foreach (Transform item in HeroPanelContent.transform)
      {
         Destroy(item.gameObject);
      }

      int count = 0;
      foreach (var item in PlayerData.S.出战英雄List[PlayerData.S.当前出战编队-1])
      {
         count++;
         var HeroItem=Instantiate(Resources.Load("Prefabs/Window/HeroItem"),HeroPanelContent.transform).GetComponent<HeroItem>();
         if (PlayerData.S.历史最高境界<(JingJieType)count)
         {
            HeroItem.IsSuo = true;
         }
         else
         {
            HeroItem.HeroType = item;
         }
         HeroItem.Index=count;
         HeroItem.SetItem();
      }
   }

   public void 显示英雄详情界面(object[] obj)
   {
      英雄详情界面.当前heroType = (HeroType)obj[0];
      英雄详情界面.gameObject.SetActive(true);
   }
   public void 英雄详情弹窗Show(object[] obj)
   {
      HeroType heroType = (HeroType)obj[0];
      英雄详情弹窗.HeroType=heroType;
      英雄详情弹窗.gameObject.SetActive(true);
   }

   public void 升星刷新(object[] obj)
   {
      HeroType heroType = (HeroType)obj[0];
      HeroList[heroType].SetItem();
      暴击伤害Text.text = 属性config.Get英雄暴击伤害增幅() + "%";
   }

   private void OnDestroy()
   {
      ObserverModuleManager.S.UnRegisterEvent("显示英雄界面",显示英雄界面);
      ObserverModuleManager.S.UnRegisterEvent("英雄详情界面",显示英雄详情界面);
      ObserverModuleManager.S.UnRegisterEvent("显示装备功法弹窗",显示装备功法弹窗);
      ObserverModuleManager.S.UnRegisterEvent("刷新英雄卡片功法",升星刷新);
      ObserverModuleManager.S.UnRegisterEvent("显示功法选择弹窗",显示功法选择弹窗);
      ObserverModuleManager.S.UnRegisterEvent("显示英雄功法确认弹窗",显示英雄功法确认弹窗);
      ObserverModuleManager.S.UnRegisterEvent("法则升级", 法则升级);
      ObserverModuleManager.S.UnRegisterEvent("升星刷新", 升星刷新);
      ObserverModuleManager.S.UnRegisterEvent("英雄详情弹窗",英雄详情弹窗Show);
   }

   public void 法则升级(object[] obj)
   {
      暴击伤害Text.text = 属性config.Get英雄暴击伤害增幅() + "%";
   }

   public void 显示英雄功法确认弹窗(object[] obj)
   {
      功法确认装备弹窗.heroType = (HeroType)obj[0];
      功法确认装备弹窗.gameObject.SetActive(true);
   }

   public void 显示功法选择弹窗(object[] obj)
   {
      功法选择弹窗.HeroType = (HeroType)obj[0];
      功法选择弹窗.gameObject.SetActive(true);
   }

   public void 显示装备功法弹窗(object[] obj)
   {
      功法装备弹窗.heroType = (HeroType)obj[0];
      功法装备弹窗.gameObject.SetActive(true);
   }

   public void 显示英雄界面(object[] obj)
   {
      英雄详情界面.当前heroType = (HeroType)obj[0];
      英雄详情界面.gameObject.SetActive(true);
      ObserverModuleManager.S.SendEvent("任务英雄界面",(int)obj[0]);
   }
   
   private void Start()
   {
      ObserverModuleManager.S.RegisterEvent("显示英雄界面",显示英雄界面);
      ObserverModuleManager.S.RegisterEvent("英雄详情界面",显示英雄详情界面);
      ObserverModuleManager.S.RegisterEvent("显示装备功法弹窗",显示装备功法弹窗);
      ObserverModuleManager.S.RegisterEvent("刷新英雄卡片功法",升星刷新);
      ObserverModuleManager.S.RegisterEvent("显示功法选择弹窗",显示功法选择弹窗);
      ObserverModuleManager.S.RegisterEvent("显示英雄功法确认弹窗",显示英雄功法确认弹窗);
      ObserverModuleManager.S.RegisterEvent("法则升级", 法则升级);
      ObserverModuleManager.S.RegisterEvent("升星刷新", 升星刷新);
      ObserverModuleManager.S.RegisterEvent("英雄详情弹窗",英雄详情弹窗Show);
      var s = HeroWindowController.S;
      详情Button.onClick.AddListener(() =>
      {
         详情界面.SetActive(true);
      });
      英雄详情Button.onClick.AddListener(() =>
      {
         HeroType heroType = HeroType.丹童;
         foreach (var item in PlayerData.S.出战英雄List[PlayerData.S.当前出战编队-1])
         {
            if (item == HeroType.None) continue;
            heroType = item;
            break;
         }
         英雄详情界面.当前heroType = heroType;
         英雄详情界面.gameObject.SetActive(true);
      });
      上一页Button.onClick.AddListener(() =>
      {
         当前页--;
         刷新英雄分页();
      });
      下一页Button.onClick.AddListener(() =>
      {
         当前页++;
         刷新英雄分页();
      });
      ExitButton.onClick.AddListener(() =>
      {
         gameObject.SetActive(false);
      });
      引导Button.onClick.AddListener(() =>
      {
         if (引导count == 0)
         {
             对话框.transform.localPosition = 拖动trans.localPosition;
             对话框Text.text = "先长按一段时间,然后拖动英雄到备战栏上就出战成功了。";
             引导小手.gameObject.SetActive(true);
             引导Button.gameObject.SetActive(false);
         }else if (引导count == 1)
         {
            对话框.gameObject.SetActive(false);
            gameObject.SetActive(false);
         }
        
      });
      ObserverModuleManager.S.RegisterEvent("交换英雄",交换英雄);
      if (PlayerData.S.是否首次进入英雄界面)
      {
         ObserverModuleManager.S.SendEvent("剧情对话",50,新手对话Type.英雄界面);
      }
   }

   private void Update()
   {
      if (Input.GetKeyDown(KeyCode.Escape))
      {
         if (功法选择弹窗.gameObject.activeSelf)
         {
            功法选择弹窗.gameObject.SetActive(false);
         }
         else if (功法装备弹窗.gameObject.activeSelf)
         {
            功法装备弹窗.gameObject.SetActive(false);
         }
         else if (功法确认装备弹窗.gameObject.activeSelf)
         {
            功法确认装备弹窗.gameObject.SetActive(false);
         }
         else if (英雄详情界面.gameObject.activeSelf)
         {
            英雄详情界面.gameObject.SetActive(false);
         }
         else
         {
            gameObject.SetActive(false);
         }
      }
      
      
      if (HeroWindowController.S.IsDrag)
      {
         Vector2 localPoint;
         bool isInside = RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRectTransform, 
            Input.mousePosition, 
            null,
            out localPoint
         );
         鼠标Image.gameObject.SetActive(true);
         鼠标Image.sprite = ResourcesConfig.Get英雄平台Sprite(HeroWindowController.S.DragHero);
         鼠标Image.rectTransform.localPosition = localPoint;
      }
      else
      {
         鼠标Image.gameObject.SetActive(false);
      }
   }

   public void SetHeroListOrder()
   {
      foreach (var item in HeroList)
      {
         item.Value.gameObject.transform.SetAsLastSibling();
      }

      foreach (var item in PlayerData.S.出战英雄List[PlayerData.S.当前出战编队-1])
      {
         if (item != HeroType.None && HeroList.TryGetValue(item, out var card))
         {
            card.gameObject.transform.SetAsFirstSibling();
         }
      }
      刷新英雄分页();
   }

   private void 刷新英雄分页()
   {
      Transform content = HeroListContent.transform;
      List<KaPaiItem> 卡片列表 = new List<KaPaiItem>();
      foreach (Transform 子节点 in content)
      {
         if (子节点.TryGetComponent(out KaPaiItem 卡片)) 卡片列表.Add(卡片);
      }

      int 页数 = Mathf.Max(1, Mathf.CeilToInt(卡片列表.Count / (float)每页英雄数量));
      当前页 = Mathf.Clamp(当前页, 1, 页数);
      int 起始序号 = (当前页 - 1) * 每页英雄数量;
      for (int i = 0; i < 卡片列表.Count; i++)
      {
         KaPaiItem 卡片 = 卡片列表[i];
         int 页内序号 = i - 起始序号;
         bool 显示 = 页内序号 >= 0 && 页内序号 < 每页英雄数量;
         卡片.gameObject.SetActive(显示);
         if (!显示) continue;
         RectTransform rect = (RectTransform)卡片.transform;
         rect.anchoredPosition = new Vector2(卡片列X[页内序号 % 5], 卡片行Y[页内序号 / 5]);
      }

      当前页Text.text = 当前页.ToString();
      总页数Text.text = 页数.ToString();
      设置翻页按钮(上一页Button, 上一页Image, 上一页常态, 上一页禁用, 当前页 > 1);
      设置翻页按钮(下一页Button, 下一页Image, 下一页常态, 下一页禁用, 当前页 < 页数);
   }

   private static void 设置翻页按钮(Button button, Image image, Sprite 常态, Sprite 禁用, bool 可用)
   {
      button.interactable = 可用;
      image.sprite = 可用 ? 常态 : 禁用;
      UI提亮 提亮 = button.GetComponent<UI提亮>();
      if (提亮 != null) 提亮.enabled = 可用;
   }

   public void ShowHeroList()
   {
      // Destroy 要等到帧末才生效，同一帧内重复调用会叠出第二套卡片，这里先脱离子节点再销毁
      for (int i = HeroListContent.transform.childCount - 1; i >= 0; i--)
      {
         Transform 旧卡片 = HeroListContent.transform.GetChild(i);
         旧卡片.gameObject.SetActive(false);
         旧卡片.SetParent(null, false);
         Destroy(旧卡片.gameObject);
      }

      当前页 = 1;
      HeroList.Clear();
      GameObject 卡片预制体 = Resources.Load<GameObject>("Prefabs/Window/KaPaiItem");
      foreach (var item in HeroConfig.HeroNameDic)
      {
         var kapaiItem = Instantiate(卡片预制体, HeroListContent.transform).GetComponent<KaPaiItem>();
         kapaiItem.heroType = item.Key;
         kapaiItem.SetItem();
         HeroList.Add(kapaiItem.heroType, kapaiItem);
      }

      SetHeroListOrder();
   }

   private void OnEnable()
   {
      ExitButton.gameObject.SetActive(true);
     
      暴击伤害Text.text = 属性config.Get英雄暴击伤害增幅() + "%";
      ShowHeroList();
      ResetHeroPanel();
   }
}
