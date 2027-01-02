using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 按美术终版「炼器室与供奉_程序切图_V08/炼器」重拼炼器界面各 panel 的公共工具：
/// 取图、按像素坐标摆位、贴装饰层、拼页签、排层级、离屏渲染预览。
/// 坐标系与 图层坐标.csv 一致：原点在 1920x1080 左上角，y 向下。
/// </summary>
public static class 炼器拼装
{
    public const string 素材目录 = "Assets/Art/美术终版/炼器室与供奉_程序切图_V08/炼器/";
    public const string 预制体目录 = "Assets/Resources/Prefabs/Window/炼器/";
    public const string 界面路径 = "Assets/Resources/Prefabs/Window/炼器/炼器界面.prefab";

    public static readonly Color32 墨色 = new Color32(32, 59, 54, 255);
    public static readonly Color32 数值色 = new Color32(7, 89, 69, 255);
    public static readonly Color32 浅金 = new Color32(255, 246, 220, 255);
    public static readonly Color32 淡金 = new Color32(223, 191, 133, 255);
    public static readonly Color32 灰绿 = new Color32(69, 88, 75, 255);
    public static readonly Color32 米白 = new Color32(245, 234, 204, 255);

    // 品质顺序：黄 玄 地 天 宇 宙 洪 荒
    public static readonly string[] 品质框图 =
    {
        "04_物品框/物品整框_黄品_112x112_0c4db",
        "04_物品框/物品整框_玄品_112x112_21504",
        "04_物品框/物品整框_地品_112x112_f229a",
        "04_物品框/物品整框_天品_112x112_55681",
        "04_物品框/物品整框_宇品_112x112_56b23",
        "04_物品框/物品整框_宙品_112x112_059da",
        "04_物品框/物品整框_洪品_112x112_0f067",
        "04_物品框/物品整框_荒品_112x112_0a618",
    };

    // 页签：常态只贴花饰+文字，选中态另外贴 179x85 底板
    static readonly (string 名, string 图, float x, float y, float w, float h)[] 页签花饰 =
    {
        ("法器打造", "03_按钮/页签_法器打造_常态_25x24_af54c", 264, 34, 25, 24),
        ("法器洗练", "03_按钮/页签_法器洗练_常态_23x27_b802d", 453, 32, 23, 27),
        ("仙石镶嵌", "03_按钮/页签_仙石镶嵌_常态_29x27_f0298", 638, 32, 29, 27),
        ("仙石重铸", "03_按钮/页签_仙石重铸_常态_25x27_b8902", 828, 31, 25, 27),
        ("符文附魔", "03_按钮/页签_符文附魔_常态_20x26_3986f", 1018, 32, 20, 26),
        ("符文熔炼", "03_按钮/页签_符文熔炼_常态_29x28_656bf", 1202, 31, 29, 28),
        ("符文洗练", "03_按钮/页签_符文洗练_常态_25x28_85827", 1392, 30, 25, 28),
        ("符文融合", "03_按钮/页签_符文融合_常态_25x27_48c5a", 1580, 32, 25, 27),
    };

    static readonly (string 名, string 图, float x, float y, float w, float h)[] 页签文字 =
    {
        ("法器打造", "05_文字/按钮文字/法器打造_105x24_11d21", 303, 34, 105, 24),
        ("法器洗练", "05_文字/按钮文字/法器洗练_104x24_1795d", 491, 34, 104, 24),
        ("仙石镶嵌", "05_文字/按钮文字/仙石镶嵌_105x24_d2cab", 679, 34, 105, 24),
        ("仙石重铸", "05_文字/按钮文字/仙石重铸_105x24_9f744", 867, 34, 105, 24),
        ("符文附魔", "05_文字/按钮文字/符文附魔_102x24_45b12", 1057, 34, 102, 24),
        ("符文熔炼", "05_文字/按钮文字/符文熔炼_103x24_ab78d", 1245, 34, 103, 24),
        ("符文洗练", "05_文字/按钮文字/符文洗练_102x24_6c7a7", 1433, 34, 102, 24),
        ("符文融合", "05_文字/按钮文字/符文融合_103x24_71a55", 1621, 34, 103, 24),
    };

