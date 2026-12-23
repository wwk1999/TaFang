using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 强化弹窗 : MonoBehaviour
{
   public Image 装备标签;
   public RectTransform 布局;
   public 无暇提示弹窗 无暇提示弹窗;
   public Button 概率Button;
   public 洗练概率弹窗 概率弹窗;
   public Button ExitButton;
   public TextMeshProUGUI EquipName;
   public Image image;
   public Button 强化Button;
   public Button 洗练Button;
   public Image 强化字Image;
   public Image 洗练字Image;
   public Sprite 模式按钮选中图;
   public Sprite 模式按钮普通图;
   public TextMeshProUGUI 品质text;
   public TextMeshProUGUI levelText;
   public TextMeshProUGUI 当前等级;
   public TextMeshProUGUI 无暇conut;

   public TextMeshProUGUI 强化后等级;
   public TextMeshProUGUI 当前攻击力;
   public TextMeshProUGUI 强化后攻击力;
   public TextMeshProUGUI 当前词条效果;
   public TextMeshProUGUI 强化后词条效果;
   public TextMeshProUGUI 当前数量;
   public TextMeshProUGUI 强化需要数量;
   public Image 材料bg;
   public Image 材料image;
   public TextMeshProUGUI 材料Name;
   public TextMeshProUGUI 需要灵石Count;
   public TextMeshProUGUI 所有灵石Count;
   public Button 材料强化Button;
   public Button 材料洗练Button;
  
   public 附加属性item 绿附加属性;
   public 附加属性item 蓝附加属性;
   public 附加属性item 紫附加属性;
   public 附加属性item 橙附加属性;
   public 附加属性item 粉附加属性;
   public 附加属性item 红附加属性;
   public 附加属性item 彩附加属性;

   public 强化装备item 衣服;
   public 强化装备item 头盔;
   public 强化装备item 护手;
   public 强化装备item 鞋子;
   public 强化装备item 戒指;
   public 强化装备item 项链;

   public GameObject 无暇提示;
   public Toggle 荒无暇提示Toggle;
   public Toggle 洪无暇提示Toggle;
   public Toggle 宙无暇提示Toggle;
   public Toggle 宇无暇提示Toggle;
   public Toggle 天无暇提示Toggle;
   public Toggle 地无暇提示Toggle;
   public Toggle 玄无暇提示Toggle;
   
   [NonSerialized] public bool IsQiangHua=true;
   [NonSerialized] public EquipType equipType=EquipType.衣服;

   public void Set无暇Toggle()
   {
      荒无暇提示Toggle.isOn = PlayerData.S.领主荒无暇提示;
      洪无暇提示Toggle.isOn = PlayerData.S.领主洪无暇提示;
      宙无暇提示Toggle.isOn = PlayerData.S.领主宙无暇提示;
      宇无暇提示Toggle.isOn = PlayerData.S.领主宇无暇提示;
      天无暇提示Toggle.isOn = PlayerData.S.领主天无暇提示;
      地无暇提示Toggle.isOn = PlayerData.S.领主地无暇提示;
      玄无暇提示Toggle.isOn = PlayerData.S.领主玄无暇提示;
   }
   public void 洗练()
   {
      if (EquipConfig.GetEquipQuality(equipType) < QualityType.玄品)
      {
         ObserverModuleManager.S.SendEvent("SendUIToast","玄品之上才可以洗练");
         return;
      }
      QualityType equipQualityType=EquipConfig.GetEquipQuality(equipType);

      bool 是否有未锁无暇 = false;
      int index1 = 0;
      foreach (var item1 in PlayerData.S.装备附加属性Dic[equipType])
      {
         if (item1.无暇 && !item1.IsSuo && equipQualityType >= (QualityType)(index1 + 2))
         {
            switch (item1.QualityType)
            {
               case QualityType.玄品:
                  if (PlayerData.S.领主玄无暇提示)
                  {
                     无暇提示弹窗.gameObject.SetActive(true);
                     return;
                  }
                  break;
               case QualityType.地品:
                  if (PlayerData.S.领主地无暇提示)
                  {
                     无暇提示弹窗.gameObject.SetActive(true);
                     return;
                  }
                  break;
               case QualityType.天品:
                  if (PlayerData.S.领主天无暇提示)
                  {
                     无暇提示弹窗.gameObject.SetActive(true);
                     return;
                  }
                  break;
               case QualityType.宇品:
                  if (PlayerData.S.领主宇无暇提示)
                  {
                     无暇提示弹窗.gameObject.SetActive(true);
                     return;
                  }
                  break;
               case QualityType.宙品:
                  if (PlayerData.S.领主宙无暇提示)
                  {
                     无暇提示弹窗.gameObject.SetActive(true);
                     return;
                  }
                  break;
               case QualityType.洪品:
                  if (PlayerData.S.领主洪无暇提示)
                  {
                     无暇提示弹窗.gameObject.SetActive(true);
                     return;
                  }
                  break;
               case QualityType.荒品:
                  if (PlayerData.S.领主荒无暇提示)
                  {
                     无暇提示弹窗.gameObject.SetActive(true);
                     return;
                  }
                  break;
            }
         }
         index1++;
      }
      int 锁count = 0;
      foreach (var item1 in PlayerData.S.装备附加属性Dic[equipType])
      {
         if (item1.IsSuo )
         {
            锁count++;
         }
      }
      int level=PlayerData.S.EquipLevelDic[equipType];
      var item = EquipConfig.洗练材料Dic[EquipConfig.GetEquipQuality(level)];
      float cailiao = item.材料数量*(int)Math.Pow(2,锁count);
      float lingqi = EquipConfig.Get洗练灵气(item.灵气数量*(int)Math.Pow(2,锁count));
      if (PlayerData.S.PropListDic[PropType.灵石] < lingqi)
      {
         ObserverModuleManager.S.SendEvent("播放音效",音效Type.错误);

         ObserverModuleManager.S.SendEvent("SendUIToast","材料不足");
         return;
      }
      if (PlayerData.S.PropListDic[PropType.洗练石] < cailiao)
      {
         ObserverModuleManager.S.SendEvent("播放音效",音效Type.错误);

         ObserverModuleManager.S.SendEvent("SendUIToast","材料不足");
         return;
      }

      int index = 0;
      PlayerData.S.PropListDic[PropType.灵石] -= lingqi;
      PlayerData.S.PropListDic[PropType.洗练石] -= cailiao;
      
      foreach (var item1 in PlayerData.S.装备附加属性Dic[equipType])
      {
         if (!item1.IsSuo&&equipQualityType>=(QualityType)(index+2))
         {
            词条Item citiao = EquipConfig.Get词条(EquipConfig.GetEquipQuality(equipType));
            {
               item1.QualityType = citiao.QualityType;
               item1.附加属性Type = citiao.附加属性Type;
               item1.count = citiao.count;
               item1.无暇 = citiao.无暇;
            }
            index++;
         }
      }
      ObserverModuleManager.S.SendEvent("播放音效",音效Type.成功);
      PlayerData.S.任务完成字典[任务Type.领主装备洗练] = true;
      ObserverModuleManager.S.SendEvent("刷新任务栏");

      Set属性Panel();
      Set材料();
   }
   
   public void 无暇提示弹窗洗练()
   {
      if (EquipConfig.GetEquipQuality(equipType) < QualityType.玄品)
      {
         ObserverModuleManager.S.SendEvent("SendUIToast","玄品之上才可以洗练");
         return;
      }

      int 锁count = 0;
      foreach (var item1 in PlayerData.S.装备附加属性Dic[equipType])
      {
         if (item1.IsSuo )
         {
            锁count++;
         }
      }
      int level=PlayerData.S.EquipLevelDic[equipType];
      var item = EquipConfig.洗练材料Dic[EquipConfig.GetEquipQuality(level)];
      float cailiao = item.材料数量*(int)Math.Pow(2,锁count);
      float lingqi = EquipConfig.Get洗练灵气(item.灵气数量*(int)Math.Pow(2,锁count));
      if (PlayerData.S.PropListDic[PropType.灵石] < lingqi)
      {
         ObserverModuleManager.S.SendEvent("播放音效",音效Type.错误);

         ObserverModuleManager.S.SendEvent("SendUIToast","材料不足");
         return;
      }
      if (PlayerData.S.PropListDic[PropType.洗练石] < cailiao)
      {
         ObserverModuleManager.S.SendEvent("播放音效",音效Type.错误);

         ObserverModuleManager.S.SendEvent("SendUIToast","材料不足");
         return;
      }

      int index = 0;
      PlayerData.S.PropListDic[PropType.灵石] -= lingqi;
      PlayerData.S.PropListDic[PropType.洗练石] -= cailiao;
      QualityType equipQualityType=EquipConfig.GetEquipQuality(equipType);
    
      foreach (var item1 in PlayerData.S.装备附加属性Dic[equipType])
      {
         if (!item1.IsSuo&&equipQualityType>=(QualityType)(index+2))
         {
            词条Item citiao = EquipConfig.Get词条(EquipConfig.GetEquipQuality(equipType));
            {
               item1.QualityType = citiao.QualityType;
               item1.附加属性Type = citiao.附加属性Type;
               item1.count = citiao.count;
               item1.无暇 = citiao.无暇;
            }
            index++;
         }
      }
      ObserverModuleManager.S.SendEvent("播放音效",音效Type.成功);
      PlayerData.S.任务完成字典[任务Type.领主装备洗练] = true;
      ObserverModuleManager.S.SendEvent("刷新任务栏");

      Set属性Panel();
      Set材料();
   }
   public void 强化()
   {
      int level=PlayerData.S.EquipLevelDic[equipType];
      var item = EquipConfig.Get强化材料(level);
      float cailiao = item.材料数量;
      float lingqi = item.灵气数量;
      if (PlayerData.S.PropListDic[PropType.灵石] < lingqi)
      {
         ObserverModuleManager.S.SendEvent("播放音效",音效Type.错误);

         ObserverModuleManager.S.SendEvent("SendUIToast","材料不足");
         return;
      }

      switch (equipType)
      {
         case EquipType.头盔:
            if (PlayerData.S.PropListDic[PropType.头盔锻造石] < cailiao)
            {
               ObserverModuleManager.S.SendEvent("播放音效",音效Type.错误);

               ObserverModuleManager.S.SendEvent("SendUIToast","材料不足");
               return;
            }
            break;
         case EquipType.鞋子:
            if (PlayerData.S.PropListDic[PropType.鞋子锻造石] < cailiao)
            {
               ObserverModuleManager.S.SendEvent("播放音效",音效Type.错误);

               ObserverModuleManager.S.SendEvent("SendUIToast","材料不足");
               return;
            }
            break;
         case EquipType.护手:
            if (PlayerData.S.PropListDic[PropType.护手锻造石] < cailiao)
            {
               ObserverModuleManager.S.SendEvent("播放音效",音效Type.错误);

               ObserverModuleManager.S.SendEvent("SendUIToast","材料不足");
               return;
            }
            break;
         case EquipType.衣服:
            if (PlayerData.S.PropListDic[PropType.衣服锻造石] < cailiao)
            {
               ObserverModuleManager.S.SendEvent("播放音效",音效Type.错误);

               ObserverModuleManager.S.SendEvent("SendUIToast","材料不足");
               return;
            }
            break;
         case EquipType.项链:
            if (PlayerData.S.PropListDic[PropType.项链锻造石] < cailiao)
            {
               ObserverModuleManager.S.SendEvent("播放音效",音效Type.错误);

               ObserverModuleManager.S.SendEvent("SendUIToast","材料不足");
               return;
            }
            break;
         case EquipType.戒指:
            if (PlayerData.S.PropListDic[PropType.戒指锻造石] < cailiao)
            {
               ObserverModuleManager.S.SendEvent("播放音效",音效Type.错误);

               ObserverModuleManager.S.SendEvent("SendUIToast","材料不足");
               return;
            }
            break;
      }

      PlayerData.S.PropListDic[PropType.灵石] -= lingqi;
      switch (equipType)
      {
         case EquipType.头盔:
            PlayerData.S.PropListDic[PropType.头盔锻造石] -= cailiao;
            break;
         case EquipType.戒指:
            PlayerData.S.PropListDic[PropType.戒指锻造石] -= cailiao;
            break;
         case EquipType.项链:
            PlayerData.S.PropListDic[PropType.项链锻造石] -= cailiao;
            break;
         case EquipType.护手:
            PlayerData.S.PropListDic[PropType.护手锻造石] -= cailiao;
            break;
         case EquipType.衣服:
            PlayerData.S.PropListDic[PropType.衣服锻造石] -= cailiao;
            break;
         case EquipType.鞋子:
            PlayerData.S.PropListDic[PropType.鞋子锻造石] -= cailiao;
            break;
      }

      PlayerData.S.EquipLevelDic[equipType]++;
      ObserverModuleManager.S.SendEvent("播放音效",音效Type.成功);

      ObserverModuleManager.S.SendEvent("SendUIToast","强化成功");
      PlayerData.S.任务完成字典[任务Type.领主装备强化] = true;
      ObserverModuleManager.S.SendEvent("刷新任务栏");


      if (PlayerData.S.EquipLevelDic[equipType] == 11)
      {
         词条Item item1 = EquipConfig.Get词条(QualityType.玄品);
         PlayerData.S.装备附加属性Dic[equipType][0].QualityType = item1.QualityType;
         PlayerData.S.装备附加属性Dic[equipType][0].附加属性Type = item1.附加属性Type;
         PlayerData.S.装备附加属性Dic[equipType][0].count = item1.count;
         ObserverModuleManager.S.SendEvent("刷新装备");
      }
      if (PlayerData.S.EquipLevelDic[equipType] == 21)
      {
         词条Item item1 = EquipConfig.Get词条(QualityType.地品);
         PlayerData.S.装备附加属性Dic[equipType][1].QualityType = item1.QualityType;
         PlayerData.S.装备附加属性Dic[equipType][1].附加属性Type = item1.附加属性Type;
         PlayerData.S.装备附加属性Dic[equipType][1].count = item1.count;

         ObserverModuleManager.S.SendEvent("刷新装备");

      }
      if (PlayerData.S.EquipLevelDic[equipType] == 31)
      {
         词条Item item1 = EquipConfig.Get词条(QualityType.天品);
         PlayerData.S.装备附加属性Dic[equipType][2].QualityType = item1.QualityType;
         PlayerData.S.装备附加属性Dic[equipType][2].附加属性Type = item1.附加属性Type;
         PlayerData.S.装备附加属性Dic[equipType][2].count = item1.count;

         ObserverModuleManager.S.SendEvent("刷新装备");

      }
      if (PlayerData.S.EquipLevelDic[equipType] == 41)
      {
         词条Item item1 = EquipConfig.Get词条(QualityType.宇品);
         PlayerData.S.装备附加属性Dic[equipType][3].QualityType = item1.QualityType;
         PlayerData.S.装备附加属性Dic[equipType][3].附加属性Type = item1.附加属性Type;
         PlayerData.S.装备附加属性Dic[equipType][3].count = item1.count;

         ObserverModuleManager.S.SendEvent("刷新装备");

      }
      if (PlayerData.S.EquipLevelDic[equipType] == 51)
      {
         词条Item item1 = EquipConfig.Get词条(QualityType.宙品);
         PlayerData.S.装备附加属性Dic[equipType][4].QualityType = item1.QualityType;
         PlayerData.S.装备附加属性Dic[equipType][4].附加属性Type = item1.附加属性Type;
         PlayerData.S.装备附加属性Dic[equipType][4].count = item1.count;

         ObserverModuleManager.S.SendEvent("刷新装备");

      }
      if (PlayerData.S.EquipLevelDic[equipType] == 61)
      {
         词条Item item1 = EquipConfig.Get词条(QualityType.洪品);
         PlayerData.S.装备附加属性Dic[equipType][5].QualityType = item1.QualityType;
         PlayerData.S.装备附加属性Dic[equipType][5].附加属性Type = item1.附加属性Type;
         PlayerData.S.装备附加属性Dic[equipType][5].count = item1.count;

         ObserverModuleManager.S.SendEvent("刷新装备");

      }
      if (PlayerData.S.EquipLevelDic[equipType] == 71)
      {
         词条Item item1 = EquipConfig.Get词条(QualityType.荒品);
         PlayerData.S.装备附加属性Dic[equipType][6].QualityType = item1.QualityType;
         PlayerData.S.装备附加属性Dic[equipType][6].附加属性Type = item1.附加属性Type;
         PlayerData.S.装备附加属性Dic[equipType][6].count = item1.count;

         ObserverModuleManager.S.SendEvent("刷新装备");

      }
      
      Set装备();
      Set强化Info();
      Set属性Panel();
      Set材料();
   }
   public void 强化装备Item点击(object[] obj)
   {
      EquipType type=(EquipType)obj[0];
      equipType = type;
      Set装备();
      Set强化Info();
      Set属性Panel();
      Set材料();
   }

   public void 刷新材料(object[] obj)
   {
      Set材料();
   }

   private void OnDestroy()
   {
      ObserverModuleManager.S.RegisterEvent("无暇确定洗练",无暇确定洗练);
      ObserverModuleManager.S.UnRegisterEvent("刷新材料",刷新材料);
      ObserverModuleManager.S.UnRegisterEvent("强化装备Item点击",强化装备Item点击);
   }

   public void 无暇确定洗练(object[] obj)
   {
      无暇提示弹窗洗练();
      Set材料();
   }
   private void Start()
   {
      ObserverModuleManager.S.RegisterEvent("无暇确定洗练",无暇确定洗练);
      ObserverModuleManager.S.RegisterEvent("刷新材料",刷新材料);
      ObserverModuleManager.S.RegisterEvent("强化装备Item点击",强化装备Item点击);
      ObserverModuleManager.S.SendEvent("强化弹窗装备点击",equipType);
      荒无暇提示Toggle.onValueChanged.AddListener(delegate
      {
         PlayerData.S.领主荒无暇提示 = 荒无暇提示Toggle.isOn;
      });
      洪无暇提示Toggle.onValueChanged.AddListener(delegate
      {
         PlayerData.S.领主洪无暇提示 = 洪无暇提示Toggle.isOn;
      });
      宙无暇提示Toggle.onValueChanged.AddListener(delegate
      {
         PlayerData.S.领主宙无暇提示 = 宙无暇提示Toggle.isOn;
      });
      宇无暇提示Toggle.onValueChanged.AddListener(delegate
      {
         PlayerData.S.领主宇无暇提示 = 宇无暇提示Toggle.isOn;
      });
      天无暇提示Toggle.onValueChanged.AddListener(delegate
      {
         PlayerData.S.领主天无暇提示 = 天无暇提示Toggle.isOn;
      });
      地无暇提示Toggle.onValueChanged.AddListener(delegate
      {
         PlayerData.S.领主地无暇提示 = 地无暇提示Toggle.isOn;
      });
      玄无暇提示Toggle.onValueChanged.AddListener(delegate
      {
         PlayerData.S.领主玄无暇提示 = 玄无暇提示Toggle.isOn;
      });
      概率Button.onClick.AddListener(() =>
      {
         概率弹窗.EquipQualityType = EquipConfig.GetEquipQuality(PlayerData.S.EquipLevelDic[equipType]);
         if (概率弹窗.EquipQualityType < QualityType.玄品)
         {
            概率弹窗.EquipQualityType = QualityType.玄品;
         }
         概率弹窗.gameObject.SetActive(true);
      });
      强化Button.onClick.AddListener(() =>
      {
         IsQiangHua=true;
         Set强化Info();
         Set属性Panel();
         Set材料();
      });
      洗练Button.onClick.AddListener(() =>
      {
         IsQiangHua=false;
         Set强化Info();
         Set属性Panel();
         Set材料();
      });
      ExitButton.onClick.AddListener(() =>
      {
         gameObject.SetActive(false);
      });
      材料强化Button.onClick.AddListener(() =>
         {
            强化();
         });
      材料洗练Button.onClick.AddListener(() =>
      {
         洗练();
         Set材料();
      });
   }

   public void Set材料()
   {
      if (IsQiangHua)
      {
         无暇提示.gameObject.SetActive(false);
         概率Button.gameObject.SetActive(false);
         材料强化Button.gameObject.SetActive(true);
         材料洗练Button.gameObject.SetActive(false);
         所有灵石Count.text=PlayerData.S.格式化数字(PlayerData.S.PropListDic[PropType.灵石]);
         switch (equipType)
         {
            case EquipType.头盔:
               材料image.sprite = ResourcesConfig.头盔锻造石;
               材料Name.text = PropConfig.Get多语言PropName(PropType.头盔锻造石);
               
               var item = EquipConfig.Get强化材料(PlayerData.S.EquipLevelDic[equipType]);
               float cailiao = item.材料数量;
               float lingqi = EquipConfig.Get洗练灵气(item.灵气数量);
               
               当前数量.text = PlayerData.S.PropListDic[PropType.头盔锻造石].ToString();
               强化需要数量.text = PlayerData.S.格式化数字(cailiao);
               需要灵石Count.text=PlayerData.S.格式化数字(lingqi);
               break;
            case EquipType.鞋子:
               材料image.sprite = ResourcesConfig.鞋子锻造石;
               材料Name.text = PropConfig.Get多语言PropName(PropType.鞋子锻造石);
               var item1 = EquipConfig.Get强化材料(PlayerData.S.EquipLevelDic[equipType]);
               float cailiao1 = item1.材料数量;
               float lingqi1 = EquipConfig.Get洗练灵气(item1.灵气数量);
               
               当前数量.text = PlayerData.S.PropListDic[PropType.鞋子锻造石].ToString();
               强化需要数量.text = PlayerData.S.格式化数字(cailiao1);
               需要灵石Count.text=PlayerData.S.格式化数字(lingqi1);
               break;
            case EquipType.护手:
               材料image.sprite = ResourcesConfig.护手锻造石;
               材料Name.text = PropConfig.Get多语言PropName(PropType.护手锻造石);
               var item2 = EquipConfig.Get强化材料(PlayerData.S.EquipLevelDic[equipType]);
               float cailiao2 = item2.材料数量;
               float lingqi2 = EquipConfig.Get洗练灵气(item2.灵气数量);
               
               当前数量.text = PlayerData.S.PropListDic[PropType.护手锻造石].ToString();
               强化需要数量.text = PlayerData.S.格式化数字(cailiao2);
               需要灵石Count.text=PlayerData.S.格式化数字(lingqi2);
               break;
            case EquipType.衣服:
               材料image.sprite = ResourcesConfig.衣服锻造石;
               材料Name.text = PropConfig.Get多语言PropName(PropType.衣服锻造石);
               var item3 = EquipConfig.Get强化材料(PlayerData.S.EquipLevelDic[equipType]);
               float cailiao3 = item3.材料数量;
               float lingqi3 = EquipConfig.Get洗练灵气(item3.灵气数量);
               
               当前数量.text = PlayerData.S.PropListDic[PropType.衣服锻造石].ToString();
               强化需要数量.text = PlayerData.S.格式化数字(cailiao3);
               需要灵石Count.text=PlayerData.S.格式化数字(lingqi3);
               break;
            case EquipType.戒指:
               材料image.sprite = ResourcesConfig.戒指锻造石;
               材料Name.text = PropConfig.Get多语言PropName(PropType.戒指锻造石);
               var item4 = EquipConfig.Get强化材料(PlayerData.S.EquipLevelDic[equipType]);
               float cailiao4 = item4.材料数量;
               float lingqi4 = EquipConfig.Get洗练灵气(item4.灵气数量);
               
               当前数量.text = PlayerData.S.PropListDic[PropType.戒指锻造石].ToString();
               强化需要数量.text = PlayerData.S.格式化数字(cailiao4);
               需要灵石Count.text=PlayerData.S.格式化数字(lingqi4);
               break;
            case EquipType.项链:
               材料image.sprite = ResourcesConfig.项链锻造石;
               材料Name.text = PropConfig.Get多语言PropName(PropType.项链锻造石);
               var item5 = EquipConfig.Get强化材料(PlayerData.S.EquipLevelDic[equipType]);
               float cailiao5 = item5.材料数量;
               float lingqi5 = EquipConfig.Get洗练灵气(item5.灵气数量);
               
               当前数量.text = PlayerData.S.PropListDic[PropType.项链锻造石].ToString();
               强化需要数量.text = PlayerData.S.格式化数字(cailiao5);
               需要灵石Count.text=PlayerData.S.格式化数字(lingqi5);
               break;
         }
      }
      else
      {
         无暇提示.gameObject.SetActive(true);
         int 锁count = 0;
         foreach (var item1 in PlayerData.S.装备附加属性Dic[equipType])
         {
            if (item1.IsSuo )
            {
               锁count++;
            }
         }
         概率Button.gameObject.SetActive(true);
         材料Name.text = PropConfig.Get多语言PropName(PropType.洗练石);
         材料强化Button.gameObject.SetActive(false);
         材料洗练Button.gameObject.SetActive(true);
         材料image.sprite = ResourcesConfig.洗练石;
         当前数量.text = PlayerData.S.PropListDic[PropType.洗练石].ToString();
         所有灵石Count.text=PlayerData.S.格式化数字(PlayerData.S.PropListDic[PropType.灵石]);
         强化需要数量.text = (EquipConfig.洗练材料Dic[EquipConfig.GetEquipQuality(equipType)].材料数量*Math.Pow(2,锁count)).ToString();
         需要灵石Count.text=PlayerData.S.格式化数字(EquipConfig.洗练材料Dic[EquipConfig.GetEquipQuality(equipType)].灵气数量*Math.Pow(2,锁count)).ToString();
      }

      StartCoroutine(延迟刷新());
   }

   IEnumerator 延迟刷新()
   {
      yield return null;
      LayoutRebuilder.ForceRebuildLayoutImmediate(布局);
      Canvas.ForceUpdateCanvases();
   }

   /// <summary>让数字文本按内容自适应宽度，避免文字变长后溢出固定框导致重叠</summary>
   private void 自适应文字宽度(TextMeshProUGUI text)
   {
      if (text == null) return;
      var 适配 = text.GetComponent<ContentSizeFitter>();
      if (适配 == null) 适配 = text.gameObject.AddComponent<ContentSizeFitter>();
      适配.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
   }

   public void Set装备()
   {
      衣服.equipType = EquipType.衣服;
      衣服.clickType = equipType;
      衣服.SetItem();
      头盔.clickType = equipType;
      头盔.equipType = EquipType.头盔;
      头盔.SetItem();
      护手.clickType = equipType;
      护手.equipType = EquipType.护手;
      护手.SetItem();
      鞋子.clickType = equipType;
      鞋子.equipType = EquipType.鞋子;
      鞋子.SetItem();
      项链.clickType = equipType;
      项链.equipType = EquipType.项链;
      项链.SetItem();
      戒指.clickType = equipType;
      戒指.equipType = EquipType.戒指;
      戒指.SetItem();
   }
   public void Set属性Panel()
   {
      int count = 0;
      foreach (var item in PlayerData.S.装备附加属性Dic[equipType])
      {
         if(item.无暇)
         { 
            count++;
         }
      }
      无暇conut.text=count.ToString();
      当前等级.text = "+" + PlayerData.S.EquipLevelDic[equipType];
      强化后等级.text = "+" + (PlayerData.S.EquipLevelDic[equipType]+1);
      当前攻击力.text = "攻击力+"+PlayerData.S.格式化数字(EquipConfig.Get装备基础攻击力(PlayerData.S.EquipLevelDic[equipType]));
      强化后攻击力.text = "攻击力+"+PlayerData.S.格式化数字(EquipConfig.Get装备基础攻击力(PlayerData.S.EquipLevelDic[equipType]+1));
      当前词条效果.text = "词条效果+"+2*PlayerData.S.EquipLevelDic[equipType]+"%";
      强化后词条效果.text = "词条效果+"+2*(PlayerData.S.EquipLevelDic[equipType]+1)+"%";
      绿附加属性.JieSuoQualityType = QualityType.玄品;
      绿附加属性.EquipType = equipType;
      绿附加属性.IsQiangHua = IsQiangHua;
      绿附加属性.SetItem();
      蓝附加属性.JieSuoQualityType = QualityType.地品;
      蓝附加属性.EquipType = equipType;
      蓝附加属性.IsQiangHua = IsQiangHua;
      蓝附加属性.SetItem();
      紫附加属性.JieSuoQualityType = QualityType.天品;
      紫附加属性.EquipType = equipType;
      紫附加属性.IsQiangHua = IsQiangHua;
      紫附加属性.SetItem();
      橙附加属性.JieSuoQualityType = QualityType.宇品;
      橙附加属性.EquipType = equipType;
      橙附加属性.IsQiangHua = IsQiangHua;
      橙附加属性.SetItem();
      粉附加属性.JieSuoQualityType = QualityType.宙品;
      粉附加属性.EquipType = equipType;
      粉附加属性.IsQiangHua = IsQiangHua;
      粉附加属性.SetItem();
      红附加属性.JieSuoQualityType = QualityType.洪品;
      红附加属性.EquipType = equipType;
      红附加属性.IsQiangHua = IsQiangHua;
      红附加属性.SetItem();
      彩附加属性.JieSuoQualityType = QualityType.荒品;
      彩附加属性.EquipType = equipType;
      彩附加属性.IsQiangHua = IsQiangHua;
      彩附加属性.SetItem();
   }
   public void Set强化Info()
   {
      装备标签.sprite = ResourcesConfig.Get词条标签(EquipConfig.GetEquipQuality(equipType));
      EquipName.text=EquipConfig.EquipNameDic[equipType][(int)(EquipConfig.GetEquipQuality(equipType)-1)];
      image.sprite=ResourcesConfig.GetEquipSprite(equipType, EquipConfig.GetEquipQuality(equipType));
      levelText.text=PlayerData.S.EquipLevelDic[equipType].ToString();
      if (品质text != null)
      {
         品质text.text=PropConfig.QualityNameDic[EquipConfig.GetEquipQuality(equipType)];
      }
      if (IsQiangHua)
      {
         强化Button.image.sprite = 模式按钮选中图;
         洗练Button.image.sprite = 模式按钮普通图;
         if (强化字Image != null) 强化字Image.color = Color.white;
         if (洗练字Image != null) 洗练字Image.color = new Color(0.62f, 0.62f, 0.62f, 1f);
      }
      else
      {
         强化Button.image.sprite = 模式按钮普通图;
         洗练Button.image.sprite = 模式按钮选中图;
         if (强化字Image != null) 强化字Image.color = new Color(0.62f, 0.62f, 0.62f, 1f);
         if (洗练字Image != null) 洗练字Image.color = Color.white;
      }
   }
   private void OnEnable()
   {
      Set无暇Toggle();
      Set装备();
      Set强化Info();
      Set属性Panel();
      Set材料();
   }

   private void OnDisable()
   {
   }

   private void 语言切换时刷新()
   {
      Set装备();
      Set强化Info();
      Set属性Panel();
      Set材料();
   }
}
