#if DEVELOPMENT_BUILD || UNITY_EDITOR
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Rendering;
using System.Collections;
using System.Collections.Generic;

// Development player only. No fixture or alternate scene is loaded.
[DefaultExecutionOrder(-2000)]
public sealed class HouseBenchmark : MonoBehaviour
{
    Keyboard keyboard;
    Mouse mouse;
    ChildMotor child;
    DadBrain dad;
    MissionSession session;
    bool failed;
    Camera sceneCamera;
    RenderPipeline.StandardRequest request;
    int width=1280,height=720;

    // An inactive/minimized Windows swap chain can skip all camera draws.
    // Submit one URP camera stack per tick, even without a foreground window.
    void LateUpdate()
    {
        if(request!=null) RenderPipeline.SubmitRenderRequest(sceneCamera,request);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void StartTrial()
    {
        if(Application.isEditor || !Debug.isDebugBuild ||
           System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-nightBenchmark") < 0) return;
        Application.runInBackground = true;
        new GameObject("House timing").AddComponent<HouseBenchmark>();
    }
    void Update()
    {
        if(keyboard != null) InputSystem.Update();
    }
    IEnumerator Start()
    {
        Application.logMessageReceived += (message,stack,type) => {
            if(type is LogType.Exception or LogType.Error or LogType.Assert) failed = true;
        };
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = -1;
        yield return null;
        session = FindAnyObjectByType<MissionSession>();
        child = FindAnyObjectByType<ChildMotor>();
        dad = FindAnyObjectByType<DadBrain>();
        session.Brief();
        session.Begin();
        InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        InputSystem.settings.updateMode = InputSettings.UpdateMode.ProcessEventsManually;
        keyboard = InputSystem.AddDevice<Keyboard>();
        mouse = InputSystem.AddDevice<Mouse>();
        var cam = Camera.main;
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-nightHalf")>=0){width=640;height=360;}
        var target = new RenderTexture(width,height,24);
        target.Create();
        sceneCamera=cam;
        sceneCamera.enabled=false;
        request=new RenderPipeline.StandardRequest { destination=target };
        cam.targetTexture = target;
        Debug.Log($"NIGHT {SystemInfo.processorType} {SystemInfo.graphicsDeviceName} {SystemInfo.systemMemorySize}MB {QualitySettings.names[QualitySettings.GetQualityLevel()]} screen {Screen.width}x{Screen.height} target {target.width}x{target.height}");
        yield return new WaitForSecondsRealtime(2);
        yield return Walk("Bedroom",7.83f,2.84f,6.44f,22);
        yield return Walk("Hall",4.94f,2.84f,6.85f,90);
        yield return Walk("Kitchen",3.9f,.04f,5.72f,-24);
        yield return Walk("Living",7.71f,.04f,3.81f,147);
        yield return Walk("Stairs",4.97f,.04f,1.57f,0);
        yield return Walk("Investigation",4.04f,.04f,5.44f,170,true);
        Debug.Log("NIGHT DONE "+!failed);
        Application.Quit(failed?2:0);
    }

    IEnumerator Walk(string label,float x,float y,float z,float yaw,bool alarm=false)
    {
        var body = child.GetComponent<CharacterController>();
        body.enabled = false;
        child.transform.SetPositionAndRotation(new Vector3(x,y,z),Quaternion.Euler(0,yaw,0));
        body.enabled = true;
        yield return new WaitForSecondsRealtime(.7f);
        if(alarm)
        {
            var oven = FindAnyObjectByType<MicrowaveTimer>();
            var hand = FindAnyObjectByType<Hand>();
            double timeout = Time.realtimeSinceStartupAsDouble+28;
            double retry = 0;
            while(dad.State is not (DadState.Investigating or DadState.Pursuing) && Time.realtimeSinceStartupAsDouble<timeout)
            {
                if(Time.realtimeSinceStartupAsDouble>=retry){
                    oven.Use(hand,false);
                    retry=Time.realtimeSinceStartupAsDouble+4.6;
                }
                yield return null;
            }
        }
        var times = new List<double>(1024);
        bool stairs = label=="Stairs";
        double start=Time.realtimeSinceStartupAsDouble,last=start;
        Vector3 prior=child.transform.position;
        float distance=0,highest=prior.y;
        int active=0;
        var forward = new KeyboardState(Key.W);
        var backward = new KeyboardState(Key.S);
        while(last-start<5 && session.Active && (!alarm || dad.State is DadState.Investigating or DadState.Pursuing))
        {
            float t=(float)(last-start);
            InputSystem.QueueStateEvent(keyboard,(stairs?t<2.28f:t%1.08f<.54f)?forward:backward);
            float turn = yaw+(stairs?3:33)*Mathf.Sin(t*2.4f);
            InputSystem.QueueDeltaStateEvent(mouse.delta,new Vector2(Mathf.DeltaAngle(child.transform.eulerAngles.y,turn)/child.Sensitivity,0));
            yield return null;
            double now=Time.realtimeSinceStartupAsDouble;
            times.Add((now-last)*1000);
            last=now;
            distance+=Vector3.Distance(prior,child.transform.position);
            prior=child.transform.position;
            highest=Mathf.Max(highest,prior.y);
            if(dad.State is DadState.Investigating or DadState.Pursuing)active++;
        }
        InputSystem.QueueStateEvent(keyboard,new KeyboardState());
        if(times.Count<5 || distance<.25f || (alarm && (active<5 || last-start<1)) || (stairs && highest<1))failed=true;
        if(times.Count==0)yield break;
        times.Sort();
        double P(float percentile)=>times[Mathf.CeilToInt(times.Count*percentile)-1];
        Debug.Log($"NIGHT {label} n={times.Count} fps={times.Count/(last-start):F2} mean={(last-start)*1000/times.Count:F2} median={P(.5f):F2} p95={P(.95f):F2} p99={P(.99f):F2} worst={P(1):F2} path={distance:F2} peak={highest:F2} alertFrames={active} state={dad.State}");
        var prev=RenderTexture.active;
        RenderTexture.active=sceneCamera.targetTexture;
        var frame=new Texture2D(width,height,TextureFormat.RGB24,false);
        frame.ReadPixels(new Rect(0,0,width,height),0,0);
        frame.Apply();
        float min=1,max=0;
        for(int iy=8;iy<height;iy+=16)for(int ix=8;ix<width;ix+=16){
            float lum=frame.GetPixel(ix,iy).grayscale;
            min=Mathf.Min(min,lum);max=Mathf.Max(max,lum);
        }
        if(max-min<.05f) { failed=true; Debug.Log("NIGHT blank image "+label); }
        System.IO.File.WriteAllBytes(System.IO.Path.Combine(Application.persistentDataPath,"Timing"+label+".png"),frame.EncodeToPNG());
        RenderTexture.active=prev;
        Destroy(frame);
    }
}
#endif
