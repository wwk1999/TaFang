using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;

public class 多语言Tool : MonoBehaviour
{
   public int 多语言Key;
   public TextMeshProUGUI text;

   public void 切换语言(object[] obj)
   {
      切换语言();
   }

   public void 切换语言()
   {
      switch (PlayerData.S.当前语言)
      {
         case 语言Type.简体中文:
            text.text = 多语言Config.多语言配置[多语言Key].简体中文;
            break;
         case 语言Type.繁体中文:
            text.text = 多语言Config.多语言配置[多语言Key].繁体中文;
            break;
         case 语言Type.英文:
            text.text = 多语言Config.多语言配置[多语言Key].英文;
            break;
         case 语言Type.日文:
            text.text = 多语言Config.多语言配置[多语言Key].日文;
            break;
         case 语言Type.韩文:
            text.text = 多语言Config.多语言配置[多语言Key].韩文;
            break;
         case 语言Type.泰文:
            text.text = 多语言Config.多语言配置[多语言Key].泰文;
            break;
      }
   }

   private void OnDestroy()
   {
      ObserverModuleManager.S.UnRegisterEvent("切换语言",切换语言);
   }

   private void Start()
   {
      ObserverModuleManager.S.RegisterEvent("切换语言",切换语言);
      text.enableAutoSizing = true;
      text.fontSizeMin = 8;
      text.fontSizeMax = text.fontSize;
      StartCoroutine(延迟切换语言());
   }

   public IEnumerator 延迟切换语言()
   {
      yield return null;
      切换语言();
   }
}
