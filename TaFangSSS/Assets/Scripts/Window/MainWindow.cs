using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Config;
using DG.Tweening;
using HongHuang.CloudBridge;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public enum 主页地图Type
{
    None,
    东胜神州,
    南蟾部洲,
    西牛贺州,
    北俱芦洲,
    天庭,
    天外天,
}
public class MainWindow : MonoBehaviour
{
    public Button 主页加入愿望单按钮;

    public Button 意见反馈按钮;
    public Button 导出存档按钮;
    public Button 新手攻略按钮;

    public Button 更多菜单关闭Button;

    public Button 时间加速Button;
    public GameObject 时间加速窗口;
    public GameObject 须弥宫窗口;
    public GameObject 娲皇宫窗口;
    public GameObject 碧游宫窗口;
    public GameObject 玉虚宫窗口;
    public GameObject 八景宫窗口;

    public Button 反馈Button;
    public Button 任务栏Button;
    public GameObject 任务区域;

    public GameObject 愿望单提示;
    public TextMeshProUGUI 愿望单提示Text;

    public Button 新手攻略Button;
    public GameObject 新手攻略;

    public TextMeshProUGUI 轮回次数;

    public Button 导出存档Button;

    public Button 三十三重天Button;

    public Button 加入愿望单按钮;
    public Button 返回战斗按钮;
    public Button 洪荒世界按钮;
    public Button 返回道场按钮;
    public Button 诸天战场按钮;
    public Button 内世界按钮;
    public GameObject 道场;
    public GameObject 地图;
    private bool 显示道场=false;

    // 道场 ⇄ 选关地图的云雾转场（美术交接包 Assets/HongHuang/CloudBridge）
    private CloudBridge 云雾转场;
    private GameObject 云雾节点;
    private static readonly string[] 云雾贴图名 =
    {
        "Cover", "MistA", "MistB", "MistC", "ScrollA", "ScrollB", "DojoEdge", "DojoLand"
    };

    public RectTransform 地图布局RectTransform;
    public Button 左翻页Button;
    public Button 右翻页Button;
    public HorizontalLayoutGroup 地图布局;   // 挂 HorizontalLayoutGroup 的那个「地图」
    public float 动画时长 = 0.05f;
    private Tween 翻页Tween;    

    // 挂机保护：在 UI 场景无操作超过该时长且后台战斗仍在进行，自动切回战斗场景
    private const float 无操作自动返回战斗时间 = 180f;
    private float 最后操作时间;
    private Vector3 上次鼠标位置;
    private 主页地图Type 主页地图Type = 主页地图Type.东胜神州;
    private float 当前Left;   // 用一个 float 跟踪，避免 int 取整导致跳变
    public 神通配置弹窗 神通配置弹窗;
    
  
    public GameObject BuffContent;
    public 丹药选择弹窗 丹药选择弹窗;
    public Button 远古遗迹按钮;
    public 远古遗迹窗口 远古遗迹窗口;
    public Button 洞天秘境按钮;
    public 洞天秘境窗口 洞天秘境窗口;
    public Button 符文之地按钮;
    public 符文之地窗口 符文之地窗口;
    public Button 设置按钮;
    public Button 游戏设置按钮;
    public GameObject 更多菜单;
    public Canvas canvas;
    public 紫霄宫传道窗口 紫霄宫传道窗口;
    public Button 紫霄宫传道Button;
    public TextMeshProUGUI 道龄剩余时间;
    public TextMeshProUGUI 道龄所需时间;

    public TextMeshProUGUI 道龄;
    public TextMeshProUGUI Name;
    public TextMeshProUGUI JingJie;
    public Slider JingJieSlider;
    public TextMeshProUGUI CurrentExp;
    public TextMeshProUGUI LingQi;
    public TextMeshProUGUI 灵石;
    public TextMeshProUGUI GongDe;
    public TextMeshProUGUI 矿石;
    public TextMeshProUGUI 玄铁;
    public TextMeshProUGUI 玉髓;

    public Button 招募卷Debug;
    public Button 招募按钮;
    public Button 英雄按钮;
    public Button 储物袋按钮;
    public Button 经验值Debug;
    public Button 道宝Button;
    public Button 城墙Button;
    public Button 炼器Button;
    public Button 坊市Button;
    public Button 炼丹Button;
    public Button 任务Button;
    public Button 坊市按钮;
    public Button 道侣按钮;
    public Button 炼丹按钮;

    public GameObject 坊市窗口;
    

    public 主线关卡窗口 主线关卡窗口;
    public 凌霄宝殿窗口 凌霄宝殿窗口;
    public 三十三重天窗口 三十三重天窗口;
    public 混沌虚空窗口 混沌虚空窗口;
    public 通天塔窗口 通天塔窗口;
    public Button 通天塔;
    public 世界树窗口 世界树窗口;
    public Button 世界树;
    
    public 血海窗口 血海窗口;
    public Button 血海;
    
    public 不周山窗口 不周山窗口;
    public Button 不周山;
    public Button 三十三重天按钮;
    public Button 主线关卡Debug;
    public Button 城墙Debug;
    public Button 灵物Debug;

    public GameObject 通天塔收获弹窗;
    public GameObject 世界树收获弹窗;
    public GameObject 血海收获弹窗;
    public GameObject 不周山收获弹窗;

    private int 引导count = 0;
   
    
    public void Show道场和地图()
    {
        if (显示道场)
        {
            道场.gameObject.SetActive(true);
            地图.gameObject.SetActive(false);
            洪荒世界按钮.gameObject.SetActive(true);
            返回道场按钮.gameObject.SetActive(false);
            右翻页Button.gameObject.SetActive(false);
            左翻页Button.gameObject.SetActive(false);
        }
        else
        {
            道场.gameObject.SetActive(false);
            地图.gameObject.SetActive(true);
            洪荒世界按钮.gameObject.SetActive(false);
            返回道场按钮.gameObject.SetActive(true);
            右翻页Button.gameObject.SetActive(true);
            左翻页Button.gameObject.SetActive(true);
        }
    }
    // 转场节点必须独立于道场、地图，脚本会盖一层全屏云雾并临时拉远整页地图。
    // 贴图从 Resources/CloudArt 直读，缺图返回 null，调用方退回原来的瞬切。
    private CloudBridge 取云雾转场()
    {
        if (云雾转场 != null) return 云雾转场;
        var 贴图 = new Texture2D[云雾贴图名.Length];
        for (int i = 0; i < 云雾贴图名.Length; i++)
        {
            贴图[i] = Resources.Load<Texture2D>("CloudArt/" + 云雾贴图名[i]);
            if (贴图[i] == null) return null;
        }
        云雾节点 = new GameObject("HH_CloudBridge");
        云雾转场 = 云雾节点.AddComponent<CloudBridge>();
        云雾转场.textures = 贴图;
        云雾转场.dojo = 道场;
        // 各洲共用同一个地图容器，art 在每次播放前指向当时显示的那一页
        var 页 = new CloudBridge.Page
        {
            root = 地图,
            bars = 取透明度组(左翻页Button.gameObject),
            signs = 取透明度组(右翻页Button.gameObject)
        };
        云雾转场.east = 页;
        云雾转场.south = new CloudBridge.Page { root = 地图, bars = 页.bars, signs = 页.signs };
        // 云完全遮住时脚本已开关好道场与地图，这里只同步按钮显示，不再重复切根节点
        云雾转场.Covered += (进入地图, 南洲) =>
        {
            显示道场 = !进入地图;
            Show道场和地图();
        };
        return 云雾转场;
    }

