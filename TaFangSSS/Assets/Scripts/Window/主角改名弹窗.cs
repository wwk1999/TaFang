using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 主角改名弹窗 : MonoBehaviour
{
    public Button 确认Button;
    public Button 取消Button;
    public Button maskButton;
    public Button 关闭Button;
    public TMP_InputField input;

    private void Start()
    {
        取消Button.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });
        maskButton.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });
        关闭Button.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });
        确认Button.onClick.AddListener(() =>
        {
            if (input.text.Length <= 0)
            {
                ObserverModuleManager.S.SendEvent("SendUIToast","请输入主角名");
                return;
            }
            PlayerData.S.Name = input.text;
            ObserverModuleManager.S.SendEvent("刷新背包");
            gameObject.SetActive(false);
        });
    }
}
