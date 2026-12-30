using UnityEditor;
using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;
using J = DadRig.Joint;

// Rest coordinates in metres. Profiles specify height, width radius, depth radius and forward offset.
internal sealed class DadTailor
{
    const int cotton=0xe8e4d9, seam=0xbfb9b5, flesh=0xecaa81, blush=0xd98464, shade=0xb86750,
        coffee=0x492822, chestnut=0x633523, caramel=0x92543a, pupil=0x201926, plaid=-1, trim=0x224450;
    readonly List<Vector3> vertices=new();
    readonly List<Color32> colors=new();
    readonly List<int> triangles=new();
    readonly List<Vector2> uv=new();
    readonly List<BoneWeight> weights=new();
    readonly Transform[] bones=new Transform[(int)J.Count];
    readonly GameObject costume=new GameObject("Second Shift");
    J joint,other;
    float blend;
    Vector3 At(J bone)=>bones[(int)bone].position;

    void Bone(J name,J parent,float x,float y,float z=0)
    {
        var bone=new GameObject(name.ToString()).transform;
        bone.SetParent(name==parent?costume.transform:bones[(int)parent]);
        bone.position=new(x,y,z);
        bones[(int)name]=bone;
    }

    void Weight(J bone,J next=J.Hips,float t=0)
    {
        joint=bone; other=next; blend=t;
    }

    void Vertex(Vector3 point,int c,float s,float t)
    {
        vertices.Add(point);
        colors.Add(new Color32((byte)(c>>16),(byte)(c>>8),(byte)c,(byte)(c==plaid?0:255)));
        uv.Add(new(s,t));
        weights.Add(new BoneWeight{boneIndex0=(int)(blend>.5f?other:joint),boneIndex1=(int)(blend>.5f?joint:other),
            weight0=Max(blend,1-blend),weight1=Min(blend,1-blend)});
    }

    void Bridge(int sides)
    {
        int a=vertices.Count-2*sides;
        for(int i=0;i<sides;i++){
            int j=(i+1)%sides;
            triangles.Add(a+i);triangles.Add(a+i+sides);triangles.Add(a+j);
            triangles.Add(a+j);triangles.Add(a+i+sides);triangles.Add(a+j+sides);
        }
    }

    void Profile(int color,float x,int sides,System.Action<float> bind,params float[] data)
    {
        for(int k=0;k<data.Length;k+=4){
            float y=data[k];
            bind?.Invoke(y);
            for(int i=0;i<sides;i++){
                float a=2*PI*i/sides;
                float X=x+Cos(a)*data[k+1],z=data[k+3]+Sin(a)*data[k+2];
                Vertex(new(X,y,z),color,X+.25f*z,y+.025f*Cos(a));
            }
            if(k!=0)Bridge(sides);
        }
    }

    void Oval(int c,float x,float y,float z,float width,float height,float depth,float lean=0,int sides=14)
    {
        for(int k=0;k<=9;k++){
            float a=(k/9f-.5f)*PI;
            for(int j=0;j<sides;j++){
                float b=j*2*PI/sides;
                float dx=Cos(b)*Cos(a)*width;
                Vertex(new(x+dx,y+height*Sin(a)+lean*dx,z+Sin(b)*Cos(a)*depth),c,dx,y+height*Sin(a));
            }
            if(k!=0)Bridge(sides);
        }
    }

    // Tapered, swept cross sections for eyelashes, hair, fingers and garment stitching.
    void Sweep(int color,float aspect,params Vector4[] knots)
    {
        int first=vertices.Count;
        Vector3 axis=zero;
        for(int k=0;k<knots.Length;k++){
            Vector3 dir=((Vector3)knots[Min(knots.Length-1,k+1)]-(Vector3)knots[Max(0,k-1)]).normalized;
            axis=k==0?Cross(dir,Abs(dir.z)>.92f?up:forward).normalized:ProjectOnPlane(axis,dir).normalized;
            Vector3 depth=Cross(axis,dir);
            for(int i=0;i<10;i++){
                float a=i*PI*.2f;
                Vertex((Vector3)knots[k]+knots[k].w*(axis*Cos(a)+depth*Sin(a)*aspect),color,0,0);
            }
            if(vertices.Count>first+10)Bridge(10);
        }
    }

