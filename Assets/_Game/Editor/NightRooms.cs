using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;
public static partial class NightBake{
    static bool Rest(string path,string name,ref int tile,ref int c,ref int shape,ref float b){
        if(name is "Guard" or "Reading lamp" or "Shade" or "Drum" or "Tube" or "Family print")return true;
        if(name=="Inlay"&&!path.Contains("Child")){tile=5;c=path.Contains("Living")?0x9db9ad:0xb6654e;}
        if(name is "Back" or "Sofa" or "Arm" && path.Contains("Living")){
            tile=4;c=0x388381;b=.108f;
        }
        if(name=="Towels"){tile=4;b=.07f;}
        if(name=="CRT"){b=.092f;c=0x353d49;}
        if(name=="Mirror"){
            Box(0,0,0,.893f,.95f,.042f,dark,0);
            Box(0,0,.022f,.791f,.846f,.014f,0xabc6cf,7,.003f,.31f);
            return true;
        }
        if(name=="Seat"&&path.Contains("Toilet")){
            Turn(0,0,0,trim,.125f,1,-.039f,.21f,.006f,.228f,.048f,.208f,.048f,.157f,0,.138f,-.04f,.156f);
            Turn(0,-.046f,0,0x688a96,.15f,1,0,0,0,.157f);return true;
        }
        if(name=="Curtain"&&path.Contains("Family bath")){
            Box(0,0,0,.67f,1.78f,.023f,sea,5,.007f,.014f,90,1,2);return true;
        }
        if(name=="Moving carton"||name=="Storage crates"){
            Box(0,0,-.403f,.108f,.619f,.008f,oak);
            Box(0,.315f,0,.108f,.011f,.802f,oak);
            Box(0,0,.403f,.108f,.619f,.008f,oak);
        }
        if(name=="Nosing"){c=0xdcac73;tile=0;}
        if(name=="Standby"){Box(0,0,0,.04f,.016f,.021f,red,7,0,0,0,2);return true;}
        if(name=="Backrest"&&path.Contains("Chair"))b=.032f;
        return false;
    }
    static void Photo(float x,float y,float z,float side,float angle,int art=10){
        var old=origin;var rot=rotation;
        origin=new(x,y,z);rotation=Quaternion.Euler(0,angle,0);
        Box(0,0,0,side*1.16f,side,.04f,dark,0);
        Box(0,0,-.024f,side*1.07f,.9f*side,.01f,trim);
        Print(0,0,-.03f,side*.938f,side*.764f,art);
        origin=old;rotation=rot;
    }
    static void Pot(float x,float y,float z){
        Turn(x,y,z,0xad5335,.09f,1,0,.091f,.156f,.131f,.161f,.144f,.194f,.144f,.194f,0);
        for(int i=0;i<8;i++){
            float a=i*PI*.25f;
            var top=new Vector3(x+.128f*Sin(a),y+.36f+.06f*Cos(a*4),z+.128f*Cos(a));
            Rod(new(x,y+.15f,z),top,.012f,0x508255);
            for(int j=0;j<3;j++){
                float b=a+j*2.09f;
                var p=top+new Vector3(.033f*Sin(b),.01f,.033f*Cos(b));
                Ball(p.x,p.y,p.z,.029f,i%2==0?brass:trim);
            }
        }
    }
    static void Lounge(){
        Group("Living");
        LampShade(6.64f,0,1.165f,1.51f);
        Turn(6.64f,0,1.165f,brass,.08f,1,0,0,.024f,.213f,.055f,.19f,.065f,0);
        for(int k=-1;k<=1;k++){
            Box(6.73f,.79f,2.7f+k*.662f,.214f,.511f,.645f,0x559c91,4,.103f,.006f,k*6);
            Box(6.795f,1.02f,2.7f+k*.662f,.018f,.009f,.518f,0xb7bd95,4);
        }
        for(int k=-1;k<=1;k+=2){
            Box(6.985f,.769f,2.7f+k*.74f,.236f,.384f,.445f,k==1?brass:red,5,.099f,.012f,k*28,1,3);
            Box(6.86f,.757f,2.7f+k*1.06f,.811f,.029f,.147f,0x4e928d,4);
        }
        Box(9.158f,1.026f,2.2f,.108f,.693f,.958f,0x152432,7,.05f,.145f);
        for(int j=-1;j<=1;j+=2){
            for(int i=0;i<12;i++)Box(9.162f,.796f+i*.039f,2.2f+.524f*j,.014f,.014f,.065f,0x181525);
            Box(9.148f,.302f,2.2f+.6f*j,.065f,.5f,.488f,oak,0);
            Ball(9.098f,.306f,2.2f+.444f*j,.027f,brass);
        }
        Box(9.147f,.302f,2.2f,.07f,.501f,.695f,ink);
        Box(9.056f,.135f,2.2f,.235f,.044f,.685f,dark,0);
        Box(9.056f,.383f,2.2f,.235f,.044f,.685f,dark,0);
        Box(9.043f,.207f,2.2f,.231f,.098f,.45f,0x464563,7,.021f);
        Box(8.925f,.217f,2.164f,.012f,.023f,.246f,ink);
        Ball(8.923f,.211f,2.37f,.014f,sea,2);
        for(int j=-1;j<=1;j+=2){
            float z=2.61f+j*.193f;
            Box(8.31f,.477f,z,.119f,.066f,.206f,ink,7,.032f);
            for(int k=-1;k<=1;k+=2){
                Ball(8.259f,.481f,z+k*.081f,.046f,ink);
                Ball(8.311f,.518f,z+k*.058f,.016f,k==1?red:metal);
            }
            Rod(new(8.39f,.478f,z),new(8.608f,.449f,z+.062f),.005f,ink);
        }
        for(int j=0;j<4;j++){
            Box(8.34f,.452f+j*.021f,3.118f,.32f,.02f,.229f,j%2==0?trim:brass,7,.004f,0,j*3);
            Box(9.071f,.431f+j*.029f,2.195f,.15f,.028f,.21f,ink);
            Box(8.991f,.431f+j*.029f,2.195f,.01f,.023f,.13f,j%2==0?red:trim);
        }
        Print(8.34f,.528f,3.118f,.278f,.209f,9,0,90);
        // Side shelves against the solid part of the east wall
        for(int j=0;j<3;j++){
            Box(9.786f,.248f+.43f*j,1.01f,.305f,.061f,.714f,dark,0);
            for(int k=0;k<7;k++){
                Box(9.784f,.392f+.43f*j,.833f+k*.063f,.18f,.217f,.056f,k%3==0?red:k%2==0?blue:ink);
                Box(9.689f,.401f+.43f*j,.833f+k*.063f,.01f,.117f,.048f,trim);
            }
        }
        Photo(9.806f,1.656f,1.009f,.465f,90);
        Ball(8.61f,.132f,1.341f,.122f,red);
        Box(8.61f,.15f,1.341f,.209f,.049f,.209f,trim,7,.024f);
        Group("Dining");
        Box(7.93f,.787f,7.44f,.339f,.013f,1.927f,0xcc8763,5);
        Pot(7.93f,.796f,7.44f);
        Photo(9.9f,1.617f,7.435f,.87f,90);
        Photo(9.9f,1.575f,6.469f,.57f,90,8);
        Photo(9.9f,1.575f,8.39f,.57f,90,8);
        Rod(new(7.91f,2.591f,7.1f),new(7.91f,1.944f,7.1f),.024f,brass);
        Turn(7.91f,1.97f,7.1f,0xffd69b,.031f,2,-.108f,0,-.108f,.318f,-.079f,.337f,.052f,.171f,.113f,.086f,.119f,0);
        Turn(7.91f,1.87f,7.1f,dark,.15f,1,0,.34f,.026f,.34f);
        {
            Box(7.955f,.809f,8.141f,.32f,.012f,.361f,trim);
            Print(7.955f,.819f,8.141f,.306f,.346f,11,0,90);

        }
    }

