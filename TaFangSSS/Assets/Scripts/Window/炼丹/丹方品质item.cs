using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class 丹方品质item : MonoBehaviour,IPointerEnterHandler,IPointerExitHandler,IPointerClickHandler
{
    public Button bg;
    public Image mask;
    public TextMeshProUGUI name;
    [NonSerialized] public 丹药Type 丹药Type;
    [NonSerialized] public int 阶数;

   public void SetItem()
   {
       name.text = 多语言Config.Get多语言阶数(阶数)+丹药Config.Get多语言丹药名(丹药Type);
       mask.gameObject.SetActive(false);
    }

   private void Start()
   {
       bg.onClick.AddListener(() =>
       {
           
       });
       ObserverModuleManager.S.RegisterEvent("切换语言", 切换语言);
   }

   /// <summary>切换语言后按当前语言重新取阶数+丹方名</summary>
   public void 切换语言(object[] obj)
   {
       SetItem();
   }

   private void OnDestroy()
   {
       ObserverModuleManager.S.UnRegisterEvent("切换语言", 切换语言);
   }

   public void OnPointerEnter(PointerEventData eventData)
    {
        mask.gameObject.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        mask.gameObject.SetActive(false);
    }


    public void OnPointerClick(PointerEventData eventData)
    {
        HeroWindowController.S.当前炼丹显示Type = 丹药Type;
        HeroWindowController.S.当前炼丹显示阶数= 阶数;
        ObserverModuleManager.S.SendEvent("刷新炼丹界面");
    }
}
