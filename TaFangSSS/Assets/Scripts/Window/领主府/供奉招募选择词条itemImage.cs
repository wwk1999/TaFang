using System.Collections;
using System.Collections.Generic;
using Config;
using UnityEngine;

public class 供奉招募选择词条itemImage : GridImageBase
{
    public 供奉招募选择词条item 供奉招募选择词条item;


    protected override string 默认弹窗路径
    {
        get { return "Prefabs/Window/领主府/特性信息弹窗无品质"; }
    }

    protected override bool 可显示
    {
        get { return 供奉招募选择词条item != null; }
    }

    protected override void 设置弹窗(GameObject 弹窗对象)
    {
        var 弹窗 = 弹窗对象.GetComponent<特性信息弹窗无品质>();
        弹窗.供奉特性Type = 供奉招募选择词条item.供奉特性Type;
        弹窗.SetItem();
    }
}
