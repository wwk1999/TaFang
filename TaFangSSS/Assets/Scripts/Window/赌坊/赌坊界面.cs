using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

/// <summary>赌坊主界面：赌坊切换、仓库生成/揭晓、道具使用、轮数与买下</summary>
public class 赌坊界面 : MonoBehaviour
{
    public Button 详情Button;
    public GameObject 详情界面;
    public Button 开仓1000次Button;
    public TextMeshProUGUI 开仓1000次平均灵石;

    public Button 藏品仓库;
    public GameObject 藏品仓库Obj;

    public Button 藏品百科;
    public Button 藏品百科mask;

    public GameObject 藏品百科Obj;

    public Button 退出按钮;
    public Button 下一轮按钮;
    public Button 买下按钮;
    public Button 换仓按钮;

    public Button 确认button;
    public Button 返回button;
    public GameObject 确认更换赌坊提示弹窗;

    [Header("退出赌坊确认弹窗（美术窗口9）")]
    public GameObject 退出确认弹窗;
    public Button 退出返回button;
    public Button 退出确认button;
    public Button 退出maskbutton;

    [Header("赌坊详情弹窗（美术窗口8）")]
    public Button 详情知道了按钮;
    public Button 详情mask按钮;

    [Header("页眉仓库按钮文本（藏品仓库 / 返回开仓）")]
    public TextMeshProUGUI 仓库页签字;

    public GameObject 赌坊列表Content;
    public GameObject 商店Content;
    public GameObject 道具信息Content;

    public RectTransform 底格content;
    public 随机占格背包 藏品背包;

    public TextMeshProUGUI 当前轮数;
    public TextMeshProUGUI 仓库价格;
    public TextMeshProUGUI 当前灵石;
    public TextMeshProUGUI 藏品总价值;
    public TextMeshProUGUI 当前赌坊名;
    public Button 更换赌坊maskbutton;

    // 页眉页签与赌坊列表分页
    public Button 赌坊列表按钮;
    public TextMeshProUGUI 赌坊列表页签字;
    public TextMeshProUGUI 藏品百科页签字;
    public RectTransform 激活页签图;
    public ScrollRect 赌坊列表滚动;
    public Button 上一页按钮;
    public Button 下一页按钮;
    public TextMeshProUGUI 列表页码;
    public GameObject 主界面主体;
    public GameObject 仓盘节点;

    // W1 专属但未归入「主界面主体」的节点：美术 W2/W3/W4 不显示赌坊列表标题、场地竖线与分页器
    private GameObject 赌坊列表标题节点;
    private GameObject 场地竖线节点;
    private bool 主界面附属节点已缓存;

    // 底格每行高度：仓库外框高度 = 行数 × 该值，与藏品背包的每格像素+间距对齐
    private const float 每行高度 = 87f;
    // 赌坊列表为可自由滚动的竖向列表，可视 7 行；上一页/下一页按 5 行步进
    // 行距 = 99 + 12 = 111，翻页位移 = 翻页步长(5) × 111
    private const int 每页行数 = 7;
    private const int 翻页步长 = 5;
    private const float 列表行距 = 111f;
    private const float 翻页步长像素 = 翻页步长 * 列表行距;

    private 赌坊Type 待切换赌坊 = 赌坊Type.None;
    private readonly Dictionary<QualityType, List<藏品Type>> 品质候选缓存 = new Dictionary<QualityType, List<藏品Type>>();

    // 预制体缓存：避免每次开仓/换仓/刷新列表都触发 Resources.Load 同步读盘
    private GameObject 赌坊item预制体;
    private GameObject 赌坊商品item预制体;
    private GameObject 道具信息Item预制体;

    // 全部藏品尺寸（去掉 None），固定顺序，避免热路径反复 Enum.GetValues 分配
    private static readonly 藏品尺寸Type[] 全部尺寸 =
    {
        藏品尺寸Type.C1x1, 藏品尺寸Type.C1x2, 藏品尺寸Type.C2x1,
        藏品尺寸Type.C1x3, 藏品尺寸Type.C3x1, 藏品尺寸Type.C2x2,
        藏品尺寸Type.C3x3, 藏品尺寸Type.C2x4, 藏品尺寸Type.C4x2,
        藏品尺寸Type.C2x5, 藏品尺寸Type.C5x2,
    };

    // 生成仓库每轮复用的「当前背包还放得下的藏品」池，避免反复 new 列表与遍历全量候选
    private readonly List<藏品Type> 本轮候选 = new List<藏品Type>();
    private readonly List<float> 本轮权重 = new List<float>();
    private readonly List<Vector2Int> 本轮尺寸 = new List<Vector2Int>();
    private float 本轮总权重;

    // 藏品Type → 尺寸缓存，热路径不再反复查配置字典 + switch
    private static readonly Dictionary<藏品Type, Vector2Int> 藏品尺寸缓存 = new Dictionary<藏品Type, Vector2Int>();

    // 渲染对象池：按尺寸复用藏品物体，换仓时只更新内容与位置，避免整表 Destroy + Instantiate
    private sealed class 藏品视图
    {
        public GameObject 物体;
        public Vector2Int 尺寸;
        public Image 背景;
        public Transform icon节点;
        public Image icon图;
        public Transform name节点;
        public TextMeshProUGUI name文本;
    }

    private readonly Dictionary<Vector2Int, Stack<藏品视图>> 藏品空闲池 = new Dictionary<Vector2Int, Stack<藏品视图>>();
    private readonly List<藏品视图> 藏品使用中 = new List<藏品视图>();

    // 已确认放不下的尺寸：占用只增不减，标记后本次生成内不再重复全表扫描
    private readonly bool[] 尺寸不可放 = new bool[全部尺寸.Length];


    private void Awake()
    {
        // 仓库生成完全由本界面控制，避免随机占格背包在启用时自己随机一次
        if (藏品背包 != null)
        {
            藏品背包.开启时随机 = false;
        }
    }

