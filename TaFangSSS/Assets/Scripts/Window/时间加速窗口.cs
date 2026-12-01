using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 时间加速窗口 : MonoBehaviour
{
    public Button exitButton;
    public Button maskButton;
    
    public Button Button1;
    public Button Button12;
    public Button Button14;
    public Button Button16;
    public Button Button18;
    public Button Button20;
    public Button Button25;
    public Button Button30;

    public TextMeshProUGUI 功德消耗;

    private void Start()
    {
        功德消耗.text = "功德消耗：" + PlayerData.S.格式化数字(道场Config.时间倍速功德数[PlayerData.S.功德时间倍速Type]) + "/每道年";
        maskButton.onClick.AddListener(() =>
        {
            gameObject.gameObject.SetActive(false);
        });
        exitButton.onClick.AddListener(() =>
        {
            gameObject.gameObject.SetActive(false);
        });
        Button1.onClick.AddListener(() =>
        {
            PlayerData.S.功德时间倍速 = 1;
            PlayerData.S.功德时间倍速Type = 功德时间倍速Type.T1;
            
            功德消耗.text = "功德消耗：" + PlayerData.S.格式化数字(道场Config.时间倍速功德数[PlayerData.S.功德时间倍速Type]) + "/每道年";

        });
        Button12.onClick.AddListener(() =>
        {
            PlayerData.S.功德时间倍速 = 1.2f;
            PlayerData.S.功德时间倍速Type = 功德时间倍速Type.T12;
            功德消耗.text = "功德消耗：" + PlayerData.S.格式化数字(道场Config.时间倍速功德数[PlayerData.S.功德时间倍速Type]) + "/每道年";

        });
        Button14.onClick.AddListener(() =>
        {
            PlayerData.S.功德时间倍速 = 1.4f;
            PlayerData.S.功德时间倍速Type = 功德时间倍速Type.T14;
            功德消耗.text = "功德消耗：" + PlayerData.S.格式化数字(道场Config.时间倍速功德数[PlayerData.S.功德时间倍速Type]) + "/每道年";

        });
        Button16.onClick.AddListener(() =>
        {
            PlayerData.S.功德时间倍速 = 1.6f;
            PlayerData.S.功德时间倍速Type = 功德时间倍速Type.T16;
            功德消耗.text = "功德消耗：" + PlayerData.S.格式化数字(道场Config.时间倍速功德数[PlayerData.S.功德时间倍速Type]) + "/每道年";

        });
        Button18.onClick.AddListener(() =>
        {
            PlayerData.S.功德时间倍速 = 1.8f;
            PlayerData.S.功德时间倍速Type = 功德时间倍速Type.T18;
            功德消耗.text = "功德消耗：" + PlayerData.S.格式化数字(道场Config.时间倍速功德数[PlayerData.S.功德时间倍速Type]) + "/每道年";

        });
        Button20.onClick.AddListener(() =>
        {
            PlayerData.S.功德时间倍速 = 2;
            PlayerData.S.功德时间倍速Type = 功德时间倍速Type.T2;
            功德消耗.text = "功德消耗：" + PlayerData.S.格式化数字(道场Config.时间倍速功德数[PlayerData.S.功德时间倍速Type]) + "/每道年";

        });
        Button25.onClick.AddListener(() =>
        {
            PlayerData.S.功德时间倍速 = 2.5f;
            PlayerData.S.功德时间倍速Type = 功德时间倍速Type.T25;
            功德消耗.text = "功德消耗：" + PlayerData.S.格式化数字(道场Config.时间倍速功德数[PlayerData.S.功德时间倍速Type]) + "/每道年";

        });
        Button30.onClick.AddListener(() =>
        {
            PlayerData.S.功德时间倍速 = 3;
            PlayerData.S.功德时间倍速Type = 功德时间倍速Type.T30;
            功德消耗.text = "功德消耗：" + PlayerData.S.格式化数字(道场Config.时间倍速功德数[PlayerData.S.功德时间倍速Type]) + "/每道年";

        });
    }
}
