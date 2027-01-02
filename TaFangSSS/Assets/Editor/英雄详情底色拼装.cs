using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 按美术终版「洪荒_UI优先调整_10屏程序切图_V02」的 03/04/05 三屏，把 HeroWindow 里英雄详情的
/// 法器panel、功法panel、灵兽panel 换成新的纯底图，并把原先烤在旧合并底图里的页眉云纹、界面外框、
/// 顶栏分隔线、主标题菱形、各栏花饰、内容分隔线与静态标题补成独立节点。
/// 坐标取 layout.json（1920×1080，左上原点）；标题一律 TMP + 演示魁本楷书 + 多语言Tool。
/// 菜单：工具 / 拼装英雄详情底色
/// </summary>
public static class 英雄详情底色拼装
{
    const string 美术根 = "Assets/Art/美术终版/洪荒_UI优先调整_10屏程序切图_V02/新增UI/";
    const string 贴图目录 = "Assets/Resources/Sprite/英雄详情新/";
    const string 字体路径 = "Assets/Art/Font/ttf/演示魁本楷书 SDF.asset";
    const string 界面路径 = "Assets/Resources/Prefabs/Window/HeroWindow.prefab";
    const string 输出目录 = "d:/TFSSS/.screenshots";

    static readonly Color32 标题金 = new Color32(252, 224, 163, 255);
    static readonly Color32 左列米金 = new Color32(255, 237, 198, 255);
    static readonly Color32 深底墨绿 = new Color32(32, 59, 54, 255);

    static TMP_FontAsset 字体;

    /// <summary>纯底图：直接覆盖旧底图，prefab 里的引用不用改。</summary>
    static readonly (string 源, string 目标)[] 底图清单 =
    {
        ("00_纯底图/0287_英雄_法器_1920x1080.png", "法器底图"),
        ("00_纯底图/0404_英雄_功法_1920x1080.png", "功法底图"),
        ("00_纯底图/0449_英雄_灵兽_1920x1080.png", "灵兽底图"),
    };

    /// <summary>装饰切图：源（相对美术根） → 落到 英雄详情新 目录的文件名。</summary>
    static readonly (string 源, string 名)[] 切图清单 =
    {
        ("01_独立花饰与分隔线/0028_页眉云纹_534x67.png", "页眉云纹_534x67"),
        ("01_独立花饰与分隔线/0158_界面外框_1902x1062.png", "界面外框_1902x1062"),
        ("01_独立花饰与分隔线/0159_独立分隔线_1920x1.png", "独立分隔线_1920x1"),
        ("01_独立花饰与分隔线/0160_主标题菱形_34x34.png", "主标题菱形_34x34"),
        ("01_独立花饰与分隔线/0169_独立分隔线_1x16.png", "独立分隔线_1x16"),
        ("01_独立花饰与分隔线/0288_独立分隔线_2x983.png", "独立分隔线_2x983"),
        ("01_独立花饰与分隔线/0289_英雄列表左右花饰_312x11.png", "英雄列表左右花饰_312x11"),
        ("01_独立花饰与分隔线/0328_当前法器左右花饰_397x11.png", "当前法器左右花饰_397x11"),
        ("01_独立花饰与分隔线/0343_独立分隔线_1413x2.png", "独立分隔线_1413x2"),
        ("01_独立花饰与分隔线/0377_内容分隔饰线_1302x25.png", "内容分隔饰线_1302x25"),
        ("01_独立花饰与分隔线/0406_功法详情左右花饰_397x11.png", "功法详情左右花饰_397x11"),
        ("01_独立花饰与分隔线/0413_内容分隔饰线_1x200.png", "内容分隔饰线_1x200"),
        ("01_独立花饰与分隔线/0432_功法背包左右花饰_397x11.png", "功法背包左右花饰_397x11"),
        ("01_独立花饰与分隔线/0450_灵兽详情左右花饰_397x11.png", "灵兽详情左右花饰_397x11"),
        ("03_面板与格位/0422_内容面板_1283x135.png", "内容面板_1283x135"),
        ("03_面板与格位/0463_内容行_1301x69.png", "内容行_1301x69"),
    };

    /// <summary>一层：贴图或标题文字，坐标取美术稿（左上原点）。</summary>
    struct 花饰层
    {
        public string 图;
        public string 文;
        public int 多语言Key;
        public float 字号;
        public Color32 色;
        public float x, y, w, h;

        public static 花饰层 图表(string 图名, float x, float y, float w, float h)
            => new 花饰层 { 图 = 图名, x = x, y = y, w = w, h = h };

