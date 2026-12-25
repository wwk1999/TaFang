using Config;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 按美术终版「领主府_聚贤阁_坊市_储物袋_V06_UI精简拆分」的 layout.json（聚贤阁升级 / 领主府升级 / 灵植园升级 三个窗口）
/// 1:1 拼装领主府界面的建筑panel，并重建 建筑item / 升级材料item 两个条目预制体。
/// 顶部导航保持原有美术不变，只重建 panel 内部。
/// 菜单：工具 / 拼装领主府建筑panel
/// </summary>
public static class 领主府建筑面板拼装
{
    const string 贴图目录 = "Assets/Resources/Sprite/领主府新/";
    const string 字体路径 = "Assets/Art/Font/ttf/演示魁本楷书 SDF.asset";
    const string 预制体目录 = "Assets/Resources/Prefabs/Window/领主府/";
    const string 界面路径 = "Assets/Resources/Prefabs/Window/领主府/领主府界面.prefab";

    static readonly Color32 墨色 = new Color32(27, 48, 45, 255);
    static readonly Color32 数值色 = new Color32(32, 56, 48, 255);
    static readonly Color32 浅金字 = new Color32(255, 242, 214, 255);
    static readonly Color32 浅金小字 = new Color32(215, 188, 131, 255);
    static readonly Color32 表头绿 = new Color32(56, 77, 68, 255);
    static readonly Color32 行标签 = new Color32(25, 61, 55, 255);
    static readonly Color32 暗金标 = new Color32(255, 235, 190, 255);
    static readonly Color32 升级后绿 = new Color32(30, 85, 76, 255);
    static readonly Color32 提升绿 = new Color32(21, 117, 97, 255);
    static readonly Color32 灰提示 = new Color32(110, 118, 104, 255);
    static readonly Color32 印红 = new Color32(155, 73, 47, 255);
    static readonly Color32 按钮字色 = new Color32(255, 244, 215, 255);

    static TMP_FontAsset 字体;

    [MenuItem("工具/拼装领主府建筑panel")]
    public static void 生成()
    {
        AssetDatabase.Refresh();
        设置贴图导入();

        字体 = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(字体路径);
        if (字体 == null) Debug.LogError("找不到 TMP 字体：" + 字体路径);

        生成建筑item();
        生成升级材料item();
        生成界面();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("领主府建筑panel拼装完成");
    }

    #region 基础节点

    static string 中文(int key)
    {
        return 多语言Config.多语言配置[key].简体中文;
    }

