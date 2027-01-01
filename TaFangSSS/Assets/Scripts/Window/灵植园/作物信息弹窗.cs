using System;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 作物信息弹窗：展示收获物的图标、名称、类型、用途说明、好感度、服用次数与服用效果。
/// 版式与肥料/种子弹窗一致（标签行 + 动态高度）。
/// </summary>
public class 作物信息弹窗 : MonoBehaviour
{
    public Image 图标;
    public TextMeshProUGUI 名称;
    public TextMeshProUGUI 类型;
    public TextMeshProUGUI 描述;

    public RectTransform 分隔线;
    public RectTransform 行区;
    public RectTransform 行模板;

    public TextMeshProUGUI tip1;
    public TextMeshProUGUI tip2;

    [NonSerialized] public 灵植Type 灵植Tyep;
    [NonSerialized] public bool 是否变异;
    [NonSerialized] public bool 显示Tip = true;

    private readonly List<(string 标签, string 数值)> 行数据 = new List<(string, string)>();

    /// <summary>
    /// 打开弹窗
    /// </summary>
    /// <param name="type">灵植类型</param>
    /// <param name="是否变异">是否为变异收获物（影响图标与服用次数统计）</param>
    public void 打开(灵植Type type, bool 是否变异 = false)
    {
        灵植Tyep = type;
        this.是否变异 = 是否变异;
        gameObject.SetActive(true);
        SetItem();
    }

    private void OnEnable()
    {
        if (灵植Tyep != 灵植Type.None) SetItem();
    }

    public void SetItem()
    {
        if (灵植Tyep == 灵植Type.None) return;

        QualityType 品质 = 灵植园Config.灵植品质Dic[灵植Tyep];

        // 图标
        图标.sprite = 是否变异
            ? ResourcesConfig.Get灵植变异收获Sprite(灵植Tyep)
            : ResourcesConfig.Get灵植收获Sprite(灵植Tyep);

        // 名称 + 品质色
        名称.text = (是否变异 ? 多语言Config.Get多语言(148) + "·" : "") + 灵植园Config.多语言灵植名[灵植Tyep];
        名称.colorGradientPreset = ResourcesConfig.Get品质TMP(品质);

        类型.text = 多语言Config.Get多语言(141);
        描述.text = 多语言Config.Get多语言(944) + "\n" + 多语言Config.Get多语言(945);

        tip1.gameObject.SetActive(显示Tip);
        tip2.gameObject.SetActive(显示Tip);
        tip1.text = 多语言Config.Get多语言(146);
        tip2.text = 多语言Config.Get多语言(147);

        行数据.Clear();
        行数据.Add((多语言Config.Get多语言(143), 灵植园Config.灵植赠送好感度Dic.TryGetValue(灵植Tyep, out float 好感) ? 好感.ToString("0.##") : "0"));

        var 次数Dic = 是否变异 ? PlayerData.S.变异服用次数Dic : PlayerData.S.普通服用次数Dic;
        int 已服用 = 次数Dic != null && 次数Dic.TryGetValue(灵植Tyep, out int c) ? c : 0;
        行数据.Add((多语言Config.Get多语言(144), 已服用.ToString()));

        string 效果 = 种子信息弹窗.获取服用多语言效果文本(灵植Tyep);
        行数据.Add((多语言Config.Get多语言(145), 种子信息弹窗.染色数值(效果)));

        信息弹窗排版.排版((RectTransform)transform, 描述, 分隔线, 行区, 行模板, 行数据);
    }
}