        public static 花饰层 文字(string 文, int key, float 字号, Color32 色, float x, float y, float w, float h)
            => new 花饰层 { 文 = 文, 多语言Key = key, 字号 = 字号, 色 = 色, x = x, y = y, w = w, h = h };
    }

    /// <summary>三屏共用的页眉、左列分隔与英雄列表题。</summary>
    static 花饰层[] 公共花饰()
    {
        return new[]
        {
            花饰层.图表("页眉云纹_534x67", 1371, 14, 534, 67),
            花饰层.图表("独立分隔线_1920x1", 0, 81, 1920, 1),
            花饰层.图表("主标题菱形_34x34", 43, 27, 34, 34),
            花饰层.文字("英雄详情", 229, 34, 标题金, 97, 24, 168, 39),
            花饰层.图表("独立分隔线_1x16", 1808, 38, 1, 16),
            花饰层.图表("独立分隔线_2x983", 488, 82, 2, 983),
            花饰层.图表("英雄列表左右花饰_312x11", 98, 126, 312, 11),
            花饰层.文字("英雄列表", 309, 26, 左列米金, 189, 117, 129, 30),
        };
    }

    static 花饰层[] 法器花饰()
    {
        var 层 = new System.Collections.Generic.List<花饰层>(公共花饰());
        层.Add(花饰层.图表("当前法器左右花饰_397x11", 999, 126, 397, 11));
        层.Add(花饰层.文字("当前法器", 251, 26, 深底墨绿, 1139, 117, 122, 30));
        层.Add(花饰层.图表("独立分隔线_1413x2", 490, 426, 1413, 2));
        层.Add(花饰层.图表("内容分隔饰线_1302x25", 541, 878, 1302, 25));
        层.Add(花饰层.文字("法器排序", 983, 24, 深底墨绿, 574, 877, 112, 26));
        return 层.ToArray();
    }

    static 花饰层[] 功法花饰()
    {
        var 层 = new System.Collections.Generic.List<花饰层>(公共花饰());
        层.Add(花饰层.图表("功法详情左右花饰_397x11", 999, 132, 397, 11));
        层.Add(花饰层.文字("功法详情", 262, 26, 深底墨绿, 1134, 123, 127, 30));
        层.Add(花饰层.图表("内容分隔饰线_1x200", 1293, 216, 1, 200));
        层.Add(花饰层.图表("内容面板_1283x135", 556, 466, 1283, 135));
        层.Add(花饰层.图表("独立分隔线_1413x2", 490, 621, 1413, 2));
        层.Add(花饰层.图表("功法背包左右花饰_397x11", 998, 667, 397, 11));
        层.Add(花饰层.文字("功法背包", 250, 26, 深底墨绿, 1133, 659, 125, 28));
        return 层.ToArray();
    }

    static 花饰层[] 灵兽花饰()
    {
        var 层 = new System.Collections.Generic.List<花饰层>(公共花饰());
        层.Add(花饰层.图表("灵兽详情左右花饰_397x11", 999, 127, 397, 11));
        层.Add(花饰层.文字("灵兽详情", 259, 26, 深底墨绿, 1134, 118, 127, 30));
        层.Add(花饰层.图表("内容分隔饰线_1x200", 1281, 198, 1, 200));
        层.Add(花饰层.图表("内容行_1301x69", 547, 438, 1301, 69));
        层.Add(花饰层.图表("独立分隔线_1413x2", 490, 528, 1413, 2));
        return 层.ToArray();
    }

