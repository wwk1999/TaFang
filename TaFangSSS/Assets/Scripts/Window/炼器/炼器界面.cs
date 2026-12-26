using System;
using UnityEngine;
using UnityEngine.UI;

public class 炼器界面 : MonoBehaviour
{
    public GameObject 导航;
    public GameObject 详情界面;
    public Button exitButton;

    public GameObject 仙石镶嵌Panel;
    public GameObject 法器洗练Panel;
    public GameObject 仙石重铸Panel;
    public GameObject 符文附魔Panel;
    public GameObject 符文熔炼Panel;
    public GameObject 法器打造Panel;
    public GameObject 符文洗练Panel;
    public GameObject 符文融合Panel;

    public GameObject 仙石确认镶嵌弹窗;
    public GameObject 符文确认附魔弹窗;
    public GameObject 洗练确认保留弹窗;
    public GameObject 重铸确认保留弹窗;

    // 通用导航的页签顺序与对应的页面编号
    static readonly string[] 页签名 = { "法器打造", "法器洗练", "仙石镶嵌", "仙石重铸", "符文附魔", "符文熔炼", "符文洗练", "符文融合" };
    static readonly int[] 页签类型 = { 6, 2, 1, 3, 4, 5, 7, 8 };


    private int 显示类型 = 6;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (仙石确认镶嵌弹窗.activeSelf)
            {
                仙石确认镶嵌弹窗.gameObject.SetActive(false);
            }
            else if (符文确认附魔弹窗.activeSelf)
            {
                符文确认附魔弹窗.gameObject.SetActive(false);
            }
            else if (洗练确认保留弹窗.activeSelf)
            {
                洗练确认保留弹窗.gameObject.SetActive(false);
            }
            else if (重铸确认保留弹窗.activeSelf)
            {
                重铸确认保留弹窗.gameObject.SetActive(false);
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

    public void 显示炼器界面(object[] obj)
    {
        int value = (int)obj[0];
        显示类型 = value;
        Show();
    }

    private void OnDestroy()
    {
        ObserverModuleManager.S.UnRegisterEvent("显示炼器界面",显示炼器界面);
    }

    private void Start()
    {
        ObserverModuleManager.S.RegisterEvent("显示炼器界面",显示炼器界面);

        // 导航只有一份，所有页面共用
        if (导航 == null)
        {
            Transform canvas = transform.Find("Canvas");
            if (canvas != null)
            {
                Transform 导航root = canvas.Find("导航");
                if (导航root != null) 导航 = 导航root.gameObject;
            }
        }

        if (exitButton == null)
        {
            Transform 退出 = transform.Find("Canvas/bg/退出按钮/icon");
            if (退出 != null) exitButton = 退出.GetComponent<Button>();
        }
        if (exitButton != null)
        {
            exitButton.onClick.AddListener(() =>
            {
                gameObject.SetActive(false);
            });
        }

        if (导航 != null)
        {
            for (int i = 0; i < 页签名.Length; i++)
            {
                int 类型 = 页签类型[i];
                Transform 页签节点 = 导航.transform.Find(页签名[i]);
                Button 页签 = 页签节点 == null ? null : 页签节点.GetComponent<Button>();
                if (页签 == null) continue;
                页签.onClick.AddListener(() =>
                {
                    显示类型 = 类型;
                    Show();
                });
            }
            Transform 详情 = 导航.transform.Find("详情");
            if (详情 != null && 详情.GetComponent<Button>() != null)
            {
                详情.GetComponent<Button>().onClick.AddListener(() =>
                {
                    详情界面.SetActive(true);
                });
            }
            Transform 关闭 = 导航.transform.Find("关闭");
            if (关闭 != null && 关闭.GetComponent<Button>() != null)
            {
                关闭.GetComponent<Button>().onClick.AddListener(() =>
                {
                    gameObject.SetActive(false);
                });
            }
        }
    }

    public void Show()
    {
        仙石镶嵌Panel.SetActive(false);
        法器洗练Panel.SetActive(false);
        仙石重铸Panel.SetActive(false);
        符文附魔Panel.SetActive(false);
        符文熔炼Panel.SetActive(false);
        法器打造Panel.SetActive(false);
        符文洗练Panel.SetActive(false);
        符文融合Panel.SetActive(false);
        switch (显示类型)
        {
            case 1:
                仙石镶嵌Panel.SetActive(true);
                break;
            case 2:
                法器洗练Panel.SetActive(true);
                break;
            case 3:
                仙石重铸Panel.SetActive(true);
                break;
            case 4:
                符文附魔Panel.SetActive(true);
                break;
            case 5:
                符文熔炼Panel.SetActive(true);
                break;
            case 6:
                法器打造Panel.SetActive(true);
                break;
            case 7:
                符文洗练Panel.SetActive(true);
                break;
            case 8:
                符文融合Panel.SetActive(true);
                break;
        }
    }
}
