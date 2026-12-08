using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 矿工词条itemImage : GridImageBase
{
    public 矿工词条item 矿工词条item;
    protected override string 默认弹窗路径
    {
        get { return "Prefabs/Window/灵矿场/矿工词条信息弹窗"; }
    }
    protected override void 设置弹窗(GameObject 弹窗对象)
    {
        var 弹窗 = 弹窗对象.GetComponent<矿工词条信息弹窗>();
        弹窗.矿工词条类型 = 矿工词条item.矿工词条类型;
        弹窗.Quality = 矿工词条item.quality;
        弹窗.SetItem();
    }
}
