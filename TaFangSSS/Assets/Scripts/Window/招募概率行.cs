using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>招募概率弹窗中的一行：品质标签底 + 品质名 + 元神名 + 概率数值（分割线与菱形纹由预制体自带）</summary>
public class 招募概率行 : MonoBehaviour
{
   public Image 标签底;
   public TextMeshProUGUI 品质文字;
   public TextMeshProUGUI 名称;
   public TextMeshProUGUI 数值;
   public TextMeshProUGUI 百分号;

   public void SetItem(QualityType qualityType, float count)
   {
      标签底.sprite = ResourcesConfig.Get标签背景(qualityType);
      品质文字.text = PropConfig.多语言QualityNameDic[qualityType];
      名称.text = PropConfig.多语言QualityNameDic[qualityType] + 多语言Config.Get多语言(532);
      数值.text = count.ToString("F1");
      百分号.text = "%";
   }
}

