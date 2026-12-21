using Config;
using UnityEngine;
using UnityEngine.UI;

/// <summary>洞天秘境的敌人/掉落方格：底 + 图标槽 + 边，按品质切换八品切图</summary>
public class 洞天方格槽 : MonoBehaviour
{
    public Image 底;
    public Image 边;
    public RectTransform 图标槽;
    // 索引 0~7 对应 黄、玄、地、天、宇、宙、洪、荒
    public Sprite[] 底s;
    public Sprite[] 边s;

    public void SetQuality(QualityType qualityType)
    {
        int 品序 = Mathf.Clamp((int)qualityType - 1, 0, 7);
        底.sprite = 底s[品序];
        边.sprite = 边s[品序];
    }
}
