using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 洞天秘境关卡item : MonoBehaviour
{
    [NonSerialized] public JingJieType JingJieType;
    public GameObject suo;
    public Button bg;
    public Image 当前icon;
    public TextMeshProUGUI 关卡名;
    public Sprite 常态;
    public Sprite 选中;
    public Sprite 禁用;

    public void SetItem()
    {
        if (PlayerData.S.当前轮回境界 == JingJieType)
        {
            suo.SetActive(false);
            关卡名.gameObject.SetActive(true);
            bg.image.sprite = 选中;
            当前icon.gameObject.SetActive(true);
            关卡名.text=JingJieConfig.JingJieNameDic[JingJieType]+"境";
        }
        else
        {
            suo.SetActive(true);
            关卡名.gameObject.SetActive(false);
            bg.image.sprite = 禁用;
            当前icon.gameObject.SetActive(false);
        }
    }
}
