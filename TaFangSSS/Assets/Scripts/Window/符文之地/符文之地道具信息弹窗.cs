using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 符文之地道具信息弹窗 : MonoBehaviour
{
    public Image bg;
    public Image icon;
    public TextMeshProUGUI name;
    public TextMeshProUGUI desc;
    public TextMeshProUGUI 品质;
    [NonSerialized]public PropType  propType;
    [NonSerialized]public QualityType  QualityType;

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

    public void SetItem()
    {
        if (propType == PropType.None)
        {
            bg.sprite = ResourcesConfig.Get道具背景框SpriteByQuality(QualityType);
            icon.sprite = ResourcesConfig.问号;
            name.text = 多语言Config.Get多语言品质(QualityType)+多语言Config.Get多语言(68);
            desc.text = 多语言Config.Get多语言(189)+多语言Config.Get多语言品质(QualityType)+多语言Config.Get多语言(68);
            品质.text = 多语言Config.Get多语言(90)+":" + 多语言Config.Get多语言品质(QualityType);
        }
        else
        {
            bg.sprite = ResourcesConfig.Get道具背景框Sprite(propType);
            icon.sprite=ResourcesConfig.GetPropSprite(propType);            
            icon.sprite = ResourcesConfig.问号;
            name.text = PropConfig.Get多语言PropName(propType);
            desc.text = PropConfig.Get多语言道具信息Info(PropConfig.PropTypeTo道具信息[propType]);
            var list=符文之地Config.符文之地掉落Dic[HeroWindowController.S.当前符文之地Type];
            foreach (var item in list)
            {
                if (item.PropType == propType)
                {
                    品质.text = 多语言Config.Get多语言(172) + item.minCount + "-" + item.maxCount;
                }
            }
        }
        适配高度();
    }

    // 弹窗高度随描述文字行数变化
    private void 适配高度()
    {
        float 顶部 = 排布文本(desc, 148f);
        ((RectTransform)transform).sizeDelta = new Vector2(弹窗宽, 顶部 + 底部留白);
    }

    // 按实际行数排布多行文字，返回其底部偏移
    private float 排布文本(TextMeshProUGUI 文本, float 顶部)
    {
        文本.ForceMeshUpdate();
        float 高 = Mathf.Max(20f, Mathf.Ceil(文本.preferredHeight) + 2f);
        var rect = (RectTransform)文本.transform;
        rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, -顶部);
        rect.sizeDelta = new Vector2(文本宽, 高);
        return 顶部 + 高;
    }

    // 保证弹窗完整显示在父级（Canvas）范围内，避免贴边超出界面
    private void LateUpdate()
    {
        TipBoundsClamp.Clamp((RectTransform)transform);
    }

    private const float 弹窗宽 = 461f;
    private const float 文本宽 = 296f;
    private const float 底部留白 = 17f;
}
