using System;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 孵化性别筛选Item : MonoBehaviour
{
    public Button btn;
    public TextMeshProUGUI text;
    [NonSerialized] public 性别 性别;

    public void SetItem()
    {
        if (性别 == 性别.None)
        {
            text.text = 多语言Config.Get多语言(426);
        }
        else
        {
            if (性别 == 性别.公)
            {
                text.text = 多语言Config.Get多语言(661);
            }
            else
            {
                text.text = 多语言Config.Get多语言(662);
            }
        }
    }

    private void Start()
    {
        btn.onClick.AddListener(() =>
        {
            ObserverModuleManager.S.SendEvent("孵化性别筛选", 性别);
        });
    }
}
