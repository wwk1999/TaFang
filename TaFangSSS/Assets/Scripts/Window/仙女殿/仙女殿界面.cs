using System;
using System.Collections;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 仙女殿界面 : MonoBehaviour
{
    public Button 退出按钮;
    public Button 赠送按钮;
    public 灵植赠送窗口 赠送窗口;

    public GameObject 列表Content;
    public Image 立绘;
    public TextMeshProUGUI 仙子名;
    public TextMeshProUGUI 描述1;
    public TextMeshProUGUI 描述2;

    public TextMeshProUGUI 姓名;
    public TextMeshProUGUI 身份;
    public TextMeshProUGUI 性格;
    public TextMeshProUGUI 简介;
    public TextMeshProUGUI 每级效果标题;
    public TextMeshProUGUI 每级效果;

    public TextMeshProUGUI 好感等级;
    public TextMeshProUGUI 当前好感;
    public TextMeshProUGUI 最大好感;
    public Image 好感进度条;

    public GameObject 等级列表Content;
    public GameObject 灵植列表Content;
    public Button 详情Button;
    public GameObject 详情界面;

    [NonSerialized] public 仙子Type 当前选择仙子 = 仙子Type.None;

    private void Start()
    {
        ObserverModuleManager.S.RegisterEvent("仙女Item点击", 仙女Item点击);
        详情Button.onClick.AddListener(() =>
        {
            详情界面.gameObject.SetActive(true);
        });
        退出按钮.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });
        赠送按钮.onClick.AddListener(() =>
        {
            if (当前选择仙子 == 仙子Type.None) return;
            if (!PlayerData.S.仙女Dic[当前选择仙子].解锁) return;
            赠送窗口.当前仙子 = 当前选择仙子;
            赠送窗口.gameObject.SetActive(true);
        });
    }

    private void OnDestroy()
    {
        ObserverModuleManager.S.UnRegisterEvent("仙女Item点击", 仙女Item点击);
    }

    private void OnEnable()
    {
        Show();
        // 首次打开时 LayoutGroup 还没有完成一次布局，延迟一帧再强制重建，避免列表错位
        StartCoroutine(延迟刷新布局());
    }

    private IEnumerator 延迟刷新布局()
    {
        yield return null;
        if (!gameObject.activeInHierarchy) yield break;
        刷新布局();
    }

    private void 刷新布局()
    {
        Canvas.ForceUpdateCanvases();
        // 从最深层的 LayoutGroup 往上重建，覆盖仙女列表、好感度行、等级列表和灵植列表
        var 布局组 = GetComponentsInChildren<LayoutGroup>(true);
        for (int i = 布局组.Length - 1; i >= 0; i--)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(布局组[i].GetComponent<RectTransform>());
        }
    }

    private 仙子Type 取默认仙子()
    {
        foreach (var type in 阴阳殿Config.仙子解锁顺序)
        {
            if (PlayerData.S.仙女Dic[type].解锁) return type;
        }
        return 阴阳殿Config.仙子解锁顺序[0];
    }

    public void 仙女Item点击(object[] obj)
    {
        if (!gameObject.activeInHierarchy) return;
        当前选择仙子 = (仙子Type)obj[0];
        刷新选中状态();
        Show仙子信息();
    }

    private void 刷新选中状态()
    {
        foreach (Transform item in 列表Content.transform)
        {
            var 列表item = item.GetComponent<仙女列表item>();
            if (列表item == null) continue;
            列表item.是否选中 = 列表item.仙子Type == 当前选择仙子;
            列表item.SetItem();
        }
    }

    public void Show()
    {
        if (当前选择仙子 == 仙子Type.None) 当前选择仙子 = 取默认仙子();
        Show仙女列表();
        Show仙子信息();
    }

    /// <summary>先隐藏再销毁，避免 Destroy 延迟到帧末期间旧item仍参与 LayoutGroup 计算</summary>
    private void 清空列表(Transform content)
    {
        for (int i = content.childCount - 1; i >= 0; i--)
        {
            var child = content.GetChild(i).gameObject;
            child.SetActive(false);
            Destroy(child);
        }
    }

    private void Show仙女列表()
    {
        清空列表(列表Content.transform);

        foreach (var type in 阴阳殿Config.仙子解锁顺序)
        {
            var item = Instantiate(Resources.Load<GameObject>("Prefabs/Window/仙女殿/仙女列表item"), 列表Content.transform)
                .GetComponent<仙女列表item>();
            item.仙子Type = type;
            item.是否选中 = type == 当前选择仙子;
            item.SetItem();
        }
    }

    private void Show仙子信息()
    {
        var 仙女 = PlayerData.S.仙女Dic[当前选择仙子];

        立绘.sprite = ResourcesConfig.Get仙子Icon(当前选择仙子);
        仙子名.text = 阴阳殿Config.仙子名Dic[当前选择仙子];
        var 标语 = 阴阳殿Config.仙子标语Dic[当前选择仙子];
        描述1.text = 标语[0];
        描述2.text = 标语[1];
        姓名.text = 阴阳殿Config.仙子名Dic[当前选择仙子];
        身份.text = 阴阳殿Config.仙子身份Dic[当前选择仙子];
        性格.text = 阴阳殿Config.仙子性格Dic[当前选择仙子];
        简介.text = 阴阳殿Config.仙子简介Dic[当前选择仙子];
        每级效果标题.text = "每提升一级，" + 阴阳殿Config.Get每级奖励属性名(当前选择仙子);
        每级效果.text = 阴阳殿Config.Get每级奖励数值(当前选择仙子);

        long 上限 = 阴阳殿Config.Get好感度升级经验(仙女.好感度等级);
        好感等级.text = "LV." + 仙女.好感度等级;
        当前好感.text = PlayerData.S.格式化数字(仙女.好感度经验);
        最大好感.text = PlayerData.S.格式化数字(上限);
        好感进度条.fillAmount = 上限 > 0 ? Mathf.Clamp01((float)((double)仙女.好感度经验 / 上限)) : 0f;

        Show等级列表(仙女);
        Show灵植列表();
        刷新布局();
    }

    public void 刷新当前仙女信息()
    {
        Show仙子信息();
        ObserverModuleManager.S.SendEvent("刷新仙女列表");
    }

    private void Show等级列表(仙女 仙女)
    {
        清空列表(等级列表Content.transform);

        var 奖励 = 阴阳殿Config.仙子等级解锁奖励[当前选择仙子];
        var 属性列表 = new 仙子属性[]
        {
            奖励.仙子属性1, 奖励.仙子属性2, 奖励.仙子属性3,
            奖励.仙子属性4, 奖励.仙子属性5, 奖励.仙子属性6,
        };

        for (int i = 0; i < 阴阳殿Config.仙子解锁等级.Count; i++)
        {
            var item = Instantiate(Resources.Load<GameObject>("Prefabs/Window/仙女殿/好感度等级item"), 等级列表Content.transform)
                .GetComponent<好感度等级item>();
            item.等级 = 阴阳殿Config.仙子解锁等级[i];
            item.属性 = 属性列表[i];
            item.是否满足等级 = 仙女.好感度等级 >= item.等级;
            item.SetItem();
        }
    }

    private void Show灵植列表()
    {
        清空列表(灵植列表Content.transform);

        foreach (var type in 阴阳殿Config.仙子喜好灵植dic[当前选择仙子])
        {
            var item = Instantiate(Resources.Load<GameObject>("Prefabs/Window/仙女殿/仙女灵植item"), 灵植列表Content.transform)
                .GetComponent<仙女灵植item>();
            item.灵植Type = type;
            item.SetItem();
        }
    }
}
