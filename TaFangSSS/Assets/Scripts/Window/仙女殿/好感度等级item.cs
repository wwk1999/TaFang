using System;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 好感度等级item : MonoBehaviour
{
    public Image bg;
    public TextMeshProUGUI 等级Text;
    public TextMeshProUGUI 效果Text;
    public TextMeshProUGUI 数值Text;

    [NonSerialized] public int 等级;
    [NonSerialized] public 仙子属性 属性;
    [NonSerialized] public bool 是否满足等级;

    private static readonly Color32 达成属性色 = new Color32(0x25, 0x40, 0x38, 0xFF);
    private static readonly Color32 达成数值色 = new Color32(0x11, 0x66, 0x57, 0xFF);
    private static readonly Color32 未达成色 = new Color32(0x72, 0x78, 0x71, 0xFF);

    public void SetItem()
    {
        if (bg != null) bg.sprite = 是否满足等级 ? ResourcesConfig.好感加成达成 : ResourcesConfig.好感加成未达成;

        string 描述 = string.Join("、", 阴阳殿Config.Get仙子属性描述(属性));
        string 名称 = 描述;
        string 数值 = string.Empty;
        int 分隔 = 描述.LastIndexOf('+');
        if (分隔 > 0)
        {
            名称 = 描述.Substring(0, 分隔);
            数值 = 描述.Substring(分隔);
        }

        if (等级Text != null) 等级Text.text = 等级 + "级";
        if (效果Text != null) { 效果Text.text = 名称; 效果Text.color = 是否满足等级 ? 达成属性色 : 未达成色; }
        if (数值Text != null) { 数值Text.text = 数值; 数值Text.color = 是否满足等级 ? 达成数值色 : 未达成色; }
        else if (效果Text != null) 效果Text.text = 等级 + "级  " + 描述;
    }
}
