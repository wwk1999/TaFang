using System;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 孵化血脉筛选Item : MonoBehaviour
{
    public Button btn;
    public TextMeshProUGUI text;
    [NonSerialized] public 血脉Type 血脉Type;

    public void SetItem()
    {
        if (血脉Type == 血脉Type.None)
        {
            text.text = 多语言Config.Get多语言(426);
        }
        else
        {
            text.text = 灵兽坊Config.多语言血脉Name[血脉Type];
        }
    }

    private void Start()
    {
        btn.onClick.AddListener(() =>
        {
            ObserverModuleManager.S.SendEvent("孵化血脉筛选", 血脉Type);
        });
    }
}
