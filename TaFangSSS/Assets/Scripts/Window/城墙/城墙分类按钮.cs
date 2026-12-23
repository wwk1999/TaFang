using TMPro;
using UnityEngine;

/// <summary>城墙法宝分类按钮：选中态与常态各用一组底图与文字。</summary>
public class 城墙分类按钮 : MonoBehaviour
{
    /// <summary>0 混沌至宝 / 1 先天至宝 / 2 功德至宝</summary>
    public int 分类;
    public GameObject 选中;
    public GameObject 常态;
    public TextMeshProUGUI 名称;

    public void 设置选中(bool 值)
    {
        if (选中 != null) 选中.SetActive(值);
        if (常态 != null) 常态.SetActive(!值);
    }
}
