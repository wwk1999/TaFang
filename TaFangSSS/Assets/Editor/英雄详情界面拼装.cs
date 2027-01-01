using System.IO;
using System.Reflection;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>按美术终版新增UI拼装英雄详情界面（详情/属性/境界/功法/法器/灵兽 6 个 panel）。</summary>
public static class 英雄详情界面拼装
{
    const string 美术根 = "Assets/Art/美术终版/炼丹_仙女殿_灵兽坊_英雄_V03_UI精简拆分/程序交接/新增UI/";
    const string 贴图目录 = "Assets/Resources/Sprite/英雄详情新/";
    const string 字体路径 = "Assets/Art/Font/ttf/演示魁本楷书 SDF.asset";
    const string 提亮材质路径 = "Assets/Shaders/UIBrightness.mat";
    const string 预制体目录 = "Assets/Resources/Prefabs/Window/技能树/";
    const string 界面路径 = "Assets/Resources/Prefabs/Window/HeroWindow.prefab";
    const string 字段表路径 = "Assets/Editor/英雄详情字段路径.txt";

    static readonly Color 亮金 = new Color32(255, 233, 191, 255);
    static readonly Color 浅字 = new Color32(238, 232, 216, 255);
    static readonly Color 暗金 = new Color32(186, 165, 122, 255);
    static readonly Color 深字 = new Color32(74, 64, 48, 255);
    static readonly Color 深金 = new Color32(122, 96, 52, 255);

    static TMP_FontAsset 字体;
    static Material 提亮;

    [MenuItem("工具/拼装英雄详情界面")]
    public static void 生成()
    {
        复制切图();
        AssetDatabase.Refresh();
        设置贴图导入();
        字体 = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(字体路径);
        提亮 = AssetDatabase.LoadAssetAtPath<Material>(提亮材质路径);
        if (字体 == null || 提亮 == null)
        {
            Debug.LogError("英雄详情拼装缺少字体或 UI 提亮材质");
            return;
        }

        AssetDatabase.StartAssetEditing();
        try
        {
            生成英雄列表Item();
            生成技能树Item();
        }
        finally
        {
            AssetDatabase.StopAssetEditing();
            AssetDatabase.Refresh();
        }
        生成技能树行Item();
        生成装备背包Item();
        生成功法Item();
        生成灵兽Item();
        生成当前装备Item();
        生成排序Item();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        生成界面();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("英雄详情界面拼装完成");
    }

    // ---------------- 资源 ----------------

    static void 复制切图()
    {
        Directory.CreateDirectory(贴图目录);
        string[,] 清单 =
        {
            { "00_合并底图/英雄_详情_合并底图_1920x1080.png", "详情底图" },
            { "00_合并底图/英雄_属性_合并底图_1920x1080.png", "属性底图" },
            { "00_合并底图/英雄_境界_合并底图_1920x1080.png", "境界底图" },
            { "00_合并底图/英雄_功法_合并底图_1920x1080.png", "功法底图" },
            { "00_合并底图/英雄_法器_合并底图_1920x1080.png", "法器底图" },
            { "00_合并底图/英雄_灵兽_合并底图_1920x1080.png", "灵兽底图" },

            { "01_通用控件/页签_详情_常态_96x26.png", "页签_详情_常态" },
            { "01_通用控件/页签_详情_选中_157x85.png", "页签_详情_选中" },
            { "01_通用控件/页签_属性_常态_98x24.png", "页签_属性_常态" },
            { "01_通用控件/页签_属性_选中_157x85.png", "页签_属性_选中" },
            { "01_通用控件/页签_境界_常态_98x26.png", "页签_境界_常态" },
            { "01_通用控件/页签_境界_选中_157x85.png", "页签_境界_选中" },
            { "01_通用控件/页签_功法_常态_96x26.png", "页签_功法_常态" },
            { "01_通用控件/页签_功法_选中_157x85.png", "页签_功法_选中" },
            { "01_通用控件/页签_法器_常态_97x26.png", "页签_法器_常态" },
            { "01_通用控件/页签_法器_选中_157x85.png", "页签_法器_选中" },
            { "01_通用控件/英雄页签_灵兽_常态_97x26.png", "页签_灵兽_常态" },
            { "01_通用控件/英雄页签_灵兽_选中_157x85.png", "页签_灵兽_选中" },

            { "01_通用控件/列表上阵角标_50x26.png", "列表上阵角标" },
            { "01_通用控件/法器分类_常态_138x43.png", "法器分类_常态" },
            { "01_通用控件/法器分类_选中_138x43.png", "法器分类_选中" },
            { "01_通用控件/法器出战角标_40x21.png", "法器出战角标" },
            { "01_通用控件/浅底进度槽_629x13.png", "浅底进度槽" },
            { "01_通用控件/金色进度_575x13.png", "金色进度" },
            { "01_通用控件/金色按钮_172_常态_186x65.png", "金色按钮_172" },
            { "01_通用控件/金色按钮_238_常态_252x80.png", "金色按钮_238" },
            { "01_通用控件/墨绿按钮_238_常态_250x78.png", "墨绿按钮_238" },
            { "01_通用控件/上一页_常态_51x42.png", "上一页_常态" },
            { "01_通用控件/上一页_禁用_51x42.png", "上一页_禁用" },
            { "01_通用控件/下一页_常态_51x42.png", "下一页_常态" },
            { "01_通用控件/下一页_禁用_51x42.png", "下一页_禁用" },
            { "01_通用控件/排序勾选_关_26x26.png", "排序勾选_关" },
            { "01_通用控件/排序勾选_开_26x26.png", "排序勾选_开" },
            { "01_通用控件/筛选框_151_收起_151x48.png", "筛选框_收起" },
            { "01_通用控件/筛选框_151_展开_151x48.png", "筛选框_展开" },

            { "02_品质与格位/英雄行_洪品_常态_415x102.png", "英雄行_洪品" },
            { "02_品质与格位/英雄行_洪品_选中_415x102.png", "英雄行_洪品_选中" },
            { "02_品质与格位/英雄行_荒品_常态_415x102.png", "英雄行_荒品" },
            { "02_品质与格位/英雄行_黄品_常态_415x102.png", "英雄行_黄品" },
            { "02_品质与格位/境界节点_点亮_134x134.png", "境界节点_点亮" },
            { "02_品质与格位/境界节点_未点亮_102x102.png", "境界节点_未点亮" },
            { "02_品质与格位/境界计数底_47x26.png", "境界计数底" },
            { "02_品质与格位/功法格_常态_105x105.png", "功法格_常态" },
            { "02_品质与格位/功法格_选中_141x141.png", "功法格_选中" },
            { "02_品质与格位/功法数量底_51x30.png", "功法数量底" },
            { "02_品质与格位/法器格_常态_105x105.png", "法器格_常态" },
            { "02_品质与格位/法器格_选中_141x141.png", "法器格_选中" },
            { "02_品质与格位/英雄背包_洪品_142x166.png", "英雄背包_洪品" },
            { "02_品质与格位/英雄背包_荒品_142x166.png", "英雄背包_荒品" },
            { "02_品质与格位/英雄背包选中_宙品_166x190.png", "英雄背包选中" },
            { "02_品质与格位/灵兽展示_宙品_214x214.png", "灵兽展示" },

            { "05_弹窗与下拉/下拉框_234x256.png", "下拉框_234" },
        };
        for (int i = 0; i < 清单.GetLength(0); i++) 拷贝(清单[i, 0], 清单[i, 1] + ".png");

        裁切(贴图目录 + "详情底图.png", 1752, 22, 52, 47, "顶部_说明.png");
        裁切(贴图目录 + "详情底图.png", 1814, 22, 52, 47, "顶部_关闭.png");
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
        if (sprite == null) Debug.LogError("英雄详情缺少切图：" + 名);
        return sprite;
    }