    private static CanvasGroup 取透明度组(GameObject 节点)
    {
        var 组 = 节点.GetComponent<CanvasGroup>();
        return 组 != null ? 组 : 节点.AddComponent<CanvasGroup>();
    }

    // 翻页后当前洲会变，地图缩放取景挂在整页上，播放前要换成当时显示的一页
    private RectTransform 取当前地图页()
    {
        string 名;
        switch (PlayerData.S.主页地图Type)
        {
            case 主页地图Type.东胜神州: 名 = "东胜神州"; break;
            case 主页地图Type.南蟾部洲: 名 = "南蟾部洲"; break;
            case 主页地图Type.西牛贺州: 名 = "西牛贺州"; break;
            case 主页地图Type.北俱芦洲: 名 = "北俱芦洲"; break;
            case 主页地图Type.天庭: 名 = "天庭"; break;
            case 主页地图Type.天外天: 名 = "天外天"; break;
            default: return null;
        }
        return 地图.transform.Find(名) as RectTransform;
    }

    // 返回 false 表示没播成（缺贴图、正在播、界面状态不符），调用方退回瞬切
    private bool 播放云雾(bool 去地图)
    {
        var 转场 = 取云雾转场();
        if (转场 == null || 转场.Busy) return false;
        var 页 = 取当前地图页();
        if (页 == null) return false;
        转场.east.art = 页;
        转场.south.art = 页;
        return 转场.Play(去地图, false, false);
    }

    public void Show主页()
    {
        Scene scene = SceneManager.GetSceneByName("FightScene");
        if (scene.IsValid() && scene.isLoaded)
        {
            返回战斗按钮.gameObject.SetActive(true);
        }
        else
        {
            返回战斗按钮.gameObject.SetActive(false);
        }
        var 通天塔list = PlayerData.S.获取通天塔所有道具();
        通天塔收获弹窗.gameObject.SetActive(通天塔list.Count>0);
        var 不周山list = PlayerData.S.获取不周山所有道具();
        不周山收获弹窗.gameObject.SetActive(不周山list.Count>0);
        var 血海list = PlayerData.S.获取血海所有道具();
        血海收获弹窗.gameObject.SetActive(血海list.Count>0);
        var 世界树list = PlayerData.S.获取世界树所有道具();
        世界树收获弹窗.gameObject.SetActive(世界树list.Count>0);
        道龄剩余时间.text = ((int)(属性config.每年秒数 - PlayerData.S.道龄S)).ToString();
        道龄所需时间.text =  属性config.每年秒数.ToString("F1");
        道龄.text = PlayerData.S.道龄年 + "年";
        Name.text = PlayerData.S.Name;
        JingJie.text=JingJieConfig.JingJieNameDic[PlayerData.S.当前轮回境界];
        JingJieSlider.maxValue=JingJieConfig.升级需要年数Dic[PlayerData.S.当前轮回境界]*JingJieConfig.每年基础修为;
        JingJieSlider.value = PlayerData.S.Exp;
        CurrentExp.text=(PlayerData.S.Exp).ToString("F0")+"/"+(JingJieConfig.升级需要年数Dic[PlayerData.S.当前轮回境界]*JingJieConfig.每年基础修为).ToString();
        LingQi.text=PlayerData.S.格式化数字(PlayerData.S.PropListDic[PropType.灵魂]);
        灵石.text=PlayerData.S.格式化数字(PlayerData.S.PropListDic[PropType.灵石]);
        GongDe.text=PlayerData.S.格式化数字(PlayerData.S.PropListDic[PropType.功德]);
        矿石.text=PlayerData.S.格式化数字(PlayerData.S.PropListDic[PropType.矿石]);
        玄铁.text=PlayerData.S.格式化数字(PlayerData.S.PropListDic[PropType.玄铁]);
        玉髓.text=PlayerData.S.格式化数字(PlayerData.S.PropListDic[PropType.玉髓]);
        轮回次数.text=PlayerData.S.格式化数字(PlayerData.S.轮回次数);

        if (PlayerData.S.历史最高境界 >= JingJieType.玄仙 && !PlayerData.S.是否加入愿望单)
        {
            愿望单提示Text.text = "玄仙以上加入愿望单掉宝率+20%";
            愿望单提示.gameObject.SetActive(true);
        }
        else  if (PlayerData.S.历史最高境界 >= JingJieType.大乘 && !PlayerData.S.是否加入愿望单)
        {
            愿望单提示Text.text = "都大乘了,麻烦加下愿望单呗,感谢！";
            愿望单提示.gameObject.SetActive(true);
        }
        else
        {
            愿望单提示.gameObject.SetActive(false);
        }
    }

    // 切回后台挂机的战斗场景；战斗场景未加载（不在战斗中）返回 false
    private bool 返回战斗()
    {
        Scene fightScene = SceneManager.GetSceneByName("FightScene");
        if (!fightScene.IsValid() || !fightScene.isLoaded) return false;
        ObserverModuleManager.S.SendEvent("播放BGM",false);
        SceneManager.SetActiveScene(fightScene);
        ObserverModuleManager.S.SendEvent("显示FightWindow");
        gameObject.SetActive(false);
        return true;
    }

    // 鼠标移动、滚轮、键盘/鼠标按键都算一次操作
    private bool 检测到操作()
    {
        if (Input.anyKeyDown) return true;
        if (Mathf.Abs(Input.mouseScrollDelta.y) > 0.01f) return true;
        if (Input.mousePosition != 上次鼠标位置)
        {
            上次鼠标位置 = Input.mousePosition;
            return true;
        }
        return false;
    }
    public void Init()
    {
        if (PlayerData.S.是否第一次游戏)
        {
            新手攻略.gameObject.SetActive(true);
            PlayerData.S.是否第一次游戏 = false;
        }
        
        Show道场和地图();
        Show主页();
        InitWindow();
    }