    [MenuItem("工具/拼装英雄详情底色")]
    public static void 生成()
    {
        导入切图();
        字体 = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(字体路径);
        if (字体 == null) { Debug.LogError("找不到 TMP 字体：" + 字体路径); return; }

        var 界面 = PrefabUtility.LoadPrefabContents(界面路径);
        try
        {
            var bg = 界面.transform.Find("Canvas/英雄详情界面");
            if (bg == null) { Debug.LogError("HeroWindow 缺少 Canvas/英雄详情界面"); return; }

            重做panel(bg.Find("法器panel"), "法器底图", 法器花饰());
            重做panel(bg.Find("功法panel"), "功法底图", 功法花饰());
            重做panel(bg.Find("灵兽panel"), "灵兽底图", 灵兽花饰());
            对齐已有标题(bg);
            PrefabUtility.SaveAsPrefabAsset(界面, 界面路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(界面);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        出图();
        Debug.Log("英雄详情法器/功法/灵兽底色拼装完成");
    }

    #region 素材

    static void 导入切图()
    {
        // 纯底图直接覆盖旧图，prefab 引用保持不变
        foreach (var 项 in 底图清单)
        {
            string 源 = 美术根 + 项.源;
            string 目标 = 贴图目录 + 项.目标 + ".png";
            if (AssetDatabase.LoadAssetAtPath<Texture2D>(源) == null) { Debug.LogError("缺少纯底图：" + 源); continue; }
            if (AssetDatabase.LoadAssetAtPath<Texture2D>(目标) == null) { Debug.LogError("缺少旧底图：" + 目标); continue; }
            File.Copy(源, 目标, true);
        }

        foreach (var 项 in 切图清单)
        {
            string 目标 = 贴图目录 + 项.名 + ".png";
            if (AssetDatabase.LoadAssetAtPath<Texture2D>(目标) != null) continue;
            string 源 = 美术根 + 项.源;
            if (AssetDatabase.LoadAssetAtPath<Texture2D>(源) == null) { Debug.LogError("缺少美术切图：" + 源); continue; }
            AssetDatabase.CopyAsset(源, 目标);
        }

        AssetDatabase.Refresh();

        foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { 贴图目录.TrimEnd('/') }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (!(AssetImporter.GetAtPath(path) is TextureImporter ti)) continue;
            bool 脏 = false;
            if (ti.textureType != TextureImporterType.Sprite) { ti.textureType = TextureImporterType.Sprite; 脏 = true; }
            if (ti.spriteImportMode != SpriteImportMode.Single) { ti.spriteImportMode = SpriteImportMode.Single; 脏 = true; }
            if (!ti.alphaIsTransparency) { ti.alphaIsTransparency = true; 脏 = true; }
            if (ti.mipmapEnabled) { ti.mipmapEnabled = false; 脏 = true; }
            if (ti.maxTextureSize < 2048) { ti.maxTextureSize = 2048; 脏 = true; }
            if (ti.textureCompression != TextureImporterCompression.Uncompressed) { ti.textureCompression = TextureImporterCompression.Uncompressed; 脏 = true; }
            if (脏) ti.SaveAndReimport();
        }

        AssetDatabase.Refresh();
    }

    static Sprite 取图(string 名)
    {
        var s = AssetDatabase.LoadAssetAtPath<Sprite>(贴图目录 + 名 + ".png");
        if (s == null) Debug.LogError("缺少切图：" + 名);
        return s;
    }

    #endregion

    #region 拼装

    static void 重做panel(Transform panel, string 底图名, 花饰层[] 花饰)
    {
        if (panel == null) { Debug.LogError("找不到 panel"); return; }

        var 底图 = panel.Find("bg");
        if (底图 == null) { Debug.LogError(panel.name + " 找不到 bg 底图节点"); return; }
        var 底图图 = 底图.GetComponent<Image>();
        if (底图图 != null) 底图图.sprite = 取图(底图名);
        铺满(底图);

        var 旧组 = panel.Find("花饰标题");
        if (旧组 != null) Object.DestroyImmediate(旧组.gameObject);
        var 组 = 节点("花饰标题", panel, 0, 0, 1920, 1080);
        组.SetSiblingIndex(1);

        foreach (var 层 in 花饰)
        {
            if (!string.IsNullOrEmpty(层.图))
            {
                贴图(层.图, 组, 取图(层.图), 层.x, 层.y, 层.w, 层.h);
            }
            else
            {
                var t = 文字(层.文, 组, 层.多语言Key, 层.字号, 层.色, 层.x, 层.y, 层.w, 层.h);
                t.text = Config.多语言Config.Get多语言(层.多语言Key);
            }
        }

        // 界面外框压在最上层
        var 旧外框 = panel.Find("界面外框");
        if (旧外框 != null) Object.DestroyImmediate(旧外框.gameObject);
        贴图("界面外框", panel, 取图("界面外框_1902x1062"), 9, 9, 1902, 1062);
    }

    /// <summary>背包标题原本就是独立节点，只按新稿归位，文字逻辑不动。</summary>
    static void 对齐已有标题(Transform win)
    {
        var 法器背包 = win.Find("法器panel/装备背包/bg/法器背包") as RectTransform;
        if (法器背包 != null) { 法器背包.anchoredPosition = new Vector2(545, -461); 法器背包.sizeDelta = new Vector2(123, 27); }

        var 灵兽背包 = win.Find("灵兽panel/灵兽背包") as RectTransform;
        if (灵兽背包 != null) { 灵兽背包.anchoredPosition = new Vector2(542, -564); 灵兽背包.sizeDelta = new Vector2(122, 27); }

        var 灵兽增幅 = win.Find("灵兽panel/灵兽增幅 ＝ 道龄 × 资质") as RectTransform;
        if (灵兽增幅 != null) { 灵兽增幅.anchoredPosition = new Vector2(1624, -566); 灵兽增幅.sizeDelta = new Vector2(227, 21); }
    }

    static void 铺满(Transform t)
    {
        var rt = (RectTransform)t;
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = new Vector2(1920, 1080);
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

    static Image 贴图(string 名, Transform 父, Sprite sprite, float x, float y, float w, float h)
    {
        var rt = 节点(名, 父, x, y, w, h);
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.raycastTarget = false;
        return img;
    }

    static TextMeshProUGUI 文字(string 文, Transform 父, int key, float 字号, Color32 色, float x, float y, float w, float h)
    {
        var rt = 节点(文, 父, x, y, w, h);
        var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        t.font = 字体;
        t.fontSharedMaterial = 字体.material;
        t.fontSize = 字号;
        t.color = 色;
        t.alignment = TextAlignmentOptions.Center;
        t.enableWordWrapping = false;
        t.overflowMode = TextOverflowModes.Overflow;
        t.raycastTarget = false;
        t.text = "";

        if (key > 0)
        {
            var tool = rt.gameObject.AddComponent<多语言Tool>();
            tool.多语言Key = key;
            tool.text = t;
        }
        return t;
    }

    #endregion

    #region 对照出图

    /// <summary>三片各渲一张 1920×1080 图，便于与新稿回拼预览比对。</summary>
    static void 出图()
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(界面路径);
        if (prefab == null) { Debug.LogError("找不到界面预制体"); return; }

        var go = Object.Instantiate(prefab);
        var canvas = go.transform.GetChild(0).GetComponent<Canvas>();
        var 相机节点 = new GameObject("英雄详情预览相机", typeof(Camera));
        var 相机 = 相机节点.GetComponent<Camera>();
        相机.orthographic = true;
        相机.orthographicSize = 5.4f;
        相机.clearFlags = CameraClearFlags.SolidColor;
        相机.backgroundColor = new Color(0.08f, 0.1f, 0.09f, 1);
        相机节点.transform.position = new Vector3(0, 0, -10);
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = 相机;
        canvas.planeDistance = 20;
        var 缩放 = canvas.GetComponent<CanvasScaler>();
        if (缩放 != null) { 缩放.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize; 缩放.scaleFactor = 1; }

        var win = go.transform.Find("Canvas/英雄详情界面");
        if (win == null) { Debug.LogError("找不到 英雄详情界面"); return; }
        win.gameObject.SetActive(true);

        var 页签区 = win.Find("按钮区域");
        string[] 页签名 = { "详情", "属性", "境界", "功法", "法器", "灵兽" };
        string[] 面板名 = { "详情panel", "属性panel", "技能panel", "功法panel", "法器panel", "灵兽panel" };

        void 切页(int 目标)
        {
            for (int i = 0; i < 页签名.Length; i++)
            {
                var 板 = win.Find(面板名[i]);
                if (板 != null) 板.gameObject.SetActive(i == 目标);
                if (页签区 != null)
                {
                    var 常态 = 页签区.Find(页签名[i] + "按钮");
                    if (常态 != null) 常态.gameObject.SetActive(i != 目标);
                    var 亮 = 页签区.Find(页签名[i] + "亮");
                    if (亮 != null) 亮.gameObject.SetActive(i == 目标);
                }
            }
            Canvas.ForceUpdateCanvases();
        }

        void 存图(string 文件名)
        {
            var rt = new RenderTexture(1920, 1080, 24);
            相机.targetTexture = rt;
            相机.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0);
            tex.Apply();
            Directory.CreateDirectory(输出目录);
            File.WriteAllBytes(输出目录 + "/" + 文件名, tex.EncodeToPNG());
            RenderTexture.active = null;
            相机.targetTexture = null;
            Object.DestroyImmediate(rt);
            Object.DestroyImmediate(tex);
        }

        切页(4);
        存图("预览_英雄详情_法器_底色.png");
        切页(3);
        存图("预览_英雄详情_功法_底色.png");
        切页(5);
        存图("预览_英雄详情_灵兽_底色.png");

        Object.DestroyImmediate(go);
        Object.DestroyImmediate(相机节点);
    }

    #endregion
}
