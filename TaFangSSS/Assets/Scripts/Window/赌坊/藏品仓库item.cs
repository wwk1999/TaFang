using System;
using System.Collections.Generic;
using System.Reflection;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 藏品仓库item : MonoBehaviour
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
    public TextMeshProUGUI Count;

    public Image bg;

    [NonSerialized] public 藏品Type 藏品Type;

    /// <summary>每类藏品的静态展示内容（名称/灵气/效果/尺寸/图标），只需构建一次，
    /// 避免每次打开仓库都重复查表、反射与数字格式化</summary>
    private sealed class 展示数据
    {
        public string 名称;
        public string 灵气值;
        public string 效果;
        public string 尺寸文本;
        public string 尺寸Key;
        public QualityType 品质;
        public Sprite 图标;
    }

    private static readonly Dictionary<藏品Type, 展示数据> 展示缓存 = new Dictionary<藏品Type, 展示数据>();
    private static FieldInfo[] 效果字段缓存;

    private static string 获取尺寸文本(藏品尺寸Type size)
    {
        return size.ToString().Replace("C", "").Replace("x", "X");
    }
    
    private void 自动查找引用()
    {
        if (icon == null) icon = 找<Transform>("icon");
        if (name == null) name = 找<TextMeshProUGUI>("name");
        if (灵气 == null) 灵气 = 找<TextMeshProUGUI>("灵气");
        if (效果text == null) 效果text = 找<TextMeshProUGUI>("效果text");
        if (效果Count == null) 效果Count = 找<TextMeshProUGUI>("效果Count");
        if (轮廓text == null) 轮廓text = 找<TextMeshProUGUI>("轮廓text");
        if (轮廓Count == null) 轮廓Count = 找<TextMeshProUGUI>("轮廓Count");
    }

    private T 找<T>(string childName) where T : Component
    {
        Transform t = transform.Find("bg/" + childName);
        if (t == null) t = transform.Find(childName);
        return t != null ? t.GetComponent<T>() : null;
    }

    public void SetItem(藏品Type type)
    {
        自动查找引用();
        藏品Type = type;

        if (!展示缓存.TryGetValue(type, out 展示数据 数据))
        {
            数据 = 构建展示数据(type);
            if (数据 != null) 展示缓存[type] = 数据;
        }
        if (数据 == null) return;

        if (bg != null) bg.sprite = ResourcesConfig.Get灵植背包格子(数据.品质);
        if (Count != null) Count.text = PlayerData.S.藏品仓库Dic.TryGetValue(type, out int 数量) ? 数量.ToString() : "0";

        // 名称
        if (name != null) name.text = 数据.名称;

        // 价格（灵气）
        if (灵气 != null) 灵气.text = 数据.灵气值;

        // 效果文本
        if (效果text != null) 效果text.text = "效果:";
        if (效果Count != null) 效果Count.text = 数据.效果;

        // 轮廓（尺寸）
        if (轮廓text != null) 轮廓text.text = "轮廓:";
        if (轮廓Count != null) 轮廓Count.text = 数据.尺寸文本;

        // 根据尺寸显示对应icon子物体，其余隐藏
        刷新尺寸icon(数据.尺寸Key, 数据.图标);
    }

    private static 展示数据 构建展示数据(藏品Type type)
    {
        if (!赌坊Config.藏品配置.TryGetValue(type, out 藏品配置 config)) return null;

        float 价格 = 赌坊Config.藏品价格Dic.TryGetValue(type, out float p) ? p : 0f;
        return new 展示数据
        {
            名称 = config.name,
            灵气值 = PlayerData.S.格式化数字(价格),
            效果 = 获取效果文本(config.效果),
            尺寸文本 = 获取尺寸文本(config.藏品尺寸Type),
            尺寸Key = config.藏品尺寸Type.ToString().Replace("C", "").Replace("x", ""),
            品质 = config.QualityType,
            图标 = ResourcesConfig.Get藏品Sprite(type),
        };
    }
    
    private static string 获取效果文本(藏品效果 effect)
    {
        if (effect == null) return string.Empty;
        if (效果字段缓存 == null)
        {
            效果字段缓存 = typeof(藏品效果).GetFields(BindingFlags.Public | BindingFlags.Instance);
        }
        foreach (FieldInfo f in 效果字段缓存)
        {
            float v = (float)f.GetValue(effect);
            if (Mathf.Abs(v) > 0.0001f)
            {
                return $"{f.Name}+{v}%";
            }
        }
        return "无";
    }
    
    private void 刷新尺寸icon(string sizeKey, Sprite 图标)
    {
        if (icon == null) return;

        // 尺寸key：C1x2 → "12"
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
            if (img != null) img.sprite = 图标;
        }
    }

}
