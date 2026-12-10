using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class 符文确认附魔弹窗 : MonoBehaviour
{
    public TextMeshProUGUI name;
    public Button 返回Button;
    public Button 确认Button;
    public Button maskButton;
    private void OnEnable()
    {
        name.text = 符文Config.多语言符文名Dic[HeroWindowController.S.当前符文附魔符文.type];
        name.colorGradientPreset = ResourcesConfig.Get品质TMP(HeroWindowController.S.当前符文附魔符文.quality);
    }

    private void Start()
    {
        返回Button.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });
        maskButton.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });
        确认Button.onClick.AddListener(() =>
        {
            var 法器 = HeroWindowController.S.当前符文附魔法器;
            var 新符文 = HeroWindowController.S.当前符文附魔符文;
            // 只允许消耗背包里真实存在的符文：身上的符文再次附魔等于没消耗，直接拦截
            var 背包 = 新符文 == null ? null : PlayerData.S.Get符文List(新符文.quality);
            if (背包 == null || !背包.Remove(新符文))
            {
                ObserverModuleManager.S.SendEvent("SendUIToast", "请从背包中选择附魔符文");
                gameObject.SetActive(false);
                return;
            }

            法器.符文 = 新符文;
            HeroWindowController.S.当前符文附魔符文 = null;
            ObserverModuleManager.S.SendEvent("刷新符文附魔Panel");
            ObserverModuleManager.S.SendEvent("SendUIToast","附魔成功");
            PlayerData.S.任务完成字典[任务Type.符文附魔] = true;
            ObserverModuleManager.S.SendEvent("刷新任务栏");

            gameObject.SetActive(false);
        });
    }
}
