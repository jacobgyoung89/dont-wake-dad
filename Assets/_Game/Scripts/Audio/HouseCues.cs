using UnityEngine;
using UnityEngine.Audio;

public enum Cue { Carpet, Wood, Tile, Concrete, Stair, Creak, Slam, Fridge, Cabinet, Drawer,
    Thump, Crackle, Motor, Beep, Snore, Stir, Rise, Shoe, Question, Sigh, Glass, Pour,
    Breath, Cloth, Grip, Carton, Seal, Unwrap, Button, Cancel, Cooler, Air, Handle, Latch, Hinge }

// Scene-owned mix. Nothing here can emit an incident or advance Dad's state.
public sealed class HouseCues : MonoBehaviour
{
    public enum Bus { Music, Environment, Player, Household, Dad, Dialogue, UI }
    [SerializeField] AudioMixerGroup[] groups;
    [SerializeField] AudioClip[] clips;
    [SerializeField] AudioClip[] score; // alert, search, chase, success, grounded
    [SerializeField] AudioClip[] recordings;
    [SerializeField] DadBrain dad;
    [SerializeField] MovingPanel fridge;
    [SerializeField] MicrowaveTimer oven;
    [SerializeField] Light shelf, lamp;
    [SerializeField] TextMesh display;

    const int Pool = 10, Air = 10, Cooler = 11, Motor = 12, Voice = 13, A = 14, B = 15, UI = 16;
    AudioSource[] sources = new AudioSource[17];
    float[] levels = new float[17];
    int[] starts = new int[40], counts = new int[40];
    int[] previous = new int[40];
    Transform root, ears;
    HouseNoise noise;
    NightSettings settings;
    MissionSession session;
    int cursor, deck = A, track = -1, seconds = -1;
    float nextRoom, nextTransmission;
    bool running, ended;
    AudioSource fading, handling;
    AudioClip fadingClip, handlingClip;

    public bool Complete {
        get {
            if (groups == null || groups.Length != 7 || score == null || score.Length != 5 ||
                recordings == null || recordings.Length != DadLines.Count || !dad || !oven || !fridge ||
                !display || !display.font || !display.GetComponent<Renderer>().sharedMaterial || !shelf || !lamp || clips == null) return false;
            if (System.Array.Exists(score, clip => !clip) || System.Array.Exists(clips, clip => !clip)) return false;
            foreach (Bus bus in System.Enum.GetValues(typeof(Bus)))
                if (!groups[(int)bus] || groups[(int)bus].name != bus.ToString()) return false;
            foreach (Cue cue in System.Enum.GetValues(typeof(Cue)))
                if (!System.Array.Exists(clips, c => c && c.name == cue + "_0")) return false;
            return true;
        }
    }

    void Awake()
    {
        if (!Complete) throw new System.InvalidOperationException("Incomplete saved night mix.");
        for (int i = 0; i < clips.Length; i++)
        {
            clips[i].LoadAudioData();
            int key = (int)System.Enum.Parse<Cue>(clips[i].name.Split('_')[0]);
            if (counts[key]++ == 0) starts[key] = i;
        }
        noise = GetComponent<HouseNoise>();
        settings = GetComponent<NightSettings>();
        session = GetComponent<MissionSession>();
        ears = GetComponentInChildren<AudioListener>().transform;
        root = new GameObject("Night audio").transform;
        for (int i = 0; i < sources.Length; i++)
        {
            var source = sources[i] = new GameObject("Channel " + i).AddComponent<AudioSource>();
            source.transform.SetParent(root, false);
            source.playOnAwake = false;
            source.dopplerLevel = 0;
            source.rolloffMode = AudioRolloffMode.Linear;
            source.minDistance = 1.5f;
            source.maxDistance = 17;
            source.spread = 46;
        }
    }

    void OnEnable() => GetComponent<HouseNoise>().Emitted += Listen;
    void OnDisable() => GetComponent<HouseNoise>().Emitted -= Listen;
    void OnDestroy() { if (root) Destroy(root.gameObject); }

