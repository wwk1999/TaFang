using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 按美术终版「赌坊_绿黄红十二坊_程序切图」重拼赌坊主界面外壳与列表/商店/道具信息/藏品格。
/// 旧界面节点直接原地改尺寸换切图，脚本字段不动；藏品百科、藏品仓库、详情等弹窗这次不重拼。
/// 菜单：工具 / 拼装赌坊界面
/// </summary>
public static class 赌坊界面拼装
{
    const string 美术根 = "Assets/Art/美术终版/赌坊_绿黄红十二坊_程序切图/";
    const string 贴图根 = "Assets/Resources/Sprite/赌坊新/";
    const string 字体路径 = "Assets/Art/Font/ttf/演示魁本楷书 SDF.asset";
    const string 提亮材质路径 = "Assets/Shaders/UIBrightness.mat";
    const string 窗口目录 = "Assets/Resources/Prefabs/Window/赌坊/";
    const string 界面路径 = 窗口目录 + "赌坊界面.prefab";

    static readonly Color32 标题金 = new Color32(252, 224, 163, 255);
    static readonly Color32 数字金 = new Color32(255, 237, 198, 255);
    static readonly Color32 按钮字 = new Color32(255, 242, 208, 255);
    // 米色宣纸区域上的标题/数值，用深墨绿保证可读
    static readonly Color32 墨色 = new Color32(38, 60, 52, 255);

    // 仓库格：每格 87（82 切图 + 5 间距）
    const float 格距 = 87f;
    const float 格间隙 = 5f;

    static TMP_FontAsset 字体;
    static Material 提亮材质;

    static readonly (string 源目录, string 目标目录)[] 目录映射 =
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

    static readonly Vector2Int[] 藏品尺寸 =
    {
        new Vector2Int(1, 1), new Vector2Int(1, 2), new Vector2Int(2, 1),
        new Vector2Int(1, 3), new Vector2Int(3, 1), new Vector2Int(2, 2),
        new Vector2Int(3, 3), new Vector2Int(2, 4), new Vector2Int(4, 2),
        new Vector2Int(2, 5), new Vector2Int(5, 2),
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
        重做界面();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("赌坊界面拼装完成");
    }

    #region 切图

