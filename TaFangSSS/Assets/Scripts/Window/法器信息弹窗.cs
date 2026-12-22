using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class 法器信息弹窗 : MonoBehaviour
{
   [NonSerialized] public 法器 法器;
   public GameObject content;

   public void SetItem()
   {
      foreach (Transform child in content.transform)
      {
         Destroy(child.gameObject);
      }

      var info = Instantiate(Resources.Load("Prefabs/Window/法器infoItem"), content.transform).GetComponent<法器infoItem>();
      info.法器Type = 法器.法器Type;
      info.品质 = 法器.品质;
      info.阶数 = 法器.阶数;
      info.SetItem();
      
      Instantiate(Resources.Load("Prefabs/Window/法器词条标题"), content.transform);

      int 行序 = 0;
      foreach (var item in 法器.list)
      {
         var 附加属性item=Instantiate(Resources.Load("Prefabs/Window/法器属性行item"),content.transform).GetComponent<法器附加属性item>();
         附加属性item.法器附加属性Type = item.法器附加属性Type;
         附加属性item.count=item.count;
         附加属性item.无暇=item.无暇;
         附加属性item.QualityType=法器.品质;
         附加属性item.SetItem();
         // 与美术一致：隔行显示行底色
         var 行底 = 附加属性item.transform.Find("行底");
         if (行底 != null) 行底.gameObject.SetActive(行序 % 2 == 0);
         行序++;
      }

      if (法器.符文 != null&&法器.符文.type!=符文Type.None)
      {
         var item=Instantiate(Resources.Load("Prefabs/Window/法器符文信息"), content.transform).GetComponent<法器符文信息>();
         item.法器 = 法器;
         item.SetItem();
      }
      
      var 魂器 = Instantiate(Resources.Load("Prefabs/Window/法器魂器"), content.transform).GetComponent<法器魂器>();
      魂器.法器 = 法器;
      魂器.SetItem();
      
      var 法器仙石 = Instantiate(Resources.Load("Prefabs/Window/法器信息仙石"), content.transform).GetComponent<法器信息仙石>();
      法器仙石.法器 = 法器;
      法器仙石.SetItem();

      // 窗口高度跟随内容收缩，内容超出时在框内滚动，最高不超过美术稿高度
      Canvas.ForceUpdateCanvases();
      var contentRt = content.GetComponent<RectTransform>();
      if (contentRt != null)
      {
         UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(contentRt);
         float 高度 = Mathf.Clamp(56f + contentRt.rect.height + 8f, 320f, 920f);
         ((RectTransform)transform).sizeDelta = new Vector2(486f, 高度);
      }
      
      //var tip = Instantiate(Resources.Load("Prefabs/Window/tip"), content.transform);
   }

   // 保证弹窗完整显示在父级（Canvas）范围内，避免贴边超出界面
   void LateUpdate()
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
}
