using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WindowController : XSingleton<WindowController>
{
   [NonSerialized]public GameObject MainWindow;
   [NonSerialized]public GameObject 招募Window;
   [NonSerialized]public GameObject 英雄Window;
   [NonSerialized]public GameObject 储物袋Window;
   [NonSerialized]public GameObject 道宝Window;
   [NonSerialized]public GameObject 城墙Window;
   [NonSerialized]public GameObject 炼器Window;
   [NonSerialized]public GameObject 炼丹Window;
   [NonSerialized]public GameObject 领主府Window;
   [NonSerialized]public GameObject 灵兽坊Window;
   [NonSerialized]public GameObject 灵植园Window;
   [NonSerialized]public GameObject 仙女阁Window;
   [NonSerialized]public GameObject 赌坊Window;
   [NonSerialized]public GameObject 悟道崖Window;
   [NonSerialized]public GameObject 任务Window;
   [NonSerialized]public GameObject 灵矿场Window;
   [NonSerialized]public GameObject 排行榜Window;
   private void Awake()
   {
      base.Awake();
      Init();
   }

   public void Init()
   {
      MainWindow=Instantiate(Resources.Load<GameObject>("Prefabs/Window/MainWindow"));
      // 主界面加载后字体资源已就位，先做一次图集体检+保护，避免后续被卸载或补字报错
      字体图集修复.检查并修复();
      // 仅在主场景（UIScene）默认显示主界面；开始界面等其它场景若意外触发单例创建，
      // 不自动弹出主界面 HUD，避免覆盖开始界面。
      MainWindow.SetActive(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "UIScene");
   }

   /// <summary>
   /// 显示窗口并强制刷新 UGUI 全局画布排序。
   /// additive 双场景并存/SetActive 切换后，Overlay Canvas 的全局排序缓存可能不重建
   /// （Game视图层级错误、Scene视图正常，手动改一次任意 Canvas.sortingOrder 即恢复）。
   /// </summary>
   public void 打开窗口(GameObject window)
   {
      // 打开前先确保 TMP 图集健康，否则 OnEnable 里的 ForceUpdateCanvases 补字会抛 MissingReferenceException
      字体图集修复.检查并修复();
      // 先激活，再延迟刷新：窗口未激活时其 Canvas 不在全局排序列表里，改了也没用
      window.SetActive(true);
      强制刷新画布排序(window);
   }

   public void 打开排行榜()
   {
      if (排行榜Window == null)
      {
         排行榜Window = Instantiate(Resources.Load<GameObject>("Prefabs/Window/排行榜界面"));
      }
      打开窗口(排行榜Window);
   }

   /// <summary>
   /// 强制 UGUI 重建全局画布排序。
   /// additive 双场景并存/SetActive 切换后，Overlay Canvas 的全局排序缓存可能不重建
   /// （Game视图层级错误、Scene视图正常）。
   /// 用 Canvas.ForceUpdateCanvases() 替代之前的 +1/-1 协程 hack：
   /// +1/-1 会永久改变 sortingOrder 属性值（快照恢复依赖两帧间无其他协程并发改值，
   /// 并发时恢复的是旧快照，累积偏移），ForceUpdateCanvases() 只更新 UGUI 内部
   /// 渲染排序缓存，不碰任何 Canvas.sortingOrder 属性，从根上消除偏移风险。
   /// </summary>
   public static void 强制刷新画布排序(GameObject window)
   {
      if (window == null) return;
      // 先激活再等一帧：窗口未激活时其 Canvas 不在 UGUI 全局列表里，ForceUpdate 无效
      S.StartCoroutine(延迟ForceUpdate());
   }

   private static IEnumerator 延迟ForceUpdate()
   {
      // 等一帧：让本帧 SetActive/Instantiate 的 Canvas 完成 UGUI 注册
      yield return null;
      Canvas.ForceUpdateCanvases();  // 官方 API，强制所有 Canvas 重新计算渲染排序
   }
}
