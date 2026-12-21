using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class 洞天秘境窗口 : MonoBehaviour
{
    public Button 神通配置Button;
    public GameObject 丹药content;

    public Button exitButton;
    public Button maskButton;
    public Button 掉落概率Button;
    public GameObject 掉落概率弹窗;


    public GameObject 关卡列表;
    public TextMeshProUGUI 关卡名;
    public GameObject 敌人列表;
    public GameObject 掉落列表;
    public TextMeshProUGUI 境界要求;
    public Button left;
    public Button right;
    public Image 难度图;
    // 索引 0~7 对应 黄、玄、地、天、宇、宙、洪、荒
    public Sprite[] 品阶图;
    public Button 挑战按钮;
    public Toggle 重复挑战;
    
    private void Start()
    {
        ObserverModuleManager.S.RegisterEvent("刷新战斗丹药",刷新战斗丹药);
        挑战按钮.onClick.AddListener(() =>
        {
            Scene Scene1 = SceneManager.GetSceneByName("FightScene");
            if (Scene1.IsValid() && Scene1.isLoaded)
            {
                ObserverModuleManager.S.SendEvent("SendUIToast","已在战斗中");
                return;
            }
            LevelConfig.当前关卡类型 = 关卡类型.洞天秘境;
            SceneManager.LoadScene("LoadScene", LoadSceneMode.Additive);
            Scene Scene = SceneManager.GetSceneByName("LoadScene");
            if (Scene.IsValid() && Scene.isLoaded)
            {
                SceneManager.SetActiveScene(Scene);
            }
            WindowController.S.MainWindow.SetActive(false);
            gameObject.SetActive(false);
        });
        神通配置Button.onClick.AddListener(() =>
        {
            ObserverModuleManager.S.SendEvent("显示神通配置弹窗");
        });
        exitButton.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });
        maskButton.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });
        掉落概率Button.onClick.AddListener(() =>
        {
            掉落概率弹窗.gameObject.SetActive(true);
        });
        重复挑战.onValueChanged.AddListener((value) =>
        {
            ObserverModuleManager.S.SendEvent("播放音效",音效Type.Toggle);
            PlayerData.S.重复挑战=value;
        });
        left.onClick.AddListener(() =>
        {
            if (LevelConfig.当前洞天QualityType > QualityType.黄品)
            {
                LevelConfig.当前洞天QualityType--;
                ShowInfo();
            }
        });
        right.onClick.AddListener(() =>
        {
            if (LevelConfig.当前洞天QualityType < QualityType.荒品)
            {
                LevelConfig.当前洞天QualityType++;
                ShowInfo();
            }
        });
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

    }

    private void OnEnable()
    {
        重复挑战.isOn = PlayerData.S.重复挑战;
        Set丹药();
        ShowInfo();
        Show关卡列表();
    }

    public void ShowInfo()
    {
        境界要求.text=JingJieConfig.JingJieNameDic[PlayerData.S.当前轮回境界];
        难度图.sprite = 品阶图[Mathf.Clamp((int)LevelConfig.当前洞天QualityType - 1, 0, 7)];
        关卡名.text = JingJieConfig.JingJieNameDic[PlayerData.S.当前轮回境界] + "境";
        foreach (Transform item in 敌人列表.transform)
        {
            Destroy(item.gameObject);
        }
        
        foreach (Transform item in 掉落列表.transform)
        {
            Destroy(item.gameObject);
        }

        foreach (var item in LevelConfig.洞天MonsterDic[PlayerData.S.当前轮回境界])
        {
            var 槽 = Instantiate(Resources.Load("Prefabs/Window/洞天方格槽"), 敌人列表.transform).GetComponent<洞天方格槽>();
            槽.SetQuality(LevelConfig.当前洞天QualityType);
            var MonsterItem = Instantiate(Resources.Load("Prefabs/Window/MonsterItem"), 槽.图标槽).GetComponent<MonsterItem>();
            MonsterItem.MonsterTypeName = item;
            // 新方格已自带边底，隐藏旧怪物背景框，只保留图标
            var 旧底 = MonsterItem.transform.Find("bg");
            if (旧底 != null)
            {
                var 旧底图 = 旧底.GetComponent<Image>();
                if (旧底图 != null) 旧底图.color = new Color(1, 1, 1, 0);
                var 旧图标 = 旧底.Find("Image");
                if (旧图标 != null)
                {
                    // 图标原本是拉伸锚点，改回中心锚点并压到方格内，避免超出边框
                    var 图标rect = (RectTransform)旧图标;
                    图标rect.anchorMin = 图标rect.anchorMax = new Vector2(0.5f, 0.5f);
                    图标rect.pivot = new Vector2(0.5f, 0.5f);
                    图标rect.anchoredPosition = Vector2.zero;
                    图标rect.sizeDelta = new Vector2(60, 60);
                }
            }
            RectTransform trans = MonsterItem.gameObject.GetComponent<RectTransform>();
            trans.sizeDelta = new Vector2(60, 60);
            MonsterItem.SetItem();
        }

        var 槽0 = Instantiate(Resources.Load("Prefabs/Window/洞天方格槽"), 掉落列表.transform).GetComponent<洞天方格槽>();
        槽0.SetQuality(LevelConfig.当前洞天QualityType);
        var 灵魂item=Instantiate(Resources.Load("Prefabs/Window/洞天掉落Item"), 槽0.图标槽).GetComponent<洞天掉落Item>();
        灵魂item.PropType = PropType.灵魂;
        灵魂item.QualityType = LevelConfig.当前洞天QualityType;
        灵魂item.bg.color = new Color(1, 1, 1, 0);
        RectTransform trans2 = 灵魂item.gameObject.GetComponent<RectTransform>();
        trans2.sizeDelta = new Vector2(60, 60);
        灵魂item.SetItem();
        var list = 灵物突破Config.灵物基础掉落概率Dic[LevelConfig.当前洞天QualityType];
        for (int i = 0; i < list.Count; i++)
        {
            if (list[i] == 0) continue;
            var 槽i = Instantiate(Resources.Load("Prefabs/Window/洞天方格槽"), 掉落列表.transform).GetComponent<洞天方格槽>();
            槽i.SetQuality((QualityType)(i + 1));
            var DiaoLuoItem=Instantiate(Resources.Load("Prefabs/Window/洞天掉落Item"), 槽i.图标槽).GetComponent<洞天掉落Item>();
            DiaoLuoItem.QualityType = (QualityType)(i+1);
            DiaoLuoItem.bg.color = new Color(1, 1, 1, 0);
            RectTransform 掉落rect = DiaoLuoItem.gameObject.GetComponent<RectTransform>();
            掉落rect.sizeDelta = new Vector2(60, 60);
            DiaoLuoItem.SetItem();
        }
    }
    public void Show关卡列表()
    {
        // 兜底：预制体引用丢失时，直接取窗体下滚动视图的 Content
        if (关卡列表 == null)
        {
            var 窗体 = transform.Find("Canvas/窗体");
            if (窗体 != null)
            {
                var 滚动 = 窗体.GetComponentInChildren<ScrollRect>(true);
                if (滚动 != null && 滚动.content != null) 关卡列表 = 滚动.content.gameObject;
            }
        }
        if (关卡列表 == null) return;

        foreach (Transform item in 关卡列表.transform)
        {
            Destroy(item.gameObject);
        }

        for (int i = 1; i < Enum.GetValues(typeof(JingJieType)).Length-1; i++)
        {
            var 关卡item=Instantiate(Resources.Load("Prefabs/Window/洞天秘境关卡item"),关卡列表.transform).GetComponent<洞天秘境关卡item>();
            关卡item.JingJieType = (JingJieType)i;
            关卡item.SetItem();
        }
    }
    
}
