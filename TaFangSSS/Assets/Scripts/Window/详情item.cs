using System;
using TMPro;
using UnityEngine;

public class 详情item : MonoBehaviour
{
    public GameObject 分隔线;
    public GameObject 印章;
    public TextMeshProUGUI 序号;
    public TextMeshProUGUI 标题;
    public TextMeshProUGUI info;

    // 版式常量，与美术「09_详情窗口」坐标一致
    private const float 文本左 = 51f;
    private const float 文本宽 = 983f;
    private const float 标题上 = 27f;
    private const float 印章上 = 19f;
    private const float 标题正文间距 = 18f;
    private const float 下间距 = 21f;

    private static readonly string 中文数字 = "零一二三四五六七八九";

    private bool 排版中;

    private void OnEnable()
    {
        刷新分隔线();
    }

    public void SetItem(详情Config.详情条目 条目)
    {
        if (条目 == null)
        {
            印章.SetActive(false);
            标题.text = string.Empty;
            info.text = string.Empty;
        }
        else
        {
            印章.SetActive(条目.序号 > 0);
            序号.text = 转中文数字(条目.序号);
            标题.text = 条目.标题 ?? string.Empty;
            info.text = 条目.Info ?? string.Empty;
        }
        刷新分隔线();
        排版();
    }

    private void 刷新分隔线()
    {
        if (分隔线 != null)
        {
            分隔线.SetActive(transform.GetSiblingIndex() > 0);
        }
    }

    /// <summary>按固定文本宽度直接算标题与正文尺寸，避开嵌套布局组的首帧计算问题。</summary>
    private void 排版()
    {
        if (排版中) return;
        排版中 = true;
        try
        {
            float 标题高 = 0f;
            if (标题 != null && !string.IsNullOrEmpty(标题.text))
            {
                标题高 = 标题.GetPreferredValues(标题.text, 文本宽, 0f).y;
                标题.rectTransform.sizeDelta = new Vector2(文本宽, 标题高);
            }
            if (标题 != null)
            {
                贴左上(标题.rectTransform, 文本左, 标题上);
            }

            float 正文高 = 0f;
            if (info != null)
            {
                正文高 = string.IsNullOrEmpty(info.text) ? 0f : info.GetPreferredValues(info.text, 文本宽, 0f).y;
                info.rectTransform.sizeDelta = new Vector2(文本宽, 正文高);
                贴左上(info.rectTransform, 文本左, 标题上 + 标题高 + 标题正文间距);
            }

            if (分隔线 != null)
            {
                var 线 = (RectTransform)分隔线.transform;
                线.anchorMin = new Vector2(0f, 1f);
                线.anchorMax = new Vector2(1f, 1f);
                线.pivot = new Vector2(0f, 1f);
                线.anchoredPosition = Vector2.zero;
                线.sizeDelta = new Vector2(0f, 1f);
            }

            if (印章 != null)
            {
                var 印 = (RectTransform)印章.transform;
                贴左上(印, 0f, 印章上);
                印.sizeDelta = new Vector2(38f, 41f);
            }

            var 自身 = (RectTransform)transform;
            自身.sizeDelta = new Vector2(自身.sizeDelta.x, 标题上 + 标题高 + 标题正文间距 + 正文高 + 下间距);
        }
        finally
        {
            排版中 = false;
        }
    }

    private static void 贴左上(RectTransform rect, float x, float y)
    {
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(x, -y);
    }

    private static string 转中文数字(int 数字)
    {
        if (数字 <= 0) return string.Empty;
        if (数字 < 10) return 中文数字[数字].ToString();
        if (数字 < 20) return "十" + (数字 % 10 == 0 ? string.Empty : 中文数字[数字 % 10].ToString());
        if (数字 < 100) return 中文数字[数字 / 10] + "十" + (数字 % 10 == 0 ? string.Empty : 中文数字[数字 % 10].ToString());
        return 数字.ToString();
    }
}
