using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public class PreviewFWPanel
{
    public static string Run(string panelName)
    {
        var path = "Assets/Resources/Prefabs/Window/炼器/炼器界面.prefab";
        AssetDatabase.Refresh();
        var root = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        var cur = PrefabStageUtility.GetCurrentPrefabStage();
        if (cur != null)
        {
            cur.ClearDirtiness();
            StageUtility.GoBackToPreviousStage();
        }
        AssetDatabase.OpenAsset(root);
        var stage = PrefabStageUtility.GetCurrentPrefabStage();
        if (stage == null) { AssetDatabase.OpenAsset(root); stage = PrefabStageUtility.GetCurrentPrefabStage(); }
        if (stage == null) return "stage null";
        var c = stage.prefabContentsRoot;

        var panels = new string[] { "法器打造panel", "法器洗练panel", "仙石镶嵌panel", "仙石重铸panel", "符文附魔panel", "符文熔炼panel", "符文洗练panel", "符文融合panel" };
        foreach (var p in panels)
        {
            var t = c.transform.Find("Canvas/" + p);
            if (t != null) t.gameObject.SetActive(p == panelName);
        }

        // 临时填充示例 item，仅预览用
        if (panelName == "符文附魔panel")
        {
            var content = c.transform.Find("Canvas/符文附魔panel/左panel/背包");
            var 法器 = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/Prefabs/Window/符文之地/符文附魔法器item.prefab");
            var 符文 = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/Prefabs/Window/符文之地/符文附魔符文item.prefab");
            for (int i = 0; i < 8; i++)
            {
                var ins = (GameObject)PrefabUtility.InstantiatePrefab(i < 4 ? 法器 : 符文, content);
                ins.name = "预览item" + i;
            }
            LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)content);
        }
        else if (panelName == "符文熔炼panel")
        {
            var content = c.transform.Find("Canvas/符文熔炼panel/左panel/背包");
            var 符文 = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/Prefabs/Window/符文之地/符文熔炼选择item.prefab");
            for (int i = 0; i < 10; i++)
            {
                var ins = (GameObject)PrefabUtility.InstantiatePrefab(符文, content);
                ins.name = "预览item" + i;
            }
            LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)content);
        }
        else if (panelName == "符文洗练panel" || panelName == "符文融合panel")
        {
            var content = c.transform.Find("Canvas/" + panelName + "/左panel/背包");
            var item = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/Prefabs/Window/炼器/" + (panelName == "符文洗练panel" ? "符文洗练item" : "符文融合item") + ".prefab");
            for (int i = 0; i < 30; i++)
            {
                var ins = (GameObject)PrefabUtility.InstantiatePrefab(item, content);
                ins.name = "预览item" + i;
            }
            LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)content);
        }

        // 预览用：运行时才赋图的空占位改成透明，避免白块挡住观察
        var panelT = c.transform.Find("Canvas/" + panelName);
        if (panelT != null)
        {
            foreach (var img in panelT.GetComponentsInChildren<Image>(true))
            {
                if (img.sprite == null && img.color.a > 0.01f && img.color.r > 0.9f && img.color.g > 0.9f && img.color.b > 0.9f)
                {
                    var col = img.color; col.a = 0; img.color = col;
                }
            }
        }

        var sv = SceneView.lastActiveSceneView;
        if (sv != null)
        {
            sv.in2DMode = true;
            sv.Frame(new Bounds(new Vector3(960, 540, 0), new Vector3(1920, 1080, 0)), true);
            sv.Repaint();
        }
        return "preview " + panelName;
    }
}
