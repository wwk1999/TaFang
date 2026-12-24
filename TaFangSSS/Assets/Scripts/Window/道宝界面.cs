using System;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 道宝界面 : MonoBehaviour
{
    public Button 详情Button1;
    public GameObject 详情界面;
    public Button exitButton;
    public Button 羁绊Button;
    public GameObject 羁绊弹窗;

    public GameObject 内容Content;
    public GameObject 羁绊Content;

    public TextMeshProUGUI 总修炼速度加成;
    public TextMeshProUGUI 已激活数量;

    public 道宝详情弹窗 道宝详情弹窗;

    /// <summary>分组顺序：与道宝品质列表一致，5 组纵向滚动。</summary>
    static readonly 道宝Quality[] 分组顺序 =
    {
        道宝Quality.混沌至宝, 道宝Quality.先天至宝, 道宝Quality.功德至宝, 道宝Quality.先天灵宝, 道宝Quality.后天法宝
    };

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (道宝详情弹窗.gameObject.activeSelf)
            {
                道宝详情弹窗.gameObject.SetActive(false);
            }
            else if (羁绊弹窗.activeSelf)
            {
                羁绊弹窗.SetActive(false);
            }
            else if (详情界面.activeSelf)
            {
                详情界面.SetActive(false);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }
    }

    private void OnEnable()
    {
        Show();
    }

    public void Show()
    {
        道宝详情弹窗.gameObject.SetActive(false);
        总修炼速度加成.text = "+" + PlayerData.S.格式化数字(道宝Config.Get道宝总修炼速度()) + "%";

        foreach (Transform item in 内容Content.transform)
        {
            Destroy(item.gameObject);
        }

        foreach (var quality in 分组顺序)
        {
            var 分组 = Instantiate(Resources.Load<GameObject>("Prefabs/Window/道宝分组item"), 内容Content.transform)
                .GetComponent<道宝分组item>();
            分组.道宝Quality = quality;
            分组.显示名字 = quality != 道宝Quality.功德至宝;
            分组.SetItem();
        }

        刷新羁绊();
    }

    /// <summary>右侧只列已激活的羁绊（所有成员都已解锁）。</summary>
    private void 刷新羁绊()
    {
        foreach (Transform item in 羁绊Content.transform)
        {
            Destroy(item.gameObject);
        }

        int 已激活 = 0;
        foreach (var 羁绊 in 道宝Config.羁绊配置)
        {
            bool 激活 = true;
            foreach (var type in 羁绊.Value.所需道宝列表)
            {
                if (PlayerData.S.道宝LevelDic[type] <= 0)
                {
                    激活 = false;
                    break;
                }
            }
            if (!激活) continue;

            已激活++;
            var 卡片 = Instantiate(Resources.Load<GameObject>("Prefabs/Window/道宝羁绊item"), 羁绊Content.transform)
                .GetComponent<道宝羁绊item>();
            卡片.羁绊Type = 羁绊.Key;
            卡片.SetItem();
        }

        已激活数量.text = 已激活 + " / " + 道宝Config.羁绊配置.Count;
    }

    public void 显示道宝详情弹窗(object[] obj)
    {
        道宝Type type = (道宝Type)obj[0];
        道宝详情弹窗.道宝Type = type;
        道宝详情弹窗.gameObject.SetActive(true);
    }

    public void 显示道宝羁绊弹窗(object[] obj)
    {
        羁绊弹窗.SetActive(true);
    }

    private void OnDestroy()
    {
        ObserverModuleManager.S.UnRegisterEvent("显示道宝详情弹窗", 显示道宝详情弹窗);
        ObserverModuleManager.S.UnRegisterEvent("显示道宝羁绊弹窗", 显示道宝羁绊弹窗);
    }

    private void Start()
    {
        ObserverModuleManager.S.RegisterEvent("显示道宝详情弹窗", 显示道宝详情弹窗);
        ObserverModuleManager.S.RegisterEvent("显示道宝羁绊弹窗", 显示道宝羁绊弹窗);
        详情Button1.onClick.AddListener(() =>
        {
            详情界面.SetActive(true);
        });
        羁绊Button.onClick.AddListener(() =>
        {
            羁绊弹窗.SetActive(true);
        });
        exitButton.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });
    }
}
