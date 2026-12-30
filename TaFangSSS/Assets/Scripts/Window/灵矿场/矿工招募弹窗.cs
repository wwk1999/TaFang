using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class 矿工招募弹窗 : MonoBehaviour
{
    public Button exitButton;
    public Button maskButton;
    public TextMeshProUGUI 灵魂;
    public GameObject 阶数列表;
    public GameObject 招募列表;
    public TextMeshProUGUI 矿工人数;
    public Button 自动招募;
    public  矿工招募详情弹窗 矿工招募详情弹窗;
    public TextMeshProUGUI 刷新灵魂;
    public Button 刷新;
    public 招募item 招募item1;
    public 招募item 招募item2;
    public 招募item 招募item3;
    public 招募item 招募item4;
    public 招募item 招募item5;
    public Button 招募十次;
    public Button 招募百次;
    
    public Button 自动解雇白;
    public Button 自动解雇蓝;
    public Button 自动解雇橙;
    public Button 自动解雇红;
    public Button 自动解雇彩;

    public Button 开采页签;
    public Button 矿工页签;
    public Button 矿洞页签;
    public Button 背包页签;
    public Button 宝物页签;

    public void Show自动解雇()
    {
        自动解雇白.image.sprite = PlayerData.S.自动解雇白 ? ResourcesConfig.灵矿场开关亮 : ResourcesConfig.灵矿场开关暗;
        自动解雇蓝.image.sprite = PlayerData.S.自动解雇蓝 ? ResourcesConfig.灵矿场开关亮 : ResourcesConfig.灵矿场开关暗;
        自动解雇橙.image.sprite = PlayerData.S.自动解雇橙 ? ResourcesConfig.灵矿场开关亮 : ResourcesConfig.灵矿场开关暗;
        自动解雇红.image.sprite = PlayerData.S.自动解雇红 ? ResourcesConfig.灵矿场开关亮 : ResourcesConfig.灵矿场开关暗;
        自动解雇彩.image.sprite = PlayerData.S.自动解雇彩 ? ResourcesConfig.灵矿场开关亮 : ResourcesConfig.灵矿场开关暗;
    }
    private void OnEnable()
    {
        Show自动解雇();
        矿工人数.text = PlayerData.S.矿工列表.Count + " / " + 灵矿场Config.矿工人数上限配置[PlayerData.S.矿洞矿工人数等级].人数;
        if (PlayerData.S.当前招募矿工列表 == null || PlayerData.S.当前招募矿工列表.Count == 0)
        {
            灵矿场Config.刷新招募列表(1);
            HeroWindowController.S.灵矿场当前招募阶数 = 1;
        }
        else
        {
            HeroWindowController.S.灵矿场当前招募阶数 = PlayerData.S.当前招募矿工列表[0].阶数;
        }

        Show阶数列表();
        Show招募列表();
        灵魂.text = PlayerData.S.格式化数字(PlayerData.S.PropListDic[PropType.灵魂]);
    }

    public void 矿工招募(object[] obj)
    {
        矿工人数.text = PlayerData.S.矿工列表.Count + " / " + 灵矿场Config.矿工人数上限配置[PlayerData.S.矿洞矿工人数等级].人数;
        灵魂.text = PlayerData.S.格式化数字(PlayerData.S.PropListDic[PropType.灵魂]);
    }

    private void OnDestroy()
    {
        ObserverModuleManager.S.UnRegisterEvent("矿工招募",矿工招募);
    }

    public void 矿工列表item点击(object[] obj)
    {
        刷新灵魂.text = PlayerData.S.格式化数字(灵矿场Config.Get刷新价格(HeroWindowController.S.灵矿场当前招募阶数));
    }
    private void Start()
    {
        ObserverModuleManager.S.RegisterEvent("矿工列表item点击",矿工列表item点击);

        ObserverModuleManager.S.RegisterEvent("矿工招募",矿工招募);
        自动解雇白.onClick.AddListener(() =>
        {
            PlayerData.S.自动解雇白 = !PlayerData.S.自动解雇白;
            Show自动解雇();
        });
        自动解雇蓝.onClick.AddListener(() =>
        {
            PlayerData.S.自动解雇蓝 = !PlayerData.S.自动解雇蓝;
            Show自动解雇();
        });
        自动解雇橙.onClick.AddListener(() =>
        {
            PlayerData.S.自动解雇橙 = !PlayerData.S.自动解雇橙;
            Show自动解雇();
        });
        自动解雇红.onClick.AddListener(() =>
        {
            PlayerData.S.自动解雇红 = !PlayerData.S.自动解雇红;
            Show自动解雇();
        });
        自动解雇彩.onClick.AddListener(() =>
        {
            PlayerData.S.自动解雇彩 = !PlayerData.S.自动解雇彩;
            Show自动解雇();
        });
        
        招募十次.onClick.AddListener(() =>
        {
            刷新招募十次();
        });
        招募百次.onClick.AddListener(() =>
        {
            刷新招募百次();
        });
        自动招募.onClick.AddListener(() =>
        {
            矿工招募详情弹窗.gameObject.SetActive(true);
        });
        exitButton.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });
        maskButton.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });
        刷新.onClick.AddListener(() =>
        {
            刷新招募();
        });
        接顶部导航();
    }

    /// <summary>顶部导航与主页页眉保持同一套入口，切页时先关掉招募页。</summary>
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
        绑(矿工页签, 主界面 != null ? 主界面.矿工界面 : null);
        绑(矿洞页签, 主界面 != null ? 主界面.矿洞界面 : null);
        绑(背包页签, 主界面 != null ? 主界面.背包界面 : null);
        绑(宝物页签, 主界面 != null ? 主界面.宝物界面 : null);
    }

    public void 刷新招募()
    {
        float 价格 = 灵矿场Config.Get刷新价格(HeroWindowController.S.灵矿场当前招募阶数);
        if (PlayerData.S.PropListDic[PropType.灵魂] < 价格)
        {
            ObserverModuleManager.S.SendEvent("SendUIToast","灵魂不足");
            return;
        }
        灵矿场Config.刷新招募列表(HeroWindowController.S.灵矿场当前招募阶数);
        float 获得碎片 = 自动处理招募列表();
        ShowToast自动解雇(获得碎片);
        Show招募列表();
        PlayerData.S.PropListDic[PropType.灵魂] -= 价格;
        矿工人数.text = PlayerData.S.矿工列表.Count + " / " + 灵矿场Config.矿工人数上限配置[PlayerData.S.矿洞矿工人数等级].人数;
        灵魂.text = PlayerData.S.格式化数字(PlayerData.S.PropListDic[PropType.灵魂]);
    }
    
    public void 刷新招募十次()
    {
        float 价格 = 灵矿场Config.Get刷新价格(HeroWindowController.S.灵矿场当前招募阶数)*10;
        if (PlayerData.S.PropListDic[PropType.灵魂] < 价格)
        {
            ObserverModuleManager.S.SendEvent("SendUIToast","灵魂不足");
            return;
        }

        float 获得碎片 = 0;
        for (int i = 0; i < 10; i++)
        {
             灵矿场Config.刷新招募列表(HeroWindowController.S.灵矿场当前招募阶数);
             获得碎片 += 自动处理招募列表();
        }
        ShowToast自动解雇(获得碎片);
        Show招募列表();
        PlayerData.S.PropListDic[PropType.灵魂] -= 价格;
        矿工人数.text = PlayerData.S.矿工列表.Count + " / " + 灵矿场Config.矿工人数上限配置[PlayerData.S.矿洞矿工人数等级].人数;
        灵魂.text = PlayerData.S.格式化数字(PlayerData.S.PropListDic[PropType.灵魂]);
    }
    
    public void 刷新招募百次()
    {
        float 价格 = 灵矿场Config.Get刷新价格(HeroWindowController.S.灵矿场当前招募阶数)*100;
        if (PlayerData.S.PropListDic[PropType.灵魂] < 价格)
        {
            ObserverModuleManager.S.SendEvent("SendUIToast","灵魂不足");
            return;
        }

        float 获得碎片 = 0;
        for (int i = 0; i < 100; i++)
        {
            灵矿场Config.刷新招募列表(HeroWindowController.S.灵矿场当前招募阶数);
            获得碎片 += 自动处理招募列表();
        }
        ShowToast自动解雇(获得碎片);
        Show招募列表();
        PlayerData.S.PropListDic[PropType.灵魂] -= 价格;
        矿工人数.text = PlayerData.S.矿工列表.Count + " / " + 灵矿场Config.矿工人数上限配置[PlayerData.S.矿洞矿工人数等级].人数;
        灵魂.text = PlayerData.S.格式化数字(PlayerData.S.PropListDic[PropType.灵魂]);
    }

    /// <summary>
    /// 检查品质自动招募开关
    /// </summary>
    private bool 检查品质开关(QualityType qualityType)
    {
        switch (qualityType)
        {
            case QualityType.黄品: return PlayerData.S.自动招募白;
            case QualityType.地品: return PlayerData.S.自动招募蓝;
            case QualityType.宇品: return PlayerData.S.自动招募橙;
            case QualityType.洪品: return PlayerData.S.自动招募红;
            case QualityType.荒品: return PlayerData.S.自动招募彩;
            default: return false;
        }
    }

    /// <summary>
    /// 检查矿工类型自动招募开关
    /// </summary>
    private bool 检查矿工类型开关(矿工类型 type)
    {
        switch (type)
        {
            case 矿工类型.疾行矿工: return PlayerData.S.自动招募疾行;
            case 矿工类型.多宝矿工: return PlayerData.S.自动招募多宝;
            case 矿工类型.秀灵矿工: return PlayerData.S.自动招募秀灵;
            case 矿工类型.守脉矿工: return PlayerData.S.自动招募守脉;
            case 矿工类型.全脉矿工: return PlayerData.S.自动招募全脉;
            default: return false;
        }
    }

    /// <summary>
    /// 检查品质自动解雇开关
    /// </summary>
    private bool 检查自动解雇开关(QualityType qualityType)
    {
        switch (qualityType)
        {
            case QualityType.黄品: return PlayerData.S.自动解雇白;
            case QualityType.地品: return PlayerData.S.自动解雇蓝;
            case QualityType.宇品: return PlayerData.S.自动解雇橙;
            case QualityType.洪品: return PlayerData.S.自动解雇红;
            case QualityType.荒品: return PlayerData.S.自动解雇彩;
            default: return false;
        }
    }

    /// <summary>
    /// 处理当前招募列表：符合自动招募条件的直接招募；
    /// 不符合但勾选了对应品质自动解雇的，自动招募后立即解雇，把灵魂换成矿工碎片。
    /// 返回本次自动解雇获得的矿工碎片总量。
    /// </summary>
    private float 自动处理招募列表()
    {
        float 获得碎片 = 0;
        foreach (var item in PlayerData.S.当前招募矿工列表)
        {
            if (是否符合自动招募条件(item))
            {
                执行招募(item);
            }
            else if (检查自动解雇开关(item.QualityType))
            {
                获得碎片 += 自动招募并解雇(item);
            }
        }
        return 获得碎片;
    }

    /// <summary>
    /// 自动招募后立即解雇：消耗灵魂招募该矿工，随即分解获得矿工碎片。
    /// 返回本次获得的矿工碎片，未招募则返回0。
    /// </summary>
    private float 自动招募并解雇(矿工 item)
    {
        float 招募价格 = 灵矿场Config.Get矿工价格(item.阶数, item.QualityType);
        if (PlayerData.S.PropListDic[PropType.灵魂] < 招募价格) return 0;

        PlayerData.S.PropListDic[PropType.灵魂] -= 招募价格;
        float 获得碎片 = 灵矿场Config.Get矿工分解价格(item.阶数, item.QualityType);
        PlayerData.S.矿工碎片 += 获得碎片;
        item.已被招募 = true;
        return 获得碎片;
    }

    /// <summary>
    /// 自动解雇产生了碎片时弹出提示。
    /// </summary>
    private void ShowToast自动解雇(float 获得碎片)
    {
        if (获得碎片 <= 0) return;
        ObserverModuleManager.S.SendEvent("SendUIToast","自动解雇：获得矿工碎片" + PlayerData.S.格式化数字(获得碎片));
    }

    /// <summary>
    /// 综合检查矿工是否符合所有自动招募条件（品质、类型、数值、词条）
    /// </summary>
    private bool 是否符合自动招募条件(矿工 item)
    {
        // 1. 检查品质开关
        if (!检查品质开关(item.QualityType)) return false;

        // 2. 检查矿工类型开关
        if (item.矿工类型 != 矿工类型.None && !检查矿工类型开关(item.矿工类型)) return false;

        // 3. 检查四维属性阈值
        var 最终属性 = 灵矿场Config.Get矿工最终四维属性(item);
        if (最终属性.挖掘速度 < PlayerData.S.自动招募挖掘速度) return false;
        if (最终属性.固定收益 < PlayerData.S.自动招募固定收益) return false;
        if (最终属性.成长速度 < PlayerData.S.自动招募成长速度) return false;
        if (最终属性.挖宝时间 < PlayerData.S.自动招募挖宝速度) return false;

        // 4. 检查词条要求：必须完全包含配置的词条，且同类词条数量也要满足
        //    （例如配置了2个“掘速如风”，矿工身上必须至少有2个“掘速如风”）
        if (PlayerData.S.自动招募矿工词条.Count > 0)
        {
            Dictionary<矿工词条类型, int> 需求个数 = new Dictionary<矿工词条类型, int>();
            foreach (var 配置词条 in PlayerData.S.自动招募矿工词条)
            {
                需求个数.TryGetValue(配置词条, out int 需求);
                需求个数[配置词条] = 需求 + 1;
            }

            Dictionary<矿工词条类型, int> 拥有个数 = new Dictionary<矿工词条类型, int>();
            foreach (var 矿工词条 in item.词条列表)
            {
                拥有个数.TryGetValue(矿工词条, out int 拥有);
                拥有个数[矿工词条] = 拥有 + 1;
            }

            foreach (var pair in 需求个数)
            {
                拥有个数.TryGetValue(pair.Key, out int 拥有);
                if (拥有 < pair.Value) return false;
            }
        }

        return true;
    }

    /// <summary>
    /// 执行招募逻辑
    /// </summary>
    private void 执行招募(矿工 item)
    {
        var 招募价格 = 灵矿场Config.Get矿工价格(HeroWindowController.S.灵矿场当前招募阶数, item.QualityType);

        if (PlayerData.S.PropListDic[PropType.灵魂] < 招募价格)
        {
            ObserverModuleManager.S.SendEvent("SendUIToast","灵魂不足");
            return;
        }

        if (PlayerData.S.矿工列表.Count >= 灵矿场Config.矿工人数上限配置[PlayerData.S.矿洞矿工人数等级].人数)
        {
            ObserverModuleManager.S.SendEvent("SendUIToast","矿工人数已满");
            return;
        }

        PlayerData.S.PropListDic[PropType.灵魂] -= 招募价格;
        PlayerData.S.矿工列表.Add(item);
        item.已被招募 = true;
        if (PlayerData.S.任务完成字典[任务Type.招募矿工] == false)
        {
           PlayerData.S.任务完成字典[任务Type.招募矿工] = true;
            ObserverModuleManager.S.SendEvent("刷新任务栏"); 
        }
        ObserverModuleManager.S.SendEvent("矿工招募");
        ObserverModuleManager.S.SendEvent("SendUIToast","招募成功");
    }
    

    public void Show招募列表()
    {
        刷新灵魂.text = PlayerData.S.格式化数字(灵矿场Config.Get刷新价格(HeroWindowController.S.灵矿场当前招募阶数));
        招募item1.矿工 = PlayerData.S.当前招募矿工列表[0];
        招募item1.SetItem();
        招募item2.矿工 = PlayerData.S.当前招募矿工列表[1];
        招募item2.SetItem();
        招募item3.矿工 = PlayerData.S.当前招募矿工列表[2];
        招募item3.SetItem();
        招募item4.矿工 = PlayerData.S.当前招募矿工列表[3];
        招募item4.SetItem();
        招募item5.矿工 = PlayerData.S.当前招募矿工列表[4];
        招募item5.SetItem();
    }
    public void Show阶数列表()
    {
        foreach (Transform item in 阶数列表.transform)
        {
            Destroy(item.gameObject);
        }

        for (int i = 1; i < 11; i++)
        {
            var item = Instantiate(Resources.Load("Prefabs/Window/灵矿场/矿工列表item"), 阶数列表.transform)
                .GetComponent<矿工列表item>();
            item.阶数 = i;
            item.SetItem();
        }
    }
    

}
