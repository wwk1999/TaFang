using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 服用辅助丹药弹窗 : MonoBehaviour
{
    public Button maskButton;
    public Image bg;
    public Image icon;
    public TextMeshProUGUI name;
    public TextMeshProUGUI 数量;

    public Slider 数量Slider;
    public Button 服用按钮;
    public Button 关闭Button;
    private int count = 1;

    [NonSerialized] public 丹药Type 丹药Type;
    [NonSerialized] public QualityType QualityType;
    [NonSerialized] public int 阶段 = 1;

    /// <summary>该类型辅助丹药是否仍在生效（任何品质任何阶数，生效期间不可再次服用）</summary>
    private bool 已服用过()
    {
        for (int i = 1; i <= 8; i++)
        {
            for (int j = 1; j <= PlayerData.Get丹药最高阶段((QualityType)i); j++)
            {
                if (PlayerData.S.Get辅助丹药Buff(丹药Type, (QualityType)i, j) > 0)
                {
                    return true;
                }
            }
        }
        return false;
    }

    private void Start()
    {
        服用按钮.onClick.AddListener(() =>
        {
            // 生效期间不可再次服用：该类型任何品质任何阶数仍有剩余时间即拦截
            if (已服用过())
            {
                ObserverModuleManager.S.SendEvent("SendUIToast", "已经服用过{0}了", 丹药Config.丹药名Dic[丹药Type]);
                return;
            }
            int 库存 = PlayerData.S.Get丹药数量(丹药Type, QualityType, 阶段);
            if (库存 < count)
            {
                ObserverModuleManager.S.SendEvent("SendUIToast", "丹药数量不足");
                return;
            }
            // 叠加效果时间：1 颗 = 1 道年，在当前剩余时间基础上累加
            int 当前剩余 = PlayerData.S.Get辅助丹药Buff(丹药Type, QualityType, 阶段);
            PlayerData.S.Set辅助丹药Buff(丹药Type, QualityType, 当前剩余 + count, 阶段);
            PlayerData.S.Set丹药数量(丹药Type, QualityType, 库存 - count, 阶段);
            ObserverModuleManager.S.SendEvent("SendUIToast", "服用成功");
            ObserverModuleManager.S.SendEvent("刷新背包");
            ObserverModuleManager.S.SendEvent("刷新主页Buff");
            gameObject.SetActive(false);
        });
        maskButton.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });
        if (关闭Button != null)
        {
            关闭Button.onClick.AddListener(() =>
            {
                gameObject.SetActive(false);
            });
        }
        数量Slider.wholeNumbers = true;
        数量Slider.minValue = 1;
        数量Slider.onValueChanged.AddListener(OnSliderValueChanged);
    }

    private void OnEnable()
    {
        int 库存 = PlayerData.S.Get丹药数量(丹药Type, QualityType, 阶段);
        数量Slider.wholeNumbers = true;
        数量Slider.minValue = 1;
        // 库存为 0 时兜底为 1，避免 min>max 导致滑条异常；点击服用时会校验数量不足
        数量Slider.maxValue = Mathf.Max(1, 库存);
        数量Slider.value = 1;
        count = 1;
        数量.text = "1";
    }

    void OnSliderValueChanged(float value)
    {
        count = Mathf.RoundToInt(value);
        数量.text = count.ToString();
    }

    public void SetItem()
    {
        count = 1;
        数量.text = "1";
        bg.sprite = ResourcesConfig.Get道具背景框SpriteByQuality(QualityType);
        icon.sprite = ResourcesConfig.Get丹药icon(丹药Type, 阶段);
        name.text = 多语言Config.Get多语言阶数(阶段)+"·"+丹药Config.Get多语言丹药名(丹药Type);
        name.colorGradientPreset = ResourcesConfig.Get品质TMP(QualityType);
    }
}
