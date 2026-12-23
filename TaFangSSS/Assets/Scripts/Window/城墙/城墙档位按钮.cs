using UnityEngine;

/// <summary>城墙升级档位按钮：按选中状态切换选中底与常态底两张切图。</summary>
public class 城墙档位按钮 : MonoBehaviour
{
    public int 档位 = 1;
    public GameObject 选中;
    public GameObject 常态;

    public void 设置选中(bool 值)
    {
        if (选中 != null) 选中.SetActive(值);
        if (常态 != null) 常态.SetActive(!值);
    }
}
