using System;

namespace HongHuang.CloudBridge
{
    // 设计坐标 1600 x 900，原点左上，旋转为顺时针弧度。
    internal struct CloudQuad
    {
        public int art;
        public float x,y,w,h,alpha,angle,flip;
        public CloudQuad(int art,float x,float y,float w,float h,float alpha,float angle=0,float flip=1)
        {
            this.art=art; this.x=x; this.y=y; this.w=w; this.h=h;
            this.alpha=alpha; this.angle=angle; this.flip=flip;
        }
    }

    internal sealed class CloudMotion
    {
        public const float Duration=1.55f, Cut=.72f;
        // 0 遮底，1–3 流雾，4–5 勾云，6 道场远景，7 道场无字层
        public readonly CloudQuad[] quads=new CloudQuad[20];
        public float MapZoom { get; private set; }
        public float Bars { get; private set; }
        public float Signs { get; private set; }
        float t;
        static float Clamp(float x) { return Math.Max(0f,Math.Min(x,1f)); }
        float S(float a,float b) { float k=Clamp((t-a)/(b-a)); return k*k*(3f-2f*k); }
        public void Sample(float seconds)
        {
            t=seconds;
            t+=.165f*S(.475f,.90f);
            float d=t-.82f;
            float o=Clamp((t-.08f)/.81f),h=1-.636f*o*o*(2.2f-1.2f*o);
            float u=1-Clamp((t-.795f)/.810f);
            MapZoom=1+.46f*u*u*(.75f+.25f*u);
            Bars=S(1.165f,1.515f); Signs=S(1.267f,1.68f);
            // 道场定格层（0 遮底 + 6/7 道场图）的淡入淡出窗口。时间轴可正可反，两个方向共用这一段，
            // 放宽到 .25 后结尾由定格画淡回真实界面更缓，开场定格也更软
            float a=seconds<Cut?S(0,.25f):0;
            quads[0]=new CloudQuad(0,800,450,1870,1070,a);
            quads[1]=new CloudQuad(6,800-110*(1-h),450+68*(1-h),2800*h,1575f*h,a);
            quads[2]=new CloudQuad(7,800-110*(1-h),450+68*(1-h),1600*h,900*h,a);
            float cloud=S(.625f,.785f)*(1-S(.86f,1.023f));
            quads[3]=new CloudQuad(0,800+d*238,450-40*d,1910+260*d,1100+140*d,cloud,-.042f);
            float drift=S(.22f,.856f),open=S(.737f,1.298f),p=drift-open;
            float st=S(.05f,.37f)*(1-S(1.069f,1.54f)),b=1+d*.35f;
            quads[4]=new CloudQuad(1,-120+drift*495+open*50,195-75*drift-654*open,1660*b,990*b,st*.79f,-.11f);
            quads[5]=new CloudQuad(2,1740-drift*262+600*open,691+82*drift+389*open,1620*b,1070*b,st*.84f,-.18f,-1);
            quads[6]=new CloudQuad(3,1110+380*d,-258+488*p,1870*b,867*b,st*.96f,-.13f);
            quads[7]=new CloudQuad(1,504+220*d,1120-515*p,1970*b,835*b,st*.96f,-.08f,-1);
            a=S(.112f,.34f)*(1-S(.664f,.795f));
            quads[8]=new CloudQuad(3,-175+drift*482,619+174*drift,900,970,a*.98f,-.19f);
            quads[9]=new CloudQuad(1,1757-drift*401,313-180*drift,855,918,a*.95f,-.04f,-1);
            float cross=S(.245f,.879f),drain=S(.708f,1.27f),z=1+.51f*d;
            a=S(.224f,.64f)*(1-S(.895f,1.36f));
            float x1=2250-1085*cross-1960*drain,y1=208+81*d-217*drain;
            float x2=-670+1080*cross+1930*drain,y2=735-138*d+142*drain;
            quads[10]=new CloudQuad(2,x1,y1,1880*z,730*z,a*.56f,-.21f,-1);
            quads[11]=new CloudQuad(3,x2,y2,1760*z,774*z,a*.625f,-.22f);
            quads[12]=new CloudQuad(5,x1+83,y1-150,1440*z,1440*z*.325f,.60f*a,.025f,-1);
            quads[13]=new CloudQuad(4,x2-150,y2-125,1550*z,1550*z*.325f,.63f*a,-.04f);
            float zoom=.6f+.87f*Clamp((t-.065f)/1.58f), near=S(.606f,.826f)*(1-S(.825f,1.061f));
            float l=825+1445*d,top=355-450*d;
            quads[14]=new CloudQuad(1,l-184,top-148,1960*zoom,950*zoom,.85f*near,-.16f);
            quads[15]=new CloudQuad(3,1730-l,931-top+98,1860*zoom,815*zoom,.85f*near,-.16f,-1);
            quads[16]=new CloudQuad(4,l+86,top-67,1930*zoom,1930*zoom*.325f,.78f*near,-.085f,-1);
            quads[17]=new CloudQuad(5,1370-l,915-top+68,1520*zoom,1520*zoom*.325f,.77f*near,-.064f);
            float low=S(.565f,.84f)*(1-S(.90f,1.28f));
            quads[18]=new CloudQuad(2,1670+1810*d,-140-641*d,1760*zoom,1030*zoom,.93f*low,-.28f);
            quads[19]=new CloudQuad(1,-148-1360*d,1000+512*d,1730*zoom,996*zoom,.91f*low,-.33f);
        }
    }

    // 跨过切点的帧先停在满遮挡。下一帧确认资源后只切一次。
    internal sealed class CloudClock
    {
        public float Time { get; private set; }
        public bool Waiting { get; private set; }
        public bool Committed { get; private set; }
        public bool Done { get; private set; }
        public bool Aborted { get; private set; }
        int direction;
        float rate,wait;
        public void Start(bool enter,bool fast)
        {
            Waiting=Committed=Done=Aborted=false;
            direction=enter?1:-1; Time=enter?0:CloudMotion.Duration;
            rate=fast?CloudMotion.Duration/.95f:1; wait=0;
        }
        public void Abort()
        {
            if(Committed || Done || Aborted) return;
            Aborted=true; Waiting=false; direction=-direction;
        }
        public bool Step(float delta,bool ready,float timeout)
        {
            if(Done)return false;
            delta=Math.Max(0,delta);
            if(Waiting){
                wait+=delta;
                if(ready){ Waiting=false; Committed=true; return true; }
                if(wait>=timeout)Abort();
                return false;
            }
            float next=Time+direction*delta*rate;
            if(!Committed && !Aborted && (next-CloudMotion.Cut)*direction>=0) {
                Time=CloudMotion.Cut; Waiting=true; return false;
            }
            Time=Math.Max(0,Math.Min(CloudMotion.Duration,next));
            Done=direction>0 ? Time>=CloudMotion.Duration : Time<=0;
            return false;
        }
    }
}
