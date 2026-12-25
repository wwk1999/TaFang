using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class 法器打造panel : MonoBehaviour
{
    public Button 自动分解白;
    public Button 自动分解绿;
    public Button 自动分解蓝;
    public Button 自动分解紫;
    public Button 自动分解橙;
    public Button 自动分解粉;
    public Button 自动分解红;
    public Button 自动分解彩;

    public Button 武器Button;
    public Button 衣服Button;
    public Button 鞋子Button;
    public Button 头盔Button;
    public GameObject 背包;
    public Button 加Button;
    public Button 减Button;
    public Button 左翻页Button;
    public Button 右翻页Button;
    public Sprite 分类常态Sprite;
    public Sprite 分类选中Sprite;
    public Sprite 自动分解开Sprite;
    public Sprite 自动分解关Sprite;
    public Sprite 上一页常态Sprite;
    public Sprite 上一页禁用Sprite;
    public Sprite 下一页常态Sprite;
    public Sprite 下一页禁用Sprite;
    public Sprite[] 品质标牌Sprite = new Sprite[8];
    public GameObject 数量区域;

    public Image icon;
    public Image 艺术字;
    public TextMeshProUGUI 品质Name;
    public TextMeshProUGUI Name;
    public Slider 数量进度条;
    public TextMeshProUGUI Count;
    public GameObject 打造区域;
    public Button 打造Button;
    public GameObject 材料区域;
    public Image 材料1icon;
    public TextMeshProUGUI 材料1Count;
    public Image 材料2icon;
    public TextMeshProUGUI 材料2Count;
    public TextMeshProUGUI 页数;
    public TextMeshProUGUI 总页数;
    
    private const int 每页数量 = 40;
    private int 页数num = 1;
    private int 打造数量 = 1;

    public void Show自动分解()
    {
        自动分解白.image.sprite = PlayerData.S.法器打造自动分解白 ? 自动分解开Sprite : 自动分解关Sprite;
        自动分解绿.image.sprite = PlayerData.S.法器打造自动分解绿 ? 自动分解开Sprite : 自动分解关Sprite;
        自动分解蓝.image.sprite = PlayerData.S.法器打造自动分解蓝 ? 自动分解开Sprite : 自动分解关Sprite;
        自动分解紫.image.sprite = PlayerData.S.法器打造自动分解紫 ? 自动分解开Sprite : 自动分解关Sprite;
        自动分解橙.image.sprite = PlayerData.S.法器打造自动分解橙 ? 自动分解开Sprite : 自动分解关Sprite;
        自动分解粉.image.sprite = PlayerData.S.法器打造自动分解粉 ? 自动分解开Sprite : 自动分解关Sprite;
        自动分解红.image.sprite = PlayerData.S.法器打造自动分解红 ? 自动分解开Sprite : 自动分解关Sprite;
        自动分解彩.image.sprite = PlayerData.S.法器打造自动分解彩 ? 自动分解开Sprite : 自动分解关Sprite;
    }
    public void Show左Panel()
    {
        Set法器类型Button();
        Show自动分解();
        foreach (Transform item in 背包.transform)
        {
            Destroy(item.gameObject);
        }
        int 最高阶数 = 道场Config.炼器室配置[PlayerData.S.建筑等级Dic[建筑Type.炼器室]].最高炼制阶数;
        // 先按“阶数从高到低”收集当前部位所有可打造法器，再按每页 40 个切片显示
        List<KeyValuePair<法器Type, int>> 全部法器 = new List<KeyValuePair<法器Type, int>>();
        for (int 阶数 = 最高阶数; 阶数 >= 1; 阶数--)
        {
            foreach (var kvp in 法器Config.法器类型Dic)
            {
                if (kvp.Value == HeroWindowController.S.法器打造法器类型)
                {
                    全部法器.Add(new KeyValuePair<法器Type, int>(kvp.Key, 阶数));
                }
            }
        }

        // 翻页钳制：切换部位/阶数上限变化后，页码不能超出总页数
        int 最大页数 = Mathf.Max(1, Mathf.CeilToInt(全部法器.Count / (float)每页数量));
        if (页数num > 最大页数) 页数num = 最大页数;
        if (页数num < 1) 页数num = 1;
        if (页数 != null) 页数.text = 页数num.ToString();
        if (总页数 != null) 总页数.text = 最大页数.ToString();
        if (左翻页Button != null)
        {
            左翻页Button.interactable = 页数num > 1;
            左翻页Button.image.sprite = 页数num > 1 ? 上一页常态Sprite : 上一页禁用Sprite;
        }
        if (右翻页Button != null)
        {
            右翻页Button.interactable = 页数num < 最大页数;
            右翻页Button.image.sprite = 页数num < 最大页数 ? 下一页常态Sprite : 下一页禁用Sprite;
        }

        int start = 每页数量 * (页数num - 1);
        int end = Mathf.Min(start + 每页数量, 全部法器.Count);
        for (int i = start; i < end; i++)
        {
            var 法器打造item = Instantiate(Resources.Load("Prefabs/Window/炼器/法器打造item"), 背包.transform).GetComponent<法器打造item>();
            法器打造item.法器Type = 全部法器[i].Key;
            法器打造item.阶数 = 全部法器[i].Value;
            法器打造item.SetItem();
        }
    }

    public void Show打造区域()
    {
        foreach (Transform item in 打造区域.transform)
        {
            Destroy(item.gameObject);
        }

        foreach (var item in PlayerData.S.打造List)
        {
            var 打造item = Instantiate(Resources.Load("Prefabs/Window/炼器/打造item"), 打造区域.transform).GetComponent<打造item>();
            打造item.队列项 = item;
            打造item.法器Type = item.法器Type;
            打造item.阶数 = item.阶数;
            打造item.count = item.count;
            打造item.进度 = item.进度;
            打造item.SetItem();
        }
    }
    public void Show右panel()
    {
        bool 未选择法器 = HeroWindowController.S.法器打造法器Type == 法器Type.None;
        数量区域.SetActive(!未选择法器);
        if (未选择法器)
        {
            数量进度条.gameObject.SetActive(false);
            艺术字.gameObject.SetActive(false);
            icon.gameObject.SetActive(false);
            Name.gameObject.SetActive(false);
            Count.gameObject.SetActive(false);
            材料区域.gameObject.SetActive(false);
            Show打造区域();
            return;
        }
        材料区域.gameObject.SetActive(true);
        Count.gameObject.SetActive(true);
        数量进度条.gameObject.SetActive(true);
        艺术字.gameObject.SetActive(true);
        icon.gameObject.SetActive(true);
        Name.gameObject.SetActive(true);
        var list = 法器Config.Get打造法器材料(HeroWindowController.S.法器打造法器Type, HeroWindowController.S.法器打造法器阶数);
        材料1icon.sprite = ResourcesConfig.GetPropSprite(list[0]);
        材料1Count.text = PlayerData.S.格式化数字(PlayerData.S.PropListDic[list[0]]);
        材料2Count.text = PlayerData.S.格式化数字(PlayerData.S.PropListDic[list[1]]);
        材料2icon.sprite = ResourcesConfig.GetPropSprite(list[1]);
        icon.sprite = ResourcesConfig.Get法器Sprite(HeroWindowController.S.法器打造法器Type, HeroWindowController.S.法器打造法器阶数);
        QualityType 品质 = 法器Config.Get阶数对应品质(HeroWindowController.S.法器打造法器阶数);
        艺术字.sprite = 品质标牌Sprite[(int)品质 - 1];
        品质Name.text = 多语言Config.Get多语言品质(品质);
        Name.text = 法器Config.Get多语言法器Name(HeroWindowController.S.法器打造法器Type, HeroWindowController.S.法器打造法器阶数);
        数量进度条.value = 0;
        Count.text = "0";
       
        Show打造区域();
    }

    public void Show法器打造Panel()
    {
        Show左Panel();
        Show右panel();
    }

    public void Set法器类型Button()
    {
        switch (HeroWindowController.S.法器打造法器类型)
        {
            case 法器类型.武器:
                武器Button.image.sprite = 分类选中Sprite;
                头盔Button.image.sprite = 分类常态Sprite;
                衣服Button.image.sprite = 分类常态Sprite;
                鞋子Button.image.sprite = 分类常态Sprite;
                break;
            case 法器类型.头盔:
                武器Button.image.sprite = 分类常态Sprite;
                头盔Button.image.sprite = 分类选中Sprite;
                衣服Button.image.sprite = 分类常态Sprite;
                鞋子Button.image.sprite = 分类常态Sprite;
                break;
            case 法器类型.衣服:
                武器Button.image.sprite = 分类常态Sprite;
                头盔Button.image.sprite = 分类常态Sprite;
                衣服Button.image.sprite = 分类选中Sprite;
                鞋子Button.image.sprite = 分类常态Sprite;
                break;
            case 法器类型.鞋子:
                武器Button.image.sprite = 分类常态Sprite;
                头盔Button.image.sprite = 分类常态Sprite;
                衣服Button.image.sprite = 分类常态Sprite;
                鞋子Button.image.sprite = 分类选中Sprite;
                break;
        }
    }

    public void 刷新法器打造Panel(object[] obj)
    {
        数量进度条.maxValue = Mathf.Max(0, Get最大打造数量());
        数量进度条.value = 0;
        Show法器打造Panel();
    }

    public void 数量进度条监听(float value)
    {
        int newCount=(int)value;
        数量进度条.value=newCount;
        Count.text=newCount.ToString();
        打造数量=newCount;
    }
    private void OnDestroy()
    {
        ObserverModuleManager.S.UnRegisterEvent("刷新法器打造区域",刷新法器打造区域);
        ObserverModuleManager.S.UnRegisterEvent("刷新法器打造Panel",刷新法器打造Panel);
    }

    private void OnEnable()
    {
        HeroWindowController.S.法器打造法器类型 = 法器类型.武器;
        HeroWindowController.S.法器打造法器Type = 法器Type.None;
        页数num = 1;
        Show法器打造Panel();
    }

    public int Get最大打造数量()
    {
        // 未选中具体法器时打造数量为0
        if (HeroWindowController.S.法器打造法器Type == 法器Type.None) return 0;

        // 每件法器需要每种材料各1个，最大打造数取所有材料持有量的最小值
        int 最大数量 = int.MaxValue;
        foreach (var propType in 法器Config.Get打造法器材料(HeroWindowController.S.法器打造法器Type, HeroWindowController.S.法器打造法器阶数))
        {
            PlayerData.S.PropListDic.TryGetValue(propType, out float count);
            最大数量 = Math.Min(最大数量, Mathf.FloorToInt(count));
        }

        return 最大数量 == int.MaxValue ? 0 : 最大数量;
    }

    public void 刷新法器打造区域(object[] obj)
    {
        Show打造区域();
    }
    private void Start()
    {
        ObserverModuleManager.S.RegisterEvent("刷新法器打造区域",刷新法器打造区域);
        ObserverModuleManager.S.RegisterEvent("刷新法器打造Panel",刷新法器打造Panel);
        自动分解白.onClick.AddListener(() =>
        {
            PlayerData.S.法器打造自动分解白 = !PlayerData.S.法器打造自动分解白;
            Show自动分解();
        });
        自动分解紫.onClick.AddListener(() =>
        {
            PlayerData.S.法器打造自动分解紫 = !PlayerData.S.法器打造自动分解紫;
            Show自动分解();
        });
        自动分解绿.onClick.AddListener(() =>
        {
            PlayerData.S.法器打造自动分解绿 = !PlayerData.S.法器打造自动分解绿;
            Show自动分解();
        });
        自动分解蓝.onClick.AddListener(() =>
        {
            PlayerData.S.法器打造自动分解蓝 = !PlayerData.S.法器打造自动分解蓝;
            Show自动分解();
        });
        自动分解橙.onClick.AddListener(() =>
        {
            PlayerData.S.法器打造自动分解橙 = !PlayerData.S.法器打造自动分解橙;
            Show自动分解();
        });
        自动分解粉.onClick.AddListener(() =>
        {
            PlayerData.S.法器打造自动分解粉 = !PlayerData.S.法器打造自动分解粉;
            Show自动分解();
        });
        自动分解红.onClick.AddListener(() =>
        {
            PlayerData.S.法器打造自动分解红 = !PlayerData.S.法器打造自动分解红;
            Show自动分解();
        });
        自动分解彩.onClick.AddListener(() =>
        {
            PlayerData.S.法器打造自动分解彩 = !PlayerData.S.法器打造自动分解彩;
            Show自动分解();
        });
        武器Button.onClick.AddListener(() =>
        {
            HeroWindowController.S.法器打造法器类型 = 法器类型.武器;
            HeroWindowController.S.法器打造法器Type = 法器Type.None;
            页数num = 1;
            Show法器打造Panel();
        });
        加Button.onClick.AddListener(() =>
        {
            打造数量++;
            打造数量 = Math.Min(打造数量, Get最大打造数量());
            数量进度条.value = 打造数量;
        });
        减Button.onClick.AddListener(() =>
        {
            打造数量--;
            打造数量 = Math.Max(打造数量, 0);
            数量进度条.value = 打造数量;
        });
        头盔Button.onClick.AddListener(() =>
        {
            HeroWindowController.S.法器打造法器类型 = 法器类型.头盔;
            HeroWindowController.S.法器打造法器Type = 法器Type.None;
            页数num = 1;
            Show法器打造Panel();
        });
        衣服Button.onClick.AddListener(() =>
        {
            HeroWindowController.S.法器打造法器类型 = 法器类型.衣服;
            HeroWindowController.S.法器打造法器Type = 法器Type.None;
            页数num = 1;
            Show法器打造Panel();
        });
        鞋子Button.onClick.AddListener(() =>
        {
            HeroWindowController.S.法器打造法器类型 = 法器类型.鞋子;
            HeroWindowController.S.法器打造法器Type = 法器Type.None;
            页数num = 1;
            Show法器打造Panel();
        });
        数量进度条.onValueChanged.AddListener(数量进度条监听);
        打造Button.onClick.AddListener(() =>
        {
            if (打造数量 <= 0)
            {
                ObserverModuleManager.S.SendEvent("SendUIToast","请选择打造数量");
                return;
            }
            int 可打造数量 = Get最大打造数量();
            if (可打造数量 <= 0)
            {
                ObserverModuleManager.S.SendEvent("SendUIToast","材料不足,无法打造");
                return;
            }
            打造数量 = Math.Min(打造数量, 可打造数量);
            List<PropType> 材料 = 法器Config.Get打造法器材料(HeroWindowController.S.法器打造法器Type, HeroWindowController.S.法器打造法器阶数);
            // 加入打造队列时立即扣除材料，玩家可实时看到剩余材料数量
            foreach (var propType in 材料)
            {
                PlayerData.S.PropListDic[propType] -= 打造数量;
            }
            法器打造Item 法器打造Item = new 法器打造Item();
            法器打造Item.count = 打造数量;
            法器打造Item.进度 = 0;
            法器打造Item.法器Type = HeroWindowController.S.法器打造法器Type;
            法器打造Item.阶数 = HeroWindowController.S.法器打造法器阶数;
            // 品质在打造完成时随机赋予，入队时先置空
            法器打造Item.品质 = QualityType.None;
            数量进度条.value = 0;
            打造数量 = 0;
            PlayerData.S.打造List.Add(法器打造Item);
            // 刷新左右面板，更新剩余材料数量与可打造数量
            ObserverModuleManager.S.SendEvent("刷新法器打造Panel");
        });
        // 翻页按钮未绑定时跳过，避免空引用
        if (左翻页Button != null)
        {
            左翻页Button.onClick.AddListener(() =>
            {
                if (页数num > 1)
                {
                    页数num--;
                    Show左Panel();
                }
            });
        }
        if (右翻页Button != null)
        {
            右翻页Button.onClick.AddListener(() =>
            {
                // 超出总页数时由 Show左Panel 内部钳制
                页数num++;
                Show左Panel();
            });
        }
    }
}
