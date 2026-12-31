using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public sealed class HouseValidation : IProcessSceneWithReport
{
    public const string Path = "Assets/_Game/Scenes/Prototype_House.unity";
    static HouseValidation()
    {
        EditorApplication.playModeStateChanged += state =>
        {
            if (state != PlayModeStateChange.ExitingEditMode) return;
            var scene = SceneManager.GetSceneByPath(Path);
            if (scene.isLoaded && !Check(scene)) EditorApplication.isPlaying = false;
        };
    }

    [MenuItem("Tools/Don't Wake Dad/Validate House")]
    static void Validate()
    {
        var scene = SceneManager.GetSceneByPath(Path);
        if (!scene.isLoaded) Debug.LogError("Open Prototype_House first.");
        else Check(scene);
    }

    public int callbackOrder => 0;
    public void OnProcessScene(Scene scene, BuildReport report)
    {
        if (report != null && scene.path == Path && !Check(scene))
            throw new BuildFailedException("Incomplete Prototype_House.");
    }

    public static bool Check(Scene scene)
    {
        var errors = new List<string>();
        var roots = scene.GetRootGameObjects();
        var player = roots.FirstOrDefault(go => go.name == "Player");
        var dad = roots.SelectMany(go => go.GetComponentsInChildren<DadBrain>(true)).ToArray();
        if (dad.Length != 1) errors.Add("Expected one DadBrain");
        else
        {
            var rigs = dad[0].GetComponentsInChildren<DadRig>(true);
            if (rigs.Length != 1 || !rigs[0].isActiveAndEnabled || !rigs[0].Complete)
                errors.Add("Dad needs the saved Second Shift skin, material and complete joint bindings");
        }
        if (!player) errors.Add("Missing Player");
        else
        {
            foreach (var type in new[] { typeof(CharacterController), typeof(ChildMotor), typeof(Hand),
                typeof(HouseNoise), typeof(Footing), typeof(HouseSounds), typeof(HouseCues), typeof(NightSettings),
                typeof(PrototypeHUD), typeof(MissionSession), typeof(SnackKit), typeof(MissionView) })
                if (player.GetComponents(type).Length != 1) errors.Add("Player requires one " + type.Name);
            var eyes = player.GetComponentInChildren<Camera>();
            if (!eyes || !eyes.enabled || !eyes.CompareTag("MainCamera") || !eyes.GetComponent<AudioListener>())
                errors.Add("Player camera/listener");
            var mission = player.GetComponent<MissionSession>()?.Definition;
            if (!mission || mission.objectives == null || mission.objectives.Length != 3)
                errors.Add("Night 01 definition");
            var station = player.GetComponent<OrbitStation>();
            if (!station || !station.Complete || player.GetComponents<OrbitStation>().Length != 1)
                errors.Add("Player needs the saved Night 02 definition, controller, CRT, console and effects");
            var sound = player.GetComponent<HouseCues>();
            if (!sound || !sound.Complete) errors.Add("Missing saved mixer, Foley, appliance, or cue binding");
            var kit = player.GetComponent<SnackKit>();
            if (kit)
            {
                using var data = new SerializedObject(kit);
                var art = data.FindProperty("cartonArt").objectReferenceValue as Transform;
                var carton = data.FindProperty("carton").objectReferenceValue as CarryItem;
                if (!art || !carton || !art.IsChildOf(carton.transform) || !art.GetComponentInChildren<TextMesh>(true))
                    errors.Add("SnackKit needs the milk carton's labelled Dairy child");
            }
        }

        int count = 0;
        foreach (var t in roots.SelectMany(go => go.GetComponentsInChildren<Transform>(true)))
        {
            if (GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject) > 0 ||
                PrefabUtility.GetPrefabInstanceStatus(t.gameObject) == PrefabInstanceStatus.MissingAsset)
                errors.Add(t.name + " missing script or prefab");
            foreach (var script in t.GetComponents<MonoBehaviour>())
            {
                if (!script || script.GetType().Assembly != typeof(ChildMotor).Assembly) continue;
                count++;
                string id = t.name + "." + script.GetType().Name;
                if (!script.isActiveAndEnabled) errors.Add(id + " disabled");
                using var data = new SerializedObject(script);
                var property = data.GetIterator();
                while (property.NextVisible(true))
                {
                    if (property.isArray && property.propertyType == SerializedPropertyType.Generic &&
                        property.arraySize == 0)
                        errors.Add(id + "." + property.propertyPath + " empty");
                    if (property.propertyType != SerializedPropertyType.ObjectReference) continue;
                    var obj = property.objectReferenceValue;
                    // Only voice takes can be intentionally unassigned. A broken asset GUID still fails.
                    if (!obj && property.objectReferenceEntityIdValue == default &&
                        script is HouseCues && property.propertyPath.StartsWith("recordings.Array.data[", StringComparison.Ordinal)) continue;
                    if (!obj || obj is Component c && c.gameObject.scene != scene)
                        errors.Add(id + "." + property.propertyPath);
                }
            }
        }
        if (errors.Count == 0)
        {
            Debug.Log($"House validation passed ({count} gameplay components).");
            return true;
        }
        Debug.LogError("House validation failed. Preserve unsaved changes and reopen Prototype_House from disk.\n" +
            string.Join("\n", errors));
        return false;
    }
}
