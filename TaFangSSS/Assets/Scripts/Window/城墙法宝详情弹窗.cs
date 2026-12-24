using System;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 城墙法宝详情弹窗 : MonoBehaviour
{
    public Button maskButton;
    public Button ExitButton;

    public RectTransform bg;
    public Image 弹窗底板;
    public RectTransform 法宝画卷;

    public Image 品质框;
    public Image image;
    public TextMeshProUGUI name;
    public TextMeshProUGUI level;
    public Image 品质标签;
    public TextMeshProUGUI 品质字;
    public TextMeshProUGUI desc;

    public TextMeshProUGUI 效果info;
    public TextMeshProUGUI 效果无;
    public GameObject 效果tip;
    public TextMeshProUGUI 升级奖励;
    public GameObject 升级信息;
    public GameObject 升级信息Content;
    public TextMeshProUGUI 升级计数;

    [NonSerialized] public 城墙道具Type 城墙道具Type;

    public void Show()
    {
        QualityType quality = 城墙Config.城墙道具QualityDic[城墙道具Type];
        品质框.sprite = 城墙资源.品质框(quality);
        image.sprite = ResourcesConfig.Get城墙Sprite(城墙道具Type);
        name.text = 城墙Config.多语言城墙道具名Dic[城墙道具Type];
        level.text = "Lv. " + PlayerData.S.城墙道具等级Dic[城墙道具Type];
        品质标签.sprite = 城墙资源.品质标签(quality);
        品质字.text = 多语言Config.Get多语言(城墙资源.品质Key(quality));
        品质字.colorGradientPreset = ResourcesConfig.Get品质TMP(quality);
        desc.text = 城墙Config.多语言城墙道具介绍Dic[城墙道具Type];
        升级奖励.text = 多语言Config.Get多语言(325) + $"<color=green>{城墙Config.城墙道具升级奖励Dic[quality]}</color>%" + 多语言Config.Get多语言(759);

        bool 有升级信息 = quality >= QualityType.宙品;
        效果info.gameObject.SetActive(有升级信息);
        效果无.gameObject.SetActive(!有升级信息);
        效果无.text = "无";
        效果tip.SetActive(有升级信息);
        升级信息.SetActive(有升级信息);
        设置高度(有升级信息);

        if (有升级信息)
        {
            效果info.text = 城墙Config.多语言城墙道具属性Info[城墙Config.城墙道具属性Dic[城墙道具Type]];

            foreach (Transform item in 升级信息Content.transform)
            {
                Destroy(item.gameObject);
            }

            int 已达成 = 0;
            for (int i = 0; i < 城墙Config.城墙道具升级List.Count; i++)
            {
                var item = Instantiate<GameObject>(Resources.Load<GameObject>("Prefabs/Window/城墙道具升级信息item"), 升级信息Content.transform)
                    .GetComponent<城墙道具升级信息item>();
                item.城墙道具Type = 城墙道具Type;
                item.解锁level = 城墙Config.城墙道具升级List[i];
                item.SetItem();
                if (PlayerData.S.城墙道具等级Dic[城墙道具Type] >= item.解锁level)
                {
                    已达成++;
                }
            }
            升级计数.text = 已达成 + " / " + 城墙Config.城墙道具升级List.Count;
        }
    }

    private void OnEnable()
    {
        Show();
    }

    /// <summary>天品/宇品没有升级信息，弹窗截短到升级奖励底下面一点，并保持垂直居中。</summary>
    private void 设置高度(bool 有升级信息)
    {
        float 高 = 有升级信息 ? 890f : 541f;
        bg.sizeDelta = new Vector2(bg.sizeDelta.x, 高);
        bg.anchoredPosition = new Vector2(bg.anchoredPosition.x, -(1080f - 高) * 0.5f);
        弹窗底板.rectTransform.sizeDelta = new Vector2(670f, 高 - 3f);
        法宝画卷.sizeDelta = new Vector2(法宝画卷.sizeDelta.x, 高 - 93f);
    }

    private void Start()
    {
        maskButton.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });
        ExitButton.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });
    }
}
