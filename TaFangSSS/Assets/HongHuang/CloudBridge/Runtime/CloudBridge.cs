using System;
using UnityEngine;
using UnityEngine.UI;

namespace HongHuang.CloudBridge
{
    // 挂在独立常驻节点上，不能挂在会被切走的道场或地图节点内。
    [DisallowMultipleComponent]
    public sealed class CloudBridge : MonoBehaviour
    {
        [Serializable]
        public sealed class Page
        {
            public GameObject root;
            [Tooltip("仅山水和地标，中心轴点、铺满屏幕的容器")]
            public RectTransform art;
            public CanvasGroup bars;
            public CanvasGroup signs;
        }

        public GameObject dojo;
        public Page east = new Page(), south = new Page();
        public bool quick;
        [Min(.5f)] public float timeoutSeconds=8;
        [Range(1,32767)] public int overlayOrder=32000;
        [HideInInspector] public Texture2D[] textures=new Texture2D[8];

        public bool Busy { get; private set; }
        public bool Waiting { get { return Busy && clock.Waiting; } }
        // 两个布尔参数分别为进入地图、目标是否为南洲。Finished 的参数为切换是否成功。
        public event Action<bool,bool> Covered;
        public event Action<bool> Finished;

        readonly CloudMotion motion=new CloudMotion();
        readonly CloudClock clock=new CloudClock();
        readonly RawImage[] clouds=new RawImage[20];
        Image blocker;
        bool refreshSort;
        RectTransform screen;
        Page page;
        bool enter,isSouth;
        Vector3 artScale;
        Vector2 artPos;
        float barsAlpha,signsAlpha;
        Func<bool> ready;
        public void OpenEast() { Play(true,false,quick); }
        public void OpenSouth() { Play(true,true,quick); }
        public void BackEast() { Play(false,false,quick); }
        public void BackSouth() { Play(false,true,quick); }

        public bool Play(bool toMap,bool southMap,bool fast=false,Func<bool> isReady=null)
        {
            if(Busy || !isActiveAndEnabled) return false;
            page=southMap?south:east;
            if(!dojo || page==null || !page.root || !page.art || !page.bars || !page.signs ||
                page.root==dojo || transform.IsChildOf(dojo.transform) || transform.IsChildOf(page.root.transform) ||
                page.root.transform.IsChildOf(dojo.transform) || dojo.transform.IsChildOf(page.root.transform)){
                Debug.LogError("云雾转场需要独立的道场、地图、转场节点，检查地图画面和两个 CanvasGroup。",this);return false;
            }
            if(!(toMap?dojo:page.root).activeInHierarchy || (toMap?page.root:dojo).activeSelf) return false;
            if(textures==null || textures.Length!=8 || Array.Exists(textures,v=>!v)){
                Debug.LogError("缺少云雾贴图，请用工具菜单创建转场。",this);return false;
            }
            if(!screen)Build();
            enter=toMap;isSouth=southMap;ready=isReady;
            artScale=page.art.localScale;artPos=page.art.anchoredPosition;
            barsAlpha=page.bars.alpha;signsAlpha=page.signs.alpha;
            clock.Start(enter,fast); Busy=true;
            screen.gameObject.SetActive(true);
            if(blocker)blocker.raycastTarget=true;
            Draw();return true;
        }
        public void Cancel()
        {
            if(Busy && !clock.Committed){ clock.Abort(); ready=null; }
        }

        static RectTransform Child(Transform parent,string title)
        {
            var r=(RectTransform)new GameObject(title,typeof(RectTransform)).transform;
            r.SetParent(parent,false);r.anchorMin=r.anchorMax=r.pivot=new Vector2(.5f,.5f);return r;
        }
        void Build()
        {
            screen=Child(transform,"CloudOverlay");
            var canvas=screen.gameObject.AddComponent<Canvas>();
            canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            canvas.overrideSorting=true;canvas.sortingOrder=overlayOrder;
            screen.gameObject.AddComponent<GraphicRaycaster>();
            var block=Child(screen,"BlockPointer");
            block.anchorMin=Vector2.zero;block.anchorMax=Vector2.one;block.sizeDelta=Vector2.zero;
            var input=block.gameObject.AddComponent<Image>();
            input.color=Color.clear;input.raycastTarget=true;blocker=input;
            for(int i=0;i<clouds.Length;i++){
                var item=Child(screen,"Cloud "+i).gameObject.AddComponent<RawImage>();
                item.raycastTarget=false;item.enabled=false;clouds[i]=item;
            }
        }