    AudioClip Pick(Cue cue)
    {
        int key = (int)cue;
        // Sorted at authoring. Variations are adjacent and numbered from zero.
        int start = starts[key], count = counts[key];
        previous[key] = (previous[key] + 1) % count;
        return clips[start + previous[key]];
    }

    void StartSource(int i, Bus bus, AudioClip clip, Vector3 where, float gain,
        float pitch = 1, bool loop = false, bool global = false)
    {
        var source = sources[i];
        source.Stop();
        source.outputAudioMixerGroup = groups[(int)bus];
        source.clip = clip;
        source.pitch = pitch;
        source.loop = loop;
        source.ignoreListenerPause = global;
        source.spatialBlend = global || bus == Bus.Music || i == Air ? 0 : .93f;
        source.transform.position = where;
        levels[i] = gain;
        Apply(i);
        source.Play();
    }

    void Apply(int i) => sources[i].volume = levels[i] * (i == A || i == B ? settings.Music : settings.Effects);

    float Transmission(Vector3 at) =>
        Mathf.Clamp01(noise.Received(new NoiseEvent(at, NoiseKind.Collision, gameObject, 1, 0), ears.position) *
                      (1 + .04f * Vector3.Distance(at, ears.position)));

    public AudioSource Play(Cue cue, Vector3 point, float gain = .55f, float pitch = 1)
    {
        Bus bus = cue switch {
            Cue.Carpet or Cue.Wood or Cue.Tile or Cue.Concrete or Cue.Stair or Cue.Cloth => Bus.Player,
            Cue.Shoe or Cue.Stir or Cue.Snore or Cue.Question or Cue.Rise or Cue.Breath or Cue.Sigh => Bus.Dad,
            _ => Bus.Household
        };
        int i = cursor;
        cursor = (cursor + 1) % Pool;
        if (sources[i] == fading) fading = null;
        if (sources[i] == handling) handling = null;
        if (bus == Bus.Dad || (point - ears.position).sqrMagnitude > 6) gain *= Transmission(point);
        StartSource(i, bus, Pick(cue), point, gain, pitch * (1 + .028f * Mathf.Sin(Time.time * 21)));
        return sources[i];
    }

    public void Fade(AudioSource source)
    {
        fading = source;
        fadingClip = source.clip;
    }

    public void Interrupt()
    {
        if (handling && handling.clip == handlingClip) handling.Stop();
        handling = null;
    }

    public void Arcade(AudioClip clip, Vector3 at, float gain)
    {
        int i = cursor;
        cursor = (cursor + 1) % Pool;
        if (sources[i] == fading) fading = null;
        StartSource(i, Bus.Household, clip, at, gain * Transmission(at));
    }

    void Listen(NoiseEvent e)
    {
        if (e.Kind == NoiseKind.Television) return;
        // Panel contacts and motor power follow actual motion, even under incident cooldown.
        if (e.Kind is NoiseKind.Door or NoiseKind.Microwave or NoiseKind.Refrigerator or NoiseKind.Drawer or NoiseKind.Cabinet) return;
        Cue cue = e.Kind switch
        {
            NoiseKind.Carpet => Cue.Carpet, NoiseKind.Tile => Cue.Tile,
            NoiseKind.Hardwood => Cue.Wood, NoiseKind.Stairs => Cue.Stair,
            NoiseKind.Concrete => Cue.Concrete, NoiseKind.Creak => Cue.Creak,
            NoiseKind.Slam => Cue.Slam, NoiseKind.Wrapper => e.Duration > .6f ? Cue.Unwrap : Cue.Crackle,
            NoiseKind.Alarm => Cue.Beep, NoiseKind.Pour => Cue.Pour, NoiseKind.Glass => Cue.Glass, _ => Cue.Thump
        };
        float volume = Mathf.Clamp(Mathf.Sqrt(e.Intensity) * .087f, .065f, .86f);
        var source = Play(cue, e.Position, volume, (int)cue <= (int)Cue.Stair ? 1 + volume * .36f : 1);
        if (e.Duration > 0 && (e.Kind == NoiseKind.Pour || e.Kind == NoiseKind.Wrapper))
        {
            handling = source;
            handlingClip = source.clip;
        }
    }

