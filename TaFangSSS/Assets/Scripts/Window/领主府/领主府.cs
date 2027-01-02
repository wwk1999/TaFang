using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class 领主府 : MonoBehaviour
{
   public Button 招募设置Button;
   public GameObject 招募设置界面;
   
   public Button 详情Button;
   public GameObject 详情界面;
   public Button 退出按钮;
   private bool 显示供奉 = true;
   public Button 供奉按钮;
   public Button 建筑按钮;
   // 新稿页签：选中态只留金色底板，未选中的页签才显示左侧花饰
   public GameObject 供奉图标;
   public GameObject 建筑图标;
   
   //供奉界面
   public TextMeshProUGUI 当前供奉个数;
   public TextMeshProUGUI 当前最大供奉个数;
   public TextMeshProUGUI 当前供奉申请个数;
   public TextMeshProUGUI 当前最大供奉申请个数;
   public TextMeshProUGUI 当前供奉保留个数;
   public TextMeshProUGUI 当前最大供奉保留个数;
  
   public GameObject 当前供奉Content;
   public GameObject 供奉申请Content;
   public Button 申请列表Button;
   public Button 保留列表Button;
   public GameObject 供奉panel;
   // 两个 tab 的美术按状态各切一张（底图/文字图），切换时直接切显隐
   public GameObject 申请Tab选中底;
   public GameObject 申请Tab常态底;
   public GameObject 申请Tab文字选中;
   public GameObject 申请Tab文字常态;
   public GameObject 保留Tab选中底;
   public GameObject 保留Tab常态底;
   public GameObject 保留Tab文字选中;
   public GameObject 保留Tab文字常态;
   private bool 显示申请列表 = true;

   // 顶部导航的选中底（供奉/建筑各一张，跟着页面切显隐）
   public GameObject 供奉选中底;
   public GameObject 建筑选中底;

   // tab 上数量文字的两套颜色：选中页签浅色、未选中页签深色
   static readonly Color32 tab选中字色 = new Color32(255, 244, 215, 255);
   static readonly Color32 tab常态字色 = new Color32(64, 82, 75, 255);
   
   //建筑界面
   public RectTransform 矿石RectTransform;
   public RectTransform 玄铁RectTransform;
   public RectTransform 玉髓RectTransform;
   public RectTransform 功德RectTransform;
   
   public RectTransform 矿石数量RectTransform;
   public RectTransform 玄铁数量RectTransform;
   public RectTransform 玉髓数量RectTransform;
   public RectTransform 功德数量RectTransform;

   public GameObject 建筑panel;
   public TextMeshProUGUI 矿石速度;
   public TextMeshProUGUI 玄铁速度;
   public TextMeshProUGUI 玉髓速度;
   public TextMeshProUGUI 功德速度;
   public TextMeshProUGUI 矿石数量;
   public TextMeshProUGUI 玄铁数量;
   public TextMeshProUGUI 玉髓数量;
   public TextMeshProUGUI 功德数量;
   public TextMeshProUGUI 灵石数量;

   public GameObject 建筑列表;
   public TextMeshProUGUI 建筑名;
   public TextMeshProUGUI 建筑等级;
   // 聚贤阁两张概率表里的等级文字：0左当前 1右当前 2左升级后 3右升级后
   public TextMeshProUGUI[] 聚贤阁等级文字;
   public Image icon;
   public TextMeshProUGUI info;
   public GameObject 升级材料content;
   public Button 升级按钮;
   public TextMeshProUGUI 材料不足;

   // 本次刷新新建的材料条目（Destroy 延迟，不能按 childCount 排位）
   readonly List<RectTransform> 本次材料item = new List<RectTransform>();

   // 升级效果表（V06）：旧表节点整体收在 旧升级表 组里，只有 3 张新表以外的建筑才显示
   public Image 升级表底图;
   public GameObject 旧升级表;
   public GameObject 聚贤阁表;
   public GameObject 领主府表;
   public GameObject 灵植园表;
   // 聚贤阁两张概率表里的等级文字：0左当前 1右当前 2左升级后 3右升级后
   public TextMeshProUGUI[] 聚贤阁概率文字; // 0-3左当前 4-7左升级后 8-11右当前 12-15右升级后
   public TextMeshProUGUI[] 领主府等级文字; // 0左表头当前 1左表头升级后 2右表当前 3右表升级后
   public TextMeshProUGUI[] 领主府名额文字; // 0-3当前值 4-7升级后值
   public TextMeshProUGUI[] 领主府概率文字; // 0-3当前 4-7升级后
   public TextMeshProUGUI[] 灵植园等级文字; // 0当前表头 1升级后表头
   public TextMeshProUGUI[] 灵植园数值文字; // 0-2当前值 3-5升级后值
   // 矿场/玄铁洞/地脉/功德碑：灵植园同款单行表，只有一行产出速度
   public GameObject 产出表;
   public TextMeshProUGUI 产出表标题;
   public TextMeshProUGUI 产出行名;
   public TextMeshProUGUI 产出当前等级;
   public TextMeshProUGUI 产出升级后等级;
   public TextMeshProUGUI 产出当前值;
   public TextMeshProUGUI 产出升级后值;
   // 炼丹室/炼器室/灵兽坊：灵植园同款双行表
   public GameObject 双行表;
   public TextMeshProUGUI 双行表标题;
   public TextMeshProUGUI 双行名1;
   public TextMeshProUGUI 双行名2;
   public TextMeshProUGUI 双行当前等级;
   public TextMeshProUGUI 双行升级后等级;
   public TextMeshProUGUI 双行值1当前;
   public TextMeshProUGUI 双行值1升级后;
   public TextMeshProUGUI 双行值2当前;
   public TextMeshProUGUI 双行值2升级后;
   // 旧表（其它建筑）仍然用动态 item 往这两个容器里塞
   public GameObject 当前效果content;
   public GameObject 升级效果content;

   static readonly Color32 数值字色 = new Color32(27, 48, 45, 255);      // #1B302D
   static readonly Color32 提升字色 = new Color32(21, 117, 97, 255);     // #157561
   static readonly Color32 升级后字色 = new Color32(30, 85, 76, 255);    // #1E554C
   static readonly Color32 未列出字色 = new Color32(110, 118, 104, 255); // #6E7668

   private void OnEnable()
   {
      // 图集贴图被卸载/重载销毁后，下面的 ForceUpdateCanvases 补字会抛 MissingReferenceException
      字体图集修复.检查并修复();
      Show城主府();
      Canvas.ForceUpdateCanvases();
   }

   public void 显示供奉界面(object[] obj)
   {
      显示供奉 = true;
      Show城主府();
   }
   public void 显示建筑界面(object[] obj)
   {
      显示供奉 = false;
      Show城主府();
   }
   public void 刷新城主府(object[] obj)
   {
      Show城主府();
   }

   private void OnDestroy()
   {
      ObserverModuleManager.S.UnRegisterEvent("刷新",刷新城主府);
      ObserverModuleManager.S.UnRegisterEvent("刷新领主府",刷新城主府);
      ObserverModuleManager.S.UnRegisterEvent("显示供奉界面",显示供奉界面);
      ObserverModuleManager.S.UnRegisterEvent("显示建筑界面",显示建筑界面);
   }

   private void Start()
   {
      ObserverModuleManager.S.RegisterEvent("显示供奉界面",显示供奉界面);
      ObserverModuleManager.S.RegisterEvent("显示建筑界面",显示建筑界面);

      ObserverModuleManager.S.RegisterEvent("刷新",刷新城主府);
      ObserverModuleManager.S.RegisterEvent("刷新领主府",刷新城主府);
      招募设置Button.onClick.AddListener(() =>
      {
         招募设置界面.gameObject.SetActive(true);
      });
      详情Button.onClick.AddListener(() =>
      {
         详情界面.SetActive(true);
      });
      if (PlayerData.S.是否首次进入领主府)
      {
         ObserverModuleManager.S.SendEvent("剧情对话",300,新手对话Type.领主府);
         PlayerData.S.是否首次进入领主府 = false;
      }
      退出按钮.onClick.AddListener(() =>
      {
         gameObject.SetActive(false);
      });
     
      供奉按钮.onClick.AddListener(() =>
      {
         显示供奉 = true;
         Show城主府();
      });
      建筑按钮.onClick.AddListener(() =>
      {
         显示供奉 = false;
         HeroWindowController.S.当前显示建筑Type = 建筑Type.领主府;
         Show城主府();
      });
      升级按钮.onClick.AddListener(() =>
      {
         float 需要灵石 = 0;
         float 需要矿石 = 0;
         float 需要玄铁 = 0;
         float 需要玉髓 = 0;
         switch (HeroWindowController.S.当前显示建筑Type)
         {
            case 建筑Type.矿场:
               if (!道场Config.矿场配置.ContainsKey(PlayerData.S.建筑等级Dic[HeroWindowController.S.当前显示建筑Type ]+ 2))
               {
                  ObserverModuleManager.S.SendEvent("SendUIToast","已达最高等级");
                  return;
               }
               需要灵石 = 道场Config.矿场配置[PlayerData.S.建筑等级Dic[建筑Type.矿场]].升级需要灵石;
               需要矿石 = 道场Config.矿场配置[PlayerData.S.建筑等级Dic[建筑Type.矿场]].升级需要矿石;
               需要玄铁 = 道场Config.矿场配置[PlayerData.S.建筑等级Dic[建筑Type.矿场]].升级需要玄铁;
               需要玉髓 = 道场Config.矿场配置[PlayerData.S.建筑等级Dic[建筑Type.矿场]].升级需要玉髓;
               break;
            case 建筑Type.玄铁洞:
               if (!道场Config.玄铁洞配置.ContainsKey(PlayerData.S.建筑等级Dic[HeroWindowController.S.当前显示建筑Type ]+ 2))
               {
                  ObserverModuleManager.S.SendEvent("SendUIToast","已达最高等级");
                  return;
               }
               需要灵石 = 道场Config.玄铁洞配置[PlayerData.S.建筑等级Dic[建筑Type.玄铁洞]].升级需要灵石;
               需要矿石 = 道场Config.玄铁洞配置[PlayerData.S.建筑等级Dic[建筑Type.玄铁洞]].升级需要矿石;
               需要玄铁 = 道场Config.玄铁洞配置[PlayerData.S.建筑等级Dic[建筑Type.玄铁洞]].升级需要玄铁;
               需要玉髓 = 道场Config.玄铁洞配置[PlayerData.S.建筑等级Dic[建筑Type.玄铁洞]].升级需要玉髓;
               break;
            case 建筑Type.地脉:
               if (!道场Config.地脉配置.ContainsKey(PlayerData.S.建筑等级Dic[HeroWindowController.S.当前显示建筑Type ]+ 2))
               {
                  ObserverModuleManager.S.SendEvent("SendUIToast","已达最高等级");
                  return;
               }
               需要灵石 = 道场Config.地脉配置[PlayerData.S.建筑等级Dic[建筑Type.地脉]].升级需要灵石;
               需要矿石 = 道场Config.地脉配置[PlayerData.S.建筑等级Dic[建筑Type.地脉]].升级需要矿石;
               需要玄铁 = 道场Config.地脉配置[PlayerData.S.建筑等级Dic[建筑Type.地脉]].升级需要玄铁;
               需要玉髓 = 道场Config.地脉配置[PlayerData.S.建筑等级Dic[建筑Type.地脉]].升级需要玉髓;
               break;
            case 建筑Type.功德碑:
               if (!道场Config.功德碑配置.ContainsKey(PlayerData.S.建筑等级Dic[HeroWindowController.S.当前显示建筑Type ]+ 2))
               {
                  ObserverModuleManager.S.SendEvent("SendUIToast","已达最高等级");
                  return;
               }
               需要灵石 = 道场Config.功德碑配置[PlayerData.S.建筑等级Dic[建筑Type.功德碑]].升级需要灵石;
               需要矿石 = 道场Config.功德碑配置[PlayerData.S.建筑等级Dic[建筑Type.功德碑]].升级需要矿石;
               需要玄铁 = 道场Config.功德碑配置[PlayerData.S.建筑等级Dic[建筑Type.功德碑]].升级需要玄铁;
               需要玉髓 = 道场Config.功德碑配置[PlayerData.S.建筑等级Dic[建筑Type.功德碑]].升级需要玉髓;
               break;
            
            case 建筑Type.炼丹室:
               if (!道场Config.炼丹室配置.ContainsKey(PlayerData.S.建筑等级Dic[HeroWindowController.S.当前显示建筑Type ]+ 2))
               {
                  ObserverModuleManager.S.SendEvent("SendUIToast","已达最高等级");
                  return;
               }
               需要灵石 = 道场Config.炼丹室配置[PlayerData.S.建筑等级Dic[建筑Type.炼丹室]].升级需要灵石;
               需要矿石 = 道场Config.炼丹室配置[PlayerData.S.建筑等级Dic[建筑Type.炼丹室]].升级需要矿石;
               需要玄铁 = 道场Config.炼丹室配置[PlayerData.S.建筑等级Dic[建筑Type.炼丹室]].升级需要玄铁;
               需要玉髓 = 道场Config.炼丹室配置[PlayerData.S.建筑等级Dic[建筑Type.炼丹室]].升级需要玉髓;
               break;
            
            case 建筑Type.炼器室:
               if (!道场Config.炼器室配置.ContainsKey(PlayerData.S.建筑等级Dic[HeroWindowController.S.当前显示建筑Type ]+ 2))
               {
                  ObserverModuleManager.S.SendEvent("SendUIToast","已达最高等级");
                  return;
               }
               需要灵石 = 道场Config.炼器室配置[PlayerData.S.建筑等级Dic[建筑Type.炼器室]].升级需要灵石;
               需要矿石 = 道场Config.炼器室配置[PlayerData.S.建筑等级Dic[建筑Type.炼器室]].升级需要矿石;
               需要玄铁 = 道场Config.炼器室配置[PlayerData.S.建筑等级Dic[建筑Type.炼器室]].升级需要玄铁;
               需要玉髓 = 道场Config.炼器室配置[PlayerData.S.建筑等级Dic[建筑Type.炼器室]].升级需要玉髓;
               break;
            
            case 建筑Type.聚贤阁:
               if (!道场Config.聚贤阁配置.ContainsKey(PlayerData.S.建筑等级Dic[HeroWindowController.S.当前显示建筑Type ]+ 2))
               {
                  ObserverModuleManager.S.SendEvent("SendUIToast","已达最高等级");
                  return;
               }
               需要灵石 = 道场Config.聚贤阁配置[PlayerData.S.建筑等级Dic[建筑Type.聚贤阁]].升级需要灵石;
               需要矿石 = 道场Config.聚贤阁配置[PlayerData.S.建筑等级Dic[建筑Type.聚贤阁]].升级需要矿石;
               需要玄铁 = 道场Config.聚贤阁配置[PlayerData.S.建筑等级Dic[建筑Type.聚贤阁]].升级需要玄铁;
               需要玉髓 = 道场Config.聚贤阁配置[PlayerData.S.建筑等级Dic[建筑Type.聚贤阁]].升级需要玉髓;
               break;
            
            case 建筑Type.灵兽坊:
               if (!道场Config.灵兽坊配置.ContainsKey(PlayerData.S.建筑等级Dic[HeroWindowController.S.当前显示建筑Type ]+ 2))
               {
                  ObserverModuleManager.S.SendEvent("SendUIToast","已达最高等级");
                  return;
               }
               需要灵石 = 道场Config.灵兽坊配置[PlayerData.S.建筑等级Dic[建筑Type.灵兽坊]].升级需要灵石;
               需要矿石 = 道场Config.灵兽坊配置[PlayerData.S.建筑等级Dic[建筑Type.灵兽坊]].升级需要矿石;
               需要玄铁 = 道场Config.灵兽坊配置[PlayerData.S.建筑等级Dic[建筑Type.灵兽坊]].升级需要玄铁;
               需要玉髓 = 道场Config.灵兽坊配置[PlayerData.S.建筑等级Dic[建筑Type.灵兽坊]].升级需要玉髓;
               break;
            
            
            case 建筑Type.灵植园:
               if (!道场Config.灵植园配置.ContainsKey(PlayerData.S.建筑等级Dic[HeroWindowController.S.当前显示建筑Type ]+ 2))
               {
                  ObserverModuleManager.S.SendEvent("SendUIToast","已达最高等级");
                  return;
               }
               需要灵石 = 道场Config.灵植园配置[PlayerData.S.建筑等级Dic[建筑Type.灵植园]].升级需要灵石;
               需要矿石 = 道场Config.灵植园配置[PlayerData.S.建筑等级Dic[建筑Type.灵植园]].升级需要矿石;
               需要玄铁 = 道场Config.灵植园配置[PlayerData.S.建筑等级Dic[建筑Type.灵植园]].升级需要玄铁;
               需要玉髓 = 道场Config.灵植园配置[PlayerData.S.建筑等级Dic[建筑Type.灵植园]].升级需要玉髓;
               break;
            
            
            case 建筑Type.坊市:
               if (!道场Config.坊市配置.ContainsKey(PlayerData.S.建筑等级Dic[HeroWindowController.S.当前显示建筑Type]+2))
               {
                  ObserverModuleManager.S.SendEvent("SendUIToast","已达最高等级");
                  return;
               }
               需要灵石 = 道场Config.坊市配置[PlayerData.S.建筑等级Dic[建筑Type.坊市]].升级需要灵石;
               需要矿石 = 道场Config.坊市配置[PlayerData.S.建筑等级Dic[建筑Type.坊市]].升级需要矿石;
               需要玄铁 = 道场Config.坊市配置[PlayerData.S.建筑等级Dic[建筑Type.坊市]].升级需要玄铁;
               需要玉髓 = 道场Config.坊市配置[PlayerData.S.建筑等级Dic[建筑Type.坊市]].升级需要玉髓;
               break;
            
            case 建筑Type.领主府:
               if (!道场Config.领主府配置.ContainsKey(PlayerData.S.建筑等级Dic[HeroWindowController.S.当前显示建筑Type ]+ 2))
               {
                  ObserverModuleManager.S.SendEvent("SendUIToast","已达最高等级");
                  return;
               }
               需要灵石 = 道场Config.领主府配置[PlayerData.S.建筑等级Dic[建筑Type.领主府]].升级需要灵石;
               需要矿石 = 道场Config.领主府配置[PlayerData.S.建筑等级Dic[建筑Type.领主府]].升级需要矿石;
               需要玄铁 = 道场Config.领主府配置[PlayerData.S.建筑等级Dic[建筑Type.领主府]].升级需要玄铁;
               需要玉髓 = 道场Config.领主府配置[PlayerData.S.建筑等级Dic[建筑Type.领主府]].升级需要玉髓;
               break;

            case 建筑Type.仙女阁:
               if (!道场Config.仙女殿配置.ContainsKey(PlayerData.S.建筑等级Dic[HeroWindowController.S.当前显示建筑Type ]+ 2))
               {
                  ObserverModuleManager.S.SendEvent("SendUIToast","已达最高等级");
                  return;
               }
               需要灵石 = 道场Config.仙女殿配置[PlayerData.S.建筑等级Dic[建筑Type.仙女阁]].升级需要灵石;
               需要矿石 = 道场Config.仙女殿配置[PlayerData.S.建筑等级Dic[建筑Type.仙女阁]].升级需要矿石;
               需要玄铁 = 道场Config.仙女殿配置[PlayerData.S.建筑等级Dic[建筑Type.仙女阁]].升级需要玄铁;
               需要玉髓 = 道场Config.仙女殿配置[PlayerData.S.建筑等级Dic[建筑Type.仙女阁]].升级需要玉髓;
               break;
         }

         if (PlayerData.S.PropListDic[PropType.灵石] < 需要灵石)
         {
            ObserverModuleManager.S.SendEvent("SendUIToast","灵石不足");
            return;
         }
         if (PlayerData.S.PropListDic[PropType.矿石] < 需要矿石)
         {
            ObserverModuleManager.S.SendEvent("SendUIToast","矿石不足");
            return;
         }
         if (PlayerData.S.PropListDic[PropType.玄铁] < 需要玄铁)
         {
            ObserverModuleManager.S.SendEvent("SendUIToast","玄铁不足");
            return;
         }
         if (PlayerData.S.PropListDic[PropType.玉髓] < 需要玉髓)
         {
            ObserverModuleManager.S.SendEvent("SendUIToast","玉髓不足");
            return;
         }

         PlayerData.S.PropListDic[PropType.灵石] -= 需要灵石;
         PlayerData.S.PropListDic[PropType.矿石] -= 需要矿石;
         PlayerData.S.PropListDic[PropType.玄铁]-= 需要玄铁;
         PlayerData.S.PropListDic[PropType.玉髓] -= 需要玉髓;
         PlayerData.S.建筑等级Dic[HeroWindowController.S.当前显示建筑Type]++;
         switch (HeroWindowController.S.当前显示建筑Type)
         {
            case 建筑Type.矿场:
               PlayerData.S.任务完成字典[任务Type.升级矿场] = true;
               break;
            case 建筑Type.地脉:
               PlayerData.S.任务完成字典[任务Type.升级地脉] = true;
               break;
            case 建筑Type.玄铁洞:
               PlayerData.S.任务完成字典[任务Type.升级玄铁] = true;
               break;
            case 建筑Type.功德碑:
               PlayerData.S.任务完成字典[任务Type.升级功德碑] = true;
               break;
         }
         ObserverModuleManager.S.SendEvent("刷新任务栏");

         if (HeroWindowController.S.当前显示建筑Type == 建筑Type.灵兽坊)
         {
            PlayerData.S.孵化池列表.Add(PlayerData.S.建筑等级Dic[HeroWindowController.S.当前显示建筑Type],new 孵化池(){index=PlayerData.S.建筑等级Dic[HeroWindowController.S.当前显示建筑Type]});
         }
         if (HeroWindowController.S.当前显示建筑Type == 建筑Type.灵植园)
         {
            灵植园Config.同步土地解锁();
         }
         if (HeroWindowController.S.当前显示建筑Type == 建筑Type.仙女阁)
         {
            阴阳殿Config.同步仙女解锁();
         }
         ObserverModuleManager.S.SendEvent("SendUIToast","升级建筑成功");
         ObserverModuleManager.S.SendEvent("刷新领主府");
      });
      申请列表Button.onClick.AddListener(() =>
      {
         显示申请列表 = true;
         Show申请或保留列表();
      });
      保留列表Button.onClick.AddListener(() =>
      {
         显示申请列表 = false;
         Show申请或保留列表();
      });
      
   }

   public void Set切换Button()
   {
      // 新美术导航：选中态是金色底图，跟着当前页显隐
      供奉选中底.SetActive(显示供奉);
      建筑选中底.SetActive(!显示供奉);
      if (供奉图标 != null) 供奉图标.SetActive(!显示供奉);
      if (建筑图标 != null) 建筑图标.SetActive(显示供奉);
   }
   public void Show供奉信息()
   {
      当前供奉个数.text = PlayerData.S.当前供奉列表.Count.ToString();
      当前最大供奉个数.text = 道场Config.领主府配置[PlayerData.S.建筑等级Dic[建筑Type.领主府]].供奉个数.ToString();
      当前供奉申请个数.text = PlayerData.S.供奉申请列表.Count.ToString();
      当前最大供奉申请个数.text = 道场Config.领主府配置[PlayerData.S.建筑等级Dic[建筑Type.领主府]].供奉申请个数.ToString();
      当前供奉保留个数.text = PlayerData.S.供奉保留列表.Count.ToString();
      当前最大供奉保留个数.text = 道场Config.领主府配置[PlayerData.S.建筑等级Dic[建筑Type.领主府]].供奉保留个数.ToString();
     
   }

   public void Show当前供奉列表()
   {
      foreach (Transform item in 当前供奉Content.transform)
      {
         Destroy(item.gameObject);
      }

      // prefab 提出循环：一次加载，N 条共用（循环内逐条 Load 是字符串查找开销）
      var 当前供奉prefab = Resources.Load("Prefabs/Window/领主府/当前供奉item");
      foreach (var item in PlayerData.S.当前供奉列表)
      {
         var 当前供奉 = Instantiate(当前供奉prefab,当前供奉Content.transform).GetComponent<当前供奉item>();
         当前供奉.供奉 = item;
         当前供奉.SetItem();
      }
   }

   public void Show城主府()
   {
      if (显示供奉)
      {
         Set切换Button();
         Show供奉面板();
         供奉panel.SetActive(true);
         建筑panel.SetActive(false);
      }
      else
      {
         Set切换Button();
         Show建筑面板();
         供奉panel.SetActive(false);
         建筑panel.SetActive(true);
      }
   }
   public void Show申请或保留列表()
   {
      foreach (Transform item in 供奉申请Content.transform)
      {
         Destroy(item.gameObject);
      }
      // tab 美术切换：选中页签用「选中底+浅色字图」，另一个用「常态底+深色字图」
      申请Tab选中底.SetActive(显示申请列表);
      申请Tab常态底.SetActive(!显示申请列表);
      申请Tab文字选中.SetActive(显示申请列表);
      申请Tab文字常态.SetActive(!显示申请列表);
      保留Tab选中底.SetActive(!显示申请列表);
      保留Tab常态底.SetActive(显示申请列表);
      保留Tab文字选中.SetActive(!显示申请列表);
      保留Tab文字常态.SetActive(显示申请列表);
      当前供奉申请个数.color = 显示申请列表 ? tab选中字色 : tab常态字色;
      当前最大供奉申请个数.color = 显示申请列表 ? tab选中字色 : tab常态字色;
      当前供奉保留个数.color = 显示申请列表 ? tab常态字色 : tab选中字色;
      当前最大供奉保留个数.color = 显示申请列表 ? tab常态字色 : tab选中字色;
      if (显示申请列表)
      {
         var 申请prefab = Resources.Load("Prefabs/Window/领主府/供奉申请item");
         foreach (var item in PlayerData.S.供奉申请列表)
         {
            var 供奉 = Instantiate(申请prefab,供奉申请Content.transform).GetComponent<供奉申请item>();
            供奉.供奉 = item;
            供奉.SetItem();
         }
      }
      else
      {
         var 保留prefab = Resources.Load("Prefabs/Window/领主府/供奉保留item");
         foreach (var item in PlayerData.S.供奉保留列表)
         {
            var 供奉 = Instantiate(保留prefab,供奉申请Content.transform).GetComponent<供奉保留item>();
            供奉.供奉 = item;
            供奉.SetItem();
         }
      }
   }

   public void Show供奉面板()
   {
      Show供奉信息();
      Show当前供奉列表();
      Show申请或保留列表();
   }


   public void Show道场信息()
   {
      矿石速度.text = PlayerData.S.格式化数字(道场Config.Get矿石速度());
      玄铁速度.text = PlayerData.S.格式化数字(道场Config.Get玄铁速度());
      玉髓速度.text = PlayerData.S.格式化数字(道场Config.Get玉髓速度());
      功德速度.text = PlayerData.S.格式化数字(道场Config.Get功德速度());

      矿石数量.text = PlayerData.S.格式化数字(PlayerData.S.PropListDic[PropType.矿石]);
      玄铁数量.text = PlayerData.S.格式化数字(PlayerData.S.PropListDic[PropType.玄铁]);
      玉髓数量.text = PlayerData.S.格式化数字(PlayerData.S.PropListDic[PropType.玉髓]);
      功德数量.text = PlayerData.S.格式化数字(PlayerData.S.PropListDic[PropType.功德]);
      灵石数量.text = PlayerData.S.格式化数字(PlayerData.S.PropListDic[PropType.灵石]);

      // TMP 设完 text 后 preferredWidth 要等它自己解析；这里逐行排「+产出 /道年」，
      // 避免用 HorizontalLayoutGroup（首帧度量还是 0，会把「/道年」压成一坨）
      排速度行(矿石速度);
      排速度行(玄铁速度);
      排速度行(玉髓速度);
      排速度行(功德速度);

      LayoutRebuilder.ForceRebuildLayoutImmediate(矿石数量RectTransform);
      LayoutRebuilder.ForceRebuildLayoutImmediate(玄铁数量RectTransform);
      LayoutRebuilder.ForceRebuildLayoutImmediate(玉髓数量RectTransform);
      LayoutRebuilder.ForceRebuildLayoutImmediate(功德数量RectTransform);
      StartCoroutine(延迟重建道场布局());
   }

   /// <summary>产出数值 + 「/道年」两个文本手动排位：/道年 紧跟数值宽度。</summary>
   private static void 排速度行(TextMeshProUGUI 速度)
   {
      速度.ForceMeshUpdate();
      var 宽 = Mathf.Max(速度.preferredWidth, 10f);
      速度.rectTransform.sizeDelta = new Vector2(宽, 速度.rectTransform.sizeDelta.y);
      var 行 = (RectTransform)速度.transform.parent;
      if (行.childCount > 1)
      {
         var 道年 = (RectTransform)行.GetChild(1);
         道年.anchoredPosition = new Vector2(宽 + 4, 0);
      }
   }

   // 兜底：万一首帧 TMP 度量仍未完全就绪（组件激活时序的边角情况），
   // 下一帧再补一次重建，保证两次之内必然正确
   IEnumerator 延迟重建道场布局()
   {
      yield return null;
      LayoutRebuilder.ForceRebuildLayoutImmediate(矿石RectTransform);
      LayoutRebuilder.ForceRebuildLayoutImmediate(玄铁RectTransform);
      LayoutRebuilder.ForceRebuildLayoutImmediate(玉髓RectTransform);
      LayoutRebuilder.ForceRebuildLayoutImmediate(功德RectTransform);
      
      LayoutRebuilder.ForceRebuildLayoutImmediate(矿石数量RectTransform);
      LayoutRebuilder.ForceRebuildLayoutImmediate(玄铁数量RectTransform);
      LayoutRebuilder.ForceRebuildLayoutImmediate(玉髓数量RectTransform);
      LayoutRebuilder.ForceRebuildLayoutImmediate(功德数量RectTransform);
   }
   
   public void Show建筑面板()
   {
      Show道场信息();
      Show建筑列表();
      Show建筑信息();
   }
   public void Show建筑列表()
   {
      foreach (Transform item in 建筑列表.transform)
      {
         Destroy(item.gameObject);
      }

      foreach (var item in PlayerData.S.建筑等级Dic)
      {
         if (item.Key == 建筑Type.赌坊||item.Key == 建筑Type.悟道崖) continue;
         if (item.Value > 0||item.Key==建筑Type.矿场||item.Key==建筑Type.玄铁洞||item.Key==建筑Type.地脉)
         {
            var 建筑 = Instantiate(Resources.Load("Prefabs/Window/领主府/建筑item"), 建筑列表.transform).GetComponent<建筑item>();
            建筑.建筑Type=item.Key;
            建筑.亮 = item.Key == HeroWindowController.S.当前显示建筑Type;
            建筑.SetItem();
         }
      }
   }

   public void Show升级材料()
   {
      foreach (Transform item in 升级材料content.transform)
      {
         Destroy(item.gameObject);
      }
      本次材料item.Clear();

      switch (HeroWindowController.S.当前显示建筑Type)
      {
         case 建筑Type.矿场:
            {
               var 配置 = 道场Config.矿场配置[PlayerData.S.建筑等级Dic[建筑Type.矿场]];
               添加升级材料item(配置.升级需要灵石, 配置.升级需要矿石, 配置.升级需要玄铁, 配置.升级需要玉髓);
               break;
            }
         case 建筑Type.玄铁洞:
            {
               var 配置 = 道场Config.玄铁洞配置[PlayerData.S.建筑等级Dic[建筑Type.玄铁洞]];
               添加升级材料item(配置.升级需要灵石, 配置.升级需要矿石, 配置.升级需要玄铁, 配置.升级需要玉髓);
               break;
            }
         case 建筑Type.地脉:
            {
               var 配置 = 道场Config.地脉配置[PlayerData.S.建筑等级Dic[建筑Type.地脉]];
               添加升级材料item(配置.升级需要灵石, 配置.升级需要矿石, 配置.升级需要玄铁, 配置.升级需要玉髓);
               break;
            }
         case 建筑Type.功德碑:
            {
               var 配置 = 道场Config.功德碑配置[PlayerData.S.建筑等级Dic[建筑Type.功德碑]];
               添加升级材料item(配置.升级需要灵石, 配置.升级需要矿石, 配置.升级需要玄铁, 配置.升级需要玉髓);
               break;
            }
         case 建筑Type.聚贤阁:
            {
               var 配置 = 道场Config.聚贤阁配置[PlayerData.S.建筑等级Dic[建筑Type.聚贤阁]];
               添加升级材料item(配置.升级需要灵石, 配置.升级需要矿石, 配置.升级需要玄铁, 配置.升级需要玉髓);
               break;
            }
         case 建筑Type.灵兽坊:
         {
            var 配置 = 道场Config.灵兽坊配置[PlayerData.S.建筑等级Dic[建筑Type.灵兽坊]];
            添加升级材料item(配置.升级需要灵石, 配置.升级需要矿石, 配置.升级需要玄铁, 配置.升级需要玉髓);
            break;
         }
         case 建筑Type.炼丹室:
            {
               var 配置 = 道场Config.炼丹室配置[PlayerData.S.建筑等级Dic[建筑Type.炼丹室]];
               添加升级材料item(配置.升级需要灵石, 配置.升级需要矿石, 配置.升级需要玄铁, 配置.升级需要玉髓);
               break;
            }
         case 建筑Type.炼器室:
            {
               var 配置 = 道场Config.炼器室配置[PlayerData.S.建筑等级Dic[建筑Type.炼器室]];
               添加升级材料item(配置.升级需要灵石, 配置.升级需要矿石, 配置.升级需要玄铁, 配置.升级需要玉髓);
               break;
            }
         case 建筑Type.领主府:
            {
               var 配置 = 道场Config.领主府配置[PlayerData.S.建筑等级Dic[建筑Type.领主府]];
               添加升级材料item(配置.升级需要灵石, 配置.升级需要矿石, 配置.升级需要玄铁, 配置.升级需要玉髓);
               break;
            }
         case 建筑Type.灵植园:
            {
               var 配置 = 道场Config.灵植园配置[PlayerData.S.建筑等级Dic[建筑Type.灵植园]];
               添加升级材料item(配置.升级需要灵石, 配置.升级需要矿石, 配置.升级需要玄铁, 配置.升级需要玉髓);
               break;
            }
         case 建筑Type.坊市:
            {
               var 配置 = 道场Config.坊市配置[PlayerData.S.建筑等级Dic[建筑Type.坊市]];
               添加升级材料item(配置.升级需要灵石, 配置.升级需要矿石, 配置.升级需要玄铁, 配置.升级需要玉髓);
               break;
            }
         case 建筑Type.仙女阁:
            {
               var 配置 = 道场Config.仙女殿配置[PlayerData.S.建筑等级Dic[建筑Type.仙女阁]];
               添加升级材料item(配置.升级需要灵石, 配置.升级需要矿石, 配置.升级需要玄铁, 配置.升级需要玉髓);
               break;
            }
      }

      // 材料条目按建筑排布：领主府有 4 种材料、间距更窄，其余 3 种间距 273。
      // 只排本次新建的条目——Destroy 是延迟到帧末的，若按 childCount 遍历会把上一批
      // 还没销毁的条目一起算进来，导致整排被顶到右边、和升级按钮叠在一起
      var 间距 = HeroWindowController.S.当前显示建筑Type == 建筑Type.领主府 ? 230f : 273f;
      for (int i = 0; i < 本次材料item.Count; i++)
      {
         本次材料item[i].anchoredPosition = new Vector2(i * 间距, 0);
      }

      // 按钮美术随建筑切换（领主府 199x64，其余 224x64），文案提示材料是否够
      var 是领主府 = HeroWindowController.S.当前显示建筑Type == 建筑Type.领主府;
      var 按钮图 = 是领主府 ? ResourcesConfig.领主府按钮金色199 : ResourcesConfig.领主府按钮金色224;
      if (按钮图 != null)
      {
         升级按钮.image.sprite = 按钮图;
         var 按钮rect = 升级按钮.image.rectTransform;
         按钮rect.sizeDelta = new Vector2(按钮图.rect.width, 按钮图.rect.height);
         按钮rect.anchoredPosition = new Vector2(是领主府 ? 1658f : 1633f, -946f);
      }

      if (材料不足 != null)
      {
         // 只有真正材料不足时才显示提示，够的时候整条隐藏
         bool 够 = 材料是否充足();
         材料不足.gameObject.SetActive(!够);
         if (!够)
         {
            材料不足.text = 多语言Config.Get多语言(776);
            材料不足.color = new Color32(155, 73, 47, 255);
         }
      }
   }

   /// <summary>当前建筑升级材料持有的数量是否都够。</summary>
   private bool 材料是否充足()
   {
      bool 够 = true;
      foreach (var item in 升级材料content.GetComponentsInChildren<升级材料item>())
      {
         float 持有;
         switch (item.升级材料Type)
         {
            case 升级材料Type.灵石: 持有 = PlayerData.S.PropListDic[PropType.灵石]; break;
            case 升级材料Type.矿石: 持有 = PlayerData.S.PropListDic[PropType.矿石]; break;
            case 升级材料Type.玄铁: 持有 = PlayerData.S.PropListDic[PropType.玄铁]; break;
            default: 持有 = PlayerData.S.PropListDic[PropType.玉髓]; break;
         }
         if (持有 < item.count) 够 = false;
      }
      return 够;
   }

   
   private void 添加升级材料item(float 灵石, float 矿石, float 玄铁, float 玉髓)
   {
      if (灵石 > 0) 创建升级材料item(升级材料Type.灵石, 灵石);
      if (矿石 > 0) 创建升级材料item(升级材料Type.矿石, 矿石);
      if (玄铁 > 0) 创建升级材料item(升级材料Type.玄铁, 玄铁);
      if (玉髓 > 0) 创建升级材料item(升级材料Type.玉髓, 玉髓);
   }

   private void 创建升级材料item(升级材料Type 升级材料Type, float count)
   {
      var item = Instantiate(Resources.Load("Prefabs/Window/领主府/升级材料item"), 升级材料content.transform)
         .GetComponent<升级材料item>();
      item.升级材料Type = 升级材料Type;
      item.count = count;
      item.SetItem();
      本次材料item.Add((RectTransform)item.transform);
   }
   public void Show建筑信息()
   {
      建筑名.text = 道场Config.Get多语言道场建筑名(HeroWindowController.S.当前显示建筑Type);
      建筑等级.text = 等级串(PlayerData.S.建筑等级Dic[HeroWindowController.S.当前显示建筑Type]);

      var 大图 = ResourcesConfig.Get领主府建筑大图(HeroWindowController.S.当前显示建筑Type);
      icon.sprite = 大图;
      if (大图 != null)
      {
         var 宽 = 大图.rect.width;
         var 高 = 大图.rect.height;
         var 位置 = ResourcesConfig.Get领主府建筑大图位置(HeroWindowController.S.当前显示建筑Type, 宽, 高);
         icon.rectTransform.sizeDelta = new Vector2(宽, 高);
         icon.rectTransform.anchoredPosition = new Vector2(位置.x, -位置.y);
      }

      info.text = 道场Config.多语言建筑info[HeroWindowController.S.当前显示建筑Type];
      Show升级材料();
      Show升级效果();
   }

   /// <summary>「13 级」这样的等级文案：数字 + 空格 + 多语言「级」。</summary>
   private static string 等级串(int 等级)
   {
      return 等级 + " " + 多语言Config.Get多语言(794);
   }

   private void Update()
   {
      if (Input.GetKeyDown(KeyCode.Escape))
      {
         gameObject.SetActive(false);
      }
      矿石数量.text = PlayerData.S.格式化数字(PlayerData.S.PropListDic[PropType.矿石]);
      玄铁数量.text = PlayerData.S.格式化数字(PlayerData.S.PropListDic[PropType.玄铁]);
      玉髓数量.text = PlayerData.S.格式化数字(PlayerData.S.PropListDic[PropType.玉髓]);
      功德数量.text = PlayerData.S.格式化数字(PlayerData.S.PropListDic[PropType.功德]);
      灵石数量.text = PlayerData.S.格式化数字(PlayerData.S.PropListDic[PropType.灵石]);

   }

   public void Show升级效果()
   {
      var 建筑 = HeroWindowController.S.当前显示建筑Type;
      var 表图 = ResourcesConfig.Get领主府升级表(建筑);
      // 新表要底图与该建筑那套表文字都接好才生效：领主府/灵植园两套表文字还没拼，先回退旧表
      var 表组 = 建筑 switch
      {
         建筑Type.聚贤阁 => 聚贤阁表,
         建筑Type.领主府 => 领主府表,
         建筑Type.灵植园 => 灵植园表,
         建筑Type.矿场 or 建筑Type.玄铁洞 or 建筑Type.地脉 or 建筑Type.功德碑 or 建筑Type.仙女阁 or 建筑Type.坊市 => 产出表,
         建筑Type.炼丹室 or 建筑Type.炼器室 or 建筑Type.灵兽坊 => 双行表,
         _ => null,
      };
      var 有新表 = 表图 != null && 表组 != null;

      if (升级表底图 != null) 升级表底图.gameObject.SetActive(有新表);
      if (旧升级表 != null) 旧升级表.SetActive(!有新表);
      if (聚贤阁表 != null) 聚贤阁表.SetActive(有新表 && 建筑 == 建筑Type.聚贤阁);
      if (领主府表 != null) 领主府表.SetActive(有新表 && 建筑 == 建筑Type.领主府);
      if (灵植园表 != null) 灵植园表.SetActive(有新表 && 建筑 == 建筑Type.灵植园);
      if (产出表 != null) 产出表.SetActive(有新表 && 是产出建筑(建筑));
      if (双行表 != null) 双行表.SetActive(有新表 && 是双行建筑(建筑));

      if (!有新表)
      {
         显示旧升级效果();
         return;
      }

      升级表底图.sprite = 表图;
      // 单行表贴图只有 153 高，底图节点跟着收（三张整表仍是 1391x289）
      升级表底图.rectTransform.sizeDelta = new Vector2(表图.rect.width, 表图.rect.height);
      switch (建筑)
      {
         case 建筑Type.聚贤阁:
            填充聚贤阁升级表();
            break;
         case 建筑Type.领主府:
            填充领主府升级表();
            break;
         case 建筑Type.灵植园:
            填充灵植园升级表();
            break;
         case 建筑Type.矿场:
         case 建筑Type.玄铁洞:
         case 建筑Type.地脉:
         case 建筑Type.功德碑:
         case 建筑Type.仙女阁:
         case 建筑Type.坊市:
            填充产出表();
            break;
         case 建筑Type.炼丹室:
         case 建筑Type.炼器室:
         case 建筑Type.灵兽坊:
            填充双行表();
            break;
      }
   }

   private static bool 是产出建筑(建筑Type 建筑)
   {
      return 建筑 == 建筑Type.矿场 || 建筑 == 建筑Type.玄铁洞 || 建筑 == 建筑Type.地脉 || 建筑 == 建筑Type.功德碑 || 建筑 == 建筑Type.仙女阁 || 建筑 == 建筑Type.坊市;
   }

   private static bool 是双行建筑(建筑Type 建筑)
   {
      return 建筑 == 建筑Type.炼丹室 || 建筑 == 建筑Type.炼器室 || 建筑 == 建筑Type.灵兽坊;
   }

   /// <summary>炼丹/炼器最高阶数：每 3 级涨 1 阶，封顶 16。</summary>
   private static int 炼丹阶数(int 等级)
   {
      return Math.Min(16, Math.Max(1, (等级 - 1) / 3 + 1));
   }

   private void 设置等级行(TextMeshProUGUI 当前, TextMeshProUGUI 升级后, int 等级)
   {
      当前.text = 多语言Config.Get多语言(778) + "　" + 等级串(等级);
      升级后.text = 多语言Config.Get多语言(779) + "　" + 等级串(等级 + 1);
   }

   /// <summary>炼丹室/炼器室/灵兽坊：两行表（速度 + 品质/数量）。</summary>
   private void 填充双行表()
   {
      var 建筑 = HeroWindowController.S.当前显示建筑Type;
      int 等级 = PlayerData.S.建筑等级Dic[建筑];
      设置等级行(双行当前等级, 双行升级后等级, 等级);
      // 栏头按建筑类别取：炼丹效率/炼器效率/灵兽产出
      双行表标题.text = 多语言Config.Get多语言(建筑 switch
      {
         建筑Type.炼丹室 => 830,
         建筑Type.炼器室 => 831,
         _ => 832,
      });

      switch (建筑)
      {
         case 建筑Type.炼丹室:
            {
               var 当前 = 道场Config.炼丹室配置[等级];
               var 升级后 = 道场Config.炼丹室配置.TryGetValue(等级 + 1, out var 下一级) ? 下一级 : 当前;
               双行名1.text = 多语言Config.Get多语言(611);
               双行名2.text = 多语言Config.Get多语言(612);
               双行值1当前.text = 当前.速度加成 + "%";
               双行值1升级后.text = 升级后.速度加成 + "%";
               双行值2当前.text = 多语言Config.Get多语言阶数(炼丹阶数(等级));
               双行值2升级后.text = 多语言Config.Get多语言阶数(炼丹阶数(等级 + 1));
               break;
            }
         case 建筑Type.炼器室:
            {
               var 当前 = 道场Config.炼器室配置[等级];
               var 升级后 = 道场Config.炼器室配置.TryGetValue(等级 + 1, out var 下一级) ? 下一级 : 当前;
               双行名1.text = 多语言Config.Get多语言(613);
               双行名2.text = 多语言Config.Get多语言(614);
               双行值1当前.text = 当前.速度加成 + "%";
               双行值1升级后.text = 升级后.速度加成 + "%";
               双行值2当前.text = 多语言Config.Get多语言阶数(当前.最高炼制阶数);
               双行值2升级后.text = 多语言Config.Get多语言阶数(升级后.最高炼制阶数);
               break;
            }
         default:
            {
               var 当前 = 道场Config.灵兽坊配置[等级];
               var 升级后 = 道场Config.灵兽坊配置.TryGetValue(等级 + 1, out var 下一级) ? 下一级 : 当前;
               双行名1.text = 多语言Config.Get多语言(615);
               双行名2.text = 多语言Config.Get多语言(616);
               双行值1当前.text = 当前.灵兽蛋数量 + 多语言Config.Get多语言(631);
               双行值1升级后.text = 升级后.灵兽蛋数量 + 多语言Config.Get多语言(631);
               双行值2当前.text = 当前.孵化池数量.ToString();
               双行值2升级后.text = 升级后.孵化池数量.ToString();
               break;
            }
      }
   }

   /// <summary>矿场/玄铁洞/地脉/功德碑：单行产出表，行名与数值按建筑取。</summary>
   private void 填充产出表()
   {
      var 建筑 = HeroWindowController.S.当前显示建筑Type;
      int 等级 = PlayerData.S.建筑等级Dic[建筑];
      设置等级行(产出当前等级, 产出升级后等级, 等级);

      // 栏头按建筑类别取：开采速度/生成速度/购买阶数/仙子名额
      产出表标题.text = 多语言Config.Get多语言(建筑 switch
      {
         建筑Type.矿场 or 建筑Type.玄铁洞 or 建筑Type.地脉 => 826,
         建筑Type.功德碑 => 827,
         建筑Type.坊市 => 828,
         _ => 829,
      });

      if (建筑 == 建筑Type.仙女阁)
      {
         var 当前仙子 = 道场Config.仙女殿配置[等级];
         var 升级后仙子 = 道场Config.仙女殿配置.TryGetValue(等级 + 1, out var 下一级仙子) ? 下一级仙子 : 当前仙子;
         产出行名.text = 多语言Config.Get多语言(629);
         产出当前值.text = 当前仙子.仙子个数.ToString();
         产出升级后值.text = 升级后仙子.仙子个数.ToString();
         return;
      }

      if (建筑 == 建筑Type.坊市)
      {
         var 当前坊市 = 道场Config.坊市配置[等级];
         var 升级后坊市 = 道场Config.坊市配置.TryGetValue(等级 + 1, out var 下一级坊市) ? 下一级坊市 : 当前坊市;
         产出行名.text = 多语言Config.Get多语言(620);
         产出当前值.text = 多语言Config.Get多语言阶数(当前坊市.最高购买阶数);
         产出升级后值.text = 多语言Config.Get多语言阶数(升级后坊市.最高购买阶数);
         return;
      }

      Dictionary<int, 建筑配置> 表;
      int 行名Key;
      switch (建筑)
      {
         case 建筑Type.矿场: 表 = 道场Config.矿场配置; 行名Key = 621; break;
         case 建筑Type.玄铁洞: 表 = 道场Config.玄铁洞配置; 行名Key = 622; break;
         case 建筑Type.地脉: 表 = 道场Config.地脉配置; 行名Key = 623; break;
         default: 表 = 道场Config.功德碑配置; 行名Key = 624; break;
      }

      var 当前 = 表[等级];
      var 升级后 = 表.TryGetValue(等级 + 1, out var 下一级) ? 下一级 : 当前;

      产出行名.text = 多语言Config.Get多语言(行名Key);
      产出当前值.text = PlayerData.S.格式化数字(当前.数值) + 多语言Config.Get多语言(631);
      产出升级后值.text = PlayerData.S.格式化数字(升级后.数值) + 多语言Config.Get多语言(631);
   }

   private static float 取值(List<float> list, int index)
   {
      if (list == null || index < 0 || index >= list.Count) return 0;
      return list[index];
   }

   /// <summary>填一行 4 个品质概率格：未列出显示「—」，升级后变大显示青绿色并加 ↑。</summary>
   private static void 填概率行(TextMeshProUGUI[] 文字, int 起始, List<float> 当前, List<float> 升级后, int 品质起始, bool 是升级后行)
   {
      for (int i = 0; i < 4; i++)
      {
         if (起始 + i >= 文字.Length || 文字[起始 + i] == null) continue;
         var 格 = 文字[起始 + i];
         var 当前值 = 取值(当前, 品质起始 + i);
         var 值 = 是升级后行 ? 取值(升级后, 品质起始 + i) : 当前值;
         if (值 <= 0)
         {
            格.text = "—";
            格.color = 未列出字色;
            continue;
         }
         bool 提升 = 是升级后行 && 值 > 当前值;
        格.color = 提升 ? 提升字色 : 数值字色;
        格.text = 值.ToString("0.#") + "%" + (提升 ? "<size=15><color=#387558>↑</color></size>" : "");
      }
   }

   private void 填充聚贤阁升级表()
   {
      int 等级 = PlayerData.S.建筑等级Dic[建筑Type.聚贤阁];
      var 当前 = 道场Config.聚贤阁配置[等级];
      var 升级后 = 道场Config.聚贤阁配置.TryGetValue(等级 + 1, out var 下一级) ? 下一级 : 当前;

      if (聚贤阁等级文字 != null)
      {
         for (int i = 0; i < 聚贤阁等级文字.Length; i++)
            if (聚贤阁等级文字[i] != null)
               聚贤阁等级文字[i].text = 等级串(等级 + (i >= 2 ? 1 : 0));
      }

      // 普通招募：地品(索引2) 天品 宇品 宙品；高级招募：宇品(索引4) 宙品 洪品 荒品
      填概率行(聚贤阁概率文字, 0, 当前.普通招募概率, 升级后.普通招募概率, 2, false);
      填概率行(聚贤阁概率文字, 4, 当前.普通招募概率, 升级后.普通招募概率, 2, true);
      填概率行(聚贤阁概率文字, 8, 当前.高级招募概率, 升级后.高级招募概率, 4, false);
      填概率行(聚贤阁概率文字, 12, 当前.高级招募概率, 升级后.高级招募概率, 4, true);
   }

   private void 填充领主府升级表()
   {
      int 等级 = PlayerData.S.建筑等级Dic[建筑Type.领主府];
      var 当前 = 道场Config.领主府配置[等级];
      var 升级后 = 道场Config.领主府配置.TryGetValue(等级 + 1, out var 下一级) ? 下一级 : 当前;

      if (领主府等级文字.Length >= 4)
      {
         领主府等级文字[0].text = 多语言Config.Get多语言(778) + "　" + 等级串(等级);
         领主府等级文字[1].text = 多语言Config.Get多语言(779) + "　" + 等级串(等级 + 1);
         领主府等级文字[2].text = 等级串(等级);
         领主府等级文字[3].text = 等级串(等级 + 1);
      }

      int[] 当前名额 = { 当前.供奉个数, 当前.供奉申请个数, 当前.供奉保留个数, 当前.每道年供奉申请个数 };
      int[] 升级名额 = { 升级后.供奉个数, 升级后.供奉申请个数, 升级后.供奉保留个数, 升级后.每道年供奉申请个数 };
      for (int i = 0; i < 4; i++)
      {
         if (i < 领主府名额文字.Length && 领主府名额文字[i] != null) 领主府名额文字[i].text = 当前名额[i].ToString();
         if (4 + i < 领主府名额文字.Length && 领主府名额文字[4 + i] != null) 领主府名额文字[4 + i].text = 升级名额[i].ToString();
      }

      // 招募概率列表是 5 段（凡/灵/仙/圣/道），表里只列后 4 段
      填概率行(领主府概率文字, 0, 当前.招募概率列表, 升级后.招募概率列表, 1, false);
      填概率行(领主府概率文字, 4, 当前.招募概率列表, 升级后.招募概率列表, 1, true);
   }

   private void 填充灵植园升级表()
   {
      int 等级 = PlayerData.S.建筑等级Dic[建筑Type.灵植园];
      var 当前 = 道场Config.灵植园配置[等级];
      var 升级后 = 道场Config.灵植园配置.TryGetValue(等级 + 1, out var 下一级) ? 下一级 : 当前;

      if (灵植园等级文字.Length >= 2)
      {
         灵植园等级文字[0].text = 多语言Config.Get多语言(778) + "　" + 等级串(等级);
         灵植园等级文字[1].text = 多语言Config.Get多语言(779) + "　" + 等级串(等级 + 1);
      }

      if (灵植园数值文字.Length < 6) return;

      灵植园数值文字[0].text = 当前.土地个数.ToString();
      灵植园数值文字[1].text = 土地名(当前.土地最高等级);
      灵植园数值文字[1].color = 土地色(当前.土地最高等级);
      灵植园数值文字[2].text = PlayerData.S.格式化数字(当前.每道年青石数);

      灵植园数值文字[3].text = 升级后.土地个数.ToString();
      灵植园数值文字[4].text = 土地名(升级后.土地最高等级);
      灵植园数值文字[4].color = 土地色(升级后.土地最高等级);
      灵植园数值文字[5].text = PlayerData.S.格式化数字(升级后.每道年青石数);
   }

   private static string 土地名(土地Type 土地)
   {
      return 土地 switch
      {
         土地Type.普通土地 => 多语言Config.Get多语言(789),
         土地Type.黑土地 => 多语言Config.Get多语言(790),
         土地Type.紫土地 => 多语言Config.Get多语言(791),
         土地Type.金土地 => 多语言Config.Get多语言(792),
         _ => 多语言Config.Get多语言(793),
      };
   }

   private static Color32 土地色(土地Type 土地)
   {
      return 土地 switch
      {
         土地Type.紫土地 => new Color32(118, 79, 138, 255),
         土地Type.金土地 => new Color32(153, 102, 24, 255),
         土地Type.红土地 => new Color32(155, 57, 37, 255),
         _ => 数值字色,
      };
   }

   private void 显示旧升级效果()
   {
      foreach (Transform item in 升级效果content.transform)
      {
         Destroy(item.gameObject);
      }
      foreach (Transform item in 当前效果content.transform)
      {
         Destroy(item.gameObject);
      }

      switch (HeroWindowController.S.当前显示建筑Type)
      {
         case 建筑Type.炼丹室:
            var 当前炼丹速度 = Instantiate(Resources.Load("Prefabs/Window/领主府/数值升级效果item"), 当前效果content.transform)
               .GetComponent<数值升级效果item>();
            当前炼丹速度.info = 多语言Config.Get多语言(611);
            当前炼丹速度.count = 道场Config.炼丹室配置[PlayerData.S.建筑等级Dic[建筑Type.炼丹室]].速度加成+"%";
            当前炼丹速度.SetItem();
            
            var 升级炼丹速度 = Instantiate(Resources.Load("Prefabs/Window/领主府/数值升级效果item"), 升级效果content.transform)
               .GetComponent<数值升级效果item>();
            升级炼丹速度.info = 多语言Config.Get多语言(611);
            升级炼丹速度.count = 道场Config.炼丹室配置[1+PlayerData.S.建筑等级Dic[建筑Type.炼丹室]].速度加成+"%";
            升级炼丹速度.SetItem();
            
            
            var 当前最高炼丹品质 = Instantiate(Resources.Load("Prefabs/Window/领主府/数值升级效果item"), 当前效果content.transform)
               .GetComponent<数值升级效果item>();
            当前最高炼丹品质.info = 多语言Config.Get多语言(612);
            int 当前炼丹室等级 = PlayerData.S.建筑等级Dic[建筑Type.炼丹室];
            int 当前最高阶数 = Math.Min(16, Math.Max(1, (当前炼丹室等级 - 1) / 3 + 1));
            当前最高炼丹品质.count = 多语言Config.Get多语言阶数(当前最高阶数);
            当前最高炼丹品质.SetItem();
            
            var 升级最高炼丹品质 = Instantiate(Resources.Load("Prefabs/Window/领主府/数值升级效果item"), 升级效果content.transform)
               .GetComponent<数值升级效果item>();
            升级最高炼丹品质.info = 多语言Config.Get多语言(612);
            int 升级后炼丹室等级 = 1 + 当前炼丹室等级;
            int 升级后最高阶数 = Math.Min(16, Math.Max(1, (升级后炼丹室等级 - 1) / 3 + 1));
            升级最高炼丹品质.count = 多语言Config.Get多语言阶数(升级后最高阶数);
            升级最高炼丹品质.SetItem();
            break;
         
         
         
         case 建筑Type.炼器室:
            var 当前炼器速度 = Instantiate(Resources.Load("Prefabs/Window/领主府/数值升级效果item"), 当前效果content.transform)
               .GetComponent<数值升级效果item>();
            当前炼器速度.info = 多语言Config.Get多语言(613);
            当前炼器速度.count = 道场Config.炼器室配置[PlayerData.S.建筑等级Dic[建筑Type.炼器室]].速度加成+"%";
            当前炼器速度.SetItem();
            
            int 炼器室等级 = PlayerData.S.建筑等级Dic[建筑Type.炼器室];
            // 满级时没有下一级配置，沿用当前等级数值，避免越界
            var 炼器室当前配置 = 道场Config.炼器室配置[炼器室等级];
            var 炼器室升级配置 = 道场Config.炼器室配置.TryGetValue(炼器室等级 + 1, out var 下一级) ? 下一级 : 炼器室当前配置;
            
            var 升级炼器速度 = Instantiate(Resources.Load("Prefabs/Window/领主府/数值升级效果item"), 升级效果content.transform)
               .GetComponent<数值升级效果item>();
            升级炼器速度.info = 多语言Config.Get多语言(613);
            升级炼器速度.count = 炼器室升级配置.速度加成+"%";
            升级炼器速度.SetItem();
            
            
            var 当前最高炼器品质 = Instantiate(Resources.Load("Prefabs/Window/领主府/数值升级效果item"), 当前效果content.transform)
               .GetComponent<数值升级效果item>();
            当前最高炼器品质.info = 多语言Config.Get多语言(614);
            当前最高炼器品质.count = 多语言Config.Get多语言阶数(炼器室当前配置.最高炼制阶数);
            当前最高炼器品质.SetItem();
            
            var 升级最高炼器品质 = Instantiate(Resources.Load("Prefabs/Window/领主府/数值升级效果item"), 升级效果content.transform)
               .GetComponent<数值升级效果item>();
            升级最高炼器品质.info = 多语言Config.Get多语言(614);
            升级最高炼器品质.count = 多语言Config.Get多语言阶数(炼器室升级配置.最高炼制阶数);
            升级最高炼器品质.SetItem();
            break;
         
         case 建筑Type.聚贤阁:
            // 新美术：左表=普通招募（当前/升级后两行），右表=高级招募（当前/升级后两行）
            var 当前招募概率列表 = Instantiate(Resources.Load("Prefabs/Window/领主府/概率升级效果item"), 当前效果content.transform)
               .GetComponent<概率升级效果item>();
            当前招募概率列表.list = 道场Config.聚贤阁配置[PlayerData.S.建筑等级Dic[建筑Type.聚贤阁]].普通招募概率;
            当前招募概率列表.SetItem();
            
            var 升级招募概率列表 = Instantiate(Resources.Load("Prefabs/Window/领主府/概率升级效果item"), 当前效果content.transform)
               .GetComponent<概率升级效果item>();
            升级招募概率列表.list = 道场Config.聚贤阁配置[1+PlayerData.S.建筑等级Dic[建筑Type.聚贤阁]].普通招募概率;
            升级招募概率列表.SetItem();
            
            var 当前招募概率列表1 = Instantiate(Resources.Load("Prefabs/Window/领主府/概率升级效果item"), 升级效果content.transform)
               .GetComponent<概率升级效果item>();
            当前招募概率列表1.list = 道场Config.聚贤阁配置[PlayerData.S.建筑等级Dic[建筑Type.聚贤阁]].高级招募概率;
            当前招募概率列表1.SetItem();
            
            var 升级招募概率列表1 = Instantiate(Resources.Load("Prefabs/Window/领主府/概率升级效果item"), 升级效果content.transform)
               .GetComponent<概率升级效果item>();
            升级招募概率列表1.list = 道场Config.聚贤阁配置[1+PlayerData.S.建筑等级Dic[建筑Type.聚贤阁]].高级招募概率;
            升级招募概率列表1.SetItem();
            
            if (聚贤阁等级文字 != null)
            {
               int 当前等级 = PlayerData.S.建筑等级Dic[建筑Type.聚贤阁];
               for (int i = 0; i < 聚贤阁等级文字.Length; i++)
                  if (聚贤阁等级文字[i] != null)
                     聚贤阁等级文字[i].text = 多语言Config.Get多语言(312) + (当前等级 + (i >= 2 ? 1 : 0));
            }
            break;
         
         case 建筑Type.灵兽坊:
            var 当前灵兽丹数量 = Instantiate(Resources.Load("Prefabs/Window/领主府/数值升级效果item"), 当前效果content.transform)
               .GetComponent<数值升级效果item>();
            当前灵兽丹数量.count = 道场Config.灵兽坊配置[PlayerData.S.建筑等级Dic[建筑Type.灵兽坊]].灵兽蛋数量+多语言Config.Get多语言(631);
            当前灵兽丹数量.info = 多语言Config.Get多语言(615);
            当前灵兽丹数量.SetItem();
            
            var 孵化池数量 = Instantiate(Resources.Load("Prefabs/Window/领主府/数值升级效果item"), 当前效果content.transform)
               .GetComponent<数值升级效果item>();
            孵化池数量.count = 道场Config.灵兽坊配置[PlayerData.S.建筑等级Dic[建筑Type.灵兽坊]].孵化池数量.ToString();
            孵化池数量.info = 多语言Config.Get多语言(616);
            孵化池数量.SetItem();
            
            
            
            var 当前灵兽丹数量1 = Instantiate(Resources.Load("Prefabs/Window/领主府/数值升级效果item"), 升级效果content.transform)
               .GetComponent<数值升级效果item>();
            当前灵兽丹数量1.count = 道场Config.灵兽坊配置[1+PlayerData.S.建筑等级Dic[建筑Type.灵兽坊]].灵兽蛋数量+多语言Config.Get多语言(631);
            当前灵兽丹数量1.info = 多语言Config.Get多语言(615);
            当前灵兽丹数量1.SetItem();
            
            var 孵化池数量1 = Instantiate(Resources.Load("Prefabs/Window/领主府/数值升级效果item"), 升级效果content.transform)
               .GetComponent<数值升级效果item>();
            孵化池数量1.count = 道场Config.灵兽坊配置[1+PlayerData.S.建筑等级Dic[建筑Type.灵兽坊]].孵化池数量.ToString();
            孵化池数量1.info = 多语言Config.Get多语言(616);
            孵化池数量1.SetItem();

            break;
         
         case 建筑Type.灵植园:
            var 当前土地个数 = Instantiate(Resources.Load("Prefabs/Window/领主府/数值升级效果item"), 当前效果content.transform)
               .GetComponent<数值升级效果item>();
            当前土地个数.info = 多语言Config.Get多语言(617);
            当前土地个数.count = 道场Config.灵植园配置[PlayerData.S.建筑等级Dic[建筑Type.灵植园]].土地个数.ToString();
            当前土地个数.SetItem();

            var 升级土地个数 = Instantiate(Resources.Load("Prefabs/Window/领主府/数值升级效果item"), 升级效果content.transform)
               .GetComponent<数值升级效果item>();
            升级土地个数.info = 多语言Config.Get多语言(617);
            升级土地个数.count = 道场Config.灵植园配置[1+PlayerData.S.建筑等级Dic[建筑Type.灵植园]].土地个数.ToString();
            升级土地个数.SetItem();

            var 当前土地最高等级 = Instantiate(Resources.Load("Prefabs/Window/领主府/数值升级效果item"), 当前效果content.transform)
               .GetComponent<数值升级效果item>();
            当前土地最高等级.info = 多语言Config.Get多语言(618);
            当前土地最高等级.count = 道场Config.灵植园配置[PlayerData.S.建筑等级Dic[建筑Type.灵植园]].土地最高等级.ToString();
            当前土地最高等级.SetItem();

            var 升级土地最高等级 = Instantiate(Resources.Load("Prefabs/Window/领主府/数值升级效果item"), 升级效果content.transform)
               .GetComponent<数值升级效果item>();
            升级土地最高等级.info = 多语言Config.Get多语言(618);
            升级土地最高等级.count = 道场Config.灵植园配置[1+PlayerData.S.建筑等级Dic[建筑Type.灵植园]].土地最高等级.ToString();
            升级土地最高等级.SetItem();

            var 当前每道年青石数 = Instantiate(Resources.Load("Prefabs/Window/领主府/数值升级效果item"), 当前效果content.transform)
               .GetComponent<数值升级效果item>();
            当前每道年青石数.info = 多语言Config.Get多语言(619);
            当前每道年青石数.count = 道场Config.灵植园配置[PlayerData.S.建筑等级Dic[建筑Type.灵植园]].每道年青石数.ToString();
            当前每道年青石数.SetItem();

            var 升级每道年青石数 = Instantiate(Resources.Load("Prefabs/Window/领主府/数值升级效果item"), 升级效果content.transform)
               .GetComponent<数值升级效果item>();
            升级每道年青石数.info = 多语言Config.Get多语言(619);
            升级每道年青石数.count = 道场Config.灵植园配置[1+PlayerData.S.建筑等级Dic[建筑Type.灵植园]].每道年青石数.ToString();
            升级每道年青石数.SetItem();
            break;
         
         case 建筑Type.坊市:
            var 当前最高购买阶数 = Instantiate(Resources.Load("Prefabs/Window/领主府/数值升级效果item"), 当前效果content.transform)
               .GetComponent<数值升级效果item>();
            当前最高购买阶数.info = 多语言Config.Get多语言(620);
            当前最高购买阶数.count = 多语言Config.Get多语言阶数(道场Config.坊市配置[PlayerData.S.建筑等级Dic[建筑Type.坊市]].最高购买阶数);
            当前最高购买阶数.SetItem();

            var 升级最高购买阶数 = Instantiate(Resources.Load("Prefabs/Window/领主府/数值升级效果item"), 升级效果content.transform)
               .GetComponent<数值升级效果item>();
            升级最高购买阶数.info = 多语言Config.Get多语言(620);
            升级最高购买阶数.count = 多语言Config.Get多语言阶数(道场Config.坊市配置[1+PlayerData.S.建筑等级Dic[建筑Type.坊市]].最高购买阶数);
            升级最高购买阶数.SetItem();

            break;
         case 建筑Type.矿场:
            var 当前矿石速度 = Instantiate(Resources.Load("Prefabs/Window/领主府/数值升级效果item"), 当前效果content.transform)
               .GetComponent<数值升级效果item>();
            当前矿石速度.info = 多语言Config.Get多语言(621);
            当前矿石速度.count = 道场Config.矿场配置[PlayerData.S.建筑等级Dic[建筑Type.矿场]].数值+多语言Config.Get多语言(631);
            当前矿石速度.SetItem();
            
            var 升级矿石速度 = Instantiate(Resources.Load("Prefabs/Window/领主府/数值升级效果item"), 升级效果content.transform)
               .GetComponent<数值升级效果item>();
            升级矿石速度.info = 多语言Config.Get多语言(621);
            升级矿石速度.count = 道场Config.矿场配置[1+PlayerData.S.建筑等级Dic[建筑Type.矿场]].数值+多语言Config.Get多语言(631);
            升级矿石速度.SetItem();
            break;
         
         case 建筑Type.玄铁洞:
            var 当前玄铁速度 = Instantiate(Resources.Load("Prefabs/Window/领主府/数值升级效果item"), 当前效果content.transform)
               .GetComponent<数值升级效果item>();
            当前玄铁速度.info = 多语言Config.Get多语言(622);
            当前玄铁速度.count = 道场Config.玄铁洞配置[PlayerData.S.建筑等级Dic[建筑Type.玄铁洞]].数值+多语言Config.Get多语言(631);
            当前玄铁速度.SetItem();
            
            var 升级玄铁速度 = Instantiate(Resources.Load("Prefabs/Window/领主府/数值升级效果item"), 升级效果content.transform)
               .GetComponent<数值升级效果item>();
            升级玄铁速度.info = 多语言Config.Get多语言(622);
            升级玄铁速度.count = 道场Config.玄铁洞配置[1+PlayerData.S.建筑等级Dic[建筑Type.玄铁洞]].数值+多语言Config.Get多语言(631);
            升级玄铁速度.SetItem();
            break;
         
         case 建筑Type.地脉:
            var 当前玉髓速度 = Instantiate(Resources.Load("Prefabs/Window/领主府/数值升级效果item"), 当前效果content.transform)
               .GetComponent<数值升级效果item>();
            当前玉髓速度.info = 多语言Config.Get多语言(623);
            当前玉髓速度.count = 道场Config.地脉配置[PlayerData.S.建筑等级Dic[建筑Type.地脉]].数值+多语言Config.Get多语言(631);
            当前玉髓速度.SetItem();
            
            var 升级玉髓速度 = Instantiate(Resources.Load("Prefabs/Window/领主府/数值升级效果item"), 升级效果content.transform)
               .GetComponent<数值升级效果item>();
            升级玉髓速度.info = 多语言Config.Get多语言(623);
            升级玉髓速度.count = 道场Config.地脉配置[1+PlayerData.S.建筑等级Dic[建筑Type.地脉]].数值+多语言Config.Get多语言(631);
            升级玉髓速度.SetItem();
            break;
         
         case 建筑Type.功德碑:
            var 当前功德速度 = Instantiate(Resources.Load("Prefabs/Window/领主府/数值升级效果item"), 当前效果content.transform)
               .GetComponent<数值升级效果item>();
            当前功德速度.info = 多语言Config.Get多语言(624);
            当前功德速度.count = 道场Config.功德碑配置[PlayerData.S.建筑等级Dic[建筑Type.功德碑]].数值+多语言Config.Get多语言(631);
            当前功德速度.SetItem();
            
            var 升级功德速度 = Instantiate(Resources.Load("Prefabs/Window/领主府/数值升级效果item"), 升级效果content.transform)
               .GetComponent<数值升级效果item>();
            升级功德速度.info = 多语言Config.Get多语言(624);
            升级功德速度.count = 道场Config.功德碑配置[1+PlayerData.S.建筑等级Dic[建筑Type.功德碑]].数值+多语言Config.Get多语言(631);
            升级功德速度.SetItem();
            break;
         case 建筑Type.领主府:
            var 当前供奉个数 = Instantiate(Resources.Load("Prefabs/Window/领主府/数值升级效果item"), 当前效果content.transform)
               .GetComponent<数值升级效果item>();
            当前供奉个数.info = 多语言Config.Get多语言(625);
            当前供奉个数.count = 道场Config.领主府配置[PlayerData.S.建筑等级Dic[建筑Type.领主府]].供奉个数.ToString();
            当前供奉个数.SetItem();
            
            var 升级供奉个数 = Instantiate(Resources.Load("Prefabs/Window/领主府/数值升级效果item"), 升级效果content.transform)
               .GetComponent<数值升级效果item>();
            升级供奉个数.info = 多语言Config.Get多语言(625);
            升级供奉个数.count = 道场Config.领主府配置[1+PlayerData.S.建筑等级Dic[建筑Type.领主府]].供奉个数.ToString();
            升级供奉个数.SetItem();
            
            var 当前供奉申请个数 = Instantiate(Resources.Load("Prefabs/Window/领主府/数值升级效果item"), 当前效果content.transform)
               .GetComponent<数值升级效果item>();
            当前供奉申请个数 .info = 多语言Config.Get多语言(626);
            当前供奉申请个数 .count = 道场Config.领主府配置[PlayerData.S.建筑等级Dic[建筑Type.领主府]].供奉申请个数.ToString();
            当前供奉申请个数 .SetItem();
            
            var 升级供奉申请个数  = Instantiate(Resources.Load("Prefabs/Window/领主府/数值升级效果item"), 升级效果content.transform)
               .GetComponent<数值升级效果item>();
            升级供奉申请个数 .info = 多语言Config.Get多语言(626);
            升级供奉申请个数 .count = 道场Config.领主府配置[1+PlayerData.S.建筑等级Dic[建筑Type.领主府]].供奉申请个数.ToString();
            升级供奉申请个数 .SetItem();
            
            
            var 当前供奉保留个数 = Instantiate(Resources.Load("Prefabs/Window/领主府/数值升级效果item"), 当前效果content.transform)
               .GetComponent<数值升级效果item>();
            当前供奉保留个数 .info = 多语言Config.Get多语言(627);
            当前供奉保留个数 .count = 道场Config.领主府配置[PlayerData.S.建筑等级Dic[建筑Type.领主府]].供奉保留个数.ToString();
            当前供奉保留个数 .SetItem();
            
            var 升级供奉保留个数  = Instantiate(Resources.Load("Prefabs/Window/领主府/数值升级效果item"), 升级效果content.transform)
               .GetComponent<数值升级效果item>();
            升级供奉保留个数 .info = 多语言Config.Get多语言(627);
            升级供奉保留个数 .count = 道场Config.领主府配置[1+PlayerData.S.建筑等级Dic[建筑Type.领主府]].供奉保留个数.ToString();
            升级供奉保留个数 .SetItem();
         
            var 当前每道年供奉申请个数 = Instantiate(Resources.Load("Prefabs/Window/领主府/数值升级效果item"), 当前效果content.transform)
               .GetComponent<数值升级效果item>();
            当前每道年供奉申请个数 .info = 多语言Config.Get多语言(628);
            当前每道年供奉申请个数 .count = 道场Config.领主府配置[PlayerData.S.建筑等级Dic[建筑Type.领主府]].每道年供奉申请个数.ToString();
            当前每道年供奉申请个数 .SetItem();
            
            var 升级每道年供奉申请个数  = Instantiate(Resources.Load("Prefabs/Window/领主府/数值升级效果item"), 升级效果content.transform)
               .GetComponent<数值升级效果item>();
            升级每道年供奉申请个数 .info = 多语言Config.Get多语言(628);
            升级每道年供奉申请个数 .count = 道场Config.领主府配置[1+PlayerData.S.建筑等级Dic[建筑Type.领主府]].每道年供奉申请个数.ToString();
            升级每道年供奉申请个数 .SetItem();
            
            var 当前概率列表 = Instantiate(Resources.Load("Prefabs/Window/领主府/概率升级效果item"), 当前效果content.transform)
               .GetComponent<概率升级效果item>();
            当前概率列表.list = 道场Config.领主府配置[PlayerData.S.建筑等级Dic[建筑Type.领主府]].招募概率列表;
            当前概率列表.SetItem();
            
            var 升级概率列表 = Instantiate(Resources.Load("Prefabs/Window/领主府/概率升级效果item"), 升级效果content.transform)
               .GetComponent<概率升级效果item>();
            升级概率列表.list = 道场Config.领主府配置[1+PlayerData.S.建筑等级Dic[建筑Type.领主府]].招募概率列表;
            升级概率列表.SetItem();
            break;

         case 建筑Type.仙女阁:
            int 仙女殿等级 = PlayerData.S.建筑等级Dic[建筑Type.仙女阁];
            var 仙女殿当前配置 = 道场Config.仙女殿配置[仙女殿等级];
            var 仙女殿升级配置 = 道场Config.仙女殿配置.TryGetValue(仙女殿等级 + 1, out var 仙女殿下一级) ? 仙女殿下一级 : 仙女殿当前配置;

            var 当前仙子个数 = Instantiate(Resources.Load("Prefabs/Window/领主府/数值升级效果item"), 当前效果content.transform)
               .GetComponent<数值升级效果item>();
            当前仙子个数.info = 多语言Config.Get多语言(629);
            当前仙子个数.count = 仙女殿当前配置.仙子个数.ToString();
            当前仙子个数.SetItem();

            var 升级仙子个数 = Instantiate(Resources.Load("Prefabs/Window/领主府/数值升级效果item"), 升级效果content.transform)
               .GetComponent<数值升级效果item>();
            升级仙子个数.info = 多语言Config.Get多语言(630);
            升级仙子个数.count = 仙女殿升级配置.仙子个数.ToString();
            升级仙子个数.SetItem();
            break;
      }
   }
}
