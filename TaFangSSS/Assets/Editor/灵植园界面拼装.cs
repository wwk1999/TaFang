using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 按美术终版「灵植园_水墨全套拆分_去仙鹤_V25」的 02_布局与交互/00_园景.json 坐标（1920×1080）
/// 1:1 重拼灵植园主界面外壳，并把 土地item 的地块换成新版 280×140 水墨地块。
/// 植株、生长条、种子/作物/肥料/收获物 icon 保持旧版不动。
/// 菜单：工具 / 拼装灵植园界面
/// </summary>
public static class 灵植园界面拼装
{
    const string 美术根 = "Assets/Art/美术终版/灵植园_水墨全套拆分V25/灵植园_水墨全套拆分_去仙鹤_V25/01_程序用图/";
    const string 贴图目录 = "Assets/Resources/Sprite/灵植园新/";
    const string 字体路径 = "Assets/Art/Font/ttf/演示魁本楷书 SDF.asset";
    const string 提亮材质路径 = "Assets/Shaders/UIBrightness.mat";
    const string 界面路径 = "Assets/Resources/Prefabs/Window/灵植园/灵植园界面.prefab";
    const string 土地item路径 = "Assets/Resources/Prefabs/Window/灵植园/土地item.prefab";

    static readonly Color32 标题金 = new Color32(252, 224, 163, 255);
    static readonly Color32 等级金 = new Color32(245, 213, 151, 255);
    static readonly Color32 数字金 = new Color32(255, 237, 198, 255);
    static readonly Color32 按钮字 = new Color32(255, 242, 208, 255);

    internal static TMP_FontAsset 字体;
    internal static Material 提亮材质;

