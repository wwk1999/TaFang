using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum 坊市道具类型
{
    None,
    法器,
    仙石,
    丹药,
    丹方,
}
public class 坊市item : MonoBehaviour
{
    public TextMeshProUGUI 标签text;

    public TextMeshProUGUI name;
    public Image icon;
    public Image bg;
    public Image iconBg;
    public TextMeshProUGUI desc;
    public Button 购买Button;
    public TextMeshProUGUI 价格;
    public GameObject 售空;
    // 新美术：购买按钮有「可购金色 172x51」和「禁用 164x43」两态
    public Image 按钮底;
    [NonSerialized] public 法器Type 法器Type;
    [NonSerialized] public 仙石Type 仙石Type;
    [NonSerialized] public 丹药Type 丹药Type;
    [NonSerialized] public 丹药Type 丹方Type;
    [NonSerialized] public QualityType QualityType;
    [NonSerialized] public int 阶数;
    [NonSerialized] public bool 是否被购买 = false;
    [NonSerialized] public int index = 0;

    public void Start()
    {
        购买Button.onClick.AddListener(() =>
        {
            if (法器Type != 法器Type.None)
            {
                var 价格value = 坊市Config.Get法器价格(阶数) ;
                if (PlayerData.S.PropListDic[PropType.灵石] < 价格value)
                {
                    ObserverModuleManager.S.SendEvent("SendUIToast", "灵气不足");
                    return;
                }

                PlayerData.S.PropListDic[PropType.灵石] -= 价格value;
                法器 法器 = 法器Config.Get坊市法器(法器Type, QualityType, 阶数);
                PlayerData.S.法器列表.Add(法器);
                ObserverModuleManager.S.SendEvent("SendUIToast", "购买成功");
                PlayerData.S.坊市物品列表[index].是否被购买 = true;
                是否被购买 = true;
                设置购买状态(true, false);
                PlayerData.S.任务完成字典[任务Type.坊市购买物品] = true;
                ObserverModuleManager.S.SendEvent("刷新任务栏");

            }

            if (仙石Type != 仙石Type.None)
            {
                var 价格value = 坊市Config.Get仙石价格(阶数, QualityType) ;
                if (PlayerData.S.PropListDic[PropType.灵石] < 价格value)
                {
                    ObserverModuleManager.S.SendEvent("SendUIToast", "灵石不足");
                    return;
                }

                PlayerData.S.PropListDic[PropType.灵石] -= 价格value;
                仙石 仙石 = 仙石Config.Get坊市仙石(仙石Type, QualityType, 阶数);
                PlayerData.S.仙石列表.Add(仙石);
                ObserverModuleManager.S.SendEvent("SendUIToast", "购买成功");

                PlayerData.S.坊市物品列表[index].是否被购买 = true;
                是否被购买 = true;
                设置购买状态(true, false);
                PlayerData.S.任务完成字典[任务Type.坊市购买物品] = true;
                ObserverModuleManager.S.SendEvent("刷新任务栏");

            }

            if (丹药Type != 丹药Type.None)
            {
                float 价格value = 坊市Config.Get丹药阶数价格(丹药Type, 阶数, QualityType) ;
                if (PlayerData.S.PropListDic[PropType.灵石] < 价格value)
                {
                    ObserverModuleManager.S.SendEvent("SendUIToast", "灵石不足");
                    return;
                }

                PlayerData.S.PropListDic[PropType.灵石] -= 价格value;
                PlayerData.S.Set丹药数量(丹药Type, QualityType, PlayerData.S.Get丹药数量(丹药Type, QualityType, 阶数) + 1, 阶数);
                ObserverModuleManager.S.SendEvent("SendUIToast", "购买成功");

                PlayerData.S.坊市物品列表[index].是否被购买 = true;
                是否被购买 = true;
                设置购买状态(true, false);
                PlayerData.S.任务完成字典[任务Type.坊市购买物品] = true;
                ObserverModuleManager.S.SendEvent("刷新任务栏");

            }

            if (丹方Type != 丹药Type.None)
            {
                float 价格value = 坊市Config.Get丹方阶数价格(丹方Type, 阶数) ;
                if (PlayerData.S.PropListDic[PropType.灵石] < 价格value)
                {
                    ObserverModuleManager.S.SendEvent("SendUIToast", "灵石不足");
                    return;
                }

                PlayerData.S.PropListDic[PropType.灵石] -= 价格value;
                PlayerData.S.Set丹方数量(丹方Type, 阶数, PlayerData.S.Get丹方数量(丹方Type, 阶数) + 1);
                ObserverModuleManager.S.SendEvent("SendUIToast", "购买成功");

                PlayerData.S.坊市物品列表[index].是否被购买 = true;
                是否被购买 = true;
                设置购买状态(true, false);
                PlayerData.S.任务完成字典[任务Type.坊市购买物品] = true;
                ObserverModuleManager.S.SendEvent("刷新任务栏");

            }
        });
    }

