using System.Collections.Generic;
using System.IO;
using Config;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 按美术终版「法器洗练_八词条_修改素材_V07/八词条坐标.csv」重排法器洗练panel的词条洗练区域。
/// 标题沿用 TMP 多语言文字；合并底图里烘焙的旧表头与旧双箭头用同色块遮盖后按新坐标重放。
/// 词条行使用独立的八词条预制体，不影响共用同一脚本的仙石重铸panel。
/// 菜单：工具/拼装法器洗练词条区
/// </summary>
public static class 法器洗练词条区拼装
{
    const string 素材目录 = "Assets/Art/美术终版/法器洗练_八词条_修改素材_V07/";
    const string 字体路径 = "Assets/Art/Font/ttf/演示魁本楷书 SDF.asset";
    const string 预制体目录 = "Assets/Resources/Prefabs/Window/炼器/";
    const string 界面路径 = "Assets/Resources/Prefabs/Window/炼器/炼器界面.prefab";
    const string 词条预制体名 = "法器洗练词条Item_八词条";
    const string 预览图片 = "D:/TFSSS/法器洗练词条区_预览.png";

    static readonly Color32 墨色 = new Color32(32, 59, 54, 255);
    static readonly Color32 数值色 = new Color32(8, 104, 82, 255);

    static TMP_FontAsset 字体;

    [MenuItem("工具/拼装法器洗练词条区")]
    public static void 生成()
    {
        AssetDatabase.Refresh();
        设置辅助贴图导入();

        字体 = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(字体路径);
        if (字体 == null) Debug.LogError("找不到 TMP 字体：" + 字体路径);

        var 词条预制体 = 生成词条Item();
        生成界面(词条预制体);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("法器洗练词条区拼装完成");
    }

    #region 基础节点

    static Sprite 取图(string 名)
    {
        var s = AssetDatabase.LoadAssetAtPath<Sprite>(素材目录 + 名 + ".png");
        if (s == null) Debug.LogError("缺少切图：" + 名);
        return s;
    }

    static Transform 找(Transform 父, string 名)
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

    static RectTransform 节点(string 名, Transform 父, float x, float y, float w, float h)
    {
        var go = new GameObject(名, typeof(RectTransform));
        var rt = (RectTransform)go.transform;
        rt.SetParent(父, false);
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = new Vector2(x, -y);
        rt.sizeDelta = new Vector2(w, h);
        return rt;
    }

    static RectTransform 贴图(string 名, Transform 父, Sprite sprite, float x, float y, float w, float h)
    {
        var rt = 节点(名, 父, x, y, w, h);
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.raycastTarget = false;
        return rt;
    }

    static TextMeshProUGUI 文字(string 名, Transform 父, float x, float y, float w, float h, float 字号, Color 色,
        TextAlignmentOptions 对齐 = TextAlignmentOptions.Left)
    {
        var rt = 节点(名, 父, x, y, w, h);
        var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        t.font = 字体;
        t.fontSharedMaterial = 字体.material;
        t.fontSize = 字号;
        t.color = 色;
        t.alignment = 对齐;
        t.enableWordWrapping = false;
        t.overflowMode = TextOverflowModes.Overflow;
        t.raycastTarget = false;
        t.text = "";
        return t;
    }

    static void 加减号自适应(TextMeshProUGUI t, float 最小)
    {
        t.enableAutoSizing = true;
        t.fontSizeMin = 最小;
        t.fontSizeMax = t.fontSize;
    }

    static void 摆位(TextMeshProUGUI t, float x, float y, float w, float h, TextAlignmentOptions 对齐)
    {
        if (t == null) return;
        var rt = (RectTransform)t.transform;
        rt.anchoredPosition = new Vector2(x, -y);
        rt.sizeDelta = new Vector2(w, h);
        t.alignment = 对齐;
    }

