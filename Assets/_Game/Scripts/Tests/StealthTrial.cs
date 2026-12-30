#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEngine.AI;
using System.Collections;
using System.Linq;
using System;

public class StealthTrial:MonoBehaviour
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
        if(timeout>0 && Time.realtimeSinceStartup>timeout){Debug.LogError("M3 timeout"); EditorApplication.ExitPlaymode();}
        if(!dad) return;
        string state=dad.State+" "+dad.Route.Status;
        if(last!=state)Debug.Log("TRACE "+state+" "+dad.transform.position+" -> "+dad.Route.Destination+" alert="+dad.Awareness+" t="+Time.time);
        last=state;
    }
    void Check(bool ok,string label)
    {
        Debug.Log("M3 "+(ok?"PASS ":"FAIL ")+label);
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
    IEnumerator Start()
    {
        DontDestroyOnLoad(gameObject);
        timeout=Time.realtimeSinceStartup+1000;
        yield return null;
        var session=FindAnyObjectByType<MissionSession>();session.Brief();session.Begin();Time.captureDeltaTime=.025f;UnityEngine.Rendering.OnDemandRendering.renderFrameInterval=10;
        Attach();
        yield return Wait(.35f);
        Check(dad.State==DadState.Sleeping && dad.Awareness==0,"asleep beside bedroom");
        foreach(var target in new[]{new Vector3(2,2.8f,6.37f),new(5,2.8f,6.92f),new(8,2.8f,7.62f),new(1.85f,2.8f,3.16f),new(8,2.8f,3.15f),new(4.97f,0,1.11f),new(3.53f,0,5.48f),new(7.48f,0,2),new(6.26f,0,7.25f),new(-1.5f,0,3.3f)})
            Check(dad.Route.Plan(target) && Vector3.Distance(target,dad.Route.Destination)<.5f,"reachable "+target+" -> "+dad.Route.Destination);
        dad.Route.Stop();
        var foot=child.GetComponent<Footing>();
        Check(foot.MaterialAt(new(8,2.8f,6))==NoiseKind.Carpet && foot.MaterialAt(new(3.5f,0,2))==NoiseKind.Hardwood &&
            foot.MaterialAt(new(3.5f,0,6))==NoiseKind.Tile && foot.MaterialAt(new(-1,0,2))==NoiseKind.Concrete &&
            foot.MaterialAt(new(4.96f,1,3.35f))==NoiseKind.Stairs,"surfaces");
        var near=new NoiseEvent(new(2,3.5f,6),NoiseKind.Slam,child.gameObject,80,0);
        Check(bus.Received(near,new(2,3.5f,7))>bus.Received(near,new(2,3.5f,8.5f)),"distance");
        Check(bus.Received(near,new(2,3.5f,8.5f))>bus.Received(near,new(2,1,6)),"floor");
        Check(bus.Received(near,new(2,3.5f,8))>bus.Received(near,new(2,3.5f,4)),"wall");
        float shut=bus.Received(near,new(4,3.5f,6));
        Door("Dad bedroom").AdmitDad(hand.Sounds);
        yield return Wait(.9f);
        Check(bus.Received(near,new(4,3.5f,6))>shut,"closed door");
        Door("Dad bedroom").CloseForDad();
        yield return Wait(2.3f);
        Warp(8,2.8f,7.74f);
        Aim(new(9.1f,3.38f,7.86f));
        Check(child.Hideout && child.Hideout.Sleeping,"pretend sleep "+hand.Prompt);
        var entry=child.Entrance;
        var obstruction=new GameObject("Exit test").AddComponent<BoxCollider>();
        obstruction.size=new Vector3(.11f,.12f,.11f);obstruction.transform.position=entry+Vector3.up*.16f;
        Physics.SyncTransforms();
        hand.Aim(true,false,false);
        Check(Vector3.Distance(entry,child.transform.position)>.25f,"blocked exit moved safely");
        Destroy(obstruction.gameObject);
        Check(!child.Hideout,"leave bed");
        Aim(new(8.65f,3.1f,7.82f));
        Check(child.Hideout && !child.Hideout.Sleeping,"under bed "+hand.Prompt);
        hand.Aim(true,false,false);
        Warp(6.03f,0,2.7f);Aim(new(6.58f,.9f,2.7f));
        Check(child.Hideout,"behind couch "+hand.Prompt);
        hand.Aim(true,false,false);
        Warp(7.93f,0,6.13f);Aim(new(7.93f,.745f,6.49f));
        Check(child.Hideout,"under dining table "+hand.Prompt);
        hand.Aim(true,false,false);
        Door("Linen closet").AdmitDad(hand.Sounds);yield return Wait(.86f);
        Warp(5.21f,2.8f,8.35f);Aim(new(5.2f,3.85f,9.25f));
        Check(child.Hideout,"linen "+hand.Prompt);
        hand.Aim(true,false,false);
        Check(!child.Hideout,"leave linen");
        Warp(3.53f,0,1);
        for(int i=0;i<93;i++)child.Tick(Vector2.up,Vector2.zero,true,false,.016f);
        Check(dad.Awareness<2 && child.transform.position.z>2.2f,"quiet crouch");
        Warp(4.97f,0,1.1f);
        int creaks=0;
        bus.Emitted+=e=>{if(e.Kind==NoiseKind.Creak)creaks++;};
        for(int i=0;i<184;i++)child.Tick(Vector2.up,Vector2.zero,false,false,.016f);
        Check(child.transform.position.y>2.75f && creaks==3,"stairs up creaks "+creaks);
        for(int i=0;i<190;i++)child.Tick(Vector2.down,Vector2.zero,false,false,.016f);
        Check(child.transform.position.y<.15f && creaks==3,"stairs down cooldown");
        Debug.Log("ALERT "+dad.Awareness);
        Warp(8,2.8f,7.74f);
        Aim(new(9.1f,3.38f,7.86f));
        float old=dad.Awareness;
        yield return Wait(5);
        Check(dad.Awareness<old,"decay");
        yield return Wait(11);
        Check(dad.State==DadState.Sleeping,"recovered");
        int pulses=0;bus.Emitted+=e=>pulses++;
        bus.Foot(child.transform.position,NoiseKind.Tile,true,false,gameObject);var low=bus.Last.Intensity;
        bus.Foot(child.transform.position,NoiseKind.Tile,false,false,gameObject);
        Check(pulses==1,"deduplicated");
        bus.Foot(child.transform.position,NoiseKind.Carpet,false,true,gameObject);
        Check(low<bus.Level(NoiseKind.Tile) && bus.Last.Intensity>bus.Level(NoiseKind.Carpet),"gait strengths");
        yield return Wait(12);
        Check(dad.State==DadState.Sleeping,"quiet before alarm");
        int starts=0, alarms=0;
        bus.Emitted += e => { if(e.Kind==NoiseKind.Microwave) starts++; if(e.Kind==NoiseKind.Alarm) alarms++; };
        Warp(1.02f,0,8.04f);
        Aim(new(.61f,1.12f,8.94f));
        Check(bus.Last.Kind==NoiseKind.Microwave,"microwave "+hand.Prompt);
        Warp(8,2.8f,7.74f);Aim(new(9.1f,3.38f,7.86f));
        yield return Until(DadState.Stirring,6);
        Check(bus.Last.Kind==NoiseKind.Alarm && starts==1 && alarms==1,"alarm fired once");
        yield return Until(DadState.Suspicious,3);
        yield return Until(DadState.GettingUp,4);
        yield return Until(DadState.Investigating,4);
        Check(dad.Target.y<.2f && dad.Target.x<1.6f,"remembers alarm");
        yield return Wait(1.65f);
        Check(Door("Dad bedroom").IsOpen,"Dad opens his door");
        float deadline=Time.time+12;
        while(dad.transform.position.y>1.9f && Time.time<deadline && !hud.Failed)yield return null;
        yield return Until(DadState.Searching,25);
        Check(dad.transform.position.y<.3f && dad.transform.position.z>6,"investigates kitchen "+dad.transform.position);
        yield return Until(DadState.ReturningToBed,12);
        yield return Until(DadState.Sleeping,32);
        Check(child.Hideout && !hud.Failed,"safe recovery");
        hand.Aim(true,false,false);
        Warp(2.88f,0,5.5f);
        var cookie=GameObject.Find("cookies").GetComponent<CarryItem>();
        Aim(cookie.transform.position);
        Check(bus.Last.Kind==NoiseKind.Wrapper,"wrapper");
        yield return Wait(.42f);
        Aim(cookie.transform.position,false);
        hand.Take(cookie);
        child.Eyes.forward=Vector3.right;
        hand.Aim(false,false,true);
        yield return Wait(.93f);
        Check(bus.Last.Kind==NoiseKind.Drop,"drop "+bus.Last.Kind);
        bus.Emit(NoiseKind.Alarm,gameObject,new(2,3,6.25f));
        yield return Until(DadState.Investigating,10);
        Warp(1.31f,2.8f,6.17f);
        dad.transform.rotation=Quaternion.LookRotation(Vector3.ProjectOnPlane(child.transform.position-dad.transform.position,Vector3.up));
        Check(dad.Visible(out _),"visible");
        Warp(1.31f,2.8f,4.1f);
        Check(!dad.Visible(out _),"occluded");
        var prior=dad.transform.position;var rotation=dad.transform.rotation;
        Warp(6.1f,0,2.72f);
        dad.transform.SetPositionAndRotation(new(7.95f,.02f,2.72f),Quaternion.LookRotation(Vector3.left));
        Physics.SyncTransforms();
        Check(dad.Visible(out _),"standing over couch");
        for(int i=0;i<20;i++)child.Tick(Vector2.zero,Vector2.zero,true,false,.02f);
        Check(!dad.Visible(out _),"crouched behind couch");
        dad.transform.SetPositionAndRotation(prior,rotation);
        Warp(1.31f,2.8f,6.17f);
        yield return Until(DadState.Pursuing,4);
        Warp(8,2.8f,7.74f);
        yield return Wait(1.6f);
        Check(dad.State!=DadState.Pursuing && dad.Target.x<4,"escape and last seen");
        Warp(1.82f,2.8f,6.89f);
        dad.transform.SetPositionAndRotation(new(1.82f,2.84f,6.11f),Quaternion.identity);
        dad.Route.Stop();
        yield return Until(DadState.Caught,5);
        Check(hud.Failed,"caught");
        FindAnyObjectByType<MissionSession>().Reload(true);
        yield return null;yield return null;
        Attach();
        Check(!hud.Failed && dad.State==DadState.Sleeping && dad.Awareness==0 && !child.Hideout &&
            !Door("Dad bedroom").Opening && !bus.Last.Source && GameObject.Find("cookies").transform.position.y>1,"reset");
        var route=dad.Route;
        Warp(7.49f,2.8f,6.08f);
        dad.transform.position=new(6.32f,2.82f,6.15f);
        Physics.SyncTransforms();
        Check(route.Plan(new(8.16f,2.82f,6.48f)),"blocked plan");
        for(int i=0;i<220&&!route.Blocked;i++){route.Travel(1.48f,.05f);yield return null;}
        Check(route.Blocked,"jammed door timeout");
        Warp(1.02f,0,8.04f);
        route.Plan(new(8.16f,2.82f,6.48f));
        for(int i=0;i<250&&!route.Arrived;i++){route.Travel(1.48f,.024f);yield return null;}
        Check(!route.Blocked && route.Arrived,"doorway recovered");
        route.Plan(new(7.67f,.02f,2.66f));
        for(int i=0;i<600&&!route.Arrived;i++){route.Travel(3.5f,.024f);yield return null;}
        Check(!route.Blocked && route.Arrived,"walk to living room");
        foreach(var name in new[]{"Refrigerator","Wall cabinet","Utensil drawer"}){
            var panel=Door(name);panel.Use(hand,true);
            Check(bus.Last.Source==panel.gameObject,name+" noise");
        }
        Aim(new(.61f,1.12f,8.94f));Aim(new(.61f,1.12f,8.94f));
        yield return Wait(5);Check(bus.Last.Kind!=NoiseKind.Alarm,"cancel alarm");
        FindAnyObjectByType<MissionSession>().Reload(true);yield return null;yield return null;Attach();
        Warp(8,2.8f,7.74f);
        var door=Door("Child bedroom");
        door.Use(hand,true);Check(bus.Last.Intensity<10,"careful door");
        yield return Wait(2.4f);door.Use(hand,false);yield return Wait(1);
        Check(bus.Last.Kind==NoiseKind.Slam,"slam");
        yield return Until(DadState.Investigating,10);
        dad.transform.SetPositionAndRotation(new(8.05f,2.82f,6.55f),Quaternion.identity);
        dad.Route.Stop();Physics.SyncTransforms();
        Aim(new(9.1f,3.38f,7.86f));
        Check(child.Hideout && dad.State==DadState.Pursuing,"witnessed bed entry");
        yield return Until(DadState.Caught,5);
        Check(hud.Failed,"caught in witnessed cover");
        Debug.Log("M3 DONE "+!failed);
        EditorApplication.ExitPlaymode();
    }
}
#endif
