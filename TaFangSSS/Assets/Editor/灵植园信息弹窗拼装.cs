using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using static 灵植园界面拼装;

/// <summary>
/// 按「洪荒_三套UI_程序交接」的切图重拼灵植园的三个悬停信息弹窗
/// （肥料 / 种子 / 作物），版式参考美术预览图：圆形品质图框 + 名称 + 类型 +
/// 描述 + 分隔线 + 标签行 + 深绿底栏，高度随内容动态变化。
/// 菜单：工具 / 拼装灵植园信息弹窗
/// </summary>
public static class 灵植园信息弹窗拼装
{
    const string 预制体根 = "Assets/Resources/Prefabs/Window/灵植园/";
    const string 切图目录 = "Assets/Resources/Sprite/灵植园新/信息弹窗";

    static readonly Color32 名称色 = new Color32(30, 60, 49, 255);
    static readonly Color32 类型色 = new Color32(92, 107, 94, 255);
    static readonly Color32 描述色 = new Color32(64, 81, 63, 255);
    static readonly Color32 标签色 = new Color32(49, 68, 53, 255);
    static readonly Color32 数值色 = new Color32(156, 89, 34, 255);
    static readonly Color32 底栏字色 = new Color32(233, 222, 188, 255);

    [MenuItem("工具/拼装灵植园信息弹窗")]
    public static void 生成()
    {
        初始化素材();
        修切图导入();

        建肥料();
        建种子();
        建作物();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("灵植园信息弹窗拼装完成");
    }

