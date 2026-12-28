using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 肥料item : MonoBehaviour
{
    public Button bg;
    public Image icon;
    public Image 品级签;
    public TextMeshProUGUI 品级字;
    public TextMeshProUGUI name;
    public TextMeshProUGUI count;
    [NonSerialized] public 肥料Type 肥料Tyep;
    [NonSerialized] public QualityType QualityType;

    private void Start()
    {
        bg.onClick.AddListener(() =>
        {
            if (PlayerData.S.一键施肥)
            {
                对所有灵植施肥();
                return;
            }

            HeroWindowController.S.当前选择肥料 = 肥料Tyep;
            HeroWindowController.S.当前选择肥料品质 = QualityType;
            HeroWindowController.S.是否铲除 = false;
            HeroWindowController.设置光标(icon.sprite);
            GetComponentInParent<肥料窗口>()?.gameObject.SetActive(false);
        });
    }

    // 一键施肥：给所有可施肥的灵植各施一次本肥料，同类型只施一次
    private void 对所有灵植施肥()
    {
        int 需求 = 0;
        foreach (var 土地 in PlayerData.S.灵植土地列表.Values)
        {
            if (可施肥(土地)) 需求++;
        }

        if (需求 == 0)
        {
            ObserverModuleManager.S.SendEvent("SendUIToast", "没有可施肥的灵植");
            GetComponentInParent<肥料窗口>()?.gameObject.SetActive(false);
            return;
        }

        int 库存 = PlayerData.S.Get肥料数量(肥料Tyep, QualityType);
        int 施放 = Mathf.Min(库存, 需求);
        if (施放 > 0)
        {
            int 已施 = 0;
            foreach (var 土地 in PlayerData.S.灵植土地列表.Values)
            {
                if (已施 >= 施放) break;
                if (!可施肥(土地)) continue;
                施加肥料(土地);
                已施++;
            }
            PlayerData.S.Set肥料数量(肥料Tyep, QualityType, 库存 - 施放);
            PlayerData.S.任务完成字典[任务Type.施一次肥] = true;
            ObserverModuleManager.S.SendEvent("刷新任务栏");
        }

        ObserverModuleManager.S.SendEvent("刷新灵植园");

        if (库存 < 需求)
        {
            ObserverModuleManager.S.SendEvent("SendUIToast", "肥料不足");
        }

    }

    private bool 可施肥(土地 土地)
    {
        if (土地.灵植Type == 灵植Type.None) return false;
        if (土地.植物成长阶段Type != 植物成长阶段Type.播种) return false;
        switch (肥料Tyep)
        {
            case 肥料Type.提速: return 土地.提速肥料 == QualityType.None;
            case 肥料Type.增产: return 土地.增产肥料 == QualityType.None;
            case 肥料Type.异化: return 土地.异化肥料 == QualityType.None;
            case 肥料Type.延时: return 土地.延时肥料 == QualityType.None;
        }
        return false;
    }

    private void 施加肥料(土地 土地)
    {
        switch (肥料Tyep)
        {
            case 肥料Type.提速: 土地.提速肥料 = QualityType; break;
            case 肥料Type.增产: 土地.增产肥料 = QualityType; break;
            case 肥料Type.异化: 土地.异化肥料 = QualityType; break;
            case 肥料Type.延时:
                土地.延时肥料 = QualityType;
                土地.所需time *= 1 + 灵植园Config.延时肥料数值[QualityType];
                break;
        }
    }

    public void SetItem()
    {
        bg.image.sprite = 灵植园新图.品质底格(QualityType);
        品级签.sprite = 灵植园新图.品级签(QualityType);
        品级字.text = 灵植园新图.品级字(QualityType);
        icon.sprite = ResourcesConfig.Get肥料Icon(肥料Tyep, QualityType);
        name.text = 灵植园Config.多语言肥料名[肥料Tyep];
        count.text = PlayerData.S.Get肥料数量(肥料Tyep, QualityType).ToString();
    }
}
