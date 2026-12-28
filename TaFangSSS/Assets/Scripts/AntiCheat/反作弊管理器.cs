using UnityEngine;

/// <summary>
/// 反作弊运行时：只负责“记录作弊标记 + 每秒弹一次提示”，不拦截任何玩法或读档。
/// 同时驱动外置加速检测的采样。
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

    private const float 提示间隔 = 1f;
    private bool 存档被修改;
    private bool 检测到工具;
    private bool 检测到加速;
    private bool 检测到变速;
    private float 加速倍率 = 1f;
    private float 变速值 = 1f;
    private float 计时;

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
    /// 检测到存档修改后调用：立即开始每秒提示。
    /// </summary>
    public void 标记存档修改(string 原因)
    {
        if (!存档被修改)
        {
            Debug.LogWarning("[反作弊] 检测到存档修改：" + 原因);
        }

        存档被修改 = true;
        计时 = 提示间隔;
    }

    /// <summary>
    /// 检测到修改器/调试器/外部进程持有本进程写内存权限。
    /// </summary>
    public void 标记作弊工具(string 名称)
    {
        if (!检测到工具)
        {
            Debug.LogWarning("[反作弊] 检测到作弊工具：" + 名称);
        }

        检测到工具 = true;
    }

    /// <summary>
    /// 检测到外置加速（speedhack）后调用，倍率用于提示文案。
    /// </summary>
    public void 标记游戏加速(float 倍率)
    {
        if (!检测到加速)
        {
            Debug.LogWarning($"[反作弊] 检测到外置加速：{倍率:F1}x");
        }

        检测到加速 = true;
        加速倍率 = 倍率;
    }

    /// <summary>
    /// timeScale 被改到游戏内合法范围之外。
    /// </summary>
    public void 标记游戏变速(float 值)
    {
        if (!检测到变速)
        {
            Debug.LogWarning($"[反作弊] 检测到异常 timeScale：{值:F2}");
        }

        检测到变速 = true;
        变速值 = 值;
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

    public static void 清除全局标记()
    {
        if (_实例 == null) return;
        _实例.存档被修改 = false;
        _实例.检测到工具 = false;
        _实例.检测到加速 = false;
        _实例.检测到变速 = false;
        _实例.计时 = 0f;
        加速检测.重置窗口();
    }

    private void Update()
    {
        加速检测.采样();
        进程检测.采样();

        if (!存档被修改 && !检测到工具 && !检测到加速 && !检测到变速) return;

        计时 += Time.unscaledDeltaTime;
        if (计时 < 提示间隔) return;

        计时 = 0f;

        string 文案;
        if (存档被修改)
        {
            文案 = "检测到存档修改";
        }
        else if (检测到工具)
        {
            文案 = "检测到作弊工具";
        }
        else if (检测到加速)
        {
            文案 = $"检测到游戏加速 {加速倍率:F1}x";
        }
        else
        {
            文案 = $"检测到游戏变速 {变速值:F1}x";
        }

        ObserverModuleManager.S.SendEvent("SendUIToast", 文案);
    }
}