    void Torso()
    {
        Bone(J.Hips,J.Hips,0,.9f);
        Bone(J.Spine,J.Hips,0,1.014f);
        Bone(J.Chest,J.Spine,0,1.256f);
        Bone(J.Neck,J.Chest,0,1.439f);
        Bone(J.Head,J.Neck,0,1.51f,.021f);
        Weight(J.Hips);
        Profile(plaid,0,24,null,.789f,.055f,.055f,0,.82f,.2f,.138f,0,.887f,.234f,.176f,0,.967f,.214f,.16f,0,.988f,0,0,0);
        void Suit(float y){
            if(y<1.08f)Weight(J.Hips,J.Spine,InverseLerp(.916f,1.08f,y));
            else Weight(J.Spine,J.Chest,InverseLerp(1.08f,1.312f,y));
        }
        Profile(cotton,0,32,Suit,
            .91f,.191f,.136f,0,.916f,.244f,.183f,.017f,.94f,.246f,.199f,.026f,
            .972f,.237f,.194f,.026f,1.005f,.252f,.215f,.034f,1.077f,.259f,.217f,.039f,
            1.16f,.249f,.202f,.032f,1.226f,.238f,.18f,.02f,1.299f,.254f,.179f,.018f,
            1.365f,.262f,.159f,.006f,1.409f,.235f,.133f,0,1.444f,.13f,.114f,0,1.45f,.087f,.087f,0);
        Profile(seam,0,32,Suit,.927f,.247f,.195f,.023f,.935f,.248f,.199f,.025f);
        Weight(J.Chest);
        Profile(flesh,0,20,y=>Weight(J.Chest,J.Neck,InverseLerp(1.412f,1.52f,y)),
            1.394f,.127f,.121f,0,1.457f,.106f,.103f,0,1.52f,.1f,.102f,.016f,1.6f,.111f,.103f,.018f);
        Weight(J.Chest);
        Profile(seam,0,28,null,1.416f,.146f,.136f,.004f,1.437f,.149f,.132f,0,1.457f,.124f,.112f,0,1.454f,.102f,.098f,0);
        Profile(cotton,0,28,null,1.439f,.149f,.132f,0,1.45f,.138f,.125f,0);
        Sweep(0xc5bfb4,.58f,new(-.158f,1.329f,.158f,.003f),new(-.148f,1.256f,.17f,.003f),new(-.098f,1.231f,.187f,.003f),new(-.056f,1.252f,.195f,.003f),new(-.048f,1.334f,.195f,.003f));
        Sweep(seam,1,new(-.158f,1.331f,.158f,.005f),new(-.101f,1.331f,.184f,.006f),new(-.046f,1.331f,.193f,.005f));
        Oval(0x9d4537,-.059f,1.321f,.194f,.011f,.008f,.004f);
    }

