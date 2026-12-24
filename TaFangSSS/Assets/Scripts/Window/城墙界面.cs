using System;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 城墙界面 : MonoBehaviour
{
    public GameObject 详情Content;
    public Button 详情Button;
    public Button exitbutton;

    public TextMeshProUGUI 墙名;
    public TextMeshProUGUI 等级;
    public TextMeshProUGUI 生命值;
    public TextMeshProUGUI 防御;
    public TextMeshProUGUI 品质;
    public Image 品质标签;

    public TextMeshProUGUI 灵石余额;
    public TextMeshProUGUI 升级消耗;
    public TextMeshProUGUI 当前等级;
    public TextMeshProUGUI 目标等级;
    public TextMeshProUGUI 升级数量;
    public TextMeshProUGUI 升级按钮字;
    public Button 升级button;

    public 城墙档位按钮[] 档位按钮;
    public 城墙分类按钮[] 分类按钮;

    public GameObject 左装备COntent;
    public GameObject 右装备COntent;
    public GameObject 列表Content;
    public ScrollRect ScrollView;
    public Image 鼠标Image;
    public RectTransform canvasRectTransform;
    public 城墙法宝详情弹窗 城墙法宝详情弹窗;

    static readonly 道宝Quality[] 分类列表 =
    {
        道宝Quality.混沌至宝, 道宝Quality.先天至宝, 道宝Quality.功德至宝
    };

    /// <summary>当前真正被长按拖起来的法宝，松手时按它装备。</summary>
    [NonSerialized] public 城墙法宝item 拖拽中的法宝;

    /// <summary>当前升级档位：1 / 10 / 100 / 1000 / 10000</summary>
    [NonSerialized] public int 档位 = 1;
    /// <summary>当前法宝分类：0 混沌至宝 / 1 先天至宝 / 2 功德至宝</summary>
    [NonSerialized] public int 分类 = 1;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (详情Content.activeSelf)
            {
                详情Content.gameObject.SetActive(false);
            }
            else if (城墙法宝详情弹窗.gameObject.activeSelf)
            {
                城墙法宝详情弹窗.gameObject.SetActive(false);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }
        if (HeroWindowController.S.城墙IsDrag)
        {
            ScrollView.horizontal = false;
            鼠标Image.gameObject.SetActive(true);
            // Overlay 画布下世界坐标就是屏幕坐标，图标中心跟手
            鼠标Image.rectTransform.position = Input.mousePosition;
            鼠标Image.sprite = ResourcesConfig.Get城墙Sprite(HeroWindowController.S.城墙道具Type);

            // 松手统一在界面层处理：只有一个实例，不会和各个法宝 item 的 Update 抢状态
            if (Input.GetMouseButtonUp(0))
            {
                城墙法宝item 拖的 = 拖拽中的法宝;
                城墙道具Type 拖拽的 = 拖的 != null ? 拖的.type : HeroWindowController.S.城墙道具Type;
                拖拽中的法宝 = null;
                HeroWindowController.S.城墙IsDrag = false;
                HeroWindowController.S.城墙道具Type = 城墙道具Type.None;
                鼠标Image.gameObject.SetActive(false);
                ScrollView.horizontal = true;
                if (拖拽的 != 城墙道具Type.None)
                {
                    尝试装备法宝(拖拽的);
                }
            }
        }
        else
        {
            ScrollView.horizontal = true;
            鼠标Image.gameObject.SetActive(false);
        }
    }

    /// <summary>松手位置落在哪个装备槽里就装到哪个槽（按矩形判定，不依赖 GraphicRaycaster）。</summary>
    private void 尝试装备法宝(城墙道具Type type)
    {
        foreach (var 槽 in FindObjectsOfType<城墙装备bg>(true))
        {
            if (槽 == null || !槽.gameObject.activeInHierarchy) continue;
            var 矩形 = (RectTransform)槽.transform;
            // 必须完全落在槽矩形里，避免重叠/边缘时命中到别的槽
            if (RectTransformUtility.RectangleContainsScreenPoint(矩形, Input.mousePosition, null))
            {
                Debug.Log("[城墙拖拽] 命中装备槽 " + 槽.城墙装备item.城墙装备QualityType + " 「" + 槽.transform.parent.name + "」装备 " + type);
                槽.装备(type);
                return;
            }
        }
        Debug.Log("[城墙拖拽] 松手位置没命中装备槽：" + Input.mousePosition + " / " + type);
    }

    public void Show()
    {
        QualityType quality = 城墙Config.Get城墙Quality();
        灵石余额.text = PlayerData.S.格式化数字(PlayerData.S.PropListDic[PropType.灵石]);
        墙名.text = 城墙Config.Get城墙名();
        等级.text = "Lv. " + PlayerData.S.城墙等级;
        生命值.text = PlayerData.S.格式化数字(城墙Config.Get城墙最大生命值());
        防御.text = PlayerData.S.格式化数字(城墙Config.Get城墙防御());
        品质.text = 多语言Config.Get多语言(城墙资源.品质Key(quality));
        品质.colorGradientPreset = ResourcesConfig.Get品质TMP(quality);
        品质标签.sprite = 城墙资源.品质标签(quality);

        刷新城墙升级显示();

        // Destroy 是延迟到帧末的，同帧内再 Show() 会让新旧槽叠在一起、布局错位，
        // 所以先脱离父节点让旧项立刻退出布局和射线判定
        清空子项(左装备COntent);
        清空子项(右装备COntent);

        for (int i = 1; i <= 4; i++)
        {
            var 装备item = Instantiate<GameObject>(Resources.Load<GameObject>("Prefabs/Window/城墙装备item"), 左装备COntent.transform)
                .GetComponent<城墙装备item>();
            装备item.城墙装备QualityType = (QualityType)i;
            装备item.城墙道具Type = PlayerData.S.当前装备城墙道具Dic[(QualityType)i];
            装备item.SetItem();
        }

        for (int i = 5; i <= 8; i++)
        {
            var 装备item = Instantiate<GameObject>(Resources.Load<GameObject>("Prefabs/Window/城墙装备item"), 右装备COntent.transform)
                .GetComponent<城墙装备item>();
            装备item.城墙装备QualityType = (QualityType)i;
            装备item.城墙道具Type = PlayerData.S.当前装备城墙道具Dic[(QualityType)i];
            装备item.SetItem();
        }

        刷新法宝列表();
    }

    /// <summary>立刻让子项退出布局和射线判定再销毁，避免同帧重建时新旧重叠。</summary>
    private void 清空子项(GameObject 父)
    {
        var 旧 = new System.Collections.Generic.List<Transform>();
        foreach (Transform item in 父.transform) 旧.Add(item);
        foreach (var item in 旧)
        {
            item.gameObject.SetActive(false);
            item.SetParent(null, false);
            Destroy(item.gameObject);
        }
    }

    /// <summary>切换升级档位：只改显示与按钮状态，确认后才请求升级。</summary>
    public void 切换档位(int 值)
    {
        档位 = 值;
        刷新城墙升级显示();
    }

    /// <summary>切换法宝分类，保留当前档位。</summary>
    public void 切换分类(int 值)
    {
        分类 = 值;
        刷新法宝列表();
    }

    private void 刷新城墙升级显示()
    {
        // 10000 档 × 单级费用会超出 int 上限，必须用 long 再乘
        long cost = (long)城墙Config.Get城墙升级灵气() * 档位;
        升级消耗.text = PlayerData.S.格式化数字(cost);
        当前等级.text = PlayerData.S.城墙等级.ToString();
        目标等级.text = (PlayerData.S.城墙等级 + 档位).ToString();
        升级数量.text = 档位.ToString();
        升级按钮字.text = 多语言Config.Get多语言(760) + 档位 + 多语言Config.Get多语言(756);

        if (档位按钮 != null)
        {
            foreach (var btn in 档位按钮)
            {
                if (btn != null) btn.设置选中(btn.档位 == 档位);
            }
        }
    }

    private void 刷新法宝列表()
    {
        清空子项(列表Content);

        道宝Quality quality = 分类列表[Mathf.Clamp(分类, 0, 分类列表.Length - 1)];
        foreach (var type in 城墙Config.城墙道具列表Dic[quality])
        {
            var 城墙item = Instantiate<GameObject>(Resources.Load<GameObject>("Prefabs/Window/城墙法宝item"), 列表Content.transform)
                .GetComponent<城墙法宝item>();
            城墙item.type = type;
            城墙item.SetItem();
        }

        if (分类按钮 != null)
        {
            foreach (var btn in 分类按钮)
            {
                if (btn == null) continue;
                btn.设置选中(btn.分类 == 分类);
                btn.名称.text = 道宝Config.多语言道宝QualityNameDic[分类列表[Mathf.Clamp(btn.分类, 0, 分类列表.Length - 1)]];
            }
        }
    }

    private void OnEnable()
    {
        Show();
    }

    public void 刷新城墙界面(object[] obj)
    {
        Show();
    }

    public void 显示城墙法宝详情弹窗(object[] obj)
    {
        城墙道具Type type = (城墙道具Type)obj[0];
        城墙法宝详情弹窗.城墙道具Type = type;
        城墙法宝详情弹窗.gameObject.SetActive(true);
    }

    private void 锁定列表(object[] obj)
    {
        ScrollView.horizontal = false;
    }

    private void 解锁列表(object[] obj)
    {
        ScrollView.horizontal = true;
    }

    private void OnDestroy()
    {
        ObserverModuleManager.S.UnRegisterEvent("显示城墙法宝详情弹窗", 显示城墙法宝详情弹窗);
        ObserverModuleManager.S.UnRegisterEvent("刷新城墙界面", 刷新城墙界面);
        ObserverModuleManager.S.UnRegisterEvent("锁定列表", 锁定列表);
        ObserverModuleManager.S.UnRegisterEvent("解锁列表", 解锁列表);
    }

    private void Start()
    {
        ObserverModuleManager.S.RegisterEvent("显示城墙法宝详情弹窗", 显示城墙法宝详情弹窗);
        ObserverModuleManager.S.RegisterEvent("刷新城墙界面", 刷新城墙界面);
        ObserverModuleManager.S.RegisterEvent("锁定列表", 锁定列表);
        ObserverModuleManager.S.RegisterEvent("解锁列表", 解锁列表);

        // 档位按钮：点哪个切哪个档，只改显示，确认升级才消耗
        if (档位按钮 != null)
        {
            foreach (var btn in 档位按钮)
            {
                if (btn == null) continue;
                int 档位值 = btn.档位;
                btn.GetComponent<Button>().onClick.AddListener(() => 切换档位(档位值));
            }
        }

        // 分类按钮：混沌至宝 / 先天至宝 / 功德至宝
        if (分类按钮 != null)
        {
            foreach (var btn in 分类按钮)
            {
                if (btn == null) continue;
                int 分类值 = btn.分类;
                btn.GetComponent<Button>().onClick.AddListener(() => 切换分类(分类值));
            }
        }

        exitbutton.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });
        详情Button.onClick.AddListener(() =>
        {
            详情Content.SetActive(true);
        });
        升级button.onClick.AddListener(() =>
        {
            long cost = (long)城墙Config.Get城墙升级灵气() * 档位;
            if (PlayerData.S.PropListDic[PropType.灵石] < cost)
            {
                ObserverModuleManager.S.SendEvent("播放音效", 音效Type.错误);
                ObserverModuleManager.S.SendEvent("SendUIToast", "灵气不足");
                return;
            }

            PlayerData.S.PropListDic[PropType.灵石] -= cost;
            PlayerData.S.城墙等级 += 档位;
            Show();
        });
    }
}
