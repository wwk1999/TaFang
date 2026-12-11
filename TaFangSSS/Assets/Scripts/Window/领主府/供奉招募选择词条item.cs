using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 供奉招募选择词条item : MonoBehaviour
{
    public Button bg;
    public TextMeshProUGUI name;
    [NonSerialized] public 供奉特性Type 供奉特性Type;
    [NonSerialized]public bool 可交互=false;

    public void SetItem()
    {
        name.text = 道场Config.多语言供奉特性名Dic[供奉特性Type];
    }

    private void Start()
    {
        bg.onClick.AddListener(() =>
        {
            if (!可交互) return;
            if (PlayerData.S.供奉招募词条List.Count >= 4)
            {
                ObserverModuleManager.S.SendEvent("SendUIToast","最多4条矿工词条");
                return;
            }
            PlayerData.S.供奉招募词条List.Add(供奉特性Type);
            ObserverModuleManager.S.SendEvent("刷新供奉招募界面");
        });
    }
}
