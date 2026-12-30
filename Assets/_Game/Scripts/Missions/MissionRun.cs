using UnityEngine;

// One fresh record per scene. Never mutate the shared definition during play.
public sealed class MissionRun
{
    public readonly bool[] Done;
    public float Seconds, Noise;
    public int Wakes, Detections, CloseCalls, Evidence, Score;
    public bool Ended, Success, PersonalBest;
    public string Grade;
    public bool Clean => Evidence == 0;

    public MissionRun(int objectives) => Done = new bool[objectives];

    public void Observe(DadState previous, DadState current)
    {
        if (previous == current || Ended) return;
        if (current == DadState.GettingUp) Wakes++;
        if (current == DadState.Pursuing) Detections++;
        if (previous == DadState.Pursuing && current != DadState.Caught) CloseCalls++;
    }

    public void Finish(MissionDefinition mission, bool success, int evidence, string key)
    {
        if (Ended) return;
        Ended = true;
        Success = success;
        Evidence = evidence;
        Score = success ? mission.Score(this) : 0;
        Grade = success ? mission.Rank(Score) : "F";
        if (!success) return;
        int best = PlayerPrefs.GetInt(key + ".score", -1);
        PersonalBest = Score > best || Score == best && Seconds < PlayerPrefs.GetFloat(key + ".time", float.MaxValue);
        if (!PersonalBest) return;
        PlayerPrefs.SetInt(key + ".score", Score);
        PlayerPrefs.SetFloat(key + ".time", Seconds);
        PlayerPrefs.Save();
    }
}
