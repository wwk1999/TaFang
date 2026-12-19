using System.Collections;
using System.Collections.Generic;
using Config;
using UnityEngine;

public class 当前佩戴宝物ItemImage :  GridImageBase
{
    public 当前佩戴宝物Item 当前佩戴宝物Item;

    protected override string 默认弹窗路径
    {
        get { return "Prefabs/Window/灵矿场/当前佩戴宝物信息弹窗"; }
    }

    private Dictionary<int, 宝物> 获取数据()
    {
        if (当前佩戴宝物Item == null) return null;
        return 当前佩戴宝物Item.宝物数据;
    }

    private 宝物 获取宝物()
    {
        var 数据 = 获取数据();
        if (数据 == null || 当前佩戴宝物Item == null) return null;
        数据.TryGetValue(当前佩戴宝物Item.index, out var 宝物);
        return 宝物;
    }

    protected override bool 可显示
    {
        get { return 当前佩戴宝物Item != null && 获取宝物() != null; }
    }

    protected override void 设置弹窗(GameObject 弹窗对象)
    {
        var 弹窗 = 弹窗对象.GetComponent<当前佩戴宝物信息弹窗>();
        弹窗.宝物 = 获取宝物();
        弹窗.SetItem();
    }

    protected override void 右键点击()
    {
        var 数据 = 获取数据();
        var 宝物 = 获取宝物();
        if (数据 == null || 宝物 == null) return;

        int index = 当前佩戴宝物Item.index;
        数据[index] = null;
        PlayerData.S.Set宝物数量(宝物.宝物Type, 宝物.QualityType,
            PlayerData.S.Get宝物数量(宝物.宝物Type, 宝物.QualityType) + 1);
        ObserverModuleManager.S.SendEvent("当前佩戴宝物卸下");
    }
}
