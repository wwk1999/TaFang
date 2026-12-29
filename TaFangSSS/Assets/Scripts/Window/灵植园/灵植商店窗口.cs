using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class 灵植商店窗口 : MonoBehaviour
{
    public Button maskButton;
    public Button 种子Button;
    public Button 肥料Button;
    public Image 种子底;
    public Image 肥料底;
    public GameObject 商店;
    public Button 左Button;
    public Button 右Button;
    public TextMeshProUGUI text;
    public TextMeshProUGUI 总页数;

    public Button 数量减少;
    public Button 数量增加;
    public TextMeshProUGUI 数量;
    public TextMeshProUGUI 合计;
    public Button 购买Button;
    public Button 关闭按钮;

    private const int 每页个数 = 16;
    private const int 最大数量 = 99;

    private bool 是否在种子 = true;
    private int 页数 = 1;
    private int 购买数量 = 1;
    private 灵植商店item 当前选中;

    private void OnEnable()
    {
        页数 = 1;
        是否在种子 = true;
        购买数量 = 1;
        当前选中 = null;
        Show();
    }

    private void Start()
    {
        种子Button.onClick.AddListener(() =>
        {
            页数 = 1;
            是否在种子 = true;
            Show();
        });
        肥料Button.onClick.AddListener(() =>
        {
            页数 = 1;
            是否在种子 = false;
            Show();
        });
        maskButton.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });
        关闭按钮.onClick.AddListener(() => gameObject.SetActive(false));
        左Button.onClick.AddListener(() =>
        {
            if (页数 > 1)
            {
                页数--;
                Show();
            }
        });
        右Button.onClick.AddListener(() =>
        {
            if (页数 < 2)
            {
                页数++;
                Show();
            }
        });
        数量减少.onClick.AddListener(() => 设置购买数量(购买数量 - 1));
        数量增加.onClick.AddListener(() => 设置购买数量(购买数量 + 1));
        购买Button.onClick.AddListener(() =>
        {
            if (当前选中 == null)
            {
                ObserverModuleManager.S.SendEvent("SendUIToast", "请先选择商品");
                return;
            }
            购买(当前选中, 购买数量);
        });
    }

    public void Show()
    {
        text.text = 页数.ToString();
        总页数.text = "2";
        Set按钮();
        if (是否在种子)
        {
            Show种子();
        }
        else
        {
            Show肥料();
        }
        设置购买数量(1);
    }

    public void Set按钮()
    {
        种子底.enabled = 是否在种子;
        肥料底.enabled = !是否在种子;
    }

    /// <summary>点选商品：互斥高亮，并把单价显示到合计栏</summary>
    public void 选择(灵植商店item item)
    {
        if (当前选中 == item) return;
        if (当前选中 != null) 当前选中.Set选中(false);
        当前选中 = item;
        if (当前选中 != null) 当前选中.Set选中(true);
        刷新合计();
    }

    private void 设置购买数量(int 值)
    {
        购买数量 = Mathf.Clamp(值, 1, 最大数量);
        数量.text = 购买数量.ToString();
        刷新合计();
    }

    private void 刷新合计()
    {
        合计.text = 当前选中 == null ? "0" : (当前选中.单价 * 购买数量).ToString();
    }

    /// <summary>购买指定商品 n 个（右键快捷购买与底部购买按钮共用）</summary>
    public void 购买(灵植商店item item, int 个数)
    {
        if (item == null || 个数 <= 0) return;

        float 总价 = item.单价 * 个数;
        if (PlayerData.S.青石 < 总价)
        {
            ObserverModuleManager.S.SendEvent("SendUIToast", "青石不足");
            return;
        }

        PlayerData.S.青石 -= 总价;
        ObserverModuleManager.S.SendEvent("Set青石");

        string 物品名;
        if (item.灵植Type != 灵植Type.None)
        {
            PlayerData.S.种子Dic[item.灵植Type] += 个数;
            物品名 = 灵植园Config.多语言灵植名[item.灵植Type];
        }
        else
        {
            var 肥料数量 = PlayerData.S.Get肥料数量(item.肥料Type, item.quality);
            PlayerData.S.Set肥料数量(item.肥料Type, item.quality, 肥料数量 + 个数);
            物品名 = PropConfig.QualityNameDic[item.quality] + 灵植园Config.多语言肥料名[item.肥料Type];
        }

        string 数量后缀 = 个数 > 1 ? $" X{个数}" : "";
        ObserverModuleManager.S.SendEvent("SendUIToast", $"购买成功：{物品名}{数量后缀}");
    }

    /// <summary>清空并重建商品格，建完自动选中第一个</summary>
    private List<灵植商店item> 重建商品()
    {
        foreach (Transform item in 商店.transform)
        {
            Destroy(item.gameObject);
        }
        当前选中 = null;
        return new List<灵植商店item>();
    }

    public void Show肥料()
    {
        var 列表 = 重建商品();

        // 每页 4 个品级 × 4 种肥料
        int 起始品级 = 页数 == 1 ? (int)QualityType.黄品 : (int)QualityType.宇品;
        for (int q = 起始品级; q < 起始品级 + 4; q++)
        {
            for (int i = 0; i < 4; i++)
            {
                var item = Instantiate(Resources.Load("Prefabs/Window/灵植园/灵植商店item"), 商店.transform)
                    .GetComponent<灵植商店item>();
                item.肥料Type = (肥料Type)(i + 1);
                item.quality = (QualityType)q;
                item.SetItem();
                列表.Add(item);
            }
        }

        if (列表.Count > 0) 选择(列表[0]);
    }

    public void Show种子()
    {
        var 列表 = 重建商品();

        for (int i = 0; i < 每页个数; i++)
        {
            var 灵植 = (灵植Type)((页数 - 1) * 每页个数 + i + 1);
            var item = Instantiate(Resources.Load("Prefabs/Window/灵植园/灵植商店item"), 商店.transform)
                .GetComponent<灵植商店item>();
            item.灵植Type = 灵植;
            item.quality = 灵植园Config.灵植品质Dic[灵植];
            item.SetItem();
            列表.Add(item);
        }

        if (列表.Count > 0) 选择(列表[0]);
    }
}
