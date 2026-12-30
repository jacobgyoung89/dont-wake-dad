using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;
using Object=UnityEngine.Object;

// One-off dressing pass for the intact M4 scene. The player loads serialized meshes only.
public static partial class NightBake
{
    const string Root="Assets/_Game/";
    static bool save;
    static Material atlas,glass;
    static Transform root,anchor;
    static Quaternion rotation;
    static Vector3 origin;
    static readonly Dictionary<Transform,Batch> groups=new();
    static readonly Dictionary<string,Transform> rooms=new();
    static readonly List<(Vector3 p,Vector3 c,float r)> lamps=new();
    static Batch batch;
    class Batch{
        public List<Vector3> points=new(), normals=new();
        public List<Vector2> uv=new(), surface=new();
        public List<Color32> colors=new();
        public List<int> faces=new();
        public void Finish(Transform parent,int i){
            if(points.Count==0)return;
            var m=new Mesh{name="Midnight "+parent.name};
            if(points.Count>65000)m.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
            m.SetVertices(points);m.SetNormals(normals);m.SetColors(colors);
            m.SetUVs(0,uv);m.SetUVs(1,surface);m.SetTriangles(faces,0);
            if(save)AssetDatabase.CreateAsset(m,Root+"Models/Night"+i.ToString("D3")+".asset");
            var go=new GameObject(m.name);go.transform.SetParent(parent,false);
            go.AddComponent<MeshFilter>().sharedMesh=m;
            var r=go.AddComponent<MeshRenderer>();r.sharedMaterial=parent.name=="Tumbler wall"?glass:atlas;
            r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            r.lightProbeUsage=UnityEngine.Rendering.LightProbeUsage.Off;
            r.reflectionProbeUsage=UnityEngine.Rendering.ReflectionProbeUsage.Off;
        }
    }
    static void Group(string key,Transform target=null){
        if(!target&&!rooms.TryGetValue(key,out target)){
            target=new GameObject(key).transform;target.SetParent(root,false);rooms.Add(key,target);
        }
        anchor=target;
        if(!groups.TryGetValue(target,out batch))groups.Add(target,batch=new Batch());
        origin=zero;rotation=Quaternion.identity;
    }
    static Vector3 RGB(int c)=>new Vector3(c>>16,c>>8&255,c&255)/255;
    static void Lamp(float x,float y,float z,int c,float power,float radius)=>lamps.Add((new(x,y,z),RGB(c)*power,radius*radius));
    static Vector3 Shade(Vector3 p,Vector3 n){
        Vector3 light=new Vector3(.29f,.356f,.51f)*(.88f+.21f*n.y+.07f*n.x);
        Vector3 start=p+n*.012f;
        foreach(var l in lamps){
            Vector3 d=l.p-p;
            float sq=d.sqrMagnitude;
            if(sq>=l.r)continue;
            float dist=Sqrt(sq+.0001f);
            float dot=Dot(n,d)/dist;
            if(dot<-.22f)continue;
            float strength=(.3f+.7f*dot)*(1-sq/l.r)/(1+sq*.76f);
            if(strength>.023f&&Physics.Raycast(start,d,Max(0,dist-.16f),~0,QueryTriggerInteraction.Ignore))strength*=.17f;
            light+=l.c*strength;
        }
        Vector3 u=Abs(n.y)>.8f?right:Cross(n,up),v=Cross(u,n);
        float ao=1;
        void Occlude(Vector3 ray){
            if(Physics.Raycast(start,ray,out var hit,.41f,~0,QueryTriggerInteraction.Ignore))ao-=.125f*(1-hit.distance/.41f);
        }
        Occlude(n*.55f+u);Occlude(n*.55f-u);Occlude(n*.55f+v);Occlude(n*.55f-v);
        if(n.y>.7f && ((p.y>=-.001f&&p.y<.033f)||(p.y>=2.799f&&p.y<2.83f))){
            void Shadow(float x,float z,float w,float d){
                float X=Max(0,Abs(p.x-x)-w),Z=Max(0,Abs(p.z-z)-d);
                ao*=1-.52f*Exp(-9*(X*X+Z*Z));
            }
            if(p.y>2){
                Shadow(9.17f,8.25f,.48f,.93f);Shadow(8.12f,8.87f,.21f,.21f);Shadow(8.33f,4.98f,.48f,.22f);
                Shadow(1.27f,8.3f,.81f,.91f);Shadow(9.12f,3.28f,.58f,.9f);
            }else{
                Shadow(2.38f,6.47f,.91f,.31f);Shadow(7.93f,7.44f,.53f,.86f);Shadow(6.87f,2.7f,.4f,1.11f);
                Shadow(8.33f,2.7f,.28f,.56f);Shadow(4.71f,9.1f,.37f,.38f);Shadow(2.15f,9.2f,1.96f,.33f);
            }
        }
        return light*ao;
    }
    static void Point(Vector3 pos,Vector3 normal,float u,float v,int c,int tile,float gloss,float gain=1){
        var p=origin+rotation*pos;
        var n=rotation*normal;
        var color=RGB(c)*gain;
        if(tile!=8&&tile!=15&&gain<2)color=Scale(color,Shade(p,n));
        else if(gain>=2)color*=.5f;
        batch.points.Add(anchor.InverseTransformPoint(p));
        batch.normals.Add(anchor.InverseTransformDirection(n));
        batch.uv.Add(new(u,v));batch.surface.Add(new(tile,gloss));
        batch.colors.Add(new Color(color.x,color.y,color.z,1));
    }
    static void Join(int width){
        int a=batch.points.Count-1,b=a-width;
        if(Dot(Cross(batch.points[b]-batch.points[b-1],batch.points[a]-batch.points[b-1]),batch.normals[a])<0){
            batch.faces.Add(a);batch.faces.Add(b);batch.faces.Add(b-1);
            batch.faces.Add(b-1);batch.faces.Add(a-1);batch.faces.Add(a);return;
        }
        batch.faces.Add(b-1);batch.faces.Add(b);batch.faces.Add(a);
        batch.faces.Add(a);batch.faces.Add(a-1);batch.faces.Add(b-1);
    }
    const int oak=0xd99858, dark=0x885338, trim=0xffedd1, ink=0x342f36, metal=0xbccad6, brass=0xe7ad5e, red=0xcd4932, sea=0x469897, blue=0x33649a;
    static float[] Cuts(float size,float bevel,float step){
        int count=Clamp(CeilToInt((size-2*bevel)/step),1,96);
        int extra=bevel>0?1:0;
        var a=new float[count+1+extra*2];
        a[0]=-size*.5f;a[^1]=size*.5f;
        for(int i=0;i<=count;i++)a[i+extra]=(size*.5f-bevel)*(2f*i/count-1);
        return a;
    }
    static void Box(float x,float y,float z,float w,float h,float d,int color,int tile=7,float rad=.01f,float shine=.012f,float angle=0,float gain=1,int shape=0){
        var rot=Quaternion.Euler(0,angle,0);
        Vector3 size=new(w,h,d),mid=new(x,y,z);
        float b=Min(rad,Min(w,Min(h,d))*.47f);
        if(Min(w,Min(h,d))<.022f && shape==0)b=0;
        Vector3 inner=size*.5f-one*b;
        float step=shape>0?.055f:Max(w,Max(d,h))>2?.203f:.191f;
        var cuts=new[]{Cuts(w,b,step),Cuts(h,b,step),Cuts(d,b,step)};
        for(int axis=0;axis<3;axis++)for(int sign=-1;sign<=1;sign+=2){
            int a=axis==0?2:0,k=3-axis-a;
            float[] xs=cuts[a],ys=cuts[k];
            for(int j=0;j<ys.Length;j++)for(int i=0;i<xs.Length;i++){
                var q=zero;q[axis]=size[axis]*.5f*sign;q[a]=xs[i];q[k]=ys[j];
                Vector3 n=zero;n[axis]=sign;
                float u=q[a],v=q[k];
                if(b>0){
                    var bound=Vector3.Max(-inner,Vector3.Min(inner,q));
                    n=(q-bound).normalized;q=bound+n*b;
                }
                if(shape==1){
                    float wave=Sin(18*q.x+5*q.z+Sin(9*q.z))+Sin(32*q.z+7*q.x)*.33f;
                    q.y+=.024f*wave+.036f*Cos(4*q.z+q.x*2);
                    n=(n+new Vector3(-.29f*Cos(18*q.x+5*q.z+Sin(9*q.z)),0,-.12f*Cos(32*q.z+7*q.x))).normalized;
                }
                if(shape==2){
                    float wave=Sin(q.x*71+Sin(6*q.y)*.45f);
                    q.z+=.046f*wave;n=(n+right*Sin(q.x*71-1.57f)).normalized;
                    q.y+=.012f*wave;
                }
                if(shape==3){q.y*=1.3f-.6f*(q.x*q.x/(w*w)+q.z*q.z/(d*d))*3;}
                if(tile==6){u=.5f+u/size[a]*.998f;v=.5f+v/size[k]*.998f;}
                else if(tile==0&&size[k]>size[a]){(u,v)=(v,u);}
                else if(tile==1||tile==2||tile==4){u+=mid[a];v+=mid[k];}
                Point(mid+rot*q,rot*n,u,v,color,tile,shine,gain);
                if(i>0&&j>0)Join(xs.Length);
            }
        }
    }
    static void Print(float x,float y,float z,float w,float h,int tile,float angle=0,float tilt=0,float gain=1.35f,int color=0xffffff){
        var q=Quaternion.Euler(tilt,angle,0);
        for(int j=0;j<2;j++)for(int i=0;i<2;i++)
            Point(new Vector3(x,y,z)+q*new Vector3((i-.5f)*w,(j-.5f)*h,0),q*back,.001f+i*.998f,.001f+j*.998f,color,tile,.002f,gain);
        Join(2);
    }
    // Profile is a sequence of height/radius pairs.
    static void Turn(float x,float y,float z,int c,float gloss,float gain,params float[] profile){
        const int sides=16;
        for(int j=0;j<profile.Length;j+=2){
            int prev=Max(0,j-2),next=Min(profile.Length-2,j+2);
            for(int i=0;i<=sides;i++){
                float a=i*2*PI/sides;Vector3 dir=new(Cos(a),0,Sin(a));
                var normal=(dir*(profile[next]-profile[prev])-up*(profile[next+1]-profile[prev+1])).normalized;
                Point(new Vector3(x,y+profile[j],z)+dir*profile[j+1],normal,i*.5f/sides,profile[j],c,7,gloss,gain);
                if(i>0&&j>0)Join(sides+1);
            }
        }
    }
    static void Rod(Vector3 a,Vector3 b,float r,int c,float shine=.08f){
        var q=Quaternion.FromToRotation(up,b-a);
        for(int j=0;j<2;j++)for(int i=0;i<=10;i++){
            var n=q*new Vector3(Cos(i*PI/5),0,Sin(i*PI/5));
            Point((j==0?a:b)+n*r,n,i*.07f,j*.5f,c,7,shine);
            if(i>0&&j>0)Join(11);
        }
    }
    static void Ball(float x,float y,float z,float r,int c,float gain=1){
        Turn(x,y,z,c,.04f,gain,-r,0,-r*.8f,r*.6f,-r*.4f,r*.915f,0,r,r*.4f,r*.915f,r*.8f,r*.6f,r,0);
    }
    static void Panel(float w,float h,float z,int c=oak){
        float rail=Min(.067f,h*.18f);
        Box(0,0,z,w-.12f,h-rail*2,.021f,c,0,.009f,.035f);
        foreach(int s in new[]{-1,1}){
            Box(0,s*(h-rail)*.5f,z,w,rail,.04f,c,0,.009f,.036f);
            Box(s*(w-rail)*.5f,0,z,rail,h-rail*2,.04f,c,0,.009f,.036f);
            Box(s*(w*.5f-rail-.009f),0,z,.017f,h-rail*2,.033f,brass,0,.007f);
            Box(0,s*(h*.5f-rail-.008f),z,w-rail*2,.016f,.033f,brass,0,.007f);
        }
    }
    static void Base(MeshRenderer r){
        var t=r.transform;
        if(t==root||t.IsChildOf(root)||!r.enabled||!r.sharedMaterial||!t.TryGetComponent<MeshFilter>(out var mf)||!mf.sharedMesh)return;
        string name=t.name,path=name;
        for(var p=t.parent;p;p=p.parent)path=p.name+"/"+path;
        if(name=="Seat"&&t.parent&&t.parent.name.Contains("Chair")){
            Group("Dining");origin=t.parent.position;rotation=t.parent.rotation;
            Box(0,.518f,0,.44f,.059f,.443f,sea,4,.029f);
            for(int k=-2;k<=2;k++)Rod(new(k*.078f,.493f,-.19f),new(k*.078f,.82f,-.19f),.012f,dark);
        }
        if(!path.StartsWith("Architecture/")&&!path.StartsWith("Furniture/")&&!path.StartsWith("Interactables/")&&!path.StartsWith("Lighting/"))return;
        var carry=t.GetComponentInParent<CarryItem>(true);
        var move=t.GetComponentInParent<MovingPanel>(true);
        if(name is "Milk level" or "Opened seam" or "Pour" or "Stream"||name.Contains("Pour"))return;
        if(carry&&(carry.name is "glass" or "milk carton" or "cookies" or "cereal")){
            if(name!="Base"){t.gameObject.SetActive(false);r.enabled=false;return;}
        }
        if(PrefabUtility.IsPartOfPrefabInstance(t))return;

        var s=t.lossyScale;
        float w=Abs(s.x),h=Abs(s.y),d=Abs(s.z);
        string mat=r.sharedMaterial.name;
        if(mf.sharedMesh.name!="Cube"&&name!="Knob"&&name!="Base"&&name!="Burner"&&name!="Opal glass"&&name!="Mount")return;
        r.enabled=false;
        if(carry)t.gameObject.SetActive(false);
        if(name is "LED" or "Board seam" or "Stripe" or "Exhaust" or "Burner" or "Base"||path.Contains("Space poster/")||name=="Fold"&&path.Contains("window/"))return;
        Group(path.Split('/')[1],move?move.transform:carry?carry.transform:null);
        origin=t.position;rotation=t.rotation;
        int c=mat switch{
            "Walnut"=>dark,"Oak"=>oak,"Cream"=>0xf3d8b4,"Sage"=>0x97bcac,"Ivory"=>trim,"Denim"=>blue,"Brass"=>brass,
            "Ink"=>ink,"Steel"=>metal,"Honey"=>0xffc372,"Brick"=>0xc5533a,"Sand"=>0xdabf99,"Mustard"=>0xf5af45,
            "Red"=>red,"Mint"=>0x8bceb8,"Mist"=>0xb4cfdc,"Dusk"=>0x2f4866,_=>0xae9580};
        int tile=mat is "Oak" or "Walnut"?0:7;
        float gloss=mat switch{"Steel"=>.21f,"Brass"=>.22f,"Ink"=>.054f,"Oak"=>.035f,_=>.009f};
        float bevel=Min(.025f,Min(w,Min(h,d))*.24f);
        int shape=0;
        float gain=1;
        if(name=="Night glass"){
            Print(0,0,.016f,origin.x>9?-w:w,h,8,180);
            return;
        }
        if(name=="Curtain"&&path.Contains("window/")){shape=2;tile=4;d=.028f;h+=.25f;w=.39f;c=origin.y>3?0x6681ad:0xab654b;}
        if(name=="Plaster"){tile=origin.y>3||origin.z>6?2:7;bevel=0;}
        if(name=="Oak flooring"){tile=1;bevel=0;}
        if(name.Contains("carpet")||name=="Landing"||name=="Front bridge"){tile=4;bevel=0;}
        if(name=="Tile"){tile=3;gloss=.052f;}
        if(name.Contains("rug")){tile=4;c=trim;gain=1.17f;}
        if(name=="Quilt"){tile=5;shape=1;bevel=.081f;c=path.Contains("Child")?0x6097c8:0x8caa92;}
        if(name=="Fold"){tile=4;shape=1;bevel=.032f;}
        if(name is "Pillow" or "Mattress" or "Cushion"){tile=4;bevel=.077f;shape=3;}
        if(name=="Radio"){Print(0,0,-.076f,.29f,.15f,15);for(int i=-2;i<=2;i++)Box(i*.055f,.092f,0,.046f,.013f,.05f,metal);}
        if(name=="Opal glass"||name=="Mount"){
            float a=name=="Mount"?.197f:.165f;
            Turn(0,0,0,c,.06f,name=="Mount"?1:2,-.06f,0,-.052f,a*.65f,-.024f,a,.023f,a,.04f,0);return;
        }
        if(name=="Knob"||name=="Pull"&&move&&move.name!="Utensil drawer"){
            if(move&&move.name=="Refrigerator")return;
            Ball(0,0,0,name=="Knob"?.028f:.044f,brass);return;
        }
        if(name is "Cabinet front" or "Oak door" or "Toe panel"||name=="Leaf"&&move&&move.name is "Wall cabinet" or "Utensil drawer")
            Panel(w,h,-d*.5f-.01f);
        if(name=="Raised panel")Panel(w,h,Sign(t.localPosition.z)*.021f);
        if(name=="Leaf"&&h>2){
            for(int i=-1;i<=1;i++)Rod(new(-w*.5f,i*.76f-.06f,0),new(-w*.5f,i*.76f+.06f,0),.023f,brass);
        }
        if(name=="Leaf"&&move&&move.name=="Refrigerator"){
            c=0xe6ebda;gloss=.11f;
            Box(0,.411f,-.029f,.84f,.018f,.008f,ink);
            Box(.338f,.05f,-.08f,.048f,.57f,.05f,metal,7,.02f,.2f);
            foreach(float yy in new[]{-.2f,.3f})Box(.338f,yy,-.052f,.048f,.043f,.06f,metal);
            Print(-.1f,.02f,-.028f,.378f,.416f,11);
            Print(.16f,.582f,-.028f,.208f,.21f,10);
            for(int i=0;i<4;i++)Ball(-.29f+i*.15f,.227f,-.03f,.026f,i%2==0?red:sea);
            Ball(.16f,.68f,-.03f,.023f,brass);
        }
        if(name=="Sink"&&path.Contains("Kitchen/")){Box(0,.009f,0,.69f,.009f,.37f,0x233245,7,.004f,.17f);}
        if(name=="Timer"){Print(0,0,-.017f,.074f,.04f,15);}
        if(name=="Leg"&&path.Contains("Table/")){
            float l=h*.5f;
            Turn(0,0,0,c,.05f,1,-l,0,-l,.044f,-l+.048f,.056f,-l+.09f,.034f,0,.042f,.045f,.057f,.085f,.04f,l-.13f,.068f,l-.09f,.052f,l,.057f);return;
        }
        if(Rest(path,name,ref tile,ref c,ref shape,ref bevel))return;
        Box(0,0,0,w,h,d,c,tile,bevel,gloss,0,gain,shape);
    }
    public static void Apply(bool persist){
        save=persist;
        if(GameObject.Find("After Hours"))throw new InvalidOperationException("Already dressed");
        groups.Clear();rooms.Clear();lamps.Clear();
        root=new GameObject("After Hours").transform;
        atlas=new Material(Shader.Find("House/After Hours")){mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>(Root+"Textures/AfterHours.png")};
        glass=new Material(Shader.Find("House/Tumbler"));
        if(save)AssetDatabase.CreateAsset(glass,Root+"Materials/Tumbler.mat");
        if(!atlas.mainTexture)throw new Exception("Atlas missing");
        if(save)AssetDatabase.CreateAsset(atlas,Root+"Materials/After Hours.mat");
        foreach(var l in Object.FindObjectsByType<Light>()){
            var p=l.transform.position;bool moon=l.name=="Moon spill";
            Lamp(p.x,p.y,p.z,moon?0x639dff:0xffb666,moon?1.52f:l.name switch{"Range hood"=>1.88f,"Bedtime" or "Parents"=>.38f,"Landing"=>.89f,_=>1.05f},moon?3.6f:3.95f);
        }
        Lamp(8.01f,3.79f,8.94f,0xff9a44,1.12f,2.43f);
        Lamp(9.34f,4.04f,6.25f,0xff9335,.94f,2.18f);
        Lamp(3.41f,1.26f,8.96f,0xffc67f,.84f,1.83f);
        Lamp(4.68f,1.31f,8.88f,0x97ddff,.88f,1.52f);
        Lamp(.45f,1.65f,7.34f,0xffbc76,1.05f,2.1f);
        Lamp(4.59f,1.35f,2.08f,0xffa249,1.19f,2.9f);
        Lamp(5.44f,3.57f,5.61f,0xffa249,1.27f,2.78f);
        Lamp(2.56f,3.89f,9.04f,0xffa556,.97f,2);
        Lamp(6.47f,1.43f,1.17f,0xffaa50,1.4f,3);
        Physics.SyncTransforms();
        foreach(var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include))Base(r);
        GameObject.Find("Interactables/milk carton/Dairy").GetComponentInChildren<TextMesh>(true).text="";
        Bedroom();Kitchen();
        var vessel=new GameObject("Tumbler wall").transform;
        vessel.SetParent(GameObject.Find("Interactables/glass").transform,false);
        Group("Tumbler",vessel);
        var p0=vessel.position;
        Turn(p0.x,p0.y,p0.z,trim,0,1,-.079f,.054f,.094f,.059f);
        Material dairy=null;
        foreach(var renderer in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include)){
            if(renderer.name!="Milk level" && renderer.name!="Pour")continue;
            if(!dairy){
                dairy=new Material(renderer.sharedMaterial);
                dairy.SetColor("_BaseColor",new Color(1,.961f,.81f));
                dairy.SetFloat("_Smoothness",.62f);
                if(dairy.HasProperty("_EmissionColor")){
                    dairy.EnableKeyword("_EMISSION");
                    dairy.SetColor("_EmissionColor",new Color(.29f,.26f,.19f));
                }
                if(save)AssetDatabase.CreateAsset(dairy,Root+"Materials/Clover.mat");
            }
            renderer.sharedMaterial=dairy;
        }
        OtherRooms();
        int i=0,verts=0;
        foreach(var pair in groups){pair.Value.Finish(pair.Key,i++);verts+=pair.Value.points.Count;}
        if(save)Outlets();
        Debug.Log("Dressed "+i+" batches "+verts+" vertices");
    }
}
