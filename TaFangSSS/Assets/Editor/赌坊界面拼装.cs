using System.Collections.Generic;
using System.IO;
using Config;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 按美术终版「洪荒_三套UI_程序交接/赌坊」的 layout.json 1:1 重拼赌坊界面。
/// 坐标全部为 1920×1080 左上角原点，节点用左上锚点+左上枢轴，anchoredPosition=(x,-y)。
/// 覆盖：主界面（页眉/赌坊列表/商店/仓盘/资源栏/操作按钮）、藏品百科面板、藏品仓库面板、赌坊详情弹窗、退出赌坊弹窗。
/// 菜单：工具 / 拼装赌坊界面
/// </summary>
public static class 赌坊界面拼装
{
    const string 交接根 = "Assets/Art/美术终版/洪荒_三套UI_程序交接/赌坊/程序交接/";
    const string 切图根 = 交接根 + "新增UI/";
    const string 图标根 = 交接根 + "校对图标/";
    const string 贴图根 = "Assets/Resources/Sprite/赌坊新/";
    const string 字体路径 = "Assets/Art/Font/ttf/演示魁本楷书 SDF.asset";
    const string 提亮材质路径 = "Assets/Shaders/UIBrightness.mat";
    const string 窗口目录 = "Assets/Resources/Prefabs/Window/赌坊/";
    const string 界面路径 = 窗口目录 + "赌坊界面.prefab";

    // 主要文字色
    static readonly Color32 标题金 = new Color32(252, 224, 163, 255);
    static readonly Color32 页签亮 = new Color32(255, 227, 171, 255);
    static readonly Color32 页签暗 = new Color32(228, 227, 205, 255);
    static readonly Color32 仓库页签 = new Color32(248, 220, 158, 255);
    static readonly Color32 墨色 = new Color32(32, 59, 54, 255);
    static readonly Color32 深墨 = new Color32(20, 60, 52, 255);
    static readonly Color32 褐金 = new Color32(128, 83, 36, 255);
    static readonly Color32 按钮字 = new Color32(255, 237, 198, 255);

    // 仓格：82 切图 + 5 间距
    const float 格距 = 87f;
    const float 格间隙 = 5f;

    // 主界面分区左上角
    const float 仓X = 977f, 仓Y = 161f;
    const float 商X = 408f, 商Y = 167f;
    const float 信X = 413f, 信Y = 658f;

    // 品质从低到高，与 QualityType 1~8 对应
    static readonly string[] 品质名 = { "", "黄品", "玄品", "地品", "天品", "宇品", "宙品", "洪品", "荒品" };
    static readonly string[] 品质字 = { "", "黄", "玄", "地", "天", "宇", "宙", "洪", "荒" };
    static readonly Color32[] 品质字色 =
    {
        new Color32(0, 0, 0, 0),
        new Color32(208, 203, 189, 255), new Color32(140, 193, 154, 255), new Color32(128, 178, 226, 255),
        new Color32(181, 153, 235, 255), new Color32(225, 177, 109, 255), new Color32(236, 157, 187, 255),
        new Color32(229, 130, 102, 255), new Color32(255, 237, 187, 255),
    };

    static readonly Vector2Int[] 藏品尺寸 =
    {
        new Vector2Int(1, 1), new Vector2Int(1, 2), new Vector2Int(2, 1),
        new Vector2Int(1, 3), new Vector2Int(3, 1), new Vector2Int(2, 2),
        new Vector2Int(3, 3), new Vector2Int(2, 4), new Vector2Int(4, 2),
        new Vector2Int(2, 5), new Vector2Int(5, 2),
    };

    static TMP_FontAsset 字体;
    static Material 提亮材质;

    static readonly (string 源, string 目标)[] 目录映射 =
    {
        ("01_界面底图", "底图"),
        ("02_十二坊/02_列表底框", "十二坊/列表底框"),
        ("02_十二坊/03_选中框", "十二坊"),
        ("02_十二坊/04_列表建筑", "十二坊/列表建筑"),
        ("03_操作控件", "控件"),
        ("04_标题花饰与分隔", "花饰"),
        ("05_商店", "商店"),
        ("06_藏品百科", "百科"),
        ("07_藏品条目", "条目"),
        ("08_藏品仓库", "仓库"),
        ("09_仓格八品质", "仓格"),
        ("10_仓格附层", "附层"),
        ("11_交互状态", "状态"),
        ("12_弹窗", "弹窗"),
    };

    [MenuItem("工具/拼装赌坊界面")]
    public static void 生成()
    {
        AssetDatabase.Refresh();
        导入切图();
        字体 = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(字体路径);
        if (字体 == null) Debug.LogError("找不到 TMP 字体：" + 字体路径);
        提亮材质 = AssetDatabase.LoadAssetAtPath<Material>(提亮材质路径);
        if (提亮材质 == null) Debug.LogError("找不到提亮材质：" + 提亮材质路径);

        重做赌坊item();
        重做商品item();
        重做道具信息item();
        重做藏品预制体();
        重做轮廓筛选预制体();
        重做仓库item();
        重做仓库种类item();
        重做百科item();
        重做界面();
        重做百科面板();
        重做仓库面板();
        重做详情弹窗();
        重做确认弹窗();
        重做退出弹窗();
        全量补提亮();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("赌坊界面拼装完成");
    }

    #region 切图

