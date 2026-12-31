using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using System.Collections;
[DefaultExecutionOrder(-500)]
public class MissionTrial:MonoBehaviour {
    ChildMotor child=>FindAnyObjectByType<ChildMotor>();
    MissionSession s=>FindAnyObjectByType<MissionSession>();
    DadBrain dad=>FindAnyObjectByType<DadBrain>();
    Hand hand=>FindAnyObjectByType<Hand>();
    bool failed;
    float timeout;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init(){
        if(!Application.isEditor && Debug.isDebugBuild && (System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-verifyMission")>=0 || System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-verifyOrbit")>=0) && !FindAnyObjectByType<MissionTrial>()){
            Application.runInBackground=true;
            var obj=new GameObject("Trial");DontDestroyOnLoad(obj);obj.AddComponent<MissionTrial>().OrbitOnly=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-verifyOrbit")>=0;
        }
    }
    void Update(){
        if(keyboard!=null) InputSystem.Update();
        if(timeout>0 && Time.realtimeSinceStartup>timeout)End(false);
    }
    void End(bool ok){
        Debug.Log("M4 DONE "+ok);
#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit(ok?0:2);
#endif
    }
    InputSettings.UpdateMode priorUpdate;
    InputSettings.BackgroundBehavior priorBackground;
#if UNITY_EDITOR
    InputSettings.EditorInputBehaviorInPlayMode priorEditor;
