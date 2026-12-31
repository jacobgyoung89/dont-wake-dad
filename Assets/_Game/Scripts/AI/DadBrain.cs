using UnityEngine;

public enum DadState
{
    Sleeping, Stirring, Suspicious, GettingUp, Investigating, Searching, Pursuing, ReturningToBed, Caught
}

[RequireComponent(typeof(HouseRoute), typeof(CapsuleCollider), typeof(DadPose))]
public sealed class DadBrain : MonoBehaviour
{
    [SerializeField] ChildMotor child;
    [SerializeField] Transform pillow;
    [Header("Sleep")]
    [SerializeField] float stir = 25, suspect = 50, wake = 75, hearingFloor = 5, hearingGain = 1.95f;
    [SerializeField] float decay = 4.8f, quietDelay = 1.8f, warningTime = 1.35f, getUpTime = 2.15f;
    [Header("Search")]
    [SerializeField] float walkSpeed = 1.48f, pursuitSpeed = 2.96f, searchDuration = 9, redirectLevel = 12;
    [SerializeField] float locationError = .68f, repathInterval = .38f;
    [Header("Vision")]
    [SerializeField] float viewDistance = 8, fieldOfView = 104, exposureTime = .68f, catchDistance = 1.04f;
    [SerializeField] float lostDelay = 1.25f, catchDelay = .55f;
    [SerializeField] bool showGizmos;
    public DadState State { get; private set; }
    public event System.Action<DadState, DadState> Transition;
    public float Awareness { get; private set; }
    public float Heard { get; private set; }
    public bool SeesPlayer { get; private set; }
    public string Subtitle => Time.time < subtitleUntil ? line : null;
    public float StateTime => Time.time - changed;
    public float RiseDuration => getUpTime;
    public Transform ChildEyes => child.Eyes;
    public Vector3 Target { get; private set; }
    public HouseRoute Route { get; private set; }
    public bool OnFoot => State is DadState.Investigating or DadState.Searching or DadState.Pursuing or DadState.ReturningToBed;
    public Vector3 Ear => OnFoot ? transform.position + Vector3.up * 1.57f : pillow.position;
    HouseNoise noise;
    HouseCues audioCues;
    CapsuleCollider body;
    Vector3 bedside, lastSeen;
    Quaternion resting;
    float changed, lastNoise, lastStrength, nextCheck, nextRoute, nextSearch, nextSnore, lastSight;
    float exposure, nextLine, subtitleUntil, lastRedirect;
    bool committed;
    int searchIndex, breaths;
    int[] takes = new int[12];
    bool homeLine;
    string line;
    HidingSpot witnessed;
    AudioSource snore;
    AudioClip snoreClip;

    void Awake()
    {
        Route = GetComponent<HouseRoute>();
        body = GetComponent<CapsuleCollider>();
        body.enabled = false;
        noise = child.GetComponent<HouseNoise>();
        audioCues = child.GetComponent<HouseCues>();
        bedside = Target = transform.position;
        resting = transform.rotation;
        changed = Time.time;
    }

    void OnEnable()
    {
        noise.Emitted += Hear;
        child.Entering += Witness;
    }

    void OnDisable()
    {
        noise.Emitted -= Hear;
        child.Entering -= Witness;
    }

    void Hear(NoiseEvent e)
    {
        if (State == DadState.Caught) return;
        Heard = noise.Received(e, Ear);
        if (Heard <= hearingFloor) return;
        if (e.Kind == NoiseKind.Television && Heard > 12) Say(Remark.Television);
        if (e.Kind == NoiseKind.Alarm) Say(Remark.Alarm);
        if (!OnFoot)
        {
            float increment = (Heard - hearingFloor) * hearingGain;
            if (Heard >= lastStrength || Time.time - lastNoise > 2) Remember(e);
            lastNoise = Time.time;
            Awareness = Mathf.Min(100, Awareness + increment);
            committed |= Awareness >= wake;
            if (State == DadState.Sleeping && Awareness >= stir) Change(DadState.Stirring);
            return;
        }
        if (State == DadState.Pursuing || Heard < redirectLevel || Time.time - lastRedirect < 1.3f) return;
        lastRedirect = Time.time;
        Remember(e);
        Change(DadState.Investigating);
    }

