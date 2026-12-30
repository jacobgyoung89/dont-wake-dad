#if UNITY_EDITOR || DEVELOPMENT_BUILD
using UnityEngine;
using UnityEngine.Rendering;
using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using J = DadRig.Joint;
#if UNITY_EDITOR
using UnityEditor;
#endif

// Observe the production rig, never set an AI state, play a clip or replace a dependency.
// The camera is borrowed only during the draw, after sight and navigation have updated.
[DefaultExecutionOrder(3000)]
public sealed class DadReview : MonoBehaviour
{
    DadBrain dad;
    DadRig rig;
    ChildMotor player;
    MissionSession session;
    Camera cam;
    RenderPipeline.StandardRequest request;
    RenderTexture target;
    string folder;
    bool failed, film, started, returned, chased, placed;
    float began;
    double previous;
    readonly HashSet<string> shots=new();
    readonly Dictionary<string,List<double>> samples=new();
    readonly HashSet<DadState> visited=new();
    string last;
    int number;
    bool offline;
    void Record(bool selected)
    {
        if (!offline) return;
        int frames = AudioRenderer.GetSampleCountForCaptureFrame();
        if (frames <= 0) return;
        using var samples = new Unity.Collections.NativeArray<float>(frames * 2, Unity.Collections.Allocator.Temp);
        if (!AudioRenderer.Render(samples) || !selected) return;
        using var output = new BinaryWriter(File.Open(folder + "/mix.pcm", FileMode.Append));
        for (int i = 0; i < samples.Length; i++) output.Write((short)(Mathf.Clamp(samples[i], -1, 1) * 32767));
    }
    Vector3 view, focus;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Launch()
    {
        if(!Application.isEditor && Debug.isDebugBuild &&
            Array.IndexOf(Environment.GetCommandLineArgs(),"-dadReview")>=0)
        {
            Application.runInBackground=true;
            new GameObject("Dad timing").AddComponent<DadReview>();
        }
    }

    void OnEnable() => Application.logMessageReceived+=Log;
    void OnDisable()
    {
        Application.logMessageReceived-=Log;
        if (offline) AudioRenderer.Stop();

    }
    void Log(string message,string trace,LogType type)
    {
        if(type is LogType.Exception or LogType.Assert or LogType.Error) failed=true;
    }
    IEnumerator Start()
    {
        session=FindAnyObjectByType<MissionSession>();
        dad=FindAnyObjectByType<DadBrain>();
        rig=dad.GetComponentInChildren<DadRig>();
        player=FindAnyObjectByType<ChildMotor>();
        cam=Camera.main;
        film=gameObject.name=="film";
        folder=Application.isEditor?"Logs/5C/"+gameObject.name:Application.persistentDataPath+"/DadTiming";
        Directory.CreateDirectory(folder);
        yield return null;
        if(!Application.isEditor){
            QualitySettings.vSyncCount=0;Application.targetFrameRate=-1;
            session.Brief();session.Begin();
        }else Time.captureDeltaTime=film?1f/24:.05f;
        if(!session.Active || !rig.Complete)throw new InvalidOperationException("Invalid production house");


        target=new RenderTexture(film?640:1280,film?360:720,24);
        target.Create();
        request=new RenderPipeline.StandardRequest{destination=target};
        cam.enabled=false;
        cam.targetTexture=target;
        Debug.Log($"DAD {SystemInfo.processorType} {SystemInfo.graphicsDeviceName} {SystemInfo.systemMemorySize}MB {QualitySettings.names[QualitySettings.GetQualityLevel()]} {target.width}x{target.height}");
        if (film && AudioSettings.speakerMode == AudioSpeakerMode.Stereo)
        {
            offline = AudioRenderer.Start();
            if (offline)
            {
                File.WriteAllBytes(folder + "/mix.pcm",Array.Empty<byte>());
                File.WriteAllText(folder + "/rate.txt",AudioSettings.outputSampleRate.ToString());
            }
        }
        began=Time.time;
        started=true;
        yield return new WaitForSeconds(1.24f);
        FindAnyObjectByType<MicrowaveTimer>().Use(player.GetComponent<Hand>(),false);
    }

    void Place(Vector3 spot)
    {
        var body=player.GetComponent<CharacterController>();
        body.enabled=false;
        player.transform.position=spot;
        body.enabled=true;
        Physics.SyncTransforms();
    }

