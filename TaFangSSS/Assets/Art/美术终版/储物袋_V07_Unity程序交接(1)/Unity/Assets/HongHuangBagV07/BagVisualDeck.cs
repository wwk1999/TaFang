using System;
using UnityEngine;

namespace HongHuang.BagV07
{
    // 数据来自 BagLayout.json。预制体 fileID 一律保留为字符串。
    [Serializable] public sealed class BagLayout
    {
        public string version, basis, canvasPath, prefab, source;
        public int width, height;
        public string revision, tabActive, tabIdle, fullBar;
        public int initialSlot, initialTab;
        public CellBox chosen, tabIdleRect, tabActiveRect, progressRect;
        public GridSpec grid;
        public Control[] controls, tabs;
        public Field[] dynamic;
        public Grade[] grades;
        [Serializable] public class CellBox { public int x,y,w,h; }
        [Serializable] public class Control : CellBox { public string id,title,mode; public int index,node,alt; }
        [Serializable] public class Field : CellBox { public string id,title,color,align; public int node,size; }
        [Serializable] public class Grade { public string title,tex; public int grade; }
        [Serializable] public class GridSpec { public int rows,columns,slot; public CellBox icon,gearIcon,name,count; }
        public Part[] parts;
        public ScreenSpec[] screens;
        public Binding[] bindings;
        public Dependency[] dependencies;
        [Serializable] public class Binding
        {
            public int key;
            public string name, sourcePath, gameObject, transform;
            public int[] indices;
        }
        [Serializable] public class Dependency { public string guid, example; }
        [Serializable] public class Part
        {
            public string key;
            public int width, height;
            public Picture[] images;
            public Hit[] hits;
        }
        [Serializable] public class Picture
        {
            public string label, tex, sample, color, align, id, role, control; public int index, z;
            public int x, y, w, h, @ref;
            public float size;
        }
        [Serializable] public class Hit
        {
            public string name, act;
            public float x, y, w, h;
            public int @ref;
        }
        [Serializable] public class ScreenSpec
        {
            public int id, target;
            public string name, file;
            public Placement[] layers;
        }
        [Serializable] public class Placement { public string part; public float x, y; }
    }

    [DisallowMultipleComponent]
    public sealed class BagVisualDeck : MonoBehaviour
    {
        public TextAsset layout;
        [HideInInspector] public RectTransform[] groups;
        [HideInInspector] public Transform[] sourceNodes;
        [HideInInspector] public int current;
        [NonSerialized] BagLayout config;
        public BagLayout Config { get { return config ?? (config = JsonUtility.FromJson<BagLayout>(layout.text)); } }
        public Transform SourceNode(int key)
        {
            int i = Array.FindIndex(Config.bindings, b => b.key == key);
            return i >= 0 && sourceNodes != null && sourceNodes.Length > i ? sourceNodes[i] : null;
        }

        // 只切换试装层。显示的是美术样例，不写入游戏数据。
        public bool Show(string screenName)
        {
            var s = Array.Find(Config.screens, x => x.name == screenName);
            return s != null && Show(s.id);
        }
        public bool Show(int id)
        {
            var s = Array.Find(Config.screens, x => x.id == id);
            if (s == null || groups == null || groups.Length != Config.parts.Length) return false;
            foreach (var group in groups) group.gameObject.SetActive(false);
            foreach (var layer in s.layers)
            {
                int index = Array.FindIndex(Config.parts, p => p.key == layer.part);
                if (index < 0) throw new InvalidOperationException("找不到图层组 " + layer.part);
                var group = groups[index];
                group.anchoredPosition = new Vector2(layer.x, -layer.y);
                // 单个主界面的组顺序在生成时确定，保留内容挂点和顶层金边的排序。
                group.gameObject.SetActive(true);
            }
            current = id;
            return true;
        }
    }
}
