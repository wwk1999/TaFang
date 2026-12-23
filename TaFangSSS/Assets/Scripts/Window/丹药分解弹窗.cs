using System.Collections.Generic;
using System.Linq;
using Config;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 丹药分解弹窗：只按品质筛选分解丹药（丹药无阶数概念），
/// 品质勾选状态按 分解类型.丹药 独立存档。
/// </summary>
public class 丹药分解弹窗 : MonoBehaviour
{
    public Toggle 黄Toggle;
    public Toggle 玄Toggle;
    public Toggle 地Toggle;
    public Toggle 天Toggle;
    public Toggle 宇Toggle;
    public Toggle 宙Toggle;
    public Toggle 洪Toggle;
    public Toggle 荒Toggle;
    // 阶数筛选：索引0~8对应1~9阶（丹药最高9阶）；全部不勾表示不限制阶数
    public Toggle[] 阶数Toggles = new Toggle[16];
    private readonly bool[] 阶数选中 = new bool[16];
    public Button 分解Button;
    public Button maskButton;
    public Button 关闭Button;

    private bool 黄 = false;
    private bool 玄 = false;
    private bool 地 = false;
    private bool 天 = false;
    private bool 宇 = false;
    private bool 宙 = false;
    private bool 洪 = false;
    private bool 荒 = false;

    public void SetToggle()
    {
        黄Toggle.isOn = 黄;
        玄Toggle.isOn = 玄;
        地Toggle.isOn = 地;
        天Toggle.isOn = 天;
        宇Toggle.isOn = 宇;
        宙Toggle.isOn = 宙;
        洪Toggle.isOn = 洪;
        荒Toggle.isOn = 荒;
        for (int i = 0; i < 阶数Toggles.Length && i < 16; i++)
        {
            if (阶数Toggles[i] != null) 阶数Toggles[i].isOn = 阶数选中[i];
        }
    }

    private void OnEnable()
    {
        载入筛选存档();
        SetToggle();
    }

    private void OnDisable()
    {
        保存筛选存档();
    }

    private void 载入筛选存档()
    {
        var 存档 = PlayerData.S.获取分解筛选存档(分解类型.丹药);
        黄 = 存档.品质勾选[0];
        玄 = 存档.品质勾选[1];
        地 = 存档.品质勾选[2];
        天 = 存档.品质勾选[3];
        宇 = 存档.品质勾选[4];
        宙 = 存档.品质勾选[5];
        洪 = 存档.品质勾选[6];
        荒 = 存档.品质勾选[7];
        for (int i = 0; i < 16; i++) 阶数选中[i] = 存档.阶数勾选[i];
    }

    private void 保存筛选存档()
    {
        var 存档 = PlayerData.S.获取分解筛选存档(分解类型.丹药);
        存档.品质勾选[0] = 黄;
        存档.品质勾选[1] = 玄;
        存档.品质勾选[2] = 地;
        存档.品质勾选[3] = 天;
        存档.品质勾选[4] = 宇;
        存档.品质勾选[5] = 宙;
        存档.品质勾选[6] = 洪;
        存档.品质勾选[7] = 荒;
        for (int i = 0; i < 16; i++) 存档.阶数勾选[i] = 阶数选中[i];
    }

