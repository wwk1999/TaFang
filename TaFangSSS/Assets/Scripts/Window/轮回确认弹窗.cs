using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class 轮回确认弹窗 : MonoBehaviour
{
    public GameObject 概率Content;
    public TextMeshProUGUI text;
    public TextMeshProUGUI 锁定消耗;

    public Button 返回Button;
    public Button 确认Button;
    public Button maskButton;
    public TextMeshProUGUI 轮回石count;
    public Toggle 锁体质Toggle;
    private void OnEnable()
    {
        Show概率列表();
        刷新文本();
    }

   
    public void Show概率列表()
    {
        foreach (Transform item in 概率Content.transform)
        {
            Destroy(item.gameObject);
        }
        var list = 体质Config.Get轮回体质列表();
        for (int i = 0; i < 5; i++)
        {
            if (list[i] > 0)
            {
                var item = Instantiate(Resources.Load("Prefabs/Window/轮回体质概率item"),概率Content.transform).GetComponent<轮回体质概率item>();
                switch (i)
                {
                    case 0:
                        item.QualityType = QualityType.黄品;
                        break;
                    case 1:
                        item.QualityType = QualityType.地品;
                        break;
                    case 2:
                        item.QualityType = QualityType.宇品;
                        break;
                    case 3:
                        item.QualityType = QualityType.洪品;
                        break;
                    case 4:
                        item.QualityType = QualityType.荒品;
                        break;
                }

                item.count = (int)list[i];
                item.SetItem();
            }
        }
    }

    private void 刷新文本()
    {
        int 轮回石 = JingJieConfig.轮回消耗Dic[PlayerData.S.当前轮回境界] + PlayerData.S.轮回次数 * 10;
        if (PlayerData.S.锁体质)
        {
            锁定消耗.text = 体质Config.锁体质轮回石数量Dic[体质Config.体质品质Dic[PlayerData.S.当前体质]].ToString();
            轮回石 += 体质Config.锁体质轮回石数量Dic[体质Config.体质品质Dic[PlayerData.S.当前体质]];
        }
        else
        {
            锁定消耗.text = "0";
        }
        锁体质Toggle.isOn = PlayerData.S.锁体质;
        轮回石count.text=轮回石.ToString();
        text.text = 多语言Config.Get多语言(116)+ $"{属性config.总属性.轮回系数*100f}%"+多语言Config.Get多语言(117);
    }

    private void Start()
    {
        锁体质Toggle.onValueChanged.AddListener(delegate
        {
            PlayerData.S.锁体质 = 锁体质Toggle.isOn;
            刷新文本();
        });
        返回Button.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });
        maskButton.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });
        确认Button.onClick.AddListener(() =>
        {
            int 轮回石 = JingJieConfig.轮回消耗Dic[PlayerData.S.当前轮回境界] + PlayerData.S.轮回次数 * 10;
            if (PlayerData.S.锁体质)
            {
                轮回石 += 体质Config.锁体质轮回石数量Dic[体质Config.体质品质Dic[PlayerData.S.当前体质]];
            }
            if (PlayerData.S.PropListDic[PropType.轮回石] < 轮回石)
            {
                ObserverModuleManager.S.SendEvent("SendUIToast","轮回石数量不足");
                return;
            }
            PlayerData.S.PropListDic[PropType.轮回石] -= 轮回石;
            BigDouble 轮回前跟脚 = JingJieConfig.跟脚;
            if (!PlayerData.S.锁体质)
            {
                PlayerData.S.当前体质 = 体质Config.Get轮回体质();
            }
            PlayerData.S.初始跟脚 += 轮回前跟脚 * 属性config.总属性.轮回系数;
            for (int i = 1; i < Enum.GetValues(typeof(JingJieType)).Length; i++)
            {
                PlayerData.S.当前轮回突破Dic[(JingJieType)i] = QualityType.None;
            }
            PlayerData.S.当前轮回境界 = JingJieType.练气;
            PlayerData.S.Exp = 0;
            PlayerData.S.长生道体年数 = 0;
            PlayerData.S.当前轮回造化丹药QualityType = QualityType.None;
            PlayerData.S.轮回次数++;
            StoreController.S.SaveStoreData();
            Steam排行榜管理器.提交轮回次数(PlayerData.S.轮回次数);
            ObserverModuleManager.S.SendEvent("SendUIToast","轮回成功");
            ObserverModuleManager.S.SendEvent("刷新人物信息");
            ObserverModuleManager.S.SendEvent("刷新背包");
            PlayerData.S.任务完成字典[任务Type.轮回] = true;
            ObserverModuleManager.S.SendEvent("刷新任务栏");

            gameObject.SetActive(false);
        });
    }
}