    static readonly (string 名, string 图, float x)[] 页签选中 =
    {
        ("法器打造", "03_按钮/页签_法器打造_选中_179x85_670b6", 246),
        ("法器洗练", "03_按钮/页签_法器洗练_选中_179x85_00201", 434),
        ("仙石镶嵌", "03_按钮/页签_仙石镶嵌_选中_179x85_73fa8", 622),
        ("仙石重铸", "03_按钮/页签_仙石重铸_选中_179x85_4ead3", 810),
        ("符文附魔", "03_按钮/页签_符文附魔_选中_179x85_4a02c", 998),
        ("符文熔炼", "03_按钮/页签_符文熔炼_选中_179x85_ebc6a", 1186),
        ("符文洗练", "03_按钮/页签_符文洗练_选中_179x85_60659", 1374),
        ("符文融合", "03_按钮/页签_符文融合_选中_179x85_2bc91", 1562),
    };

    #region 基础节点

    public static Sprite 取图(string 名)
    {
        var s = AssetDatabase.LoadAssetAtPath<Sprite>(素材目录 + 名 + ".png");
        if (s == null) Debug.LogError("缺少切图：" + 名);
        return s;
    }

    public static Transform 找(Transform 父, string 名)
    {
        if (父 == null) return null;
        if (父.name == 名) return 父;
        for (int i = 0; i < 父.childCount; i++)
        {
            var r = 找(父.GetChild(i), 名);
            if (r != null) return r;
        }
        return null;
    }

    /// <summary>按 "父/子/孙" 路径逐级查找</summary>
    public static Transform 找路径(Transform 根, string 路径)
    {
        var cur = 根;
        foreach (var 段 in 路径.Split('/'))
        {
            cur = cur.Find(段);
            if (cur == null) return null;
        }
        return cur;
    }

    public static RectTransform 节点(string 名, Transform 父, float x, float y, float w, float h)
    {
        var go = new GameObject(名, typeof(RectTransform));
        var rt = (RectTransform)go.transform;
        rt.SetParent(父, false);
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = new Vector2(x, -y);
        rt.sizeDelta = new Vector2(w, h);
        rt.localScale = Vector3.one;
        return rt;
    }

    public static RectTransform 贴图(string 名, Transform 父, string 图, float x, float y, float w, float h)
    {
        var rt = 节点(名, 父, x, y, w, h);
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = 取图(图);
        img.raycastTarget = false;
        img.type = Image.Type.Simple;
        return rt;
    }

    /// <summary>把已有节点摆到指定位置（左上锚点、左上轴心）</summary>
    public static RectTransform 摆位(Transform 节点, float x, float y, float w, float h)
    {
        if (节点 == null) return null;
        var rt = (RectTransform)节点;
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = new Vector2(x, -y);
        rt.sizeDelta = new Vector2(w, h);
        return rt;
    }

    public static void 设文字(TextMeshProUGUI t, float 字号, Color 色, TextAlignmentOptions 对齐)
    {
        if (t == null) return;
        t.fontSize = 字号;
        t.color = 色;
        t.alignment = 对齐;
    }

    public static void 改图(Transform 节点, string 图)
    {
        if (节点 == null) return;
        var img = 节点.GetComponent<Image>();
        if (img == null) img = 节点.gameObject.AddComponent<Image>();
        img.sprite = 取图(图);
        img.type = Image.Type.Simple;
    }

    public static void 换底图(Transform 父, string 名, Sprite 图)
    {
        var t = 父.Find(名);
        if (t == null || 图 == null) return;
        var img = t.GetComponent<Image>();
        if (img != null) img.sprite = 图;
    }

    /// <summary>递归删掉面板下所有同名节点（重跑脚本时清理上次生成的层）</summary>
    public static void 删(Transform 父, string 名)
    {
        var t = 找(父, 名);
        while (t != null)
        {
            UnityEngine.Object.DestroyImmediate(t.gameObject);
            t = 找(父, 名);
        }
    }

    /// <summary>把 Image 的 alpha 拉回不透明（有些占位图在美术阶段被设成 a=0）</summary>
    public static void 设不透明(Transform 节点)
    {
        if (节点 == null) return;
        var img = 节点.GetComponent<Image>();
        if (img == null) return;
        var 色 = img.color;
        色.a = 1f;
        img.color = 色;
    }

    /// <summary>清空节点下所有子物体（用来丢掉旧的占位格子/预览格子）</summary>
    public static void 清空孩子(Transform 父)
    {
        if (父 == null) return;
        for (int i = 父.childCount - 1; i >= 0; i--)
            UnityEngine.Object.DestroyImmediate(父.GetChild(i).gameObject);
    }

    public static void 排层级(Transform 面板, string[] 层序)    {
        for (int i = 0; i < 层序.Length; i++)
        {
            var t = 面板.Find(层序[i]);
            if (t == null) { Debug.LogWarning("层级顺序里缺少节点：" + 层序[i]); continue; }
            t.SetSiblingIndex(i);
        }
    }

    #endregion