#endif
    bool configured;
    void OnEnable()=>Application.logMessageReceived+=Error;
    void Error(string message,string stack,LogType type)
    {
        if(type is LogType.Error or LogType.Exception or LogType.Assert)failed=true;
    }
    void OnDisable(){
        Application.logMessageReceived-=Error;
        Time.captureDeltaTime=0;
        UnityEngine.Rendering.OnDemandRendering.renderFrameInterval=1;
        if(!configured) return;
        configured=false;
        if(keyboard!=null && keyboard.added)InputSystem.RemoveDevice(keyboard);
        if(mouse!=null && mouse.added)InputSystem.RemoveDevice(mouse);
        var config=InputSystem.settings;
        config.updateMode=priorUpdate;
        config.backgroundBehavior=priorBackground;
#if UNITY_EDITOR
        config.editorInputBehaviorInPlayMode=priorEditor;
#endif
    }
    void Check(bool ok,string label){ failed|=!ok; Debug.Log("M4 "+(ok?"PASS ":"FAIL ")+label); }
    IEnumerator Wait(float t){while(t>0){yield return null;t-=Time.captureDeltaTime;}}
    IEnumerator Shot(string name){
        int prior=UnityEngine.Rendering.OnDemandRendering.renderFrameInterval;
        UnityEngine.Rendering.OnDemandRendering.renderFrameInterval=1;
        var cam=Camera.main;var rt=RenderTexture.GetTemporary(1280,720,24);
        cam.targetTexture=rt;yield return null;yield return null;yield return null;
        var prev=RenderTexture.active;RenderTexture.active=rt;
        var tex=new Texture2D(1280,720,TextureFormat.RGB24,false);
        tex.ReadPixels(new Rect(0,0,1280,720),0,0);tex.Apply();
        System.IO.File.WriteAllBytes(System.IO.Path.Combine(Application.isEditor?"Logs/Stabilization":Application.persistentDataPath,name+".png"),tex.EncodeToPNG());Destroy(tex);
        RenderTexture.active=prev;cam.targetTexture=null;RenderTexture.ReleaseTemporary(rt);UnityEngine.Rendering.OnDemandRendering.renderFrameInterval=prior;
        yield return null;
    }
    IEnumerator Click(string name){
        var rt=GameObject.Find(name).GetComponent<RectTransform>();
        foreach(var face in FindObjectsByType<UnityEngine.UI.Image>())
            if(face.name==name && face.rectTransform.anchoredPosition.y>rt.anchoredPosition.y)rt=face.rectTransform;
        var p=RectTransformUtility.WorldToScreenPoint(Camera.main,rt.TransformPoint(rt.rect.center));
        InputSystem.QueueStateEvent(mouse,new MouseState{position=p}.WithButton(MouseButton.Left,true));
        yield return null;InputSystem.QueueStateEvent(mouse,new MouseState{position=p});yield return null;
    }
    UnityEngine.InputSystem.Keyboard keyboard;
    UnityEngine.InputSystem.Mouse mouse;
    void Keys(params UnityEngine.InputSystem.Key[] keys)
    {
        UnityEngine.InputSystem.InputSystem.QueueStateEvent(keyboard,new UnityEngine.InputSystem.LowLevel.KeyboardState(keys));
    }
    IEnumerator Point(Vector3 target)
    {
        for(int i=0;i<4;i++)
        {
            var angle=Quaternion.LookRotation(target-child.Eyes.position).eulerAngles;
            var now=child.Eyes.rotation.eulerAngles;
            var delta=new Vector2(Mathf.DeltaAngle(now.y,angle.y),-Mathf.DeltaAngle(now.x,angle.x))/child.Sensitivity;
            if(delta.magnitude<1)break;
            UnityEngine.InputSystem.InputSystem.QueueDeltaStateEvent(mouse.delta,delta);
            yield return null;
        }
    }
    IEnumerator Travel(float x,float z,bool quiet=false)
    {
        var target=new Vector3(x,0,z);
        float until=Time.time+9;
        while(Time.time<until && s.Active){
            Vector3 error=target-child.transform.position;
            error.y=0;
            if(error.magnitude<.11f) break;
            yield return Point(child.Eyes.position+error);
            if(quiet) Keys(Key.W,Key.LeftCtrl);else Keys(Key.W);
            yield return null;
        }
        Keys();
        yield return Wait(.14f);
        Vector3 gap=target-child.transform.position;
        gap.y=0;
        Check(gap.magnitude<.26f,"input walk "+target+" actual "+child.transform.position);
    }
    IEnumerator Tap(Key key){
        Keys(key);yield return null;Keys();yield return null;
    }

    IEnumerator Use(Vector3 p,Key key=Key.E,float delay=.28f){
        yield return Point(p);yield return null;
        Debug.Log("M4 use "+key+" "+p+" "+hand.Prompt+" "+child.transform.position+" "+dad.State);
        yield return Tap(key);yield return Wait(delay);
    }
    Vector3 Item(string name)=>GameObject.Find(name).transform.position;
    Vector3 Leaf(string name)=>GameObject.Find("Interactables/"+name).GetComponent<MovingPanel>().Leaf.bounds.center;
    IEnumerator Trip(bool loud){
        yield return Wait(.4f);
        var bed=new Vector3(9.1f,3.38f,7.86f);
        yield return Use(bed);
        Check(child.Hideout && child.Hideout.Sleeping && s.Active,"premature sleep");
        yield return Tap(Key.E);
        yield return Travel(8.16f,6.24f);
        yield return Point(new Vector3(6.95f,3.98f,6.24f));
        yield return Tap(Key.F);
        yield return Wait(2.3f);

        yield return Travel(6.31f,6.21f);
        yield return Travel(6.31f,6.91f);
        yield return Travel(4.99f,6.91f);
        yield return Travel(4.99f,1.03f,true);
        yield return Travel(3.57f,1.03f);
        yield return Travel(3.57f,5.39f,true);
        yield return Travel(2.91f,5.44f);
        Check(child.transform.position.y<.15f,"input stealth route");

        yield return Point(Item("cookies"));yield return Shot("Cookies");
        yield return Use(Item("cookies"),loud?Key.E:Key.F,1.45f);
        Check(s.Snacks.Count==6 && s.Snacks.Open,"six cookies");
        if(!loud){
            yield return Use(Item("cookies"),Key.F,1.45f);
            yield return Use(Item("cookies"),Key.F,1.45f);
            Check(s.Snacks.Open && s.Snacks.Count==6,"reopen without duplication");
            yield return Use(Item("cookies"),Key.F,1.45f);
        }
        yield return Travel(3.94f,5.43f);
        yield return Travel(3.94f,7.68f);
        yield return Travel(3.45f,7.78f);
        if(loud){
            yield return Travel(1.02f,7.97f);
            yield return Use(new(.61f,1.12f,8.94f));
            yield return Shot("Timer");
            yield return Travel(6.23f,7.43f);
            yield return Travel(6.28f,5.57f);
            yield return Travel(7.94f,5.77f);
            yield return Travel(7.93f,6.13f);
            yield return Use(new(7.93f,.745f,6.49f));
            Check(child.Hideout,"hide under table");
            yield return Wait(7);
            Check(s.Run.Wakes==1,"alarm wake");
            yield return Shot("Hide");
            for(int i=0;i<70 && dad.State!=DadState.Sleeping && s.Active;i++) yield return Wait(1);
            Check(s.Active && dad.State==DadState.Sleeping,"recover");
            yield return Tap(Key.E);
            yield return Travel(7.93f,5.68f);
            yield return Travel(6.23f,5.6f);
            yield return Travel(6.23f,7.43f);
            yield return Travel(3.45f,7.78f);
        }
        yield return Use(new(3.25f,1.75f,9.07f),Key.F,2.3f);
        yield return Point(Item("glass"));yield return Shot("Glass");
        yield return Use(Item("glass"));
        Check(s.Snacks.HasGlass,"glass");
        yield return Use(Leaf("Wall cabinet"),Key.F,2.3f);
        yield return Use(new(2.78f,1.015f,6.62f));
        Check(!hand.Held,"place glass "+Item("glass"));
        yield return Travel(4.88f,7.62f);
        yield return Use(new(4.87f,1,8.66f),Key.F,2.3f);
        yield return Shot("Fridge");
        yield return Use(Item("milk carton"));
        Check(hand.Held && hand.Held.name=="milk carton","milk carton");
        yield return Travel(4.88f,7.41f);
        yield return Travel(3.18f,7.44f);
        yield return Use(Item("glass"),Key.E,.67f);
        yield return Shot("Pour");
        yield return Wait(1);
        Check(s.Snacks.Filled,"pour");
        yield return Travel(4.88f,7.42f);
        yield return Travel(4.9f,7.69f);
        yield return Use(new(4.87f,1.04f,9.25f));
        Check(!hand.Held,"return carton");
        yield return Use(Leaf("Refrigerator"),Key.F,2.3f);
        yield return Travel(3.18f,7.66f);
        yield return Use(Item("glass"));
        Check(s.Snacks.Ready,"snacks ready");
        yield return Travel(3.94f,7.49f);
        yield return Travel(3.94f,5.39f);
        yield return Travel(3.56f,5.39f);
        yield return Travel(3.56f,.98f,true);
        yield return Travel(4.97f,.98f);
        yield return Travel(4.97f,6.9f,true);
        yield return Travel(6.32f,6.9f);
        yield return Travel(6.32f,6.19f);
        yield return Travel(8.18f,6.19f);
        yield return Travel(8.02f,7.72f);

        yield return Use(bed);
        var r=s.Run;
        Check(r.Success && r.Done[0] && r.Done[1] && r.Done[2],"complete "+r.Seconds+" noise "+r.Noise+" wakes "+r.Wakes+" detections "+r.Detections+" evidence "+r.Evidence+" score "+r.Score+" "+r.Grade);
        Check(loud?r.Wakes>0 && !r.Clean:r.Clean && r.Wakes==0 && r.PersonalBest && r.Grade=="S","route");
        yield return Shot(loud?"Recovery":"Complete");
    }
