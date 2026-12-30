using System.Collections.Generic;
using System.Text;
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

        图(信息content, "升星按钮底", "03_按钮与状态/0070_操作按钮_297x70.png", 44, 393, 297, 70);
        Button 升星按钮 = 按钮(信息content, "升星", 53, 398, 279, 53, null);
        文(升星按钮.transform, "文字", "升星", 112, 13, 55, 27, 26, 色("#FFEDC6"), 367);
        图(信息content, "解雇按钮底", "03_按钮与状态/0071_操作按钮_293x66.png", 352, 395, 293, 66);
        Button 解雇按钮 = 按钮(信息content, "解雇", 359, 398, 279, 53, null);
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
            筛选按钮[i].image.sprite = i == 0 ? 载图("03_按钮与状态/0072_页签_115x60.png") : 载共享("按钮暗");
            筛选按钮[i].image.color = Color.white;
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

        图(背包, "左翻页底", "03_按钮与状态/0021_队伍翻页底_45x41.png", 433, 989, 45, 41);
        图(背包, "左翻页箭头", "03_按钮与状态/0022_翻页箭头_9x17.png", 451, 1001, 9, 17);
        Button 左翻页 = 按钮(背包, "左翻页", 433, 989, 45, 41, null);
        TextMeshProUGUI 页数 = 文(背包, "页数", "1 / 2", 500, 995, 61, 28, 23, 色("#233F3B"));
        图(背包, "右翻页底", "03_按钮与状态/0023_队伍翻页底_45x41.png", 569, 989, 45, 41);
        图(背包, "右翻页箭头", "03_按钮与状态/0024_翻页箭头_9x17.png", 587, 1001, 9, 17);
        Button 右翻页 = 按钮(背包, "右翻页", 569, 989, 45, 41, null);

        图(背包, "分解按钮底", "03_按钮与状态/0073_操作按钮_161x62.png", 1358, 982, 161, 62);
        Button 分解按钮 = 按钮(背包, "分解", 1364, 985, 148, 49, null);
        文(分解按钮.transform, "文字", "分解", 47, 11, 54, 27, 26, 色("#FFEDC6"), 78);
        图(背包, "一键卸下按钮底", "03_按钮与状态/0074_操作按钮_169x62.png", 1523, 982, 169, 62);
        Button 一键卸下 = 按钮(背包, "一键卸下", 1529, 985, 156, 49, null);
        文(一键卸下.transform, "文字", "一键卸下", 24, 11, 108, 27, 26, 色("#FFEDC6"), 682);
        图(背包, "一键穿戴按钮底", "03_按钮与状态/0075_操作按钮_173x66.png", 1694, 980, 173, 66);
        Button 一键穿戴 = 按钮(背包, "一键穿戴", 1702, 985, 156, 49, null);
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
