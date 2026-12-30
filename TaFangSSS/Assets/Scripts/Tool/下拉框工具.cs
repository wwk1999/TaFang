using UnityEngine;
using UnityEngine.UI;

// 下拉选项列表高度自适应：行高51，至多铺开5行，更多则在区域内滚动（与灵兽坊下拉同规格）
public static class 下拉框工具
{
    public static void 刷新下拉框高度(GameObject 下拉区域Content)
    {
        const float 选项高度 = 51f;
        const int 最多显示数量 = 5;
        int 选项数量 = 0;
        foreach (Transform 项 in 下拉区域Content.transform)
        {
            // 面板重填时旧项走延迟销毁，同帧仍挂在父级下，只统计存活行
            if (项 != null && 项.gameObject != null) 选项数量++;
        }
        float 高度 = Mathf.Min(选项数量, 最多显示数量) * 选项高度;
        var 内容 = (RectTransform)下拉区域Content.transform;
        var 视口 = (RectTransform)内容.parent;
        var 下拉框 = (RectTransform)视口.parent;
        下拉框.sizeDelta = new Vector2(下拉框.sizeDelta.x, 高度);
        视口.sizeDelta = new Vector2(视口.sizeDelta.x, 高度);
        var 滚动 = 下拉框.GetComponent<ScrollRect>();
        if (滚动 != null)
        {
            滚动.vertical = 选项数量 > 最多显示数量;
            if (滚动.content != null)
            {
                var 位置 = 滚动.content.anchoredPosition;
                滚动.content.anchoredPosition = new Vector2(位置.x, 0f);
            }
        }
    }
}
