using System;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 孵化品级筛选Item : MonoBehaviour
{
    public Button btn;
    public TextMeshProUGUI text;
    [NonSerialized] public QualityType QualityType;

    public void SetItem()
    {
        if (QualityType == QualityType.None)
        {
            text.text = 多语言Config.Get多语言(426);
        }
        else
        {
            text.text = PropConfig.多语言QualityNameDic[QualityType];
        }
    }

    private void Start()
    {
        btn.onClick.AddListener(() =>
        {
            ObserverModuleManager.S.SendEvent("孵化品级筛选", QualityType);
        });
    }
}
