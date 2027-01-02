using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 按美术终版「洪荒_UI优先调整_10屏程序切图_V02」的 01/02 两屏，把灵兽坊的灵兽panel、孵化panel 换成新的浅青底色底图，
/// 并把原先烤在旧合并底图里的页眉云纹、界面外框、分隔线、主标题菱形、栏目花饰与栏目题补成独立节点。
/// 坐标直接取 layout.json（1920×1080，左上原点），文字一律 TMP + 演示魁本楷书 + 多语言Tool，不引用美术字图。
/// 菜单：工具 / 拼装灵兽坊底色
/// </summary>
public static class 灵兽坊底色拼装
{
    const string 美术根 = "Assets/Art/美术终版/洪荒_UI优先调整_10屏程序切图_V02/新增UI/";
    const string 贴图目录 = "Assets/Resources/Sprite/灵兽坊新/";
    const string 字体路径 = "Assets/Art/Font/ttf/演示魁本楷书 SDF.asset";
    const string 界面路径 = "Assets/Resources/Prefabs/Window/灵兽坊/灵兽坊界面.prefab";
    const string 输出目录 = "d:/TFSSS/.screenshots";

    const string 灵兽底图 = "灵兽坊_灵兽_纯底图_1920x1080";
    const string 孵化底图 = "灵兽坊_孵化_纯底图_1920x1080";

    static readonly Color32 标题金 = new Color32(252, 224, 163, 255);
    static readonly Color32 浅底墨绿 = new Color32(18, 54, 46, 255);
    static readonly Color32 深底墨绿 = new Color32(32, 59, 54, 255);
    static readonly Color32 左列米金 = new Color32(255, 237, 198, 255);
    static readonly Color32 朱红 = new Color32(146, 61, 43, 255);
    static readonly Color32 赭石 = new Color32(130, 100, 52, 255);
    static readonly Color32 青绿 = new Color32(23, 106, 88, 255);
    static readonly Color32 淡墨绿 = new Color32(46, 81, 70, 255);

    static TMP_FontAsset 字体;

    /// <summary>美术切图：源（相对美术根） → 落到 灵兽坊新 目录的文件名。</summary>
    static readonly (string 源, string 名)[] 切图清单 =
    {
        ("00_纯底图/0027_灵兽坊_灵兽_1920x1080.png", 灵兽底图),
        ("00_纯底图/0171_灵兽坊_孵化_1920x1080.png", 孵化底图),
        ("01_独立花饰与分隔线/0028_页眉云纹_534x67.png", "页眉云纹_534x67"),
        ("01_独立花饰与分隔线/0029_独立分隔线_1890x1.png", "独立分隔线_1890x1"),
        ("01_独立花饰与分隔线/0059_独立分隔线_1x817.png", "独立分隔线_1x817"),
        ("01_独立花饰与分隔线/0060_灵兽背包左右花饰_397x11.png", "灵兽背包左右花饰_397x11"),
        ("01_独立花饰与分隔线/0126_幼生期·赤霄焚天蛟左右花饰_542x11.png", "幼生期左右花饰_542x11"),
        ("01_独立花饰与分隔线/0137_资质左右花饰_332x11.png", "资质左右花饰_332x11"),
        ("01_独立花饰与分隔线/0158_界面外框_1902x1062.png", "界面外框_1902x1062"),
        ("01_独立花饰与分隔线/0159_独立分隔线_1920x1.png", "独立分隔线_1920x1"),
        ("01_独立花饰与分隔线/0160_主标题菱形_34x34.png", "主标题菱形_34x34"),
        ("01_独立花饰与分隔线/0169_独立分隔线_1x16.png", "独立分隔线_1x16"),
        ("01_独立花饰与分隔线/0172_独立分隔线_2x983.png", "独立分隔线_2x983"),
        ("01_独立花饰与分隔线/0173_孵化池列表左右花饰_348x11.png", "孵化池列表左右花饰_348x11"),
        ("01_独立花饰与分隔线/0196_孵化信息左右花饰_398x11.png", "孵化信息左右花饰_398x11"),
        ("01_独立花饰与分隔线/0214_独立分隔线_1400x2.png", "独立分隔线_1400x2"),
    };

    /// <summary>一层：贴图名或文字，坐标取美术稿（左上原点）。</summary>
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

