using UnityEngine;

public sealed class MicrowaveTimer : HouseAction
{
    [SerializeField, Range(2, 10)] float seconds = 4;
    HouseNoise noise;
    float remaining;
    string prompt = "Start microwave";
    int displayed;
    public override string Prompt => prompt;

    public override void Use(Hand hand, bool careful)
    {
        if (remaining > 0)
        {
            remaining = 0;
            prompt = "Start microwave";
            return;
        }
        noise = hand.Noise;
        displayed = 0;
        remaining = seconds;
        noise.Emit(NoiseKind.Microwave, gameObject, transform.position, 1, seconds);
    }

    void Update()
    {
        if (remaining <= 0) return;
        remaining -= Time.deltaTime;
        if (remaining <= 0)
        {
            prompt = "Start microwave";
            noise.Emit(NoiseKind.Alarm, gameObject, transform.position, 1, 1.1f);
        }
        else if (displayed != Mathf.CeilToInt(remaining))
        {
            displayed = Mathf.CeilToInt(remaining);
            prompt = $"Cancel timer  ({displayed}s)";
        }
    }
}