    /// <summary>新切图清单：源文件 → 目标子目录 / 目标名。</summary>
    static readonly (string 源, string 目录, string 名)[] 切图清单 =
    {
        ("01_园景/03_青苔底图_场景对位.png", "园景", "园景底图"),
        ("01_园景/02_共用田畔草石.png", "园景", "田畔草石"),

        ("04_园景控件/主界面框线与角饰.png", "控件", "主界面框线与角饰"),
        ("04_园景控件/顶栏底图.png", "控件", "顶栏底图"),
        ("04_园景控件/底栏渐隐.png", "控件", "底栏渐隐"),
        ("04_园景控件/标题菱形.png", "控件", "标题菱形"),
        ("04_园景控件/等级分隔.png", "控件", "等级分隔"),
        ("04_园景控件/等级条底.png", "控件", "等级条底"),
        ("04_园景控件/等级条进度.png", "控件", "等级条进度"),
        ("04_园景控件/等级游标.png", "控件", "等级游标"),
        ("04_园景控件/青石.png", "控件", "青石"),
        ("04_园景控件/说明.png", "控件", "说明"),
        ("04_园景控件/关闭.png", "控件", "关闭"),
        ("04_园景控件/返回图标.png", "控件", "返回图标"),
        ("04_园景控件/种植.png", "控件", "工具种植"),
        ("04_园景控件/铲除.png", "控件", "工具铲除"),
        ("04_园景控件/施肥.png", "控件", "工具施肥"),
        ("04_园景控件/背包.png", "控件", "工具背包"),
        ("04_园景控件/商店.png", "控件", "工具商店"),
        ("04_园景控件/工具分隔.png", "控件", "工具分隔"),
        ("04_园景控件/自动种植底.png", "控件", "自动种植底"),
        ("04_园景控件/一键收获底.png", "控件", "一键收获底"),
        ("04_园景控件/收获花饰.png", "控件", "收获花饰"),
        ("04_园景控件/锁.png", "控件", "锁"),
        ("04_园景控件/生长条底.png", "控件", "生长条底"),
        ("04_园景控件/生长进度.png", "控件", "生长进度"),
        ("04_园景控件/成熟进度.png", "控件", "成熟进度"),
        ("04_园景控件/成熟花标.png", "控件", "成熟花标"),

        ("02_土地/02_界面280x140/01_普通土地.png", "土地", "01_普通土地"),
        ("02_土地/02_界面280x140/02_黑土地.png", "土地", "02_黑土地"),
        ("02_土地/02_界面280x140/03_紫土地.png", "土地", "03_紫土地"),
        ("02_土地/02_界面280x140/04_金土地.png", "土地", "04_金土地"),
        ("02_土地/02_界面280x140/05_红土地.png", "土地", "05_红土地"),
        ("02_土地/02_界面280x140/09_未解锁.png", "土地", "09_未解锁"),
        ("02_土地/02_界面280x140/10_锁定底色.png", "土地", "10_锁定底色"),
        ("02_土地/02_界面280x140/07_悬停.png", "土地", "07_悬停"),
        ("02_土地/02_界面280x140/11_预选.png", "土地", "11_预选"),
        ("02_土地/02_界面280x140/12_按下.png", "土地", "12_按下"),
        ("02_土地/02_界面280x140/08_选中.png", "土地", "08_选中"),
        ("02_土地/02_界面280x140/13_禁用.png", "土地", "13_禁用"),
        ("02_土地/02_界面280x140/14_不可操作.png", "土地", "14_不可操作"),

        // 弹窗窗底
        ("05_窗底/01_自动种植.png", "窗底", "自动种植"),
        ("05_窗底/02_种植.png", "窗底", "种植"),
        ("05_窗底/03_施肥.png", "窗底", "施肥"),
        ("05_窗底/04_背包.png", "窗底", "背包"),
        ("05_窗底/05_商店.png", "窗底", "商店"),
        ("05_窗底/06_土地升级.png", "窗底", "土地升级"),
        ("05_窗底/08_背包_肥料.png", "窗底", "背包_肥料"),
        ("05_窗底/09_商店_肥料.png", "窗底", "商店_肥料"),
        ("05_窗底/11_说明底.png", "窗底", "说明底"),
        ("05_窗底/属性行底A.png", "窗底", "属性行底A"),
        ("05_窗底/属性行底B.png", "窗底", "属性行底B"),
        ("05_窗底/肥料行底A.png", "窗底", "肥料行底A"),
        ("05_窗底/肥料行底B.png", "窗底", "肥料行底B"),

        // 花饰与分隔
        ("06_花饰与分隔/左下角花.png", "花饰", "左下角花"),
        ("06_花饰与分隔/右下角花.png", "花饰", "右下角花"),
        ("06_花饰与分隔/升级前名饰.png", "花饰", "升级前名饰"),
        ("06_花饰与分隔/升级后名饰.png", "花饰", "升级后名饰"),
        ("06_花饰与分隔/升级箭头.png", "花饰", "升级箭头"),
        ("06_花饰与分隔/右键操作.png", "花饰", "右键操作"),
        ("06_花饰与分隔/小标题分隔.png", "花饰", "小标题分隔"),
        ("06_花饰与分隔/小标题菱形.png", "花饰", "小标题菱形"),
        ("06_花饰与分隔/标题幼苗.png", "花饰", "标题幼苗"),
        ("06_花饰与分隔/标题背包.png", "花饰", "标题背包"),
        ("06_花饰与分隔/标题金菱.png", "花饰", "标题金菱"),
        ("06_花饰与分隔/横向分隔.png", "花饰", "横向分隔"),
        ("06_花饰与分隔/竖线.png", "花饰", "竖线"),
        ("06_花饰与分隔/等级满足.png", "花饰", "等级满足"),
        ("06_花饰与分隔/表格边线.png", "花饰", "表格边线"),

        // 按钮与控件
        ("07_按钮与控件/上一页.png", "按钮", "上一页"),
        ("07_按钮与控件/下一页.png", "按钮", "下一页"),
        ("07_按钮与控件/减少.png", "按钮", "减少"),
        ("07_按钮与控件/增加.png", "按钮", "增加"),
        ("07_按钮与控件/品级高亮.png", "按钮", "品级高亮"),
        ("07_按钮与控件/已选方框.png", "按钮", "已选方框"),
        ("07_按钮与控件/常规_金底.png", "按钮", "常规_金底"),
        ("07_按钮与控件/数量条底.png", "按钮", "数量条底"),
        ("07_按钮与控件/未选方框.png", "按钮", "未选方框"),
        ("07_按钮与控件/激活页签.png", "按钮", "激活页签"),
        ("07_按钮与控件/补种入口.png", "按钮", "补种入口"),
        ("07_按钮与控件/选中灵植选项.png", "按钮", "选中灵植选项"),
        ("07_按钮与控件/默认灵植选项.png", "按钮", "默认灵植选项"),

        // 物品格
        ("08_物品格/价格底.png", "物品格", "价格底"),
        ("08_物品格/变异签.png", "物品格", "变异签"),
        ("08_物品格/物品悬停框.png", "物品格", "物品悬停框"),
        ("08_物品格/物品选中框.png", "物品格", "物品选中框"),
        ("08_物品格/选中角标.png", "物品格", "选中角标"),
        ("08_物品格/黄品_品级签.png", "物品格", "黄品_品级签"),
        ("08_物品格/黄品_品质底格.png", "物品格", "黄品_品质底格"),
        ("08_物品格/玄品_品级签.png", "物品格", "玄品_品级签"),
        ("08_物品格/玄品_品质底格.png", "物品格", "玄品_品质底格"),
        ("08_物品格/地品_品级签.png", "物品格", "地品_品级签"),
        ("08_物品格/地品_品质底格.png", "物品格", "地品_品质底格"),
        ("08_物品格/天品_品级签.png", "物品格", "天品_品级签"),
        ("08_物品格/天品_品质底格.png", "物品格", "天品_品质底格"),
        ("08_物品格/宇品_品级签.png", "物品格", "宇品_品级签"),
        ("08_物品格/宇品_品质底格.png", "物品格", "宇品_品质底格"),
        ("08_物品格/宙品_品级签.png", "物品格", "宙品_品级签"),
        ("08_物品格/宙品_品质底格.png", "物品格", "宙品_品质底格"),
    };

