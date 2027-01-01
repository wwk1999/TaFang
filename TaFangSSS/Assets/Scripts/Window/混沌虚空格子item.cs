using System;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class 混沌虚空格子item : MonoBehaviour
{
   public Button bg;
   public TextMeshProUGUI count;
   [NonSerialized] public int 层数;

   static readonly Color 常态字色 = new Color32(255, 240, 206, 255);
   static readonly Color 选中字色 = new Color32(255, 242, 187, 255);

   public void SetItem()
   {
      count.text = 层数.ToString();
      刷新();
   }

   public void 混沌虚空格子点击(object[] obj)
   {
      刷新();
   }
   private void Awake()
   {
      ObserverModuleManager.S.RegisterEvent("混沌虚空格子点击",混沌虚空格子点击);
   }

   private void OnDestroy()
   {
      ObserverModuleManager.S.UnRegisterEvent("混沌虚空格子点击",混沌虚空格子点击);
   }

   private void Start()
   {
      bg.onClick.AddListener(() =>
      {
         ObserverModuleManager.S.SendEvent("混沌虚空格子点击",层数);
      });
   }

   /// <summary>未解锁灰格，选中金格，其余常态；字色同步。</summary>
   private void 刷新()
   {
      bool 已选中 = HeroWindowController.S.显示混沌虚空层数 == 层数;
      bg.image.sprite = 层数 > PlayerData.S.混沌虚空最大层数
         ? 关卡新图.楼层禁用
         : 已选中 ? 关卡新图.楼层选中 : 关卡新图.楼层常态;
      count.color = 已选中 ? 选中字色 : 常态字色;
   }
}
