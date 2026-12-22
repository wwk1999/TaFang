using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>破限弹窗：数值字号/颜色对齐美术，境界列表改为可滚动。</summary>
public static class 破限弹窗修正
{
    const string 预制体 = "Assets/Resources/Prefabs/Window/储物袋界面.prefab";
    // 美术取值：数值文字实测色 RGB(33,53,48)，列表文字米白 RGB(249,237,214)
    static readonly Color 数值色 = new Color(33f / 255f, 53f / 255f, 48f / 255f, 1f);
    static readonly Color 列表米白 = new Color(249f / 255f, 237f / 255f, 214f / 255f, 1f);
    const float 数值字号 = 16f;

    // 序号 -> 美术坐标(左上X, 左上Y, 宽, 高)
    static readonly (int 序, float x, float y, float w)[] 数值层 =
    {
        (6, 237, 112, 73), (28, 979, 199, 41), (31, 966, 264, 54),
        (34, 979, 329, 41), (37, 979, 394, 41), (40, 979, 459, 41), (43, 765, 538, 83),
    };

    public static string 执行()
    {
        var 根 = PrefabUtility.LoadPrefabContents(预制体);
        try
        {
            修正数值(根);
            改滚动列表(根);
            加点击拦截(根);
            PrefabUtility.SaveAsPrefabAsset(根, 预制体);
            修正境界item();
            return "破限弹窗 修正完成";
        }
        finally { PrefabUtility.UnloadPrefabContents(根); }
    }

    /// <summary>窗口内加一层透明可点区域，避免点窗口内部时穿透到遮罩被关掉。</summary>
    static void 加点击拦截(GameObject 根)
    {
        var 破限 = 找(根.transform, "破限弹窗");
        if (破限 != null) 拦截(找(破限, "内容"));

        var 突破窗口 = 找(根.transform, "突破窗口");
        if (突破窗口 != null)
        {
            var 内画布 = 突破窗口.Find("Canvas");
            var 确认 = 内画布 != null ? 内画布.Find("突破确认弹窗") : null;
            if (确认 != null) 拦截(确认.Find("窗口"));
        }

        var 法器 = 找(根.transform, "法器仙石分解弹窗");
        if (法器 != null) 拦截(法器.Find("内容"));
    }

    static void 拦截(Transform 父)
    {
        if (父 == null || 父.Find("点击拦截") != null) return;
        var go = new GameObject("点击拦截", typeof(RectTransform), typeof(Image));
        var rt = go.GetComponent<RectTransform>();
        rt.SetParent(父, false);
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = Vector2.zero;
        rt.SetAsFirstSibling();
        var img = go.GetComponent<Image>();
        img.color = new Color(0, 0, 0, 0);
        img.raycastTarget = true;
    }

