using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 宝物方案改名弹窗 : MonoBehaviour
{
    [NonSerialized] public int index;
    public Button 确认Button;
    public Button 取消Button;
    public Button maskButton;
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
        确认Button.onClick.AddListener(() =>
        {
            if (input.text.Length <= 0)
            {
                ObserverModuleManager.S.SendEvent("SendUIToast","请输入方案名");
                return;
            }

            switch (index)
            {
                case 1:
                    PlayerData.S.宝物方案一名=input.text;
                    break;
                case 2:
                    PlayerData.S.宝物方案二名=input.text;
                    break;
                case 3:
                    PlayerData.S.宝物方案三名=input.text;
                    break;
                case 4:
                    PlayerData.S.宝物方案四名=input.text;
                    break;
            }
            ObserverModuleManager.S.SendEvent("宝物方案改名");
            gameObject.SetActive(false);
        });
    }
}