    /// <summary>颜色随底色一起变了的控件切图：新包源 → 覆盖 灵兽坊新 里的同名旧图。</summary>
    static readonly (string 源, string 目标)[] 控件切图清单 =
    {
        ("04_品质框与标记/0069_灵兽坊背包_荒品_136x136.png", "灵兽坊背包_荒品_136x136"),
        ("04_品质框与标记/0085_灵兽坊背包_宇品_136x136.png", "灵兽坊背包_宇品_136x136"),
        ("04_品质框与标记/0101_灵兽坊背包_洪品_136x136.png", "灵兽坊背包_洪品_136x136"),
        ("04_品质框与标记/0106_灵兽坊背包选中_洪品_160x160.png", "灵兽坊背包选中_洪品_160x160"),
        ("04_品质框与标记/0222_孵化背包_荒品_129x134.png", "孵化背包_荒品_129x134"),
        ("04_品质框与标记/0256_孵化背包_洪品_129x134.png", "孵化背包_洪品_129x134"),
        ("04_品质框与标记/0235_孵化背包_宙品_129x134.png", "孵化背包_宙品_129x134"),
        ("04_品质框与标记/0198_亲代灵兽_荒品_174x174.png", "亲代灵兽_荒品_174x174"),
        ("02_按钮与控件/0187_孵化池_控件_427x188.png", "孵化池行_常态_427x188"),
        ("02_按钮与控件/0177_孵化池_控件_427x188.png", "孵化池行_选中_427x188"),
        ("02_按钮与控件/0177_孵化池_控件_427x188.png", "孵化池行_选中空闲_427x188"),
        ("02_按钮与控件/0124_分解_控件_184x63.png", "墨绿按钮_172_常态_184x63"),
        ("02_按钮与控件/0154_洗髓_控件_250x78.png", "墨绿按钮_238_常态_250x78"),
        ("02_按钮与控件/0150_进化_控件_254x82.png", "金色按钮_238_常态_252x80"),
        ("02_按钮与控件/0055_砸蛋_控件_188x67.png", "金色按钮_172_常态_186x65"),
        ("02_按钮与控件/0062_所有元素_控件_176x48.png", "筛选框_176_收起_176x48"),
        ("02_按钮与控件/0062_所有元素_控件_176x48.png", "筛选框_176_展开_176x48"),
        ("02_按钮与控件/0216_所有性别_控件_168x48.png", "筛选框_168_收起_168x48"),
        ("02_按钮与控件/0216_所有性别_控件_168x48.png", "筛选框_168_展开_168x48"),
        ("02_按钮与控件/0116_上一页_控件_51x42.png", "上一页_常态_51x42"),
        ("02_按钮与控件/0120_下一页_控件_51x42.png", "下一页_常态_51x42"),
        ("02_按钮与控件/0184_孵化池_控件_209x12.png", "深底进度槽_209x12"),
        ("02_按钮与控件/0052_砸蛋数量_控件_467x16.png", "数量轨道_468x8"),
        ("02_按钮与控件/0143_锁定最终伤害_控件_19x24.png", "资质锁_解锁_19x24"),
    };

    /// <summary>浅底上的文字改写墨绿：路径片段 → 颜色。未命中的文字保持原色（深底上的浅色字）。</summary>
    static readonly (string 路径, Color32 色)[] 文字着色 =
    {
        ("灵兽panel/右panel/bg/content/最终伤害资质", 深底墨绿),
        ("灵兽panel/右panel/bg/content/暴击伤害资质", 深底墨绿),
        ("灵兽panel/右panel/bg/content/元素伤害资质", 深底墨绿),
        ("灵兽panel/右panel/bg/content/品级/Text", 深底墨绿),
        ("灵兽panel/右panel/bg/content/血脉/Text", 深底墨绿),
        ("灵兽panel/右panel/bg/content/元素/Text", 深底墨绿),
        ("灵兽panel/右panel/bg/content/品级/count", 朱红),
        ("灵兽panel/右panel/bg/content/血脉/count", 朱红),
        ("灵兽panel/右panel/bg/content/元素/count", 朱红),
        ("灵兽panel/右panel/bg/content/道龄", 深底墨绿),
        ("灵兽panel/右panel/bg/content/介绍", 深底墨绿),
        ("灵兽panel/右panel/bg/content/资质title", 深底墨绿),
        ("灵兽panel/底部/num", 浅底墨绿),
        ("灵兽panel/血晶/count", 浅底墨绿),
        ("灵兽panel/tip", 淡墨绿),
        ("孵化panel/孵化信息/bg/孵化个数/count", 深底墨绿),        ("孵化panel/孵化父母panel/bg/content/父/content/text", 深底墨绿),
        ("孵化panel/孵化父母panel/bg/content/母/content/text", 深底墨绿),
        ("孵化panel/孵化父母panel/bg/content/父系灵兽", 赭石),
        ("孵化panel/孵化父母panel/bg/content/母系灵兽", 赭石),
        ("孵化panel/孵化父母panel/bg/content/父/", 深底墨绿),
        ("孵化panel/孵化父母panel/bg/content/母/", 深底墨绿),
        ("孵化panel/孵化信息/bg/孵化进度", 深底墨绿),
        ("孵化panel/孵化信息/bg/count", 青绿),
        ("孵化panel/tip1", 淡墨绿),
    };

