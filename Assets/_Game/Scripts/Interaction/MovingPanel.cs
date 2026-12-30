using UnityEngine;

public sealed class MovingPanel : HouseAction
{
    [SerializeField] float openingAngle = 94;
    [SerializeField, Min(1)] float degreesPerSecond = 155;
    [SerializeField, Range(0.1f, 0.9f)] float carefulFactor = 0.32f;
    [SerializeField] float drawerTravel;
    Quaternion closed;
    Vector3 origin;
    BoxCollider panel;
    float progress;
    bool opening, careful;
    [SerializeField] NoiseKind kind = NoiseKind.Door;
    [SerializeField] bool slams;
    HouseNoise actor;
    HouseSounds handle;
    public float Openness => Mathf.SmoothStep(0, 1, progress);
    public bool IsPassage => kind == NoiseKind.Door;
    public bool IsOpen => progress > 0.98f;
    public bool IsClosed => !opening && progress == 0;
    public bool Opening => opening;
    public BoxCollider Leaf => panel;
    public Vector3 Threshold => transform.parent.TransformPoint(origin + closed * Vector3.right * 0.48f);
    public Vector3 Normal => transform.parent.rotation * closed * Vector3.forward;
    public float Swing => openingAngle;

    public void CloseForDad()
    {
        actor = null;
        opening = false;
        careful = true;
    }

    public void AdmitDad(HouseSounds sounds)
    {
        if (opening) return;
        actor = null;
        opening = true;
        careful = false;
        handle = sounds;
        sounds.AtDoor(Threshold);
    }
    readonly Collider[] contacts = new Collider[12];
    public override string Prompt => opening ? "Close   /   F  Carefully" : "Open   /   F  Carefully";

    void Awake()
    {
        closed = transform.localRotation;
        origin = transform.localPosition;
        panel = GetComponentInChildren<BoxCollider>();
    }

    public override void Use(Hand hand, bool slow)
    {
        opening = !opening;
        careful = slow;
        actor = hand.Noise;
        if (opening) actor.Panel(kind, gameObject, panel.bounds.center, slow);
        handle = hand.Sounds;
        handle.Door(panel.bounds.center, kind, opening, slow);
    }

    void Update()
    {
        float target = opening ? 1 : 0;
        if (progress == target || Time.timeScale == 0) return;
        float delta = Time.deltaTime * degreesPerSecond * (careful ? carefulFactor : 1)
            / Mathf.Max(1, Mathf.Abs(openingAngle));
        float end = Mathf.MoveTowards(progress, target, delta);
        // Short sweeps stop at the player or a loose item. Use again to reverse.
        while (progress != end)
        {
            float next = Mathf.MoveTowards(progress, end, 0.012f);
            float eased = Mathf.SmoothStep(0, 1, next);
            Quaternion angle = closed * Quaternion.Euler(0, drawerTravel == 0 ? openingAngle * eased : 0, 0);
            Vector3 offset = closed * Vector3.forward * (drawerTravel * eased);
            Vector3 center = origin + offset + angle * panel.transform.localPosition;
            Quaternion world = transform.parent.rotation * angle;
            int count = Physics.OverlapBoxNonAlloc(transform.parent.TransformPoint(center),
                panel.transform.localScale * 0.5f + Vector3.one * 0.018f, contacts, world, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                if (contacts[i] is CharacterController || contacts[i].TryGetComponent<DadBrain>(out _)) return;
                if (!contacts[i].TryGetComponent<CarryItem>(out var loose)) continue;
                // Let Dad sweep a dropped prop aside, never a character.
                if (!actor && IsPassage && opening)
                {
                    Vector3 tangent = -Mathf.Sign(openingAngle) * panel.transform.forward;
                    loose.Nudge(tangent + panel.transform.right * .65f);
                }
                return;
            }
            transform.SetLocalPositionAndRotation(origin + offset, angle);
            progress = next;
            if (progress == 0 && handle && (!slams || careful)) handle.Shut(panel.bounds.center, kind, careful);
            if (progress == 0 && actor)
                actor.Panel(slams && !careful ? NoiseKind.Slam : kind, gameObject, Threshold + Vector3.up * 0.6f, careful);
        }
    }
}
