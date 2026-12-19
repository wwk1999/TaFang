using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using UnityEngine;

public class 宝箱GridImage : GridImageBase
{
    public 宝箱Grid 宝箱Grid;

    private static bool 正在一键开宝箱;

    protected override string 默认弹窗路径
    {
        get { return "Prefabs/Window/灵矿场/宝箱信息弹窗"; }
    }

    protected override bool 可显示
    {
        get { return 宝箱Grid != null; }
    }

    protected override void 设置弹窗(GameObject 弹窗对象)
    {
        var 弹窗 = 弹窗对象.GetComponent<宝箱信息弹窗>();
        弹窗.宝箱品质 = 宝箱Grid.品质;
        弹窗.SetItem();
    }

    protected override void 右键点击()
    {
        if (宝箱Grid == null) return;
        if (正在一键开宝箱) return;

        bool 按下Shift = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
        if (!按下Shift)
        {
            开一个宝箱();
        }
        else
        {
            // 协程必须挂在弹窗上运行：刷新背包会销毁并重建格子，
            // 若挂在格子上，第一次刷新后协程就随 GameObject 销毁而中断
            var 弹窗 = GetComponentInParent<矿工背包弹窗>();
            if (弹窗 != null) 弹窗.StartCoroutine(一键开宝箱());
        }
    }

    private void 开一个宝箱()
    {
        var r = 灵矿场Config.开宝箱(宝箱Grid.品质);
        float 粉尘 = 尝试自动分解(r.装备);
        if (粉尘 > 0)
        {
            // 装备已被自动分解，改为提示粉尘收益
            ObserverModuleManager.S.SendEvent("SendUIToast",
                $"自动分解{r.名称}，获得矿工粉尘 {PlayerData.S.格式化数字((int)粉尘)}");
            ObserverModuleManager.S.SendEvent("刷新矿工管理弹窗");
        }
        else
        {
            弹Toast(r.名称, r.品质);
        }
        ObserverModuleManager.S.SendEvent("刷新矿工背包");
    }

    private IEnumerator 一键开宝箱()
    {
        正在一键开宝箱 = true;
        var 统计 = new Dictionary<(string 名称, QualityType 品质), int>();
        var 顺序 = new List<(string 名称, QualityType 品质)>();
        float 分解粉尘 = 0;
        int 分解件数 = 0;
        try
        {
            // 品质缓存为局部变量：格子销毁后不能再访问 宝箱Grid
            宝箱品质 品质 = 宝箱Grid.品质;
            int 数量 = PlayerData.S.Get宝箱数量(品质);

            // 一次性同步开完，按(名称,品质)聚合数量，同名同品质只弹一个Toast
            for (int i = 0; i < 数量; i++)
            {
                // 刷新任务交由循环结束后统一执行，避免逐箱重建任务栏造成卡顿
                var r = 灵矿场Config.开宝箱(品质, false);
                if (string.IsNullOrEmpty(r.名称)) continue;
                // 勾选了该品质自动分解：直接分解，不计入装备Toast，只累计粉尘
                float 粉尘 = 尝试自动分解(r.装备);
                if (粉尘 > 0)
                {
                    分解粉尘 += 粉尘;
                    分解件数++;
                    continue;
                }
                var key = (r.名称, r.品质);
                if (!统计.ContainsKey(key)) 顺序.Add(key);
                统计.TryGetValue(key, out int c);
                统计[key] = c + 1;
            }
            ObserverModuleManager.S.SendEvent("刷新任务栏");
            ObserverModuleManager.S.SendEvent("刷新矿工背包");
            if (分解件数 > 0) ObserverModuleManager.S.SendEvent("刷新矿工管理弹窗");
        }
        finally
        {
            // 开箱在首个yield前已同步完成，锁不能覆盖后续Toast等待
            // 即使开箱或刷新发生异常，也不能让后续右键永久失效
            正在一键开宝箱 = false;
        }

        // 按获得顺序逐组弹Toast，组间小间隔避免同帧堆叠
        foreach (var key in 顺序)
        {
            ObserverModuleManager.S.SendEvent("SendUIToast", key.名称, key.品质, 统计[key]);
            yield return new WaitForSeconds(0.1f);
        }
        if (分解件数 > 0)
        {
            ObserverModuleManager.S.SendEvent("SendUIToast",
                $"自动分解装备 x{分解件数}，获得矿工粉尘 {PlayerData.S.格式化数字((int)分解粉尘)}");
        }
    }

    /// <summary>自动分解开关：白/蓝/橙/红/彩 依次对应 黄/地/宇/洪/荒 品</summary>
    private static bool 已开启自动分解(QualityType 品质)
    {
        switch (品质)
        {
            case QualityType.黄品: return PlayerData.S.矿工装备自动分解白;
            case QualityType.地品: return PlayerData.S.矿工装备自动分解蓝;
            case QualityType.宇品: return PlayerData.S.矿工装备自动分解橙;
            case QualityType.洪品: return PlayerData.S.矿工装备自动分解红;
            case QualityType.荒品: return PlayerData.S.矿工装备自动分解彩;
            default: return false;
        }
    }

    /// <summary>刚开出的装备若品质已勾选自动分解，则移除并折算粉尘，返回获得的粉尘（0 表示未分解）</summary>
    private static float 尝试自动分解(矿工装备 装备)
    {
        if (装备 == null || !已开启自动分解(装备.QualityType)) return 0;
        if (!PlayerData.S.矿工装备列表.Remove(装备)) return 0;
        float 粉尘 = 灵矿场Config.Get装备分解粉尘(装备.阶数, 装备.QualityType);
        PlayerData.S.矿工粉尘 += 粉尘;
        return 粉尘;
    }

    private void 弹Toast(string 名称, QualityType 品质)
    {
        if (string.IsNullOrEmpty(名称)) return;
        ObserverModuleManager.S.SendEvent("SendUIToast", 名称, 品质, 1);
    }
}
