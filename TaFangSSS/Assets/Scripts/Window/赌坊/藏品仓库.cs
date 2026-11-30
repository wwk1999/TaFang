using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 藏品仓库 : MonoBehaviour
{
    public Button exitButton;
    public GameObject content;
    public TextMeshProUGUI 总最终伤害;
    public TextMeshProUGUI 总跟脚倍数;
    public TextMeshProUGUI 总元素伤害;

    // 种类item 预制体缓存：避免每次打开都 Resources.Load 同步读盘
    private static GameObject 种类预制体;

    // 上一次构建时的仓库签名：数据未变化时跳过整表重建，重复打开可瞬间完成
    private long 上次签名;
    private bool 已构建;

    private void OnEnable()
    {
        Show();
    }

    private void Start()
    {
        exitButton.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });
    }

    public void Show()
    {
        if (content == null) return;

        long 签名 = 计算仓库签名();
        // 数据没变且上一次的节点还在，直接复用，不再销毁重建
        if (已构建 && 签名 == 上次签名 && content.transform.childCount > 0)
        {
            return;
        }

        // 构建期间先隐藏：避免每 Instantiate 一个节点就触发一次布局与 TMP 网格重建
        bool 原本激活 = content.activeSelf;
        content.SetActive(false);

        foreach (Transform item in content.transform)
        {
            Destroy(item.gameObject);
        }

        总最终伤害.text = PlayerData.S.格式化数字(赌坊Config.Get藏品总最终伤害加成())+"%";
        总跟脚倍数.text = PlayerData.S.格式化数字(赌坊Config.Get藏品总跟脚倍数加成())+"%";
        总元素伤害.text = PlayerData.S.格式化数字(赌坊Config.Get藏品总元素伤害加成())+"%";

        if (种类预制体 == null)
        {
            种类预制体 = Resources.Load<GameObject>("Prefabs/Window/赌坊/藏品仓库种类item");
        }

        创建种类(QualityType.荒品);
        创建种类(QualityType.洪品);
        创建种类(QualityType.宙品);

        content.SetActive(原本激活);
        上次签名 = 签名;
        已构建 = true;
    }

    private void 创建种类(QualityType 品质)
    {
        if (种类预制体 == null) return;
        var 种类 = Instantiate(种类预制体, content.transform).GetComponent<藏品仓库种类item>();
        if (种类 == null) return;
        种类.QualityType = 品质;
        种类.SetItem();
    }

    /// <summary>对 藏品仓库Dic 做与遍历顺序无关的轻量校验和，用于判断界面是否需要重建</summary>
    private static long 计算仓库签名()
    {
        Dictionary<藏品Type, int> dic = PlayerData.S.藏品仓库Dic;
        if (dic == null) return 0;

        long 键和 = 0, 数量和 = 0, 混合 = 0;
        foreach (KeyValuePair<藏品Type, int> kv in dic)
        {
            long 键 = (int)kv.Key;
            键和 += 键;
            数量和 += kv.Value;
            混合 += (键 * 2654435761L) ^ (kv.Value * 40503L);
        }
        return (键和 * 73856093L) ^ (数量和 * 19349663L) ^ 混合 ^ (dic.Count * 83492791L);
    }
}
