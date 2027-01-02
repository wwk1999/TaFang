using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// 「丹药选择弹窗」（MainWindow.prefab 内 UI/丹药选择弹窗）按 关卡弹窗_青绿V03 的 layout 窗口3「选择丹药」重拼。
/// 只换美术与结构，不改逻辑：组件字段 content / 确认Button / exitButton / maskButton 会重新指向新节点。
/// 画布 2560×1440 按 0.75 缩到 1920×1080，窗口 1008×398 → 756×298.5。
/// 菜单：工具/拼装丹药选择弹窗、工具/预览丹药选择弹窗
/// </summary>
public static class 丹药选择弹窗拼装
{
    const float 缩放 = 0.75f;

    const string 美术根 = "Assets/Art/美术终版/关卡弹窗_青绿V03_程序交接/新增UI/";
    const string 资源根 = "Assets/Resources/Sprite/关卡新/";
    const string 主窗口 = "Assets/Resources/Prefabs/Window/MainWindow.prefab";
    const string 丹药Item路径 = "Assets/Resources/Prefabs/Window/炼丹界面/丹药选择Item.prefab";
    const string 字体路径 = "Assets/Art/Font/ttf/演示魁本楷书 SDF.asset";
    const string 提亮材质路径 = "Assets/Shaders/UIBrightness.mat";

    static readonly Color 题字色 = new Color32(0xFF, 0xF3, 0xD6, 0xFF);
    static readonly Color 名称色 = new Color32(0xFF, 0xF0, 0xCE, 0xFF);

    [MenuItem("工具/拼装丹药选择弹窗")]
    public static void 执行()
    {
        准备切图();

        var 提亮材质 = AssetDatabase.LoadAssetAtPath<Material>(提亮材质路径);
        拼装Item(提亮材质);
        拼装窗口(提亮材质);

        AssetDatabase.SaveAssets();
    }

    // ---------------------------------------------------------------- 切图

    static void 准备切图()
    {
        // 源图（美术包）→ 资源图（Resources/Sprite/关卡新）
        拷图("窗口/3_绢底.png", "窗口/绢底_选择丹药.png");
        拷图("窗口/3_云纹.png", "窗口/云纹_选择丹药.png");
        拷图("窗口/3_边框.png", "窗口/边框_选择丹药.png");
        拷图("独立花饰与分隔线/3_题头侧饰.png", "控件/题头侧饰_3.png");
        拷图("组件/详情底_918x152.png", "控件/详情底_918x152.png");
        拷图("组件/主按钮_常态_242x62.png", "控件/主按钮_242x62.png");
        拷图("组件/题头长线_444x8.png", "控件/题头长线_444x8.png");

        // 窗口要加高放 3 行，绢底/边框/详情底按九宫格纵向拉伸，角花与上下边不变形
        设边框("窗口/绢底_选择丹药.png", new Vector4(60f, 60f, 60f, 60f));
        设边框("窗口/边框_选择丹药.png", new Vector4(90f, 90f, 90f, 90f));
        设边框("控件/详情底_918x152.png", new Vector4(60f, 60f, 60f, 60f));
    }

    static void 设边框(string 相对, Vector4 边)
    {
        var ti = AssetImporter.GetAtPath(资源根 + 相对) as TextureImporter;
        if (ti == null) return;
        ti.spriteBorder = 边;
        ti.SaveAndReimport();
    }

    static void 拷图(string 源相对, string 目标相对)
    {
        string 源 = 美术根 + 源相对;
        string 目标 = 资源根 + 目标相对;

        if (AssetDatabase.LoadAssetAtPath<Texture2D>(源) == null)
        {
            Debug.LogWarning("缺美术源图：" + 源);
            return;
        }

        if (AssetDatabase.LoadAssetAtPath<Texture2D>(目标) == null)
        {
            AssetDatabase.CopyAsset(源, 目标);
            AssetDatabase.ImportAsset(目标);
        }

        var ti = AssetImporter.GetAtPath(目标) as TextureImporter;
        if (ti != null)
        {
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = 100;
            ti.mipmapEnabled = false;
            ti.alphaIsTransparency = true;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.filterMode = FilterMode.Bilinear;
            ti.SaveAndReimport();
        }
    }

    static Sprite 取图(string 相对)
    {
        var s = AssetDatabase.LoadAssetAtPath<Sprite>(资源根 + 相对);
        if (s == null) Debug.LogWarning("缺切图：" + 资源根 + 相对);
        return s;
    }

    // ---------------------------------------------------------------- Item