    public void InitWindow()
    {
        // 幂等守卫：WindowController 常驻持有这 8 个窗口，OnEnable 每次返回道场都会触发。
        // 无守卫时每次往返都克隆一整套窗口，旧实例成为孤儿永不销毁——挂机内存膨胀的主因
        if (WindowController.S.领主府Window != null) return;
        WindowController.S.招募Window=Instantiate(Resources.Load<GameObject>("Prefabs/Window/招募界面"));
        WindowController.S.招募Window.gameObject.SetActive(false);
        WindowController.S.英雄Window=Instantiate(Resources.Load<GameObject>("Prefabs/Window/HeroWindow"));
        WindowController.S.英雄Window.gameObject.SetActive(false);
        WindowController.S.储物袋Window=Instantiate(Resources.Load<GameObject>("Prefabs/Window/储物袋界面"));
        WindowController.S.储物袋Window.gameObject.SetActive(false);
        WindowController.S.道宝Window=Instantiate(Resources.Load<GameObject>("Prefabs/Window/道宝界面"));
        WindowController.S.道宝Window.gameObject.SetActive(false);
        WindowController.S.城墙Window=Instantiate(Resources.Load<GameObject>("Prefabs/Window/城墙界面"));
        WindowController.S.城墙Window.gameObject.SetActive(false);
        WindowController.S.炼器Window=Instantiate(Resources.Load<GameObject>("Prefabs/Window/炼器/炼器界面"));
        WindowController.S.炼器Window.gameObject.SetActive(false);
        WindowController.S.炼丹Window=Instantiate(Resources.Load<GameObject>("Prefabs/Window/炼丹界面/炼丹界面"));
        WindowController.S.炼丹Window.gameObject.SetActive(false);
        WindowController.S.领主府Window=Instantiate(Resources.Load<GameObject>("Prefabs/Window/领主府/领主府界面"));
        WindowController.S.领主府Window.gameObject.SetActive(false);
        WindowController.S.灵兽坊Window=Instantiate(Resources.Load<GameObject>("Prefabs/Window/灵兽坊/灵兽坊界面"));
        WindowController.S.灵兽坊Window.gameObject.SetActive(false);
        WindowController.S.灵植园Window=Instantiate(Resources.Load<GameObject>("Prefabs/Window/灵植园/灵植园界面"));
        WindowController.S.灵植园Window.gameObject.SetActive(false);
        WindowController.S.仙女阁Window=Instantiate(Resources.Load<GameObject>("Prefabs/Window/仙女殿/仙女殿界面"));
        WindowController.S.仙女阁Window.gameObject.SetActive(false);
        WindowController.S.赌坊Window=Instantiate(Resources.Load<GameObject>("Prefabs/Window/赌坊/赌坊界面"));
        WindowController.S.赌坊Window.gameObject.SetActive(false);
        WindowController.S.悟道崖Window=Instantiate(Resources.Load<GameObject>("Prefabs/Window/悟道崖/悟道崖界面"));
        WindowController.S.悟道崖Window.gameObject.SetActive(false);
        WindowController.S.任务Window=Instantiate(Resources.Load<GameObject>("Prefabs/Window/任务/任务界面"));
        WindowController.S.任务Window.gameObject.SetActive(false);
        WindowController.S.灵矿场Window=Instantiate(Resources.Load<GameObject>("Prefabs/Window/灵矿场/灵矿场界面"));
        WindowController.S.灵矿场Window.gameObject.SetActive(false);
    }

    public void SetBuff()
    {
        foreach (Transform item in BuffContent.transform)
        {
            Destroy(item.gameObject);
        }

        for (int i = 8; i >= 1; i--)
        {
            for (int j = PlayerData.Get丹药最高阶段((QualityType)i); j >= 1; j--)
            {
                if (PlayerData.S.Get辅助丹药Buff(丹药Type.修炼速度, (QualityType)i, j) > 0)
                {
                    var item = Instantiate(Resources.Load("Prefabs/Window/炼丹界面/BuffItem"), BuffContent.transform)
                        .GetComponent<BuffItem>();
                    item.丹药type = 丹药Type.修炼速度;
                    item.QualityType = (QualityType)i;
                    item.阶段 = j;
                    item.SetItem();
                }
            }
        }

        for (int i = 8; i >= 1; i--)
        {
            for (int j = PlayerData.Get丹药最高阶段((QualityType)i); j >= 1; j--)
            {
                if (PlayerData.S.Get辅助丹药Buff(丹药Type.掉宝率, (QualityType)i, j) > 0)
                {
                    var item = Instantiate(Resources.Load("Prefabs/Window/炼丹界面/BuffItem"), BuffContent.transform)
                        .GetComponent<BuffItem>();
                    item.丹药type = 丹药Type.掉宝率;
                    item.QualityType = (QualityType)i;
                    item.阶段 = j;
                    item.SetItem();
                }
            }
        }
    }

    // 统一入口：激活窗口 + 延迟一帧强制刷新 UGUI 全局画布排序（解决 additive 双场景后层级缓存不重建）
    private void 激活窗口(GameObject win)
    {
        // 先激活再刷新：Canvas 未激活时不在全局排序列表里，同帧改回还会被 UGUI 跳过重排
        win.SetActive(true);
        WindowController.强制刷新画布排序(win);
    }
    private void 激活窗口(Component win)
    {
        win.gameObject.SetActive(true);
        WindowController.强制刷新画布排序(win.gameObject);
    }

    public void 显示主线关卡弹窗(object[] obj)
    {
        主线关卡Type 主线关卡Type = (主线关卡Type)obj[0];
        if (主线关卡Type == 主线关卡Type.八景宫)
        {
            激活窗口(八景宫窗口);
        }else if (主线关卡Type == 主线关卡Type.玉虚宫)
        {
            激活窗口(玉虚宫窗口);
        }
        else if (主线关卡Type == 主线关卡Type.碧游宫)
        {
            激活窗口(碧游宫窗口);
        }
        else if (主线关卡Type == 主线关卡Type.娲皇宫)
        {
            激活窗口(娲皇宫窗口);
        }
        else if (主线关卡Type == 主线关卡Type.须弥宫)
        {
            激活窗口(须弥宫窗口);
        }
        else
        {
            主线关卡窗口.主线关卡Type = 主线关卡Type;
            激活窗口(主线关卡窗口);
        }
    }
    

   
  
    
    public void 显示凌霄宝殿弹窗(object[] obj)
    {
        激活窗口(凌霄宝殿窗口);
    }

    public void 显示混沌虚空弹窗(object[] obj)
    {
        激活窗口(混沌虚空窗口);
    }

    public void 跳转炼器室(object[] obj)
    {
        显示道场 = true;
        Show道场和地图();
        WindowController.S.打开窗口(WindowController.S.炼器Window);
        int value = (int)obj[0];
        ObserverModuleManager.S.SendEvent("显示炼器界面",value);
    }
    public void 跳转英雄界面(object[] obj)
    {
        显示道场 = true;
        Show道场和地图();
        WindowController.S.打开窗口(WindowController.S.英雄Window);
        int value = (int)obj[0];
        ObserverModuleManager.S.SendEvent("显示英雄界面",value);
    }
    public void 领主强化(object[] obj)
    {
        显示道场 = true;
        Show道场和地图();
        WindowController.S.打开窗口(WindowController.S.储物袋Window);
        ObserverModuleManager.S.SendEvent("打开强化弹窗");
    }

    public void 打开灵矿场(object[] obj)
    {
        显示道场 = true;
        Show道场和地图();
        WindowController.S.打开窗口(WindowController.S.灵矿场Window);
    }
    public void 打开炼丹室(object[] obj)
    {
        显示道场 = true;
        Show道场和地图();
        WindowController.S.打开窗口(WindowController.S.炼丹Window);
    }
    
    public void 打开灵兽坊(object[] obj)
    {
        显示道场 = true;
        Show道场和地图();
        WindowController.S.打开窗口(WindowController.S.灵兽坊Window);
    }
    public void 打开灵植园(object[] obj)
    {
        显示道场 = true;
        Show道场和地图();
        WindowController.S.打开窗口(WindowController.S.灵植园Window);
    }
    public void 打开坊市(object[] obj)
    {
        显示道场 = true;
        Show道场和地图();
        激活窗口(坊市窗口);
    }
    public void 跳转领主府(object[] obj)
    {
        显示道场 = true;
        Show道场和地图();
        WindowController.S.打开窗口(WindowController.S.领主府Window);
        int value = (int)obj[0];
        if (value == 1)
        {
            ObserverModuleManager.S.SendEvent("显示供奉界面");
        }
        else
        {
            ObserverModuleManager.S.SendEvent("显示建筑界面");
        }
    }
    