    private void Start()
    {
        ObserverModuleManager.S.RegisterEvent("赌坊Item点击", 赌坊Item点击);
        ObserverModuleManager.S.RegisterEvent("赌坊道具使用", 道具使用事件);
        详情Button.onClick.AddListener(() =>
        {
            详情界面.SetActive(true);
        });
        if (详情知道了按钮 != null)
            详情知道了按钮.onClick.AddListener(() => 详情界面.SetActive(false));
        if (详情mask按钮 != null)
            详情mask按钮.onClick.AddListener(() => 详情界面.SetActive(false));

        藏品仓库.onClick.AddListener(切换仓库窗口);
        var 仓库面板 = 藏品仓库Obj != null ? 藏品仓库Obj.GetComponent<藏品仓库>() : null;
        if (仓库面板 != null && 仓库面板.exitButton != null) 仓库面板.exitButton.onClick.AddListener(刷新页签);
        if (退出按钮 != null)
        {
            退出按钮.onClick.AddListener(打开退出确认);
        }
        if (退出返回button != null) 退出返回button.onClick.AddListener(关闭退出确认);
        if (退出确认button != null) 退出确认button.onClick.AddListener(确认退出赌坊);
        if (退出maskbutton != null) 退出maskbutton.onClick.AddListener(关闭退出确认);

        更换赌坊maskbutton.onClick.AddListener(() =>
        {
            确认更换赌坊提示弹窗.gameObject.SetActive(false);
        });
        藏品百科.onClick.AddListener(切换百科窗口);
        藏品百科mask.onClick.AddListener(() =>
        {
            藏品百科Obj.SetActive(false);
            刷新页签();
        });
        if (赌坊列表按钮 != null)
        {
            赌坊列表按钮.onClick.AddListener(() =>
            {
                if (藏品百科Obj != null) 藏品百科Obj.SetActive(false);
                if (藏品仓库Obj != null) 藏品仓库Obj.SetActive(false);
                刷新页签();
            });
        }
        if (上一页按钮 != null) 上一页按钮.onClick.AddListener(() => 赌坊列表翻页(-1));
        if (下一页按钮 != null) 下一页按钮.onClick.AddListener(() => 赌坊列表翻页(1));
        if (赌坊列表滚动 != null)
        {
            // 左侧赌坊列表可自由滚动：拖动/滚轮浏览，页码与翻页箭头随滚动位置刷新
            赌坊列表滚动.vertical = true;
            赌坊列表滚动.horizontal = false;
            赌坊列表滚动.movementType = ScrollRect.MovementType.Clamped;
            赌坊列表滚动.inertia = true;
            赌坊列表滚动.scrollSensitivity = 40f;
            赌坊列表滚动.onValueChanged.RemoveListener(赌坊列表滚动变更);
            赌坊列表滚动.onValueChanged.AddListener(赌坊列表滚动变更);
        }
        if (下一轮按钮 != null) 下一轮按钮.onClick.AddListener(下一轮);
        if (买下按钮 != null) 买下按钮.onClick.AddListener(买下);
        if (换仓按钮 != null) 换仓按钮.onClick.AddListener(换仓);
        if (确认button != null) 确认button.onClick.AddListener(确认更换赌坊);
        if (返回button != null) 返回button.onClick.AddListener(隐藏确认弹窗);
        if (开仓1000次Button != null) 开仓1000次Button.onClick.AddListener(调试开仓10000次);
    }

    private void OnDestroy()
    {
        ObserverModuleManager.S.UnRegisterEvent("赌坊Item点击", 赌坊Item点击);
        ObserverModuleManager.S.UnRegisterEvent("赌坊道具使用", 道具使用事件);
        if (赌坊列表滚动 != null) 赌坊列表滚动.onValueChanged.RemoveListener(赌坊列表滚动变更);

        // 池化节点不由背包统一销毁，界面销毁时自行清理
        for (int i = 0; i < 藏品使用中.Count; i++)
        {
            if (藏品使用中[i] != null && 藏品使用中[i].物体 != null) Destroy(藏品使用中[i].物体);
        }
        藏品使用中.Clear();

        foreach (KeyValuePair<Vector2Int, Stack<藏品视图>> kv in 藏品空闲池)
        {
            while (kv.Value.Count > 0)
            {
                藏品视图 视图 = kv.Value.Pop();
                if (视图 != null && 视图.物体 != null) Destroy(视图.物体);
            }
        }
        藏品空闲池.Clear();
    }

    private void OnEnable()
    {
        显示界面();
        刷新页签();
        // 动态生成的列表首次打开容易出现布局错乱，延迟一帧再强制重建
        StartCoroutine(延迟刷新布局());
    }

