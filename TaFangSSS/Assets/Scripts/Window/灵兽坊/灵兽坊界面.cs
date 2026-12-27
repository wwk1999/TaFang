using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class 灵兽坊界面 : MonoBehaviour
{
    public Button 自动分解黄;
    public Button 自动分解玄;
    public Button 自动分解地;
    public Button 自动分解天;
    public Button 自动分解宇;
    public Button 自动分解宙;
    public Button 自动分解洪;
    public Button 自动分解荒;

   
    public Button 详情Button;
    public GameObject 详情界面;
    
    public 灵兽洗髓无暇提示弹窗 灵兽洗髓无暇提示弹窗;
    private bool 当前显示灵兽 = true;
    private static Sprite 自动分解开;
    private static Sprite 自动分解关;
    public Button 灵兽Button;
    public Button 孵化Button;
    public GameObject 灵兽Panel;
    public GameObject 孵化Panel;
    public TextMeshProUGUI 灵蛋count;
    public Button 减Button;
    public Button 加Button;
    public Slider Slider;
    public TextMeshProUGUI 砸蛋数量;
    public Button 砸蛋Button;
    public TextMeshProUGUI 每道年灵蛋数;
    public Button 性别;
    public Button 品级;
    public Button 血脉;
    public Button 阶段筛选Button;
    public Button 元素筛选Button;
    
    public TextMeshProUGUI 性别筛选Text;
    public TextMeshProUGUI 品级筛选Text;
    public TextMeshProUGUI 血脉筛选Text;
    public TextMeshProUGUI 阶段筛选Text;
    public TextMeshProUGUI 元素筛选Text;
    
    public GameObject 性别下拉区域;
    public GameObject 品级下拉区域;
    public GameObject 血脉下拉区域;
    public GameObject 阶段下拉区域;
    public GameObject 元素下拉区域;
    public GameObject 性别下拉区域Content;
    public GameObject 品级下拉区域Content;
    public GameObject 血脉下拉区域Content;
    public GameObject 阶段下拉区域Content;
    public GameObject 元素下拉区域Content;
    public Button 下拉区域mask;
    public Button 翻页加;
    public Button 翻页减;
    public TextMeshProUGUI 页数;
    public GameObject 灵兽背包;

    public GameObject 灵兽信息Content;
    public Image 灵兽icon;
    public TextMeshProUGUI name;
    public TextMeshProUGUI 品级Text;
    public TextMeshProUGUI 元素text;
    public TextMeshProUGUI 血脉Text;
    public TextMeshProUGUI 阶段;
    public TextMeshProUGUI 介绍;

    public Button 最终伤害锁;
    public Button 暴击伤害锁;
    public Button 元素伤害锁;

    public TextMeshProUGUI 最终伤害当前;
    public TextMeshProUGUI 最终伤害最大;
    public Image 最终伤害Image;
    public GameObject 最终伤害无暇;
    public TextMeshProUGUI 洗髓消耗Count;
    public TextMeshProUGUI 进化消耗Count;

    public TextMeshProUGUI 暴击伤害当前;
    public TextMeshProUGUI 暴击伤害最大;
    public Image 暴击伤害Image;
    public GameObject 暴击伤害无暇;

    public TextMeshProUGUI 元素伤害当前;
    public TextMeshProUGUI 元素伤害最大;
    public Image 元素伤害Image;
    public GameObject 元素伤害无暇;

    public Button 洗髓Button;
    public Button 进化Button;
    public Button 分解Button;
    public Button 退出Button;
    public 灵兽分解弹窗 灵兽分解弹窗;

    public TextMeshProUGUI 当前血晶;

    private int 当前砸蛋数量 = 0;
    // 砸蛋进行中（含结算后 toast 逐帧弹出）的防重入标记，避免连点叠加开蛋
    private bool 正在砸蛋 = false;
    private int 背包页数 = 1;
    private const int 每页灵兽数 = 28;
    private readonly List<灵兽> 筛选列表 = new List<灵兽>();
    private readonly List<灵兽item> 灵兽item池 = new List<灵兽item>();
    private 性别 性别筛选 = global::性别.None;
    private QualityType 品级筛选 = QualityType.None;
    private 血脉Type 血脉筛选 = 血脉Type.None;
    private 阶段Type 阶段筛选 = 阶段Type.None;
    private YuanSuType 元素筛选 = YuanSuType.None;

    public void Show自动分解()
    {
        if (自动分解开 == null) 自动分解开 = Resources.Load<Sprite>("Sprite/灵兽坊新/自动分解_开_38x21");
        if (自动分解关 == null) 自动分解关 = Resources.Load<Sprite>("Sprite/灵兽坊新/自动分解_关_38x21");
        自动分解黄.image.sprite = PlayerData.S.灵兽自动分解黄品 ? 自动分解开 : 自动分解关;
        自动分解玄.image.sprite = PlayerData.S.灵兽自动分解玄品 ? 自动分解开 : 自动分解关;
        自动分解地.image.sprite = PlayerData.S.灵兽自动分解地品 ? 自动分解开 : 自动分解关;
        自动分解天.image.sprite = PlayerData.S.灵兽自动分解天品 ? 自动分解开 : 自动分解关;
        自动分解宇.image.sprite = PlayerData.S.灵兽自动分解宇品 ? 自动分解开 : 自动分解关;
        自动分解宙.image.sprite = PlayerData.S.灵兽自动分解宙品 ? 自动分解开 : 自动分解关;
        自动分解洪.image.sprite = PlayerData.S.灵兽自动分解洪品 ? 自动分解开 : 自动分解关;
        自动分解荒.image.sprite = PlayerData.S.灵兽自动分解荒品 ? 自动分解开 : 自动分解关;
    }
    public void Set切换Button()
    {
        Set页签(灵兽Button, 当前显示灵兽);
        Set页签(孵化Button, !当前显示灵兽);
    }

    private static void Set页签(Button button, bool 选中)
    {
        var 状态 = button.transform.Find("页签状态");
        状态.Find("选中").gameObject.SetActive(选中);
        状态.Find("常态").gameObject.SetActive(!选中);
    }
    public void Show当前血晶()
    {
        当前血晶.text = PlayerData.S.格式化数字(PlayerData.S.PropListDic[PropType.血晶]);
    }

    public void Show灵蛋信息()
    {
        灵蛋count.text = "× " + PlayerData.S.格式化数字(PlayerData.S.灵兽蛋数量);
        Slider.maxValue = PlayerData.S.灵兽蛋数量;
        Slider.value = 当前砸蛋数量;
        砸蛋数量.text = 当前砸蛋数量.ToString();
        每道年灵蛋数.text = PlayerData.S.格式化数字(道场Config.Get灵兽蛋速度());
    }

    public void Show灵兽背包()
    {
        Show当前血晶();
        Show筛选文字();
        // 先剔除对象池中已被销毁的引用，否则复用时会访问到已销毁的 灵兽item 抛异常
        灵兽item池.RemoveAll(item => item == null);
        // 清理残留：只销毁不属于本池的遗留 item，不能全清（会连带销毁池内正在复用的 item）
        for (int i = 灵兽背包.transform.childCount - 1; i >= 0; i--)
        {
            var 子物体 = 灵兽背包.transform.GetChild(i);
            var 子item = 子物体.GetComponent<灵兽item>();
            if (子item != null && !灵兽item池.Contains(子item))
            {
                Destroy(子物体.gameObject);
            }
        }

        // 每次调用都重扫最新列表数据并排序，保证显示的永远是最新状态
        int 列表总数 = PlayerData.S.灵兽列表.Count;
        筛选列表.Clear();
        var 灵兽列表 = PlayerData.S.灵兽列表;
        for (int i = 0; i < 列表总数; i++)
        {
            var item = 灵兽列表[i];
            if (性别筛选 != global::性别.None && item.性别 != 性别筛选) continue;
            if (品级筛选 != QualityType.None && item.QualityType != 品级筛选) continue;
            if (血脉筛选 != 血脉Type.None && item.血脉Type != 血脉筛选) continue;
            if (阶段筛选 != 阶段Type.None && item.阶段Type != 阶段筛选) continue;
            if (元素筛选 != YuanSuType.None && item.元素Type != 元素筛选) continue;
            筛选列表.Add(item);
        }

        // 排序：已装备给英雄（HeroType != None）的排最前，组内按品级从高到低（荒品→黄品）
        筛选列表.Sort((a, b) =>
        {
            bool a装备 = a.HeroType != HeroType.None;
            bool b装备 = b.HeroType != HeroType.None;
            if (a装备 != b装备)
            {
                return a装备 ? -1 : 1;
            }

            return b.QualityType.CompareTo(a.QualityType);
        });

        int 总页数 = Mathf.Max(1, Mathf.CeilToInt((float)筛选列表.Count / 每页灵兽数));
        背包页数 = Mathf.Clamp(背包页数, 1, 总页数);
        页数.text = 背包页数 + " / " + 总页数;

        int 开始索引 = (背包页数 - 1) * 每页灵兽数;
        int 本页数量 = Mathf.Min(每页灵兽数, 筛选列表.Count - 开始索引);

        // 对象池：只实例化一次，之后翻页仅复用刷新数据，避免 Instantiate/Destroy 卡顿
        while (灵兽item池.Count < 每页灵兽数)
        {
            var 新item = Instantiate(Resources.Load("Prefabs/Window/灵兽坊/灵兽item"), 灵兽背包.transform).GetComponent<灵兽item>();
            灵兽item池.Add(新item);
        }

        for (int i = 0; i < 每页灵兽数; i++)
        {
            var item = 灵兽item池[i];
            if (i < 本页数量)
            {
                item.gameObject.SetActive(true);
                item.灵兽 = 筛选列表[开始索引 + i];
                item.SetItem();
            }
            else
            {
                item.gameObject.SetActive(false);
            }
        }
    }

    // 筛选按钮上的文字：类型名 + 当前筛选值（无筛选显示“所有”）
    private void Show筛选文字()
    {
        性别筛选Text.text = 多语言Config.Get多语言(666)+ 性别文字(性别筛选);
        品级筛选Text.text = 多语言Config.Get多语言(659) + 品级文字(品级筛选);
        血脉筛选Text.text = 多语言Config.Get多语言(271) + 血脉文字(血脉筛选);
        阶段筛选Text.text = 多语言Config.Get多语言(667) + 阶段文字(阶段筛选);
        元素筛选Text.text = 多语言Config.Get多语言(236) + 元素文字(元素筛选);
    }

    private void Show孵化筛选文字()
    {
        孵化性别筛选Text.text = 多语言Config.Get多语言(666) + 性别文字(孵化性别筛选);
        孵化品级筛选Text.text = 多语言Config.Get多语言(659)  + 品级文字(孵化品级筛选);
        孵化血脉筛选Text.text = 多语言Config.Get多语言(271) + 血脉文字(孵化血脉筛选);
        孵化阶段筛选Text.text = 多语言Config.Get多语言(667) + 阶段文字(孵化阶段筛选);
    }

    private static string 性别文字(global::性别 值)
    {
        if (值 == global::性别.None)
        {
            return 多语言Config.Get多语言(426);
        }

        return 值 == global::性别.公 ? 多语言Config.Get多语言(661) : 多语言Config.Get多语言(662);
    }

    private static string 品级文字(QualityType 值)
    {
        return 值 == QualityType.None ? 多语言Config.Get多语言(426) : PropConfig.多语言QualityNameDic[值];
    }

    private static string 血脉文字(血脉Type 值)
    {
        return 值 == 血脉Type.None ? 多语言Config.Get多语言(426) : 灵兽坊Config.多语言血脉Name[值];
    }

    private static string 阶段文字(阶段Type 值)
    {
        return 值 == 阶段Type.None ? 多语言Config.Get多语言(426) : 灵兽坊Config.多语言阶段Name[值];
    }

    private static string 元素文字(YuanSuType 值)
    {
        return 值 == YuanSuType.None ? 多语言Config.Get多语言(426) : HeroConfig.Get多语言元素(值);
    }

    public void Show灵兽信息()
    {
        Show自动分解();
        if (HeroWindowController.S.当前选择灵兽 == null || HeroWindowController.S.当前选择灵兽.灵兽Type == 灵兽Type.None)
        {
            灵兽信息Content.gameObject.SetActive(false);
            return;
        }

        最终伤害锁.image.sprite = Resources.Load<Sprite>("Sprite/灵兽坊新/" + (HeroWindowController.S.当前选择灵兽.最终伤害锁 ? "资质锁_锁定_40x40" : "资质锁_解锁_19x24"));
        元素伤害锁.image.sprite = Resources.Load<Sprite>("Sprite/灵兽坊新/" + (HeroWindowController.S.当前选择灵兽.元素伤害锁 ? "资质锁_锁定_40x40" : "资质锁_解锁_19x24"));
        暴击伤害锁.image.sprite = Resources.Load<Sprite>("Sprite/灵兽坊新/" + (HeroWindowController.S.当前选择灵兽.暴击伤害锁 ? "资质锁_锁定_40x40" : "资质锁_解锁_19x24"));

        灵兽信息Content.gameObject.SetActive(true);
        灵兽Type type = HeroWindowController.S.当前选择灵兽.灵兽Type;
        QualityType qualityType = HeroWindowController.S.当前选择灵兽.QualityType;

        灵兽icon.sprite = ResourcesConfig.Get灵兽Sprite(type);
        name.text = 灵兽坊Config.多语言阶段Name[HeroWindowController.S.当前选择灵兽.阶段Type] + "·" + 灵兽坊Config.多语言灵兽名[type];
        品级Text.text = PropConfig.多语言QualityNameDic[qualityType];
        血脉Text.text = 灵兽坊Config.多语言血脉Name[HeroWindowController.S.当前选择灵兽.血脉Type];
        阶段.text = PlayerData.S.格式化数字(HeroWindowController.S.当前选择灵兽.道龄);
        元素text.text = HeroConfig.Get多语言元素(HeroWindowController.S.当前选择灵兽.元素Type);
        介绍.text = 灵兽坊Config.多语言灵兽介绍[type];
        float 最大资质 = 灵兽坊Config.品级最大资质[qualityType] * 灵兽坊Config.血脉倍数[(int)(HeroWindowController.S.当前选择灵兽.血脉Type - 1)] *
                     灵兽坊Config.阶段倍数[(int)(HeroWindowController.S.当前选择灵兽.阶段Type - 1)];
        最终伤害当前.text = PlayerData.S.格式化数字(HeroWindowController.S.当前选择灵兽.最终伤害);
        最终伤害最大.text = PlayerData.S.格式化数字(最大资质);
        最终伤害无暇.gameObject.SetActive(HeroWindowController.S.当前选择灵兽.最终伤害无暇);
        最终伤害当前.transform.parent.gameObject.SetActive(!HeroWindowController.S.当前选择灵兽.最终伤害无暇);
        最终伤害Image.fillAmount = HeroWindowController.S.当前选择灵兽.最终伤害 / 最大资质;

        元素伤害当前.text = PlayerData.S.格式化数字(HeroWindowController.S.当前选择灵兽.元素伤害);
        元素伤害最大.text = PlayerData.S.格式化数字(最大资质);
        元素伤害无暇.gameObject.SetActive(HeroWindowController.S.当前选择灵兽.元素伤害无暇);
        元素伤害当前.transform.parent.gameObject.SetActive(!HeroWindowController.S.当前选择灵兽.元素伤害无暇);
        元素伤害Image.fillAmount = HeroWindowController.S.当前选择灵兽.元素伤害 / 最大资质;

        暴击伤害当前.text = PlayerData.S.格式化数字(HeroWindowController.S.当前选择灵兽.暴击伤害);
        暴击伤害最大.text = PlayerData.S.格式化数字(最大资质);
        暴击伤害无暇.gameObject.SetActive(HeroWindowController.S.当前选择灵兽.暴击伤害无暇);
        暴击伤害当前.transform.parent.gameObject.SetActive(!HeroWindowController.S.当前选择灵兽.暴击伤害无暇);
        暴击伤害Image.fillAmount = HeroWindowController.S.当前选择灵兽.暴击伤害 / 最大资质;
        int 锁Count = 0;
        if (HeroWindowController.S.当前选择灵兽.最终伤害锁) 锁Count++;
        if (HeroWindowController.S.当前选择灵兽.元素伤害锁) 锁Count++;
        if (HeroWindowController.S.当前选择灵兽.暴击伤害锁) 锁Count++;

        float 洗髓消耗 = 灵兽坊Config.Get灵兽洗髓消耗(HeroWindowController.S.当前选择灵兽.QualityType,
            HeroWindowController.S.当前选择灵兽.阶段Type) * MathF.Pow(2, 锁Count);
        洗髓消耗Count.text = PlayerData.S.格式化数字(洗髓消耗);
        进化消耗Count.text = PlayerData.S.格式化数字(灵兽坊Config.Get灵兽进化消耗(qualityType, HeroWindowController.S.当前选择灵兽.阶段Type));

    }

    private void OnEnable()
    {
        当前显示灵兽 = true;
        Show界面();
    }

    public void 灵兽性别筛选(object[] obj)
    {
        // 与英雄详情界面共用筛选事件，窗口未激活时不响应，避免两个窗口的筛选状态互相污染
        if (!gameObject.activeInHierarchy) return;
        性别筛选 = (性别)obj[0];
        性别下拉区域.gameObject.SetActive(false);
        下拉区域mask.gameObject.SetActive(false);
        Show灵兽背包();
    }

    public void 灵兽品级筛选(object[] obj)
    {
        if (!gameObject.activeInHierarchy) return;
        品级筛选 = (QualityType)obj[0];
        品级下拉区域.gameObject.SetActive(false);
        下拉区域mask.gameObject.SetActive(false);
        Show灵兽背包();
    }

    public void 灵兽血脉筛选(object[] obj)
    {
        if (!gameObject.activeInHierarchy) return;
        血脉筛选 = (血脉Type)obj[0];
        血脉下拉区域.gameObject.SetActive(false);
        下拉区域mask.gameObject.SetActive(false);
        Show灵兽背包();
    }

    public void 灵兽阶段筛选(object[] obj)
    {
        if (!gameObject.activeInHierarchy) return;
        阶段筛选 = (阶段Type)obj[0];
        阶段下拉区域.gameObject.SetActive(false);
        下拉区域mask.gameObject.SetActive(false);
        Show灵兽背包();
    }

    public void 灵兽元素筛选(object[] obj)
    {
        元素筛选 = (YuanSuType)obj[0];
        元素下拉区域.gameObject.SetActive(false);
        下拉区域mask.gameObject.SetActive(false);
        Show灵兽背包();
    }

    public void On孵化性别筛选(object[] obj)
    {
        孵化背包页数 = 1;
        孵化性别筛选 = (性别)obj[0];
        孵化性别下拉区域.gameObject.SetActive(false);
        孵化mask.gameObject.SetActive(false);
        Show孵化灵兽背包();
    }

    public void On孵化品级筛选(object[] obj)
    {
        孵化背包页数 = 1;
        孵化品级筛选 = (QualityType)obj[0];
        孵化品级下拉区域.gameObject.SetActive(false);
        孵化mask.gameObject.SetActive(false);
        Show孵化灵兽背包();
    }

    public void On孵化血脉筛选(object[] obj)
    {
        孵化背包页数 = 1;
        孵化血脉筛选 = (血脉Type)obj[0];
        孵化血脉下拉区域.gameObject.SetActive(false);
        孵化mask.gameObject.SetActive(false);
        Show孵化灵兽背包();
    }

    public void On孵化阶段筛选(object[] obj)
    {
        孵化背包页数 = 1;
        孵化阶段筛选 = (阶段Type)obj[0];
        孵化阶段下拉区域.gameObject.SetActive(false);
        孵化mask.gameObject.SetActive(false);
        Show孵化灵兽背包();
    }

    private void OnDestroy()
    {
        ObserverModuleManager.S.UnRegisterEvent("灵兽孵化",灵兽孵化);
        ObserverModuleManager.S.UnRegisterEvent("孵化灵兽点击",孵化灵兽点击);
        ObserverModuleManager.S.UnRegisterEvent("灵兽Item锁",灵兽Item锁);
        ObserverModuleManager.S.UnRegisterEvent("孵化池点击",孵化池点击);
        ObserverModuleManager.S.UnRegisterEvent("无暇确定洗练", 无暇确定洗练);
        ObserverModuleManager.S.UnRegisterEvent("灵兽Item点击", 灵兽Item点击);
        ObserverModuleManager.S.UnRegisterEvent("灵兽元素筛选", 灵兽元素筛选);
        ObserverModuleManager.S.UnRegisterEvent("灵兽性别筛选", 灵兽性别筛选);
        ObserverModuleManager.S.UnRegisterEvent("灵兽品级筛选", 灵兽品级筛选);
        ObserverModuleManager.S.UnRegisterEvent("灵兽血脉筛选", 灵兽血脉筛选);
        ObserverModuleManager.S.UnRegisterEvent("灵兽阶段筛选", 灵兽阶段筛选);
        ObserverModuleManager.S.UnRegisterEvent("刷新灵兽背包", 刷新灵兽背包);
        ObserverModuleManager.S.UnRegisterEvent("孵化性别筛选", On孵化性别筛选);
        ObserverModuleManager.S.UnRegisterEvent("孵化品级筛选", On孵化品级筛选);
        ObserverModuleManager.S.UnRegisterEvent("孵化血脉筛选", On孵化血脉筛选);
        ObserverModuleManager.S.UnRegisterEvent("孵化阶段筛选", On孵化阶段筛选);
    }

    public void 刷新灵兽背包(object[] obj)
    {
        Show灵兽背包();
        Show灵兽信息();
    }

    public void 灵兽Item点击(object[] obj)
    {
        Show灵兽信息();
    }

    public void Show界面()
    {
        Set切换Button();
        if (当前显示灵兽)
        {
            灵兽Panel.gameObject.SetActive(true);
            孵化Panel.gameObject.SetActive(false);
            HeroWindowController.S.当前选择灵兽 = null;
            当前砸蛋数量 = 0;
            Show灵蛋信息();
            Show灵兽背包();
            Show灵兽信息();
        }
        else
        {
            灵兽Panel.gameObject.SetActive(false);
            孵化Panel.gameObject.SetActive(true);
            HeroWindowController.S.当前选择孵化池 = null;
            Show孵化信息();
            Show孵化池列表();
            Show父母信息();
            Show孵化灵兽背包();
        }
    }

    public void 孵化池点击(object[] obj)
    {
        Show父母信息();
    }

    public void 灵兽Item锁(object[] obj)
    {
        Show灵兽背包();
    }

    public void 孵化灵兽点击(object[] obj)
    {
        Show父母信息();
    }

    public void 灵兽孵化(object[] obj)
    {
        Show灵兽背包();
        Show孵化灵兽背包();
        Show父母信息();
    }
    private void Start()
    {
        ObserverModuleManager.S.RegisterEvent("灵兽孵化",灵兽孵化);
        ObserverModuleManager.S.RegisterEvent("孵化灵兽点击",孵化灵兽点击);
        ObserverModuleManager.S.RegisterEvent("灵兽Item锁",灵兽Item锁);
        ObserverModuleManager.S.RegisterEvent("孵化池点击",孵化池点击);
        ObserverModuleManager.S.RegisterEvent("无暇确定洗练", 无暇确定洗练);
        ObserverModuleManager.S.RegisterEvent("灵兽Item点击", 灵兽Item点击);
        ObserverModuleManager.S.RegisterEvent("灵兽元素筛选", 灵兽元素筛选);
        ObserverModuleManager.S.RegisterEvent("灵兽性别筛选", 灵兽性别筛选);
        ObserverModuleManager.S.RegisterEvent("灵兽品级筛选", 灵兽品级筛选);
        ObserverModuleManager.S.RegisterEvent("灵兽血脉筛选", 灵兽血脉筛选);
        ObserverModuleManager.S.RegisterEvent("灵兽阶段筛选", 灵兽阶段筛选);
        ObserverModuleManager.S.RegisterEvent("刷新灵兽背包", 刷新灵兽背包);
        ObserverModuleManager.S.RegisterEvent("孵化性别筛选", On孵化性别筛选);
        ObserverModuleManager.S.RegisterEvent("孵化品级筛选", On孵化品级筛选);
        ObserverModuleManager.S.RegisterEvent("孵化血脉筛选", On孵化血脉筛选);
        ObserverModuleManager.S.RegisterEvent("孵化阶段筛选", On孵化阶段筛选);

        Init筛选();
        Init孵化筛选();
        自动分解黄.onClick.AddListener(() =>
        {
            PlayerData.S.灵兽自动分解黄品 = !PlayerData.S.灵兽自动分解黄品;
            Show自动分解();
        });
        自动分解玄.onClick.AddListener(() =>
        {
            PlayerData.S.灵兽自动分解玄品 = !PlayerData.S.灵兽自动分解玄品;
            Show自动分解();
        });
        自动分解地.onClick.AddListener(() =>
        {
            PlayerData.S.灵兽自动分解地品 = !PlayerData.S.灵兽自动分解地品;
            Show自动分解();
        });
        自动分解天.onClick.AddListener(() =>
        {
            PlayerData.S.灵兽自动分解天品 = !PlayerData.S.灵兽自动分解天品;
            Show自动分解();
        });
        自动分解宇.onClick.AddListener(() =>
        {
            PlayerData.S.灵兽自动分解宇品 = !PlayerData.S.灵兽自动分解宇品;
            Show自动分解();
        });
        自动分解宙.onClick.AddListener(() =>
        {
            PlayerData.S.灵兽自动分解宙品 = !PlayerData.S.灵兽自动分解宙品;
            Show自动分解();
        });
        自动分解洪.onClick.AddListener(() =>
        {
            PlayerData.S.灵兽自动分解洪品 = !PlayerData.S.灵兽自动分解洪品;
            Show自动分解();
        });
        自动分解荒.onClick.AddListener(() =>
        {
            PlayerData.S.灵兽自动分解荒品 = !PlayerData.S.灵兽自动分解荒品;
            Show自动分解();
        });
        详情Button.onClick.AddListener(() =>
        {
            详情界面.gameObject.SetActive(true);
        });
        结束孵化Button.onClick.AddListener(() =>
        {
            if (HeroWindowController.S.当前选择孵化池 != null && HeroWindowController.S.当前选择孵化池.孵化中&&HeroWindowController.S.当前选择孵化池.父 != null &&
                HeroWindowController.S.当前选择孵化池.母 != null &&
                HeroWindowController.S.当前选择孵化池.父.灵兽Type == HeroWindowController.S.当前选择孵化池.母.灵兽Type)
            {
                HeroWindowController.S.当前选择孵化池.孵化中 = false;
                HeroWindowController.S.当前选择孵化池.父.是否在孵化 = false;
                HeroWindowController.S.当前选择孵化池.母.是否在孵化 = false;
                HeroWindowController.S.当前选择孵化池.当前道年 = 0;
                HeroWindowController.S.当前选择孵化池.需要道年 = 0;
                Show父母信息();
                Show孵化池列表();
                Show孵化信息();
                Show孵化灵兽背包();
            }
        });

        开始孵化Button.onClick.AddListener(() =>
        {
            if (HeroWindowController.S.当前选择孵化池 != null && !HeroWindowController.S.当前选择孵化池.孵化中&&HeroWindowController.S.当前选择孵化池.父 != null &&
                HeroWindowController.S.当前选择孵化池.母 != null &&
                HeroWindowController.S.当前选择孵化池.父.灵兽Type == HeroWindowController.S.当前选择孵化池.母.灵兽Type)
            {
                HeroWindowController.S.当前选择孵化池.孵化中 = true;
                HeroWindowController.S.当前选择孵化池.父.是否在孵化 = true;
                HeroWindowController.S.当前选择孵化池.母.是否在孵化 = true;
                HeroWindowController.S.当前选择孵化池.当前道年 = 0;
                HeroWindowController.S.当前选择孵化池.需要道年 = 灵兽坊Config.Get灵兽孵化时间(HeroWindowController.S.当前选择孵化池.父,
                    HeroWindowController.S.当前选择孵化池.母);
                Show父母信息();
                Show孵化池列表();
                Show孵化信息();
                Show孵化灵兽背包();
            }
            else
            {
                ObserverModuleManager.S.SendEvent("SendUIToast","请选择父母灵兽并且种类要相同");
                return;
            }
        });
        灵兽Button.onClick.AddListener(() =>
        {
            当前显示灵兽 = true;
            Show界面();
        });
        孵化Button.onClick.AddListener(() =>
        {
            当前显示灵兽 = false;
            Show界面();
        });
        最终伤害锁.onClick.AddListener(() =>
        {
            HeroWindowController.S.当前选择灵兽.最终伤害锁 = !HeroWindowController.S.当前选择灵兽.最终伤害锁;
            Show灵兽信息();
        });
        暴击伤害锁.onClick.AddListener(() =>
        {
            HeroWindowController.S.当前选择灵兽.暴击伤害锁 = !HeroWindowController.S.当前选择灵兽.暴击伤害锁;
            Show灵兽信息();
        });
        元素伤害锁.onClick.AddListener(() =>
        {
            HeroWindowController.S.当前选择灵兽.元素伤害锁 = !HeroWindowController.S.当前选择灵兽.元素伤害锁;
            Show灵兽信息();
        });
        分解Button.onClick.AddListener(() => { 灵兽分解弹窗.gameObject.SetActive(true); });
        退出Button.onClick.AddListener(() => { gameObject.SetActive(false); });
        进化Button.onClick.AddListener(() =>
        {
            if (HeroWindowController.S.当前选择灵兽.阶段Type == 阶段Type.本源体)
            {
                ObserverModuleManager.S.SendEvent("SendUIToast", "已达最大阶段");
                return;
            }

            if (!HeroWindowController.S.当前选择灵兽.最终伤害无暇 || !HeroWindowController.S.当前选择灵兽.元素伤害无暇 ||
                !HeroWindowController.S.当前选择灵兽.暴击伤害无暇)
            {
                ObserverModuleManager.S.SendEvent("SendUIToast", "资质全无暇才可以进化");
                return;
            }

            if (PlayerData.S.PropListDic[PropType.血晶] < 灵兽坊Config.Get灵兽进化消耗(HeroWindowController.S.当前选择灵兽.QualityType,
                    HeroWindowController.S.当前选择灵兽.阶段Type))
            {
                ObserverModuleManager.S.SendEvent("SendUIToast", "血晶不足");
                return;
            }

            PlayerData.S.PropListDic[PropType.血晶] -= 灵兽坊Config.Get灵兽进化消耗(HeroWindowController.S.当前选择灵兽.QualityType,
                HeroWindowController.S.当前选择灵兽.阶段Type);
            HeroWindowController.S.当前选择灵兽.阶段Type++;
            HeroWindowController.S.当前选择灵兽.最终伤害无暇 = false;
            HeroWindowController.S.当前选择灵兽.暴击伤害无暇 = false;
            HeroWindowController.S.当前选择灵兽.元素伤害无暇 = false;

            ObserverModuleManager.S.SendEvent("SendUIToast", "进化成功");
            Show灵兽信息();
        });
        洗髓Button.onClick.AddListener(() =>
        {
            int 锁Count = 0;
            if (HeroWindowController.S.当前选择灵兽.最终伤害锁) 锁Count++;
            if (HeroWindowController.S.当前选择灵兽.元素伤害锁) 锁Count++;
            if (HeroWindowController.S.当前选择灵兽.暴击伤害锁) 锁Count++;

            float 洗髓消耗 = 灵兽坊Config.Get灵兽洗髓消耗(HeroWindowController.S.当前选择灵兽.QualityType,
                HeroWindowController.S.当前选择灵兽.阶段Type) * MathF.Pow(2, 锁Count);
            if (PlayerData.S.PropListDic[PropType.血晶] < 洗髓消耗)
            {
                ObserverModuleManager.S.SendEvent("SendUIToast", "血晶不足");
                return;
            }

            if ((!HeroWindowController.S.当前选择灵兽.最终伤害锁 && HeroWindowController.S.当前选择灵兽.最终伤害无暇) ||
                (!HeroWindowController.S.当前选择灵兽.暴击伤害锁 && HeroWindowController.S.当前选择灵兽.暴击伤害无暇) ||
                (!HeroWindowController.S.当前选择灵兽.元素伤害锁 && HeroWindowController.S.当前选择灵兽.元素伤害无暇))
            {
                灵兽洗髓无暇提示弹窗.gameObject.SetActive(true);
                return;
            }

            PlayerData.S.PropListDic[PropType.血晶] -= 洗髓消耗;
            float 最大资质 = 灵兽坊Config.品级最大资质[HeroWindowController.S.当前选择灵兽.QualityType] *
                         灵兽坊Config.血脉倍数[(int)(HeroWindowController.S.当前选择灵兽.血脉Type - 1)] *
                         灵兽坊Config.阶段倍数[(int)(HeroWindowController.S.当前选择灵兽.阶段Type - 1)];
            if (!HeroWindowController.S.当前选择灵兽.最终伤害锁)
            {
                float random = Random.Range(0, 100f);
                if (random < 1f)
                {
                    HeroWindowController.S.当前选择灵兽.最终伤害无暇 = true;
                    HeroWindowController.S.当前选择灵兽.最终伤害 = 最大资质;
                }
                else
                {
                    HeroWindowController.S.当前选择灵兽.最终伤害无暇 = false;
                    HeroWindowController.S.当前选择灵兽.最终伤害 = Random.Range(0, 最大资质);
                }
            }

            if (!HeroWindowController.S.当前选择灵兽.暴击伤害锁)
            {
                float random1 = Random.Range(0, 100f);
                if (random1 < 1f)
                {
                    HeroWindowController.S.当前选择灵兽.暴击伤害无暇 = true;
                    HeroWindowController.S.当前选择灵兽.暴击伤害 = 最大资质;
                }
                else
                {
                    HeroWindowController.S.当前选择灵兽.暴击伤害无暇 = false;
                    HeroWindowController.S.当前选择灵兽.暴击伤害 = Random.Range(0, 最大资质);
                }
            }

            if (!HeroWindowController.S.当前选择灵兽.元素伤害锁)
            {
                float random2 = Random.Range(0, 100f);
                if (random2 < 1f)
                {
                    HeroWindowController.S.当前选择灵兽.元素伤害无暇 = true;
                    HeroWindowController.S.当前选择灵兽.元素伤害 = 最大资质;
                }
                else
                {
                    HeroWindowController.S.当前选择灵兽.元素伤害无暇 = false;
                    HeroWindowController.S.当前选择灵兽.元素伤害 = Random.Range(0, 最大资质);
                }
            }

            Show当前血晶();
            Show灵兽信息();
        });

        翻页加.onClick.AddListener(() =>
        {
            背包页数++;
            Show灵兽背包();
        });
        翻页减.onClick.AddListener(() =>
        {
            背包页数--;
            Show灵兽背包();
        });
        孵化翻页加.onClick.AddListener(() =>
        {
            孵化背包页数++;
            Show孵化灵兽背包();
        });
        孵化翻页减.onClick.AddListener(() =>
        {
            孵化背包页数--;
            Show孵化灵兽背包();
        });
        减Button.onClick.AddListener(() =>
        {
            当前砸蛋数量--;
            当前砸蛋数量 = Math.Max(0, 当前砸蛋数量);
            Show灵蛋信息();
        });
        加Button.onClick.AddListener(() =>
        {
            // 灵兽蛋数量可能超过 int.MaxValue，先比较再自增，避免强转 int 溢出为负数
            if (当前砸蛋数量 < PlayerData.S.灵兽蛋数量) 当前砸蛋数量++;
            Show灵蛋信息();
        });
        Slider.onValueChanged.AddListener((value) =>
        {
            // Slider 最大值是蛋数（float），可能超过 int.MaxValue，先钳到 int 上限再转换
            int newcount = (int)Math.Min(value, (float)int.MaxValue);
            Slider.value = newcount;
            当前砸蛋数量 = newcount;
            Show灵蛋信息();
        });
        砸蛋Button.onClick.AddListener(() => { StartCoroutine(砸蛋()); });
        性别.onClick.AddListener(() =>
        {
            下拉区域mask.gameObject.SetActive(true);
            性别下拉区域.gameObject.SetActive(true);
        });
        品级.onClick.AddListener(() =>
        {
            下拉区域mask.gameObject.SetActive(true);
            品级下拉区域.gameObject.SetActive(true);
        });
        血脉.onClick.AddListener(() =>
        {
            下拉区域mask.gameObject.SetActive(true);
            血脉下拉区域.gameObject.SetActive(true);
        });
        阶段筛选Button.onClick.AddListener(() =>
        {
            下拉区域mask.gameObject.SetActive(true);
            阶段下拉区域.gameObject.SetActive(true);
        });
        元素筛选Button.onClick.AddListener(() =>
        {
            下拉区域mask.gameObject.SetActive(true);
            元素下拉区域.gameObject.SetActive(true);
        });
        下拉区域mask.onClick.AddListener(() =>
        {
            性别下拉区域.gameObject.SetActive(false);
            品级下拉区域.gameObject.SetActive(false);
            血脉下拉区域.gameObject.SetActive(false);
            阶段下拉区域.gameObject.SetActive(false);
            元素下拉区域.gameObject.SetActive(false);
            下拉区域mask.gameObject.SetActive(false);
        });
        孵化性别Button.onClick.AddListener(() =>
        {
            孵化mask.gameObject.SetActive(true);
            孵化性别下拉区域.gameObject.SetActive(true);
        });
        孵化品级Button.onClick.AddListener(() =>
        {
            孵化mask.gameObject.SetActive(true);
            孵化品级下拉区域.gameObject.SetActive(true);
        });
        孵化血脉Button.onClick.AddListener(() =>
        {
            孵化mask.gameObject.SetActive(true);
            孵化血脉下拉区域.gameObject.SetActive(true);
        });
        孵化阶段Button.onClick.AddListener(() =>
        {
            孵化mask.gameObject.SetActive(true);
            孵化阶段下拉区域.gameObject.SetActive(true);
        });
        孵化mask.onClick.AddListener(() =>
        {
            孵化性别下拉区域.gameObject.SetActive(false);
            孵化品级下拉区域.gameObject.SetActive(false);
            孵化血脉下拉区域.gameObject.SetActive(false);
            孵化阶段下拉区域.gameObject.SetActive(false);
            孵化mask.gameObject.SetActive(false);
        });
    }

    public void 无暇确定洗练(object[] obj)
    {
        int 锁Count = 0;
        if (HeroWindowController.S.当前选择灵兽.最终伤害锁) 锁Count++;
        if (HeroWindowController.S.当前选择灵兽.元素伤害锁) 锁Count++;
        if (HeroWindowController.S.当前选择灵兽.暴击伤害锁) 锁Count++;

        float 洗髓消耗 = 灵兽坊Config.Get灵兽洗髓消耗(HeroWindowController.S.当前选择灵兽.QualityType,
            HeroWindowController.S.当前选择灵兽.阶段Type) * MathF.Pow(2, 锁Count);
        if (PlayerData.S.PropListDic[PropType.血晶] < 洗髓消耗)
        {
            ObserverModuleManager.S.SendEvent("SendUIToast", "血晶不足");
            return;
        }

        PlayerData.S.PropListDic[PropType.血晶] -= 洗髓消耗;
        float 最大资质 = 灵兽坊Config.品级最大资质[HeroWindowController.S.当前选择灵兽.QualityType] *
                     灵兽坊Config.血脉倍数[(int)(HeroWindowController.S.当前选择灵兽.血脉Type - 1)] *
                     灵兽坊Config.阶段倍数[(int)(HeroWindowController.S.当前选择灵兽.阶段Type - 1)];
        if (!HeroWindowController.S.当前选择灵兽.最终伤害锁)
        {
            float random = Random.Range(0, 100f);
            if (random < 1f)
            {
                HeroWindowController.S.当前选择灵兽.最终伤害无暇 = true;
                HeroWindowController.S.当前选择灵兽.最终伤害 = 最大资质;
            }
            else
            {
                HeroWindowController.S.当前选择灵兽.最终伤害无暇 = false;
                HeroWindowController.S.当前选择灵兽.最终伤害 = Random.Range(0, 最大资质);
            }
        }

        if (!HeroWindowController.S.当前选择灵兽.暴击伤害锁)
        {
            float random1 = Random.Range(0, 100f);
            if (random1 < 1f)
            {
                HeroWindowController.S.当前选择灵兽.暴击伤害无暇 = true;
                HeroWindowController.S.当前选择灵兽.暴击伤害 = 最大资质;
            }
            else
            {
                HeroWindowController.S.当前选择灵兽.暴击伤害无暇 = false;
                HeroWindowController.S.当前选择灵兽.暴击伤害 = Random.Range(0, 最大资质);
            }
        }

        if (!HeroWindowController.S.当前选择灵兽.元素伤害锁)
        {
            float random2 = Random.Range(0, 100f);
            if (random2 < 1f)
            {
                HeroWindowController.S.当前选择灵兽.元素伤害无暇 = true;
                HeroWindowController.S.当前选择灵兽.元素伤害 = 最大资质;
            }
            else
            {
                HeroWindowController.S.当前选择灵兽.元素伤害无暇 = false;
                HeroWindowController.S.当前选择灵兽.元素伤害 = Random.Range(0, 最大资质);
            }
        }

        Show灵兽信息();
    }


    private static void 刷新下拉框高度(GameObject 下拉区域, int 选项数量)
    {
        const float 选项高度 = 51f;
        const int 最多显示数量 = 5;
        float 高度 = Mathf.Min(选项数量, 最多显示数量) * 选项高度;
        var 下拉框 = (RectTransform)下拉区域.transform;
        var 视口 = (RectTransform)下拉框.Find("Viewport");
        下拉框.sizeDelta = new Vector2(下拉框.sizeDelta.x, 高度);
        视口.sizeDelta = new Vector2(视口.sizeDelta.x, 高度);
        var 滚动 = 下拉区域.GetComponent<ScrollRect>();
        滚动.vertical = 选项数量 > 最多显示数量;
        滚动.content.anchoredPosition = Vector2.zero;
    }

    public void Init筛选()
    {
        foreach (Transform item in 性别下拉区域Content.transform)
        {
            Destroy(item.gameObject);
        }

        foreach (Transform item in 品级下拉区域Content.transform)
        {
            Destroy(item.gameObject);
        }

        foreach (Transform item in 血脉下拉区域Content.transform)
        {
            Destroy(item.gameObject);
        }

        foreach (Transform item in 阶段下拉区域Content.transform)
        {
            Destroy(item.gameObject);
        }

        foreach (Transform item in 元素下拉区域Content.transform)
        {
            Destroy(item.gameObject);
        }

        for (int i = 0; i < Enum.GetValues(typeof(性别)).Length; i++)
        {
            var 性别筛选item = Instantiate(Resources.Load("Prefabs/Window/灵兽坊/灵兽性别筛选Item"), 性别下拉区域Content.transform)
                .GetComponent<灵兽性别筛选Item>();
            性别筛选item.性别 = (性别)i;
            性别筛选item.SetItem();
        }

        for (int i = 0; i < Enum.GetValues(typeof(血脉Type)).Length; i++)
        {
            var 血脉筛选item = Instantiate(Resources.Load("Prefabs/Window/灵兽坊/灵兽血脉筛选Item"), 血脉下拉区域Content.transform)
                .GetComponent<灵兽血脉筛选Item>();
            血脉筛选item.血脉Type = (血脉Type)i;
            血脉筛选item.SetItem();
        }

        for (int i = 0; i < Enum.GetValues(typeof(阶段Type)).Length; i++)
        {
            var 阶段筛选item = Instantiate(Resources.Load("Prefabs/Window/灵兽坊/灵兽阶段筛选Item"), 阶段下拉区域Content.transform)
                .GetComponent<灵兽阶段筛选Item>();
            阶段筛选item.阶段Type = (阶段Type)i;
            阶段筛选item.SetItem();
        }

        for (int i = 0; i < Enum.GetValues(typeof(YuanSuType)).Length; i++)
        {
            var 元素筛选item = Instantiate(Resources.Load("Prefabs/Window/灵兽坊/灵兽元素筛选Item"), 元素下拉区域Content.transform)
                .GetComponent<灵兽元素筛选Item>();
            元素筛选item.YuanSuType = (YuanSuType)i;
            元素筛选item.SetItem();
        }

        for (int i = 0; i < Enum.GetValues(typeof(QualityType)).Length; i++)
        {
            var 品级筛选item = Instantiate(Resources.Load("Prefabs/Window/灵兽坊/灵兽品质筛选Item"), 品级下拉区域Content.transform)
                .GetComponent<灵兽品级筛选Item>();
            品级筛选item.QualityType = (QualityType)i;
            品级筛选item.SetItem();
        }

        刷新下拉框高度(性别下拉区域, Enum.GetValues(typeof(性别)).Length);
        刷新下拉框高度(品级下拉区域, Enum.GetValues(typeof(QualityType)).Length);
        刷新下拉框高度(血脉下拉区域, Enum.GetValues(typeof(血脉Type)).Length);
        刷新下拉框高度(阶段下拉区域, Enum.GetValues(typeof(阶段Type)).Length);
        刷新下拉框高度(元素下拉区域, Enum.GetValues(typeof(YuanSuType)).Length);
    }

    public void Init孵化筛选()
    {
        foreach (Transform item in 孵化性别下拉区域Content.transform)
        {
            Destroy(item.gameObject);
        }

        foreach (Transform item in 孵化品级下拉区域Content.transform)
        {
            Destroy(item.gameObject);
        }

        foreach (Transform item in 孵化血脉下拉区域Content.transform)
        {
            Destroy(item.gameObject);
        }

        foreach (Transform item in 孵化阶段下拉区域Content.transform)
        {
            Destroy(item.gameObject);
        }

        for (int i = 0; i < Enum.GetValues(typeof(性别)).Length; i++)
        {
            var 性别筛选item = Instantiate(Resources.Load("Prefabs/Window/灵兽坊/孵化性别筛选Item"), 孵化性别下拉区域Content.transform)
                .GetComponent<孵化性别筛选Item>();
            性别筛选item.性别 = (性别)i;
            性别筛选item.SetItem();
        }

        for (int i = 0; i < Enum.GetValues(typeof(QualityType)).Length; i++)
        {
            var 品级筛选item = Instantiate(Resources.Load("Prefabs/Window/灵兽坊/孵化品级筛选Item"), 孵化品级下拉区域Content.transform)
                .GetComponent<孵化品级筛选Item>();
            品级筛选item.QualityType = (QualityType)i;
            品级筛选item.SetItem();
        }

        for (int i = 0; i < Enum.GetValues(typeof(血脉Type)).Length; i++)
        {
            var 血脉筛选item = Instantiate(Resources.Load("Prefabs/Window/灵兽坊/孵化血脉筛选Item"), 孵化血脉下拉区域Content.transform)
                .GetComponent<孵化血脉筛选Item>();
            血脉筛选item.血脉Type = (血脉Type)i;
            血脉筛选item.SetItem();
        }

        for (int i = 0; i < Enum.GetValues(typeof(阶段Type)).Length; i++)
        {
            var 阶段筛选item = Instantiate(Resources.Load("Prefabs/Window/灵兽坊/孵化阶段筛选Item"), 孵化阶段下拉区域Content.transform)
                .GetComponent<孵化阶段筛选Item>();
            阶段筛选item.阶段Type = (阶段Type)i;
            阶段筛选item.SetItem();
        }

        刷新下拉框高度(孵化性别下拉区域, Enum.GetValues(typeof(性别)).Length);
        刷新下拉框高度(孵化品级下拉区域, Enum.GetValues(typeof(QualityType)).Length);
        刷新下拉框高度(孵化血脉下拉区域, Enum.GetValues(typeof(血脉Type)).Length);
        刷新下拉框高度(孵化阶段下拉区域, Enum.GetValues(typeof(阶段Type)).Length);
    }

    public IEnumerator 砸蛋()
    {
        // 防重入：上一批还在跑（含 toast 逐帧弹出）时忽略重复点击，避免叠加开蛋
        if (正在砸蛋) yield break;
        正在砸蛋 = true;
        try
        {
            // 数量缓存到局部变量并按当前蛋数夹紧，避免循环过程中读取被改动的字段脏值
            // 当前砸蛋数量是 int，先取 min 再转换；蛋数超过 int.MaxValue 时直接强转会溢出成负数
            int 开蛋数量 = (int)Math.Min((float)当前砸蛋数量, PlayerData.S.灵兽蛋数量);
            if (开蛋数量 <= 0)
            {
                ObserverModuleManager.S.SendEvent("SendUIToast", "没有可砸的灵兽蛋");
                yield break;
            }

            // 关键：先扣蛋、再重置选择数量，最后才生成灵兽。
            // 之前扣蛋和清零都写在循环之后，一旦循环中途抛异常（如品质为 None 取字典），
            // 就会跳过扣蛋与清零，导致蛋不消耗、数量不清零，重复点击无限叠加开出的灵兽。
            PlayerData.S.灵兽蛋数量 -= 开蛋数量;
            当前砸蛋数量 = 0;
            Show灵蛋信息();

            // 判定各品质是否自动分解为血晶（不生成灵兽对象）：
            // 1. 手动勾选 灵兽自动分解X品 → 分解
            // 2. 本次开蛋总数超过 默认分解X品数量 → 默认分解该品质（开蛋越多，越低品越全部分解）
            // 品质概率不变、生成数量无上限；未触发分解的品质正常生成灵兽
            // 荒品无默认阈值，只有勾选才会分解
            Dictionary<QualityType, bool> 自动分解 = new Dictionary<QualityType, bool>
            {
                { QualityType.黄品, PlayerData.S.灵兽自动分解黄品 || 开蛋数量 > 灵兽坊Config.默认分解黄品数量 },
                { QualityType.玄品, PlayerData.S.灵兽自动分解玄品 || 开蛋数量 > 灵兽坊Config.默认分解玄品数量 },
                { QualityType.地品, PlayerData.S.灵兽自动分解地品 || 开蛋数量 > 灵兽坊Config.默认分解地品数量 },
                { QualityType.天品, PlayerData.S.灵兽自动分解天品 || 开蛋数量 > 灵兽坊Config.默认分解天品数量 },
                { QualityType.宇品, PlayerData.S.灵兽自动分解宇品 || 开蛋数量 > 灵兽坊Config.默认分解宇品数量 },
                { QualityType.宙品, PlayerData.S.灵兽自动分解宙品 || 开蛋数量 > 灵兽坊Config.默认分解宙品数量 },
                { QualityType.洪品, PlayerData.S.灵兽自动分解洪品 || 开蛋数量 > 灵兽坊Config.默认分解洪品数量 },
                { QualityType.荒品, PlayerData.S.灵兽自动分解荒品 },
            };
            int[] 各品质数量 = new int[灵兽坊Config.灵兽蛋概率.Count];
            if (开蛋数量 <= 灵兽坊Config.默认分解黄品数量)
            {
                // 少量开蛋保留逐次随机，避免影响前期的单抽体验
                for (int i = 0; i < 开蛋数量; i++)
                {
                    各品质数量[(int)抽灵兽品质() - 1]++;
                }
            }
            else
            {
                // 大量开蛋直接按权重算出各品质数量，不再逐蛋抽取
                float 荒品权重倍数 = Mathf.Max(0f, 1f + 属性config.仙子总属性.灵兽蛋荒品概率增加 / 100f);
                var 概率表 = 灵兽坊Config.灵兽蛋概率;
                double 总权重 = 0;
                for (int i = 0; i < 概率表.Count; i++)
                {
                    总权重 += (QualityType)(i + 1) == QualityType.荒品 ? 概率表[i] * 荒品权重倍数 : 概率表[i];
                }

                // 对累计权重取整，末档补齐尾差，保证各品质数量之和严格等于开蛋数量
                double 累计权重 = 0;
                int 已分配数量 = 0;
                for (int i = 0; i < 概率表.Count; i++)
                {
                    累计权重 += (QualityType)(i + 1) == QualityType.荒品 ? 概率表[i] * 荒品权重倍数 : 概率表[i];
                    int 累计分配数量 = i == 概率表.Count - 1
                        ? 开蛋数量
                        : (int)Math.Round(开蛋数量 * 累计权重 / 总权重, MidpointRounding.AwayFromZero);
                    各品质数量[i] = 累计分配数量 - 已分配数量;
                    已分配数量 = 累计分配数量;
                }
            }

            Dictionary<灵兽Type, int> 砸蛋字典 = new Dictionary<灵兽Type, int>();
            long 血晶增量 = 0;
            for (int i = 0; i < 各品质数量.Length; i++)
            {
                QualityType qualityType = (QualityType)(i + 1);
                int 品质数量 = 各品质数量[i];
                if (品质数量 == 0) continue;

                if (自动分解[qualityType])
                {
                    // 自动分解只结算一次乘法，不遍历单只灵兽，也不生成对象
                    血晶增量 += (long)灵兽坊Config.灵兽分解[qualityType] * 品质数量;
                    continue;
                }

                // 只有保留下来的灵兽需要逐只生成
                for (int j = 0; j < 品质数量; j++)
                {
                    灵兽 灵兽 = 灵兽坊Config.砸蛋获得灵兽(qualityType);
                    if (砸蛋字典.ContainsKey(灵兽.灵兽Type))
                    {
                        砸蛋字典[灵兽.灵兽Type]++;
                    }
                    else
                    {
                        砸蛋字典[灵兽.灵兽Type] = 1;
                    }
                    PlayerData.S.灵兽列表.Add(灵兽);
                }
            }
            if (血晶增量 > 0)
            {
                PlayerData.S.PropListDic[PropType.血晶] += (float)血晶增量;
                Show当前血晶();
            }

            PlayerData.S.任务完成字典[任务Type.开灵兽蛋] = true;
            ObserverModuleManager.S.SendEvent("刷新任务栏");
            Show灵兽背包();

            // 保留下来的灵兽：按种类聚合 toast
            foreach (var item in 砸蛋字典)
            {
                ObserverModuleManager.S.SendEvent("SendUIToast", 灵兽坊Config.灵兽名[item.Key], 灵兽坊Config.灵兽品质[item.Key],
                    item.Value);
                yield return new WaitForSeconds(0.1f);
            }
            // 自动分解汇总：一条 toast，用字符串展示避免大数 int 溢出
            if (血晶增量 > 0)
            {
                ObserverModuleManager.S.SendEvent("SendUIToast",
                    "自动分解灵兽，获得血晶 " + PlayerData.S.格式化数字(血晶增量));
            }
        }
        finally
        {
            正在砸蛋 = false;
        }
    }

    /// <summary>按灵兽蛋概率表抽一次品质；荒品权重受仙子「灵兽蛋荒品概率增加」乘区放大</summary>
    private static QualityType 抽灵兽品质()
    {
        QualityType qualityType = QualityType.None;
        // +100% 表示荒品权重 ×2，其余品质权重不变
        float 荒品权重倍数 = Mathf.Max(0f, 1f + 属性config.仙子总属性.灵兽蛋荒品概率增加 / 100f);
        var 概率表 = 灵兽坊Config.灵兽蛋概率;
        // 先算放大后的总权重，随机上限跟着走，保证翻倍真的生效
        float 总权重 = 0f;
        for (int i = 0; i < 概率表.Count; i++)
        {
            总权重 += (QualityType)(i + 1) == QualityType.荒品 ? 概率表[i] * 荒品权重倍数 : 概率表[i];
        }
        float random = Random.Range(0, 总权重);
        float count = 0;
        for (int i = 0; i < 概率表.Count; i++)
        {
            count += (QualityType)(i + 1) == QualityType.荒品 ? 概率表[i] * 荒品权重倍数 : 概率表[i];
            if (random <= count)
            {
                qualityType = (QualityType)(i + 1);
                break;
            }
        }
        // 概率表总和不足总权重时，尾段随机值回退为最低品质黄品
        if (qualityType == QualityType.None)
        {
            qualityType = QualityType.黄品;
        }
        return qualityType;
    }
    
    
    
    
    
    
    
    
    
    
    //孵化界面
    public TextMeshProUGUI 当前孵化池数量;
    public TextMeshProUGUI 最大孵化池数量;
    public GameObject 孵化池列表;
    public Button 父bg;
    public Image 父icon;
    public TextMeshProUGUI 父Name;
    public TextMeshProUGUI 父血脉;
    public GameObject 父Content;

    public Button 母bg;
    public Image 母icon;
    public TextMeshProUGUI 母Name;
    public TextMeshProUGUI 母血脉;
    public GameObject 母Content;
    public GameObject 父母信息Content;

    public Image 孵化进度条;
    public TextMeshProUGUI 孵化百分比;
    public Button 结束孵化Button;
    public Button 开始孵化Button;


    public Button 孵化性别Button;
    public Button 孵化品级Button;
    public Button 孵化血脉Button;
    public Button 孵化阶段Button;
    
    public TextMeshProUGUI 孵化性别筛选Text;
    public TextMeshProUGUI 孵化品级筛选Text;
    public TextMeshProUGUI 孵化血脉筛选Text;
    public TextMeshProUGUI 孵化阶段筛选Text;

    public GameObject 孵化性别下拉区域;
    public GameObject 孵化品级下拉区域;
    public GameObject 孵化血脉下拉区域;
    public GameObject 孵化阶段下拉区域;
    public GameObject 孵化性别下拉区域Content;
    public GameObject 孵化品级下拉区域Content;
    public GameObject 孵化血脉下拉区域Content;
    public GameObject 孵化阶段下拉区域Content;
    
    public Button 孵化mask;
    public GameObject 孵化灵兽背包;
    public Button 孵化翻页减;
    public Button 孵化翻页加;
    public TextMeshProUGUI 孵化num;

    private 性别 孵化性别筛选;
    private QualityType 孵化品级筛选;
    private 血脉Type 孵化血脉筛选;
    private 阶段Type 孵化阶段筛选;

    private int 孵化背包页数 = 1;
    private const int 每页孵化灵兽数 = 30;
    private readonly List<灵兽> 孵化筛选列表 = new List<灵兽>();
    private readonly List<孵化灵兽item> 孵化item池 = new List<孵化灵兽item>();

    public int Get孵化中孵化池数量()
    {
        int count = 0;
        foreach (var item in PlayerData.S.孵化池列表)
        {
            if (item.Value.孵化中)
            {
                count++;
            }
        }

        return count;
    }
    public void Show孵化信息()
    {
        当前孵化池数量.text=Get孵化中孵化池数量().ToString();
        最大孵化池数量.text=PlayerData.S.建筑等级Dic[建筑Type.灵兽坊].ToString();
    }

    public void Show孵化池列表()
    {
        foreach (Transform item in 孵化池列表.transform)
        {
            Destroy(item.gameObject);
        }

        foreach (var item in PlayerData.S.孵化池列表)
        {
            if (!item.Value.孵化中)
            {
                item.Value.父 = null;
                item.Value.母 = null;
            }
            var 孵化池 = Instantiate(Resources.Load("Prefabs/Window/灵兽坊/孵化池item"),孵化池列表.transform).GetComponent<孵化池item>();
            孵化池.孵化池 = item.Value;
            孵化池.SetItem();
        }
    }

    public void Show父母信息()
    {
        if (HeroWindowController.S.当前选择孵化池 == null)
        {
            父母信息Content.gameObject.SetActive(false);
        }
        else
        {
            if (HeroWindowController.S.当前选择孵化池.孵化中)
            {
                开始孵化Button.gameObject.SetActive(false);
                结束孵化Button.gameObject.SetActive(true);
            }
            else
            {
                开始孵化Button.gameObject.SetActive(true);
                结束孵化Button.gameObject.SetActive(false);
            }
            父母信息Content.gameObject.SetActive(true);
            if (HeroWindowController.S.当前选择孵化池.父 == null)
            {
                父Content.gameObject.SetActive(false);
            }
            else
            {
                父Content.gameObject.SetActive(true);
                父bg.image.sprite = Resources.Load<Sprite>("Sprite/灵兽坊新/亲代灵兽_荒品_174x174");
                父icon.sprite = ResourcesConfig.Get灵兽Sprite(HeroWindowController.S.当前选择孵化池.父.灵兽Type);
                父Name.text = 灵兽坊Config.多语言灵兽名[HeroWindowController.S.当前选择孵化池.父.灵兽Type];
                父血脉.text=灵兽坊Config.多语言血脉Name[HeroWindowController.S.当前选择孵化池.父.血脉Type];
            }
            
            if (HeroWindowController.S.当前选择孵化池.母 == null)
            {
                母Content.gameObject.SetActive(false);
            }
            else
            {
                母Content.gameObject.SetActive(true);
                母bg.image.sprite = Resources.Load<Sprite>("Sprite/灵兽坊新/亲代灵兽_荒品_174x174");
                母icon.sprite = ResourcesConfig.Get灵兽Sprite(HeroWindowController.S.当前选择孵化池.母.灵兽Type);
                母Name.text = 灵兽坊Config.多语言灵兽名[HeroWindowController.S.当前选择孵化池.母.灵兽Type];
                母血脉.text=灵兽坊Config.多语言血脉Name[HeroWindowController.S.当前选择孵化池.母.血脉Type];
            }

            if (HeroWindowController.S.当前选择孵化池.需要道年 == 0)
            {
                孵化进度条.fillAmount = 0;
                孵化百分比.text = "0%";
            }
            else
            {
                孵化进度条.fillAmount = HeroWindowController.S.当前选择孵化池.当前道年 / HeroWindowController.S.当前选择孵化池.需要道年;
                孵化百分比.text = (HeroWindowController.S.当前选择孵化池.当前道年 / HeroWindowController.S.当前选择孵化池.需要道年*100f).ToString("F1")+"%";
            }
        }
    }

    public void Show孵化灵兽背包()
    {
        Show孵化筛选文字();
        // 先剔除对象池中已被销毁的引用
        孵化item池.RemoveAll(item => item == null);
        // 清理不属于本池的残留 item
        for (int i = 孵化灵兽背包.transform.childCount - 1; i >= 0; i--)
        {
            var 子物体 = 孵化灵兽背包.transform.GetChild(i);
            var 子item = 子物体.GetComponent<孵化灵兽item>();
            if (子item != null && !孵化item池.Contains(子item))
            {
                Destroy(子物体.gameObject);
            }
        }

        // 每次调用都重扫最新列表数据并排序，保证显示的永远是最新状态
        int 列表总数 = PlayerData.S.灵兽列表.Count;
        孵化筛选列表.Clear();
        var 灵兽列表 = PlayerData.S.灵兽列表;
        for (int i = 0; i < 列表总数; i++)
        {
            var item = 灵兽列表[i];
            if (item.是否在孵化) continue;
            if (孵化性别筛选 != global::性别.None && item.性别 != 孵化性别筛选) continue;
            if (孵化品级筛选 != QualityType.None && item.QualityType != 孵化品级筛选) continue;
            if (孵化血脉筛选 != 血脉Type.None && item.血脉Type != 孵化血脉筛选) continue;
            if (孵化阶段筛选 != 阶段Type.None && item.阶段Type != 孵化阶段筛选) continue;
            孵化筛选列表.Add(item);
        }

        // 排序：已指派英雄（HeroType != None）的排最前，组内按品级从高到低（荒品→黄品）
        孵化筛选列表.Sort((a, b) =>
        {
            bool a装备 = a.HeroType != HeroType.None;
            bool b装备 = b.HeroType != HeroType.None;
            if (a装备 != b装备)
            {
                return a装备 ? -1 : 1;
            }

            return b.QualityType.CompareTo(a.QualityType);
        });

        int 总页数 = Mathf.Max(1, Mathf.CeilToInt((float)孵化筛选列表.Count / 每页孵化灵兽数));
        孵化背包页数 = Mathf.Clamp(孵化背包页数, 1, 总页数);

        int 开始索引 = (孵化背包页数 - 1) * 每页孵化灵兽数;
        int 本页数量 = Mathf.Min(每页孵化灵兽数, 孵化筛选列表.Count - 开始索引);

        // 对象池：只实例化一次，之后翻页仅复用刷新数据
        while (孵化item池.Count < 每页孵化灵兽数)
        {
            var 新item = Instantiate(Resources.Load("Prefabs/Window/灵兽坊/孵化灵兽item"), 孵化灵兽背包.transform).GetComponent<孵化灵兽item>();
            孵化item池.Add(新item);
        }

        for (int i = 0; i < 每页孵化灵兽数; i++)
        {
            var item = 孵化item池[i];
            if (i < 本页数量)
            {
                item.gameObject.SetActive(true);
                item.灵兽 = 孵化筛选列表[开始索引 + i];
                item.SetItem();
            }
            else
            {
                item.gameObject.SetActive(false);
            }
        }
        孵化num.text = 孵化背包页数 + " / " + 总页数;
    }
}