    /// <summary>破限境界item：文字改米白，两侧纹饰只在选中时显示。</summary>
    static void 修正境界item()
    {
        const string item路径 = "Assets/Resources/Prefabs/Window/破限境界item.prefab";
        var 根 = PrefabUtility.LoadPrefabContents(item路径);
        try
        {
            var 左 = 找(根.transform, "题头纹饰_左");
            var 右 = 找(根.transform, "题头纹饰_右");
            var 名 = 找(根.transform, "name");
            if (名 != null)
            {
                var t = 名.GetComponent<TextMeshProUGUI>();
                t.color = 列表米白;
                t.fontSize = 26f;
            }
            if (左 != null) 左.gameObject.SetActive(false);
            if (右 != null) 右.gameObject.SetActive(false);

            var 组件 = 根.GetComponent<破限境界item>();
            if (组件 != null)
            {
                var so = new SerializedObject(组件);
                so.FindProperty("左纹饰").objectReferenceValue = 左 != null ? 左.gameObject : null;
                so.FindProperty("右纹饰").objectReferenceValue = 右 != null ? 右.gameObject : null;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
            PrefabUtility.SaveAsPrefabAsset(根, item路径);
        }
        finally { PrefabUtility.UnloadPrefabContents(根); }
    }

    static Transform 找(Transform r, string n)
    {
        if (r.name == n) return r;
        foreach (Transform c in r)
        {
            var x = 找(c, n);
            if (x != null) return x;
        }
        return null;
    }

    static void 修正数值(GameObject 根)
    {
        var 内容 = 找(找(找(根.transform, "破限弹窗"), "Canvas"), "内容");
        foreach (var it in 数值层)
        {
            var 前缀 = it.序.ToString("D3") + "_";
            var 同名 = 内容.Cast<Transform>().Where(t => t.name.StartsWith(前缀)).ToList();
            Transform 节点 = null;
            foreach (var t in 同名)
            {
                var tmp = t.GetComponent<TextMeshProUGUI>();
                if (tmp == null)
                {
                    // 摆图时生成的数值美术占位图，和动态文字重复，删掉
                    Object.DestroyImmediate(t.gameObject);
                    continue;
                }
                节点 = t;
            }
            if (节点 == null) { Debug.LogWarning("缺数值节点 " + 前缀); continue; }

            var rt = 节点.GetComponent<RectTransform>();
            // 右边缘与美术一致，向左扩展以容纳更长的动态数值
            float 右 = it.x + it.w;
            rt.anchorMin = rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0, 1);
            rt.sizeDelta = new Vector2(260, 26);
            rt.anchoredPosition = new Vector2(右 - 260, -(it.y - 4));

            var t2 = 节点.GetComponent<TextMeshProUGUI>();
            if (it.序 == 6)
            {
                // 总真灵倍数在左侧深色栏上，用米白；字号按美术略大于右侧数值
                t2.fontSize = 18f;
                t2.color = 列表米白;
            }
            else
            {
                t2.fontSize = 数值字号;
                t2.color = 数值色;
            }
            t2.alignment = TextAlignmentOptions.MidlineRight;
            t2.enableWordWrapping = false;
            t2.overflowMode = TextOverflowModes.Overflow;
            t2.raycastTarget = false;
        }
    }

    static void 改滚动列表(GameObject 根)
    {
        var 内容 = 找(找(找(根.transform, "破限弹窗"), "Canvas"), "内容");
        var 列表 = 内容.Find("境界列表");
        if (列表 == null) { Debug.LogWarning("缺 境界列表"); return; }
        if (列表.parent.name == "Viewport") return; // 已改过

        // 列表区域：美术 40,171 起，7 条 284x61 + 间距
        var 滚动 = 新建("境界滚动", 内容, 40, 171, 284, 480);
        var 视口 = 新建("Viewport", 滚动, 0, 0, 284, 480);
        视口.gameObject.AddComponent<RectMask2D>();

        列表.SetParent(视口, false);
        var lrt = 列表.GetComponent<RectTransform>();
        lrt.anchorMin = new Vector2(0, 1);
        lrt.anchorMax = new Vector2(1, 1);
        lrt.pivot = new Vector2(0.5f, 1);
        lrt.anchoredPosition = Vector2.zero;
        lrt.sizeDelta = new Vector2(0, 0);

        var 排 = 列表.GetComponent<VerticalLayoutGroup>();
        if (排 == null) 排 = 列表.gameObject.AddComponent<VerticalLayoutGroup>();
        排.childAlignment = TextAnchor.UpperCenter;
        排.spacing = 9f;
        排.padding = new RectOffset(0, 0, 0, 0);
        排.childControlWidth = true;
        排.childControlHeight = false;
        排.childForceExpandWidth = true;
        排.childForceExpandHeight = false;

        var fitter = 列表.GetComponent<ContentSizeFitter>();
        if (fitter == null) fitter = 列表.gameObject.AddComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        var 滚动图 = 滚动.gameObject.AddComponent<Image>();
        滚动图.color = new Color(1, 1, 1, 0);
        滚动图.raycastTarget = true;

        var sr = 滚动.gameObject.AddComponent<ScrollRect>();
        sr.viewport = 视口;
        sr.content = lrt;
        sr.horizontal = false;
        sr.vertical = true;
        sr.movementType = ScrollRect.MovementType.Clamped;
        sr.scrollSensitivity = 30f;
        sr.inertia = true;
        sr.decelerationRate = 0.135f;
        sr.elasticity = 0.1f;
    }

    static RectTransform 新建(string 名, Transform 父, float x, float y, float w, float h)
    {
        var go = new GameObject(名, typeof(RectTransform));
        var rt = go.GetComponent<RectTransform>();
        rt.SetParent(父, false);
        rt.anchorMin = rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = new Vector2(x, -y);
        rt.sizeDelta = new Vector2(w, h);
        rt.localScale = Vector3.one;
        return rt;
    }
}
