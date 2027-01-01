using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>
/// 灵植园悬停信息弹窗的通用排版：描述按实际行数撑高、标签行按内容撑高、底栏贴底，
/// 整张卡片高度随内容动态变化。
/// </summary>
public static class 信息弹窗排版
{
    /// <summary>整窗缩放：美术给的参考尺寸 × 该系数即实际拼装尺寸。</summary>
    public const float 缩放 = 0.7f;

    public const float 弹窗宽 = 646f * 缩放;
    public const float 内容左 = 37f * 缩放;
    public const float 内容宽 = 572f * 缩放;
    public const float 描述顶 = 190f * 缩放;
    public const float 分隔线上距 = 24f * 缩放;
    public const float 行区上距 = 22f * 缩放;
    public const float 行最小高 = 66f * 缩放;
    public const float 行间距 = 12f * 缩放;
    public const float 行区下留白 = 26f * 缩放;
    public const float 底栏高 = 82f * 缩放;
    public const float 底栏距底 = 10f * 缩放;

    const float 标签左 = 26f * 缩放;
    const float 标签宽 = 220f * 缩放;
    const float 数值宽 = 300f * 缩放;
    const float 数值左 = 246f * 缩放;

    /// <summary>整窗排版：描述 → 分隔线 → 标签行 → 底栏，最后把根节点高度撑到内容高度。</summary>
    public static void 排版(RectTransform 根, TextMeshProUGUI 描述, RectTransform 分隔线, RectTransform 行区,
        RectTransform 行模板, IList<(string 标签, string 数值)> 行数据)
    {
        float 描述底 = 排描述(描述, 描述顶);

        float 线Y = 描述底 + 分隔线上距;
        分隔线.anchoredPosition = new Vector2(内容左, -线Y);
        分隔线.sizeDelta = new Vector2(内容宽, 2f);

        float 行区顶 = 线Y + 行区上距;
        行区.anchoredPosition = new Vector2(内容左, -行区顶);

        int 需要 = 行数据 != null ? 行数据.Count : 0;
        int 已有 = 行区.childCount - 1; // 0 号是模板
        float 游标 = 0f;
        float 上次高 = 行最小高;
        for (int i = 0; i < 需要; i++)
        {
            RectTransform 行 = 取行(行区, 行模板, i);
            行.gameObject.SetActive(true);
            上次高 = 设行(行, 行数据[i].标签, 行数据[i].数值, 游标);
            游标 += 上次高 + 行间距;
        }
        for (int i = 需要; i < 已有; i++)
        {
            行区.GetChild(i + 1).gameObject.SetActive(false);
        }

        float 行区高 = 需要 > 0 ? 游标 - 行间距 : 0f;
        行区.sizeDelta = new Vector2(内容宽, 行区高);

        float 卡高 = 行区顶 + 行区高 + 行区下留白 + 底栏高 + 底栏距底;
        根.sizeDelta = new Vector2(弹窗宽, Mathf.Max(卡高, 300f));
    }

    /// <summary>按宽度重新测量多行文字高度。</summary>
    public static float 测量高(TextMeshProUGUI 文本, float 宽)
    {
        var rect = 文本.rectTransform;
        rect.sizeDelta = new Vector2(宽, rect.sizeDelta.y);
        文本.enableWordWrapping = true;
        文本.ForceMeshUpdate();
        return Mathf.Max(文本.fontSize + 8f, Mathf.Ceil(文本.preferredHeight) + 2f);
    }

    static float 排描述(TextMeshProUGUI 描述, float 顶)
    {
        if (描述 == null) return 顶 - 40f;

        bool 空 = string.IsNullOrEmpty(描述.text);
        描述.gameObject.SetActive(!空);
        if (空) return 顶 - 40f;

        float 高 = 测量高(描述, 内容宽);
        var rect = 描述.rectTransform;
        rect.anchoredPosition = new Vector2(内容左, -顶);
        rect.sizeDelta = new Vector2(内容宽, 高);
        return 顶 + 高;
    }

    static RectTransform 取行(RectTransform 行区, RectTransform 行模板, int 序号)
    {
        int 子序号 = 序号 + 1;
        if (子序号 < 行区.childCount) return (RectTransform)行区.GetChild(子序号);

        var 行 = Object.Instantiate(行模板, 行区);
        行.name = "行" + 序号;
        return 行;
    }

    static float 设行(RectTransform 行, string 标签, string 数值, float 顶)
    {
        var 标签文本 = 行.Find("标签")?.GetComponent<TextMeshProUGUI>();
        var 数值文本 = 行.Find("数值")?.GetComponent<TextMeshProUGUI>();
        if (标签文本 == null || 数值文本 == null) return 行最小高;

        标签文本.text = 标签 ?? "";
        数值文本.text = 数值 ?? "";

        float 数值高 = 测量高(数值文本, 数值宽);
        float 高 = Mathf.Max(行最小高, 数值高 + 22f * 缩放);

        行.anchoredPosition = new Vector2(0f, -顶);
        行.sizeDelta = new Vector2(内容宽, 高);

        摆单行(标签文本, 标签左, 标签宽, 高, TextAlignmentOptions.MidlineLeft);
        摆单行(数值文本, 数值左, 数值宽, 高, TextAlignmentOptions.MidlineRight);
        return 高;
    }

    static void 摆单行(TextMeshProUGUI 文本, float 左, float 宽, float 高, TextAlignmentOptions 对齐)
    {
        var rect = 文本.rectTransform;
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 0.5f);
        rect.anchoredPosition = new Vector2(左, -高 * 0.5f);
        rect.sizeDelta = new Vector2(宽, 高);
        文本.alignment = 对齐;
    }
}
