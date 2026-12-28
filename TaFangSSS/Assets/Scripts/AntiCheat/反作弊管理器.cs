using UnityEngine;

/// <summary>
/// 反作弊运行时：只记录作弊状态，由储物袋界面决定是否显示“作弊检测”，不拦截任何玩法或读档。
/// 同时驱动外置加速和作弊工具检测的采样。
/// </summary>
public class 反作弊管理器 : MonoBehaviour
{
    private static 反作弊管理器 _实例;

    public static 反作弊管理器 S
    {
        get
        {
            if (_实例 == null)
            {
                var 对象 = new GameObject("反作弊管理器");
                _实例 = 对象.AddComponent<反作弊管理器>();
            }
            return _实例;
        }
    }

    // 场景加载完成后就常驻，保证加速检测从进游戏开始就采样
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void 启动()
    {
        S.name = "反作弊管理器";
    }

    private bool 存档被修改;
    private bool 检测到工具;
    private bool 检测到加速;
    private bool 检测到变速;

    // 作弊提示只在第一次检测到时弹一次；Toast 界面在主场景才存在，所以先排队
    private bool 已弹提示;
    private string 待弹文案 = string.Empty;
    private float 下次提示尝试;
    // 检测可能发生在 PlayerData 创建之前，标记先挂起，创建后再写进存档
    private bool 待写入标记;

    /// <summary>
    /// 当前是否存在作弊：本次运行检测到修改器/加速/变速，或存档本身带作弊标记。
    /// 储物袋界面用它控制“作弊检测”的显隐。
    /// </summary>
    public static bool 存在作弊
    {
        get
        {
            if (_实例 != null &&
                (_实例.存档被修改 || _实例.检测到工具 || _实例.检测到加速 || _实例.检测到变速))
            {
                return true;
            }

            var 玩家 = PlayerData.G();
            return 玩家 != null && 玩家.是否作弊;
        }
    }

    private void Awake()
    {
        if (_实例 != null && _实例 != this)
        {
            Destroy(gameObject);
            return;
        }

        _实例 = this;
        DontDestroyOnLoad(gameObject);
    }

    /// <summary>
    /// 检测到存档修改后调用：记录状态，储物袋界面会显示“作弊检测”。
    /// </summary>
    public void 标记存档修改(string 原因)
    {
        if (!存档被修改)
        {
            Debug.LogWarning("[反作弊] 检测到存档修改：" + 原因);
            存档被修改 = true;
            记录作弊痕迹();
            弹一次("检测到存档修改");
        }
    }

    /// <summary>
    /// 检测到修改器/调试器/外部进程持有本进程写内存权限。
    /// </summary>
    public void 标记作弊工具(string 名称)
    {
        if (!检测到工具)
        {
            Debug.LogWarning("[反作弊] 检测到作弊工具：" + 名称);
            检测到工具 = true;
            记录作弊痕迹();
            弹一次("检测到作弊工具");
        }
    }

    /// <summary>
    /// 检测到外置加速（speedhack）后调用。
    /// </summary>
    public void 标记游戏加速(float 倍率)
    {
        if (!检测到加速)
        {
            Debug.LogWarning($"[反作弊] 检测到外置加速：{倍率:F1}x");
            检测到加速 = true;
            记录作弊痕迹();
            弹一次($"检测到游戏加速 {倍率:F1}x");
        }
    }

    /// <summary>
    /// timeScale 被改到游戏内合法范围之外。
    /// </summary>
    public void 标记游戏变速(float 值)
    {
        if (!检测到变速)
        {
            Debug.LogWarning($"[反作弊] 检测到异常 timeScale：{值:F2}");
            检测到变速 = true;
            记录作弊痕迹();
            弹一次("检测到游戏变速");
        }
    }

    public void 清除加速标记()
    {
        检测到加速 = false;
    }

    public void 清除变速标记()
    {
        检测到变速 = false;
    }

    public void 清除作弊工具标记()
    {
        检测到工具 = false;
    }

    /// <summary>
    /// 一旦检测到任何作弊痕迹就写进存档，之后一直保留，储物袋的“作弊检测”会一直显示。
    /// </summary>
    private void 记录作弊痕迹()
    {
        var 玩家 = PlayerData.G();
        if (玩家 == null)
        {
            待写入标记 = true;
            return;
        }

        玩家.是否作弊 = true;
        待写入标记 = false;
    }

    private void 弹一次(string 文案)
    {
        if (已弹提示) return;
        已弹提示 = true;
        待弹文案 = 文案;
        下次提示尝试 = 0f;
    }

    private void 尝试弹提示()
    {
        if (string.IsNullOrEmpty(待弹文案)) return;

        var 提示 = UnityEngine.Object.FindObjectOfType<Toast>();
        if (提示 == null) return;

        string 文案 = 待弹文案;
        待弹文案 = string.Empty;
        提示.SendUIToast(new object[] { 文案 });
    }

    public static void 清除全局标记()
    {
        if (_实例 == null) return;
        _实例.存档被修改 = false;
        _实例.检测到工具 = false;
        _实例.检测到加速 = false;
        _实例.检测到变速 = false;
        _实例.已弹提示 = false;
        _实例.待弹文案 = string.Empty;
        _实例.待写入标记 = false;
        var 玩家 = PlayerData.G();
        if (玩家 != null) 玩家.是否作弊 = false;

        加速检测.重置窗口();
    }

    private void Update()
    {
        加速检测.采样();
        进程检测.采样();

        if (待写入标记) 记录作弊痕迹();

        // Toast 界面在主场景才存在，检测发生在读档阶段时先排队，主场景出现后再弹一次
        if (!string.IsNullOrEmpty(待弹文案) && Time.unscaledTime >= 下次提示尝试)
        {
            下次提示尝试 = Time.unscaledTime + 0.5f;
            尝试弹提示();
        }
    }
}