    #region 页签 / 前景

    /// <summary>页签视觉：选中底板 + 其余花饰 + 8 条文字切图，返回生成的节点名（用于排层级）</summary>
    public static List<string> 贴页签(Transform 面板, string 本页)
    {
        var 名表 = new List<string>();
        string 选中图 = null; float 选中X = 0;
        foreach (var 选中 in 页签选中)
            if (选中.名 == 本页) { 选中图 = 选中.图; 选中X = 选中.x; }

        删(面板, "页签底板");
        if (选中图 != null)
        {
            贴图("页签底板", 面板, 选中图, 选中X, 10, 179, 85);
            名表.Add("页签底板");
        }
        else
        {
            Debug.LogError("页签表里没有：" + 本页);
        }

        foreach (var 花 in 页签花饰)
        {
            if (花.名 == 本页) continue;
            var 名 = "页签花饰_" + 花.名;
            删(面板, 名);
            贴图(名, 面板, 花.图, 花.x, 花.y, 花.w, 花.h);
            名表.Add(名);
        }

        foreach (var 字 in 页签文字)
        {
            var 名 = "页签文字_" + 字.名;
            删(面板, 名);
            贴图(名, 面板, 字.图, 字.x, 字.y, 字.w, 字.h);
            名表.Add(名);
        }
        return 名表;
    }

    public static void 贴外框角花(Transform 面板)
    {
        删(面板, "外框角花");
        贴图("外框角花", 面板, "02_前景装饰/外框角花", 0, 0, 1920, 1080);
    }

    /// <summary>背包翻页：上一页/下一页 55x45，页码 1/2 在中间</summary>
    public static void 摆翻页(Transform 面板, string 父路径)
    {
        摆位(找路径(面板, 父路径 + "/上一页"), 365, 983, 55, 45);
        摆位(找路径(面板, 父路径 + "/下一页"), 574, 983, 55, 45);

        var 当前 = 找路径(面板, 父路径 + "/当前页");
        摆位(当前, 463, 996, 20, 18);
        设文字(当前.GetComponent<TextMeshProUGUI>(), 18, 墨色, TextAlignmentOptions.Center);

        var 斜杠 = 找路径(面板, 父路径 + "/分页符");
        摆位(斜杠, 491, 995, 13, 25);
        设文字(斜杠.GetComponent<TextMeshProUGUI>(), 22, new Color32(115, 93, 49, 255), TextAlignmentOptions.Center);

        var 总 = 找路径(面板, 父路径 + "/总页数");
        摆位(总, 514, 996, 20, 18);
        设文字(总.GetComponent<TextMeshProUGUI>(), 18, 墨色, TextAlignmentOptions.Center);
    }

    #endregion

    #region 背包 / 格子 / 主按钮

    /// <summary>背包统一 8 列、112 格（横向间距 2.5714、纵向 13），按行数确定高度</summary>
    public static void 摆背包网格(Transform 面板, string 路径, float x, float y, int 行)
    {
        var 背包 = 找路径(面板, 路径);
        if (背包 == null) { Debug.LogWarning("找不到背包：" + 路径); return; }
        摆位(背包, x, y, 914, 行 * 125 - 13);

        var 网格 = 背包.GetComponent<GridLayoutGroup>();
        if (网格 == null) return;
        网格.padding = new RectOffset(0, 0, 0, 0);
        网格.cellSize = new Vector2(112, 112);
        网格.spacing = new Vector2(2.5714f, 13);
        网格.startCorner = GridLayoutGroup.Corner.UpperLeft;
        网格.startAxis = GridLayoutGroup.Axis.Horizontal;
        网格.childAlignment = TextAnchor.UpperLeft;
        网格.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        网格.constraintCount = 8;
    }

