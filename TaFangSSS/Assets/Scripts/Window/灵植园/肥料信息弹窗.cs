using System;
using System.Collections.Generic;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 肥料信息弹窗：悬停肥料时展示图标、名称、类型、效果描述与效果数值。
/// 版式与作物/种子弹窗一致（标签行 + 动态高度）。
/// </summary>
public class 肥料信息弹窗 : MonoBehaviour
{
    public Image 图标;
    public TextMeshProUGUI 名称;
    public TextMeshProUGUI 类型;
    public TextMeshProUGUI 描述;

    public RectTransform 分隔线;
    public RectTransform 行区;
    public RectTransform 行模板;

    public TextMeshProUGUI tip1;
    public TextMeshProUGUI tip2;

    [NonSerialized] public 肥料Type 肥料Tyep;
    [NonSerialized] public QualityType QualityType;

    private readonly List<(string 标签, string 数值)> 行数据 = new List<(string, string)>();

    public void 打开(肥料Type type, QualityType quality)
    {
        肥料Tyep = type;
        QualityType = quality;
        gameObject.SetActive(true);
        SetItem();
    }

    private void OnEnable()
    {
        if (肥料Tyep != 肥料Type.None) SetItem();
    }

    public void SetItem()
    {
        图标.sprite = ResourcesConfig.Get肥料Icon(肥料Tyep, QualityType);
        名称.text = 多语言Config.Get多语言品质(QualityType) + 灵植园Config.多语言肥料名[肥料Tyep];
        名称.colorGradientPreset = ResourcesConfig.Get品质TMP(QualityType);
        类型.text = 多语言Config.Get多语言(191);

        获取多语言效果文本(肥料Tyep, QualityType, out string 效果描述, out string 数值文本);
        描述.text = 效果描述;

        tip1.text = 多语言Config.Get多语言(949);
        tip2.text = "";

        行数据.Clear();
        行数据.Add((多语言Config.Get多语言(947), 数值文本));

        信息弹窗排版.排版((RectTransform)transform, 描述, 分隔线, 行区, 行模板, 行数据);
    }

    private static string 取多语言(语言Key key)
    {
        if (key == null) return "";
        switch (PlayerData.S.当前语言)
        {
            case 语言Type.繁体中文: return key.繁体中文;
            case 语言Type.英文: return key.英文;
            case 语言Type.日文: return key.日文;
            case 语言Type.韩文: return key.韩文;
            case 语言Type.泰文: return key.泰文;
            default: return key.简体中文;
        }
    }

    private static readonly 语言Key 描述_提速 = new 语言Key(){ 简体中文="提升生长速度", 繁体中文="提升生長速度", 英文="Growth Speed", 日文="成長速度上昇", 韩文="성장 속도 증가", 泰文="ความเร็วโต" };
    private static readonly 语言Key 描述_增产 = new 语言Key(){ 简体中文="增加产量", 繁体中文="增加產量", 英文="Yield Up", 日文="産量増加", 韩文="생산량 증가", 泰文="ผลผลิต" };
    private static readonly 语言Key 描述_异化 = new 语言Key(){ 简体中文="提高变异概率", 繁体中文="提高變異概率", 英文="Mutation Rate", 日文="変異確率上昇", 韩文="변이 확률 증가", 泰文="กลายพันธุ์" };
    private static readonly 语言Key 描述_延时 = new 语言Key(){ 简体中文="延长成熟时间并增加产量和经验", 繁体中文="延長成熟時間並增加產量和經驗", 英文="Extend ripening time, raise yield and EXP", 日文="成熟時間を延長し、産量と経験値を増加", 韩文="성숙 시간 연장, 생산량과 경험치 증가", 泰文="ยืดเวลาสุกและเพิ่มผลผลิตกับประสบการณ์" };
    private static readonly 语言Key 描述_无 = new 语言Key(){ 简体中文="无", 繁体中文="無", 英文="None", 日文="なし", 韩文="없음", 泰文="ไม่มี" };
    private static readonly 语言Key 文本_倍 = new 语言Key(){ 简体中文="倍", 繁体中文="倍", 英文="", 日文="倍", 韩文="배", 泰文="เท่า" };

    /// <summary>肥料效果文本：中文与原实现逐字一致，其他语言仅描述不同，数值格式保持一致。</summary>
    private static void 获取多语言效果文本(肥料Type type, QualityType quality, out string 效果描述, out string 数值文本)
    {
        switch (type)
        {
            case 肥料Type.提速:
                效果描述 = 取多语言(描述_提速);
                数值文本 = $"+{灵植园Config.提速肥料数值[quality]:0.##}%";
                break;
            case 肥料Type.增产:
                效果描述 = 取多语言(描述_增产);
                数值文本 = $"+{灵植园Config.增产肥料数值[quality]:0.##}%";
                break;
            case 肥料Type.异化:
                效果描述 = 取多语言(描述_异化);
                数值文本 = $"+{灵植园Config.异化肥料数值[quality]:0.##}%";
                break;
            case 肥料Type.延时:
                float v = 灵植园Config.延时肥料数值[quality];
                效果描述 = 取多语言(描述_延时);
                数值文本 = $"X{1 + v:0.##}{取多语言(文本_倍)}";
                break;
            default:
                效果描述 = 取多语言(描述_无);
                数值文本 = "";
                break;
        }
    }
}
