using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using Unity.VisualScripting;
using UnityEngine;

public class 洗练属性Content : MonoBehaviour
{
    [NonSerialized] public bool 是否带锁=false;
    [NonSerialized] public List<法器附加属性值> list;
    [NonSerialized] public 仙石Type 仙石Type = 仙石Type.None;
    [NonSerialized]public QualityType QualityType;
    public GameObject content;
    // 留空时沿用旧词条预制体，法器洗练可单独指定八词条样式
    public GameObject 词条Prefab;

    public void SetItem()
    {
        foreach (Transform item in content.transform)
        {
            Destroy(item.gameObject);
        }

        if (list == null) return;

        GameObject prefab = 词条Prefab != null
            ? 词条Prefab
            : Resources.Load("Prefabs/Window/炼器/法器洗练词条Item") as GameObject;

        if (仙石Type != 仙石Type.None)
        {
            var 词条item = Instantiate(prefab, content.transform)
                .GetComponent<法器洗练词条Item>();
            词条item.仙石Type = 仙石Type;
            词条item.SetItem();
        }
        foreach (var item in list)
        {
            var 词条item = Instantiate(prefab, content.transform)
                .GetComponent<法器洗练词条Item>();
            词条item.法器附加属性值 = item;
            词条item.是否有锁 = 是否带锁;
            词条item.QualityType = QualityType;
            词条item.是仙石 = 仙石Type != 仙石Type.None;
            词条item.SetItem();
        }
    }
}
