using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 仙女灵植itemImage: GridImageBase
{
    public 仙女灵植item 仙女灵植item;
    
    protected override string 默认弹窗路径
    {
        get { return "Prefabs/Window/灵植园/作物信息弹窗"; }
    }

    protected override bool 可显示
    {
        get { return 仙女灵植item != null && 仙女灵植item.灵植Type != null; }
    }

    protected override void 设置弹窗(GameObject 弹窗对象)
    {
        var 弹窗 = 弹窗对象.GetComponent<作物信息弹窗>();
        弹窗.灵植Tyep = 仙女灵植item.灵植Type;
        弹窗.显示Tip = false;
        弹窗.GetComponent<RectTransform>().pivot = new Vector2(1, 0);
        弹窗.SetItem();
    }
}
