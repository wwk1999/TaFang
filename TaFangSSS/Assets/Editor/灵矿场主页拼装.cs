using System.Collections.Generic;
using System.Text;
using Config;
using Spine.Unity;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 灵矿场主页（洪荒新美术）拼装：按 layout.json 窗口01 的坐标 1:1 重建 Canvas/bg 子树，
/// 并把 灵矿场界面 的字段重新接线。矿工item 同步重建名牌/等级/进度条。
/// </summary>
public static class 灵矿场主页拼装
{
    const string 预制体路径 = "Assets/Resources/Prefabs/Window/灵矿场/灵矿场界面.prefab";
    const string 矿工item路径 = "Assets/Resources/Prefabs/Window/灵矿场/矿工item.prefab";
    const string 切图根 = "Assets/Resources/Sprite/灵矿场新/";
    const string 字体路径 = "Assets/Art/Font/ttf/演示魁本楷书 SDF.asset";
    const string 提亮材质路径 = "Assets/Shaders/UIBrightness.mat";

    static readonly string[] 层目录 =
    {
        "01_黑土浅层", "02_岩石矿层", "03_赤铜矿层", "04_玄铁深层", "05_金玉灵层",
        "06_紫晶幻层", "07_地火熔层", "08_深渊暗层", "09_归墟混元层", "10_太初本源层"
    };

    static TMP_FontAsset 字体;
    static Material 提亮材质;

    public const string 版本 = "v8";

    [MenuItem("工具/灵矿场主页拼装")]
    public static void 菜单执行()
    {
        Debug.Log(执行());
    }

