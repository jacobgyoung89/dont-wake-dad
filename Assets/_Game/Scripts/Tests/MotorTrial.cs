#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEngine.AI;
using System.Collections;
using System.Linq;
using System;

public class MotorTrial:MonoBehaviour
{
    ChildMotor child;
    CharacterController body;
    Hand hand;
    DadBrain dad;
    PrototypeHUD hud;
    HouseNoise bus;
    bool failed;
    string last;
    float timeout;
    void OnDestroy(){Time.captureDeltaTime=0;UnityEngine.Rendering.OnDemandRendering.renderFrameInterval=1;}
    void Update()
    {
        if(timeout>0 && Time.realtimeSinceStartup>timeout){Debug.LogError("M2 timeout"); EditorApplication.ExitPlaymode();}
        if(!dad) return;
        string state=dad.State+" "+dad.Route.Status;
        if(last!=state)Debug.Log("TRACE "+state+" "+dad.transform.position+" -> "+dad.Route.Destination+" alert="+dad.Awareness+" t="+Time.time);
        last=state;
    }
    void Check(bool ok,string label)
    {
        Debug.Log("M2 "+(ok?"PASS ":"FAIL ")+label);
        if(!ok)failed=true;
    }
    void Warp(float x,float y,float z)
    {
        if(child.Hideout)child.Leave();
        body.enabled=false;
        child.transform.SetPositionAndRotation(new Vector3(x,y+.026f,z),Quaternion.identity);
        child.Eyes.localRotation=Quaternion.identity;
        body.enabled=true;
        Physics.SyncTransforms();
        for(int i=0;i<12;i++)child.Tick(Vector2.zero,Vector2.zero,false,false,.016f);
    }
    void Aim(Vector3 point,bool use=true,bool careful=false)
    {
        child.Eyes.LookAt(point);
        Physics.SyncTransforms();
        hand.Aim(use,careful,false);
    }
    MovingPanel Door(string name)=>GameObject.Find("Interactables/"+name).GetComponent<MovingPanel>();
    IEnumerator Wait(float duration)
    {
        float end=Time.time+duration;
        while(Time.time<end && !hud.Failed)yield return null;
    }
    IEnumerator Until(DadState state,float seconds)
    {
        float end=Time.time+seconds;
        while(dad.State!=state && Time.time<end && !hud.Failed)yield return null;
        Check(dad.State==state,"state "+state+" actual "+dad.State+" at "+dad.transform.position);
    }
    void Attach()
    {
        child=FindAnyObjectByType<ChildMotor>();
        body=child.GetComponent<CharacterController>();
        hand=child.GetComponent<Hand>();
        hud=child.GetComponent<PrototypeHUD>();
        bus=child.GetComponent<HouseNoise>();
        dad=FindAnyObjectByType<DadBrain>();
        child.enabled=hand.enabled=false;
        Time.timeScale=2;
    }
    void Walk(float x,float z,bool low=false){
        Vector3 target=new Vector3(x,0,z);
        for(int i=0;i<490;i++){
            var delta=target-child.transform.position;delta.y=0;
            if(delta.magnitude<.085f)break;
            child.transform.rotation=Quaternion.LookRotation(delta);
            child.Tick(Vector2.up,Vector2.zero,low,false,.016f);
        }
        for(int i=0;i<6;i++)child.Tick(Vector2.zero,Vector2.zero,low,false,.016f);
        var gap=child.transform.position-target;gap.y=0;
        Check(gap.magnitude<.21f,"walk "+target+" actual "+child.transform.position);
    }
    IEnumerator Start(){
        var session=FindAnyObjectByType<MissionSession>();
        session.Brief();session.Begin();Time.captureDeltaTime=.025f;UnityEngine.Rendering.OnDemandRendering.renderFrameInterval=8;
        timeout=Time.realtimeSinceStartup+850;
        yield return null;
        for(int pass=0;pass<2;pass++){
            Attach();yield return Wait(.2f);
            Check(Vector3.Distance(child.transform.position,new(7.97f,2.82f,7.69f))<.15f && !hand.Held && !Door("Child bedroom").Opening,"spawn and reset");
            var rot=child.Eyes.rotation;
            child.Tick(Vector2.zero,new(10,5),false,false,.02f);
            Check(Quaternion.Angle(rot,child.Eyes.rotation)>5,"look");
            child.Tick(Vector2.zero,new(-10,-5),false,false,.02f);
            Walk(8.23f,6.21f);
            Aim(new(6.95f,3.98f,6.24f),false);Check(hand.Prompt?.Contains("Open")==true,"prompt");
            var panel=Door("Child bedroom");var closed=panel.transform.rotation;
            hand.Aim(false,true,false);yield return Wait(.5f);
            var swing=Quaternion.Angle(closed,panel.transform.rotation);
            Check(swing>10&&swing<45,"careful swing "+swing);yield return Wait(2);
            Walk(6.38f,6.2f);Walk(6.29f,6.94f);Walk(4.98f,6.87f);Walk(4.98f,1.04f,true);
            Check(child.transform.position.y<.1f,"downstairs");
            Walk(3.55f,1.04f);Walk(3.55f,5.39f,true);
            if(pass==0){
                Walk(2.91f,5.43f);
                var packet=GameObject.Find("cookies").GetComponent<CarryItem>();
                hand.Take(packet);Check(hand.Held==packet,"pickup");
                Aim(new(2.46f,1.015f,6.31f),false);
                Check(hand.Prompt?.Contains("Place")==true,"place prompt");
                hand.Aim(true,false,false);yield return Wait(.25f);
                Check(!hand.Held && packet.transform.position.x<2.7f,"place");
                hand.Take(packet);child.Eyes.forward=Vector3.left;hand.Aim(false,false,true);
                Check(!hand.Held && packet.LeftDropped,"drop");
                Walk(2.91f,6.43f,true);
                for(int i=0;i<20;i++)child.Tick(Vector2.zero,Vector2.zero,false,false,.016f);
                Check(child.Low,"headroom");Walk(2.91f,5.37f,true);Walk(3.56f,5.35f);
            }
            Walk(3.56f,.91f,true);Walk(4.97f,.91f);Walk(4.97f,6.92f,true);
            Check(child.transform.position.y>2.75f,"upstairs");
            Walk(6.31f,6.92f);Walk(6.32f,6.16f);Walk(8.17f,6.16f);Walk(8,7.65f);
            Aim(child.Eyes.position+Vector3.up*3,false);Check(string.IsNullOrEmpty(hand.Prompt),"clear prompt");
            Warp(7.49f,2.8f,6.08f);panel.Use(hand,false);yield return Wait(.9f);
            Check(!panel.IsClosed,"blocked door");Warp(8.36f,2.8f,6.35f);yield return Wait(1);
            Check(panel.IsClosed,"closed");
            if(pass==0){
                foreach(var doorName in new[]{"Powder room","Laundry","Garage","Guest room","Bathroom","Dad bedroom","Linen closet"}){
                    Door(doorName).Use(hand,true);
                }
                yield return Wait(2.6f);
                Warp(3.6f,0,1.18f);Walk(1.88f,1.21f);
                Warp(3.6f,0,3.5f);Walk(1.55f,3.51f);Walk(-1.3f,3.68f);
                Warp(6.2f,2.8f,3.12f);Walk(8.1f,3.12f);
                Warp(3.7f,2.8f,3.12f);Walk(1.81f,3.12f);
                Warp(3.72f,2.8f,6.17f);Walk(1.58f,6.17f);
                Warp(5.15f,2.8f,7.0f);Walk(5.15f,8.49f);
                Warp(5.7f,0,1.12f);Walk(7.3f,.96f);Walk(6.04f,.96f);Walk(6.04f,4.31f);Walk(7.3f,4.31f);Walk(7.3f,5.55f);Walk(6.27f,5.56f);Walk(6.27f,7.18f);Walk(4.96f,7.18f);
                Warp(7.57f,2.8f,4.19f);Aim(new(7.57f,4,5.65f),false);Check(string.IsNullOrEmpty(hand.Prompt),"wall occlusion");
                Warp(3.66f,0,7.6f);for(int i=0;i<120;i++)child.Tick(Vector2.up,Vector2.zero,false,true,.016f);
                Check(child.transform.position.z<8.8f,"sprint collision");
                Warp(3.5f,0,1.68f);
                for(int i=0;i<300;i++)child.Tick(i%14<7?Vector2.up:Vector2.down,Vector2.zero,false,true,.016f);
                Check((bool)typeof(ChildMotor).GetField("exhausted",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).GetValue(child),"limited sprint");
                session.Back();Check(Time.timeScale==0,"pause");session.Back();Check(Time.timeScale==1,"resume");
                session.Reload(true);yield return null;yield return null;
            }
        }
        Warp(4.82f,0,7.54f);
        foreach(string name in new[]{"Refrigerator","Wall cabinet","Utensil drawer"}){
            Warp(name=="Refrigerator"?4.82f:3.39f,0,7.54f);
            var door=Door(name);door.Use(hand,false);yield return Wait(1);Check(door.IsOpen,name);
            door.Use(hand,true);yield return Wait(2.5f);Check(door.IsClosed,name+" careful close");
        }
        foreach(var name in new[]{"cereal","remote","cup"}){
            var prop=GameObject.Find(name).GetComponent<CarryItem>();
            var point=prop.transform.position;hand.Take(prop);Check(hand.Held==prop,"take "+name);
            hand.Stow(point);Check(!hand.Held,"release "+name);
        }
        Debug.Log("M2 DONE "+!failed);EditorApplication.ExitPlaymode();
    }
}
#endif
