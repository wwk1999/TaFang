using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HongHuang.BagV07
{
    // 由 V07 导入器填写引用。调用方只需挂接自己的数据和控件。
    [DisallowMultipleComponent]
    public sealed class BagBindings : MonoBehaviour
    {
        [Serializable] public class Entry
        {
            public string id;
            public Button hit, original, alternative;
            public RectTransform content;
            public RawImage frame, strip;
        }
        public BagVisualDeck deck;
        public Entry[] entries;
        public RawImage focus, progress, cursor, portrait;
        public RawImage[] samples;
        public RectTransform[] fields;
        public Texture2D[] grades;
        public Texture2D active, idle, fullBar;
        [Tooltip("只在接入副本中开启。处理事件时可关闭自动转发。")]
        public bool forwardClicks;
        public event Action<string> Click;
        public int TabIndex { get; private set; }
        public int Selected { get; private set; } = -1;
        readonly Dictionary<string,Entry> lookup = new Dictionary<string,Entry>();
        BagLayout Data { get { return deck.Config; } }
        public Entry Get(string id)
        {
            if (lookup.Count == 0) foreach (var p in entries) lookup.Add(p.id,p);
            Entry e;
            if (!lookup.TryGetValue(id,out e)) throw new ArgumentException("未知控件 " + id);
            return e;
        }
        public Entry Cell(int index) { return Get("cell"+(index+1).ToString("00")); }
        public Entry Gear(int index) { return Get("gear"+(index+1).ToString("00")); }
        void Awake()
        {
            TabIndex = Data.initialTab;
            Selected = Data.initialSlot;
            for (int i=0;i<entries.Length;i++)
            {
                int k=i;
                entries[i].hit.onClick.AddListener(()=>Press(k));
            }
        }
        void Press(int k)
        {
            var c=Data.controls[k];
            var e=entries[k];
            if (c.mode=="tab") SetTab(c.index);
            else if (c.mode=="slot") Select(c.index);
            Button target=e.original;
            if (c.id=="sort") target=TabIndex==2 ? e.original : TabIndex==3 ? e.alternative : null;
            if (forwardClicks && target && target.isActiveAndEnabled && target.interactable)
                target.onClick.Invoke();
            if (Click != null) Click(c.id);
        }
        public void SetTab(int index)
        {
            if(index<0||index>=Data.tabs.Length) throw new ArgumentOutOfRangeException("index");
            TabIndex=index;
            foreach(var t in Data.tabs)
            {
                bool on=t.index==index;
                var img=Get(t.id).frame;
                var off=on?Data.tabActiveRect:Data.tabIdleRect;
                img.texture=on?active:idle;
                var r=img.rectTransform;
                r.sizeDelta=new Vector2(off.w,off.h);
                var parent=(RectTransform)r.parent;
                Vector2 o=parent.anchoredPosition;
                r.anchoredPosition=new Vector2(t.x+off.x-o.x,-t.y-off.y-o.y);
            }
        }
        public void Select(int index)
        {
            if(index < -1 || index>=Data.grid.columns*Data.grid.rows) throw new ArgumentOutOfRangeException("index");
            Selected=index;
            focus.enabled=index>=0;
            if(index<0)return;
            var r=Cell(index).frame.rectTransform;
            focus.rectTransform.SetParent(r.parent,false);
            focus.rectTransform.SetAsLastSibling();
            focus.rectTransform.SetSiblingIndex(r.GetSiblingIndex()+1);
            focus.rectTransform.anchoredPosition=r.anchoredPosition+new Vector2(Data.chosen.x,-Data.chosen.y);
        }
        public void SetQuality(int index,int grade)
        {
            if(grade<1||grade>grades.Length) throw new ArgumentOutOfRangeException("grade");
            Cell(index).frame.texture=grades[grade-1];
        }
        public void SetProgress(float ratio)
        {
            ratio=Mathf.Clamp01(ratio);
            var length=Mathf.RoundToInt(Data.progressRect.w*ratio);
            var bar=progress.rectTransform;
            progress.texture=fullBar;
            progress.enabled=length>0;
            bar.sizeDelta=new Vector2(length,Data.progressRect.h);
            var p=cursor.rectTransform.anchoredPosition;
            cursor.rectTransform.anchoredPosition=new Vector2(bar.anchoredPosition.x+length-cursor.rectTransform.sizeDelta.x*.5f,p.y);
        }
        // 隐藏栅格化样例。返回可供原项目挂接 TMP 或其他文字组件的容器。
        public RectTransform UseField(string id)
        {
            int i=Array.FindIndex(Data.dynamic,d=>d.id==id);
            if(i<0)throw new ArgumentException("未知动态字段 "+id);
            samples[i].enabled=false;
            return fields[i];
        }
    }
}
