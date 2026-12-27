using System.IO;
using Config;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>按美术终版窗口 6 / 14 / 15 拼装英雄编队、阵位和英雄卡片。</summary>
public static class 英雄编队界面拼装
{
    const string 美术根 = "Assets/Art/美术终版/炼丹_仙女殿_灵兽坊_英雄_V03_UI精简拆分/程序交接/";
    const string 贴图目录 = "Assets/Resources/Sprite/英雄编队新/";
    const string 字体路径 = "Assets/Art/Font/ttf/演示魁本楷书 SDF.asset";
    const string 提亮材质路径 = "Assets/Shaders/UIBrightness.mat";
    const string 预制体目录 = "Assets/Resources/Prefabs/Window/";
    const string 界面路径 = 预制体目录 + "HeroWindow.prefab";

    static TMP_FontAsset 字体;
    static Material 提亮;

    [MenuItem("工具/拼装英雄编队界面")]
    public static void 生成()
    {
        复制切图();
        AssetDatabase.Refresh();
        设置贴图导入();
        字体 = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(字体路径);
        提亮 = AssetDatabase.LoadAssetAtPath<Material>(提亮材质路径);
        if (字体 == null || 提亮 == null)
        {
            Debug.LogError("英雄编队拼装缺少字体或 UI 提亮材质");
            return;
        }

        生成阵位();
        生成卡片();
        生成界面();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("英雄编队界面拼装完成");
    }

    static void 复制切图()
    {
        Directory.CreateDirectory(贴图目录 + "卡框");
        拷贝("新增UI/00_合并底图/英雄编队_合并底图_1920x1080.png", "英雄编队_合并底图.png");
        string[] 通用图 =
        {
            "上一页_常态_51x42.png", "上一页_禁用_51x42.png", "下一页_常态_51x42.png", "下一页_禁用_51x42.png",
            "编队出战角标_55x24.png"
        };
        foreach (string 名 in 通用图) 拷贝("新增UI/01_通用控件/" + 名, 名);
        foreach (string 名 in new[]
        {
            "出战底座_常态_315x86.png", "出战底座_换位_377x151.png", "英雄选中光框_400x186.png",
            "阵位指引_可放置_46x48.png", "阵位指引_换位_56x56.png", "阵位铭牌_可放置_178x46.png", "阵位铭牌_常态_178x46.png"
        }) 拷贝("新增UI/06_编队阵位/" + 名, 名);

        foreach (string 源文件 in Directory.GetFiles(美术根 + "新增UI/03_英雄专属卡框", "*.png"))
        {
            string 英雄名 = Path.GetFileName(源文件).Split('_')[0];
            if (英雄名 == "广木天王") 英雄名 = "广目天王";
            File.Copy(源文件, 贴图目录 + "卡框/" + 英雄名 + ".png", true);
        }

        string 底图 = 贴图目录 + "英雄编队_合并底图.png";
        裁切(底图, 1752, 22, 52, 47, "顶部_说明.png");
        裁切(底图, 1814, 22, 52, 47, "顶部_关闭.png");
        裁切(底图, 1673, 22, 23, 47, "顶部_详情箭头.png");
    }

    static void 拷贝(string 源相对路径, string 目标文件名)
    {
        File.Copy(美术根 + 源相对路径, 贴图目录 + 目标文件名, true);
    }

    static void 裁切(string 源文件, int x, int y, int w, int h, string 目标文件名)
    {
        Texture2D 源 = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        源.LoadImage(File.ReadAllBytes(源文件));
        Texture2D 结果 = new Texture2D(w, h, TextureFormat.RGBA32, false);
        结果.SetPixels(源.GetPixels(x, 源.height - y - h, w, h));
        结果.Apply();
        File.WriteAllBytes(贴图目录 + 目标文件名, 结果.EncodeToPNG());
        Object.DestroyImmediate(源);
        Object.DestroyImmediate(结果);
    }

