using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 灵药信息弹窗 : MonoBehaviour
{
    [NonSerialized] public 灵药Type 灵药Type;
    [NonSerialized] public QualityType QualityType;
    public Image bg;
    public Image icon;
    public TextMeshProUGUI name;
    public TextMeshProUGUI 品质;

    public void SetItem()
    {
        bg.sprite=ResourcesConfig.Get道具背景框SpriteByQuality(QualityType);
        icon.sprite=ResourcesConfig.Get灵药Icon(灵药Type,QualityType);
        name.text=丹药Config.多语言灵药名Dic[灵药Type];
        品质.text = 多语言Config.Get多语言品质(QualityType);
    }

    // 保证弹窗完整显示在父级（Canvas）范围内
    private void LateUpdate()
    {
        TipBoundsClamp.Clamp((RectTransform)transform);
    }

    /// <summary>切换语言后按当前语言重新取灵药名/品质</summary>
    public void 切换语言(object[] obj)
    {
        if (灵药Type == 灵药Type.None) return;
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