    void Limb(int s)
    {
        J shoulder=s<0?J.LeftShoulder:J.RightShoulder, arm=shoulder+1, elbow=shoulder+2, wrist=shoulder+3;
        J thigh=s<0?J.LeftThigh:J.RightThigh,knee=thigh+1,ankle=thigh+2;
        float x=.26f*s,l=.11f*s;
        Bone(shoulder,J.Chest,.141f*s,1.369f);
        Bone(arm,shoulder,x,1.371f);
        Bone(elbow,arm,x,1.068f);
        Bone(wrist,elbow,x,.803f);
        Bone(thigh,J.Hips,l,.90f);
        Bone(knee,thigh,l,.486f);
        Bone(ankle,knee,l,.084f);
        Weight(arm);
        Profile(flesh,x,16,y=>{
            if(y<.865f) Weight(wrist,elbow,InverseLerp(.774f,.847f,y));
            else Weight(elbow,arm,InverseLerp(1.008f,1.122f,y));
        },.765f,.034f,.032f,0,.814f,.046f,.043f,0,.889f,.058f,.055f,0,.978f,.075f,.077f,0,
        1.036f,.072f,.072f,0,1.068f,.063f,.07f,0,1.111f,.069f,.078f,0,1.256f,.082f,.09f,0,1.34f,.074f,.083f,0);
        Profile(cotton,x,18,y=>Weight(arm,shoulder,InverseLerp(1.266f,1.461f,y)*.56f),
            1.165f,.078f,.081f,0,1.171f,.105f,.11f,0,1.2f,.103f,.109f,0,1.233f,.097f,.104f,0,
            1.326f,.103f,.122f,0,1.39f,.092f,.11f,0,1.423f,.066f,.078f,0,1.435f,0,0,0);
        Weight(arm);
        Profile(seam,x,18,null,1.181f,.106f,.111f,0,1.189f,.105f,.111f,0);
        Weight(wrist);
        Oval(flesh,x,.756f,0,.048f,.084f,.061f);
        for(int k=0;k<4;k++){
            float z=.041f-.026f*k, y=.638f+.009f*Abs(k-1);
            Sweep(flesh,.96f,new(x,.747f,z,.016f),new(x,.705f,z,.018f),new(x-s*.008f,y+.024f,z,.016f),
                new(x-s*.023f,y,z,.012f),new(x-s*.03f,y+.002f,z,.001f));
        }
        Sweep(flesh,1,new(x,.787f,.039f,.022f),new(x-s*.024f,.746f,.066f,.023f),new(x-s*.045f,.709f,.062f,.014f),new(x-s*.048f,.705f,.057f,.002f));
        Profile(plaid,l,20,y=>Weight(knee,thigh,InverseLerp(.408f,.568f,y)),
            .092f,.087f,.087f,0,.107f,.108f,.108f,0,.147f,.105f,.104f,0,.173f,.096f,.092f,0,
            .207f,.104f,.101f,.003f,.249f,.09f,.096f,0,.354f,.101f,.109f,-.009f,.451f,.097f,.108f,0,
            .488f,.102f,.104f,0,.532f,.102f,.108f,0,.597f,.11f,.122f,0,.745f,.117f,.144f,0,.844f,.121f,.149f,0,.898f,.103f,.121f,0,.922f,.04f,.06f,0);
        Weight(knee);
        Profile(trim,l,20,null,.106f,.109f,.109f,0,.119f,.11f,.109f,0);
        Weight(ankle);
        Profile(0x4b2d28,l,22,null,.001f,0,0,.055f,.002f,.094f,.152f,.06f,.023f,.099f,.159f,.06f,.038f,.094f,.15f,.06f);
        Profile(0x9d4a33,l,22,null,.028f,.097f,.157f,.061f,.062f,.098f,.157f,.061f,.086f,.093f,.142f,.063f,.118f,.091f,.101f,.046f,.13f,.064f,.063f,.029f,.132f,0,0,.03f);
        Sweep(0xf0c797,1,new(l-.092f,.063f,.113f,.011f),new(l-.067f,.107f,.115f,.014f),new(l,.12f,.12f,.015f),new(l+.067f,.107f,.115f,.014f),new(l+.092f,.063f,.113f,.011f));
    }

