using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 纯展示用的占地背包：随机生成不同尺寸的物品并铺到格子里，不支持拖拽与手动整理。
/// 挂在背包内容区的 RectTransform 上，开启时自动随机一次，也可手动调用「重新随机」。
/// 赌坊界面会关闭「开启时随机」，改用 开始生成 / 尝试放置 / 单格放置 / 创建藏品 自行控制生成。
/// </summary>
public class 随机占格背包 : MonoBehaviour
{
    [Header("背包格数")]
    [Min(1)] public int 列数 = 10;
    [Min(1)] public int 行数 = 6;

    [Header("格子尺寸")]
    [Min(1f)] public float 每格像素 = 96f;
    [Min(0f)] public float 物品间距 = 4f;
    [Header("外观")]
    [Tooltip("不填则使用自身作为父节点；父节点上不要留 GridLayoutGroup")]
    public RectTransform 物品父节点;
    [Tooltip("可选，根节点或子节点需要带 Image；为空时自动创建色块")]
    public RectTransform 物品预制体;
    public Sprite[] 物品图标;
    [Tooltip("没有配置图标时，给自动创建的色块随机颜色")]
    public bool 无图标用随机颜色 = true;

    [Header("随机规则")]
    [Range(0.3f, 1f)] public float 填充率 = 1;
    [Min(1)] public int 最多物品数 = 300;
    [Tooltip("0 表示每次都用新的随机序列")]
    public int 随机种子;
    public bool 开启时随机 = true;

    [Header("可生成的尺寸（宽×高，单位：格）")]
    [Tooltip("与 Resources/Prefabs/Window/赌坊/藏品{宽}{高}.prefab 一一对应")]
    public Vector2Int[] 可生成尺寸 =
    {
        new Vector2Int(1, 1),
        new Vector2Int(2, 1),
        new Vector2Int(1, 2),
        new Vector2Int(3, 1),
        new Vector2Int(1, 3),
        new Vector2Int(2, 2),
        new Vector2Int(4, 2),
        new Vector2Int(2, 4),
        new Vector2Int(5, 2),
        new Vector2Int(2, 5),
        new Vector2Int(3, 3),
    };

    private readonly List<GameObject> 已生成 = new List<GameObject>();
    // 尺寸预制体按尺寸缓存：11 种尺寸各加载一次，避免每次创建藏品都触发 Resources.Load 同步读盘
    private static readonly Dictionary<string, RectTransform> 尺寸预制体缓存 = new Dictionary<string, RectTransform>();
    private System.Random 随机数;
    private bool[,] 占用;
    private int 占用格数;
    private RectTransform 父节点;
    private int 总列数;
    private int 总行数;

    /// <summary>所有格子是否都已被占用</summary>
    public bool 已填满
    {
        get { return 占用 != null && 占用格数 >= 总列数 * 总行数; }
    }

    public int 已占格数
    {
        get { return 占用格数; }
    }

    public int 剩余格数
    {
        get { return Mathf.Max(0, 总列数 * 总行数 - 占用格数); }
    }

    private void OnEnable()
    {
        if (开启时随机)
        {
            重新随机();
        }
    }

    [ContextMenu("重新随机")]
    public void 重新随机()
    {
        if (列数 <= 0 || 行数 <= 0 || 可生成尺寸 == null || 可生成尺寸.Length == 0)
        {
            return;
        }

        开始生成(随机种子);

        int 总格数 = 总列数 * 总行数;
        int 目标格数 = Mathf.Clamp(Mathf.RoundToInt(总格数 * 填充率), 1, 总格数);
        int 连续失败 = 0;
        // 随机摆放难免遇到边角塞不进的情况，连续失败足够多就收手
        const int 最大连续失败 = 400;

        while (占用格数 < 目标格数 && 已生成.Count < 最多物品数 && 连续失败 < 最大连续失败)
        {
            Vector2Int 尺寸 = 可生成尺寸[随机数.Next(可生成尺寸.Length)];
            if (尺寸.x <= 0 || 尺寸.y <= 0 || 尺寸.x > 总列数 || 尺寸.y > 总行数)
            {
                连续失败++;
                continue;
            }

            int 面积 = 尺寸.x * 尺寸.y;
            // 剩余格数不够时不再尝试这个大尺寸，避免超出目标填充率
            if (占用格数 + 面积 > 目标格数)
            {
                连续失败++;
                continue;
            }

            if (尝试放置(尺寸, out int x, out int y))
            {
                创建藏品(尺寸, x, y);
                连续失败 = 0;
            }
            else
            {
                连续失败++;
            }
        }
    }

