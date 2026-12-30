using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class 藏品仓库种类item : MonoBehaviour
{
    [NonSerialized] public QualityType QualityType;
    public Image 标签背景;
    public TextMeshProUGUI title;
    public GameObject content;

    // 藏品item 预制体缓存：原先每件藏品都 Resources.Load 一次，拥有上百件时开销极大
    private static GameObject 藏品item预制体;

    public void SetItem()
    {
        title.text = PropConfig.多语言QualityNameDic[QualityType]+多语言Config.Get多语言(563);
        foreach (Transform item in content.transform)
        {
            Destroy(item.gameObject);
        }

        if (藏品item预制体 == null)
        {
            藏品item预制体 = Resources.Load<GameObject>("Prefabs/Window/赌坊/藏品仓库item");
        }

        var list = 赌坊Config.品质藏品列表[QualityType];
        if (藏品item预制体 != null)
        {
            foreach (var item in list)
            {
                if (!PlayerData.S.藏品仓库Dic.TryGetValue(item, out int 数量) || 数量 <= 0) continue;

                var 藏品item=Instantiate(藏品item预制体,content.transform).GetComponent<藏品仓库item>();
                if (藏品item == null) continue;
                藏品item.藏品Type = item;
                藏品item.SetItem(item);
            }
        }

        switch (QualityType)
        {
            case QualityType.荒品:
                title.colorGradientPreset = null;
                title.color = new Color32(32, 59, 54, 255);
                标签背景.sprite = 赌坊新图.品级菱形;
                标签背景.color = new Color32(94, 92, 129, 255);
                break;
            case QualityType.洪品:
                title.colorGradientPreset = null;
                title.color = new Color32(32, 59, 54, 255);
                标签背景.sprite = 赌坊新图.品级菱形;
                标签背景.color = new Color32(134, 67, 56, 255);
                break;
            case QualityType.宙品:
                title.colorGradientPreset = null;
                title.color = new Color32(32, 59, 54, 255);
                标签背景.sprite = 赌坊新图.品级菱形;
                标签背景.color = new Color32(151, 92, 120, 255);
                break;
        }
    }
}
