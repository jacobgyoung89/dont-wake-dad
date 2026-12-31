using UnityEngine;
using UnityEngine.InputSystem;

// The player stays in the room. Only camera framing and input ownership change.
[DefaultExecutionOrder(-100)]
public sealed class OrbitStation : MonoBehaviour
{
    [SerializeField] MissionDefinition night;
    [SerializeField] Renderer screen;
    [SerializeField] GameObject controller;
    [SerializeField] Collider pad, console, tube, cabinet;
    [SerializeField] AudioClip[] effects;
    public MissionDefinition Night => night;
    public bool Complete => night && night.number == 2 && night.objectives.Length == 4 &&
        screen && screen.sharedMaterial && controller && pad && console && tube && cabinet &&
        effects != null && effects.Length == 5 && !System.Array.Exists(effects, clip => !clip);

    public bool Focused { get; private set; }
    public bool OwnsInput => Focused || released == Time.frameCount;
    public bool TV { get; private set; }
    public bool Power { get; private set; }
    public bool HasPad { get; private set; }
    public int Volume { get; private set; } = 1;
    public int Evidence => (TV ? 1 : 0) + (Power ? 1 : 0);
    public bool Ready => HasPad && Game.Won && Evidence == 0 && !hand.Held;
    public OrbitInvaders Game { get; private set; } = new();
    MissionSession session;
    Hand hand;
    Camera lens;
    HouseCues sound;
    HouseNoise noise;
    Quaternion prior;
    Texture2D pixels;
    Material picture;
    float fov, nextFrame, pulse, accumulator, noticeUntil;
    int released = -1;
    string notice;
    Vector3 At => screen.transform.position;
    public string Hint => Time.time < noticeUntil ? notice : Focused ?
        "A D   Steer      SPACE   Fire / retry      V   Volume      E / ESC   Leave" :
        !HasPad ? "Living room   /   Find the controller on the coffee table" :
        Game.Won ? Evidence == 0 ? "All off. Sneak back to bed." : "High score!   /   E   TV power      F   Console power" :
        "Aim at TV   /   E   Use      F   Console      V   Volume      Q   TV off";

    void Awake()
    {
        if (!Complete) throw new System.InvalidOperationException("Validate the saved Orbit station.");
        session = GetComponent<MissionSession>();
        lens = GetComponentInChildren<Camera>();
        hand = GetComponent<Hand>();
        noise = GetComponent<HouseNoise>();
        sound = GetComponent<HouseCues>();
        screen.enabled = false;
        pad.enabled = console.enabled = false;
    }

    void OnDestroy()
    {
        if (pixels) Destroy(pixels);
        if (picture) Destroy(picture);
    }

    void Notice(string message)
    {
        notice = message;
        noticeUntil = Time.time + 1.6f;
    }

    public void Exit()
    {
        if (!Focused) return;
        Focused = false;
        released = Time.frameCount;
        lens.fieldOfView = fov;
        lens.transform.localRotation = prior;
        if (TV) Draw();
    }

    void Draw()
    {
        if (!pixels)
        {
            pixels = new Texture2D(160,112,TextureFormat.RGBA32,false) { filterMode=FilterMode.Point, wrapMode=TextureWrapMode.Clamp };
            picture = screen.material;
            picture.mainTexture = pixels;
        }
        Game.Draw(pixels, Power, Focused, Volume);
    }

    void Feedback(int index)
    {
        if (Volume > 0 && TV) sound.Arcade(effects[index], At, Volume * .155f);
    }

    void ChangeVolume()
    {
        Volume = (Volume + 1) % 4;
        pulse = Time.time + 2;
        Notice(Volume switch {0=>"Muted",1=>"TV volume   /   Low",2=>"TV volume   /   Medium",_=>"TV volume   /   LOUD!"});
        Feedback(4);
        if (TV) Draw();
    }

