using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class 肥料窗口 : MonoBehaviour
{
    public Button mask;
    public GameObject 背包;
    public Button 一键施肥;
    public Button 一键施肥大按钮;
    public Image 勾选框;
    public TextMeshProUGUI 数量;
    public TextMeshProUGUI 说明名称;
    public TextMeshProUGUI 说明内容;
    public Button 关闭按钮;

    private void OnEnable()
    {
        勾选框.sprite = PlayerData.S.一键施肥 ? 灵植园新图.已选方框 : 灵植园新图.未选方框;
        HeroWindowController.S.当前选择肥料 = 肥料Type.None;
        HeroWindowController.S.当前选择肥料品质 = QualityType.None;
        HeroWindowController.设置光标(null);
        Show背包();
    }

    private void Start()
    { 
        一键施肥.onClick.AddListener(() =>
             {
                 PlayerData.S.一键施肥 = !PlayerData.S.一键施肥;
                 勾选框.sprite = PlayerData.S.一键施肥 ? 灵植园新图.已选方框 : 灵植园新图.未选方框;
             });
        一键施肥大按钮.onClick.AddListener(() => 一键施肥.onClick.Invoke());
        关闭按钮.onClick.AddListener(() => gameObject.SetActive(false));
        mask.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });
    }

    public void Show背包()
    {
        foreach (Transform item in 背包.transform)
        {
            Destroy(item.gameObject);
        }

        int 种数 = 0;
        bool 已填说明 = false;
        for (int i = (int)QualityType.荒品; i >= (int)QualityType.黄品; i--)
        {
            for (int j = 1; j <= 4; j++)
            {
                if (PlayerData.S.Get肥料数量((肥料Type)j, (QualityType)i) > 0)
                {
                    var item=Instantiate(Resources.Load("Prefabs/Window/灵植园/肥料item"), 背包.transform).GetComponent<肥料item>();
                    item.肥料Tyep = (肥料Type)j;
                    item.QualityType = (QualityType)i;
                    item.SetItem();
                    种数++;
                    if (!已填说明)
                    {
                        显示说明((肥料Type)j);
                        已填说明 = true;
                    }
                }
            }
        }

        数量.text = 种数.ToString();
    }

    /// <summary>底部说明条：跟随鼠标悬停的肥料类型切换</summary>
    public void 显示说明(肥料Type 类型)
    {
        说明名称.text = 灵植园Config.多语言肥料名[类型];
        switch (类型)
        {
            case 肥料Type.提速: 说明内容.text = "缩短生长时间"; break;
            case 肥料Type.增产: 说明内容.text = "提高收获产量"; break;
            case 肥料Type.异化: 说明内容.text = "提高变异概率"; break;
            case 肥料Type.延时: 说明内容.text = "延长生长时间"; break;
            default: 说明内容.text = ""; break;
        }
    }
}
