using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class 符文掉宝概率弹窗 : MonoBehaviour
{
    public TextMeshProUGUI 当前掉宝率Count;
    public Button 关闭Button;
    public GameObject Content;
    public Button maskButton;

    private void Start()
    {
        maskButton.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });
        关闭Button.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });
    }

    private void OnEnable()
    {
        Show();
    }

    public void Show()
    {
        当前掉宝率Count.text = ((属性config.总掉宝率 - 1f) * 100f).ToString("F1") + "%";
       
        foreach (Transform child in Content.transform)
        {
            Destroy(child.gameObject);
        }
        int index = 0;
        foreach (var item in 符文之地Config.符文之地掉落概率Dic[HeroWindowController.S.当前符文之地Type])
        {
            index++;
            if (item != 0)
            {
                var 概率item = Instantiate(Resources.Load("Prefabs/Window/概率Item"), Content.transform)
                    .GetComponent<招募概率item>();
                概率item.QualityType=(QualityType)index;
                概率item.Count = item * 属性config.总掉宝率;
                概率item.SetItem();
            }
        }
    }
}
