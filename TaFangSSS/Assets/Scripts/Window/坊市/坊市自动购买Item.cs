using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 坊市自动购买Item : MonoBehaviour
{
    public Button btn;
    public TextMeshProUGUI text;
    [NonSerialized] public 法器Type 法器Type;
    [NonSerialized] public 丹药Type 丹药Type;
    [NonSerialized] public 丹药Type 丹方Type;
    [NonSerialized] public 仙石Type 仙石Type;

    private void Start()
    {
        btn.onClick.AddListener(() =>
        {
            if (丹药Type != 丹药Type.None)
            {
                PlayerData.S.坊市自动购买丹药配置1[丹药Type] = !PlayerData.S.坊市自动购买丹药配置1[丹药Type];
            }
            if (丹方Type != 丹药Type.None)
            {
                PlayerData.S.坊市自动购买丹方配置1[丹药Type] = !PlayerData.S.坊市自动购买丹方配置1[丹药Type];
            }
            
            if (法器Type != 法器Type.None)
            {
                PlayerData.S.坊市自动购买法器配置[法器Type] = !PlayerData.S.坊市自动购买法器配置[法器Type];
            }
            
            if (仙石Type != 仙石Type.None)
            {
                PlayerData.S.坊市自动购买仙石配置[仙石Type] = !PlayerData.S.坊市自动购买仙石配置[仙石Type];
            }
            SetItem();
        });
    }

    public void SetItem()
    {
        if (法器Type != 法器Type.None)
        {
            if (PlayerData.S.坊市自动购买法器配置[法器Type])
            {
                btn.image.sprite = ResourcesConfig.toggle亮;
            }
            else
            {
                btn.image.sprite = ResourcesConfig.toggle暗;
            }

            text.text = 法器Type.ToString();
        }
        
        if (仙石Type != 仙石Type.None)
        {
            if (PlayerData.S.坊市自动购买仙石配置[仙石Type])
            {
                btn.image.sprite = ResourcesConfig.toggle亮;
            }
            else
            {
                btn.image.sprite = ResourcesConfig.toggle暗;
            }
            text.text = 仙石Config.仙石名Dic[仙石Type];
        }
        
        if (丹药Type != 丹药Type.None)
        {
            if (PlayerData.S.坊市自动购买丹药配置1[丹药Type])
            {
                btn.image.sprite = ResourcesConfig.toggle亮;
            }
            else
            {
                btn.image.sprite = ResourcesConfig.toggle暗;
            }
            text.text =丹药Config.丹药名Dic[丹药Type];
        }
        if (丹方Type != 丹药Type.None)
        {
            // 丹方自动购买只按Type维度（丹方无品质概念）
            if (PlayerData.S.坊市自动购买丹方配置1.TryGetValue(丹方Type, out bool value) && value)
            {
                btn.image.sprite = ResourcesConfig.toggle亮;
            }
            else
            {
                btn.image.sprite = ResourcesConfig.toggle暗;
            }
            text.text = 丹药Config.丹方名Dic[丹方Type];
        }
    }
}
