using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 装备信息弹窗中的单条属性行：名称 / 数值 / 无暇标记 / 进度条 / 区间下限与上限
public class 装备属性Item : MonoBehaviour
{
    public TextMeshProUGUI name;
    public TextMeshProUGUI count;
    public TextMeshProUGUI 无暇;
    public Image 进度条;
    public TextMeshProUGUI 进度百分比;
    public TextMeshProUGUI 左值;
    public TextMeshProUGUI 右值;


    public void SetItem(string 属性名, float 数值, bool 是否无暇, float 下限, float 上限, QualityType Quality)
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
    }
}
