using System;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>聚贤阁招募概率弹窗：按当前聚贤阁等级概率表动态生成品质行，可切换普通/高级招募</summary>
public class 招募概率弹窗 : MonoBehaviour
{
   public Button 关闭按钮;
   public Button maskButton;
   public Button 普通招募按钮;
   public Button 高级招募按钮;
   public GameObject 普通选中底;
   public GameObject 高级选中底;
   public TextMeshProUGUI 普通文字;
   public TextMeshProUGUI 高级文字;
   public RectTransform 概率列表;
   public TextMeshProUGUI 等级;
   [NonSerialized] public bool IsGaoJi = false;

   /// <summary>行高与首行位置来自美术切图：首行中心 y=173，行距 78</summary>
   private const float 行高 = 78f;

   /// <summary>切换按钮选中/常态的文字颜色，取自美术预览</summary>
   private static readonly Color 选中文字色 = new Color32(0xFF, 0xF7, 0xDF, 0xFF);
   private static readonly Color 未选中文字色 = new Color32(0x25, 0x48, 0x3D, 0xFF);

   private void OnEnable()
   {
      Show();
   }

   private void Start()
   {
      if (关闭按钮 != null) 关闭按钮.onClick.AddListener(关闭);
      if (maskButton != null) maskButton.onClick.AddListener(关闭);
      if (普通招募按钮 != null)
      {
         普通招募按钮.onClick.AddListener(() =>
         {
            if (IsGaoJi)
            {
               IsGaoJi = false;
               ObserverModuleManager.S.SendEvent("播放音效", 音效Type.Toggle);
            }
            Show();
         });
      }
      if (高级招募按钮 != null)
      {
         高级招募按钮.onClick.AddListener(() =>
         {
            if (!IsGaoJi)
            {
               IsGaoJi = true;
               ObserverModuleManager.S.SendEvent("播放音效", 音效Type.Toggle);
            }
            Show();
         });
      }
      ObserverModuleManager.S.RegisterEvent("切换语言", 刷新语言);
   }

   private void OnDestroy()
   {
      ObserverModuleManager.S.UnRegisterEvent("切换语言", 刷新语言);
   }

   private void 关闭()
   {
      gameObject.SetActive(false);
   }

   private void 刷新语言(object[] obj)
   {
      Show();
   }

   public void Show()
   {
      if (概率列表 == null) return;
      for (int i = 概率列表.childCount - 1; i >= 0; i--)
      {
         Destroy(概率列表.GetChild(i).gameObject);
      }

      var 配置 = 取聚贤阁配置();
      if (配置 == null) return;

      if (等级 != null) 等级.text = 配置.等级.ToString();
      if (普通选中底 != null) 普通选中底.SetActive(!IsGaoJi);
      if (高级选中底 != null) 高级选中底.SetActive(IsGaoJi);
      if (普通文字 != null) 普通文字.color = IsGaoJi ? 未选中文字色 : 选中文字色;
      if (高级文字 != null) 高级文字.color = IsGaoJi ? 选中文字色 : 未选中文字色;

      List<float> 概率表 = IsGaoJi ? 配置.高级招募概率 : 配置.普通招募概率;
      if (概率表 == null) return;

      int 行数 = 0;
      for (int i = 0; i < 概率表.Count; i++)
      {
         if (概率表[i] <= 0) continue;
         QualityType 品质 = (QualityType)(i + 1);
         if (!PropConfig.QualityNameDic.ContainsKey(品质)) continue;

         var 行对象 = Instantiate(Resources.Load<GameObject>("Prefabs/Window/招募概率行"), 概率列表);
         var 行 = 行对象.GetComponent<招募概率行>();
         if (行 == null) continue;
         var 行Rect = 行.transform as RectTransform;
         行Rect.anchoredPosition = new Vector2(0f, -行数 * 行高);
         行Rect.SetSiblingIndex(行数);
         行.SetItem(品质, 概率表[i]);
         行数++;
      }
   }

   private 聚贤阁配置 取聚贤阁配置()
   {
      if (!PlayerData.S.建筑等级Dic.TryGetValue(建筑Type.聚贤阁, out int 等级值)) return null;
      return 道场Config.聚贤阁配置.TryGetValue(等级值, out var 配置) ? 配置 : null;
   }
}
