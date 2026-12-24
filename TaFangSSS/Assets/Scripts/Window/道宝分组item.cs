using System;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>道宝界面按品质分组的一行：标题 + 已解锁计数 + 道宝格位。</summary>
public class 道宝分组item : MonoBehaviour
{
    [NonSerialized] public 道宝Quality 道宝Quality;
    /// <summary>功德至宝这一组格位多，美术没有画名字行。</summary>
    [NonSerialized] public bool 显示名字 = true;

    public TextMeshProUGUI title;
    public TextMeshProUGUI 已解锁计数;
    public GameObject content;
    public GridLayoutGroup 格位布局;

    public void SetItem()
    {
        QualityType quality = 道宝Config.道宝QualityToQuality[道宝Quality];
        title.text = 道宝Config.多语言道宝QualityNameDic[道宝Quality];
        title.colorGradientPreset = ResourcesConfig.Get品质TMP(quality);

        var list = 道宝Config.道宝品质列表[道宝Quality];
        格位布局.cellSize = new Vector2(136, 显示名字 ? 170 : 136);

        // 8 列排不下就换行，高度自己算，外层纵向布局才排得对
        int 行数 = Mathf.CeilToInt(list.Count / 8f);
        float 格位高 = 行数 * 格位布局.cellSize.y + (行数 - 1) * 格位布局.spacing.y;
        var 格位rect = (RectTransform)格位布局.transform;
        格位rect.sizeDelta = new Vector2(格位rect.sizeDelta.x, 格位高);
        var 自身 = (RectTransform)transform;
        自身.sizeDelta = new Vector2(自身.sizeDelta.x, 62 + 格位高);

        foreach (Transform item in content.transform)
        {
            Destroy(item.gameObject);
        }

        int 已解锁 = 0;
        foreach (var type in list)
        {
            var 道宝item = Instantiate(Resources.Load<GameObject>("Prefabs/Window/道宝item"), content.transform)
                .GetComponent<道宝item>();
            道宝item.道宝Type = type;
            道宝item.SetItem();
            道宝item.name.gameObject.SetActive(显示名字);
            if (PlayerData.S.道宝LevelDic[type] > 0) 已解锁++;
        }

        已解锁计数.text = 已解锁 + " / " + list.Count;
    }
}
