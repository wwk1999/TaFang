using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class 宝物弹窗 : MonoBehaviour
{
    public Button 分解Button;
    public Button 一键分解Button;

    
    public TextMeshProUGUI 方案一Text;
    public TextMeshProUGUI 方案二Text;
    public TextMeshProUGUI 方案三Text;
    public TextMeshProUGUI 方案四Text;

    public Button 方案一改名Button;
    public Button 方案二改名Button;
    public Button 方案三改名Button;
    public Button 方案四改名Button;

    public 宝物方案改名弹窗 宝物方案改名弹窗;
    
    public Button 方案一Button;
    public Button 方案二Button;
    public Button 方案三Button;
    public Button 方案四Button;

    public Button 详情Button;
    public Button exitbutton;
    public GameObject 当前佩戴obj;
    public GameObject 宝物背包obj;
    public GameObject 全局效果obj;
    public Image bg;
    public Image icon;
    public Image 详情圆托;
    public Image 品级签;
    public TextMeshProUGUI name;
    public TextMeshProUGUI 品质;
    public TextMeshProUGUI 效果;
    public GameObject 宝物信息Obj;
    public TextMeshProUGUI 宝物碎片;
    public Button 佩戴Button;

    public Button 开采页签;
    public Button 招募页签;
    public Button 矿工页签;
    public Button 矿洞页签;
    public Button 背包页签;

    private 宝物Type 当前选择宝物Type;
    private QualityType QualityType1;
    private RectTransform 方案页签底;
    private 按钮状态层[] 方案页签状态;

    private void Awake()
    {
        // 方案页签常态无底，选中底板由美术的 方案页签底 跟随当前方案；悬停与按下走通用交互叠加层
        方案页签底 = (RectTransform)transform.Find("方案页签底");
        方案页签状态 = new[]
        {
            按钮状态层.初始化(方案一Button, null, ResourcesConfig.灵矿场悬停, ResourcesConfig.灵矿场按下),
            按钮状态层.初始化(方案二Button, null, ResourcesConfig.灵矿场悬停, ResourcesConfig.灵矿场按下),
            按钮状态层.初始化(方案三Button, null, ResourcesConfig.灵矿场悬停, ResourcesConfig.灵矿场按下),
            按钮状态层.初始化(方案四Button, null, ResourcesConfig.灵矿场悬停, ResourcesConfig.灵矿场按下),
        };
    }

    // 选中底板对齐当前方案页签：美术底板 105x85 比页签 105x82 上下各多 3px
    private void 刷新方案页签底()
    {
        if (方案页签底 == null) return;

        var 页签 = (RectTransform)方案页签状态[Mathf.Clamp(PlayerData.S.当前宝物方案, 1, 4) - 1].transform;
        方案页签底.anchoredPosition = new Vector2(页签.anchoredPosition.x, 页签.anchoredPosition.y - 3f);
    }

    private void OnEnable()
    {
        Show宝物方案名();
        刷新方案页签底();
        当前选择宝物Type = 宝物Type.None;
        QualityType1= QualityType.None;
        宝物碎片.text = PlayerData.S.格式化数字(PlayerData.S.宝物碎片);
        宝物信息Obj.SetActive(false);
        Show当前佩戴宝物();
        Show宝物背包();
        Show全局效果();
    }

    public void Show宝物方案名()
    {
        方案一Text.text = PlayerData.S.宝物方案一名;
        方案二Text.text = PlayerData.S.宝物方案二名;
        方案三Text.text = PlayerData.S.宝物方案三名;
        方案四Text.text = PlayerData.S.宝物方案四名;
    }

    public void Show当前佩戴宝物()
    {
        foreach (Transform item in 当前佩戴obj.transform)
        {
            Destroy(item.gameObject);
        }

        var 宝物列表 = 获取当前方案宝物();
        if (宝物列表 == null) return;
        for (int i = 1; i <= 10; i++)
        {
            var 宝物 = Instantiate(Resources.Load("Prefabs/Window/灵矿场/当前佩戴宝物Item"), 当前佩戴obj.transform)
                .GetComponent<当前佩戴宝物Item>();
            宝物.index = i;
            宝物.宝物数据 = 宝物列表;
            宝物.SetItem();
        }
    }

    // 宝物只使用黄、地、宇、洪、荒五种品质，枚举值不连续，展示顺序固定
    private static readonly QualityType[] 五种品质 =
    {
        QualityType.黄品, QualityType.地品, QualityType.宇品, QualityType.洪品, QualityType.荒品,
    };

    public void Show宝物背包()
    {
        foreach (Transform item in 宝物背包obj.transform)
        {
            Destroy(item.gameObject);
        }

        // 先收集所有拥有的宝物，再按品质从高到低排序
        var 条目 = new List<(宝物Type 类型, QualityType 品质, int 数量)>();
        int 类型数 = Enum.GetValues(typeof(宝物Type)).Length;
        for (int i = 1; i < 类型数; i++)
        {
            var 宝物类型 = (宝物Type)i;
            foreach (var 品质Type in 五种品质)
            {
                int 数量 = PlayerData.S.Get宝物数量(宝物类型, 品质Type);
                if (数量 <= 0) continue;
                条目.Add((宝物类型, 品质Type, 数量));
            }
        }
        条目.Sort((a, b) =>
        {
            int 品质比较 = ((int)b.品质).CompareTo((int)a.品质);
            if (品质比较 != 0) return 品质比较;
            return ((int)a.类型).CompareTo((int)b.类型);
        });

        foreach (var 张 in 条目)
        {
            var item = Instantiate(Resources.Load("Prefabs/Window/灵矿场/宝物背包item"), 宝物背包obj.transform)
                .GetComponent<宝物背包item>();
            item.宝物Type = 张.类型;
            item.QualityType = 张.品质;
            item.SetItem();
        }
    }

    public void Show全局效果()
    {
        foreach (Transform item in 全局效果obj.transform)
        {
            Destroy(item.gameObject);
        }

        var 宝物列表 = 获取当前方案宝物();
        if (宝物列表 == null) return;
        var 总属性 = 灵矿场Config.Get宝物属性(宝物列表);
        // 同类宝物佩戴多件时效果叠加，词条数量按该类佩戴件数显示
        var 件数表 = new Dictionary<宝物Type, int>();
        foreach (var 已佩戴 in 宝物列表.Values)
        {
            if (已佩戴 == null) continue;
            件数表.TryGetValue(已佩戴.宝物Type, out int 已记);
            件数表[已佩戴.宝物Type] = 已记 + 1;
        }
        int 类型数 = Enum.GetValues(typeof(宝物Type)).Length;
        for (int i = 1; i < 类型数; i++)
        {
            var 宝物类型 = (宝物Type)i;
            // 只展示当前方案中数值不为 0 的全局效果
            if (Mathf.Approximately(灵矿场Config.Get总宝物数值(宝物类型, 总属性), 0f)) continue;

            var item = Instantiate(Resources.Load("Prefabs/Window/灵矿场/全局效果item"), 全局效果obj.transform)
                .GetComponent<全局效果item>();
            item.宝物Type = 宝物类型;
            item.属性 = 总属性;
            件数表.TryGetValue(宝物类型, out int 件数);
            item.件数 = 件数;
            item.SetItem();
        }
    }

    public void 宝物背包item点击(object[] obj)
    {
        宝物Type 宝物Type1 = (宝物Type)obj[0];
        QualityType QualityType1 = (QualityType)obj[1];
        当前选择宝物Type = 宝物Type1;
        this.QualityType1 = QualityType1;
        
        宝物信息Obj.SetActive(true);
        bg.sprite = ResourcesConfig.Get灵植背包格子(QualityType1);
        icon.sprite = ResourcesConfig.Get宝物Sprite(宝物Type1);
        name.text = 灵矿场Config.多语言宝物名[宝物Type1];
        品质.text = 灵矿场Config.Get多语言品质显示名(QualityType1);
        if (详情圆托 != null) 详情圆托.sprite = ResourcesConfig.Get灵矿场宝物详情圆托(QualityType1);
        if (品级签 != null) 品级签.sprite = ResourcesConfig.Get灵矿场宝物详情品级签(QualityType1);
        效果.text = 灵矿场Config.Get多语言宝物效果(宝物Type1, QualityType1);
    }

    public void 升级宝物格子(object[] obj)
    {
        宝物碎片.text = PlayerData.S.格式化数字(PlayerData.S.宝物碎片);
        Show全局效果();
    }

    public void 当前佩戴宝物卸下(object[] obj)
    {
        Show当前佩戴宝物();
        Show宝物背包();
        Show全局效果();
    }

    public void 卸下当前方案的所有宝物()
    {
        var 宝物列表 = 获取当前方案宝物();
        if (宝物列表 == null) return;

        foreach (var key in new List<int>(宝物列表.Keys))
        {
            var 宝物 = 宝物列表[key];
            if (宝物 == null) continue;

            // 卸下当前方案：宝物回到背包，但方案配置保留，切回来还能重新佩戴
            int 数量 = PlayerData.S.Get宝物数量(宝物.宝物Type, 宝物.QualityType);
            PlayerData.S.Set宝物数量(宝物.宝物Type, 宝物.QualityType, 数量 + 1);
        }

        Show当前佩戴宝物();
        Show宝物背包();
        Show全局效果();
    }

    private static Dictionary<int, 宝物> 获取当前方案宝物()
    {
        switch (PlayerData.S.当前宝物方案)
        {
            case 1: return PlayerData.S.方案一宝物;
            case 2: return PlayerData.S.方案二宝物;
            case 3: return PlayerData.S.方案三宝物;
            case 4: return PlayerData.S.方案四宝物;
            default: return null;
        }
    }

    private void 切换宝物方案(int 目标方案)
    {
        if (PlayerData.S.当前宝物方案 == 目标方案) return;

        // 先把旧方案的宝物放回背包，再切换并从背包装备新方案
        卸下当前方案的所有宝物();
        PlayerData.S.当前宝物方案 = 目标方案;
        佩戴当前方案的宝物();
        刷新方案页签底();
    }

    public void 佩戴当前方案的宝物()
    {
        var 宝物列表 = 获取当前方案宝物();
        if (宝物列表 == null) return;

        int 已解锁槽位数 = Math.Min(10, 灵矿场Config.宝物佩戴上限配置[PlayerData.S.矿洞宝物佩戴上限].个数);
        bool 有宝物不足 = false;

        foreach (var key in new List<int>(宝物列表.Keys))
        {
            if (key < 1 || key > 已解锁槽位数) continue;

            var 宝物 = 宝物列表[key];
            if (宝物 == null || 宝物.宝物Type == 宝物Type.None || 宝物.QualityType == QualityType.None) continue;

            int 数量 = PlayerData.S.Get宝物数量(宝物.宝物Type, 宝物.QualityType);
            if (数量 <= 0)
            {
                // 背包没有方案需要的宝物：直接从当前方案里移除该槽位
                宝物列表[key] = null;
                有宝物不足 = true;
                continue;
            }

            // 装备该方案：从共用背包扣除对应宝物
            PlayerData.S.Set宝物数量(宝物.宝物Type, 宝物.QualityType, 数量 - 1);
        }

        if (有宝物不足)
        {
            ObserverModuleManager.S.SendEvent("SendUIToast", "宝物数量不足");
        }

        Show当前佩戴宝物();
        Show宝物背包();
        Show全局效果();
    }

    public void 宝物方案改名(object[] obj)
    {
        Show宝物方案名();
    }
    private void Start()
    {
        ObserverModuleManager.S.RegisterEvent("宝物方案改名",宝物方案改名);
        ObserverModuleManager.S.RegisterEvent("当前佩戴宝物卸下",当前佩戴宝物卸下);
        ObserverModuleManager.S.RegisterEvent("升级宝物格子",升级宝物格子);
        ObserverModuleManager.S.RegisterEvent("宝物背包item点击",宝物背包item点击);
        方案一改名Button.onClick.AddListener(() =>
        {
            宝物方案改名弹窗.index = PlayerData.S.当前宝物方案;
            宝物方案改名弹窗.gameObject.SetActive(true);
        });
        方案二改名Button.onClick.AddListener(() =>
        {
            宝物方案改名弹窗.index = PlayerData.S.当前宝物方案;
            宝物方案改名弹窗.gameObject.SetActive(true);
        });
        方案三改名Button.onClick.AddListener(() =>
        {
            宝物方案改名弹窗.index = PlayerData.S.当前宝物方案;
            宝物方案改名弹窗.gameObject.SetActive(true);
        });
        方案四改名Button.onClick.AddListener(() =>
        {
            宝物方案改名弹窗.index = PlayerData.S.当前宝物方案;
            宝物方案改名弹窗.gameObject.SetActive(true);
        });
        方案一Button.onClick.AddListener(() =>
        {
            if (PlayerData.S.当前宝物方案 == 1) return;
            切换宝物方案(1);
            Show当前佩戴宝物();
            Show全局效果();
            Show宝物背包();
        });
        
        方案二Button.onClick.AddListener(() =>
        {
            if (PlayerData.S.当前宝物方案 == 2) return;
            切换宝物方案(2);
            Show当前佩戴宝物();
            Show全局效果();
            Show宝物背包();
        });
        
        方案三Button.onClick.AddListener(() =>
        {
            if (PlayerData.S.当前宝物方案 == 3) return;
            切换宝物方案(3);
            Show当前佩戴宝物();
            Show全局效果();
            Show宝物背包();
        });
        
        方案四Button.onClick.AddListener(() =>
        {
            if (PlayerData.S.当前宝物方案 == 4) return;
            切换宝物方案(4);
            Show当前佩戴宝物();
            Show全局效果();
            Show宝物背包();
        });
        exitbutton.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });
      
        分解Button.onClick.AddListener(() =>
        {
            if (当前选择宝物Type == 宝物Type.None || QualityType1 == QualityType.None) return;

            int 数量 = PlayerData.S.Get宝物数量(当前选择宝物Type, QualityType1);
            if (数量 <= 0)
            {
                ObserverModuleManager.S.SendEvent("SendUIToast","宝物数量不足");
                return;
            }

            float 获得碎片 = 灵矿场Config.Get宝物碎片(QualityType1);
            PlayerData.S.宝物碎片 += 获得碎片;
            PlayerData.S.Set宝物数量(当前选择宝物Type, QualityType1, 数量 - 1);

            宝物碎片.text = PlayerData.S.格式化数字(PlayerData.S.宝物碎片);
            Show宝物背包();
            ObserverModuleManager.S.SendEvent("宝物分解");
            ObserverModuleManager.S.SendEvent("SendUIToast", $"获得{PlayerData.S.格式化数字(获得碎片)}宝物碎片");
        });
        
        一键分解Button.onClick.AddListener(() =>
        {
            if (当前选择宝物Type == 宝物Type.None || QualityType1 == QualityType.None) return;

            int 数量 = PlayerData.S.Get宝物数量(当前选择宝物Type, QualityType1);
            if (数量 <= 0)
            {
                ObserverModuleManager.S.SendEvent("SendUIToast","宝物数量不足");
                return;
            }

            float 获得碎片 = 灵矿场Config.Get宝物碎片(QualityType1)*数量;
            PlayerData.S.宝物碎片 += 获得碎片;
            PlayerData.S.Set宝物数量(当前选择宝物Type, QualityType1, 0);

            宝物碎片.text = PlayerData.S.格式化数字(PlayerData.S.宝物碎片);
            Show宝物背包();
            ObserverModuleManager.S.SendEvent("宝物分解");
            ObserverModuleManager.S.SendEvent("SendUIToast", $"获得{PlayerData.S.格式化数字(获得碎片)}宝物碎片");
        });
        佩戴Button.onClick.AddListener(() =>
        {
            if (当前选择宝物Type == 宝物Type.None) return;
            if (PlayerData.S.Get宝物数量(当前选择宝物Type, QualityType1) <= 0)
            {
                ObserverModuleManager.S.SendEvent("SendUIToast","宝物数量不足");
                return;
            }
            var 宝物列表 = 获取当前方案宝物();
            if (宝物列表 == null) return;

            int 已解锁槽位数 = Math.Min(10, 灵矿场Config.宝物佩戴上限配置[PlayerData.S.矿洞宝物佩戴上限].个数);
            for (int i = 1; i <= 已解锁槽位数; i++)
            {
                if (宝物列表.TryGetValue(i, out var 已佩戴) && 已佩戴 != null) continue;

                宝物列表[i] = new 宝物() { 宝物Type = 当前选择宝物Type, QualityType = QualityType1 };

                // 当前方案正在使用，装备后从共用背包扣除
                PlayerData.S.Set宝物数量(当前选择宝物Type, QualityType1,
                    PlayerData.S.Get宝物数量(当前选择宝物Type, QualityType1) - 1);

                Show当前佩戴宝物();
                Show宝物背包();
                Show全局效果();
                PlayerData.S.任务完成字典[任务Type.佩戴宝物] = true;
                ObserverModuleManager.S.SendEvent("刷新任务栏");
                return;
            }
            ObserverModuleManager.S.SendEvent("SendUIToast","宝物佩戴已满");
        });

        接顶部导航();
    }

    /// <summary>顶部导航：与矿工管理页一致，切页时先关掉宝物页再打开目标界面。</summary>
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
        绑(背包页签, 主界面 != null ? 主界面.背包界面 : null);
    }

    private void OnDestroy()
    {
        ObserverModuleManager.S.UnRegisterEvent("宝物方案改名",宝物方案改名);
        ObserverModuleManager.S.UnRegisterEvent("当前佩戴宝物卸下",当前佩戴宝物卸下);
        ObserverModuleManager.S.UnRegisterEvent("升级宝物格子",升级宝物格子);
        ObserverModuleManager.S.UnRegisterEvent("宝物背包item点击",宝物背包item点击);
    }
}
