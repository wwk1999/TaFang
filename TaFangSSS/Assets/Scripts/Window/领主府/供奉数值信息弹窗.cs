using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class 供奉数值信息弹窗 : MonoBehaviour
{
    public TextMeshProUGUI text;
    [NonSerialized]public 建筑Type type;

    public void SetItem()
    {
        text.text=道场Config.多语言供奉数值Info[type];
        适配高度();
    }

    // 弹窗高度随文字行数变化
    private void 适配高度()
    {
        text.ForceMeshUpdate();
        float 文字高 = Mathf.Max(20f, Mathf.Ceil(text.preferredHeight) + 2f);
        ((RectTransform)text.transform).sizeDelta = new Vector2(文本宽, 文字高);
        ((RectTransform)transform).sizeDelta = new Vector2(弹窗宽, 文字顶部 + 文字高 + 底部留白);
    }

    private const float 弹窗宽 = 461f;
    private const float 文本宽 = 413f;
    private const float 文字顶部 = 22f;
    private const float 底部留白 = 26f;

    // 保证弹窗完整显示在父级（Canvas）范围内，避免贴边超出界面
    private void LateUpdate()
    {
        TipBoundsClamp.Clamp((RectTransform)transform);
    }
}
