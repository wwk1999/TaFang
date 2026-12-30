using Config;
using UnityEngine;

/// <summary>
/// 赌坊新美术（绿黄红十二坊）切图加载。
/// 切图由 Assets/Editor/赌坊界面拼装.cs 从美术终版拷到 Resources/Sprite/赌坊新，运行时只读缓存。
/// </summary>
public static class 赌坊新图
{
    const string 根 = "Sprite/赌坊新/";

    // 与 赌坊Type 1~12 一一对应
    static readonly string[] 坊名 =
    {
        "", "01_铜钱巷", "02_骰子坊", "03_聚宝斋", "04_千金楼", "05_灵石台", "06_风云阁",
        "07_万象庄", "08_天机局", "09_玲珑幻境", "10_九幽赌窟", "11_星河赌坊", "12_轮回台",
    };

    // 与 QualityType 1~8 一一对应
    static readonly string[] 品质名 =
    {
        "", "黄品", "玄品", "地品", "天品", "宇品", "宙品", "洪品", "荒品",
    };

    public static Sprite 通用底图 => 取("底图/赌坊_通用底图");
    public static Sprite 仓盘底图 => 取("底图/仓盘底图");
    public static Sprite 资源栏底 => 取("底图/资源栏底");

    public static Sprite 列表底框(int 坊) => 取("十二坊/列表底框/" + 坊名名(坊));
    public static Sprite 列表建筑(int 坊) => 取("十二坊/列表建筑/" + 坊名名(坊));
    public static Sprite 选中框 => 取("十二坊/选中金框_四周外扩8px");

    public static Sprite 金色主按钮 => 取("控件/金色主按钮");
    public static Sprite 青色次按钮 => 取("控件/青色次按钮");
    public static Sprite 禁用底 => 取("控件/禁用");
    public static Sprite 激活页签 => 取("控件/激活页签");
    public static Sprite 全部藏品底 => 取("控件/全部藏品底");

    public static Sprite 赌坊列表花饰 => 取("花饰/赌坊列表花饰");
    public static Sprite 藏品仓库花饰 => 取("花饰/藏品仓库花饰");
    public static Sprite 藏品百科花饰 => 取("花饰/藏品百科花饰");
    public static Sprite 商店花饰 => 取("花饰/商店花饰");
    public static Sprite 道具信息花饰 => 取("花饰/道具信息花饰");
    public static Sprite 场地竖线 => 取("花饰/场地竖线");
    public static Sprite 轮次竖线 => 取("花饰/轮次竖线");
    public static Sprite 图文竖线 => 取("花饰/图文竖线");
    public static Sprite 筛选分隔线 => 取("花饰/筛选分隔线");
    public static Sprite 仓库品级引线 => 取("花饰/仓库品级引线");

    public static Sprite 道具结果底条 => 取("商店/道具结果底条");

    /// <summary>商店道具底框只有黄~宇五档，宙以上回退宇品。</summary>
    public static Sprite 商店道具底框(QualityType 品质)
    {
        string 名 = 品质名[品质索引(品质, 5)];
        return 取("商店/" + 名 + "道具底框");
    }

    public static Sprite 仓格(QualityType 品质) => 取("仓格/" + 品质名[品质索引(品质, 8)] + "_1x1");
    public static Sprite 空仓格 => 取("附层/空仓格");
    public static Sprite 名称底条 => 取("附层/名称底条");
    public static Sprite 未揭示内线 => 取("附层/未揭示内线");

    public static Sprite 品质筛选底(QualityType 品质) => 取("百科/" + 品质名[品质索引(品质, 8)] + "筛选底");
    public static Sprite 筛选区底 => 取("百科/筛选区底");
    public static Sprite 轮廓默认底 => 取("百科/轮廓默认底");
    public static Sprite 轮廓选中底 => 取("百科/轮廓选中底");

    public static Sprite 藏品条目(QualityType 品质) => 取("条目/" + 品质名[品质索引(品质, 8)] + "条目");

    public static Sprite 加成栏底 => 取("仓库/加成栏底");
    public static Sprite 品级菱形 => 取("仓库/品级菱形");

    public static Sprite 仓格选中 => 取("状态/仓格选中");
    public static Sprite 悬停 => 取("状态/悬停");
    public static Sprite 按下 => 取("状态/按下");
    public static Sprite 预选 => 取("状态/预选");
    public static Sprite 禁用蒙层 => 取("状态/禁用蒙层");
    public static Sprite 藏品选中 => 取("状态/藏品选中");

    public static Sprite 弹窗标题底 => 取("弹窗/弹窗标题底");
    public static Sprite 赌坊详情底 => 取("弹窗/赌坊详情底");
    public static Sprite 退出赌坊底 => 取("弹窗/退出赌坊底");
    public static Sprite 遮罩 => 取("弹窗/遮罩");

    static string 坊名名(int 坊)
    {
        return 坊 > 0 && 坊 < 坊名.Length ? 坊名[坊] : 坊名[1];
    }

    static int 品质索引(QualityType 品质, int 上限)
    {
        int i = (int)品质;
        if (i < 1) i = 1;
        if (i > 上限) i = 上限;
        return i;
    }

    static Sprite 取(string 名)
    {
        Sprite s = Resources.Load<Sprite>(根 + 名);
        if (s == null) Debug.LogWarning("缺少赌坊切图：" + 根 + 名);
        return s;
    }
}
