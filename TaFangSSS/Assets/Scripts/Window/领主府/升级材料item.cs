using System;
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

    // 持有够用是青绿，不够是印红
    const string 够用色 = "#157561";
    const string 不足色 = "#9B492F";

    public void SetItem()
    {
        float 持有 = 0;
        switch (升级材料Type)
        {
            case 升级材料Type.灵石:
                name.text = 多语言Config.Get多语言(37);
                icon.sprite = ResourcesConfig.领主府材料灵石;
                持有 = PlayerData.S.PropListDic[PropType.灵石];
                break;
            case 升级材料Type.矿石:
                name.text = 多语言Config.Get多语言(40);
                icon.sprite = ResourcesConfig.领主府材料矿石;
                持有 = PlayerData.S.PropListDic[PropType.矿石];
                break;
            case 升级材料Type.玄铁:
                name.text = 多语言Config.Get多语言(39);
                icon.sprite = ResourcesConfig.领主府材料玄铁;
                持有 = PlayerData.S.PropListDic[PropType.玄铁];
                break;
            case 升级材料Type.玉髓:
                name.text = 多语言Config.Get多语言(38);
                icon.sprite = ResourcesConfig.领主府材料玉髓;
                持有 = PlayerData.S.PropListDic[PropType.玉髓];
                break;
        }
        icon.rectTransform.sizeDelta = icon.sprite != null
            ? new Vector2(icon.sprite.rect.width, icon.sprite.rect.height)
            : icon.rectTransform.sizeDelta;

        // 一行里同时显示「持有 / 所需」，持有数按是否够用染色
        var 色 = 持有 >= count ? 够用色 : 不足色;
        countText.text = "<color=" + 色 + ">" + PlayerData.S.格式化数字(持有) + "</color> / " +
                         PlayerData.S.格式化数字(count);
    }
}
