using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 升级材料item : MonoBehaviour
{
    public Image icon;
    public TextMeshProUGUI name;
    public TextMeshProUGUI countText;
    [NonSerialized] public 升级材料Type 升级材料Type;
    [NonSerialized] public float count;

    public void SetItem()
    {
        countText.text = PlayerData.S.格式化数字(count);
        switch (升级材料Type)
        {
            case 升级材料Type.灵石:
                name.text = 多语言Config.Get多语言(37);
                icon.sprite = ResourcesConfig.灵石;
                break;
            case 升级材料Type.矿石:
                name.text = 多语言Config.Get多语言(606);
                icon.sprite = ResourcesConfig.矿石;
                break;
            case 升级材料Type.玄铁:
                name.text = 多语言Config.Get多语言(607);
                icon.sprite = ResourcesConfig.玄铁;
                break;
            case 升级材料Type.玉髓:
                name.text = 多语言Config.Get多语言(608);
                icon.sprite = ResourcesConfig.玉髓;
                break;
        }
    }
}
