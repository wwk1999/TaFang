using System;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>藏品百科面板：品质/轮廓筛选 + 对象池列表渲染</summary>
public class 藏品百科面板 : MonoBehaviour
{
    [Header("品质筛选：子物体按 黄玄地天宇宙洪荒 顺序排列，每个含 Button 与 gou")]
    public Transform 品质筛选Content;

    [Header("轮廓筛选：每个尺寸对应一个预制体（按顺序拖入即可）")]
    public Transform 轮廓筛选Content;
    public List<轮廓筛选Prefab项> 轮廓筛选Prefab列表 = new List<轮廓筛选Prefab项>();

    [Serializable]
    public class 轮廓筛选Prefab项
    {
        public 藏品尺寸Type 尺寸;
        public GameObject 预制体;
    }

    [Header("藏品列表")]
    public Transform 列表Content;
    public GameObject 藏品百科ItemPrefab;

    [Header("筛选标题：显示当前选中的类型（所有/具体品质或轮廓）")]
    public TextMeshProUGUI 品质标题;
    public TextMeshProUGUI 轮廓标题;

    [Header("结果计数：共 N 件（美术 w02_t0125，右上对齐 857,372）")]
    public TextMeshProUGUI 计数标题;

    [Header("「全部藏品」清除筛选按钮（美术 w02_clear/w04_clear）")]
    public Button 全部藏品Button;

    // 筛选状态：None 表示不筛选（显示全部）
    // 美术 W2/W3/W4 默认选中：荒品 + 第4个轮廓 1×3（见 控件热区 w04_grade0 / w04_shape3）
    private QualityType 当前品质 = QualityType.荒品;
    private 藏品尺寸Type 当前轮廓 = 藏品尺寸Type.C1x3;

    // 品质筛选按钮：与 品质类型/品质gou 一一对应，按美术顺序 荒洪宙宇天地玄黄
    private readonly List<Button> 品质按钮 = new List<Button>();
    private readonly List<QualityType> 品质类型 = new List<QualityType>();
    private readonly List<GameObject> 品质gou = new List<GameObject>();

    // 轮廓筛选按钮
    private readonly List<藏品百科轮廓筛选Item> 轮廓按钮 = new List<藏品百科轮廓筛选Item>();

    // 对象池：item 存放在全局池（QueueController.DontDestroyOnLoad），
    // 由开始游戏加载界面阶段预热，避免首次打开百科弹窗时批量 Instantiate 卡顿
    private readonly List<藏品百科item> 活跃 = new List<藏品百科item>();

    // 全部藏品缓存，按品质从高到低排序
    private List<KeyValuePair<藏品Type, 藏品配置>> 全部藏品;

    private void Start()
    {
        缓存全部藏品();
        初始化品质筛选();
        初始化轮廓筛选();
        if (全部藏品Button != null) 全部藏品Button.onClick.AddListener(显示全部藏品);
        刷新列表();
    }

    /// <summary>「全部藏品」：清空品质与轮廓筛选，展示全部藏品（美术 clear 动作）。</summary>
    private void 显示全部藏品()
    {
        当前品质 = QualityType.None;
        当前轮廓 = 藏品尺寸Type.None;
        更新品质选中状态();
        更新轮廓选中状态();
        刷新列表();
    }

    private void 缓存全部藏品()
    {
        全部藏品 = new List<KeyValuePair<藏品Type, 藏品配置>>(赌坊Config.藏品配置);
        // 默认排序：品质从高到低（荒品最大），同品质按枚举序号升序
        全部藏品.Sort((a, b) =>
        {
            // CompareTo：a<b 返回负，a>b 返回正。取负号实现降序（高品质在前）
            int q = a.Value.QualityType.CompareTo(b.Value.QualityType);
            return q != 0 ? -q : a.Key.CompareTo(b.Key);
        });
    }

    #region 品质筛选

