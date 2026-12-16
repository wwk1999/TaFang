using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace HongHuang.CloudBridge
{
    public static class CloudInstaller
    {
        const string Path="Assets/HongHuang/CloudBridge/";
        const string Menu="Tools/洪荒/云雾转场/";
        static readonly string[] Art={"Cover","MistA","MistB","MistC","ScrollA","ScrollB","DojoEdge","DojoLand"};

        static Texture2D Load(string relative)
        {
            string path=Path+relative;
            var ti=AssetImporter.GetAtPath(path) as TextureImporter;
            if(ti==null)throw new InvalidOperationException("找不到贴图 "+path+"，请检查目录或恢复 Example 文件夹。");
            if(ti.textureType!=TextureImporterType.Default || ti.mipmapEnabled ||
               ti.npotScale!=TextureImporterNPOTScale.None || ti.isReadable ||
               ti.wrapMode!=TextureWrapMode.Clamp || !ti.sRGBTexture ||
               !ti.alphaIsTransparency || ti.maxTextureSize<2048 || ti.filterMode!=FilterMode.Bilinear ||
               ti.textureCompression!=TextureImporterCompression.CompressedHQ ||
               ti.alphaSource!=TextureImporterAlphaSource.FromInput)
            {
                ti.textureType=TextureImporterType.Default; ti.mipmapEnabled=false;ti.npotScale=TextureImporterNPOTScale.None;
                ti.wrapMode=TextureWrapMode.Clamp;ti.sRGBTexture=true;ti.isReadable=false;
                ti.alphaSource=TextureImporterAlphaSource.FromInput;ti.alphaIsTransparency=true;
                ti.maxTextureSize=2048;ti.filterMode=FilterMode.Bilinear;
                ti.textureCompression=TextureImporterCompression.CompressedHQ;
                ti.SaveAndReimport();
            }
            var result=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if(!result)throw new InvalidOperationException("贴图导入失败 "+path);
            return result;
        }
        static CloudBridge Create()
        {
            var textures=new Texture2D[Art.Length];
            // 云雾贴图放在 Resources/CloudArt，运行时按 Resources 路径直读，故此处同步取该目录
            for(int i=0;i<Art.Length;i++)textures[i]=Load("Resources/CloudArt/"+Art[i]+".png");
            var root=new GameObject("HH_CloudBridge");
            var bridge=root.AddComponent<CloudBridge>();bridge.textures=textures;
            Undo.RegisterCreatedObjectUndo(root,"创建云雾转场");
            EditorUtility.SetDirty(bridge);Selection.activeGameObject=root;return bridge;
        }
        [MenuItem(Menu+"创建正式节点")]
        static void Production(){ Create(); }

        static RectTransform Full(Transform parent,string label)
        {
            var r=(RectTransform)new GameObject(label,typeof(RectTransform)).transform;
            r.SetParent(parent,false);r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;
            r.offsetMin=Vector2.zero;r.offsetMax=Vector2.zero;
            return r;
        }
        static RectTransform ArtLayer(Transform parent,string file)
        {
            var r=Full(parent,file);
            var raw=r.gameObject.AddComponent<RawImage>();raw.texture=Load("Example/"+file);raw.raycastTarget=false;
            return r;
        }
        static CloudBridge.Page Page(Transform parent,string key)
        {
            var p=new CloudBridge.Page();var r=Full(parent,key);
            p.root=r.gameObject;p.art=ArtLayer(r,key+".jpg");
            p.bars=ArtLayer(r,key+"Bars.png").gameObject.AddComponent<CanvasGroup>();
            p.signs=ArtLayer(r,key+"Signs.png").gameObject.AddComponent<CanvasGroup>();
            p.root.SetActive(false);return p;
        }
        [MenuItem(Menu+"创建预览样例")]
        static void Preview()
        {
            if(!AssetDatabase.IsValidFolder(Path+"Example")){
                Debug.LogError("示例需要 Example 文件夹，正式节点不依赖示例。");return;
            }
            var b=Create();
            var go=new GameObject("PreviewOnly",typeof(RectTransform),typeof(Canvas));
            go.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
            b.dojo=ArtLayer(go.transform,"Dojo.jpg").gameObject;
            b.east=Page(go.transform,"East");b.south=Page(go.transform,"South");
            Undo.RegisterCreatedObjectUndo(go,"创建演示画面");
            EditorUtility.SetDirty(b);Selection.activeGameObject=b.gameObject;
        }
    }

    [CustomEditor(typeof(CloudBridge))]
    public sealed class CloudBridgeInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var b=(CloudBridge)target;
            EditorGUILayout.HelpBox("Play 模式可从这里试播。Quick 勾选后按快速节奏播放。每个洲的 Art、Bars、Signs 为同级节点。",MessageType.Info);
            using(new EditorGUI.DisabledScope(!Application.isPlaying || b.Busy)){
                EditorGUILayout.BeginHorizontal();
                if(GUILayout.Button("进入东洲"))b.OpenEast();
                if(GUILayout.Button("返回（东）"))b.BackEast();
                EditorGUILayout.EndHorizontal();
                EditorGUILayout.BeginHorizontal();
                if(GUILayout.Button("进入南洲"))b.OpenSouth();
                if(GUILayout.Button("返回（南）"))b.BackSouth();
                EditorGUILayout.EndHorizontal();
            }
        }
    }
}
