using UnityEngine;

/// <summary>
/// 悬停提示窗跟随鼠标：按鼠标所在半屏决定展开方向，始终与指针留出间隙不遮挡，
/// 并整体钳制在画布范围内，保证不会跑出界面。
/// </summary>
public static class 提示窗跟随
{
    const float 间隙 = 10f;
    const float 边距 = 8f;

    public static void 定位(RectTransform 弹窗, RectTransform 画布, Vector2 鼠标屏幕坐标, Camera 相机)
    {
        if (弹窗 == null || 画布 == null) return;

        Vector3 世界点;
        if (!RectTransformUtility.ScreenPointToWorldPointInRectangle(画布, 鼠标屏幕坐标, 相机, out 世界点)) return;

        Rect 区域 = 画布.rect;
        Vector2 尺寸 = 弹窗.rect.size;
        Vector3 局部 = 画布.InverseTransformPoint(世界点);

        // 默认向鼠标右下方展开；该方向放不下就翻到另一侧
        bool 向上 = 局部.y < 区域.center.y;
        if (向上 && 局部.y + 尺寸.y > 区域.yMax - 边距) 向上 = false;
        else if (!向上 && 局部.y - 尺寸.y < 区域.yMin + 边距) 向上 = true;

        bool 向左 = 局部.x > 区域.center.x;
        if (向左 && 局部.x - 尺寸.x < 区域.xMin + 边距) 向左 = false;
        else if (!向左 && 局部.x + 尺寸.x > 区域.xMax - 边距) 向左 = true;

        Vector2 轴心 = new Vector2(向左 ? 1f : 0f, 向上 ? 0f : 1f);
        弹窗.pivot = 轴心;
        局部.x += 向左 ? -间隙 : 间隙;
        局部.y += 向上 ? 间隙 : -间隙;

        float 最小X = 区域.xMin + 边距 + 尺寸.x * 轴心.x;
        float 最大X = 区域.xMax - 边距 - 尺寸.x * (1f - 轴心.x);
        float 最小Y = 区域.yMin + 边距 + 尺寸.y * 轴心.y;
        float 最大Y = 区域.yMax - 边距 - 尺寸.y * (1f - 轴心.y);
        if (最大X < 最小X) 最小X = 最大X = 区域.center.x;
        if (最大Y < 最小Y) 最小Y = 最大Y = 区域.center.y;

        局部.x = Mathf.Clamp(局部.x, 最小X, 最大X);
        局部.y = Mathf.Clamp(局部.y, 最小Y, 最大Y);

        弹窗.position = 画布.TransformPoint(局部);
    }
}
