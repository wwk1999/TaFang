using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace HongHuang.BagV07
{
    public sealed class HongHuangBagImporter : EditorWindow
    {
        public const string Folder = "Assets/HongHuangBagV07/";
        GameObject original;
        TextAsset json;
        BagLayout data;
        int choice;

        [MenuItem("Tools/洪荒/储物袋全屏 V07")]
        static void Open() { GetWindow<HongHuangBagImporter>("储物袋全屏 V07").Show(); }
        void OnEnable()
        {
            minSize = new Vector2(470, 350);
            if (!json) json = AssetDatabase.LoadAssetAtPath<TextAsset>(Folder + "BagLayout.json");
            if (!original)
            {
                var paths = AssetDatabase.FindAssets("储物袋界面 t:Prefab")
                    .Select(AssetDatabase.GUIDToAssetPath)
                    .Where(p => Path.GetFileName(p) == "储物袋界面.prefab").ToArray();
                if (paths.Length == 1) original = AssetDatabase.LoadAssetAtPath<GameObject>(paths[0]);
            }
            Read();
        }
        void Read()
        {
            data = json ? JsonUtility.FromJson<BagLayout>(json.text) : null;
            if (data == null || data.version != "1.0" || data.revision != "V07" || data.controls == null || data.basis != "top-left-px" ||
                data.parts == null || data.screens == null || data.screens.Length == 0 ||
                data.bindings == null || data.dependencies == null) { data = null; return; }
            choice = Mathf.Clamp(choice, 0, data.screens.Length - 1);
        }
        void OnGUI()
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("储物袋全屏 V07   /   主界面", EditorStyles.boldLabel);
            original = (GameObject)EditorGUILayout.ObjectField("原预制体", original, typeof(GameObject), false);
            EditorGUI.BeginChangeCheck();
            json = (TextAsset)EditorGUILayout.ObjectField("布局配置", json, typeof(TextAsset), false);
            if (EditorGUI.EndChangeCheck() || GUILayout.Button("重新读取配置")) Read();
            if (data == null) { EditorGUILayout.HelpBox("请选择 BagLayout.json", MessageType.Warning); return; }
            choice = EditorGUILayout.Popup("初始界面", choice, data.screens.Select(s => s.name).ToArray());
            EditorGUILayout.HelpBox("视觉副本只用于验收。接入副本保留原脚本，将 UI 加到主界面，点击会转发原业务按钮。仅在开发环境测试。原文件不改写。", MessageType.Info);
            using (new EditorGUI.DisabledScope(!original))
            {
                if (GUILayout.Button("核对原预制体节点和外部依赖")) { Read(); Check(original, true); }
                if (GUILayout.Button("基于原预制体生成视觉副本", GUILayout.Height(28))) Build(true);
                if (GUILayout.Button("生成接入副本（保留业务脚本）")) Build(true, true);
            }
            if (GUILayout.Button("仅生成独立样稿")) Build(false);
            if (GUILayout.Button("恢复本套图层的导入设置"))
            {
                try
                {
                    var files = AssetDatabase.FindAssets("t:Texture2D", new[] { Folder + "Layers" });
                    for (int i = 0; i < files.Length; i++)
                    {
                        string png = AssetDatabase.GUIDToAssetPath(files[i]);
                        if (EditorUtility.DisplayCancelableProgressBar("重新导入储物袋图层", png, (float)i / files.Length)) break;
                        AssetDatabase.ImportAsset(png, ImportAssetOptions.ForceUpdate);
                    }
                }
                finally { EditorUtility.ClearProgressBar(); }
            }
        }
        static Transform Resolve(Transform root, BagLayout.Binding b)
        {
            Transform node = root;
            foreach (int n in b.indices)
            {
                if (n < 0 || n >= node.childCount) { node = null; break; }
                node = node.GetChild(n);
            }
            if (b.indices.Length == 0) return root;
            string path = b.sourcePath.Substring(b.sourcePath.IndexOf('/') + 1);
            if (node && node.name == b.name)
            {
                var p = node;
                string found = p.name;
                while (p.parent && p.parent != root) { p = p.parent; found = p.name + "/" + found; }
                if (path == found) return node;
            }
            return root.Find(path);
        }
        bool Check(GameObject src, bool report)
        {
            if (!src || !AssetDatabase.GetAssetPath(src).EndsWith(".prefab") || data == null)
                throw new InvalidOperationException("请选择 Project 中的储物袋预制体和有效布局。");
            var absent = data.dependencies.Where(x => string.IsNullOrEmpty(AssetDatabase.GUIDToAssetPath(x.guid))).ToArray();
            var lost = data.bindings.Where(b => !Resolve(src.transform, b)).ToArray();
            bool hasCanvas = src.transform.Find(data.canvasPath) != null;
            string info = "节点匹配 " + (data.bindings.Length-lost.Length) + "/" + data.bindings.Length
                + "，外部预制体缺失 " + absent.Length + "。";
            if (absent.Length + lost.Length > 0 || !hasCanvas)
                Debug.LogWarning(info + "\n" + string.Join("\n", absent.Select(x => x.guid + " " + x.example)
                    .Concat(lost.Select(b => b.sourcePath + "  " + b.transform))));
            else Debug.Log(info);
            if (report) EditorUtility.DisplayDialog("储物袋核对", info + "详情见 Console。", "确定");
            return hasCanvas && absent.Length == 0 && lost.Length == 0;
        }
        static RectTransform Rect(Transform parent, string label, int w, int h, float x=0, float y=0)
        {
            var go = new GameObject(label.Replace('/', '／'), typeof(RectTransform));
            var r = (RectTransform)go.transform;
            r.SetParent(parent, false);
            r.anchorMin = r.anchorMax = r.pivot = new Vector2(0, 1);
            r.sizeDelta = new Vector2(w, h);
            r.anchoredPosition = new Vector2(x, -y);
            go.layer = parent.gameObject.layer;
            return r;
        }
        static void Wire(BagVisualDeck deck, Dictionary<string,Texture2D> textures, bool live)
        {
            var d=deck.Config;
            var host=deck.transform;
            var components=host.gameObject.AddComponent<BagBindings>();
            var images=new Dictionary<string, RawImage>();
            for(int j=0;j<d.parts.Length;j++)
            {
                var p=d.parts[j];
                for(int i=0;i<p.images.Length;i++)
                    images.Add(p.images[i].id,deck.groups[j].GetChild(i).GetComponent<RawImage>());
            }
            components.deck=deck;
            components.forwardClicks=live;
            components.grades=d.grades.Select(g=>textures[g.tex]).ToArray();
            components.focus=images["focus"];
            components.portrait=images["portrait"];
            components.progress=images["fill"];
            components.cursor=images["handle"];
            components.fullBar=AssetDatabase.LoadAssetAtPath<Texture2D>(Folder+"Layers/"+d.fullBar+".png");
            if(!components.fullBar)throw new FileNotFoundException(d.fullBar);
            components.active=textures[d.tabActive];
            components.idle=textures[d.tabIdle];
            var slots=Rect(host,"物品内容挂点",d.width,d.height);
            var fields=Rect(host,"动态文字挂点",d.width,d.height);
            components.samples=d.dynamic.Select(x=>images[x.id]).ToArray();
            components.fields=d.dynamic.Select(x=>Rect(fields,x.id,x.w,x.h,x.x,x.y)).ToArray();
            var hits=Rect(host,"交互热区",d.width,d.height);
            var background=hits.gameObject.AddComponent<Image>();
            background.color=Color.clear;
            var output=new List<BagBindings.Entry>();
            foreach(var c in d.controls)
            {
                var entry=new BagBindings.Entry();
                entry.id=c.id;
                var b=Rect(hits,c.id+" "+c.title,c.w,c.h,c.x,c.y);
                var img=b.gameObject.AddComponent<Image>();
                img.color=Color.clear;
                var button=entry.hit=b.gameObject.AddComponent<Button>();
                button.targetGraphic=img;
                button.navigation=new Navigation {mode=Navigation.Mode.None};
                var tint=button.colors;
                tint.normalColor=tint.disabledColor=Color.clear;
                tint.highlightedColor=tint.selectedColor=new Color(1f,.88f,.54f,.45f);
                tint.pressedColor=new Color(.15f,.07f,.02f,.85f);
                tint.fadeDuration=.08f;button.colors=tint;
                img.color=new Color(1f,1f,1f,.16f);
                var src=deck.SourceNode(c.node);
                if(src && (c.mode=="action" || c.mode=="tab"))entry.original=src.GetComponent<Button>();
                var alt=deck.SourceNode(c.alt);
                if(alt)entry.alternative=alt.GetComponent<Button>();
                if(c.mode=="tab")entry.frame=images[c.id+"Bg"];
                if(c.mode=="slot"||c.mode=="equipment")
                {
                    entry.frame=images[c.id+"Frame"];
                    entry.strip=images[c.id+"Strip"];
                    var t=Rect(slots,c.id,c.w,c.h,c.x,c.y);
                    entry.content=t;
                    var icon=c.mode=="slot"?d.grid.icon:d.grid.gearIcon;
                    Rect(t,"Icon",icon.w,icon.h,icon.x,icon.y);
                    if(c.mode=="slot")
                    {
                        var name=d.grid.name;var count=d.grid.count;
                        Rect(t,"Name",name.w,name.h,name.x,name.y);
                        Rect(t,"Count",count.w,count.h,count.x,count.y);
                    }
                    else Rect(t,"Level",54,20,23,61);
                }
                output.Add(entry);
            }
            components.entries=output.ToArray();
            deck.groups[deck.groups.Length-1].SetAsLastSibling();
        }
        public void Build(bool fromPrefab, bool live = false)
        {
            Read();
            if (data == null) throw new InvalidOperationException("配置失效");
            if (fromPrefab && !Check(original, false))
            {
                EditorUtility.DisplayDialog("原工程依赖不完整", "请在原工程内生成副本，或先选择独立样稿。缺失项见 Console。", "确定");
                return;
            }
            var raw = Type.GetType("UnityEngine.UI.RawImage, UnityEngine.UI", true);
            var scale = Type.GetType("UnityEngine.UI.CanvasScaler, UnityEngine.UI", true);
            var textures = new Dictionary<string,Texture2D>();
            foreach (var p in data.parts)
            foreach (var pic in p.images)
            {
                if (!textures.TryGetValue(pic.tex, out var tex))
                {
                    tex = AssetDatabase.LoadAssetAtPath<Texture2D>(Folder + "Layers/" + pic.tex + ".png");
                    if (!tex) throw new FileNotFoundException("缺少图层 " + pic.tex);
                    textures.Add(pic.tex, tex);
                }
                if (tex.width != pic.w || tex.height != pic.h) throw new InvalidOperationException("请先点击「恢复本套图层的导入设置」。尺寸异常图层 " + pic.tex);
            }
            string path = AssetDatabase.GenerateUniqueAssetPath(Folder + (live ? "储物袋_V07接入副本" : fromPrefab ? "储物袋_V07视觉副本" : "储物袋_V07独立样稿") + ".prefab");
            Scene scene = default;
            GameObject root = null;
            try
            {
                if (fromPrefab)
                {
                    root = PrefabUtility.LoadPrefabContents(AssetDatabase.GetAssetPath(original));
                    root.name = Path.GetFileNameWithoutExtension(path);
                    if (!live) foreach (var script in root.GetComponents<MonoBehaviour>()) if (script) script.enabled = false;
                }
                else
                {
                    scene = EditorSceneManager.NewPreviewScene();
                    root = new GameObject(Path.GetFileNameWithoutExtension(path));
                    SceneManager.MoveGameObjectToScene(root, scene);
                    var canvas = Rect(root.transform, data.canvasPath, data.width, data.height).gameObject;
                    canvas.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
                    var c = canvas.AddComponent(scale);
                    ((CanvasScaler)c).screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
                    var mode = scale.GetProperty("uiScaleMode");
                    mode.SetValue(c, Enum.ToObject(mode.PropertyType, 1));
                    scale.GetProperty("referenceResolution").SetValue(c, new Vector2(data.width, data.height));
                }
                var host = root.transform.Find(data.canvasPath);
                if (!host || !host.GetComponent<Canvas>()) throw new InvalidOperationException("未找到原 Canvas");
                var links = data.bindings.Select(b => fromPrefab ? Resolve(root.transform,b) : null).ToArray();
                if (!host.GetComponent<GraphicRaycaster>())host.gameObject.AddComponent<GraphicRaycaster>();
                Transform parent=host;
                if(!live)
                {
                    for(int i=0;i<host.childCount;i++)host.GetChild(i).gameObject.SetActive(false);
                    host.gameObject.SetActive(true);
                    root.SetActive(true);
                }
                else
                {
                    parent=links[Array.FindIndex(data.bindings,b=>b.key==3)];
                    // 保留旧节点、对象引用和布局，隐藏副本旧内容，弹窗仍归原 Canvas 管理。
                    var bg=parent.GetComponent<Graphic>();
                    if(bg){ bg.color=Color.clear; bg.raycastTarget=false; }
                    foreach(int key in new int[]{4,71,116,119})
                    {
                        Transform old=links[Array.FindIndex(data.bindings,b=>b.key==key)];
                        var cg=old.GetComponent<CanvasGroup>() ?? old.gameObject.AddComponent<CanvasGroup>();
                        cg.alpha=0; cg.blocksRaycasts=false;
                    }
                }
                var panel=Rect(parent,"储物袋视觉试装",data.width,data.height);
                panel.anchorMin = panel.anchorMax = panel.pivot = Vector2.one * .5f;
                panel.anchoredPosition = Vector2.zero;
                var deck = panel.gameObject.AddComponent<BagVisualDeck>();
                deck.sourceNodes = links;
                deck.layout = json;
                deck.groups = new RectTransform[data.parts.Length];
                var texture = raw.GetProperty("texture");
                var ray = raw.GetProperty("raycastTarget");
                for (int i=0; i<data.parts.Length; i++)
                {
                    var p = data.parts[i];
                    var group = deck.groups[i] = Rect(panel, p.key, p.width, p.height);
                    group.gameObject.SetActive(false);
                    int n=0;
                    foreach (var pic in p.images)
                    {
                        var item = Rect(group, (++n).ToString("000")+" "+pic.label, pic.w, pic.h, pic.x, pic.y);
                        var image = item.gameObject.AddComponent(raw);
                        texture.SetValue(image, textures[pic.tex]);
                        ray.SetValue(image, false);
                    }
                }
                if (!deck.Show(data.screens[choice].id)) throw new InvalidOperationException("未找到界面");
                Wire(deck, textures, live);
                PrefabUtility.SaveAsPrefabAsset(root, path, out bool ok);
                if (!ok) throw new InvalidOperationException("保存视觉副本失败");
            }
            finally
            {
                if (fromPrefab && root) PrefabUtility.UnloadPrefabContents(root);
                if (!fromPrefab && scene.IsValid()) EditorSceneManager.ClosePreviewScene(scene);
            }
            var saved = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            Selection.activeObject = saved;
            EditorGUIUtility.PingObject(saved);
            Debug.Log("储物袋视觉稿已生成 " + path + "。V07 主界面使用 BagBindings 接入物品内容和动作。");
        }
    }

    [CustomEditor(typeof(BagVisualDeck))]
    public sealed class BagDeckEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            var deck = (BagVisualDeck)target;
            if (!deck.layout) return;
            var screens = deck.Config.screens;
            int index = Array.FindIndex(screens, x => x.id == deck.current);
            using (new EditorGUI.DisabledScope(EditorUtility.IsPersistent(deck)))
            {
                int picked = EditorGUILayout.Popup("画面", index, screens.Select(x => x.name).ToArray());
                if (picked != index && picked >= 0)
                {
                    Undo.RegisterFullObjectHierarchyUndo(deck.gameObject, "切换画面");
                    deck.Show(screens[picked].id);
                    EditorUtility.SetDirty(deck);
                }
            }
            using (new EditorGUI.DisabledScope(true))
            {
                EditorGUILayout.ObjectField("配置", deck.layout, typeof(TextAsset), false);
                if (index >= 0) EditorGUILayout.ObjectField("原界面节点", deck.SourceNode(screens[index].target), typeof(Transform), true);
            }
        }
    }

    public sealed class BagArtSettings : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(HongHuangBagImporter.Folder+"Layers/", StringComparison.Ordinal)) return;
            var a=(TextureImporter)assetImporter;
            a.textureType=TextureImporterType.Default;
            a.npotScale=TextureImporterNPOTScale.None;
            a.mipmapEnabled=false;
            a.sRGBTexture=true;
            a.alphaIsTransparency=true;
            a.maxTextureSize=4096;
            a.textureCompression=TextureImporterCompression.Uncompressed;
            a.wrapMode=TextureWrapMode.Clamp;
            a.filterMode=FilterMode.Bilinear;
        }
    }
}