    private void Start()
    {
        maskButton.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });

        关闭Button.onClick.AddListener(() =>
        {
            gameObject.SetActive(false);
        });

        分解Button.onClick.AddListener(() =>
        {
            // 阶数筛选：有任一阶数勾选时只分解对应阶数；全部不勾则不限制阶数
            bool 限制阶数 = false;
            for (int i = 0; i < 16; i++) { if (阶数选中[i]) { 限制阶数 = true; break; } }
            // ToList() 先拍快照再遍历：循环体内的 Set丹药数量 会写丹药Dic，
            // 边枚举边写入会抛 "Collection was modified"（索引器写入也递增版本号）
            foreach (var item in PlayerData.S.丹药Dic.ToList())
            {
                // 脏数据防御：解析不出丹药类型的条目（如 "None_黄品"）跳过，
                // 否则 Get丹药分解价格 查 丹药类型Dic[None] 抛 KeyNotFoundException
                丹药Type 丹药Type = PlayerData.S.Get丹药Type(item.Key);
                if (丹药Type == 丹药Type.None) continue;

                QualityType qualityType = PlayerData.S.Get丹药品质(item.Key);
                // 各阶段库存独立，分解时必须按 key 自身的阶段清零，
                // 否则 2~9 阶的丹药会被错误地清到 1 阶的库存上
                int 阶段 = PlayerData.S.Get丹药阶段(item.Key);

                bool 分解 = false;
                switch (qualityType)
                {
                    case QualityType.黄品: 分解 = 黄; break;
                    case QualityType.玄品: 分解 = 玄; break;
                    case QualityType.地品: 分解 = 地; break;
                    case QualityType.天品: 分解 = 天; break;
                    case QualityType.宇品: 分解 = 宇; break;
                    case QualityType.宙品: 分解 = 宙; break;
                    case QualityType.洪品: 分解 = 洪; break;
                    case QualityType.荒品: 分解 = 荒; break;
                }
                if (分解 && (!限制阶数 || 阶数选中[阶段 - 1]))
                {
                    PlayerData.S.PropListDic[PropType.灵石] += 丹药Config.Get丹药分解值(丹药Config.丹药类型Dic[丹药Type], 阶段, qualityType) * item.Value;
                    PlayerData.S.Set丹药数量(丹药Type, qualityType, 0, 阶段);
                }
            }
            ObserverModuleManager.S.SendEvent("SendUIToast","分解成功");
            ObserverModuleManager.S.SendEvent("刷新背包");
            gameObject.SetActive(false);
        });

        黄Toggle.onValueChanged.AddListener(v => 黄 = v);
        玄Toggle.onValueChanged.AddListener(v => 玄 = v);
        地Toggle.onValueChanged.AddListener(v => 地 = v);
        天Toggle.onValueChanged.AddListener(v => 天 = v);
        宇Toggle.onValueChanged.AddListener(v => 宇 = v);
        宙Toggle.onValueChanged.AddListener(v => 宙 = v);
        洪Toggle.onValueChanged.AddListener(v => 洪 = v);
        荒Toggle.onValueChanged.AddListener(v => 荒 = v);

        // 阶数勾选：索引0~15对应1~16阶
        for (int i = 0; i < 阶数Toggles.Length && i < 16; i++)
        {
            int idx = i;
            if (阶数Toggles[idx] != null)
            {
                阶数Toggles[idx].onValueChanged.AddListener(v => 阶数选中[idx] = v);
            }
        }

        // 勾选态：「普通/选中」两张图互斥显隐，选中时整块高亮且不残留普通框
        void 绑定勾选显隐(Toggle toggle)
        {
            if (toggle == null) return;
            Transform 选中 = toggle.transform.Find("选中");
            if (选中 == null) return;
            Transform 普通 = toggle.transform.Find("普通");

            void 同步(bool 亮)
            {
                选中.gameObject.SetActive(亮);
                if (普通 != null) 普通.gameObject.SetActive(!亮);
            }

            // Start 首次执行时 OnEnable 已经跑过（此时监听还没注册），先同步一次当前状态
            同步(toggle.isOn);
            toggle.onValueChanged.AddListener(v => 同步(v));
        }
        绑定勾选显隐(黄Toggle);
        绑定勾选显隐(玄Toggle);
        绑定勾选显隐(地Toggle);
        绑定勾选显隐(天Toggle);
        绑定勾选显隐(宇Toggle);
        绑定勾选显隐(宙Toggle);
        绑定勾选显隐(洪Toggle);
        绑定勾选显隐(荒Toggle);
        foreach (var t in 阶数Toggles) 绑定勾选显隐(t);
    }
}