        void Update()
        {
            if(!Busy)return;
            if(!page.root || !dojo || !page.art || !page.bars || !page.signs || !screen){Finish(false);return;}
            bool ok=true;
            if(clock.Waiting && ready!=null){
                try{ok=ready();}catch(Exception e){Debug.LogException(e,this);Cancel();}
            }
            if(!Busy)return;
            bool switchNow=clock.Step(Time.unscaledDeltaTime,ok,Mathf.Max(.5f,timeoutSeconds));
            if(switchNow){
                ready=null;
                // 遮挡已经至少绘制一帧。在此绑定新一洲的数据，不要再次开关根节点。
                (enter?page.root:dojo).SetActive(true);
                (enter?dojo:page.root).SetActive(false);
                // 根节点换过一次，画布排序缓存可能还少一帧，遮罩退开前先重建
                refreshSort=true;
                try{Covered?.Invoke(enter,isSouth);}catch(Exception e){Debug.LogException(e,this);}
                if(!Busy)return;
            }
            Draw();
            if(clock.Done)Finish(clock.Committed);
        }
        void Draw()
        {
            motion.Sample(clock.Time);
            float factor=Mathf.Max(Screen.width/1600f,Screen.height/900f);
            for(int i=0;i<clouds.Length;i++){
                var q=motion.quads[i];var im=clouds[i];
                if(q.alpha<.002f){if(im.enabled)im.enabled=false;continue;}
                im.enabled=true;
                if(im.texture!=textures[q.art])im.texture=textures[q.art];
                var r=im.rectTransform;
                r.sizeDelta=new Vector2(q.w*factor,q.h*factor);
                r.anchoredPosition=new Vector2((q.x-800)*factor,(450-q.y)*factor);
                r.localRotation=Quaternion.Euler(0,0,-q.angle*Mathf.Rad2Deg);
                im.uvRect=q.flip<0?new Rect(1,0,-1,1):new Rect(0,0,1,1);
                im.color=new Color(1,1,1,q.alpha);
            }
            if(!page.root.activeSelf)return;
            float z=motion.MapZoom;
            var focus=isSouth?new Vector2(761,484):new Vector2(975,533);
            var size=page.art.rect.size;
            var offset=new Vector2((focus.x/1600f-.5f)*size.x*artScale.x,(.5f-focus.y/900f)*size.y*artScale.y);
            page.art.anchoredPosition=artPos+(1-z)*offset;
            page.art.localScale=new Vector3(artScale.x*z,artScale.y*z,artScale.z);
            page.bars.alpha=motion.Bars*barsAlpha;page.signs.alpha=motion.Signs*signsAlpha;
        }
        void OnDisable(){if(Busy)Finish(clock.Committed);}

        // 本帧渲染前重建一次全局画布排序。遮罩不再开关节点后本该用不上，
        // 但道场建筑各自带 overrideSorting 子 Canvas，多一道保险不会闪帧
        void LateUpdate()
        {
            if(!refreshSort)return;
            refreshSort=false;
            Canvas.ForceUpdateCanvases();
        }

        void Finish(bool success)
        {
            Busy=false;ready=null;
            if(page.art){page.art.anchoredPosition=artPos;page.art.localScale=artScale;}
            if(page.bars)page.bars.alpha=barsAlpha;
            if(page.signs)page.signs.alpha=signsAlpha;
            // 遮罩只清内容、不关节点：开关这个 32000 层的 Canvas 会让 UGUI
            // 全局画布排序少刷一帧，露出来的建筑子 Canvas 会闪一帧沉到底图后面
            if(screen){
                for(int i=0;i<clouds.Length;i++)if(clouds[i])clouds[i].enabled=false;
                if(blocker)blocker.raycastTarget=false;
                refreshSort=true;
            }
            try{Finished?.Invoke(success);}catch(Exception e){Debug.LogException(e,this);}
        }
    }
}