    void Update()
    {
        if(!started)return;
        if(failed || Time.time-began>108){failed=true;Finish();return;}
        if(visited.Add(dad.State)) Debug.Log("DAD state "+dad.State+" "+dad.transform.position);
        if(dad.State==DadState.Sleeping && visited.Contains(DadState.ReturningToBed) && dad.StateTime>3.2f && !returned){
            returned=true;
            Debug.Log("DAD completed return");
            FindAnyObjectByType<MicrowaveTimer>().Use(player.GetComponent<Hand>(),false);
        }
        if(returned && !placed && dad.State==DadState.Investigating && dad.transform.position.y<.12f && dad.transform.position.z<2.4f){
            placed=true;
            Place(new Vector3(3.63f,.04f,6.89f));
        }
        if(placed && !chased && dad.State==DadState.Searching && dad.StateTime>1.25f){
            // When the kitchen corner occludes this attempt, step into the current sight line.
            var p=dad.transform.position;
            for(float d=3.8f;d>1.32f;d-=.3f){
                Vector3 q=p+dad.transform.forward*d;
                if(!Physics.CheckCapsule(q+up*.31f,q+up*1.34f,.23f,~0,QueryTriggerInteraction.Ignore)
                    && !Physics.Linecast(dad.Ear,q+up*1.21f,~0,QueryTriggerInteraction.Ignore)){
                    Place(q+up*.025f);chased=true;break;
                }
            }
        }
        if(dad.State==DadState.Pursuing)chased=true;
        if(dad.State==DadState.Caught && dad.GetComponent<DadPose>().Reaction>=DadPose.Reprimand)Finish();
    }
    static Vector3 up => Vector3.up;

    void Observe(Vector3 eye,Vector3 look)
    {
        view=eye;focus=look;
    }
    string Frame()
    {
        var p=dad.transform.position;
        var age=dad.StateTime;
        var head=rig[J.Head].position+up*.125f;
        var center=p+up*1.04f;
        string shot=null;
        switch(dad.State){
            case DadState.Sleeping:
            case DadState.Stirring:
            case DadState.Suspicious:
            case DadState.GettingUp:
                Observe(new(2.659f,4.39f,7.396f),new(1.36f,3.797f,8.471f));
                if(dad.State==DadState.Sleeping){
                    if(visited.Contains(DadState.ReturningToBed)){
                        if(age>2.9f)shot="Returned";
                        else if(age>1.08f)shot="SittingBack";
                    }else if(age>.54f)shot="Sleeping";
                }
                if(dad.State==DadState.Stirring && age>.63f)shot="Stirring";
                if(dad.State==DadState.Suspicious && age>.94f)shot="Suspicious";
                if(dad.State==DadState.GettingUp){
                    Observe(new(1.29f,4.05f,5.554f),new(2.088f,3.83f,7.947f));
                    if(age>2.06f)shot="Standing";
                    else if(age>1.24f)shot="Edge";
                }
                break;
            case DadState.Investigating:
            case DadState.ReturningToBed:
                if(p.y>2.68f && p.z>5.8f){
                    Observe(new(1.35f,4.065f,5.029f),center);
                    if(dad.Route.Status=="Doorway" && age>.51f)shot="Door";
                    if(p.x>3.05f)Observe(new(5.961f,4.12f,6.758f),center);
                }else if(p.y>.05f && p.x>4.23f && p.x<5.72f){
                    if(dad.State==DadState.ReturningToBed){
                        Observe(new(4.68f,4.285f,7.277f),center);
                        if(p.y>1.32f && p.y<1.88f)shot="Upstairs";
                    }else{
                        Observe(new(4.704f,1.39f,1.184f),center);
                        if(p.y<1.64f && p.y>1.29f)shot="Downstairs";
                    }
                }else if(p.z>4.64f){
                    Observe(new(2.092f,1.418f,7.892f),center);
                    if(p.z>6.36f && p.z<7.19f && dad.State==DadState.Investigating)shot="Kitchen";
                }else Observe(new(3.466f,1.415f,5.762f),center);
                break;
            case DadState.Searching:
                Observe(new(2.663f,1.465f,7.566f),p+up*1.18f);
                if(age>.78f && age<1.13f)shot="Searching";
                break;
            case DadState.Pursuing:
            case DadState.Caught:
                Observe(player.Eyes.position,Vector3.Lerp(center,head,dad.State==DadState.Caught?.82f:.37f));
                if(dad.State==DadState.Pursuing && age>.68f)shot="Pursuing";
                if(dad.State==DadState.Caught && dad.GetComponent<DadPose>().Reaction>.81f)shot="Caught";
                break;
        }
        return shot;
    }