    static void 设置贴图导入()
    {
        foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { 贴图目录.TrimEnd('/') }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (!(AssetImporter.GetAtPath(path) is TextureImporter ti)) continue;
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.alphaIsTransparency = true;
            ti.mipmapEnabled = false;
            ti.maxTextureSize = 2048;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.SaveAndReimport();
        }
    }

    static Sprite 取图(string 名)
    {
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(贴图目录 + 名 + ".png");
        if (sprite == null) Debug.LogError("英雄编队缺少切图：" + 名);
        return sprite;
    }

    static Sprite 取卡框(string 英雄名)
    {
        return AssetDatabase.LoadAssetAtPath<Sprite>(贴图目录 + "卡框/" + 英雄名 + ".png");
    }

    static Sprite 取平台(string 英雄名)
    {
        return AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/Sprite/RenWu/平台/" + 英雄名 + ".png");
    }

    static RectTransform 节点(string 名, Transform 父, float x, float y, float w, float h)
    {
        GameObject go = new GameObject(名, typeof(RectTransform));
        RectTransform rt = (RectTransform)go.transform;
        rt.SetParent(父, false);
        放置(rt, x, y, w, h);
        return rt;
    }

    static void 放置(RectTransform rt, float x, float y, float w, float h)
    {
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = new Vector2(x, -y);
        rt.sizeDelta = new Vector2(w, h);
        rt.localScale = Vector3.one;
    }

    static void 充满(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        rt.localScale = Vector3.one;
    }

    static RectTransform 贴图(string 名, Transform 父, Sprite sprite, float x, float y, float w, float h, bool 可点击 = false)
    {
        RectTransform rt = 节点(名, 父, x, y, w, h);
        Image image = rt.gameObject.AddComponent<Image>();
        image.sprite = sprite;
        image.raycastTarget = 可点击;
        return rt;
    }

    static RectTransform 图(string 名, Transform 父, string 贴图名, float x, float y, float w, float h, bool 可点击 = false)
    {
        return 贴图(名, 父, 取图(贴图名), x, y, w, h, 可点击);
    }

    static RectTransform 空图(string 名, Transform 父, float x, float y, float w, float h)
    {
        return 贴图(名, 父, null, x, y, w, h);
    }

    static TextMeshProUGUI 文字(string 名, Transform 父, float x, float y, float w, float h, float 字号, Color 色,
        TextAlignmentOptions 对齐 = TextAlignmentOptions.Left)
    {
        RectTransform rt = 节点(名, 父, x, y, w, h);
        TextMeshProUGUI text = rt.gameObject.AddComponent<TextMeshProUGUI>();
        text.font = 字体;
        text.fontSharedMaterial = 字体.material;
        text.fontSize = 字号;
        text.color = 色;
        text.alignment = 对齐;
        text.enableWordWrapping = false;
        text.overflowMode = TextOverflowModes.Overflow;
        text.raycastTarget = false;
        return text;
    }

    static void 统一字体(GameObject root)
    {
        foreach (TextMeshProUGUI text in root.GetComponentsInChildren<TextMeshProUGUI>(true))
        {
            text.font = 字体;
            text.fontSharedMaterial = 字体.material;
        }
    }

    static void 挂多语言(TextMeshProUGUI text, int key)
    {
        text.text = 多语言Config.多语言配置[key].简体中文;
        多语言Tool tool = text.gameObject.AddComponent<多语言Tool>();
        tool.多语言Key = key;
        tool.text = text;
    }

    static Button 完成按钮(Image image)
    {
        Button button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.transition = Selectable.Transition.None;
        Navigation navigation = button.navigation;
        navigation.mode = Navigation.Mode.None;
        button.navigation = navigation;
        UI提亮 亮 = image.gameObject.AddComponent<UI提亮>();
        亮.提亮材质 = 提亮;
        return button;
    }

    static Button 透明按钮(string 名, Transform 父, float x, float y, float w, float h)
    {
        RectTransform rt = 节点(名, 父, x, y, w, h);
        Image image = rt.gameObject.AddComponent<Image>();
        image.color = new Color(1, 1, 1, 0);
        image.raycastTarget = true;
        return 完成按钮(image);
    }

    static Button 图片按钮(string 名, Transform 父, Sprite sprite, float x, float y, float w, float h)
    {
        RectTransform rt = 贴图(名, 父, sprite, x, y, w, h, true);
        return 完成按钮(rt.GetComponent<Image>());
    }

    static Transform 找旧节点(Transform root, string 名)
    {
        Transform 结果 = root.Find(名);
        return 结果 != null ? 结果 : root.Find(名 + "(Clone)");
    }

    static Transform 克隆(Transform 源, Transform 父)
    {
        if (源 == null)
        {
            Debug.LogError("英雄编队旧状态节点缺失");
            return null;
        }
        Transform 结果 = Object.Instantiate(源, 父, false);
        结果.name = 源.name.Replace("(Clone)", "");
        结果.localScale = Vector3.one;
        return 结果;
    }

    static void 生成阵位()
    {
        GameObject 旧 = AssetDatabase.LoadAssetAtPath<GameObject>(预制体目录 + "HeroItem.prefab");
        GameObject root = new GameObject("HeroItem", typeof(RectTransform));
        放置((RectTransform)root.transform, 0, 0, 319, 319);

        Image 底座 = 图("底座", root.transform, "出战底座_常态_315x86", 2, 275, 315, 86).GetComponent<Image>();
        Image hero = 贴图("hero", root.transform, 取平台("通天"), 0, 0, 319, 319, true).GetComponent<Image>();
        hero.preserveAspect = true;
        Image 铭牌 = 图("铭牌", root.transform, "阵位铭牌_常态_178x46", 71, 318, 178, 46).GetComponent<Image>();
        TextMeshProUGUI name = 文字("name", root.transform, 71, 327, 178, 35, 28,
            new Color32(255, 234, 189, 255), TextAlignmentOptions.Center);
        name.text = "通天";

        Transform 锁 = 克隆(找旧节点(旧.transform, "锁"), root.transform);
        放置((RectTransform)锁, 119, 100, 80, 100);
        锁.gameObject.SetActive(false);
        TextMeshProUGUI tip = 文字("tip", root.transform, 29, 120, 260, 100, 22,
            new Color32(255, 234, 189, 255), TextAlignmentOptions.Center);
        tip.gameObject.SetActive(false);

        RectTransform 箭头 = 节点("箭头", root.transform, 0, 0, 319, 319);
        图("图标", 箭头, "阵位指引_可放置_46x48", 137, -54, 46, 48);
        箭头.gameObject.SetActive(false);
        RectTransform 交换 = 节点("交换", root.transform, 0, 0, 319, 319);
        图("图标", 交换, "阵位指引_换位_56x56", 132, -56, 56, 56);
        交换.gameObject.SetActive(false);

        HeroItem item = root.AddComponent<HeroItem>();
        HeroImage heroImage = hero.gameObject.AddComponent<HeroImage>();
        heroImage.image = hero;
        heroImage.heroItem = item;
        item.箭头 = 箭头.gameObject;
        item.交换 = 交换.gameObject;
        item.锁 = 锁.gameObject;
        item.image = hero;
        item.tip = tip;
        item.Name = name;
        item.底座 = 底座;
        item.铭牌 = 铭牌;
        item.底座常态 = 取图("出战底座_常态_315x86");
        item.底座换位 = 取图("出战底座_换位_377x151");
        item.铭牌常态 = 取图("阵位铭牌_常态_178x46");
        item.铭牌可放置 = 取图("阵位铭牌_可放置_178x46");

        PrefabUtility.SaveAsPrefabAsset(root, 预制体目录 + "HeroItem.prefab");
        Object.DestroyImmediate(root);
    }

    static void 生成卡片()
    {
        GameObject 旧 = AssetDatabase.LoadAssetAtPath<GameObject>(预制体目录 + "KaPaiItem.prefab");
        GameObject root = new GameObject("KaPaiItem", typeof(RectTransform));
        放置((RectTransform)root.transform, 0, 0, 365, 150);
        Image bg = root.AddComponent<Image>();
        bg.sprite = 取卡框("女娲");
        bg.raycastTarget = true;
        Button button = 完成按钮(bg);

        RectTransform 光框 = 图("选中光框", root.transform, "英雄选中光框_400x186", -28, -28, 400, 186);
        光框.gameObject.SetActive(false);
        RectTransform viewport = 节点("头像Viewport", root.transform, 10, 7, 184, 129);
        viewport.gameObject.AddComponent<RectMask2D>();
        Image image = 贴图("image", viewport, 取平台("女娲"), -33, 0, 217, 217).GetComponent<Image>();
        image.preserveAspect = true;

        TextMeshProUGUI name = 文字("name", root.transform, 179, 36, 175, 36, 27,
            new Color32(255, 242, 206, 255));
        name.text = "女娲";
        TextMeshProUGUI level = 文字("level", root.transform, 179, 83, 175, 30, 20,
            new Color32(255, 242, 214, 255));
        level.text = "Lv.1 · 辅助";
        RectTransform 出战 = 图("出战icon", root.transform, "编队出战角标_55x24", 295, 10, 55, 24);
        TextMeshProUGUI 出战文字 = 文字("出战文字", 出战, 0, 0, 55, 24, 16,
            new Color32(255, 231, 175, 255), TextAlignmentOptions.Center);
        出战文字.text = "出战";
        出战文字.characterSpacing = 2;
        出战.gameObject.SetActive(false);
        RectTransform 职业 = 空图("职业icon", root.transform, 320, 45, 30, 30);
        职业.gameObject.SetActive(false);

        Transform mask = 克隆(找旧节点(旧.transform, "mask"), root.transform);
        充满((RectTransform)mask);
        mask.gameObject.SetActive(false);
        Button 合成按钮 = mask.GetComponent<Button>();
        if (mask.GetComponent<UI提亮>() == null)
        {
            UI提亮 亮 = mask.gameObject.AddComponent<UI提亮>();
            亮.提亮材质 = 提亮;
        }

        Transform 可合成 = 克隆(找旧节点(旧.transform, "可合成"), root.transform);
        充满((RectTransform)可合成);
        统一字体(可合成.gameObject);
        可合成.gameObject.SetActive(false);

        Transform 升级 = 克隆(找旧节点(旧.transform, "升级icon"), root.transform);
        放置((RectTransform)升级, 326, 60, 30, 32);
        升级.gameObject.SetActive(false);

        Transform 圆环 = 克隆(找旧节点(旧.transform, "圆环"), root.transform);
        RectTransform 圆环Rect = (RectTransform)圆环;
        圆环Rect.anchorMin = 圆环Rect.anchorMax = new Vector2(0.5f, 0.5f);
        圆环Rect.pivot = new Vector2(0.5f, 0.5f);
        圆环Rect.anchoredPosition = Vector2.zero;
        圆环Rect.sizeDelta = new Vector2(110, 110);
        圆环.gameObject.SetActive(false);

        foreach (Button 状态按钮 in root.GetComponentsInChildren<Button>(true))
        {
            if (状态按钮.GetComponent<UI提亮>() != null) continue;
            UI提亮 亮 = 状态按钮.gameObject.AddComponent<UI提亮>();
            亮.提亮材质 = 提亮;
        }

        KaPaiItem item = root.AddComponent<KaPaiItem>();
        item.Level = level;
        item.bg = button;
        item.出战icon = 出战.gameObject;
        item.职业icon = 职业.GetComponent<Image>();
        item.image = image;
        item.Name = name;
        item.合成Obj = 可合成.gameObject;
        item.合成mask = 合成按钮;
        item.升级Obj = 升级.gameObject;
        item.ActiveMask = mask.gameObject;
        item.圆环 = 圆环.GetComponent<Image>();
        item.选中光框 = 光框.gameObject;

        PrefabUtility.SaveAsPrefabAsset(root, 预制体目录 + "KaPaiItem.prefab");
        Object.DestroyImmediate(root);
    }

    static void 生成界面()
    {
        GameObject root = PrefabUtility.LoadPrefabContents(界面路径);
        try
        {
            Transform canvas = root.transform.Find("Canvas");
            Transform bg = canvas.Find("bg");
            for (int i = bg.childCount - 1; i >= 0; i--) Object.DestroyImmediate(bg.GetChild(i).gameObject);
            Transform 旧详情 = canvas.Find("详情按钮");
            if (旧详情 != null) Object.DestroyImmediate(旧详情.gameObject);

            RectTransform bgRect = (RectTransform)bg;
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.offsetMin = Vector2.zero;
            bgRect.offsetMax = Vector2.zero;
            Image 底图 = bg.GetComponent<Image>();
            底图.sprite = 取图("英雄编队_合并底图");
            底图.color = Color.white;
            底图.raycastTarget = true;

            RectTransform heroPanel = 节点("HeroPanel", bg, 0, 0, 1920, 530);
            RectTransform heroBg = 节点("bg", heroPanel, 0, 0, 1920, 530);
            RectTransform heroContent = 节点("content", heroBg, 0, 0, 1920, 530);
            HorizontalLayoutGroup 阵位布局 = heroContent.gameObject.AddComponent<HorizontalLayoutGroup>();
            阵位布局.padding = new RectOffset(68, 68, 150, 0);
            阵位布局.spacing = 47;
            阵位布局.childAlignment = TextAnchor.UpperLeft;
            阵位布局.childControlWidth = false;
            阵位布局.childControlHeight = false;
            阵位布局.childForceExpandWidth = false;
            阵位布局.childForceExpandHeight = false;

            RectTransform center = 节点("CenterPanel", bg, 0, 0, 400, 50);
            TextMeshProUGUI 暴击 = 文字("暴击伤害Text", center, 0, 0, 400, 50, 20, Color.white);
            center.gameObject.SetActive(false);

            TextMeshProUGUI tip = 文字("tip", bg, 57, 558, 700, 25, 21, new Color32(209, 199, 168, 255));
            挂多语言(tip, 311);

            RectTransform heroList = 节点("HeroList", bg, 0, 0, 1920, 1080);
            RectTransform scrollRect = 节点("Scroll View", heroList, 47, 606, 1826, 440);
            RectTransform viewport = 节点("Viewport", scrollRect, 0, 0, 1826, 440);
            RectTransform listContent = 节点("Content", viewport, 0, 0, 1826, 440);
            ScrollRect scroll = scrollRect.gameObject.AddComponent<ScrollRect>();
            scroll.content = listContent;
            scroll.viewport = viewport;
            scroll.horizontal = false;
            scroll.vertical = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 0;

            Button 上一页 = 图片按钮("上一页", bg, 取图("上一页_禁用_51x42"), 1636, 551, 51, 42);
            Button 下一页 = 图片按钮("下一页", bg, 取图("下一页_常态_51x42"), 1812, 551, 51, 42);
            TextMeshProUGUI 当前页 = 文字("当前页", bg, 1710, 555, 34, 31, 26,
                new Color32(254, 234, 198, 255), TextAlignmentOptions.Center);
            当前页.text = "1";
            TextMeshProUGUI 斜线 = 文字("斜线", bg, 1738, 555, 24, 31, 26,
                new Color32(165, 149, 104, 255), TextAlignmentOptions.Center);
            斜线.text = "/";
            TextMeshProUGUI 总页数 = 文字("总页数", bg, 1755, 555, 34, 31, 26,
                new Color32(254, 234, 198, 255), TextAlignmentOptions.Center);
            总页数.text = "2";

            Button 英雄详情 = 透明按钮("英雄详情按钮", bg, 1563, 22, 133, 47);
            TextMeshProUGUI 详情文字 = 文字("英雄详情", 英雄详情.transform, 0, 9, 100, 30, 25,
                new Color32(235, 207, 149, 255), TextAlignmentOptions.Center);
            挂多语言(详情文字, 229);
            图("详情箭头", 英雄详情.transform, "顶部_详情箭头", 110, 0, 23, 47);
            Button 说明 = 图片按钮("详情按钮", bg, 取图("顶部_说明"), 1752, 22, 52, 47);
            Button 退出 = 图片按钮("退出按钮", bg, 取图("顶部_关闭"), 1814, 22, 52, 47);

            Image 鼠标 = canvas.Find("鼠标image").GetComponent<Image>();
            鼠标.rectTransform.sizeDelta = new Vector2(319, 319);
            鼠标.preserveAspect = true;
            鼠标.raycastTarget = false;

            HeroWindow window = root.GetComponent<HeroWindow>();
            window.详情Button = 说明;
            window.英雄详情Button = 英雄详情;
            window.ExitButton = 退出;
            window.HeroPanelContent = heroContent.gameObject;
            window.HeroListContent = listContent.gameObject;
            window.ScrollView = scroll;
            window.暴击伤害Text = 暴击;
            window.鼠标Image = 鼠标;
            window.canvasRectTransform = (RectTransform)canvas;
            window.上一页Button = 上一页;
            window.下一页Button = 下一页;
            window.上一页Image = 上一页.GetComponent<Image>();
            window.下一页Image = 下一页.GetComponent<Image>();
            window.当前页Text = 当前页;
            window.总页数Text = 总页数;
            window.上一页常态 = 取图("上一页_常态_51x42");
            window.上一页禁用 = 取图("上一页_禁用_51x42");
            window.下一页常态 = 取图("下一页_常态_51x42");
            window.下一页禁用 = 取图("下一页_禁用_51x42");
            window.JiBanButton = null;
            window.ShouJiButton = null;

            PrefabUtility.SaveAsPrefabAsset(root, 界面路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }
}
