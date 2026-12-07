using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class 道宝界面 : MonoBehaviour
{
    public Button 详情Button1;
    public GameObject 详情界面;
    public Button exitButton;
    public GameObject content;
    public Button 羁绊Button;
    public GameObject 羁绊弹窗;
    public TextMeshProUGUI 总修炼速度加成;

    public 道宝详情弹窗 道宝详情弹窗;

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
            else
            {
                gameObject.SetActive(false);
            }
        }
    }

    private void OnEnable()
    {
        道宝详情弹窗.gameObject.SetActive(false);
        总修炼速度加成.text = 道宝Config.Get道宝总修炼速度() + "%";
        foreach (Transform item in content.transform)
        {
            Destroy(item.gameObject);
        }

        foreach (var item in 道宝Config.多语言道宝QualityNameDic)
        {
            var 道宝种类item = Instantiate(Resources.Load("Prefabs/Window/道宝种类item"), content.transform)
                .GetComponent<道宝种类item>();
            道宝种类item.道宝Quality = item.Key;
            道宝种类item.SetItem();
        }
    }

    public void 显示道宝详情弹窗(object[] obj)
    {
        道宝Type type=(道宝Type)obj[0];
        道宝详情弹窗.道宝Type = type;
        道宝详情弹窗.gameObject.SetActive(true);
    }

    private void OnDestroy()
    {
        ObserverModuleManager.S.UnRegisterEvent("显示道宝详情弹窗",显示道宝详情弹窗);
    }

    private void Start()
    {
        ObserverModuleManager.S.RegisterEvent("显示道宝详情弹窗",显示道宝详情弹窗);
        详情Button1.onClick.AddListener(() =>
        {
            详情界面.SetActive(true);
        });
        羁绊Button.onClick.AddListener(() =>
        {
            羁绊弹窗.gameObject.SetActive(true);
        });
        exitButton.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });
    }
}
