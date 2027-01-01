using System;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 装备信息弹窗 : MonoBehaviour
{
    public Image bg;                       // 图片/bg，品质背景框
    public Image icon;      
    public TextMeshProUGUI 阶数;
    // 图片/icon
    public TextMeshProUGUI name;
    public TextMeshProUGUI 类型count;       // 装备类型
    public TextMeshProUGUI info;
    public 装备属性Item[] 属性;             // 依次：挖掘速度、固定收益、挖宝速度、成长速度
    public TextMeshProUGUI 粉尘;

    [NonSerialized] public 矿工装备 矿工装备;
    // 对比栏：用于算属性差值、显示「类型 | 职业」副标题
    [NonSerialized] public 矿工装备 对比装备;
    [NonSerialized] public 矿工 所属矿工;

    public void SetItem()
    {
        if (矿工装备 == null || 矿工装备.矿工装备Type == 矿工装备Type.None)
        {
            gameObject.SetActive(false);
            return;
        }

        string 类型名 = 当前装备item.Get多语言矿工装备Type(矿工装备.矿工装备Type);
        string 阶数名 = 多语言Config.Get多语言阶数(矿工装备.阶数);
        string 品质名 = 灵矿场Config.Get多语言品质显示名(矿工装备.QualityType);

        if (阶数 != null) 阶数.text = 阶数名;
        if (bg != null) bg.sprite = ResourcesConfig.Get灵植背包格子(矿工装备.QualityType);
        if (icon != null) icon.sprite = ResourcesConfig.Get矿工装备Sprite(矿工装备.矿工装备Type, 矿工装备.阶数);
        if (name != null) name.text = 灵矿场Config.Get多语言装备名称(矿工装备.矿工装备Type, 矿工装备.阶数);
        if (类型count != null)
        {
            // 对比栏副标题为「类型 | 职业」，单窗口仍是「阶数 · 类型 · 品质」
            string 职业名 = 所属矿工 != null && 所属矿工.矿工类型 != 矿工类型.None
                ? 灵矿场Config.多语言矿工类型string[所属矿工.矿工类型]
                : null;
            类型count.text = string.IsNullOrEmpty(职业名)
                ? 阶数名 + " · " + 类型名 + " · " + 品质名
                : 类型名 + "  |  " + 职业名;
        }
        if (info != null) info.text = 灵矿场Config.Get多语言装备介绍(矿工装备.矿工装备Type, 矿工装备.阶数);
        Set属性();
        if (粉尘 != null)
            粉尘.text = "<color=#A9762F>" + PlayerData.S.格式化数字(
                灵矿场Config.Get装备分解粉尘(矿工装备.阶数, 矿工装备.QualityType)) + "</color> " + 多语言Config.Get多语言(199);
    }

    private void Set属性()
    {
        四维属性 四维 = 矿工装备.基础四维 ?? new 四维属性();
        四维属性 对比 = 对比装备 != null ? 对比装备.基础四维 : null;
        float[] 基础 = Get属性基础值();
        float[] 上限 = Get属性上限();

        if (属性 == null || 属性.Length < 4) return;

        // 数组按新美术的视觉顺序：挖掘速度 / 挖矿时间 / 成长速度 / 固定收益
        属性[0].SetItem(多语言Config.Get多语言(194), 四维.挖掘速度, 矿工装备.挖掘速度无暇, 基础[0], 上限[0], 矿工装备.QualityType,
            对比 != null ? 对比.挖掘速度 : (float?)null);
        属性[1].SetItem(多语言Config.Get多语言(197), 四维.挖宝时间, 矿工装备.挖宝时间无暇, 基础[2], 上限[2], 矿工装备.QualityType,
            对比 != null ? 对比.挖宝时间 : (float?)null);
        属性[2].SetItem(多语言Config.Get多语言(196), 四维.成长速度, 矿工装备.成长速度无暇, 基础[3], 上限[3], 矿工装备.QualityType,
            对比 != null ? 对比.成长速度 : (float?)null);
        属性[3].SetItem(多语言Config.Get多语言(195), 四维.固定收益, 矿工装备.固定收益无暇, 基础[1], 上限[1], 矿工装备.QualityType,
            对比 != null ? 对比.固定收益 : (float?)null);
    }

    // 同阶同品质、未触发无暇时的属性下限，用于区间左端数值
    private float[] Get属性基础值()
    {
        int 阶数 = Mathf.Clamp(矿工装备.阶数, 1, 10);
        四维属性 配置 = 灵矿场Config.装备四维属性[阶数];

        return new float[]
        {
            配置.挖掘速度,
            配置.固定收益,
            配置.挖宝时间,
            配置.成长速度,
        };
    }

    // 同阶同品质、未触发无暇时的属性上限，用于进度条比例
    private float[] Get属性上限()
    {
        int 阶数 = Mathf.Clamp(矿工装备.阶数, 1, 10);
        四维属性 配置 = 灵矿场Config.装备四维属性[阶数];
        int 索引 = Get品质索引(矿工装备.QualityType);
        float 随机上限 = 灵矿场Config.装备随机最大区间;

        return new float[]
        {
            配置.挖掘速度 * 随机上限 *灵矿场Config.品质倍率[索引],
            配置.固定收益 * 随机上限 *灵矿场Config.品质倍率[索引],
            配置.挖宝时间 * 随机上限 *灵矿场Config.品质倍率[索引],
            配置.成长速度 * 随机上限 *灵矿场Config.品质倍率[索引],
        };
    }

    private static int Get品质索引(QualityType qualityType)
    {
        switch (qualityType)
        {
            case QualityType.地品:
                return 1;
            case QualityType.宇品:
                return 2;
            case QualityType.洪品:
                return 3;
            case QualityType.荒品:
                return 4;
            default:
                return 0;
        }
    }
}