    void Face()
    {
        Weight(J.Head);
        Profile(flesh,0,32,null,1.476f,.029f,.053f,.074f,1.488f,.085f,.109f,.076f,1.515f,.123f,.138f,.062f,
            1.556f,.152f,.154f,.048f,1.607f,.166f,.157f,.041f,1.649f,.165f,.158f,.033f,
            1.703f,.159f,.161f,.023f,1.76f,.163f,.162f,.022f,1.816f,.15f,.143f,.014f,
            1.858f,.107f,.108f,.015f,1.883f,.052f,.057f,.011f,1.886f,0,0,0);
        Profile(coffee,0,30,null,1.548f,.117f,.091f,-.024f,1.621f,.157f,.112f,-.036f,
            1.748f,.173f,.119f,-.036f,1.807f,.158f,.122f,-.022f,1.864f,.116f,.103f,-.005f,1.895f,.06f,.067f,.005f,1.902f,0,0,0);
        for(int s=-1;s<=1;s+=2){
            Weight(J.Head);
            Oval(blush,s*.164f,1.627f,.023f,.04f,.062f,.036f,s*.34f);
            Oval(shade,s*.178f,1.63f,.052f,.017f,.035f,.012f);
            Oval(flesh,s*.166f,1.61f,.055f,.013f,.026f,.012f);
            Sweep(coffee,1.46f,new(.151f*s,1.623f,.069f,.003f),new(.149f*s,1.701f,.062f,.026f),
                new(.15f*s,1.771f,.048f,.029f),new(.117f*s,1.839f,.036f,.038f),new(.057f*s,1.878f,.017f,.021f));
            for(int k=0;k<4;k++)
                Sweep(k==2?0xb19781:chestnut,1,new(s*(.157f+k*.004f),1.68f,.082f-.014f*k,.001f),
                    new(s*(.165f+k*.003f),1.739f,.07f-.016f*k,.006f),new(s*.142f,1.809f,.053f-.016f*k,.001f));
            Oval(0xe69a73,.104f*s,1.609f,.151f,.047f,.032f,.022f);
            Sweep(0xc37a5b,.62f,new(s*.031f,1.644f,.197f,.001f),new(s*.061f,1.628f,.19f,.005f),new(s*.088f,1.63f,.174f,.005f),new(s*.115f,1.648f,.15f,.001f));
            // Closed lid remains behind the sclera when the eye is open.
            Sweep(coffee,1,new(.026f*s,1.66f,.19f,.001f),new(.056f*s,1.654f,.192f,.004f),new(.083f*s,1.654f,.177f,.004f),new(.114f*s,1.662f,.155f,.001f));
            J eye=s<0?J.LeftEye:J.RightEye,brow=s<0?J.LeftBrow:J.RightBrow;
            Bone(eye,J.Head,s*.067f,1.657f,.171f);
            Weight(eye);
            Oval(0xffefdc,.066f*s,1.664f,.169f,.046f,.028f,.029f,0,20);
            Oval(0x6f442c,.057f*s,1.663f,.195f,.018f,.022f,.008f);
            Oval(pupil,.057f*s,1.665f,.199f,.012f,.017f,.007f);
            Oval(0xfff9e6,.057f*s-.005f,1.674f,.206f,.005f,.005f,.003f,0,8);
            Sweep(shade,1,new(s*.023f,1.665f,.186f,.002f),new(s*.045f,1.685f,.193f,.007f),
                new(s*.074f,1.688f,.187f,.007f),new(s*.103f,1.678f,.167f,.004f),new(s*.113f,1.661f,.153f,.001f));
            Bone(brow,J.Head,.067f*s,1.713f,.174f);
            Weight(brow);
            Sweep(coffee,.85f,new(.018f*s,1.707f,.187f,.005f),new(.032f*s,1.71f,.188f,.015f),new(.061f*s,1.719f,.179f,.017f),
                new(.091f*s,1.718f,.159f,.014f),new(.125f*s,1.704f,.126f,.002f));
            Weight(J.Head);
            Sweep(coffee,1,new(0,1.581f,.215f,.012f),new(.032f*s,1.583f,.214f,.022f),new(.057f*s,1.575f,.206f,.023f),
                new(.08f*s,1.561f,.193f,.016f),new(.095f*s,1.553f,.174f,.001f));
            Sweep(caramel,.55f,new(.011f*s,1.592f,.232f,.001f),new(.043f*s,1.588f,.232f,.004f),new(.076f*s,1.57f,.211f,.001f));
            Oval(blush,.031f*s,1.61f,.212f,.023f,.017f,.026f);
            Oval(shade,s*.026f,1.6f,.231f,.013f,.007f,.008f);
        }
        Weight(J.Head);
        Oval(flesh,0,1.649f,.186f,.028f,.061f,.03f);
        Oval(0xf09b73,0,1.62f,.222f,.044f,.032f,.039f,0,22);
        for(int i=0;i<2;i++){
            float y=1.763f+i*.019f;
            Sweep(0xce8968,.6f,new(-.07f,y+.004f,.167f-i*.005f,.0001f),new(-.032f,y,.182f-i*.006f,.0017f),
                new(.028f,y,.183f-i*.006f,.0017f),new(.067f,y+.004f,.166f-i*.006f,.0001f));
        }
        for(int i=0;i<7;i++){
            float h=i*.006f,z=.119f-i*.022f;
            Sweep(i%3==0?chestnut:coffee,1.35f,new(-.14f,1.786f,z-.041f,.004f),
                new(-.123f,1.837f,z-.016f,.033f),new(-.069f,1.865f+h,z,.032f),
                new(.023f,1.866f+h,z+.012f,.028f),new(.083f,1.856f+h,z+.013f,.019f),
                new(.131f,1.87f+h,z+.008f,.0002f));
        }
        Sweep(chestnut,1,new(-.121f,1.837f,.086f,.021f),new(-.085f,1.891f,.069f,.025f),new(-.053f,1.932f,.054f,.001f));
        Bone(J.Mouth,J.Head,0,1.542f,.2f);
        Weight(J.Mouth);
        Oval(0x8a4034,0,1.542f,.201f,.048f,.013f,.007f);
        Sweep(shade,.8f,new(-.044f,1.535f,.198f,.001f),new(0,1.526f,.207f,.006f),new(.044f,1.535f,.198f,.001f));
    }

