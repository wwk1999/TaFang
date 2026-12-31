using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 装备对比信息弹窗 : MonoBehaviour
{
   [NonSerialized] public 矿工装备 选中矿工装备;
   [NonSerialized] public 矿工 当前矿工;
   /// <summary>当前装备格专用：只显示「穿戴中」一栏，隐藏「选中装备」栏</summary>
   [NonSerialized] public bool 仅穿戴栏;
   public 装备信息弹窗 选中装备;
   public 装备信息弹窗 穿戴装备1111;

   public void SetItem()
   {
      if (仅穿戴栏)
      {
         选中装备.gameObject.SetActive(false);
         穿戴装备1111.gameObject.SetActive(true);
         穿戴装备1111.矿工装备 = 选中矿工装备;
         穿戴装备1111.对比装备 = null;
         穿戴装备1111.所属矿工 = null;
         穿戴装备1111.SetItem();

         // 右栏隐藏后把弹窗宽度收成一栏，避免鼠标旁边留一片空白
         RectTransform 根 = (RectTransform)transform;
         float 栏宽 = ((RectTransform)穿戴装备1111.transform).sizeDelta.x;
         根.sizeDelta = new Vector2(栏宽, 根.sizeDelta.y);
         return;
      }

      if (当前矿工 == null)
      {
         穿戴装备1111.gameObject.SetActive(false);
         选中装备.gameObject.SetActive(true);
         选中装备.矿工装备 = 选中矿工装备;
         选中装备.对比装备 = null;
         选中装备.所属矿工 = null;
         选中装备.SetItem();
         return;
      }

      矿工装备 穿戴装备 = null;
      switch (选中矿工装备.矿工装备Type)
      {
         case 矿工装备Type.护手:
            穿戴装备 = 当前矿工.护手;
            break;
         case 矿工装备Type.稿子:
            穿戴装备 = 当前矿工.稿子;
            break;
         case 矿工装备Type.衣服:
            穿戴装备 = 当前矿工.衣服;
            break;
         case 矿工装备Type.罗盘:
            穿戴装备 = 当前矿工.罗盘;
            break;
      }

      选中装备.gameObject.SetActive(true);
      选中装备.矿工装备 = 选中矿工装备;
      选中装备.对比装备 = 穿戴装备;
      选中装备.所属矿工 = 当前矿工;

      if (穿戴装备 != null)
      {
         穿戴装备1111.gameObject.SetActive(true);
         穿戴装备1111.矿工装备 = 穿戴装备;
         穿戴装备1111.对比装备 = null;
         穿戴装备1111.所属矿工 = 当前矿工;
         穿戴装备1111.SetItem();
      }
      else
      {
         穿戴装备1111.gameObject.SetActive(false);
      }

      // 选中装备最后刷新，才能拿到穿戴装备的数值算差值
      选中装备.SetItem();
   }
}
