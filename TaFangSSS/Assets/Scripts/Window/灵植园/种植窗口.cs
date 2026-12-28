using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class 种植窗口 : MonoBehaviour
{
    public Button mask;
    public GameObject 背包;
    public Button 一键种植;
    public Button 一键种植大按钮;
    public Image 勾选框;
    public TextMeshProUGUI 数量;
    public Button 前往商店;

    private void OnEnable()
    {
        勾选框.sprite = PlayerData.S.一键种植 ? 灵植园新图.已选方框 : 灵植园新图.未选方框;
        HeroWindowController.S.当前选择灵植 = 灵植Type.None;
        HeroWindowController.设置光标(null);
        Show背包();
    }

    private void Start()
    {
        一键种植.onClick.AddListener(() =>
        {
            PlayerData.S.一键种植 = !PlayerData.S.一键种植;
            勾选框.sprite = PlayerData.S.一键种植 ? 灵植园新图.已选方框 : 灵植园新图.未选方框;
        });
        一键种植大按钮.onClick.AddListener(() => 一键种植.onClick.Invoke());
        前往商店.onClick.AddListener(() =>
        {
            var 界面 = GetComponentInParent<灵植园界面>();
            if (界面 != null && 界面.灵植商店窗口 != null) 界面.灵植商店窗口.gameObject.SetActive(true);
        });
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

        List<灵植Type> 种子列表 = new List<灵植Type>();
        foreach (var item in PlayerData.S.种子Dic)
        {
            if (item.Value > 0)
            {
                种子列表.Add(item.Key);
            }
        }

        // 品质从高到低（荒品→黄品）
        种子列表.Sort((a, b) => 灵植园Config.灵植品质Dic[b].CompareTo(灵植园Config.灵植品质Dic[a]));

        foreach (var 灵植 in 种子列表)
        {
            var item = Instantiate(Resources.Load("Prefabs/Window/灵植园/种植item"), 背包.transform).GetComponent<种植item>();
            item.灵植Tyep = 灵植;
            item.SetItem();
        }

        数量.text = 种子列表.Count.ToString();
        // 种不满 18 格时，最后一格露出「前往商店」
        前往商店.gameObject.SetActive(种子列表.Count <= 17);
    }
}