    private void 初始化品质筛选()
    {
        if (品质筛选Content == null) return;

        // 目标品质顺序：从高到低 荒洪宙宇天地玄黄（美术 W2 品质行从左到右）
        QualityType[] 顺序 =
        {
            QualityType.荒品, QualityType.洪品, QualityType.宙品, QualityType.宇品,
            QualityType.天品, QualityType.地品, QualityType.玄品, QualityType.黄品
        };

        // 清空缓存：域重载关闭或重复 Start 时避免重复绑定/列表错位
        品质按钮.Clear();
        品质类型.Clear();
        品质gou.Clear();

        for (int i = 0; i < 顺序.Length; i++)
        {
            QualityType q = 顺序[i];

            // 严格按节点名「品质筛选荒品」匹配，不再依赖预制体兄弟顺序或 Reverse 假设
            Transform child = 品质筛选Content.Find("品质筛选" + q);
            if (child == null)
            {
                // 兜底：按按钮单字文案匹配（荒/洪/宙/宇/天/地/玄/黄）
                string 单字 = q.ToString().Substring(0, 1);
                foreach (Transform c in 品质筛选Content)
                {
                    TextMeshProUGUI tmp = c.GetComponentInChildren<TextMeshProUGUI>();
                    if (tmp != null && tmp.text == 单字) { child = c; break; }
                }
            }
            if (child == null) continue;

            // 显式固化显示顺序，与美术一致（绝对坐标布局下仅影响层级/导航）
            child.SetSiblingIndex(i);

            // Button 可能在子节点上，用 GetComponentInChildren 查找
            Button btn = child.GetComponentInChildren<Button>();
            if (btn == null) continue;

            // gou 选中标记：优先直接子节点，找不到再遍历后代（含未激活节点）
            Transform gouT = child.Find("gou");
            if (gouT == null)
            {
                foreach (Transform c in child.GetComponentsInChildren<Transform>(true))
                {
                    if (c.name == "gou") { gouT = c; break; }
                }
            }

            品质按钮.Add(btn);
            品质类型.Add(q);
            品质gou.Add(gouT != null ? gouT.gameObject : null);

            // 清掉历史运行时监听后重绑，保证每个节点只映射到自己的品质
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => 点击品质(q));
        }

