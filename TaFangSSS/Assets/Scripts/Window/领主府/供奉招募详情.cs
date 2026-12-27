using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class 供奉招募详情 : MonoBehaviour
{
    public Button 包含所有Button;
    public TextMeshProUGUI 包含所有Text;

    public Button exitButton;
    public Button maskButton;
    public Button 白;
    public GameObject 白勾;
    public Button 蓝;
    public GameObject 蓝勾;
    public Button 金;
    public GameObject 金勾;
    public Button 红;
    public GameObject 红勾;
    public Button 彩;
    public GameObject 彩勾;

    public TextMeshProUGUI 矿;
    public Button 矿加;
    public Button 矿减;
    public TextMeshProUGUI 铁;
    public Button 铁加;
    public Button 铁减;
    public TextMeshProUGUI 玉;
    public Button 玉加;
    public Button 玉减;
    public TextMeshProUGUI 德;
    public Button 德加;
    public Button 德减;
    public TextMeshProUGUI 贤;
    public Button 贤加;
    public Button 贤减;
    public TextMeshProUGUI 器;
    public Button 器加;
    public Button 器减;
    public TextMeshProUGUI 丹;
    public Button 丹加;
    public Button 丹减;
    public TextMeshProUGUI 兽;
    public Button 兽加;
    public Button 兽减;

    public GameObject 选择词条Content;
    public GameObject 词条Content;
    public Button 词条删除Button;

    public void 刷新供奉招募界面(object[] obj)
    {
        Show词条();
    }

    private void OnDestroy()
    {
        ObserverModuleManager.S.UnRegisterEvent("刷新供奉招募界面",刷新供奉招募界面);
    }

    private void Start()
    {
        ObserverModuleManager.S.RegisterEvent("刷新供奉招募界面",刷新供奉招募界面);
        包含所有Button.onClick.AddListener(() =>
        {
            PlayerData.S.供奉招募词条包含所有 = !PlayerData.S.供奉招募词条包含所有;
            包含所有Button.image.sprite = PlayerData.S.供奉招募词条包含所有 ? ResourcesConfig.toggle亮 : ResourcesConfig.toggle暗;
            包含所有Text.text = PlayerData.S.供奉招募词条包含所有 ? 多语言Config.Get多语言(683) : 多语言Config.Get多语言(684);
        });
        exitButton.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });
        词条删除Button.onClick.AddListener(() =>
        {
            if (PlayerData.S.供奉招募词条List.Count > 0)
            {
                 PlayerData.S.供奉招募词条List.RemoveAt(PlayerData.S.供奉招募词条List.Count-1);
                 Show词条();
            }
        });
        maskButton.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });
        矿加.onClick.AddListener(() =>
        {
            PlayerData.S.供奉招募最低矿++;
            Show最低数值();
        });
        矿减.onClick.AddListener(() =>
        {
            PlayerData.S.供奉招募最低矿--;
            Show最低数值();
        });
        
        铁加.onClick.AddListener(() =>
        {
            PlayerData.S.供奉招募最低铁++;
            Show最低数值();
        });
        铁减.onClick.AddListener(() =>
        {
            PlayerData.S.供奉招募最低铁--;
            Show最低数值();
        });
        
        玉加.onClick.AddListener(() =>
        {
            PlayerData.S.供奉招募最低玉++;
            Show最低数值();
        });
        玉减.onClick.AddListener(() =>
        {
            PlayerData.S.供奉招募最低玉--;
            Show最低数值();
        });
        
        德加.onClick.AddListener(() =>
        {
            PlayerData.S.供奉招募最低德++;
            Show最低数值();
        });
        德减.onClick.AddListener(() =>
        {
            PlayerData.S.供奉招募最低德--;
            Show最低数值();
        });
        
        贤加.onClick.AddListener(() =>
        {
            PlayerData.S.供奉招募最低贤++;
            Show最低数值();
        });
        贤减.onClick.AddListener(() =>
        {
            PlayerData.S.供奉招募最低贤--;
            Show最低数值();
        });
        
        器加.onClick.AddListener(() =>
        {
            PlayerData.S.供奉招募最低器++;
            Show最低数值();
        });
        器减.onClick.AddListener(() =>
        {
            PlayerData.S.供奉招募最低器--;
            Show最低数值();
        });
        
        丹加.onClick.AddListener(() =>
        {
            PlayerData.S.供奉招募最低丹++;
            Show最低数值();
        });
        丹减.onClick.AddListener(() =>
        {
            PlayerData.S.供奉招募最低丹--;
            Show最低数值();
        });
        
        兽加.onClick.AddListener(() =>
        {
            PlayerData.S.供奉招募最低兽++;
            Show最低数值();
        });
        兽减.onClick.AddListener(() =>
        {
            PlayerData.S.供奉招募最低兽--;
            Show最低数值();
        });
        
        
        白.onClick.AddListener(() =>
        {
            PlayerData.S.供奉招募最低品质 = QualityType.黄品;
            Show最低品质Button();
        });
        蓝.onClick.AddListener(() =>
        {
            PlayerData.S.供奉招募最低品质 = QualityType.地品;
            Show最低品质Button();
        });
        金.onClick.AddListener(() =>
        {
            PlayerData.S.供奉招募最低品质 = QualityType.宇品;
            Show最低品质Button();
        });
        红.onClick.AddListener(() =>
        {
            PlayerData.S.供奉招募最低品质 = QualityType.洪品;
            Show最低品质Button();
        });
        彩.onClick.AddListener(() =>
        {
            PlayerData.S.供奉招募最低品质 = QualityType.荒品;
            Show最低品质Button();
        });
    }

    public void Show最低品质Button()
    {
        白勾.gameObject.SetActive(PlayerData.S.供奉招募最低品质==QualityType.黄品);
        蓝勾.gameObject.SetActive(PlayerData.S.供奉招募最低品质==QualityType.地品);
        金勾.gameObject.SetActive(PlayerData.S.供奉招募最低品质==QualityType.宇品);
        红勾.gameObject.SetActive(PlayerData.S.供奉招募最低品质==QualityType.洪品);
        彩勾.gameObject.SetActive(PlayerData.S.供奉招募最低品质==QualityType.荒品);
    }

    public void Show最低数值()
    {
        矿.text = PlayerData.S.供奉招募最低矿.ToString();
        铁.text = PlayerData.S.供奉招募最低铁.ToString();
        玉.text = PlayerData.S.供奉招募最低玉.ToString();
        德.text = PlayerData.S.供奉招募最低德.ToString();
        贤.text = PlayerData.S.供奉招募最低贤.ToString();
        器.text = PlayerData.S.供奉招募最低器.ToString();
        丹.text = PlayerData.S.供奉招募最低丹.ToString();
        兽.text = PlayerData.S.供奉招募最低兽.ToString();
    }

    public void Show词条()
    {
        包含所有Button.image.sprite = PlayerData.S.供奉招募词条包含所有 ? ResourcesConfig.toggle亮 : ResourcesConfig.toggle暗;
        包含所有Text.text = PlayerData.S.供奉招募词条包含所有 ? 多语言Config.Get多语言(683) : 多语言Config.Get多语言(684);
        foreach (Transform item in 选择词条Content.transform)
        {
            Destroy(item.gameObject);
        }

        foreach (var item in PlayerData.S.供奉招募词条List)
        {
            var 词条 = Instantiate(Resources.Load("Prefabs/Window/领主府/供奉招募选择词条item"), 选择词条Content.transform)
                .GetComponent<供奉招募选择词条item>();
            词条.供奉特性Type = item;
            词条.可交互 = false;
            词条.SetItem();
        }
        
        foreach (Transform item in 词条Content.transform)
        {
            Destroy(item.gameObject);
        }

        foreach (var item in 道场Config.供奉特性Dic.Keys)
        {
            var 词条 = Instantiate(Resources.Load("Prefabs/Window/领主府/供奉招募选择词条item"), 词条Content.transform)
                .GetComponent<供奉招募选择词条item>();
            词条.供奉特性Type = item;
            词条.可交互 = true;
            词条.SetItem();
        }
    }

    private void OnEnable()
    {
        Show最低品质Button();
        Show最低数值();
        Show词条();
    }
    
    
}
