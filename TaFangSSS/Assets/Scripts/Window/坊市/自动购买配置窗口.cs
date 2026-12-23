using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 自动购买配置窗口 : MonoBehaviour
{
  /// <summary>一个购买分类页签：常态/选中底图 + 常态/选中文字</summary>
  [Serializable]
  public class 分类页签
  {
    public Button 按钮;
    public GameObject 底常态;
    public GameObject 底选中;
    public GameObject 字暗;
    public GameObject 字亮;
  }

  public 分类页签[] 页签 = new 分类页签[0];

  public Button maskButton;
  public Button 关闭Button;
  public Button 取消Button;
  public Button 保存Button;
  public Button 全选Button;
  public GameObject 全选勾常态;
  public GameObject 全选勾选中;

  public TextMeshProUGUI 已选数量;
  public TextMeshProUGUI 已选总数;

  public GameObject 法器表格;
  public GameObject 物品列表;
  public GameObject[] 行分隔线 = new GameObject[0];

  public RectTransform content;

  private int 显示类型 = 1;//1法器,2丹药,3丹方,4仙石

  private readonly List<坊市自动购买Item> 当前列表 = new List<坊市自动购买Item>();

  // 法器表格：5 行（职业）× 4 列（部位）
  private static readonly Vector2 法器首格 = new Vector2(271f, 256f);
  private const float 法器列宽 = 181.5f;
  private const float 法器行高 = 61f;
  private const int 法器列数 = 4;

  // 丹药/丹方/仙石列表：4 列流式排布
  private static readonly Vector2 列表首格 = new Vector2(64f, 214f);
  private const float 列表列宽 = 218f;
  private const float 列表行高 = 67f;
  private const int 列表列数 = 4;
  private const float 列表名称宽 = 100f;
  private const float 列表开关留边 = 32f;

  public void SetButton()
  {
    for (int i = 0; i < 页签.Length; i++)
    {
      if (页签[i] == null) continue;
      bool 选中 = i == 显示类型 - 1;
      if (页签[i].底常态 != null) 页签[i].底常态.SetActive(!选中);
      if (页签[i].底选中 != null) 页签[i].底选中.SetActive(选中);
      if (页签[i].字暗 != null) 页签[i].字暗.SetActive(!选中);
      if (页签[i].字亮 != null) 页签[i].字亮.SetActive(选中);
    }
  }

  public void Show法器()
  {
    清空列表();

    foreach (法器Type type in Enum.GetValues(typeof(法器Type)))
    {
      if (type == 法器Type.None) continue;
      var 配置Item = 创建Item();
      配置Item.法器Type = type;
      配置Item.SetItem();
      当前列表.Add(配置Item);
    }
  }

  public void Show仙石()
  {
    清空列表();

    // 仙石品质由阶数固定映射，自动购买只按仙石类型勾选（与法器一致）
    foreach (var 仙石 in 仙石Config.仙石名Dic)
    {
      if (仙石.Key == 仙石Type.None) continue;
      var 配置Item = 创建Item();
      配置Item.仙石Type = 仙石.Key;
      配置Item.SetItem();
      当前列表.Add(配置Item);
    }
  }

  public void Show丹药()
  {
    清空列表();

    foreach (var 丹药 in 丹药Config.丹药名Dic)
    {
      if (丹药.Key == 丹药Type.None) continue;
      var 配置Item = 创建Item();
      配置Item.丹药Type = 丹药.Key;
      配置Item.SetItem();
      当前列表.Add(配置Item);
    }
  }

  public void Show丹方()
  {
    清空列表();

    foreach (var 丹方 in 丹药Config.丹方名Dic)
    {
      if (丹方.Key == 丹药Type.None) continue;
      var 配置Item = 创建Item();
      配置Item.丹方Type = 丹方.Key;
      配置Item.SetItem();
      当前列表.Add(配置Item);
    }
  }

  private 坊市自动购买Item 创建Item()
  {
    var 预制体 = Resources.Load<GameObject>("Prefabs/Window/坊市/坊市自动购买Item");
    var item = Instantiate(预制体, content).GetComponent<坊市自动购买Item>();
    item.所属窗口 = this;
    return item;
  }

  private void 清空列表()
  {
    foreach (Transform item in content)
    {
      Destroy(item.gameObject);
    }
    当前列表.Clear();
  }

  /// <summary>按分类排版：法器是固定表格，其余分类是名称 + 开关的流式列表</summary>
  private void 排布()
  {
    bool 法器表 = 显示类型 == 1;
    int 列数 = 法器表 ? 法器列数 : 列表列数;

    for (int i = 0; i < 当前列表.Count; i++)
    {
      int 列 = i % 列数;
      int 行 = i / 列数;
      var rt = (RectTransform)当前列表[i].transform;

      if (法器表)
      {
        rt.anchoredPosition = new Vector2(
          法器首格.x + 列 * 法器列宽,
          -(法器首格.y + 行 * 法器行高));
        当前列表[i].设置布局(false, 0f, 58f, 28f);
      }
      else
      {
        rt.anchoredPosition = new Vector2(
          列表首格.x + 列 * 列表列宽,
          -(列表首格.y + 行 * 列表行高));
        当前列表[i].设置布局(true, 列表列宽 - 58f - 列表开关留边, 列表列宽, 列表行高);
      }
    }

    int 行数 = 当前列表.Count == 0 ? 0 : Mathf.CeilToInt(当前列表.Count / (float)列数);
    for (int i = 0; i < 行分隔线.Length; i++)
    {
      if (行分隔线[i] != null) 行分隔线[i].SetActive(!法器表 && i < 行数 - 1);
    }

    if (法器表格 != null) 法器表格.SetActive(法器表);
    if (物品列表 != null) 物品列表.SetActive(!法器表);
  }

  public void 刷新选中数量()
  {
    int 已选 = 0;
    for (int i = 0; i < 当前列表.Count; i++)
    {
      if (当前列表[i].当前状态()) 已选++;
    }

    if (已选数量 != null) 已选数量.text = 已选.ToString();
    if (已选总数 != null) 已选总数.text = "/ " + 当前列表.Count;

    bool 全选 = 当前列表.Count > 0 && 已选 == 当前列表.Count;
    if (全选勾常态 != null) 全选勾常态.SetActive(!全选);
    if (全选勾选中 != null) 全选勾选中.SetActive(全选);
  }

  public void 切换全选()
  {
    bool 全选 = 当前列表.Count > 0;
    for (int i = 0; i < 当前列表.Count; i++)
    {
      if (!当前列表[i].当前状态()) 全选 = false;
    }

    for (int i = 0; i < 当前列表.Count; i++)
    {
      当前列表[i].设置勾选(!全选);
    }
    刷新选中数量();
  }

  public void Show()
  {
    switch (显示类型)
    {
      case 1:
        Show法器();
        break;
      case 2:
        Show丹药();
        break;
      case 3:
        Show丹方();
        break;
      case 4:
        Show仙石();
        break;
    }

    排布();
    SetButton();
    刷新选中数量();
  }

  private void 关闭()
  {
    gameObject.SetActive(false);
  }

  private void 切分类(int 类型)
  {
    if (显示类型 == 类型) return;
    显示类型 = 类型;
    Show();
  }

  private void OnEnable()
  {
    Show();
  }

  private void Start()
  {
    for (int i = 0; i < 页签.Length; i++)
    {
      if (页签[i] == null || 页签[i].按钮 == null) continue;
      int 类型 = i + 1;
      页签[i].按钮.onClick.AddListener(() => 切分类(类型));
    }

    if (maskButton != null) maskButton.onClick.AddListener(关闭);
    if (关闭Button != null) 关闭Button.onClick.AddListener(关闭);
    if (取消Button != null) 取消Button.onClick.AddListener(关闭);
    if (保存Button != null) 保存Button.onClick.AddListener(关闭);
    if (全选Button != null) 全选Button.onClick.AddListener(切换全选);
  }
}
