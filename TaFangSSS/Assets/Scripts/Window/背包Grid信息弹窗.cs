using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 背包Grid信息弹窗 : MonoBehaviour
{
    public Image bg;
    public Image icon;
    public TextMeshProUGUI name;
    public TextMeshProUGUI quality;
    public TextMeshProUGUI info;
    public GameObject 品质组;
    public GameObject 操作提示;

    [NonSerialized] public PropType PropType;
    [NonSerialized] public QualityType QualityType;
    
    private void FollowMouse()
    {
        Vector2 mousePos = Input.mousePosition;
        Vector2 targetPos = mousePos ;
        transform.position = targetPos;
    }

    private void Update()
    {
        FollowMouse();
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
    public void SetItem()
    {
        bool 可分解 = PropConfig.Prop是否为法器材料(PropType);
        if (操作提示 != null) 操作提示.SetActive(可分解);
        if (品质组 != null) 品质组.SetActive(QualityType != Config.QualityType.None);
        icon.sprite=ResourcesConfig.GetPropSprite(PropType);
        name.text = PropConfig.Get多语言PropName(PropType);
        quality.text=多语言Config.Get多语言品质(QualityType);
        quality.colorGradientPreset=ResourcesConfig.Get品质TMP(QualityType);
        info.text = PropConfig.Get多语言道具信息Info(PropConfig.PropTypeTo道具信息[PropType]);
        // 没有底部键位提示时窗口缩短
        ((RectTransform)transform).sizeDelta = new Vector2(461f, 可分解 ? 252f : 205f);
    }
}
