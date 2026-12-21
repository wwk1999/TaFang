using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class 存档删除确认弹窗 : MonoBehaviour
{
   public Button maskButton;
   public Button 取消Button;
   public Button 确认Button;

   private void Start()
   {
      maskButton.onClick.AddListener(() =>
      {
         gameObject.SetActive(false);
      });
      取消Button.onClick.AddListener(() =>
      {
         gameObject.SetActive(false);
      });
      确认Button.onClick.AddListener(() =>
      {
         // 删除当前本地存档（主档 + 备份 + 残留临时文件），并关闭后续存盘
         if (!StoreController.S.删除本地存档())
         {
            ObserverModuleManager.S.SendEvent("SendUIToast", "删除存档失败，请关闭游戏后手动删除存档文件");
            return;
         }

         ObserverModuleManager.S.SendEvent("SendUIToast", "本地存档已删除，重新进入游戏即为全新存档");
         gameObject.SetActive(false);
         // 内存里的进度无法原地重置，直接退出，避免本次运行又把旧进度存回去
         Application.Quit();
      });
   }
}
