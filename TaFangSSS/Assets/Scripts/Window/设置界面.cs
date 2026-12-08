using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 设置界面 : MonoBehaviour
{
   public Button 结束游戏;
   public Button 元素人人为我;
   public Button 职业人人为我;

   public Button maskButton;
   public Button exitButton;
   public TMP_Dropdown  语言Dropdown;
   public TMP_Dropdown  分辨率Dropdown;
   public Slider BGMSlider;
   public Slider 音效Slider;
   public Button 窗口模式Toggle;

   public void Set开关()
   {
      if (PlayerData.S.是否窗口)
      {
         窗口模式Toggle.image.sprite = ResourcesConfig.toggle亮;
      }
      else
      {
         窗口模式Toggle.image.sprite = ResourcesConfig.toggle暗;
      }
      
      if (PlayerData.S.元素人人为我开关)
      {
         元素人人为我.image.sprite = ResourcesConfig.toggle亮;
      }
      else
      {
         元素人人为我.image.sprite = ResourcesConfig.toggle暗;
      }
      if (PlayerData.S.职业人人为我开关)
      {
         职业人人为我.image.sprite = ResourcesConfig.toggle亮;
      }
      else
      {
         职业人人为我.image.sprite = ResourcesConfig.toggle暗;
      }
   }
  
   public void Start()
   {
      // 在开始界面打开设置时，ResourcesConfig.Init 还没执行（资源初始化在进入 StartLoadScene 后才做），
      // 这里兜底加载开关图标，避免 toggle 显示成空白方块
      if (ResourcesConfig.toggle亮 == null) ResourcesConfig.toggle亮 = Resources.Load<Sprite>("Sprite/按钮/toggle亮");
      if (ResourcesConfig.toggle暗 == null) ResourcesConfig.toggle暗 = Resources.Load<Sprite>("Sprite/按钮/toggle暗");
      Set开关();
      结束游戏.onClick.AddListener(() =>
      {
         // 先存盘，等后台落盘真正写完再退出，避免最后一次保存没写完进程就结束
         StoreController.S.SaveStoreData();
         StoreController.S.等待后台保存完成(5f);
         Application.Quit();
      });
      元素人人为我.onClick.AddListener(() =>
      {
         PlayerData.S.元素人人为我开关 = !PlayerData.S.元素人人为我开关;
         Set开关();
      });
      职业人人为我.onClick.AddListener(() =>
      {
         PlayerData.S.职业人人为我开关 = !PlayerData.S.职业人人为我开关;
         Set开关();
      });
      BGMSlider.value = PlayerData.S.BGM音量;
      音效Slider.value = PlayerData.S.音效音量;
      窗口模式Toggle.image.sprite = PlayerData.S.是否窗口?ResourcesConfig.toggle亮:ResourcesConfig.toggle暗;
      switch (PlayerData.S.当前语言)
      {
         case 语言Type.简体中文:
            语言Dropdown.value = 0;
            break;
         case 语言Type.繁体中文:
            语言Dropdown.value = 1;
            break;
         case 语言Type.英文:
            语言Dropdown.value = 2;
            break;
         case 语言Type.日文:
            语言Dropdown.value = 3;
            break;
         case 语言Type.韩文:
            语言Dropdown.value = 4;
            break;
         case 语言Type.泰文:
            语言Dropdown.value = 5;
            break;
      }
      switch (PlayerData.S.分辨率.x)
      {
         case 2560:
            分辨率Dropdown.value = 0;
            break;
         case 1920:
            分辨率Dropdown.value = 1;
            break;
         case 1366:
            分辨率Dropdown.value = 2;
            break;
      }
      
      maskButton.onClick.AddListener(() => { Destroy(gameObject); });
      exitButton.onClick.AddListener(() => { Destroy(gameObject); });
     
      BGMSlider.onValueChanged.AddListener(delegate
      {
         PlayerData.S.BGM音量 = BGMSlider.value;
         ObserverModuleManager.S.SendEvent("设置BGM音量");
      });
      音效Slider.onValueChanged.AddListener(delegate
      {
         PlayerData.S.音效音量 = 音效Slider.value;
         ObserverModuleManager.S.SendEvent("设置音效音量");
      });
      窗口模式Toggle.onClick.AddListener(delegate
      {
         PlayerData.S.是否窗口=!PlayerData.S.是否窗口;
         int x = (int)PlayerData.S.分辨率.x;
         int y = (int)PlayerData.S.分辨率.y;
         if (!PlayerData.S.是否窗口)
         {
            Screen.fullScreenMode = FullScreenMode.ExclusiveFullScreen;
            Screen.SetResolution(x, y, FullScreenMode.ExclusiveFullScreen);
         }
         else
         {
            Screen.fullScreenMode = FullScreenMode.Windowed;
            Screen.SetResolution(x, y, FullScreenMode.Windowed);
         }
         Set开关();
         StoreController.S.SaveStoreData();
      }
   );
      语言Dropdown.onValueChanged.AddListener(delegate
      {
         多语言Config.设置语言((语言Type)语言Dropdown.value);
      });

   分辨率Dropdown.onValueChanged.AddListener(delegate
      {
         FullScreenMode mode = PlayerData.S.是否窗口 ? FullScreenMode.Windowed : FullScreenMode.ExclusiveFullScreen;
         switch (分辨率Dropdown.value)
         {
            case 0:
               PlayerData.S.分辨率 = new Vector2(2560, 1440);
               Screen.SetResolution(2560, 1440, mode);
               break;
            case 1:
               PlayerData.S.分辨率 = new Vector2(1920, 1080);
               Screen.SetResolution(1920, 1080, mode);
               break;
            case 2:
               PlayerData.S.分辨率 = new Vector2(1366, 768);
               Screen.SetResolution(1366, 768, mode);
               break;
         }
         StoreController.S.SaveStoreData();
      });
   }
}
