using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 道具信息弹窗 : MonoBehaviour
{
   public Image bg;
   public Image icon;
   public TextMeshProUGUI name;
   public TextMeshProUGUI desc;
   public TextMeshProUGUI 数量;
   public TextMeshProUGUI 品质;
   public GameObject 品质组;
   public GameObject 操作提示;

   [NonSerialized]public 道具信息Type  type;
   [NonSerialized] public 主线关卡Type 主线关卡Type;

   private void FollowMouse()
   {
      Vector2 mousePos = Input.mousePosition;
      Vector2 targetPos = mousePos ;
      transform.position = targetPos;
   }

   private void Update()
   {
      FollowMouse();
   }

   // 保证弹窗完整显示在父级（Canvas）范围内，避免贴边超出界面
   private void LateUpdate()
   {
      var rt = (RectTransform)transform;
      var parent = transform.parent as RectTransform;
      if (parent == null) return;
      var pr = parent.rect;
      if (pr.width <= 0f || pr.height <= 0f) return;

      const float 边距 = 6f;
      var corners = new Vector3[4];
      rt.GetWorldCorners(corners);
      Vector3 bl = parent.InverseTransformPoint(corners[0]);
      Vector3 tr = parent.InverseTransformPoint(corners[2]);

      float dx = 0f, dy = 0f;
      if (tr.x - bl.x >= pr.width - 边距 * 2f)
         dx = pr.center.x - (bl.x + tr.x) * 0.5f;
      else if (bl.x < pr.xMin + 边距) dx = pr.xMin + 边距 - bl.x;
      else if (tr.x > pr.xMax - 边距) dx = pr.xMax - 边距 - tr.x;

      if (tr.y - bl.y >= pr.height - 边距 * 2f)
         dy = pr.center.y - (bl.y + tr.y) * 0.5f;
      else if (bl.y < pr.yMin + 边距) dy = pr.yMin + 边距 - bl.y;
      else if (tr.y > pr.yMax - 边距) dy = pr.yMax - 边距 - tr.y;

      if (dx != 0f || dy != 0f)
         rt.anchoredPosition += new Vector2(dx, dy);
   }

   public void SetItem()
   {
      icon.sprite = PropConfig.Get道具信息Sprite(type);
      name.text = PropConfig.Get多语言道具信息Name(type);
      desc.text = PropConfig.Get多语言道具信息Info(type);
      数量.text = "";

      // 品质标签：没有品质的道具（功德/经验值等）整组隐藏
      QualityType 品质 = PropConfig.Get道具信息品质(type);
      bool 有品质 = 品质 != QualityType.None;
      if (品质组 != null) 品质组.SetActive(有品质);
      if (有品质 && this.品质 != null)
      {
         this.品质.text = 多语言Config.Get多语言品质(品质);
         this.品质.colorGradientPreset = ResourcesConfig.Get品质TMP(品质);
      }

      // 只有可分解的法器材料才显示底部键位提示，否则窗口缩短
      bool 可分解 = false;
      PropType propType;
      if (PropConfig.道具信息ToPropType.TryGetValue(type, out propType))
         可分解 = PropConfig.Prop是否为法器材料(propType);
      if (操作提示 != null) 操作提示.SetActive(可分解);
      ((RectTransform)transform).sizeDelta = new Vector2(461f, 可分解 ? 252f : 205f);

      switch (type)
      {
         case 道具信息Type.功德:
         case 道具信息Type.头盔锻造石:
         case 道具信息Type.射手经验值:
         case 道具信息Type.戒指锻造石:
         case 道具信息Type.战士经验值:
         case 道具信息Type.护手锻造石:
         case 道具信息Type.招募卷:
         case 道具信息Type.控制经验值:
         case 道具信息Type.法师经验值:
         case 道具信息Type.洗练石:
         case 道具信息Type.灵魂:
         case 道具信息Type.衣服锻造石:
         case 道具信息Type.辅助经验值:
         case 道具信息Type.鞋子锻造石:
         case 道具信息Type.项链锻造石:

            break;
         case 道具信息Type.高级招募卷:
            数量.text = "掉落数量:0-1";
            break;
         case 道具信息Type.道宝紫:
         case 道具信息Type.道宝橙:
         case 道具信息Type.道宝粉:
         case 道具信息Type.道宝红:
         case 道具信息Type.道宝彩:
         case 道具信息Type.法则橙:
         case 道具信息Type.法则粉:
         case 道具信息Type.法则红:
         case 道具信息Type.法则彩:
         case 道具信息Type.城墙紫:
         case 道具信息Type.城墙橙:
         case 道具信息Type.城墙粉:
         case 道具信息Type.城墙红:
         case 道具信息Type.城墙彩:
         case 道具信息Type.灵药白:
         case 道具信息Type.灵药绿:
         case 道具信息Type.灵药蓝:
         case 道具信息Type.灵药紫:
         case 道具信息Type.灵药橙:
         case 道具信息Type.灵药粉:
         case 道具信息Type.灵药红:
         case 道具信息Type.灵药彩:
            数量.text =多语言Config.Get多语言(90)+":"+多语言Config.Get多语言品质(PropConfig.道具信息品质Dic[type]);
            break;
      }
   }
}
