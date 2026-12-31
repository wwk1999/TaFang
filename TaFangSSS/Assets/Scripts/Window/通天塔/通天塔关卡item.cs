using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 通天塔关卡item : MonoBehaviour
{
    public TextMeshProUGUI 关卡名;
    public Image 当前icon;
    public Button bg;
    public GameObject 锁;
    public TextMeshProUGUI suoText;
    public GameObject 寻宝中;
    public Image 圆景;
    [NonSerialized] public int 层数;

    public string get数字(int count)
    {
        switch (count)
        {
            case 1:
                return "一";
            case 2:
                return "二";
            case 3:
                return "三";
            case 4:
                return "四";
            case 5:
                return "五";
            case 6:
                return "六";
            case 7:
                return "七";
            case 8:
                return "八";
            case 9:
                return "九";
            case 10:
                return "十";
        }

        return null;
    }
    public void SetItem()
    {
        bool 寻宝 = PlayerData.S.通天塔寻宝Dic[层数].寻宝;
        寻宝中.gameObject.SetActive(寻宝);
        if (圆景 != null)
        {
            圆景.sprite = 关卡新图.通天塔圆景(层数);
            var 圆景rt = (RectTransform)圆景.transform;
            圆景rt.anchoredPosition = new Vector2((寻宝 ? 255f : 12f) * 0.75f, 圆景rt.anchoredPosition.y);
        }
        bool suo = PlayerData.S.历史最高境界 < 通天塔Config.通天塔关卡Dic[层数].jingJieType;
        if (suo)
        {
            关卡名.gameObject.SetActive(true);
            关卡名.color = new Color32(168, 170, 153, 255);
            bg.image.sprite = 关卡新图.列表禁用;
            当前icon.gameObject.SetActive(false);
            锁.gameObject.SetActive(true);
            suoText.text = JingJieConfig.JingJieNameDic[通天塔Config.通天塔关卡Dic[层数].jingJieType]+"解锁";
        }
        else
        {
            关卡名.gameObject.SetActive(true);
            关卡名.color = new Color32(255, 240, 206, 255);
            关卡名.text = "第"+get数字(层数)+"层";
            bg.image.sprite = 关卡新图.列表常态;
            当前icon.gameObject.SetActive(false);
            锁.gameObject.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        ObserverModuleManager.S.UnRegisterEvent("通天塔按钮点击",通天塔按钮点击);
    }

    private void Awake()
    {
        bg.onClick.AddListener(() =>
        {
            HeroWindowController.S.当前通天塔层数=层数;
            ObserverModuleManager.S.SendEvent("通天塔按钮点击",层数);
            PlayerData.S.清除通天塔无用派遣英雄();
        });
        ObserverModuleManager.S.RegisterEvent("通天塔按钮点击",通天塔按钮点击);
    }
    public void 通天塔按钮点击(object[] obj)
    {
        int count = (int)obj[0];
        if (count == 层数)
        {
            当前icon.gameObject.SetActive(true);
            bg.image.sprite = 关卡新图.列表选中;
        }
        else
        {
            当前icon.gameObject.SetActive(false);
            bool suo = PlayerData.S.历史最高境界 < 通天塔Config.通天塔关卡Dic[层数].jingJieType;
            if (suo)
            {
                bg.image.sprite = 关卡新图.列表禁用;
            }
            else
            {
                bg.image.sprite = 关卡新图.列表常态;
            }
        }
    }
}
