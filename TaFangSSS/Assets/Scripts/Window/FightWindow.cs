using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FightWindow : MonoBehaviour
{
    public TextMeshProUGUI 关卡名;
    public GameObject 层数;
    public TextMeshProUGUI 层数count;
    public 失败弹窗 失败弹窗;
    public GameObject content;
    public 胜利弹窗 胜利弹窗;
    public Button 返回道场;
    public GameObject 丹药content;
    public TextMeshProUGUI 神通能量值;
    public Slider 神通能量Slider;
    public GameObject 对话框;
    public TextMeshProUGUI 对话框Text;
    public Button 引导Button;
    public GameObject 引导mask;
    public Canvas canvas;
    public Button 设置Button;
    public Button exitButton;
    public Button 倍速Button1;
    public Button 倍速Button2;
    public Button 倍速Button3;
    public Button 倍速Button4;
    public GameObject 倍速选中1;
    public GameObject 倍速选中2;
    public GameObject 倍速选中3;
    public GameObject 倍速选中4;

    public Slider 关卡进度Slider;
    public TextMeshProUGUI 进度Text;
    public Animator 首领出现Animator;

    private int 引导Count = 0;
    public void 首领出现(object[] obj)
    {
        首领出现Animator.gameObject.SetActive(true);
        首领出现Animator.Play("首领出现",0,0);
    }
    public void Set倍速Button()
    {
        switch (PlayerData.S.关卡倍速)
        {
            case 1:
                倍速Button1.image.sprite = ResourcesConfig.倍速按钮亮;
                倍速Button2.image.sprite = ResourcesConfig.倍速按钮暗;
                倍速Button3.image.sprite = ResourcesConfig.倍速按钮暗;
                倍速Button4.image.sprite = ResourcesConfig.倍速按钮暗;
                倍速选中1.SetActive(true); 
                倍速选中2.SetActive(false); 
                倍速选中3.SetActive(false); 
                倍速选中4.SetActive(false); 
                break;
            case 2f:
                倍速Button2.image.sprite = ResourcesConfig.倍速按钮亮;
                倍速Button1.image.sprite = ResourcesConfig.倍速按钮暗;
                倍速Button3.image.sprite = ResourcesConfig.倍速按钮暗;
                倍速Button4.image.sprite = ResourcesConfig.倍速按钮暗;
                倍速选中1.SetActive(false); 
                倍速选中2.SetActive(true); 
                倍速选中3.SetActive(false); 
                倍速选中4.SetActive(false); 
                break;
            case 3:
                倍速Button3.image.sprite = ResourcesConfig.倍速按钮亮;
                倍速Button2.image.sprite = ResourcesConfig.倍速按钮暗;
                倍速Button1.image.sprite = ResourcesConfig.倍速按钮暗;
                倍速Button4.image.sprite = ResourcesConfig.倍速按钮暗;
                倍速选中1.SetActive(false); 
                倍速选中2.SetActive(false); 
                倍速选中3.SetActive(true); 
                倍速选中4.SetActive(false); 
                break;
            
            case 4f:
                倍速Button4.image.sprite = ResourcesConfig.倍速按钮亮;
                倍速Button2.image.sprite = ResourcesConfig.倍速按钮暗;
                倍速Button1.image.sprite = ResourcesConfig.倍速按钮暗;
                倍速Button3.image.sprite = ResourcesConfig.倍速按钮暗;
                倍速选中1.SetActive(false); 
                倍速选中2.SetActive(false); 
                倍速选中3.SetActive(false); 
                倍速选中4.SetActive(true); 
                break;
        }
    }

    public GameObject 退出确认弹窗;

    public void 刷新关卡进度(object[] obj)
    {
        // 后台挂机时进度条不可见，跳过字符串拼接分配
        if (!FightController.表现层激活) return;
        float count = (float)obj[0];
        关卡进度Slider.value = count;
        进度Text.text = (int)(count * 100f) + "%";
    }

    public void Set丹药区域(object[] obj)
    {
        foreach (Transform item in 丹药content.transform)
        {
            Destroy(item.gameObject);
        }

        for (int i = 1; i <= 3; i++)
        {
            var 丹药item = Instantiate(Resources.Load("Prefabs/Window/战斗界面丹药tem"), 丹药content.transform).GetComponent<战斗界面丹药tem>();
            丹药item.index = i;
            丹药item.SetItem();
        }
    }

    public void 显示失败弹窗(object[] obj)
    {
        失败弹窗.gameObject.SetActive(true);
    }
    private void OnDestroy()
    {
        ObserverModuleManager.S.UnRegisterEvent("刷新关卡层数",刷新关卡层数);
        ObserverModuleManager.S.UnRegisterEvent("显示失败弹窗",显示失败弹窗);
        ObserverModuleManager.S.UnRegisterEvent("显示胜利弹窗",显示胜利弹窗);
        ObserverModuleManager.S.UnRegisterEvent("设置丹药区域",Set丹药区域);
        ObserverModuleManager.S.UnRegisterEvent("通关新手引导",通关新手引导);
        ObserverModuleManager.S.UnRegisterEvent("首领出现",首领出现);
        ObserverModuleManager.S.UnRegisterEvent("刷新关卡进度",刷新关卡进度);
    }

    public void 通关新手引导(object[] obj)
    {
        对话框.gameObject.SetActive(true);
        引导Button.gameObject.SetActive(true);
        引导mask.gameObject.SetActive(true);
    }

    private void Start()
    {
        switch (LevelConfig.当前关卡类型)
        {
            case 关卡类型.洞天秘境:
                关卡名.text = "洞天福地";
                break;
            case 关卡类型.符文之地:
                关卡名.text = "符文之地";
                break;
            case 关卡类型.远古遗迹:
                关卡名.text = "远古遗迹";
                break;
            case 关卡类型.主线关卡:
                关卡名.text = LevelConfig.Get多语言主线关卡名(LevelConfig.当前主线关卡Type);
                break;
        }
    }

    public void Set神通进度条()
    {
        神通能量值.text = (int)FightController.S.当前神通能量+"/"+(int)属性config.总属性.神通最大值;
        神通能量Slider.value = FightController.S.当前神通能量/属性config.总属性.神通最大值;
    }

    private void Update()
    {
        // 后台挂机时 FightWindow 不可见（场景非活跃但本窗口仍 active），
        // 跳过每帧的神通条字符串拼接与强制布局重建——挂机整晚这是最大的持续分配源
        if (!FightController.表现层激活) return;
        Set神通进度条();
    }

    public void 显示胜利弹窗(object[] obj)
    {
        胜利弹窗.gameObject.SetActive(true);
    }

    public void Set关卡层数()
    {
        if (LevelConfig.当前关卡类型==关卡类型.主线关卡&&LevelConfig.当前主线关卡Type == 主线关卡Type.混沌虚空)
        {
            层数.gameObject.SetActive(true);
            层数count.text = LevelConfig.战斗混沌虚空层数.ToString();
        }
        else
        {
            层数.gameObject.SetActive(false);
        }
    }

    public void 刷新关卡层数(object[] obj)
    {
        Set关卡层数();
    }
    private void Awake()
    {
        ObserverModuleManager.S.RegisterEvent("刷新关卡层数",刷新关卡层数);
        ObserverModuleManager.S.RegisterEvent("显示失败弹窗",显示失败弹窗);
        ObserverModuleManager.S.RegisterEvent("显示胜利弹窗",显示胜利弹窗);
        ObserverModuleManager.S.RegisterEvent("设置丹药区域",Set丹药区域);
        ObserverModuleManager.S.RegisterEvent("通关新手引导",通关新手引导);
        ObserverModuleManager.S.RegisterEvent("首领出现",首领出现);
        ObserverModuleManager.S.RegisterEvent("刷新关卡进度",刷新关卡进度);
        Set倍速Button();
        Set神通进度条();
        Set关卡层数();
        引导Button.onClick.AddListener(() =>
        {
            if (引导Count == 0)
            {
                引导Count++;
                对话框Text.text = "还有洞天秘境可以获得突破时需要的灵物，远古遗迹里可以获得效果强大的神物。";
            }else if (引导Count == 1)
            {
                引导Count++;
                对话框Text.text = "更多的功能会随着道友的境界提升而一步步解锁，后面就交给道友自己摸索啦，祝道友早日证道大罗！";
            }
            else if (引导Count == 2)
            {
                对话框.gameObject.SetActive(false);
                引导Button.gameObject.SetActive(false);
                引导mask.gameObject.SetActive(false);
            }
        });
        exitButton.onClick.AddListener(() =>
        {
            Time.timeScale = 0;
            退出确认弹窗.gameObject.SetActive(true);
        });
        返回道场.onClick.AddListener(() =>
        {
            if (PlayerData.S.最大主线关卡 <= 主线关卡Type.花果山)
            {
                ObserverModuleManager.S.SendEvent("SendUIToast","通关花果山后解锁");
                return;
            }
            StartCoroutine(ReturnToDojo());
        });

        IEnumerator ReturnToDojo()
        {
            ObserverModuleManager.S.SendEvent("播放BGM",true);
            Scene uiScene = SceneManager.GetSceneByName("UIScene");

            if (!uiScene.IsValid() || !uiScene.isLoaded)
            {
                // 异步加载并等待完成
                yield return SceneManager.LoadSceneAsync("UIScene", LoadSceneMode.Additive);
                uiScene = SceneManager.GetSceneByName("UIScene");
            }

            if (uiScene.IsValid() && uiScene.isLoaded)
            {
                SceneManager.SetActiveScene(uiScene);
            }

            WindowController.S.打开窗口(WindowController.S.MainWindow);
            content.gameObject.SetActive(false);
            // 双场景并存后重建一次 UGUI 全局画布排序（等价手动改一次 sortingOrder）
            QueueController.S.下一帧刷新画布排序();
        }
        设置Button.onClick.AddListener(() =>
        {
            GameObject obj=Instantiate(Resources.Load("Prefabs/Window/设置界面"),canvas.transform)as GameObject;
            obj.transform.SetAsLastSibling();
            WindowController.强制刷新画布排序(obj);
        });
        倍速Button1.onClick.AddListener(() =>
        {
            if (PlayerData.S.关卡倍速 == 1) return;
            PlayerData.S.关卡倍速 = 1;
            Set倍速Button();
            Time.timeScale = 1;
        });
        倍速Button2.onClick.AddListener(() =>
        {
            if (PlayerData.S.关卡倍速 == 2f) return;
            PlayerData.S.关卡倍速 = 2f;
            Set倍速Button();
            Time.timeScale = 2f;
        });
        倍速Button3.onClick.AddListener(() =>
        {
            if (PlayerData.S.历史最高境界 < JingJieType.金丹)
            {
                ObserverModuleManager.S.SendEvent("播放音效",音效Type.错误);
                ObserverModuleManager.S.SendEvent("SendUIToast","金丹境界解锁");
                return;
            }
            if (PlayerData.S.关卡倍速 == 3) return;
            PlayerData.S.关卡倍速 = 3;
            Set倍速Button();
            Time.timeScale = 3;
        });
        
        倍速Button4.onClick.AddListener(() =>
        {
            if (PlayerData.S.历史最高境界 < JingJieType.化神)
            {
                ObserverModuleManager.S.SendEvent("播放音效",音效Type.错误);
                ObserverModuleManager.S.SendEvent("SendUIToast","化神境界解锁");
                return;
            }
            if (PlayerData.S.关卡倍速 == 4f) return;
            PlayerData.S.关卡倍速 = 4;
            Set倍速Button();
            Time.timeScale = 4;
        });
    }
}