    static void 导入切图()
    {
        foreach (var 项 in 目录映射)
        {
            string 源 = 切图根 + 项.源;
            if (!Directory.Exists(源)) { Debug.LogWarning("缺少美术目录：" + 源); continue; }
            确保目录(贴图根 + 项.目标);
            foreach (string file in Directory.GetFiles(源, "*.png"))
            {
                string 目标 = 贴图根 + 项.目标 + "/" + Path.GetFileName(file);
                if (AssetDatabase.LoadAssetAtPath<Texture2D>(目标) == null)
                    AssetDatabase.CopyAsset(源 + "/" + Path.GetFileName(file), 目标);
            }
        }

        // 样稿里的原界面符号（页签图标 / 关闭 / 详情 / 灵石占位）
        if (Directory.Exists(图标根))
        {
            确保目录(贴图根 + "图标");
            foreach (string file in Directory.GetFiles(图标根, "*.png"))
            {
                string 目标 = 贴图根 + "图标/" + Path.GetFileName(file);
                if (AssetDatabase.LoadAssetAtPath<Texture2D>(目标) == null)
                    AssetDatabase.CopyAsset(图标根 + "/" + Path.GetFileName(file), 目标);
            }
        }

        AssetDatabase.Refresh();

        foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { 贴图根.TrimEnd('/') }))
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

    static void 确保目录(string 路径)
    {
        if (AssetDatabase.IsValidFolder(路径)) return;
        string 父 = Path.GetDirectoryName(路径)?.Replace('\\', '/');
        string 名 = Path.GetFileName(路径);
        if (!string.IsNullOrEmpty(父)) 确保目录(父);
        AssetDatabase.CreateFolder(父, 名);
    }

    static Sprite 取图(string 相对)
    {
        Sprite s = AssetDatabase.LoadAssetAtPath<Sprite>(贴图根 + 相对 + ".png");
        if (s == null) Debug.LogError("缺少切图：" + 贴图根 + 相对);
        return s;
    }

    static Sprite 取图标(string 文件名)
    {
        Sprite s = AssetDatabase.LoadAssetAtPath<Sprite>(贴图根 + "图标/" + 文件名 + ".png");
        if (s == null) Debug.LogError("缺少样稿图标：" + 文件名);
        return s;
    }

    static Sprite 灵石图标() => 取图标("0007_原灵石占位_16x16");

    static Sprite 灵石图标(string 文件名) => 取图标(文件名);

    #endregion

    #region 基础节点

    /// <summary>相对父节点左上角定位（父节点为左上锚点体系）。</summary>
    static RectTransform 局部(Transform 父, string 名, float x, float y, float w, float h)
    {
        Transform 已有 = 父.Find(名);
        RectTransform rt;
        if (已有 != null)
        {
            rt = (RectTransform)已有;
        }
        else
        {
            var go = new GameObject(名, typeof(RectTransform));
            rt = (RectTransform)go.transform;
            rt.SetParent(父, false);
        }

        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = new Vector2(x, -y);
        rt.sizeDelta = new Vector2(w, h);
        return rt;
    }

    static void 拉伸(RectTransform rt, float 左 = 0, float 上 = 0, float 右 = 0, float 下 = 0)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = new Vector2(左, 下);
        rt.offsetMax = new Vector2(-右, -上);
    }

    static Image 贴图(Transform 父, string 名, Sprite sprite, float x, float y, float w, float h)
    {
        RectTransform rt = 局部(父, 名, x, y, w, h);
        var img = rt.GetComponent<Image>();
        if (img == null) img = rt.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.color = Color.white;
        img.type = Image.Type.Simple;
        img.raycastTarget = false;
        return img;
    }

    static Image 切图(Transform 父, string 名, Sprite sprite, float x, float y, float w, float h)
    {
        Image img = 贴图(父, 名, sprite, x, y, w, h);
        img.type = Image.Type.Sliced;
        return img;
    }

    static TextMeshProUGUI 文字(Transform 父, string 名, float x, float y, float w, float h, float 字号, Color 色,
        TextAlignmentOptions 对齐 = TextAlignmentOptions.Left, int 多语言Key = -1)
    {
        RectTransform rt = 局部(父, 名, x, y, w, h);
        var t = rt.GetComponent<TextMeshProUGUI>();
        if (t == null) t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        t.font = 字体;
        t.fontSharedMaterial = 字体 != null ? 字体.material : null;
        t.fontSize = 字号;
        t.color = 色;
        t.alignment = 对齐;
        t.enableWordWrapping = false;
        t.overflowMode = TextOverflowModes.Overflow;
        t.raycastTarget = false;

        if (多语言Key >= 0)
        {
            var tool = rt.GetComponent<多语言Tool>();
            if (tool == null) tool = rt.gameObject.AddComponent<多语言Tool>();
            tool.多语言Key = 多语言Key;
            tool.text = t;
        }

        return t;
    }

    /// <summary>美术多行正文：左上对齐、按框宽自动换行（区别于单行 <see cref="文字"/>）。</summary>
    static TextMeshProUGUI 段落(Transform 父, string 名, float x, float y, float w, float h, float 字号, Color 色)
    {
        var t = 文字(父, 名, x, y, w, h, 字号, 色, TextAlignmentOptions.TopLeft);
        t.enableWordWrapping = true;
        t.overflowMode = TextOverflowModes.Overflow;
        t.lineSpacing = 0f;
        return t;
    }

    static void 加提亮(GameObject go)
    {
        if (提亮材质 == null) return;
        var 提亮 = go.GetComponent<UI提亮>();
        if (提亮 == null) 提亮 = go.AddComponent<UI提亮>();
        提亮.提亮材质 = 提亮材质;
    }

    /// <summary>兜底：赌坊预制体目录下所有 Button（主界面、旧关闭 icon、弹窗 mask、轮廓/道具 item、历史节点）统一挂 UI提亮，满足「所有按钮挂 UI提亮」的交互要求。</summary>
    static void 全量补提亮()
    {
        int 新增 = 0;
        foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { 窗口目录 }))
        {
            string 路径 = AssetDatabase.GUIDToAssetPath(guid);
            GameObject root = PrefabUtility.LoadPrefabContents(路径);
            bool 改过 = false;
            try
            {
                // 个别历史预制体（如旧版 赌坊道具item）挂着已删除脚本的 Missing 引用，Unity 禁止保存这种预制体；先剔除。
                foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
                {
                    int 剔除 = GameObjectUtility.RemoveMonoBehavioursWithMissingScript(t.gameObject);
                    if (剔除 > 0) 改过 = true;
                }
                foreach (Button b in root.GetComponentsInChildren<Button>(true))
                {
                    var u = b.GetComponent<UI提亮>();
                    if (u == null)
                    {
                        加提亮(b.gameObject);
                        新增++;
                        改过 = true;
                    }
                    else if (u.提亮材质 == null)
                    {
                        u.提亮材质 = 提亮材质;
                        改过 = true;
                    }
                }
                if (改过) PrefabUtility.SaveAsPrefabAsset(root, 路径);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }
        if (新增 > 0) Debug.Log("赌坊预制体按钮提亮兜底新增 " + 新增 + " 个");
    }

    /// <summary>透明可点区域：切图烘焙在底图上，只保留热区。</summary>
    static Button 热区(Transform 父, string 名, float x, float y, float w, float h)
    {
        RectTransform rt = 局部(父, 名, x, y, w, h);
        var img = rt.GetComponent<Image>();
        if (img == null) img = rt.gameObject.AddComponent<Image>();
        img.color = new Color(0, 0, 0, 0);
        img.raycastTarget = true;
        var btn = rt.GetComponent<Button>();
        if (btn == null) btn = rt.gameObject.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.transition = Selectable.Transition.None;
        加提亮(rt.gameObject);
        return btn;
    }

    static void 隐图(Transform 父, string 名)
    {
        Transform t = 父.Find(名);
        if (t == null) return;
        var img = t.GetComponent<Image>();
        if (img != null) img.enabled = false;
    }

    static void 清子(Transform t)
    {
        for (int i = t.childCount - 1; i >= 0; i--)
            Object.DestroyImmediate(t.GetChild(i).gameObject);
    }

    /// <summary>滚动视口统一用 RectMask2D 矩形裁剪。
    /// Mask 走模板缓冲，会给子级图形生成带 Stencil 的材质副本，UI提亮 写在基础材质上的 _Brightness 不会同步到副本，
    /// 结果就是列表/商店里的 item 悬停看不到提亮；RectMask2D 走 CanvasRenderer 的裁剪矩形，不复制材质。</summary>
    static void 视口遮罩(Transform 视口)
    {
        if (视口 == null) return;
        var 旧遮罩 = 视口.GetComponent<Mask>();
        if (旧遮罩 != null) Object.DestroyImmediate(旧遮罩);
        if (视口.GetComponent<RectMask2D>() == null) 视口.gameObject.AddComponent<RectMask2D>();
    }

    /// <summary>把节点改成左上锚点并在指定父节点下按屏幕坐标摆位。</summary>
    static RectTransform 屏幕(Transform 父, Transform 节点, float x, float y, float w, float h)
    {
        var rt = (RectTransform)节点;
        rt.SetParent(父, false);
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = new Vector2(x, -y);
        rt.sizeDelta = new Vector2(w, h);
        return rt;
    }

    #endregion

    #region 列表 / 商品 / 信息 / 藏品 预制体

    static void 重做赌坊item()
    {
        string 路径 = 窗口目录 + "赌坊item.prefab";
        GameObject root = PrefabUtility.LoadPrefabContents(路径);
        try
        {
            var rt = (RectTransform)root.transform;
            rt.sizeDelta = new Vector2(323, 99);
            清子(root.transform);

            var bg = 贴图(root.transform, "bg", 取图("十二坊/列表底框/01_铜钱巷"), 0, 0, 323, 99);
            bg.raycastTarget = true;
            贴图(root.transform, "建筑", 取图("十二坊/列表建筑/01_铜钱巷"), 0, 0, 323, 99);
            var 选中 = 贴图(root.transform, "选中框", 取图("十二坊/选中金框_四周外扩8px"), -8, -8, 339, 115);

            var name = 文字(root.transform, "name", 17, 22, 200, 26, 26, 标题金);
            name.text = "铜钱巷";

            RectTransform 价格行 = 局部(root.transform, "首仓价格", 17, 59, 240, 21);
            var icon = 贴图(价格行, "icon", 灵石图标(), 77, 3, 16, 16);
            icon.preserveAspect = true;
            var 标签 = 文字(价格行, "Text (TMP)", 0, 0, 72, 21, 18, new Color32(244, 230, 200, 255), TextAlignmentOptions.Left, 537);
            标签.text = "首仓价格";
            var count = 文字(价格行, "count", 98, 0, 120, 21, 18, new Color32(244, 230, 200, 255));
            count.text = "12万";

            var comp = root.GetComponent<赌坊item>();
            comp.bg = bg;
            comp.建筑 = root.transform.Find("建筑").GetComponent<Image>();
            comp.选中框 = 选中.gameObject;
            comp.name = name;
            comp.count = count;
            comp.首仓价格 = 价格行.gameObject;
            选中.gameObject.SetActive(false);

            if (root.GetComponent<Button>() == null)
            {
                var btn = root.AddComponent<Button>();
                btn.targetGraphic = bg;
                btn.transition = Selectable.Transition.None;
            }

            加提亮(root);
            PrefabUtility.SaveAsPrefabAsset(root, 路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    static void 重做商品item()
    {
        string 路径 = 窗口目录 + "赌坊商品item.prefab";
        GameObject root = PrefabUtility.LoadPrefabContents(路径);
        try
        {
            var rt = (RectTransform)root.transform;
            rt.sizeDelta = new Vector2(130, 149);
            清子(root.transform);

            var bg = 贴图(root.transform, "bg", 取图("商店/黄品道具底框"), 0, 0, 130, 149);
            bg.raycastTarget = true;
            var icon = 贴图(root.transform, "icon", null, 24, 15, 82, 54);
            icon.preserveAspect = true;
            var name = 文字(root.transform, "name", 34, 81, 63, 25, 21, 墨色);
            name.text = "道具";
            RectTransform 价格行 = 局部(root.transform, "count", 32, 111, 80, 22);
            var 币 = 贴图(价格行, "icon", 灵石图标("0012_原灵石占位_17x18"), 0, 2, 17, 18);
            币.preserveAspect = true;
            var 数 = 文字(价格行, "Text (TMP)", 25, 0, 55, 22, 19, new Color32(104, 70, 42, 255));
            数.text = "0";

            var comp = root.GetComponent<赌坊商品item>();
            comp.bg = bg;
            comp.icon = icon;
            comp.name = name;
            comp.count = 数;

            加提亮(root);
            PrefabUtility.SaveAsPrefabAsset(root, 路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    static void 重做道具信息item()
    {
        string 路径 = 窗口目录 + "道具信息Item.prefab";
        GameObject root = PrefabUtility.LoadPrefabContents(路径);
        try
        {
            var rt = (RectTransform)root.transform;
            rt.sizeDelta = new Vector2(520, 61);
            清子(root.transform);

            切图(root.transform, "bg", 取图("商店/道具结果底条"), 0, 0, 520, 61);
            var content = 文字(root.transform, "Text (TMP)", 20, 0, 480, 61, 23, new Color32(255, 241, 207, 255), TextAlignmentOptions.Center);
            content.text = "";

            var comp = root.GetComponent<道具信息Item>();
            comp.content = content;

            PrefabUtility.SaveAsPrefabAsset(root, 路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    static void 重做藏品预制体()
    {
        foreach (Vector2Int 尺寸 in 藏品尺寸)
        {
            string 名 = $"藏品{尺寸.x}{尺寸.y}";
            string 路径 = 窗口目录 + 名 + ".prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(路径) == null) continue;

            GameObject root = PrefabUtility.LoadPrefabContents(路径);
            try
            {
                float 宽 = 尺寸.x * 格距 - 格间隙;
                float 高 = 尺寸.y * 格距 - 格间隙;
                var rt = (RectTransform)root.transform;
                rt.anchorMin = rt.anchorMax = new Vector2(0, 1);
                rt.pivot = new Vector2(0, 1);
                rt.sizeDelta = new Vector2(宽, 高);
                清子(root.transform);

                var bg = rt.GetComponent<Image>();
                if (bg == null) bg = root.AddComponent<Image>();
                bg.sprite = 取图("仓格/黄品_1x1");
                bg.type = Image.Type.Simple;
                bg.raycastTarget = false;

                var icon = 贴图(root.transform, "icon", null, 5, 5, 宽 - 10, 高 - 10);
                icon.preserveAspect = true;

                // 名称：底条 + 文字，未揭示时由赌坊界面统一隐藏
                float 名宽 = Mathf.Min(宽 - 4, 80);
                RectTransform name节点 = 局部(root.transform, "name", (宽 - 名宽) * 0.5f, 高 - 26, 名宽, 24);
                贴图(name节点, "底", 取图("附层/名称底条"), 0, 0, 名宽, 24);
                var 名文字 = 文字(name节点, "Text (TMP)", 0, 0, 名宽, 24, 14, new Color32(255, 243, 204, 255), TextAlignmentOptions.Center);
                名文字.text = "";

                PrefabUtility.SaveAsPrefabAsset(root, 路径);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }
    }

    /// <summary>轮廓筛选按钮：57×57 底图 + 43×43 轮廓示意图 + 选中亮框。</summary>
    static void 重做轮廓筛选预制体()
    {
        // 样稿里 11 个轮廓示意的顺序（按格子数、再按横向格数排序）
        var 示意表 = new Dictionary<string, string>
        {
            { "11", "0032_轮廓示意_43x43" }, { "12", "0033_轮廓示意_43x43" }, { "21", "0034_轮廓示意_43x43" },
            { "13", "0035_轮廓示意_43x43" }, { "31", "0036_轮廓示意_43x43" }, { "22", "0037_轮廓示意_43x43" },
            { "24", "0038_轮廓示意_43x43" }, { "42", "0039_轮廓示意_43x43" }, { "33", "0040_轮廓示意_43x43" },
            { "25", "0041_轮廓示意_43x43" }, { "52", "0042_轮廓示意_43x43" },
        };

        foreach (Vector2Int 尺寸 in 藏品尺寸)
        {
            string 键 = $"{尺寸.x}{尺寸.y}";
            string 路径 = 窗口目录 + "藏品百科轮廓筛选" + 键 + ".prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(路径) == null) continue;

            GameObject root = PrefabUtility.LoadPrefabContents(路径);
            try
            {
                var rt = (RectTransform)root.transform;
                rt.anchorMin = rt.anchorMax = new Vector2(0, 1);
                rt.pivot = new Vector2(0, 1);
                rt.sizeDelta = new Vector2(57, 57);

                Transform 底图 = root.transform.Find("底图");
                if (底图 != null)
                {
                    var img = 底图.GetComponent<Image>();
                    if (img != null)
                    {
                        img.sprite = 取图("百科/轮廓默认底");
                        img.type = Image.Type.Sliced;
                        img.color = Color.white;
                        img.raycastTarget = true;
                    }

                    var b = 底图.GetComponent<Button>();
                    if (b == null) b = 底图.gameObject.AddComponent<Button>();
                    b.targetGraphic = img;
                    b.transition = Selectable.Transition.None;
                    加提亮(底图.gameObject);

                    屏幕(底图, 底图, 0, 0, 57, 57);

                    // 旧的可动亮格改成样稿烘焙的轮廓示意
                    Transform 旧亮格 = 底图.Find("亮格");
                    if (旧亮格 != null) Object.DestroyImmediate(旧亮格.gameObject);
                    Transform 示意 = 底图.Find("Image");
                    if (示意 != null)
                    {
                        屏幕(底图, 示意, 7, 7, 43, 43);
                        清子(示意);
                        var 图 = 示意.GetComponent<Image>();
                        if (图 == null) 图 = 示意.gameObject.AddComponent<Image>();
                        图.sprite = 示意表.TryGetValue(键, out string 文件名) ? 取图标(文件名) : null;
                        图.color = Color.white;
                        图.type = Image.Type.Simple;
                        图.raycastTarget = false;
                    }
                }

                // 美术 W2：选中态是把 57×57 的轮廓默认底换成轮廓选中底，43×43 轮廓示意仍在其上。
                // 旧实现把 75×75 的 gou 作为根节点最后一个子物体，会整个盖住轮廓示意；
                // 因此把 gou 收进「底图」并设为第一个子物体（底图自身之后、轮廓示意之前）。
                Transform gou = root.transform.Find("gou");
                if (gou == null && 底图 != null) gou = 底图.Find("gou");
                if (gou == null)
                {
                    var g = 贴图(底图 != null ? 底图 : root.transform, "gou", 取图("百科/轮廓选中底"), 0, 0, 57, 57);
                    gou = g.transform;
                }
                else if (底图 != null && gou.parent != 底图)
                {
                    gou.SetParent(底图, false);
                }

                var gouImg = gou.GetComponent<Image>();
                if (gouImg != null)
                {
                    gouImg.sprite = 取图("百科/轮廓选中底");
                    gouImg.type = Image.Type.Sliced;
                    gouImg.raycastTarget = false;
                }
                屏幕(gou.parent as RectTransform, gou, 0, 0, 57, 57);
                gou.SetAsFirstSibling();
                gou.gameObject.SetActive(false);

                // 重 parent 后保险同步 Item 组件的 gou 引用
                var 轮廓item = root.GetComponent<藏品百科轮廓筛选Item>();
                if (轮廓item != null && gouImg != null && 轮廓item.gou != gouImg)
                {
                    轮廓item.gou = gouImg;
                    UnityEditor.EditorUtility.SetDirty(轮廓item);
                }

                PrefabUtility.SaveAsPrefabAsset(root, 路径);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }
    }

    /// <summary>藏品条目（百科 / 仓库共用构图）：品质条目底 + 图标 + 名称/价格/效果/尺寸。</summary>
    static void 条目预制体(string 路径, float 宽, float 高, float 图标X, float 图标Y, float 图标宽, float 图标高,
        float 名称X, float 名称Y, float 名称宽, float 名称字号,
        float 价格X, float 价格Y, float 效果X, float 效果Y, float 尺寸X, float 尺寸Y, float 数量X, float 数量Y,
        bool 带数量)
    {
        GameObject root = PrefabUtility.LoadPrefabContents(路径);
        try
        {
            var rt = (RectTransform)root.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0, 1);
            rt.sizeDelta = new Vector2(宽, 高);
            清子(root.transform);

            var bg = 贴图(root.transform, "bg", 取图("条目/荒品条目"), 0, 0, 宽, 高);
            bg.type = Image.Type.Sliced;

            var icon = 局部(root.transform, "icon", 图标X, 图标Y, 图标宽, 图标高);
            foreach (Vector2Int 尺寸 in 藏品尺寸)
            {
                string key = $"{尺寸.x}{尺寸.y}";
                var 图 = 贴图(icon, key, null, 0, 0, 图标宽, 图标高);
                图.preserveAspect = true;
            }

            var name = 文字(root.transform, "name", 名称X, 名称Y, 名称宽, 25, 名称字号, 按钮字);
            name.text = "";

            var 灵气 = 文字(root.transform, "灵气", 价格X, 价格Y, 61, 27, 23, new Color32(255, 224, 162, 255));
            灵气.text = "0";

            var 效果text = 文字(root.transform, "效果text", 效果X, 效果Y, 84, 25, 21, new Color32(227, 231, 216, 255));
            效果text.text = "";

            var 效果Count = 文字(root.transform, "效果Count", 效果X + 97, 效果Y - 1, 120, 26, 22, new Color32(164, 229, 200, 255));
            效果Count.text = "";

            var 轮廓text = 文字(root.transform, "轮廓text", 效果X, 效果Y + 28, 84, 25, 21, new Color32(227, 231, 216, 255));
            轮廓text.text = "";
            轮廓text.gameObject.SetActive(false);

            var 轮廓Count = 文字(root.transform, "轮廓Count", 尺寸X, 尺寸Y, 40, 22, 19, new Color32(223, 223, 204, 255));
            轮廓Count.text = "";

            if (带数量)
            {
                var count = 文字(root.transform, "Count", 数量X, 数量Y, 60, 26, 22, new Color32(245, 210, 140, 255));
                count.text = "";
            }

            PrefabUtility.SaveAsPrefabAsset(root, 路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    static void 重做百科item()
    {
        条目预制体(窗口目录 + "藏品百科item.prefab", 423, 151, 15, 22, 102, 108,
            144, 25, 200, 25,
            146, 67, 144, 102, 366, 66, -20, 0, false);
    }

    static void 重做仓库item()
    {
        条目预制体(窗口目录 + "藏品仓库item.prefab", 435, 137, 16, 15, 101, 108,
            144, 21, 180, 23,
            173, 56, 144, 93, 383, 59, 391, 19, true);
    }

    /// <summary>仓库品质分组：菱形 + 品名 + 引线 + 双列条目网格。</summary>
    static void 重做仓库种类item()
    {
        string 路径 = 窗口目录 + "藏品仓库种类item.prefab";
        GameObject root = PrefabUtility.LoadPrefabContents(路径);
        try
        {
            var rt = (RectTransform)root.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0, 1);
            rt.sizeDelta = new Vector2(881, 190);
            清子(root.transform);

            var v = root.GetComponent<VerticalLayoutGroup>();
            if (v == null) v = root.AddComponent<VerticalLayoutGroup>();
            v.spacing = 0;
            v.padding = new RectOffset(0, 0, 0, 0);
            v.childControlWidth = true;
            v.childControlHeight = true;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;
            v.childAlignment = TextAnchor.UpperLeft;

            var fitter = root.GetComponent<ContentSizeFitter>();
            if (fitter == null) fitter = root.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            // 头：菱形 + 品名 + 引线
            RectTransform 头 = 局部(root.transform, "头", 0, 0, 881, 44);
            var 头布局 = 头.GetComponent<LayoutElement>();
            if (头布局 == null) 头布局 = 头.gameObject.AddComponent<LayoutElement>();
            头布局.preferredHeight = 44;
            头布局.flexibleWidth = 1;

            var 菱形 = 贴图(头, "品级菱形", 取图("仓库/品级菱形"), -3, 6, 19, 19);
            菱形.color = new Color32(94, 92, 129, 255);
            var title = 文字(头, "title", 27, 2, 220, 27, 27, 墨色);
            title.text = "";
            贴图(头, "品级引线", 取图("花饰/仓库品级引线"), 152, 15, 730, 1);

            // 内容：2 列条目
            RectTransform 内容 = 局部(root.transform, "内容", 0, 44, 881, 137);
            var grid = 内容.GetComponent<GridLayoutGroup>();
            if (grid == null) grid = 内容.gameObject.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(433, 137);
            grid.spacing = new Vector2(15, 15);
            grid.padding = new RectOffset(0, 0, 0, 0);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 2;
            grid.childAlignment = TextAnchor.UpperLeft;
            var fitter2 = 内容.GetComponent<ContentSizeFitter>();
            if (fitter2 == null) fitter2 = 内容.gameObject.AddComponent<ContentSizeFitter>();
            fitter2.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            fitter2.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var comp = root.GetComponent<藏品仓库种类item>();
            comp.标签背景 = 菱形;
            comp.title = title;
            comp.content = 内容.gameObject;

            PrefabUtility.SaveAsPrefabAsset(root, 路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    #endregion

    #region 主界面

    static void 重做界面()
    {
        GameObject root = PrefabUtility.LoadPrefabContents(界面路径);
        try
        {
            var 脚本 = root.GetComponentInChildren<赌坊界面>(true);
            if (脚本 == null) { Debug.LogError("赌坊界面里找不到 赌坊界面 组件"); return; }

            Transform bg = root.transform.Find("Canvas/bg");
            if (bg == null) { Debug.LogError("找不到 Canvas/bg"); return; }
            bg.SetParent(root.transform.Find("Canvas"), false);
            屏幕(bg.transform.parent, bg, 0, 0, 1920, 1080);
            var bgRt = (RectTransform)bg;
            bgRt.anchorMin = Vector2.zero;
            bgRt.anchorMax = Vector2.one;
            bgRt.pivot = new Vector2(0.5f, 0.5f);
            bgRt.offsetMin = Vector2.zero;
            bgRt.offsetMax = Vector2.zero;

            // 旧顶栏整条隐藏
            Transform 旧顶条 = bg.Find("Image");
            if (旧顶条 != null) 旧顶条.gameObject.SetActive(false);

            // 1) 底图
            Transform 旧底图 = bg.Find("新版底图");
            if (旧底图 != null) Object.DestroyImmediate(旧底图.gameObject);
            var 底图 = new GameObject("新版底图", typeof(RectTransform), typeof(Image));
            底图.transform.SetParent(bg, false);
            拉伸((RectTransform)底图.transform);
            底图.GetComponent<Image>().sprite = 取图("底图/赌坊_通用底图");
            底图.GetComponent<Image>().raycastTarget = false;
            底图.transform.SetSiblingIndex(0);

            // 主体容器：百科/仓库面板打开时整体隐藏（新稿这两种状态下不显示列表与商店）
            RectTransform 主体 = 局部(bg, "主界面主体", 0, 0, 1920, 1080);
            主体.anchorMin = Vector2.zero;
            主体.anchorMax = Vector2.one;
            主体.offsetMin = Vector2.zero;
            主体.offsetMax = Vector2.zero;
            主体.SetSiblingIndex(1);

            // 2) 页眉
            标题(bg, "赌坊", 93, 25, 82, 40, 40);
            页签(bg, 脚本);
            顶部按钮(bg, "详情按钮", 1752, 20, 52, 47, "0005_原界面控件符号_33x33", 10, 7, 33, 33);
            顶部按钮(bg, "退出按钮", 1814, 20, 52, 47, "0006_原界面控件符号_20x20", 16, 14, 20, 20);

            // 3) 左侧赌坊列表
            Transform 列表 = 找界面节点(bg, 主体, "赌坊列表");
            if (列表 != null)
            {
                屏幕(bg, 列表, 39, 167, 323, 765);
                隐图(列表, "bg");

                Transform 列表title = 列表.Find("title");
                if (列表title != null) 列表title.gameObject.SetActive(false);
                // 旧标题文字与花饰都在列表节点里，按新稿重新摆位
                Transform 列表旧标题 = 列表.Find("Text (TMP)");
                if (列表旧标题 != null) 列表旧标题.gameObject.SetActive(false);
                Transform 列表花饰节点 = 列表.Find("列表花饰");
                if (列表花饰节点 != null) 屏幕(列表, 列表花饰节点, 60 - 39, 116 - 167, 281, 11);

                Transform scroll = 列表.Find("Scroll View");
                if (scroll != null)
                {
                    屏幕(列表, scroll, 0, 0, 323, 765);
                    Transform 视口 = scroll.Find("Viewport");
                    if (视口 != null)
                    {
                        拉伸((RectTransform)视口, 0, 0, 0, 0);
                        var 视口图 = 视口.GetComponent<Image>();
                        if (视口图 != null) 视口图.raycastTarget = false;
                        视口遮罩(视口);
                    }

                    Transform 内容 = scroll.Find("Viewport/Content");
                    if (内容 != null)
                    {
                        var crt = (RectTransform)内容;
                        crt.anchorMin = new Vector2(0, 1);
                        crt.anchorMax = new Vector2(1, 1);
                        crt.pivot = new Vector2(0, 1);
                        crt.anchoredPosition = Vector2.zero;
                        var v = 内容.GetComponent<VerticalLayoutGroup>();
                        if (v != null)
                        {
                            v.spacing = 12;
                            v.padding = new RectOffset(0, 0, 0, 0);
                        }
                    }

                    var sr = scroll.GetComponent<ScrollRect>();
                    if (sr != null)
                    {
                        // 左侧赌坊列表为可自由滚动的竖向列表：拖动/滚轮浏览，
                        // 上一页/下一页按钮按 5 行步进，页码与箭头由 赌坊界面 跟随滚动位置刷新
                        sr.vertical = true;
                        sr.horizontal = false;
                        sr.movementType = ScrollRect.MovementType.Clamped;
                        sr.inertia = true;
                        sr.scrollSensitivity = 40f;
                        脚本.赌坊列表滚动 = sr;
                    }
                }
            }

            Transform 列表花饰 = bg.Find("列表花饰");
            if (列表花饰 != null) 屏幕(bg, 列表花饰, 60, 116, 281, 11);

            Transform 场地竖线 = bg.Find("场地竖线");
            if (场地竖线 != null) 屏幕(bg, 场地竖线, 386, 82, 1, 886);

            if (bg.Find("赌坊列表标题") == null)
            {
                var t = 文字(bg, "赌坊列表标题", 139, 107, 123, 30, 30, new Color32(255, 241, 205, 255));
                t.text = "赌坊列表";
            }

            分页(bg, 脚本);

            // 4) 中间商店
            Transform 商店 = 找界面节点(bg, 主体, "商店");
            if (商店 != null)
            {
                屏幕(bg, 商店, 商X, 商Y, 530, 470);
                隐图(商店, "bg");

                Transform stitle = 商店.Find("标题");
                if (stitle != null)
                {
                    隐图(stitle, "bg");
                    var t = stitle.GetComponentInChildren<TextMeshProUGUI>(true);
                    if (t != null)
                    {
                        屏幕(商店, t.transform, 642 - 商X, 111 - 商Y, 62, 30);
                        t.font = 字体;
                        t.fontSharedMaterial = 字体 != null ? 字体.material : null;
                        t.fontSize = 30;
                        t.color = new Color32(255, 241, 205, 255);
                        t.alignment = TextAlignmentOptions.Left;
                        加入多语言(t.gameObject, 516);
                    }
                }

                Transform 花饰 = 商店.Find("商店花饰节点");
                if (花饰 != null) 屏幕(商店, 花饰, 537 - 商X, 121 - 商Y, 272, 11);

                Transform content = 商店.Find("商店content");
                if (content != null)
                {
                    屏幕(商店, content, 0, 0, 530, 470);
                    Transform sv = content.Find("Scroll View");
                    if (sv != null)
                    {
                        拉伸((RectTransform)sv);
                        Transform vp = sv.Find("Viewport");
                        if (vp != null) 拉伸((RectTransform)vp);
                        视口遮罩(vp);
                        Transform c = sv.Find("Viewport/Content");
                        if (c != null)
                        {
                            var crt = (RectTransform)c;
                            crt.anchorMin = new Vector2(0, 1);
                            crt.anchorMax = new Vector2(1, 1);
                            crt.pivot = new Vector2(0, 1);
                            crt.anchoredPosition = Vector2.zero;
                            var grid = c.GetComponent<GridLayoutGroup>();
                            if (grid != null)
                            {
                                grid.cellSize = new Vector2(130, 149);
                                grid.spacing = new Vector2(3, 7);
                                grid.padding = new RectOffset(0, 0, 0, 0);
                                grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
                                grid.constraintCount = 4;
                                grid.childAlignment = TextAnchor.UpperLeft;
                            }
                        }
                    }
                }
            }

            // 5) 道具信息（标题/花饰在末尾会随主体归组，先清理历史重复再幂等创建）
            去重同名(bg, "道具信息标题");
            去重同名(主体, "道具信息标题");
            去重同名(bg, "道具信息花饰");
            去重同名(主体, "道具信息花饰");
            if (找界面节点(bg, 主体, "道具信息标题") == null)
            {
                var t = 文字(bg, "道具信息标题", 615, 658, 116, 28, 28, 墨色);
                t.text = "道具信息";
                加入多语言(t.gameObject, 540);
            }
            if (找界面节点(bg, 主体, "道具信息花饰") == null) 贴图(bg, "道具信息花饰", 取图("花饰/道具信息花饰"), 504, 666, 338, 11);

            Transform 信息 = 找界面节点(bg, 主体, "道具信息");
            if (信息 != null)
            {
                屏幕(bg, 信息, 信X, 信Y + 51, 520, 240);
                Transform 信息bg = 信息.Find("bg");
                if (信息bg != null)
                {
                    var img = 信息bg.GetComponent<Image>();
                    if (img != null) img.enabled = false;
                    拉伸((RectTransform)信息bg);
                    Transform 内容 = 信息bg.Find("content");
                    if (内容 != null)
                    {
                        拉伸((RectTransform)内容);
                        var v = 内容.GetComponent<VerticalLayoutGroup>();
                        if (v != null)
                        {
                            v.spacing = 6;
                            v.padding = new RectOffset(0, 0, 0, 0);
                            v.childControlWidth = true;
                            v.childForceExpandWidth = true;
                            v.childControlHeight = false;
                            v.childAlignment = TextAnchor.UpperCenter;
                        }
                    }
                }

                Transform 旧标题 = 信息.Find("标题");
                if (旧标题 != null) 旧标题.gameObject.SetActive(false);
                Transform 旧信息标题 = 信息.Find("信息标题");
                if (旧信息标题 != null) 旧信息标题.gameObject.SetActive(false);
                Transform 旧花饰 = 信息.Find("信息花饰");
                if (旧花饰 != null) 旧花饰.gameObject.SetActive(false);
            }

            // 6) 右侧仓盘
            TextMeshProUGUI 总价值值 = null;
            TextMeshProUGUI 坊名 = null;
            Transform 仓库盘 = bg.Find("当前仓库");
            if (仓库盘 != null)
            {
                屏幕(bg, 仓库盘, 仓X, 仓Y, 911, 823);
                Transform 仓底 = 仓库盘.Find("bg");
                if (仓底 != null)
                {
                    var img = 仓底.GetComponent<Image>();
                    if (img != null)
                    {
                        img.sprite = 取图("底图/仓盘底图");
                        img.type = Image.Type.Simple;
                        img.color = Color.white;
                        img.enabled = true;
                    }
                    拉伸((RectTransform)仓底);
                }

                Transform 旧标题 = 仓库盘.Find("bg/标题") ?? 仓库盘.Find("标题");
                if (旧标题 != null) 旧标题.gameObject.SetActive(false);
                Transform 旧仓标题 = 仓库盘.Find("仓库标题文字");
                if (旧仓标题 != null) 旧仓标题.gameObject.SetActive(false);
                Transform 旧花饰 = 仓库盘.Find("仓库花饰");
                if (旧花饰 != null) 旧花饰.gameObject.SetActive(false);
                Transform 旧轮线 = 仓库盘.Find("轮次竖线");
                if (旧轮线 != null) 旧轮线.gameObject.SetActive(false);

                // 左上：藏品总价值（CSV w01_t0067：26号 #203B36 @1000,113，无冒号；旧多语言组件会灌带冒号文案并自动缩号）
                var 总价值标签 = 文字(仓库盘, "总价值标签", 23, -48, 140, 26, 26, 墨色);
                总价值标签.text = "藏品总价值";
                总价值标签.enableAutoSizing = false;
                var 价值语言 = 总价值标签.GetComponent<多语言Tool>();
                if (价值语言 != null) 价值语言.enabled = false;
                RectTransform 总价值行 = 局部(仓库盘, "总价值行", 219, -52, 160, 34);
                总价值值 = 文字(总价值行, "count", 0, 0, 160, 34, 29, new Color32(13, 105, 88, 255));
                总价值值.text = "0";

                // 右上：赌坊名 + 第 N 轮
                坊名 = 文字(仓库盘, "仓库坊名", 1668 - 仓X, 112 - 仓Y, 72, 28, 24, 墨色, TextAlignmentOptions.Right);
                坊名.text = "";
                if (仓库盘.Find("第字") == null) 文字(仓库盘, "第字", 1781 - 仓X, 112 - 仓Y, 24, 28, 24, 墨色).text = "第";
                // 复用旧的「当前轮数」行：只留数字，按新稿摆到「第 … 轮」中间
                Transform 轮数行 = 仓库盘.Find("当前轮数");
                if (轮数行 != null)
                {
                    屏幕(仓库盘, 轮数行, 1815 - 仓X, 109 - 仓Y, 16, 34);
                    Transform 旧标签 = 轮数行.Find("Text (TMP)");
                    if (旧标签 != null) 旧标签.gameObject.SetActive(false);
                    var 轮数字 = 轮数行.Find("count");
                    if (轮数字 != null)
                    {
                        屏幕(轮数行, 轮数字, 0, 0, 16, 34);
                        var t = 轮数字.GetComponent<TextMeshProUGUI>();
                        if (t != null)
                        {
                            t.font = 字体;
                            t.fontSharedMaterial = 字体 != null ? 字体.material : null;
                            t.fontSize = 29;
                            t.color = new Color32(13, 105, 88, 255);
                            t.alignment = TextAlignmentOptions.Center;
                        }
                    }
                }
                if (仓库盘.Find("轮字") == null) 文字(仓库盘, "轮字", 1841 - 仓X, 112 - 仓Y, 24, 28, 24, 墨色).text = "轮";

                if (仓库盘.Find("轮次竖线") == null)
                    贴图(仓库盘, "轮次竖线", 取图("花饰/轮次竖线"), 1760 - 仓X, 114 - 仓Y, 1, 24);
                Transform 旧轮数行 = 仓库盘.Find("轮数行");
                if (旧轮数行 != null) Object.DestroyImmediate(旧轮数行.gameObject);

                Transform 仓体 = 仓库盘.Find("仓库");
                if (仓体 != null)
                {
                    屏幕(仓库盘, 仓体, 1000 - 仓X, 180 - 仓Y, 865, 778);
                    隐图(仓体, "bg");
                    Transform 仓底框 = 仓体.Find("bg");
                    if (仓底框 != null)
                    {
                        拉伸((RectTransform)仓底框);
                        Transform 内容 = 仓底框.Find("content");
                        if (内容 != null) 拉伸((RectTransform)内容);
                    }

                    Transform 仓滚动 = 仓体.Find("bg/content/Scroll View");
                    if (仓滚动 != null)
                    {
                        拉伸((RectTransform)仓滚动);
                        var 滚动图 = 仓滚动.GetComponent<Image>();
                        if (滚动图 != null)
                        {
                            Color 透明 = 滚动图.color;
                            透明.a = 0;
                            滚动图.color = 透明;
                        }
                        Transform vp = 仓滚动.Find("Viewport");
                        if (vp != null) 拉伸((RectTransform)vp);
                        视口遮罩(vp);
                        Transform 仓内容 = 仓滚动.Find("Viewport/Content");
                        if (仓内容 != null)
                        {
                            var crt = (RectTransform)仓内容;
                            crt.anchorMin = new Vector2(0, 1);
                            crt.anchorMax = new Vector2(1, 1);
                            crt.pivot = new Vector2(0, 1);
                            crt.anchoredPosition = Vector2.zero;
                        }
                    }

                    Transform 底格组 = 仓体.Find("bg/content/Scroll View/Viewport/Content/Image/底格content");
                    if (底格组 != null)
                    {
                        var grid = 底格组.GetComponent<GridLayoutGroup>();
                        if (grid != null)
                        {
                            grid.cellSize = new Vector2(82, 82);
                            grid.spacing = new Vector2(格间隙, 格间隙);
                            grid.padding = new RectOffset(0, 0, 0, 0);
                            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
                            grid.constraintCount = 10;
                            grid.childAlignment = TextAnchor.UpperLeft;
                        }
                        补齐底格(底格组, 90);
                        foreach (Transform 格 in 底格组)
                        {
                            var img = 格.GetComponent<Image>();
                            if (img == null) img = 格.gameObject.AddComponent<Image>();
                            img.sprite = 取图("附层/空仓格");
                            img.type = Image.Type.Simple;
                            img.raycastTarget = false;
                        }
                    }

                    Transform 藏品 = 仓体.Find("bg/content/Scroll View/Viewport/Content/Image/藏品");
                    if (藏品 != null) 拉伸((RectTransform)藏品);
                }

                var 背包 = 脚本.藏品背包;
                if (背包 != null)
                {
                    背包.行数 = 9;
                    背包.列数 = 10;
                    背包.每格像素 = 格距;
                    背包.物品间距 = 格间隙;
                    背包.开启时随机 = false;
                }
            }

            // 7) 资源栏
            if (bg.Find("资源栏底") == null) 贴图(bg, "资源栏底", 取图("底图/资源栏底"), 15, 968, 944, 97);

            Transform 灵气行 = 脚本.当前灵石 != null ? 行根(脚本.当前灵石.transform) : null;
            if (灵气行 != null)
            {
                屏幕(bg, 灵气行, 66, 1001, 260, 34);
                隐图(灵气行, "bg");
                Transform 灵气底 = 灵气行.Find("bg");
                if (灵气底 != null && 灵气底.GetComponent<Image>() == null) 灵气底.gameObject.AddComponent<Image>().color = new Color(0, 0, 0, 0);
                排版行(灵气行, 50, 160, 25, 29, new Color32(23, 61, 54, 255), 褐金, "灵石");
                if (灵气行.Find("icon") == null)
                {
                    var ic = 贴图(灵气行, "icon", 灵石图标("0024_原灵石占位_22x23"), 69, 4, 22, 23);
                    ic.preserveAspect = true;
                }
                else
                {
                    var ic = 灵气行.Find("icon").GetComponent<Image>();
                    ic.sprite = 灵石图标("0024_原灵石占位_22x23");
                    屏幕(灵气行, ic.transform, 69, 4, 22, 23);
                }
            }

            Transform 价格行 = 脚本.仓库价格 != null ? 行根(脚本.仓库价格.transform) : null;
            if (价格行 != null)
            {
                屏幕(bg, 价格行, 678, 1001, 300, 34);
                隐图(价格行, "bg");
                Transform 价格底 = 价格行.Find("bg");
                if (价格底 != null) 拉伸((RectTransform)价格底);
                排版行(价格行, 100, 170, 25, 29, new Color32(23, 61, 54, 255), 褐金, "仓库价格");
                if (价格行.Find("icon") == null)
                {
                    var ic = 贴图(价格行, "icon", 灵石图标("0024_原灵石占位_22x23"), 119, 4, 22, 23);
                    ic.preserveAspect = true;
                }
                else
                {
                    var ic = 价格行.Find("icon").GetComponent<Image>();
                    ic.sprite = 灵石图标("0024_原灵石占位_22x23");
                    屏幕(价格行, ic.transform, 119, 4, 22, 23);
                }
            }

            // 资源栏底是 alpha≈1/3 的奶油色衬底，必须排在两行文字/图标之下；
            // 旧预制体里它是 bg 最后一个子节点，半透明衬底盖在文字上会把深墨色洗成灰绿。
            Transform 资源底图 = bg.Find("资源栏底");
            if (资源底图 != null)
            {
                if (灵气行 != null && 灵气行.parent == bg) 资源底图.SetSiblingIndex(灵气行.GetSiblingIndex());
                else if (价格行 != null && 价格行.parent == bg) 资源底图.SetSiblingIndex(价格行.GetSiblingIndex());
            }

            // 8) 底部操作按钮
            主按钮(bg, "下一轮按钮 ", 1051, 981, 226, 75, "控件/青色次按钮", 27);
            主按钮(bg, "买下按钮", 1295, 979, 276, 79, "控件/金色主按钮", 27);
            主按钮(bg, "换仓", 1589, 981, 226, 75, "控件/青色次按钮", 27);

            // 美术 layout.json：底部三按钮 = 底板 + 左侧 slot 图标 + 文字；文字并非在底板内居中。
            // 坐标由全局左上原点换算为相对各自按钮左上（图标位置.csv w01_s0261/0264/0267；动态文字.csv w01_t0262/0265/0268）
            布局底部按钮(bg.Find("下一轮按钮 ")?.GetComponent<Button>(),
                "0027_原界面控件符号_20x20", 55, 26, 20, 20, 90, 22, 83, 27);
            布局底部按钮(bg.Find("买下按钮")?.GetComponent<Button>(),
                "0028_原界面控件符号_22x18", 93, 29, 22, 18, 129, 24, 55, 27);
            布局底部按钮(bg.Find("换仓")?.GetComponent<Button>(),
                "0029_原界面控件符号_22x22", 68, 25, 22, 22, 104, 22, 55, 27);

            Transform 调试按钮 = bg.Find("10000次");
            if (调试按钮 != null) 调试按钮.gameObject.SetActive(false);
            Transform 调试数字 = bg.Find("10000次平均价格");
            if (调试数字 != null) 调试数字.gameObject.SetActive(false);
            Transform 残留 = bg.Find("藏品总价值");
            if (残留 != null) Object.DestroyImmediate(残留.gameObject);

            // 脚本字段重绑
            脚本.藏品总价值 = 总价值值;
            脚本.当前赌坊名 = 坊名;
            脚本.主界面主体 = 主体.gameObject;
            脚本.仓盘节点 = 仓库盘 != null ? 仓库盘.gameObject : null;

            // 预制体里不保留运行时生成的条目，避免把测试数据一起存进去
            foreach (string 内容路径 in new[]
                     {
                         "赌坊列表/Scroll View/Viewport/Content",
                         "商店/商店content/Scroll View/Viewport/Content",
                         "道具信息/bg/content",
                         "当前仓库/仓库/bg/content/Scroll View/Viewport/Content/Image/藏品",
                     })
            {
                string 首段 = 内容路径.Substring(0, 内容路径.IndexOf('/'));
                string 余路 = 内容路径.Substring(内容路径.IndexOf('/') + 1);
                Transform 首节点 = 找界面节点(bg, 主体, 首段);
                Transform 内容节点 = 首节点 != null ? 首节点.Find(余路) : null;
                if (内容节点 != null) 清子(内容节点);
            }

            // 列表 / 商店 / 道具信息 归到主体下，便于整组显隐
            foreach (string 名 in new[] { "赌坊列表", "商店", "道具信息", "道具信息标题", "道具信息花饰" })
            {
                Transform t = 找界面节点(bg, 主体, 名);
                if (t != null && t.parent != 主体) t.SetParent(主体, false);
            }

            PrefabUtility.RecordPrefabInstancePropertyModifications(脚本);

            PrefabUtility.SaveAsPrefabAsset(root, 界面路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    static void 标题(Transform bg, string 文本, float x, float y, float w, float h, float 字号)
    {
        Transform t = bg.Find("标题");
        if (t == null) return;
        屏幕(bg, t, x, y, w, h);
        隐图(t, "bg");
        var text = t.GetComponentInChildren<TextMeshProUGUI>(true);
        if (text == null) return;
        拉伸((RectTransform)text.transform);
        text.font = 字体;
        text.fontSharedMaterial = 字体 != null ? 字体.material : null;
        text.fontSize = 字号;
        text.color = 标题金;
        text.alignment = TextAlignmentOptions.Left;
        text.text = 文本;
    }

    /// <summary>页眉页签：赌坊列表 / 藏品百科 两个热区页签 + 选中页签底图。</summary>
    static void 页签(Transform bg, 赌坊界面 脚本)
    {
        // 藏品百科页签（复用原有按钮）
        Transform 百科 = bg.Find("藏品百科按钮");
        if (百科 != null)
        {
            屏幕(bg, 百科, 447, 11, 179, 71);
            var img = 百科.GetComponent<Image>();
            if (img != null)
            {
                img.sprite = null;
                img.color = new Color(0, 0, 0, 0);
                img.raycastTarget = true;
            }

            var t = 百科.GetComponentInChildren<TextMeshProUGUI>(true);
            if (t != null)
            {
                屏幕(百科, t.transform, 53, 22, 112, 27);
                t.font = 字体;
                t.fontSharedMaterial = 字体 != null ? 字体.material : null;
                t.fontSize = 27;
                t.color = 页签暗;
                t.alignment = TextAlignmentOptions.Center;
                加入多语言(t.gameObject, 534);
            }

            加提亮(百科.gameObject);
            脚本.藏品百科页签字 = t;
        }

        // 赌坊列表页签（新增）
        Button 列表页签 = 热区(bg, "赌坊列表页签", 259, 11, 179, 71);
        var 列表字 = 文字(列表页签.transform, "Text (TMP)", 53, 22, 112, 27, 27, 页签亮, TextAlignmentOptions.Center, 536);
        列表字.text = "赌坊列表";
        脚本.赌坊列表按钮 = 列表页签;
        脚本.赌坊列表页签字 = 列表字;

        // 激活页签底图
        Image 激活 = 贴图(bg, "激活页签图", 取图("控件/激活页签"), 259, 11, 179, 82);
        激活.transform.SetSiblingIndex(1);
        脚本.激活页签图 = (RectTransform)激活.transform;

        // 藏品仓库页签（右上）
        Transform 仓库 = bg.Find("藏品仓库");
        if (仓库 != null)
        {
            屏幕(bg, 仓库, 1476, 13, 228, 60);
            var img = 仓库.GetComponent<Image>();
            if (img != null)
            {
                img.sprite = null;
                img.color = new Color(0, 0, 0, 0);
                img.raycastTarget = true;
            }

            var t = 仓库.GetComponentInChildren<TextMeshProUGUI>(true);
            if (t != null)
            {
                屏幕(仓库, t.transform, 67, 17, 103, 25);
                t.font = 字体;
                t.fontSharedMaterial = 字体 != null ? 字体.material : null;
                t.fontSize = 25;
                t.color = 仓库页签;
                t.alignment = TextAlignmentOptions.Center;
                加入多语言(t.gameObject, 533);
                脚本.仓库页签字 = t;
            }

            Transform 选中线 = 仓库.Find("选中线");
            if (选中线 != null) 选中线.gameObject.SetActive(false);

            if (仓库.Find("仓库符号") == null)
            {
                var a = 贴图(仓库, "仓库符号", 取图标("0003_原界面控件符号_25x21"), 26, 19, 25, 21);
                a.preserveAspect = true;
                var b = 贴图(仓库, "仓库箭头", 取图标("0004_原界面控件符号_8x15"), 190, 23, 8, 15);
                b.preserveAspect = true;
            }

            var 仓库btn = 仓库.GetComponent<Button>();
            if (仓库btn == null) 仓库btn = 仓库.gameObject.AddComponent<Button>();
            脚本.藏品仓库 = 仓库btn;
            加提亮(仓库.gameObject);
        }
    }

    static void 顶部按钮(Transform bg, string 名, float x, float y, float w, float h, string 图标名, float ix, float iy, float iw, float ih)
    {
        Transform t = bg.Find(名);
        if (t == null) { Debug.LogWarning("找不到按钮：" + 名); return; }
        屏幕(bg, t, x, y, w, h);

        var img = t.GetComponent<Image>();
        if (img != null)
        {
            img.sprite = null;
            img.color = new Color(0, 0, 0, 0);
            img.raycastTarget = true;
        }

        foreach (var 子 in t.GetComponentsInChildren<TextMeshProUGUI>(true)) 子.gameObject.SetActive(false);

        Transform 旧icon = t.Find("icon");
        if (旧icon != null)
        {
            屏幕(t, 旧icon, 0, 0, w, h);
            var i = 旧icon.GetComponent<Image>();
            if (i != null)
            {
                i.sprite = null;
                i.color = new Color(0, 0, 0, 0);
                i.raycastTarget = true;
            }

            foreach (var 子 in 旧icon.GetComponentsInChildren<TextMeshProUGUI>(true)) 子.gameObject.SetActive(false);

            if (旧icon.Find("符号") == null)
            {
                var s = 贴图(旧icon, "符号", 取图标(图标名), ix, iy, iw, ih);
                s.preserveAspect = true;
            }
        }
        else if (t.Find("符号") == null)
        {
            var s = 贴图(t, "符号", 取图标(图标名), ix, iy, iw, ih);
            s.preserveAspect = true;
        }

        加提亮(t.gameObject);
    }

    /// <summary>列表分页（美术 W1/W5）：上一页热区 97,939 43×29、下一页 262,939 43×29；
    /// 页码居中于 140,942 122×22（W1 文本框 157,942 87×22 与 W5 152,942 98×22 的并集中心均为 201）。
    /// 箭头按美术校对图标分「常态」深青绿 /「禁用」淡灰两套，运行时随页码切换；初始态对齐 W1（上一页 locked）。
    /// 节点已存在时原位更新，保证菜单可重复执行。</summary>
    static void 分页(Transform bg, 赌坊界面 脚本)
    {
        Button 上 = 热区(bg, "上一页", 97, 939, 43, 29);
        清子(上.transform);
        翻页图标(上, "符号_禁用", "0009_原界面控件符号_15x9", 14, 10, 15, 9, true);
        翻页图标(上, "符号_常态", "0098_原界面控件符号_16x9", 14, 10, 16, 9, false);
        上.interactable = false;

        Button 下 = 热区(bg, "下一页", 262, 939, 43, 29);
        清子(下.transform);
        翻页图标(下, "符号_常态", "0010_原界面控件符号_17x8", 13, 10, 17, 8, true);
        翻页图标(下, "符号_禁用", "0099_原界面控件符号_15x8", 14, 10, 15, 8, false);
        下.interactable = true;

        var 页码 = 文字(bg, "列表页码", 140, 942, 122, 22, 19, new Color32(41, 72, 63, 255), TextAlignmentOptions.Center);
        页码.text = "1 – 7 / 12";
        脚本.上一页按钮 = 上;
        脚本.下一页按钮 = 下;
        脚本.列表页码 = 页码;
    }

    /// <summary>分页箭头的一个状态图标；坐标为相对 43×29 热区左上角的偏移（取自 layout.json 的 sampleRect-control.rect）。</summary>
    static void 翻页图标(Button 按钮, string 节点名, string 图标文件, float x, float y, float w, float h, bool 激活)
    {
        Image 图 = 贴图(按钮.transform, 节点名, 取图标(图标文件), x, y, w, h);
        图.preserveAspect = true;
        图.gameObject.SetActive(激活);
    }

    static void 主按钮(Transform bg, string 名, float x, float y, float w, float h, string 切图路径, float 字号)
    {
        Transform t = bg.Find(名);
        if (t == null) { Debug.LogWarning("找不到按钮：" + 名); return; }

        屏幕(bg, t, x, y, w, h);
        var img = t.GetComponent<Image>();
        if (img != null)
        {
            img.sprite = 取图(切图路径);
            img.type = Image.Type.Sliced;
            img.color = Color.white;
            img.raycastTarget = true;
        }

        Transform 旧icon = t.Find("icon");
        if (旧icon != null) 旧icon.gameObject.SetActive(false);

        var text = t.GetComponentInChildren<TextMeshProUGUI>(true);
        if (text != null)
        {
            拉伸((RectTransform)text.transform);
            text.font = 字体;
            text.fontSharedMaterial = 字体 != null ? 字体.material : null;
            text.fontSize = 字号;
            text.color = 按钮字;
            text.alignment = TextAlignmentOptions.Center;
        }

        加提亮(t.gameObject);
    }

    /// <summary>
    /// W1 底部三按钮的内部排版：icon slot 与文字框按美术 CSV 绝对坐标（已换算为相对按钮左上）落位。
    /// 主按钮() 默认把文字拉伸居中，但这三个按钮的样稿是「左侧图标 + 文字」成组定位，文字中心不在底板中心。
    /// </summary>
    static void 布局底部按钮(Button 按钮, string 图标资源, float 图X, float 图Y, float 图W, float 图H,
        float 字X, float 字Y, float 字W, float 字H)
    {
        if (按钮 == null) return;
        Transform 根 = 按钮.transform;

        Transform 图标 = 根.Find("icon");
        if (图标 == null)
        {
            图标 = new GameObject("icon", typeof(RectTransform)).transform;
            图标.SetParent(根, false);
        }
        var irt = 局部(根, "icon", 图X, 图Y, 图W, 图H);
        irt.SetAsFirstSibling();
        var ii = irt.GetComponent<Image>();
        if (ii == null) ii = irt.gameObject.AddComponent<Image>();
        ii.sprite = 取图标(图标资源);
        ii.color = Color.white;
        ii.type = Image.Type.Simple;
        ii.preserveAspect = true;
        ii.raycastTarget = false;
        图标.gameObject.SetActive(true);

        var 字 = 按钮.GetComponentInChildren<TextMeshProUGUI>(true);
        if (字 != null)
        {
            局部(根, 字.gameObject.name, 字X, 字Y, 字W, 字H);
            字.alignment = TextAlignmentOptions.Center;
            字.enableWordWrapping = false;
            字.overflowMode = TextOverflowModes.Overflow;
        }
    }

    static void 加入多语言(GameObject go, int key)
    {
        var tool = go.GetComponent<多语言Tool>();
        if (tool == null) tool = go.AddComponent<多语言Tool>();
        tool.多语言Key = key;
        var t = go.GetComponent<TextMeshProUGUI>();
        if (t != null) tool.text = t;
    }

    static Transform 行根(Transform 字段)
    {
        Transform t = 字段;
        while (t != null && (t.name == "count" || t.name == "bg" || t.name.StartsWith("Text")))
            t = t.parent;
        return t;
    }

    /// <summary>赌坊列表/商店/道具信息等节点在拼装末尾会被归到「主界面主体」下；重跑时必须同时在 bg 与主体中查找，否则会重复创建叠加节点。</summary>
    static Transform 找界面节点(Transform bg, Transform 主体, string 名)
    {
        Transform t = bg != null ? bg.Find(名) : null;
        if (t == null && 主体 != null) t = 主体.Find(名);
        return t;
    }

    /// <summary>销毁同一父节点下的同名重复节点，只保留第一个（早期幂等缺陷在主体下留下过多份叠加标题/花饰）。</summary>
    static void 去重同名(Transform 父, string 名)
    {
        if (父 == null) return;
        Transform 保留 = null;
        var 待删 = new System.Collections.Generic.List<GameObject>();
        for (int i = 0; i < 父.childCount; i++)
        {
            Transform c = 父.GetChild(i);
            if (c.name != 名) continue;
            if (保留 == null) 保留 = c;
            else 待删.Add(c.gameObject);
        }
        foreach (GameObject g in 待删) Object.DestroyImmediate(g);
    }

    /// <summary>一行拆成左标签 + 右数值两段。</summary>
    static void 排版行(Transform 行, float 标签宽, float 值宽, float 标签字号, float 数值字号, Color 标签色, Color 数值色, string 标签文案 = null)
    {
        TextMeshProUGUI 标签 = null;
        TextMeshProUGUI 数值 = null;
        foreach (var t in 行.GetComponentsInChildren<TextMeshProUGUI>(true))
        {
            if (t.name == "count") 数值 = t;
            else if (标签 == null) 标签 = t;
        }

        float 行高 = ((RectTransform)行).sizeDelta.y;
        if (标签 != null)
        {
            屏幕(行, 标签.transform, 0, 0, 标签宽, 行高);
            // 美术 CSV 为定号定宽文本；多语言Tool 会强制自动字号并灌入带冒号的旧文案，本轮按校对稿固定
            标签.enableAutoSizing = false;
            标签.fontSize = 标签字号;
            标签.color = 标签色;
            标签.alignment = TextAlignmentOptions.Left;
            标签.enableWordWrapping = false;
            标签.overflowMode = TextOverflowModes.Overflow;
            var 语言 = 标签.GetComponent<多语言Tool>();
            if (语言 != null) 语言.enabled = false;
            if (!string.IsNullOrEmpty(标签文案)) 标签.text = 标签文案;
        }

        if (数值 != null)
        {
            屏幕(行, 数值.transform, 标签宽 + 50, -1, 值宽, 行高);
            数值.fontSize = 数值字号;
            数值.color = 数值色;
            数值.alignment = TextAlignmentOptions.Left;
            数值.enableWordWrapping = false;
            数值.overflowMode = TextOverflowModes.Overflow;
        }
    }

    static void 补齐底格(Transform 底格组, int 数量)
    {
        if (底格组.childCount == 0) return;
        GameObject 模板 = 底格组.GetChild(0).gameObject;
        while (底格组.childCount < 数量)
            Object.Instantiate(模板, 底格组);
    }

    #endregion

    #region 藏品百科面板

    static void 重做百科面板()
    {
        GameObject root = PrefabUtility.LoadPrefabContents(界面路径);
        try
        {
            Transform 面板 = root.transform.Find("Canvas/藏品百科");
            if (面板 == null) { Debug.LogError("找不到 Canvas/藏品百科"); return; }

            Transform 弹窗 = 面板.Find("Canvas/弹窗");
            if (弹窗 == null) { Debug.LogError("找不到 藏品百科/Canvas/弹窗"); return; }
            屏幕(面板.Find("Canvas"), 弹窗, 0, 0, 1920, 1080);
            清子(弹窗);
            弹窗.SetAsLastSibling();

            Transform canvas = 面板.Find("Canvas");
            Transform mask = canvas.Find("mask");
            if (mask != null)
            {
                拉伸((RectTransform)mask);
                var img = mask.GetComponent<Image>();
                if (img != null)
                {
                    img.color = new Color(0, 0, 0, 0);
                    img.raycastTarget = false;
                }
            }

            // 标题
            var 标题字 = 文字(弹窗, "百科标题", 421, 110, 132, 32, 32, new Color32(255, 241, 205, 255), TextAlignmentOptions.Center, 555);
            标题字.text = "藏品百科";
            贴图(弹窗, "百科花饰", 取图("花饰/藏品百科花饰"), 288, 121, 398, 11);

            // 全部藏品
            Button 全部 = 热区(弹窗, "全部藏品按钮", 798, 106, 122, 41);
            切图(全部.transform, "底", 取图("控件/全部藏品底"), 0, 0, 122, 41);
            文字(全部.transform, "Text (TMP)", 0, 0, 122, 41, 21, new Color32(255, 242, 207, 255), TextAlignmentOptions.Center).text = "全部藏品";

            // 筛选区
            切图(弹窗, "筛选区底", 取图("百科/筛选区底"), 46, 164, 883, 195);
            贴图(弹窗, "筛选分隔", 取图("花饰/筛选分隔线"), 78, 252, 819, 1);
            文字(弹窗, "品质标签", 78, 198, 50, 30, 25, new Color32(255, 237, 198, 255)).text = "品质";
            加入多语言(弹窗.Find("品质标签").gameObject, 90);
            文字(弹窗, "轮廓标签", 78, 280, 50, 30, 25, new Color32(255, 237, 198, 255)).text = "轮廓";

            // 品质筛选：预制体里按 黄→荒 摆放，脚本会反转为 荒→黄
            // 品质筛选：子节点顺序必须为 荒洪宇宙天地玄黄（脚本按此顺序映射品质）
            Transform 品质筛选 = 局部(弹窗, "品质筛选", 0, 0, 1920, 1080);
            清子(品质筛选);
            for (int 序 = 0; 序 < 8; 序++)
            {
                int 品质 = 8 - 序; // 8=荒 … 1=黄
                float x = 163 + 93 * 序;
                float w = (品质 == 1) ? 82 : 81;
                RectTransform item = 局部(品质筛选, "品质筛选" + 品质名[品质], x, 190, w, 47);
                var 底 = 切图(item, "底图", 取图("百科/" + 品质名[品质] + "筛选底"), 0, 0, w, 47);
                底.raycastTarget = true;
                var btn = item.GetComponent<Button>();
                if (btn == null) btn = item.gameObject.AddComponent<Button>();
                btn.targetGraphic = 底;
                btn.transition = Selectable.Transition.None;

                var 字 = 文字(item, "Text (TMP)", 0, 11, w, 26, 26, 品质字色[品质], TextAlignmentOptions.Center);
                字.text = 品质字[品质];

                var gou = 贴图(item, "gou", 取图("状态/品质选中"), -9, -9, w + 18, 65);
                gou.type = Image.Type.Sliced;
                gou.gameObject.SetActive(false);

                加提亮(item.gameObject);
            }

            // 轮廓筛选：运行时由脚本按尺寸实例化
            RectTransform 轮廓筛选 = 局部(弹窗, "轮廓筛选", 161, 268, 727, 57);
            var h = 轮廓筛选.GetComponent<HorizontalLayoutGroup>();
            if (h == null) h = 轮廓筛选.gameObject.AddComponent<HorizontalLayoutGroup>();
            h.spacing = 10;
            h.padding = new RectOffset(0, 0, 0, 0);
            h.childControlWidth = false;
            h.childControlHeight = false;
            h.childForceExpandWidth = false;
            h.childForceExpandHeight = false;
            h.childAlignment = TextAnchor.MiddleLeft;

            // 列表标题
            文字(弹窗, "列表标题", 55, 371, 134, 27, 27, 深墨).text = "藏品列表";
            贴图(弹窗, "标题分隔", 取图("花饰/藏品列表竖线"), 211, 371, 1, 27);
            var 品质标题 = 文字(弹窗, "品质标题", 234, 371, 44, 26, 22, 深墨);
            品质标题.text = "荒品";
            文字(弹窗, "点号", 288, 371, 6, 26, 22, 深墨).text = "·";
            var 轮廓标题 = 文字(弹窗, "轮廓标题", 304, 371, 60, 26, 22, 深墨);
            轮廓标题.text = "1X1";
            // 美术 w02_t0125「共 6 件」：右缘对齐 920，真实数据条数由面板运行时填入
            var 计数标题 = 文字(弹窗, "计数标题", 857, 372, 63, 25, 21, 深墨, TextAlignmentOptions.Right);
            计数标题.text = "共 6 件";

            // 条目列表
            RectTransform 列表 = 局部(弹窗, "藏品列表", 46, 390, 884, 522);
            if (列表.GetComponent<ScrollRect>() == null)
            {
                var sr = 列表.gameObject.AddComponent<ScrollRect>();
                sr.vertical = true;
                sr.horizontal = false;
                sr.scrollSensitivity = 30;
                sr.movementType = ScrollRect.MovementType.Clamped;
            }

            RectTransform 视口 = 局部(列表, "Viewport", 0, 0, 884, 522);
            var 视口图 = 视口.GetComponent<Image>();
            if (视口图 == null) 视口图 = 视口.gameObject.AddComponent<Image>();
            视口图.color = new Color(1, 1, 1, 0.001f);
            视口图.raycastTarget = true;
            var 遮罩 = 视口.GetComponent<RectMask2D>();
            if (遮罩 == null) 遮罩 = 视口.gameObject.AddComponent<RectMask2D>();
            var 旧遮罩 = 视口.GetComponent<Mask>();
            if (旧遮罩 != null) Object.DestroyImmediate(旧遮罩);


            RectTransform 内容 = 局部(视口, "Content", 0, 0, 884, 522);
            内容.anchorMin = new Vector2(0, 1);
            内容.anchorMax = new Vector2(1, 1);
            内容.pivot = new Vector2(0, 1);
            内容.anchoredPosition = Vector2.zero;

            var grid = 内容.GetComponent<GridLayoutGroup>();
            if (grid == null) grid = 内容.gameObject.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(423, 151);
            grid.spacing = new Vector2(17, 15);
            grid.padding = new RectOffset(9, 0, 35, 0);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 2;
            grid.childAlignment = TextAnchor.UpperLeft;

            var fitter = 内容.GetComponent<ContentSizeFitter>();
            if (fitter == null) fitter = 内容.gameObject.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var srRef = 列表.GetComponent<ScrollRect>();
            srRef.viewport = 视口;
            srRef.content = 内容;

            // 底部提示
            贴图(弹窗, "提示菱形", 取图("花饰/提示菱形"), 254, 936, 12, 12);
            文字(弹窗, "提示文字", 278, 929, 441, 25, 21, new Color32(64, 90, 79, 255)).text = "点选右侧已知轮廓，对照同品质、同轮廓的藏品";

            // 旧退出按钮保留但隐藏（新稿没有关闭图标）
            Transform 旧退出 = 面板.Find("Canvas/退出按钮");
            if (旧退出 != null) 旧退出.gameObject.SetActive(false);

            var 脚本 = 面板.GetComponent<藏品百科面板>();
            if (脚本 != null)
            {
                脚本.品质筛选Content = 品质筛选;
                脚本.轮廓筛选Content = 轮廓筛选;
                脚本.列表Content = 内容;
                脚本.品质标题 = 品质标题;
                脚本.轮廓标题 = 轮廓标题;
                脚本.计数标题 = 计数标题;
                脚本.全部藏品Button = 全部;
                脚本.藏品百科ItemPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(窗口目录 + "藏品百科item.prefab");

                // 轮廓筛选：把 11 个尺寸的预制体配好
                var 列表配置 = new List<藏品百科面板.轮廓筛选Prefab项>();
                foreach (藏品尺寸Type 尺寸类型 in System.Enum.GetValues(typeof(藏品尺寸Type)))
                {
                    if (尺寸类型 == 藏品尺寸Type.None) continue;
                    Vector2Int v = 赌坊Config.Get藏品尺寸(尺寸类型);
                    var 项 = new 藏品百科面板.轮廓筛选Prefab项
                    {
                        尺寸 = 尺寸类型,
                        预制体 = AssetDatabase.LoadAssetAtPath<GameObject>(窗口目录 + $"藏品百科轮廓筛选{v.x}{v.y}.prefab"),
                    };
                    列表配置.Add(项);
                }

                脚本.轮廓筛选Prefab列表 = 列表配置;
                UnityEditor.PrefabUtility.RecordPrefabInstancePropertyModifications(脚本);
            }

            AssetDatabase.SaveAssets();
        }
        finally
        {
            PrefabUtility.SaveAsPrefabAsset(root, 界面路径);
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    #endregion

    #region 藏品仓库面板

    static void 重做仓库面板()
    {
        GameObject root = PrefabUtility.LoadPrefabContents(界面路径);
        try
        {
            Transform 面板 = root.transform.Find("Canvas/藏品仓库");
            if (面板 == null) { Debug.LogError("找不到 Canvas/藏品仓库"); return; }

            屏幕(面板.parent, 面板, 0, 0, 1920, 1080);
            清子(面板);

            var 面板图 = 面板.GetComponent<Image>();
            if (面板图 != null) 面板图.enabled = false;

            // 新稿没有关闭图标，保留一个隐藏的退出热区给脚本绑定
            Button 退出热区 = 热区(面板, "退出按钮", 1868, 96, 44, 44);
            退出热区.gameObject.SetActive(false);

            // 标题
            文字(面板, "仓库标题", 1367, 110, 131, 32, 32, 墨色, TextAlignmentOptions.Center).text = "藏品仓库";
            贴图(面板, "仓库花饰", 取图("花饰/藏品仓库花饰"), 1234, 121, 397, 11);

            // 加成栏
            切图(面板, "加成栏底", 取图("仓库/加成栏底"), 992, 170, 881, 100);
            贴图(面板, "加成栏分隔1", 取图("花饰/加成栏竖线"), 1285, 188, 1, 64);
            贴图(面板, "加成栏分隔2", 取图("花饰/加成栏竖线"), 1578, 188, 1, 64);

            var 跟脚标签 = 文字(面板, "跟脚标签", 1075, 188, 126, 25, 21, new Color32(250, 239, 207, 255), TextAlignmentOptions.Center);
            跟脚标签.text = "跟脚倍数加成";
            var 跟脚值 = 文字(面板, "跟脚值", 1075, 221, 126, 31, 26, new Color32(255, 224, 156, 255), TextAlignmentOptions.Center);
            跟脚值.text = "0%";

            var 元素标签 = 文字(面板, "元素标签", 1369, 188, 126, 25, 21, new Color32(250, 239, 207, 255), TextAlignmentOptions.Center);
            元素标签.text = "元素伤害加成";
            var 元素值 = 文字(面板, "元素值", 1369, 221, 126, 31, 26, new Color32(255, 224, 156, 255), TextAlignmentOptions.Center);
            元素值.text = "0%";

            var 最终标签 = 文字(面板, "最终标签", 1663, 188, 126, 25, 21, new Color32(250, 239, 207, 255), TextAlignmentOptions.Center);
            最终标签.text = "最终伤害加成";
            var 最终值 = 文字(面板, "最终值", 1663, 221, 126, 31, 26, new Color32(255, 224, 156, 255), TextAlignmentOptions.Center);
            最终值.text = "0%";

            // 分组滚动区（美术 W4 列表区 y295..1041：高 746；W4 无底部三按钮，列表一直延伸到屏幕下沿）
            RectTransform 滚动 = 局部(面板, "Scroll View", 992, 295, 881, 746);
            var sr = 滚动.GetComponent<ScrollRect>();
            if (sr == null) sr = 滚动.gameObject.AddComponent<ScrollRect>();
            sr.vertical = true;
            sr.horizontal = false;
            sr.scrollSensitivity = 30;
            sr.movementType = ScrollRect.MovementType.Clamped;

            RectTransform 视口 = 局部(滚动, "Viewport", 0, 0, 881, 746);
            var 视口图 = 视口.GetComponent<Image>();
            if (视口图 == null) 视口图 = 视口.gameObject.AddComponent<Image>();
            视口图.color = new Color(1, 1, 1, 0.001f);
            视口图.raycastTarget = true;
            var 遮罩 = 视口.GetComponent<RectMask2D>();
            if (遮罩 == null) 遮罩 = 视口.gameObject.AddComponent<RectMask2D>();
            var 旧遮罩 = 视口.GetComponent<Mask>();
            if (旧遮罩 != null) Object.DestroyImmediate(旧遮罩);


            RectTransform 内容 = 局部(视口, "Content", 0, 0, 881, 746);
            内容.anchorMin = new Vector2(0, 1);
            内容.anchorMax = new Vector2(1, 1);
            内容.pivot = new Vector2(0, 1);
            内容.anchoredPosition = Vector2.zero;

            var v = 内容.GetComponent<VerticalLayoutGroup>();
            if (v == null) v = 内容.gameObject.AddComponent<VerticalLayoutGroup>();
            v.spacing = 10;
            v.padding = new RectOffset(0, 0, 0, 0);
            v.childControlWidth = true;
            v.childControlHeight = true;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;
            v.childAlignment = TextAnchor.UpperLeft;

            var fitter = 内容.GetComponent<ContentSizeFitter>();
            if (fitter == null) fitter = 内容.gameObject.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            sr.viewport = 视口;
            sr.content = 内容;

            var 脚本 = 面板.GetComponent<藏品仓库>();
            if (脚本 != null)
            {
                脚本.exitButton = 退出热区;
                脚本.content = 内容.gameObject;
                脚本.总跟脚倍数 = 跟脚值;
                脚本.总元素伤害 = 元素值;
                脚本.总最终伤害 = 最终值;
                UnityEditor.PrefabUtility.RecordPrefabInstancePropertyModifications(脚本);
            }

            AssetDatabase.SaveAssets();
        }
        finally
        {
            PrefabUtility.SaveAsPrefabAsset(root, 界面路径);
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    #endregion

    #region 弹窗

    static void 重做详情弹窗()
    {
        GameObject root = PrefabUtility.LoadPrefabContents(界面路径);
        try
        {
            Transform 面板 = root.transform.Find("Canvas/详情窗口 (1)");
            if (面板 == null) { Debug.LogError("找不到 Canvas/详情窗口 (1)"); return; }

            Transform canvas = 面板.Find("Canvas");
            if (canvas == null) { Debug.LogError("详情窗口缺少 Canvas"); return; }

            // 内层 Canvas 的矩形对齐到屏幕 1920×1080（与藏品百科面板一致）
            var 画布 = (RectTransform)canvas;
            画布.anchorMin = Vector2.zero;
            画布.anchorMax = Vector2.zero;
            画布.pivot = new Vector2(0.5f, 0.5f);
            画布.offsetMin = new Vector2(-960, -540);
            画布.offsetMax = new Vector2(960, 540);

            Transform mask = canvas.Find("mask");
            Transform 弹窗 = canvas.Find("bg");
            if (弹窗 == null)
            {
                弹窗 = 局部(canvas, "bg", 0, 0, 1920, 1080).transform;
            }
            清子(弹窗);
            屏幕(canvas, 弹窗, 570, 264, 780, 564);
            弹窗.SetAsLastSibling();

            if (mask != null)
            {
                拉伸((RectTransform)mask);
                var mi = mask.GetComponent<Image>();
                if (mi != null)
                {
                    mi.sprite = 取图("弹窗/遮罩");
                    mi.type = Image.Type.Simple;
                    mi.color = Color.white;
                    mi.raycastTarget = true;
                }
            }

            贴图(弹窗, "弹窗底", 取图("弹窗/赌坊详情底"), 0, 0, 780, 564);
            贴图(弹窗, "弹窗标题底", 取图("弹窗/弹窗标题底"), 630 - 570, 312 - 264, 660, 73);

            // 标题（w08_t0276：31号 #FFE4B4，坐标 665,333）。
            // 不挂多语言 Tool：旧键 69 的中文是「详情」，会在运行一帧后覆盖美术定名「赌坊详情」。
            var 标题字 = 文字(弹窗, "标题", 665 - 570, 333 - 264, 128, 31, 31, new Color32(255, 228, 180, 255), TextAlignmentOptions.Center);
            标题字.text = "赌坊详情";
            var 标题语言 = 标题字.GetComponent<多语言Tool>();
            if (标题语言 != null) Object.DestroyImmediate(标题语言);

            // 美术 W8 固定三段正文（逐字取自 动态文字.csv w08_t0273 / w08_t0274 / w08_t0275）
            var 正文1 = 段落(弹窗, "正文1", 668 - 570, 411 - 264, 575, 98, 23, 墨色);
            正文1.text = "在赌坊列表选择场地，点击商店道具直接查看线索。道具信息只保留最近一次结果，换仓后清空。点击仓格，对照左侧百科中的藏品。";

            var 正文2 = 段落(弹窗, "正文2", 668 - 570, 540 - 264, 575, 62, 23, 墨色);
            正文2.text = "开仓会揭示本仓藏品。换仓可重新查看线索。点击藏品仓库，可在右侧查阅已有藏品。";

            var 正文3 = 段落(弹窗, "正文3", 668 - 570, 632 - 264, 567, 25, 21, new Color32(84, 107, 91, 255));
            正文3.text = "预览每仓可点击三次道具，使用示例数据，不消耗实际灵石。";

            // 知道了：视觉底图按 layout.json 210×71@855,681（热区 w08_cancel 192×55@864,687 落在其内）
            Button 知道了 = 热区(弹窗, "知道了按钮", 855 - 570, 681 - 264, 210, 71);
            切图(知道了.transform, "底", 取图("控件/金色主按钮"), 0, 0, 210, 71);
            文字(知道了.transform, "Text (TMP)", 0, 0, 210, 71, 27, 按钮字, TextAlignmentOptions.Center).text = "知道了";

            // 遮罩点击等同「知道了」（美术弹窗模态，w08_cancel 回到窗口1）
            Button maskBtn = null;
            if (mask != null)
            {
                maskBtn = mask.GetComponent<Button>();
                if (maskBtn == null) maskBtn = mask.gameObject.AddComponent<Button>();
            }

            // 停用旧的通用详情动态填充（详情窗口.cs 会实例化玩法详情条目，与美术 W8 固定三段不符），
            // 显隐与关闭统一由 赌坊界面 控制。
            var 旧脚本 = 面板.GetComponent<详情窗口>();
            if (旧脚本 != null)
            {
                旧脚本.enabled = false;
                旧脚本.maskButton = null;
                旧脚本.退出按钮 = null;
                旧脚本.content = null;
                UnityEditor.PrefabUtility.RecordPrefabInstancePropertyModifications(旧脚本);
            }

            var 主脚本 = root.GetComponentInChildren<赌坊界面>(true);
            if (主脚本 != null)
            {
                主脚本.详情知道了按钮 = 知道了;
                主脚本.详情mask按钮 = maskBtn;
                UnityEditor.PrefabUtility.RecordPrefabInstancePropertyModifications(主脚本);
            }

            AssetDatabase.SaveAssets();
        }
        finally
        {
            PrefabUtility.SaveAsPrefabAsset(root, 界面路径);
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    static void 重做确认弹窗()
    {
        GameObject root = PrefabUtility.LoadPrefabContents(界面路径);
        try
        {
            Transform 面板 = root.transform.Find("Canvas/确认更换赌坊提示弹窗");
            if (面板 == null) { Debug.LogError("找不到 确认更换赌坊提示弹窗"); return; }

            屏幕(面板, 面板, 0, 0, 1920, 1080);
            var 面板图 = 面板.GetComponent<Image>();
            if (面板图 != null) 面板图.enabled = false;

            Transform mask = 面板.Find("mask");
            Transform 弹窗底 = 面板.Find("bg (1)");
            if (弹窗底 == null) 弹窗底 = 局部(面板, "bg (1)", 0, 0, 780, 346);

            // 弹窗底会被清空重建，按钮在这里全新创建
            if (mask != null)
            {
                拉伸((RectTransform)mask);
                var mi = mask.GetComponent<Image>();
                if (mi != null)
                {
                    mi.sprite = 取图("弹窗/遮罩");
                    mi.type = Image.Type.Simple;
                    mi.color = Color.white;
                    mi.raycastTarget = true;
                    mi.enabled = true;
                }
            }

            屏幕(面板, 弹窗底, 570, 373, 780, 346);
            弹窗底.SetAsLastSibling();
            var 底图 = 弹窗底.GetComponent<Image>();
            if (底图 == null) 底图 = 弹窗底.gameObject.AddComponent<Image>();
            底图.sprite = 取图("弹窗/退出赌坊底");
            底图.type = Image.Type.Sliced;
            底图.color = Color.white;

            清子(弹窗底);
            切图(弹窗底, "弹窗标题底", 取图("弹窗/弹窗标题底"), 630 - 570, 421 - 373, 660, 73);

            var 标题字 = 文字(弹窗底, "title", 665 - 570, 442 - 373, 128, 31, 31, new Color32(255, 228, 180, 255), TextAlignmentOptions.Center);
            标题字.text = "更换赌坊";

            var 正文 = 文字(弹窗底, "正文", 668 - 570, 520 - 373, 437, 27, 23, 墨色);
            正文.text = "更换赌坊会重开当前仓库，确定更换吗？";

            // 返回
            Button 返回按钮 = 热区(弹窗底, "返回button", 748 - 570, 574 - 373, 206, 67);
            切图(返回按钮.transform, "底", 取图("控件/青色次按钮"), 0, 0, 206, 67);
            var 返回字 = 文字(返回按钮.transform, "Text (TMP)", 0, 0, 206, 67, 27, 按钮字, TextAlignmentOptions.Center, 111);
            返回字.text = "返回";

            // 确认
            Button 确认按钮 = 热区(弹窗底, "确认button", 964 - 570, 572 - 373, 210, 71);
            切图(确认按钮.transform, "底", 取图("控件/金色主按钮"), 0, 0, 210, 71);
            var 确认字 = 文字(确认按钮.transform, "Text (TMP)", 0, 0, 210, 71, 27, 按钮字, TextAlignmentOptions.Center);
            确认字.text = "确认";

            var 脚本 = root.GetComponentInChildren<赌坊界面>(true);
            if (脚本 != null)
            {
                脚本.确认button = 确认按钮;
                脚本.返回button = 返回按钮;
                脚本.更换赌坊maskbutton = mask != null ? mask.GetComponent<Button>() : null;
                UnityEditor.PrefabUtility.RecordPrefabInstancePropertyModifications(脚本);
            }

            AssetDatabase.SaveAssets();
        }
        finally
        {
            PrefabUtility.SaveAsPrefabAsset(root, 界面路径);
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    /// <summary>美术窗口9：退出赌坊二次确认。
    /// 独立于「确认更换赌坊提示弹窗」（后者负责换坊确认），由页眉 X / Esc 打开；
    /// 返回（w09_cancel）回窗口1，退出（w09_leave）真正关闭界面。</summary>
    static void 重做退出弹窗()
    {
        GameObject root = PrefabUtility.LoadPrefabContents(界面路径);
        try
        {
            Transform canvas = root.transform.Find("Canvas");
            if (canvas == null) { Debug.LogError("重做退出弹窗：找不到 Canvas"); return; }

            RectTransform 面板 = 局部(canvas, "退出赌坊弹窗", 0, 0, 1920, 1080);
            屏幕(canvas, 面板, 0, 0, 1920, 1080);
            var 面板图 = 面板.GetComponent<Image>();
            if (面板图 != null) 面板图.enabled = false;

            // 全屏遮罩（模态），点击等同「返回」
            Transform mask = 面板.Find("mask");
            if (mask == null) mask = 局部(面板, "mask", 0, 0, 1920, 1080);
            拉伸((RectTransform)mask);
            var mi = mask.GetComponent<Image>();
            if (mi == null) mi = mask.gameObject.AddComponent<Image>();
            mi.sprite = 取图("弹窗/遮罩");
            mi.type = Image.Type.Simple;
            mi.color = Color.white;
            mi.raycastTarget = true;
            mi.enabled = true;
            var maskBtn = mask.GetComponent<Button>();
            if (maskBtn == null) maskBtn = mask.gameObject.AddComponent<Button>();
            maskBtn.targetGraphic = mi;
            maskBtn.transition = Selectable.Transition.None;

            // 退出赌坊底 780×346 @570,373
            Transform 弹窗底 = 面板.Find("bg");
            if (弹窗底 == null) 弹窗底 = 局部(面板, "bg", 570, 373, 780, 346);
            屏幕(面板, 弹窗底, 570, 373, 780, 346);
            弹窗底.SetAsLastSibling();
            var 底图 = 弹窗底.GetComponent<Image>();
            if (底图 == null) 底图 = 弹窗底.gameObject.AddComponent<Image>();
            底图.sprite = 取图("弹窗/退出赌坊底");
            底图.type = Image.Type.Sliced;
            底图.color = Color.white;

            清子(弹窗底);
            切图(弹窗底, "弹窗标题底", 取图("弹窗/弹窗标题底"), 630 - 570, 421 - 373, 660, 73);

            var 标题字 = 文字(弹窗底, "标题", 665 - 570, 442 - 373, 128, 31, 31, new Color32(255, 228, 180, 255), TextAlignmentOptions.Center);
            标题字.text = "退出赌坊";

            var 正文 = 段落(弹窗底, "正文", 668 - 570, 520 - 373, 437, 27, 23, 墨色);
            正文.text = "当前为本地界面预览，退出后可重新进入。";

            // 返回（w09_cancel → 窗口1）：青色次按钮 206×67 @748,574
            Button 返回按钮 = 热区(弹窗底, "返回button", 748 - 570, 574 - 373, 206, 67);
            切图(返回按钮.transform, "底", 取图("控件/青色次按钮"), 0, 0, 206, 67);
            文字(返回按钮.transform, "Text (TMP)", 0, 0, 206, 67, 27, 按钮字, TextAlignmentOptions.Center).text = "返回";

            // 退出（w09_leave → 窗口0）：金色主按钮 210×71 @964,572
            Button 退出按钮 = 热区(弹窗底, "退出button", 964 - 570, 572 - 373, 210, 71);
            切图(退出按钮.transform, "底", 取图("控件/金色主按钮"), 0, 0, 210, 71);
            文字(退出按钮.transform, "Text (TMP)", 0, 0, 210, 71, 27, 按钮字, TextAlignmentOptions.Center).text = "退出";

            var 脚本 = root.GetComponentInChildren<赌坊界面>(true);
            if (脚本 != null)
            {
                脚本.退出确认弹窗 = 面板.gameObject;
                脚本.退出返回button = 返回按钮;
                脚本.退出确认button = 退出按钮;
                脚本.退出maskbutton = maskBtn;
                UnityEditor.PrefabUtility.RecordPrefabInstancePropertyModifications(脚本);
            }

            // 弹窗默认隐藏，由页眉 X / Esc 打开
            面板.gameObject.SetActive(false);

            AssetDatabase.SaveAssets();
        }
        finally
        {
            PrefabUtility.SaveAsPrefabAsset(root, 界面路径);
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    #endregion
}