    void LateUpdate()
    {
        if(!started)return;
        string shot=Frame();
        var t=cam.transform;
        var pos=t.position;
        var rot=t.rotation;
        double now=Time.realtimeSinceStartupAsDouble;
        if(last!=null)samples[last].Add((now-previous)*1000);
        previous=now;last=null;
        t.SetPositionAndRotation(view,Quaternion.LookRotation(focus-view));
        try{
            var head=rig[J.Head].position+up*.12f;
            var screen=cam.WorldToViewportPoint(head);
            bool visible=screen.z>.25f && screen.x>.03f && screen.x<.97f && screen.y>0 && screen.y<1 &&
                (!Physics.Linecast(view,head,out var hit,~0,QueryTriggerInteraction.Ignore) || hit.transform==dad.transform);

            bool record=shot!=null && !shots.Contains(shot) && (visible || Application.isEditor);
            bool movie=film && ((!returned && (Time.time-began<1.1f || Time.time-began>5.2f && Time.time-began<12.4f
                || shot=="Downstairs" || dad.State==DadState.Investigating && dad.transform.position.y>.12f && dad.transform.position.y<2.62f
                || dad.State==DadState.Searching && dad.StateTime<1.8f || dad.State==DadState.Sleeping && visited.Contains(DadState.ReturningToBed)))
                || dad.State is DadState.Pursuing or DadState.Caught);
            Record(movie);
            movie &= (Time.frameCount%2)==0;
            if (record || movie || !Application.isEditor)RenderPipeline.SubmitRenderRequest(cam,request);
            if(record || movie){
                var old=RenderTexture.active;RenderTexture.active=target;
                var picture=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);
                picture.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
                picture.Apply();
                if(record){
                    shots.Add(shot);
                    Debug.Log("DAD frame "+shot+" head="+screen+" clear="+visible+" root="+dad.transform.position);
                    File.WriteAllBytes(folder+"/"+shot+".png",picture.EncodeToPNG());
                }
                if(movie)File.WriteAllBytes(folder+"/"+(number++).ToString("D4")+".jpg",picture.EncodeToJPG(83));
                Destroy(picture);
                RenderTexture.active=old;
            }else if(visible && !Application.isEditor){
                last=dad.State switch{
                    DadState.Investigating when dad.Route.Status=="Walking"=>"Investigating",
                    DadState.ReturningToBed when dad.Route.Status=="Walking"=>"Walking",
                    DadState.Searching=>"Searching", DadState.Pursuing=>"Pursuing",
                    DadState.Sleeping when !returned=>"Sleeping",_=>null};
                if(last!=null && !samples.ContainsKey(last))samples.Add(last,new List<double>(1024));
            }
        }finally{ t.SetPositionAndRotation(pos,rot); }
    }

    void Finish()
    {
        started=false;
        foreach(var entry in samples){
            var values=entry.Value;
            if(values.Count==0)continue;
            values.Sort();
            double sum=0;
            foreach(double value in values)sum+=value;
            double P(float x)=>values[Mathf.CeilToInt(x*values.Count)-1];
            Debug.Log($"DAD {entry.Key} n={values.Count} fps={1000*values.Count/sum:F2} mean={sum/values.Count:F2} median={P(.5f):F2} p95={P(.95f):F2} p99={P(.99f):F2} worst={P(1):F2}");
        }
        if(!Application.isEditor)
            foreach(string key in new[]{"Sleeping","Walking","Investigating","Searching","Pursuing"})
                if(!samples.TryGetValue(key,out var series)||series.Count<4)failed=true;
        if(!returned || !session.Run.Ended || session.Run.Success || visited.Count!=9)failed=true;
        Debug.Log("DAD DONE "+!failed+" states="+visited.Count+" frames="+number);
        Time.captureDeltaTime=0;
#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit(failed?2:0);
#endif
    }
}
#endif