    private void OnDestroy()
    {               
        ObserverModuleManager.S.UnRegisterEvent("打开聚贤阁",打开聚贤阁);
        ObserverModuleManager.S.UnRegisterEvent("打开坊市",打开坊市);
        ObserverModuleManager.S.UnRegisterEvent("打开灵矿场",打开灵矿场);
        ObserverModuleManager.S.UnRegisterEvent("打开炼丹室",打开炼丹室);
        ObserverModuleManager.S.UnRegisterEvent("打开仙女殿",打开仙女殿);
        ObserverModuleManager.S.UnRegisterEvent("打开灵兽坊",打开灵兽坊);
        ObserverModuleManager.S.UnRegisterEvent("打开灵植园",打开灵植园);
        ObserverModuleManager.S.UnRegisterEvent("领主强化",领主强化);
        ObserverModuleManager.S.UnRegisterEvent("跳转英雄界面",跳转英雄界面);
        ObserverModuleManager.S.UnRegisterEvent("跳转炼器室",跳转炼器室);
        ObserverModuleManager.S.UnRegisterEvent("跳转领主府",跳转领主府);
        ObserverModuleManager.S.UnRegisterEvent("跳转储物袋",跳转储物袋);
        ObserverModuleManager.S.UnRegisterEvent("跳转地图",跳转地图);
        ObserverModuleManager.S.UnRegisterEvent("显示神通配置弹窗",显示神通配置弹窗);
        ObserverModuleManager.S.UnRegisterEvent("刷新主页Buff",刷新主页Buff);
        ObserverModuleManager.S.UnRegisterEvent("显示丹药选择弹窗",显示丹药选择弹窗);
        ObserverModuleManager.S.UnRegisterEvent("刷新主页面",刷新主页面);
        ObserverModuleManager.S.UnRegisterEvent("显示混沌虚空弹窗",显示混沌虚空弹窗 );
        ObserverModuleManager.S.UnRegisterEvent("显示三十三重天弹窗",显示三十三重天弹窗 );
        ObserverModuleManager.S.UnRegisterEvent("显示凌霄宝殿弹窗",显示凌霄宝殿弹窗 );
        ObserverModuleManager.S.UnRegisterEvent("显示主线关卡弹窗",显示主线关卡弹窗 );
        // 转场节点建在场景根上，主界面销毁时要一并回收，避免残留全屏遮罩
        if (云雾节点 != null) Destroy(云雾节点);
    }

    private void OnDisable()
    {
        // 被切走（如返回战斗）时正在播的云雾要收回，否则遮罩会留在战斗画面上
        if (云雾转场 != null) 云雾转场.Cancel();
    }
    
    public void 显示三十三重天弹窗(object[] obj)
    {
        激活窗口(三十三重天窗口);
    }


    public void 刷新主页面(object[] obj)
    {
        Show主页();
    }

    public void 显示丹药选择弹窗(object[] obj)
    {
        丹药选择弹窗.index = (int)obj[0];
        激活窗口(丹药选择弹窗);
    }

    public void 刷新主页Buff(object[] obj)
    {
        SetBuff();
    }

   

    public void 显示神通配置弹窗(object[] obj)
    {
        //打开弹窗时按引导标志同步mask状态，避免上次引导残留的activeSelf=true导致非引导时mask跟着显示
        激活窗口(神通配置弹窗);
    }

    public 主页地图Type 最大主页地图Type()
    {
        // 通关混沌虚空1000层后解锁天外天（通关一层后最大层数+1）
        if (PlayerData.S.混沌虚空最大层数 >= 100001)
        {
            return 主页地图Type.天外天;
        }
        if (PlayerData.S.最大主线关卡 >= 主线关卡Type.南天门)
        {
            return 主页地图Type.天庭;
        }
        if (PlayerData.S.最大主线关卡 >= 主线关卡Type.狮驼岭)
        {
            return 主页地图Type.北俱芦洲;
        }
        if (PlayerData.S.最大主线关卡 >= 主线关卡Type.平顶山)
        {
            return 主页地图Type.西牛贺州;
        }
        if (PlayerData.S.最大主线关卡 >= 主线关卡Type.傲来国)
        {
            return 主页地图Type.南蟾部洲;
        }
        return 主页地图Type.东胜神州;
    }
    private void 翻页(主页地图Type 主页地图Type)
    {
        if (主页地图Type < 主页地图Type.东胜神州 || 主页地图Type > 主页地图Type.天外天) return;
       
        if (主页地图Type > 最大主页地图Type())
        {
            if (主页地图Type == 主页地图Type.天外天)
            {
                if (PlayerData.S.混沌虚空最大层数 < 1001)
                {
                    ObserverModuleManager.S.SendEvent("SendUIToast", "三十三重天一千层后解锁");
                }
                else
                {
                    ObserverModuleManager.S.SendEvent("SendUIToast", "感谢您的试玩,正式版将会全部解锁！");
                }
            }
            else
            {
                ObserverModuleManager.S.SendEvent("SendUIToast","未解锁");
            }
            return;
        }
        翻页Tween?.Kill();
        PlayerData.S.主页地图Type = 主页地图Type;
        float 目标 = Math.Min(0,-1920*((int)主页地图Type-1));

        翻页Tween = DOTween.To(
            () => 当前Left,
            x =>
            {
                当前Left = x;

                var p = new RectOffset(
                    Mathf.RoundToInt(x),
                    地图布局.padding.right,
                    地图布局.padding.top,
                    地图布局.padding.bottom);
                地图布局.padding = p;

                // 关键：每一帧立即强制重排
                LayoutRebuilder.ForceRebuildLayoutImmediate(地图布局RectTransform);
            },
            目标,
            动画时长
        ).SetEase(Ease.OutCubic).SetUpdate(true);
    }

    public void 设置秘境点击像素()
    {
        返回道场按钮.image.alphaHitTestMinimumThreshold = 0.1f;
        内世界按钮.image.alphaHitTestMinimumThreshold = 0.1f;
        诸天战场按钮.image.alphaHitTestMinimumThreshold = 0.1f;
        洞天秘境按钮.image.alphaHitTestMinimumThreshold = 0.1f;
        通天塔.image.alphaHitTestMinimumThreshold = 0.1f;
        世界树.image.alphaHitTestMinimumThreshold = 0.1f;
        血海.image.alphaHitTestMinimumThreshold = 0.1f;
        洞天秘境按钮.image.alphaHitTestMinimumThreshold = 0.1f;
        紫霄宫传道Button.image.alphaHitTestMinimumThreshold = 0.1f;
        符文之地按钮.image.alphaHitTestMinimumThreshold = 0.1f;
        三十三重天按钮.image.alphaHitTestMinimumThreshold = 0.1f;
        远古遗迹按钮.image.alphaHitTestMinimumThreshold = 0.1f;
        
    }

    public void 跳转地图(object[] obj)
    {
        if (obj == null || obj.Length < 1) return;
        主页地图Type type = (主页地图Type)obj[0];
        Show地图(type);
    }

