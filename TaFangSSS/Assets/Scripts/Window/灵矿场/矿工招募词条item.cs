using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 矿工招募词条item : MonoBehaviour
{
    public Button bg;
    public TextMeshProUGUI name;
    [NonSerialized] public 矿工词条类型 矿工词条类型;
    [NonSerialized]public bool 可交互=false;

    public void SetItem()
    {
        name.text = 灵矿场Config.多语言矿工词条名[矿工词条类型];
    }

    private void Start()
    {
        bg.onClick.AddListener(() =>
        {
            if (!可交互) return;
            if (PlayerData.S.自动招募矿工词条.Count >= 3)
            {
                ObserverModuleManager.S.SendEvent("SendUIToast","最多3个矿工词条");
                return;
            }
            PlayerData.S.自动招募矿工词条.Add(矿工词条类型);
            ObserverModuleManager.S.SendEvent("添加自动招募矿工词条");
        });
    }
}
