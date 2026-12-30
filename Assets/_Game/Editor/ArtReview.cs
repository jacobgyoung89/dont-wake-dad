using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

// Manual photo review only. No scene writes, runtime setup or automatic Play transitions.
static class ArtReview
{
    const string Menu = "Tools/Don't Wake Dad/Capture active mission and exit Play Mode";

    [MenuItem(Menu, true)]
    static bool Available() => EditorApplication.isPlaying && !EditorApplication.isPaused;

    [MenuItem(Menu)]
    static void Capture()
    {
        var scene = SceneManager.GetActiveScene();
        var session = UnityEngine.Object.FindAnyObjectByType<MissionSession>();
        var cam = Camera.main;
        if (scene.path != HouseValidation.Path || !session || !session.Active || !cam ||
            cam.GetComponent<RoomPhotos>() || !File.Exists(RoomPhotos.Poses))
        {
            Debug.LogWarning("Start Night 1 in the saved house before capturing.");
            return;
        }
        string folder = "Logs/5A/Review-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
        Debug.Log("Capturing player-camera views to " + folder);
        cam.gameObject.AddComponent<RoomPhotos>().folder = folder;
    }
}