    static Sprite 取平台(string 英雄名)
    {
        return AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/Sprite/RenWu/平台/" + 英雄名 + ".png");
    }

    /// <summary>取 V06 英雄列表八品框：品质序号 1=黄品 … 8=荒品，状态目录为 01_常态/02_预选/03_选中</summary>
    static Sprite 取英雄行框(int 品质序号, string 状态目录)
    {
        string[] 品质名 = { "", "黄品_白", "玄品_绿", "地品_蓝", "天品_紫", "宇品_橙", "宙品_粉", "洪品_红", "荒品_彩" };
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(
            贴图目录 + "英雄详情_V06_英雄列表八品框/" + 状态目录 + "/0" + 品质序号 + "_" + 品质名[品质序号] + ".png");
        if (sprite == null) Debug.LogError("英雄列表行框缺少切图：" + 状态目录 + " 品质" + 品质序号);
        return sprite;
    }

    // ---------------- 基础节点 ----------------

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
        TextAlignmentOptions 对齐 = TextAlignmentOptions.Left, bool 换行 = false)
    {
        RectTransform rt = 节点(名, 父, x, y, w, h);
        TextMeshProUGUI text = rt.gameObject.AddComponent<TextMeshProUGUI>();
        text.font = 字体;
        text.fontSharedMaterial = 字体.material;
        text.fontSize = 字号;
        text.color = 色;
        text.alignment = 对齐;
        text.enableWordWrapping = 换行;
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

    static Button 图片按钮(string 名, Transform 父, string 贴图名, float x, float y, float w, float h)
    {
        RectTransform rt = 图(名, 父, 贴图名, x, y, w, h, true);
        return 完成按钮(rt.GetComponent<Image>());
    }

    static void 补提亮(GameObject root)
    {
        foreach (Button button in root.GetComponentsInChildren<Button>(true))
        {
            if (button.GetComponent<UI提亮>() != null) continue;
            Image image = button.targetGraphic as Image;
            if (image == null) image = button.GetComponent<Image>();
            if (image == null) continue;
            button.targetGraphic = image;
            if (button.transition != Selectable.Transition.None)
            {
                button.transition = Selectable.Transition.None;
            }
            UI提亮 亮 = button.gameObject.AddComponent<UI提亮>();
            亮.提亮材质 = 提亮;
        }
    }

    static void 保存(GameObject root, string 路径, string 根名)
    {
        root.name = 根名;
        PrefabUtility.SaveAsPrefabAsset(root, 路径);
        Object.DestroyImmediate(root);
    }

    // ---------------- Item 预制体 ----------------

    static void 生成英雄列表Item()
    {
        GameObject root = new GameObject("英雄详情列表Item", typeof(RectTransform));
        放置((RectTransform)root.transform, 0, 0, 415, 102);

        RectTransform bgRect = 贴图("bg", root.transform, 取英雄行框(1, "01_常态"), 0, 0, 415, 102, true);
        Button bg = 完成按钮(bgRect.GetComponent<Image>());

        Image image = 贴图("image", root.transform, 取平台("元始"), 8, 6, 99, 91).GetComponent<Image>();
        image.preserveAspect = true;

        TextMeshProUGUI name = 文字("name", root.transform, 129, 18, 170, 32, 27, 亮金);
        name.text = "元始";
        TextMeshProUGUI 职业 = 文字("职业", root.transform, 129, 58, 64, 25, 21, 浅字);
        职业.text = "战士";
        TextMeshProUGUI 元素 = 文字("元素", root.transform, 202, 58, 64, 25, 21, 浅字);
        元素.text = "火焰";
        TextMeshProUGUI 境界 = 文字("境界", root.transform, 275, 58, 64, 25, 21, 浅字);
        境界.text = "证道";

        RectTransform 上阵中 = 图("上阵中", root.transform, "列表上阵角标", 355, 10, 50, 26);
        TextMeshProUGUI 上阵文字 = 文字("text", 上阵中, 0, 0, 50, 26, 16, new Color32(255, 231, 175, 255), TextAlignmentOptions.Center);
        上阵文字.text = "上阵";
        上阵中.gameObject.SetActive(false);

       统一字体(root);
        补提亮(root);
        英雄详情列表Item item = root.AddComponent<英雄详情列表Item>();
        item.bg = bg;
        item.image = image;
        item.name = name;
        item.职业 = 职业;
        item.元素 = 元素;
        item.境界 = 境界;
        item.上阵中 = 上阵中.gameObject;

        保存(root, 预制体目录 + "英雄详情列表Item.prefab", "英雄详情列表Item");
    }

    static void 生成技能树Item()
    {
        GameObject root = new GameObject("技能树item", typeof(RectTransform));
        放置((RectTransform)root.transform, 0, 0, 96, 96);

        RectTransform content = 节点("content", root.transform, 0, 0, 96, 96);

        RectTransform bgRect = 图("bg", content, "境界节点_未点亮", 0, 0, 96, 96);
        Image bg = bgRect.GetComponent<Image>();
        bg.preserveAspect = true;

        RectTransform 选中框Rect = 图("选中框", content, "境界节点_点亮", 0, 0, 96, 96);
        选中框Rect.GetComponent<Image>().preserveAspect = true;
        选中框Rect.gameObject.SetActive(false);

        RectTransform 按钮Rect = 贴图("image", content, null, 12, 12, 72, 72, true);
        Image 按钮图 = 按钮Rect.GetComponent<Image>();
        按钮图.preserveAspect = true;
        Button image = 完成按钮(按钮图);

        RectTransform 计数底 = 图("计数底", content, "境界计数底", 24.5f, 71, 47, 26);
        计数底.SetAsLastSibling();
        TextMeshProUGUI 当前等级 = 文字("当前等级", 计数底, 0, 1, 21, 24, 18,
            new Color32(255, 236, 196, 255), TextAlignmentOptions.Right);
        当前等级.text = "0";
        TextMeshProUGUI 斜线 = 文字("斜线", 计数底, 21, 1, 6, 24, 18,
            new Color32(196, 178, 140, 255), TextAlignmentOptions.Center);
        斜线.text = "/";
        TextMeshProUGUI 最大等级 = 文字("最大等级", 计数底, 27, 1, 20, 24, 18,
            new Color32(196, 178, 140, 255), TextAlignmentOptions.Left);
        最大等级.text = "5";

       统一字体(root);
        补提亮(root);
        技能树item item = root.AddComponent<技能树item>();
        item.content = content.gameObject;
        item.bg = bg;
        item.image = image;
        item.当前等级 = 当前等级;
        item.最大等级 = 最大等级;
        item.选中框 = 选中框Rect.GetComponent<Image>();
        item.节点点亮 = 取图("境界节点_点亮");
        item.节点未点亮 = 取图("境界节点_未点亮");

        保存(root, 预制体目录 + "技能树item.prefab", "技能树item");
    }

    static void 生成技能树行Item()
    {
        const float 间距 = 165.7f;
        GameObject root = new GameObject("技能树行item", typeof(RectTransform));
        放置((RectTransform)root.transform, 0, 0, 96 + 间距 * 7f, 96);

        RectTransform content = 节点("content", root.transform, 0, 0, 96 + 间距 * 7f, 96);
        技能树item[] 技能 = new 技能树item[8];
        for (int i = 0; i < 8; i++)
        {
            GameObject 节点GO = (GameObject)PrefabUtility.InstantiatePrefab(
                AssetDatabase.LoadAssetAtPath<GameObject>(预制体目录 + "技能树item.prefab"), content);
            RectTransform 节点Rect = (RectTransform)节点GO.transform;
            放置(节点Rect, i * 间距, 0, 96, 96);
            技能[i] = 节点GO.GetComponent<技能树item>();
        }

        GameObject[] 箭头 = new GameObject[7];
        for (int i = 0; i < 7; i++)
        {
            箭头[i] = 节点("箭头" + (i + 1), content, 96 + i * 间距, 41, 30, 14).gameObject;
        }

        技能树行item item = root.AddComponent<技能树行item>();
        item.content = content.gameObject;
        item.技能1 = 技能[0];
        item.技能2 = 技能[1];
        item.技能3 = 技能[2];
        item.技能4 = 技能[3];
        item.技能5 = 技能[4];
        item.技能6 = 技能[5];
        item.技能7 = 技能[6];
        item.技能8 = 技能[7];
        item.箭头1 = 箭头[0];
        item.箭头2 = 箭头[1];
        item.箭头3 = 箭头[2];
        item.箭头4 = 箭头[3];
        item.箭头5 = 箭头[4];
        item.箭头6 = 箭头[5];
        item.箭头7 = 箭头[6];

        保存(root, 预制体目录 + "技能树行item.prefab", "技能树行item");
    }

    static void 生成装备背包Item()
    {
        GameObject root = new GameObject("英雄详情装备背包item", typeof(RectTransform));
        放置((RectTransform)root.transform, 0, 0, 110, 110);

        RectTransform bgRect = 图("bg", root.transform, "法器格_常态", 0, 0, 110, 110, true);
        Button bg = 完成按钮(bgRect.GetComponent<Image>());

        Image icon = 贴图("icon", root.transform, null, 7, 7, 96, 96).GetComponent<Image>();
        icon.preserveAspect = true;

        RectTransform gou = 图("gou", root.transform, "法器格_选中", -16, -16, 141, 141);
        gou.gameObject.SetActive(false);

        RectTransform 已装备icon = 图("已装备icon", root.transform, "法器出战角标", 0, 0, 40, 21);
        已装备icon.gameObject.SetActive(false);

        RectTransform 头像 = 节点("头像", root.transform, 76, 0, 34, 34);
        Image 英雄icon = 贴图("英雄icon", 头像, null, 0, 0, 34, 34).GetComponent<Image>();
        英雄icon.preserveAspect = true;
        头像.gameObject.SetActive(false);

        补提亮(root);
        英雄详情装备背包item item = root.AddComponent<英雄详情装备背包item>();
        item.bg = bg;
        item.icon = icon;
        item.gou = gou.gameObject;
        item.已装备icon = 已装备icon.gameObject;
        item.头像 = 头像.gameObject;
        item.英雄icon = 英雄icon;
        item.格位常态 = 取图("法器格_常态");

        保存(root, 预制体目录 + "英雄详情装备背包item.prefab", "英雄详情装备背包item");
    }

    static void 生成功法Item()
    {
        GameObject root = new GameObject("英雄详情功法item", typeof(RectTransform));
        放置((RectTransform)root.transform, 0, 0, 98, 130);

        RectTransform bgRect = 图("bg", root.transform, "功法格_常态", 0, 0, 98, 98, true);
        Button bg = 完成按钮(bgRect.GetComponent<Image>());

        Image image = 贴图("image", root.transform, null, 4, 4, 90, 90).GetComponent<Image>();
        image.preserveAspect = true;

        RectTransform 数量底 = 图("数量底", root.transform, "功法数量底", 47, 68, 51, 30);
        TextMeshProUGUI count = 文字("count", 数量底, 0, 0, 51, 30, 19,
            new Color32(255, 236, 196, 255), TextAlignmentOptions.Center);
        count.text = "0";

        TextMeshProUGUI name = 文字("name", root.transform, 0, 104, 98, 24, 20, 浅字, TextAlignmentOptions.Center);
        name.text = "功法";

        统一字体(root);
        补提亮(root);
        英雄详情功法item item = root.AddComponent<英雄详情功法item>();
        item.bg = bg;
        item.image = image;
        item.name = name;
        item.count = count;
        item.格位常态 = 取图("功法格_常态");

        保存(root, 预制体目录 + "英雄详情功法item.prefab", "英雄详情功法item");
    }

    static void 生成灵兽Item()
    {
        GameObject root = new GameObject("英雄详情灵兽item", typeof(RectTransform));
        放置((RectTransform)root.transform, 0, 0, 120, 144);

        RectTransform bgRect = 图("bg", root.transform, "英雄背包_荒品", 0, 0, 120, 144, true);
        Button bg = 完成按钮(bgRect.GetComponent<Image>());

        Image icon = 贴图("icon", root.transform, null, 8, 6, 104, 82).GetComponent<Image>();
        icon.preserveAspect = true;

        TextMeshProUGUI 血脉 = 文字("血脉", root.transform, 4, 92, 52, 18, 14, 浅字, TextAlignmentOptions.Right);
        血脉.text = "上品";
        TextMeshProUGUI 分隔 = 文字("分隔", root.transform, 56, 92, 8, 18, 14, 浅字, TextAlignmentOptions.Center);
        分隔.text = "·";
        TextMeshProUGUI 阶段 = 文字("阶段", root.transform, 64, 92, 52, 18, 14, 浅字, TextAlignmentOptions.Left);
        阶段.text = "成长期";
        TextMeshProUGUI name = 文字("name", root.transform, 0, 114, 120, 24, 16, 浅字, TextAlignmentOptions.Center);
        name.text = "灵兽";

        RectTransform 头像 = 节点("头像", root.transform, 84, 4, 32, 32);
        Image 头像icon = 贴图("头像icon", 头像, null, 0, 0, 32, 32).GetComponent<Image>();
        头像icon.preserveAspect = true;
        头像.gameObject.SetActive(false);

        统一字体(root);
        补提亮(root);
        英雄详情灵兽item item = root.AddComponent<英雄详情灵兽item>();
        item.bg = bg;
        item.icon = icon;
        item.name = name;
        item.阶段 = 阶段;
        item.血脉 = 血脉;
        item.头像 = 头像.gameObject;
        item.头像icon = 头像icon;
        item.洪品卡 = 取图("英雄背包_洪品");
        item.荒品卡 = 取图("英雄背包_荒品");
        item.宇品卡 = null;

        保存(root, 预制体目录 + "英雄详情灵兽item.prefab", "英雄详情灵兽item");
    }

    static void 生成当前装备Item()
    {
        GameObject root = new GameObject("英雄详情当前装备item", typeof(RectTransform));
        放置((RectTransform)root.transform, 0, 0, 248, 230);

        Image bg = 贴图("bg", root.transform, null, 0, 0, 175, 175).GetComponent<Image>();
        Image icon = 贴图("icon", root.transform, null, 18, 16, 140, 140).GetComponent<Image>();
        icon.preserveAspect = true;
        TextMeshProUGUI name = 文字("name", root.transform, 0, 182, 248, 26, 21, 深字, TextAlignmentOptions.Center);
        name.text = "法器";

        统一字体(root);
        英雄详情当前装备item item = root.AddComponent<英雄详情当前装备item>();
        item.bg = bg;
        item.icon = icon;
        item.name = name;

        保存(root, 预制体目录 + "英雄详情当前装备item.prefab", "英雄详情当前装备item");
    }

    static void 生成排序Item()
    {
        GameObject root = new GameObject("装备排序item", typeof(RectTransform));
        放置((RectTransform)root.transform, 0, 0, 260, 30);

        RectTransform iconRect = 图("icon", root.transform, "排序勾选_关", 0, 2, 26, 26, true);
        Button icon = 完成按钮(iconRect.GetComponent<Image>());
        RectTransform gou = 图("gou", iconRect, "排序勾选_开", 0, 0, 26, 26);
        gou.gameObject.SetActive(false);

        TextMeshProUGUI text = 文字("text", root.transform, 32, 1, 220, 28, 22, 深字);
        text.text = "最终伤害";

        统一字体(root);
        补提亮(root);
        装备排序item item = root.AddComponent<装备排序item>();
        item.icon = icon;
        item.text = text;
        item.gou = gou.gameObject;

        保存(root, 预制体目录 + "装备排序item.prefab", "装备排序item");
    }

    // ---------------- 界面 ----------------

    static void 生成界面()
    {
        GameObject root = PrefabUtility.LoadPrefabContents(界面路径);
        try
        {
            Transform canvas = root.transform.Find("Canvas");
            Transform win = canvas.Find("英雄详情界面");
            if (win == null)
            {
                Debug.LogError("HeroWindow 缺少 Canvas/英雄详情界面");
                return;
            }

            Transform 详情窗口 = win.Find("详情窗口 (1)");
            for (int i = win.childCount - 1; i >= 0; i--)
            {
                Transform 子 = win.GetChild(i);
                if (详情窗口 != null && 子 == 详情窗口) continue;
                Object.DestroyImmediate(子.gameObject);
            }

            RectTransform winRect = (RectTransform)win;
            放置(winRect, 0, 0, 1920, 1080);
            Image winBg = win.gameObject.GetComponent<Image>();
            if (winBg != null) Object.DestroyImmediate(winBg);
            win.gameObject.SetActive(false);

            生成详情panel(win);
            生成属性panel(win);
            生成境界panel(win);
            生成功法panel(win);
            生成法器panel(win);
            生成灵兽panel(win);
            生成英雄列表(win);
            生成按钮区域(win);
            生成顶部(win);

            if (详情窗口 != null) 详情窗口.SetAsLastSibling();

            设置初始状态(win);
            回填字段(win);

            PrefabUtility.SaveAsPrefabAsset(root, 界面路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    static Transform 面板(string 名, Transform win, string 底图名)
    {
        RectTransform panel = 节点(名, win, 0, 0, 1920, 1080);
        图("bg", panel, 底图名, 0, 0, 1920, 1080, true);
        return panel;
    }

    static RectTransform 行(string 名, Transform 父, float x, float y, float w, string 标签, float 字号 = 24)
    {
        RectTransform 行节点 = 节点(名, 父, x, y, w, 40);
        文字("label", 行节点, 0, 2, w - 120, 30, 字号, 暗金);
        TextMeshProUGUI label = 行节点.GetChild(0).GetComponent<TextMeshProUGUI>();
        label.text = 标签;
        return 行节点;
    }

    static void 生成详情panel(Transform win)
    {
        Transform panel = 面板("详情panel", win, "详情底图");
        Transform bg = panel.Find("bg");

        Transform 信息 = 节点("信息", bg, 0, 0, 1920, 1080);
        Image icon = 贴图("icon", 信息, null, 582, 112, 362, 362).GetComponent<Image>();
        icon.preserveAspect = true;
        TextMeshProUGUI name = 文字("name", 信息, 997, 176, 240, 54, 40, 深字);
        name.text = "元始";
        文字("等级", 信息, 1146, 190, 90, 34, 24, 亮金).text = "Lv.1";

        RectTransform 职业 = 节点("职业", 信息, 997, 270, 300, 44);
        文字("label", 职业, 0, 8, 60, 28, 24, 暗金).text = "职业";
        文字("count", 职业, 64, 8, 120, 28, 24, 深字).text = "战士";
        RectTransform 职业icon = 空图("icon", 职业, -30, 8, 26, 26);
        职业icon.gameObject.SetActive(false);

        RectTransform 元素 = 节点("元素", 信息, 1309, 270, 300, 44);
        文字("label", 元素, 0, 8, 60, 28, 24, 暗金).text = "元素";
        文字("count", 元素, 64, 8, 120, 28, 24, 深字).text = "火焰";
        RectTransform 元素icon = 空图("icon", 元素, -30, 8, 26, 26);
        元素icon.gameObject.SetActive(false);

        RectTransform 最高境界 = 节点("最高境界", 信息, 1621, 270, 240, 44);
        文字("label", 最高境界, 0, 8, 120, 28, 24, 暗金).text = "最高境界";
        文字("count", 最高境界, 128, 8, 80, 28, 24, 深字).text = "35";

        RectTransform 境界 = 节点("境界", 信息, 997, 366, 220, 36);
        文字("name", 境界, 0, 2, 80, 30, 26, 深字).text = "证道";
        文字("上阵中", 境界, 92, 4, 70, 26, 20, 深金).text = "上阵中";

        Transform 技能 = 节点("技能", bg, 0, 0, 1920, 1080);
        Image 技能icon = 贴图("icon", 技能, null, 597, 619, 129, 129).GetComponent<Image>();
        技能icon.preserveAspect = true;
        文字("name", 技能, 768, 632, 340, 34, 28, 深字).text = "鸿蒙火种";
        RectTransform 技能冷却 = 节点("冷却时间", 技能, 944, 630, 260, 34);
        文字("label", 技能冷却, 0, 2, 110, 28, 22, 暗金).text = "冷却时间";
        文字("count", 技能冷却, 112, 2, 120, 28, 22, 深字).text = "1S";
        文字("info", 技能, 768, 688, 780, 64, 22, 深字, TextAlignmentOptions.TopLeft, true).text = "技能介绍";

        Transform 神通 = 节点("神通", bg, 0, 0, 1920, 1080);
        Image 神通icon = 贴图("icon", 神通, null, 597, 875, 129, 129).GetComponent<Image>();
        神通icon.preserveAspect = true;
        文字("name", 神通, 768, 888, 360, 34, 28, 深字).text = "焚天九曜光";
        RectTransform 神通冷却 = 节点("冷却时间", 神通, 976, 886, 210, 34);
        文字("label", 神通冷却, 0, 2, 110, 28, 22, 暗金).text = "冷却时间";
        文字("count", 神通冷却, 112, 2, 90, 28, 22, 深字).text = "25S";
        RectTransform 神通能量 = 节点("能量", 神通, 1192, 886, 190, 34);
        文字("label", 神通能量, 0, 2, 110, 28, 22, 暗金).text = "消耗能量";
        文字("count", 神通能量, 112, 2, 70, 28, 22, 深字).text = "25";
        文字("info (1)", 神通, 768, 944, 800, 64, 22, 深字, TextAlignmentOptions.TopLeft, true).text = "神通介绍";
    }

    static void 生成属性panel(Transform win)
    {
        Transform panel = 面板("属性panel", win, "属性底图");
        Transform bg = panel.Find("bg");

        Transform 信息 = 节点("信息", bg, 0, 0, 1920, 1080);
        Image icon = 贴图("icon", 信息, null, 582, 112, 362, 362).GetComponent<Image>();
        icon.preserveAspect = true;
        文字("name", 信息, 997, 176, 240, 54, 40, 深字).text = "元始";
        文字("等级", 信息, 1146, 190, 90, 34, 24, 亮金).text = "Lv.1";

        RectTransform 职业 = 节点("职业", 信息, 997, 270, 300, 44);
        文字("label", 职业, 0, 8, 60, 28, 24, 暗金).text = "职业";
        文字("count", 职业, 64, 8, 120, 28, 24, 深字).text = "战士";
        RectTransform 职业icon = 空图("icon", 职业, -30, 8, 26, 26);
        职业icon.gameObject.SetActive(false);

        RectTransform 元素 = 节点("元素", 信息, 1309, 270, 300, 44);
        文字("label", 元素, 0, 8, 60, 28, 24, 暗金).text = "元素";
        文字("count", 元素, 64, 8, 120, 28, 24, 深字).text = "火焰";
        RectTransform 元素icon = 空图("icon", 元素, -30, 8, 26, 26);
        元素icon.gameObject.SetActive(false);

        RectTransform 最高境界 = 节点("最高境界", 信息, 1621, 270, 240, 44);
        文字("label", 最高境界, 0, 8, 120, 28, 24, 暗金).text = "最高境界";
        文字("count", 最高境界, 128, 8, 80, 28, 24, 深字).text = "35";

        Transform 属性 = 节点("属性", bg, 0, 0, 1920, 1080);
        Transform 容器 = 节点("属性", 属性, 0, 0, 1920, 1080);

        string[,] 列表 =
        {
            { "真灵", "559", "610" }, { "元素增幅", "559", "680" }, { "冷却缩减", "559", "750" },
            { "普通攻击间隔", "559", "820" }, { "寻宝速度增幅", "559", "890" }, { "职业增幅", "559", "960" },
            { "暴击率", "1007", "610" }, { "神通攻击间隔", "1007", "680" }, { "效果范围", "1007", "750" },
            { "元素穿透", "1007", "820" }, { "攻击距离", "1007", "890" },
            { "暴击伤害", "1455", "610" }, { "最终伤害", "1455", "680" }, { "普通怪增伤", "1455", "750" },
            { "精英怪增伤", "1455", "820" }, { "首领怪增伤", "1455", "890" },
        };
        for (int i = 0; i < 列表.GetLength(0); i++)
        {
            float x = float.Parse(列表[i, 1]);
            float y = float.Parse(列表[i, 2]);
            RectTransform 行节点 = 行(列表[i, 0], 容器, x, y, 381, 列表[i, 0]);
            TextMeshProUGUI 值 = 文字("count", 行节点, 0, 2, 381, 30, 24, 深字, TextAlignmentOptions.Right);
            值.text = "0";
        }
    }

    static void 生成境界panel(Transform win)
    {
        Transform bg = 面板("技能panel", win, "境界底图");
        for (int i = 0; i < 8; i++)
        {
            float x = 644 + 165.7f * i;
            TextMeshProUGUI 刻度 = 文字("刻度" + i, bg, x - 20, 258, 40, 28, 24, 深金, TextAlignmentOptions.Center);
            刻度.text = (i * 5).ToString();
        }

        RectTransform 技能点 = 节点("技能点", bg, 1737, 104, 180, 38);
        文字("label", 技能点, 0, 4, 96, 30, 24, 深字).text = "技能点";
        文字("count", 技能点, 96, 4, 80, 30, 24, 深金, TextAlignmentOptions.Left).text = "0";

        RectTransform content = 节点("content", bg, 596, 321, 1256, 564);
        VerticalLayoutGroup 布局 = content.gameObject.AddComponent<VerticalLayoutGroup>();
        布局.spacing = 21f;
        布局.childAlignment = TextAnchor.UpperLeft;
        布局.childControlWidth = false;
        布局.childControlHeight = false;
        布局.childForceExpandWidth = false;
        布局.childForceExpandHeight = false;
        布局.padding = new RectOffset(0, 0, 0, 0);

        RectTransform 经验值 = 节点("经验值", bg, 516, 958, 560, 44);
        Image 经验icon = 贴图("icon", 经验值, null, 0, 6, 34, 34).GetComponent<Image>();
        经验icon.preserveAspect = true;
        文字("灵石", 经验值, 42, 6, 160, 32, 24, 深字).text = "经验值";
        文字("count", 经验值, 206, 6, 340, 32, 24, 深金).text = "0/0";

        RectTransform 元神 = 节点("元神", bg, 1689, 964, 180, 38);
        文字("label", 元神, 0, 4, 80, 30, 24, 深字).text = "元神";
        文字("count", 元神, 82, 4, 80, 30, 24, 深金, TextAlignmentOptions.Left).text = "0/1";

        RectTransform 提升 = 图("提升境界button", bg, "金色按钮_238", 963, 954, 238, 66, true);
        完成按钮(提升.GetComponent<Image>());
        文字("text", 提升, 0, 0, 238, 66, 28, 深字, TextAlignmentOptions.Center).text = "提升境界";

        RectTransform 重置 = 图("重置button", bg, "墨绿按钮_238", 1326, 954, 238, 66, true);
        完成按钮(重置.GetComponent<Image>());
        文字("text", 重置, 0, 0, 238, 66, 28, 浅字, TextAlignmentOptions.Center).text = "重置";
    }

    static void 生成功法panel(Transform win)
    {
        Transform bg = 面板("功法panel", win, "功法底图");

        Transform 详情panel = 节点("详情panel", bg, 0, 0, 1920, 1080);
        Transform 卡 = 节点("bg", 详情panel, 0, 0, 1920, 1080);
        Transform content = 节点("content", 卡, 0, 0, 1920, 1080);

        Transform item = 节点("item", content, 555, 213, 206, 206);
        Image itemBg = 贴图("bg", item, null, 0, 0, 206, 206).GetComponent<Image>();
        itemBg.preserveAspect = true;
        Image itemIcon = 贴图("icon", itemBg.transform, null, 10, 10, 186, 186).GetComponent<Image>();
        itemIcon.preserveAspect = true;

        TextMeshProUGUI name = 文字("name", content, 797, 224, 320, 40, 30, 深字);
        name.text = "功法";

        RectTransform 职业 = 节点("职业", content, 797, 278, 220, 32);
        文字("label", 职业, 0, 2, 70, 28, 22, 暗金).text = "职业";
        文字("count", 职业, 72, 2, 80, 28, 22, 深字).text = "战士";

        TextMeshProUGUI info = 文字("info", content, 797, 324, 460, 78, 22, 深字, TextAlignmentOptions.TopLeft, true);
        info.text = "功法介绍";

        // 星级：美术稿此处留白，按行排在描述下方，限定在左半栏内换行，避免压到右侧属性列
        RectTransform 星级 = 节点("星星content", content, 797, 386, 470, 50);
        GridLayoutGroup 星级布局 = 星级.gameObject.AddComponent<GridLayoutGroup>();
        星级布局.cellSize = new Vector2(26, 26);
        星级布局.spacing = new Vector2(2, 2);
        星级布局.startCorner = GridLayoutGroup.Corner.UpperLeft;
        星级布局.startAxis = GridLayoutGroup.Axis.Horizontal;
        星级布局.childAlignment = TextAnchor.UpperLeft;
        星级布局.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        星级布局.constraintCount = 16;

        string[] 词条 = { "基础属性", "每重增幅", "当前重数", "当前加成" };
        string[] 值 = { "战士攻击距离 +4", "英雄最终伤害 +1500%", "2302", "英雄最终伤害 +345万%" };
        for (int i = 0; i < 词条.Length; i++)
        {
            RectTransform 行节点 = 行(词条[i], content, 1328, 220 + i * 50, 512, 词条[i]);
            文字("count", 行节点, 100, 2, 412, 28, 22, 深字, TextAlignmentOptions.Right).text = 值[i];
        }

        RectTransform 功法经验 = 节点("功法经验", content, 583, 486, 700, 96);
        文字("label", 功法经验, 0, 0, 160, 30, 24, 深字).text = "功法经验";
        文字("desc", 功法经验, 0, 46, 560, 26, 20, 暗金).text = "每参与击杀一只怪物，获得一点功法经验";

        RectTransform 经验条 = 节点("经验条", 功法经验, 394, 24, 629, 13);
        图("槽", 经验条, "浅底进度槽", 0, 0, 629, 13);
        Image 进度 = 图("进度", 经验条, "金色进度", 0, 0, 629, 13).GetComponent<Image>();
        进度.type = Image.Type.Filled;
        进度.fillMethod = Image.FillMethod.Horizontal;
        进度.fillOrigin = 0;
        进度.fillAmount = 0.5f;
        RectTransform 值区 = 节点("值", 经验条, 0, 40, 629, 28);
        文字("当前值", 值区, 0, 1, 300, 26, 20, 深字, TextAlignmentOptions.Right).text = "0";
        文字("斜线", 值区, 306, 1, 16, 26, 20, 暗金, TextAlignmentOptions.Center).text = "/";
        文字("最大值", 值区, 330, 1, 290, 26, 20, 深字, TextAlignmentOptions.Left).text = "0";

        RectTransform 升星 = 图("升星按钮", content, "金色按钮_172", 1633, 486, 186, 65);
        透明按钮("Button", 升星, 0, 0, 186, 65);
        文字("text", 升星, 0, 2, 186, 65, 26, 深字, TextAlignmentOptions.Center).text = "升星";

        RectTransform 升星材料 = 节点("升星材料", content, 1633, 546, 186, 34);
        Image 材料Icon = 贴图("功法icon", 升星材料, null, 34, 2, 28, 28).GetComponent<Image>();
        材料Icon.preserveAspect = true;
        文字("Text (TMP)", 升星材料, 68, 2, 100, 28, 20, 深字).text = "0";
        TextMeshProUGUI 材料提示 = 文字("Text (TMP) (1)", 升星材料, 0, 2, 34, 28, 18, 深金, TextAlignmentOptions.Right);
        材料提示.text = "需";
        材料提示.gameObject.SetActive(false);

        RectTransform 背包 = 节点("背包", bg, 548, 726, 1300, 340);
        RectTransform scroll = 节点("Scroll View", 背包, 0, 0, 1300, 340);
        RectTransform viewport = 节点("Viewport", scroll, 0, 0, 1300, 340);
        RectTransform 列表 = 节点("Content", viewport, 6, 6, 1300, 340);
        GridLayoutGroup 网格 = 列表.gameObject.AddComponent<GridLayoutGroup>();
        网格.cellSize = new Vector2(98, 130);
        网格.spacing = new Vector2(34, 8);
        网格.startCorner = GridLayoutGroup.Corner.UpperLeft;
        网格.startAxis = GridLayoutGroup.Axis.Horizontal;
        网格.childAlignment = TextAnchor.UpperLeft;
        网格.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        网格.constraintCount = 10;
    }

    static void 生成法器panel(Transform win)
    {
        Transform bg = 面板("法器panel", win, "法器底图");

        Transform 当前 = 节点("当前装备panel", bg, 0, 0, 1920, 1080);
        Transform 当前bg = 节点("bg", 当前, 0, 0, 1920, 1080);
        RectTransform 当前content = 节点("content", 当前bg, 744, 185, 992, 230);
        HorizontalLayoutGroup 当前布局 = 当前content.gameObject.AddComponent<HorizontalLayoutGroup>();
        当前布局.spacing = 0f;
        当前布局.childAlignment = TextAnchor.UpperLeft;
        当前布局.childControlWidth = false;
        当前布局.childControlHeight = false;
        当前布局.childForceExpandWidth = false;
        当前布局.childForceExpandHeight = false;

        文字("右键卸下装备", 当前, 1722, 116, 170, 28, 20, 深金).text = "右键卸下装备";

        Transform 背包 = 节点("装备背包", bg, 0, 0, 1920, 1080);
        Transform 背包bg = 节点("bg", 背包, 0, 0, 1920, 1080);

        RectTransform 分类区 = 节点("按钮区域", 背包bg, 908, 447, 580, 55);
        string[] 分类 = { "武器", "衣服", "鞋子", "头盔" };
        for (int i = 0; i < 4; i++)
        {
            RectTransform 分类按钮 = 图(分类[i], 分类区, i == 0 ? "法器分类_选中" : "法器分类_常态", i * 147, 0, 138, 43, true);
            完成按钮(分类按钮.GetComponent<Image>());
            文字("text", 分类按钮, 0, 0, 138, 43, 24, i == 0 ? 浅字 : 暗金, TextAlignmentOptions.Center).text = 分类[i];
        }

        文字("法器背包", 背包bg, 544, 452, 140, 34, 26, 浅字).text = "法器背包";

        Transform 背包contentNode = 节点("content", 背包bg, 548, 532, 1300, 262);
        GridLayoutGroup 背包网格 = 背包contentNode.gameObject.AddComponent<GridLayoutGroup>();
        背包网格.cellSize = new Vector2(110, 110);
        背包网格.spacing = new Vector2(22, 28);
        背包网格.startCorner = GridLayoutGroup.Corner.UpperLeft;
        背包网格.startAxis = GridLayoutGroup.Axis.Horizontal;
        背包网格.childAlignment = TextAnchor.UpperLeft;
        背包网格.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        背包网格.constraintCount = 10;

        RectTransform 底部 = 节点("底部", 背包bg, 1040, 768, 340, 60);
        Button 左 = 图片按钮("左Button", 底部, "上一页_禁用", 43, 11, 51, 42);
        Button 右 = 图片按钮("右Button", 底部, "下一页_常态", 219, 11, 51, 42);
        文字("Num", 底部, 120, 15, 80, 31, 24, 浅字, TextAlignmentOptions.Center).text = "1/1";

        RectTransform 装备 = 图("装备", 背包bg, "金色按钮_172", 1673, 773, 186, 65, true);
        完成按钮(装备.GetComponent<Image>());
        文字("text", 装备, 0, 0, 186, 65, 28, 深字, TextAlignmentOptions.Center).text = "装备";
        文字("右键快速装备", 背包bg, 1673, 456, 180, 28, 20, 浅字).text = "右键快速装备";

        Transform 排序 = 节点("排序", 背包bg, 0, 0, 1920, 1080);
        RectTransform 排序scroll = 节点("Scroll View", 排序, 548, 928, 1300, 92);
        RectTransform 排序viewport = 节点("Viewport", 排序scroll, 0, 0, 1300, 92);
        RectTransform 排序content = 节点("Content", 排序viewport, 0, 0, 1300, 92);
        GridLayoutGroup 排序网格 = 排序content.gameObject.AddComponent<GridLayoutGroup>();
        排序网格.cellSize = new Vector2(260, 30);
        排序网格.spacing = new Vector2(0, 21);
        排序网格.startCorner = GridLayoutGroup.Corner.UpperLeft;
        排序网格.startAxis = GridLayoutGroup.Axis.Horizontal;
        排序网格.childAlignment = TextAnchor.UpperLeft;
        排序网格.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        排序网格.constraintCount = 5;
    }

    static void 生成灵兽panel(Transform win)
    {
        Transform bg = 面板("灵兽panel", win, "灵兽底图");

        Transform 详情panel = 节点("详情panel", bg, 0, 0, 1920, 1080);
        Transform 详情bg = 节点("bg", 详情panel, 0, 0, 1920, 1080);
        Transform content = 节点("content", 详情bg, 0, 0, 1920, 1080);

        RectTransform item = 节点("item", content, 545, 194, 214, 214);
        RectTransform itemBg = 图("bg", item, "灵兽展示", 0, 0, 214, 214, true);
        完成按钮(itemBg.GetComponent<Image>());
        Image itemIcon = 贴图("icon", itemBg, null, 11, 8, 192, 192).GetComponent<Image>();
        itemIcon.preserveAspect = true;

        TextMeshProUGUI name = 文字("name", content, 785, 190, 260, 36, 28, 深字);
        name.text = "灵兽";

        RectTransform 阶段 = 节点("阶段", content, 785, 238, 160, 34);
        文字("label", 阶段, 0, 2, 60, 28, 22, 暗金).text = "阶段";
        文字("count", 阶段, 62, 2, 90, 28, 22, 深字).text = "成长期";

        RectTransform 血脉 = 节点("血脉", content, 950, 238, 160, 34);
        文字("label", 血脉, 0, 2, 60, 28, 22, 暗金).text = "血脉";
        文字("count", 血脉, 62, 2, 90, 28, 22, 深字).text = "上品";

        TextMeshProUGUI desc = 文字("info", content, 785, 292, 470, 100, 22, 深字, TextAlignmentOptions.TopLeft, true);
        desc.text = "灵兽介绍";

        string[,] 资质 = { { "最终伤害资质", "203", "最终伤害资质" }, { "暴击伤害伤害资质", "253", "暴击伤害资质" }, { "元素伤害资质", "303", "元素伤害资质" }, { "道龄", "353", "道龄" } };
        for (int i = 0; i < 资质.GetLength(0); i++)
        {
            RectTransform 行节点 = 行(资质[i, 0], content, 1316, float.Parse(资质[i, 1]), 520, 资质[i, 2]);
            文字("count", 行节点, 0, 2, 520, 30, 22, 深字, TextAlignmentOptions.Right).text = "0";
        }

        string[,] 增幅 = { { "最终伤害总增幅", "573", "最终伤害增幅" }, { "暴击伤害总增幅", "1048", "暴击伤害增幅" }, { "元素伤害总增幅", "1524", "元素伤害增幅" } };
        Transform 增幅组 = 节点("最终增幅", content, 0, 0, 1920, 1080);
        for (int i = 0; i < 3; i++)
        {
            float x = float.Parse(增幅[i, 1]);
            RectTransform 标签节点 = 节点("标签" + i, 增幅组, x, 452, 168, 34);
            文字("label", 标签节点, 0, 2, 168, 30, 22, 暗金).text = 增幅[i, 2];
            RectTransform 值节点 = 节点(增幅[i, 0], 增幅组, x + 168, 452, 150, 34);
            文字("count", 值节点, 0, 2, 150, 30, 22, 深字, TextAlignmentOptions.Left).text = "+0%";
        }

        RectTransform 无 = 节点("无", 详情bg, 0, 0, 1920, 1080);
        TextMeshProUGUI 无文字 = 文字("text", 无, 700, 260, 520, 50, 30, 深字, TextAlignmentOptions.Center);
        无文字.text = "未携带灵兽";
        无.gameObject.SetActive(false);

        文字("灵兽背包", bg, 540, 552, 140, 34, 26, 浅字).text = "灵兽背包";
        文字("灵兽增幅 ＝ 道龄 × 资质", bg, 1623, 556, 250, 28, 20, 浅字).text = "灵兽增幅 ＝ 道龄 × 资质";

        Transform 背包 = 节点("背包", bg, 0, 0, 1920, 1080);

        RectTransform 背包scroll = 节点("Scroll View", 背包, 538, 624, 1334, 344);
        RectTransform 背包viewport = 节点("Viewport", 背包scroll, 0, 0, 1334, 344);
        RectTransform 背包content = 节点("Content", 背包viewport, 0, 0, 1334, 344);
        GridLayoutGroup 灵兽网格 = 背包content.gameObject.AddComponent<GridLayoutGroup>();
        灵兽网格.cellSize = new Vector2(120, 144);
        灵兽网格.spacing = new Vector2(24, 28);
        灵兽网格.startCorner = GridLayoutGroup.Corner.UpperLeft;
        灵兽网格.startAxis = GridLayoutGroup.Axis.Horizontal;
        灵兽网格.childAlignment = TextAnchor.UpperLeft;
        灵兽网格.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        灵兽网格.constraintCount = 9;

        string[] 筛选项 = { "品级", "血脉", "阶段" };
        string[] 筛选文案 = { "所有品级", "所有血脉", "所有阶段" };
        for (int i = 0; i < 3; i++)
        {
            RectTransform 筛选 = 节点(筛选项[i], 背包, 906 + i * 164, 553, 151, 48);
            RectTransform 按钮区 = 节点("按钮区域", 筛选, 0, 0, 151, 48);
            RectTransform 筛选bgRect = 图("bg", 按钮区, "筛选框_收起", 0, 0, 151, 48, true);
            完成按钮(筛选bgRect.GetComponent<Image>());
            文字("text", 筛选bgRect, 0, 0, 151, 48, 22, 浅字, TextAlignmentOptions.Center).text = 筛选文案[i];
        }

        // 性别筛选：美术稿不再展示，保留结构但隐藏
        RectTransform 性别 = 节点("性别", 背包, 742, 553, 151, 48);
        RectTransform 性别按钮区 = 节点("按钮区域", 性别, 0, 0, 151, 48);
        RectTransform 性别bgRect = 图("bg", 性别按钮区, "筛选框_收起", 0, 0, 151, 48, true);
        完成按钮(性别bgRect.GetComponent<Image>());
        文字("text", 性别bgRect, 0, 0, 151, 48, 22, 浅字, TextAlignmentOptions.Center).text = "所有性别";
        性别.gameObject.SetActive(false);

        // 遮罩要排在三个下拉框之前，否则会盖住下拉选项的点击
        Button mask = 透明按钮("下拉区域mask", 背包, 0, 0, 1920, 1080);
        mask.gameObject.SetActive(false);

        生成下拉框(背包, "性别筛选下拉框", 742);
        生成下拉框(背包, "品级筛选下拉框", 906);
        生成下拉框(背包, "血脉筛选下拉区域", 1070);
        生成下拉框(背包, "阶段下拉区域", 1234);

        RectTransform 底部 = 节点("底部", 背包, 1040, 976, 340, 60);
        图片按钮("左翻页", 底部, "上一页_禁用", 43, 9, 51, 42);
        图片按钮("右翻页", 底部, "下一页_常态", 219, 9, 51, 42);
        文字("num", 底部, 118, 10, 70, 31, 24, 浅字, TextAlignmentOptions.Center).text = "1";
    }

    // 与灵兽坊的下拉框一致：宽 174、每行 51 高、最多同时显示 5 行，超出靠滚动
    static void 生成下拉框(Transform 背包, string 名, float x)
    {
        RectTransform 区域 = 节点(名, 背包, x - 11.5f, 601, 174, 255);
        RectTransform 底 = 节点("content", 区域, 0, 0, 174, 255);
        RectTransform scroll = 节点("Scroll View", 底, 0, 0, 174, 255);
        RectTransform viewport = 节点("Viewport", scroll, 0, 0, 174, 255);
        viewport.gameObject.AddComponent<RectMask2D>();
        RectTransform content = 节点("Content", viewport, 0, 0, 174, 255);
        VerticalLayoutGroup 布局 = content.gameObject.AddComponent<VerticalLayoutGroup>();
        布局.spacing = 0f;
        布局.childAlignment = TextAnchor.UpperCenter;
        布局.childControlWidth = false;
        布局.childControlHeight = false;
        布局.childForceExpandWidth = false;
        布局.childForceExpandHeight = false;
        布局.padding = new RectOffset(0, 0, 0, 0);
        ContentSizeFitter 适配 = content.gameObject.AddComponent<ContentSizeFitter>();
        适配.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        ScrollRect 滚动 = scroll.gameObject.AddComponent<ScrollRect>();
        滚动.content = content;
        滚动.viewport = viewport;
        滚动.horizontal = false;
        滚动.vertical = true;
        滚动.movementType = ScrollRect.MovementType.Clamped;
        区域.gameObject.SetActive(false);
    }

    static void 生成英雄列表(Transform win)
    {
        RectTransform 列表 = 节点("英雄列表", win, 42, 168, 415, 880);
        RectTransform scroll = 节点("Scroll View", 列表, 0, 0, 415, 880);
        RectTransform viewport = 节点("Viewport", scroll, 0, 0, 415, 880);
        viewport.gameObject.AddComponent<RectMask2D>();
        RectTransform content = 节点("Content", viewport, 0, 0, 415, 880);
        VerticalLayoutGroup 布局 = content.gameObject.AddComponent<VerticalLayoutGroup>();
        布局.spacing = 8f;
        布局.childAlignment = TextAnchor.UpperCenter;
        布局.childControlWidth = false;
        布局.childControlHeight = false;
        布局.childForceExpandWidth = false;
        布局.childForceExpandHeight = false;
        布局.padding = new RectOffset(0, 0, 0, 0);
        ContentSizeFitter fitter = content.gameObject.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        ScrollRect scrollRect = scroll.gameObject.AddComponent<ScrollRect>();
        scrollRect.content = content;
        scrollRect.viewport = viewport;
        scrollRect.horizontal = false;
        scrollRect.vertical = true;
        scrollRect.movementType = ScrollRect.MovementType.Elastic;
        scrollRect.elasticity = 0.1f;
        scrollRect.inertia = true;
        scrollRect.decelerationRate = 0.135f;
        scrollRect.scrollSensitivity = 60f;
    }

    static void 生成按钮区域(Transform win)
    {
        Transform 区域 = 节点("按钮区域", win, 0, 0, 1920, 1080);
        string[] 名 = { "详情", "属性", "境界", "功法", "法器", "灵兽" };
        float[][] 常态尺寸 =
        {
            new float[] { 96, 26 }, new float[] { 98, 24 }, new float[] { 98, 26 },
            new float[] { 96, 26 }, new float[] { 97, 26 }, new float[] { 97, 26 },
        };

        for (int i = 0; i < 6; i++)
        {
            float x = 343 + 173f * i;

            RectTransform 常态 = 节点(名[i] + "按钮", 区域, x, 10, 157, 71);
            Image 命中 = 常态.gameObject.AddComponent<Image>();
            命中.color = new Color(1, 1, 1, 0);
            命中.raycastTarget = true;
            完成按钮(命中);
            图("常态图", 常态, "页签_" + 名[i] + "_常态", 31, 23, 常态尺寸[i][0], 常态尺寸[i][1]);

            RectTransform 亮 = 图(名[i] + "亮", 区域, "页签_" + 名[i] + "_选中", x, 10, 157, 85, true);
            完成按钮(亮.GetComponent<Image>());
        }
    }

    static void 生成顶部(Transform win)
    {
        文字("英雄编队", win, 1563, 30, 110, 32, 25, new Color32(235, 207, 149, 255));
        透明按钮("英雄编队按钮", win, 1563, 22, 133, 47);

        RectTransform 说明 = 图("详情按钮", win, "顶部_说明", 1752, 22, 52, 47, true);
        完成按钮(说明.GetComponent<Image>());

        RectTransform 退出 = 节点("退出按钮", win, 1814, 22, 52, 47);
        RectTransform 关闭 = 图("icon", 退出, "顶部_关闭", 0, 0, 52, 47, true);
        完成按钮(关闭.GetComponent<Image>());
    }

    static void 设置初始状态(Transform win)
    {
        string[] 关闭的面板 = { "属性panel", "技能panel", "功法panel", "法器panel", "灵兽panel" };
        foreach (string 面板名 in 关闭的面板)
        {
            Transform t = win.Find(面板名);
            if (t != null) t.gameObject.SetActive(false);
        }
        Transform 详情 = win.Find("详情panel");
        if (详情 != null) 详情.gameObject.SetActive(true);

        Transform 区域 = win.Find("按钮区域");
        if (区域 == null) return;
        string[] 名 = { "详情", "属性", "境界", "功法", "法器", "灵兽" };
        foreach (string 项 in 名)
        {
            Transform 亮 = 区域.Find(项 + "亮");
            Transform 常态 = 区域.Find(项 + "按钮");
            bool 选中 = 项 == "详情";
            if (亮 != null) 亮.gameObject.SetActive(选中);
            if (常态 != null) 常态.gameObject.SetActive(!选中);
        }
    }

    // ---------------- 回填字段 ----------------

    static Transform 查(Transform root, string 路径)
    {
        if (string.IsNullOrEmpty(路径)) return null;
        Transform t = root;
        foreach (string 段 in 路径.Split('/'))
        {
            t = t.Find(段);
            if (t == null) return null;
        }
        return t;
    }

    static void 回填字段(Transform win)
    {
        英雄详情界面 comp = win.GetComponent<英雄详情界面>();
        if (comp == null)
        {
            Debug.LogError("英雄详情界面 组件缺失");
            return;
        }

        foreach (string 行 in File.ReadAllLines(字段表路径))
        {
            if (string.IsNullOrWhiteSpace(行)) continue;
            string[] 段 = 行.Split('|');
            string 字段名 = 段[0].Trim();
            string 路径 = 段.Length > 1 ? 段[1].Trim() : "";
            if (string.IsNullOrEmpty(路径)) continue;

            FieldInfo field = typeof(英雄详情界面).GetField(字段名, BindingFlags.Public | BindingFlags.Instance);
            if (field == null)
            {
                Debug.LogWarning("英雄详情界面 没有字段：" + 字段名);
                continue;
            }

            Transform 节点t = 查(win, 路径);
            if (节点t == null)
            {
                Debug.LogError("英雄详情界面 节点缺失：" + 字段名 + " -> " + 路径);
                continue;
            }

            if (field.FieldType == typeof(GameObject)) field.SetValue(comp, 节点t.gameObject);
            else if (field.FieldType == typeof(Button)) field.SetValue(comp, 节点t.GetComponent<Button>());
            else if (field.FieldType == typeof(Image)) field.SetValue(comp, 节点t.GetComponent<Image>());
            else if (field.FieldType == typeof(TextMeshProUGUI)) field.SetValue(comp, 节点t.GetComponent<TextMeshProUGUI>());
            else Debug.LogWarning("未处理的字段类型：" + field.FieldType.Name + " " + 字段名);
        }

        comp.英雄等级 = 查(win, "详情panel/bg/信息/等级").GetComponent<TextMeshProUGUI>();
        comp.英雄境界 = 查(win, "详情panel/bg/信息/境界/name").GetComponent<TextMeshProUGUI>();
        comp.英雄上阵中 = 查(win, "详情panel/bg/信息/境界/上阵中").GetComponent<TextMeshProUGUI>();
        comp.属性英雄等级 = 查(win, "属性panel/bg/信息/等级").GetComponent<TextMeshProUGUI>();
        comp.法器分类常态 = 取图("法器分类_常态");
        comp.法器分类选中 = 取图("法器分类_选中");
        comp.英雄编队Button = 查(win, "英雄编队按钮").GetComponent<Button>();

        EditorUtility.SetDirty(comp);
    }
}