    /// <summary>拼装弹窗脚本也走这里，保证切图、字体、提亮材质都就绪。</summary>
    internal static void 初始化素材()
    {
        AssetDatabase.Refresh();
        导入切图();

        字体 = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(字体路径);
        if (字体 == null) Debug.LogError("找不到 TMP 字体：" + 字体路径);
        提亮材质 = AssetDatabase.LoadAssetAtPath<Material>(提亮材质路径);
        if (提亮材质 == null) Debug.LogError("找不到提亮材质：" + 提亮材质路径);
    }

    [MenuItem("工具/拼装灵植园界面")]
    public static void 生成()
    {
        初始化素材();

        重做土地item();
        重做界面();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("灵植园界面拼装完成");
    }

    #region 切图

    static void 导入切图()
    {
        foreach (var 项 in 切图清单)
        {
            string 目录 = 贴图目录 + 项.目录;
            if (!AssetDatabase.IsValidFolder(目录))
            {
                if (!AssetDatabase.IsValidFolder(贴图目录))
                    AssetDatabase.CreateFolder("Assets/Resources/Sprite", "灵植园新");
                AssetDatabase.CreateFolder(贴图目录.TrimEnd('/'), 项.目录);
            }

            string 目标 = 目录 + "/" + 项.名 + ".png";
            if (AssetDatabase.LoadAssetAtPath<Texture2D>(目标) == null)
                AssetDatabase.CopyAsset(美术根 + 项.源, 目标);
        }
        AssetDatabase.Refresh();

        foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { 贴图目录.TrimEnd('/') }))
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            if (!(AssetImporter.GetAtPath(path) is TextureImporter ti)) continue;
            bool 可读 = path.Contains("/土地/");
            bool 脏 = false;
            if (ti.textureType != TextureImporterType.Sprite) { ti.textureType = TextureImporterType.Sprite; 脏 = true; }
            if (ti.spriteImportMode != SpriteImportMode.Single) { ti.spriteImportMode = SpriteImportMode.Single; 脏 = true; }
            if (!ti.alphaIsTransparency) { ti.alphaIsTransparency = true; 脏 = true; }
            if (ti.mipmapEnabled) { ti.mipmapEnabled = false; 脏 = true; }
            if (ti.maxTextureSize < 2048) { ti.maxTextureSize = 2048; 脏 = true; }
            if (ti.textureCompression != TextureImporterCompression.Uncompressed) { ti.textureCompression = TextureImporterCompression.Uncompressed; 脏 = true; }
            // 地块要靠 alphaHitTest 精确点击，必须可读
            if (ti.isReadable != 可读) { ti.isReadable = 可读; 脏 = true; }
            if (脏) ti.SaveAndReimport();
        }
        AssetDatabase.Refresh();
    }

    internal static Sprite 取图(string 目录, string 名)
    {
        var s = AssetDatabase.LoadAssetAtPath<Sprite>(贴图目录 + 目录 + "/" + 名 + ".png");
        if (s == null) Debug.LogError("缺少切图：" + 目录 + "/" + 名);
        return s;
    }

    #endregion

    #region 基础节点

    internal static RectTransform 节点(string 名, Transform 父, float x, float y, float w, float h)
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

    internal static RectTransform 铺满(string 名, Transform 父)
    {
        var go = new GameObject(名, typeof(RectTransform));
        var rt = (RectTransform)go.transform;
        rt.SetParent(父, false);
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        return rt;
    }

    internal static Image 贴图(string 名, Transform 父, Sprite sprite, float x, float y, float w, float h)
    {
        var rt = 节点(名, 父, x, y, w, h);
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.raycastTarget = false;
        return img;
    }

    internal static Image 图(string 名, Transform 父, string 贴图名, float x, float y, float w, float h)
    {
        return 贴图(名, 父, 取图("控件", 贴图名), x, y, w, h);
    }

    internal static TextMeshProUGUI 文字(string 名, Transform 父, float x, float y, float w, float h, float 字号, Color 色,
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

    /// <summary>可点区域：带 Button + UI提亮，底图可以是透明占位。</summary>
    internal static Button 按钮(string 名, Transform 父, float x, float y, float w, float h)
    {
        var rt = 节点(名, 父, x, y, w, h);
        var img = rt.gameObject.AddComponent<Image>();
        img.color = new Color(0, 0, 0, 0);
        img.raycastTarget = true;

        var btn = rt.gameObject.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.transition = Selectable.Transition.None;

        var 提亮 = rt.gameObject.AddComponent<UI提亮>();
        提亮.提亮材质 = 提亮材质;
        return btn;
    }

    internal static Transform 子(Transform 父, string 名)
    {
        var t = 父.Find(名);
        if (t == null) Debug.LogError("找不到节点：" + 父.name + "/" + 名);
        return t;
    }

    #endregion

    #region 土地item

    static void 重做土地item()
    {
        var root = PrefabUtility.LoadPrefabContents(土地item路径);
        try
        {
            var 根 = root.GetComponent<RectTransform>();
            根.sizeDelta = new Vector2(280, 140);

            var 内容 = 子(root.transform, "Canvas");

            // 地块底图：新美术 280×140，一格里只放一张底图
            var 地块 = 子(内容, "Image (1)");
            var 地块rt = 地块.GetComponent<RectTransform>();
            地块rt.anchoredPosition = Vector2.zero;
            地块rt.sizeDelta = new Vector2(280, 140);
            地块rt.localScale = Vector3.one;
            var 地块图 = 地块.GetComponent<Image>();
            地块图.sprite = 取图("土地", "01_普通土地");

            // 状态叠层：悬停/预选/按下/选中/禁用/不可操作，同尺寸铺在地块上、植株之下
            var 状态框 = 内容.Find("状态框") as RectTransform;
            if (状态框 == null) 状态框 = 节点("状态框", 内容, 0, 0, 280, 140);
            状态框.SetSiblingIndex(1);
            var 状态图 = 状态框.GetComponent<Image>();
            if (状态图 == null) 状态图 = 状态框.gameObject.AddComponent<Image>();
            状态图.sprite = 取图("土地", "07_悬停");
            状态图.raycastTarget = false;
            状态框.gameObject.SetActive(false);

            // 植株与生长条沿用旧素材，按地块缩小比例（280/345.6≈0.81）等比缩，保持与地块的相对比例
            var 植物 = 内容.Find("植物");
            if (植物 != null) 植物.localScale = new Vector3(0.49f, 0.49f, 0.49f);

            var 收获 = 内容.Find("收获");
            if (收获 != null) 收获.localScale = new Vector3(0.81f, 0.81f, 0.81f);

            // 生长条按 复用与交互.json / growth 的坐标重排：以地块中心为原点，y 向下
            var 生长条 = 内容.Find("Canvas");
            if (生长条 != null)
            {
                var 生长条rt = (RectTransform)生长条;
                生长条rt.anchoredPosition = Vector2.zero;
                生长条rt.sizeDelta = new Vector2(280, 140);
                生长条rt.localScale = Vector3.one;
                var 条缩放 = 生长条.GetComponent<CanvasScaler>();
                if (条缩放 != null) 条缩放.enabled = false;

                var 条组 = (RectTransform)生长条.Find("进度条");
                条组.anchoredPosition = Vector2.zero;
                条组.sizeDelta = new Vector2(280, 140);
                条组.localScale = Vector3.one;

                // 品质：只用独立文字，旧紫框透明化（脚本仍会写 sprite）
                var 品质 = (RectTransform)条组.Find("品质");
                品质.anchorMin = new Vector2(0.5f, 0.5f);
                品质.anchorMax = new Vector2(0.5f, 0.5f);
                品质.pivot = new Vector2(0.5f, 0.5f);
                品质.anchoredPosition = new Vector2(-59, -29);
                品质.sizeDelta = new Vector2(28, 28);
                var 品质字 = 品质.GetComponentInChildren<TextMeshProUGUI>(true);
                品质字.alignment = TextAlignmentOptions.Center;
                品质字.fontSize = 22;
                var 品质底 = 品质.Find("bg");
                if (品质底 != null) 品质底.GetComponent<Image>().color = new Color(1, 1, 1, 0);

                // 生长条底
                var 条底 = (RectTransform)条组.Find("bg");
                条底.anchoredPosition = new Vector2(-11, -31);
                条底.sizeDelta = new Vector2(124, 28);
                条底.GetComponent<Image>().sprite = 取图("控件", "生长条底");

                // 进度填充：默认生长进度，成熟时脚本换成成熟进度
                var 填充 = (RectTransform)条底.Find("image");
                填充.anchoredPosition = new Vector2(1, -29.5f);
                填充.sizeDelta = new Vector2(94, 5);
                var 填充图 = 填充.GetComponent<Image>();
                填充图.sprite = 取图("控件", "生长进度");
                填充图.type = Image.Type.Filled;
                填充图.fillMethod = Image.FillMethod.Horizontal;
                填充图.fillOrigin = 0;
                填充图.fillAmount = 1;

                var 百分比 = 填充.Find("count");
                if (百分比 != null) 百分比.gameObject.SetActive(false);

                // 成熟花标
                var 成熟花 = (RectTransform)条组.Find("成熟icon");
                成熟花.anchoredPosition = new Vector2(60, -29);
                成熟花.sizeDelta = new Vector2(26, 26);
                成熟花.GetComponent<Image>().sprite = 取图("控件", "成熟花标");

                // 植株名设计稿里不显示，字段保留但隐藏
                var 名称 = 条组.Find("name");
                if (名称 != null) 名称.gameObject.SetActive(false);

                // 施肥图标缩到 20×20，贴在地块左下
                var 肥料 = (RectTransform)生长条.Find("施肥icon队列");
                肥料.anchoredPosition = new Vector2(-46, -47);
                foreach (Transform 图标 in 肥料) ((RectTransform)图标).sizeDelta = new Vector2(20, 20);
            }

            // 锁标：未解锁时显示（新版地块不再自带锁）
            var 锁 = 内容.Find("锁");
            if (锁 == null)
            {
                var 锁图 = 贴图("锁", 内容, 取图("控件", "锁"), 120, 48, 40, 44);
                锁 = 锁图.transform;
                锁图.preserveAspect = true;
            }

            var comp = root.GetComponent<土地item>();
            if (comp != null)
            {
                comp.锁 = 锁.gameObject;
                锁.gameObject.SetActive(false);

                var 交互组件 = 地块.gameObject.GetComponent<土地item交互>();
                if (交互组件 == null) 交互组件 = 地块.gameObject.AddComponent<土地item交互>();
                交互组件.土地 = comp;
                交互组件.状态框 = 状态图;
                comp.交互 = 交互组件;
            }

            PrefabUtility.SaveAsPrefabAsset(root, 土地item路径);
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
        var root = PrefabUtility.LoadPrefabContents(界面路径);
        try
        {
            var 脚本 = root.GetComponentInChildren<灵植园界面>(true);
            if (脚本 == null) { Debug.LogError("灵植园界面里找不到 灵植园界面 组件"); return; }

            var bg = root.transform.Find("Canvas/bg");
            if (bg == null) { Debug.LogError("找不到 Canvas/bg"); return; }

            // 1) 旧主界面收进「旧界面」组隐藏（土地除外）
            var 旧组 = bg.Find("旧界面");
            if (旧组 == null)
            {
                旧组 = 铺满("旧界面", bg).transform;
                var 旧节点 = new[] { "背景", "标题", "退出按钮", "返回领地按钮", "一键收获", "按钮区域", "资源栏", "等级" };
                foreach (var 名 in 旧节点)
                {
                    var t = bg.Find(名);
                    if (t != null) t.SetParent(旧组, false);
                }
            }
            旧组.gameObject.SetActive(false);

            // 旧版留在 Canvas 下的两个按钮一并隐藏
            var 旧详情 = root.transform.Find("Canvas/详情按钮");
            if (旧详情 != null) 旧详情.gameObject.SetActive(false);
            var 旧自动种植 = root.transform.Find("Canvas/自动种植按钮");
            if (旧自动种植 != null) 旧自动种植.gameObject.SetActive(false);

            // 2) 删掉上次生成的新界面，重建
            var 旧新界面 = bg.Find("新版界面");
            if (旧新界面 != null) Object.DestroyImmediate(旧新界面.gameObject);
            var 画布 = 铺满("新版界面", bg).transform;

            // 3) 园景层
            贴图("园景底图", 画布, 取图("园景", "园景底图"), 0, 0, 1920, 1080);

            // 4) 土地容器（运行时由 土地item 实例化填充，坐标见 灵植园Config.植物位置Dic）
            var 土地 = bg.Find("土地") ?? 旧组.Find("土地");
            if (土地 == null) { Debug.LogError("找不到 土地 容器"); return; }
            土地.SetParent(画布, false);
            土地.SetSiblingIndex(1);
            var 土地rt = (RectTransform)土地;
            土地rt.anchorMin = new Vector2(0.5f, 0.5f);
            土地rt.anchorMax = new Vector2(0.5f, 0.5f);
            土地rt.pivot = new Vector2(0.5f, 0.5f);
            土地rt.anchoredPosition = Vector2.zero;
            土地rt.sizeDelta = new Vector2(1920, 1080);
            for (int i = 土地.childCount - 1; i >= 0; i--)
                Object.DestroyImmediate(土地.GetChild(i).gameObject);

            // 5) 覆盖层：田畔草石在田块之上，框线/顶栏/底栏再往上
            贴图("田畔草石", 画布, 取图("园景", "田畔草石"), 0, 0, 1920, 1080);
            贴图("主界面框线与角饰", 画布, 取图("控件", "主界面框线与角饰"), 0, 0, 1920, 1080);
            贴图("顶栏底图", 画布, 取图("控件", "顶栏底图"), 0, 0, 1920, 82);
            贴图("底栏渐隐", 画布, 取图("控件", "底栏渐隐"), 15, 912, 1890, 153);

            // 6) 页眉
            图("标题菱形", 画布, "标题菱形", 43, 27, 34, 34);
            var 标题 = 文字("灵植园", 画布, 90, 21, 140, 46, 40, 标题金);
            标题.text = "灵植园";

            图("等级分隔", 画布, "等级分隔", 258, 24, 1, 40);
            var 等级 = 文字("等级", 画布, 288, 27, 78, 33, 24, 等级金);
            等级.text = "LV.1";

            图("等级条底", 画布, "等级条底", 366, 36, 338, 15);
            var 进度图 = 图("等级条进度", 画布, "等级条进度", 369, 39, 321, 9);
            进度图.type = Image.Type.Filled;
            进度图.fillMethod = Image.FillMethod.Horizontal;
            进度图.fillOrigin = (int)Image.OriginHorizontal.Left;
            进度图.fillAmount = 1f;
            图("等级游标", 画布, "等级游标", 674, 28, 31, 31);

            图("青石icon", 画布, "青石", 1596, 28, 25, 29);
            var 青石 = 文字("青石数量", 画布, 1636, 26, 124, 33, 24, 数字金);
            青石.text = "0";

            // 说明 / 关闭：美术图小，热区放大
            var 说明按钮 = 按钮("说明按钮", 画布, 1755, 20, 61, 47);
            图("说明icon", 说明按钮.transform, "说明", 7, 7, 47, 33);
            // 美术的「i」是独立文字层，叠在菱形框里
            var 说明字 = 文字("字_i", 说明按钮.transform, 18, 7, 30, 33, 25, 标题金, TextAlignmentOptions.Center);
            说明字.text = "i";
            var 关闭按钮 = 按钮("关闭按钮", 画布, 1818, 24, 44, 44);
            图("关闭icon", 关闭按钮.transform, "关闭", 12, 10, 20, 20);

            // 7) 工具栏
            var 分隔x = new[] { 629f, 792f, 955f, 1118f };
            foreach (var x in 分隔x) 图("工具分隔", 画布, "工具分隔", x, 994, 1, 36);

            var 种植Button = 工具按钮(画布, "种植按钮", "工具种植", 489, 988, 119, 52, 8, 8, 35, 31, 56, 9, "种植");
            var 铲除Button = 工具按钮(画布, "铲除按钮", "工具铲除", 652, 988, 119, 52, 8, 5, 36, 36, 56, 9, "铲除");
            var 施肥Button = 工具按钮(画布, "施肥按钮", "工具施肥", 816, 988, 119, 52, 8, 5, 32, 36, 55, 9, "施肥");
            var 背包Button = 工具按钮(画布, "背包按钮", "工具背包", 979, 988, 119, 52, 8, 5, 34, 36, 55, 9, "背包");
            var 商店Button = 工具按钮(画布, "商店按钮", "工具商店", 1140, 988, 121, 52, 8, 4, 37, 37, 57, 9, "商店");

            // 8) 底部操作
            var 返回领地按钮 = 按钮("返回领地按钮", 画布, 55, 990, 163, 50);
            图("返回图标", 返回领地按钮.transform, "返回图标", 8, 11, 25, 21);
            var 返回字 = 文字("字_返回领地", 返回领地按钮.transform, 46, 8, 109, 28, 26, 按钮字);
            返回字.text = "返回领地";

            var 自动种植Button = 按钮("自动种植按钮", 画布, 1438, 977, 201, 72);
            贴图("底", 自动种植Button.transform, 取图("控件", "自动种植底"), 0, 0, 201, 72);
            var 自动种植字 = 文字("字_自动种植", 自动种植Button.transform, 46, 21, 109, 28, 26, 数字金);
            自动种植字.text = "自动种植";

            var 一键收获Button = 按钮("一键收获按钮", 画布, 1643, 975, 223, 74);
            贴图("底", 一键收获Button.transform, 取图("控件", "一键收获底"), 0, 0, 223, 74);
            图("收获花饰", 一键收获Button.transform, "收获花饰", 37, 25, 28, 26);
            var 一键收获字 = 文字("字_一键收获", 一键收获Button.transform, 75, 22, 113, 29, 27, 数字金);
            一键收获字.text = "一键收获";

            // 9) 重绑字段
            脚本.退出按钮 = 关闭按钮;
            脚本.返回领地按钮 = 返回领地按钮;
            脚本.一键收获Button = 一键收获Button;
            脚本.自动种植Button = 自动种植Button;
            脚本.详情Button = 说明按钮;
            脚本.种植Button = 种植Button;
            脚本.施肥Button = 施肥Button;
            脚本.背包Button = 背包Button;
            脚本.铲除Button = 铲除Button;
            脚本.商店Button = 商店Button;
            脚本.等级 = 等级;
            脚本.等级进度条 = 进度图;
            脚本.青石 = 青石;
            脚本.土地 = 土地.gameObject;

            PrefabUtility.SaveAsPrefabAsset(root, 界面路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    static Button 工具按钮(Transform 父, string 名, string 图标, float x, float y, float w, float h,
        float 图x, float 图y, float 图宽, float 图高, float 字x, float 字y, string 文案)
    {
        var btn = 按钮(名, 父, x, y, w, h);
        图("icon", btn.transform, 图标, 图x, 图y, 图宽, 图高);
        var t = 文字("字_" + 文案, btn.transform, 字x, 字y, 57, 29, 27, 按钮字);
        t.text = 文案;
        return btn;
    }

    #endregion
}
