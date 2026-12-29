using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 功法信息弹窗 : MonoBehaviour
{
    public Image bg;
    public Image icon;
    public TextMeshProUGUI name;
    public TextMeshProUGUI 职业;
    public TextMeshProUGUI info;
    public TextMeshProUGUI 基础属性;
    public TextMeshProUGUI 每重加成;
    [NonSerialized] public 功法Type 功法Type;

    // 保证弹窗完整显示在父级（Canvas）范围内
    private void LateUpdate()
    {
        TipBoundsClamp.Clamp((RectTransform)transform);
    }

    public void SetItem()
    {
        bg.sprite = ResourcesConfig.Get道具背景框SpriteByQuality(功法Config.功法TypeQualityDic[功法Type]);
        icon.sprite = ResourcesConfig.Get功法Sprite(功法Type);
        name.text = 功法Config.Get多语言功法名(功法Type);
        name.colorGradientPreset = ResourcesConfig.Get品质TMP(功法Config.功法TypeQualityDic[功法Type]);
        职业.text = HeroConfig.Get多语言职业(功法Config.功法职业Dic[功法Type]);
        info.text = 功法Config.多语言功法介绍Dic[功法Type];
        基础属性.text = 功法Config.Get多语言功法基础属性String(功法Type);
        ZhiYeType zhiYeType = 功法Config.功法职业Dic[功法Type];
        float 最终伤害 = 功法Config.功法升级最终伤害奖励Dic[功法Config.功法TypeQualityDic[功法Type]] ;
        float 辅助值 = 功法Config.辅助功法升级奖励Dic[功法Config.功法TypeQualityDic[功法Type]] ;
        if (zhiYeType == ZhiYeType.辅助)
        {
            每重加成.text = $"{多语言Config.Get多语言(152)}+<color=#40564C>{辅助值}%</color>";
        }
        else
        {
            每重加成.text = $"{多语言Config.Get多语言(153)}+<color=#40564C>{最终伤害}%</color>";
        }

        适配高度();
    }

    // 弹窗高度随介绍文字行数变化，底部按键提示随之下沉
    private void 适配高度()
    {
        info.ForceMeshUpdate();
        float 介绍高 = Mathf.Max(44f, Mathf.Ceil(info.preferredHeight) + 2f);
        ((RectTransform)info.transform).sizeDelta = new Vector2(296f, 介绍高);

        float 总高 = 168f + 介绍高;
        Transform 提示 = transform.Find("右键提示");
        if (提示 != null)
        {
            var 提示Rect = (RectTransform)提示;
            提示Rect.anchoredPosition = new Vector2(提示Rect.anchoredPosition.x, -(总高 + 4f));
            总高 += 4f + 提示Rect.sizeDelta.y + 6f;
        }
        else
        {
            总高 += 9f;
        }
        ((RectTransform)transform).sizeDelta = new Vector2(461f, 总高);
    }
}

