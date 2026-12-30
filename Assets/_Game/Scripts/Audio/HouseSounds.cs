using UnityEngine;

// Temporary, original filtered noise bursts. Assign replacement clips on the player.
[RequireComponent(typeof(AudioSource))]
public sealed class HouseSounds : MonoBehaviour
{
    [SerializeField] AudioClip hinge, latch, pickup, drop;
    AudioClip[] temporary = new AudioClip[5];
    AudioSource source;

    void Awake()
    {
        source = GetComponent<AudioSource>();
        // Surface-specific footsteps are played by HouseCues.
        hinge = Clip(hinge, 1, 0.31f, 285, 0.06f);
        latch = Clip(latch, 2, 0.11f, 142, 0.7f);
        pickup = Clip(pickup, 3, 0.08f, 420, 0.23f);
        drop = Clip(drop, 4, 0.15f, 115, 0.4f);
    }

    AudioClip Clip(AudioClip assigned, int index, float length, float hz, float grit)
    {
        if (assigned) return assigned;
        var random = new System.Random(index);
        var samples = new float[(int)(22050 * length)];
        float filtered = 0;
        for (int i = 0; i < samples.Length; i++)
        {
            float t = i / (float)samples.Length;
            filtered = Mathf.Lerp(filtered, (float)random.NextDouble() * 2 - 1, grit);
            samples[i] = (filtered + 0.25f * Mathf.Sin(2 * Mathf.PI * hz * length * t * (1 - t * 0.26f)))
                * Mathf.Min(1, t * 40) * Mathf.Pow(1 - t, 3);
        }
        var clip = AudioClip.Create("Temp " + index, samples.Length, 1, 22050, false);
        clip.SetData(samples, 0);
        return temporary[index] = clip;
    }

    void OnDestroy()
    {
        foreach (var clip in temporary) if (clip) Destroy(clip);
    }

    public void AtDoor(Vector3 point) => AudioSource.PlayClipAtPoint(hinge, point, 0.44f);
    public void Door(bool closing, bool careful) => source.PlayOneShot(closing ? latch : hinge, careful ? 0.13f : 0.36f);
    public void Handle(bool take) => source.PlayOneShot(take ? pickup : drop, 0.32f);
}
