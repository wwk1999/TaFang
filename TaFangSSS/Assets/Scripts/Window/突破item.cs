using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 突破item : MonoBehaviour
{
    public Image 背景框;
    public TextMeshProUGUI 突破name;
    public Image bg;
    public Image icon;
    public TextMeshProUGUI 灵物名;
    public TextMeshProUGUI 功德count;
    public Button 突破Button;
    public TextMeshProUGUI count;
    [NonSerialized]public QualityType quality;
    
    public void SetItem()
    {
        count.text=PlayerData.S.Get灵物数量(PlayerData.S.当前轮回境界, quality).ToString();
        背景框.sprite = ResourcesConfig.Get突破卡底(quality);
        突破name.text = 多语言Config.Get多语言品质(quality) + 多语言Config.Get多语言(75);
        突破name.colorGradientPreset=ResourcesConfig.Get品质TMP(quality);
        bg.sprite = ResourcesConfig.Get灵果品质框(quality);
        突破Button.image.sprite = ResourcesConfig.Get突破按钮底(quality);
        icon.sprite=ResourcesConfig.Get突破灵物(PlayerData.S.当前轮回境界, quality);
        灵物名.text = 灵物突破Config.Get多语言灵物(PlayerData.S.当前轮回境界);
        灵物名.colorGradientPreset=ResourcesConfig.Get品质TMP(quality);
        功德count.text=PlayerData.S.格式化数字(JingJieConfig.突破材料Dic[PlayerData.S.当前轮回境界][(int)(quality-1)]);
    }

    public void Start()
    {
        突破Button.onClick.AddListener(() =>
        {
            if (PlayerData.S.Get灵物数量(PlayerData.S.当前轮回境界, quality) <= 0)
            {
                ObserverModuleManager.S.SendEvent("SendUIToast","灵物不足,可在洞天秘境获得灵物");
                return;
            }

            if (PlayerData.S.PropListDic[PropType.功德] < JingJieConfig.突破材料Dic[PlayerData.S.当前轮回境界][(int)(quality - 1)])
            {
                ObserverModuleManager.S.SendEvent("SendUIToast","功德不足");
                return;
            }
            ObserverModuleManager.S.SendEvent("显示突破确认弹窗",quality);
        });
    }
}