    void Remember(NoiseEvent e)
    {
        lastStrength = Heard;
        Vector3 point = e.Position;
        if (e.Kind != NoiseKind.Stairs && e.Kind != NoiseKind.Creak)
            point.y = point.y >= 2.72f ? 2.8f : 0;
        // Stable error per incident. No subsequent polling of the source.
        float angle = e.Timestamp * 3.74f;
        Target = point + locationError * new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle));
    }

    void Say(Remark context)
    {
        bool caught = context == Remark.Caught;
        if (!caught && Time.time < nextLine) return;
        int key = (int)context;
        if (caught) takes[key] = Time.frameCount % 3;
        int count = caught && !child.GetComponent<MissionSession>().Arcade ? 3 : 2;
        int index = (context == Remark.Television ? 23 : key * 2) + takes[key]++ % count;
        line = DadLines.Text[index];
        subtitleUntil = Time.time + audioCues.Speak(index, caught);
        nextLine = subtitleUntil + .82f;
    }

    public void Contact(bool stair)
    {
        Vector3 point = transform.position + Vector3.up * .13f;
        bool fast = State == DadState.Pursuing;
        audioCues.Play(Cue.Shoe, point, fast ? .82f : .62f, stair ? .92f : point.y > 2.8f ? .84f : 1.04f);
        if (stair) audioCues.Play(Cue.Stair, point, .25f, .76f);
    }

    void Change(DadState next)
    {
        var old = State;
        Transition?.Invoke(State, next);
        State = next;
        changed = Time.time;
        body.enabled = OnFoot;
        Route.Stop();
        if (!OnFoot) { exposure = 0; SeesPlayer = false; }
        if (snore && snore.clip == snoreClip) audioCues.Fade(snore);
        snore = null;
        switch (next)
        {
            case DadState.Sleeping:
                committed = false;
                nextSnore = Time.time + 1;
                lastStrength = 0;
                witnessed = null;
                transform.SetPositionAndRotation(bedside, resting);
                break;
            case DadState.Stirring:
                audioCues.Play(Cue.Stir, Ear);
                Say(Remark.Stir);
                break;
            case DadState.Suspicious:
                audioCues.Play(Cue.Question, Ear);
                Say(Remark.Suspect);
                break;
            case DadState.GettingUp:
                audioCues.Play(Cue.Rise, Ear, .81f);
                Say(Remark.Rise);
                break;
            case DadState.Investigating:
                Route.Plan(Target);
                audioCues.Play(Cue.Question, Ear, .41f, .88f);
                Say(old == DadState.Pursuing ? Remark.Lost : Remark.Investigate);
                break;
            case DadState.Searching:
                searchIndex = 0;
                nextSearch = Time.time + 1.1f;
                Say(Remark.Search);
                break;
            case DadState.Pursuing:
                nextRoute = Time.time + repathInterval;
                Route.Plan(lastSeen);
                Say(Remark.Chase);
                break;
            case DadState.ReturningToBed:
                audioCues.Play(Cue.Sigh, Ear);
                Say(Remark.Empty);
                homeLine = true;
                Route.Plan(bedside);
                nextRoute = Time.time + 1;
                break;
            case DadState.Caught:
                Say(Remark.Caught);
                child.GetComponent<PrototypeHUD>().Caught();
                break;
        }
    }

    void SleepTick()
    {
        if (!committed && State != DadState.GettingUp && Time.time - lastNoise > quietDelay)
        {
            Awareness = Mathf.Max(0, Awareness - decay * Time.deltaTime);
            lastStrength = Mathf.Max(0, lastStrength - 10 * Time.deltaTime);
        }
        if (State == DadState.Sleeping && Time.time >= nextSnore)
        {
            bool soft = ++breaths % 4 == 0;
            snore = audioCues.Play(soft ? Cue.Breath : Cue.Snore, Ear, soft ? .3f : .73f);
            snoreClip = snore.clip;
            nextSnore = Time.time + 3.22f + .17f * Mathf.Sin(breaths * 2.3f);
        }
        if (State == DadState.GettingUp)
        {
            if (StateTime >= getUpTime) Change(DadState.Investigating);
            return;
        }
        if (StateTime < warningTime) return;
        if (State == DadState.Stirring && Awareness >= suspect) Change(DadState.Suspicious);
        else if (State == DadState.Suspicious && Awareness >= wake) Change(DadState.GettingUp);
        else if (State == DadState.Suspicious && Awareness < suspect - 9) Change(DadState.Stirring);
        else if (State == DadState.Stirring && Awareness < stir - 8) Change(DadState.Sleeping);
    }

    bool Clear(Vector3 point) => !Physics.Linecast(Ear, point, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);

    internal bool Visible(out float focus)
    {
        focus = 0;
        if (!OnFoot || child.Hideout) return false;
        Vector3 target = child.Eyes.position;
        Vector3 offset = target - Ear;
        float distance = offset.magnitude;
        if (distance > viewDistance * (child.Low ? .78f : 1)) return false;
        float facing = Vector3.Dot(transform.forward, Vector3.ProjectOnPlane(offset, Vector3.up).normalized);
        float edge = Mathf.Cos(fieldOfView * .5f * Mathf.Deg2Rad);
        if (facing < edge) return false;
        focus = Mathf.Lerp(.32f, 1, Mathf.InverseLerp(edge, 1, facing));
        if (child.Low) focus *= .57f;
        return Clear(target) || Clear(Vector3.Lerp(child.transform.position, target, .62f));
    }

    void Witness(HidingSpot cover)
    {
        if (!Visible(out _) || (exposure < .16f && Vector3.Distance(Ear, child.Eyes.position) > 3.4f)) return;
        witnessed = cover;
        lastSeen = Target = child.transform.position;
        lastSight = Time.time;
        if (State != DadState.Pursuing) Change(DadState.Pursuing);
        else Route.Plan(lastSeen);
    }

    void Look()
    {
        if (witnessed && child.Hideout != witnessed) witnessed = null;
        SeesPlayer = Visible(out float focus);
        if (SeesPlayer)
        {
            exposure += .1f * focus;
            lastSight = Time.time;
            lastSeen = child.transform.position;
            if (State != DadState.Pursuing)
            {
                if (exposure >= exposureTime) Change(DadState.Pursuing);
                else if (exposure > .14f) Say(Remark.Suspect);
            }
        }
        else exposure = Mathf.Max(0, exposure - .13f);
        if (State != DadState.Pursuing) return;
        Target = lastSeen;
        float distance = Vector3.Distance(transform.position, lastSeen);
        if ((SeesPlayer || witnessed && Clear(lastSeen + Vector3.up)) && distance <= catchDistance && StateTime >= catchDelay)
        {
            Change(DadState.Caught);
            return;
        }
        if (!SeesPlayer && !witnessed && Time.time - lastSight >= lostDelay)
        {
            exposure = 0;
            Change(DadState.Investigating);
            return;
        }
        if (witnessed && (Route.Blocked || Time.time - lastSight > 12))
        {
            witnessed = null;
            Change(DadState.Searching);
            return;
        }
        if (SeesPlayer && Time.time >= nextRoute)
        {
            nextRoute = Time.time + repathInterval;
            Route.Plan(lastSeen);
        }
    }

    void Update()
    {
        if (Time.timeScale == 0 || State == DadState.Caught) return;
        if (!OnFoot) { SleepTick(); return; }
        if (Time.time >= nextCheck)
        {
            nextCheck = Time.time + .1f;
            Look();
            if (!OnFoot) return;
        }
        float dt = Time.deltaTime;
        Vector3 start = transform.position;
        // A glimpse draws his attention. Pause the route while confirming it,
        // otherwise a search turn can carry the entire player out of view.
        if (SeesPlayer && State != DadState.Pursuing)
        {
            Vector3 glance = Vector3.ProjectOnPlane(lastSeen - start, Vector3.up);
            if (glance.sqrMagnitude > .001f)
                transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(glance), 125 * dt);
            return;
        }
        if (State == DadState.Pursuing && Vector3.Distance(start, lastSeen) < .74f)
        {
            Vector3 facing = Vector3.ProjectOnPlane(lastSeen - start, Vector3.up);
            if (facing.sqrMagnitude > .001f) transform.rotation = Quaternion.LookRotation(facing);
        }
        else Route.Travel(State == DadState.Pursuing ? pursuitSpeed : walkSpeed, dt);
        if (State == DadState.Investigating && (Route.Arrived || StateTime > 28))
            Change(DadState.Searching);
        else if (State == DadState.Searching)
        {
            if (StateTime >= searchDuration) { Change(DadState.ReturningToBed); return; }
            if (!Route.Arrived) return;
            transform.Rotate(0, 62 * dt, 0);
            if (Time.time < nextSearch) return;
            nextSearch = Time.time + 2.7f;
            Vector3 offset = Quaternion.Euler(0, 137 * searchIndex++, 0) * Vector3.forward * 1.65f;
            Route.Plan(transform.position + offset);
        }
        else if (State == DadState.ReturningToBed)
        {
            if (StateTime > 5 && homeLine) { Say(Remark.Return); homeLine = false; }
            Awareness = Mathf.Max(0, Awareness - decay * dt);
            if (!Route.Arrived) return;
            if (Vector3.Distance(transform.position, bedside) < .33f)
            {
                Awareness = Mathf.Min(Awareness, stir * .35f);
                Change(DadState.Sleeping);
            }
            else if (Time.time >= nextRoute)
            {
                nextRoute = Time.time + 2;
                Route.Plan(bedside);
            }
        }
    }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        if (!showGizmos || !Application.isPlaying) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(Target, .3f);
        Gizmos.color = SeesPlayer ? Color.red : Color.green;
        for (int i = -1; i <= 1; i += 2)
            Gizmos.DrawRay(Ear, Quaternion.Euler(0, i * fieldOfView * .5f, 0) * transform.forward * viewDistance);
    }
#endif
}