    static void 修切图导入()
    {
        foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { 切图目录 }))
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

    #region 卡片骨架

    static GameObject 建卡片(string 名, out Image 图标, out TextMeshProUGUI 名称, out TextMeshProUGUI 类型,
        out TextMeshProUGUI 描述, out RectTransform 分隔线, out RectTransform 行区, out RectTransform 行模板,
        out TextMeshProUGUI tip1, out TextMeshProUGUI tip2)
    {
        const float 宽 = 信息弹窗排版.弹窗宽;

        var 根 = new GameObject(名, typeof(RectTransform));
        var 根rect = (RectTransform)根.transform;
        根rect.anchorMin = new Vector2(0, 1);
        根rect.anchorMax = new Vector2(0, 1);
        根rect.pivot = new Vector2(0, 1);
        根rect.anchoredPosition = Vector2.zero;
        根rect.sizeDelta = new Vector2(宽, 462f);

        // 底框铺满整卡，高度变化时跟着拉伸
        铺满图(根.transform, "框", 取图("信息弹窗", "弹窗底框"));

        // 圆形品质图框 + 物品图标
        贴图("图标框", 根.transform, 取图("信息弹窗", "弹窗圆框"), S(36), S(32), S(112), S(112));
        图标 = 贴图("图标", 根.transform, null, S(42), S(38), S(100), S(100));

        // 名称 / 类型
        名称 = 文字("名称", 根.transform, S(186), S(46), S(430), S(56), S(44), 名称色);
        类型 = 文字("类型", 根.transform, S(190), S(116), S(420), S(36), S(26), 类型色);

        // 描述（多行，自动撑高）
        描述 = 文字("描述", 根.transform, 信息弹窗排版.内容左, 信息弹窗排版.描述顶, 信息弹窗排版.内容宽, S(40), S(26), 描述色);
        描述.enableWordWrapping = true;
        描述.overflowMode = TextOverflowModes.Overflow;
        描述.lineSpacing = 18f;

        // 分隔线
        分隔线 = 贴图("分隔线", 根.transform, 取图("信息弹窗", "弹窗分隔线"), 信息弹窗排版.内容左, S(300), 信息弹窗排版.内容宽, S(2)).rectTransform;

        // 标签行容器 + 行模板（运行时按内容克隆）
        行区 = 节点("行区", 根.transform, 信息弹窗排版.内容左, S(330), 信息弹窗排版.内容宽, 0);
        行模板 = 节点("行模板", 行区, 0, 0, 信息弹窗排版.内容宽, 信息弹窗排版.行最小高);
        铺满图(行模板, "行底", 取图("信息弹窗", "弹窗行底"));
        文字("标签", 行模板, S(26), 0, S(220), 信息弹窗排版.行最小高, S(26), 标签色, TextAlignmentOptions.MidlineLeft);
        var 数值 = 文字("数值", 行模板, S(246), 0, S(300), 信息弹窗排版.行最小高, S(26), 数值色, TextAlignmentOptions.MidlineRight);
        数值.enableWordWrapping = true;
        数值.overflowMode = TextOverflowModes.Overflow;
        行模板.gameObject.SetActive(false);

        // 底栏：贴卡片底部，左右各留一点，高度固定
        var 底栏 = 节点("底栏", 根.transform, 0, 0, 宽, 信息弹窗排版.底栏高);
        底栏.anchorMin = new Vector2(0, 0);
        底栏.anchorMax = new Vector2(1, 0);
        底栏.pivot = new Vector2(0.5f, 0f);
        底栏.anchoredPosition = new Vector2(0, 信息弹窗排版.底栏距底);
        底栏.sizeDelta = new Vector2(-S(20), 信息弹窗排版.底栏高);
        var 底栏图 = 底栏.gameObject.AddComponent<Image>();
        底栏图.sprite = 取图("信息弹窗", "弹窗底栏");
        底栏图.raycastTarget = false;

        float 底栏宽 = 宽 - S(20);
        tip1 = 文字("tip1", 底栏, S(30), 0, S(330), 信息弹窗排版.底栏高, S(24), 底栏字色, TextAlignmentOptions.MidlineLeft);
        tip2 = 文字("tip2", 底栏, 底栏宽 - S(30) - S(330), 0, S(330), 信息弹窗排版.底栏高, S(24), 底栏字色, TextAlignmentOptions.MidlineRight);

        return 根;
    }

    static float S(float 值)
    {
        return 值 * 信息弹窗排版.缩放;
    }

    static Image 铺满图(Transform 父, string 名, Sprite sprite)
    {
        var rt = 铺满(名, 父);
        var img = rt.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.raycastTarget = false;
        return img;
    }

    #endregion

    #region 三个弹窗

    static void 建肥料()
    {
        var 根 = 建卡片("肥料信息弹窗", out var 图标, out var 名称, out var 类型, out var 描述,
            out var 分隔线, out var 行区, out var 行模板, out var tip1, out var tip2);

        var 弹窗 = 根.AddComponent<肥料信息弹窗>();
        弹窗.图标 = 图标;
        弹窗.名称 = 名称;
        弹窗.类型 = 类型;
        弹窗.描述 = 描述;
        弹窗.分隔线 = 分隔线;
        弹窗.行区 = 行区;
        弹窗.行模板 = 行模板;
        弹窗.tip1 = tip1;
        弹窗.tip2 = tip2;

        PrefabUtility.SaveAsPrefabAsset(根, 预制体根 + "肥料信息弹窗.prefab");
        Object.DestroyImmediate(根);
    }

    static void 建种子()
    {
        var 根 = 建卡片("种子信息弹窗", out var 图标, out var 名称, out var 类型, out var 描述,
            out var 分隔线, out var 行区, out var 行模板, out var tip1, out var tip2);

        var 弹窗 = 根.AddComponent<种子信息弹窗>();
        弹窗.图标 = 图标;
        弹窗.名称 = 名称;
        弹窗.类型 = 类型;
        弹窗.描述 = 描述;
        弹窗.分隔线 = 分隔线;
        弹窗.行区 = 行区;
        弹窗.行模板 = 行模板;
        弹窗.tip1 = tip1;
        弹窗.tip2 = tip2;

        PrefabUtility.SaveAsPrefabAsset(根, 预制体根 + "种子信息弹窗.prefab");
        Object.DestroyImmediate(根);
    }

    static void 建作物()
    {
        var 根 = 建卡片("作物信息弹窗", out var 图标, out var 名称, out var 类型, out var 描述,
            out var 分隔线, out var 行区, out var 行模板, out var tip1, out var tip2);

        var 弹窗 = 根.AddComponent<作物信息弹窗>();
        弹窗.图标 = 图标;
        弹窗.名称 = 名称;
        弹窗.类型 = 类型;
        弹窗.描述 = 描述;
        弹窗.分隔线 = 分隔线;
        弹窗.行区 = 行区;
        弹窗.行模板 = 行模板;
        弹窗.tip1 = tip1;
        弹窗.tip2 = tip2;

        PrefabUtility.SaveAsPrefabAsset(根, 预制体根 + "作物信息弹窗.prefab");
        Object.DestroyImmediate(根);
    }

    #endregion
}
