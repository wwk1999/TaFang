using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// 丹药选择弹窗的拼装预览：把 MainWindow.prefab 里的弹窗复制一份摆到当前场景（Overlay 画布），
/// 用 Game 视图看效果，看完点「清除丹药选择弹窗预览」删掉，不改动场景资源。
/// 菜单：工具/摆放丹药选择弹窗预览、工具/清除丹药选择弹窗预览
/// </summary>
public static class 丹药选择弹窗预览
{
    const string 主窗口 = "Assets/Resources/Prefabs/Window/MainWindow.prefab";
    const string 丹药Item路径 = "Assets/Resources/Prefabs/Window/炼丹界面/丹药选择Item.prefab";
    const string 资源根 = "Assets/Resources/Sprite/关卡新/";
    const string 预览名 = "预览_丹药选择弹窗";

    [MenuItem("工具/摆放丹药选择弹窗预览")]
    public static void 摆放()
    {
        清除();

        var 主 = PrefabUtility.LoadPrefabContents(主窗口);
        try
        {
            var 源 = 主.GetComponentInChildren<丹药选择弹窗>(true).transform.Find("Canvas");
            var 副本 = Object.Instantiate(源.gameObject);
            副本.name = 预览名;
            副本.SetActive(true);
            EditorSceneManager.MoveGameObjectToScene(副本, SceneManager.GetActiveScene());

            var 画布 = 副本.GetComponent<Canvas>();
            画布.renderMode = RenderMode.ScreenSpaceOverlay;
            画布.worldCamera = null;
            var 框 = (RectTransform)副本.transform;
            框.anchorMin = 框.anchorMax = new Vector2(0.5f, 0.5f);
            框.pivot = new Vector2(0.5f, 0.5f);
            框.sizeDelta = new Vector2(1920f, 1080f);
            框.anchoredPosition = Vector2.zero;

            var content = 副本.transform.Find("弹窗/丹药列表/Viewport/Content");
            var 模板 = AssetDatabase.LoadAssetAtPath<GameObject>(丹药Item路径);
            string[] 品质 = { "黄品", "玄品", "地品", "天品", "宇品", "宙品", "洪品", "荒品" };
            for (int i = 0; i < 10; i++)
            {
                var 项 = (GameObject)PrefabUtility.InstantiatePrefab(模板, content);
                var 项脚本 = 项.GetComponent<丹药选择Item>();
                if (项脚本 != null) 项脚本.enabled = false;

                项.transform.Find("bg").GetComponent<Image>().sprite =
                    AssetDatabase.LoadAssetAtPath<Sprite>(资源根 + "八品/" + 品质[i % 品质.Length] + "/方格底.png");
                项.transform.Find("bg/content/name").GetComponent<TextMeshProUGUI>().text = "火元丹·" + (i % 4 + 1) + "阶";
                项.transform.Find("bg/content/count").GetComponent<TextMeshProUGUI>().text = (i + 1).ToString();
                项.transform.Find("bg/content/gou").gameObject.SetActive(i == 0);
                项.transform.Find("bg/content/Image").GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.35f);
            }

            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(框);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(主);
        }
    }

    [MenuItem("工具/清除丹药选择弹窗预览")]
    public static void 清除()
    {
        var go = GameObject.Find(预览名);
        if (go != null) Object.DestroyImmediate(go);
    }
}
