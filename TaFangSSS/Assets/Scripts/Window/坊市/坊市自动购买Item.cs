using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 坊市自动购买Item : MonoBehaviour
{
    public Button btn;
    public TextMeshProUGUI text;
    public RectTransform 开关;
    public GameObject 关闭底;
    public GameObject 开启底;

    [NonSerialized] public 法器Type 法器Type;
    [NonSerialized] public 丹药Type 丹药Type;
    [NonSerialized] public 丹药Type 丹方Type;
    [NonSerialized] public 仙石Type 仙石Type;
    [NonSerialized] public 自动购买配置窗口 所属窗口;

    private void Start()
    {
        btn.onClick.AddListener(() =>
        {
            bool 值 = !当前状态();

            if (丹药Type != 丹药Type.None)
            {
                PlayerData.S.坊市自动购买丹药配置1[丹药Type] = 值;
            }
            if (丹方Type != 丹药Type.None)
            {
                PlayerData.S.坊市自动购买丹方配置1[丹方Type] = 值;
            }
            if (法器Type != 法器Type.None)
            {
                PlayerData.S.坊市自动购买法器配置[法器Type] = 值;
            }
            if (仙石Type != 仙石Type.None)
            {
                PlayerData.S.坊市自动购买仙石配置[仙石Type] = 值;
            }

            SetItem();
            if (所属窗口 != null) 所属窗口.刷新选中数量();
        });
    }

    /// <summary>当前配置是否已勾选自动购买</summary>
    public bool 当前状态()
    {
        if (丹药Type != 丹药Type.None)
        {
            return PlayerData.S.坊市自动购买丹药配置1.TryGetValue(丹药Type, out bool v) && v;
        }
        if (丹方Type != 丹药Type.None)
        {
            return PlayerData.S.坊市自动购买丹方配置1.TryGetValue(丹方Type, out bool v) && v;
        }
        if (法器Type != 法器Type.None)
        {
            return PlayerData.S.坊市自动购买法器配置.TryGetValue(法器Type, out bool v) && v;
        }
        if (仙石Type != 仙石Type.None)
        {
            return PlayerData.S.坊市自动购买仙石配置.TryGetValue(仙石Type, out bool v) && v;
        }
        return false;
    }

    public void 设置勾选(bool 值)
    {
        if (丹药Type != 丹药Type.None)
        {
            PlayerData.S.坊市自动购买丹药配置1[丹药Type] = 值;
        }
        if (丹方Type != 丹药Type.None)
        {
            PlayerData.S.坊市自动购买丹方配置1[丹方Type] = 值;
        }
        if (法器Type != 法器Type.None)
        {
            PlayerData.S.坊市自动购买法器配置[法器Type] = 值;
        }
        if (仙石Type != 仙石Type.None)
        {
            PlayerData.S.坊市自动购买仙石配置[仙石Type] = 值;
        }
        SetItem();
    }

    /// <summary>设置格子排版：法器表格只有开关，其余分类是「名称 + 开关」</summary>
    public void 设置布局(bool 显示名称, float 开关偏移X, float 宽, float 高)
    {
        var rt = (RectTransform)transform;
        rt.sizeDelta = new Vector2(宽, 高);

        开关.anchoredPosition = new Vector2(开关偏移X, 0f);
        text.gameObject.SetActive(显示名称);
    }

    public void SetItem()
    {
        bool 开 = 当前状态();
        if (关闭底 != null) 关闭底.SetActive(!开);
        if (开启底 != null) 开启底.SetActive(开);

        if (法器Type != 法器Type.None)
        {
            text.text = 法器Type.ToString();
        }
        if (仙石Type != 仙石Type.None)
        {
            text.text = 仙石Config.仙石名Dic[仙石Type];
        }
        if (丹药Type != 丹药Type.None)
        {
            text.text = 丹药Config.丹药名Dic[丹药Type];
        }
        if (丹方Type != 丹药Type.None)
        {
            text.text = 丹药Config.丹方名Dic[丹方Type];
        }
    }
}
