using System;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 赌坊item : MonoBehaviour
{
    public Image bg;
    public Image 建筑;
    public GameObject 选中框;
    public TextMeshProUGUI name;
    public TextMeshProUGUI count;
    public GameObject 首仓价格;

    [NonSerialized] public 赌坊Type 赌坊Type;
    [NonSerialized] public bool 是否选中;

    private Button 按钮;

    private void Awake()
    {
        if (bg == null) return;
        // 预制体只有背景 Image，运行时在根节点补按钮；点击子节点图形会向上冒泡到根节点按钮
        bg.raycastTarget = true;
        按钮 = GetComponent<Button>();
        if (按钮 == null) 按钮 = gameObject.AddComponent<Button>();
        按钮.targetGraphic = bg;
        按钮.onClick.AddListener(点击);
    }

    private void OnDestroy()
    {
        if (按钮 != null) 按钮.onClick.RemoveListener(点击);
    }

    private void 点击()
    {
        if (赌坊Type == 赌坊Type.None) return;
        ObserverModuleManager.S.SendEvent("赌坊Item点击", 赌坊Type);
    }

    public void SetItem()
    {
        if (bg == null) return;

        int 坊 = (int)赌坊Type;
        bg.sprite = 赌坊新图.列表底框(坊);
        if (建筑 != null) 建筑.sprite = 赌坊新图.列表建筑(坊);
        if (选中框 != null) 选中框.SetActive(是否选中);

        // 未选中也显示名称和首仓价格，只有选中框区分状态
        bool 显示信息 = 赌坊Type != 赌坊Type.None;
        name.gameObject.SetActive(显示信息);
        首仓价格.SetActive(显示信息);
        if (!显示信息) return;

        name.text = 赌坊Config.Get多语言赌坊名(赌坊Type);
        count.text = PlayerData.S.格式化数字(赌坊Config.赌坊配置[赌坊Type].首仓价格);

        // 接入说明：第 4~9 档主文字 #FFF0CC、价格 #FFF1D4，其他档 #F9E8BC / #F4E6C8
        bool 高档 = 坊 >= 4 && 坊 <= 9;
        name.color = 高档 ? new Color32(255, 240, 204, 255) : new Color32(249, 232, 188, 255);
        count.color = 高档 ? new Color32(255, 241, 212, 255) : new Color32(244, 230, 200, 255);
    }
}
