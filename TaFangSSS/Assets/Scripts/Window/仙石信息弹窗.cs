using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using Unity.VisualScripting;
using UnityEngine;

public class 仙石信息弹窗 : MonoBehaviour
{
    [NonSerialized] public 仙石 仙石;
    public GameObject content;

    public void SetItem()
    {
        foreach (Transform child in content.transform)
        {
            Destroy(child.gameObject);
        }

        var info = Instantiate(Resources.Load("Prefabs/Window/仙石infoItem"), content.transform).GetComponent<仙石infoItem>();
        info.仙石Type = 仙石.type;
        info.QualityType = 仙石.quality;
        info.阶数 = 仙石.阶数;
        info.SetItem();
        Instantiate(Resources.Load("Prefabs/Window/仙石词条标题"), content.transform);
        int 行序 = 0;
        foreach (var item in 仙石.list)
        {
            var 附加属性item=Instantiate(Resources.Load("Prefabs/Window/仙石属性行item"),content.transform).GetComponent<法器附加属性item>();
            附加属性item.法器附加属性Type = item.法器附加属性Type;
            附加属性item.count=item.count;
            附加属性item.无暇=item.无暇;
            附加属性item.QualityType=仙石.quality;
            附加属性item.是仙石=true;
            附加属性item.SetItem();
            // 与美术一致：隔行显示行底色
            var 行底 = 附加属性item.transform.Find("行底");
            if (行底 != null) 行底.gameObject.SetActive(行序 % 2 == 0);
            行序++;
        }

        // 窗口高度跟随内容收缩，内容超出时在框内滚动
        Canvas.ForceUpdateCanvases();
        var contentRt = content.GetComponent<RectTransform>();
        if (contentRt != null)
        {
            UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(contentRt);
            float 高度 = Mathf.Clamp(56f + contentRt.rect.height + 26f, 220f, 420f);
            ((RectTransform)transform).sizeDelta = new Vector2(468f, 高度);
        }
    }

    // 保证弹窗完整显示在父级（Canvas）范围内
    void LateUpdate()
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
