using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ZhaoMuWindow : MonoBehaviour
{
   public Button 概率按钮;
   public GameObject 概率弹窗;
   public Button 普通招募按钮;
   public Button 高级招募按钮;
   public Button 退出按钮;
   public Button 一次按钮;
   public Button 十次按钮;
   public Button 全部按钮;
   public GameObject 一次选中底;
   public GameObject 十次选中底;
   public GameObject 全部选中底;
   public Button 返回领主府按钮;
   public Button 详情按钮;
   public TextMeshProUGUI NormalCount;
   public TextMeshProUGUI 当前NormalCount;
   public TextMeshProUGUI GaoJiCount;
   public TextMeshProUGUI 当前GaoJiCount;
   public Image 普通品质标签;
   public Image 高级品质标签;
   public Sprite 默认品质标签;
   public Sprite 荒品品质标签;
   public 招募成功弹窗 招募成功弹窗;
   public GameObject 商店Content;
   public 招募商店兑换弹窗 招募商店兑换窗口;

   public TextMeshProUGUI 积分;
   public void ResetCount()
   {
      更新招募次数选中态();
      刷新最高品质();
      积分.text=PlayerData.S.招募积分.ToString();
      当前NormalCount.text = PlayerData.S.PropListDic[PropType.招募卷].ToString();
      当前GaoJiCount.text = PlayerData.S.PropListDic[PropType.高级招募卷].ToString();
      if (PlayerData.S.是否招募所有)
      {
         NormalCount.text = PlayerData.S.PropListDic[PropType.招募卷].ToString();
         GaoJiCount.text = PlayerData.S.PropListDic[PropType.高级招募卷].ToString();
      }
      else
      {
         if (PlayerData.S.是否招募十次)
         {
            NormalCount.text = "10";
            GaoJiCount.text = "10";
         }
         else
         {
            NormalCount.text = "1";
            GaoJiCount.text = "1";
         }
      }
   }

   /// <summary>三个招募次数按钮互斥选中，选中项显示金底常亮</summary>
   private void 更新招募次数选中态()
   {
      bool 全部 = PlayerData.S.是否招募所有;
      bool 十次 = !全部 && PlayerData.S.是否招募十次;
      if (一次选中底 != null) 一次选中底.SetActive(!全部 && !十次);
      if (十次选中底 != null) 十次选中底.SetActive(十次);
      if (全部选中底 != null) 全部选中底.SetActive(全部);
   }

   private void 选择招募次数(bool 十次, bool 全部)
   {
      PlayerData.S.是否招募十次 = 十次;
      PlayerData.S.是否招募所有 = 全部;
      ObserverModuleManager.S.SendEvent("播放音效",音效Type.Toggle);
      ResetCount();
   }

   /// <summary>按聚贤阁当前等级的概率表取最高品质，刷新两张招募卡的品质文字与标签底</summary>
   private void 刷新最高品质()
   {
      var 配置 = 道场Config.聚贤阁配置[PlayerData.S.建筑等级Dic[建筑Type.聚贤阁]];
      QualityType 普通品质 = 取最高品质(配置.普通招募概率);
      QualityType 高级品质 = 取最高品质(配置.高级招募概率);
      应用品质标签(普通品质标签, 普通品质);
      应用品质标签(高级品质标签, 高级品质);
   }

   private static QualityType 取最高品质(List<float> 概率)
   {
      int 最高 = 0;
      for (int i = 0; i < 概率.Count; i++)
      {
         if (概率[i] > 0) 最高 = i;
      }
      return (QualityType)(最高 + 1);
   }

   private void 应用品质标签(Image 标签, QualityType 品质)
   {
      if (标签 == null) return;
      标签.sprite = 品质 == QualityType.荒品 && 荒品品质标签 != null ? 荒品品质标签 : 默认品质标签;
   }

   public void ShowShangDian()
   {
      foreach (Transform item in 商店Content.transform)
      {
         Destroy(item.gameObject);
      }

      foreach (var item in HeroConfig.HeroQualityDic)
      {
         if (item.Key == HeroType.None)
         {
            continue;
         }
         var ShangDianItem = Instantiate(Resources.Load("Prefabs/Window/招募商店item"),商店Content.transform).GetComponent<招募商店item>();
         ShangDianItem.type = HeroConfig.HeroToPropDic[item.Key];
         ShangDianItem.招募商店兑换窗口 = 招募商店兑换窗口;
         ShangDianItem.SetItem();
      }
   }

   private void OnEnable()
   {
      ResetCount();
   }

   /// <summary>
   /// 弹窗不能裸 SetActive：后台战斗场景 additive 加载后 Overlay Canvas 全局排序缓存可能不重建，
   /// 弹窗会被压在战斗 UI 底下（逻辑照跑但看不见），必须走排序刷新
   /// </summary>
   private void 显示弹窗(GameObject window)
   {
      window.SetActive(true);
      WindowController.强制刷新画布排序(window);
   }

   public void 刷新招募界面(object[] obj)
   {
      ResetCount();
   }

   private void OnDestroy()
   {
      ObserverModuleManager.S.UnRegisterEvent("刷新招募界面",刷新招募界面);
   }
   public IEnumerator 招募所有Toast(Dictionary<PropType, int> list)
   {
      foreach (var item in list)
      {
         ObserverModuleManager.S.SendEvent("SendUIToast",PropConfig.Get多语言PropName(item.Key),PropConfig.GetProp品质(item.Key),item.Value);
         yield return new WaitForSeconds(0.1f);
      }
   }

   private void Update()
   {
      if (Input.GetKeyDown(KeyCode.Escape))
      {
         if (招募成功弹窗.gameObject.activeSelf)
         {
            招募成功弹窗.gameObject.SetActive(false);
         }
         else if (招募商店兑换窗口.gameObject.activeSelf)
         {
            招募商店兑换窗口.gameObject.SetActive(false);
         }
         else if (概率弹窗.gameObject.activeSelf)
         {
            概率弹窗.gameObject.SetActive(false);
         }
         else
         {
            gameObject.SetActive(false);
         }
      }
   }

   private void Start()
   {
      ObserverModuleManager.S.RegisterEvent("刷新招募界面",刷新招募界面);
      ShowShangDian();
      if (概率按钮 != null)
      {
         概率按钮.onClick.AddListener(() =>
         {
            显示弹窗(概率弹窗);
         });
      }
      if (详情按钮 != null)
      {
         详情按钮.onClick.AddListener(() =>
         {
            显示弹窗(概率弹窗);
         });
      }
      一次按钮.onClick.AddListener(() => 选择招募次数(false, false));
      十次按钮.onClick.AddListener(() => 选择招募次数(true, false));
      全部按钮.onClick.AddListener(() => 选择招募次数(false, true));
      退出按钮.onClick.AddListener(() =>
      {
         gameObject.SetActive(false);
      });
      返回领主府按钮.onClick.AddListener(() =>
      {
         gameObject.SetActive(false);
         if (WindowController.S.领主府Window != null)
         {
            WindowController.S.领主府Window.SetActive(true);
            WindowController.强制刷新画布排序(WindowController.S.领主府Window);
         }
      });
      高级招募按钮.onClick.AddListener(() =>
      {
         if (PlayerData.S.是否招募所有)
         {
            Dictionary<PropType,int> 招募列表 = new Dictionary<PropType,int>();
            for (int i = 0; i < PlayerData.S.PropListDic[PropType.高级招募卷]; i++)
            {
               PropType heroType=ZhaoMuConfig.GaoJiZhaoMu();
               if (招募列表.ContainsKey(heroType))
               {
                  招募列表[heroType]++;
               }
               else
               {
                  招募列表[heroType] = 1;
               }
            }
            StartCoroutine(招募所有Toast(招募列表));
            foreach (var item in 招募列表)
            {
               PlayerData.S.HeroDataDic[PropConfig.PropToHeroDic[item.Key]].元神 += item.Value;   
            }
            PlayerData.S.招募积分 += 5*(int)PlayerData.S.PropListDic[PropType.高级招募卷];
            PlayerData.S.PropListDic[PropType.高级招募卷] = 0;
            ResetCount();
            PlayerData.S.任务完成字典[任务Type.招募] = true;
            return;
         }
         
         招募成功弹窗.IsGaoJi = true;
         if (!PlayerData.S.是否招募十次)
         {
            if (PlayerData.S.PropListDic[PropType.高级招募卷] < 1)
            {
               ObserverModuleManager.S.SendEvent("播放音效",音效Type.错误);
               ObserverModuleManager.S.SendEvent("SendUIToast","招募卷数量不足");
               return;
            }
            PlayerData.S.PropListDic[PropType.高级招募卷]--;
            PlayerData.S.招募积分 += 5;

            招募成功弹窗.Is10 = false;
            PropType propType = ZhaoMuConfig.GaoJiZhaoMu();
            招募成功弹窗.Item1Type = propType;
            显示弹窗(招募成功弹窗.gameObject);
         }
         else
         {
            if (PlayerData.S.PropListDic[PropType.高级招募卷] < 10)
            {
               ObserverModuleManager.S.SendEvent("播放音效",音效Type.错误);
               ObserverModuleManager.S.SendEvent("SendUIToast","招募卷数量不足");
               return;
            }
            PlayerData.S.PropListDic[PropType.高级招募卷]-=10;
            PlayerData.S.招募积分 += 50;
            招募成功弹窗.Is10 = true;
            招募成功弹窗.list.Clear();
            for (int i = 0; i < 10; i++)
            {
               招募成功弹窗.list[i]=ZhaoMuConfig.GaoJiZhaoMu();
            }
            显示弹窗(招募成功弹窗.gameObject);
         }

         ResetCount();
         PlayerData.S.任务完成字典[任务Type.招募] = true;
         ObserverModuleManager.S.SendEvent("刷新任务栏");

      });
      
      
      普通招募按钮.onClick.AddListener(() =>
      {
         if (PlayerData.S.是否招募所有)
         {
            Dictionary<PropType,int> 招募列表 = new Dictionary<PropType,int>();
            for (int i = 0; i < PlayerData.S.PropListDic[PropType.招募卷]; i++)
            {
               PropType heroType=ZhaoMuConfig.NormalZhaoMu();
               if (招募列表.ContainsKey(heroType))
               {
                  招募列表[heroType]++;
               }
               else
               {
                  招募列表[heroType] = 1;
               }
            }
            StartCoroutine(招募所有Toast(招募列表));
            foreach (var item in 招募列表)
            {
               PlayerData.S.HeroDataDic[PropConfig.PropToHeroDic[item.Key]].元神 += item.Value;   
            }
            PlayerData.S.招募积分 += (int)PlayerData.S.PropListDic[PropType.招募卷];
            PlayerData.S.PropListDic[PropType.招募卷] = 0;
            ResetCount();
            PlayerData.S.任务完成字典[任务Type.招募] = true;
            return;
         }
         if (PlayerData.S.PropListDic[PropType.招募卷] < 1)
         {
            ObserverModuleManager.S.SendEvent("播放音效",音效Type.错误);
            ObserverModuleManager.S.SendEvent("SendUIToast","招募卷数量不足");
            return;
         }
         招募成功弹窗.IsGaoJi = false;
         if (!PlayerData.S.是否招募十次)
         {
            招募成功弹窗.Is10 = false;
            PropType propType = ZhaoMuConfig.NormalZhaoMu();
            招募成功弹窗.Item1Type = propType;
            显示弹窗(招募成功弹窗.gameObject);
            PlayerData.S.招募积分++;
            PlayerData.S.PropListDic[PropType.招募卷]--;
         }
         else
         {
            if (PlayerData.S.PropListDic[PropType.招募卷] < 10)
            {
               ObserverModuleManager.S.SendEvent("播放音效",音效Type.错误);

               ObserverModuleManager.S.SendEvent("SendUIToast","招募卷数量不足");
               return;
            }
            PlayerData.S.PropListDic[PropType.招募卷]-=10;
            招募成功弹窗.Is10 = true;
            招募成功弹窗.list.Clear();
            for (int i = 0; i < 10; i++)
            {
               招募成功弹窗.list[i]=ZhaoMuConfig.NormalZhaoMu();
            }
            显示弹窗(招募成功弹窗.gameObject);
            PlayerData.S.招募积分+=10;
         }
         ResetCount();
         PlayerData.S.任务完成字典[任务Type.招募] = true;
         ObserverModuleManager.S.SendEvent("刷新任务栏");

      });
   }
}
