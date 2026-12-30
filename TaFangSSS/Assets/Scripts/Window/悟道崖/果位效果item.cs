using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class 果位效果item : MonoBehaviour
{
    public TextMeshProUGUI text;
    [NonSerialized] public 大道效果item 大道效果item;

    public void SetItem()
    {
        text.text = 悟道崖Config.Get果位效果(大道效果item);
        适配高度();
    }

    // 根节点本身即文本，按实际行数撑高，供父级纵向布局累加
    private void 适配高度()
    {
        text.ForceMeshUpdate();
        float 高 = Mathf.Max(22f, Mathf.Ceil(text.preferredHeight) + 2f);
        var rect = (RectTransform)transform;
        rect.sizeDelta = new Vector2(文本宽, 高);
        ((RectTransform)text.transform).sizeDelta = new Vector2(文本宽, 高);
    }

    private const float 文本宽 = 413f;
}
