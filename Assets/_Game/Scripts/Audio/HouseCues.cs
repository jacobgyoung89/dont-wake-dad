using UnityEngine;

// Small, original one-shot effects. Noise levels never depend on the listener's volume.
public enum Cue { Carpet, Wood, Tile, Concrete, Stair, Creak, Slam, Fridge, Cabinet, Drawer,
    Thump, Crackle, Motor, Beep, Snore, Stir, Rise, Shoe, Question, Sigh, Glass, Pour }

public sealed class HouseCues : MonoBehaviour
{
    [SerializeField] AudioClip[] replacements = new AudioClip[20];
    // Unity preserves private mutable fields across a script hot reload, but drops readonly arrays.
    AudioClip[] generated = new AudioClip[22];
    AudioSource[] voices = new AudioSource[8];
    int cursor;
    HouseNoise bus;
    Transform pool;

    void Awake()
    {
        bus = GetComponent<HouseNoise>();
        pool = new GameObject("Spatial cues").transform;
        for (int i = 0; i < voices.Length; i++)
        {
            var speaker = new GameObject("Room sound " + i);
            speaker.transform.SetParent(pool, false);
            var source = voices[i] = speaker.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0.88f;
            source.rolloffMode = AudioRolloffMode.Linear;
            source.minDistance = 1;
            source.maxDistance = 13;
            source.dopplerLevel = 0;
        }
        for (int i = 0; i < generated.Length; i++)
            if (i >= replacements.Length || !replacements[i]) generated[i] = Make((Cue)i);
    }

    void OnEnable() => GetComponent<HouseNoise>().Emitted += Listen;
    void OnDisable() => bus.Emitted -= Listen;

    void OnDestroy()
    {
        if (pool) Destroy(pool.gameObject);
        foreach (var clip in generated) if (clip) Destroy(clip);
    }

    public AudioSource Play(Cue cue, Vector3 position, float gain = 0.55f, float pitch = 1)
    {
        var speaker = voices[cursor];
        cursor = (cursor + 1) % voices.Length;
        speaker.transform.position = position;
        speaker.Stop();
        speaker.pitch = pitch;
        speaker.volume = gain;
        speaker.clip = generated[(int)cue] ? generated[(int)cue] : replacements[(int)cue];
        speaker.Play();
        return speaker;
    }

    void Listen(NoiseEvent e)
    {
        if (e.Kind == NoiseKind.Door) return; // Existing hinge and latch sounds.
        Cue cue = e.Kind switch
        {
            NoiseKind.Carpet => Cue.Carpet, NoiseKind.Tile => Cue.Tile,
            NoiseKind.Hardwood => Cue.Wood, NoiseKind.Stairs => Cue.Stair,
            NoiseKind.Concrete => Cue.Concrete, NoiseKind.Creak => Cue.Creak,
            NoiseKind.Slam => Cue.Slam, NoiseKind.Refrigerator => Cue.Fridge,
            NoiseKind.Cabinet => Cue.Cabinet, NoiseKind.Drawer => Cue.Drawer,
            NoiseKind.Wrapper => Cue.Crackle, NoiseKind.Microwave => Cue.Motor,
            NoiseKind.Alarm => Cue.Beep, NoiseKind.Pour => Cue.Pour, NoiseKind.Glass => Cue.Glass, _ => Cue.Thump
        };
        float volume = Mathf.Clamp(Mathf.Sqrt(e.Intensity) * 0.087f, 0.07f, 0.9f);
        Play(cue, e.Position, volume, 0.97f + 0.04f * Mathf.Sin(Time.time * 13));
    }

    static AudioClip Make(Cue cue)
    {
        const int rate = 22050;
        var (seconds, hz, grit) = cue switch
        {
            Cue.Carpet => (.16f, 68f, .07f), Cue.Wood => (.14f, 116f, .17f),
            Cue.Tile => (.11f, 265f, .4f), Cue.Concrete => (.12f, 174f, .54f),
            Cue.Stair => (.22f, 95f, .19f), Cue.Creak => (.65f, 272f, .17f),
            Cue.Slam => (.52f, 68f, .55f), Cue.Fridge => (.42f, 83f, .27f),
            Cue.Cabinet => (.17f, 162f, .49f), Cue.Drawer => (.41f, 143f, .39f),
            Cue.Thump => (.28f, 191f, .53f), Cue.Crackle => (.48f, 0f, .94f),
            Cue.Motor => (.8f, 59f, .09f), Cue.Beep => (1.08f, 1160f, 0f),
            Cue.Snore => (1.84f, 53f, .13f), Cue.Stir => (.82f, 94f, .085f),
            Cue.Rise => (1.1f, 179f, .18f), Cue.Shoe => (.26f, 74f, .3f),
            Cue.Glass => (.52f, 1260f, .1f), Cue.Pour => (1.3f, 188f, .42f),
            Cue.Question => (.59f, 121f, .06f), _ => (1.12f, 73f, .11f)
        };
        var random = new System.Random((int)cue);
        float[] samples = new float[(int)(rate * seconds)];
        float hiss = 0, phase = 0;
        for (int i = 0; i < samples.Length; i++)
        {
            float t = i / (float)samples.Length;
            hiss = Mathf.Lerp(hiss, (float)random.NextDouble() * 2 - 1, grit);
            float envelope = Mathf.Min(1, 55 * t) * Mathf.Pow(1 - t, 3);
            float pitch = 1 - t * .34f;
            float tone = .48f;
            if (cue == Cue.Beep)
            {
                float pulse = t * 3 % 1;
                envelope = Mathf.Clamp01(Mathf.Min(pulse, .47f - pulse) * 30);
                pitch = 1;
            }
            else if (cue == Cue.Crackle)
            {
                envelope = Mathf.Abs(Mathf.Sin(t * 34) * Mathf.Sin(t * 12));
            }
            else if (cue is Cue.Creak or Cue.Rise)
            {
                pitch = .8f + .35f * Mathf.Sin(5 * t) + .04f * Mathf.Sin(94 * t);
                envelope = Mathf.Sin(Mathf.PI * t) * (.65f + .28f * Mathf.Sin(48 * t));
            }
            else if (cue == Cue.Pour)
            {
                pitch = .84f + t * .45f + .13f * Mathf.Sin(74 * t);
                envelope = Mathf.Sin(Mathf.PI * t) * .68f;
                tone = .17f;
            }
            else if (cue == Cue.Glass) pitch = 1 + .002f * Mathf.Sin(67 * t);
            else if (cue >= Cue.Snore && cue != Cue.Shoe)
            {
                envelope = Mathf.Sin(Mathf.PI * t);
                if (cue == Cue.Snore) envelope *= .64f + .35f * Mathf.Sin(t * 144);
                if (cue == Cue.Question) pitch = .76f + .5f * t;
                if (cue == Cue.Sigh) tone = .07f;
            }
            phase += Mathf.PI * 2 * hz * pitch / rate;
            samples[i] = Mathf.Clamp(envelope * (hiss + tone * Mathf.Sin(phase) + .12f * Mathf.Sin(phase * 2)), -1, 1);
        }
        var clip = AudioClip.Create(cue.ToString(), samples.Length, 1, rate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
