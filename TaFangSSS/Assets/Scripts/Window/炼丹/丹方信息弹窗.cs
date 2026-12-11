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