    public void SetItem()
    {
        bool 已购 = 是否被购买;
        bool 已拥有 = false;
        if (法器Type != 法器Type.None)
        {
            name.text = 法器Config.Get法器Name(法器Type, 阶数);
            name.colorGradientPreset = ResourcesConfig.Get品质TMP(QualityType);
            icon.sprite = ResourcesConfig.Get法器Sprite(法器Type, 阶数);
            iconBg.sprite = ResourcesConfig.Get道具背景框SpriteByQuality(QualityType);
            desc.text = 法器Config.多语言法器descDic[法器Type];
            价格.text = PlayerData.S.格式化数字(坊市Config.Get法器价格(阶数) );
        }

        if (仙石Type != 仙石Type.None)
        {
            name.text = 仙石Config.Get多语言仙石Name(仙石Type);
            name.colorGradientPreset = ResourcesConfig.Get品质TMP(QualityType);
            icon.sprite = ResourcesConfig.Get仙石Sprite(仙石Type, 阶数);
            iconBg.sprite = ResourcesConfig.Get道具背景框SpriteByQuality(QualityType);
            desc.text = 仙石Config.仙石多语言DescDic[仙石Type];
            价格.text = PlayerData.S.格式化数字(坊市Config.Get仙石价格(阶数, QualityType) );
        }

        if (丹药Type != 丹药Type.None)
        {
            name.text = $"{丹药Config.丹药名Dic[丹药Type]}·{阶数}阶";
            name.colorGradientPreset = ResourcesConfig.Get品质TMP(QualityType);
            icon.sprite = ResourcesConfig.Get丹药icon(丹药Type, 阶数);
            iconBg.sprite = ResourcesConfig.Get道具背景框SpriteByQuality(QualityType);
            desc.text = 丹药Config.Get多语言丹药Desc(丹药Type, QualityType,阶数);
            价格.text = PlayerData.S.格式化数字(坊市Config.Get丹药阶数价格(丹药Type, 阶数, QualityType) );
        }

        if (丹方Type != 丹药Type.None)
        {
            if (PlayerData.S.Get丹方解锁(丹方Type, 阶数) || PlayerData.S.Get丹方数量(丹方Type, 阶数) > 0)
            {
                已拥有 = true;
            }
            QualityType 丹方品质 = 丹药Config.Get丹方品质(阶数);
            name.text = $"{丹药Config.丹方名Dic[丹方Type]}·{阶数}阶";
            name.colorGradientPreset = ResourcesConfig.Get品质TMP(丹方品质);
            icon.sprite = ResourcesConfig.Get丹方icon(丹方Type, 阶数); // 丹方icon按阶数取
            iconBg.sprite = ResourcesConfig.Get道具背景框SpriteByQuality(丹方品质);
            desc.text = 丹药Config.多语言丹方DescDic[丹方Type];
            价格.text = PlayerData.S.格式化数字(坊市Config.Get丹方阶数价格(丹方Type, 阶数) );
        }

        设置购买状态(已购, 已拥有);
    }

    // 已购买/已拥有：显示竖标签、按钮切禁用底并禁用点击
    private void 设置购买状态(bool 已购, bool 已拥有)
    {
        bool 不可购 = 已购 || 已拥有;
        售空.SetActive(不可购);
        if (不可购) 标签text.text = 已购 ? "已购买" : "已拥有";

        if (按钮底 != null)
        {
            var rt = 按钮底.rectTransform;
            var 目标图 = 不可购 ? ResourcesConfig.坊市按钮底禁用 : ResourcesConfig.坊市按钮底金色;
            if (目标图 != null) 按钮底.sprite = 目标图;
            rt.sizeDelta = 不可购 ? new Vector2(164, 43) : new Vector2(172, 51);
            rt.anchoredPosition = 不可购 ? Vector2.zero : new Vector2(0, -6);
        }
        if (价格 != null)
            价格.color = 不可购 ? new Color32(110, 120, 107, 255) : new Color32(255, 244, 215, 255);
        购买Button.interactable = !不可购;
    }
}
