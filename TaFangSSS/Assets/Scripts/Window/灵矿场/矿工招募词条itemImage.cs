using Config;
using UnityEngine;

// 自动招募词条条目的浮窗：悬停时在鼠标位置显示词条说明
public class 矿工招募词条itemImage : GridImageBase
{
    public 矿工招募词条item item;

    protected override string 默认弹窗路径
    {
        get { return "Prefabs/Window/灵矿场/矿工词条信息弹窗"; }
    }

    protected override bool 可显示
    {
        get { return item != null && item.矿工词条类型 != 矿工词条类型.None; }
    }

    protected override void 设置弹窗(GameObject 弹窗对象)
    {
        var 弹窗 = 弹窗对象.GetComponent<矿工词条信息弹窗>();
        弹窗.矿工词条类型 = item.矿工词条类型;
        弹窗.Quality = QualityType.黄品;
        弹窗.SetItem();
    }
}
