using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Config;

/// <summary>临时预览工具：把重建后的窗口面板渲染成 PNG 用于比对，用完即删。</summary>
public static class 弹窗预览渲染
{
    public static void 渲染(string 窗口节点, string 面板名, string 输出)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
        var camGo = new GameObject("Cam", typeof(Camera));
        SceneManager.MoveGameObjectToScene(camGo, scene);
        var cam = camGo.GetComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 540;
        cam.nearClipPlane = 0.1f;
        cam.farClipPlane = 1000;
        camGo.transform.position = new Vector3(960, 540, -100);
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.08f, 0.09f, 0.09f, 1);

        var canvasGo = new GameObject("Canvas", typeof(Canvas));
        SceneManager.MoveGameObjectToScene(canvasGo, scene);
        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = cam;
        canvas.planeDistance = 100;

        var main = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/Prefabs/Window/MainWindow.prefab");
        var panelT = main.transform.Find("UI/" + 窗口节点 + "/Canvas/" + 面板名);
        if (panelT == null) { Debug.LogError("找不到面板 " + 面板名); return; }
        var panel = Object.Instantiate(panelT.gameObject);
        panel.name = 面板名;
        SceneManager.MoveGameObjectToScene(panel, scene);
        panel.transform.SetParent(canvasGo.transform, false);
        var prt = (RectTransform)panel.transform;
        prt.anchorMin = new Vector2(0.5f, 0.5f);
        prt.anchorMax = new Vector2(0.5f, 0.5f);
        prt.pivot = new Vector2(0.5f, 0.5f);
        prt.anchoredPosition = Vector2.zero;
        prt.sizeDelta = new Vector2(1104, 648);

        bool 远古 = 面板名.Contains("远古");
        var 内容 = panel.transform.Find("关卡列表/Viewport/content");
        var itemPath = 远古
            ? "Assets/Resources/Prefabs/Window/远古遗迹/远古遗迹关卡item.prefab"
            : "Assets/Resources/Prefabs/Window/符文之地/符文之地关卡item.prefab";
        var itemPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(itemPath);
        string[] 名表 = 远古
            ? new[] { "最终伤害", "冷却缩减", "全元素增伤", "元素我为人人", "元素穿透溢出", "全职业增伤", "职业我为人人", "暴击率溢出" }
            : new[] { "1. 青木林", "2. 赤炎窟", "3. 黑风谷", "4. 玄水深渊", "5. 紫雷泽", "6. 白骨荒原", "7. 金戈壁", "8. 幻梦泽" };
        for (int i = 0; i < 名表.Length; i++)
        {
            var go = (GameObject)Object.Instantiate(itemPrefab, 内容, false);
            go.name = "行" + i;
            if (远古)
            {
                var c = go.GetComponent<远古遗迹关卡item>();
                c.关卡名.text = 名表[i];
                if (i == 1) { c.当前icon.gameObject.SetActive(true); c.bg.image.sprite = 关卡新图.列表选中; }
                if (i == 4) { c.关卡名.gameObject.SetActive(false); c.锁.SetActive(true); c.bg.image.sprite = 关卡新图.列表禁用; }
                if (i == 2) { c.已获得.SetActive(true); c.bg.image.sprite = 关卡新图.列表常态; }
            }
            else
            {
                var c = go.GetComponent<符文之地关卡item>();
                c.关卡名.text = 名表[i];
                if (i == 1) { c.当前icon.gameObject.SetActive(true); c.bg.image.sprite = 关卡新图.列表选中; }
                if (i == 6) { c.关卡名.gameObject.SetActive(false); c.锁.SetActive(true); c.suoText.text = "7. ???"; c.bg.image.sprite = 关卡新图.列表禁用; }
            }
        }

        var 敌人 = panel.transform.Find("敌人列表");
        var monster = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/Prefabs/Window/MonsterItem.prefab");
        for (int i = 0; i < 3; i++)
        {
            var m = (GameObject)Object.Instantiate(monster, 敌人, false);
            m.name = "敌人" + i;
            var img = m.transform.Find("Image");
            if (img != null) img.gameObject.SetActive(false);
        }

        var 掉落 = panel.transform.Find("掉落列表/Viewport/Content");
        var dropPath = 远古
            ? "Assets/Resources/Prefabs/Window/远古遗迹/遗迹掉落Item.prefab"
            : "Assets/Resources/Prefabs/Window/符文之地/符文之地掉落Item.prefab";
        var dropPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(dropPath);
        var 品质 = new[] { QualityType.宇品, QualityType.宙品, QualityType.洪品, QualityType.荒品 };
        for (int i = 0; i < 4; i++)
        {
            var d = (GameObject)Object.Instantiate(dropPrefab, 掉落, false);
            d.name = "掉落" + i;
            var bg = d.transform.Find("bg").GetComponent<Image>();
            bg.sprite = 关卡新图.方格底(品质[i]);
            var icon = d.transform.Find("Image");
            if (icon != null) icon.gameObject.SetActive(false);
            var nm = d.transform.Find("name").GetComponent<TextMeshProUGUI>();
            nm.text = 远古 ? "神物" : 品质[i].ToString();
        }

        var t = panel.transform.Find("关卡名")?.GetComponent<TextMeshProUGUI>();
        if (t != null) t.text = 远古 ? "无极灭世印" : "青木林";

        var rt = new RenderTexture(1920, 1080, 24, RenderTextureFormat.ARGB32);
        cam.targetTexture = rt;
        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)panel.transform);
        Canvas.ForceUpdateCanvases();
        cam.Render();
        RenderTexture.active = rt;
        var tex = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0);
        tex.Apply();
        System.IO.File.WriteAllBytes(输出, tex.EncodeToPNG());

        cam.targetTexture = null;
        RenderTexture.active = null;
        Object.DestroyImmediate(tex);
        rt.Release();
        Object.DestroyImmediate(rt);
        Object.DestroyImmediate(camGo);
        Object.DestroyImmediate(canvasGo);
        EditorSceneManager.CloseScene(scene, true);
    }

    public static void 两张()
    {
        渲染("远古遗迹窗口", "美术终版_远古遗迹", "D:/TFSSS/_preview_yao.png");
        渲染("符文之地窗口", "美术终版_符文之地", "D:/TFSSS/_preview_fu.png");
    }
}
