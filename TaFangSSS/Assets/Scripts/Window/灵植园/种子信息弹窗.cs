using System;
using System.Collections.Generic;
using System.Text;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 种子/收获物信息弹窗：点击种子或收获物时展示基础属性与服用信息
/// </summary>
public class 种子信息弹窗 : MonoBehaviour
{

    public Image 图标;
    public TextMeshProUGUI 名称;

    public TextMeshProUGUI 生长时间;
    public TextMeshProUGUI 预计产量;
    public TextMeshProUGUI 收获青石;
    public TextMeshProUGUI 收获经验;
    public TextMeshProUGUI 服用次数;
    public TextMeshProUGUI 服用效果;

    [NonSerialized] public 灵植Type 灵植Tyep;
    [NonSerialized] public bool 是否变异;
    [NonSerialized] public bool 是否种子;

   

    /// <summary>
    /// 打开弹窗
    /// </summary>
    /// <param name="type">灵植类型</param>
    /// <param name="是否变异">是否为变异收获物（影响图标与服用次数统计）</param>
    /// <param name="是否种子">是否为种子（影响图标）</param>
    public void 打开(灵植Type type, bool 是否变异 = false, bool 是否种子 = true)
    {
        灵植Tyep = type;
        this.是否变异 = 是否变异;
        this.是否种子 = 是否种子;
        gameObject.SetActive(true);
        SetItem();
    }

    private void 关闭()
    {
        gameObject.SetActive(false);
    }

    public void SetItem()
    {
        QualityType 品质 = 灵植园Config.灵植品质Dic[灵植Tyep];

        // 图标
        if (是否种子)
        {
            图标.sprite = ResourcesConfig.Get灵植种子Sprite(灵植Tyep);
        }
        else if (是否变异)
        {
            图标.sprite = ResourcesConfig.Get灵植变异收获Sprite(灵植Tyep);
        }
        else
        {
            图标.sprite = ResourcesConfig.Get灵植收获Sprite(灵植Tyep);
        }

        // 名称 + 品质色
        名称.text = (是否变异 ? $"{多语言Config.Get多语言(148)}·" : "") + 灵植园Config.多语言灵植名[灵植Tyep];
        名称.colorGradientPreset = ResourcesConfig.Get品质TMP(品质);

        // 基础属性
        生长时间.text = 灵植园Config.灵植成熟时间Dic[灵植Tyep].ToString("F0") + 多语言Config.Get多语言(187);
        预计产量.text = 灵植园Config.灵植产量Dic[灵植Tyep].ToString("F0");
        收获青石.text = 灵植园Config.灵植收获青石Dic[灵植Tyep].ToString("F0");
        收获经验.text = 灵植园Config.灵植收获经验Dic[灵植Tyep].ToString("F0");

        // 服用次数（普通/变异各自独立计数）
        var 次数Dic = 是否变异 ? PlayerData.S.变异服用次数Dic : PlayerData.S.普通服用次数Dic;
        int 已服用 = 次数Dic != null && 次数Dic.TryGetValue(灵植Tyep, out int c) ? c : 0;
        服用次数.text = 已服用 + " / " + 灵植园Config.最大服用次数;

        // 服用效果：取该灵植的所有非零效果，按"名称 +X%"拼接展示
        服用效果.text = 获取服用多语言效果文本(灵植Tyep);
        适配高度();
    }

    // 弹窗高度随服用效果的行数变化
    private void 适配高度()
    {
        float 顶部 = 排布文本(服用效果, 312f);
        ((RectTransform)transform).sizeDelta = new Vector2(弹窗宽, 顶部 + 底部留白);
    }

