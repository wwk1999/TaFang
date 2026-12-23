using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 招募成功弹窗 : MonoBehaviour
{
    [NonSerialized]public bool Is10 = false;
    [NonSerialized]public bool IsGaoJi = false;
    [NonSerialized]public PropType Item1Type;
    [NonSerialized]public Dictionary<int,PropType>list = new Dictionary<int,PropType>();

    /// <summary>单次招募结果版（788×584）</summary>
    public GameObject 单次版;
    /// <summary>十连招募结果版（1266×750）</summary>
    public GameObject 十次版;
    /// <summary>题签副标题：普通招募/高级招募 + 一次/十次</summary>
    public TextMeshProUGUI 副标题;
    public GameObject Content;
    public 招募成功item item;
    public Button maskbutton;
    public Button ZhaoMu1Button;
    public Button ZhaoMu10Button;
    public Button ZhaoMu1Button10;
    public Button ZhaoMu10Button10;
    public Button exitButton;
    /// <summary>十连结果版的关闭按钮</summary>
    public Button exitButton10;

    private void Start()
    {
        if (exitButton != null)
        {
            exitButton.onClick.AddListener(() =>
            {
                gameObject.SetActive(false);
            });
        }
        if (exitButton10 != null)
        {
            exitButton10.onClick.AddListener(() =>
            {
                gameObject.SetActive(false);
            });
        }
        if (maskbutton != null)
        {
            maskbutton.onClick.AddListener(() =>
            {
                gameObject.SetActive(false);
            });
        }

        绑定招募按钮(ZhaoMu1Button, false);
        绑定招募按钮(ZhaoMu1Button10, false);
        绑定招募按钮(ZhaoMu10Button, true);
        绑定招募按钮(ZhaoMu10Button10, true);
    }

    private void 绑定招募按钮(Button 按钮, bool 十连)
    {
        if (按钮 == null)
        {
            return;
        }
        按钮.onClick.AddListener(() =>
        {
            if (十连)
            {
                点击招募十次();
            }
            else
            {
                点击招募一次();
            }
        });
    }

    private void 点击招募一次()
    {
        if (IsGaoJi)
        {
            if (PlayerData.S.PropListDic[PropType.高级招募卷] < 1)
            {
                ObserverModuleManager.S.SendEvent("播放音效",音效Type.错误);

                ObserverModuleManager.S.SendEvent("SendUIToast","招募卷数量不足");
                return;
            }
            PlayerData.S.PropListDic[PropType.高级招募卷]--;
            PlayerData.S.招募积分 += 5;

            Item1Type = ZhaoMuConfig.GaoJiZhaoMu();
        }
        else
        {
            if (PlayerData.S.PropListDic[PropType.招募卷] < 1)
            {
                ObserverModuleManager.S.SendEvent("播放音效",音效Type.错误);

                ObserverModuleManager.S.SendEvent("SendUIToast","招募卷数量不足");
                return;
            }
            PlayerData.S.PropListDic[PropType.招募卷]--;
            PlayerData.S.招募积分 += 1;
            Item1Type = ZhaoMuConfig.NormalZhaoMu();
        }

        Is10 = false;
        招募一次();
        ObserverModuleManager.S.SendEvent("刷新招募界面");
    }

    private void 点击招募十次()
    {
        list.Clear();
        if (IsGaoJi)
        {
            if (PlayerData.S.PropListDic[PropType.高级招募卷] < 10)
            {
                ObserverModuleManager.S.SendEvent("播放音效",音效Type.错误);

                ObserverModuleManager.S.SendEvent("SendUIToast", "招募卷数量不足");
                return;
            }
            for (int i = 0; i < 10; i++)
            {
                list[i] = ZhaoMuConfig.GaoJiZhaoMu();
            }
            PlayerData.S.PropListDic[PropType.高级招募卷]-=10;
            PlayerData.S.招募积分 += 50;
        }
        else
        {
            if (PlayerData.S.PropListDic[PropType.招募卷] < 10)
            {
                ObserverModuleManager.S.SendEvent("播放音效",音效Type.错误);

                ObserverModuleManager.S.SendEvent("SendUIToast","招募卷数量不足");
                return;
            }
            PlayerData.S.PropListDic[PropType.招募卷]-=10;
            for (int i = 0; i < 10; i++)
            {
                list[i]=ZhaoMuConfig.NormalZhaoMu();
            }
            PlayerData.S.招募积分 += 10;
        }

        Is10 = true;
        StopAllCoroutines();
        StartCoroutine(招募十次());
    }

    public void 招募一次()
    {
        设置按钮可点(true);
        if (单次版 != null)
        {
            单次版.SetActive(true);
        }
        if (十次版 != null)
        {
            十次版.SetActive(false);
        }
        刷新副标题();

        if (item != null)
        {
            item.propType=Item1Type;
            item.SetItem();
            Animator 动画 = item.GetComponent<Animator>();
            if (动画 != null)
            {
                动画.Play("ZhaoMuItem1",0,0);
            }
            item.gameObject.SetActive(true);
        }
        PlayerData.S.HeroDataDic[PropConfig.PropToHeroDic[Item1Type]].元神++;
    }

    public IEnumerator 招募十次()
    {
        设置按钮可点(false);

        if (单次版 != null)
        {
            单次版.SetActive(false);
        }
        if (十次版 != null)
        {
            十次版.SetActive(true);
        }
        刷新副标题();

        if (item != null)
        {
            item.gameObject.SetActive(false);
        }
        foreach (Transform child in Content.transform)
        {
            Destroy(child.gameObject);
        }

        for (int i = 0; i < 10; i++)
        {
            PlayerData.S.HeroDataDic[PropConfig.PropToHeroDic[list[i]]].元神++;
        }

        for (int i=0;i<10;i++)
        {
            GameObject 预制体 = Resources.Load<GameObject>("Prefabs/Window/招募成功item");
            招募成功item ZhaoMuitem = Instantiate(预制体, Content.transform).GetComponent<招募成功item>();
            ZhaoMuitem.propType = list[i];
            ZhaoMuitem.SetItem();
            yield return new  WaitForSeconds(0.2f);
        }
        ObserverModuleManager.S.SendEvent("刷新招募界面");
        设置按钮可点(true);
    }

    private void 设置按钮可点(bool 可点)
    {
        if (ZhaoMu1Button != null) ZhaoMu1Button.interactable = 可点;
        if (ZhaoMu10Button != null) ZhaoMu10Button.interactable = 可点;
        if (ZhaoMu1Button10 != null) ZhaoMu1Button10.interactable = 可点;
        if (ZhaoMu10Button10 != null) ZhaoMu10Button10.interactable = 可点;
    }

    /// <summary>题签副标题：普通/高级招募 + 一次/十次</summary>
    private void 刷新副标题()
    {
        if (副标题 == null)
        {
            return;
        }
        string 招募类型 = 多语言Config.Get多语言(IsGaoJi ? 518 : 517);
        string 次数 = 多语言Config.Get多语言(Is10 ? 728 : 727);
        副标题.text = 招募类型 + "　" + 次数;
    }

    private void OnEnable()
    {
        if (!Is10)
        {
            招募一次();
        }
        else
        {
            StopAllCoroutines();
            StartCoroutine(招募十次());
        }
    }
}