    static void 导入切图()
    {
        foreach (var 项 in 目录映射)
        {
            string 源目录 = 美术根 + 项.源目录;
            if (!Directory.Exists(源目录)) { Debug.LogWarning("缺少美术目录：" + 源目录); continue; }

            确保目录(贴图根 + 项.目标目录);
            foreach (string file in Directory.GetFiles(源目录, "*.png"))
            {
                string 目标 = 贴图根 + 项.目标目录 + "/" + Path.GetFileName(file);
                if (AssetDatabase.LoadAssetAtPath<Texture2D>(目标) == null)
                    AssetDatabase.CopyAsset(源目录 + "/" + Path.GetFileName(file), 目标);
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

    static Sprite 取道具图标()
    {
        foreach (Object o in AssetDatabase.LoadAllAssetsAtPath("Assets/Resources/Sprite/DaoJu/道具.png"))
        {
            if (o is Sprite s && s.name == "道具_0") return s;
        }

        return null;
    }

    #endregion

    #region 基础节点

    /// <summary>相对父节点左上角的定位（父节点必须已定好尺寸）。</summary>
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

    /// <summary>屏幕级定位：1920×1080 左上角坐标。</summary>
    static RectTransform 定位(Transform 父, string 名, float x, float y, float w, float h)
    {
        RectTransform rt = 局部(父, 名, 0, 0, w, h);
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(x + w * 0.5f - 960f, 540f - (y + h * 0.5f));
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

    static Image 屏幕贴图(Transform 父, string 名, Sprite sprite, float x, float y, float w, float h)
    {
        RectTransform rt = 定位(父, 名, x, y, w, h);
        var img = rt.GetComponent<Image>();
        if (img == null) img = rt.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.color = Color.white;
        img.type = Image.Type.Simple;
        img.raycastTarget = false;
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

    static void 加提亮(GameObject go)
    {
        if (提亮材质 == null) return;
        var 提亮 = go.GetComponent<UI提亮>();
        if (提亮 == null) 提亮 = go.AddComponent<UI提亮>();
        提亮.提亮材质 = 提亮材质;
    }

    static void 隐图(Transform 父, string 名)
    {
        Transform t = 父.Find(名);
        if (t == null) return;
        t.gameObject.SetActive(true);
        var img = t.GetComponent<Image>();
        if (img != null) img.enabled = false;
    }

    static void 清子(Transform t)
    {
        for (int i = t.childCount - 1; i >= 0; i--)
            Object.DestroyImmediate(t.GetChild(i).gameObject);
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
            var 建筑 = 贴图(root.transform, "建筑", 取图("十二坊/列表建筑/01_铜钱巷"), 0, 0, 323, 99);
            var 选中 = 贴图(root.transform, "选中框", 取图("十二坊/选中金框_四周外扩8px"), -8, -8, 339, 115);

            var name = 文字(root.transform, "name", 16, 10, 280, 32, 26, 标题金);
            name.text = "铜钱巷";

            RectTransform 价格行 = 局部(root.transform, "首仓价格", 16, 52, 250, 30);
            var icon = 贴图(价格行, "icon", 取道具图标(), 0, 4, 20, 22);
            icon.preserveAspect = true;
            var count = 文字(价格行, "count", 26, 0, 210, 30, 18, 数字金);
            count.text = "9999999";

            var comp = root.GetComponent<赌坊item>();
            comp.bg = bg;
            comp.建筑 = 建筑;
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
            var icon = 贴图(root.transform, "icon", null, 22, 12, 86, 86);
            icon.preserveAspect = true;
            var name = 文字(root.transform, "name", 5, 100, 120, 24, 18, 数字金, TextAlignmentOptions.Center);
            name.text = "道具";
            RectTransform 价格行 = 局部(root.transform, "count", 15, 124, 100, 22);
            var 币 = 贴图(价格行, "icon", 取道具图标(), 0, 2, 16, 18);
            币.preserveAspect = true;
            var 数 = 文字(价格行, "Text (TMP)", 20, 0, 78, 22, 16, 数字金);
            数.text = "999999";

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

            贴图(root.transform, "bg", 取图("商店/道具结果底条"), 0, 0, 520, 61);
            var content = 文字(root.transform, "Text (TMP)", 18, 0, 484, 61, 20, 数字金);
            content.text = "仓库总格子数：0";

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

                // 名称：底条 + 文字，整体作为 name 节点，未揭示时由赌坊界面统一隐藏
                float 名宽 = Mathf.Min(宽 - 4, 80);
                RectTransform name节点 = 局部(root.transform, "name", (宽 - 名宽) * 0.5f, 高 - 26, 名宽, 24);
                贴图(name节点, "底", 取图("附层/名称底条"), 0, 0, 名宽, 24);
                var 名文字 = 文字(name节点, "Text (TMP)", 0, 0, 名宽, 24, 14, 数字金, TextAlignmentOptions.Center);
                名文字.text = "藏品";

                PrefabUtility.SaveAsPrefabAsset(root, 路径);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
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

            // 顶栏旧底板与旧调试节点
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

            // 2) 顶栏标题 / 页签 / 退出
            Transform 标题 = bg.Find("标题");
            if (标题 != null)
            {
                Transform 底 = 标题.Find("bg");
                if (底 != null) 底.gameObject.SetActive(false);
                定位(bg, "标题", 860, 4, 200, 52);
                var t = 标题.GetComponentInChildren<TextMeshProUGUI>(true);
                if (t != null)
                {
                    t.text = "赌坊";
                    t.font = 字体;
                    t.fontSharedMaterial = 字体 != null ? 字体.material : null;
                    t.fontSize = 44;
                    t.color = 标题金;
                    t.alignment = TextAlignmentOptions.Center;
                    拉伸((RectTransform)t.transform);
                }
            }

            页签(bg, "藏品仓库", 1310, 10, 179, 40, true);
            页签(bg, "藏品百科按钮", 1494, 10, 179, 40, false);
            页签(bg, "详情按钮", 1678, 10, 90, 40, false);

            Transform 退出 = bg.Find("退出按钮");
            if (退出 != null)
            {
                定位(bg, "退出按钮", 1795, 10, 80, 40);
                隐图(退出, "bg");
                Transform icon = 退出.Find("icon");
                if (icon != null)
                {
                    局部(退出, "icon", 0, 0, 80, 40);
                    var img = icon.GetComponent<Image>();
                    if (img != null)
                    {
                        img.sprite = null;
                        img.color = new Color(0, 0, 0, 0);
                        img.raycastTarget = true;
                    }
                    TextMeshProUGUI 关闭字 = icon.Find("关闭字")?.GetComponent<TextMeshProUGUI>();
                    if (关闭字 == null)
                        关闭字 = 文字(icon, "关闭字", 0, 0, 80, 40, 26, 标题金, TextAlignmentOptions.Center, 732);
                    关闭字.text = "退出";
                    关闭字.fontSize = 26;
                    关闭字.color = 标题金;
                    拉伸((RectTransform)关闭字.transform);
                }
            }

            // 3) 左侧赌坊列表
            Transform 列表 = bg.Find("赌坊列表");
            if (列表 != null)
            {
                定位(bg, "赌坊列表", 18, 92, 335, 880);
                Transform 列表bg = 列表.Find("bg");
                if (列表bg != null) 列表bg.gameObject.SetActive(false);

                Transform 列表title = 列表.Find("title");
                if (列表title != null)
                {
                    局部(列表, "title", 6, 0, 323, 36);
                    隐图(列表title, "bg");
                    var t = 列表title.Find("bg/Text (TMP)")?.GetComponent<TextMeshProUGUI>() ?? 列表title.GetComponentInChildren<TextMeshProUGUI>(true);
                    if (t != null)
                    {
                        t.font = 字体;
                        t.fontSharedMaterial = 字体 != null ? 字体.material : null;
                        t.fontSize = 26;
                        t.color = 标题金;
                        t.alignment = TextAlignmentOptions.Left;
                        拉伸((RectTransform)t.transform);
                    }
                }
                if (列表.Find("列表花饰") == null)
                    贴图(列表, "列表花饰", 取图("花饰/赌坊列表花饰"), 6, 36, 281, 11);

                Transform scroll = 列表.Find("Scroll View");
                if (scroll != null) 局部(列表, "Scroll View", 0, 54, 335, 826);

                Transform 列表内容 = scroll != null ? scroll.Find("Viewport/Content") : null;
                if (列表内容 != null)
                {
                    清子(列表内容);
                    var v = 列表内容.GetComponent<VerticalLayoutGroup>();
                    if (v != null)
                    {
                        v.spacing = 12;
                        v.padding = new RectOffset(6, 6, 2, 2);
                    }
                }
            }

            if (bg.Find("场地竖线") == null)
                屏幕贴图(bg, "场地竖线", 取图("花饰/场地竖线"), 368, 126, 1, 886);

            // 4) 中间当前仓库
            Transform 仓库 = bg.Find("当前仓库");
            if (仓库 != null)
            {
                定位(bg, "当前仓库", 395, 92, 911, 823);
                Transform 仓库bg = 仓库.Find("bg");
                if (仓库bg != null)
                {
                    var img = 仓库bg.GetComponent<Image>();
                    if (img != null)
                    {
                        img.sprite = 取图("底图/仓盘底图");
                        img.type = Image.Type.Simple;
                        img.color = Color.white;
                    }
                }

                // 旧标题里只有「藏品总价值：」没有仓库名，整块隐藏后新写标题
                Transform 仓标题 = 仓库.Find("bg/标题") ?? 仓库.Find("标题");
                if (仓标题 != null) 仓标题.gameObject.SetActive(false);
                if (仓库.Find("仓库标题文字") == null)
                {
                    var 仓标题字 = 文字(仓库, "仓库标题文字", 24, 10, 420, 38, 28, 标题金, TextAlignmentOptions.Left, 556);
                    仓标题字.text = "当前仓库";
                }
                if (仓库.Find("仓库花饰") == null)
                    贴图(仓库, "仓库花饰", 取图("花饰/藏品仓库花饰"), 24, 50, 397, 11);

                // 当前轮数
                Transform 轮数行 = 脚本.当前轮数 != null ? 脚本.当前轮数.transform.parent : null;
                if (轮数行 != null)
                {
                    局部(仓库, "当前轮数", 690, 12, 200, 36);
                    排版行(轮数行, 110, 80, 22, 24);
                }
                if (仓库.Find("轮次竖线") == null)
                    贴图(仓库, "轮次竖线", 取图("花饰/轮次竖线"), 678, 18, 1, 24);

                Transform 仓体 = 仓库.Find("仓库");
                if (仓体 != null)
                {
                    局部(仓库, "仓库", 23, 90, 865, 715);
                    // 旧仓库白底框会盖住新仓盘底图，只关图不关节点（里面还有滚动区）
                    隐图(仓体, "bg");

                    // 旧仓库滚动区自带半透明白底，会盖住新仓盘底图
                    Transform 仓滚动 = 仓体.Find("bg/content/Scroll View");
                    if (仓滚动 != null)
                    {
                        var 滚动图 = 仓滚动.GetComponent<Image>();
                        if (滚动图 != null)
                        {
                            Color c = 滚动图.color;
                            c.a = 0;
                            滚动图.color = c;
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
                        }
                        补齐底格(底格组);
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
                    背包.行数 = 8;
                    背包.列数 = 10;
                    背包.每格像素 = 格距;
                    背包.物品间距 = 格间隙;
                    背包.开启时随机 = false;
                }
            }

            // 5) 右侧商店
            Transform 商店 = bg.Find("商店");
            if (商店 != null)
            {
                定位(bg, "商店", 1330, 120, 570, 470);
                Transform sbg = 商店.Find("bg");
                if (sbg != null) sbg.gameObject.SetActive(false);

                Transform stitle = 商店.Find("标题");
                if (stitle != null)
                {
                    局部(商店, "标题", 12, 0, 272, 36);
                    隐图(stitle, "bg");
                    var t = stitle.Find("bg/Text (TMP)")?.GetComponent<TextMeshProUGUI>() ?? stitle.GetComponentInChildren<TextMeshProUGUI>(true);
                    if (t != null)
                    {
                        t.font = 字体;
                        t.fontSharedMaterial = 字体 != null ? 字体.material : null;
                        t.fontSize = 26;
                        t.color = 墨色;
                        t.alignment = TextAlignmentOptions.Left;
                        拉伸((RectTransform)t.transform);
                    }
                }
                if (商店.Find("商店花饰节点") == null)
                    贴图(商店, "商店花饰节点", 取图("花饰/商店花饰"), 12, 38, 272, 11);

                Transform scontent = 商店.Find("商店content");
                if (scontent != null)
                {
                    局部(商店, "商店content", 10, 56, 550, 406);
                    Transform sscroll = scontent.Find("Scroll View");
                    if (sscroll != null) 拉伸((RectTransform)sscroll);

                    Transform sc = scontent.Find("Scroll View/Viewport/Content");
                    if (sc != null)
                    {
                        清子(sc);
                        var grid = sc.GetComponent<GridLayoutGroup>();
                        if (grid != null)
                        {
                            grid.cellSize = new Vector2(130, 149);
                            grid.spacing = new Vector2(10, 10);
                            grid.padding = new RectOffset(0, 0, 0, 0);
                            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
                            grid.constraintCount = 4;
                        }
                    }
                }
            }

            // 6) 右侧道具信息
            Transform 信息 = bg.Find("道具信息");
            if (信息 != null)
            {
                定位(bg, "道具信息", 1330, 612, 570, 340);
                Transform 信息bg = 信息.Find("bg");
                if (信息bg != null)
                {
                    var img = 信息bg.GetComponent<Image>();
                    if (img != null) img.enabled = false;
                }

                // 旧的道具信息标题节点（与新版标题叠字）
                Transform 旧信息标题 = 信息.Find("标题");
                if (旧信息标题 != null) 旧信息标题.gameObject.SetActive(false);

                TextMeshProUGUI 信息标题 = 信息.Find("信息标题")?.GetComponent<TextMeshProUGUI>();
                if (信息标题 == null)
                {
                    信息标题 = 文字(信息, "信息标题", 12, 0, 338, 36, 26, 墨色, TextAlignmentOptions.Left, 540);
                }
                信息标题.text = "道具信息";
                信息标题.font = 字体;
                信息标题.fontSharedMaterial = 字体 != null ? 字体.material : null;
                信息标题.fontSize = 26;
                信息标题.color = 墨色;
                信息标题.alignment = TextAlignmentOptions.Left;
                局部(信息, "信息标题", 12, 0, 338, 36);
                if (信息.Find("信息花饰") == null)
                    贴图(信息, "信息花饰", 取图("花饰/道具信息花饰"), 12, 38, 338, 11);

                Transform 信息content = 信息.Find("bg/content");
                if (信息content != null)
                {
                    局部(信息bg, "content", 25, 56, 540, 278);
                    清子(信息content);
                    var v = 信息content.GetComponent<VerticalLayoutGroup>();
                    if (v != null)
                    {
                        v.spacing = 8;
                        v.padding = new RectOffset(0, 0, 0, 0);
                    }
                }
            }

            // 7) 底部数值与按钮
            Transform 灵气行 = 脚本.当前灵石 != null ? 行根(脚本.当前灵石.transform) : null;
            if (灵气行 != null)
            {
                定位(bg, "当前灵气", 34, 974, 300, 66);
                Transform 灵气底 = 灵气行.Find("bg");
                if (灵气底 != null)
                {
                    拉伸((RectTransform)灵气底);
                    隐图(灵气行, "bg");
                }
                排版行(灵气行, 140, 150, 24, 26);
                设行色(灵气行, 墨色);
            }

            Transform 价格行 = 脚本.仓库价格 != null ? 行根(脚本.仓库价格.transform) : null;
            if (价格行 != null)
            {
                定位(bg, "仓库价格", 354, 974, 340, 66);
                Transform 价格底 = 价格行.Find("bg");
                if (价格底 != null)
                {
                    拉伸((RectTransform)价格底);
                    隐图(价格行, "bg");
                }
                排版行(价格行, 180, 150, 24, 26);
                设行色(价格行, 墨色);
            }

            // 页码旧节点：之前拼装残留的空行
            Transform 残留 = bg.Find("藏品总价值");
            if (残留 != null) Object.DestroyImmediate(残留.gameObject);

            // 藏品总价值暂放仓库标题里，先隐藏避免与新标题叠字
            if (脚本.藏品总价值 != null) 脚本.藏品总价值.gameObject.SetActive(false);

            主按钮(bg, "下一轮按钮 ", 980, 970, 226, 77, "控件/青色次按钮", 26);
            主按钮(bg, "换仓", 1225, 970, 226, 77, "控件/青色次按钮", 26);
            主按钮(bg, "买下按钮", 1470, 968, 276, 79, "控件/金色主按钮", 28);

            Transform 调试按钮 = bg.Find("10000次");
            if (调试按钮 != null) 调试按钮.gameObject.SetActive(false);
            Transform 调试数字 = bg.Find("10000次平均价格");
            if (调试数字 != null) 调试数字.gameObject.SetActive(false);

            PrefabUtility.SaveAsPrefabAsset(root, 界面路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    /// <summary>页签：去掉旧红底，只保留文字；选中页签加一条金线。</summary>
    static void 页签(Transform bg, string 名, float x, float y, float w, float h, bool 选中)
    {
        Transform t = bg.Find(名);
        if (t == null) return;
        定位(bg, 名, x, y, w, h);

        var img = t.GetComponent<Image>();
        if (img != null)
        {
            img.sprite = null;
            img.color = new Color(0, 0, 0, 0);
            img.raycastTarget = true;
        }

        var text = t.GetComponentInChildren<TextMeshProUGUI>(true);
        if (text == null) return;
        text.font = 字体;
        text.fontSharedMaterial = 字体 != null ? 字体.material : null;
        text.fontSize = 28;
        text.color = 选中 ? 数字金 : new Color32(214, 198, 160, 255);
        text.alignment = TextAlignmentOptions.Center;
        拉伸((RectTransform)text.transform);

        Transform 线 = t.Find("选中线");
        if (选中 && 线 == null)
            贴图(t, "选中线", 取图("花饰/筛选分隔线"), 10, h - 4, w - 20, 2);
        else if (!选中 && 线 != null)
            线.gameObject.SetActive(false);
    }

    /// <summary>行根：字段通常指向行内的 count，这里向上找到真正的行节点。</summary>
    static Transform 行根(Transform 字段)
    {
        Transform t = 字段;
        while (t != null && (t.name == "count" || t.name == "bg" || t.name.StartsWith("Text")))
            t = t.parent;
        return t;
    }

    /// <summary>把一行拆成左标签 + 右数值两段（直接改这两个 TMP 自身的 RectTransform）。</summary>
    static void 排版行(Transform 行, float 标签宽, float 值宽, float 标签字号, float 数值字号)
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
            直接局部((RectTransform)标签.transform, 0, 0, 标签宽, 行高);
            标签.fontSize = 标签字号;
            标签.alignment = TextAlignmentOptions.Left;
            标签.enableWordWrapping = false;
            标签.overflowMode = TextOverflowModes.Overflow;
        }
        if (数值 != null)
        {
            直接局部((RectTransform)数值.transform, 标签宽, 0, 值宽, 行高);
            数值.fontSize = 数值字号;
            数值.alignment = TextAlignmentOptions.Right;
            数值.enableWordWrapping = false;
            数值.overflowMode = TextOverflowModes.Overflow;
        }
    }

    static void 直接局部(RectTransform rt, float x, float y, float w, float h)
    {
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = new Vector2(x, -y);
        rt.sizeDelta = new Vector2(w, h);
    }

    static void 设行色(Transform 行, Color 色)
    {
        foreach (var t in 行.GetComponentsInChildren<TextMeshProUGUI>(true)) t.color = 色;
    }

    /// <summary>底部主按钮：换切图、居中文字、挂提亮。</summary>
    static void 主按钮(Transform bg, string 名, float x, float y, float w, float h, string 切图, float 字号)
    {
        Transform t = bg.Find(名);
        if (t == null) { Debug.LogWarning("找不到按钮：" + 名); return; }

        定位(bg, 名, x, y, w, h);
        var img = t.GetComponent<Image>();
        if (img != null)
        {
            img.sprite = 取图(切图);
            img.type = Image.Type.Simple;
            img.color = Color.white;
            img.raycastTarget = true;
        }

        Transform 旧icon = t.Find("icon");
        if (旧icon != null) 旧icon.gameObject.SetActive(false);

        var text = t.GetComponentInChildren<TextMeshProUGUI>(true);
        if (text != null)
        {
            text.font = 字体;
            text.fontSharedMaterial = 字体 != null ? 字体.material : null;
            text.fontSize = 字号;
            text.color = 按钮字;
            text.alignment = TextAlignmentOptions.Center;
            拉伸((RectTransform)text.transform);
        }

        加提亮(t.gameObject);
    }

    static void 补齐底格(Transform 底格组)
    {
        if (底格组.childCount == 0) return;
        GameObject 模板 = 底格组.GetChild(0).gameObject;
        while (底格组.childCount < 80)
            Object.Instantiate(模板, 底格组);
    }

    #endregion
}
