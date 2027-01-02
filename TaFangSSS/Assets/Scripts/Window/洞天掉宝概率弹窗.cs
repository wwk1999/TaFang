using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 洞天掉宝概率弹窗 : MonoBehaviour
{
    public TextMeshProUGUI 当前掉宝率Count;
    public GameObject Content;
    public Button 关闭Button;
    public Button maskButton;

    private void Start()
    {
        关闭Button.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });
        maskButton.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });
    }

    private void OnEnable()
    {
        Show();
    }

    public void Show()
    {
        // 体质/丹药/混沌虚空等来源已合并到总掉宝率，这里直接显示合计加成百分比
        当前掉宝率Count.text = ((属性config.总掉宝率 - 1f) * 100f).ToString("F1") + "%";
        foreach (Transform child in Content.transform)
        {
            Destroy(child.gameObject);
        }

        int 显示序号 = 0;
        var 概率表 = 灵物突破Config.灵物基础掉落概率Dic[LevelConfig.当前洞天QualityType];
        for (int i = 0; i < 概率表.Count; i++)
        {
            if (概率表[i] == 0) continue;
            var 行 = ((GameObject)Instantiate(Resources.Load("Prefabs/Window/洞天概率行"), Content.transform))
                .GetComponent<洞天概率行>();
            行.SetItem((QualityType)(i + 1),
                Math.Min(100, 概率表[i] * 属性config.总掉宝率 * 灵物突破Config.灵物掉落倍率[PlayerData.S.当前轮回境界]),
                显示序号 % 2 == 0);
            显示序号++;
        }
    }
}