    public static void Install()
    {
        var dad=Object.FindAnyObjectByType<DadPose>();
        if(!dad || dad.GetComponentInChildren<DadRig>())throw new System.InvalidOperationException("Expected original Dad");
        var maker=new DadTailor();
        maker.Torso();maker.Limb(-1);maker.Limb(1);maker.Face();
        maker.Save(dad);
    }

    void Save(DadPose dad)
    {
        const string root="Assets/_Game/";
        var mesh=new Mesh{name="Second Shift"};
        mesh.SetVertices(vertices);mesh.SetColors(colors);mesh.SetUVs(0,uv);
        mesh.SetTriangles(triangles,0);
        mesh.boneWeights=weights.ToArray();
        mesh.bindposes=System.Array.ConvertAll(bones,b=>b.worldToLocalMatrix);
        mesh.RecalculateNormals();mesh.RecalculateBounds();
        var mat=new Material(Shader.Find("House/Second Shift"));
        AssetDatabase.CreateAsset(mesh,root+"Models/Second Shift.asset");
        AssetDatabase.CreateAsset(mat,root+"Materials/Second Shift.mat");
        var skin=costume.AddComponent<SkinnedMeshRenderer>();
        skin.sharedMesh=mesh;
        skin.sharedMaterial=mat;
        skin.bones=bones;
        skin.rootBone=bones[0];
        skin.localBounds=new Bounds(new Vector3(0,.02f,0),new Vector3(1.86f,2.33f,2.34f));
        skin.quality=SkinQuality.Bone2;
        skin.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        costume.AddComponent<DadRig>().Bind(bones,skin);
        var asset=PrefabUtility.SaveAsPrefabAsset(costume,root+"Prefabs/Second Shift.prefab");
        Object.DestroyImmediate(costume);
        foreach(var r in dad.GetComponentsInChildren<MeshRenderer>(true))r.enabled=false;
        var rig=((GameObject)PrefabUtility.InstantiatePrefab(asset,dad.transform)).GetComponent<DadRig>();
        var bed=GameObject.Find("Future AI/Sleep pose").transform;
        rig[J.Hips].SetPositionAndRotation(bed.position,bed.rotation);
        PrefabUtility.RecordPrefabInstancePropertyModifications(rig[J.Hips]);
        if(!rig.Complete)throw new System.InvalidOperationException("Incomplete rig");
        Debug.Log($"TAILOR {mesh.vertexCount} vertices, {triangles.Count/3} triangles, {bones.Length} joints");
    }
}
