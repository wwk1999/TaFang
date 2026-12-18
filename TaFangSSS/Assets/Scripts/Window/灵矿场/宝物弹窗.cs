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
    public Button 方案一Button;
    public Button 方案二Button;
    public Button 方案三Button;
    public Button 方案四Button;

    public Button 详情Button;
    public Button exitbutton;
    public Button maskButton;
    public GameObject 当前佩戴obj;
    public GameObject 宝物背包obj;
    public GameObject 全局效果obj;
    public Image bg;
    public Image icon;
    public TextMeshProUGUI name;
    public TextMeshProUGUI 品质;
    public TextMeshProUGUI 效果;
    public GameObject 宝物信息Obj;
    public TextMeshProUGUI 宝物碎片;
    public Button 佩戴Button;

    private 宝物Type 当前选择宝物Type;
    private QualityType QualityType1;
    private void OnEnable()
    {
        当前选择宝物Type = 宝物Type.None;
        QualityType1= QualityType.None;
        宝物碎片.text = PlayerData.S.格式化数字(PlayerData.S.宝物碎片);
        宝物信息Obj.SetActive(false);
        卸下当前方案的所有宝物();
        佩戴当前方案的宝物();
        Show当前佩戴宝物();
        Show宝物背包();
        Show全局效果();
    }

    public void Show当前佩戴宝物()
    {
        foreach (Transform item in 当前佩戴obj.transform)
        {
            Destroy(item.gameObject);
        }

        var 宝物列表 = 获取当前方案宝物() ?? PlayerData.S.当前宝物;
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

        var 宝物列表 = 获取当前方案宝物() ?? PlayerData.S.当前宝物;
        var 总属性 = 灵矿场Config.Get宝物属性(宝物列表);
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

        // foreach 直接遍历 Dictionary 时拿到的是 KeyValuePair，Value 只读，
        // 不能写 item.Value = null；这里先复制 key，再通过索引器改值。
        foreach (var key in new List<int>(宝物列表.Keys))
        {
            var 宝物 = 宝物列表[key];
            if (宝物 == null) continue;

            int 数量 = PlayerData.S.Get宝物数量(宝物.宝物Type, 宝物.QualityType);
            PlayerData.S.Set宝物数量(宝物.宝物Type, 宝物.QualityType, 数量 + 1);
            宝物列表[key] = null;

            // 当前佩戴的就是这件宝物时同步清空，避免背包和佩戴栏同时存在
            if (PlayerData.S.当前宝物.TryGetValue(key, out var 当前宝物) &&
                当前宝物 != null &&
                当前宝物.宝物Type == 宝物.宝物Type &&
                当前宝物.QualityType == 宝物.QualityType)
            {
                PlayerData.S.当前宝物[key] = null;
            }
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

            PlayerData.S.当前宝物.TryGetValue(key, out var 当前宝物);
            // 该槽位已经是同一件宝物，不重复扣背包
            if (当前宝物 != null && 当前宝物.宝物Type == 宝物.宝物Type && 当前宝物.QualityType == 宝物.QualityType)
            {
                continue;
            }

            int 数量 = PlayerData.S.Get宝物数量(宝物.宝物Type, 宝物.QualityType);
            if (数量 <= 0)
            {
                有宝物不足 = true;
                continue;
            }

            // 槽位原有宝物先放回背包，避免被直接覆盖丢失
            if (当前宝物 != null)
            {
                int 原数量 = PlayerData.S.Get宝物数量(当前宝物.宝物Type, 当前宝物.QualityType);
                PlayerData.S.Set宝物数量(当前宝物.宝物Type, 当前宝物.QualityType, 原数量 + 1);
            }

            PlayerData.S.Set宝物数量(宝物.宝物Type, 宝物.QualityType, 数量 - 1);
            PlayerData.S.当前宝物[key] = new 宝物()
            {
                宝物Type = 宝物.宝物Type,
                QualityType = 宝物.QualityType,
            };
        }

        if (有宝物不足)
        {
            ObserverModuleManager.S.SendEvent("SendUIToast", "宝物数量不足");
        }
        
    }
    private void Start()
    {
        ObserverModuleManager.S.RegisterEvent("当前佩戴宝物卸下",当前佩戴宝物卸下);
        ObserverModuleManager.S.RegisterEvent("升级宝物格子",升级宝物格子);
        ObserverModuleManager.S.RegisterEvent("宝物背包item点击",宝物背包item点击);
        方案一Button.onClick.AddListener(() =>
        {
            if (PlayerData.S.当前宝物方案 == 1) return;
            卸下当前方案的所有宝物();
            PlayerData.S.当前宝物方案 = 1;
            佩戴当前方案的宝物();
            Show当前佩戴宝物();
            Show全局效果();
            Show宝物背包();
        });
        
        方案二Button.onClick.AddListener(() =>
        {
            if (PlayerData.S.当前宝物方案 == 2) return;
            卸下当前方案的所有宝物();
            PlayerData.S.当前宝物方案 = 2;
            佩戴当前方案的宝物();
            Show当前佩戴宝物();
            Show全局效果();
            Show宝物背包();
        });
        
        方案三Button.onClick.AddListener(() =>
        {
            if (PlayerData.S.当前宝物方案 == 3) return;
            卸下当前方案的所有宝物();
            PlayerData.S.当前宝物方案 = 3;
            佩戴当前方案的宝物();
            Show当前佩戴宝物();
            Show全局效果();
            Show宝物背包();
        });
        
        方案四Button.onClick.AddListener(() =>
        {
            if (PlayerData.S.当前宝物方案 == 4) return;
            卸下当前方案的所有宝物();
            PlayerData.S.当前宝物方案 = 4;
            佩戴当前方案的宝物();
            Show当前佩戴宝物();
            Show全局效果();
            Show宝物背包();
        });
        exitbutton.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });
        maskButton.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });
        佩戴Button.onClick.AddListener(() =>
        {
            if (当前选择宝物Type == 宝物Type.None) return;
            if (PlayerData.S.Get宝物数量(当前选择宝物Type, QualityType1) <= 0)
            {
                ObserverModuleManager.S.SendEvent("SendUIToast","宝物数量不足");
                return;
            }
            int 已解锁槽位数 = 灵矿场Config.宝物佩戴上限配置[PlayerData.S.矿洞宝物佩戴上限].个数;
            foreach (var item in PlayerData.S.当前宝物)
            {
                if (item.Key <= 已解锁槽位数 && item.Value == null)
                {
                    PlayerData.S.当前宝物[item.Key]=new 宝物(){宝物Type = 当前选择宝物Type,QualityType =  QualityType1};
                    PlayerData.S.Set宝物数量(当前选择宝物Type,QualityType1,PlayerData.S.Get宝物数量(当前选择宝物Type,QualityType1)-1);
                    Show当前佩戴宝物();
                    Show宝物背包();
                    Show全局效果();
                    PlayerData.S.任务完成字典[任务Type.佩戴宝物] = true;
                    ObserverModuleManager.S.SendEvent("刷新任务栏");
                    return;
                }
            }
            ObserverModuleManager.S.SendEvent("SendUIToast","宝物佩戴已满");
        });
    }

    private void OnDestroy()
    {
        ObserverModuleManager.S.UnRegisterEvent("当前佩戴宝物卸下",当前佩戴宝物卸下);
        ObserverModuleManager.S.UnRegisterEvent("升级宝物格子",升级宝物格子);
        ObserverModuleManager.S.UnRegisterEvent("宝物背包item点击",宝物背包item点击);
    }
}