    /// <summary>把背包 item 预制体改成新的 112 格（bg/icon/name/勾/点击热区）</summary>
    public static void 重拼112格(string 预制名, string 勾图)
    {
        var 路径 = 预制名.Contains("/") ? 预制名 : 预制体目录 + 预制名 + ".prefab";
        var root = PrefabUtility.LoadPrefabContents(路径);
        try
        {
            var rt = (RectTransform)root.transform;
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0, 1);
            rt.sizeDelta = new Vector2(112, 112);

            var bg = 找(root.transform, "bg");
            摆位(bg, 0, 0, 112, 112);
            摆位(找(root.transform, "icon"), 7, 25, 98, 55);
            摆位(找(root.transform, "点击热区"), 0, 0, 112, 112);

            var 名 = 找(root.transform, "name");
            if (名 != null)
            {
                摆位(名, 7, 79, 98, 23);
                设文字(名.GetComponent<TextMeshProUGUI>(), 19, 米白, TextAlignmentOptions.Center);
            }

            var 勾 = 找(root.transform, "勾");
            if (勾 != null)
            {
                摆位(勾, -13, -13, 138, 138);
                改图(勾, 勾图);
            }

            foreach (var 装饰 in new[] { "头像", "出战" })
            {
                var t = 找(root.transform, 装饰);
                if (t != null) t.gameObject.SetActive(false);
            }

            PrefabUtility.SaveAsPrefabAsset(root, 路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    /// <summary>主操作按钮：整体尺寸 + 底图 + 居中文字（字坐标相对按钮左上角）</summary>
    public static void 摆主按钮(Transform 面板, string 名, string 图, float x, float y, float w, float h,
        float 字x, float 字y, float 字w, float 字h, float 字号)
    {
        var 按钮 = 找(面板, 名);
        if (按钮 == null) { Debug.LogWarning("找不到按钮：" + 名); return; }
        摆位(按钮, x, y, w, h);
        改图(按钮, 图);
        var 背景 = 按钮.Find("背景");
        if (背景 != null)
        {
            摆位(背景, 0, 0, w, h);
            改图(背景, 图);
        }
        var 字 = 按钮.Find("Text (TMP)");
        if (字 != null)
        {
            摆位(字, 字x, 字y, 字w, 字h);
            设文字(字.GetComponent<TextMeshProUGUI>(), 字号, 浅金, TextAlignmentOptions.Center);
        }
    }

    #endregion

    #region 预览

    /// <summary>
    /// 离屏渲染某个 panel 的预览图。面板脚本组件会被临时禁用，避免 OnEnable 依赖运行期数据报错。
    /// </summary>
    public static void 渲染预览<T>(string 面板名, string 图片路径, Action<Transform> 填充) where T : MonoBehaviour
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(界面路径);
        if (prefab == null) { Debug.LogError("找不到 " + 界面路径); return; }

        // 有未命名且未改动的空场景时无法再叠加新场景，先关掉它
        for (int i = UnityEngine.SceneManagement.SceneManager.sceneCount - 1; i >= 0; i--)
        {
            var 旧场景 = UnityEngine.SceneManagement.SceneManager.GetSceneAt(i);
            if (string.IsNullOrEmpty(旧场景.path) && !旧场景.isDirty)
                UnityEditor.SceneManagement.EditorSceneManager.CloseScene(旧场景, true);
        }

        var 场景 = UnityEditor.SceneManagement.EditorSceneManager.NewScene(
            UnityEditor.SceneManagement.NewSceneSetup.EmptyScene,
            UnityEditor.SceneManagement.NewSceneMode.Additive);

        var camGo = new GameObject("预览相机");
        var cam = camGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 540f;
        cam.nearClipPlane = 0.3f;
        cam.farClipPlane = 2000f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.06f, 0.09f, 0.08f, 1f);
        cam.transform.position = new Vector3(0, 0, -100);

        var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        UnityEditor.SceneManagement.EditorSceneManager.MoveGameObjectToScene(camGo, 场景);
        UnityEditor.SceneManagement.EditorSceneManager.MoveGameObjectToScene(inst, 场景);

        var canvas = inst.transform.Find("Canvas").GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = cam;
        canvas.planeDistance = 100;

        foreach (Transform child in canvas.transform)
            child.gameObject.SetActive(child.name == 面板名);

        var 面板 = canvas.transform.Find(面板名);
        var 组件 = 面板.GetComponent<T>();
        if (组件 != null) 组件.enabled = false;
        面板.gameObject.SetActive(true);
        填充?.Invoke(面板);

        Canvas.ForceUpdateCanvases();
        foreach (var g in 面板.GetComponentsInChildren<LayoutGroup>(true))
            LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)g.transform);

        var rt = new RenderTexture(1920, 1080, 0, RenderTextureFormat.ARGB32);
        cam.targetTexture = rt;
        cam.Render();

        var 旧 = RenderTexture.active;
        RenderTexture.active = rt;
        var tex = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0);
        tex.Apply();
        RenderTexture.active = 旧;
        File.WriteAllBytes(图片路径, tex.EncodeToPNG());

        cam.targetTexture = null;
        UnityEngine.Object.DestroyImmediate(tex);
        rt.Release();
        UnityEngine.Object.DestroyImmediate(rt);

        UnityEditor.SceneManagement.EditorSceneManager.CloseScene(场景, true);
        Debug.Log(面板名 + "预览已生成：" + 图片路径);
    }

    #endregion
}
