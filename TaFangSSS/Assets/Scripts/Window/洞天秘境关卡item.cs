using System;
using System.Collections;
using System.Collections.Generic;
using Config;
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
    public Image 圆景;

    public void SetItem()
    {
        if (圆景 != null) 圆景.sprite = 关卡新图.秘境圆景((int)JingJieType);
        if (PlayerData.S.当前轮回境界 == JingJieType)
        {
            suo.SetActive(false);
            关卡名.gameObject.SetActive(true);
            关卡名.color = new Color32(255, 240, 206, 255);
            bg.image.sprite = 关卡新图.列表选中;
            当前icon.gameObject.SetActive(true);
            关卡名.text=JingJieConfig.JingJieNameDic[JingJieType]+"境";
        }
        else
        {
            suo.SetActive(true);
            关卡名.gameObject.SetActive(true);
            关卡名.color = new Color32(168, 170, 153, 255);
            bg.image.sprite = 关卡新图.列表禁用;
            当前icon.gameObject.SetActive(false);
            关卡名.text=多语言Config.Get多语言(918);
        }
    }
}
