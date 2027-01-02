using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>洞天掉宝概率弹窗的一行：隔行详情底 + 品质短签 + 品名 + 分隔细线 + 概率。</summary>
public class 洞天概率行 : MonoBehaviour
{
    public Image 底;
    public Image 短签;
    public TextMeshProUGUI 品名;
    public TextMeshProUGUI 概率;

    /// <summary>按品质刷行内容；有底 控制隔行详情底，由弹窗按显示序号传入。</summary>
    public void SetItem(QualityType 品质, float 概率值, bool 有底)
    {
        底.enabled = 有底;
        短签.sprite = 关卡新图.品质短签(品质);
        品名.text = PropConfig.多语言QualityNameDic[品质];
        概率.text = 概率值.ToString("F1") + "%";
    }
}
