using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class 失败弹窗 : MonoBehaviour
{
    public Button AgainButtn;
    public Button ExitButtn;
    private float 重复挑战Time = 0;
    public TextMeshProUGUI 战斗Text;
    public TextMeshProUGUI 关卡名Text;
    public TextMeshProUGUI 层数Text;
    public GameObject 层数组;
    private void 刷新结算标题()
    {
        if (关卡名Text == null) return;
        string 关卡名 = "";
        switch (LevelConfig.当前关卡类型)
        {
            case 关卡类型.主线关卡:
                关卡名 = LevelConfig.Get多语言主线关卡名(LevelConfig.当前主线关卡Type);
                break;
            case 关卡类型.洞天秘境:
                关卡名 = "洞天福地";
                break;
            case 关卡类型.远古遗迹:
                关卡名 = "远古遗迹";
                break;
            case 关卡类型.符文之地:
                关卡名 = "符文之地";
                break;
        }
        关卡名Text.text = 关卡名;
        bool 显示层数 = LevelConfig.当前关卡类型 == 关卡类型.主线关卡 &&
                        LevelConfig.当前主线关卡Type == 主线关卡Type.混沌虚空;
        if (层数组 != null) 层数组.SetActive(显示层数);
        var rt = 关卡名Text.rectTransform;
        rt.sizeDelta = new Vector2(显示层数 ? 148f : 300f, rt.sizeDelta.y);
        rt.anchoredPosition = new Vector2(显示层数 ? 1186f : 1280f, rt.anchoredPosition.y);
        if (层数Text != null) 层数Text.text = 显示层数 ? LevelConfig.战斗混沌虚空层数.ToString() : "";
    }

    public void 清空怪物()
    {
        // 失败重开是原地重置（"关卡重置"），不重走 LoadScene 预热——场上活怪必须回池。
        // 以前只 SetActive(false) 不入队：每次失败把池漏掉当时场上的全部活怪（失败时场上怪最多），
        // 连败几场后池=0，不出怪也没怪打墙，战斗死锁在"不赢不败"的中间态。
        // 回池逻辑与"退出战斗"共用一份，避免两处写法不一致
        QueueController.S.回收活怪();
    }

    private void OnEnable()
    {
        transform.SetAsLastSibling();
        已触发重开 = false;
        刷新战斗丹药();
        刷新结算标题();
        重复挑战Time = 0;
        ObserverModuleManager.S.SendEvent("停止元始音效");
        // 与胜利弹窗一致：未开重复挑战时按钮显示"再战一次"，开启时由 Update 显示倒计时
        if (PlayerData.S.重复挑战 == false)
        {
            战斗Text.text = "0";
        }
    }
    
     public void 刷新战斗丹药()
   {
       PlayerData.S.Set丹药数量(PlayerData.S.战斗选择丹药Dic[1].丹药Type, PlayerData.S.战斗选择丹药Dic[1].QualityType,Math.Max(0,
           PlayerData.S.Get丹药数量(PlayerData.S.战斗选择丹药Dic[1].丹药Type, PlayerData.S.战斗选择丹药Dic[1].QualityType, PlayerData.S.战斗选择丹药Dic[1].阶段)-1), PlayerData.S.战斗选择丹药Dic[1].阶段);
       PlayerData.S.Set丹药数量(PlayerData.S.战斗选择丹药Dic[2].丹药Type, PlayerData.S.战斗选择丹药Dic[2].QualityType,Math.Max(0,
           PlayerData.S.Get丹药数量(PlayerData.S.战斗选择丹药Dic[2].丹药Type, PlayerData.S.战斗选择丹药Dic[2].QualityType, PlayerData.S.战斗选择丹药Dic[2].阶段)-1), PlayerData.S.战斗选择丹药Dic[2].阶段);
       PlayerData.S.Set丹药数量(PlayerData.S.战斗选择丹药Dic[3].丹药Type, PlayerData.S.战斗选择丹药Dic[3].QualityType,Math.Max(0,
           PlayerData.S.Get丹药数量(PlayerData.S.战斗选择丹药Dic[3].丹药Type, PlayerData.S.战斗选择丹药Dic[3].QualityType, PlayerData.S.战斗选择丹药Dic[3].阶段)-1), PlayerData.S.战斗选择丹药Dic[3].阶段);
       if (PlayerData.S.Get丹药数量(PlayerData.S.战斗选择丹药Dic[1].丹药Type, PlayerData.S.战斗选择丹药Dic[1].QualityType, PlayerData.S.战斗选择丹药Dic[1].阶段) == 0)
       {
           PlayerData.S.战斗选择丹药Dic[1].丹药Type = 丹药Type.None;
       }
      
       if (PlayerData.S.Get丹药数量(PlayerData.S.战斗选择丹药Dic[2].丹药Type, PlayerData.S.战斗选择丹药Dic[2].QualityType, PlayerData.S.战斗选择丹药Dic[2].阶段) == 0)
       {
           PlayerData.S.战斗选择丹药Dic[2].丹药Type = 丹药Type.None;
       }
      
       if (PlayerData.S.Get丹药数量(PlayerData.S.战斗选择丹药Dic[3].丹药Type, PlayerData.S.战斗选择丹药Dic[3].QualityType, PlayerData.S.战斗选择丹药Dic[3].阶段) == 0)
       {
           PlayerData.S.战斗选择丹药Dic[3].丹药Type = 丹药Type.None;
       }
       ObserverModuleManager.S.SendEvent("设置丹药区域");
       FightController.S.战斗丹药属性 = 丹药Config.Get战斗丹药属性();
       FightController.S.丹药物理伤害 = FightController.S.战斗丹药属性.物理伤害;
       FightController.S.丹药黑暗伤害 = FightController.S.战斗丹药属性.黑暗伤害;
       FightController.S.丹药火焰伤害 = FightController.S.战斗丹药属性.火焰伤害;
       FightController.S.丹药雷电伤害 = FightController.S.战斗丹药属性.雷电伤害;
       FightController.S.丹药冰霜伤害 = FightController.S.战斗丹药属性.冰霜伤害;
       FightController.S.丹药战士伤害 = FightController.S.战斗丹药属性.战士伤害;
       FightController.S.丹药法师伤害 = FightController.S.战斗丹药属性.法师伤害;
       FightController.S.丹药控制伤害 = FightController.S.战斗丹药属性.控制伤害;
       FightController.S.丹药射手伤害 = FightController.S.战斗丹药属性.射手伤害;
       FightController.S.丹药最终伤害 = FightController.S.战斗丹药属性.最终伤害;
   }
    
    private void Update()
    {
        if (PlayerData.S.重复挑战)
        {
            重复挑战Time += Time.unscaledDeltaTime;
            战斗Text.text = ((int)(2f - 重复挑战Time)).ToString();
            if (2f - 重复挑战Time < 0 && !已触发重开)
            {
                已触发重开 = true;
                // 失败时 Entrance 把 timeScale 冻结为 0，自动重开必须先恢复，
                // 否则重置后 deltaTime 恒为 0，怪物不动、不刷怪，像死机
                Time.timeScale = PlayerData.S.关卡倍速;
                Debug.Log("[诊断] 失败弹窗 倒计时结束，开始原地重置 frame=" + Time.frameCount);
                // 重开前补齐字体空图集页，避免重开后 TMP 补字撞上空槽（打包版闪退）
                字体图集修复.检查并修复();
                清空怪物();
                Debug.Log("[诊断] 失败弹窗 清空怪物 完成 frame=" + Time.frameCount);
                ObserverModuleManager.S.SendEvent("关卡重置");
                Debug.Log("[诊断] 失败弹窗 关卡重置 完成 frame=" + Time.frameCount);
                // 临时诊断：把"隐藏弹窗"推迟一帧，用来区分崩溃是发生在
                // 血条/文本重建这一帧，还是隐藏弹窗触发的下一帧重建
                StartCoroutine(诊断延迟隐藏());
            }
        }
    }

    private bool 已触发重开;

    private IEnumerator 诊断延迟隐藏()
    {
        yield return null;
        Debug.Log("[诊断] 隐藏弹窗前 frame=" + Time.frameCount);
        gameObject.SetActive(false);
        Debug.Log("[诊断] 隐藏弹窗后 frame=" + Time.frameCount);
    }

    private void Start()
    {
        ExitButtn.onClick.AddListener(() =>
        {
            Debug.Log("[诊断] 失败弹窗 点击退出 frame=" + Time.frameCount);
            Time.timeScale = 1;
            清空怪物();
            // 卸载战斗场景并切回还活着的 UIScene（Single 重载会销毁 WindowController/MainWindow，画布排序必乱）
            QueueController.S.退出战斗回道场();
            ObserverModuleManager.S.SendEvent("播放BGM",true);
        });
        AgainButtn.onClick.AddListener(() =>
        {
            // 与自动重复挑战保持一致：原地重置。
            // 不能再走"重开战斗"（卸载场景 + Resources.UnloadUnusedAssets 重载），
            // 打包版会在卸载时销毁中文动态字体与图集，新场景补字时原生层崩溃闪退。
            Time.timeScale = PlayerData.S.关卡倍速;
            清空怪物();
            ObserverModuleManager.S.SendEvent("关卡重置");
            gameObject.SetActive(false);
        });
    }
}
