using System;
using System.Runtime.InteropServices;
using UnityEngine;

/// <summary>
/// 外置加速检测：只比对“钟表”，不读取任何游戏内加成数值。
/// 正常时引擎时钟、QPC 秒表、系统真实时间同速推进；speedhack 会放大前两者而真实时间不变。
/// 游戏内的关卡倍速（timeScale 1~4）和时间流速加快（公式倍率）都不会改变这三者，因此不会误判。
/// </summary>
public static class 加速检测
{
    // 15 秒一个窗口；连续 2 个窗口超软阈值判定，超硬阈值单窗口直接判定
    private const double 窗口秒 = 15.0;
    private const double 软阈值 = 1.5;
    private const double 硬阈值 = 3.0;
    private const int 连续异常窗口 = 2;
    private const int 恢复正常窗口 = 2;

    private static bool 已初始化;
    private static System.Diagnostics.Stopwatch 秒表;
    private static double 起点引擎;
    private static double 起点秒表;
    private static double 起点真实;
    private static double 上帧真实;
    private static int 异常计数;
    private static int 正常计数;
    private static bool 正在加速;

    private static float 变速累计;
    private static bool 变速已标记;

    // 真实时间优先用 GetSystemTimePreciseAsFileTime：CE 这类工具的 speedhack 通常只 hook 进程内的
    // QPC/GetTickCount，不处理系统时间 API，用它做分母才能把“引擎变快”暴露出来。
    private static int 真实时钟状态; // 0 未检测 1 可用 2 不可用

    [DllImport("kernel32.dll")]
    private static extern void GetSystemTimePreciseAsFileTime(out long 文件时间);

    public static void 初始化()
    {
        if (已初始化) return;
        秒表 = System.Diagnostics.Stopwatch.StartNew();
        已初始化 = true;
        重置窗口();
    }

    /// <summary>
    /// 切后台/长卡顿后重新开窗，避免把挂起时间算进倍率。
    /// </summary>
    public static void 重置窗口()
    {
        if (秒表 == null) return;
        起点引擎 = 引擎秒();
        起点秒表 = 秒表.Elapsed.TotalSeconds;
        起点真实 = 系统秒();
        上帧真实 = 起点真实;
        异常计数 = 0;
        正常计数 = 0;
    }

    private static double 引擎秒() => Time.realtimeSinceStartupAsDouble;

    private static double 系统秒()
    {
        if (真实时钟状态 != 2 &&
            (Application.platform == RuntimePlatform.WindowsPlayer ||
             Application.platform == RuntimePlatform.WindowsEditor))
        {
            try
            {
                GetSystemTimePreciseAsFileTime(out long 文件时间);
                真实时钟状态 = 1;
                return 文件时间 / 10000000.0;
            }
            catch
            {
                真实时钟状态 = 2;
            }
        }
        else if (真实时钟状态 == 0)
        {
            // 非 Windows 平台直接用 DateTime 兜底
            真实时钟状态 = 2;
        }

        return DateTime.UtcNow.Ticks / (double)TimeSpan.TicksPerSecond;
    }

    /// <summary>
    /// 每帧调用，开销只有几个 double 运算和每 15 秒一次除法。
    /// </summary>
    public static void 采样()
    {
        if (!已初始化) 初始化();

        检查变速();

        double 真实 = 系统秒();

        // 系统时间被改/休眠恢复：单帧跳变超过 5 秒直接重开窗口，不判加速
        if (Math.Abs(真实 - 上帧真实) > 5.0)
        {
            重置窗口();
            return;
        }
        上帧真实 = 真实;

        double 真实增 = 真实 - 起点真实;
        if (真实增 < 窗口秒) return;
        if (真实增 > 窗口秒 * 20)
        {
            重置窗口();
            return;
        }

        double 引擎增 = 引擎秒() - 起点引擎;
        double 秒增 = 秒表.Elapsed.TotalSeconds - 起点秒表;

        // 引擎时钟与 QPC 任一被放大都算；取较大值，避免只 hook 其中一种时漏判
        double 倍率 = Math.Max(引擎增 / 真实增, 秒增 / 真实增);

        if (倍率 >= 硬阈值)
        {
            异常计数 = 连续异常窗口;
            判定加速(倍率);
        }
        else if (倍率 >= 软阈值)
        {
            异常计数++;
            if (异常计数 >= 连续异常窗口) 判定加速(倍率);
        }
        else
        {
            异常计数 = 0;
            if (正在加速)
            {
                正常计数++;
                if (正常计数 >= 恢复正常窗口) 恢复();
            }
        }

        起点引擎 = 引擎秒();
        起点秒表 = 秒表.Elapsed.TotalSeconds;
        起点真实 = 真实;
    }

    private static void 判定加速(double 倍率)
    {
        float 显示 = (float)Math.Round(倍率, 1);
        if (显示 < 1f) 显示 = 1f;
        正在加速 = true;
        正常计数 = 0;
        反作弊管理器.S.标记游戏加速(显示);
    }

    private static void 恢复()
    {
        正在加速 = false;
        正常计数 = 0;
        反作弊管理器.S.清除加速标记();
    }

    /// <summary>
    /// timeScale 白名单：游戏内只用到 0/1/2/3/4，超出范围持续 2 秒视为被外部修改。
    /// 关卡倍速 2/3/4 在范围内，不会误报。
    /// </summary>
    private static void 检查变速()
    {
        float ts = Time.timeScale;
        bool 异常 = ts < -0.01f || ts > 4.01f;
        if (异常)
        {
            变速累计 += Time.unscaledDeltaTime;
            if (变速累计 >= 2f && !变速已标记)
            {
                变速已标记 = true;
                反作弊管理器.S.标记游戏变速(ts);
            }
        }
        else
        {
            变速累计 = 0f;
            if (变速已标记)
            {
                变速已标记 = false;
                反作弊管理器.S.清除变速标记();
            }
        }
    }
}
