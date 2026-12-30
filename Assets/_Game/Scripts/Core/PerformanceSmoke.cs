#if !UNITY_EDITOR
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

// Opt-in standalone measurement. Keep the same bedroom view for repeat runs.
public sealed class PerformanceSmoke : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Launch()
    {
        if (Debug.isDebugBuild && System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-dwdSmoke") >= 0)
            new GameObject("Frame sample").AddComponent<PerformanceSmoke>();
    }

    IEnumerator Start()
    {
        Application.runInBackground = true;
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = -1;
        yield return new WaitForSecondsRealtime(2);
        var mission = FindAnyObjectByType<MissionSession>();
        mission.Brief();
        mission.Begin();
        yield return new WaitForSecondsRealtime(3);
        var frames = new List<double>(4096);
        double start = Time.realtimeSinceStartupAsDouble, last = start;
        while (last - start < 12)
        {
            yield return null;
            double now = Time.realtimeSinceStartupAsDouble;
            frames.Add(1000 * (now - last));
            last = now;
        }
        frames.Sort();
        Debug.Log($"M4 SMOKE {Screen.width}x{Screen.height} {SystemInfo.graphicsDeviceName} " +
            $"{SystemInfo.processorType} {QualitySettings.names[QualitySettings.GetQualityLevel()]} " +
            $"{mission.Page} {frames.Count} frames in {last-start:F2}s, {frames.Count/(last-start):F1} FPS, " +
            $"p95 {frames[Mathf.CeilToInt(.95f * frames.Count) - 1]:F2} ms");
        Application.Quit();
    }
}
#endif
