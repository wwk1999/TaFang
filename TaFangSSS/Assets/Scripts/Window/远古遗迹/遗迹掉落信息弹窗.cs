using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 遗迹掉落信息弹窗 : MonoBehaviour
{
    public Image bg;
   public Image icon;
   public TextMeshProUGUI name;
   public TextMeshProUGUI desc;
   public TextMeshProUGUI 数量;
   [NonSerialized]public 道具信息Type type;
   [NonSerialized]public 神物Type  神物Type=神物Type.None;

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

   // 保证弹窗完整显示在父级（Canvas）范围内
   private void LateUpdate()
   {
      TipBoundsClamp.Clamp((RectTransform)transform);
   }

   public void SetItem()
   {
      if (神物Type == 神物Type.None)
      {
         icon.sprite = PropConfig.Get道具信息Sprite(type);
         name.text = PropConfig.Get多语言道具信息Name(type);
         desc.text = PropConfig.Get多语言道具信息Info(type);
         HashSet<LevelDiaoLuo> list=神物Config.遗迹掉落Dic[HeroWindowController.S.当前遗迹关卡Type];
         foreach (var item in list)
         {
            if (item.PropType == PropConfig.道具信息ToPropType[type])
            {
               数量.text = 多语言Config.Get多语言(172) + item.minCount + "-" + item.maxCount;
            }
         }

      }
      else
      {
         数量.text = "远古神物";
         icon.sprite = ResourcesConfig.Get神物Icon(神物Type);
         name.text = 神物Config.神物名Dic[神物Type];
         desc.text = 神物Config.神物descDic[神物Type];
      }
   }
}

