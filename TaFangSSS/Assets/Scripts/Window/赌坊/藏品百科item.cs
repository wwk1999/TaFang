using System;
using System.Reflection;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>藏品百科条目：根据藏品尺寸显示对应尺寸的icon子物体，并展示名称、价格、效果、轮廓</summary>
public class 藏品百科item : MonoBehaviour
{
    [Header("尺寸icon父节点（子物体按尺寸命名，如12=1×2）")]
    public Transform icon;

    [Header("信息文本")]
    public TextMeshProUGUI name;
    public TextMeshProUGUI 灵气;
    public TextMeshProUGUI 效果text;
    public TextMeshProUGUI 效果Count;
    public TextMeshProUGUI 轮廓text;
    public TextMeshProUGUI 轮廓Count;
    public Image bg;

    [NonSerialized] public 藏品Type 藏品Type;

    /// <summary>自动查找子节点引用，避免预制体未在 Inspector 接线</summary>
   

    private T 找<T>(string childName) where T : Component
    {
        Transform t = transform.Find("bg/" + childName);
        if (t == null) t = transform.Find(childName);
        return t != null ? t.GetComponent<T>() : null;
    }

    public void SetItem(藏品Type type)
    {
        if (bg != null && 赌坊Config.藏品配置.TryGetValue(type, out 藏品配置 bg配置))
            bg.sprite = 赌坊新图.藏品条目(bg配置.QualityType);
        藏品Type = type;
        if (!赌坊Config.藏品配置.TryGetValue(type, out 藏品配置 config)) return;

        // 名称
        if (name != null) name.text = 赌坊Config.Get多语言藏品名(type);

        // 价格（灵气）
        if (灵气 != null) 灵气.text = PlayerData.S.格式化数字(赌坊Config.藏品价格Dic[type]);

        // 效果文本
        if (效果text != null) 效果text.text = 多语言Config.Get多语言(155);
        if (效果Count != null) 效果Count.text = 赌坊Config.Get多语言藏品效果文本(config.效果);

        // 轮廓（尺寸）
        if (轮廓text != null) 轮廓text.text = 多语言Config.Get多语言(554);
        if (轮廓Count != null) 轮廓Count.text = 获取尺寸文本(config.藏品尺寸Type);

        // 根据尺寸显示对应icon子物体，其余隐藏
        刷新尺寸icon(config.藏品尺寸Type, type);
    }

    /// <summary>根据藏品尺寸枚举，取"宽x高"文本，如 C2x5 → "2X5"</summary>
    private string 获取尺寸文本(藏品尺寸Type size)
    {
        return size.ToString().Replace("C", "").Replace("x", "X");
    }

    /// <summary>隐藏所有尺寸子物体，只显示与藏品尺寸匹配的那个，并把它的图片设为藏品icon</summary>
    private void 刷新尺寸icon(藏品尺寸Type size, 藏品Type type)
    {
        if (icon == null) return;

        // 尺寸key：C1x2 → "12"
        string sizeKey = size.ToString().Replace("C", "").Replace("x", "");

        Transform target = icon.Find(sizeKey);
        if (target == null)
        {
            // 兼容预制体里把 1×1/2×2/3×3 合并命名为 "112233" 之类的情况
            foreach (Transform child in icon)
            {
                if (child.name.Contains(sizeKey))
                {
                    target = child;
                    break;
                }
            }
        }

        foreach (Transform child in icon)
        {
            child.gameObject.SetActive(false);
        }

        if (target != null)
        {
            target.gameObject.SetActive(true);
            Image img = target.GetComponent<Image>();
            if (img != null)
            {
                img.sprite = ResourcesConfig.Get藏品Sprite(type);
                适配图标(img, (RectTransform)icon);
            }
        }
    }

    /// <summary>按 sprite 的宽高比等比缩放到 icon 范围内并居中。
    /// icon 子节点原本都是同一个 102×108 的方框，而不同尺寸的藏品图宽高比差异很大（1×3、2×4 等），
    /// 直接铺满会被拉伸变形，这里按宽高比取最大内接尺寸；非 1:1 的图内接后偏小，再放大 1.5 倍。</summary>
    private static void 适配图标(Image img, RectTransform 范围)
    {
        if (img == null || 范围 == null) return;

        Sprite sprite = img.sprite;
        if (sprite == null) return;

        Rect 图 = sprite.rect;
        if (图.width <= 0f || 图.height <= 0f) return;

        Vector2 区域 = 范围.rect.size;
        float 缩放 = Mathf.Min(区域.x / 图.width, 区域.y / 图.height);
        // 非 1:1 的图等比内接后长边刚好占满、短边很窄，视觉上过小，按 1.5 倍放大
        if (Mathf.Abs(图.width - 图.height) > 0.5f) 缩放 *= 1.5f;
        Vector2 尺寸 = new Vector2(图.width * 缩放, 图.height * 缩放);

        RectTransform rt = img.rectTransform;
        rt.sizeDelta = 尺寸;
        // 子节点是左上锚点/左上枢轴、相对 icon 原点摆放，这里让适配后的图居中于 icon 范围
        rt.anchoredPosition = new Vector2((区域.x - 尺寸.x) * 0.5f, -(区域.y - 尺寸.y) * 0.5f);
    }
}
