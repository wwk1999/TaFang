using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 灵物信息弹窗 : MonoBehaviour
{
    [NonSerialized] public JingJieType JingJieType;
    [NonSerialized] public QualityType QualityType;
    [NonSerialized] public PropType ProType;

    public Image bg;
    public Image icon;
    public TextMeshProUGUI name;
    public TextMeshProUGUI 品质;
    public GameObject 品质组;

    public TextMeshProUGUI 数量;

    public TextMeshProUGUI desc;

    public void SetItem()
    {
        if (ProType == PropType.None)
        {
            if (品质组 != null) 品质组.SetActive(true);
            数量.gameObject.SetActive(false);
            bg.sprite = ResourcesConfig.Get道具背景框SpriteByQuality(QualityType);
            icon.sprite = ResourcesConfig.Get突破灵物(JingJieType, QualityType);
            name.text = 灵物突破Config.Get多语言灵物(JingJieType);
            品质.text = 多语言Config.Get多语言品质(QualityType);
            品质.colorGradientPreset = ResourcesConfig.Get品质TMP(QualityType);
            desc.text = 灵物突破Config.Get多语言灵物描述(JingJieType);
        }
        else
        {
            if (品质组 != null) 品质组.SetActive(false);
            数量.gameObject.SetActive(true);
            bg.sprite = ResourcesConfig.Get道具背景框Sprite(ProType);
            icon.sprite = ResourcesConfig.GetPropSprite(ProType);
            name.text = PropConfig.Get多语言PropName(ProType);
            if (ProType == PropType.功德)
            {
                数量.text = 多语言Config.Get多语言(172) + PlayerData.S.格式化数字(灵物突破Config.洞天普通掉落Dic[new 洞天关卡Item() { JingJieType = PlayerData.S.当前轮回境界, qualityType = QualityType }][1].minCount) + "-" + PlayerData.S.格式化数字(灵物突破Config.洞天普通掉落Dic[new 洞天关卡Item() { JingJieType = PlayerData.S.当前轮回境界, qualityType = QualityType }][1].maxCount);
            }else if (ProType == PropType.灵魂)
            {
                数量.text = 多语言Config.Get多语言(172)+ PlayerData.S.格式化数字(灵物突破Config.洞天普通掉落Dic[new 洞天关卡Item() { JingJieType = PlayerData.S.当前轮回境界, qualityType = QualityType }][0].minCount) + "-" + PlayerData.S.格式化数字(灵物突破Config.洞天普通掉落Dic[new 洞天关卡Item() { JingJieType = PlayerData.S.当前轮回境界, qualityType = QualityType }][0].maxCount);
            }
            desc.text = PropConfig.Get多语言道具信息Info(PropConfig.PropTypeTo道具信息[ProType]);
        }
    }

    // 保证弹窗完整显示在父级（Canvas）范围内，避免贴边超出界面
    private void LateUpdate()
    {
        var rt = (RectTransform)transform;
        var parent = transform.parent as RectTransform;
        if (parent == null) return;
        var pr = parent.rect;
        if (pr.width <= 0f || pr.height <= 0f) return;

        const float 边距 = 6f;
        var corners = new Vector3[4];
        rt.GetWorldCorners(corners);
        Vector3 bl = parent.InverseTransformPoint(corners[0]);
        Vector3 tr = parent.InverseTransformPoint(corners[2]);

        float dx = 0f, dy = 0f;
        if (tr.x - bl.x >= pr.width - 边距 * 2f)
            dx = pr.center.x - (bl.x + tr.x) * 0.5f;
        else if (bl.x < pr.xMin + 边距) dx = pr.xMin + 边距 - bl.x;
        else if (tr.x > pr.xMax - 边距) dx = pr.xMax - 边距 - tr.x;

        if (tr.y - bl.y >= pr.height - 边距 * 2f)
            dy = pr.center.y - (bl.y + tr.y) * 0.5f;
        else if (bl.y < pr.yMin + 边距) dy = pr.yMin + 边距 - bl.y;
        else if (tr.y > pr.yMax - 边距) dy = pr.yMax - 边距 - tr.y;

        if (dx != 0f || dy != 0f)
            rt.anchoredPosition += new Vector2(dx, dy);
    }
}