        更新品质选中状态();
    }

    private void 点击品质(QualityType q)
    {
        // 再次点击已选中的品质 → 取消筛选（显示全部）
        当前品质 = 当前品质 == q ? QualityType.None : q;
        更新品质选中状态();
        刷新列表();
    }

    private void 更新品质选中状态()
    {
        // 标题放在最前刷新：未选中任何品质时显示"所有"
        if (品质标题 != null)
        {
            品质标题.text = 当前品质 == QualityType.None ? "所有" : 当前品质.ToString();
        }

        // 按节点实际绑定的品质切换 gou，不再依赖下标与顺序数组
        for (int i = 0; i < 品质类型.Count && i < 品质gou.Count; i++)
        {
            if (品质gou[i] != null)
                品质gou[i].SetActive(当前品质 != QualityType.None && 品质类型[i] == 当前品质);
        }
    }

    #endregion

    #region 轮廓筛选

    private void 初始化轮廓筛选()
    {
        if (轮廓筛选Content == null) return;

        // 建立 尺寸→预制体 查找表
        Dictionary<藏品尺寸Type, GameObject> prefabDic = new Dictionary<藏品尺寸Type, GameObject>();
        foreach (轮廓筛选Prefab项 项 in 轮廓筛选Prefab列表)
        {
            if (项.预制体 != null) prefabDic[项.尺寸] = 项.预制体;
        }

        // 清空已有
        for (int i = 轮廓筛选Content.childCount - 1; i >= 0; i--)
        {
            Destroy(轮廓筛选Content.GetChild(i).gameObject);
        }
        轮廓按钮.Clear();

        // 所有尺寸（除 None），按面积从小到大排序
        List<藏品尺寸Type> sizes = new List<藏品尺寸Type>();
        foreach (藏品尺寸Type s in Enum.GetValues(typeof(藏品尺寸Type)))
        {
            if (s != 藏品尺寸Type.None) sizes.Add(s);
        }
        sizes.Sort((a, b) =>
        {
            Vector2Int sa = 赌坊Config.Get藏品尺寸(a);
            Vector2Int sb = 赌坊Config.Get藏品尺寸(b);
            int area = (sa.x * sa.y).CompareTo(sb.x * sb.y);
            return area != 0 ? area : sa.x.CompareTo(sb.x);
        });

        foreach (藏品尺寸Type s in sizes)
        {
            if (!prefabDic.TryGetValue(s, out GameObject prefab) || prefab == null) continue;
            GameObject go = Instantiate(prefab, 轮廓筛选Content);
            藏品百科轮廓筛选Item item = go.GetComponent<藏品百科轮廓筛选Item>();
            if (item == null) item = go.AddComponent<藏品百科轮廓筛选Item>();
            item.SetItem(s, 点击轮廓);
            轮廓按钮.Add(item);
        }

        更新轮廓选中状态();
    }

    private void 点击轮廓(藏品尺寸Type s)
    {
        // 再次点击已选中的尺寸 → 取消筛选（显示全部）
        当前轮廓 = 当前轮廓 == s ? 藏品尺寸Type.None : s;
        更新轮廓选中状态();
        刷新列表();
    }

    private void 更新轮廓选中状态()
    {
        foreach (藏品百科轮廓筛选Item item in 轮廓按钮)
        {
            item.SetSelected(item.尺寸 == 当前轮廓 && 当前轮廓 != 藏品尺寸Type.None);
        }

        if (轮廓标题 != null)
        {
            // 与藏品百科item的尺寸文本一致：C2x5 → 2X5
            轮廓标题.text = 当前轮廓 == 藏品尺寸Type.None
                ? "所有"
                : $"{当前轮廓.ToString().Replace("C", "").Replace("x", "X")}";
        }
    }

    #endregion

    #region 列表渲染（对象池）

    private void 刷新列表()
    {
        // 回收到全局池：改挂回 QueueController 容器下，窗口销毁/场景重建后池仍可复用
        foreach (藏品百科item item in 活跃)
        {
            item.gameObject.SetActive(false);
            item.transform.SetParent(QueueController.S.transform, false);
            QueueController.S.藏品百科itemQueue.Enqueue(item);
        }
        活跃.Clear();

        // 筛选
        List<KeyValuePair<藏品Type, 藏品配置>> 显示列表 = 获取筛选结果();

        // 美术 w02_t0125：右上结果计数
        if (计数标题 != null) 计数标题.text = $"共 {显示列表.Count} 件";

        int 序号 = 0;
        foreach (KeyValuePair<藏品Type, 藏品配置> kv in 显示列表)
        {
            藏品百科item item = 取出池item();
            item.gameObject.SetActive(true);
            // 强制设置兄弟顺序，避免对象池复用导致显示顺序错乱
            item.transform.SetSiblingIndex(序号);
            item.SetItem(kv.Key);
            活跃.Add(item);
            序号++;
        }
    }

    private List<KeyValuePair<藏品Type, 藏品配置>> 获取筛选结果()
    {
        List<KeyValuePair<藏品Type, 藏品配置>> 结果 = new List<KeyValuePair<藏品Type, 藏品配置>>();
        foreach (KeyValuePair<藏品Type, 藏品配置> kv in 全部藏品)
        {
            if (当前品质 != QualityType.None && kv.Value.QualityType != 当前品质) continue;
            if (当前轮廓 != 藏品尺寸Type.None && kv.Value.藏品尺寸Type != 当前轮廓) continue;
            结果.Add(kv);
        }
        return 结果;
    }

    private 藏品百科item 取出池item()
    {
        // 优先从全局池取（加载界面已预热）；丢弃场景重建后已销毁的残留引用
        Queue<藏品百科item> 全局池 = QueueController.S.藏品百科itemQueue;
        while (全局池.Count > 0)
        {
            藏品百科item item = 全局池.Dequeue();
            if (item == null) continue;
            item.transform.SetParent(列表Content, false);
            return item;
        }
        GameObject go = Instantiate(藏品百科ItemPrefab, 列表Content);
        藏品百科item newItem = go.GetComponent<藏品百科item>();
        if (newItem == null) newItem = go.AddComponent<藏品百科item>();
        return newItem;
    }

    #endregion
}