    static void 设置辅助贴图导入()
    {
        foreach (var 名 in new[] { "07_底色遮盖_4x4", "08_对照箭头_39x37" })
        {
            var 路径 = 素材目录 + 名 + ".png";
            if (!(AssetImporter.GetAtPath(路径) is TextureImporter ti)) continue;
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.alphaIsTransparency = true;
            ti.mipmapEnabled = false;
            ti.maxTextureSize = 2048;
            // 极小色块必须不压缩，否则同色遮盖会偏色
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.SaveAndReimport();
        }
        AssetDatabase.Refresh();
    }

    #endregion

    #region 词条item

    static GameObject 生成词条Item()
    {
        var root = new GameObject(词条预制体名, typeof(RectTransform));
        var rt = (RectTransform)root.transform;
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1);
        rt.sizeDelta = new Vector2(351, 36);

        贴图("词条行底", root.transform, 取图("02_词条行底_351x36"), 0, 0, 351, 36);

        var 名称 = 文字("info", root.transform, 14, 0, 138, 36, 22, 墨色, TextAlignmentOptions.Left);
        加减号自适应(名称, 14);
        var 数值 = 文字("数值", root.transform, 155, 0, 141, 36, 23, 数值色, TextAlignmentOptions.Right);
        加减号自适应(数值, 14);

        var 锁 = 节点("锁", root.transform, 301, 0, 40, 36);
        var 锁图 = 锁.gameObject.AddComponent<Image>();
        锁图.color = new Color(0, 0, 0, 0);
        锁图.raycastTarget = true;
        var 按钮 = 锁.gameObject.AddComponent<Button>();
        按钮.targetGraphic = 锁图;
        按钮.transition = Selectable.Transition.None;

        var 解锁图标 = 贴图("解锁图标", 锁, 取图("03_词条锁_解锁_40x36"), 0, 0, 40, 36);
        var 锁定图标 = 贴图("锁定图标", 锁, 取图("04_词条锁_锁定_40x36"), 0, 0, 40, 36);
        锁定图标.gameObject.SetActive(false);

        var 无暇 = 文字("无暇", root.transform, 0, 0, 1, 1, 1, Color.white, TextAlignmentOptions.Center);
        无暇.text = "";
        无暇.gameObject.SetActive(false);

        var comp = root.AddComponent<法器洗练词条Item>();
        comp.无暇 = 无暇;
        comp.text = 名称;
        comp.数值 = 数值;
        comp.锁 = 按钮;
        comp.锁定图标 = 锁定图标.gameObject;
        comp.解锁图标 = 解锁图标.gameObject;

