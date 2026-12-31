using UnityEngine;

// 当前装备格：悬停时用装备对比浮窗展示（只显示「穿戴中」一栏），跟随鼠标且不挡指针
public class 当前装备itemImage : GridImageBase
{
    public 当前装备item item;

    protected override string 默认弹窗路径
    {
        get { return "Prefabs/Window/灵矿场/装备对比信息弹窗"; }
    }

    protected override bool 可显示
    {
        get { return item != null && item.矿工装备 != null; }
    }

    protected override void 设置弹窗(GameObject 弹窗对象)
    {
        var 弹窗 = 弹窗对象.GetComponent<装备对比信息弹窗>();
        弹窗.仅穿戴栏 = true;
        弹窗.选中矿工装备 = item.矿工装备;
        弹窗.当前矿工 = null;
        弹窗.SetItem();
    }
}
