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

    public const string 版本 = "v6";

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

    // ---------------------------------------------------------------- 基础工具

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
