using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class 世界树窗口 : MonoBehaviour
{
   public Button mask按钮;

     public GameObject 关卡列表GameObj;
   public TextMeshProUGUI 关卡名;
   public GameObject 掉落GameObject;
   public GameObject 英雄派遣GameObject;
   public TextMeshProUGUI 掉落数量;
   public TextMeshProUGUI 年数;
   public TextMeshProUGUI 元素;
   public TextMeshProUGUI 星级;
   public Button 当前收获Button;
   public Button 寻宝按钮;
   public TextMeshProUGUI 寻宝按钮Text;
   public Toggle 重复寻宝;
   public Button 概率Button;
   public Button ExitButton;
   public Image 地景;
   public 世界树英雄派遣弹窗 世界树英雄派遣弹窗;
   public 世界树当前收获弹窗 世界树当前收获弹窗;
   public 世界树概率弹窗 世界树概率弹窗;
   public string get数字(int count)
   {
      switch (count)
      {
         case 1:
            return "一";
         case 2:
            return "二";
         case 3:
            return "三";
         case 4:
            return "四";
         case 5:
            return "五";
         case 6:
            return "六";
         case 7:
            return "七";
         case 8:
            return "八";
         case 9:
            return "九";
         case 10:
            return "十";
      }

      return null;
   }

   public void 刷新世界树窗口(object[] obj)
   {
      ObserverModuleManager.S.SendEvent("世界树按钮点击", HeroWindowController.S.当前世界树层数);
   }

   private void OnDestroy()
   {
      ObserverModuleManager.S.UnRegisterEvent("刷新世界树关卡列表",刷新关卡列表);
      ObserverModuleManager.S.UnRegisterEvent("世界树按钮点击",世界树按钮点击);
      ObserverModuleManager.S.UnRegisterEvent("刷新世界树窗口",刷新世界树窗口);
      ObserverModuleManager.S.UnRegisterEvent("显示世界树英雄派遣弹窗",显示世界树英雄派遣弹窗);
   }

   public void 显示世界树英雄派遣弹窗(object[] obj)
   {
      世界树英雄派遣弹窗.gameObject.SetActive(true);
   }
   private void On重复寻宝切换(bool isOn)
   {
      if (isOn)
      {
         PlayerData.S.世界树寻宝Dic[HeroWindowController.S.当前世界树层数].重复 = true;
      }
      else
      {
         PlayerData.S.世界树寻宝Dic[HeroWindowController.S.当前世界树层数].重复 = false;
      }
   }
   private void Start()
   {
      mask按钮.onClick.AddListener(() =>
      {
         gameObject.SetActive(false);
      });
   }

   public void 刷新关卡列表(object[] obj)
   {
      Show关卡列表();
   }
   private void Awake()
   {
      ObserverModuleManager.S.RegisterEvent("刷新关卡列表",刷新关卡列表);
      ObserverModuleManager.S.RegisterEvent("世界树按钮点击",世界树按钮点击);
      ObserverModuleManager.S.RegisterEvent("刷新世界树窗口",刷新世界树窗口);
      ObserverModuleManager.S.RegisterEvent("显示世界树英雄派遣弹窗",显示世界树英雄派遣弹窗);
      ExitButton.onClick.AddListener(() =>
      {
         gameObject.SetActive(false);
      });
      概率Button.onClick.AddListener(() =>
      {
         世界树概率弹窗.gameObject.SetActive(true);
      });
      当前收获Button.onClick.AddListener(() =>
      {
         世界树当前收获弹窗.gameObject.SetActive(true);
      });
      重复寻宝.onValueChanged.AddListener(On重复寻宝切换);      
      寻宝按钮.onClick.AddListener(() =>
      {
         bool flag = true;
         foreach (var item in PlayerData.S.世界树英雄派遣Dic[HeroWindowController.S.当前世界树层数])
         {
            if (item == HeroType.None)
            {
               flag = false;
            }
         }

         if (!flag)
         {
            ObserverModuleManager.S.SendEvent("播放音效",音效Type.错误);

            ObserverModuleManager.S.SendEvent("SendUIToast","请选择英雄派遣");
            return;
         }

         float 技能树寻宝速度加成 = 0;
         foreach (var item in PlayerData.S.世界树英雄派遣Dic[HeroWindowController.S.当前世界树层数])
         {
            技能树寻宝速度加成 += 英雄技能树Config.Get英雄技能树属性(item).寻宝速度;
         }
         

         PlayerData.S.世界树寻宝Dic[HeroWindowController.S.当前世界树层数].寻宝 = true;
         PlayerData.S.世界树寻宝Dic[HeroWindowController.S.当前世界树层数].time =
            世界树Config.世界树关卡Dic[HeroWindowController.S.当前世界树层数].需要年数 * 属性config.每年秒数/(1f+技能树寻宝速度加成/100f);
         寻宝按钮.interactable = false;
         Show关卡列表();
         ObserverModuleManager.S.SendEvent("世界树英雄派遣Item刷新");

      });
   }

   public void Show关卡列表()
   {
      foreach (Transform item in 关卡列表GameObj.transform)
      {
         Destroy(item.gameObject);
      }

      for (int i = 1; i <= 9; i++)
      {
         var 关卡item = Instantiate(Resources.Load("Prefabs/Window/世界树关卡item"), 关卡列表GameObj.transform)
            .GetComponent<世界树关卡item>();
         关卡item.层数 = i;
         关卡item.SetItem();
      }
   }

   private void OnEnable()
   {
      Show关卡列表();
      HeroWindowController.S.当前世界树层数 = 世界树Config.Get世界树最大层数();
      ObserverModuleManager.S.SendEvent("世界树按钮点击", 世界树Config.Get世界树最大层数());
   }

   public void 世界树按钮点击(object[] obj)
   {
      int 层数=(int)obj[0];
      HeroWindowController.S.当前世界树层数 = 层数;
      关卡名.text = "第" + get数字(层数) + "层";
      foreach (Transform item in 掉落GameObject.transform)
      {
         Destroy(item.gameObject);
      }
      foreach (Transform item in 英雄派遣GameObject.transform)
      {
         Destroy(item.gameObject);
      }

      var list = 世界树Config.世界树关卡Dic[层数].list;
      foreach (var item in list)
      {
         var 掉落item = Instantiate(Resources.Load("Prefabs/Window/秘境掉落item"), 掉落GameObject.transform)
            .GetComponent<秘境掉落item>();
         掉落item.Quality = item.quality;
         掉落item.SetItem();
      }
      int count=0;
      foreach (var item in PlayerData.S.世界树英雄派遣Dic[层数])
      {
         var 英雄派遣item = Instantiate(Resources.Load("Prefabs/Window/世界树英雄派遣item"), 英雄派遣GameObject.transform)
                     .GetComponent<世界树英雄派遣item>();
         英雄派遣item.HeroType=item;
         英雄派遣item.index = count;
         英雄派遣item.SetItem();
         count++;
      }

      掉落数量.text = 世界树Config.世界树关卡Dic[层数].掉落数量.ToString();
      年数.text = 世界树Config.世界树关卡Dic[层数].需要年数.ToString();
      元素.text = HeroConfig.Get元素string(世界树Config.世界树关卡Dic[层数].需要英雄元素);
      星级.text=世界树Config.世界树关卡Dic[层数].需要境界.ToString();
      bool 寻宝=PlayerData.S.世界树寻宝Dic[HeroWindowController.S.当前世界树层数].寻宝;
      寻宝按钮.interactable = !寻宝;
      if (寻宝)
      {
         寻宝按钮Text.text = "寻宝中(剩余" + (int)PlayerData.S.世界树寻宝Dic[HeroWindowController.S.当前世界树层数].time+")";
      }
      else
      {
         寻宝按钮Text.text = "寻宝";
      }

      重复寻宝.isOn = PlayerData.S.世界树寻宝Dic[HeroWindowController.S.当前世界树层数].重复;
   }

   private void Update()
   {
      bool 寻宝=PlayerData.S.世界树寻宝Dic[HeroWindowController.S.当前世界树层数].寻宝;
      寻宝按钮.interactable = !寻宝;
      if (寻宝)
      {
         寻宝按钮Text.text = "寻宝中(剩余" + (int)PlayerData.S.世界树寻宝Dic[HeroWindowController.S.当前世界树层数].time+"S)";
      }
      else
      {
         寻宝按钮Text.text = "寻宝";
      }
   }
}
