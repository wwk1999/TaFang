using System;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>羁绊弹窗左侧列表的一张羁绊卡片。</summary>
public class 道宝羁绊卡片 : MonoBehaviour
{
    static readonly Color 文字亮 = new Color32(244, 237, 216, 255);
    static readonly Color 文字暗 = new Color32(25, 47, 42, 255);

    [NonSerialized] public 羁绊Type 羁绊Type;

    public GameObject 选中底;
    public GameObject 常态底;
    public Image icon;
    public TextMeshProUGUI name;
    public TextMeshProUGUI 等级或成员;
    public TextMeshProUGUI 效果;
    public GameObject 已激活组;
    public GameObject 未激活组;
    public TextMeshProUGUI 未激活字;
    public Button bg;

    /// <summary>点击回调由弹窗注入。</summary>
    public Action<羁绊Type> 点击;

    private void Start()
    {
        bg.onClick.AddListener(() => 点击?.Invoke(羁绊Type));
    }

    public void SetItem(bool 选中)
    {
        bool 激活 = 道宝Config.羁绊已激活(羁绊Type, out int 已解锁数);
        int 成员总数 = 道宝Config.羁绊配置[羁绊Type].所需道宝列表.Count;

        选中底.SetActive(选中);
        常态底.SetActive(!选中);

        // 选中卡底是浅米色，文字转深色；常态卡底是墨色，文字用浅色
        Color 字色 = 选中 ? 文字暗 : 文字亮;
        name.color = 字色;
        等级或成员.color = 字色;
        效果.color = 字色;
        未激活字.color = 字色;

        icon.sprite = ResourcesConfig.Get羁绊Sprite(羁绊Type);
        icon.color = icon.sprite != null ? Color.white : new Color(1, 1, 1, 0);
        name.text = 道宝Config.Get多语言羁绊名(羁绊Type);

        string 属性名 = 多语言Config.Get多语言(道宝Config.Get羁绊属性Key(羁绊Type));
        float 每级 = 道宝Config.Get羁绊每级数值(羁绊Type);
        if (激活)
        {
            等级或成员.text = "Lv. " + 道宝Config.Get羁绊Level(羁绊Type);
            效果.text = 属性名 + "  +" + 百分比(道宝Config.Get羁绊当前加成(羁绊Type)) + "%";
        }
        else
        {
            等级或成员.text = 多语言Config.Get多语言(773) + " " + 已解锁数 + " / " + 成员总数;
            效果.text = 属性名 + "  <size=16>" + 多语言Config.Get多语言(767) + "</size> +" + 百分比(每级) + "%";
        }

        已激活组.SetActive(激活);
        未激活组.SetActive(!激活);
    }

    /// <summary>整数值去掉小数点，否则保留一位。</summary>
    public static string 百分比(float v)
    {
        return Mathf.Approximately(v, Mathf.Round(v)) ? Mathf.RoundToInt(v).ToString() : v.ToString("0.#");
    }
}
