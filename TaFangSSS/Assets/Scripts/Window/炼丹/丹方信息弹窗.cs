using System;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 丹方信息弹窗 : MonoBehaviour
{
    public Image bg;
    public Image icon;
    public TextMeshProUGUI name;
    public TextMeshProUGUI 品质; // 显示炼丹等级要求
    public TextMeshProUGUI desc;
    [NonSerialized] public 丹药Type 丹药Type;
    [NonSerialized] public int 阶数 = 1;

    public void SetItem()
    {
        QualityType 丹方品质 = 丹药Config.Get丹方品质(阶数);
        bg.sprite = ResourcesConfig.Get道具背景框SpriteByQuality(丹方品质);
        // 丹方icon：按阶数取
        icon.sprite = ResourcesConfig.Get丹方icon(丹药Type, 阶数);
        name.text = $"{丹药Config.Get多语言丹方名(丹药Type)}·{多语言Config.Get多语言阶数(阶数)}";
        品质.text = $"{多语言Config.Get多语言(128)}Lv{丹药Config.Get炼丹等级要求(丹药Type, 阶数)}";
        desc.text = 丹药Config.多语言丹方DescDic[丹药Type];
        适配描述高度();
    }

    // 弹窗高度随描述文字行数变化：描述多则加长，描述少则缩短
    private void 适配描述高度()
    {
        desc.ForceMeshUpdate();
        float 描述高 = Mathf.Max(最低描述高, Mathf.Ceil(desc.preferredHeight) + 2f);
        var 描述Rect = (RectTransform)desc.transform;
        描述Rect.sizeDelta = new Vector2(描述Rect.sizeDelta.x, 描述高);
        ((RectTransform)transform).sizeDelta = new Vector2(弹窗宽, 描述顶部 + 描述高 + 底部留白);
    }

    private const float 弹窗宽 = 461f;
    private const float 描述顶部 = 148f;
    private const float 底部留白 = 17f;
    private const float 最低描述高 = 40f;

    // 保证弹窗完整显示在父级（Canvas）范围内，避免贴边超出界面
    private void LateUpdate()
    {
        TipBoundsClamp.Clamp((RectTransform)transform);
    }

    /// <summary>切换语言后按当前语言重新取文本</summary>
    public void 切换语言(object[] obj)
    {
        if (丹药Type == 丹药Type.None) return;
        SetItem();
    }

    private void Start()
    {
        ObserverModuleManager.S.RegisterEvent("切换语言", 切换语言);
    }

    private void OnDestroy()
    {
        ObserverModuleManager.S.UnRegisterEvent("切换语言", 切换语言);
    }
}
