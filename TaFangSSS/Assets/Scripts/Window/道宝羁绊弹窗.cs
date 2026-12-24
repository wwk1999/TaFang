using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 道宝界面的羁绊弹窗：左侧 14 条羁绊列表（全部/已激活/未激活三分筛）+ 滚动，
/// 右侧选中羁绊的详情（图标、名称、介绍、等级/每级效果/当前加成、四名成员）。
/// </summary>
public class 道宝羁绊弹窗 : MonoBehaviour
{
    public enum 筛选项
    {
        全部,
        已激活,
        未激活,
    }

    public Button 关闭按钮;

    public Button 全部按钮;
    public Button 已激活按钮;
    public Button 未激活按钮;
    public GameObject 全部选中底;
    public GameObject 全部常态底;
    public GameObject 已激活选中底;
    public GameObject 已激活常态底;
    public GameObject 未激活选中底;
    public GameObject 未激活常态底;
    public TextMeshProUGUI 全部数量;
    public TextMeshProUGUI 已激活数量;
    public TextMeshProUGUI 未激活数量;
    public TextMeshProUGUI 全部字;
    public TextMeshProUGUI 已激活字;
    public TextMeshProUGUI 未激活字;

    public GameObject 列表Content;
    public GameObject 卡片模板;

    public Image 详情图标;
    public TextMeshProUGUI 详情名称;
    public GameObject 详情已激活组;
    public GameObject 详情未激活组;
    public TextMeshProUGUI 详情介绍;
    public TextMeshProUGUI 详情等级;
    public TextMeshProUGUI 详情属性名;
    public TextMeshProUGUI 详情每级数值;
    public TextMeshProUGUI 详情当前加成;

    public TextMeshProUGUI 已获得数量;
    public GameObject 成员Content;
    public GameObject 成员模板;

    public 筛选项 当前筛选 { get; private set; } = 筛选项.全部;

    羁绊Type 当前选中;
    bool 有选中;
    羁绊Type? 待选中;

    private void Awake()
    {
        关闭按钮.onClick.AddListener(关闭);
        全部按钮.onClick.AddListener(() => 设置筛选(筛选项.全部));
        已激活按钮.onClick.AddListener(() => 设置筛选(筛选项.已激活));
        未激活按钮.onClick.AddListener(() => 设置筛选(筛选项.未激活));
    }

    private void OnEnable()
    {
        if (待选中.HasValue)
        {
            当前选中 = 待选中.Value;
            有选中 = true;
            待选中 = null;
        }

        刷新列表();
    }

    /// <summary>外部打开弹窗并指定默认选中的羁绊。</summary>
    public void 打开(羁绊Type 默认选中)
    {
        待选中 = 默认选中;
        gameObject.SetActive(true);
    }

    public void 关闭()
    {
        gameObject.SetActive(false);
    }

    void 设置筛选(筛选项 筛选)
    {
        if (当前筛选 == 筛选) return;
        当前筛选 = 筛选;
        刷新列表();
    }

    static bool 通过筛选(羁绊Type type, 筛选项 筛选)
    {
        bool 激活 = 道宝Config.羁绊已激活(type, out _);
        return 筛选 switch
        {
            筛选项.已激活 => 激活,
            筛选项.未激活 => !激活,
            _ => true,
        };
    }

    /// <summary>先收集再清空：边遍历边改父节点会漏删。</summary>
    static List<Transform> 收集子节点(Transform 父)
    {
        var 列表 = new List<Transform>(父.childCount);
        foreach (Transform item in 父) 列表.Add(item);
        return 列表;
    }

