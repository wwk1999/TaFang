using UnityEngine;

/// <summary>任务侧栏筛选按钮：按选中状态切换选中底与常态底两张切图。</summary>
public class 任务筛选按钮 : MonoBehaviour
{
    public GameObject 选中;
    public GameObject 常态;

    public void 设置选中(bool 值)
    {
        if (选中 != null) 选中.SetActive(值);
        if (常态 != null) 常态.SetActive(!值);
    }
}