    void Switch(bool television)
    {
        if (television) TV = !TV;
        else Power = !Power;
        screen.enabled = TV;
        sound.Play(Cue.Button, television ? At : console.bounds.center, .19f);
        if (television ? TV : Power)
        {
            pulse = Time.time + 2;
            noise.Emit(NoiseKind.Television, screen.gameObject, At, .1f);
            Feedback(4);
        }
        session.SetObjective(2, Game.Won && Evidence == 0);
        if (TV) Draw();
        Notice(television ? TV ? "Television on" : "Television off" : Power ? "Console on" : "Console off");
    }

    public string Context(Collider hit, bool use, bool alt, bool drop)
    {
        if (!session.Arcade || !hit) return null;
        if (hit == pad)
        {
            if (hand.Held) return "Put down the other item first";
            if (use)
            {
                HasPad = true;
                controller.SetActive(false);
                session.SetObjective(0, true);
                sound.Play(Cue.Grip, pad.transform.position, .31f);
                return "Controller ready";
            }
            return "E   Take controller";
        }
        if (hit != tube && hit != cabinet && hit != console) return null;
        if (hand.Held) return null;
        if (Keyboard.current?.vKey.wasPressedThisFrame == true) ChangeVolume();
        if (alt || (hit == console && use)) Switch(false);
        else if (drop && TV) Switch(true);
        else if (use)
        {
            if (!TV || Game.Won || !Power || !HasPad) Switch(true);
            else
            {
                Vector3 offset = At - lens.transform.position;
                if (offset.x < .89f || Mathf.Abs(offset.z) > .61f) return "Stand between the couch and table";
                Focused = true;
                prior = lens.transform.localRotation;
                fov = lens.fieldOfView;
                lens.transform.rotation = Quaternion.LookRotation(offset);
                lens.fieldOfView = 2 * Mathf.Atan(.45f / offset.magnitude) * Mathf.Rad2Deg;
                noticeUntil = 0;
                Draw();
                return null;
            }
        }
        if (hit == console) return Power ? "E   Console off" : "E   Console on";
        string verb = !TV ? "E   TV on" : HasPad && Power && !Game.Won ? "E   Play" : "E   TV off";
        return verb + (Power ? "     F   Console off" : "     F   Console on") + "     V   Vol " + Volume;
    }

    void Update()
    {
        if (!session.Active || !session.Arcade) return;
        if (!HasPad && !pad.enabled) pad.enabled = true;
        if (!console.enabled) console.enabled = true;
        if (TV && Power && Volume >= 2 && Time.time >= pulse)
        {
            bool loud = Volume == 3;
            pulse = Time.time + (loud ? 1.65f : 6.5f);
            noise.Emit(NoiseKind.Television, screen.gameObject, At, loud ? 1 : .42f);
            if (!Focused) Feedback(4);
        }
        if (!Focused) return;
        var k = Keyboard.current;
        if (k == null || k.escapeKey.wasPressedThisFrame || k.eKey.wasPressedThisFrame) { Exit(); return; }
        if (k.vKey.wasPressedThisFrame) ChangeVolume();
        if (Game.Lost && k.spaceKey.wasPressedThisFrame) Game.Retry();
        int move = (k.dKey.isPressed || k.rightArrowKey.isPressed ? 1 : 0) -
                   (k.aKey.isPressed || k.leftArrowKey.isPressed ? 1 : 0);
        accumulator += Time.deltaTime;
        while (accumulator >= 1f/60)
        {
            accumulator -= 1f/60;
            var cue = Game.Tick(1f/60, move, k.spaceKey.isPressed);
            if (cue != OrbitInvaders.Sound.None) Feedback((int)cue - 1);
        }
        session.Run.ArcadeBest = Mathf.Max(session.Run.ArcadeBest, Game.Score);
        if (Game.Won) session.SetObjective(1,true);
        if (Time.time >= nextFrame) { nextFrame = Time.time + 1f/40; Draw(); }
    }
}
