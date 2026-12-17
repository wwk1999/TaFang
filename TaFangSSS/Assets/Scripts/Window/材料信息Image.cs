using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class 材料信息Image : GridImageBase
{
    public 材料信息 材料信息;


    protected override string 默认弹窗路径
    {
        get { return "Prefabs/Window/材料信息弹窗"; }
    }

    protected override bool 可显示
    {
        get { return 材料信息 != null; }
    }

    protected override void 设置弹窗(GameObject 弹窗对象)
    {
        var 弹窗 = 弹窗对象.GetComponent<材料信息弹窗>();
        弹窗.Type = 材料信息.Type;
        弹窗.SetItem();
    }
}
