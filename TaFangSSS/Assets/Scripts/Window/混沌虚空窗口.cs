using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class 混沌虚空窗口 : MonoBehaviour
{
    /// <summary>关卡层数一页 6 列 × 4 行。</summary>
    const int 每页层数 = 24;

    public Button 神通配置Button;

    public GameObject 丹药content;

    public GameObject 敌人Content;
    public GameObject 掉落Content;
    public Button 挑战Button;
    public Button ExitButton;
    public GameObject 关卡层数GameObject;
    public TextMeshProUGUI PageNumText;
    public Button 左箭头;
    public Button 右箭头;
    private int pagenum = 1;
    public Toggle 重复挑战Toggle;
    public Toggle 自动下一关Toggle;

    private void Start()
    {
        ExitButton.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });
        神通配置Button.onClick.AddListener(() =>
        {
            ObserverModuleManager.S.SendEvent("显示神通配置弹窗");
        });
        重复挑战Toggle.onValueChanged.AddListener(delegate
        {
            ObserverModuleManager.S.SendEvent("播放音效",音效Type.Toggle);
            PlayerData.S.重复挑战 = 重复挑战Toggle.isOn;
        });
        自动下一关Toggle.onValueChanged.AddListener(delegate
        {
            ObserverModuleManager.S.SendEvent("播放音效",音效Type.Toggle);
            PlayerData.S.是否自动下一关 = 自动下一关Toggle.isOn;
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
            LevelConfig.当前主线关卡Type = 主线关卡Type.混沌虚空;
            LevelConfig.战斗混沌虚空层数 = HeroWindowController.S.显示混沌虚空层数;
            ObserverModuleManager.S.SendEvent("播放BGM",false);
            SceneManager.LoadScene("LoadScene", LoadSceneMode.Additive);
            Scene Scene = SceneManager.GetSceneByName("LoadScene");
            if (Scene.IsValid() && Scene.isLoaded)
            {
                SceneManager.SetActiveScene(Scene);
            }
            WindowController.S.MainWindow.SetActive(false);
            gameObject.SetActive(false);
        });
        左箭头.onClick.AddListener(() =>
        {
            if (pagenum == 1)
            {
                return;
            }

            pagenum--;
            PageNumText.text = pagenum.ToString();
            Show关卡层数(pagenum);
        });
        右箭头.onClick.AddListener(() =>
        {
            int 最大页数 = Mathf.CeilToInt(PlayerData.S.混沌虚空最大层数 / (float)每页层数);
            if (pagenum == 最大页数)
            {
                return;
            }

            pagenum++;
            PageNumText.text = pagenum.ToString();
            Show关卡层数(pagenum);
        });
    }

    public void Show关卡层数(int pageNum)
    {
        int min=(pageNum - 1) * 每页层数+1;
        int max = Math.Min(PlayerData.S.混沌虚空最大层数,pageNum*每页层数);
        foreach (Transform item in 关卡层数GameObject.transform)
        {
            Destroy(item.gameObject);
        }

        for (int i = min; i <= max; i++)
        {
            var 格子=(GameObject)Instantiate(Resources.Load<GameObject>("Prefabs/Window/混沌虚空格子item"), 关卡层数GameObject.transform);
            var item = 格子.GetComponent<混沌虚空格子item>();
            item.层数 = i;
            item.SetItem();
        }
    }

    public void 混沌虚空格子点击(object[] obj)
    {
        int count=(int)obj[0];
        HeroWindowController.S.显示混沌虚空层数 = count;
        刷新掉落与敌人();
    }

    public void 刷新混沌虚空窗口(object[] obj)
    {
    }
    private void Awake()
    {
        ObserverModuleManager.S.RegisterEvent("刷新战斗丹药",刷新战斗丹药);

        ObserverModuleManager.S.RegisterEvent("刷新混沌虚空窗口",刷新混沌虚空窗口);
        ObserverModuleManager.S.RegisterEvent("混沌虚空格子点击",混沌虚空格子点击);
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
            var 丹药格=(GameObject)Instantiate(Resources.Load<GameObject>("Prefabs/Window/炼丹界面/战斗丹药tem"),丹药content.transform);
            var 丹药item=丹药格.GetComponent<战斗丹药tem>();
            丹药item.index = item.Key;
            丹药item.SetItem();
        }
    }
    private void OnDestroy()
    {        
        ObserverModuleManager.S.UnRegisterEvent("刷新战斗丹药",刷新战斗丹药);

        ObserverModuleManager.S.UnRegisterEvent("刷新混沌虚空窗口",刷新混沌虚空窗口);
        ObserverModuleManager.S.UnRegisterEvent("混沌虚空格子点击",混沌虚空格子点击);
    }

    private void OnEnable()
    {
        Set丹药();
        重复挑战Toggle.isOn = PlayerData.S.重复挑战;
        自动下一关Toggle.isOn = PlayerData.S.是否自动下一关;
        int 最大页数 = Mathf.CeilToInt(PlayerData.S.混沌虚空最大层数 / (float)每页层数);
        Show关卡层数(最大页数);
        PageNumText.text = 最大页数.ToString();
        pagenum = 最大页数;
        HeroWindowController.S.显示混沌虚空层数 = PlayerData.S.混沌虚空最大层数;
        ObserverModuleManager.S.SendEvent("混沌虚空格子点击",HeroWindowController.S.显示混沌虚空层数);
    }

    /// <summary>按当前选中的层重建敌人与掉落列表。</summary>
    public void 刷新掉落与敌人()
    {
        foreach (Transform item in 敌人Content.transform)
        {
            Destroy(item.gameObject);
        }
        foreach (Transform item in 掉落Content.transform)
        {
            Destroy(item.gameObject);
        }

        foreach (var item in LevelConfig.LevelMonsterDic[主线关卡Type.混沌虚空])
        {
            var 敌人格=(GameObject)Instantiate(Resources.Load<GameObject>("Prefabs/Window/MonsterItem"),敌人Content.transform);
            var MonsterItem=敌人格.GetComponent<MonsterItem>();
            MonsterItem.MonsterTypeName = item;
            RectTransform trans = MonsterItem.gameObject.GetComponent<RectTransform>();
            trans.sizeDelta = new Vector2(63.75f, 63.75f);
            MonsterItem.SetItem();
        }

        主线关卡掉落 主线关卡掉落 = LevelConfig.Get主线关卡掉落(主线关卡Type.混沌虚空,HeroWindowController.S.显示混沌虚空层数 );
        加掉落(PropType.灵魂, 主线关卡掉落.灵魂);
        if (主线关卡掉落.轮回石数量 > 0)
        {
            加掉落(PropType.轮回石, 主线关卡掉落.轮回石数量);
        }

        switch (主线关卡掉落.法器材料阶数)
        {
            case 1: 加掉落(PropType.法器1, 主线关卡掉落.法器材料数量); break;
            case 2: 加掉落(PropType.法器2, 主线关卡掉落.法器材料数量); break;
            case 3: 加掉落(PropType.法器3, 主线关卡掉落.法器材料数量); break;
            case 4: 加掉落(PropType.法器4, 主线关卡掉落.法器材料数量); break;
            case 5: 加掉落(PropType.法器5, 主线关卡掉落.法器材料数量); break;
            case 6: 加掉落(PropType.法器6, 主线关卡掉落.法器材料数量); break;
            case 7: 加掉落(PropType.法器7, 主线关卡掉落.法器材料数量); break;
            case 8: 加掉落(PropType.法器8, 主线关卡掉落.法器材料数量); break;
            case 9: 加掉落(PropType.法器9, 主线关卡掉落.法器材料数量); break;
            case 10: 加掉落(PropType.法器10, 主线关卡掉落.法器材料数量); break;
            case 11: 加掉落(PropType.法器11, 主线关卡掉落.法器材料数量); break;
            case 12: 加掉落(PropType.法器12, 主线关卡掉落.法器材料数量); break;
            case 13: 加掉落(PropType.法器13, 主线关卡掉落.法器材料数量); break;
            case 14: 加掉落(PropType.法器14, 主线关卡掉落.法器材料数量); break;
            case 15: 加掉落(PropType.法器15, 主线关卡掉落.法器材料数量); break;
            case 16: 加掉落(PropType.法器16, 主线关卡掉落.法器材料数量); break;
        }

        switch (主线关卡掉落.仙石掉落阶数)
        {
            case 1: 加掉落(PropType.仙石1, 主线关卡掉落.仙石掉落数量); break;
            case 2: 加掉落(PropType.仙石2, 主线关卡掉落.仙石掉落数量); break;
            case 3: 加掉落(PropType.仙石3, 主线关卡掉落.仙石掉落数量); break;
            case 4: 加掉落(PropType.仙石4, 主线关卡掉落.仙石掉落数量); break;
            case 5: 加掉落(PropType.仙石5, 主线关卡掉落.仙石掉落数量); break;
            case 6: 加掉落(PropType.仙石6, 主线关卡掉落.仙石掉落数量); break;
            case 7: 加掉落(PropType.仙石7, 主线关卡掉落.仙石掉落数量); break;
            case 8: 加掉落(PropType.仙石8, 主线关卡掉落.仙石掉落数量); break;
            case 9: 加掉落(PropType.仙石9, 主线关卡掉落.仙石掉落数量); break;
            case 10: 加掉落(PropType.仙石10, 主线关卡掉落.仙石掉落数量); break;
            case 11: 加掉落(PropType.仙石11, 主线关卡掉落.仙石掉落数量); break;
            case 12: 加掉落(PropType.仙石12, 主线关卡掉落.仙石掉落数量); break;
            case 13: 加掉落(PropType.仙石13, 主线关卡掉落.仙石掉落数量); break;
            case 14: 加掉落(PropType.仙石14, 主线关卡掉落.仙石掉落数量); break;
            case 15: 加掉落(PropType.仙石15, 主线关卡掉落.仙石掉落数量); break;
            case 16: 加掉落(PropType.仙石16, 主线关卡掉落.仙石掉落数量); break;
        }

        加掉落(PropType.洗练石, 主线关卡掉落.洗练石);
        加掉落(PropType.高级招募卷, 主线关卡掉落.高级招募卷);
        加掉落(PropType.招募卷, 主线关卡掉落.招募卷);
        加掉落(PropType.锻造石, 主线关卡掉落.锻造石);
        加掉落(PropType.职业经验, 主线关卡掉落.职业经验);
    }

    void 加掉落(PropType 道具, float 数量)
    {
        var 掉落格=(GameObject)Instantiate(Resources.Load<GameObject>("Prefabs/Window/DiaoLuoItem"),掉落Content.transform);
        var 掉落item=掉落格.GetComponent<DiaoLuoItem>();
        掉落item.propType = 道具;
        掉落item.count = 数量;
        RectTransform trans = 掉落item.gameObject.GetComponent<RectTransform>();
        trans.sizeDelta = new Vector2(65.25f, 65.25f);
        掉落item.SetItem();
    }
}