        PrefabUtility.SaveAsPrefabAsset(root, 预制体目录 + 词条预制体名 + ".prefab");
        Object.DestroyImmediate(root);
        return AssetDatabase.LoadAssetAtPath<GameObject>(预制体目录 + 词条预制体名 + ".prefab");
    }

    #endregion

    #region 界面

    static void 生成界面(GameObject 词条预制体)
    {
        var root = PrefabUtility.LoadPrefabContents(界面路径);
        try
        {
            var panel = 找(root.transform, "法器洗练panel");
            if (panel == null) { Debug.LogError("炼器界面里找不到 法器洗练panel"); return; }
            var 右 = 找(panel, "右panel");
            if (右 == null) { Debug.LogError("法器洗练panel里找不到 右panel"); return; }

            // 重复执行时先清掉上次生成的节点
            foreach (var 名 in new[] { "箭头遮盖", "当前词条表头遮盖", "当前词条表头底", "洗练结果表头遮盖", "洗练结果表头底" })
            {
                var 旧 = 右.Find(名);
                while (旧 != null)
                {
                    Object.DestroyImmediate(旧.gameObject);
                    旧 = 右.Find(名);
                }
            }

            // 旧合并底图烘焙了 46px 旧表头与旧双箭头：先用同色块盖住，再按新坐标重放
            var 箭头遮盖 = 贴图("箭头遮盖", 右, 取图("07_底色遮盖_4x4"), 1418, 636, 49, 47);
            var 前遮盖 = 贴图("当前词条表头遮盖", 右, 取图("07_底色遮盖_4x4"), 1029, 526, 351, 47);
            var 前表头 = 贴图("当前词条表头底", 右, 取图("01_表头底_351x40"), 1029, 526, 351, 40);
            var 后遮盖 = 贴图("洗练结果表头遮盖", 右, 取图("07_底色遮盖_4x4"), 1506, 526, 351, 47);
            var 后表头 = 贴图("洗练结果表头底", 右, 取图("01_表头底_351x40"), 1506, 526, 351, 40);

            // 逆序置顶到最底层，保证顺序为 箭头遮盖、表头遮盖、表头底
            后表头.SetAsFirstSibling();
            后遮盖.SetAsFirstSibling();
            前表头.SetAsFirstSibling();
            前遮盖.SetAsFirstSibling();
            箭头遮盖.SetAsFirstSibling();

            // 标题保持 TMP 多语言文字，只微调位置到新表头垂直居中
            var 前标题 = 找(右, "当前词条标题") as RectTransform;
            if (前标题 != null) 前标题.anchoredPosition = new Vector2(1047, -531);
            var 后标题 = 找(右, "洗练结果标题") as RectTransform;
            if (后标题 != null) 后标题.anchoredPosition = new Vector2(1524, -531);

            // 无暇文字与数量收进表头右侧，右对齐、垂直居中
            摆位(找(右, "当前无暇")?.GetComponent<TextMeshProUGUI>(), 1244, 526, 60, 40, TextAlignmentOptions.Right);
            摆位(找(右, "洗练前无暇")?.GetComponent<TextMeshProUGUI>(), 1308, 526, 54, 40, TextAlignmentOptions.Right);
            摆位(找(右, "结果无暇")?.GetComponent<TextMeshProUGUI>(), 1721, 526, 60, 40, TextAlignmentOptions.Right);
            摆位(找(右, "洗练后无暇")?.GetComponent<TextMeshProUGUI>(), 1785, 526, 54, 40, TextAlignmentOptions.Right);

            // 词条区：8 行 × 36 + 行距 3 = 309
            摆词条区(右, "当前词条Content", 1029, 词条预制体);
            摆词条区(右, "洗练后词条Content", 1506, 词条预制体);

            // 保留整体下移 8 像素
            var 保留 = (RectTransform)找(右, "保留按钮");
            if (保留 != null) 保留.anchoredPosition = new Vector2(1395, -713);

            // 箭头换成从旧底图取出的原图，整体下移 8 像素
            var 箭头 = 找(右, "箭头");
            if (箭头 != null)
            {
                var 箭头rt = (RectTransform)箭头;
                箭头rt.anchoredPosition = new Vector2(1423, -650);
                箭头rt.sizeDelta = new Vector2(39, 37);
                var img = 箭头.GetComponent<Image>();
                if (img == null) img = 箭头.gameObject.AddComponent<Image>();
                img.sprite = 取图("08_对照箭头_39x37");
                img.raycastTarget = false;
                img.type = Image.Type.Simple;
                img.preserveAspect = false;
            }

            PrefabUtility.SaveAsPrefabAsset(root, 界面路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    static void 摆词条区(Transform 右, string 名, float x, GameObject 词条预制体)
    {
        var t = 找(右, 名);
        if (t == null) { Debug.LogError("找不到 " + 名); return; }

        var rt = (RectTransform)t;
        rt.anchoredPosition = new Vector2(x, -569);
        rt.sizeDelta = new Vector2(351, 309);

        var 竖排 = t.GetComponent<VerticalLayoutGroup>();
        if (竖排 != null)
        {
            竖排.padding = new RectOffset(0, 0, 0, 0);
            竖排.spacing = 3;
            竖排.childAlignment = TextAnchor.UpperLeft;
            竖排.childControlWidth = false;
            竖排.childControlHeight = false;
            竖排.childForceExpandWidth = false;
            竖排.childForceExpandHeight = false;
        }

        var 内容 = t.GetComponent<洗练属性Content>();
        if (内容 != null) 内容.词条Prefab = 词条预制体;
    }

    #endregion

    #region 预览

    [MenuItem("工具/预览法器洗练词条区")]
    public static void 预览()
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(界面路径);
        if (prefab == null) { Debug.LogError("找不到 " + 界面路径); return; }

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
        {
            child.gameObject.SetActive(child.name == "法器洗练panel");
        }

        var panel = canvas.transform.Find("法器洗练panel").GetComponent<法器洗练panel>();
        填预览(panel);

        Canvas.ForceUpdateCanvases();
        foreach (var c in panel.GetComponentsInChildren<洗练属性Content>(true))
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)c.transform);
        }

        var rt = new RenderTexture(1920, 1080, 0, RenderTextureFormat.ARGB32);
        cam.targetTexture = rt;
        cam.Render();

        var 旧 = RenderTexture.active;
        RenderTexture.active = rt;
        var tex = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0);
        tex.Apply();
        RenderTexture.active = 旧;
        File.WriteAllBytes(预览图片, tex.EncodeToPNG());

        cam.targetTexture = null;
        Object.DestroyImmediate(tex);
        rt.Release();
        Object.DestroyImmediate(rt);

        UnityEditor.SceneManagement.EditorSceneManager.CloseScene(场景, true);
        Debug.Log("法器洗练词条区预览已生成：" + 预览图片);
    }

    static List<法器附加属性值> 样例(bool 左)
    {
        var 属性 = 左
            ? new[]
            {
                (法器附加属性Type.暴击伤害, 451.56f), (法器附加属性Type.普通怪增伤, 199.69f),
                (法器附加属性Type.精英怪增伤, 175.42f), (法器附加属性Type.冰霜穿透, 187.88f),
                (法器附加属性Type.暴击伤害, 376.3f), (法器附加属性Type.首领怪增伤, 328.64f),
                (法器附加属性Type.火焰穿透, 142.06f), (法器附加属性Type.最终伤害, 265.83f),
            }
            : new[]
            {
                (法器附加属性Type.精英怪增伤, 186.22f), (法器附加属性Type.普通怪增伤, 199.69f),
                (法器附加属性Type.精英怪增伤, 175.42f), (法器附加属性Type.冰霜穿透, 187.88f),
                (法器附加属性Type.暴击伤害, 376.3f), (法器附加属性Type.首领怪增伤, 361.28f),
                (法器附加属性Type.火焰穿透, 155.64f), (法器附加属性Type.最终伤害, 284.71f),
            };

        var list = new List<法器附加属性值>();
        foreach (var (type, count) in 属性)
        {
            list.Add(new 法器附加属性值
            {
                法器附加属性Type = type,
                count = count,
                锁 = false,
                无暇 = 左 && (type == 法器附加属性Type.冰霜穿透 || type == 法器附加属性Type.最终伤害),
            });
        }
        return list;
    }

    static void 填预览(法器洗练panel panel)
    {
        var 右 = 找(panel.transform, "右panel");
        if (右 == null) return;

        var 保留 = 找(右, "保留按钮");
        if (保留 != null) 保留.gameObject.SetActive(true);
        var 箭头 = 找(右, "箭头");
        if (箭头 != null) 箭头.gameObject.SetActive(true);

        填内容(找(右, "当前词条Content"), 样例(true));
        填内容(找(右, "洗练后词条Content"), 样例(false));

        var 前无暇 = 找(右, "洗练前无暇")?.GetComponent<TextMeshProUGUI>();
        if (前无暇 != null) 前无暇.text = "2";
        var 后无暇 = 找(右, "洗练后无暇")?.GetComponent<TextMeshProUGUI>();
        if (后无暇 != null)
        {
            后无暇.gameObject.SetActive(true);
            后无暇.text = "0";
        }
    }

    static void 填内容(Transform t, List<法器附加属性值> list)
    {
        if (t == null) return;
        var 内容 = t.GetComponent<洗练属性Content>();
        if (内容 == null) return;
        内容.list = list;
        内容.QualityType = QualityType.宇品;
        内容.是否带锁 = true;
        t.gameObject.SetActive(true);
        内容.SetItem();
    }

    #endregion
}
