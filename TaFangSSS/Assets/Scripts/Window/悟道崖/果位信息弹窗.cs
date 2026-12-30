using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class 果位信息弹窗 : MonoBehaviour
{
    public GameObject content;
    [NonSerialized] public 大道Type 大道Type;
    public void SetItem()
    {
        foreach (Transform item in content.transform)
        {
            Destroy(item.gameObject);
        }
        var 果位info=Instantiate(Resources.Load("Prefabs/Window/悟道崖/果位infoItem"),content.transform).GetComponent<果位infoItem>();
        果位info.大道Type = 大道Type;
        果位info.SetItem();
        foreach (var item in 悟道崖Config.大道配置[大道Type].大道效果列表)
        {
            var 果位效果=Instantiate(Resources.Load("Prefabs/Window/悟道崖/果位效果item"),content.transform).GetComponent<果位效果item>();
            果位效果.大道效果item = item;
            果位效果.SetItem();
        }
        适配高度();
    }

    // 弹窗高度随果位效果条数变化
    private void 适配高度()
    {
        var contentRect = (RectTransform)content.transform;
        LayoutRebuilder.ForceRebuildLayoutImmediate(contentRect);
        float 内容高 = Mathf.Max(60f, LayoutUtility.GetPreferredHeight(contentRect));
        contentRect.sizeDelta = new Vector2(文本宽, 内容高);
        ((RectTransform)transform).sizeDelta = new Vector2(弹窗宽, 顶部 + 内容高 + 底部留白);
    }

    // 保证弹窗完整显示在父级（Canvas）范围内，避免贴边超出界面
    private void LateUpdate()
    {
        TipBoundsClamp.Clamp((RectTransform)transform);
    }

    private const float 弹窗宽 = 461f;
    private const float 文本宽 = 413f;
    private const float 顶部 = 70f;
    private const float 底部留白 = 17f;
}