    /// <summary>由外部接管生成：清空已有物品并重置占用表</summary>
    public void 开始生成(int 种子)
    {
        清除已有物品();

        总列数 = Mathf.Max(1, 列数);
        总行数 = Mathf.Max(1, 行数);
        占用 = new bool[总行数, 总列数];
        占用格数 = 0;
        随机数 = 种子 == 0 ? new System.Random() : new System.Random(种子);

        父节点 = 物品父节点 != null ? 物品父节点 : (RectTransform)transform;
        // 父节点若带布局组，会把子节点的锚点位置改回自动排版，这里直接停用
        GridLayoutGroup 布局组 = 父节点.GetComponent<GridLayoutGroup>();
        if (布局组 != null)
        {
            布局组.enabled = false;
        }
    }

    /// <summary>随机找一个能放下指定尺寸的空位，成功则占用该区域</summary>
    public bool 尝试放置(Vector2Int 尺寸, out int 格X, out int 格Y)
    {
        格X = 0;
        格Y = 0;

        if (占用 == null)
        {
            return false;
        }

        if (尺寸.x <= 0 || 尺寸.y <= 0 || 尺寸.x > 总列数 || 尺寸.y > 总行数)
        {
            return false;
        }

        int 尝试次数 = Mathf.Max(20, 总列数 * 总行数 * 2);
        for (int i = 0; i < 尝试次数; i++)
        {
            int x = 随机数.Next(0, 总列数 - 尺寸.x + 1);
            int y = 随机数.Next(0, 总行数 - 尺寸.y + 1);
            if (!能否放下(占用, x, y, 尺寸.x, 尺寸.y))
            {
                continue;
            }

            for (int row = y; row < y + 尺寸.y; row++)
            {
                for (int col = x; col < x + 尺寸.x; col++)
                {
                    占用[row, col] = true;
                }
            }

            占用格数 += 尺寸.x * 尺寸.y;
            格X = x;
            格Y = y;
            return true;
        }

        return false;
    }

    /// <summary>精确占用一个空格（用于保证底格被填满），被占用时返回 false</summary>
    public bool 单格放置(int 格X, int 格Y)
    {
        if (占用 == null || 格X < 0 || 格Y < 0 || 格X >= 总列数 || 格Y >= 总行数)
        {
            return false;
        }

        if (占用[格Y, 格X])
        {
            return false;
        }

        占用[格Y, 格X] = true;
        占用格数++;
        return true;
    }

    /// <summary>按尺寸取预制体（首次加载后缓存，命中缓存不再读盘）</summary>
    private static RectTransform 获取尺寸预制体(int 宽, int 高)
    {
        string key = 宽 + "x" + 高;
        if (尺寸预制体缓存.TryGetValue(key, out RectTransform 预制体))
        {
            return 预制体;
        }

        预制体 = Resources.Load<RectTransform>($"Prefabs/Window/赌坊/藏品{宽}{高}");
        尺寸预制体缓存[key] = 预制体;
        return 预制体;
    }

    /// <summary>背包内是否还存在能放下指定尺寸的空位（不占用，仅探测）</summary>
    public bool 能否放下尺寸(Vector2Int 尺寸)
    {
        if (占用 == null || 尺寸.x <= 0 || 尺寸.y <= 0 || 尺寸.x > 总列数 || 尺寸.y > 总行数)
        {
            return false;
        }

        for (int y = 0; y <= 总行数 - 尺寸.y; y++)
        {
            for (int x = 0; x <= 总列数 - 尺寸.x; x++)
            {
                if (能否放下(占用, x, y, 尺寸.x, 尺寸.y))
                {
                    return true;
                }
            }
        }

        return false;
    }

