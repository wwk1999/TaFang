using System;
using System.Collections.Generic;
using Steamworks;
using UnityEngine;

public sealed class Steam排行榜管理器 : MonoBehaviour
{
    public const uint 应用ID = 5229200;

    public enum 榜单类型
    {
        长生榜 = 0,
        轮回榜 = 1,
        战力榜 = 2
    }

    public sealed class 榜单条目
    {
        public int 名次;
        public int 分数;
        public CSteamID 玩家ID;
        public string 玩家名;
    }

    public sealed class 榜单状态
    {
        public 榜单类型 类型;
        public string 名称;
        public SteamLeaderboard_t 句柄;
        public bool 已找到;
        public bool 查找中;
        public bool 上传中;
        public bool 加载中;
        public int 待上传 = int.MinValue;
        public int 正在上传 = int.MinValue;
        public int 本次已成功 = int.MinValue;
        public string 状态 = "等待 Steam";
        public readonly List<榜单条目> 前百 = new List<榜单条目>();
        public 榜单条目 我的;
        public CallResult<LeaderboardFindResult_t> FindCallback;
        public CallResult<LeaderboardScoreUploaded_t> UploadCallback;
        public CallResult<LeaderboardScoresDownloaded_t> GlobalCallback;
        public CallResult<LeaderboardScoresDownloaded_t> OwnCallback;
    }

    private static Steam排行榜管理器 _instance;
    private bool _initialized;
    private bool _findStarted;
    private bool _downloadAfterFind;
    private 榜单状态[] _states;

