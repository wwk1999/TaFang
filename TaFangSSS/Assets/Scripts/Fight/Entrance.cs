using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Entrance : MonoBehaviour
{
   public GameObject 人物Parent;
   public Animator 围栏Animator;
   public Image 上血条;
   public Image 下血条;
   public TextMeshProUGUI 当前血量;
   public RectTransform 护盾;
   public GameObject fightWindow;

   public void Set血条()
   {
       // 后台挂机时血条不可见，跳过字符串格式化分配
       if (!FightController.表现层激活) return;
       当前血量.text="城墙血量·"+PlayerData.S.格式化数字(FightController.S.城墙当前生命值); 
       Debug.Log("[诊断] 血条文本 len=" + 当前血量.text.Length + " text=" + 当前血量.text);
       // 血条比例走 BigDouble 域计算，避免当前生命值/最大生命值各自转 float 后双双溢出成
       // Infinity（Infinity/Infinity=NaN 写进 fillAmount 会让打包版在 UI 合批时闪退）
       float 血量比例=FightController.S.城墙血量比例();
       // 兜底：比例已由 城墙血量比例() 用 BigDouble 计算并 Clamp01，这里防非有限值穿透到
       // fillAmount（NaN/Infinity 会让 UI 合批生成脏网格，打包版在原生层按非法长度申请内存闪退）
       // 编辑器对这些脏数据容忍度高，只有打包版会崩
       if (float.IsNaN(血量比例)) 血量比例 = 1f;
       血量比例 = Mathf.Clamp01(血量比例);
       float 上血条比例 = Mathf.Max(0,2*(血量比例-0.5f));
       float 下血条比例 = Mathf.Min(1,2*血量比例);
       上血条.fillAmount = 上血条比例;
       下血条.fillAmount = 下血条比例;
       // 护盾偏移做范围收敛：血量/护盾比例异常时曾算出 6.3e29 的宽度，RectTransform
       // 拿到这种巨大尺寸后 UI 合批按巨大坐标计算会溢出成非法长度，打包版直接闪退
       float 护盾Left = (float)FightController.S.Get护盾Left();
       float 护盾Right = (float)FightController.S.Get护盾Right();
       if (float.IsNaN(护盾Left)) 护盾Left = 0;
       if (float.IsNaN(护盾Right)) 护盾Right = 0;
       护盾Left = Mathf.Clamp(护盾Left, 0f, 147.6f);
       护盾Right = Mathf.Clamp(护盾Right, 0f, 147.6f);
       护盾.offsetMin = new Vector2(护盾Left,护盾.offsetMin.y);
       护盾.offsetMax = new Vector2(-护盾Right,护盾.offsetMax.y);
       Debug.Log("[诊断] Set血条 血量比例=" + 血量比例 + " 上=" + 上血条比例 + " 下=" + 下血条比例
           + " 护盾L=" + 护盾Left + " 护盾R=" + 护盾Right);
   }
   public void 围栏受击(object[] obj)
   {
       // 战斗结束（胜利/失败）后墙不再受击：挂机时胜利后活怪继续攻墙，
       // 可能在胜利弹窗已出的情况下又触发失败冻结 timeScale
       if (FightController.S.战斗结束)
       {
           return;
       }
       if (FightController.S.城墙无敌Time > 0)
       {
           return;
       }

       if (FightController.S.免疫护盾次数 > 0)
       {
           FightController.S.免疫护盾次数--;
           return;
       }
      if (围栏Animator == null)
      {
         围栏Animator =GameObject.Find("围栏").GetComponent<Animator>();
      }
      BigDouble damage = (BigDouble)obj[0];
      damage -=城墙Config.Get城墙防御();
      属性config.领主总属性 属性 = new 属性config.领主总属性();
      float 城墙血量比例 = FightController.S.城墙血量比例();
      if (城墙血量比例 < 城墙Config.Get低血量伤害减免血量值()/ 100f)
      {
          damage *= (1f / (1f+城墙Config.低血量伤害减免值 / 100f));
      }
      if (城墙血量比例 > 城墙Config.Get高血量伤害减免血量值()/ 100f)
      {
          damage *= (1f / (1f+城墙Config.高血量伤害减免值 / 100f));
      }
      damage *= 1f /(1f+ 属性.伤害减免);
      damage=BigDouble.Max(damage,0);
      float y=(float)obj[1];
      if (FightController.表现层激活)
      {
          围栏Animator.Play("围栏受击",0,0);
      }
      FightController.S.Show伤害数字(damage,YuanSuType.物理,new Vector2(-5,y));
      if (FightController.S.城墙护盾值 >= damage)
      {
          FightController.S.城墙护盾值 -= (float)damage;
      }
      else
      {
          FightController.S.城墙当前生命值 -= damage - FightController.S.城墙护盾值;
          FightController.S.城墙护盾值 = 0;
      }
      if (FightController.S.城墙当前生命值 <= 0)
      {
          if (FightController.S.涅槃次数 > 0)
          {
              FightController.S.涅槃次数--;
              FightController.S.城墙当前生命值 = 城墙Config.Get城墙最大生命值() * (城墙Config.涅槃血量 / 100f);
              if (FightController.S.城墙无敌Time > 0)
              {
                  FightController.S.城墙无敌Time += 城墙Config.涅槃无敌时间;
              }
              else
              {
                  FightController.S.城墙无敌Time = 城墙Config.涅槃无敌时间;
              }
          }
          else
          {
              Time.timeScale = 0;
              FightController.S.战斗结束 = true;
              StartCoroutine(DelayShow失败弹窗());
          }  
      }
      Set血条();
   }

   public IEnumerator DelayShow失败弹窗()
   {
       yield return new WaitForSecondsRealtime(0.5f);
       ObserverModuleManager.S.SendEvent("显示失败弹窗");
   }

   public void 设置护盾(object[] obj)
   {
       Set血条();
   }

   // 原地重开（重复挑战）不会重载 FightScene，由 FightController.重置场景 通知刷新血条
   public void 刷新城墙血条(object[] obj)
   {
       Set血条();
   }
   private void OnDestroy()
   {
       ObserverModuleManager.S.UnRegisterEvent("显示FightWindow",显示FightWindow);
      ObserverModuleManager.S.UnRegisterEvent("围栏受击",围栏受击);
      ObserverModuleManager.S.UnRegisterEvent("设置护盾",设置护盾);
      ObserverModuleManager.S.UnRegisterEvent("刷新城墙血条",刷新城墙血条);
   }

   public void 显示FightWindow(object[] obj)
   {
       fightWindow.gameObject.SetActive(true);
   }
   private void Start()
   {
      Debug.Log("[诊断] Entrance.Start 开始 frame=" + Time.frameCount + " activeScene=" + SceneManager.GetActiveScene().name);
      // FightScene 激活后 Entrance.Start 会先于 LoadWindow 的 SetActiveScene 执行，
      // 此时 new 出来的战斗对象（FightController 单例、怪物、伤害数字等）会落在
      // LoadScene/UIScene 下，随场景卸载一起销毁，导致战斗数据丢失。这里先切到本场景。
      if (SceneManager.GetActiveScene() != gameObject.scene)
      {
         SceneManager.SetActiveScene(gameObject.scene);
      }
      Debug.Log("[诊断] Entrance 切场景完成 frame=" + Time.frameCount);
      // 补齐中文动态字体的空图集页：TMP 写满当前页会滚到下一页，撞上资源里残留的
      // 空槽（第 30 页）就会往空引用贴图写字，打包版直接闪退
      字体图集修复.检查并修复();
      // 30fps 节流在部分机器上受光标位置影响，叠加 3 倍速后造成移动速度不一致；统一 60
      Application.targetFrameRate = 60;
      ObserverModuleManager.S.RegisterEvent("显示FightWindow",显示FightWindow);
      ObserverModuleManager.S.RegisterEvent("围栏受击",围栏受击);
      ObserverModuleManager.S.RegisterEvent("设置护盾",设置护盾);
      ObserverModuleManager.S.RegisterEvent("刷新城墙血条",刷新城墙血条);
      地图Type type = Get地图Type();
      Debug.Log("[诊断] Entrance 设置地图 前 frame=" + Time.frameCount);
      ObserverModuleManager.S.SendEvent("设置地图",type);
      Debug.Log("[诊断] Entrance 设置地图 后 frame=" + Time.frameCount);
      // 进战斗前特效/对象池预热时可能已经在 LoadScene 里创建过 FightController，
      // LoadScene 卸载会把它连同 InitRenWu 写入的英雄数据一起销毁（对象池第二次进战斗
      // 已预热、不会再提前创建，所以只有本局首次复现）。这里在写数据前把它挪进战斗场景。
      var fightController = FightController.S;
      if (fightController.gameObject.scene != gameObject.scene)
      {
         SceneManager.MoveGameObjectToScene(fightController.gameObject, gameObject.scene);
      }
      Debug.Log("[诊断] Entrance InitRenWu 前 frame=" + Time.frameCount);
      InitRenWu();
      Debug.Log("[诊断] Entrance InitRenWu 后 frame=" + Time.frameCount);
      // 首次进游戏 FightController.Awake 可能早于属性总表就绪，那时抓的元素/职业乘区、体质、
      // 城墙血量快照都是未加成值，整场战斗伤害会明显偏低。这里在数据就绪后重新抓一次覆盖，
      // 否则同一场战斗内任何"返回道场再返回战斗"都修不回来，只能退出战斗销毁实例。
      FightController.S.初始化战斗属性();
      Debug.Log("[诊断] Entrance Set血条 前 frame=" + Time.frameCount);
      Set血条();
      Debug.Log("[诊断] Entrance Set血条 后 frame=" + Time.frameCount);
      Init伤害面板();
      Debug.Log("[诊断] Entrance Init伤害面板 后 frame=" + Time.frameCount);
      Set倍速();
      Canvas.ForceUpdateCanvases();
      Debug.Log("[诊断] Entrance.Start 结束 frame=" + Time.frameCount);
   }

   public void Set倍速()
   {
       Time.timeScale = PlayerData.S.关卡倍速;
   }

   public 地图Type Get地图Type()
   {
      switch (LevelConfig.当前主线关卡Type)
      {
         case 主线关卡Type.花果山:
                return 地图Type.森林;
            case 主线关卡Type.水帘洞:
                return 地图Type.森林;;
            case 主线关卡Type.蓬莱仙岛:
                return 地图Type.平原;;
            case 主线关卡Type.五行山:
                return 地图Type.雪地;
            case 主线关卡Type.傲来国:
                return 地图Type.平原;
            case 主线关卡Type.高老庄:
                return 地图Type.平原;
            case 主线关卡Type.女儿国:
                return 地图Type.平原;
            case 主线关卡Type.小雷音寺:
                return 地图Type.平原;
            case 主线关卡Type.平顶山:
                return 地图Type.平原;
            case 主线关卡Type.火焰山:
                return 地图Type.火山;
            case 主线关卡Type.芭蕉洞:
                return 地图Type.沙漠;
            case 主线关卡Type.流沙河:
                return 地图Type.沙漠;
            case 主线关卡Type.狮驼岭:
                return 地图Type.沙漠;
            case 主线关卡Type.东海龙宫:
                return 地图Type.海底;
            case 主线关卡Type.冥府:
                return 地图Type.火山;

            // ==================== 天庭篇（凌霄宝殿十大关 · 第16~23关）====================
            case 主线关卡Type.南天门:
            case 主线关卡Type.瑶池仙境:
            case 主线关卡Type.斩妖台:
            case 主线关卡Type.御马监:
            case 主线关卡Type.蟠桃园:
            case 主线关卡Type.兜率宫:
            case 主线关卡Type.紫微宫:
            case 主线关卡Type.昊天殿:
            case 主线关卡Type.登天路:
            case 主线关卡Type.欲界天:
            case 主线关卡Type.色界天:
            case 主线关卡Type.无色天:
            case 主线关卡Type.四梵天:
            case 主线关卡Type.玉清境清微天:
            case 主线关卡Type.上清境禹余天:
            case 主线关卡Type.太清境大赤天:
            case 主线关卡Type.大罗天:
                return 地图Type.天庭;
      }

      return 地图Type.天庭;
   }

   public void 刷新战斗丹药()
   {
       刷新战斗丹药(true);
   }

   /// <summary>
   /// 刷新战斗丹药显示与属性。消耗仅在结算（胜利/失败弹窗）时执行：
   /// 进场调用传 false 不扣减，避免"进场扣一次、结算再扣一次"的双倍消耗，
   /// 同时保证佩戴的最后一颗丹药在本场战斗中正常生效（先算属性，结算时才清槽）。
   /// </summary>
   public void 刷新战斗丹药(bool 消耗)
   {
       if (消耗)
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

   public void InitRenWu()
   {
      int index = 1;
      // 进场只刷新显示与属性，不消耗：消耗统一在结算（胜利/失败弹窗）执行
      刷新战斗丹药(false);
      foreach (var item in PlayerData.S.出战英雄List[PlayerData.S.当前出战编队-1])
      {
          FightController.S.英雄符文属性[item] = 符文Config.Get英雄符文属性(item);
      }
      foreach (var item in PlayerData.S.出战英雄List[PlayerData.S.当前出战编队-1])
      {
          if (FightController.S.英雄符文属性[item].献祭自身加强相邻英雄 > 0)
          {
              FightController.S.献祭英雄列表.Add(new 献祭属性(){index = index,count = FightController.S.英雄符文属性[item].献祭自身加强相邻英雄});
              index++;
              continue;
          }
         if (item == HeroType.None)
         {
             index++;
            continue;
         }
         FightController.S.英雄根基丹药属性Dic[item] = 丹药Config.Get英雄根基丹药属性(item);
         FightController.S.英雄法器属性Dic[item] = 法器Config.Get英雄法器属性(item);
         FightController.S.英雄技能树属性[item] = 英雄技能树Config.Get英雄技能树属性(item);
         if (item == HeroType.丹童)
         {
             FightController.S.丹童分裂数量 = FightController.S.Get丹童分裂数量();
             FightController.S.丹童穿透数量 = FightController.S.Get丹童穿透数量();
         }
         if (item == HeroType.太白金星)
         {
             FightController.S.太白金星分裂数量 = FightController.S.Get太白金星分裂数量();
             FightController.S.太白金星穿透数量 = FightController.S.Get太白金星穿透数量();
         }
        
         
         if (item == HeroType.月老)
         {
             FightController.S.月老分裂数量 = FightController.S.Get月老分裂数量();
             FightController.S.月老穿透数量 = FightController.S.Get月老穿透数量();
         }
         if (item == HeroType.多闻天王)
         {
             FightController.S.多闻天王穿透数量 = FightController.S.Get多闻天王穿透数量();
             FightController.S.多闻天王分裂数量 = FightController.S.Get多闻天王分裂数量();
         }
         if (item == HeroType.杨戬)
         {
             FightController.S.杨戬穿透数量 = FightController.S.Get杨戬穿透数量();
             FightController.S.杨戬分裂数量 = FightController.S.Get杨戬分裂数量();
         }
         if (item == HeroType.后羿)
         {
             FightController.S.后羿穿透数量 = FightController.S.Get后羿穿透数量();
             FightController.S.后羿分裂数量 = FightController.S.Get后羿分裂数量();
         }
         if (item == HeroType.云霄)
         {
             FightController.S.云霄穿透数量 = FightController.S.Get云霄穿透数量();
             FightController.S.云霄分裂数量 = FightController.S.Get云霄分裂数量();
         }
         if (item == HeroType.通天)
         {
             FightController.S.通天穿透数量 = FightController.S.Get通天穿透数量();
             FightController.S.通天分裂数量 = FightController.S.Get通天分裂数量();
         }

         if (item == HeroType.元始)
         {
             FightController.S.元始数量 = 英雄星级属性.元始攻击数量+(int)FightController.S.英雄技能树属性[HeroType.元始].元始火种个数;
         }

         FightController.S.领主总攻击力 = 属性config.总属性.总攻击力;
         foreach (var item1 in HeroConfig.HeroNameDic)
         {
             FightController.S.技能树总所有英雄伤害+=英雄技能树Config.Get英雄技能树属性(item1.Key).增加所有英雄伤害;
         }

         FightController.S.领主暴击率 = 属性config.总属性.暴击率 * 100;
         var renwu = Instantiate(Resources.Load("Prefabs/Fight/人物Item"),人物Parent.transform).GetComponent<人物item>();
         renwu.heroType = item;
         renwu.index=index;
         renwu.SetItem();
         renwu.transform.localPosition = FightConfig.人物位置Dic[index];
         renwu.原始Pos = renwu.transform.position;
         FightController.S.人物items[item] = renwu;
         FightController.S.出战英雄编号[item] = index;
         初始化英雄元素和职业个数(item);
         index++;
      }

      foreach (var item in FightController.S.出战元素个数)
      {
          if (item.Value > 0)
          {
              FightController.S.不同元素个数++;
          }
      }
      foreach (var item in FightController.S.出战职业个数)
      {
          if (item.Value > 0)
          {
              FightController.S.不同职业个数++;
          }
      }
      for (int i = 1; i <= 5; i++)
      {
          float value = 0;
          foreach (var item in FightController.S.献祭英雄列表)
          {
              if (item.index == i - 1 || item.index == i + 1)
              {
                  value += item.count;
              }
          }
          FightController.S.献祭英雄增加伤害[i]=value;
      }
   }

   public void 初始化英雄元素和职业个数(HeroType item)
   {
       switch (HeroConfig.HeroZhiYeDic[item].yuanSuType)
       {
           case YuanSuType.冰:
               FightController.S.出战元素个数[YuanSuType.冰]++;
               break;
           case YuanSuType.黑暗:
               FightController.S.出战元素个数[YuanSuType.黑暗]++;
               break;
           case YuanSuType.火:
               FightController.S.出战元素个数[YuanSuType.火]++;
               break;
           case YuanSuType.物理:
               FightController.S.出战元素个数[YuanSuType.物理]++;
               break;
           case YuanSuType.电:
               FightController.S.出战元素个数[YuanSuType.电]++;
               break;
       }
       switch (HeroConfig.HeroZhiYeDic[item].zhiYeType)
       {
           case ZhiYeType.射手:
               FightController.S.出战职业个数[ZhiYeType.射手]++;
               break;
           case ZhiYeType.战士:
               FightController.S.出战职业个数[ZhiYeType.战士]++;
               break;
           case ZhiYeType.控制:
               FightController.S.出战职业个数[ZhiYeType.控制]++;
               break;
           case ZhiYeType.法师:
               FightController.S.出战职业个数[ZhiYeType.法师]++;
               break;
           case ZhiYeType.辅助:
               FightController.S.出战职业个数[ZhiYeType.辅助]++;
               break;
       }
   }

   public void Init伤害面板()
   {
       List<HeroType> heroTypes = new List<HeroType>();
       foreach (var item in PlayerData.S.出战英雄List[PlayerData.S.当前出战编队-1])
       {
           if (item != HeroType.None)
           {
               FightController.S.当前英雄伤害Dic[item] = new 英雄伤害item();
               heroTypes.Add(item);
           }
       }
       ObserverModuleManager.S.SendEvent("Init伤害面板",heroTypes);
   }
   
}