    /// <summary>两片共用的页眉：页眉云纹、顶栏分隔线、主标题菱形、灵兽坊题字、顶栏竖分隔线。</summary>
    static 花饰层[] 页眉花饰()
    {
        return new[]
        {
            花饰层.图表("页眉云纹_534x67", 1371, 14, 534, 67),
            花饰层.图表("独立分隔线_1920x1", 0, 81, 1920, 1),
            花饰层.图表("主标题菱形_34x34", 43, 27, 34, 34),
            花饰层.文字("灵兽坊", 212, 34, 标题金, 97, 26, 125, 36),
            花饰层.图表("独立分隔线_1x16", 1808, 38, 1, 16),
        };
    }

    static 花饰层[] 灵兽花饰()
    {
        var 层 = new System.Collections.Generic.List<花饰层>(页眉花饰());
        层.Add(花饰层.图表("独立分隔线_1890x1", 15, 247, 1890, 1));
        层.Add(花饰层.图表("独立分隔线_1x817", 1054, 248, 1, 817));
        层.Add(花饰层.图表("灵兽背包左右花饰_397x11", 336, 291, 397, 11));
        层.Add(花饰层.文字("灵兽背包", 260, 30, 浅底墨绿, 471, 283, 125, 28));
        层.Add(花饰层.图表("幼生期左右花饰_542x11", 1209, 296, 542, 11));
        层.Add(花饰层.图表("资质左右花饰_332x11", 1314, 662, 332, 11));
        层.Add(花饰层.文字("资质", 642, 30, 深底墨绿, 1451, 653, 58, 30));
        return 层.ToArray();
    }

    static 花饰层[] 孵化花饰()
    {
        var 层 = new System.Collections.Generic.List<花饰层>(页眉花饰());
        层.Add(花饰层.图表("独立分隔线_2x983", 503, 82, 2, 983));
        层.Add(花饰层.图表("孵化池列表左右花饰_348x11", 85, 128, 348, 11));
        层.Add(花饰层.文字("孵化池列表", 982, 30, 左列米金, 177, 119, 163, 30));
        层.Add(花饰层.图表("孵化信息左右花饰_398x11", 1006, 122, 398, 11));
        层.Add(花饰层.文字("孵化信息", 647, 30, 深底墨绿, 1140, 114, 127, 28));
        层.Add(花饰层.图表("独立分隔线_1400x2", 505, 423, 1400, 2));
        层.Add(花饰层.文字("灵兽背包", 260, 30, 浅底墨绿, 562, 453, 122, 27));
        return 层.ToArray();
    }