    // 按实际行数排布多行文字，返回其底部偏移
    private float 排布文本(TextMeshProUGUI 文本, float 顶部)
    {
        文本.ForceMeshUpdate();
        float 高 = Mathf.Max(20f, Mathf.Ceil(文本.preferredHeight) + 2f);
        var rect = (RectTransform)文本.transform;
        rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, -顶部);
        rect.sizeDelta = new Vector2(文本宽, 高);
        return 顶部 + 高;
    }

    // 保证弹窗完整显示在父级（Canvas）范围内，避免贴边超出界面
    private void LateUpdate()
    {
        TipBoundsClamp.Clamp((RectTransform)transform);
    }

    private const float 弹窗宽 = 461f;
    private const float 文本宽 = 296f;
    private const float 底部留白 = 17f;

    private static readonly Dictionary<string, 语言Key> 灵植效果名多语言Dic = new Dictionary<string, 语言Key>()
    {
        { "城墙生命值", new 语言Key(){ 简体中文="城墙生命值", 繁体中文="城牆生命值", 英文="Wall HP", 日文="城壁HP", 韩文="성벽 생명력", 泰文="พลังชีวิตกำแพง" } },
        { "城墙防御", new 语言Key(){ 简体中文="城墙防御", 繁体中文="城牆防禦", 英文="Wall DEF", 日文="城壁防御", 韩文="성벽 방어", 泰文="พลังป้องกันกำแพง" } },
        { "暴击率", new 语言Key(){ 简体中文="暴击率", 繁体中文="暴擊率", 英文="Crit Rate", 日文="会心率", 韩文="치명타율", 泰文="อัตราคริติคอล" } },
        { "暴击伤害", new 语言Key(){ 简体中文="暴击伤害", 繁体中文="暴擊傷害", 英文="Crit DMG", 日文="会心ダメージ", 韩文="치명타 피해", 泰文="ความเสียหายคริติคอล" } },
        { "最终伤害", new 语言Key(){ 简体中文="最终伤害", 繁体中文="最終傷害", 英文="Final DMG", 日文="最終ダメージ", 韩文="최종 피해", 泰文="ความเสียหายสุดท้าย" } },
        { "战士伤害", new 语言Key(){ 简体中文="战士伤害", 繁体中文="戰士傷害", 英文="Warrior DMG", 日文="戦士ダメージ", 韩文="전사 피해", 泰文="ความเสียหายนักรบ" } },
        { "射手伤害", new 语言Key(){ 简体中文="射手伤害", 繁体中文="射手傷害", 英文="Archer DMG", 日文="射手ダメージ", 韩文="사수 피해", 泰文="ความเสียหายนักธนู" } },
        { "控制伤害", new 语言Key(){ 简体中文="控制伤害", 繁体中文="控制傷害", 英文="Control DMG", 日文="制御ダメージ", 韩文="제어 피해", 泰文="ความเสียหายควบคุม" } },
        { "法师伤害", new 语言Key(){ 简体中文="法师伤害", 繁体中文="法師傷害", 英文="Mage DMG", 日文="法師ダメージ", 韩文="법사 피해", 泰文="ความเสียหายจอมเวท" } },
        { "黑暗伤害", new 语言Key(){ 简体中文="黑暗伤害", 繁体中文="黑暗傷害", 英文="Dark DMG", 日文="闇ダメージ", 韩文="암흑 피해", 泰文="ความเสียหายมืด" } },
        { "火焰伤害", new 语言Key(){ 简体中文="火焰伤害", 繁体中文="火焰傷害", 英文="Fire DMG", 日文="火炎ダメージ", 韩文="화염 피해", 泰文="ความเสียหายไฟ" } },
        { "雷电伤害", new 语言Key(){ 简体中文="雷电伤害", 繁体中文="雷電傷害", 英文="Lightning DMG", 日文="雷ダメージ", 韩文="번개 피해", 泰文="ความเสียหายสายฟ้า" } },
        { "物理伤害", new 语言Key(){ 简体中文="物理伤害", 繁体中文="物理傷害", 英文="Physical DMG", 日文="物理ダメージ", 韩文="물리 피해", 泰文="ความเสียหายกาย" } },
        { "冰霜伤害", new 语言Key(){ 简体中文="冰霜伤害", 繁体中文="冰霜傷害", 英文="Frost DMG", 日文="氷霜ダメージ", 韩文="빙상 피해", 泰文="ความเสียหายน้ำแข็ง" } },
        { "职业伤害", new 语言Key(){ 简体中文="职业伤害", 繁体中文="職業傷害", 英文="Class DMG", 日文="職業ダメージ", 韩文="직업 피해", 泰文="ความเสียหายอาชีพ" } },
        { "元素伤害", new 语言Key(){ 简体中文="元素伤害", 繁体中文="元素傷害", 英文="Elemental DMG", 日文="元素ダメージ", 韩文="원소 피해", 泰文="ความเสียหายธาตุ" } },
        { "掉宝率", new 语言Key(){ 简体中文="掉宝率", 繁体中文="掉寶率", 英文="Drop Rate", 日文="ドロップ率", 韩文="드롭률", 泰文="อัตราดรอป" } },
        { "灵气增幅", new 语言Key(){ 简体中文="灵魂增幅", 繁体中文="靈魂增幅", 英文="Soul Bonus", 日文="魂の増幅", 韩文="영혼 증폭", 泰文="โบนัสวิญญาณ" } },
        { "功德增幅", new 语言Key(){ 简体中文="功德增幅", 繁体中文="功德增幅", 英文="Merit Bonus", 日文="功徳増幅", 韩文="공덕 증폭", 泰文="โบนัสบุญบารมี" } },
        { "跟脚", new 语言Key(){ 简体中文="跟脚", 繁体中文="跟腳", 英文="Aptitude", 日文="跟脚", 韩文="근골", 泰文="รากฐาน" } },
        { "真灵", new 语言Key(){ 简体中文="真灵", 繁体中文="真靈", 英文="True Spirit", 日文="真霊", 韩文="진령", 泰文="วิญญาณแท้" } },
        { "时间流速", new 语言Key(){ 简体中文="时间流速", 繁体中文="時間流速", 英文="Time Flow", 日文="時間流速", 韩文="시간 흐름", 泰文="ความเร็วเวลา" } },
        { "修炼速度", new 语言Key(){ 简体中文="修炼速度", 繁体中文="修煉速度", 英文="Cultivation Speed", 日文="修行速度", 韩文="수련 속도", 泰文="ความเร็วบำเพ็ญ" } },
        { "无", new 语言Key(){ 简体中文="无", 繁体中文="無", 英文="None", 日文="なし", 韩文="없음", 泰文="ไม่มี" } },
    };

    private static string 取多语言(语言Key key)
    {
        if (key == null) return "";
        switch (PlayerData.S.当前语言)
        {
            case 语言Type.繁体中文: return key.繁体中文;
            case 语言Type.英文: return key.英文;
            case 语言Type.日文: return key.日文;
            case 语言Type.韩文: return key.韩文;
            case 语言Type.泰文: return key.泰文;
            default: return key.简体中文;
        }
    }

    private static string 多语言效果名(string 中文名)
    {
        return 灵植效果名多语言Dic.TryGetValue(中文名, out var key) ? 取多语言(key) : 中文名;
    }

    public static string 获取服用多语言效果文本(灵植Type type)
    {
        if (!灵植园Config.灵植效果.TryGetValue(type, out 灵植效果 效果) || 效果 == null)
        {
            return 多语言效果名("无");
        }

        var 列表 = new List<(string 名, float 值)>
        {
            ("城墙生命值", 效果.城墙生命值),
            ("城墙防御", 效果.城墙防御),
            ("暴击率", 效果.暴击率),
            ("暴击伤害", 效果.暴击伤害),
            ("最终伤害", 效果.最终伤害),
            ("战士伤害", 效果.战士伤害),
            ("射手伤害", 效果.射手伤害),
            ("控制伤害", 效果.控制伤害),
            ("法师伤害", 效果.法师伤害),
            ("黑暗伤害", 效果.黑暗伤害),
            ("火焰伤害", 效果.火焰伤害),
            ("雷电伤害", 效果.雷电伤害),
            ("物理伤害", 效果.物理伤害),
            ("冰霜伤害", 效果.冰霜伤害),
            ("职业伤害", 效果.职业伤害),
            ("元素伤害", 效果.元素伤害),
            ("掉宝率", 效果.掉宝率),
            ("灵气增幅", 效果.灵气增幅),
            ("功德增幅", 效果.功德增幅),
            ("跟脚", 效果.跟脚),
            ("真灵", 效果.真灵),
            ("时间流速", 效果.时间流速),
            ("修炼速度", 效果.修炼速度),
        };

        var sb = new StringBuilder();
        foreach (var item in 列表)
        {
            if (Mathf.Abs(item.值) > 0.0001f)
            {
                string 符号 = item.值 >= 0 ? "+" : "";
                sb.AppendLine($"{多语言效果名(item.名)} {符号}{item.值:0.##}%");
            }
        }

        return sb.Length > 0 ? sb.ToString().TrimEnd() : 多语言效果名("无");
    }

    public static string 获取服用效果文本(灵植Type type)
    {
        if (!灵植园Config.灵植效果.TryGetValue(type, out 灵植效果 效果) || 效果 == null)
        {
            return "无";
        }

        // 字段显示名（与灵植效果类字段一一对应）
        var 列表 = new List<(string 名, float 值)>
        {
            ("城墙生命值", 效果.城墙生命值),
            ("城墙防御", 效果.城墙防御),
            ("暴击率", 效果.暴击率),
            ("暴击伤害", 效果.暴击伤害),
            ("最终伤害", 效果.最终伤害),
            ("战士伤害", 效果.战士伤害),
            ("射手伤害", 效果.射手伤害),
            ("控制伤害", 效果.控制伤害),
            ("法师伤害", 效果.法师伤害),
            ("黑暗伤害", 效果.黑暗伤害),
            ("火焰伤害", 效果.火焰伤害),
            ("雷电伤害", 效果.雷电伤害),
            ("物理伤害", 效果.物理伤害),
            ("冰霜伤害", 效果.冰霜伤害),
            ("职业伤害", 效果.职业伤害),
            ("元素伤害", 效果.元素伤害),
            ("掉宝率", 效果.掉宝率),
            ("灵气增幅", 效果.灵气增幅),
            ("功德增幅", 效果.功德增幅),
            ("跟脚", 效果.跟脚),
            ("真灵", 效果.真灵),
            ("时间流速", 效果.时间流速),
            ("修炼速度", 效果.修炼速度),
        };

        var sb = new StringBuilder();
        foreach (var item in 列表)
        {
            if (Mathf.Abs(item.值) > 0.0001f)
            {
                string 符号 = item.值 >= 0 ? "+" : "";
                sb.AppendLine($"{item.名} {符号}{item.值:0.##}%");
            }
        }

        return sb.Length > 0 ? sb.ToString().TrimEnd() : "无";
    }
}