#if UNITY_EDITOR
    public bool HandlingOnly {get;set;}
    IEnumerator Handling()
    {
        yield return Tap(Key.Enter);
        yield return Tap(Key.Enter);
        yield return Tap(Key.Enter);
        yield return Wait(.33f);
        yield return Travel(8.16f,6.24f);
        yield return Point(new Vector3(6.95f,3.98f,6.24f));
        yield return Tap(Key.F);
        yield return Wait(2.3f);
        Check(GameObject.Find("Interactables/Child bedroom").GetComponent<MovingPanel>().IsOpen,"input careful door");
        if(!GameObject.Find("Interactables/Child bedroom").GetComponent<MovingPanel>().IsOpen)yield break;
        yield return Travel(6.31f,6.21f);
        yield return Travel(6.31f,6.91f);
        yield return Travel(4.99f,6.91f);
        yield return Travel(4.99f,1.03f,true);
        yield return Travel(3.57f,1.03f);
        yield return Travel(3.57f,5.39f,true);
        yield return Travel(2.91f,5.44f);
        Check(dad.State==DadState.Sleeping && child.transform.position.y<.15f,"input stealth route");
        var package=GameObject.Find("cookies");
        yield return Point(package.transform.position);
        yield return Tap(Key.G);
        Check(package.GetComponent<Rigidbody>().isKinematic,"input grab");
        yield return Point(new Vector3(2.46f,1.015f,6.31f));
        yield return Tap(Key.E);yield return Wait(.32f);
        Check(!package.GetComponent<Rigidbody>().isKinematic && package.transform.position.x<2.7f,"input place");
        yield return Travel(3.56f,5.39f);
        yield return Travel(3.56f,.98f,true);
        yield return Travel(4.97f,.98f);
        yield return Travel(4.97f,6.9f,true);
        yield return Travel(6.32f,6.9f);
        yield return Travel(6.32f,6.19f);
        yield return Travel(8.18f,6.19f);
        yield return Travel(8.02f,7.72f);
        yield return Point(new Vector3(9.1f,3.38f,7.86f));
        yield return Tap(Key.E);
        Check(child.Hideout && child.Hideout.Sleeping && s.Active,"input back to bed");
        yield return Tap(Key.E);
        yield return Tap(Key.Escape);
        Check(Time.timeScale==0,"input pause");
        yield return Tap(Key.Escape);
        Check(Time.timeScale>0 && !child.Hideout,"input resume and leave");
    }