    private void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape)) return;

        // Esc 等价于弹窗的取消键：先关最上层弹窗，最后才打开 W9 退出确认
        if (退出确认弹窗 != null && 退出确认弹窗.activeSelf)
        {
            关闭退出确认();
            return;
        }
        if (确认更换赌坊提示弹窗 != null && 确认更换赌坊提示弹窗.activeSelf)
        {
            隐藏确认弹窗();
            return;
        }
        if (详情界面 != null && 详情界面.activeSelf)
        {
            详情界面.SetActive(false);
            return;
        }

        打开退出确认();
    }

    private IEnumerator 延迟刷新布局()
    {
        yield return null;
        if (!gameObject.activeInHierarchy) yield break;
        刷新布局();
        // 重建后按新的 Content 高度重新钳制，保持用户原来的滚动位置
        赌坊列表滚动到(当前滚动偏移);
    }

    private void 刷新布局()
    {
        Canvas.ForceUpdateCanvases();
        // 从最深层的 LayoutGroup 往上重建，覆盖赌坊列表、商店、道具背包和仓库
        LayoutGroup[] 布局组 = GetComponentsInChildren<LayoutGroup>(true);
        for (int i = 布局组.Length - 1; i >= 0; i--)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(布局组[i].GetComponent<RectTransform>());
        }
    }

    /// <summary>缓存直接挂在 Canvas/bg 下、未归入「主界面主体」的 W1 装饰节点（幂等）。</summary>
    private void 缓存主界面附属节点()
    {
        if (主界面附属节点已缓存) return;
        主界面附属节点已缓存 = true;
        Transform bg = transform.Find("Canvas/bg");
        if (bg == null) return;
        Transform 标题 = bg.Find("赌坊列表标题");
        if (标题 != null) 赌坊列表标题节点 = 标题.gameObject;
        Transform 竖线 = bg.Find("场地竖线");
        if (竖线 != null) 场地竖线节点 = 竖线.gameObject;
    }

    /// <summary>页眉页签：藏品百科打开时高亮百科页签，否则高亮赌坊列表页签。</summary>
    private void 刷新页签()
    {
        bool 百科开 = 藏品百科Obj != null && 藏品百科Obj.activeSelf;
        bool 仓库开 = 藏品仓库Obj != null && 藏品仓库Obj.activeSelf;
        bool 主界面可见 = !百科开 && !仓库开;
        if (主界面主体 != null) 主界面主体.SetActive(主界面可见);
        if (仓盘节点 != null) 仓盘节点.SetActive(!仓库开);

        // W2/W3/W4：隐藏 W1 的赌坊列表花饰标题、场地竖线与左下分页器（美术这些窗口无 w01_prev/nexthouse）
        缓存主界面附属节点();
        if (赌坊列表标题节点 != null) 赌坊列表标题节点.SetActive(主界面可见);
        if (场地竖线节点 != null) 场地竖线节点.SetActive(主界面可见);
        if (上一页按钮 != null) 上一页按钮.gameObject.SetActive(主界面可见);
        if (下一页按钮 != null) 下一页按钮.gameObject.SetActive(主界面可见);
        if (列表页码 != null) 列表页码.gameObject.SetActive(主界面可见);
        // 美术 W4（藏品仓库与百科）画面中没有下一轮/开仓/换仓三个底部操作按钮
        if (下一轮按钮 != null) 下一轮按钮.gameObject.SetActive(!仓库开);
        if (买下按钮 != null) 买下按钮.gameObject.SetActive(!仓库开);
        if (换仓按钮 != null) 换仓按钮.gameObject.SetActive(!仓库开);
        if (激活页签图 != null)
            激活页签图.anchoredPosition = 百科开 ? new Vector2(447, -11) : new Vector2(259, -11);
        if (赌坊列表页签字 != null)
            赌坊列表页签字.color = 百科开 ? new Color32(228, 227, 205, 255) : new Color32(255, 227, 171, 255);
        if (藏品百科页签字 != null)
            藏品百科页签字.color = 百科开 ? new Color32(255, 227, 171, 255) : new Color32(228, 227, 205, 255);

        // 美术 W4：仓库与百科同屏时，页眉仓库按钮文案变为「返回开仓」（w04_t0011），其余窗口为「藏品仓库」
        if (仓库页签字 != null)
            仓库页签字.text = 仓库开 ? "返回开仓" : "藏品仓库";
    }

    /// <summary>页眉仓库按钮（美术 store 动作）：
    /// W1/W2/W3 点击进入 W4（藏品仓库 + 藏品百科同屏）；W4 中显示「返回开仓」，回到 W3（关仓库、保留百科对照）。</summary>
    private void 切换仓库窗口()
    {
        bool 仓库开 = 藏品仓库Obj != null && 藏品仓库Obj.activeSelf;
        if (仓库开)
        {
            藏品仓库Obj.SetActive(false);
        }
        else
        {
            藏品仓库Obj.SetActive(true);
            if (藏品百科Obj != null && !藏品百科Obj.activeSelf) 藏品百科Obj.SetActive(true);
        }
        刷新页签();
    }

    /// <summary>页眉百科页签（美术 tab1 动作）：W4 中点击回到 W2（关仓库、百科保持打开）；其余状态切换百科显隐。</summary>
    private void 切换百科窗口()
    {
        if (藏品仓库Obj != null && 藏品仓库Obj.activeSelf)
        {
            藏品仓库Obj.SetActive(false);
            if (藏品百科Obj != null) 藏品百科Obj.SetActive(true);
        }
        else if (藏品百科Obj != null)
        {
            藏品百科Obj.SetActive(!藏品百科Obj.activeSelf);
        }
        刷新页签();
    }

    /// <summary>打开 W9 退出赌坊确认窗（页眉 X 与 Esc 均走此入口，对应美术 w01_close → 窗口9）。</summary>
    private void 打开退出确认()
    {
        if (退出确认弹窗 != null) 退出确认弹窗.SetActive(true);
    }

    private void 关闭退出确认()
    {
        if (退出确认弹窗 != null) 退出确认弹窗.SetActive(false);
    }

    /// <summary>W9「退出」（w09_leave）：关闭所有弹窗并真正关闭赌坊界面，回到进入前的界面。</summary>
    private void 确认退出赌坊()
    {
        关闭退出确认();
        隐藏确认弹窗();
        if (详情界面 != null) 详情界面.SetActive(false);
        gameObject.SetActive(false);
    }

    /// <summary>赌坊列表为可滚动列表：上一页/下一页按 5 行步进，其余位置由拖动/滚轮自由控制。</summary>
    private void 赌坊列表翻页(int 方向)
    {
        int 页 = Mathf.RoundToInt(当前滚动偏移 / 翻页步长像素);
        页 = Mathf.Clamp(页 + 方向, 0, 赌坊列表最大页码());
        赌坊列表滚动到(页 * 翻页步长像素);
    }

    /// <summary>列表滚动位置（Content 顶部对齐视口顶部时为 0，向下滚动为正）。</summary>
    private float 当前滚动偏移
    {
        get
        {
            if (赌坊列表Content == null) return 0f;
            return ((RectTransform)赌坊列表Content.transform).anchoredPosition.y;
        }
    }

    /// <summary>Content 高度超出视口的部分，即列表可滚动的最大偏移。</summary>
    private float 最大滚动偏移()
    {
        if (赌坊列表Content == null || 赌坊列表滚动 == null) return 0f;
        float 视口高 = 赌坊列表滚动.viewport != null ? 赌坊列表滚动.viewport.rect.height : 0f;
        float 内容高 = ((RectTransform)赌坊列表Content.transform).rect.height;
        return Mathf.Max(0f, 内容高 - 视口高);
    }

    private int 赌坊列表最大页码()
    {
        float 最大 = 最大滚动偏移();
        if (最大 <= 0f) return 0;
        return Mathf.CeilToInt(最大 / 翻页步长像素);
    }

    /// <summary>滚动到指定偏移（钳制在可滚动范围内）；Content pivot 与 anchor 均为左上。</summary>
    private void 赌坊列表滚动到(float 偏移)
    {
        if (赌坊列表Content == null) return;
        if (赌坊列表滚动 != null) 赌坊列表滚动.StopMovement();
        RectTransform 内容 = (RectTransform)赌坊列表Content.transform;
        float 目标 = Mathf.Clamp(偏移, 0f, 最大滚动偏移());
        内容.anchoredPosition = new Vector2(内容.anchoredPosition.x, 目标);
        刷新页码文本();
        刷新翻页按钮状态();
    }

    private void 赌坊列表滚动变更(Vector2 归一化位置)
    {
        刷新页码文本();
        刷新翻页按钮状态();
    }

    private void 刷新页码文本()
    {
        if (列表页码 == null || 赌坊列表Content == null) return;
        // 换赌坊时旧item延后销毁且已被隐藏，按激活item统计，避免页码短暂出现双倍总数
        Transform 内容根 = 赌坊列表Content.transform;
        int 总 = 0;
        for (int i = 0; i < 内容根.childCount; i++)
        {
            if (内容根.GetChild(i).gameObject.activeSelf) 总++;
        }
        if (总 <= 0) return;
        int 首行 = Mathf.Clamp(Mathf.RoundToInt(当前滚动偏移 / 列表行距), 0, 总 - 1);
        列表页码.text = $"{首行 + 1} – {Mathf.Min(首行 + 每页行数, 总)} / {总}";
    }

    private void 刷新翻页按钮状态()
    {
        float 偏移 = 当前滚动偏移;
        float 最大 = 最大滚动偏移();
        设置翻页按钮(上一页按钮, 偏移 > 1f);
        设置翻页按钮(下一页按钮, 偏移 < 最大 - 1f);
    }

    /// <summary>美术 locked 按钮不接受输入；箭头在「符号_常态」（深青绿）与「符号_禁用」（淡灰）两套校对图标间切换。</summary>
    private static void 设置翻页按钮(Button 按钮, bool 可点)
    {
        if (按钮 == null) return;
        按钮.interactable = 可点;
        Transform 常态 = 按钮.transform.Find("符号_常态");
        Transform 禁用 = 按钮.transform.Find("符号_禁用");
        if (常态 != null) 常态.gameObject.SetActive(可点);
        if (禁用 != null) 禁用.gameObject.SetActive(!可点);
    }

    #region 显示

    public void 显示界面()
    {
        // 子节点的 OnEnable 可能晚于本界面执行，这里再兜底关闭自动随机
        if (藏品背包 != null) 藏品背包.开启时随机 = false;

        赌坊存档 存档 = PlayerData.S.赌坊存档;
        if (存档.当前赌坊Type == 赌坊Type.None || !赌坊Config.赌坊配置.ContainsKey(存档.当前赌坊Type))
        {
            存档.当前赌坊Type = 取默认赌坊();
        }

        if (存档.轮数 < 1) 存档.轮数 = 1;

        刷新赌坊列表();

        // 旧存档的仓库按旧配置生成，配置版本变化后重新开仓，保证新增藏品的图标能出现
        if (存档.藏品列表.Count == 0 || 存档.配置版本 != 赌坊Config.赌坊配置版本)
        {
            生成仓库();
        }

        刷新底格();
        渲染藏品();
        刷新商店();
        刷新道具信息();
        刷新信息();
        刷新按钮();

        if (确认更换赌坊提示弹窗 != null) 确认更换赌坊提示弹窗.SetActive(false);
        待切换赌坊 = 赌坊Type.None;
    }

    private static 赌坊Type 取默认赌坊()
    {
        foreach (赌坊Type type in 赌坊Config.赌坊配置.Keys)
        {
            if (type != 赌坊Type.None) return type;
        }

        return 赌坊Type.铜钱巷;
    }

    private void 刷新赌坊列表()
    {
        if (赌坊列表Content == null) return;

        清空列表(赌坊列表Content);
        if (赌坊item预制体 == null) 赌坊item预制体 = Resources.Load<GameObject>("Prefabs/Window/赌坊/赌坊item");
        GameObject prefab = 赌坊item预制体;
        if (prefab == null) return;

        赌坊存档 存档 = PlayerData.S.赌坊存档;
        foreach (赌坊Type type in 赌坊Config.赌坊配置.Keys)
        {
            赌坊item item = Instantiate(prefab, 赌坊列表Content.transform).GetComponent<赌坊item>();
            if (item == null) continue;

            item.赌坊Type = type;
            item.是否选中 = type == 存档.当前赌坊Type;
            item.SetItem();
        }

        // 换赌坊只重建条目，保留用户原来的滚动位置；只有选中坊完全不在可视区时才滚动过去
        float 原偏移 = 当前滚动偏移;
        LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)赌坊列表Content.transform);
        赌坊列表滚动到(原偏移);
        保证选中赌坊可见();
    }

    /// <summary>选中坊完整落在视口外时才最小幅度滚动，让它进入可视区；已可见则不动。</summary>
    private void 保证选中赌坊可见()
    {
        if (赌坊列表Content == null || 赌坊列表滚动 == null) return;

        赌坊Type 当前 = PlayerData.S.赌坊存档.当前赌坊Type;
        Transform 内容根 = 赌坊列表Content.transform;
        int 选中行 = -1;
        for (int i = 0; i < 内容根.childCount; i++)
        {
            if (!内容根.GetChild(i).gameObject.activeSelf) continue;
            赌坊item item = 内容根.GetChild(i).GetComponent<赌坊item>();
            if (item != null && item.赌坊Type == 当前)
            {
                选中行 = i;
                break;
            }
        }

        if (选中行 < 0) return;

        float 行顶 = 选中行 * 列表行距;
        float 行底 = 行顶 + 列表行距;
        float 视口高 = 赌坊列表滚动.viewport != null ? 赌坊列表滚动.viewport.rect.height : 0f;
        float 顶 = 当前滚动偏移;

        if (行顶 < 顶) 赌坊列表滚动到(行顶);
        else if (行底 > 顶 + 视口高) 赌坊列表滚动到(行底 - 视口高);
    }

    private void 刷新底格()
    {
        if (底格content == null) return;

        int 行 = 取行数();
        int 列 = 取列数();
        int 显示数量 = 行 * 列;

        // 预制体默认只有 8 行底格，行数更高的赌坊用第一个底格复制补齐
        if (底格content.childCount > 0)
        {
            GameObject 模板 = 底格content.GetChild(0).gameObject;
            while (底格content.childCount < 显示数量)
            {
                Instantiate(模板, 底格content);
            }
        }

        for (int i = 0; i < 底格content.childCount; i++)
        {
            Transform child = 底格content.GetChild(i);
            child.gameObject.SetActive(i < 显示数量);
        }

        // 仓库外框高度 = 行数 × 每行高度，行数超过一屏时可下滑查看
        RectTransform 仓库框 = 底格content.parent as RectTransform;
        if (仓库框 != null)
        {
            仓库框.sizeDelta = new Vector2(仓库框.sizeDelta.x, 行 * 每行高度);
            // 高度变化后立即重建上层布局，让 ScrollRect 的可滚动区域同步更新
            if (仓库框.parent is RectTransform 父节点)
            {
                LayoutRebuilder.MarkLayoutForRebuild(父节点);
            }
        }
    }

    private void 刷新商店()
    {
        if (商店Content == null) return;

        清空列表(商店Content);
        if (赌坊商品item预制体 == null) 赌坊商品item预制体 = Resources.Load<GameObject>("Prefabs/Window/赌坊/赌坊商品item");
        GameObject prefab = 赌坊商品item预制体;
        if (prefab == null) return;

        foreach (KeyValuePair<赌坊道具Type, 道具配置> kv in 赌坊Config.道具配置)
        {
            if(kv.Key==赌坊道具Type.藏品平均价值)continue;
            赌坊商品item item = Instantiate(prefab, 商店Content.transform).GetComponent<赌坊商品item>();
            if (item == null) continue;

            item.道具Type = kv.Key;
            item.SetItem();
        }
    }

    private void 刷新信息()
    {
        赌坊存档 存档 = PlayerData.S.赌坊存档;

        if (当前轮数 != null) 当前轮数.text = 存档.轮数.ToString();
        if (当前赌坊名 != null) 当前赌坊名.text = 赌坊Config.Get多语言赌坊名(存档.当前赌坊Type);
        if (仓库价格 != null) 仓库价格.text = PlayerData.S.格式化数字(计算价格());

        // 藏品总价值：开仓（买下）后显示本仓藏品的总灵石价值；换仓/重新生成仓库后重置为 0
        if (藏品总价值 != null)
        {
            藏品总价值.text = 存档.已买下
                ? PlayerData.S.格式化数字(计算仓库藏品总灵石())
                : "0";
        }

        string 灵石 = PlayerData.S.格式化数字(PlayerData.S.PropListDic[PropType.灵石]);
        if (当前灵石 != null) 当前灵石.text = 灵石;
    }

    private void 刷新按钮()
    {
        赌坊存档 存档 = PlayerData.S.赌坊存档;

        if (下一轮按钮 != null) 下一轮按钮.interactable = !存档.已买下 && 存档.轮数 < 取最大轮数();
        if (买下按钮 != null) 买下按钮.interactable = !存档.已买下;
    }

    #endregion

    #region 仓库生成与渲染

    public void 生成仓库()
    {
        赌坊存档 存档 = PlayerData.S.赌坊存档;
        存档.藏品列表.Clear();
        存档.道具信息列表.Clear();
        存档.轮数 = 1;
        存档.本轮已用道具 = 赌坊道具Type.None;
        存档.已买下 = false;
        存档.已显示最大藏品轮廓 = false;
        存档.配置版本 = 赌坊Config.赌坊配置版本;

        清空藏品();
        if (藏品背包 == null) return;

        int 行 = 取行数();
        int 列 = 取列数();
        // 行数随赌坊配置变化，必须先同步给占地背包再重置占用表
        藏品背包.行数 = 行;
        藏品背包.列数 = 列;
        藏品背包.开始生成(0);
        System.Array.Clear(尺寸不可放, 0, 尺寸不可放.Length);
        int 连续失败 = 0;
        while (!藏品背包.已填满 && 连续失败 < 400)
        {
            QualityType 品质 = 按概率抽取品质();
            // 只汇总当前背包还放得下的藏品，避免抽到放不下的尺寸白白浪费大量 尝试放置 探测
            构建本轮可放候选(品质);

            bool 已放置 = false;
            int 候选数 = 本轮候选.Count;
            if (候选数 > 0)
            {
                bool 宙以上 = 品质 >= QualityType.宙品;
                // 候选已限定为放得下的尺寸，放置成功率极高，少量重试即可
                int 尝试次数 = Mathf.Min(候选数, 4);
                for (int i = 0; i < 尝试次数; i++)
                {
                    int idx = 本轮抽候选索引(宙以上);
                    藏品Type type = 本轮候选[idx];
                    Vector2Int 尺寸 = 本轮尺寸[idx];
                    if (藏品背包.尝试放置(尺寸, out int 格X, out int 格Y))
                    {
                        记录藏品(type, 尺寸, 格X, 格Y);
                        已放置 = true;
                        break;
                    }
                }
            }

            连续失败 = 已放置 ? 0 : 连续失败 + 1;
        }

        补满空格(行, 列);
    }

    /// <summary>把当前品质下「背包还放得下」的藏品汇总到 本轮候选/权重/尺寸，复用列表避免热路径分配</summary>
    private void 构建本轮可放候选(QualityType 品质)
    {
        本轮候选.Clear();
        本轮权重.Clear();
        本轮尺寸.Clear();
        本轮总权重 = 0f;

        for (int s = 0; s < 全部尺寸.Length; s++)
        {
            // 占用只会增加，之前放不下的尺寸之后也不可能放下，直接跳过
            if (尺寸不可放[s]) continue;

            藏品尺寸Type sizeType = 全部尺寸[s];
            Vector2Int sizeVec = 赌坊Config.Get藏品尺寸(sizeType);
            if (!藏品背包.能否放下尺寸(sizeVec))
            {
                尺寸不可放[s] = true;
                continue;
            }

            赌坊Config.出货抽取池 池 = 赌坊Config.Get抽取池(品质, sizeType);
            int n = 池.藏品.Count;
            for (int i = 0; i < n; i++)
            {
                本轮候选.Add(池.藏品[i]);
                // 宙品及以上用出货权重；其余品质每件权重 1（等效均匀随机）
                float w = 品质 >= QualityType.宙品 ? 池.权重[i] : 1f;
                本轮权重.Add(w);
                本轮尺寸.Add(sizeVec);
                本轮总权重 += w;
            }
        }
    }

    /// <summary>按 本轮权重 抽一个候选索引（非宙品或总权重<=0 时退化为均匀随机）</summary>
    private int 本轮抽候选索引(bool 宙以上)
    {
        int n = 本轮候选.Count;
        if (n <= 1) return 0;
        if (!宙以上 || 本轮总权重 <= 0f) return Random.Range(0, n);

        float r = Random.Range(0f, 本轮总权重);
        for (int i = 0; i < n; i++)
        {
            r -= 本轮权重[i];
            if (r <= 0f) return i;
        }
        return n - 1;
    }

    private void 补满空格(int 行, int 列)
    {
        for (int y = 0; y < 行; y++)
        {
            for (int x = 0; x < 列; x++)
            {
                if (藏品背包.已填满) return;

                藏品Type type = 取单格藏品(按概率抽取品质());
                if (type == 藏品Type.None) continue;
                if (!藏品背包.单格放置(x, y)) continue;

                记录藏品(type, new Vector2Int(1, 1), x, y);
            }
        }
    }

    private static void 记录藏品(藏品Type type, Vector2Int 尺寸, int 格X, int 格Y)
    {
        PlayerData.S.赌坊存档.藏品列表.Add(new 赌坊藏品存档
        {
            格X = 格X,
            格Y = 格Y,
            宽 = 尺寸.x,
            高 = 尺寸.y,
            藏品Type = type,
            已揭示 = false,
        });
    }

    private void 渲染藏品()
    {
        // 清理非池化对象（历史路径/自动随机可能残留的），池化节点不在 已生成 里，不受影响
        清空藏品();
        回收藏品视图();
        if (藏品背包 == null) return;

        赌坊存档 存档 = PlayerData.S.赌坊存档;
        List<赌坊藏品存档> 列表 = 存档.藏品列表;
        int 最大索引 = 取最大藏品索引(列表);

        for (int i = 0; i < 列表.Count; i++)
        {
            赌坊藏品存档 数据 = 列表[i];
            bool 全部显示 = 存档.已买下;
            bool 显示轮廓 = !全部显示 && !数据.已揭示 && 存档.已显示最大藏品轮廓 && i == 最大索引;
            if (!全部显示 && !数据.已揭示 && !显示轮廓) continue;

            Vector2Int 尺寸 = new Vector2Int(数据.宽, 数据.高);
            藏品视图 视图 = 借藏品视图(尺寸);
            if (视图 == null) continue;

            藏品背包.定位藏品(视图.物体, 尺寸, 数据.格X, 数据.格Y);

            藏品配置 config = 赌坊Config.藏品配置[数据.藏品Type];

            if (视图.背景 != null)
            {
                视图.背景.sprite = 显示轮廓
                    ? 赌坊新图.空仓格
                    : 赌坊新图.仓格(config.QualityType);
            }

            if (视图.icon节点 != null)
            {
                视图.icon节点.gameObject.SetActive(全部显示);
                if (全部显示 && 视图.icon图 != null) 视图.icon图.sprite = ResourcesConfig.Get藏品Sprite(数据.藏品Type);
            }

            if (视图.name节点 != null)
            {
                视图.name节点.gameObject.SetActive(全部显示);
                if (全部显示 && 视图.name文本 != null) 视图.name文本.text = 赌坊Config.Get多语言藏品名(数据.藏品Type);
            }
        }
    }

    /// <summary>把当前在用的节点隐藏并归还空闲池，不销毁</summary>
    private void 回收藏品视图()
    {
        for (int i = 0; i < 藏品使用中.Count; i++)
        {
            藏品视图 视图 = 藏品使用中[i];
            if (视图 == null || 视图.物体 == null) continue;

            视图.物体.SetActive(false);
            if (!藏品空闲池.TryGetValue(视图.尺寸, out Stack<藏品视图> 栈))
            {
                栈 = new Stack<藏品视图>();
                藏品空闲池[视图.尺寸] = 栈;
            }
            栈.Push(视图);
        }

        藏品使用中.Clear();
    }

    /// <summary>按尺寸借一个节点：优先复用池里已有的，没有再新建（附带子节点引用缓存）</summary>
    private 藏品视图 借藏品视图(Vector2Int 尺寸)
    {
        if (藏品空闲池.TryGetValue(尺寸, out Stack<藏品视图> 栈) && 栈.Count > 0)
        {
            藏品视图 复用 = 栈.Pop();
            if (复用.物体 != null)
            {
                复用.物体.SetActive(true);
                藏品使用中.Add(复用);
                return 复用;
            }
        }

        if (藏品背包 == null) return null;
        GameObject go = 藏品背包.创建藏品对象(尺寸);
        if (go == null) return null;

        藏品视图 视图 = new 藏品视图
        {
            物体 = go,
            尺寸 = 尺寸,
            背景 = go.GetComponent<Image>(),
            icon节点 = go.transform.Find("icon"),
            name节点 = go.transform.Find("name"),
        };
        视图.icon图 = 视图.icon节点 != null ? 视图.icon节点.GetComponent<Image>() : null;
        视图.name文本 = 视图.name节点 != null ? 视图.name节点.GetComponentInChildren<TextMeshProUGUI>(true) : null;

        藏品使用中.Add(视图);
        return 视图;
    }

    private static int 取最大藏品索引(List<赌坊藏品存档> 列表)
    {
        int 索引 = -1;
        int 最大面积 = 0;
        for (int i = 0; i < 列表.Count; i++)
        {
            int 面积 = 列表[i].宽 * 列表[i].高;
            if (面积 > 最大面积)
            {
                最大面积 = 面积;
                索引 = i;
            }
        }

        return 索引;
    }

    private void 清空藏品()
    {
        if (藏品背包 == null) return;
        // 走背包自带的清理：同步清空 已生成 列表，避免多次开仓后列表累积 null 引用、清理越来越慢
        藏品背包.清除已有物品();
    }

    #endregion

    #region 抽取

    private QualityType 按概率抽取品质()
    {
        赌坊配置 config = 赌坊Config.赌坊配置[PlayerData.S.赌坊存档.当前赌坊Type];
        List<float> 概率 = config.概率;

        float 总 = 0;
        for (int i = 0; i < 8; i++)
        {
            if (i >= 概率.Count) break;
            总 += Mathf.Max(0, 概率[i]);
        }

        if (总 <= 0) return QualityType.黄品;

        float 随机值 = Random.value * 总;
        for (int i = 0; i < 8; i++)
        {
            if (i >= 概率.Count) break;

            float 权重 = Mathf.Max(0, 概率[i]);
            if (随机值 < 权重) return (QualityType)(i + 1);
            随机值 -= 权重;
        }

        return QualityType.黄品;
    }

    private List<藏品Type> 取品质候选(QualityType 品质)
    {
        if (品质候选缓存.TryGetValue(品质, out List<藏品Type> 缓存)) return 缓存;

        缓存 = new List<藏品Type>();
        foreach (KeyValuePair<藏品Type, 藏品配置> kv in 赌坊Config.藏品配置)
        {
            if (kv.Value.QualityType == 品质) 缓存.Add(kv.Key);
        }

        品质候选缓存[品质] = 缓存;
        return 缓存;
    }

    private 藏品Type 取单格藏品(QualityType 品质)
    {
        // 走预计算的 1×1 抽取池，避免 补满空格 每格都 new 列表 + 遍历该品质全部候选
        藏品Type 结果 = 从1x1池抽取(品质);
        if (结果 != 藏品Type.None) return 结果;

        结果 = 从1x1池抽取(QualityType.黄品);
        if (结果 != 藏品Type.None) return 结果;

        // 兜底：配置里任意一件 1×1 藏品
        foreach (KeyValuePair<藏品Type, 藏品配置> kv in 赌坊Config.藏品配置)
        {
            if (取藏品尺寸(kv.Key) == new Vector2Int(1, 1)) return kv.Key;
        }

        return 藏品Type.None;
    }

    /// <summary>从指定品质的 1×1 预计算池中抽一件：宙品及以上按出货权重，其余均匀随机</summary>
    private 藏品Type 从1x1池抽取(QualityType 品质)
    {
        赌坊Config.出货抽取池 池 = 赌坊Config.Get抽取池(品质, 藏品尺寸Type.C1x1);
        if (池.藏品.Count == 0) return 藏品Type.None;

        return 品质 >= QualityType.宙品
            ? 赌坊Config.按出货概率抽藏品(池)
            : 池.藏品[Random.Range(0, 池.藏品.Count)];
    }

    private static Vector2Int 取藏品尺寸(藏品Type type)
    {
        if (藏品尺寸缓存.TryGetValue(type, out Vector2Int 尺寸)) return 尺寸;

        尺寸 = new Vector2Int(1, 1);
        if (赌坊Config.藏品配置.TryGetValue(type, out 藏品配置 config))
        {
            尺寸 = 赌坊Config.Get藏品尺寸(config.藏品尺寸Type);
        }
        藏品尺寸缓存[type] = 尺寸;
        return 尺寸;
    }

    private static int 取行数()
    {
        if (赌坊Config.赌坊配置.TryGetValue(PlayerData.S.赌坊存档.当前赌坊Type, out 赌坊配置 config))
        {
            return Mathf.Max(1, Mathf.RoundToInt(config.行数));
        }

        return 1;
    }

    private static int 取列数()
    {
        // 赌坊界面中的仓库固定 10 列，与底格 GridLayoutGroup 对齐
        return 10;
    }

    private static int 取最大轮数()
    {
        int 最大 = 1;
        foreach (KeyValuePair<int, float> kv in 赌坊Config.轮数价格倍数)
        {
            if (kv.Key > 最大) 最大 = kv.Key;
        }

        return 最大;
    }

    private static float 计算价格()
    {
        赌坊存档 存档 = PlayerData.S.赌坊存档;
        if (!赌坊Config.赌坊配置.TryGetValue(存档.当前赌坊Type, out 赌坊配置 config)) return 0;

        float 倍数 = 1;
        if (!赌坊Config.轮数价格倍数.TryGetValue(存档.轮数, out 倍数))
        {
            倍数 = 1;
        }

        return config.首仓价格 * 倍数;
    }

    /// <summary>当前仓库内所有藏品的灵石价值总和（与买下时返还的灵石一致）</summary>
    private static float 计算仓库藏品总灵石()
    {
        float 总和 = 0f;
        foreach (赌坊藏品存档 藏品 in PlayerData.S.赌坊存档.藏品列表)
        {
            if (赌坊Config.藏品价格Dic.TryGetValue(藏品.藏品Type, out float 价格))
            {
                总和 += 价格;
            }
        }

        return 总和;
    }

    #endregion

    #region 交互

    public void 赌坊Item点击(object[] obj)
    {
        if (!gameObject.activeInHierarchy || obj == null || obj.Length == 0) return;

        赌坊Type type = (赌坊Type)obj[0];
        if (type == PlayerData.S.赌坊存档.当前赌坊Type)
        {
            // 已是当前赌坊：美术稿点击当前坊无跳转；不能重建列表，否则用户翻到第 2 页会被重置回第 1 页
            return;
        }

        待切换赌坊 = type;
        if (确认更换赌坊提示弹窗 != null) 确认更换赌坊提示弹窗.SetActive(true);
    }

    public void 道具使用事件(object[] obj)
    {
        if (!gameObject.activeInHierarchy || obj == null || obj.Length == 0) return;

        使用道具((赌坊道具Type)obj[0]);
    }

    private void 确认更换赌坊()
    {
        if (待切换赌坊 == 赌坊Type.None)
        {
            隐藏确认弹窗();
            return;
        }

        PlayerData.S.赌坊存档.当前赌坊Type = 待切换赌坊;
        待切换赌坊 = 赌坊Type.None;

        生成仓库();
        刷新赌坊列表();
        刷新底格();
        渲染藏品();
        刷新商店();
        刷新道具信息();
        刷新信息();
        刷新按钮();
        隐藏确认弹窗();

        StoreController.S.SaveStoreData();
    }

    private void 隐藏确认弹窗()
    {
        if (确认更换赌坊提示弹窗 != null) 确认更换赌坊提示弹窗.SetActive(false);
        待切换赌坊 = 赌坊Type.None;
    }

    public void 换仓()
    {
        生成仓库();
        刷新底格();
        渲染藏品();
        刷新道具信息();
        刷新信息();
        刷新按钮();

        提示(赌坊Config.Get多语言赌坊消息(赌坊消息Type.已更换仓库));
        StoreController.S.SaveStoreData();
    }

    public void 下一轮()
    {
        赌坊存档 存档 = PlayerData.S.赌坊存档;
        if (存档.已买下) return;

        int 最大轮数 = 取最大轮数();
        if (存档.轮数 >= 最大轮数)
        {
            提示(赌坊Config.Get多语言赌坊消息(赌坊消息Type.已是最后一轮));
            return;
        }

        存档.轮数++;
        存档.本轮已用道具 = 赌坊道具Type.None;

        刷新信息();
        刷新按钮();

        提示(赌坊Config.Get多语言赌坊消息(赌坊消息Type.已进入轮次, 存档.轮数.ToString()));
        StoreController.S.SaveStoreData();
    }

    public void 买下()
    {
        赌坊存档 存档 = PlayerData.S.赌坊存档;
        if (存档.已买下) return;

        float 价格 = 计算价格();
        if (PlayerData.S.PropListDic[PropType.灵石] < 价格)
        {
            提示(赌坊Config.Get多语言赌坊消息(赌坊消息Type.灵石不足));
            return;
        }

        PlayerData.S.PropListDic[PropType.灵石] -= 价格;

        // 仓内藏品入库的同时统计灵石价值总和，买下后加回给玩家
        float 藏品灵石总和 = 计算仓库藏品总灵石();
        foreach (赌坊藏品存档 藏品 in 存档.藏品列表)
        {
            if (!PlayerData.S.藏品仓库Dic.ContainsKey(藏品.藏品Type))
            {
                PlayerData.S.藏品仓库Dic[藏品.藏品Type] = 0;
            }

            PlayerData.S.藏品仓库Dic[藏品.藏品Type]++;
        }

        PlayerData.S.PropListDic[PropType.灵石] += 藏品灵石总和;

        存档.已买下 = true;

        渲染藏品();
        刷新信息();
        刷新按钮();

        StoreController.S.SaveStoreData();
        提示(赌坊Config.Get多语言赌坊消息(赌坊消息Type.买下成功));
    }

    /// <summary>调试：真实逻辑模拟开仓 10000 次（不扣灵石、不写存档、不渲染），显示平均每仓藏品灵石</summary>
    private void 调试开仓10000次()
    {
        if (藏品背包 == null) return;

        const int 次数 = 10000;
        int 行 = 取行数();
        int 列 = 取列数();
        藏品背包.行数 = 行;
        藏品背包.列数 = 列;

        double 总灵石 = 0;
        for (int n = 0; n < 次数; n++)
        {
            藏品背包.开始生成(0);
            List<藏品Type> 本仓 = new List<藏品Type>();

            int 连续失败 = 0;
            while (!藏品背包.已填满 && 连续失败 < 400)
            {
                QualityType 品质 = 按概率抽取品质();
                List<藏品Type> 候选 = 取品质候选(品质);
                bool 已放置 = false;

                if (候选.Count > 0)
                {
                    int 尝试次数 = Mathf.Min(候选.Count, 8);
                    for (int i = 0; i < 尝试次数; i++)
                    {
                        // 与真实生成仓库保持一致：宙品及以上按 同品质同尺寸出货概率 加权抽取
                        藏品Type type = 品质 >= QualityType.宙品
                            ? 赌坊Config.按出货概率抽藏品(候选)
                            : 候选[Random.Range(0, 候选.Count)];
                        Vector2Int 尺寸 = 取藏品尺寸(type);
                        if (藏品背包.尝试放置(尺寸, out _, out _))
                        {
                            本仓.Add(type);
                            已放置 = true;
                            break;
                        }
                    }
                }

                连续失败 = 已放置 ? 0 : 连续失败 + 1;
            }

            for (int y = 0; y < 行 && !藏品背包.已填满; y++)
            {
                for (int x = 0; x < 列; x++)
                {
                    if (藏品背包.已填满) break;
                    藏品Type type = 取单格藏品(按概率抽取品质());
                    if (type == 藏品Type.None) continue;
                    if (!藏品背包.单格放置(x, y)) continue;
                    本仓.Add(type);
                }
            }

            float 本仓灵石 = 0;
            foreach (藏品Type type in 本仓)
            {
                if (赌坊Config.藏品价格Dic.TryGetValue(type, out float 价格)) 本仓灵石 += 价格;
            }

            总灵石 += 本仓灵石;
        }

        float 平均 = (float)(总灵石 / 次数);
        if (开仓1000次平均灵石 != null) 开仓1000次平均灵石.text = PlayerData.S.格式化数字(平均);

        // 模拟重置了占用表并销毁了已渲染藏品，按未改动的存档重新渲染恢复界面
        渲染藏品();
    }

    private void 使用道具(赌坊道具Type type)
    {
        if (type == 赌坊道具Type.None) return;

        赌坊存档 存档 = PlayerData.S.赌坊存档;

        if (存档.已买下)
        {
            提示(赌坊Config.Get多语言赌坊消息(赌坊消息Type.仓库已买下));
            return;
        }

        if (存档.本轮已用道具 != 赌坊道具Type.None)
        {
            提示(赌坊Config.Get多语言赌坊消息(赌坊消息Type.本轮已使用道具));
            return;
        }

        float 价格 = 赌坊Config.Get道具价格(存档.当前赌坊Type, type);
        if (PlayerData.S.PropListDic[PropType.灵石] < 价格)
        {
            提示(赌坊Config.Get多语言赌坊消息(赌坊消息Type.灵石不足));
            return;
        }

        if (赌坊Config.品质道具数量.TryGetValue(type, out int 查看数量))
        {
            if (!揭晓藏品(查看数量))
            {
                提示(赌坊Config.Get多语言赌坊消息(赌坊消息Type.无可查看藏品));
                return;
            }

            渲染藏品();
        }
        else
        {
            switch (type)
            {
                case 赌坊道具Type.看仓库总格子数:
                    记录道具信息(赌坊消息Type.仓库总格子数, PlayerData.S.格式化数字(统计总藏品()));
                    break;
                case 赌坊道具Type.白格子数量:
                    记录道具信息(赌坊消息Type.白格子数量, PlayerData.S.格式化数字(统计品质格子(QualityType.黄品)));
                    break;
                case 赌坊道具Type.绿格子数量:
                    记录道具信息(赌坊消息Type.绿格子数量, PlayerData.S.格式化数字(统计品质格子(QualityType.玄品)));
                    break;
                case 赌坊道具Type.蓝格子数量:
                    记录道具信息(赌坊消息Type.蓝格子数量, PlayerData.S.格式化数字(统计品质格子(QualityType.地品)));
                    break;
                case 赌坊道具Type.藏品平均价值:
                    记录道具信息(赌坊消息Type.藏品平均价值, PlayerData.S.格式化数字(统计平均价值()));
                    break;
                case 赌坊道具Type.看最大藏品轮廓:
                    存档.已显示最大藏品轮廓 = true;
                    渲染藏品();
                    break;
            }
        }

        PlayerData.S.PropListDic[PropType.灵石] -= 价格;
        存档.本轮已用道具 = type;

        刷新信息();
        刷新按钮();

        // 信息类道具已直接弹出信息toast，不再额外提示使用了什么道具
        if (赌坊Config.品质道具数量.ContainsKey(type))
        {
            提示(赌坊Config.Get多语言赌坊消息(赌坊消息Type.使用了道具, 赌坊Config.Get多语言道具名(type)));
        }

        StoreController.S.SaveStoreData();
    }

    /// <summary>随机揭晓指定数量的未揭示藏品，返回是否有可揭晓目标</summary>
    private bool 揭晓藏品(int 数量)
    {
        List<赌坊藏品存档> 列表 = PlayerData.S.赌坊存档.藏品列表;
        List<int> 可揭晓 = new List<int>();
        for (int i = 0; i < 列表.Count; i++)
        {
            if (!列表[i].已揭示) 可揭晓.Add(i);
        }

        if (可揭晓.Count == 0) return false;

        // 洗牌后取前 N 个，保证同一次使用不会重复
        for (int i = 可揭晓.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            int temp = 可揭晓[i];
            可揭晓[i] = 可揭晓[j];
            可揭晓[j] = temp;
        }

        int 揭晓数 = Mathf.Min(数量, 可揭晓.Count);
        for (int i = 0; i < 揭晓数; i++)
        {
            列表[可揭晓[i]].已揭示 = true;
        }

        return true;
    }
    private static int 统计总藏品()
    {
        return PlayerData.S.赌坊存档.藏品列表.Count;
    }

    private static int 统计品质格子(QualityType 品质)
    {
        int 总格数 = 0;
        foreach (赌坊藏品存档 藏品 in PlayerData.S.赌坊存档.藏品列表)
        {
            if (赌坊Config.藏品配置[藏品.藏品Type].QualityType == 品质)
            {
                总格数 += 藏品.宽 * 藏品.高;
            }
        }

        return 总格数;
    }

    private static float 统计平均价值()
    {
        List<赌坊藏品存档> 列表 = PlayerData.S.赌坊存档.藏品列表;
        if (列表.Count == 0) return 0;

        float 总价 = 0;
        foreach (赌坊藏品存档 藏品 in 列表)
        {
            if (赌坊Config.藏品价格Dic.TryGetValue(藏品.藏品Type, out float 价格))
            {
                总价 += 价格;
            }
        }

        return 总价 / 列表.Count;
    }

    /// <summary>道具信息存档前缀：带前缀的条目在显示时按当前语言渲染，旧存档纯文本原样显示</summary>
    private const string 道具信息前缀 = "#";

    /// <summary>记录一条道具信息并弹出同文案的提示</summary>
    private void 记录道具信息(赌坊消息Type type, string 数值)
    {
        添加道具信息($"{道具信息前缀}{(int)type}|{数值}");
        提示(赌坊Config.Get多语言赌坊消息(type, 数值));
    }

    /// <summary>添加一条道具信息到存档并即时渲染</summary>
    private void 添加道具信息(string text)
    {
        PlayerData.S.赌坊存档.道具信息列表.Add(text);
        创建道具信息Item(text);
    }

    /// <summary>解析道具信息存档文本：带前缀的按当前语言渲染，旧存档纯文本原样显示</summary>
    private static string 解析道具信息(string 存档文本)
    {
        if (string.IsNullOrEmpty(存档文本) || !存档文本.StartsWith(道具信息前缀)) return 存档文本;

        string 内容 = 存档文本.Substring(道具信息前缀.Length);
        int 分隔 = 内容.IndexOf('|');
        if (分隔 <= 0) return 存档文本;

        if (!int.TryParse(内容.Substring(0, 分隔), out int id) || !System.Enum.IsDefined(typeof(赌坊消息Type), id))
            return 存档文本;

        return 赌坊Config.Get多语言赌坊消息((赌坊消息Type)id, 内容.Substring(分隔 + 1));
    }

    /// <summary>从存档恢复道具信息列表的显示</summary>
    private void 刷新道具信息()
    {
        if (道具信息Content == null) return;

        清空列表(道具信息Content);
        foreach (string text in PlayerData.S.赌坊存档.道具信息列表)
        {
            创建道具信息Item(text);
        }
    }

    private void 创建道具信息Item(string text)
    {
        if (道具信息Content == null) return;

        if (道具信息Item预制体 == null) 道具信息Item预制体 = Resources.Load<GameObject>("Prefabs/Window/赌坊/道具信息Item");
        GameObject prefab = 道具信息Item预制体;
        if (prefab == null) return;

        道具信息Item item = Instantiate(prefab, 道具信息Content.transform).GetComponent<道具信息Item>();
        if (item == null) return;

        item.SetItem(解析道具信息(text));
    }

    private static void 提示(string text)
    {
        ObserverModuleManager.S.SendEvent("SendUIToast", text);
    }

    #endregion

    private static void 清空列表(GameObject content)
    {
        if (content == null) return;

        for (int i = content.transform.childCount - 1; i >= 0; i--)
        {
            GameObject child = content.transform.GetChild(i).gameObject;
            child.SetActive(false);
            Destroy(child);
        }
    }
}