    public static Steam排行榜管理器 S => _instance;
    public static bool 已连接 => _instance != null && _instance._initialized;
    public event Action 数据变更;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        if (FindObjectOfType<Steam排行榜管理器>() != null) return;
        var host = new GameObject("Steam");
        host.AddComponent<Steam排行榜管理器>();
    }

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(this);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);
        _states = new[]
        {
            new 榜单状态 { 类型 = 榜单类型.长生榜, 名称 = "TFSSS_DaoLing" },
            new 榜单状态 { 类型 = 榜单类型.轮回榜, 名称 = "TFSSS_LunHui" },
            new 榜单状态 { 类型 = 榜单类型.战力榜, 名称 = "TFSSS_ZhanLi" }
        };

        try
        {
            // 严禁调用 SteamAPI.RestartAppIfNecessary：它会在 AppID 与启动来源不匹配时
            // 让 Steam 重启游戏、并让当前进程退出，打断启动与正在进行的存盘，
            // 曾导致玩家存档损坏后按新档读取。单机游戏只需尝试初始化，失败就降级。
            var result = SteamAPI.InitEx(out string error);
            _initialized = result == ESteamAPIInitResult.k_ESteamAPIInitResult_OK;
            if (!_initialized)
                Debug.LogWarning($"[Steam] 初始化失败，排行榜停用：{result} {error}");
        }
        catch (Exception e)
        {
            _initialized = false;
            Debug.LogWarning($"[Steam] 当前环境不可用，排行榜停用：{e.Message}");
        }
    }

    private void Update()
    {
        if (!_initialized) return;
        SteamAPI.RunCallbacks();
        if (_findStarted) return;
        _findStarted = true;
        foreach (var state in _states) Find(state);
    }

    public 榜单状态 获取状态(榜单类型 类型)
    {
        return _states[(int)类型];
    }

    private void Find(榜单状态 state)
    {
        if (!_initialized || state.查找中 || state.已找到) return;
        state.查找中 = true;
        state.状态 = "正在连接榜单";
        state.FindCallback = CallResult<LeaderboardFindResult_t>.Create((result, failure) => OnFind(state, result, failure));
        state.FindCallback.Set(SteamUserStats.FindLeaderboard(state.名称));
        通知();
    }

    private void OnFind(榜单状态 state, LeaderboardFindResult_t result, bool failure)
    {
        state.查找中 = false;
        state.已找到 = !failure && result.m_bLeaderboardFound != 0 && result.m_hSteamLeaderboard.m_SteamLeaderboard != 0;
        if (state.已找到)
        {
            state.句柄 = result.m_hSteamLeaderboard;
            state.状态 = "已连接";
            TryUpload(state);
            if (_downloadAfterFind) DownloadGlobal(state);
        }
        else
        {
            state.状态 = "未找到榜单";
        }
        通知();
    }

    public static void 提交道龄(int 道龄年)
    {
        if (_instance != null) _instance.提交(榜单类型.长生榜, 道龄年);
    }

    public static void 提交轮回次数(int 次数)
    {
        if (_instance != null) _instance.提交(榜单类型.轮回榜, 次数);
    }

    public static void 提交三十三重天(int 已通关层数)
    {
        if (_instance != null) _instance.提交(榜单类型.战力榜, 已通关层数);
    }

    private void 提交(榜单类型 类型, int 分数)
    {
        if (!_initialized || 分数 < 0 || 反作弊管理器.存在作弊) return;
        var state = _states[(int)类型];
        if (state.本次已成功 >= 分数) return;
        if (state.待上传 < 分数) state.待上传 = 分数;
        TryUpload(state);
    }

    private void TryUpload(榜单状态 state)
    {
        // 排队期间检测到作弊也必须拦截，不能在上传回调前漏掉永久标记。
        if (!_initialized || state.上传中 || state.待上传 == int.MinValue || 反作弊管理器.存在作弊) return;
        if (!state.已找到)
        {
            Find(state);
            return;
        }

        state.正在上传 = state.待上传;
        state.待上传 = int.MinValue;
        state.上传中 = true;
        state.UploadCallback = CallResult<LeaderboardScoreUploaded_t>.Create((result, failure) => OnUpload(state, result, failure));
        state.UploadCallback.Set(SteamUserStats.UploadLeaderboardScore(
            state.句柄,
            ELeaderboardUploadScoreMethod.k_ELeaderboardUploadScoreMethodKeepBest,
            state.正在上传,
            null,
            0));
    }

    private void OnUpload(榜单状态 state, LeaderboardScoreUploaded_t result, bool failure)
    {
        state.上传中 = false;
        bool success = !failure && result.m_bSuccess == 1;
        if (success)
        {
            state.本次已成功 = state.正在上传;
            if (state.我的 != null && state.我的.分数 <= state.正在上传)
            {
                state.我的.分数 = state.正在上传;
                state.我的.名次 = result.m_nGlobalRankNew;
            }
        }
        else if (state.待上传 < state.正在上传)
        {
            state.待上传 = state.正在上传;
        }

        state.正在上传 = int.MinValue;
        if (success && state.待上传 != int.MinValue) TryUpload(state);
        通知();
    }

    public void 刷新全部()
    {
        _downloadAfterFind = true;
        if (!_initialized)
        {
            foreach (var state in _states) state.状态 = "未连接 Steam";
            通知();
            return;
        }

        foreach (var state in _states)
        {
            if (state.已找到) DownloadGlobal(state);
            else Find(state);
        }
    }

    private void DownloadGlobal(榜单状态 state)
    {
        if (!_initialized || !state.已找到 || state.加载中) return;
        state.加载中 = true;
        state.状态 = "正在读取全球前百";
        state.GlobalCallback = CallResult<LeaderboardScoresDownloaded_t>.Create((result, failure) => OnGlobal(state, result, failure));
        state.GlobalCallback.Set(SteamUserStats.DownloadLeaderboardEntries(
            state.句柄,
            ELeaderboardDataRequest.k_ELeaderboardDataRequestGlobal,
            1,
            100));
        通知();
    }

    private void OnGlobal(榜单状态 state, LeaderboardScoresDownloaded_t result, bool failure)
    {
        state.前百.Clear();
        if (failure)
        {
            state.加载中 = false;
            state.状态 = "读取失败，请重试";
            通知();
            return;
        }

        int count = Mathf.Min(result.m_cEntryCount, 100);
        for (int i = 0; i < count; i++)
        {
            if (ReadEntry(result.m_hSteamLeaderboardEntries, i, out var entry)) state.前百.Add(entry);
        }
        DownloadOwn(state);
    }

    private void DownloadOwn(榜单状态 state)
    {
        state.状态 = "正在读取我的名次";
        state.OwnCallback = CallResult<LeaderboardScoresDownloaded_t>.Create((result, failure) => OnOwn(state, result, failure));
        state.OwnCallback.Set(SteamUserStats.DownloadLeaderboardEntriesForUsers(
            state.句柄,
            new[] { SteamUser.GetSteamID() },
            1));
    }

    private void OnOwn(榜单状态 state, LeaderboardScoresDownloaded_t result, bool failure)
    {
        state.我的 = null;
        if (!failure && result.m_cEntryCount > 0 && ReadEntry(result.m_hSteamLeaderboardEntries, 0, out var entry))
            state.我的 = entry;

        state.加载中 = false;
        state.状态 = failure ? "读取失败，请重试" : "已更新";
        通知();
    }

    private static bool ReadEntry(SteamLeaderboardEntries_t handle, int index, out 榜单条目 entry)
    {
        entry = null;
        if (!SteamUserStats.GetDownloadedLeaderboardEntry(handle, index, out var raw, new int[64], 64)) return false;
        entry = new 榜单条目
        {
            名次 = raw.m_nGlobalRank,
            分数 = raw.m_nScore,
            玩家ID = raw.m_steamIDUser,
            玩家名 = SteamFriends.GetFriendPersonaName(raw.m_steamIDUser)
        };
        return true;
    }

    private void 通知()
    {
        数据变更?.Invoke();
    }

    private void OnDestroy()
    {
        if (_states != null)
        {
            foreach (var state in _states)
            {
                state.FindCallback?.Dispose();
                state.UploadCallback?.Dispose();
                state.GlobalCallback?.Dispose();
                state.OwnCallback?.Dispose();
            }
        }

        if (_initialized) SteamAPI.Shutdown();
        _initialized = false;
        if (_instance == this) _instance = null;
    }
}