    public static string 执行()
    {
        字体 = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(字体路径);
        提亮材质 = AssetDatabase.LoadAssetAtPath<Material>(提亮材质路径);
        StringBuilder log = new StringBuilder();
        if (字体 == null) log.AppendLine("字体缺失");
        if (提亮材质 == null) log.AppendLine("提亮材质缺失");

        GameObject root = PrefabUtility.LoadPrefabContents(预制体路径);
        try
        {
            Transform canvas = root.transform.GetChild(0);
            Transform bg = canvas.GetChild(0);
            重建主页(root, bg, log);
            PrefabUtility.SaveAsPrefabAsset(root, 预制体路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }

        重建矿工item(log);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        log.AppendLine("完成");
        return log.ToString();
    }

    // ---------------------------------------------------------------- 主页

    static void 重建主页(GameObject root, Transform bg, StringBuilder log)
    {
        List<GameObject> 旧节点 = new List<GameObject>();
        foreach (Transform c in bg) 旧节点.Add(c.gameObject);

        // 底图与矿景
        图(bg, "固定底图", "01_固定底图/0001_固定底图_1920x1080.png", 0, 0, 1920, 1080);
        图(bg, "矿洞衬底", "01_固定底图/0002_矿洞衬底_1920x1080.png", 0, 0, 1920, 1080);

        Transform 背景容器 = 容器(bg, "背景");
        Transform 土层容器 = 容器(bg, "土层");
        GameObject[] 背景组 = new GameObject[10];
        GameObject[] 土层组 = new GameObject[10];
        for (int i = 0; i < 10; i++)
        {
            string 层 = 层目录[i];
            Image 背景 = 图(背景容器, (i + 1).ToString(), "07_矿洞与土层/" + 层 + "/矿洞背景.png", 0, 82, 1920, 510);
            背景.gameObject.SetActive(i == 0);
            背景组[i] = 背景.gameObject;

            Transform 层容器 = 容器(土层容器, (i + 1).ToString());
            图(层容器, "土层_A", "07_矿洞与土层/" + 层 + "/土层_A.png", 0, 592, 1920, 128);
            图(层容器, "土层_B", "07_矿洞与土层/" + 层 + "/土层_B.png", 0, 720, 1920, 128);
            图(层容器, "土层_C", "07_矿洞与土层/" + 层 + "/土层_C.png", 0, 848, 1920, 128);
            层容器.gameObject.SetActive(i == 0);
            土层组[i] = 层容器.gameObject;
        }
        图(bg, "矿洞边缘罩色", "05_面板与条目/0001_矿洞边缘罩色_1920x1080.png", 0, 0, 1920, 1080);

        // 开采信息
        Transform 开采 = 容器(bg, "开采信息");
        图(开采, "开采信息底", "01_固定底图/0003_开采信息底_556x234.png", 30, 91, 556, 234);
        图(开采, "横向分隔线", "02_独立花饰与分隔线/0001_横向分隔线_484x1.png", 66, 169, 484, 1);
        文(开采, "开采信息标题", "开采信息", 70, 128, 103, 26, 25, 色("#F8E5B8"), 345);
        图(开采, "矿层栏", "05_面板与条目/0002_矿层栏_353x56.png", 195, 113, 353, 56);
        图(开采, "左装饰线", "02_独立花饰与分隔线/0002_装饰分隔线_1x23.png", 193, 130, 1, 23);
        Button 上一层 = 按钮(开采, "上一层", 193, 116, 40, 50, null);
        图(上一层.transform, "翻页箭头", "03_按钮与状态/0001_翻页箭头_9x17.png", 16, 17, 9, 17);
        TextMeshProUGUI 当前层数文本 = 文(开采, "当前层数", "第一层", 263, 127, 67, 27, 22, 色("#FFDF9B"), 845);
        TextMeshProUGUI 当前层名文本 = 文(开采, "当前层名", "黑土浅层", 360, 126, 120, 30, 29, 色("#FFDF9B"));
        Button 下一层 = 按钮(开采, "下一层", 510, 116, 40, 50, null);
        图(下一层.transform, "翻页箭头", "03_按钮与状态/0002_翻页箭头_9x17.png", 16, 17, 9, 17);

        文(开采, "开采深度", "开采深度", 70, 180, 84, 26, 21, 色("#EEE5CA"), 843);
        TextMeshProUGUI 当前米文本 = 文(开采, "当前米", "1580", 379, 177, 65, 32, 26, 色("#F7E3B2"));
        TextMeshProUGUI 下一层米数文本 = 文(开采, "下一层米数", "/ 3000 米", 443, 183, 103, 24, 20, 色("#E0DDC9"));
        图(开采, "进度底", "06_进度组件/0001_进度底_476x12.png", 70, 216, 476, 12);
        Image 开采进度 = 图(开采, "进度填充", "06_进度组件/0002_进度填充_256x22.png", 72, 211, 476, 22);
        填充(开采进度, 0.55f);
        文(开采, "当前灵矿", "当前灵矿", 99, 238, 77, 22, 19, 色("#EEE5CA"), 342);
        TextMeshProUGUI 当前灵矿文本 = 文(开采, "当前灵矿名", "黑土", 115, 265, 45, 27, 22, 色("#FFE09B"));
        图(开采, "竖向分隔线1", "02_独立花饰与分隔线/0003_竖向分隔线_1x55.png", 210, 238, 1, 55);
        文(开采, "挖掘速度", "挖掘速度", 259, 238, 77, 22, 19, 色("#EEE5CA"), 343);
        TextMeshProUGUI 挖掘速度文本 = 文(开采, "挖掘速度值", "15624万", 231, 265, 89, 27, 22, 色("#FFE09B"));
        文(开采, "道年1", "/道年", 319, 271, 45, 20, 16, 色("#FFE09B"), 425);
        图(开采, "竖向分隔线2", "02_独立花饰与分隔线/0003_竖向分隔线_1x55.png", 385, 238, 1, 55);
        文(开采, "灵石收益", "灵石收益", 429, 238, 77, 22, 19, 色("#EEE5CA"), 344);
        TextMeshProUGUI 灵石收益文本 = 文(开采, "灵石收益值", "2403亿", 408, 265, 76, 27, 22, 色("#FFE09B"));
        文(开采, "道年2", "/道年", 483, 271, 45, 20, 16, 色("#FFE09B"), 425);

        // 开采队伍（运行时生成矿工item，容器铺满画布，item 按随机 x 站位）
        Transform 矿工 = 容器(bg, "矿工");

        // 底栏
        Transform 底栏 = 容器(bg, "底栏");
        图(底栏, "矿场底栏", "01_固定底图/0004_矿场底栏_1920x104.png", 0, 976, 1920, 104);
        图(底栏, "底栏分隔线", "02_独立花饰与分隔线/0004_横向分隔线_1920x1.png", 0, 976, 1920, 1);

        Button 返回领地 = 按钮(底栏, "返回领地", 65, 1010, 147, 32, null);
        图(返回领地.transform, "返回领地图标", "03_按钮与状态/0015_返回领地图标_26x19.png", 3, 7, 26, 19);
        文(返回领地.transform, "返回领地文字", "返回领地", 39, 3, 108, 26, 26, 色("#FFE3A1"), 350);

        Button 招募 = 底栏按钮(底栏, "招募", 469, 1006, 195, 40, "03_按钮与状态/0016_招募图标_35x30.png", 42, 6, 35, 30, 351);
        图(底栏, "分隔线1", "02_独立花饰与分隔线/0005_装饰分隔线_1x35.png", 663, 1009, 1, 35);
        Button 矿工按钮 = 底栏按钮(底栏, "矿工", 663, 1006, 195, 40, "03_按钮与状态/0017_矿工图标_35x35.png", 42, 3, 35, 35, 352);
        图(底栏, "分隔线2", "02_独立花饰与分隔线/0005_装饰分隔线_1x35.png", 857, 1009, 1, 35);
        Button 矿洞 = 底栏按钮(底栏, "矿洞", 857, 1006, 195, 40, "03_按钮与状态/0018_矿洞图标_37x30.png", 41, 5, 37, 30, 353);
        图(底栏, "分隔线3", "02_独立花饰与分隔线/0005_装饰分隔线_1x35.png", 1051, 1009, 1, 35);
        Button 背包 = 底栏按钮(底栏, "背包", 1051, 1006, 195, 40, "03_按钮与状态/0019_背包图标_31x33.png", 44, 5, 31, 33, 354);
        图(底栏, "分隔线4", "02_独立花饰与分隔线/0005_装饰分隔线_1x35.png", 1245, 1009, 1, 35);
        Button 宝物 = 底栏按钮(底栏, "宝物", 1245, 1006, 195, 40, "03_按钮与状态/0020_宝物图标_37x31.png", 41, 7, 37, 31, 355);

        // 页眉
        Transform 页眉 = 容器(bg, "页眉");
        图(页眉, "页眉底", "01_固定底图/0005_页眉底_1920x82.png", 0, 0, 1920, 82);
        图(页眉, "页眉云纹", "02_独立花饰与分隔线/0006_页眉云纹_534x67.png", 1371, 14, 534, 67);
        图(页眉, "页眉分隔线", "02_独立花饰与分隔线/0007_横向分隔线_1920x1.png", 0, 81, 1920, 1);
        图(页眉, "主标题金菱", "02_独立花饰与分隔线/0008_主标题金菱_34x34.png", 43, 27, 34, 34);
        文(页眉, "标题", "灵矿场", 93, 24, 124, 40, 40, 色("#FCE0A3"), 338);
        Button 矿工人数按钮 = 按钮(页眉, "矿工人数", 1318, 27, 179, 31, null);
        TextMeshProUGUI 矿工人数文本 = 文(矿工人数按钮.transform, "矿工人数文本", "矿工 27 / 31", 0, 1, 148, 29, 24, 色("#FFEDC6"));
        图(页眉, "页眉竖向分隔线", "02_独立花饰与分隔线/0009_竖向分隔线_1x30.png", 1496, 28, 1, 30);
        文(页眉, "灵石标签", "灵石", 1530, 28, 49, 29, 24, 色("#FFEDC6"), 179);
        图(页眉, "灵石图标", "图标/灵石_19x20.png", 1600, 33, 19, 20);
        TextMeshProUGUI 灵石数值文本 = 文(页眉, "灵石数值", "2406京", 1627, 25, 94, 35, 29, 色("#F5D48B"));
        Button 详情 = 按钮(页眉, "详情", 1752, 20, 52, 47, null);
        图(详情.transform, "详情按钮图", "03_按钮与状态/0025_详情按钮_33x33.png", 10, 7, 33, 33);
        文(详情.transform, "详情标识", "i", 0, 0, 52, 47, 25, 色("#F2D899"));
        图(页眉, "详情装饰线", "02_独立花饰与分隔线/0010_装饰分隔线_1x16.png", 1808, 36, 1, 16);
        Button 关闭 = 按钮(页眉, "关闭", 1814, 20, 52, 47, null);
        图(关闭.transform, "关闭按钮图", "03_按钮与状态/0026_关闭按钮_20x20.png", 16, 14, 20, 20);

        图(bg, "界面外框", "02_独立花饰与分隔线/0011_界面外框_1902x1062.png", 9, 9, 1902, 1062);

        // 删除旧节点
        foreach (GameObject 旧 in 旧节点)
        {
            if (旧 != null) Object.DestroyImmediate(旧);
        }

        // 重新接线
        灵矿场界面 组件 = root.GetComponent<灵矿场界面>();
        if (组件 == null)
        {
            log.AppendLine("未找到灵矿场界面组件");
            return;
        }

        SerializedObject so = new SerializedObject(组件);
        void 设(string 字段名, Object 值)
        {
            SerializedProperty p = so.FindProperty(字段名);
            if (p == null) log.AppendLine("缺字段：" + 字段名);
            else p.objectReferenceValue = 值;
        }

        设("矿工content", 矿工.gameObject);
        设("当前层", 当前层名文本);
        设("当前层数", 当前层数文本);
        设("当前米", 当前米文本);
        设("下一层米数", 下一层米数文本);
        设("当前灵矿", 当前灵矿文本);
        设("挖掘速度", 挖掘速度文本);
        设("灵石收益", 灵石收益文本);
        设("开采进度填充", 开采进度);
        设("矿工人数", 矿工人数文本);
        设("上一层Button", 上一层);
        设("下一层Button", 下一层);
        设("灵石Count", 灵石数值文本);
        设("招募Button", 招募);
        设("矿工Button", 矿工按钮);
        设("矿洞Button", 矿洞);
        设("背包Button", 背包);
        设("宝物Button", 宝物);
        设("返回领地Button", 返回领地);
        设("详情Button", 详情);
        设("exitButton", 关闭);

        for (int i = 0; i < 10; i++)
        {
            设("背景" + (i + 1), 背景组[i]);
            设("土层" + (i + 1), 土层组[i]);
        }

        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // ---------------------------------------------------------------- 矿工item

    static void 重建矿工item(StringBuilder log)
    {
        // 每次从备份还原，保证可重复执行
        string 备份 = "D:/TFSSS/backup/灵矿场主页重拼_20261230/矿工item.prefab";
        if (System.IO.File.Exists(备份))
        {
            System.IO.File.Copy(备份, System.IO.Path.GetFullPath(矿工item路径), true);
            AssetDatabase.ImportAsset(矿工item路径, ImportAssetOptions.ForceUpdate);
        }

        GameObject root = PrefabUtility.LoadPrefabContents(矿工item路径);
        try
        {
            RectTransform rt = root.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(242, 257);

            Image 点击图 = root.GetComponent<Image>();
            if (点击图 == null) 点击图 = root.AddComponent<Image>();
            点击图.color = new Color(1, 1, 1, 0);
            点击图.raycastTarget = true;

            Button 点击 = root.GetComponent<Button>();
            if (点击 == null) 点击 = root.AddComponent<Button>();
            点击.transition = Selectable.Transition.None;
            点击.targetGraphic = 点击图;

            if (root.GetComponent<UI提亮>() == null)
            {
                UI提亮 提亮 = root.AddComponent<UI提亮>();
                提亮.提亮材质 = 提亮材质;
            }

            // 清掉旧装饰，只保留 Spine 立绘
            foreach (string 名 in new[] { "name", "进度条", "星级", "脚下投影", "队员名牌", "名字", "等级", "进度底", "进度填充" })
            {
                Transform 旧 = root.transform.Find(名);
                while (旧 != null)
                {
                    Object.DestroyImmediate(旧.gameObject);
                    旧 = root.transform.Find(名);
                }
            }

            // 立绘保持原资源原尺寸，不做缩放

            Image 投影图 = 图(root.transform, "脚下投影", "03_按钮与状态/0003_脚下投影_151x30.png", 43, 228, 151, 30);
            投影图.transform.SetAsFirstSibling();
            图(root.transform, "队员名牌", "03_按钮与状态/0004_队员名牌_218x43.png", 12, 0, 218, 43);
            TextMeshProUGUI 名字文本 = 文(root.transform, "名字", "多宝矿工", 51, 5, 81, 23, 20, 色("#FFF1C9"));
            TextMeshProUGUI 等级文本 = 文(root.transform, "等级", "Lv.109", 140, 7, 51, 21, 18, 色("#F9D78F"));
            图(root.transform, "进度底", "06_进度组件/0003_进度底_145x8.png", 49, 35, 145, 8);
            Image 进度填充图 = 图(root.transform, "进度填充", "06_进度组件/0004_进度填充_111x13.png", 51, 30, 145, 13);
            填充(进度填充图, 0.6f);

            矿工item 组件 = root.GetComponent<矿工item>();
            SerializedObject so = new SerializedObject(组件);
            void 设(string 字段名, Object 值)
            {
                SerializedProperty p = so.FindProperty(字段名);
                if (p == null) log.AppendLine("矿工item缺字段：" + 字段名);
                else p.objectReferenceValue = 值;
            }

            设("进度条", 进度填充图);
            设("name", 名字文本);
            设("Lv", 等级文本);
            设("星级Content", null);
            so.ApplyModifiedPropertiesWithoutUndo();

            PrefabUtility.SaveAsPrefabAsset(root, 矿工item路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    // ---------------------------------------------------------------- 招募组

    const string 招募item路径 = "Assets/Resources/Prefabs/Window/灵矿场/招募item.prefab";
    const string 矿工列表item路径 = "Assets/Resources/Prefabs/Window/灵矿场/矿工列表item.prefab";
    const string 矿工词条item路径 = "Assets/Resources/Prefabs/Window/灵矿场/矿工词条item.prefab";
    const string 招募词条item路径 = "Assets/Resources/Prefabs/Window/灵矿场/矿工招募词条item.prefab";

    [MenuItem("工具/灵矿场招募组拼装")]
    public static void 菜单执行招募()
    {
        Debug.Log(执行招募());
    }

    /// <summary>招募组：矿工招募整页 + 自动招募弹窗 + 招募卡片/阶位/词条 item。</summary>
    public static string 执行招募()
    {
        字体 = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(字体路径);
        提亮材质 = AssetDatabase.LoadAssetAtPath<Material>(提亮材质路径);
        StringBuilder log = new StringBuilder();
        if (字体 == null) log.AppendLine("字体缺失");
        if (提亮材质 == null) log.AppendLine("提亮材质缺失");

        规范切图导入(log);
        if (导入改动 > 0)
        {
            log.AppendLine("切图刚重新导入，为避免引用丢失，请再执行一次");
            return log.ToString();
        }
        重建招募item(log);
        重建矿工列表item(log);
        重建矿工词条item(log);
        重建招募词条item(log);

        GameObject root = PrefabUtility.LoadPrefabContents(预制体路径);
        try
        {
            Transform canvas = root.transform.GetChild(0);
            重建招募页(canvas, log);
            重建招募详情(canvas, log);
            PrefabUtility.SaveAsPrefabAsset(root, 预制体路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        log.AppendLine("完成");
        return log.ToString();
    }

    static int 导入改动;

    static void 规范切图导入(StringBuilder log)
    {
        string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Resources/Sprite/灵矿场新" });
        int 改动 = 0;
        foreach (string guid in guids)
        {
            string 路径 = AssetDatabase.GUIDToAssetPath(guid);
            TextureImporter 导入 = AssetImporter.GetAtPath(路径) as TextureImporter;
            if (导入 == null) continue;
            if (导入.textureType == TextureImporterType.Sprite && !导入.mipmapEnabled
                && Mathf.Approximately(导入.spritePixelsPerUnit, 100f) && 导入.wrapMode == TextureWrapMode.Clamp) continue;
            导入.textureType = TextureImporterType.Sprite;
            导入.spriteImportMode = SpriteImportMode.Single;
            导入.mipmapEnabled = false;
            导入.spritePixelsPerUnit = 100f;
            导入.wrapMode = TextureWrapMode.Clamp;
            导入.filterMode = FilterMode.Bilinear;
            导入.maxTextureSize = 2048;
            导入.SaveAndReimport();
            改动++;
        }
        log.AppendLine("切图导入规范：" + 改动 + " 张");
        导入改动 = 改动;
    }

    static void 重建招募页(Transform canvas, StringBuilder log)
    {
        Transform win = canvas.Find("矿工招募弹窗");
        if (win == null)
        {
            log.AppendLine("缺节点：矿工招募弹窗");
            return;
        }

        RectTransform 根 = win as RectTransform;
        根.anchorMin = Vector2.zero;
        根.anchorMax = Vector2.one;
        根.pivot = new Vector2(0.5f, 0.5f);
        根.offsetMin = Vector2.zero;
        根.offsetMax = Vector2.zero;
        清空(win);

        图(win, "固定底图", "01_固定底图/0001_固定底图_1920x1080.png", 0, 0, 1920, 1080);
        Button 遮罩 = 按钮(win, "mask", 0, 0, 1920, 1080, null);

        // ---------- 页眉
        Transform 页眉 = 容器(win, "页眉");
        图(页眉, "页眉底", "01_固定底图/0005_页眉底_1920x82.png", 0, 0, 1920, 82);
        图(页眉, "页眉云纹", "02_独立花饰与分隔线/0006_页眉云纹_534x67.png", 1371, 14, 534, 67);
        图(页眉, "页眉分隔线", "02_独立花饰与分隔线/0007_横向分隔线_1920x1.png", 0, 81, 1920, 1);
        图(页眉, "主标题金菱", "02_独立花饰与分隔线/0008_主标题金菱_34x34.png", 43, 27, 34, 34);
        文(页眉, "标题", "灵矿场", 93, 24, 124, 40, 40, 色("#FCE0A3"), 338);

        string[] 页签名 = { "开采", "招募", "矿工", "矿洞", "背包", "宝物" };
        float[] 页签x = { 276, 420, 564, 708, 852, 996 };
        string[] 页签图标 = { "0043_开采图标_26x23", "0045_招募图标_25x23", "0046_矿工图标_24x25", "0047_矿洞图标_26x23", "0048_背包图标_22x24", "0049_宝物图标_26x22" };
        float[] 图标x = { 303, 447, 592, 735, 881, 1023 };
        float[] 图标y = { 34, 33, 33, 34, 34, 36 };
        float[] 图标宽 = { 26, 25, 24, 26, 22, 26 };
        float[] 图标高 = { 23, 23, 25, 23, 24, 22 };
        float[] 文字x = { 339, 483, 627, 771, 915, 1059 };
        float[] 文字y = { 32, 30, 32, 32, 32, 32 };
        float[] 文字高 = { 27, 28, 27, 27, 27, 27 };
        int[] 页签Key = { 861, 351, 352, 353, 354, 355 };

        图(页眉, "页签底", "03_按钮与状态/0044_页签_144x85.png", 420, 10, 144, 85);
        Button[] 页签按钮 = new Button[6];
        for (int i = 0; i < 6; i++)
        {
            页签按钮[i] = 按钮(页眉, 页签名[i] + "页签", 页签x[i], 10, 145, 71, null);
            图(页签按钮[i].transform, "图标", "03_按钮与状态/" + 页签图标[i] + ".png",
                图标x[i] - 页签x[i], 图标y[i], 图标宽[i], 图标高[i]);
            文(页签按钮[i].transform, "文字", 页签名[i], 文字x[i] - 页签x[i], 文字y[i], 56, 文字高[i],
                27, 色(i == 1 ? "#FFE3AB" : "#E4E3CD"), 页签Key[i]);
        }

        文(页眉, "灵魂标签", "灵魂", 1546, 28, 49, 29, 24, 色("#FFEDC6"), 36);
        图(页眉, "灵气图标", "图标/灵气_19x20.png", 1616, 33, 19, 20);
        TextMeshProUGUI 灵魂数值 = 文(页眉, "灵魂数值", "145亿", 1643, 25, 78, 35, 29, 色("#F5D48B"));
        Button 详情 = 按钮(页眉, "详情", 1752, 20, 52, 47, null);
        图(详情.transform, "详情按钮图", "03_按钮与状态/0025_详情按钮_33x33.png", 10, 7, 33, 33);
        文(详情.transform, "详情标识", "i", 0, 0, 52, 47, 25, 色("#F2D899"));
        图(页眉, "详情装饰线", "02_独立花饰与分隔线/0010_装饰分隔线_1x16.png", 1808, 36, 1, 16);
        Button 关闭 = 按钮(页眉, "关闭", 1814, 20, 52, 47, null);
        图(关闭.transform, "关闭按钮图", "03_按钮与状态/0026_关闭按钮_20x20.png", 16, 14, 20, 20);

        // ---------- 招募阶位
        Transform 阶位 = 容器(win, "招募阶位");
        图(阶位, "招募阶位底", "01_固定底图/0006_招募阶位底_237x967.png", 22, 93, 237, 967);
        图(阶位, "标题两侧花饰", "02_独立花饰与分隔线/0012_标题两侧花饰_199x11.png", 41, 139, 199, 11);
        文(阶位, "招募阶数", "招募阶数", 82, 130, 117, 28, 28, 色("#FFE8B1"), 862);
        RectTransform 阶数列表 = 节点(阶位, "阶数列表");
        定位(阶数列表, 51, 188, 179, 872);
        VerticalLayoutGroup 阶位排布 = 阶数列表.gameObject.AddComponent<VerticalLayoutGroup>();
        阶位排布.spacing = 11;
        阶位排布.childAlignment = TextAnchor.UpperCenter;
        阶位排布.childControlWidth = false;
        阶位排布.childControlHeight = false;
        阶位排布.childForceExpandWidth = false;
        阶位排布.childForceExpandHeight = false;

        // ---------- 招募顶栏
        Transform 顶栏 = 容器(win, "招募设置");
        图(顶栏, "招募顶栏", "01_固定底图/0007_招募顶栏_1647x111.png", 251, 93, 1647, 111);
        文(顶栏, "标题", "矿工招募", 290, 129, 136, 34, 33, 色("#233F3B"), 358);
        文(顶栏, "矿工标签", "矿工", 487, 133, 67, 27, 22, 色("#233F3B"), 352);
        TextMeshProUGUI 矿工人数 = 文(顶栏, "矿工人数", "27 / 31", 553, 129, 110, 32, 26, 色("#965F26"));
        矿工人数.alignment = TextAlignmentOptions.Left;

        Button 自动招募按钮 = 按钮(顶栏, "自动招募", 691, 120, 156, 52, null);
        图(自动招募按钮.transform, "按钮底", "03_按钮与状态/0031_操作按钮_169x65.png", -6, -3, 169, 65);
        文(自动招募按钮.transform, "文字", "自动招募", 24, 13, 108, 26, 26, 色("#FFEDC6"), 357);

        图(顶栏, "竖分隔线", "02_独立花饰与分隔线/0014_竖分隔线_1x35.png", 916, 129, 1, 35);
        文(顶栏, "自动解雇标签", "自动解雇", 985, 132, 89, 27, 22, 色("#233F3B"), 855);

        string[] 品质名 = { "普通", "稀有", "罕见", "神话", "永恒" };
        int[] 品质Key = { 174, 175, 176, 177, 178 };
        float[] 开关x = { 1135, 1292, 1449, 1606, 1763 };
        string[] 开关图 = { "0032_自动解雇开关_45x23", "0033_自动解雇开关_45x23", "0034_自动解雇开关_45x23", "0034_自动解雇开关_45x23", "0035_自动解雇开关_45x23" };
        Button[] 解雇开关 = new Button[5];
        for (int i = 0; i < 5; i++)
        {
            解雇开关[i] = 按钮(顶栏, "自动解雇" + 品质名[i], 开关x[i], 135, 45, 23, null);
            解雇开关[i].image.sprite = 载图("03_按钮与状态/" + 开关图[i] + ".png");
            解雇开关[i].image.color = Color.white;
            文(顶栏, 品质名[i], 品质名[i], 开关x[i] + 51, 132, 45, 27, 22, 色("#233F3B"), 品质Key[i]);
        }

        // ---------- 招募卡片列表
        RectTransform 列表 = 节点(win, "招募列表");
        定位(列表, 264, 208, 1648, 732);
        HorizontalLayoutGroup 列表排布 = 列表.gameObject.AddComponent<HorizontalLayoutGroup>();
        列表排布.spacing = -13;
        列表排布.childAlignment = TextAnchor.MiddleLeft;
        列表排布.childControlWidth = false;
        列表排布.childControlHeight = false;
        列表排布.childForceExpandWidth = false;
        列表排布.childForceExpandHeight = false;
        列表排布.padding = new RectOffset(0, 0, 0, 0);

        Object 招募源 = AssetDatabase.LoadAssetAtPath<GameObject>(招募item路径);
        招募item[] 卡片 = new 招募item[5];
        for (int i = 0; i < 5; i++)
        {
            GameObject 实例 = (GameObject)PrefabUtility.InstantiatePrefab(招募源, 列表);
            实例.name = "招募item (" + (i + 1) + ")";
            卡片[i] = 实例.GetComponent<招募item>();
        }

        // ---------- 操作底栏
        Transform 底栏 = 容器(win, "操作底栏");
        图(底栏, "操作底栏底", "01_固定底图/0013_操作底栏_1647x111.png", 251, 949, 1647, 111);
        图(底栏, "灵气图标", "图标/灵气_19x20.png", 293, 992, 19, 20);
        TextMeshProUGUI 刷新价格 = 文(底栏, "刷新价格", "100万", 321, 987, 62, 28, 23, 色("#233F3B"));
        Button 刷新按钮 = 按钮(底栏, "刷新", 404, 974, 148, 56, null);
        图(刷新按钮.transform, "按钮底", "03_按钮与状态/0040_操作按钮_161x70.png", -7, -4, 161, 70);
        文(刷新按钮.transform, "文字", "刷新", 47, 15, 54, 26, 26, 色("#FFEDC6"), 359);
        Button 十次 = 按钮(底栏, "招募十次", 1526, 974, 156, 56, null);
        图(十次.transform, "按钮底", "03_按钮与状态/0041_操作按钮_169x70.png", -6, -4, 169, 70);
        文(十次.transform, "文字", "招募十次", 24, 15, 108, 26, 26, 色("#FFEDC6"), 360);
        Button 百次 = 按钮(底栏, "招募百次", 1703, 974, 156, 56, null);
        图(百次.transform, "按钮底", "03_按钮与状态/0042_操作按钮_173x74.png", -8, -6, 173, 74);
        文(百次.transform, "文字", "招募百次", 24, 15, 108, 26, 26, 色("#FFEDC6"), 361);

        图(win, "界面外框", "02_独立花饰与分隔线/0011_界面外框_1902x1062.png", 9, 9, 1902, 1062);

        // ---------- 接线
        矿工招募弹窗 组件 = win.GetComponent<矿工招募弹窗>();
        if (组件 == null)
        {
            log.AppendLine("缺组件：矿工招募弹窗");
            return;
        }

        SerializedObject so = new SerializedObject(组件);
        void 设(string 字段名, Object 值)
        {
            SerializedProperty p = so.FindProperty(字段名);
            if (p == null) log.AppendLine("招募缺字段：" + 字段名);
            else p.objectReferenceValue = 值;
        }

        Transform 详情窗口 = canvas.Find("矿工招募详情弹窗");
        矿工招募详情弹窗 详情组件 = 详情窗口 == null ? null : 详情窗口.GetComponent<矿工招募详情弹窗>();

        设("exitButton", 关闭);
        设("maskButton", 遮罩);
        设("灵魂", 灵魂数值);
        设("阶数列表", 阶数列表.gameObject);
        设("招募列表", 列表.gameObject);
        设("矿工人数", 矿工人数);
        设("自动招募", 自动招募按钮);
        设("矿工招募详情弹窗", 详情组件);
        设("刷新灵魂", 刷新价格);
        设("刷新", 刷新按钮);
        设("招募十次", 十次);
        设("招募百次", 百次);
        for (int i = 0; i < 5; i++) 设("招募item" + (i + 1), 卡片[i]);
        设("自动解雇白", 解雇开关[0]);
        设("自动解雇蓝", 解雇开关[1]);
        设("自动解雇橙", 解雇开关[2]);
        设("自动解雇红", 解雇开关[3]);
        设("自动解雇彩", 解雇开关[4]);
        设("开采页签", 页签按钮[0]);
        设("矿工页签", 页签按钮[2]);
        设("矿洞页签", 页签按钮[3]);
        设("背包页签", 页签按钮[4]);
        设("宝物页签", 页签按钮[5]);
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void 重建招募详情(Transform canvas, StringBuilder log)
    {
        Transform win = canvas.Find("矿工招募详情弹窗");
        if (win == null)
        {
            log.AppendLine("缺节点：矿工招募详情弹窗");
            return;
        }

        Transform 画布 = win.Find("Canvas");
        if (画布 == null)
        {
            log.AppendLine("缺节点：矿工招募详情弹窗/Canvas");
            return;
        }

        RectTransform 根 = 画布 as RectTransform;
        根.anchorMin = Vector2.zero;
        根.anchorMax = Vector2.one;
        根.pivot = new Vector2(0.5f, 0.5f);
        根.offsetMin = Vector2.zero;
        根.offsetMax = Vector2.zero;
        清空(画布);

        // 半透明深色遮罩
        Image 遮罩图 = 图(画布, "mask", "01_固定底图/0014_背景遮罩_1920x1080.png", 0, 0, 1920, 1080);
        Button 遮罩 = 加按钮(遮罩图);

        Transform 弹窗 = 容器(画布, "弹窗");
        图(弹窗, "弹窗底框", "01_固定底图/0015_弹窗底框_1430x962.png", 245, 70, 1430, 962);
        图(弹窗, "弹窗页眉", "01_固定底图/0016_弹窗页眉_1278x82.png", 321, 134, 1278, 82);
        图(弹窗, "页眉分隔线", "02_独立花饰与分隔线/0019_横向分隔线_1278x2.png", 321, 214, 1278, 2);
        图(弹窗, "标题两侧花饰", "02_独立花饰与分隔线/0020_标题两侧花饰_322x11.png", 799, 168, 322, 11);
        文(弹窗, "标题", "自动招募", 892, 157, 136, 34, 33, 色("#FFDE9D"), 357);
        Button 关闭 = 按钮(弹窗, "关闭", 1531, 151, 46, 47, null);
        图(关闭.transform, "关闭按钮图", "03_按钮与状态/0050_关闭按钮_20x20.png", 13, 14, 20, 20);

        // ---------- 矿工品质
        文(弹窗, "矿工品质", "矿工品质", 361, 264, 108, 27, 26, 色("#79512A"), 857);
        string[] 品质名 = { "普通", "稀有", "罕见", "神话", "永恒" };
        int[] 品质Key = { 174, 175, 176, 177, 178 };
        float[] 品质行x = { 521, 731, 942, 1152, 1363 };
        Button[] 品质按钮 = new Button[5];
        for (int i = 0; i < 5; i++)
        {
            Image 行 = 图(弹窗, "品质行" + (i + 1), "03_按钮与状态/0051_复选行_196x54.png", 品质行x[i], 249, 196, 54);
            品质按钮[i] = 按钮(行.transform, "勾选", 14, 13, 27, 27, null);
            品质按钮[i].image.sprite = 载图("03_按钮与状态/0052_勾选方框_27x27.png");
            品质按钮[i].image.color = Color.white;
            文(行.transform, "文字", 品质名[i], 55, 12, 46, 28, 23, 色("#233F3B"), 品质Key[i]);
        }

        图(弹窗, "品质分隔线", "02_独立花饰与分隔线/0021_横向分隔线_1198x1.png", 361, 320, 1198, 1);

        // ---------- 属性下限
        文(弹窗, "属性下限", "属性下限", 361, 440, 108, 27, 26, 色("#79512A"), 858);
        string[] 属性名 = { "挖掘速度", "固定收益", "成长速度", "挖宝速度" };
        int[] 属性Key = { 194, 195, 196, 197 };
        float[] 框x = { 521, 1048, 521, 1048 };
        float[] 框y = { 338, 338, 460, 460 };
        string[] 框图 = { "0014_属性下限框_512x107", "0015_属性下限框_511x107", "0016_属性下限框_512x106", "0017_属性下限框_511x106" };
        string[] 步 = { "-1000", "-100", "-10", "-1", "+1", "+10", "+100", "+1000" };
        float[] 步x = { 10, 62, 114, 166, 299, 351, 403, 455 };
        TextMeshProUGUI[] 数值文本 = new TextMeshProUGUI[4];
        Button[,] 步按钮 = new Button[4, 8];
        for (int i = 0; i < 4; i++)
        {
            Image 框 = 图(弹窗, 属性名[i] + "框", "05_面板与条目/" + 框图[i] + ".png", 框x[i], 框y[i], 512, 107);
            文(框.transform, "标签", 属性名[i], 209, 12, 93, 28, 23, 色("#233F3B"), 属性Key[i]);
            数值文本[i] = 文(框.transform, "数值", "0", 249, 53, 120, 30, 20, 色("#855120"));
            数值文本[i].alignment = TextAlignmentOptions.Left;
            for (int s = 0; s < 8; s++)
            {
                步按钮[i, s] = 按钮(框.transform, 步[s], 步x[s], 52, 48, 39, null);
                步按钮[i, s].image.sprite = 载图("03_按钮与状态/0057_数值加减_47x38.png");
                步按钮[i, s].image.color = Color.white;
                文(步按钮[i, s].transform, "文字", 步[s], -6, 0, 60, 39, 16, 色("#FAEDCC"));
            }
        }

        图(弹窗, "属性分隔线", "02_独立花饰与分隔线/0021_横向分隔线_1198x1.png", 361, 583, 1198, 1);

        // ---------- 最少词条
        文(弹窗, "最少词条", "最少词条", 361, 616, 107, 33, 26, 色("#79512A"), 412);
        图(弹窗, "已选词条栏", "05_面板与条目/0018_已选词条栏_1038x66.png", 521, 600, 1038, 66);
        RectTransform 已选词条 = 节点(弹窗, "已选词条");
        定位(已选词条, 534, 610, 990, 47);
        HorizontalLayoutGroup 词条排布 = 已选词条.gameObject.AddComponent<HorizontalLayoutGroup>();
        词条排布.spacing = 10;
        词条排布.childAlignment = TextAnchor.MiddleLeft;
        词条排布.childControlWidth = false;
        词条排布.childControlHeight = false;
        词条排布.childForceExpandWidth = false;
        词条排布.childForceExpandHeight = false;
        词条排布.padding = new RectOffset(0, 0, 0, 0);

        TextMeshProUGUI 不限词条 = 文(弹窗, "不限词条提示", "不限词条", 547, 619, 88, 27, 22, 色("#566F61"), 860);
        不限词条.alignment = TextAlignmentOptions.Left;

        Button 删除按钮 = 按钮(弹窗, "删除", 1402, 610, 143, 45, null);
        删除按钮.image.sprite = 载图("03_按钮与状态/0059_删除底_149x51.png");
        删除按钮.image.color = Color.white;
        TextMeshProUGUI 删除文字 = 文(删除按钮.transform, "文字", "删除", 46, 9, 51, 28, 23, 色("#FFF0D1"), 419);

        string[] 候选词条 = { "掘速如风", "聚灵纳财", "寻龙觅宝", "悟道通玄" };
        string[] 候选图 = { "0060_候选词条_202x51", "0061_候选词条_201x51", "0062_候选词条_196x45", "0063_候选词条_201x51" };
        float[] 候选x = { 535, 744, 954, 1163 };
        Button[] 候选按钮 = new Button[4];
        for (int i = 0; i < 4; i++)
        {
            候选按钮[i] = 按钮(弹窗, 候选词条[i], 候选x[i], 679, 196, 46, null);
            候选按钮[i].image.sprite = 载图("03_按钮与状态/" + 候选图[i] + ".png");
            候选按钮[i].image.color = Color.white;
            文(候选按钮[i].transform, "文字", 候选词条[i], 46, 9, 101, 28, 23, 色("#FFF2C7"));
        }

        图(弹窗, "词条分隔线", "02_独立花饰与分隔线/0021_横向分隔线_1198x1.png", 361, 741, 1198, 1);

        // ---------- 矿工类型
        文(弹窗, "矿工类型", "矿工类型", 361, 775, 108, 27, 26, 色("#79512A"), 413);
        string[] 类型名 = { "多宝矿工", "秀灵矿工", "守脉矿工", "全脉矿工", "疾行矿工" };
        int[] 类型Key = { 864, 865, 866, 867, 868 };
        float[] 类型行x = { 521, 731, 942, 1152, 1363 };
        Button[] 类型按钮 = new Button[5];
        for (int i = 0; i < 5; i++)
        {
            Image 行 = 图(弹窗, "类型行" + (i + 1), "03_按钮与状态/0051_复选行_196x54.png", 类型行x[i], 759, 196, 54);
            类型按钮[i] = 按钮(行.transform, "勾选", 14, 14, 27, 27, null);
            类型按钮[i].image.sprite = 载图("03_按钮与状态/0052_勾选方框_27x27.png");
            类型按钮[i].image.color = Color.white;
            文(行.transform, "文字", 类型名[i], 55, 12, 93, 28, 23, 色("#233F3B"), 类型Key[i]);
        }

        图(弹窗, "底部分隔线", "02_独立花饰与分隔线/0022_横向分隔线_1278x1.png", 321, 846, 1278, 1);

        Button 重置按钮 = 按钮(弹窗, "重置", 745, 868, 197, 57, null);
        图(重置按钮.transform, "按钮底", "03_按钮与状态/0065_操作按钮_210x70.png", -7, -7, 210, 70);
        文(重置按钮.transform, "文字", "重置", 71, 15, 55, 27, 26, 色("#FFEDC6"), 863);

        Button 保存按钮 = 按钮(弹窗, "保存设置", 978, 868, 197, 57, null);
        图(保存按钮.transform, "按钮底", "03_按钮与状态/0066_操作按钮_214x74.png", -9, -5, 214, 74);
        文(保存按钮.transform, "文字", "保存设置", 44, 15, 109, 27, 26, 色("#FFEDC6"), 859);

        图(弹窗, "界面外框", "02_独立花饰与分隔线/0011_界面外框_1902x1062.png", 9, 9, 1902, 1062);

        // ---------- 接线
        矿工招募详情弹窗 组件 = win.GetComponent<矿工招募详情弹窗>();
        if (组件 == null)
        {
            log.AppendLine("缺组件：矿工招募详情弹窗");
            return;
        }

        SerializedObject so = new SerializedObject(组件);
        void 设(string 字段名, Object 值)
        {
            SerializedProperty p = so.FindProperty(字段名);
            if (p == null) log.AppendLine("招募详情缺字段：" + 字段名);
            else p.objectReferenceValue = 值;
        }

        设("maskButton", 遮罩);
        设("关闭Button", 关闭);
        设("普通品质", 品质按钮[0]);
        设("稀有品质", 品质按钮[1]);
        设("罕见品质", 品质按钮[2]);
        设("神话品质", 品质按钮[3]);
        设("永恒品质", 品质按钮[4]);
        设("挖掘速度Text", 数值文本[0]);
        设("固定收益Text", 数值文本[1]);
        设("成长速度Text", 数值文本[2]);
        设("挖宝速度Text", 数值文本[3]);
        string[] 属性前缀 = { "挖掘速度", "固定收益", "成长速度", "挖宝速度" };
        string[] 步后缀 = { "减1000", "减100", "减10", "减1", "加1", "加10", "加100", "加1000" };
        for (int i = 0; i < 4; i++)
        {
            for (int s = 0; s < 8; s++) 设(属性前缀[i] + 步后缀[s], 步按钮[i, s]);
        }
        设("词条Content", 已选词条.gameObject);
        设("删除Button", 删除按钮);
        设("删除文字", 删除文字);
        设("不限词条提示", 不限词条.gameObject);
        设("挖掘速度词条", 候选按钮[0]);
        设("固定收益词条", 候选按钮[1]);
        设("挖宝速度词条", 候选按钮[2]);
        设("成长速度词条", 候选按钮[3]);
        设("多宝矿工", 类型按钮[0]);
        设("秀灵矿工", 类型按钮[1]);
        设("守脉矿工", 类型按钮[2]);
        设("全脉矿工", 类型按钮[3]);
        设("疾行矿工", 类型按钮[4]);
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void 重建招募item(StringBuilder log)
    {
        GameObject root = PrefabUtility.LoadPrefabContents(招募item路径);
        try
        {
            RectTransform rt = root.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(340, 755);
            清空(root.transform);

            图(root.transform, "矿工卡", "01_固定底图/0008_矿工卡_340x755.png", 0, 0, 340, 755);
            Image 卡头 = 图(root.transform, "卡头", "05_面板与条目/0003_卡头_312x101.png", 14, 10, 312, 101);
            图(root.transform, "卡头分隔线", "02_独立花饰与分隔线/0015_横向分隔线_312x2.png", 14, 109, 312, 2);
            TextMeshProUGUI 类型文本 = 文(root.transform, "类型", "守脉矿工", 101, 25, 137, 34, 33, 色("#FFEDC0"));
            TextMeshProUGUI 标签文本 = 文(root.transform, "标签", "九阶 · 神话", 106, 65, 108, 26, 21, 色("#FFEDC0"));

            Image 头像 = 图(root.transform, "头像", "图标/灵气_19x20.png", 14, 111, 312, 291);
            头像.preserveAspect = true;
            图(root.transform, "立绘底", "05_面板与条目/0004_立绘底_312x70.png", 14, 332, 312, 70);

            string[] 属性名 = { "挖掘速度", "固定收益", "成长速度", "挖宝速度" };
            int[] 属性Key = { 194, 195, 196, 197 };
            float[] 行y = { 408, 450, 492, 534 };
            TextMeshProUGUI[] 属性数值 = new TextMeshProUGUI[4];
            for (int i = 0; i < 4; i++)
            {
                文(root.transform, 属性名[i] + "标签", 属性名[i], 36, 行y[i], 92, 28, 23, 色("#233F3B"), 属性Key[i]);
                属性数值[i] = 文(root.transform, 属性名[i], "0", 120, 行y[i] + 1, 184, 29, 25, 色("#1D544C"));
                属性数值[i].alignment = TextAlignmentOptions.Right;
                图(root.transform, "分隔线" + (i + 1), "02_独立花饰与分隔线/0016_横向分隔线_268x1.png", 36, 行y[i] + 35, 268, 1);
            }

            RectTransform 词条列表 = 节点(root.transform, "词条列表");
            定位(词条列表, 0, 584, 340, 37);
            HorizontalLayoutGroup 词条排布 = 词条列表.gameObject.AddComponent<HorizontalLayoutGroup>();
            词条排布.spacing = 9;
            词条排布.childAlignment = TextAnchor.MiddleCenter;
            词条排布.childControlWidth = false;
            词条排布.childControlHeight = false;
            词条排布.childForceExpandWidth = false;
            词条排布.childForceExpandHeight = false;
            词条排布.padding = new RectOffset(0, 0, 0, 0);

            图(root.transform, "面板", "05_面板与条目/0005_面板_312x85.png", 14, 655, 312, 85);
            图(root.transform, "灵气图标", "图标/灵气_19x20.png", 36, 688, 19, 20);
            TextMeshProUGUI 灵魂文本 = 文(root.transform, "灵魂", "4500万", 64, 684, 71, 27, 22, 色("#233F3B"));
            灵魂文本.alignment = TextAlignmentOptions.Left;

            Button 招募按钮 = 按钮(root.transform, "招募按钮", 192, 671, 117, 52, null);
            图(招募按钮.transform, "按钮底", "03_按钮与状态/0036_操作按钮_134x70.png", -10, -5, 134, 70);
            文(招募按钮.transform, "文字", "招募", 30, 14, 54, 26, 26, 色("#FFEDC6"), 351);

            Transform 已招募节点 = 容器(root.transform, "已招募");
            RectTransform 已招募底 = 节点(已招募节点, "底");
            定位(已招募底, 182, 666, 134, 70);
            Image 已招募图 = 已招募底.gameObject.AddComponent<Image>();
            已招募图.sprite = 载图("03_按钮与状态/0036_操作按钮_134x70.png");
            已招募图.color = new Color(0.72f, 0.72f, 0.72f, 1f);
            已招募图.raycastTarget = false;
            文(已招募底, "文字", "已招募", 40, 22, 54, 26, 24, 色("#FFF0D1"), 856);
            已招募节点.gameObject.SetActive(false);

            招募item 组件 = root.GetComponent<招募item>();
            SerializedObject so = new SerializedObject(组件);
            void 设(string 字段名, Object 值)
            {
                SerializedProperty p = so.FindProperty(字段名);
                if (p == null) log.AppendLine("招募item缺字段：" + 字段名);
                else p.objectReferenceValue = 值;
            }

            设("类型", 类型文本);
            设("标签", 标签文本);
            设("icon", 头像);
            设("bg", 卡头);
            设("挖掘速度", 属性数值[0]);
            设("固定收益", 属性数值[1]);
            设("成长速度", 属性数值[2]);
            设("挖宝速度", 属性数值[3]);
            设("词条列表", 词条列表.gameObject);
            设("灵魂", 灵魂文本);
            设("招募Button", 招募按钮);
            设("已招募", 已招募节点.gameObject);
            so.ApplyModifiedPropertiesWithoutUndo();

            PrefabUtility.SaveAsPrefabAsset(root, 招募item路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    static void 重建矿工列表item(StringBuilder log)
    {
        GameObject root = PrefabUtility.LoadPrefabContents(矿工列表item路径);
        try
        {
            RectTransform rt = root.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(179, 73);
            清空(root.transform);

            RectTransform 底 = 节点(root.transform, "bg");
            定位(底, 0, 0, 179, 73);
            Image 底图 = 底.gameObject.AddComponent<Image>();
            底图.sprite = 载图("03_按钮与状态/0029_阶位页签_179x73.png");
            底图.raycastTarget = true;
            Button 按钮 = 底.gameObject.AddComponent<Button>();
            按钮.transition = Selectable.Transition.None;
            按钮.targetGraphic = 底图;
            UI提亮 提亮 = 底.gameObject.AddComponent<UI提亮>();
            提亮.提亮材质 = 提亮材质;

            TextMeshProUGUI 名 = 文(root.transform, "name", "一阶", 61, 22, 57, 28, 27, 色("#F5E8C7"));

            矿工列表item 组件 = root.GetComponent<矿工列表item>();
            SerializedObject so = new SerializedObject(组件);
            void 设(string 字段名, Object 值)
            {
                SerializedProperty p = so.FindProperty(字段名);
                if (p == null) log.AppendLine("矿工列表item缺字段：" + 字段名);
                else p.objectReferenceValue = 值;
            }

            设("bg", 按钮);
            设("name", 名);
            so.ApplyModifiedPropertiesWithoutUndo();

            PrefabUtility.SaveAsPrefabAsset(root, 矿工列表item路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    static void 重建矿工词条item(StringBuilder log)
    {
        GameObject root = PrefabUtility.LoadPrefabContents(矿工词条item路径);
        try
        {
            RectTransform rt = root.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(104, 37);

            Transform 底 = root.transform.Find("bg");
            if (底 == null)
            {
                log.AppendLine("矿工词条item缺 bg");
                return;
            }

            RectTransform 底rect = 底 as RectTransform;
            底rect.anchorMin = new Vector2(0, 1);
            底rect.anchorMax = new Vector2(0, 1);
            底rect.pivot = new Vector2(0, 1);
            定位(底rect, 0, 0, 104, 37);
            Image 底图 = 底.GetComponent<Image>();
            if (底图 != null) 底图.sprite = 载图("05_面板与条目/0007_词条底_104x37.png");

            Transform 名 = 底.transform.Find("name");
            if (名 == null)
            {
                log.AppendLine("矿工词条item缺 name");
                return;
            }

            RectTransform 名rect = 名 as RectTransform;
            名rect.anchorMin = new Vector2(0, 1);
            名rect.anchorMax = new Vector2(0, 1);
            名rect.pivot = new Vector2(0, 1);
            定位(名rect, 11, 7, 81, 23);
            TextMeshProUGUI 名文本 = 名.GetComponent<TextMeshProUGUI>();
            if (名文本 != null)
            {
                名文本.font = 字体;
                if (字体 != null) 名文本.fontSharedMaterial = 字体.material;
                名文本.fontSize = 20;
                名文本.color = 色("#86511F");
                名文本.alignment = TextAlignmentOptions.Center;
                名文本.enableWordWrapping = false;
            }

            PrefabUtility.SaveAsPrefabAsset(root, 矿工词条item路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    static void 重建招募词条item(StringBuilder log)
    {
        GameObject root = PrefabUtility.LoadPrefabContents(招募词条item路径);
        try
        {
            RectTransform rt = root.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(198, 47);

            Transform 底 = root.transform.Find("bg");
            if (底 == null)
            {
                log.AppendLine("招募词条item缺 bg");
                return;
            }

            RectTransform 底rect = 底 as RectTransform;
            底rect.anchorMin = new Vector2(0, 1);
            底rect.anchorMax = new Vector2(0, 1);
            底rect.pivot = new Vector2(0, 1);
            定位(底rect, 0, 0, 198, 47);
            Image 底图 = 底.GetComponent<Image>();
            if (底图 != null)
            {
                底图.sprite = 载图("03_按钮与状态/0058_已选词条_198x47.png");
                底图.raycastTarget = true;
                底图.color = Color.white;
            }
            Button 按钮 = 底.GetComponent<Button>();
            if (按钮 != null)
            {
                按钮.transition = Selectable.Transition.None;
                按钮.targetGraphic = 底图;
            }
            if (底.GetComponent<UI提亮>() == null)
            {
                UI提亮 提亮 = 底.gameObject.AddComponent<UI提亮>();
                提亮.提亮材质 = 提亮材质;
            }

            // 悬停词条说明浮窗，跟随鼠标
            if (底.GetComponent<矿工招募词条itemImage>() == null)
            {
                矿工招募词条itemImage 悬浮 = 底.gameObject.AddComponent<矿工招募词条itemImage>();
                悬浮.item = root.GetComponent<矿工招募词条item>();
            }

            Transform 名 = 底.transform.Find("name");
            if (名 == null)
            {
                log.AppendLine("招募词条item缺 name");
                return;
            }

            RectTransform 名rect = 名 as RectTransform;
            名rect.anchorMin = new Vector2(0, 1);
            名rect.anchorMax = new Vector2(0, 1);
            名rect.pivot = new Vector2(0, 1);
            定位(名rect, 48, 10, 101, 28);
            TextMeshProUGUI 名文本 = 名.GetComponent<TextMeshProUGUI>();
            if (名文本 != null)
            {
                名文本.font = 字体;
                if (字体 != null) 名文本.fontSharedMaterial = 字体.material;
                名文本.fontSize = 23;
                名文本.color = 色("#FFEBBA");
                名文本.alignment = TextAlignmentOptions.Center;
                名文本.enableWordWrapping = false;
            }

            PrefabUtility.SaveAsPrefabAsset(root, 招募词条item路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    // ---------------------------------------------------------------- 矿工管理组

    const string 矿工管理item路径 = "Assets/Resources/Prefabs/Window/灵矿场/矿工管理item.prefab";
    const string 当前装备item路径 = "Assets/Resources/Prefabs/Window/灵矿场/当前装备item.prefab";
    const string 矿工装备背包item路径 = "Assets/Resources/Prefabs/Window/灵矿场/矿工装备背包item.prefab";

    [MenuItem("工具/灵矿场矿工管理拼装")]
    public static void 菜单执行矿工管理()
    {
        Debug.Log(执行矿工管理());
    }

    /// <summary>矿工管理组：矿工管理整页 + 名册/装备/背包 item。</summary>
    public static string 执行矿工管理()
    {
        字体 = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(字体路径);
        提亮材质 = AssetDatabase.LoadAssetAtPath<Material>(提亮材质路径);
        StringBuilder log = new StringBuilder();
        if (字体 == null) log.AppendLine("字体缺失");
        if (提亮材质 == null) log.AppendLine("提亮材质缺失");

        导入改动 = 0;
        规范切图导入(log);
        规范共享导入(log);
        if (导入改动 > 0)
        {
            log.AppendLine("切图刚重新导入，为避免引用丢失，请再执行一次");
            return log.ToString();
        }

        重建矿工管理item(log);
        重建当前装备item(log);
        重建矿工装备背包item(log);

        GameObject root = PrefabUtility.LoadPrefabContents(预制体路径);
        try
        {
            Transform canvas = root.transform.GetChild(0);
            重建矿工管理页(canvas, log);
            PrefabUtility.SaveAsPrefabAsset(root, 预制体路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        log.AppendLine("完成");
        return log.ToString();
    }

    static readonly string[] 共享切图 =
    {
        "装备格白", "装备格蓝", "装备格橙", "装备格红", "装备格彩", "装备格空",
        "物品底框白", "物品底框蓝", "物品底框橙", "物品底框红", "物品底框彩",
        "物品品质图框白", "物品品质图框蓝", "物品品质图框橙", "物品品质图框红", "物品品质图框彩",
        "物品名称条白", "物品名称条蓝", "物品名称条橙", "物品名称条红", "物品名称条彩",
    };

    static void 规范共享导入(StringBuilder log)
    {
        int 改动 = 0;
        foreach (string 名 in 共享切图)
        {
            string 路径 = "Assets/Resources/Sprite/灵矿场/" + 名 + ".png";
            TextureImporter 导入 = AssetImporter.GetAtPath(路径) as TextureImporter;
            if (导入 == null)
            {
                log.AppendLine("共享切图缺失：" + 名);
                continue;
            }
            if (导入.textureType == TextureImporterType.Sprite && !导入.mipmapEnabled
                && Mathf.Approximately(导入.spritePixelsPerUnit, 100f) && 导入.wrapMode == TextureWrapMode.Clamp) continue;
            导入.textureType = TextureImporterType.Sprite;
            导入.spriteImportMode = SpriteImportMode.Single;
            导入.mipmapEnabled = false;
            导入.spritePixelsPerUnit = 100f;
            导入.wrapMode = TextureWrapMode.Clamp;
            导入.filterMode = FilterMode.Bilinear;
            导入.maxTextureSize = 2048;
            导入.SaveAndReimport();
            改动++;
        }
        log.AppendLine("共享切图导入规范：" + 改动 + " 张");
        导入改动 += 改动;
    }

    static Image 图共享(Transform parent, string name, string 资源名, float x, float y, float w, float h)
    {
        RectTransform rt = 节点(parent, name);
        定位(rt, x, y, w, h);
        Image img = rt.gameObject.AddComponent<Image>();
        img.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/Sprite/灵矿场/" + 资源名 + ".png");
        if (img.sprite == null) Debug.LogError("共享切图缺失：" + 资源名);
        img.raycastTarget = false;
        img.type = Image.Type.Simple;
        return img;
    }

    static void 重建矿工管理页(Transform canvas, StringBuilder log)
    {
        Transform win = canvas.Find("矿工管理弹窗");
        if (win == null)
        {
            log.AppendLine("缺节点：矿工管理弹窗");
            return;
        }

        RectTransform 根 = win as RectTransform;
        根.anchorMin = Vector2.zero;
        根.anchorMax = Vector2.one;
        根.pivot = new Vector2(0.5f, 0.5f);
        根.offsetMin = Vector2.zero;
        根.offsetMax = Vector2.zero;
        清空(win);

        重建改名弹窗(canvas, "矿工改名弹窗", 942, 943, log);

        图(win, "固定底图", "01_固定底图/0001_固定底图_1920x1080.png", 0, 0, 1920, 1080);
        Button 遮罩 = 按钮(win, "mask", 0, 0, 1920, 1080, null);

        // ---------- 页眉导航
        Transform 页眉 = 容器(win, "页眉导航");
        图(页眉, "页眉底", "01_固定底图/0005_页眉底_1920x82.png", 0, 0, 1920, 82);
        图(页眉, "页眉云纹", "02_独立花饰与分隔线/0006_页眉云纹_534x67.png", 1371, 14, 534, 67);
        图(页眉, "页眉分隔线", "02_独立花饰与分隔线/0007_横向分隔线_1920x1.png", 0, 81, 1920, 1);
        图(页眉, "主标题金菱", "02_独立花饰与分隔线/0008_主标题金菱_34x34.png", 43, 27, 34, 34);
        文(页眉, "标题", "灵矿场", 93, 24, 124, 40, 40, 色("#FCE0A3"), 338);

        string[] 页签名 = { "开采", "招募", "矿工", "矿洞", "背包", "宝物" };
        float[] 页签x = { 276, 420, 564, 708, 852, 996 };
        string[] 页签图标 = { "0043_开采图标_26x23", "0076_招募图标_25x23", "0078_矿工图标_24x25", "0047_矿洞图标_26x23", "0048_背包图标_22x24", "0049_宝物图标_26x22" };
        float[] 图标x = { 303, 447, 592, 735, 881, 1023 };
        float[] 图标y = { 34, 35, 31, 34, 34, 36 };
        float[] 图标宽 = { 26, 25, 24, 26, 22, 26 };
        float[] 图标高 = { 23, 23, 25, 23, 24, 22 };
        float[] 文字x = { 339, 483, 627, 771, 915, 1059 };
        float[] 文字y = { 32, 32, 30, 32, 32, 32 };
        float[] 文字高 = { 27, 28, 28, 27, 27, 27 };
        int[] 页签Key = { 861, 351, 352, 353, 354, 355 };

        图(页眉, "页签底", "03_按钮与状态/0077_页签_144x85.png", 564, 10, 144, 85);
        Button[] 页签按钮 = new Button[6];
        for (int i = 0; i < 6; i++)
        {
            页签按钮[i] = 按钮(页眉, 页签名[i] + "页签", 页签x[i], 10, 145, 71, null);
            图(页签按钮[i].transform, "图标", "03_按钮与状态/" + 页签图标[i] + ".png",
                图标x[i] - 页签x[i], 图标y[i], 图标宽[i], 图标高[i]);
            文(页签按钮[i].transform, "文字", 页签名[i], 文字x[i] - 页签x[i], 文字y[i], 56, 文字高[i],
                27, 色(i == 2 ? "#FFE3AB" : "#E4E3CD"), 页签Key[i]);
        }

        文(页眉, "灵气标签", "灵气", 1514, 28, 49, 29, 24, 色("#FFEDC6"), 869);
        图(页眉, "灵气图标", "图标/灵气_19x20.png", 1584, 33, 19, 20);
        TextMeshProUGUI 矿工碎片 = 文(页眉, "矿工碎片", "24388万", 1611, 25, 110, 35, 29, 色("#F5D48B"));
        矿工碎片.alignment = TextAlignmentOptions.Left;
        Button 详情 = 按钮(页眉, "详情", 1752, 20, 52, 47, null);
        图(详情.transform, "详情按钮图", "03_按钮与状态/0025_详情按钮_33x33.png", 10, 7, 33, 33);
        文(详情.transform, "详情标识", "i", 0, 0, 52, 47, 25, 色("#F2D899"));
        图(页眉, "详情装饰线", "02_独立花饰与分隔线/0010_装饰分隔线_1x16.png", 1808, 36, 1, 16);
        Button 关闭 = 按钮(页眉, "关闭", 1814, 20, 52, 47, null);
        图(关闭.transform, "关闭按钮图", "03_按钮与状态/0026_关闭按钮_20x20.png", 16, 14, 20, 20);

        // ---------- 矿工名册
        Transform 名册 = 容器(win, "矿工名册");
        图(名册, "矿工名册底", "01_固定底图/0017_矿工名册底_379x967.png", 22, 93, 379, 967);
        图(名册, "标题两侧花饰", "02_独立花饰与分隔线/0023_标题两侧花饰_225x11.png", 99, 139, 225, 11);
        文(名册, "矿工名册标题", "矿工名册", 149, 129, 125, 30, 30, 色("#FFE8B1"), 363);

        RectTransform 列表区 = 节点(名册, "矿工列表区");
        定位(列表区, 52, 181, 309, 839);
        Image 列表区图 = 列表区.gameObject.AddComponent<Image>();
        列表区图.color = new Color(1, 1, 1, 0);
        列表区图.raycastTarget = true;
        ScrollRect 滚动 = 列表区.gameObject.AddComponent<ScrollRect>();
        滚动.horizontal = false;
        滚动.vertical = true;
        滚动.movementType = ScrollRect.MovementType.Clamped;
        滚动.scrollSensitivity = 30;

        RectTransform 视口 = 节点(列表区, "Viewport");
        视口.anchorMin = Vector2.zero;
        视口.anchorMax = Vector2.one;
        视口.pivot = new Vector2(0, 1);
        视口.offsetMin = Vector2.zero;
        视口.offsetMax = Vector2.zero;
        Image 视口图 = 视口.gameObject.AddComponent<Image>();
        视口图.color = new Color(1, 1, 1, 0);
        视口图.raycastTarget = true;
        视口.gameObject.AddComponent<RectMask2D>();

        RectTransform 矿工列表 = 节点(视口, "矿工列表");
        矿工列表.anchorMin = new Vector2(0, 1);
        矿工列表.anchorMax = new Vector2(1, 1);
        矿工列表.pivot = new Vector2(0, 1);
        矿工列表.anchoredPosition = Vector2.zero;
        矿工列表.sizeDelta = Vector2.zero;
        VerticalLayoutGroup 名册排布 = 矿工列表.gameObject.AddComponent<VerticalLayoutGroup>();
        名册排布.spacing = 13;
        名册排布.childAlignment = TextAnchor.UpperCenter;
        名册排布.childControlWidth = false;
        名册排布.childControlHeight = false;
        名册排布.childForceExpandWidth = false;
        名册排布.childForceExpandHeight = false;
        名册排布.padding = new RectOffset(0, 0, 0, 0);
        ContentSizeFitter 名册适配 = 矿工列表.gameObject.AddComponent<ContentSizeFitter>();
        名册适配.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        滚动.viewport = 视口;
        滚动.content = 矿工列表;

        // ---------- 装备栏
        Transform 装备 = 容器(win, "装备栏");
        图(装备, "装备栏底", "01_固定底图/0018_装备栏底_824x503.png", 393, 93, 824, 503);
        图(装备, "标题两侧花饰", "02_独立花饰与分隔线/0024_标题两侧花饰_310x11.png", 650, 131, 310, 11);
        TextMeshProUGUI 矿工名称 = 文(装备, "矿工名称", "多宝矿工", 743, 121, 124, 30, 30, 色("#233F3B"));
        Image 立绘 = 图(装备, "矿工立绘", "图标/灵气_19x20.png", 722, 173, 165, 394);
        立绘.preserveAspect = true;

        RectTransform 当前装备 = 节点(装备, "当前装备");
        定位(当前装备, 393, 93, 824, 503);
        GridLayoutGroup 装备格 = 当前装备.gameObject.AddComponent<GridLayoutGroup>();
        装备格.cellSize = new Vector2(119, 152);
        装备格.spacing = new Vector2(418, 56);
        装备格.padding = new RectOffset(84, 0, 94, 0);
        装备格.startCorner = GridLayoutGroup.Corner.UpperLeft;
        装备格.startAxis = GridLayoutGroup.Axis.Horizontal;
        装备格.childAlignment = TextAnchor.UpperLeft;

        // ---------- 矿工信息
        Transform 信息 = 容器(win, "矿工信息");
        图(信息, "矿工信息底", "01_固定底图/0019_矿工信息底_691x503.png", 1207, 93, 691, 503);
        图(信息, "标题两侧花饰", "02_独立花饰与分隔线/0025_标题两侧花饰_309x11.png", 1398, 131, 309, 11);
        文(信息, "矿工信息标题", "矿工信息", 1490, 121, 125, 30, 30, 色("#233F3B"), 365);

        RectTransform 信息content = 节点(信息, "矿工信息Content");
        定位(信息content, 1207, 93, 691, 503);

        TextMeshProUGUI 等级 = 文(信息content, "等级", "LV.108", 53, 80, 80, 27, 23, 色("#233F3B"));
        等级.alignment = TextAlignmentOptions.Left;
        图(信息content, "进度底", "06_进度组件/0012_进度底_351x13.png", 136, 88, 351, 13);
        Image 进度填充 = 图(信息content, "进度填充", "06_进度组件/0013_进度填充_84x24.png", 138, 82, 351, 24);
        填充(进度填充, 0.6f);
        TextMeshProUGUI 当前经验 = 文(信息content, "当前经验", "1893万", 499, 83, 58, 22, 18, 色("#233F3B"));
        当前经验.alignment = TextAlignmentOptions.Right;
        文(信息content, "经验斜杠", "/", 557, 83, 12, 22, 18, 色("#233F3B"));
        TextMeshProUGUI 最大经验 = 文(信息content, "最大经验", "8529万", 569, 83, 66, 22, 18, 色("#233F3B"));
        最大经验.alignment = TextAlignmentOptions.Left;

        string[] 属性名 = { "挖掘速度", "固定收益", "成长速度", "挖宝速度" };
        int[] 属性Key = { 194, 195, 196, 197 };
        float[] 属性y = { 127, 172, 217, 262 };
        TextMeshProUGUI[] 属性值 = new TextMeshProUGUI[4];
        for (int i = 0; i < 4; i++)
        {
            图(信息content, "分隔线" + i, "02_独立花饰与分隔线/0026_横向分隔线_585x1.png", 53, 164 + i * 45, 585, 1);
            文(信息content, 属性名[i] + "标签", 属性名[i], 53, 属性y[i], 92, 28, 23, 色("#233F3B"), 属性Key[i]);
            属性值[i] = 文(信息content, 属性名[i], "0", 520, 属性y[i], 118, 29, 25, 色("#1D544C"));
            属性值[i].alignment = TextAlignmentOptions.Right;
        }
        TextMeshProUGUI 挖宝速度 = 属性值[3];

        文(信息content, "特性标签", "特性", 53, 320, 49, 25, 24, 色("#233F3B"), 366);
        RectTransform 特性content = 节点(信息content, "特性content");
        定位(特性content, 121, 314, 560, 37);
        HorizontalLayoutGroup 特性排布 = 特性content.gameObject.AddComponent<HorizontalLayoutGroup>();
        特性排布.spacing = 19;
        特性排布.childAlignment = TextAnchor.MiddleLeft;
        特性排布.childControlWidth = false;
        特性排布.childControlHeight = false;
        特性排布.childForceExpandWidth = false;
        特性排布.childForceExpandHeight = false;
        特性排布.padding = new RectOffset(0, 0, 0, 0);

        图(信息content, "升星灵气", "图标/灵气_19x20.png", 146, 369, 19, 20);
        TextMeshProUGUI 矿工升星碎片 = 文(信息content, "升星碎片", "2400万", 174, 366, 90, 26, 21, 色("#233F3B"));
        矿工升星碎片.alignment = TextAlignmentOptions.Left;
        图(信息content, "解雇灵气", "图标/灵气_19x20.png", 464, 369, 19, 20);
        TextMeshProUGUI 矿工分解碎片 = 文(信息content, "解雇碎片", "80万", 491, 366, 90, 26, 21, 色("#233F3B"));
        矿工分解碎片.alignment = TextAlignmentOptions.Left;

        Button 升星按钮 = 按钮(信息content, "升星", 53, 398, 279, 53, null);
        图(升星按钮.transform, "按钮底", "03_按钮与状态/0070_操作按钮_297x70.png", -9, -5, 297, 70);
        文(升星按钮.transform, "文字", "升星", 112, 13, 55, 27, 26, 色("#FFEDC6"), 367);
        Button 解雇按钮 = 按钮(信息content, "解雇", 359, 398, 279, 53, null);
        图(解雇按钮.transform, "按钮底", "03_按钮与状态/0071_操作按钮_293x66.png", -7, -3, 293, 66);
        文(解雇按钮.transform, "文字", "解雇", 112, 13, 55, 27, 26, 色("#FFEDC6"), 368);

        // ---------- 装备背包
        Transform 背包 = 容器(win, "装备背包");
        图(背包, "装备背包底", "01_固定底图/0020_装备背包底_1505x473.png", 393, 589, 1505, 473);
        图(背包, "横向分隔线", "02_独立花饰与分隔线/0027_横向分隔线_1425x1.png", 433, 660, 1425, 1);
        文(背包, "装备背包标题", "装备背包", 433, 615, 120, 29, 29, 色("#233F3B"), 369);

        string[] 筛选名 = { "全部", "罗盘", "稿子", "衣服", "护手" };
        int[] 筛选Key = { 370, 371, 372, 374, 373 };
        float[] 筛选x = { 1251, 1374, 1497, 1620, 1743 };
        Button[] 筛选按钮 = new Button[5];
        for (int i = 0; i < 5; i++)
        {
            筛选按钮[i] = 按钮(背包, 筛选名[i], 筛选x[i], 602, 115, 55, null);
            // 美术只给了「选中」页签底板，未选中的页签只有文字
            Image 页签底 = 图(筛选按钮[i].transform, "页签底", "03_按钮与状态/0072_页签_115x60.png", 0, -1, 115, 60);
            页签底.gameObject.SetActive(i == 0);
            // 鼠标悬停的预选层：常态全透明，指针移入显示 08_通用交互/预选
            筛选按钮[i].image.sprite = 载图("08_通用交互/预选.png");
            筛选按钮[i].image.color = Color.white;
            筛选按钮[i].image.canvasRenderer.SetAlpha(0f);
            筛选按钮[i].transition = Selectable.Transition.ColorTint;
            筛选按钮[i].colors = new ColorBlock
            {
                normalColor = new Color(1, 1, 1, 0),
                highlightedColor = new Color(1, 1, 1, 1),
                pressedColor = new Color(1, 1, 1, 0.8f),
                selectedColor = new Color(1, 1, 1, 0),
                disabledColor = new Color(1, 1, 1, 0),
                colorMultiplier = 1,
                fadeDuration = 0.08f
            };
            文(筛选按钮[i].transform, "文字", 筛选名[i], 0, 13, 115, 25, 25, 色(i == 0 ? "#835020" : "#233F3B"), 筛选Key[i]);
        }

        RectTransform 背包content = 节点(背包, "背包");
        定位(背包content, 433, 677, 1425, 301);
        GridLayoutGroup 背包格 = 背包content.gameObject.AddComponent<GridLayoutGroup>();
        背包格.cellSize = new Vector2(188, 141);
        背包格.spacing = new Vector2(18, 13);
        背包格.padding = new RectOffset(0, 0, 0, 0);
        背包格.startCorner = GridLayoutGroup.Corner.UpperLeft;
        背包格.startAxis = GridLayoutGroup.Axis.Horizontal;
        背包格.childAlignment = TextAnchor.UpperLeft;

        Button 左翻页 = 按钮(背包, "左翻页", 433, 989, 45, 41, null);
        图(左翻页.transform, "翻页底", "03_按钮与状态/0023_队伍翻页底_45x41.png", 0, 0, 45, 41);
        图(左翻页.transform, "翻页箭头", "03_按钮与状态/0027_翻页箭头_9x17.png", 18, 12, 9, 17);
        Image 左翻页禁用 = 图(左翻页.transform, "禁用", "08_通用交互/禁用蒙层.png", 0, 0, 45, 41);
        左翻页禁用.gameObject.SetActive(false);
        TextMeshProUGUI 页数 = 文(背包, "页数", "1 / 2", 500, 995, 61, 28, 23, 色("#233F3B"));
        Button 右翻页 = 按钮(背包, "右翻页", 569, 989, 45, 41, null);
        图(右翻页.transform, "翻页底", "03_按钮与状态/0023_队伍翻页底_45x41.png", 0, 0, 45, 41);
        图(右翻页.transform, "翻页箭头", "03_按钮与状态/0024_翻页箭头_9x17.png", 18, 12, 9, 17);
        Image 右翻页禁用 = 图(右翻页.transform, "禁用", "08_通用交互/禁用蒙层.png", 0, 0, 45, 41);
        右翻页禁用.gameObject.SetActive(false);

        Button 分解按钮 = 按钮(背包, "分解", 1364, 985, 148, 49, null);
        图(分解按钮.transform, "按钮底", "03_按钮与状态/0073_操作按钮_161x62.png", -6, -3, 161, 62);
        文(分解按钮.transform, "文字", "分解", 47, 11, 54, 27, 26, 色("#FFEDC6"), 78);
        Button 一键卸下 = 按钮(背包, "一键卸下", 1529, 985, 156, 49, null);
        图(一键卸下.transform, "按钮底", "03_按钮与状态/0074_操作按钮_169x62.png", -6, -3, 169, 62);
        文(一键卸下.transform, "文字", "一键卸下", 24, 11, 108, 27, 26, 色("#FFEDC6"), 682);
        Button 一键穿戴 = 按钮(背包, "一键穿戴", 1702, 985, 156, 49, null);
        图(一键穿戴.transform, "按钮底", "03_按钮与状态/0075_操作按钮_173x66.png", -8, -5, 173, 66);
        文(一键穿戴.transform, "文字", "一键穿戴", 24, 11, 108, 27, 26, 色("#FFEDC6"), 681);

        图(win, "界面外框", "02_独立花饰与分隔线/0011_界面外框_1902x1062.png", 9, 9, 1902, 1062);

        // ---------- 接线
        矿工管理弹窗 组件 = win.GetComponent<矿工管理弹窗>();
        if (组件 == null)
        {
            log.AppendLine("缺组件：矿工管理弹窗");
            return;
        }

        SerializedObject so = new SerializedObject(组件);
        void 设(string 字段名, Object 值)
        {
            SerializedProperty p = so.FindProperty(字段名);
            if (p == null) log.AppendLine("矿工管理缺字段：" + 字段名);
            else p.objectReferenceValue = 值;
        }

        设("exitButton", 关闭);
        设("maskButton", 遮罩);
        设("矿工碎片", 矿工碎片);
        设("矿工名称", 矿工名称);
        设("矿工列表", 矿工列表.gameObject);
        设("当前装备", 当前装备.gameObject);
        设("矿工立绘", 立绘);
        设("矿工信息Content", 信息content.gameObject);
        设("等级", 等级);
        设("当前经验", 当前经验);
        设("最大经验", 最大经验);
        设("经验进度条", 进度填充);
        设("挖掘速度", 属性值[0]);
        设("固定收益", 属性值[1]);
        设("成长速度", 属性值[2]);
        设("挖宝速度", 挖宝速度);
        设("特性content", 特性content.gameObject);
        设("升星Button", 升星按钮);
        设("解雇Button", 解雇按钮);
        设("矿工升星碎片", 矿工升星碎片);
        设("矿工分解碎片", 矿工分解碎片);
        设("背包", 背包content.gameObject);
        设("全部Button", 筛选按钮[0]);
        设("罗盘Button", 筛选按钮[1]);
        设("稿子Button", 筛选按钮[2]);
        设("衣服Button", 筛选按钮[3]);
        设("护手Button", 筛选按钮[4]);
        设("左翻页", 左翻页);
        设("右翻页", 右翻页);
        设("页数", 页数);
        设("分解Button", 分解按钮);
        设("一键卸下Button", 一键卸下);
        设("一键穿戴Button", 一键穿戴);
        设("开采页签", 页签按钮[0]);
        设("招募页签", 页签按钮[1]);
        设("矿洞页签", 页签按钮[3]);
        设("背包页签", 页签按钮[4]);
        设("宝物页签", 页签按钮[5]);
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void 重建矿工管理item(StringBuilder log)
    {
        GameObject root = PrefabUtility.LoadPrefabContents(矿工管理item路径);
        try
        {
            RectTransform rt = root.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(309, 129);
            清空(root.transform);

            RectTransform 底 = 节点(root.transform, "bg");
            定位(底, 0, 0, 309, 129);
            Image 底图 = 底.gameObject.AddComponent<Image>();
            底图.sprite = 载图("03_按钮与状态/0069_守脉矿工底_309x129.png");
            底图.raycastTarget = true;
            Button 底按钮 = 底.gameObject.AddComponent<Button>();
            底按钮.transition = Selectable.Transition.None;
            底按钮.targetGraphic = 底图;
            UI提亮 提亮 = 底.gameObject.AddComponent<UI提亮>();
            提亮.提亮材质 = 提亮材质;

            Image 选中图 = 图(底, "选中", "03_按钮与状态/0067_多宝矿工底_309x136.png", -1, -4, 309, 136);
            选中图.gameObject.SetActive(false);

            Image icon = 图(底, "icon", "图标/灵气_19x20.png", 9, 22, 100, 99);
            icon.preserveAspect = true;
            TextMeshProUGUI 名 = 文(底, "name", "多宝矿工", 134, 36, 104, 26, 25, 色("#FFF1C4"));
            TextMeshProUGUI 类型 = 文(底, "类型", "多宝矿工", 134, 36, 104, 26, 25, 色("#FFF1C4"));
            类型.gameObject.SetActive(false);
            TextMeshProUGUI 等级 = 文(底, "等级", "LV.108", 128, 73, 64, 24, 20, 色("#F5E8C7"));
            等级.alignment = TextAlignmentOptions.Left;
            TextMeshProUGUI 阶数 = 文(底, "阶数", "九阶", 195, 73, 60, 24, 20, 色("#F5E8C7"));
            阶数.alignment = TextAlignmentOptions.Left;

            RectTransform 星级 = 节点(底, "星级");
            定位(星级, 0, 118, 309, 32);
            HorizontalLayoutGroup 星排布 = 星级.gameObject.AddComponent<HorizontalLayoutGroup>();
            星排布.spacing = 0;
            星排布.childAlignment = TextAnchor.MiddleCenter;
            星排布.childControlWidth = false;
            星排布.childControlHeight = false;
            星排布.childForceExpandWidth = false;
            星排布.childForceExpandHeight = false;
            星级.gameObject.SetActive(false);

            图(底, "类型图标", "03_按钮与状态/0068_多宝矿工图标_17x16.png", 277, 21, 17, 16);
            Button 改名 = 按钮(底, "改名Button", 134, 30, 104, 40, null);

            矿工管理item 组件 = root.GetComponent<矿工管理item>();
            SerializedObject so = new SerializedObject(组件);
            void 设(string 字段名, Object 值)
            {
                SerializedProperty p = so.FindProperty(字段名);
                if (p == null) log.AppendLine("矿工管理item缺字段：" + 字段名);
                else p.objectReferenceValue = 值;
            }

            设("bg", 底按钮);
            设("icon", icon);
            设("name", 名);
            设("类型", 类型);
            设("阶数", 阶数);
            设("等级", 等级);
            设("星级", 星级.gameObject);
            设("改名Button", 改名);
            设("选中", 选中图.gameObject);
            so.ApplyModifiedPropertiesWithoutUndo();

            PrefabUtility.SaveAsPrefabAsset(root, 矿工管理item路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    static void 重建当前装备item(StringBuilder log)
    {
        GameObject root = PrefabUtility.LoadPrefabContents(当前装备item路径);
        try
        {
            RectTransform rt = root.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(119, 152);
            清空(root.transform);

            RectTransform 框 = 节点(root.transform, "bg");
            定位(框, 0, 0, 119, 119);
            Image bg = 框.gameObject.AddComponent<Image>();
            bg.sprite = 载共享("装备格红");
            bg.raycastTarget = true;

            Image icon = 图(框, "icon", "图标/灵气_19x20.png", 8, 11, 105, 106);
            icon.preserveAspect = true;
            TextMeshProUGUI 阶数 = 文(框, "阶数", "", 0, 0, 2, 2, 1, new Color(1, 1, 1, 0));
            TextMeshProUGUI 名 = 文(root.transform, "name", "罗盘", 0, 125, 119, 27, 21, 色("#3E4F46"));

            当前装备item 组件 = root.GetComponent<当前装备item>();
            SerializedObject so = new SerializedObject(组件);
            void 设(string 字段名, Object 值)
            {
                SerializedProperty p = so.FindProperty(字段名);
                if (p == null) log.AppendLine("当前装备item缺字段：" + 字段名);
                else p.objectReferenceValue = 值;
            }

            设("bg", bg);
            设("icon", icon);
            设("阶数", 阶数);
            设("name", 名);
            so.ApplyModifiedPropertiesWithoutUndo();

            // 悬停显示装备信息浮窗，跟随鼠标
            if (框.GetComponent<当前装备itemImage>() == null)
            {
                当前装备itemImage 悬浮 = 框.gameObject.AddComponent<当前装备itemImage>();
                悬浮.item = 组件;
            }

            PrefabUtility.SaveAsPrefabAsset(root, 当前装备item路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    static void 重建矿工装备背包item(StringBuilder log)
    {
        GameObject root = PrefabUtility.LoadPrefabContents(矿工装备背包item路径);
        try
        {
            RectTransform rt = root.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(188, 141);
            清空(root.transform);

            RectTransform 底 = 节点(root.transform, "bg");
            定位(底, -15, -15, 217, 171);
            Image 底图 = 底.gameObject.AddComponent<Image>();
            底图.sprite = 载共享("物品底框红");
            底图.raycastTarget = true;
            Button 底按钮 = 底.gameObject.AddComponent<Button>();
            底按钮.transition = Selectable.Transition.None;
            底按钮.targetGraphic = 底图;
            UI提亮 提亮 = 底.gameObject.AddComponent<UI提亮>();
            提亮.提亮材质 = 提亮材质;
            矿工装备背包itemImage111 格子图 = 底.gameObject.AddComponent<矿工装备背包itemImage111>();

            Image 品质图框 = 图(底, "品质图框", "04_品质与物品/0013_品质图框_185x106.png", 16, 13, 185, 106);
            Image icon = 图(底, "icon", "图标/灵气_19x20.png", 57, 18, 104, 101);
            icon.preserveAspect = true;
            图(底, "阶数角标", "04_品质与物品/0007_阶数角标_49x24.png", 19, 16, 49, 24);
            TextMeshProUGUI 阶数 = 文(底, "阶数", "九阶", 27, 19, 33, 19, 16, 色("#FFEBAE"));
            Image 名称条 = 图(底, "名称条", "04_品质与物品/0011_物品名称条_186x33.png", 16, 119, 185, 33);
            Image 选中 = 图(底, "选中", "04_品质与物品/0156_选中金框_143x143.png", 0, 0, 217, 171);
            选中.gameObject.SetActive(false);

            RectTransform 佩戴 = 节点(底, "矿工");
            定位(佩戴, 16, 150, 185, 20);
            Image 佩戴底 = 佩戴.gameObject.AddComponent<Image>();
            佩戴底.color = new Color(0, 0, 0, 0);
            佩戴底.raycastTarget = false;
            TextMeshProUGUI 矿工名 = 文(佩戴, "Text (TMP)", "", 0, 0, 185, 20, 17, new Color(1, 1, 1, 0));

            TextMeshProUGUI 名 = 文(root.transform, "name", "太虚定乾坤盘", 36, 112, 115, 23, 19, 色("#FFF4D4"));

            矿工装备背包item 组件 = root.GetComponent<矿工装备背包item>();
            SerializedObject so = new SerializedObject(组件);
            void 设(string 字段名, Object 值)
            {
                SerializedProperty p = so.FindProperty(字段名);
                if (p == null) log.AppendLine("矿工装备背包item缺字段：" + 字段名);
                else p.objectReferenceValue = 值;
            }

            设("bg", 底按钮);
            设("icon", icon);
            设("品质图框", 品质图框);
            设("名称条", 名称条);
            设("阶数", 阶数);
            设("选中", 选中.gameObject);
            设("name", 名);
            设("矿工", 佩戴.gameObject);
            设("矿工名", 矿工名);
            so.ApplyModifiedPropertiesWithoutUndo();

            格子图.item = 组件;
            格子图.enabled = true;

            PrefabUtility.SaveAsPrefabAsset(root, 矿工装备背包item路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    // ---------------------------------------------------------------- 矿洞升级

    const string 升级图标根 = "Assets/Art/新界面/灵矿场_最终交付/11_补充图标与品质框_20261115/01_矿洞升级图标/";

    [MenuItem("工具/灵矿场矿洞拼装")]
    public static void 菜单执行矿洞()
    {
        Debug.Log(执行矿洞());
    }

    /// <summary>矿洞升级整页：5 条升级项 + 页眉导航，全部按 layout 窗口15 坐标 1:1 重建。</summary>
    public static string 执行矿洞()
    {
        字体 = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(字体路径);
        提亮材质 = AssetDatabase.LoadAssetAtPath<Material>(提亮材质路径);
        StringBuilder log = new StringBuilder();
        if (字体 == null) log.AppendLine("字体缺失");
        if (提亮材质 == null) log.AppendLine("提亮材质缺失");

        导入改动 = 0;
        规范切图导入(log);
        if (导入改动 > 0)
        {
            log.AppendLine("切图刚重新导入，为避免引用丢失，请再执行一次");
            return log.ToString();
        }

        GameObject root = PrefabUtility.LoadPrefabContents(预制体路径);
        try
        {
            Transform canvas = root.transform.GetChild(0);
            重建矿洞页(canvas, log);
            PrefabUtility.SaveAsPrefabAsset(root, 预制体路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        log.AppendLine("完成");
        return log.ToString();
    }

    static void 重建矿洞页(Transform canvas, StringBuilder log)
    {
        Transform win = canvas.Find("矿洞弹窗");
        if (win == null)
        {
            log.AppendLine("缺节点：矿洞弹窗");
            return;
        }

        RectTransform 根 = win as RectTransform;
        根.anchorMin = Vector2.zero;
        根.anchorMax = Vector2.one;
        根.pivot = new Vector2(0.5f, 0.5f);
        根.offsetMin = Vector2.zero;
        根.offsetMax = Vector2.zero;
        清空(win);

        图(win, "固定底图", "01_固定底图/0001_固定底图_1920x1080.png", 0, 0, 1920, 1080);
        Button 遮罩 = 按钮(win, "mask", 0, 0, 1920, 1080, null);

        // ---------- 页眉导航
        Transform 页眉 = 容器(win, "页眉导航");
        图(页眉, "页眉底", "01_固定底图/0005_页眉底_1920x82.png", 0, 0, 1920, 82);
        图(页眉, "页眉云纹", "02_独立花饰与分隔线/0006_页眉云纹_534x67.png", 1371, 14, 534, 67);
        图(页眉, "页眉分隔线", "02_独立花饰与分隔线/0007_横向分隔线_1920x1.png", 0, 81, 1920, 1);
        图(页眉, "主标题金菱", "02_独立花饰与分隔线/0008_主标题金菱_34x34.png", 43, 27, 34, 34);
        文(页眉, "标题", "灵矿场", 93, 24, 124, 40, 40, 色("#FCE0A3"), 338);

        string[] 页签名 = { "开采", "招募", "矿工", "矿洞", "背包", "宝物" };
        float[] 页签x = { 276, 420, 564, 708, 852, 996 };
        string[] 页签图标 = { "0043_开采图标_26x23", "0076_招募图标_25x23", "0046_矿工图标_24x25", "0090_矿洞图标_26x23", "0048_背包图标_22x24", "0049_宝物图标_26x22" };
        float[] 图标x = { 303, 447, 592, 735, 881, 1023 };
        float[] 图标y = { 34, 35, 33, 32, 34, 36 };
        float[] 图标宽 = { 26, 25, 24, 26, 22, 26 };
        float[] 图标高 = { 23, 23, 25, 23, 24, 22 };
        float[] 文字x = { 339, 483, 627, 771, 915, 1059 };
        float[] 文字y = { 32, 32, 32, 30, 32, 32 };
        float[] 文字高 = { 27, 27, 27, 28, 27, 27 };
        int[] 页签Key = { 861, 351, 352, 353, 354, 355 };
        const int 高亮页签 = 3;

        图(页眉, "页签底", "03_按钮与状态/0089_页签_144x85.png", 708, 10, 144, 85);
        Button[] 页签按钮 = new Button[6];
        for (int i = 0; i < 6; i++)
        {
            页签按钮[i] = 按钮(页眉, 页签名[i] + "页签", 页签x[i], 10, 145, 71, null);
            图(页签按钮[i].transform, "图标", "03_按钮与状态/" + 页签图标[i] + ".png",
                图标x[i] - 页签x[i], 图标y[i], 图标宽[i], 图标高[i]);
            文(页签按钮[i].transform, "文字", 页签名[i], 文字x[i] - 页签x[i], 文字y[i], 56, 文字高[i],
                27, 色(i == 高亮页签 ? "#FFE3AB" : "#E4E3CD"), 页签Key[i]);
        }

        文(页眉, "灵魂标签", "灵魂", 1546, 28, 49, 29, 24, 色("#FFEDC6"), 36);
        图(页眉, "灵气图标", "图标/灵气_19x20.png", 1616, 33, 19, 20);
        TextMeshProUGUI 灵魂 = 文(页眉, "灵魂数值", "145亿", 1643, 25, 78, 35, 29, 色("#F5D48B"));
        灵魂.alignment = TextAlignmentOptions.Left;
        Button 详情 = 按钮(页眉, "详情", 1752, 20, 52, 47, null);
        图(详情.transform, "详情按钮图", "03_按钮与状态/0025_详情按钮_33x33.png", 10, 7, 33, 33);
        文(详情.transform, "详情标识", "i", 0, 0, 52, 47, 25, 色("#F2D899"));
        图(页眉, "详情装饰线", "02_独立花饰与分隔线/0010_装饰分隔线_1x16.png", 1808, 36, 1, 16);
        Button 关闭 = 按钮(页眉, "关闭", 1814, 20, 52, 47, null);
        图(关闭.transform, "关闭按钮图", "03_按钮与状态/0026_关闭按钮_20x20.png", 16, 14, 20, 20);

        // ---------- 标题
        Transform 标题 = 容器(win, "标题");
        图(标题, "标题底", "01_固定底图/0023_标题底_1876x101.png", 22, 93, 1876, 101);
        图(标题, "标题两侧花饰", "02_独立花饰与分隔线/0020_标题两侧花饰_322x11.png", 799, 136, 322, 11);
        文(标题, "大标题", "矿洞升级", 892, 124, 136, 34, 33, 色("#FFDFA0"), 870);
        文(标题, "副标题", "升级矿洞，提升开采效率", 1610, 127, 231, 26, 21, 色("#D5D9C7"), 871);

        // ---------- 五条升级项
        string[] 条目名 = { "矿工人数上限", "矿工阶数上限", "宝物佩戴上限", "招募刷新概率", "宝箱品质概率" };
        int[] 条目Key = { 384, 385, 386, 387, 388 };
        float[] 条目y = { 182, 355, 528, 702, 875 };
        float[] 条目高 = { 186, 186, 186, 185, 185 };
        string[] 条目底图 =
        {
            "01_固定底图/0024_矿洞升级底_1876x186.png", "01_固定底图/0025_矿洞升级底_1876x186.png",
            "01_固定底图/0026_矿洞升级底_1876x186.png", "01_固定底图/0027_矿洞升级底_1876x185.png",
            "01_固定底图/0028_矿洞升级底_1876x185.png",
        };
        string[] 插画底图 =
        {
            "05_面板与条目/0019_矿洞插画底_333x160.png", "05_面板与条目/0020_矿洞插画底_333x160.png",
            "05_面板与条目/0021_矿洞插画底_333x161.png", "05_面板与条目/0022_矿洞插画底_333x160.png",
            "05_面板与条目/0025_矿洞插画底_333x160.png",
        };
        string[] 按钮底图 =
        {
            "03_按钮与状态/0084_操作按钮_146x70.png", "03_按钮与状态/0085_操作按钮_146x70.png",
            "03_按钮与状态/0086_操作按钮_150x74.png", "03_按钮与状态/0087_操作按钮_146x70.png",
            "03_按钮与状态/0088_操作按钮_150x74.png",
        };

        TextMeshProUGUI[] 等级文本 = new TextMeshProUGUI[5];
        TextMeshProUGUI[] 灵魂文本 = new TextMeshProUGUI[5];
        Image[] 灵魂图标 = new Image[5];
        Button[] 升级按钮 = new Button[5];
        TextMeshProUGUI[] 当前值 = new TextMeshProUGUI[3];
        TextMeshProUGUI[] 升级后值 = new TextMeshProUGUI[3];
        TextMeshProUGUI[] 招募当前 = new TextMeshProUGUI[5];
        TextMeshProUGUI[] 招募升级后 = new TextMeshProUGUI[5];
        TextMeshProUGUI[] 宝箱当前 = new TextMeshProUGUI[3];
        TextMeshProUGUI[] 宝箱升级后 = new TextMeshProUGUI[3];

        for (int i = 0; i < 5; i++)
        {
            RectTransform 条目 = 节点(win, 条目名[i]);
            定位(条目, 22, 条目y[i], 1876, 条目高[i]);

            图(条目, "矿洞升级底", 条目底图[i], 0, 0, 1876, 条目高[i]);
            图(条目, "矿洞插画底", 插画底图[i], 14, 10, 333, 条目高[i] - 25);

            if (i == 0)
            {
                图美术(条目, "原图标", 升级图标根 + "升级图标_矿工人数_768x448.png", 61, 24, 242, 136);
            }
            else if (i == 1)
            {
                图美术(条目, "原图标", 升级图标根 + "升级图标_矿工人数_768x448.png", 69, 23, 226, 135);
            }
            else if (i == 2)
            {
                图共享(条目, "宝物1", "宝物1", 63, 47, 76, 86).preserveAspect = true;
                图共享(条目, "宝物2", "宝物2", 151, 46, 59, 90).preserveAspect = true;
                图共享(条目, "宝箱", "宝箱", 229, 52, 66, 84).preserveAspect = true;
            }
            else if (i == 3)
            {
                图美术(条目, "原图标", 升级图标根 + "升级图标_招募品质概率_768x448.png", 94, 30, 178, 117);
            }
            else
            {
                图美术(条目, "原图标", 升级图标根 + "升级图标_宝箱品质概率_768x448.png", 67, 19, 231, 140);
            }

            文(条目, "名称", 条目名[i], 348, 54, 310, 31, 30, 色("#95642D"), 条目Key[i]);
            等级文本[i] = 文(条目, "等级", "等级 10", 457, 97, 92, 27, 22, 色("#95642D"));

            if (i < 3)
            {
                文(条目, "当前标签", "当前", 834, 50, 43, 26, 21, 色("#587062"), 389);
                当前值[i] = 文(条目, "当前", "31 人", 816, 89, 78, 39, 33, 色("#885B29"));
                图(条目, "箭头", "03_按钮与状态/0083_当前31人升级后31人图标_38x13.png", 1054, 81, 38, 13);
                文(条目, "升级后标签", "升级后", 1258, 50, 64, 26, 21, 色("#587062"), 390);
                升级后值[i] = 文(条目, "升级后", "31 人", 1251, 89, 78, 39, 33, 色("#206B51"));
            }
            else if (i == 3)
            {
                图(条目, "表头面板", "05_面板与条目/0023_面板_761x40.png", 692, 30, 761, 40);
                图(条目, "表头分隔线", "02_独立花饰与分隔线/0030_横向分隔线_761x1.png", 692, 69, 761, 1);
                string[] 品质名 = { "普通", "稀有", "罕见", "神话", "永恒" };
                int[] 品质Key = { 174, 175, 176, 177, 178 };
                float[] 品质x = { 861, 993, 1114, 1241, 1374 };
                float[] 品质宽 = { 31, 32, 43, 43, 31 };
                for (int q = 0; q < 5; q++)
                {
                    文(条目, "表头" + q, 品质名[q], 品质x[q] + (品质宽[q] - 43) * 0.5f, 36, 43, 26, 21,
                        色("#233F3B"), 品质Key[q]);
                }

                图(条目, "当前分隔线", "02_独立花饰与分隔线/0030_横向分隔线_761x1.png", 692, 109, 761, 1);
                文(条目, "当前标签", "当前", 734, 76, 43, 26, 21, 色("#233F3B"), 389);
                for (int q = 0; q < 5; q++)
                {
                    招募当前[q] = 文(条目, "当前" + q, "0%", 品质x[q], 76, 品质宽[q], 26, 21, 色("#233F3B"));
                }

                图(条目, "升级后面板", "05_面板与条目/0024_面板_761x40.png", 692, 110, 761, 40);
                图(条目, "升级后分隔线", "02_独立花饰与分隔线/0030_横向分隔线_761x1.png", 692, 149, 761, 1);
                文(条目, "升级后标签", "升级后", 723, 116, 64, 26, 21, 色("#155C49"), 390);
                for (int q = 0; q < 5; q++)
                {
                    招募升级后[q] = 文(条目, "升级后" + q, "0%", 品质x[q], 116, 品质宽[q], 26, 21, 色("#155C49"));
                }
            }
            else
            {
                图(条目, "表头面板", "05_面板与条目/0023_面板_761x40.png", 692, 30, 761, 40);
                图(条目, "表头分隔线", "02_独立花饰与分隔线/0030_横向分隔线_761x1.png", 692, 69, 761, 1);
                string[] 品质名 = { "普通", "卓越", "至尊" };
                int[] 品质Key = { 397, 398, 399 };
                float[] 品质x = { 956, 1146, 1336 };
                for (int q = 0; q < 3; q++)
                {
                    文(条目, "表头" + q, 品质名[q], 品质x[q], 36, 43, 26, 21, 色("#233F3B"), 品质Key[q]);
                }

                图(条目, "当前分隔线", "02_独立花饰与分隔线/0030_横向分隔线_761x1.png", 692, 109, 761, 1);
                文(条目, "当前标签", "当前", 766, 76, 43, 26, 21, 色("#233F3B"), 389);
                宝箱当前[0] = 文(条目, "当前0", "16%", 956, 76, 43, 26, 21, 色("#233F3B"));
                宝箱当前[1] = 文(条目, "当前1", "80%", 1146, 76, 43, 26, 21, 色("#233F3B"));
                宝箱当前[2] = 文(条目, "当前2", "4%", 1342, 76, 32, 26, 21, 色("#233F3B"));

                图(条目, "升级后面板", "05_面板与条目/0024_面板_761x40.png", 692, 110, 761, 40);
                图(条目, "升级后分隔线", "02_独立花饰与分隔线/0030_横向分隔线_761x1.png", 692, 149, 761, 1);
                文(条目, "升级后标签", "升级后", 755, 116, 64, 26, 21, 色("#155C49"), 390);
                宝箱升级后[0] = 文(条目, "升级后0", "12%", 956, 116, 43, 26, 21, 色("#155C49"));
                宝箱升级后[1] = 文(条目, "升级后1", "82%", 1146, 116, 43, 26, 21, 色("#155C49"));
                宝箱升级后[2] = 文(条目, "升级后2", "6%", 1342, 116, 32, 26, 21, 色("#155C49"));
            }

            图(条目, "竖向分隔线", "02_独立花饰与分隔线/0029_竖向分隔线_1x94.png", 1487, 43, 1, 94);
            灵魂图标[i] = 图(条目, "灵魂图标", "图标/灵气_19x20.png", 1550, 78, 19, 20);
            灵魂文本[i] = 文(条目, "灵魂消耗", "120亿", 1574, 72, 96, 30, 23, 色("#233F3B"));
            灵魂文本[i].alignment = TextAlignmentOptions.Left;

            升级按钮[i] = 按钮(条目, "升级", 1663, 62, 132, 56, null);
            图(升级按钮[i].transform, "按钮底", 按钮底图[i], -7, -4, 148, 72);
            文(升级按钮[i].transform, "文字", "升级", 0, 14, 132, 27, 26, 色("#FFEDC6"), 775);
        }

        图(win, "界面外框", "02_独立花饰与分隔线/0011_界面外框_1902x1062.png", 9, 9, 1902, 1062);

        // ---------- 接线
        矿洞弹窗 组件 = win.GetComponent<矿洞弹窗>();
        if (组件 == null)
        {
            log.AppendLine("缺组件：矿洞弹窗");
            return;
        }

        SerializedObject so = new SerializedObject(组件);
        void 设(string 字段名, Object 值)
        {
            SerializedProperty p = so.FindProperty(字段名);
            if (p == null) log.AppendLine("矿洞缺字段：" + 字段名);
            else p.objectReferenceValue = 值;
        }

        设("ExitButton", 关闭);
        设("maskButton", 遮罩);
        设("灵魂", 灵魂);

        设("矿工人数上限等级", 等级文本[0]);
        设("矿工人数上限当前", 当前值[0]);
        设("矿工人数上限升级后", 升级后值[0]);
        设("矿工人数上限灵魂", 灵魂文本[0]);
        设("矿工人数上限灵魂图标", 灵魂图标[0]);
        设("矿工人数上限升级Button", 升级按钮[0]);

        设("矿工阶数上限等级", 等级文本[1]);
        设("矿工阶数上限当前", 当前值[1]);
        设("矿工阶数上限升级后", 升级后值[1]);
        设("矿工阶数上限灵魂", 灵魂文本[1]);
        设("矿工阶数上限灵魂图标", 灵魂图标[1]);
        设("矿工阶数上限升级Button", 升级按钮[1]);

        设("宝物佩戴上限等级", 等级文本[2]);
        设("宝物佩戴上限当前", 当前值[2]);
        设("宝物佩戴上限升级后", 升级后值[2]);
        设("宝物佩戴上限灵魂", 灵魂文本[2]);
        设("宝物佩戴上限灵魂图标", 灵魂图标[2]);
        设("宝物佩戴上限升级Button", 升级按钮[2]);

        设("招募刷新概率等级", 等级文本[3]);
        设("招募刷新概率当前普通概率", 招募当前[0]);
        设("招募刷新概率当前稀有概率", 招募当前[1]);
        设("招募刷新概率当前罕见概率", 招募当前[2]);
        设("招募刷新概率当前神话概率", 招募当前[3]);
        设("招募刷新概率当前永恒概率", 招募当前[4]);
        设("招募刷新概率升级后普通概率", 招募升级后[0]);
        设("招募刷新概率升级后稀有概率", 招募升级后[1]);
        设("招募刷新概率升级后罕见概率", 招募升级后[2]);
        设("招募刷新概率升级后神话概率", 招募升级后[3]);
        设("招募刷新概率升级后永恒概率", 招募升级后[4]);
        设("招募刷新概率灵魂", 灵魂文本[3]);
        设("招募刷新概率灵魂图标", 灵魂图标[3]);
        设("招募刷新概率升级Button", 升级按钮[3]);

        设("宝箱品质概率等级", 等级文本[4]);
        设("宝箱品质概率当前普通概率", 宝箱当前[0]);
        设("宝箱品质概率当前卓越概率", 宝箱当前[1]);
        设("宝箱品质概率当前至尊概率", 宝箱当前[2]);
        设("宝箱品质概率升级后普通概率", 宝箱升级后[0]);
        设("宝箱品质概率升级后卓越概率", 宝箱升级后[1]);
        设("宝箱品质概率升级后至尊概率", 宝箱升级后[2]);
        设("宝箱品质概率灵魂", 灵魂文本[4]);
        设("宝箱品质概率灵魂图标", 灵魂图标[4]);
        设("宝箱品质概率升级Button", 升级按钮[4]);

        设("开采页签", 页签按钮[0]);
        设("招募页签", 页签按钮[1]);
        设("矿工页签", 页签按钮[2]);
        设("背包页签", 页签按钮[4]);
        设("宝物页签", 页签按钮[5]);
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // ---------------------------------------------------------------- 装备背包

    const string 格子预制体根 = "Assets/Resources/Prefabs/Window/灵矿场/";
    [MenuItem("工具/灵矿场背包拼装")]
    public static void 菜单执行背包()
    {
        Debug.Log(执行背包());
    }

    /// <summary>装备背包整页（窗口15 背包 + 窗口16 筛选下拉）：重建 矿工背包弹窗，并重建 4 个背包格子与 2 个下拉 item。</summary>
    public static string 执行背包()
    {
        字体 = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(字体路径);
        提亮材质 = AssetDatabase.LoadAssetAtPath<Material>(提亮材质路径);
        StringBuilder log = new StringBuilder();
        if (字体 == null) log.AppendLine("字体缺失");
        if (提亮材质 == null) log.AppendLine("提亮材质缺失");

        导入改动 = 0;
        规范切图导入(log);
        规范共享导入(log);
        if (导入改动 > 0)
        {
            log.AppendLine("切图刚重新导入，为避免引用丢失，请再执行一次");
            return log.ToString();
        }

        重建背包格子(log);
        重建下拉item(log);

        GameObject root = PrefabUtility.LoadPrefabContents(预制体路径);
        try
        {
            Transform canvas = root.transform.GetChild(0);
            重建背包页(canvas, log);
            PrefabUtility.SaveAsPrefabAsset(root, 预制体路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        log.AppendLine("完成");
        return log.ToString();
    }

    [MenuItem("工具/灵矿场背包截图")]
    public static void 菜单截图背包()
    {
        Debug.Log(截图背包("D:/TFSSS"));
    }

    /// <summary>背包页对照截图：默认（装备页）与阶数下拉展开两张。</summary>
    public static string 截图背包(string 输出目录)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(预制体路径);
        GameObject go = Object.Instantiate(prefab);
        Transform canvas = go.transform.GetChild(0);
        foreach (Transform c in canvas) c.gameObject.SetActive(c.name == "矿工背包弹窗");
        Transform win = canvas.Find("矿工背包弹窗");
        win.gameObject.SetActive(true);

        Sprite 取框(string q) => AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/Sprite/灵矿场/物品品质图框" + q + ".png");
        Sprite 取条(string q) => AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/Sprite/灵矿场/物品名称条" + q + ".png");
        Sprite[] 稿子 = Resources.LoadAll<Sprite>("Sprite/灵矿场/矿工装备/稿子");
        Sprite[] 衣服 = Resources.LoadAll<Sprite>("Sprite/灵矿场/矿工装备/衣服");
        Sprite[] 护手 = Resources.LoadAll<Sprite>("Sprite/灵矿场/矿工装备/护手");
        Sprite[] 罗盘 = Resources.LoadAll<Sprite>("Sprite/灵矿场/矿工装备/罗盘");

        Transform 列表 = win.Find("背包列表");
        列表.Find("件数").GetComponent<TextMeshProUGUI>().text = "18 件";
        win.Find("页眉导航/灵石数值").GetComponent<TextMeshProUGUI>().text = "2406京";

        GameObject 格子prefab = AssetDatabase.LoadAssetAtPath<GameObject>(格子预制体根 + "矿工装备Grid.prefab");
        string[] 名 = { "太虚定乾坤盘", "紫霄灵甲", "紫霄通天盘", "太虚道袍", "太虚开天镐", "太虚缚龙护手" };
        string[] 品 = { "彩", "蓝", "红", "蓝", "红", "彩" };
        int[] 阶 = { 9, 8, 9, 9, 9, 9 };
        Sprite[][] 图标 = { 罗盘, 衣服, 罗盘, 衣服, 稿子, 护手 };
        Transform 背包 = 列表.Find("背包");
        for (int i = 0; i < 18; i++)
        {
            GameObject 格 = Object.Instantiate(格子prefab, 背包);
            int k = i % 6;
            格.transform.Find("icon").GetComponent<Image>().sprite = 图标[k][Mathf.Clamp(阶[k] - 1, 0, 9)];
            格.transform.Find("品质图框").GetComponent<Image>().sprite = 取框(品[k]);
            格.transform.Find("名称条").GetComponent<Image>().sprite = 取条(品[k]);
            格.transform.Find("阶数").GetComponent<TextMeshProUGUI>().text = 多语言Config.Get多语言阶数(阶[k]);
            格.transform.Find("name").GetComponent<TextMeshProUGUI>().text = 名[k];
            格.transform.Find("选中").gameObject.SetActive(i == 0);
        }

        Transform 详情 = win.Find("右panel");
        详情.Find("icon").GetComponent<Image>().sprite = 罗盘[8];
        详情.Find("name").GetComponent<TextMeshProUGUI>().text = "太虚定乾坤盘";
        详情.Find("标签").GetComponent<TextMeshProUGUI>().text = "装备　·　罗盘";
        详情.Find("品质值").GetComponent<TextMeshProUGUI>().text = "荒品";
        详情.Find("阶数值").GetComponent<TextMeshProUGUI>().text = "九阶";
        详情.Find("矿洞值").GetComponent<TextMeshProUGUI>().text = "1";
        详情.Find("灵矿分解Button").gameObject.SetActive(false);

        void 置层(Transform t)
        {
            t.gameObject.layer = 5;
            foreach (Transform c in t) 置层(c);
        }
        置层(go.transform);

        GameObject 相机节点 = new GameObject("背包截图相机", typeof(Camera));
        Camera 相机 = 相机节点.GetComponent<Camera>();
        相机.orthographic = true;
        相机.orthographicSize = 5.4f;
        相机.cullingMask = 1 << 5;
        相机.clearFlags = CameraClearFlags.SolidColor;
        相机.backgroundColor = new Color(0.08f, 0.1f, 0.09f, 1);
        相机节点.transform.position = new Vector3(0, 0, -10);
        相机节点.transform.rotation = Quaternion.identity;

        Canvas 画布 = canvas.GetComponent<Canvas>();
        画布.renderMode = RenderMode.ScreenSpaceCamera;
        画布.worldCamera = 相机;
        画布.planeDistance = 20;
        画布.scaleFactor = 1;
        CanvasScaler 缩放 = canvas.GetComponent<CanvasScaler>();
        if (缩放 != null)
        {
            缩放.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            缩放.scaleFactor = 1;
        }

        void 出图(string 文件名)
        {
            Canvas.ForceUpdateCanvases();
            RenderTexture rt = new RenderTexture(1920, 1080, 24);
            相机.targetTexture = rt;
            相机.Render();
            RenderTexture.active = rt;
            Texture2D tex = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0);
            tex.Apply();
            System.IO.File.WriteAllBytes(输出目录 + "/" + 文件名, tex.EncodeToPNG());
            RenderTexture.active = null;
            相机.targetTexture = null;
            Object.DestroyImmediate(rt);
            Object.DestroyImmediate(tex);
        }

        出图("灵矿场背包页_拼装对照.png");

        Transform 下拉 = win.Find("阶数下拉区域");
        win.Find("下拉区域mask").gameObject.SetActive(true);
        下拉.gameObject.SetActive(true);
        Transform 内容 = 下拉.Find("Scroll View/Content");
        GameObject 项prefab = AssetDatabase.LoadAssetAtPath<GameObject>(格子预制体根 + "阶数Item.prefab");
        Sprite 首项底 = 载图("03_按钮与状态/0099_所有阶数底_216x48.png");
        for (int i = 0; i <= 10; i++)
        {
            GameObject 项 = Object.Instantiate(项prefab, 内容);
            TextMeshProUGUI 文本 = 项.transform.Find("文字").GetComponent<TextMeshProUGUI>();
            文本.text = i == 0 ? "所有阶数" : 多语言Config.Get多语言阶数(i);
            文本.color = i == 0 ? 色("#FFF2D5") : 色("#203C37");
            if (i == 0) 项.transform.Find("bg").GetComponent<Image>().sprite = 首项底;
        }
        置层(go.transform);
        出图("灵矿场背包筛选_拼装对照.png");

        Object.DestroyImmediate(go);
        Object.DestroyImmediate(相机节点);
        return "截图完成";
    }

    static void 重建背包页(Transform canvas, StringBuilder log)
    {
        Transform win = canvas.Find("矿工背包弹窗");
        if (win == null)
        {
            log.AppendLine("缺节点：矿工背包弹窗");
            return;
        }

        RectTransform 根 = win as RectTransform;
        根.anchorMin = Vector2.zero;
        根.anchorMax = Vector2.one;
        根.pivot = new Vector2(0.5f, 0.5f);
        根.offsetMin = Vector2.zero;
        根.offsetMax = Vector2.zero;
        清空(win);

        图(win, "固定底图", "01_固定底图/0001_固定底图_1920x1080.png", 0, 0, 1920, 1080);
        Button 遮罩 = 按钮(win, "mask", 0, 0, 1920, 1080, null);

        // ---------- 页眉导航（背包高亮）
        Transform 页眉 = 容器(win, "页眉导航");
        图(页眉, "页眉底", "01_固定底图/0005_页眉底_1920x82.png", 0, 0, 1920, 82);
        图(页眉, "页眉云纹", "02_独立花饰与分隔线/0006_页眉云纹_534x67.png", 1371, 14, 534, 67);
        图(页眉, "页眉分隔线", "02_独立花饰与分隔线/0007_横向分隔线_1920x1.png", 0, 81, 1920, 1);
        图(页眉, "主标题金菱", "02_独立花饰与分隔线/0008_主标题金菱_34x34.png", 43, 27, 34, 34);
        文(页眉, "标题", "灵矿场", 93, 24, 124, 40, 40, 色("#FCE0A3"), 338);

        string[] 页签名 = { "开采", "招募", "矿工", "矿洞", "背包", "宝物" };
        float[] 页签x = { 276, 420, 564, 708, 852, 996 };
        string[] 页签图标 =
        {
            "0043_开采图标_26x23", "0076_招募图标_25x23", "0046_矿工图标_24x25",
            "0047_矿洞图标_26x23", "0098_背包图标_22x24", "0049_宝物图标_26x22"
        };
        float[] 图标x = { 303, 447, 592, 735, 881, 1023 };
        float[] 图标y = { 34, 35, 33, 34, 32, 36 };
        float[] 图标宽 = { 26, 25, 24, 26, 22, 26 };
        float[] 图标高 = { 23, 23, 25, 23, 24, 22 };
        float[] 文字x = { 339, 483, 627, 771, 915, 1059 };
        float[] 文字y = { 32, 32, 32, 32, 30, 32 };
        float[] 文字高 = { 27, 27, 27, 27, 28, 27 };
        int[] 页签Key = { 861, 351, 352, 353, 354, 355 };
        const int 高亮页签 = 4;

        图(页眉, "页签底", "03_按钮与状态/0097_页签_144x85.png", 852, 10, 144, 85);
        Button[] 导航页签 = new Button[6];
        for (int i = 0; i < 6; i++)
        {
            Button 页签 = 按钮(页眉, 页签名[i] + "页签", 页签x[i], 10, 145, 71, null);
            导航页签[i] = 页签;
            图(页签.transform, "图标", "03_按钮与状态/" + 页签图标[i] + ".png",
                图标x[i] - 页签x[i], 图标y[i], 图标宽[i], 图标高[i]);
            文(页签.transform, "文字", 页签名[i], 文字x[i] - 页签x[i], 文字y[i], 56, 文字高[i],
                27, 色(i == 高亮页签 ? "#FFE3AB" : "#E4E3CD"), 页签Key[i]);
        }

        文(页眉, "灵石标签", "灵石", 1530, 28, 49, 29, 24, 色("#FFEDC6"), 179);
        图(页眉, "灵石图标", "图标/灵石_19x20.png", 1600, 33, 19, 20);
        TextMeshProUGUI 灵石文本 = 文(页眉, "灵石数值", "2406京", 1627, 25, 94, 35, 29, 色("#F5D48B"));
        灵石文本.alignment = TextAlignmentOptions.Left;
        Button 详情 = 按钮(页眉, "详情", 1752, 20, 52, 47, null);
        图(详情.transform, "详情按钮图", "03_按钮与状态/0025_详情按钮_33x33.png", 10, 7, 33, 33);
        文(详情.transform, "详情标识", "i", 0, 0, 52, 47, 25, 色("#F2D899"));
        图(页眉, "详情装饰线", "02_独立花饰与分隔线/0010_装饰分隔线_1x16.png", 1808, 36, 1, 16);
        Button 关闭 = 按钮(页眉, "关闭", 1814, 20, 52, 47, null);
        图(关闭.transform, "关闭按钮图", "03_按钮与状态/0026_关闭按钮_20x20.png", 16, 14, 20, 20);

        // ---------- 筛选区
        Transform 筛选 = 容器(win, "筛选区");
        图(筛选, "筛选区底", "01_固定底图/0029_筛选区底_292x967.png", 22, 93, 292, 967);
        图(筛选, "标题两侧花饰", "02_独立花饰与分隔线/0031_标题两侧花饰_216x11.png", 60, 141, 216, 11);
        文(筛选, "背包筛选", "背包筛选", 106, 131, 124, 30, 30, 色("#FFE8B1"), 872);

        Button 阶数筛选 = 下拉筛选行(筛选, "阶数", 209, 249, 91, "所有阶数");
        Button 品质筛选 = 下拉筛选行(筛选, "品质", 333, 373, 90, "所有品质");
        Button 排序筛选 = 下拉筛选行(筛选, "排序", 458, 498, 813, "默认排序");

        Button 重置筛选 = 按钮(筛选, "重置筛选", 60, 597, 216, 50, null);
        图(重置筛选.transform, "重置筛选底", "03_按钮与状态/0093_重置筛选底_216x50.png", 0, 0, 216, 50);
        文(重置筛选.transform, "文字", "重置筛选", 62, 10, 92, 28, 23, 色("#FAE4A6"), 874);

        // ---------- 背包列表区
        Transform 列表 = 容器(win, "背包列表");
        图(列表, "背包列表底", "01_固定底图/0030_背包列表底_1142x967.png", 306, 93, 1142, 967);
        图(列表, "顶部分隔线", "02_独立花饰与分隔线/0032_横向分隔线_1068x1.png", 343, 179, 1068, 1);
        图(列表, "底部分隔线", "02_独立花饰与分隔线/0032_横向分隔线_1068x1.png", 343, 957, 1068, 1);

        Button 灵矿页 = 类型页签(列表, "灵矿", 343, 378, 色("#233F3B"), "按钮暗");
        Button 装备页 = 类型页签(列表, "装备", 494, 379, 色("#835020"), "按钮亮");
        Button 宝箱页 = 类型页签(列表, "宝箱", 645, 157, 色("#233F3B"), "按钮暗");
        Button 宝物页 = 类型页签(列表, "宝物", 796, 355, 色("#233F3B"), "按钮暗");
        文(列表, "件数", "18 件", 1354, 131, 49, 26, 21, 色("#445D52"));

        RectTransform 背包 = 节点(列表, "背包");
        定位(背包, 306, 93, 1142, 967);
        GridLayoutGroup 排布 = 背包.gameObject.AddComponent<GridLayoutGroup>();
        排布.cellSize = new Vector2(166, 213);
        排布.spacing = new Vector2(14, 20);
        排布.padding = new RectOffset(37, 0, 107, 0);
        排布.startCorner = GridLayoutGroup.Corner.UpperLeft;
        排布.startAxis = GridLayoutGroup.Axis.Horizontal;
        排布.childAlignment = TextAnchor.UpperLeft;
        排布.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        排布.constraintCount = 6;

        Button 左箭头 = 按钮(列表, "左箭头", 787, 978, 45, 41, null);
        图(左箭头.transform, "翻页底", "03_按钮与状态/0023_队伍翻页底_45x41.png", 0, 0, 45, 41);
        图(左箭头.transform, "箭头", "03_按钮与状态/0027_翻页箭头_9x17.png", 18, 12, 9, 17);
        TextMeshProUGUI 页码 = 文(列表, "num", "1/2", 848, 981, 60, 28, 23, 色("#233F3B"));
        Button 右箭头 = 按钮(列表, "右箭头", 922, 978, 45, 41, null);
        图(右箭头.transform, "翻页底", "03_按钮与状态/0023_队伍翻页底_45x41.png", 0, 0, 45, 41);
        图(右箭头.transform, "箭头", "03_按钮与状态/0024_翻页箭头_9x17.png", 18, 12, 9, 17);

        // ---------- 物品详情
        Transform 右panel = 容器(win, "右panel");
        图(右panel, "详情区底", "01_固定底图/0031_详情区底_458x967.png", 1440, 93, 458, 967);
        图(右panel, "物品展示底", "04_品质与物品/0079_物品展示底_430x502.png", 1454, 103, 430, 502);
        图(右panel, "标题两侧花饰", "02_独立花饰与分隔线/0033_标题两侧花饰_302x11.png", 1518, 138, 302, 11);
        文(右panel, "物品详情", "物品详情", 1611, 129, 116, 28, 28, 色("#FCE9BC"), 875);
        图(右panel, "光晕", "05_面板与条目/0026_光晕_299x299.png", 1520, 173, 299, 299);
        Image 物品图标 = 空图(右panel, "icon", 1544, 201, 253, 253);
        TextMeshProUGUI 物品名 = 文(右panel, "name", "太虚定乾坤盘", 1557, 486, 224, 36, 36, 色("#FCE9BC"));
        TextMeshProUGUI 物品标签 = 文(右panel, "标签", "装备　·　罗盘", 1603, 536, 132, 25, 21, 色("#F2E5C9"));

        图(右panel, "分隔线1", "02_独立花饰与分隔线/0034_横向分隔线_362x1.png", 1488, 675, 362, 1);
        文(右panel, "品质标签", "品质", 1488, 632, 46, 28, 23, 色("#233F3B"), 90);
        TextMeshProUGUI 品质值 = 文(右panel, "品质值", "荒品", 1800, 632, 50, 29, 25, 色("#1D544C"));
        图(右panel, "分隔线2", "02_独立花饰与分隔线/0034_横向分隔线_362x1.png", 1488, 733, 362, 1);
        文(右panel, "阶数标签", "阶数", 1488, 690, 46, 28, 23, 色("#233F3B"), 91);
        文(右panel, "阶数值", "九阶", 1800, 690, 50, 29, 25, 色("#1D544C"));
        图(右panel, "分隔线3", "02_独立花饰与分隔线/0034_横向分隔线_362x1.png", 1488, 791, 362, 1);
        文(右panel, "矿洞标签", "矿洞", 1488, 748, 46, 28, 23, 色("#233F3B"), 353);
        TextMeshProUGUI 矿洞值 = 文(右panel, "矿洞值", "1", 1780, 748, 70, 29, 25, 色("#1D544C"));
        矿洞值.alignment = TextAlignmentOptions.Right;
        TextMeshProUGUI 描述文本 = 文(右panel, "描述", "盘转乾坤，能定地下矿脉之根本。", 1488, 818, 362, 80, 22, 色("#233F3B"));
        描述文本.enableWordWrapping = true;
        描述文本.alignment = TextAlignmentOptions.TopLeft;

        Button 灵矿分解 = 按钮(右panel, "灵矿分解Button", 1488, 954, 180, 70, null);
        图(灵矿分解.transform, "操作按钮", "03_按钮与状态/0095_操作按钮_180x70.png", 0, 0, 180, 70);
        文(灵矿分解.transform, "文字", "分解全部", 62, 19, 92, 26, 26, 色("#FFEDC6"));
        Button 装备分解 = 按钮(右panel, "装备分解Button", 1488, 954, 180, 70, null);
        图(装备分解.transform, "操作按钮", "03_按钮与状态/0095_操作按钮_180x70.png", 0, 0, 180, 70);
        文(装备分解.transform, "文字", "分解", 62, 19, 55, 26, 26, 色("#FFEDC6"), 78);
        Button 装备洗练 = 按钮(右panel, "装备洗练Button", 1669, 952, 184, 74, null);
        图(装备洗练.transform, "操作按钮", "03_按钮与状态/0096_操作按钮_184x74.png", 0, 0, 184, 74);
        文(装备洗练.transform, "文字", "洗炼", 64, 21, 55, 26, 26, 色("#FFEDC6"), 877);

        图(win, "界面外框", "02_独立花饰与分隔线/0011_界面外框_1902x1062.png", 9, 9, 1902, 1062);

        // ---------- 三个下拉区域
        Button 下拉mask = 按钮(win, "下拉区域mask", 0, 0, 1920, 1080, null);
        GameObject 阶数下拉 = 建下拉容器(win, "阶数下拉区域", 42, 293);
        GameObject 品质下拉 = 建下拉容器(win, "品质下拉区域", 42, 417);
        GameObject 排序下拉 = 建下拉容器(win, "排序下拉区域", 42, 542);

        Transform 阶数Content节点 = 阶数下拉.transform.Find("Scroll View/Content");
        Transform 品质Content节点 = 品质下拉.transform.Find("Scroll View/Content");
        Transform 排序Content节点 = 排序下拉.transform.Find("Scroll View/Content");
        Button 排序品质 = 下拉选项(排序Content节点, "品质", 90);
        Button 排序阶数 = 下拉选项(排序Content节点, "阶数", 91);

        // ---------- 接线
        矿工背包弹窗 组件 = win.GetComponent<矿工背包弹窗>();
        if (组件 == null)
        {
            log.AppendLine("缺组件：矿工背包弹窗");
            return;
        }

        SerializedObject so = new SerializedObject(组件);
        void 设(string 字段名, Object 值)
        {
            SerializedProperty p = so.FindProperty(字段名);
            if (p == null) log.AppendLine("背包缺字段：" + 字段名);
            else p.objectReferenceValue = 值;
        }

        设("exitButton", 关闭);
        设("maskButton", 遮罩);
        设("开采页签", 导航页签[0]);
        设("招募页签", 导航页签[1]);
        设("矿工页签", 导航页签[2]);
        设("矿洞页签", 导航页签[3]);
        设("宝物页签", 导航页签[5]);
        设("icon", 物品图标);
        设("name", 物品名);
        设("标签", 物品标签);
        设("描述", 描述文本);
        设("品质", 品质值);
        设("数量", 矿洞值);
        设("阶数筛选Button", 阶数筛选);
        设("品质筛选Button", 品质筛选);
        设("排序Button", 排序筛选);
        设("灵矿Button", 灵矿页);
        设("装备Button", 装备页);
        设("宝箱Button", 宝箱页);
        设("宝物Button", 宝物页);
        设("背包", 背包.gameObject);
        设("左箭头", 左箭头);
        设("右箭头", 右箭头);
        设("num", 页码);
        设("分解Button", 灵矿分解);
        设("下拉区域mask", 下拉mask);
        设("阶数下拉区域", 阶数下拉);
        设("品质下拉区域", 品质下拉);
        设("排序下拉区域", 排序下拉);
        设("阶数下拉区域Content", 阶数Content节点.gameObject);
        设("品质下拉区域Content", 品质Content节点.gameObject);
        设("排序品质Button", 排序品质);
        设("排序阶数Button", 排序阶数);
        设("右panel", 右panel.gameObject);
        设("灵石", 灵石文本);
        设("灵矿分解Button", 灵矿分解);
        设("装备分解Button", 装备分解);
        设("装备洗练Button", 装备洗练);

        Transform 分解弹窗节点 = canvas.Find("矿工装备分解弹窗");
        设("装备分解弹窗", 分解弹窗节点 == null ? null : 分解弹窗节点.gameObject);
        Transform 洗练弹窗节点 = canvas.Find("矿工装备洗练弹窗");
        设("装备洗练弹窗", 洗练弹窗节点 == null ? null : 洗练弹窗节点.GetComponent<矿工装备洗练弹窗>());

        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static Button 下拉筛选行(Transform parent, string 名, float 标签y, float 按钮y, int 标签Key, string 占位)
    {
        文(parent, 名 + "标签", 名, 60, 标签y, 44, 26, 22, 色("#F5DFAF"), 标签Key);
        Button btn = 按钮(parent, 名 + "筛选", 60, 按钮y, 216, 55, null);
        图(btn.transform, "底", "03_按钮与状态/0091_所有阶数底_216x55.png", 0, 0, 216, 55);
        TextMeshProUGUI 文本 = 文(btn.transform, "文字", 占位, 20, 13, 150, 27, 22, 色("#203C37"));
        文本.alignment = TextAlignmentOptions.Left;
        图(btn.transform, "箭头", "03_按钮与状态/0092_所有阶数图标_14x7.png", 179, 24, 14, 7);
        return btn;
    }

    static Button 类型页签(Transform parent, string 名, float x, int 文字Key, Color 文字色, string 底板)
    {
        Button btn = 按钮(parent, 名, x, 112, 143, 71, null);
        btn.image.sprite = 载共享(底板);
        btn.image.color = Color.white;
        文(btn.transform, "文字", 名, 46, 19, 51, 25, 25, 文字色, 文字Key);
        return btn;
    }

    static Button 下拉选项(Transform parent, string 文本, int 多语言Key)
    {
        Button btn = 按钮(parent, 文本, 0, 0, 216, 48, null);
        btn.image.sprite = 载图("03_按钮与状态/0100_一阶底_216x48.png");
        btn.image.color = Color.white;
        文(btn.transform, "文字", 文本, 0, 10, 216, 27, 22, 色("#203C37"), 多语言Key);
        图(btn.transform, "分隔线", "02_独立花饰与分隔线/0035_横向分隔线_216x1.png", 0, 47, 216, 1);
        return btn;
    }

    static GameObject 建下拉容器(Transform parent, string 名, float x, float y)
    {
        RectTransform 区 = 节点(parent, 名);
        定位(区, x, y, 252, 433);
        图(区, "bg", "05_面板与条目/0027_筛选菜单_252x433.png", 0, 0, 252, 433);

        RectTransform 滚动 = 节点(区, "Scroll View");
        定位(滚动, 18, 11, 216, 411);
        Image 滚动图 = 滚动.gameObject.AddComponent<Image>();
        滚动图.color = new Color(1, 1, 1, 0);
        滚动图.raycastTarget = true;
        滚动.gameObject.AddComponent<RectMask2D>();
        ScrollRect 拖拽 = 滚动.gameObject.AddComponent<ScrollRect>();
        拖拽.horizontal = false;
        拖拽.vertical = true;
        拖拽.movementType = ScrollRect.MovementType.Clamped;
        拖拽.scrollSensitivity = 30;
        拖拽.viewport = 滚动;

        RectTransform 内容 = 节点(滚动, "Content");
        内容.anchorMin = new Vector2(0, 1);
        内容.anchorMax = new Vector2(1, 1);
        内容.pivot = new Vector2(0.5f, 1);
        内容.anchoredPosition = Vector2.zero;
        内容.sizeDelta = Vector2.zero;
        VerticalLayoutGroup 竖排 = 内容.gameObject.AddComponent<VerticalLayoutGroup>();
        竖排.spacing = 0;
        竖排.childAlignment = TextAnchor.UpperCenter;
        竖排.childControlWidth = false;
        竖排.childControlHeight = false;
        竖排.childForceExpandWidth = false;
        竖排.childForceExpandHeight = false;
        ContentSizeFitter 适配 = 内容.gameObject.AddComponent<ContentSizeFitter>();
        适配.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        拖拽.content = 内容;

        区.gameObject.SetActive(false);
        return 区.gameObject;
    }

    // ---------------------------------------------------------------- 背包格子/下拉item

    static void 重建背包格子(StringBuilder log)
    {
        建背包格子("灵矿Grid", true, true, false, log);
        建背包格子("矿工装备Grid", true, false, true, log);
        建背包格子("宝箱Grid", false, true, false, log);
        建背包格子("宝物Grid", false, true, false, log);
    }

    static void 建背包格子(string 预制体名, bool 有阶数, bool 有数量, bool 有锁, StringBuilder log)
    {
        string 路径 = 格子预制体根 + 预制体名 + ".prefab";
        GameObject root = PrefabUtility.LoadPrefabContents(路径);
        if (root == null)
        {
            log.AppendLine("缺预制体：" + 路径);
            return;
        }

        try
        {
            清空(root.transform);
            RectTransform 根 = root.GetComponent<RectTransform>();
            根.anchorMin = new Vector2(0, 1);
            根.anchorMax = new Vector2(0, 1);
            根.pivot = new Vector2(0, 1);
            根.sizeDelta = new Vector2(166, 213);

            // 旧脚本会把旧格子美术赋到 bg 上，这里让 bg 保持透明，只当整卡热区
            Button bg = 按钮(根, "bg", -15, -12, 196, 243, null);
            Image 底 = 纯色(根, "底", -15, -12, 196, 243, 色("#2A2130"));
            纯色(根, "边框上", -15, -12, 196, 2, 色("#C9A660"));
            纯色(根, "边框下", -15, 229, 196, 2, 色("#C9A660"));
            纯色(根, "边框左", -15, -12, 2, 243, 色("#C9A660"));
            纯色(根, "边框右", 179, -12, 2, 243, 色("#C9A660"));
            Image 品质图框 = 图(根, "品质图框", "04_品质与物品/0041_品质图框_164x166.png", 1, 1, 164, 166);
            Image icon = 空图(根, "icon", 20, 25, 127, 127);

            TextMeshProUGUI 阶数文本 = null;
            if (有阶数)
            {
                图(根, "阶数角标", "04_品质与物品/0042_阶数角标_51x27.png", 4, 4, 51, 27);
                阶数文本 = 文(根, "阶数", "九阶", 12, 6, 34, 20, 17, 色("#FFEBAE"));
            }

            Image 名称条 = 图(根, "名称条", "04_品质与物品/0043_物品名称条_164x45.png", 1, 167, 164, 45);
            TextMeshProUGUI 名称文本 = 文(根, "name", "太虚定乾坤盘", 22, 178, 121, 24, 20, 色("#FFF0CC"));

            TextMeshProUGUI 数量文本 = null;
            if (有数量)
            {
                数量文本 = 文(根, "count", "999", 100, 8, 56, 22, 18, 色("#FFF4D4"));
                数量文本.alignment = TextAlignmentOptions.Right;
            }

            GameObject 锁节点 = null;
            if (有锁)
            {
                RectTransform 锁 = 节点(根, "锁");
                定位(锁, 105, 8, 44, 44);
                锁节点 = 锁.gameObject;
                锁节点.SetActive(false);
            }

            RectTransform 选中 = 节点(根, "选中");
            定位(选中, -15, -12, 196, 243);
            纯色(选中, "上", 0, 0, 196, 2, 色("#FFD98A"));
            纯色(选中, "下", 0, 241, 196, 2, 色("#FFD98A"));
            纯色(选中, "左", 0, 0, 2, 243, 色("#FFD98A"));
            纯色(选中, "右", 194, 0, 2, 243, 色("#FFD98A"));
            选中.gameObject.SetActive(false);

            MonoBehaviour 组件 = null;
            foreach (MonoBehaviour 候选 in root.GetComponents<MonoBehaviour>())
            {
                if (候选 != null && 候选.GetType().Name == 预制体名) 组件 = 候选;
            }
            if (组件 == null)
            {
                log.AppendLine("缺组件：" + 预制体名);
                return;
            }

            SerializedObject so = new SerializedObject(组件);
            void 设(string 字段名, Object 值)
            {
                SerializedProperty p = so.FindProperty(字段名);
                if (p != null) p.objectReferenceValue = 值;
            }

            设("bg", bg);
            设("icon", icon);
            设("品质图框", 品质图框);
            设("名称条", 名称条);
            设("阶数", 阶数文本);
            设("count", 数量文本);
            设("name", 名称文本);
            设("锁", 锁节点);
            设("选中", 选中.gameObject);
            so.ApplyModifiedPropertiesWithoutUndo();

            PrefabUtility.SaveAsPrefabAsset(root, 路径);
            log.AppendLine("格子重建：" + 预制体名);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    static void 重建下拉item(StringBuilder log)
    {
        建下拉项("阶数Item", "所有阶数", log);
        建下拉项("品质Item", "所有品质", log);
    }

    static void 建下拉项(string 预制体名, string 占位文本, StringBuilder log)
    {
        string 路径 = 格子预制体根 + 预制体名 + ".prefab";
        GameObject root = PrefabUtility.LoadPrefabContents(路径);
        if (root == null)
        {
            log.AppendLine("缺预制体：" + 路径);
            return;
        }

        try
        {
            清空(root.transform);
            RectTransform 根 = root.GetComponent<RectTransform>();
            根.anchorMin = new Vector2(0, 1);
            根.anchorMax = new Vector2(0, 1);
            根.pivot = new Vector2(0, 1);
            根.sizeDelta = new Vector2(216, 48);

            Button btn = 按钮(根, "bg", 0, 0, 216, 48, null);
            btn.image.sprite = 载图("03_按钮与状态/0100_一阶底_216x48.png");
            btn.image.color = Color.white;
            TextMeshProUGUI 文本 = 文(根, "文字", 占位文本, 0, 10, 216, 27, 22, 色("#203C37"));
            图(根, "分隔线", "02_独立花饰与分隔线/0035_横向分隔线_216x1.png", 0, 47, 216, 1);

            MonoBehaviour 组件 = null;
            foreach (MonoBehaviour 候选 in root.GetComponents<MonoBehaviour>())
            {
                if (候选 != null && 候选.GetType().Name == 预制体名) 组件 = 候选;
            }
            if (组件 == null)
            {
                log.AppendLine("缺组件：" + 预制体名);
                return;
            }

            SerializedObject so = new SerializedObject(组件);
            void 设(string 字段名, Object 值)
            {
                SerializedProperty p = so.FindProperty(字段名);
                if (p != null) p.objectReferenceValue = 值;
            }

            设("btn", btn);
            设("text", 文本);
            so.ApplyModifiedPropertiesWithoutUndo();

            PrefabUtility.SaveAsPrefabAsset(root, 路径);
            log.AppendLine("下拉item重建：" + 预制体名);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    // ---------------------------------------------------------------- 宝物佩戴（窗口22）

    const string 宝物佩戴item路径 = 格子预制体根 + "当前佩戴宝物Item.prefab";
    const string 宝物背包item路径 = 格子预制体根 + "宝物背包item.prefab";
    const string 全局效果item路径 = 格子预制体根 + "全局效果item.prefab";
    const string 碎片图标路径 = "Assets/Resources/Sprite/DaoJu/功法经验.png";

    [MenuItem("工具/灵矿场宝物佩戴拼装")]
    public static void 菜单执行宝物()
    {
        Debug.Log(执行宝物());
    }

    /// <summary>宝物佩戴整页（窗口22）：重建 宝物弹窗，并重建 当前佩戴/宝物背包/全局效果 三个 item。</summary>
    public static string 执行宝物()
    {
        字体 = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(字体路径);
        提亮材质 = AssetDatabase.LoadAssetAtPath<Material>(提亮材质路径);
        StringBuilder log = new StringBuilder();
        if (字体 == null) log.AppendLine("字体缺失");
        if (提亮材质 == null) log.AppendLine("提亮材质缺失");

        导入改动 = 0;
        规范切图导入(log);
        规范共享导入(log);
        if (导入改动 > 0)
        {
            log.AppendLine("切图刚重新导入，为避免引用丢失，请再执行一次");
            return log.ToString();
        }

        重建当前佩戴宝物item(log);
        重建宝物背包item(log);
        重建全局效果item(log);

        GameObject root = PrefabUtility.LoadPrefabContents(预制体路径);
        try
        {
            Transform canvas = root.transform.GetChild(0);
            重建宝物页(canvas, log);
            PrefabUtility.SaveAsPrefabAsset(root, 预制体路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        log.AppendLine("完成");
        return log.ToString();
    }

    static void 重建宝物页(Transform canvas, StringBuilder log, bool 含分解弹窗 = false)
    {
        Transform win = canvas.Find("宝物弹窗");
        if (win == null)
        {
            log.AppendLine("缺节点：宝物弹窗");
            return;
        }

        RectTransform 根 = win as RectTransform;
        根.anchorMin = Vector2.zero;
        根.anchorMax = Vector2.one;
        根.pivot = new Vector2(0.5f, 0.5f);
        根.offsetMin = Vector2.zero;
        根.offsetMax = Vector2.zero;
        清空(win);

        // ---------- 底图
        图(win, "固定底图", "01_固定底图/0001_固定底图_1920x1080.png", 0, 0, 1920, 1080);
        图(win, "佩戴山水底", "01_固定底图/0037_佩戴山水底_1920x998.png", 0, 82, 1920, 998);
        图(win, "宝物分界线", "02_独立花饰与分隔线/0043_宝物分界线_10x922.png", 919, 112, 10, 922);
        图(win, "装饰", "05_面板与条目/0031_装饰_12x44.png", 918, 551, 12, 44);
        Button 遮罩 = 按钮(win, "mask", 0, 0, 1920, 1080, null);

        // ---------- 页眉导航（宝物高亮）
        Transform 页眉 = 容器(win, "页眉导航");
        图(页眉, "页眉底", "01_固定底图/0005_页眉底_1920x82.png", 0, 0, 1920, 82);
        图(页眉, "页眉云纹", "02_独立花饰与分隔线/0006_页眉云纹_534x67.png", 1371, 14, 534, 67);
        图(页眉, "页眉分隔线", "02_独立花饰与分隔线/0007_横向分隔线_1920x1.png", 0, 81, 1920, 1);
        图(页眉, "主标题金菱", "02_独立花饰与分隔线/0008_主标题金菱_34x34.png", 43, 27, 34, 34);
        文(页眉, "标题", "灵矿场", 93, 24, 124, 40, 40, 色("#FCE0A3"), 338);

        string[] 页签名 = { "开采", "招募", "矿工", "矿洞", "背包", "宝物" };
        float[] 页签x = { 276, 420, 564, 708, 852, 996 };
        string[] 页签图标 =
        {
            "0043_开采图标_26x23", "0076_招募图标_25x23", "0046_矿工图标_24x25",
            "0047_矿洞图标_26x23", "0048_背包图标_22x24", "0122_宝物图标_26x22"
        };
        float[] 图标x = { 303, 447, 592, 735, 881, 1023 };
        float[] 图标y = { 34, 35, 33, 34, 32, 34 };
        float[] 图标宽 = { 26, 25, 24, 26, 22, 26 };
        float[] 图标高 = { 23, 23, 25, 23, 24, 22 };
        float[] 文字x = { 339, 483, 627, 771, 915, 1059 };
        float[] 文字y = { 32, 32, 32, 32, 30, 30 };
        float[] 文字高 = { 27, 27, 27, 27, 28, 28 };
        int[] 页签Key = { 861, 351, 352, 353, 354, 355 };
        const int 高亮页签 = 5;

        图(页眉, "页签底", "03_按钮与状态/0121_页签_144x85.png", 996, 10, 144, 85);
        Button[] 导航页签 = new Button[6];
        for (int i = 0; i < 6; i++)
        {
            Button 页签 = 按钮(页眉, 页签名[i] + "页签", 页签x[i], 10, 145, 71, null);
            导航页签[i] = 页签;
            图(页签.transform, "图标", "03_按钮与状态/" + 页签图标[i] + ".png",
                图标x[i] - 页签x[i], 图标y[i], 图标宽[i], 图标高[i]);
            文(页签.transform, "文字", 页签名[i], 文字x[i] - 页签x[i], 文字y[i], 56, 文字高[i],
                27, 色(i == 高亮页签 ? "#FFE3AB" : "#E4E3CD"), 页签Key[i]);
        }

        文(页眉, "宝物碎片标签", "宝物碎片", 1482, 28, 97, 29, 24, 色("#FFEDC6"), 405);
        图美术(页眉, "宝物碎片图标", 碎片图标路径, 1600, 33, 19, 20);
        TextMeshProUGUI 碎片数值 = 文(页眉, "碎片数值", "9999万", 1627, 25, 94, 35, 29, 色("#F5D48B"));
        碎片数值.alignment = TextAlignmentOptions.Left;
        Button 详情 = 按钮(页眉, "详情", 1752, 20, 52, 47, null);
        图(详情.transform, "详情按钮图", "03_按钮与状态/0025_详情按钮_33x33.png", 10, 7, 33, 33);
        文(详情.transform, "详情标识", "i", 0, 0, 52, 47, 25, 色("#F2D899"));
        图(页眉, "详情装饰线", "02_独立花饰与分隔线/0010_装饰分隔线_1x16.png", 1808, 36, 1, 16);
        Button 关闭 = 按钮(页眉, "关闭", 1814, 20, 52, 47, null);
        图(关闭.transform, "关闭按钮图", "03_按钮与状态/0026_关闭按钮_20x20.png", 16, 14, 20, 20);

        // ---------- 当前佩戴
        图(win, "当前佩戴标题线", "02_独立花饰与分隔线/0044_标题金线与菱形_822x13.png", 58, 175, 822, 13);
        文(win, "当前佩戴标题", "当前佩戴", 60, 119, 145, 35, 35, 色("#133B34"), 401);
        文(win, "已佩戴数", "6", 223, 121, 15, 31, 25, 色("#284E44"));
        文(win, "佩戴斜杠", "/", 245, 121, 13, 31, 25, 色("#976A34"));
        文(win, "佩戴上限", "7", 265, 121, 15, 31, 25, 色("#284E44"));

        float[] 方案x = { 407, 515, 623, 731 };
        string[] 方案名 = { "方案一", "方案二", "方案三", "方案四" };
        图(win, "方案页签底", "03_按钮与状态/0113_页签_105x85.png", 407, 103, 105, 85);
        Button[] 方案按钮 = new Button[4];
        TextMeshProUGUI[] 方案文本 = new TextMeshProUGUI[4];
        for (int i = 0; i < 4; i++)
        {
            方案按钮[i] = 按钮(win, 方案名[i] + "页签", 方案x[i], 100, 105, 82, null);
            方案文本[i] = 文(方案按钮[i].transform, "文字", 方案名[i], 14, 27, 77, 26, 25,
                色(i == 0 ? "#704014" : "#284E44"));
        }

        // 重命名：设计稿只有一个图标，统一改当前方案的名称
        Button 改名 = 按钮(win, "重命名方案", 844, 106, 36, 70, null);
        图(改名.transform, "图标", "03_按钮与状态/0114_重命名方案图标_20x20.png", 8, 25, 20, 20);

        Transform 佩戴格 = 容器(win, "当前佩戴格子");
        GridLayoutGroup 佩戴排布 = 佩戴格.gameObject.AddComponent<GridLayoutGroup>();
        佩戴排布.cellSize = new Vector2(165, 229);
        佩戴排布.spacing = Vector2.zero;
        佩戴排布.padding = new RectOffset(71, 0, 203, 0);
        佩戴排布.startCorner = GridLayoutGroup.Corner.UpperLeft;
        佩戴排布.startAxis = GridLayoutGroup.Axis.Horizontal;
        佩戴排布.childAlignment = TextAnchor.UpperLeft;
        佩戴排布.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        佩戴排布.constraintCount = 5;

        // ---------- 全局效果
        Transform 全局 = 容器(win, "全局效果");
        图(全局, "装饰分隔线", "02_独立花饰与分隔线/0046_装饰分隔线_818x87.png", 61, 644, 818, 87);
        图(全局, "标题两侧花饰", "02_独立花饰与分隔线/0047_标题两侧花饰_600x11.png", 170, 684, 600, 11);
        文(全局, "已生效的全局效果", "已生效的全局效果", 345, 674, 250, 31, 30, 色("#163C32"), 402);

        RectTransform 效果滚动 = 节点(全局, "Scroll View");
        定位(效果滚动, 53, 712, 834, 334);
        Image 效果滚动图 = 效果滚动.gameObject.AddComponent<Image>();
        效果滚动图.color = new Color(1, 1, 1, 0);
        效果滚动图.raycastTarget = true;
        效果滚动.gameObject.AddComponent<RectMask2D>();
        ScrollRect 效果拖拽 = 效果滚动.gameObject.AddComponent<ScrollRect>();
        效果拖拽.horizontal = false;
        效果拖拽.vertical = true;
        效果拖拽.movementType = ScrollRect.MovementType.Clamped;
        效果拖拽.scrollSensitivity = 30;
        效果拖拽.viewport = 效果滚动;

        RectTransform 效果内容 = 节点(效果滚动, "Content");
        效果内容.anchorMin = new Vector2(0, 1);
        效果内容.anchorMax = new Vector2(1, 1);
        效果内容.pivot = new Vector2(0.5f, 1);
        效果内容.anchoredPosition = Vector2.zero;
        效果内容.sizeDelta = Vector2.zero;
        VerticalLayoutGroup 效果排布 = 效果内容.gameObject.AddComponent<VerticalLayoutGroup>();
        效果排布.spacing = 0;
        效果排布.padding = new RectOffset(0, 0, 5, 0);
        效果排布.childAlignment = TextAnchor.UpperCenter;
        效果排布.childControlWidth = false;
        效果排布.childControlHeight = false;
        效果排布.childForceExpandWidth = false;
        效果排布.childForceExpandHeight = false;
        ContentSizeFitter 效果适配 = 效果内容.gameObject.AddComponent<ContentSizeFitter>();
        效果适配.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        效果拖拽.content = 效果内容;

        // ---------- 宝物背包
        Transform 背包 = 容器(win, "宝物背包");
        图(背包, "标题金线与菱形", "02_独立花饰与分隔线/0053_标题金线与菱形_895x13.png", 965, 175, 895, 13);
        文(背包, "宝物背包", "宝物背包", 967, 119, 145, 35, 35, 色("#133B34"), 406);
        文(背包, "件数", "18 件", 1130, 121, 62, 31, 25, 色("#284E44"));
        Button 一键分解 = 按钮(背包, "一键分解Button", 1698, 108, 169, 63, null);
        图(一键分解.transform, "操作按钮", "03_按钮与状态/0118_操作按钮_169x63.png", 0, 0, 169, 63);
        文(一键分解.transform, "文字", "一键分解", 30, 18, 108, 27, 26, 色("#FFEDC6"), 878);

        RectTransform 背包滚动 = 节点(背包, "Scroll View");
        定位(背包滚动, 960, 199, 912, 590);
        Image 背包滚动图 = 背包滚动.gameObject.AddComponent<Image>();
        背包滚动图.color = new Color(1, 1, 1, 0);
        背包滚动图.raycastTarget = true;
        背包滚动.gameObject.AddComponent<RectMask2D>();
        ScrollRect 背包拖拽 = 背包滚动.gameObject.AddComponent<ScrollRect>();
        背包拖拽.horizontal = false;
        背包拖拽.vertical = true;
        背包拖拽.movementType = ScrollRect.MovementType.Clamped;
        背包拖拽.scrollSensitivity = 30;
        背包拖拽.viewport = 背包滚动;

        RectTransform 背包内容 = 节点(背包滚动, "Content");
        背包内容.anchorMin = new Vector2(0, 1);
        背包内容.anchorMax = new Vector2(1, 1);
        背包内容.pivot = new Vector2(0.5f, 1);
        背包内容.anchoredPosition = Vector2.zero;
        背包内容.sizeDelta = Vector2.zero;
        GridLayoutGroup 背包排布 = 背包内容.gameObject.AddComponent<GridLayoutGroup>();
        背包排布.cellSize = new Vector2(152, 199);
        背包排布.spacing = Vector2.zero;
        背包排布.padding = new RectOffset(0, 0, 10, 0);
        背包排布.startCorner = GridLayoutGroup.Corner.UpperLeft;
        背包排布.startAxis = GridLayoutGroup.Axis.Horizontal;
        背包排布.childAlignment = TextAnchor.UpperLeft;
        背包排布.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        背包排布.constraintCount = 6;
        ContentSizeFitter 背包适配 = 背包内容.gameObject.AddComponent<ContentSizeFitter>();
        背包适配.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        背包拖拽.content = 背包内容;

        // ---------- 宝物详情
        Transform 详情区 = 容器(win, "宝物详情");
        图(详情区, "详情底框", "05_面板与条目/0034_详情底框_907x225.png", 960, 808, 907, 225);
        图(详情区, "详情圆托", "04_品质与物品/0175_详情圆托_168x168.png", 990, 838, 168, 168);
        Image 详情bg = 纯色(详情区, "bg", 960, 808, 907, 225, new Color(1, 1, 1, 0));
        Image 详情icon = 空图(详情区, "icon", 1026, 858, 94, 131);
        TextMeshProUGUI 详情名 = 文(详情区, "name", "聚灵葫芦", 1180, 854, 149, 37, 36, 色("#1D413B"));
        图(详情区, "品级签", "04_品质与物品/0176_详情品级签_62x30.png", 1346, 858, 62, 30);
        TextMeshProUGUI 详情品质 = 文(详情区, "品质", "稀有", 1346, 860, 62, 24, 20, 色("#65320B"));
        TextMeshProUGUI 详情效果 = 文(详情区, "效果", "全局灵气收益 +8%", 1180, 908, 320, 32, 25, 色("#173E34"));
        详情效果.alignment = TextAlignmentOptions.Left;
        文(详情区, "合计", "已佩戴 2 件　合计 +16%", 1180, 956, 260, 26, 21, 色("#365047"));
        Button 分解 = 按钮(详情区, "分解Button", 1509, 883, 149, 78, null);
        图(分解.transform, "底", "03_按钮与状态/0119_操作按钮_149x78.png", 0, 0, 149, 78);
        文(分解.transform, "文字", "分解", 47, 26, 55, 27, 26, 色("#F1DDB1"), 78);
        Button 佩戴 = 按钮(详情区, "佩戴Button", 1660, 881, 179, 82, null);
        图(佩戴.transform, "底", "03_按钮与状态/0120_操作按钮_179x82.png", 0, 0, 179, 82);
        文(佩戴.transform, "文字", "佩戴", 62, 28, 55, 27, 26, 色("#F1DDB1"), 404);

        重建改名弹窗(canvas, "宝物方案改名弹窗", 940, 941, log);

        if (含分解弹窗) 重建宝物分解弹窗(win, log);

        图(win, "界面外框", "02_独立花饰与分隔线/0011_界面外框_1902x1062.png", 9, 9, 1902, 1062);

        // ---------- 接线
        宝物弹窗 组件 = win.GetComponent<宝物弹窗>();
        if (组件 == null)
        {
            log.AppendLine("缺组件：宝物弹窗");
            return;
        }

        SerializedObject so = new SerializedObject(组件);
        void 设(string 字段名, Object 值)
        {
            SerializedProperty p = so.FindProperty(字段名);
            if (p == null) log.AppendLine("宝物缺字段：" + 字段名);
            else p.objectReferenceValue = 值;
        }

        设("exitbutton", 关闭);
        设("详情Button", 详情);
        设("开采页签", 导航页签[0]);
        设("招募页签", 导航页签[1]);
        设("矿工页签", 导航页签[2]);
        设("矿洞页签", 导航页签[3]);
        设("背包页签", 导航页签[4]);
        设("分解Button", 分解);
        设("一键分解Button", 一键分解);
        设("佩戴Button", 佩戴);
        设("宝物碎片", 碎片数值);
        for (int i = 0; i < 4; i++)
        {
            设("方案" + "一二三四"[i] + "Text", 方案文本[i]);
            设("方案" + "一二三四"[i] + "Button", 方案按钮[i]);
            设("方案" + "一二三四"[i] + "改名Button", 改名);
        }
        设("当前佩戴obj", 佩戴格.gameObject);
        设("宝物背包obj", 背包内容.gameObject);
        设("全局效果obj", 效果内容.gameObject);
        设("宝物信息Obj", 详情区.gameObject);
        设("bg", 详情bg);
        设("icon", 详情icon);
        设("name", 详情名);
        设("品质", 详情品质);
        设("效果", 详情效果);

        Transform 改名弹窗节点 = canvas.Find("宝物方案改名弹窗");
        设("宝物方案改名弹窗", 改名弹窗节点 == null ? null : 改名弹窗节点.GetComponent<宝物方案改名弹窗>());

        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // ---------------------------------------------------------------- 宝物分解（窗口24 浮层）

    [MenuItem("工具/灵矿场宝物分解拼装")]
    public static void 菜单执行宝物分解()
    {
        Debug.Log(执行宝物分解());
    }

    /// <summary>宝物分解（窗口24）：宝物佩戴整页 + 前置的分解确认浮层（默认隐藏，仅美术）。</summary>
    public static string 执行宝物分解()
    {
        字体 = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(字体路径);
        提亮材质 = AssetDatabase.LoadAssetAtPath<Material>(提亮材质路径);
        StringBuilder log = new StringBuilder();
        if (字体 == null) log.AppendLine("字体缺失");
        if (提亮材质 == null) log.AppendLine("提亮材质缺失");

        导入改动 = 0;
        规范切图导入(log);
        规范共享导入(log);
        if (导入改动 > 0)
        {
            log.AppendLine("切图刚重新导入，为避免引用丢失，请再执行一次");
            return log.ToString();
        }

        重建当前佩戴宝物item(log);
        重建宝物背包item(log);
        重建全局效果item(log);

        GameObject root = PrefabUtility.LoadPrefabContents(预制体路径);
        try
        {
            Transform canvas = root.transform.GetChild(0);
            重建宝物页(canvas, log, true);
            PrefabUtility.SaveAsPrefabAsset(root, 预制体路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        log.AppendLine("完成");
        return log.ToString();
    }

    /// <summary>分解确认浮层：叠在宝物弹窗内、「界面外框」之下，默认隐藏。</summary>
    static void 重建宝物分解弹窗(Transform win, StringBuilder log)
    {
        Transform 浮层 = 容器(win, "宝物分解弹窗");
        图(浮层, "背景遮罩", "01_固定底图/0014_背景遮罩_1920x1080.png", 0, 0, 1920, 1080);
        图(浮层, "弹窗底框", "01_固定底图/0038_弹窗底框_837x693.png", 542, 204, 837, 693);
        图(浮层, "弹窗页眉", "01_固定底图/0039_弹窗页眉_685x82.png", 618, 268, 685, 82);
        图(浮层, "页眉分隔线", "02_独立花饰与分隔线/0054_横向分隔线_685x2.png", 618, 348, 685, 2);
        图(浮层, "标题两侧花饰", "02_独立花饰与分隔线/0055_标题两侧花饰_322x11.png", 799, 303, 322, 11);
        文(浮层, "标题", "宝物分解", 892, 291, 136, 34, 33, 色("#FFDE9D"), 881);
        Button 关闭 = 按钮(浮层, "关闭Button", 1248, 299, 20, 20, null);
        图(关闭.transform, "关闭按钮", "03_按钮与状态/0050_关闭按钮_20x20.png", 0, 0, 20, 20);

        Image 图标 = 空图(浮层, "icon", 919, 398, 79, 120);
        图标.preserveAspect = true;
        TextMeshProUGUI 宝物名 = 文(浮层, "name", "聚灵葫芦", 898, 552, 124, 31, 30, 色("#233F3B"));

        文(浮层, "分解后将获得", "分解后将获得", 811, 607, 144, 28, 23, 色("#233F3B"), 882);
        图美术(浮层, "碎片图标", 碎片图标路径, 939, 606, 38, 26);
        TextMeshProUGUI 碎片数 = 文(浮层, "碎片数量", "20", 985, 601, 27, 28, 23, 色("#233F3B"));
        文(浮层, "碎片单位", "宝物碎片", 1011, 607, 98, 28, 23, 色("#233F3B"), 405);
        文(浮层, "分解后无法恢复", "分解后无法恢复", 892, 654, 136, 23, 19, 色("#963F30"), 883);

        图(浮层, "底部金线", "02_独立花饰与分隔线/0056_横向分隔线_685x1.png", 618, 712, 685, 1);
        Button 取消 = 按钮(浮层, "取消Button", 739, 730, 210, 70, null);
        图(取消.transform, "底", "03_按钮与状态/0123_操作按钮_210x70.png", 0, 0, 210, 70);
        文(取消.transform, "文字", "取消", 77, 19, 55, 27, 26, 色("#FFEDC6"), 740);
        Button 确认 = 按钮(浮层, "确认分解Button", 970, 728, 214, 74, null);
        图(确认.transform, "底", "03_按钮与状态/0124_操作按钮_214x74.png", 0, 0, 214, 74);
        文(确认.transform, "文字", "确认分解", 52, 21, 109, 27, 26, 色("#FFEDC6"), 884);

        浮层.gameObject.SetActive(false);
        log.AppendLine("分解浮层：icon/name/碎片数量 为美术占位，运行时由脚本填充");
    }

    // ---------------------------------------------------------------- 改名弹窗（宝物方案 / 矿工）

    [MenuItem("工具/灵矿场改名弹窗拼装")]
    public static void 菜单执行改名弹窗()
    {
        Debug.Log(执行改名弹窗());
    }

    /// <summary>重建 宝物方案改名弹窗 / 矿工改名弹窗：底框、页眉、金线与操作按钮沿用 宝物分解弹窗。</summary>
    public static string 执行改名弹窗()
    {
        字体 = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(字体路径);
        提亮材质 = AssetDatabase.LoadAssetAtPath<Material>(提亮材质路径);
        StringBuilder log = new StringBuilder();
        if (字体 == null) log.AppendLine("字体缺失");
        if (提亮材质 == null) log.AppendLine("提亮材质缺失");

        GameObject root = PrefabUtility.LoadPrefabContents(预制体路径);
        try
        {
            Transform canvas = root.transform.GetChild(0);
            重建改名弹窗(canvas, "宝物方案改名弹窗", 940, 941, log);
            重建改名弹窗(canvas, "矿工改名弹窗", 942, 943, log);
            PrefabUtility.SaveAsPrefabAsset(root, 预制体路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        log.AppendLine("完成");
        return log.ToString();
    }

    /// <summary>改名弹窗：837x693 弹窗底框 + 页眉花饰 + 中间输入框 + 金线下一对操作按钮。</summary>
    static Transform 重建改名弹窗(Transform canvas, string 节点名, int 标题Key, int 提示Key, StringBuilder log)
    {
        Transform 旧 = canvas.Find(节点名);
        GameObject 输入框 = null;
        if (旧 != null)
        {
            // 旧输入框的 Text Area / 占位 / 光标结构可直接复用，不必重拼 TMP_InputField
            TMP_InputField 旧组件 = 旧.GetComponentInChildren<TMP_InputField>(true);
            if (旧组件 != null) 输入框 = Object.Instantiate(旧组件.gameObject);
            Object.DestroyImmediate(旧.gameObject);
        }

        RectTransform 根 = 节点(canvas, 节点名);
        根.anchorMin = Vector2.zero;
        根.anchorMax = Vector2.one;
        根.pivot = new Vector2(0.5f, 0.5f);
        根.offsetMin = Vector2.zero;
        根.offsetMax = Vector2.zero;

        纯色(根, "背景遮罩", 0, 0, 1920, 1080, new Color(0f, 0f, 0f, 0.55f));
        Button 遮罩 = 按钮(根, "mask", 0, 0, 1920, 1080, null);

        Image 底框 = 图(根, "弹窗底框", "01_固定底图/0038_弹窗底框_837x693.png", 542, 204, 837, 693);
        底框.raycastTarget = true; // 吃掉弹窗内的点击，避免落到遮罩上把弹窗关掉
        图(根, "弹窗页眉", "01_固定底图/0039_弹窗页眉_685x82.png", 618, 268, 685, 82);
        图(根, "页眉分隔线", "02_独立花饰与分隔线/0054_横向分隔线_685x2.png", 618, 348, 685, 2);
        图(根, "标题两侧花饰", "02_独立花饰与分隔线/0055_标题两侧花饰_322x11.png", 799, 303, 322, 11);
        文(根, "标题", 多语言Config.多语言配置[标题Key].简体中文, 852, 293, 216, 34, 30, 色("#FFDE9D"), 标题Key);

        TextMeshProUGUI 标签 = 文(根, "名称标签", "名称", 700, 458, 120, 30, 23, 色("#6B5B3E"), 87);
        标签.alignment = TextAlignmentOptions.Left;
        图(根, "输入框底", "05_面板与条目/0014_属性下限框_512x107.png", 700, 500, 520, 96);
        图(根, "输入笔图标", "03_按钮与状态/0114_重命名方案图标_20x20.png", 748, 538, 20, 20);

        TMP_InputField 输入 = null;
        if (输入框 != null)
        {
            RectTransform 输入rt = (RectTransform)输入框.transform;
            输入rt.SetParent(根, false);
            // 旧输入框是居中锚点，必须重置成左上锚点，否则整块输入区会跑到画布外
            输入rt.anchorMin = new Vector2(0, 1);
            输入rt.anchorMax = new Vector2(0, 1);
            输入rt.pivot = new Vector2(0, 1);
            输入rt.localScale = Vector3.one;
            定位(输入rt, 736, 518, 448, 60);
            输入框.name = "input";

            Image 输入底 = 输入框.GetComponent<Image>();
            if (输入底 != null)
            {
                输入底.sprite = null;
                输入底.color = new Color(1, 1, 1, 0);
            }

            Transform 文本区 = 输入框.transform.Find("Text Area");
            if (文本区 != null)
            {
                RectTransform 区rt = (RectTransform)文本区;
                区rt.anchorMin = Vector2.zero;
                区rt.anchorMax = Vector2.one;
                区rt.pivot = new Vector2(0.5f, 0.5f);
                区rt.offsetMin = new Vector2(44, 4);
                区rt.offsetMax = new Vector2(-14, -4);

                // 占位/正文原来是 0 尺寸矩形，撑满 Text Area 才能显示
                foreach (string 子 in new[] { "Placeholder", "Text" })
                {
                    Transform 子节点 = 文本区.Find(子);
                    if (子节点 == null) continue;
                    RectTransform 子rt = (RectTransform)子节点;
                    子rt.anchorMin = Vector2.zero;
                    子rt.anchorMax = Vector2.one;
                    子rt.pivot = new Vector2(0.5f, 0.5f);
                    子rt.offsetMin = Vector2.zero;
                    子rt.offsetMax = Vector2.zero;
                }
            }

            输入 = 输入框.GetComponent<TMP_InputField>();
            if (输入 != null)
            {
                输入.text = "";
                输入.customCaretColor = true;
                输入.caretColor = 色("#233F3B");
                输入.caretWidth = 2;
                输入.selectionColor = new Color(0.35f, 0.62f, 0.55f, 0.35f);

                if (输入.textComponent != null)
                {
                    TMP_Text 正文 = 输入.textComponent;
                    正文.font = 字体;
                    正文.fontSize = 27;
                    if (字体 != null) 正文.fontSharedMaterial = 字体.material;
                    正文.color = 色("#233F3B");
                    正文.alignment = TextAlignmentOptions.MidlineLeft;
                    正文.margin = Vector4.zero;
                    正文.enableAutoSizing = false;
                }

                // 克隆下来的旧占位文字不参与重绘，这里按项目规范重建一个 TMP 占位
                Transform 旧占位 = 文本区 == null ? null : 文本区.Find("Placeholder");
                if (旧占位 != null) Object.DestroyImmediate(旧占位.gameObject);
                Transform 占位父 = 文本区 != null ? 文本区 : 输入框.transform;
                TextMeshProUGUI 占位 = 文(占位父, "Placeholder",
                    多语言Config.多语言配置[提示Key].简体中文, 0, 0, 0, 0, 23, 色("#8A8265"), 提示Key);
                RectTransform 占位rt = (RectTransform)占位.transform;
                占位rt.anchorMin = Vector2.zero;
                占位rt.anchorMax = Vector2.one;
                占位rt.pivot = new Vector2(0.5f, 0.5f);
                占位rt.offsetMin = Vector2.zero;
                占位rt.offsetMax = Vector2.zero;
                占位.alignment = TextAlignmentOptions.MidlineLeft;
                占位.transform.SetAsFirstSibling();
                输入.placeholder = 占位;
            }
        }
        else
        {
            log.AppendLine("改名弹窗：" + 节点名 + " 未找到旧输入框，input 字段留空");
        }

        图(根, "底部金线", "02_独立花饰与分隔线/0056_横向分隔线_685x1.png", 618, 712, 685, 1);
        Button 取消 = 按钮(根, "取消Button", 739, 730, 210, 70, null);
        图(取消.transform, "底", "03_按钮与状态/0123_操作按钮_210x70.png", 0, 0, 210, 70);
        文(取消.transform, "文字", "取消", 77, 19, 55, 27, 26, 色("#FFEDC6"), 740);
        Button 确认 = 按钮(根, "确认Button", 970, 728, 214, 74, null);
        图(确认.transform, "底", "03_按钮与状态/0124_操作按钮_214x74.png", 0, 0, 214, 74);
        文(确认.transform, "文字", "确认", 79, 21, 55, 27, 26, 色("#FFEDC6"), 112);

        Transform 宝物节点 = canvas.Find("宝物弹窗");
        宝物弹窗 宝物 = 宝物节点 == null ? null : 宝物节点.GetComponent<宝物弹窗>();
        Transform 管理节点 = canvas.Find("矿工管理弹窗");
        矿工管理弹窗 管理 = 管理节点 == null ? null : 管理节点.GetComponent<矿工管理弹窗>();

        if (节点名 == "宝物方案改名弹窗")
        {
            宝物方案改名弹窗 组件 = 根.gameObject.AddComponent<宝物方案改名弹窗>();
            组件.确认Button = 确认;
            组件.取消Button = 取消;
            组件.maskButton = 遮罩;
            组件.input = 输入;
            if (宝物 != null) 宝物.宝物方案改名弹窗 = 组件;
        }
        else
        {
            矿工改名弹窗 组件 = 根.gameObject.AddComponent<矿工改名弹窗>();
            组件.确认Button = 确认;
            组件.取消Button = 取消;
            组件.maskButton = 遮罩;
            组件.input = 输入;
            if (管理 != null) 管理.矿工改名弹窗 = 组件;
        }

        根.SetAsLastSibling();
        根.gameObject.SetActive(false);
        log.AppendLine("改名弹窗：" + 节点名 + " 已按宝物分解弹窗美术重建");
        return 根;
    }

    [MenuItem("工具/灵矿场改名弹窗截图")]
    public static void 菜单截图改名弹窗()
    {
        Debug.Log(截图改名弹窗("D:/TFSSS", "宝物方案改名弹窗", "宝物弹窗"));
        Debug.Log(截图改名弹窗("D:/TFSSS", "矿工改名弹窗", "矿工管理弹窗"));
    }

    /// <summary>改名弹窗对照截图：底层页面作背景，叠加改名弹窗。</summary>
    public static string 截图改名弹窗(string 输出目录, string 弹窗名, string 背景页名)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(预制体路径);
        GameObject go = Object.Instantiate(prefab);
        Transform canvas = go.transform.GetChild(0);
        foreach (Transform c in canvas) c.gameObject.SetActive(false);
        Transform 背景 = canvas.Find(背景页名);
        if (背景 != null) 背景.gameObject.SetActive(true);

        Transform 弹窗 = canvas.Find(弹窗名);
        if (弹窗 == null) return "缺节点：" + 弹窗名;
        弹窗.gameObject.SetActive(true);
        弹窗.SetAsLastSibling();

        void 置层(Transform t)
        {
            t.gameObject.layer = 5;
            foreach (Transform c in t) 置层(c);
        }
        置层(go.transform);

        GameObject 相机节点 = new GameObject("改名弹窗截图相机", typeof(Camera));
        Camera 相机 = 相机节点.GetComponent<Camera>();
        相机.orthographic = true;
        相机.orthographicSize = 5.4f;
        相机.cullingMask = 1 << 5;
        相机.clearFlags = CameraClearFlags.SolidColor;
        相机.backgroundColor = new Color(0.08f, 0.1f, 0.09f, 1);
        相机节点.transform.position = new Vector3(0, 0, -10);
        相机节点.transform.rotation = Quaternion.identity;

        Canvas 画布 = canvas.GetComponent<Canvas>();
        画布.renderMode = RenderMode.ScreenSpaceCamera;
        画布.worldCamera = 相机;
        画布.planeDistance = 20;
        画布.scaleFactor = 1;
        CanvasScaler 缩放 = canvas.GetComponent<CanvasScaler>();
        if (缩放 != null)
        {
            缩放.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            缩放.scaleFactor = 1;
        }

        // 编辑态截图不会自动跑 TMP 的延迟重建，这里强制刷一遍字形
        foreach (TMP_Text 文本 in go.GetComponentsInChildren<TMP_Text>(true)) 文本.ForceMeshUpdate();
        Canvas.ForceUpdateCanvases();
        RenderTexture rt = new RenderTexture(1920, 1080, 24);
        相机.targetTexture = rt;
        相机.Render();
        RenderTexture.active = rt;
        Texture2D tex = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0);
        tex.Apply();
        System.IO.File.WriteAllBytes(输出目录 + "/灵矿场" + 弹窗名 + "_拼装对照.png", tex.EncodeToPNG());
        RenderTexture.active = null;
        相机.targetTexture = null;
        Object.DestroyImmediate(rt);
        Object.DestroyImmediate(tex);

        Object.DestroyImmediate(go);
        Object.DestroyImmediate(相机节点);
        return "截图完成";
    }

    // ---------------------------------------------------------------- 装备分解（窗口14）

    [MenuItem("工具/灵矿场装备分解拼装")]
    public static void 菜单执行装备分解()
    {
        Debug.Log(执行装备分解());
    }

    /// <summary>装备分解（窗口14）：重建 canvas 下的 矿工装备分解弹窗 浮层，并接线原脚本字段。</summary>
    public static string 执行装备分解()
    {
        字体 = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(字体路径);
        提亮材质 = AssetDatabase.LoadAssetAtPath<Material>(提亮材质路径);
        StringBuilder log = new StringBuilder();
        if (字体 == null) log.AppendLine("字体缺失");
        if (提亮材质 == null) log.AppendLine("提亮材质缺失");

        导入改动 = 0;
        规范切图导入(log);
        规范共享导入(log);
        if (导入改动 > 0)
        {
            log.AppendLine("切图刚重新导入，为避免引用丢失，请再执行一次");
            return log.ToString();
        }

        GameObject root = PrefabUtility.LoadPrefabContents(预制体路径);
        try
        {
            Transform canvas = root.transform.GetChild(0);
            重建装备分解弹窗(canvas, log);
            PrefabUtility.SaveAsPrefabAsset(root, 预制体路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        log.AppendLine("完成");
        return log.ToString();
    }

    /// <summary>复选行：整行 Button（底图亮暗），子节点 勾选方框/勾选标识/文字，文字由脚本运行时填充。</summary>
    static Button 复选行(Transform parent, string name, string 文本, float x, float y, float w, bool 勾选)
    {
        Button 行 = 按钮(parent, name, x, y, w, 54, null);
        Image 底 = 行.GetComponent<Image>();
        底.sprite = 载图(勾选 ? "03_按钮与状态/0064_复选行_196x54.png" : "03_按钮与状态/0051_复选行_196x54.png");
        底.color = Color.white;
        底.type = Image.Type.Simple;
        图(行.transform, "勾选方框", 勾选 ? "03_按钮与状态/0055_勾选方框_27x27.png" : "03_按钮与状态/0052_勾选方框_27x27.png", 14, 13, 27, 27);
        Image 对勾 = 图(行.transform, "勾选标识", "03_按钮与状态/0056_勾选标识_19x15.png", 18, 18, 19, 15);
        对勾.gameObject.SetActive(勾选);
        TextMeshProUGUI t = 文(行.transform, "文字", 文本, 55, 12, 47, 28, 23, 色("#233F3B"));
        t.alignment = TextAlignmentOptions.Left;
        return 行;
    }

    static void 重建装备分解弹窗(Transform canvas, StringBuilder log)
    {
        Transform win = canvas.Find("矿工装备分解弹窗");
        if (win == null)
        {
            log.AppendLine("缺节点：矿工装备分解弹窗");
            return;
        }

        RectTransform 根 = win as RectTransform;
        if (根 == null) { 根 = win.gameObject.AddComponent<RectTransform>(); win = 根; }
        根.anchorMin = Vector2.zero;
        根.anchorMax = Vector2.one;
        根.pivot = new Vector2(0.5f, 0.5f);
        根.offsetMin = Vector2.zero;
        根.offsetMax = Vector2.zero;
        清空(win);

        // ---------- 遮罩（点击关闭）
        Image 遮罩图 = 图(win, "mask", "01_固定底图/0014_背景遮罩_1920x1080.png", 0, 0, 1920, 1080);
        Button 遮罩 = 加按钮(遮罩图);

        // ---------- 弹窗骨架
        图(win, "弹窗底框", "01_固定底图/0021_弹窗底框_1430x736.png", 245, 183, 1430, 736);
        图(win, "弹窗页眉", "01_固定底图/0022_弹窗页眉_1278x82.png", 321, 247, 1278, 82);
        图(win, "页眉分隔线", "02_独立花饰与分隔线/0019_横向分隔线_1278x2.png", 321, 327, 1278, 2);
        图(win, "标题两侧花饰", "02_独立花饰与分隔线/0028_标题两侧花饰_322x11.png", 799, 281, 322, 11);
        文(win, "标题", "装备分解", 892, 270, 136, 33, 33, 色("#FFDE9D"), 885);
        Button 关闭 = 按钮(win, "关闭Button", 1531, 264, 46, 47, null);
        图(关闭.transform, "关闭按钮", "03_按钮与状态/0050_关闭按钮_20x20.png", 13, 14, 20, 20);

        float[] 列x = { 521, 732, 942, 1153, 1363 };
        float[] 列宽 = { 196, 195, 196, 195, 196 };
        string[] 品质名 = { "普通", "稀有", "罕见", "神话", "永恒" };
        string[] 阶数名 = { "一阶", "二阶", "三阶", "四阶", "五阶", "六阶", "七阶", "八阶", "九阶", "十阶" };

        // ---------- 装备品质（前4选中，永恒不选）
        图(win, "品质分隔线", "02_独立花饰与分隔线/0021_横向分隔线_1198x1.png", 361, 447, 1198, 1);
        文(win, "装备品质", "装备品质", 361, 386, 108, 27, 26, 色("#79512A"), 886);
        Button[] 品质按钮 = new Button[5];
        for (int i = 0; i < 5; i++)
            品质按钮[i] = 复选行(win, "品质_" + 品质名[i], 品质名[i], 列x[i], 371, 列宽[i], i < 4);

        // ---------- 装备阶数（一~九选中，十不选）
        图(win, "阶数分隔线", "02_独立花饰与分隔线/0021_横向分隔线_1198x1.png", 361, 615, 1198, 1);
        文(win, "装备阶数", "装备阶数", 361, 519, 108, 27, 26, 色("#79512A"), 887);
        Button[] 阶数按钮 = new Button[10];
        for (int i = 0; i < 10; i++)
        {
            int 列 = i % 5;
            float y = i < 5 ? 470 : 539;
            阶数按钮[i] = 复选行(win, "阶数_" + 阶数名[i], 阶数名[i], 列x[列], y, 列宽[列], i < 9);
        }

        // ---------- 自动分解（全部不选）
        文(win, "自动分解", "自动分解", 361, 653, 108, 27, 26, 色("#79512A"), 796);
        Button[] 自动按钮 = new Button[5];
        for (int i = 0; i < 5; i++)
            自动按钮[i] = 复选行(win, "自动_" + 品质名[i], 品质名[i], 列x[i], 638, 列宽[i], false);

        // ---------- 底部操作
        图(win, "底部分隔线", "02_独立花饰与分隔线/0022_横向分隔线_1278x1.png", 321, 734, 1278, 1);
        Button 取消 = 按钮(win, "取消Button", 739, 752, 210, 70, null);
        图(取消.transform, "底", "03_按钮与状态/0081_操作按钮_210x70.png", 0, 0, 210, 70);
        文(取消.transform, "文字", "取消", 77, 19, 55, 26, 26, 色("#FFEDC6"), 740);
        Button 确认 = 按钮(win, "确认分解Button", 970, 750, 214, 74, null);
        图(确认.transform, "底", "03_按钮与状态/0082_操作按钮_214x74.png", 0, 0, 214, 74);
        文(确认.transform, "文字", "确认分解", 52, 21, 109, 26, 26, 色("#FFEDC6"), 884);

        // ---------- 接线
        矿工装备分解弹窗 组件 = win.GetComponent<矿工装备分解弹窗>();
        if (组件 == null)
        {
            log.AppendLine("缺组件：矿工装备分解弹窗");
            return;
        }

        SerializedObject so = new SerializedObject(组件);
        SerializedProperty 品质 = so.FindProperty("品质Button");
        SerializedProperty 阶数 = so.FindProperty("阶数Button");
        品质.arraySize = 5;
        阶数.arraySize = 10;
        for (int i = 0; i < 5; i++) 品质.GetArrayElementAtIndex(i).objectReferenceValue = 品质按钮[i];
        for (int i = 0; i < 10; i++) 阶数.GetArrayElementAtIndex(i).objectReferenceValue = 阶数按钮[i];
        so.FindProperty("分解Button").objectReferenceValue = 确认;
        so.FindProperty("maskButton").objectReferenceValue = 遮罩;
        string[] 自动字段 = { "矿工装备自动分解白", "矿工装备自动分解蓝", "矿工装备自动分解橙", "矿工装备自动分解红", "矿工装备自动分解彩" };
        for (int i = 0; i < 5; i++) so.FindProperty(自动字段[i]).objectReferenceValue = 自动按钮[i];
        so.ApplyModifiedPropertiesWithoutUndo();

        win.gameObject.SetActive(false);
        log.AppendLine("装备分解：品质5/阶数10/自动分解5/确认分解/mask 已接线；取消与关闭按钮为视觉（原脚本无字段）");
    }

    [MenuItem("工具/灵矿场装备分解截图")]
    public static void 菜单截图装备分解()
    {
        Debug.Log(截图装备分解("D:/TFSSS"));
    }

    /// <summary>装备分解对照截图：矿工管理页骨架 + 分解浮层（勾选态与设计稿一致）。</summary>
    public static string 截图装备分解(string 输出目录)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(预制体路径);
        GameObject go = Object.Instantiate(prefab);
        Transform canvas = go.transform.GetChild(0);
        foreach (Transform c in canvas) c.gameObject.SetActive(false);
        Transform 管理 = canvas.Find("矿工管理弹窗");
        if (管理 != null) 管理.gameObject.SetActive(true);
        Transform 分解 = canvas.Find("矿工装备分解弹窗");
        if (分解 == null) return "缺节点：矿工装备分解弹窗，请先执行装备分解拼装";
        分解.gameObject.SetActive(true);
        分解.SetAsLastSibling();

        void 置层(Transform t)
        {
            t.gameObject.layer = 5;
            foreach (Transform c in t) 置层(c);
        }
        置层(go.transform);

        GameObject 相机节点 = new GameObject("装备分解截图相机", typeof(Camera));
        Camera 相机 = 相机节点.GetComponent<Camera>();
        相机.orthographic = true;
        相机.orthographicSize = 5.4f;
        相机.cullingMask = 1 << 5;
        相机.clearFlags = CameraClearFlags.SolidColor;
        相机.backgroundColor = new Color(0.08f, 0.1f, 0.09f, 1);
        相机节点.transform.position = new Vector3(0, 0, -10);
        相机节点.transform.rotation = Quaternion.identity;

        Canvas 画布 = canvas.GetComponent<Canvas>();
        画布.renderMode = RenderMode.ScreenSpaceCamera;
        画布.worldCamera = 相机;
        画布.planeDistance = 20;
        画布.scaleFactor = 1;
        CanvasScaler 缩放 = canvas.GetComponent<CanvasScaler>();
        if (缩放 != null)
        {
            缩放.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            缩放.scaleFactor = 1;
        }

        Canvas.ForceUpdateCanvases();
        RenderTexture rt = new RenderTexture(1920, 1080, 24);
        相机.targetTexture = rt;
        相机.Render();
        RenderTexture.active = rt;
        Texture2D tex = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0);
        tex.Apply();
        System.IO.File.WriteAllBytes(输出目录 + "/灵矿场装备分解_拼装对照.png", tex.EncodeToPNG());
        RenderTexture.active = null;
        相机.targetTexture = null;
        Object.DestroyImmediate(rt);
        Object.DestroyImmediate(tex);

        Object.DestroyImmediate(go);
        Object.DestroyImmediate(相机节点);
        return "截图完成";
    }

    // ---------------------------------------------------------------- 装备信息（窗口20）

    const string 装备信息预制体路径 = "Assets/Resources/Prefabs/Window/灵矿场/装备信息弹窗.prefab";

    [MenuItem("工具/灵矿场装备信息拼装")]
    public static void 菜单执行装备信息()
    {
        Debug.Log(执行装备信息());
    }

    /// <summary>装备信息（窗口20）：重建 装备信息弹窗 预制体为右侧竖面板，沿用悬停跟随鼠标的弹出方式。</summary>
    public static string 执行装备信息()
    {
        字体 = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(字体路径);
        提亮材质 = AssetDatabase.LoadAssetAtPath<Material>(提亮材质路径);
        StringBuilder log = new StringBuilder();
        if (字体 == null) log.AppendLine("字体缺失");
        if (提亮材质 == null) log.AppendLine("提亮材质缺失");

        导入改动 = 0;
        规范切图导入(log);
        规范共享导入(log);
        if (导入改动 > 0)
        {
            log.AppendLine("切图刚重新导入，为避免引用丢失，请再执行一次");
            return log.ToString();
        }

        GameObject root = PrefabUtility.LoadPrefabContents(装备信息预制体路径);
        if (root == null)
        {
            log.AppendLine("缺预制体：装备信息弹窗");
            return log.ToString();
        }

        try
        {
            重建装备信息弹窗(root, log);
            PrefabUtility.SaveAsPrefabAsset(root, 装备信息预制体路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        log.AppendLine("完成");
        return log.ToString();
    }

    /// <summary>单条属性行：名称/数值/无暇/进度底+填充/区间下限与上限，挂 装备属性Item。</summary>
    static 装备属性Item 属性行(Transform parent, string 名称, float x, float y,
        string 名称示例, string 数值示例, string 左示例, string 右示例, string 填充图, float 填充宽)
    {
        RectTransform 行 = 节点(parent, 名称);
        定位(行, x, y, 418, 63);

        装备属性Item item = 行.gameObject.AddComponent<装备属性Item>();
        item.name = 文(行, "name", 名称示例, 0, 0, 74, 22, 18, 色("#233F3B"));
        item.name.alignment = TextAlignmentOptions.Left;
        item.count = 文(行, "count", 数值示例, 374, 0, 44, 23, 20, 色("#1D544C"));
        item.无暇 = 文(行, "无暇", "无暇", 275, 0, 64, 23, 16, 色("#233F3B"));
        item.无暇.gameObject.SetActive(false);

        图(行, "进度底", "06_进度组件/0014_进度底_523x10.png", 0, 29, 418, 8);
        Image 进度填充 = 图(行, "进度条", "06_进度组件/" + 填充图, 2, 25, 填充宽 * 0.8f, 16);
        填充(进度填充, 0.51f);
        item.进度条 = 进度填充;
        item.左值 = 文(行, "左值", 左示例, 0, 42, 24, 17, 14, 色("#233F3B"));
        item.右值 = 文(行, "右值", 右示例, 394, 42, 24, 17, 14, 色("#233F3B"));
        return item;
    }

    static void 重建装备信息弹窗(GameObject root, StringBuilder log)
    {
        RectTransform 根 = root.GetComponent<RectTransform>();
        根.anchorMin = new Vector2(0.5f, 0.5f);
        根.anchorMax = new Vector2(0.5f, 0.5f);
        根.pivot = new Vector2(0.5f, 0.5f);
        根.sizeDelta = new Vector2(604, 708);
        根.anchoredPosition = Vector2.zero;
        清空(root.transform);

        // ---------- 面板骨架（坐标已换算为相对面板左上角，整体 0.8 缩放）
        图(root.transform, "弹窗底框", "01_固定底图/0033_弹窗底框_755x885.png", 0, 0, 604, 708);
        图(root.transform, "弹窗页眉", "01_固定底图/0034_弹窗页眉_603x82.png", 61, 51, 482, 66);
        图(root.transform, "页眉分隔线", "02_独立花饰与分隔线/0036_横向分隔线_603x2.png", 61, 115, 482, 2);
        图(root.transform, "标题两侧花饰", "02_独立花饰与分隔线/0037_标题两侧花饰_321x11.png", 174, 79, 257, 9);
        文(root.transform, "标题", "装备信息", 247, 70, 110, 27, 26, 色("#FFDE9D"), 888);
        // 悬停弹窗内不能有可接收射线的按钮，否则指针进入面板会立刻触发退出而闪烁
        图(root.transform, "关闭按钮", "03_按钮与状态/0107_关闭按钮_20x20.png", 499, 76, 16, 16);

        // ---------- 物品概览
        图(root.transform, "面板", "05_面板与条目/0029_面板_521x130.png", 94, 133, 417, 104);
        Image 品质底 = 空图(root.transform, "bg", 171, 142, 93, 93);
        品质底.gameObject.SetActive(false);
        Image 图标 = 空图(root.transform, "icon", 171, 142, 93, 93);
        TextMeshProUGUI 名称 = 文(root.transform, "name", "太虚定乾坤盘", 282, 158, 149, 25, 24, 色("#233F3B"));
        名称.alignment = TextAlignmentOptions.Left;
        TextMeshProUGUI 副标题 = 文(root.transform, "类型count", "九阶 · 罗盘 · 荒品", 282, 189, 138, 22, 18, 色("#233F3B"));
        副标题.alignment = TextAlignmentOptions.Left;

        // 旧脚本仍会写入的字段，保留隐藏节点避免空引用
        TextMeshProUGUI 阶数 = 文(root.transform, "阶数", "九阶", 171, 142, 32, 16, 14, 色("#FFEBAE"));
        阶数.gameObject.SetActive(false);
        TextMeshProUGUI 介绍 = 文(root.transform, "info", "", 171, 240, 336, 32, 16, 色("#233F3B"));
        介绍.gameObject.SetActive(false);
        TextMeshProUGUI 粉尘 = 文(root.transform, "粉尘", "", 93, 552, 160, 19, 16, 色("#233F3B"));
        粉尘.gameObject.SetActive(false);

        // ---------- 四条属性（顺序与设计稿一致）
        装备属性Item[] 属性 = new 装备属性Item[4];
        属性[0] = 属性行(root.transform, "挖掘速度", 93, 246, "挖掘速度", "+150", "100", "200", "0015_进度填充_267x20.png", 523);
        属性[1] = 属性行(root.transform, "挖矿时间", 93, 322, "挖矿时间", "−3%", "1%", "5%", "0016_进度填充_267x21.png", 523);
        属性[2] = 属性行(root.transform, "成长速度", 93, 398, "成长速度", "+6", "2", "10", "0017_进度填充_267x20.png", 523);
        属性[3] = 属性行(root.transform, "固定收益", 93, 474, "固定收益", "+8", "4", "20", "0018_进度填充_137x21.png", 523);

        // ---------- 底部
        图(root.transform, "底部分隔线", "02_独立花饰与分隔线/0038_横向分隔线_603x1.png", 61, 560, 482, 1);
        图(root.transform, "前往洗炼按钮", "03_按钮与状态/0108_操作按钮_214x74.png", 217, 574, 171, 59);
        文(root.transform, "前往洗炼", "前往洗炼", 258, 590, 87, 22, 21, 色("#FFEDC6"), 889);
        // ---------- 接线
        装备信息弹窗 组件 = root.GetComponent<装备信息弹窗>();
        if (组件 == null)
        {
            log.AppendLine("缺组件：装备信息弹窗");
            return;
        }

        SerializedObject so = new SerializedObject(组件);
        so.FindProperty("bg").objectReferenceValue = 品质底;
        so.FindProperty("icon").objectReferenceValue = 图标;
        so.FindProperty("阶数").objectReferenceValue = 阶数;
        so.FindProperty("name").objectReferenceValue = 名称;
        so.FindProperty("类型count").objectReferenceValue = 副标题;
        so.FindProperty("info").objectReferenceValue = 介绍;
        SerializedProperty 属性列表 = so.FindProperty("属性");
        属性列表.arraySize = 4;
        for (int i = 0; i < 4; i++) 属性列表.GetArrayElementAtIndex(i).objectReferenceValue = 属性[i];
        so.FindProperty("粉尘").objectReferenceValue = 粉尘;
        so.ApplyModifiedPropertiesWithoutUndo();

        log.AppendLine("装备信息：bg/icon/阶数/name/类型count/info/属性x4/粉尘 已接线；关闭与前往洗炼为视觉按钮");
    }

    [MenuItem("工具/灵矿场装备信息截图")]
    public static void 菜单截图装备信息()
    {
        Debug.Log(截图装备信息("D:/TFSSS"));
    }

    /// <summary>装备信息对照截图：矿工管理页作背景，浮窗按设计稿位置（面板左上 1145,108）摆放。</summary>
    public static string 截图装备信息(string 输出目录)
    {
        GameObject 主预制体 = AssetDatabase.LoadAssetAtPath<GameObject>(预制体路径);
        GameObject 主实例 = Object.Instantiate(主预制体);
        Transform canvas = 主实例.transform.GetChild(0);
        foreach (Transform c in canvas) c.gameObject.SetActive(false);
        Transform 管理 = canvas.Find("矿工管理弹窗");
        if (管理 != null) 管理.gameObject.SetActive(true);

        GameObject 弹窗预制体 = AssetDatabase.LoadAssetAtPath<GameObject>(装备信息预制体路径);
        GameObject 弹窗 = Object.Instantiate(弹窗预制体, canvas);
        RectTransform 弹窗rt = 弹窗.GetComponent<RectTransform>();
        弹窗rt.anchorMin = new Vector2(0.5f, 0.5f);
        弹窗rt.anchorMax = new Vector2(0.5f, 0.5f);
        弹窗rt.pivot = new Vector2(0.5f, 0.5f);
        // 面板尺寸 604x708，左上角落在 (1145,108)
        弹窗rt.localPosition = new Vector2(1145f + 604f / 2f - 960f, -(108f + 708f / 2f - 540f));
        弹窗.transform.SetAsLastSibling();

        Sprite[] 罗盘 = Resources.LoadAll<Sprite>("Sprite/灵矿场/矿工装备/罗盘");
        弹窗.transform.Find("icon").GetComponent<Image>().sprite = 罗盘.Length > 8 ? 罗盘[8] : null;
        // 与设计稿一致：固定收益这条只占 26%
        弹窗.transform.Find("固定收益/进度条").GetComponent<Image>().fillAmount = 0.26f;

        void 置层(Transform t)
        {
            t.gameObject.layer = 5;
            foreach (Transform c in t) 置层(c);
        }
        置层(主实例.transform);

        GameObject 相机节点 = new GameObject("装备信息截图相机", typeof(Camera));
        Camera 相机 = 相机节点.GetComponent<Camera>();
        相机.orthographic = true;
        相机.orthographicSize = 5.4f;
        相机.cullingMask = 1 << 5;
        相机.clearFlags = CameraClearFlags.SolidColor;
        相机.backgroundColor = new Color(0.08f, 0.1f, 0.09f, 1);
        相机节点.transform.position = new Vector3(0, 0, -10);
        相机节点.transform.rotation = Quaternion.identity;

        Canvas 画布 = canvas.GetComponent<Canvas>();
        画布.renderMode = RenderMode.ScreenSpaceCamera;
        画布.worldCamera = 相机;
        画布.planeDistance = 20;
        画布.scaleFactor = 1;
        CanvasScaler 缩放 = canvas.GetComponent<CanvasScaler>();
        if (缩放 != null)
        {
            缩放.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            缩放.scaleFactor = 1;
        }

        Canvas.ForceUpdateCanvases();
        RenderTexture rt = new RenderTexture(1920, 1080, 24);
        相机.targetTexture = rt;
        相机.Render();
        RenderTexture.active = rt;
        Texture2D tex = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0);
        tex.Apply();
        System.IO.File.WriteAllBytes(输出目录 + "/灵矿场装备信息_拼装对照.png", tex.EncodeToPNG());
        RenderTexture.active = null;
        相机.targetTexture = null;
        Object.DestroyImmediate(rt);
        Object.DestroyImmediate(tex);

        Object.DestroyImmediate(主实例);
        Object.DestroyImmediate(相机节点);
        return "截图完成";
    }

    // ---------------------------------------------------------------- 装备洗炼（窗口21）

    [MenuItem("工具/灵矿场装备洗炼拼装")]
    public static void 菜单执行装备洗炼()
    {
        Debug.Log(执行装备洗炼());
    }

    /// <summary>装备洗炼（窗口21）：重建 canvas 下的 矿工装备洗练弹窗 浮层并接线原脚本字段。</summary>
    public static string 执行装备洗炼()
    {
        字体 = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(字体路径);
        提亮材质 = AssetDatabase.LoadAssetAtPath<Material>(提亮材质路径);
        StringBuilder log = new StringBuilder();
        if (字体 == null) log.AppendLine("字体缺失");
        if (提亮材质 == null) log.AppendLine("提亮材质缺失");

        导入改动 = 0;
        规范切图导入(log);
        规范共享导入(log);
        if (导入改动 > 0)
        {
            log.AppendLine("切图刚重新导入，为避免引用丢失，请再执行一次");
            return log.ToString();
        }

        GameObject root = PrefabUtility.LoadPrefabContents(预制体路径);
        try
        {
            Transform canvas = root.transform.GetChild(0);
            重建装备洗炼弹窗(canvas, log);
            PrefabUtility.SaveAsPrefabAsset(root, 预制体路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        log.AppendLine("完成");
        return log.ToString();
    }

    /// <summary>洗炼弹窗的锁按钮：底图 + 已锁定图标(仅锁住时显示) + 文字。</summary>
    static Button 洗炼锁(Transform parent, string name, float x, float y, bool 锁住)
    {
        Button 锁 = 按钮(parent, name, x, y, 132, 49, null);
        Image 底 = 锁.GetComponent<Image>();
        底.sprite = 载图(锁住 ? "03_按钮与状态/0109_已锁定底_131x48.png" : "03_按钮与状态/0111_未锁定底_131x48.png");
        底.color = Color.white;
        底.type = Image.Type.Simple;

        Image 图标 = 图(锁.transform, "已锁定图标", "03_按钮与状态/0110_已锁定图标_19x23.png", 23, 13, 19, 23);
        图标.gameObject.SetActive(锁住);

        TextMeshProUGUI 文本 = 文(锁.transform, "文字", 锁住 ? "已锁定" : "◇未锁定",
            锁住 ? 53 : 27, 锁住 ? 12 : 13, 78, 24, 20, 色(锁住 ? "#F8E5B5" : "#233F3B"));
        文本.alignment = TextAlignmentOptions.Left;
        return 锁;
    }

    static void 重建装备洗炼弹窗(Transform canvas, StringBuilder log)
    {
        Transform win = canvas.Find("矿工装备洗练弹窗");
        if (win == null)
        {
            log.AppendLine("缺节点：矿工装备洗练弹窗");
            return;
        }

        RectTransform 根 = win as RectTransform;
        if (根 == null) { 根 = win.gameObject.AddComponent<RectTransform>(); win = 根; }
        根.anchorMin = Vector2.zero;
        根.anchorMax = Vector2.one;
        根.pivot = new Vector2(0.5f, 0.5f);
        根.offsetMin = Vector2.zero;
        根.offsetMax = Vector2.zero;
        清空(win);

        // ---------- 遮罩
        Image 遮罩图 = 图(win, "mask", "01_固定底图/0014_背景遮罩_1920x1080.png", 0, 0, 1920, 1080);
        Button 遮罩 = 加按钮(遮罩图);

        // ---------- 弹窗骨架
        图(win, "弹窗底框", "01_固定底图/0035_弹窗底框_893x927.png", 514, 87, 893, 927);
        图(win, "弹窗页眉", "01_固定底图/0036_弹窗页眉_741x82.png", 590, 151, 741, 82);
        图(win, "页眉分隔线", "02_独立花饰与分隔线/0039_横向分隔线_741x2.png", 590, 231, 741, 2);
        图(win, "标题两侧花饰", "02_独立花饰与分隔线/0040_标题两侧花饰_322x11.png", 799, 186, 322, 11);
        文(win, "标题", "装备洗炼", 892, 174, 136, 34, 33, 色("#FFDE9D"), 890);
        Button 关闭 = 按钮(win, "关闭Button", 1262, 169, 47, 46, null);
        图(关闭.transform, "关闭按钮", "03_按钮与状态/0050_关闭按钮_20x20.png", 13, 13, 20, 20);

        // ---------- 物品概览
        图(win, "面板", "05_面板与条目/0030_面板_659x130.png", 631, 253, 659, 130);
        Image 品质底 = 空图(win, "bg", 797, 264, 116, 116);
        品质底.gameObject.SetActive(false);
        Image 图标 = 空图(win, "icon", 797, 264, 116, 116);
        TextMeshProUGUI 名称 = 文(win, "name", "太虚定乾坤盘", 934, 284, 187, 31, 30, 色("#233F3B"));
        名称.alignment = TextAlignmentOptions.Left;
        TextMeshProUGUI 副标题 = 文(win, "类型count", "九阶 · 罗盘 · 荒品", 934, 323, 172, 28, 23, 色("#233F3B"));
        副标题.alignment = TextAlignmentOptions.Left;

        TextMeshProUGUI 阶数 = 文(win, "阶数", "九阶", 797, 264, 40, 20, 18, 色("#FFEBAE"));
        阶数.gameObject.SetActive(false);
        TextMeshProUGUI 介绍 = 文(win, "info", "", 797, 380, 300, 20, 18, 色("#233F3B"));
        介绍.gameObject.SetActive(false);

        // ---------- 四条属性 + 锁（视觉顺序：挖掘速度/挖矿时间/成长速度/固定收益）
        string[] 行名 = { "挖掘速度", "挖矿时间", "成长速度", "固定收益" };
        float[] 行y = { 395, 490, 584, 679 };
        string[] 数值示例 = { "+150", "−3%", "+6", "+8" };
        string[] 左示例 = { "100", "1%", "2", "4" };
        string[] 右示例 = { "200", "5%", "10", "20" };
        string[] 填充图 = { "0020_进度填充_257x20.png", "0021_进度填充_257x21.png", "0022_进度填充_257x20.png", "0023_进度填充_132x21.png" };
        bool[] 锁定示例 = { true, false, false, false };

        装备属性Item[] 属性 = new 装备属性Item[4];
        Button[] 锁按钮 = new Button[4];
        for (int i = 0; i < 4; i++)
        {
            锁按钮[i] = 洗炼锁(win, "锁_" + 行名[i], 629, 行y[i] + 10, 锁定示例[i]);

            RectTransform 行 = 节点(win, 行名[i]);
            定位(行, 785, 行y[i], 505, 79);
            装备属性Item item = 行.gameObject.AddComponent<装备属性Item>();
            item.name = 文(行, "name", 行名[i], 0, 0, 93, 28, 23, 色("#233F3B"));
            item.name.alignment = TextAlignmentOptions.Left;
            item.count = 文(行, "count", 数值示例[i], 450, 0, 56, 29, 25, 色("#1D544C"));
            item.无暇 = 文(行, "无暇", "无暇", 300, 0, 80, 29, 20, 色("#233F3B"));
            item.无暇.gameObject.SetActive(false);
            图(行, "进度底", "06_进度组件/0019_进度底_505x10.png", 1, 36, 505, 10);
            Image 进度填充 = 图(行, "进度条", "06_进度组件/" + 填充图[i], 3, 31, 505, 20);
            填充(进度填充, 0.51f);
            item.进度条 = 进度填充;
            item.左值 = 文(行, "左值", 左示例[i], 0, 52, 31, 21, 18, 色("#233F3B"));
            item.右值 = 文(行, "右值", 右示例[i], 475, 52, 31, 21, 18, 色("#233F3B"));
            属性[i] = item;
        }

        // ---------- 洗炼消耗
        图(win, "消耗分隔线", "02_独立花饰与分隔线/0041_横向分隔线_661x1.png", 630, 808, 661, 1);
        文(win, "洗炼消耗", "洗炼消耗", 629, 773, 93, 28, 23, 色("#233F3B"), 893);
        图(win, "灵石图标", "图标/灵石_19x20.png", 1197, 775, 19, 20);
        TextMeshProUGUI 需要粉尘 = 文(win, "需要矿工粉尘", "100万", 1225, 770, 66, 29, 25, 色("#1D544C"));
        需要粉尘.alignment = TextAlignmentOptions.Left;
        TextMeshProUGUI 当前粉尘 = 文(win, "当前矿工粉尘", "", 629, 740, 200, 24, 20, 色("#233F3B"));
        当前粉尘.gameObject.SetActive(false);

        // ---------- 底部
        图(win, "底部分隔线", "02_独立花饰与分隔线/0042_横向分隔线_741x1.png", 590, 829, 741, 1);
        Button 洗炼 = 按钮(win, "洗炼Button", 853, 846, 214, 74, null);
        图(洗炼.transform, "底", "03_按钮与状态/0112_操作按钮_214x74.png", 0, 0, 214, 74);
        文(洗炼.transform, "文字", "洗炼", 80, 20, 54, 27, 26, 色("#FFEDC6"), 877);

        // ---------- 接线
        矿工装备洗练弹窗 组件 = win.GetComponent<矿工装备洗练弹窗>();
        if (组件 == null)
        {
            log.AppendLine("缺组件：矿工装备洗练弹窗");
            return;
        }

        SerializedObject so = new SerializedObject(组件);
        void 设(string 字段名, Object 值)
        {
            SerializedProperty p = so.FindProperty(字段名);
            if (p == null) log.AppendLine("洗炼缺字段：" + 字段名);
            else p.objectReferenceValue = 值;
        }

        设("bg", 品质底);
        设("icon", 图标);
        设("阶数", 阶数);
        设("name", 名称);
        设("类型count", 副标题);
        设("info", 介绍);
        设("当前矿工粉尘", 当前粉尘);
        设("需要矿工粉尘", 需要粉尘);
        设("洗练Button", 洗炼);
        设("maskButton", 遮罩);
        设("挖掘速度锁", 锁按钮[0]);
        设("挖宝速度锁", 锁按钮[1]);
        设("成长速度锁", 锁按钮[2]);
        设("固定收益锁", 锁按钮[3]);

        SerializedProperty 属性列表 = so.FindProperty("属性");
        属性列表.arraySize = 4;
        for (int i = 0; i < 4; i++) 属性列表.GetArrayElementAtIndex(i).objectReferenceValue = 属性[i];

        Transform 无暇弹窗 = 重建洗炼无暇弹窗(canvas, log);
        设("矿工装备洗练无暇提示弹窗", 无暇弹窗 == null ? null : 无暇弹窗.GetComponent<矿工装备洗练无暇提示弹窗>());

        so.ApplyModifiedPropertiesWithoutUndo();

        win.gameObject.SetActive(false);
        log.AppendLine("装备洗炼：概览/四属性/四锁/消耗/洗炼/mask 已接线；关闭为视觉按钮");
    }

    /// <summary>无暇提示弹窗：设计稿未包含，沿用极简版式，保证洗炼到无暇属性时的确认流程可用。</summary>
    static Transform 重建洗炼无暇弹窗(Transform canvas, StringBuilder log)
    {
        Transform 旧 = canvas.Find("矿工装备洗练无暇提示弹窗");
        if (旧 != null) Object.DestroyImmediate(旧.gameObject);

        RectTransform 根 = 节点(canvas, "矿工装备洗练无暇提示弹窗");
        根.anchorMin = Vector2.zero;
        根.anchorMax = Vector2.one;
        根.pivot = new Vector2(0.5f, 0.5f);
        根.offsetMin = Vector2.zero;
        根.offsetMax = Vector2.zero;

        Image 遮罩图 = 图(根, "mask", "01_固定底图/0014_背景遮罩_1920x1080.png", 0, 0, 1920, 1080);
        纯色(根, "面板", 630, 380, 660, 320, new Color(0.05f, 0.11f, 0.09f, 0.98f));
        图(根, "标题金线", "02_独立花饰与分隔线/0042_横向分隔线_741x1.png", 660, 460, 600, 1);
        文(根, "标题", "属性已无暇", 760, 410, 400, 40, 30, 色("#FFDE9D"), 928);
        文(根, "说明", "继续洗炼将覆盖该无暇属性，是否继续？", 700, 490, 520, 34, 22, 色("#E4E3CD"), 929);

        Button 返回 = 按钮(根, "返回Button", 745, 590, 210, 70, null);
        图(返回.transform, "底", "03_按钮与状态/0123_操作按钮_210x70.png", 0, 0, 210, 70);
        文(返回.transform, "文字", "取消", 77, 19, 55, 27, 26, 色("#FFEDC6"), 740);

        Button 确认 = 按钮(根, "确认Button", 975, 588, 214, 74, null);
        图(确认.transform, "底", "03_按钮与状态/0124_操作按钮_214x74.png", 0, 0, 214, 74);
        文(确认.transform, "文字", "确认", 79, 21, 55, 27, 26, 色("#FFEDC6"), 112);

        矿工装备洗练无暇提示弹窗 组件 = 根.gameObject.AddComponent<矿工装备洗练无暇提示弹窗>();
        SerializedObject so = new SerializedObject(组件);
        so.FindProperty("返回Button").objectReferenceValue = 返回;
        so.FindProperty("确认Button").objectReferenceValue = 确认;
        so.ApplyModifiedPropertiesWithoutUndo();

        根.SetAsLastSibling();
        根.gameObject.SetActive(false);
        log.AppendLine("无暇提示弹窗：设计稿无此窗口，已用极简版重建以保留洗炼确认流程");
        return 根;
    }

    [MenuItem("工具/灵矿场装备洗炼截图")]
    public static void 菜单截图装备洗炼()
    {
        Debug.Log(截图装备洗炼("D:/TFSSS"));
    }

    /// <summary>装备洗炼对照截图：矿工背包页作背景，叠加洗炼弹窗。</summary>
    public static string 截图装备洗炼(string 输出目录)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(预制体路径);
        GameObject go = Object.Instantiate(prefab);
        Transform canvas = go.transform.GetChild(0);
        foreach (Transform c in canvas) c.gameObject.SetActive(false);
        Transform 背包 = canvas.Find("矿工背包弹窗");
        if (背包 != null) 背包.gameObject.SetActive(true);

        Transform 洗炼 = canvas.Find("矿工装备洗练弹窗");
        if (洗炼 == null) return "缺节点：矿工装备洗练弹窗，请先执行装备洗炼拼装";
        洗炼.gameObject.SetActive(true);
        洗炼.SetAsLastSibling();

        Sprite[] 罗盘 = Resources.LoadAll<Sprite>("Sprite/灵矿场/矿工装备/罗盘");
        洗炼.Find("icon").GetComponent<Image>().sprite = 罗盘.Length > 8 ? 罗盘[8] : null;
        洗炼.Find("固定收益/进度条").GetComponent<Image>().fillAmount = 0.26f;

        void 置层(Transform t)
        {
            t.gameObject.layer = 5;
            foreach (Transform c in t) 置层(c);
        }
        置层(go.transform);

        GameObject 相机节点 = new GameObject("装备洗炼截图相机", typeof(Camera));
        Camera 相机 = 相机节点.GetComponent<Camera>();
        相机.orthographic = true;
        相机.orthographicSize = 5.4f;
        相机.cullingMask = 1 << 5;
        相机.clearFlags = CameraClearFlags.SolidColor;
        相机.backgroundColor = new Color(0.08f, 0.1f, 0.09f, 1);
        相机节点.transform.position = new Vector3(0, 0, -10);
        相机节点.transform.rotation = Quaternion.identity;

        Canvas 画布 = canvas.GetComponent<Canvas>();
        画布.renderMode = RenderMode.ScreenSpaceCamera;
        画布.worldCamera = 相机;
        画布.planeDistance = 20;
        画布.scaleFactor = 1;
        CanvasScaler 缩放 = canvas.GetComponent<CanvasScaler>();
        if (缩放 != null)
        {
            缩放.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            缩放.scaleFactor = 1;
        }

        Canvas.ForceUpdateCanvases();
        RenderTexture rt = new RenderTexture(1920, 1080, 24);
        相机.targetTexture = rt;
        相机.Render();
        RenderTexture.active = rt;
        Texture2D tex = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0);
        tex.Apply();
        System.IO.File.WriteAllBytes(输出目录 + "/灵矿场装备洗炼_拼装对照.png", tex.EncodeToPNG());
        RenderTexture.active = null;
        相机.targetTexture = null;
        Object.DestroyImmediate(rt);
        Object.DestroyImmediate(tex);

        Object.DestroyImmediate(go);
        Object.DestroyImmediate(相机节点);
        return "截图完成";
    }

    // ---------------------------------------------------------------- 装备对比（悬浮窗）

    const string 装备对比预制体路径 = "Assets/Resources/Prefabs/Window/灵矿场/装备对比信息弹窗.prefab";

    [MenuItem("工具/灵矿场装备对比拼装")]
    public static void 菜单执行装备对比()
    {
        Debug.Log(执行装备对比());
    }

    /// <summary>装备对比（悬浮窗）：左右两栏装备信息，左＝穿戴中，右＝选中装备。</summary>
    public static string 执行装备对比()
    {
        字体 = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(字体路径);
        提亮材质 = AssetDatabase.LoadAssetAtPath<Material>(提亮材质路径);
        StringBuilder log = new StringBuilder();
        if (字体 == null) log.AppendLine("字体缺失");
        if (提亮材质 == null) log.AppendLine("提亮材质缺失");

        导入改动 = 0;
        规范切图导入(log);
        规范共享导入(log);
        if (导入改动 > 0)
        {
            log.AppendLine("切图刚重新导入，为避免引用丢失，请再执行一次");
            return log.ToString();
        }

        GameObject root = PrefabUtility.LoadPrefabContents(装备对比预制体路径);
        if (root == null)
        {
            log.AppendLine("缺预制体：装备对比信息弹窗");
            return log.ToString();
        }

        try
        {
            重建装备对比弹窗(root, log);
            PrefabUtility.SaveAsPrefabAsset(root, 装备对比预制体路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        log.AppendLine("完成");
        return log.ToString();
    }

    /// <summary>对比栏属性行：名称 / 无暇 / 差值标记 / 数值 / 进度条 + 百分比。</summary>
    static 装备属性Item 对比属性行(Transform 栏, string 名, float y, string 值, float 比例)
    {
        RectTransform 行 = 节点(栏, 名);
        定位(行, 42, y, 341, 58);

        装备属性Item item = 行.gameObject.AddComponent<装备属性Item>();
        item.name = 文(行, "name", 名, 0, 0, 126, 26, 18, 色("#2E4A3F"));
        item.name.alignment = TextAlignmentOptions.Left;

        item.无暇 = 文(行, "无暇", "无暇", 80, 2, 46, 21, 15, 色("#3F7A4E"));
        item.无暇.alignment = TextAlignmentOptions.Left;
        item.无暇.gameObject.SetActive(false);

        item.差值底 = 纯色(行, "差值底", 128, 2, 61, 22, new Color(0.86f, 0.91f, 0.83f, 0.95f));
        item.差值底.gameObject.SetActive(false);
        item.差值 = 文(行, "差值", "↑399", 128, 2, 61, 22, 15, 色("#3D7A4E"));
        item.差值.gameObject.SetActive(false);

        item.count = 文(行, "count", 值, 218, 0, 123, 26, 22, 色("#1D544C"));
        item.count.alignment = TextAlignmentOptions.Right;

        图(行, "进度底", "06_进度组件/0019_进度底_505x10.png", 0, 29, 298, 8);
        Image 填充条 = 图(行, "进度条", "06_进度组件/0020_进度填充_257x20.png", 0, 27, 298, 11);
        填充(填充条, 比例);
        item.进度条 = 填充条;

        item.进度百分比 = 文(行, "进度百分比", "", 301, 26, 40, 19, 15, 色("#6E7A6B"));
        item.进度百分比.alignment = TextAlignmentOptions.Right;

        // 旧脚本仍会写入的字段，保留透明节点避免空引用
        item.左值 = 文(行, "左值", "", 0, 0, 2, 2, 8, new Color(1, 1, 1, 0));
        item.右值 = 文(行, "右值", "", 0, 0, 2, 2, 8, new Color(1, 1, 1, 0));
        return item;
    }

    static void 重建对比栏(Transform 栏, string 标题文本, int 标题Key, bool 右栏, StringBuilder log)
    {
        清空(栏);
        const float 宽 = 424, 高 = 610;
        Color 深绿 = 色("#1E4A40");
        Color 金 = 色("#C9A868");

        // ---------- 纸面
        纯色(栏, "纸面", 0, 0, 宽, 高, new Color(0.949f, 0.925f, 0.855f, 0.95f));

        // ---------- 标题条（左深绿 / 右棕）
        纯色(栏, "标题条", 0, 0, 宽, 55, 右栏 ? 色("#8E5A28") : 深绿);
        纯色(栏, "标题条高光", 0, 0, 宽, 28, new Color(1, 1, 1, 0.05f));
        图(栏, "标题花饰", "02_独立花饰与分隔线/0020_标题两侧花饰_322x11.png", 110, 24, 203, 6);
        文(栏, "标题", 标题文本, 0, 11, 宽, 34, 23, 色("#FFE3A6"), 标题Key);
        纯色(栏, "标题下金线", 0, 53, 宽, 2, 金);
        if (右栏) 图(栏, "关闭", "03_按钮与状态/0026_关闭按钮_20x20.png", 388, 18, 19, 19);

        // ---------- 物品卡
        Image 品质底 = 图(栏, "bg", "04_品质与物品/0001_品质图框_119x119.png", 30, 85, 102, 102);
        Image 图标 = 空图(栏, "icon", 38, 93, 86, 86);
        纯色(栏, "阶数底", 89, 166, 43, 20, new Color(0.13f, 0.16f, 0.13f, 0.92f));
        TextMeshProUGUI 阶数 = 文(栏, "阶数", "五阶", 89, 166, 43, 20, 15, 色("#F4DCA6"));
        TextMeshProUGUI 名称 = 文(栏, "name", "太虚道袍", 152, 104, 254, 35, 26, 色("#2C4A3E"));
        名称.alignment = TextAlignmentOptions.Left;
        TextMeshProUGUI 副标题 = 文(栏, "类型count", "衣服  |  全脉矿工", 154, 147, 254, 23, 17, 色("#6E7A6B"));
        副标题.alignment = TextAlignmentOptions.Left;

        TextMeshProUGUI 介绍 = 文(栏, "info", "以太虚之气织成的道袍。\n穿戴后可提升矿工的开采效率。", 42, 194, 341, 77, 17, 色("#5A6553"));
        介绍.alignment = TextAlignmentOptions.TopLeft;
        介绍.enableWordWrapping = true;

        // ---------- 四条属性（视觉顺序按美术稿：挖掘速度 / 固定收益 / 成长速度 / 挖宝速度）
        string[] 名 = { "挖掘速度", "固定收益", "成长速度", "挖宝速度" };
        string[] 示例值 = { "9600", "8250", "7150", "8200" };
        float[] 示例比例 = { 0.96f, 0.82f, 0.71f, 0.82f };
        int[] 属性序号 = { 0, 3, 2, 1 };   // 属性数组顺序：挖掘速度 / 挖矿时间 / 成长速度 / 固定收益
        装备属性Item[] 属性 = new 装备属性Item[4];
        for (int i = 0; i < 4; i++)
        {
            属性[属性序号[i]] = 对比属性行(栏, 名[i], 279 + i * 58, 示例值[i], 示例比例[i]);
        }

        // ---------- 分解所得
        图(栏, "底部分隔线", "02_独立花饰与分隔线/0019_横向分隔线_1278x2.png", 42, 508, 341, 2);
        TextMeshProUGUI 分解标签 = 文(栏, "分解所得", "分解所得", 42, 514, 125, 22, 17, 色("#5A6553"), 935);
        分解标签.alignment = TextAlignmentOptions.Left;
        TextMeshProUGUI 粉尘 = 文(栏, "粉尘", "<color=#A9762F>455</color> 粉尘", 218, 512, 165, 26, 18, 色("#5A6553"));
        粉尘.alignment = TextAlignmentOptions.Right;

        // ---------- 底部操作条
        纯色(栏, "底栏金线", 0, 553, 宽, 2, 金);
        纯色(栏, "底栏", 0, 554, 宽, 54, 深绿);
        TextMeshProUGUI 底栏左 = 文(栏, "底栏左", 右栏 ? "左键佩戴" : "当前穿戴", 26, 569, 160, 27, 18, 色("#FFE3A6"), 右栏 ? 934 : 933);
        底栏左.alignment = TextAlignmentOptions.Left;
        if (右栏)
        {
            TextMeshProUGUI 底栏右 = 文(栏, "底栏右", "Shift + 左键分解", 224, 569, 174, 27, 17, 色("#FFE3A6"), 936);
            底栏右.alignment = TextAlignmentOptions.Right;
        }

        // ---------- 外描边
        纯色(栏, "外框·上", 0, 0, 宽, 2, 色("#3E5A4A"));
        纯色(栏, "外框·下", 0, 高 - 2, 宽, 2, 色("#3E5A4A"));
        纯色(栏, "外框·左", 0, 0, 2, 高, 色("#3E5A4A"));
        纯色(栏, "外框·右", 宽 - 2, 0, 2, 高, 色("#3E5A4A"));

        装备信息弹窗 组件 = 栏.GetComponent<装备信息弹窗>();
        if (组件 == null)
        {
            log.AppendLine("对比栏缺组件：" + 栏.name);
            return;
        }

        SerializedObject so = new SerializedObject(组件);
        void 设(string 字段名, Object 值)
        {
            SerializedProperty p = so.FindProperty(字段名);
            if (p == null) log.AppendLine("对比缺字段：" + 字段名);
            else p.objectReferenceValue = 值;
        }

        设("bg", 品质底);
        设("icon", 图标);
        设("阶数", 阶数);
        设("name", 名称);
        设("类型count", 副标题);
        设("info", 介绍);
        设("粉尘", 粉尘);
        SerializedProperty 列表 = so.FindProperty("属性");
        列表.arraySize = 4;
        for (int i = 0; i < 4; i++) 列表.GetArrayElementAtIndex(i).objectReferenceValue = 属性[i];
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void 重建装备对比弹窗(GameObject root, StringBuilder log)
    {
        RectTransform 根 = root.GetComponent<RectTransform>();
        根.anchorMin = new Vector2(0.5f, 0.5f);
        根.anchorMax = new Vector2(0.5f, 0.5f);
        根.pivot = new Vector2(0.5f, 0.5f);
        根.sizeDelta = new Vector2(864, 610);
        根.anchoredPosition = Vector2.zero;

        Transform 左 = root.transform.Find("穿戴装备");
        Transform 右 = root.transform.Find("选中装备");
        if (左 == null || 右 == null)
        {
            log.AppendLine("缺节点：穿戴装备 / 选中装备");
            return;
        }

        List<GameObject> 多余 = new List<GameObject>();
        foreach (Transform c in root.transform) if (c != 左 && c != 右) 多余.Add(c.gameObject);
        foreach (GameObject o in 多余) Object.DestroyImmediate(o);

        定位固定((RectTransform)左, 0, 0, 424, 610);
        定位固定((RectTransform)右, 440, 0, 424, 610);
        重建对比栏(左, "穿戴中", 930, false, log);
        重建对比栏(右, "选中装备", 931, true, log);

        log.AppendLine("装备对比：左右两栏重建并接线（左=穿戴中，右=选中装备）");
    }

    [MenuItem("工具/灵矿场装备对比截图")]
    public static void 菜单截图装备对比()
    {
        Debug.Log(截图装备对比("D:/TFSSS"));
    }

    /// <summary>装备对比对照截图：矿工管理页作背景，对比浮窗按设计位置摆放。</summary>
    public static string 截图装备对比(string 输出目录)
    {
        GameObject 主预制体 = AssetDatabase.LoadAssetAtPath<GameObject>(预制体路径);
        GameObject 主实例 = Object.Instantiate(主预制体);
        Transform canvas = 主实例.transform.GetChild(0);
        foreach (Transform c in canvas) c.gameObject.SetActive(false);
        Transform 管理 = canvas.Find("矿工管理弹窗");
        if (管理 != null) 管理.gameObject.SetActive(true);

        GameObject 弹窗预制体 = AssetDatabase.LoadAssetAtPath<GameObject>(装备对比预制体路径);
        if (弹窗预制体 == null) return "缺预制体：装备对比信息弹窗";
        GameObject 弹窗 = Object.Instantiate(弹窗预制体, canvas);
        RectTransform rt = 弹窗.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.localPosition = Vector2.zero;
        弹窗.transform.SetAsLastSibling();

        // 模拟一组对比数据：左＝穿戴中五阶「太虚道袍」，右＝选中六阶「紫霄灵甲」
        Sprite[] 衣服图 = Resources.LoadAll<Sprite>("Sprite/灵矿场/矿工装备/衣服");
        void 填栏(Transform 栏, string 装备名, string 阶数名, string 介绍, int 图标阶数,
            string[] 值, float[] 比例, int[] 百分比, bool[] 无暇, string[] 差, int[] 方向)
        {
            栏.Find("icon").GetComponent<Image>().sprite =
                图标阶数 > 0 && 图标阶数 <= 衣服图.Length ? 衣服图[图标阶数 - 1] : null;
            栏.Find("阶数").GetComponent<TextMeshProUGUI>().text = 阶数名;
            栏.Find("name").GetComponent<TextMeshProUGUI>().text = 装备名;
            栏.Find("类型count").GetComponent<TextMeshProUGUI>().text = "衣服  |  全脉矿工";
            栏.Find("info").GetComponent<TextMeshProUGUI>().text = 介绍;
            栏.Find("粉尘").GetComponent<TextMeshProUGUI>().text = "<color=#A9762F>455</color> 粉尘";

            string[] 名 = { "挖掘速度", "固定收益", "成长速度", "挖宝速度" };
            for (int i = 0; i < 名.Length; i++)
            {
                装备属性Item item = 栏.Find(名[i]).GetComponent<装备属性Item>();
                item.count.text = 值[i];
                item.进度条.fillAmount = 比例[i];
                item.进度百分比.text = 百分比[i] + "%";
                item.无暇.gameObject.SetActive(无暇[i]);
                item.无暇.colorGradientPreset = ResourcesConfig.Get品质TMP(QualityType.荒品);
                if (差[i] == null) item.隐藏差值();
                else item.Set差值显示(差[i], 方向[i]);
            }
        }

        填栏(弹窗.transform.Find("穿戴装备"), "太虚道袍", "五阶",
            "以太虚之气织成的道袍。\n穿戴后可提升矿工的开采效率。", 5,
            new[] { "9600", "8250", "7150", "8200" }, new[] { 0.96f, 0.82f, 0.71f, 0.82f },
            new[] { 96, 82, 71, 82 }, new[] { true, false, false, false },
            new string[] { null, null, null, null }, new[] { 0, 0, 0, 0 });
        填栏(弹窗.transform.Find("选中装备"), "紫霄灵甲", "六阶",
            "甲上雷纹可护住心脉。\n穿戴后可提升矿工的挖宝速度。", 6,
            new[] { "9999", "7900", "7150", "9520" }, new[] { 0.99f, 0.79f, 0.71f, 0.95f },
            new[] { 99, 79, 71, 95 }, new[] { false, false, false, true },
            new[] { "↑399", "↓350", "持平", "↑1320" }, new[] { 1, -1, 0, 1 });

        void 置层(Transform t)
        {
            t.gameObject.layer = 5;
            foreach (Transform c in t) 置层(c);
        }
        置层(主实例.transform);

        GameObject 相机节点 = new GameObject("装备对比截图相机", typeof(Camera));
        Camera 相机 = 相机节点.GetComponent<Camera>();
        相机.orthographic = true;
        相机.orthographicSize = 5.4f;
        相机.cullingMask = 1 << 5;
        相机.clearFlags = CameraClearFlags.SolidColor;
        相机.backgroundColor = new Color(0.08f, 0.1f, 0.09f, 1);
        相机节点.transform.position = new Vector3(0, 0, -10);
        相机节点.transform.rotation = Quaternion.identity;

        Canvas 画布 = canvas.GetComponent<Canvas>();
        画布.renderMode = RenderMode.ScreenSpaceCamera;
        画布.worldCamera = 相机;
        画布.planeDistance = 20;
        画布.scaleFactor = 1;
        CanvasScaler 缩放 = canvas.GetComponent<CanvasScaler>();
        if (缩放 != null)
        {
            缩放.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            缩放.scaleFactor = 1;
        }

        Canvas.ForceUpdateCanvases();
        RenderTexture rt2 = new RenderTexture(1920, 1080, 24);
        相机.targetTexture = rt2;
        相机.Render();
        RenderTexture.active = rt2;
        Texture2D tex = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0);
        tex.Apply();
        System.IO.File.WriteAllBytes(输出目录 + "/灵矿场装备对比_拼装对照.png", tex.EncodeToPNG());
        RenderTexture.active = null;
        相机.targetTexture = null;
        Object.DestroyImmediate(rt2);
        Object.DestroyImmediate(tex);

        Object.DestroyImmediate(主实例);
        Object.DestroyImmediate(相机节点);
        return "截图完成";
    }

    // ---------------------------------------------------------------- 矿工管理item 星级

    [MenuItem("工具/灵矿场矿工管理item星级")]
    public static void 菜单矿工管理星级()
    {
        Debug.Log(执行矿工管理星级());
    }

    /// <summary>把 矿工管理item 的星级行从条目外（y=-118 超出 129 高）移进条目内并置于最上层。</summary>
    public static string 执行矿工管理星级()
    {
        StringBuilder log = new StringBuilder();
        GameObject root = PrefabUtility.LoadPrefabContents(矿工管理item路径);
        try
        {
            Transform bg = root.transform.Find("bg");
            Transform 星 = bg != null ? bg.Find("星级") : null;
            if (星 == null)
            {
                log.AppendLine("缺节点：bg/星级");
                return log.ToString();
            }

            RectTransform rt = (RectTransform)星;
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(0, -100);
            rt.sizeDelta = new Vector2(309, 28);
            星.gameObject.SetActive(true);
            星.SetAsLastSibling();

            log.AppendLine("星级：位置 (0,-100) 尺寸 309x28，已激活并移入条目最上层");
            PrefabUtility.SaveAsPrefabAsset(root, 矿工管理item路径);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        log.AppendLine("完成");
        return log.ToString();
    }

    [MenuItem("工具/灵矿场矿工管理item星级截图")]
    public static void 菜单截图矿工管理星级()
    {
        Debug.Log(截图矿工管理星级("D:/TFSSS"));
    }

    /// <summary>星级对照截图：竖排 3 个矿工管理item，填入不同数量星级。</summary>
    public static string 截图矿工管理星级(string 输出目录)
    {
        GameObject 主预制体 = AssetDatabase.LoadAssetAtPath<GameObject>(预制体路径);
        GameObject 主实例 = Object.Instantiate(主预制体);
        Transform canvas = 主实例.transform.GetChild(0);
        foreach (Transform c in canvas) c.gameObject.SetActive(false);
        Transform 管理 = canvas.Find("矿工管理弹窗");
        if (管理 != null) 管理.gameObject.SetActive(true);

        GameObject item预制体 = AssetDatabase.LoadAssetAtPath<GameObject>(矿工管理item路径);
        GameObject 星预制体 = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/Prefabs/Window/技能树/功法星级item.prefab");
        string[] 名字 = { "太白金星", "多宝矿工", "守脉矿工" };

        for (int i = 0; i < 3; i++)
        {
            GameObject 项 = Object.Instantiate(item预制体, canvas);
            RectTransform rt = 项.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.localPosition = new Vector2(-520, 240 - i * 150);

            Transform bg = 项.transform.Find("bg");
            var 名 = bg.Find("name").GetComponent<TextMeshProUGUI>();
            名.text = 名字[i];
            bg.Find("等级").GetComponent<TextMeshProUGUI>().text = "LV." + (108 - i);
            bg.Find("阶数").GetComponent<TextMeshProUGUI>().text = "九阶";
            bg.Find("选中").gameObject.SetActive(false);

            Transform 星 = bg.Find("星级");
            星.gameObject.SetActive(true);
            for (int k = 0; k < 星.childCount; k++) Object.DestroyImmediate(星.GetChild(k).gameObject);
            int 数量 = 3 + i * 3;
            for (int k = 0; k < 数量; k++)
            {
                GameObject s = Object.Instantiate(星预制体, 星);
                ((RectTransform)s.transform).sizeDelta = new Vector2(20, 20);
                var si = s.GetComponent<功法星级item>();
                if (si != null)
                {
                    si.功法星级Type = k < 1 ? 功法星级Type.钻石 : (k < 3 ? 功法星级Type.太阳 : 功法星级Type.星星);
                    si.SetItem();
                    // 编辑模式 ResourcesConfig 静态字段未初始化，这里直接从资源补图
                    if (si.image != null && si.image.sprite == null)
                        si.image.sprite = Resources.Load<Sprite>("Sprite/星级icon/" + (k < 1 ? "钻石" : (k < 3 ? "太阳" : "星星")));
                }
            }
            项.transform.SetAsLastSibling();
        }

        void 置层(Transform t)
        {
            t.gameObject.layer = 5;
            foreach (Transform c in t) 置层(c);
        }
        置层(主实例.transform);

        GameObject 相机节点 = new GameObject("星级截图相机", typeof(Camera));
        Camera 相机 = 相机节点.GetComponent<Camera>();
        相机.orthographic = true;
        相机.orthographicSize = 5.4f;
        相机.cullingMask = 1 << 5;
        相机.clearFlags = CameraClearFlags.SolidColor;
        相机.backgroundColor = new Color(0.08f, 0.1f, 0.09f, 1);
        相机节点.transform.position = new Vector3(0, 0, -10);
        相机节点.transform.rotation = Quaternion.identity;

        Canvas 画布 = canvas.GetComponent<Canvas>();
        画布.renderMode = RenderMode.ScreenSpaceCamera;
        画布.worldCamera = 相机;
        画布.planeDistance = 20;
        画布.scaleFactor = 1;
        CanvasScaler 缩放 = canvas.GetComponent<CanvasScaler>();
        if (缩放 != null)
        {
            缩放.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            缩放.scaleFactor = 1;
        }

        Canvas.ForceUpdateCanvases();
        RenderTexture rt2 = new RenderTexture(1920, 1080, 24);
        相机.targetTexture = rt2;
        相机.Render();
        RenderTexture.active = rt2;
        Texture2D tex = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0);
        tex.Apply();
        System.IO.File.WriteAllBytes(输出目录 + "/灵矿场矿工管理item星级.png", tex.EncodeToPNG());
        RenderTexture.active = null;
        相机.targetTexture = null;
        Object.DestroyImmediate(rt2);
        Object.DestroyImmediate(tex);

        Object.DestroyImmediate(主实例);
        Object.DestroyImmediate(相机节点);
        return "截图完成";
    }

    // ---------------------------------------------------------------- 宝物 item

    static void 重建当前佩戴宝物item(StringBuilder log)
    {
        GameObject root = PrefabUtility.LoadPrefabContents(宝物佩戴item路径);
        if (root == null)
        {
            log.AppendLine("缺预制体：当前佩戴宝物Item");
            return;
        }

        try
        {
            清空(root.transform);
            RectTransform 根 = root.GetComponent<RectTransform>();
            根.anchorMin = new Vector2(0, 1);
            根.anchorMax = new Vector2(0, 1);
            根.pivot = new Vector2(0, 1);
            根.sizeDelta = new Vector2(165, 229);

            Button bg = 按钮(根, "bg", 0, 0, 165, 229, null);

            Transform 满 = 容器(根, "满");
            Image 圆托 = 图(满, "圆托", "04_品质与物品/0137_佩戴圆托_138x138.png", 0, 0, 138, 138);
            Image icon = 空图(满, "icon", 28, 14, 82, 93);
            Image 等级牌 = 图(满, "等级牌", "04_品质与物品/0138_等级牌_119x29.png", 10, 105, 119, 29);
            TextMeshProUGUI 品质名 = 文(满, "品质名", "稀有", 24, 109, 35, 21, 17, 色("#FFEFCE"));
            图(满, "竖向分隔线", "02_独立花饰与分隔线/0045_竖向分隔线_1x16.png", 65, 112, 1, 16);
            TextMeshProUGUI 等级 = 文(满, "等级", "LV.88", 73, 108, 45, 22, 18, 色("#FFEFCE"));
            TextMeshProUGUI 名称 = 文(满, "name", "镇脉印", 0, 146, 138, 29, 24, 色("#16372F"));
            Button 强化 = 按钮(满, "强化", 3, 178, 133, 40, null);
            图(强化.transform, "底", "03_按钮与状态/0115_强化按钮_133x40.png", 0, 0, 133, 40);
            图美术(强化.transform, "碎片图标", 碎片图标路径, 25, 11, 16, 16);
            TextMeshProUGUI 强化count = 文(强化.transform, "count", "9", 44, 7, 20, 24, 20, 色("#163C32"));
            文(强化.transform, "文字", "强化", 65, 5, 43, 26, 21, 色("#163C32"), 58);

            Transform 空位 = 容器(根, "空位");
            图(空位, "圆托", "04_品质与物品/0147_佩戴圆托_124x124.png", 7, 7, 124, 124);
            图(空位, "加号", "03_按钮与状态/0116_空位加号_31x2.png", 54, 61, 31, 2);
            文(空位, "可佩戴", "可佩戴", 32, 142, 74, 29, 24, 色("#71421B"), 879);

            Transform 锁组 = 容器(根, "锁");
            图(锁组, "圆托", "04_品质与物品/0148_佩戴圆托_124x124.png", 7, 7, 124, 124);
            图(锁组, "锁标", "03_按钮与状态/0117_锁标_25x31.png", 57, 47, 25, 31);
            文(锁组, "未开启", "未开启", 32, 142, 74, 29, 24, 色("#3C564A"), 880);

            当前佩戴宝物Item 组件 = root.GetComponent<当前佩戴宝物Item>();
            if (组件 == null)
            {
                log.AppendLine("缺组件：当前佩戴宝物Item");
                return;
            }

            SerializedObject so = new SerializedObject(组件);
            void 设(string 字段名, Object 值)
            {
                SerializedProperty p = so.FindProperty(字段名);
                if (p == null) log.AppendLine("当前佩戴宝物Item缺字段：" + 字段名);
                else p.objectReferenceValue = 值;
            }

            设("bg", bg);
            设("icon", icon);
            设("name", 名称);
            设("nameobj", 名称.gameObject);
            设("等级", 等级);
            设("强化button", 强化);
            设("强化count", 强化count);
            设("锁", 锁组.gameObject);
            设("满", 满.gameObject);
            设("空位", 空位.gameObject);
            设("圆托", 圆托);
            设("等级牌", 等级牌);
            设("品质名", 品质名);
            so.ApplyModifiedPropertiesWithoutUndo();

            当前佩戴宝物ItemImage 格子图 = bg.gameObject.AddComponent<当前佩戴宝物ItemImage>();
            格子图.当前佩戴宝物Item = 组件;
            格子图.enabled = true;

            PrefabUtility.SaveAsPrefabAsset(root, 宝物佩戴item路径);
            log.AppendLine("item重建：当前佩戴宝物Item");
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    static void 重建宝物背包item(StringBuilder log)
    {
        GameObject root = PrefabUtility.LoadPrefabContents(宝物背包item路径);
        if (root == null)
        {
            log.AppendLine("缺预制体：宝物背包item");
            return;
        }

        try
        {
            清空(root.transform);
            RectTransform 根 = root.GetComponent<RectTransform>();
            根.anchorMin = new Vector2(0, 1);
            根.anchorMax = new Vector2(0, 1);
            根.pivot = new Vector2(0, 1);
            根.sizeDelta = new Vector2(152, 199);

            Button bg = 按钮(根, "bg", 0, 0, 152, 199, null);
            Image 品质底 = 图(根, "品质底", "04_品质与物品/0162_宝物品质底_147x147.png", 2, 0, 147, 147);
            Image icon = 空图(根, "icon", 36, 0, 109, 141);
            Image 品质角标 = 图(根, "品质角标", "04_品质与物品/0155_品质角标_52x26.png", 12, 9, 52, 26);
            TextMeshProUGUI 品质名 = 文(根, "品质名", "稀有", 17, 11, 36, 21, 18, 色("#FFEFCE"));
            图(根, "数量底", "04_品质与物品/0153_数量底_51x28.png", 84, 104, 51, 28);
            TextMeshProUGUI 数量 = 文(根, "count", "66", 84, 104, 51, 26, 22, 色("#FFEFCE"));
            TextMeshProUGUI 名称 = 文(根, "name", "混元珠", 0, 147, 152, 28, 24, 色("#16372F"));
            Image 选中 = 图(根, "选中", "04_品质与物品/0156_选中金框_143x143.png", 2, 0, 143, 143);
            选中.gameObject.SetActive(false);

            宝物背包item 组件 = root.GetComponent<宝物背包item>();
            if (组件 == null)
            {
                log.AppendLine("缺组件：宝物背包item");
                return;
            }

            SerializedObject so = new SerializedObject(组件);
            void 设(string 字段名, Object 值)
            {
                SerializedProperty p = so.FindProperty(字段名);
                if (p == null) log.AppendLine("宝物背包item缺字段：" + 字段名);
                else p.objectReferenceValue = 值;
            }

            设("bg", bg);
            设("icon", icon);
            设("name", 名称);
            设("count", 数量);
            设("选中", 选中.gameObject);
            设("品质底", 品质底);
            设("品质角标", 品质角标);
            设("品质名", 品质名);
            so.ApplyModifiedPropertiesWithoutUndo();

            PrefabUtility.SaveAsPrefabAsset(root, 宝物背包item路径);
            log.AppendLine("item重建：宝物背包item");
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    static void 重建全局效果item(StringBuilder log)
    {
        GameObject root = PrefabUtility.LoadPrefabContents(全局效果item路径);
        if (root == null)
        {
            log.AppendLine("缺预制体：全局效果item");
            return;
        }

        try
        {
            清空(root.transform);
            RectTransform 根 = root.GetComponent<RectTransform>();
            根.anchorMin = new Vector2(0, 1);
            根.anchorMax = new Vector2(0, 1);
            根.pivot = new Vector2(0, 1);
            根.sizeDelta = new Vector2(834, 78);

            图(根, "词条框", "05_面板与条目/0032_全局词条框_834x82.png", 0, -2, 834, 82);
            Image icon = 空图(根, "icon", 35, 7, 54, 59);
            TextMeshProUGUI 名称 = 文(根, "name", "镇脉印", 108, 26, 81, 26, 26, 色("#193F34"));
            文(根, "×2", "×2", 201, 26, 24, 26, 21, 色("#365341"));
            TextMeshProUGUI 描述 = 文(根, "desc", "全体挖掘速度", 429, 25, 284, 28, 23, 色("#244736"));
            描述.alignment = TextAlignmentOptions.Left;
            图(根, "数值分隔菱形", "02_独立花饰与分隔线/0048_数值分隔菱形_17x42.png", 657, 18, 17, 42);
            TextMeshProUGUI 数值 = 文(根, "数值", "+10%", 712, 16, 84, 40, 28, 色("#704419"));
            数值.alignment = TextAlignmentOptions.Left;

            全局效果item 组件 = root.GetComponent<全局效果item>();
            if (组件 == null)
            {
                log.AppendLine("缺组件：全局效果item");
                return;
            }

            SerializedObject so = new SerializedObject(组件);
            void 设(string 字段名, Object 值)
            {
                SerializedProperty p = so.FindProperty(字段名);
                if (p == null) log.AppendLine("全局效果item缺字段：" + 字段名);
                else p.objectReferenceValue = 值;
            }

            设("name", 名称);
            设("desc", 描述);
            设("数值", 数值);
            so.ApplyModifiedPropertiesWithoutUndo();

            PrefabUtility.SaveAsPrefabAsset(root, 全局效果item路径);
            log.AppendLine("item重建：全局效果item");
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    [MenuItem("工具/灵矿场宝物截图")]
    public static void 菜单截图宝物()
    {
        Debug.Log(截图宝物("D:/TFSSS"));
    }

    /// <summary>宝物佩戴页对照截图（默认态：已佩戴6格/可佩戴1格/未开启3格 + 背包与详情）。</summary>
    public static string 截图宝物(string 输出目录)
    {
        return 截图宝物(输出目录, false);
    }

    [MenuItem("工具/灵矿场宝物分解截图")]
    public static void 菜单截图宝物分解()
    {
        Debug.Log(截图宝物分解("D:/TFSSS"));
    }

    public static string 截图宝物分解(string 输出目录)
    {
        return 截图宝物(输出目录, true);
    }

    static string 截图宝物(string 输出目录, bool 含分解弹窗)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(预制体路径);
        GameObject go = Object.Instantiate(prefab);
        Transform canvas = go.transform.GetChild(0);
        foreach (Transform c in canvas) c.gameObject.SetActive(c.name == "宝物弹窗");
        Transform win = canvas.Find("宝物弹窗");
        win.gameObject.SetActive(true);

        Sprite 取图(string 名) => AssetDatabase.LoadAssetAtPath<Sprite>(切图根 + 名);
        int 编号(string 名)
        {
            int k = 名.LastIndexOf('_');
            int v;
            return k >= 0 && int.TryParse(名.Substring(k + 1), out v) ? v : 0;
        }
        Sprite[] 宝物图组 = Resources.LoadAll<Sprite>("Sprite/灵矿场/宝物1");
        System.Array.Sort(宝物图组, (a, b) => 编号(a.name).CompareTo(编号(b.name)));
        Sprite 取宝物(int 序号) => 序号 < 宝物图组.Length ? 宝物图组[序号] : null;

        win.Find("页眉导航/碎片数值").GetComponent<TextMeshProUGUI>().text = "9999万";

        // ---------- 当前佩戴 10 格
        GameObject 佩戴prefab = AssetDatabase.LoadAssetAtPath<GameObject>(宝物佩戴item路径);
        Transform 佩戴 = win.Find("当前佩戴格子");
        string[] 佩戴名 = { "镇脉印", "聚灵葫芦", "寻珍镜", "混元珠", "镇脉印", "聚灵葫芦" };
        string[] 佩戴品质 = { "卓越", "稀有", "传说", "永恒", "卓越", "稀有" };
        int[] 佩戴等级 = { 88, 68, 36, 97, 80, 66 };
        string[] 圆托图 = { "0135_佩戴圆托_138x138", "0137_佩戴圆托_138x138", "0139_佩戴圆托_138x138", "0141_佩戴圆托_138x138", "0143_佩戴圆托_138x138", "0145_佩戴圆托_138x138" };
        string[] 等级牌图 = { "0136_等级牌_119x29", "0138_等级牌_119x29", "0140_等级牌_119x29", "0142_等级牌_119x29", "0144_等级牌_119x29", "0146_等级牌_119x29" };
        int[] 宝物图标 = { 8, 2, 4, 6, 8, 2 };
        for (int i = 0; i < 10; i++)
        {
            GameObject 格 = Object.Instantiate(佩戴prefab, 佩戴);
            格.transform.Find("满").gameObject.SetActive(i < 6);
            格.transform.Find("空位").gameObject.SetActive(i == 6);
            格.transform.Find("锁").gameObject.SetActive(i > 6);
            if (i >= 6) continue;

            格.transform.Find("满/圆托").GetComponent<Image>().sprite = 取图("04_品质与物品/" + 圆托图[i] + ".png");
            格.transform.Find("满/等级牌").GetComponent<Image>().sprite = 取图("04_品质与物品/" + 等级牌图[i] + ".png");
            格.transform.Find("满/品质名").GetComponent<TextMeshProUGUI>().text = 佩戴品质[i];
            格.transform.Find("满/等级").GetComponent<TextMeshProUGUI>().text = "LV." + 佩戴等级[i];
            格.transform.Find("满/name").GetComponent<TextMeshProUGUI>().text = 佩戴名[i];
            格.transform.Find("满/icon").GetComponent<Image>().sprite = 取宝物(宝物图标[i]);
        }

        // ---------- 宝物背包 18 格
        GameObject 背包prefab = AssetDatabase.LoadAssetAtPath<GameObject>(宝物背包item路径);
        Transform 背包 = win.Find("宝物背包/Scroll View/Content");
        string[] 背包名 = { "混元珠", "聚灵葫芦", "寻珍镜", "镇脉印", "聚灵葫芦", "寻珍镜", "镇脉印", "混元珠", "聚灵葫芦", "寻珍镜", "镇脉印", "混元珠", "聚灵葫芦", "寻珍镜", "镇脉印", "混元珠", "混元珠", "寻珍镜" };
        string[] 背包品质 = { "永恒", "稀有", "传说", "卓越", "稀有", "传说", "卓越", "永恒", "稀有", "传说", "卓越", "永恒", "稀有", "传说", "卓越", "永恒", "永恒", "传说" };
        string[] 背包底 = { "0151_宝物品质底_147x147", "0162_宝物品质底_147x147", "0157_宝物品质底_147x147", "0160_宝物品质底_147x147", "0162_宝物品质底_147x147", "0157_宝物品质底_147x147", "0160_宝物品质底_147x147", "0165_宝物品质底_147x147", "0166_宝物品质底_147x147", "0167_宝物品质底_147x147", "0168_宝物品质底_147x147", "0170_宝物品质底_147x147", "0166_宝物品质底_147x147", "0157_宝物品质底_147x147", "0168_宝物品质底_147x147", "0174_宝物品质底_147x147", "0165_宝物品质底_147x147", "0163_宝物品质底_147x147" };
        string[] 背包角标 = { "0152_品质角标_52x26", "0155_品质角标_52x26", "0158_品质角标_52x26", "0161_品质角标_52x26", "0155_品质角标_52x26", "0158_品质角标_52x26", "0161_品质角标_52x26", "0152_品质角标_52x26", "0155_品质角标_52x26", "0158_品质角标_52x26", "0161_品质角标_52x26", "0152_品质角标_52x26", "0155_品质角标_52x26", "0158_品质角标_52x26", "0161_品质角标_52x26", "0152_品质角标_52x26", "0152_品质角标_52x26", "0158_品质角标_52x26" };
        int[] 背包数量 = { 66, 12, 9, 5, 1, 3, 66, 12, 9, 5, 1, 3, 66, 12, 9, 5, 1, 3 };
        int[] 背包图标 = { 6, 2, 4, 8, 2, 4, 8, 6, 2, 4, 8, 6, 2, 4, 8, 6, 6, 4 };
        for (int i = 0; i < 18; i++)
        {
            GameObject 格 = Object.Instantiate(背包prefab, 背包);
            格.transform.Find("品质底").GetComponent<Image>().sprite = 取图("04_品质与物品/" + 背包底[i] + ".png");
            格.transform.Find("品质角标").GetComponent<Image>().sprite = 取图("04_品质与物品/" + 背包角标[i] + ".png");
            格.transform.Find("品质名").GetComponent<TextMeshProUGUI>().text = 背包品质[i];
            格.transform.Find("name").GetComponent<TextMeshProUGUI>().text = 背包名[i];
            格.transform.Find("count").GetComponent<TextMeshProUGUI>().text = 背包数量[i].ToString();
            格.transform.Find("icon").GetComponent<Image>().sprite = 取宝物(背包图标[i]);
            if (i == 1)
            {
                格.transform.Find("选中").gameObject.SetActive(true);
                格.transform.Find("name").GetComponent<TextMeshProUGUI>().color = 色("#753E12");
            }
        }

        // ---------- 全局效果 4 条
        GameObject 效果prefab = AssetDatabase.LoadAssetAtPath<GameObject>(全局效果item路径);
        Transform 效果 = win.Find("全局效果/Scroll View/Content");
        string[] 效果宝名 = { "镇脉印", "聚灵葫芦", "寻珍镜", "混元珠" };
        string[] 效果描述 = { "全体挖掘速度", "全局灵气收益", "宝箱获得概率", "全局灵矿产出" };
        string[] 效果数值 = { "+10%", "+16%", "+3%", "+12%" };
        int[] 效果图 = { 8, 2, 4, 6 };
        for (int i = 0; i < 4; i++)
        {
            GameObject 项 = Object.Instantiate(效果prefab, 效果);
            项.transform.Find("name").GetComponent<TextMeshProUGUI>().text = 效果宝名[i];
            项.transform.Find("desc").GetComponent<TextMeshProUGUI>().text = 效果描述[i];
            项.transform.Find("数值").GetComponent<TextMeshProUGUI>().text = 效果数值[i];
            项.transform.Find("icon").GetComponent<Image>().sprite = 取宝物(效果图[i]);
        }

        // ---------- 宝物详情
        Transform 详情 = win.Find("宝物详情");
        详情.Find("name").GetComponent<TextMeshProUGUI>().text = "聚灵葫芦";
        详情.Find("品质").GetComponent<TextMeshProUGUI>().text = "稀有";
        详情.Find("icon").GetComponent<Image>().sprite = 取宝物(2);
        详情.Find("效果").GetComponent<TextMeshProUGUI>().text = "全局灵气收益 +8%";

        // ---------- 分解确认浮层（窗口24）
        if (含分解弹窗)
        {
            Transform 浮层 = win.Find("宝物分解弹窗");
            if (浮层 == null) return "缺节点：宝物分解弹窗，请先执行宝物分解拼装";
            浮层.gameObject.SetActive(true);
            浮层.SetAsLastSibling();
            win.Find("界面外框").SetAsLastSibling();
            浮层.Find("icon").GetComponent<Image>().sprite = 取宝物(2);
            浮层.Find("name").GetComponent<TextMeshProUGUI>().text = "聚灵葫芦";
            浮层.Find("碎片数量").GetComponent<TextMeshProUGUI>().text = "20";
        }

        void 置层(Transform t)
        {
            t.gameObject.layer = 5;
            foreach (Transform c in t) 置层(c);
        }
        置层(go.transform);

        GameObject 相机节点 = new GameObject("宝物截图相机", typeof(Camera));
        Camera 相机 = 相机节点.GetComponent<Camera>();
        相机.orthographic = true;
        相机.orthographicSize = 5.4f;
        相机.cullingMask = 1 << 5;
        相机.clearFlags = CameraClearFlags.SolidColor;
        相机.backgroundColor = new Color(0.08f, 0.1f, 0.09f, 1);
        相机节点.transform.position = new Vector3(0, 0, -10);
        相机节点.transform.rotation = Quaternion.identity;

        Canvas 画布 = canvas.GetComponent<Canvas>();
        画布.renderMode = RenderMode.ScreenSpaceCamera;
        画布.worldCamera = 相机;
        画布.planeDistance = 20;
        画布.scaleFactor = 1;
        CanvasScaler 缩放 = canvas.GetComponent<CanvasScaler>();
        if (缩放 != null)
        {
            缩放.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            缩放.scaleFactor = 1;
        }

        Canvas.ForceUpdateCanvases();
        RenderTexture rt = new RenderTexture(1920, 1080, 24);
        相机.targetTexture = rt;
        相机.Render();
        RenderTexture.active = rt;
        Texture2D tex = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0);
        tex.Apply();
        System.IO.File.WriteAllBytes(输出目录 + (含分解弹窗 ? "/灵矿场宝物分解_拼装对照.png" : "/灵矿场宝物佩戴_拼装对照.png"), tex.EncodeToPNG());
        RenderTexture.active = null;
        相机.targetTexture = null;
        Object.DestroyImmediate(rt);
        Object.DestroyImmediate(tex);

        Object.DestroyImmediate(go);
        Object.DestroyImmediate(相机节点);
        return "截图完成";
    }

    static Image 空图(Transform parent, string name, float x, float y, float w, float h)
    {
        RectTransform rt = 节点(parent, name);
        定位(rt, x, y, w, h);
        Image img = rt.gameObject.AddComponent<Image>();
        img.raycastTarget = false;
        img.preserveAspect = true;
        return img;
    }

    static Image 纯色(Transform parent, string name, float x, float y, float w, float h, Color 颜色)
    {
        RectTransform rt = 节点(parent, name);
        定位(rt, x, y, w, h);
        Image img = rt.gameObject.AddComponent<Image>();
        img.color = 颜色;
        img.raycastTarget = false;
        return img;
    }

    static Image 图美术(Transform parent, string name, string 完整路径, float x, float y, float w, float h)
    {
        RectTransform rt = 节点(parent, name);
        定位(rt, x, y, w, h);
        Image img = rt.gameObject.AddComponent<Image>();
        img.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(完整路径);
        if (img.sprite == null) Debug.LogError("美术缺失：" + 完整路径);
        img.raycastTarget = false;
        img.type = Image.Type.Simple;
        img.preserveAspect = true;
        return img;
    }

    // ---------------------------------------------------------------- 基础工具

    static void 清空(Transform t)
    {
        for (int i = t.childCount - 1; i >= 0; i--)
        {
            Object.DestroyImmediate(t.GetChild(i).gameObject);
        }
    }

    static Button 加按钮(Graphic 目标)
    {
        目标.raycastTarget = true;
        Button 按钮 = 目标.gameObject.AddComponent<Button>();
        按钮.transition = Selectable.Transition.None;
        按钮.targetGraphic = 目标;
        return 按钮;
    }

    static Sprite 载图(string 相对路径)
    {
        Sprite 图 = AssetDatabase.LoadAssetAtPath<Sprite>(切图根 + 相对路径);
        if (图 == null) Debug.LogError("切图缺失：" + 切图根 + 相对路径);
        return 图;
    }

    static Sprite 载共享(string 资源名)
    {
        Sprite 图 = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/Sprite/灵矿场/" + 资源名 + ".png");
        if (图 == null) Debug.LogError("共享切图缺失：" + 资源名);
        return 图;
    }

    static Color 色(string hex)
    {
        Color c;
        ColorUtility.TryParseHtmlString(hex, out c);
        return c;
    }

    static RectTransform 节点(Transform parent, string name)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.localScale = Vector3.one;
        rt.localRotation = Quaternion.identity;
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1);
        return rt;
    }

    static void 定位固定(RectTransform rt, float x, float y, float w, float h)
    {
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = new Vector2(x, -y);
        rt.sizeDelta = new Vector2(w, h);
    }

    static void 定位(RectTransform rt, float x, float y, float w, float h)
    {
        rt.anchoredPosition = new Vector2(x, -y);
        rt.sizeDelta = new Vector2(w, h);
    }

    static Transform 容器(Transform parent, string name)
    {
        RectTransform rt = 节点(parent, name);
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        return rt;
    }

    static Image 图(Transform parent, string name, string 相对路径, float x, float y, float w, float h)
    {
        RectTransform rt = 节点(parent, name);
        定位(rt, x, y, w, h);
        Image img = rt.gameObject.AddComponent<Image>();
        img.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(切图根 + 相对路径);
        if (img.sprite == null) Debug.LogError("切图缺失：" + 切图根 + 相对路径);
        img.raycastTarget = false;
        img.type = Image.Type.Simple;
        return img;
    }

    static void 填充(Image img, float 比例)
    {
        img.type = Image.Type.Filled;
        img.fillMethod = Image.FillMethod.Horizontal;
        img.fillOrigin = 0;
        img.fillAmount = 比例;
    }

    static TextMeshProUGUI 文(Transform parent, string name, string 内容, float x, float y, float w, float h,
        float 字号, Color 颜色, int 多语言Key = -1)
    {
        RectTransform rt = 节点(parent, name);
        定位(rt, x, y, w, h);
        TextMeshProUGUI t = rt.gameObject.AddComponent<TextMeshProUGUI>();
        t.font = 字体;
        if (字体 != null) t.fontSharedMaterial = 字体.material;
        t.text = 内容;
        t.fontSize = 字号;
        t.color = 颜色;
        t.alignment = TextAlignmentOptions.Center;
        t.enableWordWrapping = false;
        t.overflowMode = TextOverflowModes.Overflow;
        t.raycastTarget = false;

        if (多语言Key > 0)
        {
            多语言Tool tool = rt.gameObject.AddComponent<多语言Tool>();
            tool.多语言Key = 多语言Key;
            tool.text = t;
        }
        return t;
    }

    static Button 按钮(Transform parent, string name, float x, float y, float w, float h, UnityEngine.Events.UnityAction 点击)
    {
        RectTransform rt = 节点(parent, name);
        定位(rt, x, y, w, h);
        Image img = rt.gameObject.AddComponent<Image>();
        img.color = new Color(1, 1, 1, 0);
        img.raycastTarget = true;

        Button btn = rt.gameObject.AddComponent<Button>();
        btn.transition = Selectable.Transition.None;
        btn.targetGraphic = img;
        if (点击 != null) btn.onClick.AddListener(点击);

        UI提亮 提亮 = rt.gameObject.AddComponent<UI提亮>();
        提亮.提亮材质 = 提亮材质;
        return btn;
    }

    static Button 底栏按钮(Transform parent, string name, float x, float y, float w, float h,
        string 图标路径, float 图标x, float 图标y, float 图标w, float 图标h, int 文字Key)
    {
        Button btn = 按钮(parent, name, x, y, w, h, null);
        图(btn.transform, "图标", 图标路径, 图标x, 图标y, 图标w, 图标h);
        文(btn.transform, "文字", name, 93, 5, 62, 30, 30, 色("#FFE3A1"), 文字Key);
        return btn;
    }
}