    static Sprite 取图(string 名)
    {
        var s = AssetDatabase.LoadAssetAtPath<Sprite>(贴图目录 + 名 + ".png");
        if (s == null) Debug.LogError("缺少切图：" + 名);
        return s;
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

    static RectTransform 图(string 名, Transform 父, string 贴图名, float x, float y, float w, float h)
    {
        return 贴图(名, 父, 取图(贴图名), x, y, w, h);
    }

    static TextMeshProUGUI 文字(string 名, Transform 父, float x, float y, float w, float h, float 字号, Color 色,
        TextAlignmentOptions 对齐 = TextAlignmentOptions.Left, bool 换行 = false)
    {
        var rt = 节点(名, 父, x, y, w, h);
        var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        t.font = 字体;
        t.fontSharedMaterial = 字体.material;
        t.fontSize = 字号;
        t.color = 色;
        t.alignment = 对齐;
        t.enableWordWrapping = 换行;
        t.overflowMode = TextOverflowModes.Overflow;
        t.raycastTarget = false;
        t.text = "";
        return t;
    }

    static void 自适应(TextMeshProUGUI t, float 最小 = 10, float 最大 = 0)
    {
        t.enableAutoSizing = true;
        t.fontSizeMin = 最小;
        t.fontSizeMax = 最大 <= 0 ? t.fontSize : 最大;
        // 自动字号必须配 Ellipsis 才会真的收缩，Overflow 会直接顶出框外
        t.overflowMode = TextOverflowModes.Ellipsis;
    }

    static void 挂多语言(TextMeshProUGUI t, int key)
    {
        t.text = 中文(key);
        var tool = t.gameObject.AddComponent<多语言Tool>();
        tool.多语言Key = key;
        tool.text = t;
    }

    static void 设置贴图导入()
    {
        foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Resources/Sprite/领主府新" }))
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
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

    #endregion

    #region 建筑item

    static void 生成建筑item()
    {
        var root = new GameObject("建筑item", typeof(RectTransform));
        var rt = (RectTransform)root.transform;
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1);
        rt.sizeDelta = new Vector2(341, 115);

        var 底贴图 = 图("底", root.transform, "030_建筑选项_常态_341x115", 0, 0, 341, 115);
        var 底图 = 底贴图.GetComponent<Image>();
        底图.raycastTarget = true;
        var btn = 底贴图.gameObject.AddComponent<Button>();
        btn.targetGraphic = 底图;
        btn.transition = Selectable.Transition.None;

        // 缩略图贴条目左下角，尺寸由脚本按原图设置
        var iconRt = 节点("icon", root.transform, 3, 112 - 72, 154, 118);
        iconRt.anchorMin = new Vector2(0, 0);
        iconRt.anchorMax = new Vector2(0, 0);
        iconRt.pivot = new Vector2(0, 0);
        iconRt.anchoredPosition = new Vector2(3, 3);
        var icon = iconRt.gameObject.AddComponent<Image>();
        icon.raycastTarget = false;

        var 名称 = 文字("名称", root.transform, 171, 27, 90, 29, 29, 浅金字, TextAlignmentOptions.Center);
        自适应(名称, 12, 29);
        var 等级 = 文字("等级", root.transform, 175, 63, 54, 27, 23, 浅金小字, TextAlignmentOptions.Center);
        自适应(等级, 12, 23);

        var comp = root.AddComponent<建筑item>();
        comp.bg = btn;
        comp.icon = icon;
        comp.name = 名称;
        comp.等级 = 等级;

        PrefabUtility.SaveAsPrefabAsset(root, 预制体目录 + "建筑item.prefab");
        Object.DestroyImmediate(root);
    }

    #endregion

    #region 升级材料item

    static void 生成升级材料item()
    {
        var root = new GameObject("升级材料item", typeof(RectTransform));
        var rt = (RectTransform)root.transform;
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1);
        rt.sizeDelta = new Vector2(240, 72);

        var iconRt = 节点("icon", root.transform, 0, 13, 43, 38);
        var icon = iconRt.gameObject.AddComponent<Image>();
        icon.raycastTarget = false;

        var 名称 = 文字("名称", root.transform, 57, 4, 130, 27, 23, 墨色);
        自适应(名称, 12, 23);
        var 数值 = 文字("数值", root.transform, 57, 38, 175, 26, 21, 墨色);

        var comp = root.AddComponent<升级材料item>();
        comp.icon = icon;
        comp.name = 名称;
        comp.countText = 数值;

        PrefabUtility.SaveAsPrefabAsset(root, 预制体目录 + "升级材料item.prefab");
        Object.DestroyImmediate(root);
    }

    #endregion

    #region 界面

