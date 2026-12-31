using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 装备信息弹窗中的单条属性行：名称 / 数值 / 无暇标记 / 进度条 / 区间下限与上限 / 与对比装备的差值
public class 装备属性Item : MonoBehaviour
{
    public TextMeshProUGUI name;
    public TextMeshProUGUI count;
    public TextMeshProUGUI 无暇;
    public Image 差值底;
    public TextMeshProUGUI 差值;
    public Image 进度条;
    public TextMeshProUGUI 进度百分比;
    public TextMeshProUGUI 左值;
    public TextMeshProUGUI 右值;


    public void SetItem(string 属性名, float 数值, bool 是否无暇, float 下限, float 上限, QualityType Quality, float? 对比值 = null)
    {
        if (name != null) name.text = 属性名;
        if (count != null) count.text = PlayerData.S.格式化数字(数值);
        if (无暇 != null)
        {
            无暇.gameObject.SetActive(是否无暇);
            无暇.colorGradientPreset = ResourcesConfig.Get品质TMP(Quality);
        }

        // 进度按「当前值落在区间内的位置」计算，下限即该品质的基础值
        float 比例 = 上限 <= 下限 ? 0f : Mathf.Clamp01((数值 - 下限) / (上限 - 下限));
        if (进度条 != null) 进度条.fillAmount = 比例;
        if (进度百分比 != null) 进度百分比.text = (int)(比例 * 100f) + "%";
        if (左值 != null) 左值.text = PlayerData.S.格式化数字(下限);
        if (右值 != null) 右值.text = PlayerData.S.格式化数字(上限);
        Set差值(数值, 对比值);
    }

    // 对比栏才传入对比值：大于＝绿色↑，小于＝红色↓，相等＝灰色持平
    private void Set差值(float 数值, float? 对比值)
    {
        if (差值 == null) return;
        if (!对比值.HasValue)
        {
            隐藏差值();
            return;
        }

        float 差 = 数值 - 对比值.Value;
        if (Mathf.Approximately(差, 0f)) Set差值显示(多语言Config.Get多语言(932), 0);
        else if (差 > 0f) Set差值显示("↑" + PlayerData.S.格式化数字(差), 1);
        else Set差值显示("↓" + PlayerData.S.格式化数字(-差), -1);
    }

    /// <summary>差值标记：1＝提升（绿底绿字）、0＝持平（灰字无底）、-1＝下降（红底红字）。</summary>
    public void Set差值显示(string 文本, int 方向)
    {
        float x = 126f;
        if (无暇 != null && 无暇.gameObject.activeSelf)
            x = 无暇.rectTransform.anchoredPosition.x + 无暇.rectTransform.sizeDelta.x + 4f;

        if (差值 != null)
        {
            差值.gameObject.SetActive(true);
            差值.text = 文本;
            差值.color = 方向 > 0
                ? new Color(0.24f, 0.48f, 0.3f)
                : 方向 < 0 ? new Color(0.66f, 0.28f, 0.22f) : new Color(0.54f, 0.57f, 0.52f);
            差值.rectTransform.anchoredPosition = new Vector2(x, 差值.rectTransform.anchoredPosition.y);
        }
        if (差值底 != null)
        {
            差值底.gameObject.SetActive(方向 != 0);
            差值底.color = 方向 > 0
                ? new Color(0.86f, 0.91f, 0.83f, 0.95f)
                : new Color(0.94f, 0.85f, 0.82f, 0.95f);
            差值底.rectTransform.anchoredPosition = new Vector2(x, 差值底.rectTransform.anchoredPosition.y);
        }
    }

    public void 隐藏差值()
    {
        if (差值 != null) 差值.gameObject.SetActive(false);
        if (差值底 != null) 差值底.gameObject.SetActive(false);
    }
}
