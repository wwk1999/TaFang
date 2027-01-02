using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class 三十三重天窗口 : MonoBehaviour
{
    public Button 神通配置Button;

    public GameObject 丹药content;

   public Image image;
    public TextMeshProUGUI title;
    public TextMeshProUGUI description;
    public TextMeshProUGUI 境界;
    public TextMeshProUGUI 通关奖励;
    public GameObject 敌人Content;
    public GameObject 掉落Content;
    public Button 挑战Button;
    public Button ExitButton;
    public GameObject 关卡列表GameObject;
    public Toggle 重复挑战Toggle;

    public void 三十三重天按钮点击(object[] obj)
    {
        主线关卡Type Type = (主线关卡Type)obj[0];
        Show三十三重天窗口(Type);
    }

    public void Show关卡列表()
    {
        foreach (Transform item in 关卡列表GameObject.transform)
        {
            Destroy(item.gameObject);
        }

        for (int i = 24; i <= 32; i++)
        {
            主线关卡Type Type = (主线关卡Type)i;
            var 凌霄宝殿Item = Instantiate(Resources.Load("Prefabs/Window/三十三重天关卡item"),关卡列表GameObject.transform).GetComponent<三十三重天关卡item>();
            凌霄宝殿Item.主线关卡Type = Type;
            凌霄宝殿Item.SetItem();
        }
    }

    private void OnEnable()
    {
        Set丹药();
        Show关卡列表();
        重复挑战Toggle.isOn = PlayerData.S.重复挑战;
        HeroWindowController.S.当前三十三重天Type= PlayerData.S.最大主线关卡>主线关卡Type.大罗天?主线关卡Type.大罗天:PlayerData.S.最大主线关卡;
        ObserverModuleManager.S.SendEvent("三十三重天按钮点击",HeroWindowController.S.当前三十三重天Type);
    }
    public void 刷新战斗丹药(object[] obj)
    {
        Set丹药();
    }
    public void Set丹药()
    {
        foreach (Transform item in 丹药content.transform)
        {
            Destroy(item.gameObject);
        }

        foreach (var item in PlayerData.S.战斗选择丹药Dic)
        {
            var 丹药item=Instantiate(Resources.Load("Prefabs/Window/炼丹界面/战斗丹药tem"),丹药content.transform).GetComponent<战斗丹药tem>();
            丹药item.index = item.Key;
            丹药item.SetItem();
        }
    }
    private void OnDestroy()
    {
        ObserverModuleManager.S.UnRegisterEvent("刷新战斗丹药",刷新战斗丹药);

        ObserverModuleManager.S.UnRegisterEvent("三十三重天按钮点击",三十三重天按钮点击);
    }

    private void Awake()
    {
        ObserverModuleManager.S.RegisterEvent("刷新战斗丹药",刷新战斗丹药);

        ObserverModuleManager.S.RegisterEvent("三十三重天按钮点击",三十三重天按钮点击);
        ExitButton.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });
        重复挑战Toggle.onValueChanged.AddListener(delegate
        {
            ObserverModuleManager.S.SendEvent("播放音效",音效Type.Toggle);
            PlayerData.S.重复挑战 = 重复挑战Toggle.isOn;
        });
        神通配置Button.onClick.AddListener(() =>
        {
            ObserverModuleManager.S.SendEvent("显示神通配置弹窗");
        });
        挑战Button.onClick.AddListener(() =>
        {
            Scene Scene1 = SceneManager.GetSceneByName("FightScene");
            if (Scene1.IsValid() && Scene1.isLoaded)
            {
                ObserverModuleManager.S.SendEvent("SendUIToast","已在战斗中");
                return;
            }
            LevelConfig.当前关卡类型 = 关卡类型.主线关卡;
            LevelConfig.当前主线关卡Type = HeroWindowController.S.当前三十三重天Type;
            SceneManager.LoadScene("LoadScene", LoadSceneMode.Additive);
            Scene Scene = SceneManager.GetSceneByName("LoadScene");
            if (Scene.IsValid() && Scene.isLoaded)
            {
                SceneManager.SetActiveScene(Scene);
            }
            WindowController.S.MainWindow.SetActive(false);
            gameObject.SetActive(false);
        });
    }

    public void Show三十三重天窗口(主线关卡Type Type)
    {
        image.sprite = 关卡新图.三十三重天圆景 ?? ResourcesConfig.Get主线关卡Sprite(Type);
        title.text = LevelConfig.Get多语言主线关卡名(Type);
        description.text = LevelConfig.主线关卡介绍Dic[Type];
        境界.text = JingJieConfig.JingJieNameDic[LevelConfig.主线关卡境界Dic[Type]];
        通关奖励.text = $"修炼速度+<color=green>{LevelConfig.主线关卡通关奖励Dic[Type]}%</color>";
        foreach (Transform item in 敌人Content.transform)
        {
            Destroy(item.gameObject);
        }
        foreach (Transform item in 掉落Content.transform)
        {
            Destroy(item.gameObject);
        }

        foreach (var item in LevelConfig.LevelMonsterDic[Type])
        {
            var MonsterItem=Instantiate(Resources.Load("Prefabs/Window/MonsterItem"),敌人Content.transform).GetComponent<MonsterItem>();
            MonsterItem.MonsterTypeName = item;
            RectTransform trans = MonsterItem.gameObject.GetComponent<RectTransform>();
            trans.sizeDelta = new Vector2(80, 80);
            MonsterItem.SetItem();
        }

        /*
        foreach (var item in LevelConfig.LevelDiaoLuoDic[Type])
        {
            var DiaoLuoItem=Instantiate(Resources.Load("Prefabs/Window/DiaoLuoItem"),掉落Content.transform).GetComponent<DiaoLuoItem>();
            DiaoLuoItem.propType = item.PropType;
            RectTransform trans = DiaoLuoItem.gameObject.GetComponent<RectTransform>();
            trans.sizeDelta = new Vector2(80, 80);
            DiaoLuoItem.SetItem();
        }*/
    }
}
