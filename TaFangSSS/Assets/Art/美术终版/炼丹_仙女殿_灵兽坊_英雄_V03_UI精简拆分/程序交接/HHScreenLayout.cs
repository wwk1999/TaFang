using System;
using UnityEngine.EventSystems;
using UnityEngine;
using UnityEngine.UI;

namespace HongHuang.UIDelivery.Halls
{
    // 资源路径相对 layout.json。这里只负责读布局、摆图和报告点击。
    [Serializable] public sealed class HHScreenLayout
    {
        public int version;
        public int[] canvas;
        public string origin, order;
        public MaskData overlay;
        public Window[] windows;
        public FrameData[] gradeFrames, likeFrames;
        [Serializable] public class FrameData
        {
            public string name, file, highRes, textColor;
            public int[] rectOffset, frameSize;
        }
        [Serializable] public class ListArea { public string kind; public int[] rect; public int pitch, contentHeight; public bool scroll; public string[] labels; }
        [Serializable] public class Range { public string id; public int[] rect; public int min, max, value; }
        [Serializable] public class StateBounds { public int[] rect; }
        [Serializable] public class MaskData { public string mask, secondaryMask; public float stackDim; }
        [Serializable] public class Window
        {
            public string mask, underlay, presentation;
            public ListArea[] lists;
            public Range[] sliders;
            public int tabIndex;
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
            public int[] rect, sampleRect, frame, dest, source;
            public string blend, round;
            public bool clip;
            public float opacity;
            public int order, size, weight, lineHeight;
            public float spacing;
            public bool vertical;
            public bool locked;
        }
        [Serializable] public class Hit
        {
            public string name, id, action, arg, current, trigger, alternate;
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
            Action<Hit> onClick = null, Action<Part, RectTransform> bind = null, Font previewFont = null, bool previewArt = false)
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
                        else if (p.kind == "slot" && previewArt && !string.IsNullOrEmpty(p.sampleFile))
                        {
                            RectTransform mount=node;
                            if(p.clip && p.dest!=null){
                                node.gameObject.AddComponent<RectMask2D>();
                                mount=Add(node,"完整立绘",p.dest[0]-b[0],p.dest[1]-b[1],p.dest[2],p.dest[3]);
                            }
                            var icon=Paint(mount,load(p.sampleFile),false);
                            if(p.opacity>0) icon.color=new Color(1,1,1,p.opacity);
                            if(p.role=="hero"){
                                float ratio=Mathf.Min(mount.rect.width/icon.texture.width,mount.rect.height/icon.texture.height);
                                var target=new Vector2(icon.texture.width*ratio,icon.texture.height*ratio);
                                mount.anchoredPosition+=new Vector2((mount.rect.width-target.x)/2,(target.y-mount.rect.height)/2);
                                mount.sizeDelta=target;
                            }
                        }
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
                        if (hit.locked) continue;
                        var b = hit.rect;
                        var node = Add(area,hit.id + "_" + hit.name,b[0],b[1],b[2],b[3]);
                        var img = node.gameObject.AddComponent<Image>();
                        img.color = Color.clear;
                        img.raycastTarget = true;
                        var key = hit;
                        if (!string.IsNullOrEmpty(key.alternate))
                        {
                            var events = node.gameObject.AddComponent<EventTrigger>();
                            var click = new EventTrigger.Entry { eventID = EventTriggerType.PointerClick };
                            click.callback.AddListener(data => {
                                var pointer = data as PointerEventData;
                                if (pointer != null && pointer.button == PointerEventData.InputButton.Right)
                                    {
                                        var command=key.alternate.Split(':');
                                        onClick(new Hit { id=key.id, rect=key.rect, name=key.name, action=command[0], arg=command.Length>1?command[1]:key.arg, trigger="rightClick" });
                                    }
                            });
                            events.triggers.Add(click);
                        }
                        if (key.trigger == "drag")
                        {
                            var range = Array.Find(w.sliders, s => s.id == key.action);
                            if (range == null) continue;
                            var slider = node.gameObject.AddComponent<Slider>();
                            slider.transition = Selectable.Transition.None;
                            slider.navigation = new Navigation { mode = Navigation.Mode.None };
                            slider.minValue = range.min;
                            slider.maxValue = range.max;
                            slider.wholeNumbers = true;
                            // 透明拖柄随 Slider 移动。实际进度条与滑块使用独立的设计图层。
                            var track = Add(node,"轨道",8,0,b[2]-16,b[3]);
                            var knob = Add(track,"拖柄",0,0,16,b[3]);
                            knob.pivot = new Vector2(.5f,.5f);
                            knob.sizeDelta = new Vector2(16,0);
                            knob.anchoredPosition = Vector2.zero;
                            slider.handleRect = knob;
                            slider.value = range.value;
                            var fill = Array.Find(w.objects, p => p.binding == range.id+".1");
                            var thumb = Array.Find(w.objects, p => p.binding == range.id+".2");
                            var bar = area.GetChild(fill.order).GetComponent<RectTransform>();
                            var handle = area.GetChild(thumb.order).GetComponent<RectTransform>();
                            slider.onValueChanged.AddListener(value => {
                                float x = Mathf.Round(slider.normalizedValue * (b[2]-16));
                                bar.sizeDelta = new Vector2(x+8,bar.sizeDelta.y);
                                handle.anchoredPosition = new Vector2(b[0]+x,handle.anchoredPosition.y);
                                key.arg = Mathf.RoundToInt(value).ToString();
                                onClick(key);
                            });
                            continue;
                        }
                        var button = node.gameObject.AddComponent<Button>();
                        button.targetGraphic = img;
                        button.transition = Selectable.Transition.None;
                        button.navigation = new Navigation { mode = Navigation.Mode.None };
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