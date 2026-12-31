using System;
using System.Collections.Generic;
using System.Linq;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 矿工背包弹窗 : MonoBehaviour
{
    public Button exitButton;
    public Image icon;
    public TextMeshProUGUI name;
    public TextMeshProUGUI 标签;
    public TextMeshProUGUI 描述;
    public TextMeshProUGUI 品质;
    public TextMeshProUGUI 数量;

    public Button 阶数筛选Button;
    public Button 品质筛选Button;
    public Button 排序Button;

    public Button 灵矿Button;
    public Button 装备Button;
    public Button 宝箱Button;
    public Button 宝物Button;

    public Button 开采页签;
    public Button 招募页签;
    public Button 矿工页签;
    public Button 矿洞页签;
    public Button 宝物页签;

    public GameObject 背包;
    public Button 左箭头;
    public Button 右箭头;
    public TextMeshProUGUI num;

    public Button 分解Button;

    public Button 下拉区域mask;
    public GameObject 阶数下拉区域;
    public GameObject 品质下拉区域;
    public GameObject 排序下拉区域;
    public GameObject 阶数下拉区域Content;
    public GameObject 品质下拉区域Content;
    public Button 排序品质Button;
    public Button 排序阶数Button;
    public GameObject 右panel;

    public TextMeshProUGUI 灵石;
    public Button 灵矿分解Button;
    public Button 装备分解Button;
    public Button 装备洗练Button;
    public GameObject 装备分解弹窗;
    public 矿工装备洗练弹窗 装备洗练弹窗;
    private enum 背包类型
    {
        灵矿,
        装备,
        宝箱,
        宝物,
    }

    private class 背包条目
    {
        public 背包类型 类型;
        public int 阶数;
        public QualityType 品质;
        public 宝箱品质 宝箱品质;
        public int 数量;
        public 矿工装备 装备;
        public 宝物 宝物;
    }

    private static readonly QualityType[] 五种品质 =
    {
        QualityType.黄品, QualityType.地品, QualityType.宇品, QualityType.洪品, QualityType.荒品,
    };

    private const int 每页数量 = 18;
    private const float 下拉条目高度 = 48f;
    private const float 下拉上下留白 = 11f;
    private const int 下拉最多显示条数 = 6;

    private 背包类型 当前类型 = 背包类型.灵矿;
    private 按钮状态层 灵矿页签状态;
    private 按钮状态层 装备页签状态;
    private 按钮状态层 宝箱页签状态;
    private 按钮状态层 宝物页签状态;
    private int 阶数筛选;
    private QualityType 品质筛选 = QualityType.None;
    private int 宝箱品质筛选 = -1; // -1=所有，其余对应宝箱品质枚举值
    private int 排序类型; // 0 默认，1 品质，2 阶数
    private int 当前页 = 1;
    private 背包条目 当前选中;
    private readonly List<背包条目> 条目列表 = new List<背包条目>();
    private readonly List<GameObject> 格子列表 = new List<GameObject>();

    private void Awake()
    {
        // 页签常态不挂底图，只有选中才换成美术对应的页签图；悬停与按下走通用交互叠加层
        灵矿页签状态 = 初始化页签(灵矿Button, ResourcesConfig.灵矿场页签灵矿);
        装备页签状态 = 初始化页签(装备Button, ResourcesConfig.灵矿场页签装备);
        宝箱页签状态 = 初始化页签(宝箱Button, ResourcesConfig.灵矿场页签宝箱);
        宝物页签状态 = 初始化页签(宝物Button, ResourcesConfig.灵矿场页签宝物);
    }

    private static 按钮状态层 初始化页签(Button 按钮, Sprite 选中图)
    {
        if (按钮 == null) return null;

        按钮状态层 状态 = 按钮.GetComponent<按钮状态层>();
        if (状态 == null) 状态 = 按钮.gameObject.AddComponent<按钮状态层>();
        状态.底图 = 按钮.image;
        状态.选中图 = 选中图;
        状态.悬停层 = 创建交互层(按钮.transform, ResourcesConfig.灵矿场悬停);
        状态.按下层 = 创建交互层(按钮.transform, ResourcesConfig.灵矿场按下);
        return 状态;
    }

    private static Image 创建交互层(Transform 父节点, Sprite 图)
    {
        var 层节点 = new GameObject("交互层", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        var 层矩形 = (RectTransform)层节点.transform;
        层矩形.SetParent(父节点, false);
        层矩形.SetAsFirstSibling();
        层矩形.anchorMin = Vector2.zero;
        层矩形.anchorMax = Vector2.one;
        层矩形.offsetMin = Vector2.zero;
        层矩形.offsetMax = Vector2.zero;

        var 层 = 层节点.GetComponent<Image>();
        层.sprite = 图;
        层.type = Image.Type.Sliced;
        层.raycastTarget = false;
        层.enabled = false;
        return 层;
    }

    private void OnEnable()
    {
        灵石.text = PlayerData.S.格式化数字(PlayerData.S.PropListDic[PropType.灵石]);
        当前页 = 1;
        关闭下拉();
        刷新界面();
    }

    public void 刷新矿工背包(object[] obj)
    {
        刷新界面();
    }

    public void 宝物分解(object[] obj)
    {
        刷新界面();
    }
    
    private void Start()
    {
        ObserverModuleManager.S.RegisterEvent("宝物分解",宝物分解);
        灵矿分解Button.onClick.AddListener(() =>
        {
            一键分解所有灵矿();
        });
        装备分解Button.onClick.AddListener(() =>
        {
            装备分解弹窗.gameObject.SetActive(true);
        });
        装备洗练Button.onClick.AddListener(() =>
        {
            if (当前选中.装备 == null)
            {
                ObserverModuleManager.S.SendEvent("SendUIToast","未选中装备");
                return;
            }
            装备洗练弹窗.矿工装备 = 当前选中.装备;
            装备洗练弹窗.gameObject.SetActive(true);
        });
        灵矿Button.onClick.AddListener(() => 切换类型(背包类型.灵矿));
        装备Button.onClick.AddListener(() => 切换类型(背包类型.装备));
        宝箱Button.onClick.AddListener(() => 切换类型(背包类型.宝箱));
        宝物Button.onClick.AddListener(() => 切换类型(背包类型.宝物));

        阶数筛选Button.onClick.AddListener(() => 打开下拉(阶数下拉区域));
        品质筛选Button.onClick.AddListener(() => 打开下拉(品质下拉区域));
        排序Button.onClick.AddListener(() => 打开下拉(排序下拉区域));
        下拉区域mask.onClick.AddListener(关闭下拉);

        排序品质Button.onClick.AddListener(() =>
        {
            排序类型 = 1;
            关闭下拉();
            当前页 = 1;
            刷新界面();
        });
        排序阶数Button.onClick.AddListener(() =>
        {
            排序类型 = 2;
            关闭下拉();
            当前页 = 1;
            刷新界面();
        });

        左箭头.onClick.AddListener(() =>
        {
            当前页--;
            刷新背包();
        });
        右箭头.onClick.AddListener(() =>
        {
            当前页++;
            刷新背包();
        });

        分解Button.onClick.AddListener(分解当前选中);
        exitButton.onClick.AddListener(() => gameObject.SetActive(false));
        ObserverModuleManager.S.RegisterEvent("刷新矿工背包",刷新矿工背包);
        ObserverModuleManager.S.RegisterEvent("矿工背包品质筛选", 矿工背包品质筛选);
        ObserverModuleManager.S.RegisterEvent("矿工背包宝箱品质筛选", 矿工背包宝箱品质筛选);
        ObserverModuleManager.S.RegisterEvent("矿工背包阶数筛选", 矿工背包阶数筛选);
        ObserverModuleManager.S.RegisterEvent("灵矿Grid点击", 灵矿Grid点击);
        ObserverModuleManager.S.RegisterEvent("矿工装备Grid点击", 矿工装备Grid点击);
        ObserverModuleManager.S.RegisterEvent("宝箱Grid点击", 宝箱Grid点击);
        ObserverModuleManager.S.RegisterEvent("宝物Grid点击", 宝物Grid点击);

        Init筛选();
        刷新界面();
        接顶部导航();
    }

    /// <summary>顶部导航：与其它页面一致，切页时先关掉背包页再打开目标界面。</summary>
    private void 接顶部导航()
    {
        灵矿场界面 主界面 = GetComponentInParent<灵矿场界面>();

        void 绑(Button 页签, GameObject 目标界面)
        {
            if (页签 == null) return;
            页签.onClick.AddListener(() =>
            {
                gameObject.SetActive(false);
                if (目标界面 != null) 目标界面.SetActive(true);
            });
        }

        绑(开采页签, null);
        绑(招募页签, 主界面 != null ? 主界面.招募界面 : null);
        绑(矿工页签, 主界面 != null ? 主界面.矿工界面 : null);
        绑(矿洞页签, 主界面 != null ? 主界面.矿洞界面 : null);
        绑(宝物页签, 主界面 != null ? 主界面.宝物界面 : null);
    }

    private void OnDestroy()
    {
        ObserverModuleManager.S.UnRegisterEvent("宝物分解",宝物分解);
        ObserverModuleManager.S.UnRegisterEvent("刷新矿工背包",刷新矿工背包);
        ObserverModuleManager.S.UnRegisterEvent("矿工背包品质筛选", 矿工背包品质筛选);
        ObserverModuleManager.S.UnRegisterEvent("矿工背包宝箱品质筛选", 矿工背包宝箱品质筛选);
        ObserverModuleManager.S.UnRegisterEvent("矿工背包阶数筛选", 矿工背包阶数筛选);
        ObserverModuleManager.S.UnRegisterEvent("灵矿Grid点击", 灵矿Grid点击);
        ObserverModuleManager.S.UnRegisterEvent("矿工装备Grid点击", 矿工装备Grid点击);
        ObserverModuleManager.S.UnRegisterEvent("宝箱Grid点击", 宝箱Grid点击);
        ObserverModuleManager.S.UnRegisterEvent("宝物Grid点击", 宝物Grid点击);
    }

    private void Init筛选()
    {
        foreach (Transform item in 阶数下拉区域Content.transform)
        {
            item.gameObject.SetActive(false);
            Destroy(item.gameObject);
        }

        foreach (Transform item in 品质下拉区域Content.transform)
        {
            item.gameObject.SetActive(false);
            Destroy(item.gameObject);
        }

        // 阶数筛选：灵矿/装备为 所有+1~10阶，宝箱/宝物只有所有
        int 最大阶数 = (当前类型 == 背包类型.灵矿 || 当前类型 == 背包类型.装备) ? 10 : 0;
        for (int i = 0; i <= 最大阶数; i++)
        {
            GameObject prefab = Resources.Load<GameObject>("Prefabs/Window/灵矿场/阶数Item");
            var item = Instantiate(prefab, 阶数下拉区域Content.transform).GetComponent<阶数Item>();
            item.阶数 = i;
            item.SetItem();
        }

        GameObject 品质prefab = Resources.Load<GameObject>("Prefabs/Window/灵矿场/品质Item");
        if (当前类型 == 背包类型.宝箱)
        {
            // 宝箱品质筛选：所有/普通/卓越/至尊
            创建品质Item(品质prefab, -1, "所有");
            创建品质Item(品质prefab, (int)宝箱品质.普通, "普通");
            创建品质Item(品质prefab, (int)宝箱品质.卓越, "卓越");
            创建品质Item(品质prefab, (int)宝箱品质.至尊, "至尊");
        }
        else
        {
            // 灵矿/装备/宝物品质筛选：所有/普通/稀有/罕见/神话/永恒
            创建品质Item(品质prefab, QualityType.None, "所有");
            foreach (var 品质Type in 五种品质)
            {
                创建品质Item(品质prefab, 品质Type, Get多语言品质显示名(品质Type));
            }
        }

        适配下拉高度(阶数下拉区域);
        适配下拉高度(品质下拉区域);
        适配下拉高度(排序下拉区域);
    }

    /// <summary>下拉框随实际条目数伸缩，超过上限时定高并由 Scroll View 滚动。</summary>
    private void 适配下拉高度(GameObject 下拉区域)
    {
        if (下拉区域 == null) return;

        Transform content = 下拉区域.transform.Find("Scroll View/Content");
        int 条目数 = 0;
        if (content != null)
        {
            // 重建时旧条目先失活再 Destroy，按激活态统计才是本次的有效条目数
            foreach (Transform 条目 in content)
            {
                if (条目.gameObject.activeSelf) 条目数++;
            }
        }

        int 显示条数 = Mathf.Clamp(条目数, 1, 下拉最多显示条数);
        var 面板 = (RectTransform)下拉区域.transform;
        面板.sizeDelta = new Vector2(面板.sizeDelta.x, 下拉上下留白 * 2f + 显示条数 * 下拉条目高度);

        if (content == null) return;
        LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)content);
        var 滚动 = 下拉区域.GetComponentInChildren<ScrollRect>(true);
        if (滚动 != null) 滚动.verticalNormalizedPosition = 1f;
    }

    private void 创建品质Item(GameObject prefab, QualityType 品质Type, string 显示名)
    {
        var item = Instantiate(prefab, 品质下拉区域Content.transform).GetComponent<品质Item>();
        item.QualityType = 品质Type;
        item.显示名 = 显示名;
        item.SetItem();
    }

    private void 创建品质Item(GameObject prefab, int 宝箱品质值, string 显示名)
    {
        var item = Instantiate(prefab, 品质下拉区域Content.transform).GetComponent<品质Item>();
        item.是宝箱 = true;
        item.宝箱品质值 = 宝箱品质值;
        item.显示名 = 显示名;
        item.SetItem();
    }
    private static string Get多语言品质显示名(QualityType 品质Type)
    {
        return 灵矿场Config.Get多语言品质显示名(品质Type);
    }

    private void 打开下拉(GameObject 下拉区域)
    {
        下拉区域mask.gameObject.SetActive(true);
        阶数下拉区域.SetActive(false);
        品质下拉区域.SetActive(false);
        排序下拉区域.SetActive(false);
        下拉区域.SetActive(true);
        适配下拉高度(下拉区域);
    }

    private void 关闭下拉()
    {
        阶数下拉区域.SetActive(false);
        品质下拉区域.SetActive(false);
        排序下拉区域.SetActive(false);
        下拉区域mask.gameObject.SetActive(false);
    }

    private void 切换类型(背包类型 类型)
    {
        if (当前类型 == 类型) return;

        当前类型 = 类型;
        阶数筛选 = 0;
        品质筛选 = QualityType.None;
        宝箱品质筛选 = -1;
        排序类型 = 0;
        当前页 = 1;
        当前选中 = null;
        Init筛选();
        刷新界面();
    }

    private void 刷新界面()
    {
        灵石.text = PlayerData.S.格式化数字(PlayerData.S.PropListDic[PropType.灵石]);
        刷新类型按钮();
        刷新筛选文字();
        收集条目();
        排序条目();
        刷新背包();
    }

    private void 刷新类型按钮()
    {
        灵矿分解Button.gameObject.SetActive(当前类型 == 背包类型.灵矿);
        装备分解Button.gameObject.SetActive(当前类型 == 背包类型.装备);
        装备洗练Button.gameObject.SetActive(当前类型 == 背包类型.装备);
        // 三个分解按钮共用同一个槽位，宝物分解必须一起受控，否则宝箱/灵矿页会露出宝物分解按钮
        灵矿页签状态.已选中 = 当前类型 == 背包类型.灵矿;
        装备页签状态.已选中 = 当前类型 == 背包类型.装备;
        宝箱页签状态.已选中 = 当前类型 == 背包类型.宝箱;
        宝物页签状态.已选中 = 当前类型 == 背包类型.宝物;
    }

    private void 刷新筛选文字()
    {
        阶数筛选Button.GetComponentInChildren<TextMeshProUGUI>().text = 阶数筛选 == 0
            ? 多语言Config.Get多语言(426)
            : 多语言Config.Get多语言阶数(阶数筛选);
        品质筛选Button.GetComponentInChildren<TextMeshProUGUI>().text = 当前类型 == 背包类型.宝箱
            ? (宝箱品质筛选 < 0 ? 多语言Config.Get多语言(426): ((宝箱品质)宝箱品质筛选).ToString())
            : (品质筛选 == QualityType.None ?多语言Config.Get多语言(426) : Get多语言品质显示名(品质筛选));
        排序Button.GetComponentInChildren<TextMeshProUGUI>().text =
            排序类型 == 0 ? 多语言Config.Get多语言(426) : 排序类型 == 1 ? 多语言Config.Get多语言(90) : 多语言Config.Get多语言(91);
    }

    private void 收集条目()
    {
        条目列表.Clear();
        switch (当前类型)
        {
            case 背包类型.灵矿:
                收集灵矿();
                break;
            case 背包类型.装备:
                收集装备();
                break;
            case 背包类型.宝箱:
                收集宝箱();
                break;
            case 背包类型.宝物:
                收集宝物();
                break;
        }
    }

    private void 收集灵矿()
    {
        for (int 阶 = 1; 阶 <= 10; 阶++)
        {
            if (阶数筛选 > 0 && 阶 != 阶数筛选) continue;

            foreach (var 品质Type in 五种品质)
            {
                if (品质筛选 != QualityType.None && 品质Type != 品质筛选) continue;

                int 数量 = PlayerData.S.Get灵矿数量(阶, 品质Type);
                if (数量 <= 0) continue;

                条目列表.Add(new 背包条目
                {
                    类型 = 背包类型.灵矿,
                    阶数 = 阶,
                    品质 = 品质Type,
                    数量 = 数量,
                });
            }
        }
    }

    private void 收集装备()
    {
        foreach (var 装备 in PlayerData.S.矿工装备列表)
        {
            if (装备 == null || 装备.矿工装备Type == 矿工装备Type.None) continue;
            if (阶数筛选 > 0 && 装备.阶数 != 阶数筛选) continue;
            if (品质筛选 != QualityType.None && 装备.QualityType != 品质筛选) continue;

            条目列表.Add(new 背包条目
            {
                类型 = 背包类型.装备,
                阶数 = 装备.阶数,
                品质 = 装备.QualityType,
                数量 = 1,
                装备 = 装备,
            });
        }
    }

    private void 收集宝箱()
    {
        foreach (宝箱品质 品质Type in Enum.GetValues(typeof(宝箱品质)))
        {
            if (宝箱品质筛选 >= 0 && (int)品质Type != 宝箱品质筛选) continue;

            int 数量 = PlayerData.S.Get宝箱数量(品质Type);
            if (数量 <= 0) continue;

            条目列表.Add(new 背包条目
            {
                类型 = 背包类型.宝箱,
                品质 = 宝箱对应品质(品质Type),
                宝箱品质 = 品质Type,
                数量 = 数量,
            });
        }
    }

    private void 收集宝物()
    {
        int 宝物类型数量 = Enum.GetValues(typeof(宝物Type)).Length;
        for (int i = 1; i < 宝物类型数量; i++)
        {
            var 宝物Type = (宝物Type)i;
            foreach (var 品质Type in 五种品质)
            {
                if (品质筛选 != QualityType.None && 品质Type != 品质筛选) continue;

                int 数量 = PlayerData.S.Get宝物数量(宝物Type, 品质Type);
                if (数量 <= 0) continue;

                条目列表.Add(new 背包条目
                {
                    类型 = 背包类型.宝物,
                    品质 = 品质Type,
                    数量 = 数量,
                    宝物 = new 宝物 { 宝物Type = 宝物Type, QualityType = 品质Type },
                });
            }
        }
    }

    private void 排序条目()
    {
        条目列表.Sort((a, b) =>
        {
            if (排序类型 == 2)
            {
                int 阶数比较 = b.阶数.CompareTo(a.阶数);
                if (阶数比较 != 0) return 阶数比较;
                return b.品质.CompareTo(a.品质);
            }

            // 默认/品质排序：品质降序，品质相同则阶数高的在前
            int 品质比较 = b.品质.CompareTo(a.品质);
            if (品质比较 != 0) return 品质比较;
            return b.阶数.CompareTo(a.阶数);
        });
    }

    private void 刷新背包()
    {
        foreach (var 格子 in 格子列表)
        {
            if (格子 != null) Destroy(格子);
        }
        格子列表.Clear();

        int 总页数 = Mathf.Max(1, Mathf.CeilToInt(条目列表.Count / (float)每页数量));
        当前页 = Mathf.Clamp(当前页, 1, 总页数);
        num.text = 当前页 + "/" + 总页数;

        if (当前选中 != null && !条目列表.Contains(当前选中)) 当前选中 = null;
        if (当前选中 == null && 条目列表.Count > 0) 当前选中 = 条目列表[0];

        int 开始索引 = (当前页 - 1) * 每页数量;
        int 本页数量 = Mathf.Min(每页数量, 条目列表.Count - 开始索引);
        for (int i = 0; i < 本页数量; i++)
        {
            var 格子 = 创建格子(条目列表[开始索引 + i]);
            if (格子 != null) 格子列表.Add(格子);
        }

        刷新信息();
    }

    private GameObject 创建格子(背包条目 条目)
    {
        GameObject prefab = Resources.Load<GameObject>("Prefabs/Window/灵矿场/" + GetPrefab名(条目.类型));
        if (prefab == null) return null;

        GameObject 格子 = Instantiate(prefab, 背包.transform);
        bool 选中中 = 条目 == 当前选中;

        switch (条目.类型)
        {
            case 背包类型.灵矿:
                var 灵矿Grid = 格子.GetComponent<灵矿Grid>();
                灵矿Grid.阶数值 = 条目.阶数;
                灵矿Grid.品质 = 条目.品质;
                灵矿Grid.SetItem();
                灵矿Grid.选中.SetActive(选中中);
                break;
            case 背包类型.装备:
                var 装备Grid = 格子.GetComponent<矿工装备Grid>();
                装备Grid.矿工装备 = 条目.装备;
                装备Grid.SetItem();
                装备Grid.选中.SetActive(选中中);
                break;
            case 背包类型.宝箱:
                var 宝箱Grid = 格子.GetComponent<宝箱Grid>();
                宝箱Grid.品质 = 条目.宝箱品质;
                宝箱Grid.数量 = 条目.数量;
                宝箱Grid.SetItem();
                宝箱Grid.选中.SetActive(选中中);
                break;
            case 背包类型.宝物:
                var 宝物Grid = 格子.GetComponent<宝物Grid>();
                宝物Grid.宝物 = 条目.宝物;
                宝物Grid.SetItem();
                宝物Grid.选中.SetActive(选中中);
                break;
        }

        return 格子;
    }

    private void 刷新信息()
    {
        if (当前选中 == null)
        {
            右panel.SetActive(false);
            return;
        }
        右panel.SetActive(true);
        数量.text = PlayerData.S.格式化数字(当前选中.数量);
        switch (当前选中.类型)
        {
            case 背包类型.灵矿:
                icon.sprite = ResourcesConfig.Get灵矿Sprite(当前选中.阶数, 当前选中.品质);
                name.text = 灵矿场Config.Get多语言灵矿名称(当前选中.阶数);
                标签.text =多语言Config.Get多语言(427) + 多语言Config.Get多语言阶数(当前选中.阶数);
                描述.text = 灵矿场Config.Get多语言灵矿介绍(当前选中.阶数);
                品质.text = PropConfig.多语言QualityNameDic[当前选中.品质];
                break;
            case 背包类型.装备:
                icon.sprite = ResourcesConfig.Get矿工装备Sprite(当前选中.装备.矿工装备Type, 当前选中.装备.阶数);
                name.text = 灵矿场Config.Get多语言装备名称(当前选中.装备.矿工装备Type, 当前选中.装备.阶数);
                标签.text = 多语言Config.Get多语言(428) + 多语言Config.Get多语言阶数(当前选中.阶数);
                描述.text = 灵矿场Config.Get多语言装备介绍(当前选中.装备.矿工装备Type, 当前选中.装备.阶数);
                品质.text = PropConfig.多语言QualityNameDic[当前选中.装备.QualityType];
                break;
            case 背包类型.宝箱:
                icon.sprite = ResourcesConfig.Get宝箱Sprite(当前选中.宝箱品质);
                name.text = 灵矿场Config.Get多语言宝箱品质(当前选中.宝箱品质) + 多语言Config.Get多语言(157);
                标签.text = 多语言Config.Get多语言(157);
                描述.text = 灵矿场Config.多语言宝箱介绍[当前选中.宝箱品质];
                品质.text = 灵矿场Config.Get多语言宝箱品质(当前选中.宝箱品质);
                break;
            case 背包类型.宝物:
                icon.sprite = ResourcesConfig.Get宝物Sprite(当前选中.宝物.宝物Type);
                name.text = 灵矿场Config.多语言宝物名[当前选中.宝物.宝物Type];
                标签.text = 多语言Config.Get多语言(355);
                描述.text = 灵矿场Config.多语言宝物描述[当前选中.宝物.宝物Type];
                品质.text = PropConfig.多语言QualityNameDic[当前选中.宝物.QualityType];
                break;
        }
    }

    private void 分解当前选中()
    {
        if (当前选中 == null)
        {
            ObserverModuleManager.S.SendEvent("SendUIToast", "请选择要分解的物品");
            return;
        }

        ObserverModuleManager.S.SendEvent("矿工背包分解", 当前选中.类型.ToString(), 当前选中.装备, 当前选中.宝物);
    }

    private void 一键分解所有灵矿()
    {
        // 用 double 累加，避免大量分解时 int 溢出导致灵石变负
        double 总灵石 = 0;
        long 总灵矿数 = 0;
        // ToList 拍平字典快照，避免遍历期间回写触发 Collection modified
        foreach (var kv in PlayerData.S.灵矿Dic.ToList())
        {
            if (kv.Value <= 0) continue;

            // 键格式："1_黄品" / "5_红品"（红品=洪品的历史兼容）
            string[] parts = kv.Key.Split('_');
            int 阶数 = int.Parse(parts[0]);
            string 品质名 = parts[1];
            QualityType 品质 = 品质名 == "红品" ? QualityType.洪品
                : (QualityType)Enum.Parse(typeof(QualityType), 品质名);

            总灵石 += (double)灵矿场Config.Get灵矿价格(阶数, 品质) * kv.Value;
            总灵矿数 += kv.Value;
            PlayerData.S.灵矿Dic[kv.Key] = 0;
        }

        if (总灵矿数 == 0)
        {
            ObserverModuleManager.S.SendEvent("SendUIToast", "没有可分解的灵矿");
            return;
        }

        PlayerData.S.PropListDic[PropType.灵石] += (float)总灵石;
        ObserverModuleManager.S.SendEvent("刷新矿工背包");
        ObserverModuleManager.S.SendEvent("SendUIToast",
            $"分解灵矿 x{PlayerData.S.格式化数字(总灵矿数)}，获得灵石 {PlayerData.S.格式化数字(总灵石)}");
    }

    private void 矿工背包品质筛选(object[] obj)
    {
        if (!gameObject.activeInHierarchy) return;

        品质筛选 = (QualityType)obj[0];
        当前页 = 1;
        关闭下拉();
        刷新界面();
    }

    private void 矿工背包宝箱品质筛选(object[] obj)
    {
        if (!gameObject.activeInHierarchy) return;

        宝箱品质筛选 = (int)obj[0];
        当前页 = 1;
        关闭下拉();
        刷新界面();
    }

    private void 矿工背包阶数筛选(object[] obj)
    {
        if (!gameObject.activeInHierarchy) return;

        阶数筛选 = (int)obj[0];
        当前页 = 1;
        关闭下拉();
        刷新界面();
    }

    private void 灵矿Grid点击(object[] obj)
    {
        if (!gameObject.activeInHierarchy) return;

        var grid = obj[0] as 灵矿Grid;
        if (grid == null) return;

        当前选中 = 条目列表.Find(item => item.类型 == 背包类型.灵矿 && item.阶数 == grid.阶数值 && item.品质 == grid.品质);
        刷新信息();
    }

    private void 矿工装备Grid点击(object[] obj)
    {
        if (!gameObject.activeInHierarchy) return;

        var grid = obj[0] as 矿工装备Grid;
        if (grid == null) return;

        当前选中 = 条目列表.Find(item => item.类型 == 背包类型.装备 && item.装备 == grid.矿工装备);
        刷新信息();
    }

    private void 宝箱Grid点击(object[] obj)
    {
        if (!gameObject.activeInHierarchy) return;

        var grid = obj[0] as 宝箱Grid;
        if (grid == null) return;

        当前选中 = 条目列表.Find(item => item.类型 == 背包类型.宝箱 && item.宝箱品质 == grid.品质);
        刷新信息();
    }

    private void 宝物Grid点击(object[] obj)
    {
        if (!gameObject.activeInHierarchy) return;

        var grid = obj[0] as 宝物Grid;
        if (grid == null) return;

        当前选中 = 条目列表.Find(item => item.类型 == 背包类型.宝物 &&
                                          item.宝物.宝物Type == grid.宝物.宝物Type &&
                                          item.宝物.QualityType == grid.宝物.QualityType);
        刷新信息();
    }

    private static string GetPrefab名(背包类型 类型)
    {
        switch (类型)
        {
            case 背包类型.灵矿:
                return "灵矿Grid";
            case 背包类型.装备:
                return "矿工装备Grid";
            case 背包类型.宝箱:
                return "宝箱Grid";
            default:
                return "宝物Grid";
        }
    }

    private static QualityType 宝箱对应品质(宝箱品质 品质Type)
    {
        switch (品质Type)
        {
            case 宝箱品质.卓越:
                return QualityType.洪品;
            case 宝箱品质.至尊:
                return QualityType.荒品;
            default:
                return QualityType.地品;
        }
    }
}
