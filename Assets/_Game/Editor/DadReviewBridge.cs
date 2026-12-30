using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

// Start from the active menu so Play Mode has completed normal scene initialization.
static class DadReviewBridge
{
    const string Menu = "Tools/Don't Wake Dad/Character review/";

    [MenuItem(Menu+"Capture poses and exit Play Mode")]
    static void Photos() => Capture("photos");

    [MenuItem(Menu+"Record motion and exit Play Mode")]
    static void Film() => Capture("film");

    static void Capture(string mode)
    {
        var session = UnityEngine.Object.FindAnyObjectByType<MissionSession>();
        var scene = SceneManager.GetActiveScene();
        if (!EditorApplication.isPlaying || EditorApplication.isPaused ||
            !session || session.Page != MissionPage.Menu || scene.path != HouseValidation.Path ||
            UnityEngine.Object.FindAnyObjectByType<DadReview>())
        {
            Debug.LogWarning("Start Play Mode in the validated house and leave it at the main menu.");
            return;
        }
        session.Brief();
        session.Begin();
        new GameObject(mode).AddComponent<DadReview>();
    }
}