    public void Show地图(主页地图Type  type)
    {
        if (type < 主页地图Type.东胜神州 || type > 主页地图Type.天外天) return;
        // 关闭道场，切到地图界面
        显示道场 = false;
        Show道场和地图();
        // 终止正在进行的翻页动画，避免动画回调覆盖瞬时定位
        翻页Tween?.Kill();
        // 直接跳转到对应地图页
        PlayerData.S.主页地图Type = type;
        float 目标 = Math.Min(0, -1920 * ((int)type - 1));
        当前Left = 目标;
        地图布局.padding = new RectOffset(
            Mathf.RoundToInt(目标),
            地图布局.padding.right,
            地图布局.padding.top,
            地图布局.padding.bottom);
        LayoutRebuilder.ForceRebuildLayoutImmediate(地图布局RectTransform);
    }
    public void 打开聚贤阁(object[] obj)
    {
        显示道场 = true;
        Show道场和地图();
        WindowController.S.打开窗口(WindowController.S.招募Window);
    }
    public void 打开仙女殿(object[] obj)
    {
        显示道场 = true;
        Show道场和地图();
        WindowController.S.打开窗口(WindowController.S.仙女阁Window);
    }
    public void 跳转储物袋(object[] obj)
    {
        显示道场 = true;
        Show道场和地图();
        ObserverModuleManager.S.SendEvent("清除引导小手");
        WindowController.S.打开窗口(WindowController.S.储物袋Window);
    }
    private void Start()
    {
        if (PlayerData.S.是否首次进入游戏 )
        {
            ObserverModuleManager.S.SendEvent("剧情对话",1,新手对话Type.主界面);
            PlayerData.S.是否首次进入游戏 = false;
        }
        if (!PlayerData.S.当前任务列表.Contains(任务Type.花果山) && !PlayerData.S.任务完成字典[任务Type.花果山])
        {
            任务Config.添加任务(任务Type.花果山);
        }
        主页加入愿望单按钮.onClick.AddListener(() =>
        {
            PlayerData.S.是否加入愿望单 = true;
            Application.OpenURL("https://store.steampowered.com/app/5074040/");
        });
        意见反馈按钮.onClick.AddListener(() =>
        {
            GameObject obj = Instantiate(Resources.Load("Prefabs/Window/反馈窗口"), canvas.transform) as GameObject;
            obj.transform.SetAsLastSibling();
            更多菜单.gameObject.SetActive(false);
            WindowController.强制刷新画布排序(obj);
        });
        新手攻略按钮.onClick.AddListener(() =>
        {
            新手攻略.gameObject.SetActive(true);
        });
        导出存档按钮.onClick.AddListener(() =>
        {
            try
            {
                string 导出路径 = StoreController.S.导出存档();
                // IL2CPP 不支持 System.Diagnostics.Process，用 OpenURL 打开桌面文件夹
                string 导出目录 = System.IO.Path.GetDirectoryName(导出路径);
                Application.OpenURL("file:///" + 导出目录.Replace("\\", "/"));
                ObserverModuleManager.S.SendEvent("SendUIToast", "存档已导出到桌面");
            }
            catch (Exception)
            {
                ObserverModuleManager.S.SendEvent("SendUIToast", "导出存档失败");
            }
        });
        if (反馈Button != null)
        {
            反馈Button.onClick.AddListener(() =>
            {
                GameObject obj = Instantiate(Resources.Load("Prefabs/Window/反馈窗口"), canvas.transform) as GameObject;
                obj.transform.SetAsLastSibling();
                更多菜单.gameObject.SetActive(false);
                WindowController.强制刷新画布排序(obj);
            });
        }
        更多菜单关闭Button.onClick.AddListener(() =>
        {
            更多菜单.gameObject.SetActive(false);
        });
        时间加速Button.onClick.AddListener(() =>
        {
            时间加速窗口.gameObject.SetActive(true);
        });
        任务栏Button.onClick.AddListener(() =>
        {
            任务区域.gameObject.SetActive(true);
        });
        设置秘境点击像素();    
        ObserverModuleManager.S.RegisterEvent("打开聚贤阁",打开聚贤阁);
        ObserverModuleManager.S.RegisterEvent("打开仙女殿",打开仙女殿);
        ObserverModuleManager.S.RegisterEvent("打开坊市",打开坊市);
        ObserverModuleManager.S.RegisterEvent("打开炼丹室",打开炼丹室);
        ObserverModuleManager.S.RegisterEvent("打开灵矿场",打开灵矿场);
        ObserverModuleManager.S.RegisterEvent("打开灵兽坊",打开灵兽坊);
        ObserverModuleManager.S.RegisterEvent("打开灵植园",打开灵植园);
        ObserverModuleManager.S.RegisterEvent("领主强化",领主强化);
        ObserverModuleManager.S.RegisterEvent("跳转英雄界面",跳转英雄界面);
        ObserverModuleManager.S.RegisterEvent("跳转炼器室",跳转炼器室);
        ObserverModuleManager.S.RegisterEvent("跳转领主府",跳转领主府);
        ObserverModuleManager.S.RegisterEvent("跳转储物袋",跳转储物袋);
        ObserverModuleManager.S.RegisterEvent("跳转地图",跳转地图);
        ObserverModuleManager.S.RegisterEvent("显示神通配置弹窗",显示神通配置弹窗);
        ObserverModuleManager.S.RegisterEvent("刷新主页Buff",刷新主页Buff);
        ObserverModuleManager.S.RegisterEvent("显示丹药选择弹窗",显示丹药选择弹窗);
        ObserverModuleManager.S.RegisterEvent("刷新主页面",刷新主页面);
        ObserverModuleManager.S.RegisterEvent("显示混沌虚空弹窗",显示混沌虚空弹窗 );
        ObserverModuleManager.S.RegisterEvent("显示三十三重天弹窗",显示三十三重天弹窗 );
        ObserverModuleManager.S.RegisterEvent("显示凌霄宝殿弹窗",显示凌霄宝殿弹窗 );
        ObserverModuleManager.S.RegisterEvent("显示主线关卡弹窗",显示主线关卡弹窗 );
        ObserverModuleManager.S.SendEvent("播放BGM",true);
        ObserverModuleManager.S.SendEvent("刷新主页通天塔收获弹窗");
        ObserverModuleManager.S.SendEvent("刷新主页不周山收获弹窗");
        ObserverModuleManager.S.SendEvent("刷新主页血海收获弹窗");
        ObserverModuleManager.S.SendEvent("刷新主页世界树收获弹窗");
        SetBuff();
        道场Config.更新供奉总属性();
      
        新手攻略Button.onClick.AddListener(() =>
        {
            新手攻略.gameObject.SetActive(true);
            更多菜单.gameObject.SetActive(false);
        });
        地图布局.padding.left=Math.Min(0,(-1920*((int)PlayerData.S.主页地图Type-1)));
        当前Left=Math.Min(0,(-1920*((int)PlayerData.S.主页地图Type-1)));
        右翻页Button.onClick.AddListener(() => 翻页(PlayerData.S.主页地图Type+1));
        左翻页Button.onClick.AddListener(() => 翻页(PlayerData.S.主页地图Type-1));
        
        洪荒世界按钮.onClick.AddListener(() =>
        {
            if (播放云雾(true)) return;
            显示道场 = false;
            Show道场和地图();
        });
        返回道场按钮.onClick.AddListener(() =>
        {
            if (PlayerData.S.最大主线关卡 <= 主线关卡Type.花果山)
            {
                ObserverModuleManager.S.SendEvent("SendUIToast","通关花果山后解锁");
                return;
            }
            if (播放云雾(false)) return;
            显示道场 = true;
            Show道场和地图();
        });
        内世界按钮.onClick.AddListener(() =>
        {
            ObserverModuleManager.S.SendEvent("SendUIToast","证道后解锁");
        });
        诸天战场按钮.onClick.AddListener(() =>
        {
            ObserverModuleManager.S.SendEvent("SendUIToast","证道后解锁");
        });
        导出存档Button.onClick.AddListener(() =>
        {
            try
            {
                string 导出路径 = StoreController.S.导出存档();
                // IL2CPP 不支持 System.Diagnostics.Process，用 OpenURL 打开桌面文件夹
                string 导出目录 = System.IO.Path.GetDirectoryName(导出路径);
                Application.OpenURL("file:///" + 导出目录.Replace("\\", "/"));
                ObserverModuleManager.S.SendEvent("SendUIToast", "存档已导出到桌面");
                更多菜单.gameObject.SetActive(false);
            }
            catch (Exception)
            {
                ObserverModuleManager.S.SendEvent("SendUIToast", "导出存档失败");
            }
        });
        三十三重天Button.onClick.AddListener(() =>
        {
            if (PlayerData.S.最大主线关卡 <= LevelConfig.秘境解锁Dic[秘境type.三十三重天])
            {
                ObserverModuleManager.S.SendEvent("SendUIToast","通关昊天殿之后解锁");
                return;
            }
            HeroWindowController.S.当前显示关卡类型 = 当前显示关卡类型.三十三重天;
            混沌虚空窗口.gameObject.SetActive(true);
        });
        加入愿望单按钮.onClick.AddListener(() =>
        {
            PlayerData.S.是否加入愿望单 = true;
            Application.OpenURL("https://store.steampowered.com/app/5074040/");
            更多菜单.gameObject.SetActive(false);
        });
        返回战斗按钮.onClick.AddListener(() =>
        {
            返回战斗();
        });
        返回战斗按钮.gameObject.SetActive(false);
        灵物Debug.onClick.AddListener(() =>
        {
            for (int i = (int)JingJieType.练气; i <= (int)JingJieType.混元圣人; i++)
            {
                for (int j = (int)QualityType.黄品; j <= (int)QualityType.荒品; j++)
                {
                    PlayerData.S.Set灵物数量((JingJieType)i, (QualityType)j,PlayerData.S.Get灵物数量((JingJieType)i, (QualityType)j)+1);
                }
            }
        });
        坊市Button.onClick.AddListener(() =>
        {
            激活窗口(坊市窗口);
        });
        坊市按钮.onClick.AddListener(() =>
        {
            if (PlayerData.S.历史最高境界 < JingJieType.金丹)
            {
                ObserverModuleManager.S.SendEvent("SendUIToast","未解锁");
                return;
            }
            激活窗口(坊市窗口);
        });
        远古遗迹按钮.onClick.AddListener(() =>
        {
            主线关卡Type 关卡限制 = LevelConfig.秘境解锁Dic[秘境type.远古遗迹];
            if (PlayerData.S.最大主线关卡 <= 关卡限制)
            {
                ObserverModuleManager.S.SendEvent("播放音效",音效Type.错误);
                ObserverModuleManager.S.SendEvent("SendUIToast",$"通关{LevelConfig.Get多语言主线关卡名(关卡限制)}解锁");
                return;
            }
            激活窗口(远古遗迹窗口);
        });
        洞天秘境按钮.onClick.AddListener(() =>
        {
            主线关卡Type 关卡限制 = LevelConfig.秘境解锁Dic[秘境type.洞天福地];
            if (PlayerData.S.最大主线关卡 <= 关卡限制)
            {
                ObserverModuleManager.S.SendEvent("播放音效",音效Type.错误);
                ObserverModuleManager.S.SendEvent("SendUIToast",$"通关{LevelConfig.Get多语言主线关卡名(关卡限制)}解锁");
                return;
            }
            激活窗口(洞天秘境窗口);
        });
        
        符文之地按钮.onClick.AddListener(() =>
        {
            主线关卡Type 关卡限制 = LevelConfig.秘境解锁Dic[秘境type.符文之地];
            if (PlayerData.S.最大主线关卡 <= 关卡限制)
            {
                ObserverModuleManager.S.SendEvent("播放音效",音效Type.错误);
                ObserverModuleManager.S.SendEvent("SendUIToast",$"通关{LevelConfig.Get多语言主线关卡名(关卡限制)}解锁");
                return;
            }
            HeroWindowController.S.当前显示关卡类型 = 当前显示关卡类型.符文之地;
            激活窗口(符文之地窗口);
        });
        设置按钮.onClick.AddListener(() =>
        {
            激活窗口(更多菜单);
        });
        游戏设置按钮.onClick.AddListener(() =>
        {
            GameObject obj=Instantiate(Resources.Load("Prefabs/Window/设置界面"),canvas.transform)as GameObject;
            obj.transform.SetAsLastSibling();
            更多菜单.gameObject.SetActive(false);
            WindowController.强制刷新画布排序(obj);
        });
        紫霄宫传道Button.onClick.AddListener(() =>
        {
            主线关卡Type 关卡限制 = LevelConfig.秘境解锁Dic[秘境type.紫霄宫];
            if (PlayerData.S.最大主线关卡 <= 关卡限制)
            {
                ObserverModuleManager.S.SendEvent("播放音效",音效Type.错误);
                ObserverModuleManager.S.SendEvent("SendUIToast",$"通关{LevelConfig.Get多语言主线关卡名(关卡限制)}解锁");
                return;
            }
            激活窗口(紫霄宫传道窗口);
        });
        通天塔.onClick.AddListener(() =>
        {
            主线关卡Type 关卡限制 = LevelConfig.秘境解锁Dic[秘境type.通天塔];
            if (PlayerData.S.最大主线关卡 <= 关卡限制)
            {
                ObserverModuleManager.S.SendEvent("播放音效",音效Type.错误);
                ObserverModuleManager.S.SendEvent("SendUIToast",$"通关{LevelConfig.Get多语言主线关卡名(关卡限制)}解锁");
                return;
            }
            HeroWindowController.S.当前显示关卡类型 = 当前显示关卡类型.通天塔;
            激活窗口(通天塔窗口);
        });
        世界树.onClick.AddListener(() =>
        {
            主线关卡Type 关卡限制 = LevelConfig.秘境解锁Dic[秘境type.世界树];
            if (PlayerData.S.最大主线关卡 <= 关卡限制)
            {
                ObserverModuleManager.S.SendEvent("播放音效",音效Type.错误);
                ObserverModuleManager.S.SendEvent("SendUIToast",$"通关{LevelConfig.Get多语言主线关卡名(关卡限制)}解锁");
                return;
            }
            HeroWindowController.S.当前显示关卡类型 = 当前显示关卡类型.血海;
            激活窗口(世界树窗口);
        });
        血海.onClick.AddListener(() =>
        {
            主线关卡Type 关卡限制 = LevelConfig.秘境解锁Dic[秘境type.九幽血海];
            if (PlayerData.S.最大主线关卡 <= 关卡限制)
            {
                ObserverModuleManager.S.SendEvent("播放音效",音效Type.错误);
                ObserverModuleManager.S.SendEvent("SendUIToast",$"通关{LevelConfig.Get多语言主线关卡名(关卡限制)}解锁");
                return;
            }
            HeroWindowController.S.当前显示关卡类型 = 当前显示关卡类型.世界树;
            激活窗口(血海窗口);
        });
        
        不周山.onClick.AddListener(() =>
        {
            if (PlayerData.S.历史最高境界 < 不周山Config.不周山关卡Dic[1].jingJieType)
            {
                ObserverModuleManager.S.SendEvent("播放音效",音效Type.错误);
                ObserverModuleManager.S.SendEvent("SendUIToast","化神境界解锁");
                return;
            }
            HeroWindowController.S.当前显示关卡类型 = 当前显示关卡类型.不周山;
            激活窗口(不周山窗口);
        });
        城墙Debug.onClick.AddListener(() =>
        {
            PlayerData.S.初始跟脚 *= 10;
            PlayerData.S.城墙等级++;
            PlayerData.S.城墙道具等级Dic[城墙道具Type.不动明王阵]++;
            PlayerData.S.城墙道具等级Dic[城墙道具Type.周天星斗大阵]++;
            PlayerData.S.城墙道具等级Dic[城墙道具Type.不朽魂晶]++;
            PlayerData.S.城墙道具等级Dic[城墙道具Type.厚土珠]++;
            PlayerData.S.城墙道具等级Dic[城墙道具Type.不周山柱]++;
            PlayerData.S.城墙道具等级Dic[城墙道具Type.永恒之火]++;
            PlayerData.S.城墙道具等级Dic[城墙道具Type.大道本源]++;
            PlayerData.S.城墙道具等级Dic[城墙道具Type.不灭玄石]++;
            PlayerData.S.城墙道具等级Dic[城墙道具Type.九曲黄河阵]++;
            PlayerData.S.城墙道具等级Dic[城墙道具Type.混沌磐石]++;
            PlayerData.S.城墙道具等级Dic[城墙道具Type.鸿蒙灵根]++;
            PlayerData.S.城墙道具等级Dic[城墙道具Type.轮回印记]++;
            PlayerData.S.城墙道具等级Dic[城墙道具Type.不朽魂晶]++;


        });
        道宝Button.onClick.AddListener(() =>
        {
            WindowController.S.打开窗口(WindowController.S.道宝Window);
        });
        城墙Button.onClick.AddListener(() =>
        {
            WindowController.S.打开窗口(WindowController.S.城墙Window);
        });
        炼器Button.onClick.AddListener(() =>
        {
            WindowController.S.打开窗口(WindowController.S.炼器Window);
        });
        任务Button.onClick.AddListener(() =>
        {
            HeroWindowController.S.当前显示任务Type = 任务Type.None;
            WindowController.S.打开窗口(WindowController.S.任务Window);
        });
        炼丹Button.onClick.AddListener(() =>
        {
            WindowController.S.打开窗口(WindowController.S.炼丹Window);
        });
        道侣按钮.onClick.AddListener(() =>
        {
            if (PlayerData.S.历史最高境界 < 道场Config.建筑解锁字典[建筑Type.仙女阁])
            {
                ObserverModuleManager.S.SendEvent("SendUIToast","未解锁");
                return;
            }
            WindowController.S.打开窗口(WindowController.S.仙女阁Window);
        });
        炼丹按钮.onClick.AddListener(() =>
        {
            if (PlayerData.S.历史最高境界 < 道场Config.建筑解锁字典[建筑Type.炼丹室])
            {
                ObserverModuleManager.S.SendEvent("SendUIToast","未解锁");
                return;
            }
            WindowController.S.打开窗口(WindowController.S.炼丹Window);
        });
        主线关卡Debug.onClick.AddListener(() =>
        {
            PlayerData.S.灵兽蛋数量 += 100;
            PlayerData.S.青石 += 1000000;
            PlayerData.S.最大主线关卡++;
            PlayerData.S.混沌虚空最大层数+=1000;
            PlayerData.S.PropListDic[PropType.玉髓] += 100;
            PlayerData.S.PropListDic[PropType.玉髓] *= 10;
            
            PlayerData.S.PropListDic[PropType.灵魂] += 100;
            PlayerData.S.PropListDic[PropType.灵魂] *= 10;
            
            PlayerData.S.PropListDic[PropType.玄铁] += 100;
            PlayerData.S.PropListDic[PropType.玄铁] *= 10;
            
            PlayerData.S.PropListDic[PropType.矿石] += 100;
            PlayerData.S.PropListDic[PropType.矿石] *= 10;
            
            
            PlayerData.S.PropListDic[PropType.石1] += 100;
            PlayerData.S.PropListDic[PropType.石2] += 100;
            PlayerData.S.PropListDic[PropType.石3] += 100;
            PlayerData.S.PropListDic[PropType.石4] += 100;
            PlayerData.S.PropListDic[PropType.石5] += 100;
            PlayerData.S.PropListDic[PropType.石6] += 100;
            PlayerData.S.PropListDic[PropType.石7] += 100;
            PlayerData.S.PropListDic[PropType.石8] += 100;
            PlayerData.S.PropListDic[PropType.石9] += 100;
            PlayerData.S.PropListDic[PropType.石10] += 100;
            PlayerData.S.PropListDic[PropType.石11] += 100;
            PlayerData.S.PropListDic[PropType.石12] += 100;
            PlayerData.S.PropListDic[PropType.石13] += 100;
            PlayerData.S.PropListDic[PropType.石14] += 100;
            PlayerData.S.PropListDic[PropType.石15] += 100;
            PlayerData.S.PropListDic[PropType.石16] += 100;
            
            PlayerData.S.PropListDic[PropType.羽1] += 100;
            PlayerData.S.PropListDic[PropType.羽2] += 100;
            PlayerData.S.PropListDic[PropType.羽3] += 100;
            PlayerData.S.PropListDic[PropType.羽4] += 100;
            PlayerData.S.PropListDic[PropType.羽5] += 100;
            PlayerData.S.PropListDic[PropType.羽6] += 100;
            PlayerData.S.PropListDic[PropType.羽7] += 100;
            PlayerData.S.PropListDic[PropType.羽8] += 100;
            PlayerData.S.PropListDic[PropType.羽9] += 100;
            PlayerData.S.PropListDic[PropType.羽10] += 100;
            PlayerData.S.PropListDic[PropType.羽11] += 100;
            PlayerData.S.PropListDic[PropType.羽12] += 100;
            PlayerData.S.PropListDic[PropType.羽13] += 100;
            PlayerData.S.PropListDic[PropType.羽14] += 100;
            PlayerData.S.PropListDic[PropType.羽15] += 100;
            PlayerData.S.PropListDic[PropType.羽16] += 100;
            
            PlayerData.S.PropListDic[PropType.铁1] += 100;
            PlayerData.S.PropListDic[PropType.铁2] += 100;
            PlayerData.S.PropListDic[PropType.铁3] += 100;
            PlayerData.S.PropListDic[PropType.铁4] += 100;
            PlayerData.S.PropListDic[PropType.铁5] += 100;
            PlayerData.S.PropListDic[PropType.铁6] += 100;
            PlayerData.S.PropListDic[PropType.铁7] += 100;
            PlayerData.S.PropListDic[PropType.铁8] += 100;
            PlayerData.S.PropListDic[PropType.铁9] += 100;
            PlayerData.S.PropListDic[PropType.铁10] += 100;
            PlayerData.S.PropListDic[PropType.铁11] += 100;
            PlayerData.S.PropListDic[PropType.铁12] += 100;
            PlayerData.S.PropListDic[PropType.铁13] += 100;
            PlayerData.S.PropListDic[PropType.铁14] += 100;
            PlayerData.S.PropListDic[PropType.铁15] += 100;
            PlayerData.S.PropListDic[PropType.铁16] += 100;
            
            PlayerData.S.PropListDic[PropType.砂1] += 100;
            PlayerData.S.PropListDic[PropType.砂2] += 100;
            PlayerData.S.PropListDic[PropType.砂3] += 100;
            PlayerData.S.PropListDic[PropType.砂4] += 100;
            PlayerData.S.PropListDic[PropType.砂5] += 100;
            PlayerData.S.PropListDic[PropType.砂6] += 100;
            PlayerData.S.PropListDic[PropType.砂7] += 100;
            PlayerData.S.PropListDic[PropType.砂8] += 100;
            PlayerData.S.PropListDic[PropType.砂9] += 100;
            PlayerData.S.PropListDic[PropType.砂10] += 100;
            PlayerData.S.PropListDic[PropType.砂11] += 100;
            PlayerData.S.PropListDic[PropType.砂12] += 100;
            PlayerData.S.PropListDic[PropType.砂13] += 100;
            PlayerData.S.PropListDic[PropType.砂14] += 100;
            PlayerData.S.PropListDic[PropType.砂15] += 100;
            PlayerData.S.PropListDic[PropType.砂16] += 100;
        });
        经验值Debug.onClick.AddListener(() =>
        {
            PlayerData.S.PropListDic[PropType.功德] += 99999999999;
            PlayerData.S.历史最高境界++;
            if (PlayerData.S.历史最高境界 > JingJieType.混元圣人)
            {
                PlayerData.S.历史最高境界 = JingJieType.混元圣人;
            }
            PlayerData.S.当前轮回境界++;
        });
        储物袋按钮.onClick.AddListener(() =>
        {
            ObserverModuleManager.S.SendEvent("清除引导小手");
            WindowController.S.打开窗口(WindowController.S.储物袋Window);
        });
        英雄按钮.onClick.AddListener(() =>
        {
            WindowController.S.打开窗口(WindowController.S.英雄Window);
        });
        招募按钮.onClick.AddListener(() =>
        {
            if (PlayerData.S.历史最高境界 < 道场Config.建筑解锁字典[建筑Type.聚贤阁])
            {
                ObserverModuleManager.S.SendEvent("SendUIToast","未解锁");
                return;
            }
            WindowController.S.打开窗口(WindowController.S.招募Window);
        });
        招募卷Debug.onClick.AddListener(() =>
        {
            PlayerData.S.宝箱Dic[宝箱品质.普通] += 100;
            PlayerData.S.宝箱Dic[宝箱品质.卓越] += 100;
            PlayerData.S.宝箱Dic[宝箱品质.至尊] += 100;

            PlayerData.S.炼丹等级 += 1;
            for (int i = 0; i < 100; i++)
            {
                符文 符文 = 符文之地Config.Get品质符文(QualityType.宇品);
                PlayerData.S.Get符文List(符文.quality).Add(符文);
            }
            PlayerData.S.剩余传道次数 += 100;

            PlayerData.S.PropListDic[PropType.高级招募卷] += 100;
            PlayerData.S.PropListDic[PropType.招募卷] += 100;
            PlayerData.S.PropListDic[PropType.灵魂] += 10000000;
            PlayerData.S.PropListDic[PropType.头盔锻造石] += 100;
            PlayerData.S.PropListDic[PropType.护手锻造石] += 100;
            PlayerData.S.PropListDic[PropType.项链锻造石] += 100;
            PlayerData.S.PropListDic[PropType.戒指锻造石] += 100;
            PlayerData.S.PropListDic[PropType.衣服锻造石] += 100;
            PlayerData.S.PropListDic[PropType.鞋子锻造石] += 100;
            PlayerData.S.PropListDic[PropType.洗练石] += 100;
            PlayerData.S.PropListDic[PropType.法师经验值] += 10000;
            PlayerData.S.PropListDic[PropType.战士经验值] += 10000;
            PlayerData.S.PropListDic[PropType.辅助经验值] += 10000;
            PlayerData.S.PropListDic[PropType.控制经验值] += 10000;
            PlayerData.S.PropListDic[PropType.射手经验值] += 10000;
            PlayerData.S.PropListDic[PropType.功德]+=100000000;

            // 所有灵药每个品质 +100（用于炼丹测试）
            foreach (灵药Type lt in Enum.GetValues(typeof(灵药Type)))
            {
                if (lt == 灵药Type.None) continue;
                foreach (QualityType qt in Enum.GetValues(typeof(QualityType)))
                {
                    if (qt == QualityType.None) continue;
                    PlayerData.S.Set灵药数量(lt, qt, PlayerData.S.Get灵药数量(lt, qt) + 100);
                }
            }

            PlayerData.S.PropListDic[PropType.铁2]++;
            PlayerData.S.PropListDic[PropType.石2]++;
            PlayerData.S.PropListDic[PropType.羽2]++;
            PlayerData.S.PropListDic[PropType.砂2]++;
            for (int i = 0; i < 100; i++)
            {
                PlayerData.S.PropListDic[PropType.铁4]++;
                PlayerData.S.PropListDic[PropType.石4]++;
                PlayerData.S.PropListDic[PropType.羽4]++;
                PlayerData.S.PropListDic[PropType.砂4]++;
                
                PlayerData.S.PropListDic[PropType.铁1]++;
                PlayerData.S.PropListDic[PropType.石1]++;
                PlayerData.S.PropListDic[PropType.羽1]++;
                PlayerData.S.PropListDic[PropType.砂1]++;
                
                仙石 仙石 = 仙石Config.单次仙石掉落(LevelConfig.Get主线关卡掉落(主线关卡Type.混沌虚空,1000));
                PlayerData.S.仙石列表.Add(仙石);
            }
        });
    }

