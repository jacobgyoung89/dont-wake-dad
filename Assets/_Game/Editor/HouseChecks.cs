using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[InitializeOnLoad]
// The coordinator must retain its state across consecutive Play sessions.
[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
public static class HouseChecks
{
    const string Folder="Logs/Stabilization/", Key="DWD.Verifying";
    static string mode, pending;
    const string Menu = "Tools/Don't Wake Dad/Checks/";
    [MenuItem(Menu+"Three startup cycles")] static void Startup()=>Queue("startup");
    [MenuItem(Menu+"Player and house")] static void Motor()=>Queue("motor");
    [MenuItem(Menu+"Noise and stealth")] static void Stealth()=>Queue("stealth");
    [MenuItem(Menu+"Orbit mission")] static void Orbit()=>Queue("orbit");
    [MenuItem(Menu+"Complete mission")] static void Mission()=>Queue("mission");
    [MenuItem(Menu+"Packet input and return")] static void Packet()=>Queue("packet");
    static void Queue(string name)
    {
        if (mode!=null || EditorApplication.isPlayingOrWillChangePlaymode) return;
        Directory.CreateDirectory(Folder);
        pending=name;
    }
    static int cycle, frames;
    static long offset;
    // Unity can reset Application callbacks at a play boundary even without a domain reload.
    static void Listen()
    {
        Application.logMessageReceived-=Log;
        Application.logMessageReceived+=Log;
    }
    static bool failed, finished, stopping, priorBackground;
    static double deadline, ready;
    static HouseChecks()
    {
        AssemblyReloadEvents.beforeAssemblyReload+=()=>{
            if(mode==null)return;
            failed=true;
            Write("Script compilation interrupted the run.");
            End();
            if(EditorApplication.isPlaying)EditorApplication.ExitPlaymode();
        };
        // Only an explicit local request in Unity's temporary directory can queue a check on reload.
        const string request = "Temp/HouseCheck.request";
        if (File.Exists(request))
        {
            string check = File.ReadAllText(request).Trim();
            File.Delete(request);
            if (check is "startup" or "mission" or "stealth" or "motor" or "packet" or "orbit")
                EditorApplication.delayCall += () => Queue(check);
        }
        EditorApplication.update+=Tick;
        EditorApplication.playModeStateChanged+=State;
        Application.logMessageReceived+=Log;

    }
    static void Write(string line)=>File.AppendAllText(Folder+mode+".txt",line+"\n");
    static void Log(string message,string stack,LogType type)
    {
        if(mode==null)return;
        if(type==LogType.Error||type==LogType.Assert||type==LogType.Exception){
            failed=true;
            Write(type+" "+message+" "+stack);
        }
        else if(message.StartsWith("M4 ")||message.StartsWith("M3 ")||message.StartsWith("M2 ")||message.StartsWith("House validation")){
            Write(message);
            if(message.Contains(" FAIL ")||message.Contains("DONE False"))failed=true;
            if(message.Contains("DONE True"))finished=true;
        }
    }
    static void State(PlayModeStateChange change)
    {
        if(mode==null)return;
        Listen();
        Write(change.ToString());
        if(change==PlayModeStateChange.EnteredPlayMode){
            frames=0;
            priorBackground=Application.runInBackground;
            Application.runInBackground=true;
        }
        if(change==PlayModeStateChange.ExitingPlayMode)Application.runInBackground=priorBackground;
        if(change==PlayModeStateChange.EnteredEditMode){
            stopping=true;
            ready=EditorApplication.timeSinceStartup+1;
        }
    }
    static void End(){
        if(File.Exists(Application.consoleLogPath))
        {
            using var stream=new FileStream(Application.consoleLogPath,FileMode.Open,FileAccess.Read,FileShare.ReadWrite);
            stream.Seek(offset,SeekOrigin.Begin);
            using var reader=new StreamReader(stream);
            string line;
            while((line=reader.ReadLine())!=null)
                if(line.Contains("Exception:") || line.StartsWith("Assertion failed") || line.Contains("error CS"))
                {
                    Write("Unexpected Unity log entry "+line);
                    failed=true;
                }
        }
        Write(failed?"FAILED":"PASSED");
        Debug.Log($"House checks {mode} {(failed ? "failed" : "passed")} - {Folder}{mode}.txt");
        SessionState.SetBool(Key,false);
        mode=null;
    }
    static void Open(){
        var scene=SceneManager.GetActiveScene();
        if(scene.isDirty||scene.path!=HouseValidation.Path||SceneManager.sceneCount!=1)
            throw new Exception("Open the saved house alone and preserve edits before verification.");
        if(cycle>0 || mode!="startup")scene=EditorSceneManager.OpenScene(HouseValidation.Path);
        Write($"Cycle {++cycle} {scene.path} dirty={scene.isDirty} reload={EditorSettings.enterPlayModeOptions}");
        if(!HouseValidation.Check(scene))throw new Exception("Validation failed");
        frames=-1;
        stopping=false;
        deadline=EditorApplication.timeSinceStartup+1200;
        EditorApplication.EnterPlaymode();
    }
    static void Tick(){
        if(EditorApplication.isCompiling||EditorApplication.isUpdating)return;
        try{
            if(mode==null){
                if(pending==null || EditorApplication.isPlayingOrWillChangePlaymode)return;
                var request=pending;
                pending=null;
                Listen();
                offset=File.Exists(Application.consoleLogPath)?new FileInfo(Application.consoleLogPath).Length:0;
                mode=request;
                failed=finished=stopping=false;
                cycle=0;
                File.WriteAllText(Folder+mode+".txt",DateTime.Now+"\n");

                SessionState.SetBool(Key,mode!="startup");
                Open();return;
            }

            if(stopping){
                if(EditorApplication.timeSinceStartup<ready)return;
                if(!finished)failed=true;
                if(failed||mode!="startup"||cycle==3)End();
                else {finished=false;Open();}
                return;
            }
            if(EditorApplication.timeSinceStartup>deadline||failed){
                failed=true;
                if(EditorApplication.isPlaying)EditorApplication.ExitPlaymode();
                else End();
                return;
            }
            if(EditorApplication.isPlaying && frames>=0)EditorApplication.QueuePlayerLoopUpdate();
            if(!EditorApplication.isPlaying||frames<0||++frames!=30)return;
            var session=UnityEngine.Object.FindAnyObjectByType<MissionSession>();
            if(!session || session.Page!=MissionPage.Menu || !GameObject.Find("PLAY") ||
                !GameObject.Find("SETTINGS") || !GameObject.Find("QUIT") ||
                !session.GetComponent<MissionView>().GetComponentInChildren<Canvas>().enabled)
                throw new Exception("No visible menu at startup");
            Write("Menu present before test input");
            if(mode=="startup"){finished=true;EditorApplication.ExitPlaymode();return;}
            var type=mode=="motor"?typeof(MotorTrial):mode=="stealth"?typeof(StealthTrial):typeof(MissionTrial);
            var obj=new GameObject("Input verification");
            UnityEngine.Object.DontDestroyOnLoad(obj);
            var component=obj.AddComponent(type);
            if(component is MissionTrial trial) { trial.HandlingOnly=mode=="packet"; trial.OrbitOnly=mode=="orbit"; }
        }catch(Exception e){
            failed=true;Write(e.ToString());
            if(EditorApplication.isPlaying)EditorApplication.ExitPlaymode();else End();
        }
    }
}
