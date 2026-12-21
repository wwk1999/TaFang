using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartWindow : MonoBehaviour
{
   public Button StartBtn;
   public Button 设置Btn;
   public Button 退出Btn;
   public Button 转世重修Button;
   public GameObject 存档删除确认弹窗;
   public Button 加入愿望单Button;
   public Canvas canvas;

   // 在引擎初始化完成、Splash 显示之前直接读存档设置分辨率，
   // 避免"先全屏一帧再切回存档模式"的闪烁
   [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
   private static void ApplySavedDisplaySettings()
   {
      try
      {
         var path = Path.Combine(Application.persistentDataPath, "TaFangStore.json");
         if (!File.Exists(path)) return;
         var json = File.ReadAllText(path);
         var data = JsonConvert.DeserializeObject<StoreDefine.StoreData>(json);
         if (data?.Player == null) return;

         int x = (int)data.Player.分辨率X;
         int y = (int)data.Player.分辨率Y;
         if (x <= 0 || y <= 0) { x = 1920; y = 1080; }

         var mode = data.Player.是否窗口 ? FullScreenMode.Windowed : FullScreenMode.ExclusiveFullScreen;
         Screen.fullScreenMode = mode;
         Screen.SetResolution(x, y, mode);
      }
      catch
      {
         // 存档损坏等情况忽略，沿用 Player Settings 默认值
      }
   }

   private void Awake()
   {
      // 注意：此时 StoreController.LoadStoreData() 还没执行（它在 Start 里），
      // PlayerData.S.分辨率 仍是默认的 1920x1080，不能在这里用，否则会把存档分辨率覆盖掉。
      // 这里直接按存档文件再应用一次，作为 BeforeSplashScreen 的兜底。
      ApplySavedDisplaySettings();
   }

   private void Start()
   {
      Application.runInBackground = true;
      StoreController.S.LoadStoreData();
      QueueController.S.Init主页秘境itemQueue();
      ObserverModuleManager.S.SendEvent("设置BGM音量");
      ObserverModuleManager.S.SendEvent("设置音效音量");
      ObserverModuleManager.S.SendEvent("播放BGM",true);
      转世重修Button.onClick.AddListener(() =>
      {
         存档删除确认弹窗.gameObject.SetActive(true);
      });
      加入愿望单Button.onClick.AddListener(() =>
      {
         PlayerData.S.是否加入愿望单 = true;
         Application.OpenURL("https://store.steampowered.com/app/5074040/");
      });
      StartBtn.onClick.AddListener(() =>
         {
            // 资源初始化挪到 StartLoadScene 分帧执行（见 StartLoadWindow），避免主线程卡顿
            SceneManager.LoadScene("StartLoadScene");
         }
      );
      设置Btn.onClick.AddListener(() =>
         {
            GameObject obj=Instantiate(Resources.Load("Prefabs/Window/设置界面"),canvas.transform)as GameObject;
            obj.transform.SetAsLastSibling();
            // 注意：开始场景没有 WindowController，不能调用会触发 WindowController.S 单例创建的接口，
            // 否则会把 MainWindow 提前实例化显示在开始界面上。
         }
      );
      退出Btn.onClick.AddListener(() =>
      {
         Application.Quit();
      });
   }

   private void OnEnable()
   {
      ObserverModuleManager.S.SendEvent("播放BGM",true);
   }
}
