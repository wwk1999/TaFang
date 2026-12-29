using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 主线关卡掉落信息弹窗 : MonoBehaviour
{
    public Image bg;
   public Image icon;
   public TextMeshProUGUI name;
   public TextMeshProUGUI desc;
   public TextMeshProUGUI 数量;

   [NonSerialized]public 道具信息Type  type;
   [NonSerialized] public float count;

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
      TipBoundsClamp.Clamp((RectTransform)transform);
   }

   public void SetItem()
   {
//      分解tip.gameObject.SetActive(PropConfig.Prop是否为法器材料(PropConfig.道具信息ToPropType[type]));
      bg.sprite = ResourcesConfig.Get道具背景框SpriteByQuality(PropConfig.Get道具信息品质(type));
      icon.sprite = PropConfig.Get道具信息Sprite(type);
      name.text = PropConfig.Get多语言道具信息Name(type);
      name.colorGradientPreset = ResourcesConfig.Get品质TMP(PropConfig.Get道具信息品质(type));
      desc.text = PropConfig.Get多语言道具信息Info(type);
      int min = (int)(count * 0.8f);
      int max = (int)(count * 1.2f);
      if (type == 道具信息Type.轮回石)
      {
         数量.text=PlayerData.S.格式化数字(count)+"-"+PlayerData.S.格式化数字(count);
      }
      else
      {
         数量.text=PlayerData.S.格式化数字(min)+"-"+PlayerData.S.格式化数字(max);
      }
      适配描述高度();
   }

   // 弹窗高度随描述文字行数变化：描述多则加长，描述少则缩短
   private void 适配描述高度()
   {
      desc.ForceMeshUpdate();
      float 描述高 = Mathf.Max(最低描述高, Mathf.Ceil(desc.preferredHeight) + 2f);
      var 描述Rect = (RectTransform)desc.transform;
      描述Rect.sizeDelta = new Vector2(描述Rect.sizeDelta.x, 描述高);
      ((RectTransform)transform).sizeDelta = new Vector2(弹窗宽, 描述顶部 + 描述高 + 底部留白);
   }

   private const float 弹窗宽 = 461f;
   private const float 描述顶部 = 148f;
   private const float 底部留白 = 17f;
   private const float 最低描述高 = 40f;
}
