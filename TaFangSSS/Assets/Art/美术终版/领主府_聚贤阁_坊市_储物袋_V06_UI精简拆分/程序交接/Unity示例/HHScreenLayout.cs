using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HongHuang.UIDelivery
{
    // 资源路径相对 layout.json。这里只负责读布局、摆图和报告点击。
    [Serializable] public sealed class HHScreenLayout
    {
        public int version;
        public int[] canvas;
        public string origin, order;
        public MaskData overlay;
        public Window[] windows;
        public FrameData[] gradeFrames, skillFrames, stoneFrames, soulFrames;
        [Serializable] public class FrameData
        {
            public string name, file, highRes, textColor;
            public int[] rectOffset, frameSize;
        }
        [Serializable] public class ListArea { public string kind; public int[] rect; public int pitch; }
        [Serializable] public class StateBounds { public int[] rect; }
        [Serializable] public class MaskData { public string mask, secondaryMask; public float stackDim; }
        [Serializable] public class Window
        {
            public string mask, underlay, presentation;
            public ListArea[] lists;
            public int index, parent, quantity, category, filter;
            public bool modal;
            public string name;
            public int[] size, position;
            public Part[] objects;
            public Hit[] buttons;
        }
        [Serializable] public class Part
        {
            public string grade, quality, category, family, current;
            public string id, name, group, kind, file, binding, sample, sampleFile, color, anchor, font, fit, role;
            public int[] rect, sampleRect, frame;
            public int order, size, weight, lineHeight;
            public float spacing;
            public bool vertical;
            public bool locked;
        }
        [Serializable] public class Hit
        {
            public string name, id, action, arg, current;
            public int[] rect;
            public string[] states, stateOrder, textIds;
            public string family, background;
            public StateBounds[] stateBounds;
            public int opens;
            public bool locked;
        }

        public static HHScreenLayout Read(string json)
        {
            HHScreenLayout data = JsonUtility.FromJson<HHScreenLayout>(json.TrimStart('\ufeff'));
            if (data == null || data.version != 1 || data.windows == null || data.canvas == null ||
                data.origin != "top-left" || data.order != "back-to-front")
                throw new FormatException("请使用本包 layout.json");
            return data;
        }

        public Window Find(int index)
        {
            var w = Array.Find(windows, item => item.index == index);
            if (w == null) throw new ArgumentOutOfRangeException("index");
            return w;
        }

        static RectTransform Add(RectTransform parent, string title, int x, int y, int w, int h)
        {
            var t = new GameObject(title, typeof(RectTransform)).GetComponent<RectTransform>();
            t.SetParent(parent, false);
            t.anchorMin = t.anchorMax = t.pivot = new Vector2(0,1);
            t.sizeDelta = new Vector2(w,h);
            t.anchoredPosition = new Vector2(x,-y);
            return t;
        }

        static RawImage Paint(RectTransform target, Texture2D tex, bool hits)
        {
            if (!tex) throw new InvalidOperationException("缺少贴图 " + target.name);
            var r = target.gameObject.AddComponent<RawImage>();
            r.texture = tex;
            r.raycastTarget = hits;
            return r;
        }

        // host 为 1920 × 1080 设计区。客户端持有返回的根节点，关闭时只销毁这个根节点。
        // bind 非空时，由客户端在独立的 text / slot 容器中创建实际文字或图标。
        // 未传 bind 时用已有项目字体预览普通文字。图标槽保持空白。
        public RectTransform Mount(RectTransform host, int index, Func<string, Texture2D> load,
            Action<Hit> onClick = null, Action<Part, RectTransform> bind = null, Font previewFont = null)
        {
            var w = Find(index);
            var root = Add(host,w.name,0,0,canvas[0],canvas[1]);
            try
            {
                if (w.modal)
                {
                    var veil = Add(root,"遮罩",0,0,canvas[0],canvas[1]);
                    Paint(veil,load(string.IsNullOrEmpty(w.mask) ? overlay.mask : w.mask),true);
                }
                var area = Add(root,"内容",w.position[0],w.position[1],w.size[0],w.size[1]);
                foreach (var p in w.objects)
                {
                    bool sample = p.kind == "text" && bind == null && !string.IsNullOrEmpty(p.sampleFile) && p.sampleRect != null;
                    var b = sample ? p.sampleRect : p.rect;
                    var node = Add(area,p.id + "_" + p.name,b[0],b[1],b[2],b[3]);
                    if (sample) Paint(node,load(p.sampleFile),false);
                    else if (p.kind == "text" || p.kind == "slot")
                    {
                        if (bind != null) bind(p,node);
                        else if (p.kind == "text" && previewFont != null)
                        {
                            var txt=node.gameObject.AddComponent<Text>();
                            txt.font=previewFont;
                            txt.text=p.vertical && p.sample!=null ? string.Join("\n",Array.ConvertAll(p.sample.ToCharArray(), ch=>ch.ToString())) : p.sample;
                            txt.fontSize=p.size;
                            txt.fontStyle=p.weight>=600 ? FontStyle.Bold : FontStyle.Normal;
                            txt.raycastTarget=false;
                            txt.alignment=p.anchor=="left"?TextAnchor.MiddleLeft:p.anchor=="right"?TextAnchor.MiddleRight:TextAnchor.MiddleCenter;
                            txt.horizontalOverflow=node.rect.height>p.size*1.75f && !p.vertical?HorizontalWrapMode.Wrap:HorizontalWrapMode.Overflow;
                            txt.verticalOverflow=VerticalWrapMode.Overflow;
                            Color color;
                            if(ColorUtility.TryParseHtmlString(p.color,out color))txt.color=color;
                        }
                    }
                    else Paint(node,load(p.file),false);
                }
                if (onClick != null)
                {
                    foreach (var hit in w.buttons)
                    {
                        if (hit.locked || (bind != null && (hit.action == "staff.input" || hit.action == "exchange.input"))) continue;
                        var b = hit.rect;
                        var node = Add(area,hit.id + "_" + hit.name,b[0],b[1],b[2],b[3]);
                        var img = node.gameObject.AddComponent<Image>();
                        img.color = Color.clear;
                        img.raycastTarget = true;
                        var button = node.gameObject.AddComponent<Button>();
                        button.targetGraphic = img;
                        button.transition = Selectable.Transition.None;
                        button.navigation = new Navigation { mode = Navigation.Mode.None };
                        var key = hit;
                        button.onClick.AddListener(() => onClick(key));
                    }
                }
                return root;
            }
            catch
            {
                root.gameObject.SetActive(false);
                UnityEngine.Object.Destroy(root.gameObject);
                throw;
            }
        }
    }
}