    private void Update()
    {
        // 长时间挂在 UI、后台仍在战斗时，手动点返回战斗容易因积压卡死；
        // 超过设定时长无操作就自动切回战斗场景（仅战斗场景还在时生效）
        if (检测到操作())
        {
            最后操作时间 = Time.unscaledTime;
        }
        else if (Time.unscaledTime - 最后操作时间 >= 无操作自动返回战斗时间)
        {
            返回战斗();
        }
        if (Input.GetKeyDown(KeyCode.W))
        {
            WindowController.S.打开窗口(WindowController.S.储物袋Window);
        }
        if (Input.GetKeyDown(KeyCode.Y))
        {
            WindowController.S.打开窗口(WindowController.S.炼器Window);
        }
        if (Input.GetKeyDown(KeyCode.U))
        {
            WindowController.S.打开窗口(WindowController.S.炼丹Window);
        }
        if (Input.GetKeyDown(KeyCode.I))
        {
            激活窗口(坊市窗口);
        }
        if (Input.GetKeyDown(KeyCode.T))
        {
            WindowController.S.打开窗口(WindowController.S.道宝Window);
        }
        if (Input.GetKeyDown(KeyCode.Q))
        {
            WindowController.S.打开窗口(WindowController.S.英雄Window);
        }
        if (Input.GetKeyDown(KeyCode.E))
        {
            WindowController.S.打开窗口(WindowController.S.招募Window);
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            WindowController.S.打开窗口(WindowController.S.城墙Window);
        }
    }

    private void OnEnable()
    {
        Init();
        意见反馈按钮.image.alphaHitTestMinimumThreshold = 0.1f;
        新手攻略按钮.image.alphaHitTestMinimumThreshold = 0.1f;
        导出存档按钮.image.alphaHitTestMinimumThreshold = 0.1f;

        // 每次从战斗返回 UI 都重新计时，避免把进入战斗前的时间算进无操作时长
        最后操作时间 = Time.unscaledTime;
        上次鼠标位置 = Input.mousePosition;
    }
}
