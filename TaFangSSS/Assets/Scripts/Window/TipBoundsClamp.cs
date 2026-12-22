using UnityEngine;

/// <summary>跟随鼠标的提示窗边界钳制：保证弹窗完整显示在父级（Canvas）范围内</summary>
public static class TipBoundsClamp
{
   public static void Clamp(RectTransform rt)
   {
      if (rt == null) return;
      var parent = rt.parent as RectTransform;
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
