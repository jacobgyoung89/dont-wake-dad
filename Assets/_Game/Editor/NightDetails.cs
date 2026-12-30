using UnityEngine;
using static UnityEngine.Mathf;
public static partial class NightBake{
    static void LampShade(float x,float y,float z,float h){
        Turn(x,y,z,brass,.2f,1,0,0,0,.109f,.025f,.116f,.05f,.077f,.08f,.04f,h-.02f,.017f,h,.036f);
        Turn(x,y+h,z,0xffc479,.02f,2,-.09f,.174f,-.084f,.177f,.139f,.11f,.144f,.107f,.144f,0);
        Ball(x,y+h+.15f,z,.021f,brass);
    }
    static void Bedroom(){
        Group("Lunar Patrol");
        Box(8.37f,4.4f,4.688f,1.38f,.93f,.046f,dark,0);
        Box(8.37f,4.4f,4.716f,1.31f,.864f,.012f,0xbb8049,4);
        Print(8.13f,4.41f,4.727f,.51f,.734f,9,180);
        Print(8.704f,4.55f,4.727f,.398f,.31f,10,180);
        Print(8.701f,4.214f,4.727f,.32f,.284f,11,180);
        for(int i=0;i<3;i++)Ball(i==0?8.13f:8.7f,i==0?4.75f:i==1?4.69f:4.34f,4.74f,.018f,i==0?red:blue);
        Print(9.93f,4.44f,8.2f,1.02f,1.19f,9,90);
        Print(8.24f,2.824f,6.66f,1.86f,1.13f,6,0,90,1.7f);
        LampShade(8,3.38f,9.02f,.35f);
        LampShade(9.52f,3.78f,6.28f,.31f);
        for(int i=0;i<2;i++){
            Box(8.12f,2.966f+i*.26f,8.588f,.48f,.222f,.029f,dark,0);
            Ball(8.12f,2.966f+i*.26f,8.556f,.032f,brass);
            Box(9.17f,3.85f-i*.36f,9.175f,1.21f,.074f,.054f,oak,0);
            Box(8.88f+i*.61f,3.32f,7.23f,.108f,.81f,.105f,oak,0);
            Ball(8.88f+i*.61f,3.756f,7.23f,.069f,dark);
            Box(8.02f+i*.63f,3.082f,5.255f,.05f,.47f,.018f,brass,0);
            Box(9.47f,3.804f+i*.044f,6.004f,.218f,.04f,.165f,i==0?red:sea,7,.009f,0,i*13);
        }
        Box(9.17f,3.51f,7.213f,.68f,.08f,.057f,dark,0);
        Box(9.17f,3.236f,7.216f,1.16f,.21f,.05f,oak,0);
        for(int i=0;i<6;i++)Box(8.73f+i*.18f,3.692f,9.17f,.072f,.34f,.034f,oak,0);
        Box(8.33f,3.22f,5.249f,.136f,.126f,.034f,brass);
        Box(8.33f,3.2f,5.27f,.026f,.051f,.007f,ink);
        // Rocket on toy chest
        Turn(8.692f,3.34f,5,trim,.035f,1,0,.041f,.05f,.076f,.234f,.076f,.326f,.051f,.401f,0);
        Turn(8.692f,3.34f,5,red,.02f,1,.265f,.073f,.34f,.052f,.416f,0);
        Ball(8.692f,3.53f,5.063f,.034f,blue);
        for(int s=-1;s<=1;s+=2)Rod(new(8.692f+s*.055f,3.46f,5),new(8.692f+s*.112f,3.35f,5),.032f,red);
        // Day pack
        Box(9.52f,3.036f,5.184f,.36f,.49f,.25f,red,4,.115f);
        Box(9.52f,2.98f,5.042f,.29f,.225f,.116f,blue,4,.052f);
        Box(9.52f,3.033f,4.98f,.241f,.015f,.009f,trim);
        Box(9.52f,3.335f,5.184f,.13f,.08f,.042f,ink);
        for(int s=-1;s<=1;s+=2)Rod(new(9.52f+s*.11f,2.85f,5.29f),new(9.52f+s*.14f,3.23f,5.27f),.034f,ink);
        for(int i=0;i<47;i++){
            float x=7.17f+Mathf.Repeat(i*1.678f,2.66f),z=4.88f+Mathf.Repeat(i*.734f,4.3f);
            for(int j=0;j<2;j++)Box(x,5.427f,z,.017f,.004f,i%2==0?.079f:.13f,0xb6dfb1,7,0,0,j*90+17,2);
        }
        Box(7.67f,3.13f,4.691f,.109f,.157f,.05f,trim);
        Ball(7.67f,3.15f,4.73f,.052f,0xffad52,2);
    }
    static void Mug(float x,float y,float z,int color){
        Turn(x,y,z,color,.086f,1,0,0,0,.049f,.014f,.058f,.139f,.063f,.14f,.056f,.02f,.052f,.02f,0);
        for(int i=0;i<10;i++){
            Vector3 At(float a)=>new(x+.055f+.048f*Sin(a*PI/10),y+.078f+.04f*Cos(a*PI/10),z);
            Rod(At(i),At(i+1),.01f,color);
        }
    }
    static void Fruit(float x,float y,float z){
        Turn(x,y,z,sea,.13f,1,0,0,0,.101f,.033f,.161f,.134f,.222f,.137f,.212f,.019f,.096f,.019f,0);
        for(int i=0;i<6;i++){
            float X=x+Sin(i*1.26f)*(i==5?0:.116f),Z=z+Cos(i*1.26f)*(i==5?0:.116f),Y=y+(i==5?.179f:.136f);
            Ball(X,Y,Z,.068f,i%2==0?red:0xeeb33c);
            Rod(new(X,Y+.055f,Z),new(X+.012f,Y+.091f,Z),.006f,dark);
        }
    }
    static void Item(string key){
        Transform t=GameObject.Find("Interactables/"+key).transform;
        Group(key,t);origin=t.position;rotation=t.rotation;
    }
    static void Kitchen(){
        Item("cookies");
        Box(0,0,0,.24f,.117f,.142f,red,7,.02f,.039f);
        Print(0,0,-.072f,.223f,.11f,12,0,0,1.68f);Print(0,.059f,0,.214f,.121f,12,0,90,1.62f);
        for(int s=-1;s<=1;s+=2)for(int i=-2;i<=2;i++)Box(s*.12f,0,i*.026f,.012f,.112f,.021f,brass);
        Item("cereal");
        Box(0,0,0,.195f,.3f,.088f,brass,7,.004f);Print(0,0,-.045f,.194f,.297f,13);
        Item("milk carton/Dairy");
        Box(0,-.024f,0,.137f,.218f,.137f,trim,7,.004f);
        for(int j=0;j<4;j++)Print(-.069f*Sin(j*PI/2),-.024f,-.069f*Cos(j*PI/2),.134f,.215f,14,j*90,0,1.67f);
        Box(0,.097f,0,.137f,.028f,.105f,trim);Box(0,.114f,0,.135f,.021f,.024f,blue);
        Turn(0,.107f,-.034f,blue,.1f,1,0,.02f,.018f,.02f,.019f,0);
        Item("glass");
        Turn(0,0,0,0xb6f1ff,.42f,1.68f,-.095f,0,-.095f,.054f,-.084f,.056f,-.077f,.053f,-.077f,0);
        Turn(0,0,0,0xd6fbff,.3f,2,.09f,.061f,.096f,.062f,.096f,.057f,.09f,.057f);
        for(int i=0;i<12;i++){
            float a=PI*i/6;Rod(new(.054f*Sin(a),-.084f,.054f*Cos(a)),new(.059f*Sin(a),.094f,.059f*Cos(a)),.0019f,metal,.29f);
        }
        Group("Kitchen");
        for(int i=0;i<16;i++){
            Vector3 At(float a)=>new(1.72f,1.206f+.154f*Sin(a*PI/16),9.251f+.14f*Cos(a*PI/16));
            Rod(At(i),At(i+1),.019f,metal,.4f);
        }
        Rod(new(1.72f,1.21f,9.11f),new(1.72f,1.15f,9.11f),.023f,metal);
        for(int j=0;j<2;j++)for(int k=0;k<2;k++){
            float x=.296f+j*.375f,z=7.202f+k*.431f;
            Turn(x,.92f,z,ink,.11f,1,0,0,0,.155f,.016f,.156f,.02f,0);
            for(int l=0;l<3;l++)Turn(x,.94f,z,metal,.17f,1,0,.065f+l*.03f,.005f,.061f+l*.03f);
            Ball(.901f,.8f,7.106f+(j*2+k)*.212f,.042f,ink);
        }
        Box(.934f,.7f,7.42f,.055f,.053f,.726f,metal);
        Box(.979f,.519f,7.59f,.043f,.396f,.274f,sea,5,.014f);
        Box(.201f,2.104f,7.42f,.34f,1.056f,.557f,metal);
        Box(.077f,1.197f,7.42f,.026f,.701f,1.063f,trim,3);
        Box(.153f,1.014f,7.42f,.13f,.203f,.89f,metal);
        for(int i=0;i<5;i++)Box(.223f,1.05f,7.125f+.148f*i,.023f,.055f,.049f,ink);
        Box(2.38f,.994f,6.47f,2.142f,.019f,.862f,0xf2bc7e,0);
        Box(.38f,1.555f,7.42f,.648f,.119f,.919f,metal);
        Box(.456f,1.49f,7.42f,.44f,.012f,.645f,0xffcd89,7,0,0,0,2);
        for(int i=0;i<12;i++)Box(.875f+i%3*.031f,1.134f-i/3*.032f,8.935f,.024f,.024f,.015f,i==11?red:ink);
        Box(.807f,1.12f,8.892f,.028f,.242f,.053f,metal);
        Box(3.47f,1.365f,9.32f,1.105f,.01f,.075f,0xffd28e,7,0,0,0,2);
        Box(2.696f,1.105f,9.2f,.32f,.32f,.256f,ink,7,.039f);
        Box(2.696f,1.227f,9.038f,.32f,.083f,.104f,ink);
        Turn(2.696f,.94f,9.027f,0x533024,.27f,1,0,.086f,.05f,.118f,.14f,.118f,.192f,.083f,.21f,.083f);
        Mug(2.29f,.94f,9.155f,red);Mug(3.716f,1.412f,9.23f,sea);
        Box(3.714f,1.039f,9.18f,.416f,.201f,.239f,metal,7,.069f,.18f);
        for(int i=0;i<2;i++)Box(3.714f,1.14f,9.136f+i*.086f,.28f,.013f,.043f,ink);
        Turn(1.151f,.94f,9.265f,trim,.02f,1,0,0,0,.099f,.293f,.099f,.293f,0);
        Ball(1.151f,1.24f,9.265f,.025f,oak);
        Fruit(3.21f,.94f,9.213f);
        for(int i=0;i<4;i++)Turn(3.84f,1.812f+.021f*i,9.245f,trim,.11f,1,0,0,0,.083f,.024f,.124f,.027f,0);
        for(int i=0;i<5;i++)Box(1.75f,2.174f-i*.054f,9.343f,1.53f,.04f,.056f,trim);
        Box(2.38f,.87f,6.47f,2.01f,.142f,.705f,dark,0);
        Box(2.38f,.265f,6.47f,2.015f,.054f,.706f,oak,0);
        for(int j=0;j<3;j++)Box(1.74f+j*.635f,.873f,6.104f,.603f,.118f,.026f,oak,0);
    }
}
