using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Config;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class 储物袋界面 : MonoBehaviour
{
   public 法器材料分解弹窗 法器材料分解弹窗;
   public Button 详情Button;
   public GameObject 详情GameObject;

   public Button 破限Button;
   public GameObject 破限弹窗;
   public 轮回确认弹窗 轮回确认弹窗;
   public Button 轮回按钮;
   public 丹方使用弹窗 丹方使用弹窗;
   public 确认服用造化丹药弹窗 确认服用造化丹药弹窗;
   public 服用辅助丹药弹窗 服用辅助丹药弹窗;
   public 根基丹药服用弹窗 根基丹药服用弹窗;
   // [废弃] 丹药升阶弹窗已移除
   // public 丹药升阶弹窗 丹药升阶弹窗;
   
   public 分解确认弹窗 分解确认弹窗;
   public Button 左箭头;
   public Button 右箭头;
   public TextMeshProUGUI 页数;
   private int 页数Num = 1;
   public 法器仙石分解弹窗 法器仙石分解弹窗;
   public 丹药分解弹窗 丹药分解弹窗;
   public 灵物合成弹窗 灵物合成弹窗;

   public 功法分解弹窗 功法分解弹窗;
   public TextMeshProUGUI 修炼速度count;
   public GameObject 头像框;
   public Button 突破Button;
   public Button ExitButton;
   public GameObject EquipContent;
   public GameObject BagContent;
   public Button 强化Btn;
   public Button 材料Btn;
   public Button 功法Btn;
   public Button 灵物Btn;
   public Button 法器Btn;
   public Button 仙石Btn;
   public Button 分解Btn;
   public Button 法器整理Btn;
   public Button 仙石整理Btn;
   public Button 一键服用Btn;

   public Button 合成Btn;
   public Button 熔炼Btn;
   public 符文熔炼所有弹窗 符文熔炼所有弹窗;
   public 符文分解弹窗 符文分解弹窗;

   public Button 神物Btn;
   public Button 灵药Btn;
   public Button 丹药Btn;
   public Button 符文Btn;
   
   public Button  改名Button;
   public GameObject  改名弹窗;

   public TextMeshProUGUI  Name;
   public GameObject 作弊检测;
   public TextMeshProUGUI  跟脚;
   public TextMeshProUGUI  体质;

   public TextMeshProUGUI 境界Name;
   public TextMeshProUGUI CurrentExp;
   public Slider ExpSlider;
   public GameObject 突破弹窗;
   private int 显示类型 = 1;//1是材料，3是功法
   public GameObject 强化弹窗;
   public GameObject 人物属性弹窗;
   public Button 属性Btn;
   public Image 头像框Icon;

   public void Set头像框()
   {
      头像框Icon.sprite = ResourcesConfig.Get境界Icon(PlayerData.S.当前轮回境界);
      头像框Icon.SetNativeSize();
   }
   public void Set境界()
   {
      Set头像框();
      体质.text = 体质Config.多语言体质名Dic[PlayerData.S.当前体质];
      体质.colorGradientPreset = ResourcesConfig.Get品质TMP(体质Config.体质品质Dic[PlayerData.S.当前体质]);
      修炼速度count.text = PlayerData.S.格式化数字(属性config.显示修炼速度) + "%";
      if (JingJieConfig.跟脚 > 10000)
      {
         跟脚.text = PlayerData.S.格式化数字(JingJieConfig.跟脚)+"("+PlayerData.S.Get数字阶数(JingJieConfig.跟脚)+多语言Config.Get多语言(433)+")";
      }
      else
      {
         跟脚.text = Math.Round((double)JingJieConfig.跟脚,2).ToString();
      }
      境界Name.text=JingJieConfig.JingJieNameDic[PlayerData.S.当前轮回境界];
   }
   public void 突破成功(object[] obj)
   {
      Set经验SLider();
      Set境界();
      刷新背包();
   }

   public void 刷新装备(object[] obj)
   {
      ShowEquip();
   }

   public void 增加修为(object[] obj)
   {
      float 修为 = (float)obj[0];
      var 修为item = Instantiate(Resources.Load("Prefabs/Window/修为item"),头像框.transform).GetComponent<修为item>();
      修为item.修为 = 修为;
      修为item.SetItem();
      Set经验SLider();
      Set境界();
   }

   // 背包数据变化（打造完成、分解等）只打标记，等没人悬停道具时再重建列表
   private bool 背包待刷新;
   // 低调器中阶法器打造完成每 0.1 秒就会触发一次刷新，节流避免列表反复重建
   private const float 背包刷新最小间隔 = 0.3f;
   private float 上次背包刷新时间;
   private readonly List<RaycastResult> 悬停检测结果 = new List<RaycastResult>();

   public void 刷新背包(object[] obj)
   {
      // 界面没打开时不用重建，OnEnable 打开时会统一刷新
      if (!gameObject.activeInHierarchy) return;
      背包待刷新 = true;
   }

   private void LateUpdate()
   {
      if (!背包待刷新) return;
      // 鼠标正停在道具格上时先不重建：重建会销毁悬停中的 Grid，
      // 连带销毁道具信息弹窗，看起来就是弹窗一直闪
      if (鼠标在背包格子上()) return;
      if (Time.unscaledTime - 上次背包刷新时间 < 背包刷新最小间隔) return;
      背包待刷新 = false;
      刷新背包();
   }

   // 判断鼠标当前是否落在背包列表的某个格子上
   private bool 鼠标在背包格子上()
   {
      if (BagContent == null) return false;
      var eventSystem = EventSystem.current;
      if (eventSystem == null) return false;

      var 指针数据 = new PointerEventData(eventSystem)
      {
         position = Input.mousePosition
      };
      悬停检测结果.Clear();
      eventSystem.RaycastAll(指针数据, 悬停检测结果);
      foreach (var 命中 in 悬停检测结果)
      {
         if (命中.gameObject != null && 命中.gameObject.transform.IsChildOf(BagContent.transform))
         {
            return true;
         }
      }
      return false;
   }

   public void 显示法器材料分解弹窗(object[] obj)
   {
      法器材料分解弹窗.PropType = (PropType)obj[0];
      法器材料分解弹窗.SetItem();
      法器材料分解弹窗.gameObject.SetActive(true);
   }
   private void OnDestroy()
   {
      ObserverModuleManager.S.UnRegisterEvent("打开强化弹窗",打开强化弹窗);
      ObserverModuleManager.S.UnRegisterEvent("显示法器材料分解弹窗",显示法器材料分解弹窗);
      ObserverModuleManager.S.UnRegisterEvent("刷新人物信息",刷新人物信息);
      ObserverModuleManager.S.UnRegisterEvent("显示使用丹方弹窗",显示使用丹方弹窗);
      ObserverModuleManager.S.UnRegisterEvent("显示服用造化丹药确认弹窗",显示服用造化丹药确认弹窗);
      ObserverModuleManager.S.UnRegisterEvent("服用根基丹药",服用根基丹药);
      ObserverModuleManager.S.UnRegisterEvent("服用辅助丹药弹窗",服用辅助丹药弹窗1);
      ObserverModuleManager.S.UnRegisterEvent("显示确认分解弹窗",显示确认分解弹窗);
      ObserverModuleManager.S.UnRegisterEvent("功法分解",功法分解);
      // ObserverModuleManager.S.UnRegisterEvent("丹药升阶",丹药升阶);
      ObserverModuleManager.S.UnRegisterEvent("增加修为",增加修为);
      ObserverModuleManager.S.UnRegisterEvent("刷新装备", 刷新装备);
      ObserverModuleManager.S.UnRegisterEvent("刷新背包", 刷新背包);
      ObserverModuleManager.S.UnRegisterEvent("突破成功", 突破成功);
   }

   public void 功法分解(object[] obj)
   {
      功法Type type = (功法Type)obj[0];
      功法分解弹窗.功法Type = type;
      功法分解弹窗.SetItem();
      功法分解弹窗.gameObject.SetActive(true);
   }

   // [废弃] 丹药升阶已移除（丹药品质由炼制随机决定，升阶逻辑废弃）
   // public void 丹药升阶(object[] obj) { ... }

   public void 显示确认分解弹窗(object[] obj)
   {
      分解类型 类型 = (分解类型)obj[0];
      if (类型 == 分解类型.法器)
      {
         法器 法器 = obj[1] as 法器;
         分解确认弹窗.分解类型 = 类型;
         分解确认弹窗.法器 = 法器;
      }
      else
      {
         仙石 仙石 = obj[1] as 仙石;
         分解确认弹窗.分解类型 = 类型;
         分解确认弹窗.仙石 = 仙石;
      }
      分解确认弹窗.gameObject.SetActive(true);
   }

   public void 服用辅助丹药弹窗1(object[] obj)
   {
      丹药Type type=(丹药Type)obj[0];
      QualityType qualityType = (QualityType)obj[1];
      int 阶段 = (int)obj[2];
      服用辅助丹药弹窗.丹药Type = type;
      服用辅助丹药弹窗.QualityType = qualityType;
      服用辅助丹药弹窗.阶段 = 阶段;
      服用辅助丹药弹窗.SetItem();
      服用辅助丹药弹窗.gameObject.SetActive(true);
   }

   public void 服用根基丹药(object[] obj)
   {
      丹药Type type=(丹药Type)obj[0];
      QualityType qualityType = (QualityType)obj[1];
      int 阶段 = (int)obj[2];
      根基丹药服用弹窗.丹药Type = type;
      根基丹药服用弹窗.QualityType = qualityType;
      根基丹药服用弹窗.阶段 = 阶段;
      根基丹药服用弹窗.gameObject.SetActive(true);
   }

   public void 显示服用造化丹药确认弹窗(object[] obj)
   {
      QualityType qualityType=(QualityType)obj[0];
      int 阶段 = (int)obj[1];
      确认服用造化丹药弹窗.qualityType = qualityType;
      确认服用造化丹药弹窗.阶段 = 阶段;
      确认服用造化丹药弹窗.gameObject.SetActive(true);
   }

   public void 显示使用丹方弹窗(object[] obj)
   {
      丹药Type type = (丹药Type)obj[0];
      int 阶数 = (int)obj[1];
      丹方使用弹窗.阶数 = 阶数;
      丹方使用弹窗.丹药Type = type;
      丹方使用弹窗.gameObject.SetActive(true);
   }

   public void 刷新人物信息(object[] obj)
   {
      Set经验SLider();
      Set境界();
   }

   private void Update()
   {
      刷新作弊检测();

      if (Input.GetKeyDown(KeyCode.Escape))
      {
         if (突破弹窗.activeSelf)
         {
            突破弹窗.SetActive(false);
         }
         else if (详情GameObject.activeSelf)
         {
            详情GameObject.SetActive(false);
         }
         else if (强化弹窗.activeSelf)
         {
            强化弹窗.SetActive(false);
         }
         else if (人物属性弹窗.activeSelf)
         {
            人物属性弹窗.SetActive(false);
         }
         else if (功法分解弹窗.gameObject.activeSelf)
         {
            功法分解弹窗.gameObject.SetActive(false);
         }
         else if (法器仙石分解弹窗.gameObject.activeSelf)
         {
            法器仙石分解弹窗.gameObject.SetActive(false);
         }
         else if (丹药分解弹窗 != null && 丹药分解弹窗.gameObject.activeSelf)
         {
            丹药分解弹窗.gameObject.SetActive(false);
         }
         else if (符文分解弹窗 != null && 符文分解弹窗.gameObject.activeSelf)
         {
            符文分解弹窗.gameObject.SetActive(false);
         }
         else if (分解确认弹窗.gameObject.activeSelf)
         {
            分解确认弹窗.gameObject.SetActive(false);
         }
         else if (轮回确认弹窗.gameObject.activeSelf)
         {
            轮回确认弹窗.gameObject.SetActive(false);
         }
         else if (确认服用造化丹药弹窗.gameObject.activeSelf)
         {
            确认服用造化丹药弹窗.gameObject.SetActive(false);
         }
         else if (服用辅助丹药弹窗.gameObject.activeSelf)
         {
            服用辅助丹药弹窗.gameObject.SetActive(false);
         }
         else if (根基丹药服用弹窗.gameObject.activeSelf)
         {
            根基丹药服用弹窗.gameObject.SetActive(false);
         }
         // else if (丹药升阶弹窗.gameObject.activeSelf)
         // {
         //    丹药升阶弹窗.gameObject.SetActive(false);
         // }
         else if (丹方使用弹窗.gameObject.activeSelf)
         {
            丹方使用弹窗.gameObject.SetActive(false);
         }
         else
         {
            gameObject.SetActive(false);
         }
      }
   }

   public void 打开强化弹窗(object[] obj)
   {
      强化弹窗.gameObject.SetActive(true);
   }
   private void Start()
   {
      ObserverModuleManager.S.RegisterEvent("打开强化弹窗",打开强化弹窗);
      ObserverModuleManager.S.RegisterEvent("显示法器材料分解弹窗",显示法器材料分解弹窗);
      ObserverModuleManager.S.RegisterEvent("刷新人物信息",刷新人物信息);
      ObserverModuleManager.S.RegisterEvent("显示使用丹方弹窗",显示使用丹方弹窗);
      ObserverModuleManager.S.RegisterEvent("显示服用造化丹药确认弹窗",显示服用造化丹药确认弹窗);
      ObserverModuleManager.S.RegisterEvent("服用根基丹药",服用根基丹药);
      ObserverModuleManager.S.RegisterEvent("服用辅助丹药弹窗",服用辅助丹药弹窗1);
      ObserverModuleManager.S.RegisterEvent("显示确认分解弹窗",显示确认分解弹窗);
      ObserverModuleManager.S.RegisterEvent("功法分解",功法分解);
      // ObserverModuleManager.S.RegisterEvent("丹药升阶",丹药升阶);
      ObserverModuleManager.S.RegisterEvent("增加修为",增加修为);
      ObserverModuleManager.S.RegisterEvent("刷新装备", 刷新装备);
      ObserverModuleManager.S.RegisterEvent("刷新背包", 刷新背包);
      ObserverModuleManager.S.RegisterEvent("突破成功", 突破成功);
      改名Button.onClick.AddListener(() =>
      {
         改名弹窗.SetActive(true);
      });
      if (PlayerData.S.是否首次进入储物袋)
      {
         ObserverModuleManager.S.SendEvent("剧情对话",100,新手对话Type.储物袋);
         PlayerData.S.是否首次进入储物袋 = false;
      }
      轮回按钮.onClick.AddListener(() =>
      {
         if (PlayerData.S.当前轮回境界 < JingJieType.合体)
         {
            ObserverModuleManager.S.SendEvent("SendUIToast","合体期解锁轮回");
            return;
         }
         轮回确认弹窗.gameObject.SetActive(true);
      });
      破限Button.onClick.AddListener(() =>
      {
         if (!PlayerData.S.是否解锁破限)
         {
            ObserverModuleManager.S.SendEvent("SendUIToast","任一境界荒品突破解锁破限");
            return;
         }
         ObserverModuleManager.S.SendEvent("SendUIToast","正式版解锁");
         return;
         破限弹窗.gameObject.SetActive(true);
      });
      详情Button.onClick.AddListener(() =>
      {
         详情GameObject.gameObject.SetActive(true);
      });
      一键服用Btn.onClick.AddListener(一键服用根基丹药);
      合成Btn.onClick.AddListener(() =>
      {
         灵物合成弹窗.gameObject.SetActive(true);
      });
      熔炼Btn.onClick.AddListener(() =>
      {
         符文熔炼所有弹窗.gameObject.SetActive(true);
      });
      法器整理Btn.onClick.AddListener(() =>
      {
         整理法器();
      });
      仙石整理Btn.onClick.AddListener(() =>
      {
         整理仙石();
      });
      分解Btn.onClick.AddListener(() =>
      {
         if (显示类型 == 5)
         {
            法器仙石分解弹窗.分解类型 = 分解类型.法器;
            法器仙石分解弹窗.gameObject.SetActive(true);
         }
         if (显示类型 == 6)
         {
            法器仙石分解弹窗.分解类型 = 分解类型.仙石;
            法器仙石分解弹窗.gameObject.SetActive(true);
         }
         if (显示类型 == 9)
         {
            丹药分解弹窗.gameObject.SetActive(true);
         }
         if (显示类型 == 10)
         {
            符文分解弹窗.gameObject.SetActive(true);
         }
      });
      左箭头.onClick.AddListener(() =>
      {
         if (页数Num > 1)
         {
            页数Num--;
            刷新背包();
         }
      });
      右箭头.onClick.AddListener(() =>
      {
         switch (显示类型)
         {
            case 1:
               if (页数Num < Get材料最大页数())
               {
                  页数Num++;
                  刷新背包();
               }
               break;
            case 3:
               if (页数Num < Get功法最大页数())
               {
                  页数Num++;
                  刷新背包();
               }
               break;
            case 4:
               if (页数Num < Get灵物最大页数())
               {
                  页数Num++;
                  刷新背包();
               }
               break;
            case 5:
               if (页数Num < Get法器最大页数())
               {
                  页数Num++;
                  刷新背包();
               }
               break;
            case 6:
               if (页数Num < Get仙石最大页数())
               {
                  页数Num++;
                  刷新背包();
               }
               break;
            case 8:
               if (页数Num < Get灵药最大页数())
               {
                  页数Num++;
                  刷新背包();
               }
               break;
            case 9:
               if (页数Num < Get丹药最大页数())
               {
                  页数Num++;
                  刷新背包();
               }
               break;
            case 10:
               if (页数Num < Get符文最大页数())
               {
                  页数Num++;
                  刷新背包();
               }
               break;
         }
      });
      属性Btn.onClick.AddListener(() =>
      {
         人物属性弹窗.gameObject.SetActive(true);
      });
      突破Button.onClick.AddListener(() =>
      {
         Scene Scene1 = SceneManager.GetSceneByName("FightScene");
         if (Scene1.IsValid() && Scene1.isLoaded&&LevelConfig.当前关卡类型==关卡类型.洞天秘境)
         {
            ObserverModuleManager.S.SendEvent("SendUIToast","不可在挑战洞天福地时突破境界");
            return;
         }
         if (PlayerData.S.当前轮回境界 >= JingJieType.金仙)
         {
            if (PlayerData.S.混沌虚空最大层数 < 1000)
            {
               ObserverModuleManager.S.SendEvent("SendUIToast","三十三重天1000层解锁");
               return;
            }
            ObserverModuleManager.S.SendEvent("SendUIToast","感谢您的试玩,敬请期待正式版,欢迎反馈问题,别忘了加愿望单哦");
            return;
         }
         if (PlayerData.S.Exp < JingJieConfig.升级需要年数Dic[PlayerData.S.当前轮回境界] * 200)
         {
            ObserverModuleManager.S.SendEvent("SendUIToast","当前修为不足");
            return;
         }
         
         突破弹窗.SetActive(true);
      });
      材料Btn.onClick.AddListener(() =>
      {
         显示类型 = 1;
         页数Num = 1;
         刷新背包(); 
      });
      功法Btn.onClick.AddListener(() => { 
         显示类型 = 3;
         页数Num = 1;
         刷新背包(); 
      });
      灵物Btn.onClick.AddListener(() =>
      {
         显示类型 = 4;
         页数Num = 1;
         刷新背包();
      });
      法器Btn.onClick.AddListener(() =>
      {
         显示类型 = 5;
         页数Num = 1;
         刷新背包();
      });
      仙石Btn.onClick.AddListener(() =>
      {
         显示类型 = 6;
         页数Num = 1;
         刷新背包();
      });
      神物Btn.onClick.AddListener(() =>
      {
         显示类型 = 7;
         页数Num = 1;
         刷新背包();
      });
      灵药Btn.onClick.AddListener(() =>
      {
         显示类型 = 8;
         页数Num = 1;
         刷新背包();
      });
      
      丹药Btn.onClick.AddListener(() =>
      {
         显示类型 = 9;
         页数Num = 1;
         刷新背包();
      });
      符文Btn.onClick.AddListener(() =>
      {
         显示类型 = 10;
         页数Num = 1;
         刷新背包();
      });
      强化Btn.onClick.AddListener(() => { 强化弹窗.gameObject.SetActive(true); });
      ExitButton.onClick.AddListener(() => { gameObject.SetActive(false); });
   }

   public void Set经验SLider()
   {
      CurrentExp.text = ((int)PlayerData.S.Exp)+"/"+(JingJieConfig.升级需要年数Dic[PlayerData.S.当前轮回境界]*JingJieConfig.每年基础修为);
      ExpSlider.value = PlayerData.S.Exp;
      ExpSlider.maxValue=JingJieConfig.升级需要年数Dic[PlayerData.S.当前轮回境界]*JingJieConfig.每年基础修为;
   }
   

   private void 刷新作弊检测()
   {
      if (作弊检测 == null) return;

      bool 显示 = 反作弊管理器.存在作弊;
      if (作弊检测.activeSelf != 显示)
      {
         作弊检测.SetActive(显示);
      }
   }

   private void OnEnable()
   {
      背包待刷新 = false;
      上次背包刷新时间 = Time.unscaledTime;
      Name.text = PlayerData.S.Name;
      刷新作弊检测();
      显示类型 = 1;
      int 最大页 = Get当前最大页数();
      if (页数Num > 最大页)
      {
         页数Num = 最大页;
      }
      页数.text = 页数Num + "/" + 最大页;
      ShowProp();
      ShowEquip();
      Set经验SLider();
      Set境界();
      // 放在最后：连同刚实例化出来的 Grid 一起自动挂载多语言组件
     
   }

   private void OnDisable()
   {
   }

   private void 语言切换时刷新()
   {
      Set经验SLider();
      Set境界();
      刷新背包();
   }

   //按照品质从高到底排序，同品质的阶数高的在前面
   public void 整理法器()
   {
      PlayerData.S.法器列表.Sort((a, b) =>
      {
         int 品质比较 = ((int)b.品质).CompareTo((int)a.品质);
         if (品质比较 != 0) return 品质比较;
         return b.阶数.CompareTo(a.阶数);
      });
      Show法器();
   }
   public void 整理仙石()
   {
      PlayerData.S.仙石列表.Sort((a, b) =>
      {
         int 品质比较 = ((int)b.quality).CompareTo((int)a.quality);
         if (品质比较 != 0) return 品质比较;
         return b.阶数.CompareTo(a.阶数);
      });
      Show仙石();
   }

   private const int 根基丹药单英雄上限 = 5;

   private void 一键服用根基丹药()
   {
      var 丹药Dic = PlayerData.S?.丹药Dic;
      if (丹药Dic == null || 丹药Dic.Count == 0)
      {
         ObserverModuleManager.S.SendEvent("SendUIToast", "没有可服用的根基丹药");
         return;
      }

      int 服用总数 = 0;
      // 遍历 key 副本，循环内会修改同 key 的数量，不新增/删除 key
      foreach (var key in 丹药Dic.Keys.ToList())
      {
         int 原库存 = 丹药Dic.TryGetValue(key, out int 库存) ? 库存 : 0;
         if (原库存 <= 0) continue;
         if (!TryParse丹药Key(key, out var type, out var quality, out int 阶段)) continue;
         if (!丹药Config.丹药类型Dic.TryGetValue(type, out var 大类) || 大类 != 丹药类型.根基丹药) continue;
         if (!丹药Config.丹药元素类型Dic.TryGetValue(type, out var 元素)) 元素 = YuanSuType.None;

         foreach (var hero in HeroConfig.HeroNameDic.Keys)
         {
            if (hero == HeroType.None || !PlayerData.S.HeroDataDic.ContainsKey(hero)) continue;
            // 元素专属根基丹只给对应元素英雄；暴击/最终伤害等 None 类给所有英雄
            if (元素 != YuanSuType.None)
            {
               if (!HeroConfig.HeroZhiYeDic.TryGetValue(hero, out var 职业) || 职业.yuanSuType != 元素) continue;
            }

            int 已服用 = PlayerData.S.Get英雄根基丹药服用(hero, type, quality, 阶段);
            int 可服用 = 根基丹药单英雄上限 - 已服用;
            if (可服用 <= 0) continue;
            int 本次 = Math.Min(可服用, 库存);
            if (本次 <= 0) break;

            PlayerData.S.Set英雄根基丹药服用(hero, type, quality, 已服用 + 本次, 阶段);
            库存 -= 本次;
            服用总数 += 本次;
            if (库存 <= 0) break;
         }

         if (库存 != 原库存)
         {
            PlayerData.S.Set丹药数量(type, quality, 库存, 阶段);
         }
      }

      if (服用总数 > 0)
      {
         ObserverModuleManager.S.SendEvent("刷新背包");
         ObserverModuleManager.S.SendEvent("SendUIToast", $"服用根基丹药成功，共服用{服用总数}颗");
      }
      else
      {
         ObserverModuleManager.S.SendEvent("SendUIToast", "没有可服用的根基丹药");
      }
   }

   private static bool TryParse丹药Key(string key, out 丹药Type type, out QualityType quality, out int 阶段)
   {
      type = 丹药Type.None;
      quality = QualityType.None;
      阶段 = 1;
      var parts = key.Split('_');
      if (parts.Length != 3) return false;
      if (!Enum.TryParse(parts[0], out type) || type == 丹药Type.None) return false;
      if (!Enum.TryParse(parts[1], out quality) || quality == QualityType.None) return false;
      string 阶段文本 = parts[2];
      if (阶段文本.EndsWith("阶")) 阶段文本 = 阶段文本.Substring(0, 阶段文本.Length - 1);
      return int.TryParse(阶段文本, out 阶段) && 阶段 > 0;
   }

   public void Show丹药()
   {
      法器整理Btn.gameObject.SetActive(false);
      仙石整理Btn.gameObject.SetActive(false);
      分解Btn.gameObject.SetActive(true);
      合成Btn.gameObject.SetActive(false);
      一键服用Btn.gameObject.SetActive(true);
      熔炼Btn.gameObject.SetActive(false);
      功法Btn.image.sprite = ResourcesConfig.按钮暗;
      灵物Btn.image.sprite = ResourcesConfig.按钮暗;
      材料Btn.image.sprite = ResourcesConfig.按钮暗;
      法器Btn.image.sprite = ResourcesConfig.按钮暗;
      仙石Btn.image.sprite = ResourcesConfig.按钮暗;
      神物Btn.image.sprite = ResourcesConfig.按钮暗;
      灵药Btn.image.sprite = ResourcesConfig.按钮暗;
      符文Btn.image.sprite = ResourcesConfig.按钮暗;
      丹药Btn.image.sprite = ResourcesConfig.按钮亮;
      foreach (Transform item in BagContent.transform)
      {
         Destroy(item.gameObject);
      }
      int count = 0;
      for (int i = 8; i >= 1; i--)
      {
         foreach (var item in 丹药Config.丹药名Dic)
         {
            // 各阶段库存独立，同品质内按阶段从高到低成格显示
            for (int 阶段 = PlayerData.Get丹药最高阶段((QualityType)i); 阶段 >= 1; 阶段--)
            {
               if (PlayerData.S.Get丹药数量(item.Key, (QualityType)i, 阶段) > 0)
               {
                  if (count >= (页数Num - 1) * 54 && count < 页数Num * 54)
                  {
                     var baggrid = Instantiate(Resources.Load("Prefabs/Window/炼丹界面/丹药Grid"), BagContent.transform)
                        .GetComponent<丹药grid>();
                     baggrid.丹药Type = item.Key;
                     baggrid.QualityType = (QualityType)i;
                     baggrid.阶段 = 阶段;
                     baggrid.SetItem();
                  }
                  count++;
               }
            }
         }
      }
   }

   public void Show灵药()
   {
      分解Btn.gameObject.SetActive(false);
      合成Btn.gameObject.SetActive(false);
      一键服用Btn.gameObject.SetActive(false);
      熔炼Btn.gameObject.SetActive(false);
      法器整理Btn.gameObject.SetActive(false);
      仙石整理Btn.gameObject.SetActive(false);
      功法Btn.image.sprite = ResourcesConfig.按钮暗;
      灵物Btn.image.sprite = ResourcesConfig.按钮暗;
      材料Btn.image.sprite = ResourcesConfig.按钮暗;
      法器Btn.image.sprite = ResourcesConfig.按钮暗;
      仙石Btn.image.sprite = ResourcesConfig.按钮暗;
      神物Btn.image.sprite = ResourcesConfig.按钮暗;
      灵药Btn.image.sprite = ResourcesConfig.按钮亮;
      丹药Btn.image.sprite = ResourcesConfig.按钮暗;
      符文Btn.image.sprite = ResourcesConfig.按钮暗;

      foreach (Transform item in BagContent.transform)
      {
         Destroy(item.gameObject);
      }
      int count = 0;
      for (int i = 8; i >= 1; i--)
      {
         foreach (var item in 丹药Config.灵药名Dic)
         {
            if (PlayerData.S.Get灵药数量(item.Key, (QualityType)i) > 0)
            {
               if (count >= (页数Num - 1) * 54 && count < 页数Num * 54)
               {
                  var baggrid = Instantiate(Resources.Load("Prefabs/Window/炼丹界面/灵药Grid"), BagContent.transform)
                     .GetComponent<灵药grid>();
                  baggrid.灵药Type = item.Key;
                  baggrid.QualityType = (QualityType)i;
                  baggrid.SetItem();
               }
               count++;
            }
         }
      }
   }

   public void 刷新背包()
   {
      上次背包刷新时间 = Time.unscaledTime;
      Name.text = PlayerData.S.Name;
      // 分页口径按当前分类各自的最大页数算；出售/分解后页数可能越界，先收敛再刷新
      int 最大页 = Get当前最大页数();
      if (页数Num > 最大页)
      {
         页数Num = 最大页;
      }
      页数.text = 页数Num + "/" + 最大页;
      switch (显示类型)
      {
         case 1:
            ShowProp();
            break;
         case 3:
            Show功法();
            break;
         case 4:
            Show灵物();
            break;
         case 5:
            Show法器();
            break;
         case 6:
            Show仙石();
            break;
         case 7:
            Show神物();
            break;
         case 8:
            Show灵药();
            break;
         case 9:
            Show丹药();
            break;
         case 10:
            Show符文();
            break;
      }
   }

   // 当前分类的最大页数：神物不分页，固定按 1 页显示
   public int Get当前最大页数()
   {
      switch (显示类型)
      {
         case 1:
            return Mathf.Max(1, Get材料最大页数());
         case 3:
            return Mathf.Max(1, Get功法最大页数());
         case 4:
            return Mathf.Max(1, Get灵物最大页数());
         case 5:
            return Mathf.Max(1, Get法器最大页数());
         case 6:
            return Mathf.Max(1, Get仙石最大页数());
         case 8:
            return Mathf.Max(1, Get灵药最大页数());
         case 9:
            return Mathf.Max(1, Get丹药最大页数());
         case 10:
            return Mathf.Max(1, Get符文最大页数());
      }
      return 1;
   }
   // 材料+丹方总数算最大页数，与 ShowProp 的收集口径一致
   public int Get材料最大页数()
   {
      int count = 0;
      foreach (var item in PlayerData.S.PropListDic)
      {
         if (item.Value > 0)
         {
            count++;
         }
      }
      foreach (var item in PlayerData.S.丹方Dic)
      {
         if (item.Value > 0)
         {
            // 与 ShowProp 同口径：跳过 "None_xx" 脏 key，统计和显示不一致会导致页数错位
            var parts = item.Key.Split('_');
            if (parts.Length == 2 && Enum.TryParse(parts[0], out 丹药Type 丹药type) && 丹药type != 丹药Type.None
                && Enum.TryParse(parts[1], out QualityType quality) && quality != QualityType.None)
            {
               count++;
            }
         }
      }
      return Mathf.CeilToInt(count / 54f);
   }

   public int Get灵药最大页数()
   {
      int count = 0;
      foreach (var item in 丹药Config.灵药名Dic)
      {
         for (int i = 1; i <= 8; i++)
         {
            if (PlayerData.S.Get灵药数量(item.Key, (QualityType)i) > 0)
            {
               count++;
            }
         }
      }
      return Mathf.CeilToInt(count / 54f);
   }
   
   public int Get丹药最大页数()
   {
      int count = 0;
      foreach (var item in 丹药Config.丹药名Dic)
      {
         for (int i = 1; i <= 8; i++)
         {
            // 各阶段库存独立，每一阶单独占格计数
            for (int 阶段 = PlayerData.Get丹药最高阶段((QualityType)i); 阶段 >= 1; 阶段--)
            {
               if (PlayerData.S.Get丹药数量(item.Key, (QualityType)i, 阶段) > 0)
               {
                  count++;
               }
            }
         }
      }
      return Mathf.CeilToInt(count / 54f);
   }

   public int Get功法最大页数()
   {
      int count = 0;
      foreach (var item in PlayerData.S.功法数量Dic)
      {
         if (item.Value > 0)
         {
            count++;
         }
      }
      return Mathf.CeilToInt(count / 54f);
   }
   public void Show功法()
   {
      分解Btn.gameObject.SetActive(false);
      合成Btn.gameObject.SetActive(false);
      一键服用Btn.gameObject.SetActive(false);
      熔炼Btn.gameObject.SetActive(false);
      法器整理Btn.gameObject.SetActive(false);
      仙石整理Btn.gameObject.SetActive(false);
      材料Btn.image.sprite = ResourcesConfig.按钮暗;
      功法Btn.image.sprite = ResourcesConfig.按钮亮;
      灵物Btn.image.sprite = ResourcesConfig.按钮暗;
      法器Btn.image.sprite = ResourcesConfig.按钮暗;
      仙石Btn.image.sprite = ResourcesConfig.按钮暗;
      神物Btn.image.sprite = ResourcesConfig.按钮暗;
      灵药Btn.image.sprite = ResourcesConfig.按钮暗;
      丹药Btn.image.sprite = ResourcesConfig.按钮暗;
      符文Btn.image.sprite = ResourcesConfig.按钮暗;

      foreach (Transform item in BagContent.transform)
      {
         Destroy(item.gameObject);
      }

      int count = 0;
      foreach (var item in PlayerData.S.功法数量Dic)
      {
         if (item.Value > 0)
         {
            if (count >= (页数Num - 1) * 54 && count < 页数Num * 54)
            {
               var baggrid = Instantiate(Resources.Load("Prefabs/Window/功法Grid"), BagContent.transform).GetComponent<功法Grid>();
               baggrid.功法Type = item.Key;
               baggrid.SetItem();
            }
            count++;
         }
      }
   }
   public void ShowProp()
   {
      分解Btn.gameObject.SetActive(false);
      合成Btn.gameObject.SetActive(false);
      一键服用Btn.gameObject.SetActive(false);
      熔炼Btn.gameObject.SetActive(false);
      法器整理Btn.gameObject.SetActive(false);
      仙石整理Btn.gameObject.SetActive(false);
      材料Btn.image.sprite = ResourcesConfig.按钮亮;
      功法Btn.image.sprite = ResourcesConfig.按钮暗;
      灵物Btn.image.sprite = ResourcesConfig.按钮暗;
      法器Btn.image.sprite = ResourcesConfig.按钮暗;
      仙石Btn.image.sprite = ResourcesConfig.按钮暗;
      神物Btn.image.sprite = ResourcesConfig.按钮暗;
      灵药Btn.image.sprite = ResourcesConfig.按钮暗;
      丹药Btn.image.sprite = ResourcesConfig.按钮暗;
      符文Btn.image.sprite = ResourcesConfig.按钮暗;

      foreach (Transform item in BagContent.transform)
      {
         Destroy(item.gameObject);
      }

      // 收集道具和丹方，按品质降序排序
      var itemList = new List<(int quality, bool is丹方, PropType propType, 丹药Type 丹药Type, int 丹方阶数)>();

      foreach (var item in PlayerData.S.PropListDic)
      {
         if (item.Value >= 1)
         {
            itemList.Add(((int)PropConfig.GetProp品质(item.Key), false, item.Key, 0, 0));
         }
      }

      foreach (var item in PlayerData.S.丹方Dic)
      {
         if (item.Value > 0)
         {
            var parts = item.Key.Split('_');
            if (parts.Length == 2 && Enum.TryParse(parts[0], out 丹药Type 丹药type) && 丹药type != 丹药Type.None
                && int.TryParse(parts[1], out int 阶数) && 阶数 >= 1 && 阶数 <= 16)
            {
               // 用阶数对应的材料品质做排序键（高阶排前面）
               QualityType 材料品质 = 丹药Config.Get材料品质(阶数);
               itemList.Add(((int)材料品质 * 16 + 阶数, true, PropType.None, 丹药type, 阶数));
            }
         }
      }

      itemList.Sort((a, b) => b.quality.CompareTo(a.quality));

      int startIndex = (页数Num - 1) * 54;
      int endIndex = Mathf.Min(页数Num * 54, itemList.Count);
      for (int i = startIndex; i < endIndex; i++)
      {
         var entry = itemList[i];
         if (entry.is丹方)
         {
            var 丹方grid = Instantiate(Resources.Load("Prefabs/Window/炼丹界面/丹方Grid"), BagContent.transform).GetComponent<丹方Grid>();
            丹方grid.丹药Type = entry.丹药Type;
            丹方grid.阶数 = entry.丹方阶数;
            丹方grid.SetItem();
         }
         else
         {
            var baggrid = Instantiate(Resources.Load("Prefabs/Window/BagGrid"), BagContent.transform).GetComponent<BagGrid>();
            baggrid.propType = entry.propType;
            baggrid.SetItem();
         }
      }
   }
   public int Get灵物最大页数()
   {
      int count = 0;
      for (int j = (int)QualityType.荒品; j >= (int)QualityType.黄品; j--)
      {
         for (int i = (int)JingJieType.混元圣人; i >= (int)JingJieType.练气; i--)
         {
            if (PlayerData.S.Get灵物数量((JingJieType)i, (QualityType)j) > 0)
            {
               count++;
            }
         }
      }
      return Mathf.CeilToInt(count / 54f);
   }
   public void Show灵物()
   {
      分解Btn.gameObject.SetActive(false);
      合成Btn.gameObject.SetActive(true);
      一键服用Btn.gameObject.SetActive(false);
      熔炼Btn.gameObject.SetActive(false);
      法器整理Btn.gameObject.SetActive(false);
      仙石整理Btn.gameObject.SetActive(false);
      材料Btn.image.sprite = ResourcesConfig.按钮暗;
      功法Btn.image.sprite = ResourcesConfig.按钮暗;
      灵物Btn.image.sprite = ResourcesConfig.按钮亮;
      法器Btn.image.sprite = ResourcesConfig.按钮暗;
      仙石Btn.image.sprite = ResourcesConfig.按钮暗;
      神物Btn.image.sprite = ResourcesConfig.按钮暗;
      灵药Btn.image.sprite = ResourcesConfig.按钮暗;
      丹药Btn.image.sprite = ResourcesConfig.按钮暗;
      符文Btn.image.sprite = ResourcesConfig.按钮暗;

      foreach (Transform item in BagContent.transform)
      {
         Destroy(item.gameObject);
      }

      int count = 0;
      
         for (int j = (int)QualityType.荒品; j >= (int)QualityType.黄品; j--)
         {
            for (int i = (int)JingJieType.混元圣人; i >= (int)JingJieType.练气; i--)
            {
               if (PlayerData.S.Get灵物数量((JingJieType)i, (QualityType)j) > 0)
               {
                  if (count >= (页数Num - 1) * 54 && count < 页数Num * 54)
                  {
                     var 灵物grid=Instantiate(Resources.Load("Prefabs/Window/灵物Grid"), BagContent.transform).GetComponent<灵物Grid>();
                     灵物grid.JingJieType = (JingJieType)i;
                     灵物grid.QualityType = (QualityType)j;
                     灵物grid.SetItem();
                  }
                  count++;
               }
            }
         }
      
   }
   
   
   
   public int Get符文最大页数()
   {
      int count = PlayerData.S.Get符文总数();
      return Mathf.CeilToInt(count / 54f);
   }
   public void Show符文()
   {
      分解Btn.gameObject.SetActive(true);
      合成Btn.gameObject.SetActive(false);
      一键服用Btn.gameObject.SetActive(false);
      熔炼Btn.gameObject.SetActive(true);
      法器整理Btn.gameObject.SetActive(false);
      仙石整理Btn.gameObject.SetActive(false);
      材料Btn.image.sprite = ResourcesConfig.按钮暗;
      功法Btn.image.sprite = ResourcesConfig.按钮暗;
      灵物Btn.image.sprite = ResourcesConfig.按钮暗;
      法器Btn.image.sprite = ResourcesConfig.按钮暗;
      仙石Btn.image.sprite = ResourcesConfig.按钮暗;
      神物Btn.image.sprite = ResourcesConfig.按钮暗;
      灵药Btn.image.sprite = ResourcesConfig.按钮暗;
      丹药Btn.image.sprite = ResourcesConfig.按钮暗;
      符文Btn.image.sprite = ResourcesConfig.按钮亮;

      foreach (Transform item in BagContent.transform)
      {
         Destroy(item.gameObject);
      }

      // 品质从高到低依次显示：荒 → 洪 → 宙 → 宇 → 天 → 地 → 玄 → 黄
      List<List<符文>> 符文Lists = new List<List<符文>>()
      {
         PlayerData.S.符文荒品List,
         PlayerData.S.符文洪品List,
         PlayerData.S.符文宙品List,
         PlayerData.S.符文宇品List,
         PlayerData.S.符文天品List,
         PlayerData.S.符文地品List,
         PlayerData.S.符文玄品List,
         PlayerData.S.符文黄品List,
      };
      int count = 0;
      foreach (var list in 符文Lists)
      {
         foreach (var 符文item in list)
         {
            if (count >= (页数Num - 1) * 54 && count < 页数Num * 54)
            {
               var 符文grid = Instantiate(Resources.Load("Prefabs/Window/符文之地/符文Grid"), BagContent.transform).GetComponent<符文Grid>();
               符文grid.符文 = 符文item;
               符文grid.SetItem();
            }
            count++;
         }
      }
   }
   
   public int Get仙石最大页数()
   {
      int count = 0;
      
      return Mathf.CeilToInt(PlayerData.S.仙石列表.Count / 54f);
   }
   public int Get法器最大页数()
   {
      int count = 0;
      
      return Mathf.CeilToInt(PlayerData.S.法器列表.Count / 54f);
   }
   public void Show仙石()
   {
      分解Btn.gameObject.SetActive(true);
      合成Btn.gameObject.SetActive(false);
      一键服用Btn.gameObject.SetActive(false);
      熔炼Btn.gameObject.SetActive(false);
      法器整理Btn.gameObject.SetActive(false);
      仙石整理Btn.gameObject.SetActive(true);
      材料Btn.image.sprite = ResourcesConfig.按钮暗;
      功法Btn.image.sprite = ResourcesConfig.按钮暗;
      灵物Btn.image.sprite = ResourcesConfig.按钮暗;
      法器Btn.image.sprite = ResourcesConfig.按钮暗;
      仙石Btn.image.sprite = ResourcesConfig.按钮亮;
      神物Btn.image.sprite = ResourcesConfig.按钮暗;
      灵药Btn.image.sprite = ResourcesConfig.按钮暗;
      丹药Btn.image.sprite = ResourcesConfig.按钮暗;
      符文Btn.image.sprite = ResourcesConfig.按钮暗;

      foreach (Transform item in BagContent.transform)
      {
         Destroy(item.gameObject);
      }

      for (int i = 54 * (页数Num - 1); i < Math.Min(页数Num * 54, PlayerData.S.仙石列表.Count); i++)
      {
         var 仙石item = Instantiate(Resources.Load("Prefabs/Window/仙石Grid"), BagContent.transform).GetComponent<仙石Grid>();
         仙石item.仙石 = PlayerData.S.仙石列表[i];
         仙石item.SetItem();
      }
   }
   
   public void Show法器()
   {
      分解Btn.gameObject.SetActive(true);
      合成Btn.gameObject.SetActive(false);
      一键服用Btn.gameObject.SetActive(false);
      熔炼Btn.gameObject.SetActive(false);
      法器整理Btn.gameObject.SetActive(true);
      仙石整理Btn.gameObject.SetActive(false);
      材料Btn.image.sprite = ResourcesConfig.按钮暗;
      功法Btn.image.sprite = ResourcesConfig.按钮暗;
      灵物Btn.image.sprite = ResourcesConfig.按钮暗;
      法器Btn.image.sprite = ResourcesConfig.按钮亮;
      仙石Btn.image.sprite = ResourcesConfig.按钮暗;
      神物Btn.image.sprite = ResourcesConfig.按钮暗;
      灵药Btn.image.sprite = ResourcesConfig.按钮暗;
      丹药Btn.image.sprite = ResourcesConfig.按钮暗;
      符文Btn.image.sprite = ResourcesConfig.按钮暗;

      foreach (Transform item in BagContent.transform)
      {
         Destroy(item.gameObject);
      }

      for (int i = 54 * (页数Num - 1); i < Math.Min(页数Num * 54, PlayerData.S.法器列表.Count); i++)
      {
         var 法器item = Instantiate(Resources.Load("Prefabs/Window/法器Grid"), BagContent.transform).GetComponent<法器Grid>();
         法器item.法器 = PlayerData.S.法器列表[i];
         法器item.SetItem();
      }
   }
   
   
   public void Show神物()
   {
      分解Btn.gameObject.SetActive(false);
      合成Btn.gameObject.SetActive(false);
      一键服用Btn.gameObject.SetActive(false);
      熔炼Btn.gameObject.SetActive(false);
      法器整理Btn.gameObject.SetActive(false);
      仙石整理Btn.gameObject.SetActive(false);
      材料Btn.image.sprite = ResourcesConfig.按钮暗;
      功法Btn.image.sprite = ResourcesConfig.按钮暗;
      灵物Btn.image.sprite = ResourcesConfig.按钮暗;
      法器Btn.image.sprite = ResourcesConfig.按钮暗;
      仙石Btn.image.sprite = ResourcesConfig.按钮暗;
      神物Btn.image.sprite = ResourcesConfig.按钮亮;
      灵药Btn.image.sprite = ResourcesConfig.按钮暗;
      丹药Btn.image.sprite = ResourcesConfig.按钮暗;
      符文Btn.image.sprite = ResourcesConfig.按钮暗;

      foreach (Transform item in BagContent.transform)
      {
         Destroy(item.gameObject);
      }

      foreach (var item in PlayerData.S.神物获得Dic)
      {
         if (item.Value)
         {
            var 神物item = Instantiate(Resources.Load("Prefabs/Window/远古遗迹/神物Grid"), BagContent.transform).GetComponent<神物Grid>();
            神物item.type = item.Key;
            神物item.SetItem();
         }
      }
   }


   public void ShowEquip()
   {
      foreach (Transform item in EquipContent.transform)
      {
         Destroy(item.gameObject);
      }

      var 衣服 = Instantiate(Resources.Load("Prefabs/Window/装备item"), EquipContent.transform).GetComponent<装备item>();
      衣服.EquipType = EquipType.衣服;
      衣服.SetItem();
      
      var 鞋子 = Instantiate(Resources.Load("Prefabs/Window/装备item"), EquipContent.transform).GetComponent<装备item>();
      鞋子.EquipType = EquipType.鞋子;
      鞋子.SetItem();
      
      var 头盔 = Instantiate(Resources.Load("Prefabs/Window/装备item"), EquipContent.transform).GetComponent<装备item>();
      头盔.EquipType = EquipType.头盔;
      头盔.SetItem();
      
      var 戒指 = Instantiate(Resources.Load("Prefabs/Window/装备item"), EquipContent.transform).GetComponent<装备item>();
      戒指.EquipType = EquipType.戒指;
      戒指.SetItem();
      
      var 项链 = Instantiate(Resources.Load("Prefabs/Window/装备item"), EquipContent.transform).GetComponent<装备item>();
      项链.EquipType = EquipType.项链;
      项链.SetItem();
      
      var 护手 = Instantiate(Resources.Load("Prefabs/Window/装备item"), EquipContent.transform).GetComponent<装备item>();
      护手.EquipType = EquipType.护手;
      护手.SetItem();
   }
}