    public float Speak(int index, bool caught)
    {
        sources[Voice].Stop();
        var clip = recordings[index];
        if (!clip) return 2.55f;
        StartSource(Voice, Bus.Dialogue, clip, dad.Ear, .74f, global: caught);
        return clip.length;
    }

    public void Click() => StartSource(UI, Bus.UI, Pick(Cue.Handle), default, .14f, global: true);

    void ChangeTrack(int index)
    {
        if (track == index) return;
        track = index;
        if (index < 0) return;
        deck = deck == A ? B : A;
        // Until the score is recorded, use short nonmusical prop accents.
        var clip = score[index];
        StartSource(deck, Bus.Music, clip, default, index >= 3 ? .32f : .06f,
            loop: index < 3 && clip.length > 3, global: index >= 3);
    }

    public void Result(bool success)
    {
        ended = true;
        for (int i = 0; i < sources.Length; i++)
            if (i != Voice || !sources[i].ignoreListenerPause) sources[i].Stop();
        ChangeTrack(success ? 3 : 4);
    }

    void Update()
    {
        for (int i = 0; i < sources.Length; i++) Apply(i);
        if (!session.Active || ended) return;
        if (!running)
        {
            running = true;
            StartSource(Air, Bus.Environment, Pick(Cue.Air), default, .033f, loop: true);
            StartSource(Cooler, Bus.Environment, Pick(Cue.Cooler), fridge.Threshold, .062f, loop: true);
            nextRoom = Time.time + 17;
        }
        if (Time.time > nextRoom)
        {
            nextRoom = Time.time + 27 + 9 * Mathf.Sin(Time.time);
            StartSource(cursor, Bus.Environment, Pick(Cue.Creak), fridge.Threshold + Vector3.up * 3, .054f, .72f);
            cursor = (cursor + 1) % Pool;
        }
        if (fading && fading.clip == fadingClip)
        {
            int i = System.Array.IndexOf(sources, fading);
            levels[i] = Mathf.MoveTowards(levels[i], 0, Time.deltaTime * 5);
            if (levels[i] == 0) { fading.Stop(); fading = null; }
        }
        if (Time.time >= nextTransmission)
        {
            nextTransmission = Time.time + .25f;
            levels[Cooler] = .064f * Transmission(fridge.Threshold);
            levels[Motor] = .23f * Transmission(oven.transform.position);
            if (sources[Voice].isPlaying) sources[Voice].transform.position = dad.Ear;
        }
        shelf.intensity = fridge.Openness * 1.15f;
        shelf.enabled = shelf.intensity > .01f;
        if (seconds != oven.Seconds)
        {
            bool wasOn = seconds > 0;
            seconds = oven.Seconds;
            display.text = "0:0" + seconds;
            lamp.enabled = seconds > 0;
            if (!wasOn && lamp.enabled)
                StartSource(Motor, Bus.Household, Pick(Cue.Motor), oven.transform.position, .23f, loop: true);
            if (!lamp.enabled) sources[Motor].Stop();
        }
        ChangeTrack(dad.State switch {
            DadState.Stirring or DadState.Suspicious => 0,
            DadState.GettingUp or DadState.Investigating or DadState.Searching => 1,
            DadState.Pursuing => 2, _ => -1
        });
        for (int i = A; i <= B; i++)
        {
            float target = i != deck || track < 0 ? 0 : track == 2 ? .2f : dad.State == DadState.Stirring ? .08f : .13f;
            levels[i] = Mathf.MoveTowards(levels[i], target, Time.deltaTime * .36f);
            if (levels[i] == 0) sources[i].Stop();
        }
    }
}
