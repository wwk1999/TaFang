using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 灵植商店item : MonoBehaviour
{
    public GameObject mask;
    public TextMeshProUGUI 解锁等级;
    public Button bg;
    public TextMeshProUGUI name;
    public TextMeshProUGUI count;
    public Image icon;
    public Image 品级签;
    public TextMeshProUGUI 品级字;
    public Image 价格底;
    public Image 价格青石;
    public Image 选中框;
    public Image 选中角标;
    [NonSerialized] public 灵植Type 灵植Type;
    [NonSerialized] public 肥料Type 肥料Type;
    [NonSerialized] public QualityType quality;
    [NonSerialized] public float 单价;

    private void Start()
    {
        bg.onClick.AddListener(() =>
        {
            var 窗口 = GetComponentInParent<灵植商店窗口>();
            if (窗口 != null) 窗口.选择(this);
        });
    }

    public void SetItem()
    {
        if (灵植Type != 灵植Type.None)
        {
            mask.gameObject.SetActive(灵植园Config.灵植解锁等级Dic[灵植Type]>PlayerData.S.灵植园等级);
            解锁等级.text = 灵植园Config.灵植解锁等级Dic[灵植Type] + "级解锁";
            设置品质(灵植园Config.灵植品质Dic[灵植Type]);
            name.text = 灵植园Config.多语言灵植名[灵植Type];
            单价 = 灵植园Config.灵植价格Dic[灵植Type];
            count.text = 单价.ToString();
            icon.sprite = ResourcesConfig.Get灵植种子Sprite(灵植Type);
            icon.transform.localScale = new Vector3(1.5f, 1.5f, 1f);
        }
        else
        {
            mask.gameObject.SetActive(false);
            设置品质(quality);
            name.text = 灵植园Config.多语言肥料名[肥料Type];
            单价 = 灵植园Config.Get肥料价格(肥料Type,quality);
            count.text = 单价.ToString();
            icon.sprite = ResourcesConfig.Get肥料Icon(肥料Type,quality);
            icon.transform.localScale = new Vector3(1f, 1f, 1f);
        }
    }

    /// <summary>被商店窗口选中时高亮：选中框 + 右下角标</summary>
    public void Set选中(bool 选中)
    {
        选中框.gameObject.SetActive(选中);
        选中角标.gameObject.SetActive(选中);
    }

    private void 设置品质(QualityType 品质)
    {
        bg.image.sprite = 灵植园新图.品质底格(品质);
        品级签.sprite = 灵植园新图.品级签(品质);
        品级字.text = 灵植园新图.品级字(品质);
    }
}