    /// <summary>按尺寸创建藏品物体并定位，返回创建出的物体</summary>
    public GameObject 创建藏品(Vector2Int 尺寸, int 格X, int 格Y)
    {
        GameObject go = 创建藏品对象(尺寸);
        if (go == null)
        {
            return null;
        }

        定位藏品(go, 尺寸, 格X, 格Y);
        已生成.Add(go);
        return go;
    }

    /// <summary>只创建藏品物体（不定位、不登记到内部列表），供外部对象池复用</summary>
    public GameObject 创建藏品对象(Vector2Int 尺寸)
    {
        if (父节点 == null)
        {
            父节点 = 物品父节点 != null ? 物品父节点 : (RectTransform)transform;
        }

        if (随机数 == null)
        {
            随机数 = new System.Random();
        }

        RectTransform 物品;
        Image 图片 = null;

        // 按尺寸加载对应藏品预制体：1×1 用「藏品11」，1×2 用「藏品12」，以此类推
        RectTransform 尺寸预制体 = 获取尺寸预制体(尺寸.x, 尺寸.y);
        if (尺寸预制体 != null)
        {
            物品 = Instantiate(尺寸预制体, 父节点);
        }
        else if (物品预制体 != null)
        {
            物品 = Instantiate(物品预制体, 父节点);
            图片 = 物品.GetComponent<Image>();
            if (图片 == null)
            {
                图片 = 物品.GetComponentInChildren<Image>();
            }
        }
        else
        {
            GameObject go = new GameObject("随机物品", typeof(RectTransform), typeof(Image));
            物品 = (RectTransform)go.transform;
            物品.SetParent(父节点, false);
            图片 = go.GetComponent<Image>();
        }

        if (图片 != null)
        {
            if (物品图标 != null && 物品图标.Length > 0)
            {
                图片.sprite = 物品图标[随机数.Next(物品图标.Length)];
                图片.type = Image.Type.Simple;
            }
            else if (无图标用随机颜色)
            {
                图片.color = Color.HSVToRGB((float)随机数.NextDouble(), 0.45f, 0.9f);
            }
        }

        return 物品.gameObject;
    }

    /// <summary>设置藏品物体的锚点、位置和尺寸（复用对象池里的物体时调用）</summary>
    public void 定位藏品(GameObject go, Vector2Int 尺寸, int 格X, int 格Y)
    {
        if (go == null)
        {
            return;
        }

        RectTransform 物品 = (RectTransform)go.transform;
        // 锚点统一为左上角，坐标即格子索引乘以格子尺寸
        物品.anchorMin = new Vector2(0, 1);
        物品.anchorMax = new Vector2(0, 1);
        物品.pivot = new Vector2(0, 1);
        物品.anchoredPosition = new Vector2(格X * 每格像素 + 物品间距 * 0.5f, -(格Y * 每格像素 + 物品间距 * 0.5f));
        物品.sizeDelta = new Vector2(尺寸.x * 每格像素 - 物品间距, 尺寸.y * 每格像素 - 物品间距);
    }

    private static bool 能否放下(bool[,] 占用, int x, int y, int 宽, int 高)
    {
        for (int row = y; row < y + 高; row++)
        {
            for (int col = x; col < x + 宽; col++)
            {
                if (占用[row, col])
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>清空已生成物品并同步清理内部列表，供外部在重渲染前调用</summary>
    public void 清除已有物品()
    {
        for (int i = 0; i < 已生成.Count; i++)
        {
            GameObject go = 已生成[i];
            if (go == null)
            {
                continue;
            }

            if (Application.isPlaying)
            {
                Destroy(go);
            }
            else
            {
                DestroyImmediate(go);
            }
        }

        已生成.Clear();
    }
}
