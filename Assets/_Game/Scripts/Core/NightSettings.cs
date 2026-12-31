using UnityEngine;

public sealed class NightSettings : MonoBehaviour
{
    // Automated editor runs must not replace the player's personal records.
    public static string Key
    {
        get
        {
#if UNITY_EDITOR
            if (UnityEditor.SessionState.GetBool("DWD.Verifying", false)) return "DWD.test";
#endif
            return Application.isBatchMode || Debug.isDebugBuild &&
                System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-verifyMission") >= 0 || Debug.isDebugBuild &&
                System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-verifyOrbit") >= 0
                ? "DWD.test" : "DWD";
        }
    }
    public float Music { get; private set; }
    public float Master { get; private set; }
    public float Effects { get; private set; }
    public float Sensitivity => motor.Sensitivity;
    public bool Fullscreen { get; private set; }
    ChildMotor motor;

    void Awake()
    {
        motor = GetComponent<ChildMotor>();
        Music = PlayerPrefs.GetFloat(Key + ".music", .65f);
        Master = PlayerPrefs.GetFloat(Key + ".master", .85f);
        Effects = PlayerPrefs.GetFloat(Key + ".effects", 1);
        motor.Sensitivity = PlayerPrefs.GetFloat(Key + ".look", motor.Sensitivity);
        Fullscreen = PlayerPrefs.GetInt(Key + ".full", Screen.fullScreen ? 1 : 0) != 0;
        if (!Application.isEditor && PlayerPrefs.HasKey(Key + ".full")) Screen.fullScreen = Fullscreen;
        AudioListener.volume = Master;
    }

    public void Adjust(int row, int direction)
    {
        switch (row)
        {
            case 0: motor.Sensitivity = Mathf.Clamp(Sensitivity + direction * .015f, .03f, .3f); break;
            case 1: Master = Mathf.Clamp01(Master + direction * .05f); break;
            case 2: Effects = Mathf.Clamp01(Effects + direction * .05f); break;
            case 4: Music = Mathf.Clamp01(Music + direction * .05f); break;
            case 3:
                Fullscreen = !Fullscreen;
                if (!Application.isEditor) Screen.fullScreen = Fullscreen;
                break;
        }
        AudioListener.volume = Master;
    }

    public void Save()
    {
        PlayerPrefs.SetFloat(Key + ".look", Sensitivity);
        PlayerPrefs.SetFloat(Key + ".master", Master);
        PlayerPrefs.SetFloat(Key + ".effects", Effects);
        PlayerPrefs.SetInt(Key + ".full", Fullscreen ? 1 : 0);
        PlayerPrefs.SetFloat(Key + ".music", Music);
        PlayerPrefs.Save();
    }
}
