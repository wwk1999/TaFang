using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using TMPro;

public class PreviewXianNv
{
    static void Frame()
    {
        var sv = SceneView.lastActiveSceneView;
        if (sv != null)
        {
            sv.in2DMode = true;
            sv.Frame(new Bounds(new Vector3(960, 540, 0), new Vector3(1920, 1080, 0)), true);
            sv.Repaint();
        }
    }

    public static string RunMain()
    {
        var path = "Assets/Resources/Prefabs/Window/仙女殿/仙女殿界面.prefab";
        AssetDatabase.Refresh();
        var root = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        var cur = PrefabStageUtility.GetCurrentPrefabStage();
        if (cur != null) { cur.ClearDirtiness(); StageUtility.GoBackToPreviousStage(); }
        AssetDatabase.OpenAsset(root);
        var stage = PrefabStageUtility.GetCurrentPrefabStage();
        if (stage == null) return "stage null";
        var c = stage.prefabContentsRoot;

        c.transform.Find("Canvas/详情窗口 (1)").gameObject.SetActive(false);
        c.transform.Find("Canvas/灵植赠送窗口").gameObject.SetActive(false);

        // 第一行选中态
        var content = c.transform.Find("Canvas/bg/列表/Viewport/Content");
        if (content.childCount > 0)
        {
            var first = content.GetChild(0);
            first.GetComponent<Image>().sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/Sprite/仙女殿新/仙女名录行_选中_345x103.png");
            first.Find("content/name").GetComponent<TextMeshProUGUI>().color = new Color32(0xFF, 0xE3, 0xA8, 0xFF);
            first.Find("content/等级").GetComponent<TextMeshProUGUI>().color = new Color32(0xFF, 0xE3, 0xA8, 0xFF);
        }

        // 立绘/诗签文字按设计稿样例
        var bg = c.transform.Find("Canvas/bg");
        bg.Find("仙子名").GetComponent<TextMeshProUGUI>().text = "秦照雪";
        bg.Find("描述1").GetComponent<TextMeshProUGUI>().text = "寒锋映雪，心若冰壶";
        bg.Find("描述2").GetComponent<TextMeshProUGUI>().text = "霜华照夜，剑凛九霄";

        LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)content);
        LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)c.transform.Find("Canvas/bg/等级列表"));
        LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)c.transform.Find("Canvas/bg/灵植列表"));
        Canvas.ForceUpdateCanvases();

        Frame();
        return "preview main ok";
    }

    public static string RunGift()
    {
        var path = "Assets/Resources/Prefabs/Window/仙女殿/仙女殿界面.prefab";
        AssetDatabase.Refresh();
        var root = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        var cur = PrefabStageUtility.GetCurrentPrefabStage();
        if (cur != null) { cur.ClearDirtiness(); StageUtility.GoBackToPreviousStage(); }
        AssetDatabase.OpenAsset(root);
        var stage = PrefabStageUtility.GetCurrentPrefabStage();
        if (stage == null) return "stage null";
        var c = stage.prefabContentsRoot;

        c.transform.Find("Canvas/详情窗口 (1)").gameObject.SetActive(false);
        c.transform.Find("Canvas/灵植赠送窗口").gameObject.SetActive(true);

        var grid = c.transform.Find("Canvas/灵植赠送窗口/Canvas/弹窗/背包");
        LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)grid);
        Canvas.ForceUpdateCanvases();
        Frame();
        return "preview gift ok";
    }
}