    static void Upstairs(){
        Group("Stairwell");
        for(int j=0;j<3;j++){
            float length=j==2?1.35f:4.3f;
            int count=j==2?8:26;
            for(int i=0;i<=count;i++){
                if(j==2&&(i==0||i==count))continue;
                float x=j==2?4.3f+length*i/count:j==0?4.3f:5.65f;
                float z=j==2?1.8f:1.8f+length*i/count;
                if(i==0||i==count){
                    Box(x,3.31f,z,.146f,1.039f,.146f,oak,0);
                    Ball(x,3.858f,z,.084f,dark);
                }else{
                    Turn(x,2.8f,z,trim,.017f,1,0,.037f,.135f,.037f,.178f,.022f,.317f,.037f,.39f,.021f,.675f,.021f,.709f,.034f,.772f,.028f,.946f,.032f);
                }
            }
        }
        for(int i=0;i<16;i++){
            float z=1.934f+.26875f*i,y=.175f*(i+1);
            Box(4.971f,y-.091f,z-.137f,1.217f,.124f,.011f,0xc59873,0);
            for(int j=-1;j<=1;j+=2)Box(4.975f+j*.521f,y+.002f,z,.036f,.003f,.247f,dark,0);
        }
        for(int j=-1;j<=1;j+=2){
            float x=4.975f+j*.553f;
            Rod(new(x,.89f,1.805f),new(x,3.693f,6.105f),.043f,oak);
            for(int i=0;i<6;i++)Rod(new(x,.91f+i*.55f,1.84f+i*.844f),new(x+j*.075f,.778f+i*.55f,1.84f+i*.844f),.024f,brass);
        }
        for(int i=0;i<3;i++){
            Photo(4.136f,1.51f,2.6f+.79f*i,.378f,90,i==1?8:10);
            Photo(4.394f,1.66f+.455f*i,2.331f+.709f*i,.403f,-90,i==1?10:8);
        }
        Photo(3.747f,4.38f,7.716f,.54f,0);
        Photo(6.322f,4.385f,7.716f,.622f,0,8);
        Photo(3.136f,4.431f,3.84f,.604f,-90);
        Photo(6.854f,4.382f,3.965f,.661f,90);
        Group("Parents bedroom");
        LampShade(2.51f,3.44f,9.068f,.44f);
        Box(2.426f,3.51f,8.792f,.229f,.139f,.12f,ink);
        Print(2.426f,3.51f,8.729f,.204f,.118f,15);
        for(int j=-1;j<=1;j+=2){
            Box(2.339f+.105f*j,2.846f,7.931f,.167f,.08f,.296f,0x845139,4,.04f,.01f,j*7,1,3);
            Box(2.339f+.105f*j,2.899f,7.985f,.163f,.093f,.177f,0xa16245,4,.046f);
            for(int i=0;i<14;i++){
                Vector3 Lens(int k)=>new(2.635f+j*.043f+.039f*Cos(k*PI/7),3.453f,8.812f+.03f*Sin(k*PI/7));
                Rod(Lens(i),Lens(i+1),.003f,brass);
            }
            Rod(new(2.636f+j*.077f,3.453f,8.812f),new(2.636f+j*.077f,3.453f,8.939f),.003f,brass);
            Box(1.27f+j*.827f,3.43f,9.275f,.115f,1.23f,.15f,dark,0);
            Ball(1.27f+j*.827f,4.063f,9.275f,.081f,oak);
        }
        Rod(new(2.62f,3.453f,8.812f),new(2.65f,3.453f,8.812f),.004f,brass);
        Box(1.27f,3.912f,9.266f,1.795f,.101f,.155f,oak,0);
        Box(1.27f,3.166f,7.282f,1.692f,.477f,.078f,dark,0);
        Pot(.454f,3.78f,5.484f);
        Photo(.306f,4.041f,6.07f,.527f,-90);
        for(int i=0;i<3;i++)Box(2.51f,2.946f+i*.192f,8.671f,.495f,.165f,.034f,oak,0);
        Group("Spare bedroom");
        LampShade(7.701f,3.78f,.411f,.363f);
        Box(9.191f,3.494f,3.839f,.695f,.235f,.355f,brass,5,.103f,.014f,12,1,3);
        Photo(9.899f,4.425f,3.24f,.844f,90,8);
        for(int i=0;i<2;i++){
            Box(9.2f,3.789f,.582f+i*.686f,.073f,1.89f,.657f,oak,0);
            Ball(9.131f,3.79f,.824f+i*.194f,.052f,brass);
        }
        Group("Hall and linen");
        for(int i=0;i<4;i++)for(int k=0;k<3;k++)
            Box(5.414f,3.343f+i*.48f+.103f*k,9.243f,.298f,.099f,.318f,k%2==0?sea:trim,4,.043f);
    }
    static void Utility(){
        for(int j=0;j<2;j++){
            Group(j==0?"Powder room":"Family bath");
            float x=1.5f+j*.08f,y=2.8f*j;
            for(int k=-1;k<=1;k+=2){
                Box(x+k*.223f,y+.43f,.641f,.426f,.739f,.055f,sea,0);
                Ball(x+k*.074f,y+.591f,.694f,.027f,brass);
            }
            Box(x,y+.921f,.399f,.576f,.018f,.287f,0x7396ab,7,.009f,.167f);
            Rod(new(x,y+1.09f,.16f),new(x,y+1.09f,.358f),.026f,metal);
            for(int i=0;i<3;i++){
                float X=x+.39f-i*.057f;
                Turn(X,y+.91f,.43f+i*.066f,i==1?trim:sea,.078f,1,0,.039f,.111f,.04f,.132f,.022f,.15f,.023f,.15f,0);
                Ball(X,y+1.068f,.43f+i*.066f,.021f,brass);
            }
            Rod(new(2.142f,y+1.331f,.184f),new(2.655f,y+1.331f,.184f),.022f,metal);
            Box(2.396f,y+1.093f,.202f,.367f,.509f,.072f,sea,5,.024f);
            Box(x,y+2.052f,.145f,.786f,.089f,.098f,brass);
            for(int i=-1;i<=1;i++)Ball(x+i*.262f,y+2.047f,.231f,.082f,0xffd79e,2);
        }
        Rod(new(1.043f,5.122f,2.315f),new(1.043f,5.122f,4.302f),.021f,metal);
        Rod(new(.097f,4.766f,3.135f),new(.439f,4.637f,3.135f),.028f,metal);
        Turn(.439f,4.637f,3.135f,metal,.19f,1,-.059f,0,-.057f,.093f,.011f,.026f);
        Group("Laundry");
        for(int i=0;i<2;i++){
            float x=.65f+i*.85f;
            for(int k=0;k<26;k++){
                Vector3 At(int a)=>new(x+.231f*Sin(a*PI/13),.424f+.231f*Cos(a*PI/13),2.869f);
                Rod(At(k),At(k+1),.033f,metal);
                var v=At(k);
                Point(new(x,.424f,2.851f),Vector3.forward,0,0,ink,7,.169f);
                Point(v-Vector3.forward*.017f,Vector3.forward,0,0,ink,7,.169f);
                if(k>0)Join(2);
            }
            Box(x-.102f,.805f,2.832f,.307f,.098f,.034f,metal);
            Box(x-.102f,.819f,2.851f,.243f,.046f,.022f,ink);
        }
        Turn(.621f,.923f,2.505f,trim,.04f,1,0,0,0,.217f,.311f,.305f,.324f,.305f,.324f,.277f,.027f,.194f);
        for(int i=0;i<4;i++)Box(.603f,1.086f+.068f*i,2.486f,.384f,.101f,.373f,i%2==0?blue:trim,5,.049f,.01f,13*i);
        for(int j=0;j<3;j++)Turn(1.35f+.17f*j,.924f,2.426f,j==0?red:sea,.05f,1,0,.076f,.232f,.078f,.266f,.041f,.304f,.041f,.305f,0);
        Group("Entry");
        Box(4.18f,1.62f,.185f,.794f,.592f,.015f,trim);
        Print(4.18f,1.62f,.196f,.717f,.511f,8,180);
        for(int i=-1;i<=1;i++)Box(4.18f+i*.182f,1.62f,.207f,.019f,.514f,.016f,oak,0);
        Box(4.18f,1.62f,.206f,.731f,.02f,.017f,oak,0);
        for(int s=-1;s<=1;s+=2){
            Box(4.18f+.549f*s,1.066f,.172f,.084f,2.17f,.086f,trim,0);
            Box(4.18f+.212f*s,.397f,.16f,.322f,.46f,.052f,oak,0);
            Box(4.18f+.212f*s,1.09f,.16f,.322f,.319f,.052f,oak,0);
        }
        Ball(4.553f,.931f,.235f,.057f,brass);
        Box(4.18f,2.16f,.175f,1.235f,.097f,.093f,trim,0);
        Box(5.25f,1.688f,.139f,.793f,.162f,.074f,dark,0);
        for(int i=0;i<4;i++)Ball(4.97f+i*.187f,1.66f,.217f,.036f,brass);
        Box(5.18f,1.151f,.187f,.342f,.836f,.114f,0x577182,4,.055f,0,0,1,2);
        Group("Garage");
        for(int k=0;k<3;k++){
            Box(-3.317f,1.15f+k*.39f,1.938f,.411f,.061f,2.645f,dark,0);
            for(int i=0;i<6;i++){
                float z=.873f+.404f*i;
                Turn(-3.322f,1.18f+k*.39f,z,i%3==0?red:metal,.093f,1,0,.12f,.233f,.12f,.244f,.127f,.253f,0);
                Box(-3.201f,1.294f+k*.39f,z,.017f,.095f,.142f,trim);
            }
        }
        for(int s=-1;s<=1;s+=2)Box(-3.368f,1.495f,1.93f+s*1.345f,.366f,1.498f,.063f,metal);

        Box(-2.21f,1.656f,6.29f,1.731f,1.076f,.081f,oak,0);
        for(int i=0;i<8;i++){
            float x=-2.89f+i*.196f;
            Rod(new(x,1.334f,6.203f),new(x,1.881f-i%3*.112f,6.203f),.024f,metal);
            Box(x,1.361f,6.201f,.077f,.27f,.073f,i%3==0?red:ink);
            if(i%2==0)Box(x,1.882f-i%3*.112f,6.203f,.177f,.071f,.064f,metal);
        }
        for(int s=-1;s<=1;s+=2){
            float x=-2.189f+s*.579f;
            for(int k=0;k<32;k++){
                Vector3 Wheel(int n)=>new(x+.329f*Sin(n*PI/16),.363f+.329f*Cos(n*PI/16),.211f);
                Rod(Wheel(k),Wheel(k+1),.029f,ink);
                if(k%2==0)Rod(Wheel(k),new(x,.363f,.211f),.005f,metal);
            }
            Rod(new(x,.363f,.211f),new(x-s*.309f,.888f,.211f),.024f,red);
            Rod(new(x,.363f,.211f),new(-2.297f,.357f,.211f),.022f,red);
            Rod(new(x-s*.309f,.888f,.211f),new(-2.297f,.357f,.211f),.022f,red);
        }
        Rod(new(-2.458f,.888f,.211f),new(-1.92f,.888f,.211f),.021f,red);
        Rod(new(-1.92f,.888f,.211f),new(-1.875f,1.109f,.211f),.022f,metal);
        Rod(new(-1.875f,1.109f,.087f),new(-1.875f,1.109f,.396f),.026f,ink);
        Box(-2.458f,.91f,.211f,.238f,.078f,.16f,ink);
    }
    static void OtherRooms(){
        Lounge();Upstairs();Utility();
        var socket=new GameObject("Amber outlet").transform;
        socket.SetParent(root,false);
        Group("Outlet",socket);
        Box(0,0,0,.109f,.158f,.042f,trim);
        Ball(0,0,-.042f,.053f,0xffb44f,2);
    }
    static void Outlets(){
        var plug=rooms.Count>0?root.Find("Amber outlet"):null;
        var asset=PrefabUtility.SaveAsPrefabAssetAndConnect(plug.gameObject,Root+"Prefabs/Amber outlet.prefab",InteractionMode.AutomatedAction);
        plug.SetPositionAndRotation(new Vector3(4.395f,1.304f,2.14f),Quaternion.Euler(0,-90,0));
        void Place(float x,float y,float z,float yaw){
            var go=(GameObject)PrefabUtility.InstantiatePrefab(asset,root);
            go.transform.SetPositionAndRotation(new Vector3(x,y,z),Quaternion.Euler(0,yaw,0));
        }
        Place(5.55f,2.021f,3.487f,90);
        Place(5.88f,3.201f,7.705f,0);
        Place(3.154f,3.206f,4.935f,-90);
    }
}
