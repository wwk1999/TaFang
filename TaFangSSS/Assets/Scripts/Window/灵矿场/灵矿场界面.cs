using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class 灵矿场界面 : MonoBehaviour
{
    public Button 详情Button;
    public GameObject 详情界面;
    public GameObject 矿工content;
    public Button exitButton;
    public TextMeshProUGUI 灵石Count;

    //开采信息
    public TextMeshProUGUI 当前层;
    public TextMeshProUGUI 当前层数;
    public TextMeshProUGUI 当前米;
    public TextMeshProUGUI 下一层米数;
    public TextMeshProUGUI 当前灵矿;
    public TextMeshProUGUI 挖掘速度;
    public TextMeshProUGUI 灵石收益;
    public Image 开采进度填充;

    //页眉与队伍
    public TextMeshProUGUI 矿工人数;
    public Button 上一层Button;
    public Button 下一层Button;

    //按钮
    public Button 招募Button;
    public Button 矿工Button;
    public Button 矿洞Button;
    public Button 背包Button;
    public Button 宝物Button;

    public Button 返回领地Button;
    
    //弹窗
    public GameObject 招募界面;
    public GameObject 矿工界面;
    public GameObject 矿洞界面;
    public GameObject 背包界面;
    public GameObject 宝物界面;
    //背景
    public GameObject 背景1;
    public GameObject 背景2;
    public GameObject 背景3;
    public GameObject 背景4;
    public GameObject 背景5;
    public GameObject 背景6;
    public GameObject 背景7;
    public GameObject 背景8;
    public GameObject 背景9;
    public GameObject 背景10;
    
    public GameObject 土层1;
    public GameObject 土层2;
    public GameObject 土层3;
    public GameObject 土层4;
    public GameObject 土层5;
    public GameObject 土层6;
    public GameObject 土层7;
    public GameObject 土层8;
    public GameObject 土层9;
    public GameObject 土层10;

    private int 预览层索引 = -1;

    private void OnEnable()
    {
        Show矿工();
        刷新灵石();
        Show背景土层();
        Show开采信息();
    }

    public void 刷新开采信息(object[] obj)
    {
        刷新灵石();
        Show开采信息();
        Show背景土层();
    }

    /// <summary>全部矿工都站在主页上，按随机站位排布。</summary>
    public void Show矿工()
    {
        foreach (Transform item in 矿工content.transform)
        {
            Destroy(item.gameObject);
        }

        List<矿工item> 矿工item列表 = new List<矿工item>();
        foreach (var item in PlayerData.S.矿工列表)
        {
            var 矿工 = Instantiate(Resources.Load("Prefabs/Window/灵矿场/矿工item"), 矿工content.transform)
                .GetComponent<矿工item>();
            矿工.矿工 = item;
            矿工.SetItem();
            矿工item列表.Add(矿工);

            Button 点击Button = 矿工.GetComponent<Button>();
            if (点击Button != null)
            {
                点击Button.onClick.AddListener(() =>
                {
                    if (矿工界面 != null) 矿工界面.SetActive(true);
                });
            }
        }

        Set矿工随机位置(矿工item列表);
    }

    private void Set矿工随机位置(List<矿工item> items)
    {
        const float 左边界 = -900f;
        const float 右边界 = 900f;
        const float 最小间距 = 100f;
        // 站位的纵向偏移：让立绘脚底落在矿洞地面线 y=596
        const float 站位高度 = -14f;

        int 数量 = items.Count;
        if (数量 == 0) return;

        float 总宽度 = 右边界 - 左边界;
        float 可用宽度 = 总宽度 - (数量 - 1) * 最小间距;

        // 人数过多，无法保证最小间距时退化为均匀分布
        if (可用宽度 < 0)
        {
            float 间距 = 总宽度 / Mathf.Max(1, 数量 - 1);
            for (int i = 0; i < 数量; i++)
            {
                items[i].GetComponent<RectTransform>().anchoredPosition = new Vector2(左边界 + i * 间距, 站位高度);
            }
            return;
        }

        // 在剩余空间内随机偏移并排序，保证相邻 x 间距不小于 100
        float[] 偏移 = new float[数量];
        for (int i = 0; i < 数量; i++)
        {
            偏移[i] = Random.Range(0f, 可用宽度);
        }
        Array.Sort(偏移);

        for (int i = 0; i < 数量; i++)
        {
            float x = 左边界 + i * 最小间距 + 偏移[i];
            items[i].GetComponent<RectTransform>().anchoredPosition = new Vector2(x, 站位高度);
        }
    }

    private void OnDestroy()
    {
        ObserverModuleManager.S.UnRegisterEvent("矿工解雇",矿工解雇);
        ObserverModuleManager.S.UnRegisterEvent("矿工招募",矿工招募);
        ObserverModuleManager.S.UnRegisterEvent("刷新开采信息",刷新开采信息);
    }

    public void 矿工招募(object[] obj)
    {
        Show矿工();
    }

    public void 矿工解雇(object[] obj)
    {
        Show矿工();
    }

    /// <summary>上下切层箭头只切换查看的矿层画面，不改动实际开采数据。</summary>
    public void 预览切换层(int 方向)
    {
        int 目标 = Mathf.Clamp((预览层索引 < 0 ? (int)灵矿场Config.Get当前层() : 预览层索引) + 方向, 0, 9);
        预览层索引 = 目标;
        Show预览土层(目标);
        if (当前层数 != null) 当前层数.text = 多语言Config.Get多语言(845 + 目标);
        if (当前层 != null) 当前层.text = 灵矿场Config.多语言土层名称[(土层Type)目标];
    }

    private void Start()
    {
        ObserverModuleManager.S.RegisterEvent("矿工解雇",矿工解雇);
        ObserverModuleManager.S.RegisterEvent("矿工招募",矿工招募);
        ObserverModuleManager.S.RegisterEvent("刷新开采信息",刷新开采信息);
        if (PlayerData.S.是否首次进入灵矿场)
        {
            ObserverModuleManager.S.SendEvent("剧情对话",200,新手对话Type.灵矿场);
            PlayerData.S.是否首次进入灵矿场=false;
        }
        详情Button.onClick.AddListener(() =>
        {
            详情界面.SetActive(true);
        });
        exitButton.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });
        返回领地Button.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });
        招募Button.onClick.AddListener(() =>
        {
            招募界面.gameObject.SetActive(true);
        });
        
        矿工Button.onClick.AddListener(() =>
        {
            矿工界面.gameObject.SetActive(true);
        });
        
        矿洞Button.onClick.AddListener(() =>
        {
            矿洞界面.gameObject.SetActive(true);
        });
        
        背包Button.onClick.AddListener(() =>
        {
            背包界面.gameObject.SetActive(true);
        });
        
        宝物Button.onClick.AddListener(() =>
        {
            宝物界面.gameObject.SetActive(true);
        });

        if (上一层Button != null) 上一层Button.onClick.AddListener(() => 预览切换层(-1));
        if (下一层Button != null) 下一层Button.onClick.AddListener(() => 预览切换层(1));
    }

    public void 刷新灵石()
    {
        灵石Count.text = PlayerData.S.格式化数字(PlayerData.S.PropListDic[PropType.灵石]);
    }

    public void Show背景土层()
    {
        预览层索引 = (int)灵矿场Config.Get当前层();
        Show预览土层(预览层索引);
    }

    private void Show预览土层(int 索引)
    {
        GameObject[] 背景组 = { 背景1, 背景2, 背景3, 背景4, 背景5, 背景6, 背景7, 背景8, 背景9, 背景10 };
        GameObject[] 土层组 = { 土层1, 土层2, 土层3, 土层4, 土层5, 土层6, 土层7, 土层8, 土层9, 土层10 };
        for (int i = 0; i < 背景组.Length; i++)
        {
            bool 显示 = i == 索引;
            if (背景组[i] != null) 背景组[i].SetActive(显示);
            if (土层组[i] != null) 土层组[i].SetActive(显示);
        }
    }

    public void Show开采信息()
    {
        int 索引 = (int)灵矿场Config.Get当前层();
        当前层.text = 灵矿场Config.多语言土层名称[灵矿场Config.Get当前层()];
        if (当前层数 != null) 当前层数.text = 多语言Config.Get多语言(845 + 索引);
        当前米.text = PlayerData.S.格式化数字(PlayerData.S.灵矿场当前米数);
        下一层米数.text = "/ " + PlayerData.S.格式化数字(灵矿场Config.土层米数[灵矿场Config.Get当前层() + 1]) + 多语言Config.Get多语言(424);
        当前灵矿.text = 灵矿场Config.Get多语言灵矿名称(索引);
        挖掘速度.text = PlayerData.S.格式化数字(灵矿场Config.Get总挖掘速度());
        灵石收益.text = PlayerData.S.格式化数字(灵矿场Config.Get总固定收益());
        刷新矿工人数();
        刷新开采进度(索引);
    }

    private void 刷新矿工人数()
    {
        if (矿工人数 == null) return;
        int 上限 = 灵矿场Config.矿工人数上限配置[PlayerData.S.矿洞矿工人数等级].人数;
        矿工人数.text = 多语言Config.Get多语言(352) + " " + PlayerData.S.矿工列表.Count + " / " + 上限;
    }

    private void 刷新开采进度(int 索引)
    {
        if (开采进度填充 == null) return;
        float 起点 = 灵矿场Config.土层米数[(土层Type)索引];
        float 终点 = 灵矿场Config.土层米数[(土层Type)(索引 + 1)];
        float 比例 = 终点 <= 起点 ? 1f : (PlayerData.S.灵矿场当前米数 - 起点) / (终点 - 起点);
        开采进度填充.fillAmount = Mathf.Clamp01(比例);
    }
}