    [MenuItem("工具/拼装灵兽坊底色")]
    public static void 生成()
    {
        导入切图();
        字体 = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(字体路径);
        if (字体 == null) { Debug.LogError("找不到 TMP 字体：" + 字体路径); return; }

        var 界面 = PrefabUtility.LoadPrefabContents(界面路径);
        try
        {
            var bg = 界面.transform.Find("Canvas/bg");
            重做panel(bg.Find("灵兽panel"), 灵兽底图, 灵兽花饰());
            重做panel(bg.Find("孵化panel"), 孵化底图, 孵化花饰());
            对齐主按钮(bg);
            改写文字色(bg);
            PrefabUtility.SaveAsPrefabAsset(界面, 界面路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(界面);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        出图();
        Debug.Log("灵兽坊灵兽/孵化底色拼装完成");
    }

    #region 素材

    static void 导入切图()
    {
        if (!AssetDatabase.IsValidFolder(贴图目录.TrimEnd('/')))
        {
            AssetDatabase.CreateFolder("Assets/Resources/Sprite", "灵兽坊新");
        }

        foreach (var 项 in 切图清单)
        {
            string 目标 = 贴图目录 + 项.名 + ".png";
            if (AssetDatabase.LoadAssetAtPath<Texture2D>(目标) != null) continue;
            string 源 = 美术根 + 项.源;
            if (AssetDatabase.LoadAssetAtPath<Texture2D>(源) == null) { Debug.LogError("缺少美术切图：" + 源); continue; }
            AssetDatabase.CopyAsset(源, 目标);
        }

        // 颜色随底色变了的控件切图：直接覆盖同名旧图，引用它的预制体无需改动
        foreach (var 项 in 控件切图清单)
        {
            string 目标 = 贴图目录 + 项.目标 + ".png";
            string 源 = 美术根 + 项.源;
            if (AssetDatabase.LoadAssetAtPath<Texture2D>(源) == null) { Debug.LogError("缺少控件切图：" + 源); continue; }
            File.Copy(源, 目标, true);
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
        if (panel == null) { Debug.LogError("找不到 panel：" + (panel == null ? "null" : panel.name)); return; }

        var 底图 = panel.Find("V03_合并底图") ?? panel.Find("纯底图");
        if (底图 == null) { Debug.LogError(panel.name + " 找不到底图节点"); return; }
        底图.name = "纯底图";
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

        // 幼生期·灵兽名（运行时数据）只对齐到新稿位置与字号，文字仍由原节点持有
        var 幼生期题 = panel.Find("右panel/bg/content/name/Image/Text (TMP)");
        if (幼生期题 != null)
        {
            var rt = (RectTransform)幼生期题;
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0, 1);
            rt.anchoredPosition = new Vector2(1345, -287);
            rt.sizeDelta = new Vector2(272, 30);
            var t = 幼生期题.GetComponent<TextMeshProUGUI>();
            if (t != null) { t.fontSize = 30; t.color = 深底墨绿; t.alignment = TextAlignmentOptions.Center; }
        }
    }

    /// <summary>主按钮换成新切图后按新稿尺寸归位。</summary>
    static void 对齐主按钮(Transform bg)
    {
        var 进化 = bg.Find("灵兽panel/右panel/bg/content/进化Button") as RectTransform;
        if (进化 != null) { 进化.anchoredPosition = new Vector2(1202, -910); 进化.sizeDelta = new Vector2(254, 82); }

        var 砸蛋 = bg.Find("灵兽panel/蛋信息/bg/砸蛋按钮") as RectTransform;
        if (砸蛋 != null) { 砸蛋.anchoredPosition = new Vector2(1327, -166); 砸蛋.sizeDelta = new Vector2(188, 67); }
    }

    /// <summary>浅底区域的浅色字改写墨绿，深底区域保持原色。</summary>
    static void 改写文字色(Transform bg)
    {
        foreach (var 项 in 文字着色)
        {
            foreach (var t in bg.GetComponentsInChildren<TMP_Text>(true))
            {
                var 路径 = 取路径(t.transform, bg);
                if (!路径.Contains(项.路径)) continue;
                t.color = 项.色;
            }
        }
    }

    static string 取路径(Transform t, Transform 根)
    {
        var 路径 = t.name;
        while (t.parent != null && t.parent != 根)
        {
            t = t.parent;
            路径 = t.name + "/" + 路径;
        }
        return 路径;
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

    /// <summary>把两片各渲一张 1920×1080 图，便于与新稿回拼预览比对。</summary>
    static void 出图()
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(界面路径);
        if (prefab == null) { Debug.LogError("找不到界面预制体"); return; }

        var go = Object.Instantiate(prefab);
        var canvas = go.transform.GetChild(0).GetComponent<Canvas>();
        var 相机节点 = new GameObject("灵兽坊预览相机", typeof(Camera));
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

        var 灵兽 = go.transform.Find("Canvas/bg/灵兽panel");
        var 孵化 = go.transform.Find("Canvas/bg/孵化panel");
        var 灵兽页签 = go.transform.Find("Canvas/灵兽Button/页签状态");
        var 孵化页签 = go.transform.Find("Canvas/孵化Button/页签状态");

        void 切页(bool 灵兽页)
        {
            if (灵兽 != null) 灵兽.gameObject.SetActive(灵兽页);
            if (孵化 != null) 孵化.gameObject.SetActive(!灵兽页);
            if (灵兽页签 != null)
            {
                灵兽页签.Find("选中").gameObject.SetActive(灵兽页);
                灵兽页签.Find("常态").gameObject.SetActive(!灵兽页);
            }
            if (孵化页签 != null)
            {
                孵化页签.Find("选中").gameObject.SetActive(!灵兽页);
                孵化页签.Find("常态").gameObject.SetActive(灵兽页);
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

        切页(true);
        存图("预览_灵兽坊_灵兽_底色.png");
        切页(false);
        存图("预览_灵兽坊_孵化_底色.png");

        Object.DestroyImmediate(go);
        Object.DestroyImmediate(相机节点);
    }

    #endregion
}
