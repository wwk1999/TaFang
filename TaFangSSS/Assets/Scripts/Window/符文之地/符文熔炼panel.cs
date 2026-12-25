using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class 符文熔炼panel : MonoBehaviour
{
    public GameObject 背包content;
    public Button 左Button;
    public Button 右Button;
    public TextMeshProUGUI 页数Text;
    public 熔炼Item 熔炼Item1;
    public 熔炼Item 熔炼Item2;
    public 熔炼Item 熔炼Item3;
    public 熔炼Item 熔炼Item4;
    public Image 艺术字;
    public TextMeshProUGUI 品质Name;
    public Sprite[] 品质标牌Sprite = new Sprite[8];
    public TextMeshProUGUI name;
    public Image icon;
    
    public GameObject 符文Content;
    public TextMeshProUGUI 符文名;
    public TextMeshProUGUI 符文效果;
    public TextMeshProUGUI 符文数值;
    public Button 熔炼Button;
    [NonSerialized]public int 页数num = 1;

    public void Show()
    {
        Show背包();
        Show右panel();
    }
    public int Get最大页数()
    {
        // 融合符文不参与熔炼，不计入页数
        int count = 0;
        for (int q = 1; q <= 8; q++)
        {
            foreach (var item in PlayerData.S.Get符文List((QualityType)q))
            {
                if (item.融合) continue;
                count++;
            }
        }
        return Mathf.Max(1, Mathf.CeilToInt(count / 48f));
    }
    
    public void Show背包()
    {
        foreach (Transform item in 背包content.transform)
        {
            Destroy(item.gameObject);
        }
        int 最大页数 = Get最大页数();
        if (页数num > 最大页数) 页数num = 最大页数;
        if (页数num < 1) 页数num = 1;
        页数Text.text = 页数num.ToString();
        List<List<符文>> 符文Lists = new List<List<符文>>()
        {
            PlayerData.S.符文荒品List,
            PlayerData.S.符文洪品List,
            PlayerData.S.符文宙品List,
            PlayerData.S.符文宇品List,
            PlayerData.S.符文天品List,
            PlayerData.S.符文地品List,
            PlayerData.S.符文玄品List,
            PlayerData.S.符文黄品List,
        };
        int count = 0;
        int start = 48 * (页数num - 1);
        int end = 页数num * 48;
        foreach (var list in 符文Lists)
        {
            foreach (var 符文item in list)
            {
                // 融合符文不出现在熔炼背包
                if (符文item.融合) continue;
                if (count >= start && count < end)
                {
                    var item = Instantiate(Resources.Load("Prefabs/Window/符文之地/符文熔炼选择item"), 背包content.transform)
                        .GetComponent<符文熔炼选择item>();
                    item.符文 = 符文item;
                    item.SetItem();
                }
                count++;
            }
        }
    }

    public void Show右panel()
    {
        熔炼Item1.符文 = HeroWindowController.S.符文熔炼选择1;
        熔炼Item1.SetItem();
        熔炼Item2.符文 = HeroWindowController.S.符文熔炼选择2;
        熔炼Item2.SetItem();
        熔炼Item3.符文 = HeroWindowController.S.符文熔炼选择3;
        熔炼Item3.SetItem();
        熔炼Item4.符文 = HeroWindowController.S.符文熔炼选择4;
        熔炼Item4.SetItem();
        if (HeroWindowController.S.熔炼后符文 == null)
        {
            艺术字.gameObject.SetActive(false);
            name.gameObject.SetActive(false);
            icon.gameObject.SetActive(false);
            符文Content.SetActive(false);
        }
        else
        {
            艺术字.gameObject.SetActive(true);
            name.gameObject.SetActive(true);
            icon.gameObject.SetActive(true);
            符文Content.SetActive(true);
            艺术字.sprite = 品质标牌Sprite[(int)HeroWindowController.S.熔炼后符文.quality - 1];
            品质Name.text = 多语言Config.Get多语言品质(HeroWindowController.S.熔炼后符文.quality);
            name.text = 符文Config.多语言符文名Dic[HeroWindowController.S.熔炼后符文.type];
            name.colorGradientPreset = ResourcesConfig.Get品质TMP(HeroWindowController.S.熔炼后符文.quality);
            icon.sprite = ResourcesConfig.Get符文Sprite(HeroWindowController.S.熔炼后符文.type,
                HeroWindowController.S.熔炼后符文.quality);
            
            符文名.text = 符文Config.多语言符文名Dic[HeroWindowController.S.熔炼后符文.type];
            符文名.colorGradientPreset = ResourcesConfig.Get品质TMP(HeroWindowController.S.熔炼后符文.quality);
            符文效果.text = 符文Config.Get多语言符文描述(HeroWindowController.S.熔炼后符文.type);
            if (HeroWindowController.S.熔炼后符文.type == 符文Type.击杀怪物获得神通能量)
            {
                符文数值.text = HeroWindowController.S.熔炼后符文.count.ToString("F2");
            }
            else
            {
                符文数值.text = HeroWindowController.S.熔炼后符文.count.ToString("F1")+"%";
            }
        }
    }

    public void 刷新符文熔炼Panel(object[] obj)
    {
        Show();
    }
    private void OnEnable()
    {
        HeroWindowController.S.熔炼后符文 = null;
        HeroWindowController.S.符文熔炼选择1=null;
        HeroWindowController.S.符文熔炼选择2=null;
        HeroWindowController.S.符文熔炼选择3=null;
        HeroWindowController.S.符文熔炼选择4=null;
        HeroWindowController.S.符文熔炼选择1=null;
        HeroWindowController.S.符文熔炼选择2=null;
        HeroWindowController.S.符文熔炼选择3=null;
        HeroWindowController.S.符文熔炼选择4=null;
        页数num = 1;
        Show();
    }

    private void OnDestroy()
    {
        ObserverModuleManager.S.UnRegisterEvent("刷新符文熔炼Panel",刷新符文熔炼Panel);
    }

    private void Start()
    {
        ObserverModuleManager.S.RegisterEvent("刷新符文熔炼Panel",刷新符文熔炼Panel);
        左Button.onClick.AddListener(() =>
        {
            if (页数num > 1) 
            {
                页数num--;
                Show();
            }
        });
        右Button.onClick.AddListener(() =>
        {
            int 最大页数 = 0;
            
            最大页数=Mathf.CeilToInt(PlayerData.S.Get符文总数()/48f);
            if (页数num < 最大页数) 
            {
                页数num++;
                Show();
            }
        });
        熔炼Button.onClick.AddListener(() =>
        {
            if (HeroWindowController.S.符文熔炼选择1 == null || HeroWindowController.S.符文熔炼选择2 == null ||
                HeroWindowController.S.符文熔炼选择3 == null || HeroWindowController.S.符文熔炼选择4 == null)
            {
                ObserverModuleManager.S.SendEvent("SendUIToast","请选择4个熔炼符文");
                return;
            }

            // 4个符文必须是相同品质；产出为该品质的随机符文（不参与仙子掉落加成升品）
            QualityType qualityType = HeroWindowController.S.符文熔炼选择1.quality;
            if (HeroWindowController.S.符文熔炼选择2.quality != qualityType ||
                HeroWindowController.S.符文熔炼选择3.quality != qualityType ||
                HeroWindowController.S.符文熔炼选择4.quality != qualityType)
            {
                ObserverModuleManager.S.SendEvent("SendUIToast","请选择4个相同品质的符文");
                return;
            }
            符文 符文 = 符文之地Config.Get品质符文(qualityType, false);
            PlayerData.S.Get符文List(符文.quality).Add(符文);

            HeroWindowController.S.熔炼后符文 = 符文;
            PlayerData.S.从背包移除符文(HeroWindowController.S.符文熔炼选择1);
            PlayerData.S.从背包移除符文(HeroWindowController.S.符文熔炼选择2);
            PlayerData.S.从背包移除符文(HeroWindowController.S.符文熔炼选择3);
            PlayerData.S.从背包移除符文(HeroWindowController.S.符文熔炼选择4);
            HeroWindowController.S.符文熔炼选择1 = null;
            HeroWindowController.S.符文熔炼选择2 = null;
            HeroWindowController.S.符文熔炼选择3 = null;
            HeroWindowController.S.符文熔炼选择4 = null;

            PlayerData.S.任务完成字典[任务Type.符文重铸] = true;
            ObserverModuleManager.S.SendEvent("刷新任务栏");

            Show();
        });
    }
}