    static void 生成界面()
    {
        var root = PrefabUtility.LoadPrefabContents(界面路径);
        try
        {
            var 脚本 = root.GetComponentInChildren<领主府>(true);
            if (脚本 == null) { Debug.LogError("领主府界面里找不到 领主府 组件"); return; }

            var 建筑panel = 找(root.transform, "建筑panel");
            if (建筑panel == null) { Debug.LogError("找不到 建筑panel"); return; }

            // 1) 旧表节点收进 旧升级表 组，其余全部删掉；重复执行时只清掉上次生成的新节点
            var 旧组 = 找(建筑panel, "旧升级表");
            var 首次 = 旧组 == null;
            if (首次) 旧组 = 节点("旧升级表", 建筑panel, 0, 0, 1920, 1080);
            旧组.gameObject.SetActive(false);

            var 新建节点名 = new[]
            {
                "底图", "建筑名", "等级印底", "建筑等级", "info", "icon", "升级表底图",
                "聚贤阁表", "领主府表", "灵植园表", "持有 / 所需", "升级按钮", "字_灵石名", "灵石数量",
                "字_资源名_523", "字_资源名_805", "字_资源名_1088", "字_资源名_1373",
                "数量_583", "数量_865", "数量_1148", "数量_1433",
                "速度行_523", "速度行_805", "速度行_1088", "速度行_1373",
            };
            foreach (var 名 in 新建节点名)
            {
                var 旧节点 = 建筑panel.Find(名);
                while (旧节点 != null)
                {
                    Object.DestroyImmediate(旧节点.gameObject);
                    旧节点 = 建筑panel.Find(名);
                }
            }

            if (首次)
            {
                var 保留名 = new[] { "建筑列表", "升级材料content" };
                for (int i = 建筑panel.childCount - 1; i >= 0; i--)
                {
                    var child = 建筑panel.GetChild(i);
                    if (child == 旧组.transform) continue;
                    if (System.Array.IndexOf(保留名, child.name) >= 0) continue;
                    // 升级效果表那一带的旧节点（y 580~890）留着给其它建筑用，位置不动地塞进旧组
                    var top = -((RectTransform)child).anchoredPosition.y;
                    if (top >= 580 && top <= 890)
                    {
                        child.SetParent(旧组.transform, true);
                        continue;
                    }
                    Object.DestroyImmediate(child.gameObject);
                }
            }

            // 2) 底图（必须排最底层，后建的节点都在它上面）
            图("底图", 建筑panel, "027a_建筑底图_1890x983", 15, 82, 1890, 983).SetAsFirstSibling();

            // 旧节点搬进新组时局部缩放会被乘成 0，统一拉回 1
            for (int i = 0; i < 旧组.childCount; i++)
            {
                var 旧子 = 旧组.GetChild(i);
                if (Mathf.Approximately(旧子.localScale.x, 0)) 旧子.localScale = Vector3.one;
            }

            // 3) 左侧建筑列表
            var 建筑列表 = 找(建筑panel, "建筑列表");
            var 列表rect = (RectTransform)建筑列表;
            列表rect.anchoredPosition = new Vector2(30, -160);
            列表rect.sizeDelta = new Vector2(390, 884);
            var content = 找(建筑列表, "Content");
            var 竖排 = content.GetComponent<VerticalLayoutGroup>();
            if (竖排 == null) 竖排 = content.gameObject.AddComponent<VerticalLayoutGroup>();
            竖排.childAlignment = TextAnchor.UpperLeft;
            竖排.spacing = 11;
            竖排.padding = new RectOffset(10, 0, 4, 0);
            竖排.childControlWidth = false;
            竖排.childControlHeight = false;
            竖排.childForceExpandWidth = false;
            竖排.childForceExpandHeight = false;
            var fitter = content.GetComponent<ContentSizeFitter>();
            if (fitter == null) fitter = content.gameObject.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            ((RectTransform)content).sizeDelta = new Vector2(390, 0);

            // 4) 右上详情区
            var 建筑名 = 文字("建筑名", 建筑panel, 473, 286, 320, 50, 40, 墨色);
            自适应(建筑名, 18, 40);
            图("等级印底", 建筑panel, "041_建筑等级印底_81x38", 652, 298, 81, 38);
            var 建筑等级 = 文字("建筑等级", 建筑panel, 664, 302, 57, 27, 23, new Color32(255, 242, 208, 255),
                TextAlignmentOptions.Center);
            自适应(建筑等级, 10, 23);

            var info = 文字("info", 建筑panel, 473, 365, 560, 82, 25, 墨色, TextAlignmentOptions.TopLeft, true);
            info.lineSpacing = 43;
            info.text = "";

            var iconRt = 节点("icon", 建筑panel, 1268, 223, 455, 347);
            var icon = iconRt.gameObject.AddComponent<Image>();
            icon.raycastTarget = false;

            // 5) 升级表
            var 表底图Rt = 节点("升级表底图", 建筑panel, 461, 587, 1391, 289);
            var 表底图 = 表底图Rt.gameObject.AddComponent<Image>();
            表底图.raycastTarget = false;

            var 聚贤阁表 = 节点("聚贤阁表", 建筑panel, 461, 587, 1391, 289).gameObject;
            var 聚贤阁概率 = new TextMeshProUGUI[16];
            建聚贤阁表(聚贤阁表.transform, 聚贤阁概率, out var 聚贤阁等级文字);

            var 领主府表 = 节点("领主府表", 建筑panel, 461, 587, 1391, 289).gameObject;
            var 领主府概率 = new TextMeshProUGUI[8];
            var 领主府名额 = new TextMeshProUGUI[8];
            建领主府表(领主府表.transform, 领主府概率, 领主府名额, out var 领主府等级文字);

            var 灵植园表 = 节点("灵植园表", 建筑panel, 461, 587, 1391, 289).gameObject;
            var 灵植园数值 = new TextMeshProUGUI[6];
            建灵植园表(灵植园表.transform, 灵植园数值, out var 灵植园等级文字);

            聚贤阁表.SetActive(false);
            领主府表.SetActive(false);
            灵植园表.SetActive(false);

            // 6) 材料栏
            var 材料content = 建筑panel.Find("升级材料content");
            var 材料rect = (RectTransform)材料content;
            材料rect.anchoredPosition = new Vector2(704, -958);
            材料rect.sizeDelta = new Vector2(700, 72);
            var 旧横向 = 材料content.GetComponent<HorizontalLayoutGroup>();
            if (旧横向 != null) Object.DestroyImmediate(旧横向);

            var 持有所需 = 文字("持有 / 所需", 建筑panel, 518, 997, 93, 22, 19, new Color32(88, 103, 89, 255),
                TextAlignmentOptions.Center);
            挂多语言(持有所需, 777);

            var 按钮Rt = 节点("升级按钮", 建筑panel, 1633, 946, 224, 64);
            var 按钮图 = 按钮Rt.gameObject.AddComponent<Image>();
            按钮图.sprite = 取图("046_按钮_金色_224x64");
            按钮图.raycastTarget = true;
            var 按钮 = 按钮Rt.gameObject.AddComponent<Button>();
            按钮.targetGraphic = 按钮图;
            按钮.transition = Selectable.Transition.None;

            var 按钮字 = 文字("字_升级", 按钮Rt, 0, 0, 224, 64, 27, 按钮字色, TextAlignmentOptions.Center);
            ((RectTransform)按钮字.transform).anchorMin = new Vector2(0, 0);
            ((RectTransform)按钮字.transform).anchorMax = new Vector2(1, 1);
            ((RectTransform)按钮字.transform).pivot = new Vector2(0.5f, 0.5f);
            ((RectTransform)按钮字.transform).offsetMin = Vector2.zero;
            ((RectTransform)按钮字.transform).offsetMax = Vector2.zero;
            挂多语言(按钮字, 775);

            var 材料不足 = 文字("材料不足", 按钮Rt, 0, 0, 170, 23, 20, 印红, TextAlignmentOptions.Center);
            自适应(材料不足, 10, 20);
            var 材料不足rt = (RectTransform)材料不足.transform;
            材料不足rt.anchorMin = new Vector2(0.5f, 0.5f);
            材料不足rt.anchorMax = new Vector2(0.5f, 0.5f);
            材料不足rt.pivot = new Vector2(0.5f, 0.5f);
            材料不足rt.anchoredPosition = new Vector2(0, -50);

            // 7) 资源条文字
            资源条(建筑panel, out var 矿石速度, out var 矿石数量, out var 矿石数量rt);
            资源条(建筑panel, out var 玄铁速度, out var 玄铁数量, out var 玄铁数量rt, 805, 865, 890);
            资源条(建筑panel, out var 玉髓速度, out var 玉髓数量, out var 玉髓数量rt, 1088, 1148, 1169);
            资源条(建筑panel, out var 功德速度, out var 功德数量, out var 功德数量rt, 1373, 1433, 1446);

            var 矿石速度rt = (RectTransform)矿石速度.transform.parent;
            var 玄铁速度rt = (RectTransform)玄铁速度.transform.parent;
            var 玉髓速度rt = (RectTransform)玉髓速度.transform.parent;
            var 功德速度rt = (RectTransform)功德速度.transform.parent;

            var 灵石名 = 文字("字_灵石名", 建筑panel, 1690, 126, 46, 27, 23, 墨色, TextAlignmentOptions.Center);
            挂多语言(灵石名, 37);
            var 灵石数量 = 文字("灵石数量", 建筑panel, 1750, 124, 94, 31, 26, 数值色);

            // 8) 重新绑定
            脚本.建筑panel = 建筑panel.gameObject;
            脚本.建筑列表 = content.gameObject;
            脚本.建筑名 = 建筑名;
            脚本.建筑等级 = 建筑等级;
            脚本.icon = icon;
            脚本.info = info;
            脚本.升级材料content = 材料content.gameObject;
            脚本.升级按钮 = 按钮;
            脚本.材料不足 = 材料不足;
            脚本.升级表底图 = 表底图;
            脚本.旧升级表 = 旧组.gameObject;
            脚本.聚贤阁表 = 聚贤阁表;
            脚本.领主府表 = 领主府表;
            脚本.灵植园表 = 灵植园表;
            脚本.聚贤阁概率文字 = 聚贤阁概率;
            脚本.聚贤阁等级文字 = 聚贤阁等级文字;
            脚本.领主府等级文字 = 领主府等级文字;
            脚本.领主府名额文字 = 领主府名额;
            脚本.领主府概率文字 = 领主府概率;
            脚本.灵植园等级文字 = 灵植园等级文字;
            脚本.灵植园数值文字 = 灵植园数值;
            脚本.当前效果content = 找(旧组, "当前效果content").gameObject;
            脚本.升级效果content = 找(旧组, "升级后效果content").gameObject;

            脚本.矿石速度 = 矿石速度;
            脚本.玄铁速度 = 玄铁速度;
            脚本.玉髓速度 = 玉髓速度;
            脚本.功德速度 = 功德速度;
            脚本.矿石数量 = 矿石数量;
            脚本.玄铁数量 = 玄铁数量;
            脚本.玉髓数量 = 玉髓数量;
            脚本.功德数量 = 功德数量;
            脚本.灵石数量 = 灵石数量;
            脚本.矿石RectTransform = 矿石速度rt;
            脚本.玄铁RectTransform = 玄铁速度rt;
            脚本.玉髓RectTransform = 玉髓速度rt;
            脚本.功德RectTransform = 功德速度rt;
            脚本.矿石数量RectTransform = 矿石数量rt;
            脚本.玄铁数量RectTransform = 玄铁数量rt;
            脚本.玉髓数量RectTransform = 玉髓数量rt;
            脚本.功德数量RectTransform = 功德数量rt;

            PrefabUtility.SaveAsPrefabAsset(root, 界面路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    /// <summary>资源条一组：名字 / 数量 / 「+速度 /道年」两行。</summary>
    static void 资源条(Transform 父, out TextMeshProUGUI 速度, out TextMeshProUGUI 数量,
        out RectTransform 数量rect, float 名x = 523, float 数x = 583, float 速x = 523)
    {
        var 名 = 文字("字_资源名", 父, 名x, 111, 54, 27, 23, 墨色, TextAlignmentOptions.Center);
        自适应(名, 10, 23);
        名.name = "字_资源名_" + 名x;
        switch ((int)名x)
        {
            case 523: 挂多语言(名, 40); break;
            case 805: 挂多语言(名, 39); break;
            case 1088: 挂多语言(名, 38); break;
            case 1373: 挂多语言(名, 35); break;
        }

        数量 = 文字("数量_" + 数x, 父, 数x, 109, 110, 31, 26, 数值色);

        var 速度行 = 节点("速度行_" + 速x, 父, 速x, 146, 130, 23);
        var 横向 = 速度行.gameObject.AddComponent<HorizontalLayoutGroup>();
        横向.childAlignment = TextAnchor.MiddleLeft;
        横向.spacing = 4;
        横向.childControlWidth = true;
        横向.childControlHeight = true;
        横向.childForceExpandWidth = false;
        横向.childForceExpandHeight = false;

        速度 = 文字("速度", 速度行, 0, 0, 62, 23, 20, 提升绿);
        速度.enableWordWrapping = false;
        var 道年 = 文字("字_道年", 速度行, 0, 0, 54, 23, 20, 灰提示);
        道年.enableWordWrapping = false;
        挂多语言(道年, 631);

        数量rect = (RectTransform)数量.transform;
    }

    static void 建聚贤阁表(Transform 父, TextMeshProUGUI[] 概率, out TextMeshProUGUI[] 等级文字)
    {
        var 左等级 = 文字("左_聚贤阁等级", 父, 35, 120, 110, 26, 22, 表头绿, TextAlignmentOptions.Center);
        挂多语言(左等级, 780);
        var 右等级 = 文字("右_聚贤阁等级", 父, 744, 120, 110, 26, 22, 表头绿, TextAlignmentOptions.Center);
        挂多语言(右等级, 780);

        var 左品质 = new[] { (219f, 81, "#306487"), (344f, 82, "#764F8A"), (469f, 83, "#98631B"), (595f, 84, "#A53E68") };
        var 右品质 = new[] { (928f, 83, "#98631B"), (1054f, 84, "#A53E68"), (1179f, 85, "#AA3726"), (1304f, 86, "#4D5588") };
        foreach (var (x, key, 色) in 左品质) 品质表头(父, x, key, 色);
        foreach (var (x, key, 色) in 右品质) 品质表头(父, x, key, 色);

        等级文字 = new TextMeshProUGUI[4];
        等级文字[0] = 文字("左当前等级", 父, 41, 179, 57, 26, 22, 墨色, TextAlignmentOptions.Center);
        等级文字[1] = 文字("右当前等级", 父, 751, 179, 56, 26, 22, 墨色, TextAlignmentOptions.Center);
        等级文字[2] = 文字("左升级后等级", 父, 31, 243, 57, 26, 22, new Color32(23, 99, 79, 255), TextAlignmentOptions.Center);
        等级文字[3] = 文字("右升级后等级", 父, 741, 243, 56, 26, 22, new Color32(23, 99, 79, 255), TextAlignmentOptions.Center);
        foreach (var t in 等级文字) 自适应(t, 10, 22);

        var 当前1 = 文字("左当前", 父, 98, 181, 100, 23, 20, 墨色, TextAlignmentOptions.Center);
        挂多语言(当前1, 778);
        var 升级1 = 文字("左升级后", 父, 88, 245, 110, 23, 20, new Color32(23, 99, 79, 255), TextAlignmentOptions.Center);
        挂多语言(升级1, 779);
        var 当前2 = 文字("右当前", 父, 807, 181, 100, 23, 20, 墨色, TextAlignmentOptions.Center);
        挂多语言(当前2, 778);
        var 升级2 = 文字("右升级后", 父, 797, 245, 110, 23, 20, new Color32(23, 99, 79, 255), TextAlignmentOptions.Center);
        挂多语言(升级2, 779);

        var 左列 = new[] { 229f, 341f, 466f, 599f };
        var 右列 = new[] { 925f, 1051f, 1183f, 1314f };
        for (int 行 = 0; 行 < 4; 行++)
        {
            var 列 = 行 < 2 ? 左列 : 右列;
            var y = 行 % 2 == 0 ? 177f : 241f;
            for (int i = 0; i < 4; i++)
            {
                概率[行 * 4 + i] = 文字("概率_" + 行 + "_" + i, 父, 列[i], y, 52, 31, 26, 墨色, TextAlignmentOptions.Center);
            }
        }

        var 提示 = 文字("提示", 父, 1107, 2, 284, 23, 20, 灰提示, TextAlignmentOptions.Center);
        挂多语言(提示, 782);
    }

    static void 建领主府表(Transform 父, TextMeshProUGUI[] 概率, TextMeshProUGUI[] 名额, out TextMeshProUGUI[] 等级文字)
    {
        等级文字 = new TextMeshProUGUI[4];
        等级文字[0] = 文字("左表头_当前", 父, 330, 65, 190, 26, 22, 暗金标, TextAlignmentOptions.Center);
        等级文字[1] = 文字("左表头_升级后", 父, 524, 65, 170, 26, 22, 暗金标, TextAlignmentOptions.Center);
        等级文字[2] = 文字("右当前等级", 父, 751, 179, 56, 26, 22, 墨色, TextAlignmentOptions.Center);
        等级文字[3] = 文字("右升级后等级", 父, 741, 243, 56, 26, 22, new Color32(23, 99, 79, 255), TextAlignmentOptions.Center);
        foreach (var t in 等级文字) 自适应(t, 10, 22);

        // 左表 4 行：最大供奉个数 / 供奉申请个数 / 供奉保留个数 / 每道年供奉申请个数
        var 行y = new[] { 116f, 161f, 207f, 252f };
        var 标签key = new[] { 625, 626, 627, 628 };
        for (int i = 0; i < 4; i++)
        {
            var 标签 = 文字("名额标签" + i, 父, 22, 行y[i], 200, 26, 22, 行标签, TextAlignmentOptions.Center);
            自适应(标签, 10, 22);
            挂多语言(标签, 标签key[i]);
            名额[i] = 文字("名额当前" + i, 父, 362, 行y[i] - 1, 52, 28, 24, 墨色, TextAlignmentOptions.Center);
            名额[4 + i] = 文字("名额升级后" + i, 父, 566, 行y[i] - 3, 52, 30, 25, 升级后绿, TextAlignmentOptions.Center);
        }

        var 右等级 = 文字("右_领主府等级", 父, 744, 120, 110, 26, 22, 表头绿, TextAlignmentOptions.Center);
        挂多语言(右等级, 781);
        var 右品质 = new[] { (928f, 783, "#297361"), (1054f, 784, "#305D91"), (1179f, 785, "#A33D30"), (1304f, 786, "#896119") };
        foreach (var (x, key, 色) in 右品质) 品质表头(父, x, key, 色);

        var 当前 = 文字("右当前", 父, 807, 181, 100, 23, 20, 墨色, TextAlignmentOptions.Center);
        挂多语言(当前, 778);
        var 升级 = 文字("右升级后", 父, 797, 245, 110, 23, 20, new Color32(23, 99, 79, 255), TextAlignmentOptions.Center);
        挂多语言(升级, 779);

        var 右列 = new[] { 925f, 1051f, 1183f, 1314f };
        for (int 行 = 0; 行 < 2; 行++)
        {
            var y = 行 % 2 == 0 ? 177f : 241f;
            for (int i = 0; i < 4; i++)
            {
                概率[行 * 4 + i] = 文字("概率_" + 行 + "_" + i, 父, 右列[i], y, 52, 31, 26, 墨色, TextAlignmentOptions.Center);
            }
        }

        var 提示 = 文字("提示", 父, 1047, 2, 344, 23, 20, 灰提示, TextAlignmentOptions.Center);
        挂多语言(提示, 787);
    }

    static void 建灵植园表(Transform 父, TextMeshProUGUI[] 数值, out TextMeshProUGUI[] 等级文字)
    {
        等级文字 = new TextMeshProUGUI[2];
        等级文字[0] = 文字("当前表头", 父, 682, 64, 150, 27, 23, 暗金标, TextAlignmentOptions.Center);
        等级文字[1] = 文字("升级后表头", 父, 1122, 64, 165, 27, 23, 暗金标, TextAlignmentOptions.Center);
        foreach (var t in 等级文字) 自适应(t, 10, 23);

        var 行y = new[] { 122f, 183f, 244f };
        var 标签key = new[] { 617, 618, 619 };
        for (int i = 0; i < 3; i++)
        {
            var 标签 = 文字("行标签" + i, 父, 38, 行y[i], 300, 28, 24, 行标签, TextAlignmentOptions.Center);
            自适应(标签, 10, 24);
            挂多语言(标签, 标签key[i]);
            数值[i] = 文字("数值当前" + i, 父, 669, 行y[i] - 2, 150, 32, 27, 墨色, TextAlignmentOptions.Center);
            数值[3 + i] = 文字("数值升级后" + i, 父, 1120, 行y[i] - 1, 150, 32, 27, 升级后绿, TextAlignmentOptions.Center);
        }
    }

    static void 品质表头(Transform 父, float x, int key, string 色)
    {
        // 品质名比中文长得多，框给到 110 并居中，英文也放得下
        var t = 文字("品质_" + 中文(key), 父, x - 32, 120, 110, 27, 23, 墨色, TextAlignmentOptions.Center);
        if (ColorUtility.TryParseHtmlString(色, out var c)) t.color = c;
        t.fontStyle = FontStyles.Bold;
        自适应(t, 12, 23);
        挂多语言(t, key);
    }

    static Transform 找(Transform 父, string 名)
    {
        if (父.name == 名) return 父;
        for (int i = 0; i < 父.childCount; i++)
        {
            var r = 找(父.GetChild(i), 名);
            if (r != null) return r;
        }
        return null;
    }

    #endregion
}
