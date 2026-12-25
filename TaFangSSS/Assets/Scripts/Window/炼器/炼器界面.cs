using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class 炼器界面 : MonoBehaviour
{
    public Button 详情Button;
    public GameObject 详情界面;
    public Button exitButton;
    public Button 仙石镶嵌Button;
    public Button 法器洗练Button;
    public Button 仙石重铸Button;
    public Button 符文附魔Button;
    public Button 符文熔炼Button;
    public Button 法器打造Button;
    public Button 符文洗练Button;
    public Button 符文融合Button;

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

    private void 绑定导航(GameObject panel)
    {
        Transform root = panel.transform.Find("导航");
        string[] 页签名 = { "法器打造", "法器洗练", "仙石镶嵌", "仙石重铸", "符文附魔", "符文熔炼", "符文洗练", "符文融合" };
        int[] 页签类型 = { 6, 2, 1, 3, 4, 5, 7, 8 };
        for (int i = 0; i < 页签名.Length; i++)
        {
            int 类型 = 页签类型[i];
            root.Find(页签名[i]).GetComponent<Button>().onClick.AddListener(() =>
            {
                显示类型 = 类型;
                Show();
            });
        }
        root.Find("详情").GetComponent<Button>().onClick.AddListener(() => 详情界面.SetActive(true));
        root.Find("关闭").GetComponent<Button>().onClick.AddListener(() => gameObject.SetActive(false));
    }

    public void Set按钮()
    {
        switch (显示类型)
        {
            case 1:
                仙石镶嵌Button.image.sprite = ResourcesConfig.古朴按钮亮;
                法器洗练Button.image.sprite = ResourcesConfig.古朴按钮暗;
                仙石重铸Button.image.sprite = ResourcesConfig.古朴按钮暗;
                符文附魔Button.image.sprite = ResourcesConfig.古朴按钮暗;
                符文熔炼Button.image.sprite = ResourcesConfig.古朴按钮暗;
                法器打造Button.image.sprite = ResourcesConfig.古朴按钮暗;
                符文洗练Button.image.sprite = ResourcesConfig.古朴按钮暗;
                符文融合Button.image.sprite = ResourcesConfig.古朴按钮暗;

                break;
            case 2:
                仙石镶嵌Button.image.sprite = ResourcesConfig.古朴按钮暗;
                法器洗练Button.image.sprite = ResourcesConfig.古朴按钮亮;
                仙石重铸Button.image.sprite = ResourcesConfig.古朴按钮暗;
                符文附魔Button.image.sprite = ResourcesConfig.古朴按钮暗;
                符文熔炼Button.image.sprite = ResourcesConfig.古朴按钮暗;
                法器打造Button.image.sprite = ResourcesConfig.古朴按钮暗;
                符文洗练Button.image.sprite = ResourcesConfig.古朴按钮暗;
                符文融合Button.image.sprite = ResourcesConfig.古朴按钮暗;

                break;
            case 3:
                仙石镶嵌Button.image.sprite = ResourcesConfig.古朴按钮暗;
                法器洗练Button.image.sprite = ResourcesConfig.古朴按钮暗;
                仙石重铸Button.image.sprite = ResourcesConfig.古朴按钮亮;
                符文附魔Button.image.sprite = ResourcesConfig.古朴按钮暗;
                符文熔炼Button.image.sprite = ResourcesConfig.古朴按钮暗;
                法器打造Button.image.sprite = ResourcesConfig.古朴按钮暗;
                符文洗练Button.image.sprite = ResourcesConfig.古朴按钮暗;
                符文融合Button.image.sprite = ResourcesConfig.古朴按钮暗;

                break;
            case 4:
                仙石镶嵌Button.image.sprite = ResourcesConfig.古朴按钮暗;
                法器洗练Button.image.sprite = ResourcesConfig.古朴按钮暗;
                仙石重铸Button.image.sprite = ResourcesConfig.古朴按钮暗;
                符文附魔Button.image.sprite = ResourcesConfig.古朴按钮亮;
                符文熔炼Button.image.sprite = ResourcesConfig.古朴按钮暗;
                法器打造Button.image.sprite = ResourcesConfig.古朴按钮暗;
                符文洗练Button.image.sprite = ResourcesConfig.古朴按钮暗;
                符文融合Button.image.sprite = ResourcesConfig.古朴按钮暗;

                break;
            case 5:
                仙石镶嵌Button.image.sprite = ResourcesConfig.古朴按钮暗;
                法器洗练Button.image.sprite = ResourcesConfig.古朴按钮暗;
                仙石重铸Button.image.sprite = ResourcesConfig.古朴按钮暗;
                符文附魔Button.image.sprite = ResourcesConfig.古朴按钮暗;
                符文熔炼Button.image.sprite = ResourcesConfig.古朴按钮亮;
                法器打造Button.image.sprite = ResourcesConfig.古朴按钮暗;
                符文洗练Button.image.sprite = ResourcesConfig.古朴按钮暗;
                符文融合Button.image.sprite = ResourcesConfig.古朴按钮暗;

                break;
            
            case 6:
                仙石镶嵌Button.image.sprite = ResourcesConfig.古朴按钮暗;
                法器洗练Button.image.sprite = ResourcesConfig.古朴按钮暗;
                仙石重铸Button.image.sprite = ResourcesConfig.古朴按钮暗;
                符文附魔Button.image.sprite = ResourcesConfig.古朴按钮暗;
                符文熔炼Button.image.sprite = ResourcesConfig.古朴按钮暗;
                法器打造Button.image.sprite = ResourcesConfig.古朴按钮亮;
                符文洗练Button.image.sprite = ResourcesConfig.古朴按钮暗;
                符文融合Button.image.sprite = ResourcesConfig.古朴按钮暗;
                break;
            case 7:
                仙石镶嵌Button.image.sprite = ResourcesConfig.古朴按钮暗;
                法器洗练Button.image.sprite = ResourcesConfig.古朴按钮暗;
                仙石重铸Button.image.sprite = ResourcesConfig.古朴按钮暗;
                符文附魔Button.image.sprite = ResourcesConfig.古朴按钮暗;
                符文熔炼Button.image.sprite = ResourcesConfig.古朴按钮暗;
                法器打造Button.image.sprite = ResourcesConfig.古朴按钮暗;
                符文洗练Button.image.sprite = ResourcesConfig.古朴按钮亮;
                符文融合Button.image.sprite = ResourcesConfig.古朴按钮暗;
                break;
            case 8:
                仙石镶嵌Button.image.sprite = ResourcesConfig.古朴按钮暗;
                法器洗练Button.image.sprite = ResourcesConfig.古朴按钮暗;
                仙石重铸Button.image.sprite = ResourcesConfig.古朴按钮暗;
                符文附魔Button.image.sprite = ResourcesConfig.古朴按钮暗;
                符文熔炼Button.image.sprite = ResourcesConfig.古朴按钮暗;
                法器打造Button.image.sprite = ResourcesConfig.古朴按钮暗;
                符文洗练Button.image.sprite = ResourcesConfig.古朴按钮暗;
                符文融合Button.image.sprite = ResourcesConfig.古朴按钮亮;
                break;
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
        详情Button.onClick.AddListener(() =>
        {
            详情界面.SetActive(true);
        });
        exitButton.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });
        仙石镶嵌Button.onClick.AddListener(() =>
        {
            显示类型 = 1;
            Show();
        });
        法器洗练Button.onClick.AddListener(() =>
        {
            显示类型 = 2;
            Show();
        });
        仙石重铸Button.onClick.AddListener(() =>
        {
            显示类型 = 3;
            Show();
        });
        符文附魔Button.onClick.AddListener(() =>
        {
            显示类型 = 4;
            Show();
        });
        符文熔炼Button.onClick.AddListener(() =>
        {
            显示类型 = 5;
            Show();
        });
        法器打造Button.onClick.AddListener(() =>
        {
            显示类型 = 6;
            Show();
        });
        符文洗练Button.onClick.AddListener(() =>
        {
            显示类型 = 7;
            Show();
        });
        符文融合Button.onClick.AddListener(() =>
        {
            显示类型 = 8;
            Show();
        });
        绑定导航(法器打造Panel);
        绑定导航(法器洗练Panel);
        绑定导航(仙石镶嵌Panel);
        绑定导航(仙石重铸Panel);
        绑定导航(符文附魔Panel);
        绑定导航(符文熔炼Panel);
        绑定导航(符文洗练Panel);
        绑定导航(符文融合Panel);
    }

    public void Show()
    {
        详情Button.gameObject.SetActive(显示类型 != 6);
        Set按钮();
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
