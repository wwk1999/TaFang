using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 土地item : MonoBehaviour
{
   public TextMeshProUGUI name;

   public Button 土地Image;
   public GameObject 植物;
   public Image 幼苗;
   public Image 成熟;
   public Image 变异;
   public GameObject 进度条;
   public TextMeshProUGUI 品质;
   public Image 进度条imamg;
   public TextMeshProUGUI 进度Count;
   public Image 成熟icon;
   public GameObject 肥料List;
   public Image 提速;
   public Image 增产;
   public Image 异化;
   public Image 延时;
   public Animator 收获动画;
   public TextMeshProUGUI 青石count;
   public TextMeshProUGUI 收获count;
   public TextMeshProUGUI 经验count;
   public Canvas canvas;
   public Canvas 进度条canvas;

   public GameObject 锁;
   public 土地item交互 交互;
   [NonSerialized] public bool 已选中;
   public static 土地item 选中地块;

   public Image 收获Image;
   [NonSerialized] public int index;


   public void 收获()
   {
      土地 当前土地 = PlayerData.S.灵植土地列表[index];
      float 青石 = 灵植园Config.灵植收获青石Dic[当前土地.灵植Type];
      float 经验 = 灵植园Config.灵植收获经验Dic[当前土地.灵植Type];
      float 产量 = 灵植园Config.灵植产量Dic[当前土地.灵植Type];
      var 土地数值 = 灵植园Config.土地数值[当前土地.土地Type];
      if (当前土地.增产肥料 != QualityType.None)
      {
         产量 *= 1 + 灵植园Config.增产肥料数值[当前土地.增产肥料] / 100f;
      }
      if (当前土地.延时肥料 != QualityType.None)
      {
         产量 *= 1 + 灵植园Config.延时肥料数值[当前土地.延时肥料];
         经验 *= 1 + 灵植园Config.延时肥料数值[当前土地.延时肥料];
      }
      // 土地加成与肥料加成为不同乘区
      产量 *= 1 + 土地数值.增产 / 100f;
      青石 *= 1 + 土地数值.青石加成 / 100f;
      经验 *= 1 + 土地数值.经验加成 / 100f;
      青石count.text = 青石.ToString("F0");
      收获count.text = 产量.ToString("F0");
      经验count.text = 经验.ToString("F0");
      PlayerData.S.青石 += 青石;
      PlayerData.S.灵植园经验 += 经验;
      while (PlayerData.S.灵植园等级 < 100
         && PlayerData.S.灵植园经验 >= 灵植园Config.灵植园等级经验[PlayerData.S.灵植园等级])
      {
         PlayerData.S.灵植园经验 -= 灵植园Config.灵植园等级经验[PlayerData.S.灵植园等级];
         PlayerData.S.灵植园等级++;
      }
      if (当前土地.变异)
      {
         PlayerData.S.变异收获Dic[当前土地.灵植Type] += (int)产量;
         收获Image.sprite = ResourcesConfig.Get灵植变异收获Sprite(当前土地.灵植Type);
         PlayerData.S.任务完成字典[任务Type.收获一次变异灵植] = true;
         ObserverModuleManager.S.SendEvent("刷新任务栏");

      }
      else
      {
         PlayerData.S.普通收获Dic[当前土地.灵植Type] += (int)产量;
         收获Image.sprite = ResourcesConfig.Get灵植收获Sprite(当前土地.灵植Type);
         PlayerData.S.任务完成字典[任务Type.收获一次] = true;
         ObserverModuleManager.S.SendEvent("刷新任务栏");

      }
      当前土地.灵植Type = 灵植Type.None;
      当前土地.植物成长阶段Type = 植物成长阶段Type.None;
      当前土地.变异 = false;
      当前土地.当前time = 0;
      当前土地.所需time = 9999999;
      当前土地.提速肥料 = QualityType.None;
      当前土地.增产肥料 = QualityType.None;
      当前土地.延时肥料 = QualityType.None;
      当前土地.异化肥料 = QualityType.None;
      // 收获完成：这块地允许自动补种；铲除不会走这里
      当前土地.可自动种植 = true;
      SetItem();
      if (收获协程 != null) StopCoroutine(收获协程);
      收获协程 = StartCoroutine(播放收获动画());
   }

   private Coroutine 收获协程;

   private IEnumerator 播放收获动画()
   {
      收获动画.gameObject.SetActive(true);
      收获动画.Play("收获",0,0);
      // 等一帧让 Animator 进入收获状态，再按片段实际时长隐藏，避免首帧读到上一轮状态被误判为播完
      yield return null;
      float 时长 = 收获动画.GetCurrentAnimatorStateInfo(0).length;
      yield return new WaitForSeconds(时长 > 0 ? 时长 : 1f);
      收获动画.gameObject.SetActive(false);
      收获协程 = null;
   }
   private void Start()
   {
      土地Image.onClick.AddListener(() =>
      {
         土地 当前土地 = PlayerData.S.灵植土地列表[index];
         if (当前土地.土地Type == 土地Type.未解锁)
         {
            ObserverModuleManager.S.SendEvent("SendUIToast", "土地未解锁");
            return;
         }

         设置选中(true);

         var 当前选择灵植 = HeroWindowController.S.当前选择灵植;
         if (HeroWindowController.S.是否铲除)
         {
            if (当前土地.灵植Type == 灵植Type.None)
            {
               ObserverModuleManager.S.SendEvent("SendUIToast", "这块土地没有植物");
               return;
            }

            当前土地.灵植Type = 灵植Type.None;
            当前土地.植物成长阶段Type = 植物成长阶段Type.播种;
            当前土地.当前time = 0;
            当前土地.所需time = 0;
            当前土地.变异 = false;
            当前土地.提速肥料 = QualityType.None;
            当前土地.增产肥料 = QualityType.None;
            当前土地.异化肥料 = QualityType.None;
            当前土地.延时肥料 = QualityType.None;
            // 手动铲除：不允许自动补种，避免玩家刚清掉就被自动种回去
            当前土地.可自动种植 = false;
            ObserverModuleManager.S.SendEvent("SendUIToast", "铲除成功");
            GetComponentInParent<灵植园界面>().刷新土地();
            return;
         }

         if (当前选择灵植 != 灵植Type.None)
         {
            if (当前土地.灵植Type != 灵植Type.None)
            {
               ObserverModuleManager.S.SendEvent("SendUIToast", "这块土地已经种有灵植");
               return;
            }

            if (PlayerData.S.种子Dic[当前选择灵植] <= 0)
            {
               ObserverModuleManager.S.SendEvent("SendUIToast", "种子数量不足");
               HeroWindowController.S.重置选择状态();
               return;
            }

            PlayerData.S.种子Dic[当前选择灵植] -= 1;
            当前土地.灵植Type = 当前选择灵植;
            当前土地.植物成长阶段Type = 植物成长阶段Type.播种;
            当前土地.当前time = 0;
            当前土地.所需time = 灵植园Config.灵植成熟时间Dic[当前选择灵植];
            当前土地.变异 = false;
            // 手动播种同样清掉自动补种标记，收获后才会重新置位
            当前土地.可自动种植 = false;
            ObserverModuleManager.S.SendEvent("SendUIToast", "播种成功");
            PlayerData.S.任务完成字典[任务Type.种植一个灵植] = true;
            ObserverModuleManager.S.SendEvent("刷新任务栏");

            GetComponentInParent<灵植园界面>().刷新土地();
            return;
         }

         var 当前选择肥料 = HeroWindowController.S.当前选择肥料;
         if (当前选择肥料 != 肥料Type.None)
         {
            if (当前土地.灵植Type == 灵植Type.None)
            {
               ObserverModuleManager.S.SendEvent("SendUIToast", "这块土地还没有种植灵植");
               return;
            }

            if (当前土地.植物成长阶段Type != 植物成长阶段Type.播种)
            {
               ObserverModuleManager.S.SendEvent("SendUIToast", "只能在播种阶段施肥");
               return;
            }

            bool 已施肥 = false;
            switch (当前选择肥料)
            {
               case 肥料Type.提速: 已施肥 = 当前土地.提速肥料 != QualityType.None; break;
               case 肥料Type.增产: 已施肥 = 当前土地.增产肥料 != QualityType.None; break;
               case 肥料Type.异化: 已施肥 = 当前土地.异化肥料 != QualityType.None; break;
               case 肥料Type.延时: 已施肥 = 当前土地.延时肥料 != QualityType.None; break;
            }

            if (已施肥)
            {
               ObserverModuleManager.S.SendEvent("SendUIToast", "这块土地已经施过" + 灵植园Config.多语言肥料名[当前选择肥料] + "了");
               return;
            }

            var 品质 = HeroWindowController.S.当前选择肥料品质;
            if (PlayerData.S.Get肥料数量(当前选择肥料, 品质) <= 0)
            {
               ObserverModuleManager.S.SendEvent("SendUIToast", "肥料数量不足");
               HeroWindowController.S.重置选择状态();
               return;
            }

            PlayerData.S.Set肥料数量(当前选择肥料, 品质, PlayerData.S.Get肥料数量(当前选择肥料, 品质) - 1);
            switch (当前选择肥料)
            {
               case 肥料Type.提速: 当前土地.提速肥料 = 品质; break;
               case 肥料Type.增产: 当前土地.增产肥料 = 品质; break;
               case 肥料Type.异化: 当前土地.异化肥料 = 品质; break;
               case 肥料Type.延时: 当前土地.延时肥料 = 品质; 当前土地.所需time *= 1 + 灵植园Config.延时肥料数值[品质]; break;
            }

            ObserverModuleManager.S.SendEvent("SendUIToast", "施肥成功");
            PlayerData.S.任务完成字典[任务Type.施一次肥] = true;
            ObserverModuleManager.S.SendEvent("刷新任务栏");

            GetComponentInParent<灵植园界面>().刷新土地();
            return;
         }

         // 没有选择种子/肥料/铲除时，点击土地打开土地属性与升级窗口
         var 界面 = GetComponentInParent<灵植园界面>();
         if (界面 != null && 界面.土地窗口 != null)
         {
            界面.土地窗口.打开(index);
            return;
         }

         ObserverModuleManager.S.SendEvent("SendUIToast", "请先选择种子或肥料");
      });
   }

   /// <summary>同一时间只保留一块地显示选中框</summary>
   public void 设置选中(bool 值)
   {
      if (已选中 == 值) return;
      if (值 && 选中地块 != null && 选中地块 != this) 选中地块.设置选中(false);
      已选中 = 值;
      if (值) 选中地块 = this;
      else if (选中地块 == this) 选中地块 = null;
      if (交互 != null) 交互.刷新();
   }

   public static void 清除选中()
   {
      var 旧 = 选中地块;
      选中地块 = null;
      if (旧 != null)
      {
         旧.已选中 = false;
         if (旧.交互 != null) 旧.交互.刷新();
      }
   }

   public void SetItem()
   {
      进度条canvas.sortingOrder = (int)(进度条canvas.gameObject.transform.position.y * -10)+16000;
      canvas.sortingOrder = (int)(transform.position.y * -10)+15000;
      收获动画.gameObject.SetActive(false);
      土地Image.image.alphaHitTestMinimumThreshold = 0.3f;
      土地 土地 = PlayerData.S.灵植土地列表[index];
      if (土地.灵植Type != 灵植Type.None)
      {
         name.text = 灵植园Config.多语言灵植名[土地.灵植Type];
         name.colorGradientPreset=ResourcesConfig.Get品质TMP(灵植园Config.灵植品质Dic[土地.灵植Type]);
      }
      if (土地.土地Type == 土地Type.未解锁)
      {
         土地Image.image.sprite = ResourcesConfig.土地禁用;
         植物.gameObject.SetActive(false);
         进度条.gameObject.SetActive(false);
         肥料List.SetActive(false);
         if (锁 != null) 锁.SetActive(true);
      }
      else
      {
         if (锁 != null) 锁.SetActive(false);
         成熟icon.gameObject.SetActive(土地.植物成长阶段Type==植物成长阶段Type.成熟);
         进度条imamg.sprite = 土地.植物成长阶段Type == 植物成长阶段Type.成熟
            ? 灵植园新图.成熟进度
            : 灵植园新图.生长进度;
         进度条imamg.fillAmount = 土地.当前time / 土地.所需time;
         进度Count.text = (土地.当前time / 土地.所需time * 100f).ToString("F1")+"%";
         肥料List.SetActive(true);
         提速.gameObject.SetActive(土地.提速肥料!=QualityType.None);
         增产.gameObject.SetActive(土地.增产肥料!=QualityType.None);
         异化.gameObject.SetActive(土地.异化肥料!=QualityType.None);
         延时.gameObject.SetActive(土地.延时肥料!=QualityType.None);

         提速.sprite = ResourcesConfig.Get肥料Icon(肥料Type.提速, 土地.提速肥料);
         延时.sprite = ResourcesConfig.Get肥料Icon(肥料Type.延时, 土地.延时肥料);
         增产.sprite = ResourcesConfig.Get肥料Icon(肥料Type.增产, 土地.增产肥料);
         异化.sprite = ResourcesConfig.Get肥料Icon(肥料Type.异化, 土地.异化肥料);

         土地Image.image.sprite = ResourcesConfig.Get土地Sprite(土地.土地Type);
         if (土地.灵植Type == 灵植Type.None)
         {
            植物.gameObject.SetActive(false);
            进度条.gameObject.SetActive(false);
         }
         else
         {
            品质.colorGradientPreset = ResourcesConfig.Get品质TMP(灵植园Config.灵植品质Dic[土地.灵植Type]);
            植物.gameObject.SetActive(true);
            进度条.gameObject.SetActive(true);
            switch (灵植园Config.灵植品质Dic[土地.灵植Type])
            {
               case QualityType.黄品:
                  品质.text = "黄";
                  break;
               case QualityType.玄品:
                  品质.text = "玄";
                  break;
               case QualityType.地品:
                  品质.text = "地";
                  break;
               case QualityType.天品:
                  品质.text = "天";
                  break;
               case QualityType.宇品:
                  品质.text = "宇";
                  break;
               case QualityType.宙品:
                  品质.text = "宙";
                  break;
               case QualityType.洪品:
                  品质.text = "洪";
                  break;
               case QualityType.荒品:
                  品质.text = "荒";
                  break;
            }
            switch (土地.植物成长阶段Type)
            {
               case 植物成长阶段Type.播种:
                  幼苗.gameObject.SetActive(true);
                  成熟.gameObject.SetActive(false);
                  变异.gameObject.SetActive(false);
                  幼苗.sprite = ResourcesConfig.播种;
                  break;
               case 植物成长阶段Type.幼苗:
                  幼苗.gameObject.SetActive(true);
                  成熟.gameObject.SetActive(false);
                  变异.gameObject.SetActive(false);
                  幼苗.sprite = ResourcesConfig.Get灵植幼苗Sprite(土地.灵植Type);
                  break;
               case 植物成长阶段Type.成长:
                  幼苗.gameObject.SetActive(false);
                  成熟.gameObject.SetActive(true);
                  变异.gameObject.SetActive(false);
                  成熟.sprite = ResourcesConfig.Get灵植成长Sprite(土地.灵植Type);
                  break;
               case 植物成长阶段Type.成熟:
                  幼苗.gameObject.SetActive(false);
                  if (土地.变异)
                  {
                     成熟.gameObject.SetActive(false);
                     变异.gameObject.SetActive(true);
                     变异.sprite = ResourcesConfig.Get灵植变异Sprite(土地.灵植Type);
                  }
                  else
                  {
                     成熟.gameObject.SetActive(true);
                     变异.gameObject.SetActive(false);
                     成熟.sprite = ResourcesConfig.Get灵植成熟Sprite(土地.灵植Type);
                  }
                  
                  break;
            }
         }
      }
      if (交互 != null) 交互.刷新();
   }
}
