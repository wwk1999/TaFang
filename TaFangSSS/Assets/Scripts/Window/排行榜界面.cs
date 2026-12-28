using System.Collections;
using System.Collections.Generic;
using Steamworks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class 排行榜界面 : MonoBehaviour
{
    private sealed class BoardView
    {
        public Steam排行榜管理器.榜单类型 类型;
        public TextMeshProUGUI 说明;
        public Button 刷新;
        public ScrollRect 滚动;
        public RectTransform 内容;
        public Transform[] 三甲 = new Transform[3];
        public TextMeshProUGUI 我的名次;
        public TextMeshProUGUI 我的名字;
        public TextMeshProUGUI 我的境界;
        public TextMeshProUGUI 我的成绩;
        public Image 我的头像;
        public string 原说明;
    }

    private BoardView[] _boards;
    private Steam排行榜管理器 _subscribed;
    private bool _eventsBound;
    private readonly Dictionary<Image, CSteamID> _avatarTargets = new Dictionary<Image, CSteamID>();
    private readonly Dictionary<ulong, Sprite> _avatarCache = new Dictionary<ulong, Sprite>();
    private readonly HashSet<ulong> _avatarRequested = new HashSet<ulong>();

    private void Awake()
    {
        // 根 Canvas 在 Prefab 编辑态使用预览坐标，实例化后首帧前切回实际屏幕坐标。
        var canvas = GetComponent<Canvas>();
        if (canvas != null)
        {
            var rect = (RectTransform)transform;
            float scale = Mathf.Max(0.01f, canvas.scaleFactor);
            rect.anchorMin = rect.anchorMax = Vector2.zero;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(Screen.width / scale, Screen.height / scale);
            rect.position = new Vector3(Screen.width * 0.5f, Screen.height * 0.5f, 0);
            canvas.sortingOrder = 8;
        }
        Bind();
    }

    private void OnEnable()
    {
        Bind();
        if (Steam排行榜管理器.S != null)
        {
            _subscribed = Steam排行榜管理器.S;
            _subscribed.数据变更 -= Render;
            _subscribed.数据变更 += Render;
            _subscribed.刷新全部();
        }
        Render();
    }

    private void OnDisable()
    {
        if (_subscribed != null) _subscribed.数据变更 -= Render;
        _subscribed = null;
    }

    private void Bind()
    {
        if (_boards != null) return;
        var panel = transform.Find("设计区_1920x1080/群仙谱");
        if (panel == null)
        {
            Debug.LogError("[排行榜] 找不到设计区_1920x1080/群仙谱");
            enabled = false;
            return;
        }

        _boards = new[]
        {
            CreateBoard(panel, Steam排行榜管理器.榜单类型.长生榜),
            CreateBoard(panel, Steam排行榜管理器.榜单类型.轮回榜),
            CreateBoard(panel, Steam排行榜管理器.榜单类型.战力榜)
        };

        if (_eventsBound) return;
        _eventsBound = true;
        foreach (var board in _boards)
        {
            board.刷新.onClick.AddListener(() =>
            {
                if (Steam排行榜管理器.S != null) Steam排行榜管理器.S.刷新全部();
                Render();
            });
        }
    }

    private static BoardView CreateBoard(Transform panel, Steam排行榜管理器.榜单类型 类型)
    {
        string name = 类型.ToString();
        var root = panel.Find(name);
        var view = new BoardView
        {
            类型 = 类型,
            说明 = Find<TextMeshProUGUI>(root, "榜释"),
            刷新 = Find<Button>(root, "刷新按钮"),
            滚动 = root.GetComponent<ScrollRect>(),
            内容 = Find<RectTransform>(root, "名录Viewport/名录Content"),
            我的名次 = Find<TextMeshProUGUI>(root, "我的名次"),
            我的名字 = Find<TextMeshProUGUI>(root, "我的名字"),
            我的境界 = Find<TextMeshProUGUI>(root, "我的境界"),
            我的成绩 = Find<TextMeshProUGUI>(root, "我的成绩"),
            我的头像 = Find<Image>(root, "我的头像")
        };
        view.原说明 = view.说明.text;
        for (int i = 0; i < 3; i++) view.三甲[i] = root.Find("三甲_" + (i + 1));
        return view;
    }

    private static T Find<T>(Transform root, string path) where T : Component
    {
        var target = root.Find(path);
        if (target != null) return target.GetComponent<T>();
        Debug.LogError($"[排行榜] 缺少节点：{root.name}/{path}");
        return null;
    }

    private void Render()
    {
        if (_boards == null) return;
        var service = Steam排行榜管理器.S;
        foreach (var board in _boards)
        {
            if (service == null)
            {
                RenderUnavailable(board, "未连接 Steam · 仅单机游玩");
                continue;
            }

            var state = service.获取状态(board.类型);
            board.刷新.interactable = Steam排行榜管理器.已连接 && !state.加载中;
            board.说明.text = !Steam排行榜管理器.已连接
                ? "未连接 Steam · 仅单机游玩"
                : state.加载中 || state.状态 == "未找到榜单" || state.状态 == "读取失败，请重试"
                    ? state.状态
                    : board.原说明;

            RenderPodium(board, state.前百);
            RenderRows(board, state.前百);
            RenderOwn(board, state.我的);
        }
    }

    private void RenderUnavailable(BoardView board, string message)
    {
        board.说明.text = message;
        board.刷新.interactable = false;
        RenderPodium(board, null);
        RenderRows(board, null);
        RenderOwn(board, null);
    }

    private void RenderPodium(BoardView board, List<Steam排行榜管理器.榜单条目> entries)
    {
        for (int i = 0; i < 3; i++)
        {
            var card = board.三甲[i];
            var name = Find<TextMeshProUGUI>(card, "玩家名");
            var realm = Find<TextMeshProUGUI>(card, "境界");
            var score = Find<TextMeshProUGUI>(card, "成绩");
            var avatar = Find<Image>(card, "头像");
            if (entries != null && i < entries.Count)
            {
                var entry = entries[i];
                name.text = entry.玩家名;
                realm.text = "Steam 道友";
                score.text = FormatScore(board.类型, entry.分数);
                BindAvatar(avatar, entry.玩家ID);
            }
            else
            {
                name.text = "虚位以待";
                realm.text = "—";
                score.text = "—";
                ClearAvatar(avatar);
            }
        }
    }

    private void RenderRows(BoardView board, List<Steam排行榜管理器.榜单条目> entries)
    {
        int count = entries == null ? 0 : entries.Count;
        EnsureRows(board.内容, count);
        board.内容.sizeDelta = new Vector2(1100, count * 58);
        for (int i = 0; i < board.内容.childCount; i++)
        {
            var row = board.内容.GetChild(i);
            bool visible = i < count;
            row.gameObject.SetActive(visible);
            if (!visible) continue;
            var entry = entries[i];
            Find<TextMeshProUGUI>(row, "名次").text = entry.名次.ToString("00");
            Find<TextMeshProUGUI>(row, "修士").text = entry.玩家名;
            Find<TextMeshProUGUI>(row, "境界").text = "Steam 道友";
            Find<TextMeshProUGUI>(row, "成绩").text = FormatScore(board.类型, entry.分数);
            BindAvatar(Find<Image>(row, "头像"), entry.玩家ID);
        }

        board.滚动.verticalNormalizedPosition = 1f;
        board.滚动.verticalScrollbar.value = 1f;
        Canvas.ForceUpdateCanvases();
    }

    private static void EnsureRows(RectTransform content, int count)
    {
        if (content.childCount == 0)
        {
            Debug.LogError("[排行榜] 名录Content 至少需要一个条目模板");
            return;
        }

        var template = content.GetChild(0);
        while (content.childCount < count)
        {
            int index = content.childCount;
            var row = Instantiate(template, content);
            row.name = "名次_" + (index + 4);
            var rect = (RectTransform)row;
            rect.anchoredPosition = new Vector2(0, -index * 58);
        }
    }

    private void RenderOwn(BoardView board, Steam排行榜管理器.榜单条目 own)
    {
        board.我的名次.text = own == null ? "未上榜" : "#" + own.名次;
        board.我的成绩.text = own == null ? "—" : FormatScore(board.类型, own.分数);
        board.我的境界.text = 反作弊管理器.存在作弊 ? "作弊存档 · 不上传" : "当前存档";
        if (Steam排行榜管理器.已连接)
        {
            var id = SteamUser.GetSteamID();
            board.我的名字.text = "我 · " + SteamFriends.GetFriendPersonaName(id);
            BindAvatar(board.我的头像, id);
        }
        else
        {
            board.我的名字.text = "我";
            ClearAvatar(board.我的头像);
        }
    }

    private static string FormatScore(Steam排行榜管理器.榜单类型 类型, int score)
    {
        switch (类型)
        {
            case Steam排行榜管理器.榜单类型.长生榜: return score.ToString("N0") + " 年";
            case Steam排行榜管理器.榜单类型.轮回榜: return score.ToString("N0") + " 次";
            default: return score.ToString("N0") + " 层";
        }
    }

    private void ClearAvatar(Image image)
    {
        if (image == null) return;
        _avatarTargets.Remove(image);
        image.enabled = false;
    }

    private void BindAvatar(Image image, CSteamID id)
    {
        if (image == null || !Steam排行榜管理器.已连接) return;
        _avatarTargets[image] = id;
        image.preserveAspect = true;
        image.enabled = false;
        if (_avatarCache.TryGetValue(id.m_SteamID, out var cached))
        {
            image.sprite = cached;
            image.enabled = true;
            return;
        }

        if (_avatarRequested.Add(id.m_SteamID)) SteamFriends.RequestUserInformation(id, false);
        StartCoroutine(WaitAvatar(image, id));
    }

    private IEnumerator WaitAvatar(Image image, CSteamID id)
    {
        float deadline = Time.unscaledTime + 3f;
        while (image != null && Time.unscaledTime < deadline)
        {
            if (!_avatarTargets.TryGetValue(image, out var target) || target != id) yield break;
            int handle = SteamFriends.GetMediumFriendAvatar(id);
            if (handle > 0)
            {
                var sprite = ReadAvatar(handle, id.m_SteamID);
                if (sprite != null)
                {
                    image.sprite = sprite;
                    image.enabled = true;
                    yield break;
                }
            }
            yield return null;
        }
    }

    private Sprite ReadAvatar(int handle, ulong id)
    {
        if (!SteamUtils.GetImageSize(handle, out uint width, out uint height) || width == 0 || height == 0) return null;
        var pixels = new byte[width * height * 4];
        if (!SteamUtils.GetImageRGBA(handle, pixels, pixels.Length)) return null;

        int stride = (int)width * 4;
        var flipped = new byte[pixels.Length];
        for (int y = 0; y < (int)height; y++)
            System.Buffer.BlockCopy(pixels, y * stride, flipped, ((int)height - 1 - y) * stride, stride);

        var texture = new Texture2D((int)width, (int)height, TextureFormat.RGBA32, false);
        texture.LoadRawTextureData(flipped);
        texture.Apply();
        var sprite = Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 100);
        _avatarCache[id] = sprite;
        return sprite;
    }
}
