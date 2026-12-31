using UnityEngine;

[CreateAssetMenu(menuName = "Don't Wake Dad/Mission")]
public sealed class MissionDefinition : ScriptableObject
{
    [Min(1)] public int number = 1;
    public string operation = "Operation Midnight Snack";
    public string clock = "2:37 AM";
    public string briefing = "The house is quiet. Your stomach isn't.";
    public string[] objectives = { "Retrieve six cookies", "Pour a glass of milk", "Return to bed" };
    public string optional = "Leave no evidence";
    [Min(1)] public int cookies = 6;
    [Header("Deductions from 100")]
    [Min(0)] public int wakeCost = 15, detectionCost = 20, evidenceCost = 10;
    [Min(0)] public float quietAllowance = 400, freeSeconds = 600;
    [Min(1)] public float noisePerPoint = 40, secondsPerPoint = 60;
    [Range(0, 100)] public int s = 95, a = 80, b = 65, c = 45;

    public int Score(MissionRun run)
    {
        int lost = run.Wakes * wakeCost + run.Detections * detectionCost + run.Evidence * evidenceCost;
        lost += Mathf.Clamp(Mathf.CeilToInt((run.Noise - quietAllowance) / noisePerPoint), 0, 15);
        lost += Mathf.Clamp(Mathf.CeilToInt((run.Seconds - freeSeconds) / secondsPerPoint), 0, 5);
        return Mathf.Max(0, 100 - lost);
    }

    public string Rank(int score) => score >= s ? "S" : score >= a ? "A" : score >= b ? "B" : score >= c ? "C" : "D";

    public string Title(string rank) => rank switch
    {
        "S" => "Certified Sneaky Little Goblin",
        "A" => "Midnight Ninja",
        "B" => number == 2 ? "Star Pilot" : "Professional Snack Thief",
        "C" => number == 2 ? "Past Your Bedtime" : "Suspiciously Hungry",
        "D" => "Walking Noise Complaint",
        _ => "Grounded"
    };
}
