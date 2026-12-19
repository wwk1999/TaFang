using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 英雄详情灵兽itemImage : GridImageBase
{
    public 英雄详情灵兽item 英雄详情灵兽item;


    protected override string 默认弹窗路径
    {
        get { return "Prefabs/Window/灵兽坊/灵兽信息弹窗"; }
    }

    protected override bool 可显示
    {
        get { return 英雄详情灵兽item != null; }
    }

    protected override void 设置弹窗(GameObject 弹窗对象)
    {
        var 弹窗 = 弹窗对象.GetComponent<灵兽信息弹窗>();
        弹窗.灵兽= 英雄详情灵兽item.灵兽;
        弹窗.SetItem();
    }
}