#endif
    public bool OrbitOnly {get;set;}
    bool measuring;
#if UNITY_EDITOR
    int captured;
    void Clip()
    {
        var cam=Camera.main;
        var rt=RenderTexture.GetTemporary(640,360,24);
        var old=RenderTexture.active;
        UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(cam,
            new UnityEngine.Rendering.RenderPipeline.StandardRequest{destination=rt});
        RenderTexture.active=rt;
        var frame=new Texture2D(640,360,TextureFormat.RGB24,false);
        frame.ReadPixels(new Rect(0,0,640,360),0,0);frame.Apply();
        System.IO.Directory.CreateDirectory("Logs/6A/film");
        System.IO.File.WriteAllBytes("Logs/6A/film/"+(captured++).ToString("D4")+".jpg",frame.EncodeToJPG(85));
        Destroy(frame);RenderTexture.active=old;RenderTexture.ReleaseTemporary(rt);
    }
#endif
    RenderTexture benchmark;
    Camera observing;
    double previous;
    System.Collections.Generic.List<double> intervals = new();
    void Measure()
    {
        if(Application.isEditor)return;
        observing=Camera.main;
        benchmark=new RenderTexture(1280,720,24);
        benchmark.Create();
        observing.enabled=false;
        observing.targetTexture=benchmark;
        measuring=true;
        previous=0;
    }
    void LateUpdate()
    {
        if(!measuring)return;
        double now=Time.realtimeSinceStartupAsDouble;
        if(previous>0)intervals.Add((now-previous)*1000);
        previous=now;
        UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(observing,
            new UnityEngine.Rendering.RenderPipeline.StandardRequest{destination=benchmark});
    }
    void Report(string label)
    {
        if(!measuring)return;
        measuring=false;observing.targetTexture=null;observing.enabled=true;
        benchmark.Release();Destroy(benchmark);
        intervals.Sort();
        double sum=0;
        foreach(var x in intervals)sum+=x;
        int n=intervals.Count;
        Check(n>40,$"{label} n={n} fps={1000*n/sum:F2} mean={sum/n:F2} median={intervals[n/2]:F2} p95={intervals[(int)(n*.95)]:F2} max={intervals[n-1]:F2}");
        intervals.Clear();
    }
    IEnumerator Den(bool first)
    {
        if(first)Measure();
        yield return Travel(8.16f,6.24f);
        yield return Use(new(6.95f,3.98f,6.24f),Key.F,2.3f);
        yield return Travel(6.31f,6.21f);
        yield return Travel(6.31f,6.91f);
        yield return Travel(4.99f,6.91f);
        yield return Travel(4.99f,1.03f,true);
        yield return Travel(7.69f,1.01f);
        yield return Travel(7.69f,2.23f);
        if(first)Report("house");
        if(failed)yield break;
        var pad=new Vector3(8.31f,.48f,2.417f);
        yield return Point(pad);
        if(first)yield return Shot("Controller");
        yield return Use(pad);
        Check(s.Station.HasPad,"controller "+hand.Prompt);
        var tv=new Vector3(9.1f,1.03f,2.2f);
        yield return Use(tv);
        yield return Use(tv,Key.F);
        Check(s.Station.TV && s.Station.Power,"both on "+hand.Prompt);
        if(first)yield return Shot("OrbitTitle");
        yield return Use(tv);
        Check(s.Station.Focused,"play CRT "+hand.Prompt);
    }
    IEnumerator OrbitRoute()
    {
        string first=s.BestKey;
        int saved=PlayerPrefs.GetInt(first+".score",-1);
        Check(saved>=0,"existing quiet win");
        yield return Tap(Key.Escape);yield return Tap(Key.M);yield return Wait(.7f);
        yield return Click("PLAY");yield return Shot("Select");
        Check(s.Unlocked,"night 2 unlocked");
        yield return Click("02    JUST ONE MORE LEVEL");yield return Shot("OrbitBrief");
        Check(s.Arcade && s.Page==MissionPage.Briefing,"night 2 briefing");
        yield return Tap(Key.Enter);yield return Wait(.45f);
        var bed=new Vector3(9.1f,3.38f,7.86f);
        yield return Use(bed);
        Check(child.Hideout && s.Active,"cannot sleep to skip");
        yield return Tap(Key.E);
        yield return Den(true);
        if(failed)yield break;
        var station=s.Station;
        var game=station.Game;
        yield return Wait(13);
        Check(game.Lost && !station.Ready,"game over");
        yield return Shot("Lost");
        yield return Tap(Key.Space);
        Check(!game.Lost,"retry");
        float began=Time.time;
        bool shot=false;
        while(s.Active && !game.Lost && !game.Won && Time.time-began<118)
        {
            float delta=game.Active ? game.Enemy-game.Ship : Mathf.Clamp(game.LastX+(game.LastX>80?-30:30),10,150)-game.Ship;
            if(delta>3)Keys(Key.D,Key.Space);
            else if(delta< -3)Keys(Key.A,Key.Space);
            else Keys(Key.Space);
            yield return null;
#if UNITY_EDITOR
            if(Time.time-began<9 && Time.frameCount%2==0)Clip();
#endif
            if(!shot && game.Score>=700 && game.Active)
            {
                shot=true;
                yield return Shot("Orbit");
                Measure();
            }
        }
        Keys();yield return null;
        Report("arcade");
        Check(game.Won && s.Run.Wakes==0 && !station.Ready,"legitimate high score "+game.Score+" seconds="+(Time.time-began));
        if(failed)yield break;
        yield return Shot("Record");
        yield return Tap(Key.Escape);
        Check(!station.Focused && s.Active && Time.timeScale==1,"immediate escape");
        var tv=new Vector3(9.1f,1.03f,2.2f);
        yield return Use(tv,Key.F);
        Check(!station.Ready && station.Evidence==1,"one on");
        yield return Use(tv);
        Check(station.Ready && station.Evidence==0,"all off");
        yield return Travel(7.69f,1.01f);
        yield return Travel(4.97f,.98f);
        yield return Travel(4.97f,6.9f,true);
        yield return Travel(6.32f,6.9f);
        yield return Travel(6.32f,6.19f);
        yield return Travel(8.18f,6.19f);
        yield return Travel(8.02f,7.72f);
        yield return Use(bed);
        var run=s.Run;
        Check(run.Success && run.Done[3] && run.Wakes==0,"night 2 win "+run.Score+" "+run.Grade+" seconds="+run.Seconds);
        yield return Shot("OrbitWin");
        if(failed)yield break;
        string second=s.BestKey;
        yield return Tap(Key.R);yield return Wait(.8f);
        Check(s.Arcade && !s.Station.HasPad && !s.Station.TV && s.Run.ArcadeBest==0,"night 2 retry");
        Check(first!=second && PlayerPrefs.GetInt(first+".score")==saved && PlayerPrefs.GetInt(second+".arcade")==3600 && PlayerPrefs.HasKey(second+".fastest"),"independent records");
        yield return Den(false);
        if(failed)yield break;
        yield return Tap(Key.V);yield return Tap(Key.V);
        Check(s.Station.Volume==3,"high volume");
        for(int i=0;i<28 && dad.State!=DadState.Investigating;i++)yield return Wait(1);
        Check(s.Station.Focused && dad.State==DadState.Investigating,"investigating during arcade "+dad.State+" "+dad.Awareness);
        yield return Shot("Alert");
        for(int i=0;i<48 && s.Active;i++)yield return Wait(1);
        Check(s.Run.Ended && !s.Run.Success && s.Run.Evidence==2,"caught at TV "+dad.State+" "+dad.transform.position);
        if(!failed)
        {
            yield return WaitRealtime(2);
            yield return Shot("OrbitGrounded");
            yield return Tap(Key.M);yield return Wait(.8f);
            Check(s.Page==MissionPage.Menu && s.Unlocked && PlayerPrefs.GetInt(second+".score")==run.Score,"menu and records after loss");
        }
    }

    IEnumerator WaitRealtime(float t){while(t>0){yield return null;t-=Time.unscaledDeltaTime;}}
    IEnumerator Start(){
        timeout=Time.realtimeSinceStartup+1100;Time.captureDeltaTime=.04f;
        if(Application.isEditor)UnityEngine.Rendering.OnDemandRendering.renderFrameInterval=6;
        yield return null;yield return null;
        Check(GameObject.Find("PLAY") && s.Page==MissionPage.Menu,"menu rendered before virtual input");
        // Keep the native settings object alive across Play Mode with domain reload disabled.
        var config=InputSystem.settings;
        priorUpdate=config.updateMode;
        priorBackground=config.backgroundBehavior;
#if UNITY_EDITOR
        priorEditor=config.editorInputBehaviorInPlayMode;
#endif
        configured=true;
        config.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
#if UNITY_EDITOR
        config.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
#endif
        config.updateMode=InputSettings.UpdateMode.ProcessEventsManually;
        keyboard=InputSystem.AddDevice<Keyboard>();mouse=InputSystem.AddDevice<Mouse>();
        keyboard.MakeCurrent();mouse.MakeCurrent();
        yield return Wait(.6f);
#if UNITY_EDITOR
        if(HandlingOnly){yield return Handling(); End(!failed);yield break;}
#endif
        PlayerPrefs.DeleteKey(s.BestKey+".score");PlayerPrefs.DeleteKey(s.BestKey+".time");
        Check(s.Page==MissionPage.Menu,"menu");
        yield return Shot("Menu");
        yield return Click("SETTINGS");
        Check(s.Page==MissionPage.Settings,"settings");
        var opts=s.GetComponent<NightSettings>();
        var sensitivity=opts.Sensitivity;
        float master=opts.Master, fx=opts.Effects, music=opts.Music;
        opts.Adjust(4,-1);
        Check(opts.Music<music && opts.Effects==fx && AudioListener.volume==master,"music independent");
        opts.Adjust(4,1);opts.Adjust(2,-1);
        Check(opts.Effects<fx && Mathf.Approximately(opts.Music,music) && AudioListener.volume==master,"effects independent");
        opts.Adjust(2,1);
        yield return Shot("Audio");
        yield return Click("+");
        Check(opts.Sensitivity>sensitivity,"adjust sensitivity");
        yield return Click("-");
        yield return Tap(Key.Escape);
        Check(Mathf.Approximately(PlayerPrefs.GetFloat(NightSettings.Key+".music"),music) &&
            Mathf.Approximately(PlayerPrefs.GetFloat(NightSettings.Key+".effects"),fx),"saved mix");
        Check(Mathf.Abs(PlayerPrefs.GetFloat(NightSettings.Key+".look")-sensitivity)<.0001f,"saved settings");
        yield return Tap(Key.Enter);
        Check(s.Page==MissionPage.Selection && !s.Unlocked,"locked mission list");
        yield return Tap(Key.Digit2);
        Check(s.Page==MissionPage.Selection,"lock enforced");
        yield return Tap(Key.Enter);yield return Shot("Brief");
        Check(s.Page==MissionPage.Briefing,"brief");
        yield return Tap(Key.Enter);yield return Wait(.4f);
        yield return Shot("Bedroom");
        yield return Tap(Key.F3);
        var debug=typeof(PrototypeHUD).GetField("debug",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance);
        Check((bool)debug.GetValue(s.GetComponent<PrototypeHUD>()),"F3 on");
        yield return Tap(Key.F3);
        Check(!(bool)debug.GetValue(s.GetComponent<PrototypeHUD>()),"F3 off");yield return Tap(Key.Escape);
        float paused=s.Run.Seconds;yield return Wait(.4f);
        Check(s.Page==MissionPage.Paused && paused==s.Run.Seconds,"pause");
        yield return Tap(Key.Escape);
        yield return Trip(false);
        if(failed){End(false);yield break;}
        var score=s.Run.Score;
        yield return Tap(Key.R);yield return Wait(.65f);
        Check(s.Active && s.Run.Seconds<3 && s.Run.Wakes==0 && s.Run.Noise==0 && !s.Snacks.Ready && PlayerPrefs.GetInt(s.BestKey+".score")==score,"clean retry and best retained");
        var def=s.Definition;
        Check(def.Rank(95)=="S" && def.Rank(94)=="A" && def.Rank(80)=="A" && def.Rank(65)=="B" && def.Rank(45)=="C" && def.Rank(44)=="D","grade boundaries");
        var test=new MissionRun(3);
        test.Observe(DadState.Searching,DadState.Pursuing);
        test.Observe(DadState.Pursuing,DadState.Pursuing);
        test.Observe(DadState.Pursuing,DadState.Searching);
        test.Seconds=1200;test.Noise=1600;
        test.Finish(def,true,1,s.BestKey);
        Check(test.Detections==1 && test.CloseCalls==1 && test.Score==50 && !test.PersonalBest,"escape counted once and caps, weaker score rejected");
        if(OrbitOnly){yield return OrbitRoute();End(!failed);yield break;}
        if(!Application.isEditor){End(!failed);yield break;}
        yield return Trip(true);
        if(failed){End(false);yield break;}
        yield return Tap(Key.R);yield return Wait(.65f);
        yield return Travel(8.16f,6.24f);
        yield return Use(new(6.95f,3.98f,6.24f),Key.F,2.3f);
        yield return Travel(6.31f,6.21f);
        yield return Travel(6.31f,6.91f);
        yield return Travel(4.99f,6.91f);
        yield return Travel(4.99f,1.03f,true);
        yield return Travel(3.57f,1.03f);
        yield return Travel(3.94f,5.39f,true);
        yield return Travel(3.94f,7.68f);
        yield return Travel(1.02f,7.97f);
        yield return Use(new(.61f,1.12f,8.94f));
        yield return Travel(2.55f,7.6f);
        for(int i=0;i<48 && s.Active;i++)yield return Wait(1);
        Check(!s.Active && s.Run.Grade=="F" && s.Run.Detections==1 && s.Run.CloseCalls==0 && !s.Run.Success,"caught");
        yield return Shot("Grounded");
        yield return Tap(Key.M);yield return Wait(.75f);
        Check(s.Page==MissionPage.Menu && PlayerPrefs.GetInt(s.BestKey+".score")==score,"menu and best");
        yield return Click("PLAY");yield return Click("01    OPERATION MIDNIGHT SNACK");yield return Click("BEGIN MISSION");yield return Wait(.4f);
        Check(s.Active && !s.Run.Ended && s.Run.Detections==0 && s.Snacks.Count==0,"replay after catch");
        End(!failed);
    }
}
