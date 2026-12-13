using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class 人物属性弹窗 : MonoBehaviour
{
    public Button maskButton;
    public Button ExitButton;
    public TextMeshProUGUI 攻击力;
    public TextMeshProUGUI 暴击率;
    public TextMeshProUGUI 暴击伤害;
    public TextMeshProUGUI 冷却缩减;
    public TextMeshProUGUI 战士;
    public TextMeshProUGUI 射手;
    public TextMeshProUGUI 法师;
    public TextMeshProUGUI 控制;
    public TextMeshProUGUI 物理;
    public TextMeshProUGUI 火焰;
    public TextMeshProUGUI 冰霜;
    public TextMeshProUGUI 雷电;
    public TextMeshProUGUI 黑暗;
    public TextMeshProUGUI 普通怪;
    public TextMeshProUGUI 精英怪;
    public TextMeshProUGUI 首领怪;
    public TextMeshProUGUI 最终伤害;
    public TextMeshProUGUI 伤害减免;
    public TextMeshProUGUI 灵气;
    public TextMeshProUGUI 功德;
    public TextMeshProUGUI 寻宝;

    private void OnEnable()
    {
        Show属性();
    }

    private void Awake()
    {
        maskButton.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });
        ExitButton.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });
    }

    public void Show属性()
    {
        var 属性 = 属性config.总属性;
        攻击力.text = PlayerData.S.格式化数字(属性.总攻击力);
        暴击率.text = 格式百分比(属性.暴击率 * 100f);
        暴击伤害.text = 格式百分比(200 + 属性config.Get英雄暴击伤害增幅());
        冷却缩减.text = 格式百分比(属性.英雄冷却缩减 * 100f);
        战士.text = 格式百分比(属性.战士增幅 * 100f - 100);
        射手.text = 格式百分比(属性.射手增幅 * 100f - 100);
        法师.text = 格式百分比(属性.法师增幅 * 100f - 100);
        控制.text = 格式百分比(属性.控制增幅 * 100f - 100);
        物理.text = 格式百分比(属性.物理伤害增幅 * 100f - 100);
        火焰.text = 格式百分比(属性.火焰伤害增幅 * 100f - 100);
        冰霜.text = 格式百分比(属性.冰霜伤害增幅 * 100f - 100);
        雷电.text = 格式百分比(属性.雷电伤害增幅 * 100f - 100);
        黑暗.text = 格式百分比(属性.黑暗伤害增幅 * 100f - 100);
        普通怪.text = 格式百分比(属性.普通怪伤害增幅 * 100f - 100);
        精英怪.text = 格式百分比(属性.精英怪伤害增幅 * 100f - 100);
        首领怪.text = 格式百分比(属性.首领伤害增幅 * 100f - 100);
        伤害减免.text = 格式百分比(属性.伤害减免 * 100f);
        最终伤害.text = 格式百分比(属性.最终伤害增幅 * 100f - 100);
        灵气.text = 属性config.灵植总属性.灵气增幅.ToString("F1") + "%";
        功德.text = (道宝Config.羁绊功德 + 属性config.灵植总属性.功德增幅).ToString("F1") + "%";
        寻宝.text = 道宝Config.羁绊寻宝速度 + "%";
    }

    /// <summary>
    /// 百分比显示：全程用 double 传递并交给 格式化数字，
    /// 避免 Mathf.RoundToInt 在 倍率×100 超过 int 范围(约±21亿)时溢出成 int.MinValue(-2147483648)。
    /// 大数自动带 万/亿 单位，与 攻击力 显示口径一致。
    /// </summary>
    private string 格式百分比(double 值)
    {
        return PlayerData.S.格式化数字(Math.Round(值, MidpointRounding.AwayFromZero)) + "%";
    }
}