    static void 拼装Item(Material 提亮材质)
    {
        var 根 = PrefabUtility.LoadPrefabContents(丹药Item路径);
        try
        {
            var rt = (RectTransform)根.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(87f, 87f);

            var 根脚本 = 根.GetComponent<丹药选择Item>();
            var bg = (RectTransform)根.transform.Find("bg");
            铺满(bg);
            var bg图 = bg.GetComponent<Image>();
            bg图.sprite = null; // 运行时按品质取 关卡新图.方格底
            bg图.color = Color.white;
            bg图.type = Image.Type.Simple;
            var bg按钮 = bg.GetComponent<Button>();
            bg按钮.transition = Selectable.Transition.None;
            bg按钮.targetGraphic = bg图;
            if (提亮材质 != null && bg.GetComponent<UI提亮>() == null) bg.gameObject.AddComponent<UI提亮>().提亮材质 = 提亮材质;

            var content = (RectTransform)bg.transform.Find("content");
            铺满(content);

            // 图标 79×79 @(19,11)
            var 图标 = (RectTransform)content.Find("Image");
            图标.anchorMin = 图标.anchorMax = new Vector2(0f, 1f);
            图标.pivot = new Vector2(0.5f, 0.5f);
            图标.sizeDelta = new Vector2(79f * 缩放, 79f * 缩放);
            图标.anchoredPosition = new Vector2((19f + 39.5f) * 缩放, -(11f + 39.5f) * 缩放);
            图标.GetComponent<Image>().preserveAspect = true;

            // 名称底 106×39 @(71,201)（挂在 name 之前，保证画在文字下方）
            var 名称底 = 新建节点(content, "名称底");
            名称底.SetSiblingIndex(Mathf.Max(0, 索引(content, "name")));
            定位(名称底, 5f, 72f, 106f, 39f);
            贴图(名称底, "控件/方格名称底_106x39.png");

            // 名称 text 108×24 @(70,213)
            var 名称 = (RectTransform)content.Find("name");
            名称.anchorMin = 名称.anchorMax = new Vector2(0f, 1f);
            名称.pivot = new Vector2(0.5f, 0.5f);
            名称.sizeDelta = new Vector2(108f * 缩放, 24f * 缩放);
            名称.anchoredPosition = new Vector2((4f + 54f) * 缩放, -(84f + 12f) * 缩放);
            var 名称文字 = 名称.GetComponent<TextMeshProUGUI>();
            名称文字.font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(字体路径);
            名称文字.fontSize = 16.6667f * 缩放;
            名称文字.color = 名称色;
            名称文字.alignment = TextAlignmentOptions.Center;
            名称文字.enableWordWrapping = false;
            名称文字.overflowMode = TextOverflowModes.Overflow;

            // 数量 56×30 @(116,134)
            var 数量 = (RectTransform)content.Find("count");
            数量.anchorMin = 数量.anchorMax = new Vector2(0f, 1f);
            数量.pivot = new Vector2(0.5f, 0.5f);
            数量.sizeDelta = new Vector2(56f * 缩放, 30f * 缩放);
            数量.anchoredPosition = new Vector2((50f + 28f) * 缩放, -(5f + 15f) * 缩放);
            var 数量文字 = 数量.GetComponent<TextMeshProUGUI>();
            数量文字.font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(字体路径);
            数量文字.fontSize = 23f * 缩放;
            数量文字.color = 名称色;
            数量文字.alignment = TextAlignmentOptions.TopRight;
            数量文字.enableWordWrapping = false;
            数量文字.overflowMode = TextOverflowModes.Overflow;

            // 选中态：整格 方格选中
            var 选中 = (RectTransform)content.Find("gou");
            选中.anchorMin = 选中.anchorMax = new Vector2(0f, 1f);
            选中.pivot = new Vector2(0.5f, 0.5f);
            选中.sizeDelta = new Vector2(87f, 87f);
            选中.anchoredPosition = new Vector2(43.5f, -43.5f);
            var 选中图 = 选中.GetComponent<Image>();
            选中图.sprite = 取图("控件/方格选中.png");
            选中图.type = Image.Type.Simple;
            选中图.raycastTarget = false;
            选中.SetAsLastSibling();

            // 字段兜底（保持原引用即可，这里防丢）
            if (根脚本 != null)
            {
                根脚本.bg = bg按钮;
                根脚本.icon = 图标.GetComponent<Image>();
                根脚本.gou = 选中.gameObject;
                根脚本.name = 名称文字;
                根脚本.count = 数量文字;
            }

            PrefabUtility.SaveAsPrefabAsset(根, 丹药Item路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(根);
        }
    }

    // ---------------------------------------------------------------- 窗口

    static void 拼装窗口(Material 提亮材质)
    {
        var 根 = PrefabUtility.LoadPrefabContents(主窗口);
        try
        {
            var 脚本 = 根.GetComponentInChildren<丹药选择弹窗>(true);
            var canvas = (RectTransform)脚本.transform.Find("Canvas");
            if (canvas == null)
            {
                Debug.LogError("没找到 丹药选择弹窗/Canvas");
                return;
            }

            for (int i = canvas.childCount - 1; i >= 0; i--)
            {
                Object.DestroyImmediate(canvas.GetChild(i).gameObject);
            }

            // 全屏遮罩（点击关闭，保持透明）
            var mask = 新建节点(canvas, "mask");
            铺满(mask);
            var mask图 = mask.gameObject.AddComponent<Image>();
            mask图.color = new Color(0f, 0f, 0f, 0f);
            var mask按钮 = mask.gameObject.AddComponent<Button>();
            mask按钮.transition = Selectable.Transition.None;
            mask按钮.targetGraphic = mask图;

            // 窗口 1008×658 → 756×493.5 居中（比美术原稿高，为了放 3 行格子，绢底/边框纵向九宫格拉伸）
            var 窗 = 新建节点(canvas, "弹窗");
            窗.anchorMin = 窗.anchorMax = new Vector2(0.5f, 0.5f);
            窗.pivot = new Vector2(0.5f, 0.5f);
            窗.sizeDelta = new Vector2(1008f * 缩放, 658f * 缩放);
            窗.anchoredPosition = Vector2.zero;

            var 窗底 = 新建节点(窗, "窗底");
            定位(窗底, 0f, 0f, 1008f, 658f);
            九宫图(窗底, "窗口/绢底_选择丹药.png");

            var 云纹 = 新建节点(窗, "题头云纹");
            定位(云纹, 0f, 0f, 1008f, 132f);
            贴图(云纹, "窗口/云纹_选择丹药.png");

            var 题字 = 文字(窗, "选择丹药", "选择丹药", 70f * 缩放, 题字色);
            定位((RectTransform)题字.transform, 378f, 20f, 252f, 70f);

            var 侧饰 = 新建节点(窗, "题头侧饰");
            定位(侧饰, 171f, 49f, 666f, 12f);
            贴图(侧饰, "控件/题头侧饰_3.png");

            // 关闭
            var 关闭 = 按钮(窗, "关闭按钮", 900f, 25f, 60f, 60f, 提亮材质);
            var 关闭底 = 新建节点((RectTransform)关闭.transform, "关闭底");
            定位(关闭底, 3f, 3f, 54f, 54f);
            贴图(关闭底, "控件/关闭底_常态.png");
            var 关闭叉 = 新建节点((RectTransform)关闭.transform, "关闭叉号");
            定位(关闭叉, 16f, 16f, 28f, 28f);
            贴图(关闭叉, "控件/关闭叉号.png");

            // 详情底 918×412 @(45,111)：罩住 3 行格子，纵向九宫格拉伸
            var 详情底 = 新建节点(窗, "详情底");
            定位(详情底, 45f, 111f, 918f, 412f);
            九宫图(详情底, "控件/详情底_918x152.png");

            // 丹药列表：7 列 × 3 行，格 116、间距 14，纵向滚动
            var 列表 = 新建节点(窗, "丹药列表");
            定位(列表, 66f, 129f, 896f, 376f);
            var 滚动 = 列表.gameObject.AddComponent<ScrollRect>();
            滚动.horizontal = false;
            滚动.vertical = true;
            滚动.movementType = ScrollRect.MovementType.Clamped;
            滚动.inertia = true;
            滚动.scrollSensitivity = 25f;

            var 视口 = 新建节点(列表, "Viewport");
            铺满(视口);
            视口.gameObject.AddComponent<RectMask2D>();

            var content = 新建节点(视口, "Content");
            content.anchorMin = new Vector2(0f, 1f);
            content.anchorMax = new Vector2(1f, 1f);
            content.pivot = new Vector2(0.5f, 1f);
            content.sizeDelta = new Vector2(0f, 0f);
            content.anchoredPosition = Vector2.zero;
            var 栅格 = content.gameObject.AddComponent<GridLayoutGroup>();
            栅格.cellSize = new Vector2(116f * 缩放, 116f * 缩放);
            栅格.spacing = new Vector2(14f * 缩放, 14f * 缩放);
            栅格.padding = new RectOffset(0, 0, 0, 0);
            栅格.startCorner = GridLayoutGroup.Corner.UpperLeft;
            栅格.startAxis = GridLayoutGroup.Axis.Horizontal;
            栅格.childAlignment = TextAnchor.UpperLeft;
            栅格.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            栅格.constraintCount = 7;
            var 适配 = content.gameObject.AddComponent<ContentSizeFitter>();
            适配.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            适配.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            滚动.viewport = 视口;
            滚动.content = content;

            // 分隔金线 + 金菱
            var 长线左 = 新建节点(窗, "题头长线_左");
            定位(长线左, 49f, 538f, 444f, 8f);
            贴图(长线左, "控件/题头长线_444x8.png");

            var 长线右 = 新建节点(窗, "题头长线_右");
            定位(长线右, 515f, 538f, 444f, 8f);
            贴图(长线右, "控件/题头长线_444x8.png");
            长线右.pivot = new Vector2(1f, 1f);
            长线右.anchoredPosition = new Vector2(515f * 缩放, -538f * 缩放);
            长线右.localScale = new Vector3(-1f, 1f, 1f);

            var 金菱 = 新建节点(窗, "金菱");
            定位(金菱, 496f, 534f, 16f, 16f);
            贴图(金菱, "控件/金菱.png");

            // 确认按钮 242×62 @(383,559)
            var 确认 = 按钮(窗, "确认按钮", 383f, 559f, 242f, 62f, 提亮材质);
            var 确认底 = 新建节点((RectTransform)确认.transform, "确认底");
            定位(确认底, 0f, 0f, 242f, 62f);
            贴图(确认底, "控件/主按钮_242x62.png");
            var 确认字 = 文字((RectTransform)确认.transform, "确认字", "确认", 42f * 缩放, 题字色);
            定位((RectTransform)确认字.transform, 81f, 10f, 81f, 42f);

            var 边框 = 新建节点(窗, "金边与角花");
            定位(边框, 0f, 0f, 1008f, 658f);
            九宫图(边框, "窗口/边框_选择丹药.png");

            // 逻辑字段重新挂接（不改逻辑，只换节点）
            脚本.content = content.gameObject;
            脚本.确认Button = 确认;
            脚本.exitButton = 关闭;
            脚本.maskButton = mask按钮;

            PrefabUtility.SaveAsPrefabAsset(根, 主窗口);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(根);
        }
    }

    // ---------------------------------------------------------------- 工具

    static RectTransform 新建节点(Transform 父, string 名)
    {
        var go = new GameObject(名, typeof(RectTransform));
        var rt = (RectTransform)go.transform;
        rt.SetParent(父, false);
        rt.localScale = Vector3.one;
        return rt;
    }

    static void 铺满(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    /// <summary>左上锚点 + 左上枢轴，参数是美术稿坐标（1008 宽窗口体系），内部乘 0.75。</summary>
    static void 定位(RectTransform rt, float x, float y, float 宽, float 高)
    {
        rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0f, 1f);
        rt.sizeDelta = new Vector2(宽 * 缩放, 高 * 缩放);
        rt.anchoredPosition = new Vector2(x * 缩放, -y * 缩放);
    }

    static Image 贴图(RectTransform rt, string 相对)
    {
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = 取图(相对);
        img.type = Image.Type.Simple;
        img.raycastTarget = false;
        return img;
    }

    static Image 九宫图(RectTransform rt, string 相对)
    {
        var img = 贴图(rt, 相对);
        img.type = Image.Type.Sliced;
        return img;
    }

    static TextMeshProUGUI 文字(Transform 父, string 名, string 文本, float 字号, Color 颜色)
    {
        var rt = 新建节点(父, 名);
        var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        t.font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(字体路径);
        t.text = 文本;
        t.fontSize = 字号;
        t.color = 颜色;
        t.alignment = TextAlignmentOptions.Center;
        t.enableWordWrapping = false;
        t.overflowMode = TextOverflowModes.Overflow;
        t.raycastTarget = false;
        return t;
    }

    static Button 按钮(Transform 父, string 名, float x, float y, float 宽, float 高, Material 提亮材质)
    {
        var rt = 新建节点(父, 名);
        定位(rt, x, y, 宽, 高);
        var 热区 = rt.gameObject.AddComponent<Image>();
        热区.color = new Color(1f, 1f, 1f, 0f);
        var btn = rt.gameObject.AddComponent<Button>();
        btn.transition = Selectable.Transition.None;
        btn.targetGraphic = 热区;
        if (提亮材质 != null) rt.gameObject.AddComponent<UI提亮>().提亮材质 = 提亮材质;
        return btn;
    }

    static int 索引(Transform 父, string 名)
    {
        for (int i = 0; i < 父.childCount; i++)
        {
            if (父.GetChild(i).name == 名) return i;
        }
        return -1;
    }
}

