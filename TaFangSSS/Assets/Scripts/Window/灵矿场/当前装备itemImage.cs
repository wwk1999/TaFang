using UnityEngine;

// 当前装备格：悬停时显示该装备的信息浮窗，跟随鼠标
public class 当前装备itemImage : GridImageBase
{
    public 当前装备item item;

    protected override string 默认弹窗路径
    {
        get { return "Prefabs/Window/灵矿场/装备信息弹窗"; }
    }

    protected override bool 可显示
    {
        get { return item != null && item.矿工装备 != null; }
    }

    protected override void 设置弹窗(GameObject 弹窗对象)
    {
        var 弹窗 = 弹窗对象.GetComponent<装备信息弹窗>();
        弹窗.矿工装备 = item.矿工装备;
        弹窗.SetItem();
    }
}