    void 刷新列表()
    {
        int 总数 = 0, 激活数 = 0;
        foreach (var 羁绊 in 道宝Config.羁绊配置)
        {
            总数++;
            if (道宝Config.羁绊已激活(羁绊.Key, out _)) 激活数++;
        }

        全部数量.text = 总数.ToString();
        已激活数量.text = 激活数.ToString();
        未激活数量.text = (总数 - 激活数).ToString();

        全部选中底.SetActive(当前筛选 == 筛选项.全部);
        全部常态底.SetActive(当前筛选 != 筛选项.全部);
        已激活选中底.SetActive(当前筛选 == 筛选项.已激活);
        已激活常态底.SetActive(当前筛选 != 筛选项.已激活);
        未激活选中底.SetActive(当前筛选 == 筛选项.未激活);
        未激活常态底.SetActive(当前筛选 != 筛选项.未激活);

        // 选中态是浅米色底配深字，常态是墨色底配浅字
        var 亮字 = new Color32(244, 237, 216, 255);
        var 暗字 = new Color32(25, 47, 42, 255);
        全部字.color = 当前筛选 == 筛选项.全部 ? 暗字 : 亮字;
        已激活字.color = 当前筛选 == 筛选项.已激活 ? 暗字 : 亮字;
        未激活字.color = 当前筛选 == 筛选项.未激活 ? 暗字 : 亮字;
        全部数量.color = 全部字.color;
        已激活数量.color = 已激活字.color;
        未激活数量.color = 未激活字.color;

        foreach (var item in 收集子节点(列表Content.transform))
        {
            item.gameObject.SetActive(false);
            Destroy(item.gameObject);
        }

        羁绊Type 第一个 = default;
        bool 有第一个 = false;
        bool 选中仍在列表 = false;

        foreach (var 羁绊 in 道宝Config.羁绊配置)
        {
            if (!通过筛选(羁绊.Key, 当前筛选)) continue;

            if (!有第一个)
            {
                第一个 = 羁绊.Key;
                有第一个 = true;
            }
            if (有选中 && 羁绊.Key == 当前选中) 选中仍在列表 = true;

            var 卡片 = Instantiate(卡片模板, 列表Content.transform).GetComponent<道宝羁绊卡片>();
            卡片.gameObject.SetActive(true);
            卡片.羁绊Type = 羁绊.Key;
            卡片.点击 = 选中羁绊;
            卡片.SetItem(有选中 && 羁绊.Key == 当前选中);
        }

        // 当前选中不在筛选结果里就退回到第一条
        if (!选中仍在列表)
        {
            有选中 = 有第一个;
            当前选中 = 第一个;
            foreach (Transform item in 列表Content.transform)
            {
                var 卡片 = item.GetComponent<道宝羁绊卡片>();
                if (卡片 != null) 卡片.SetItem(卡片.羁绊Type == 当前选中);
            }
        }

        if (有选中) 显示详情(当前选中);
    }

    void 选中羁绊(羁绊Type type)
    {
        当前选中 = type;
        有选中 = true;

        foreach (Transform item in 列表Content.transform)
        {
            var 卡片 = item.GetComponent<道宝羁绊卡片>();
            if (卡片 != null) 卡片.SetItem(卡片.羁绊Type == type);
        }

        显示详情(type);
    }

    void 显示详情(羁绊Type type)
    {
        bool 激活 = 道宝Config.羁绊已激活(type, out int 已解锁数);
        int 成员总数 = 道宝Config.羁绊配置[type].所需道宝列表.Count;
        int 等级 = 道宝Config.Get羁绊Level(type);

        详情图标.sprite = ResourcesConfig.Get羁绊Sprite(type);
        详情图标.color = 详情图标.sprite != null ? Color.white : new Color(1, 1, 1, 0);
        详情名称.text = 道宝Config.Get多语言羁绊名(type);
        详情介绍.text = 道宝Config.Get多语言羁绊介绍(type);

        详情已激活组.SetActive(激活);
        详情未激活组.SetActive(!激活);

        详情等级.text = "Lv." + 等级;
        详情属性名.text = 多语言Config.Get多语言(道宝Config.Get羁绊属性Key(type));
        详情每级数值.text = "+" + 道宝羁绊卡片.百分比(道宝Config.Get羁绊每级数值(type)) + "%";
        详情当前加成.text = "+" + 道宝羁绊卡片.百分比(道宝Config.Get羁绊当前加成(type)) + "%";

        已获得数量.text = 已解锁数 + " / " + 成员总数;

        foreach (var item in 收集子节点(成员Content.transform))
        {
            item.gameObject.SetActive(false);
            Destroy(item.gameObject);
        }

        var 成员列表 = 道宝Config.羁绊配置[type].所需道宝列表;
        for (int i = 0; i < 成员列表.Count; i++)
        {
            var 卡 = Instantiate(成员模板, 成员Content.transform).GetComponent<道宝羁绊成员卡>();
            var rect = (RectTransform)卡.transform;
            rect.anchoredPosition = new Vector2(i * 205f, 0f);
            卡.gameObject.SetActive(true);
            卡.道宝Type = 成员列表[i];
            卡.连接菱形.SetActive(i < 成员列表.Count - 1);
            卡.SetItem(等级);
        }
    }
}
