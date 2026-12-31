using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(HouseSounds))]
public sealed class Hand : MonoBehaviour
{
    [SerializeField, Range(1, 3)] float reach = 1.85f;
    public HouseSounds Sounds { get; private set; }
    public HouseNoise Noise { get; private set; }
    public ChildMotor Motor { get; private set; }
    public string Prompt { get; private set; }
    Transform eyes;
    CarryItem held;
    SnackKit snacks;
    OrbitStation station;
    MissionSession session;
    public CarryItem Held => held;
    Vector3 dropPoint, placePoint;
    bool canDrop, canPlace;
    float blockedUntil, taken;
    Vector3 pickup, previous;

    void Awake()
    {
        Sounds = GetComponent<HouseSounds>();
        Noise = GetComponent<HouseNoise>();
        Motor = GetComponent<ChildMotor>();
        station = GetComponent<OrbitStation>();
        session = GetComponent<MissionSession>();
        snacks = GetComponent<SnackKit>();
        eyes = GetComponentInChildren<Camera>().transform;
    }

    public void Take(CarryItem item)
    {
        if (held) return;
        held = item;
        item.Hold(true);
        item.Rustle(Noise);
        Sounds.Handle(item, true);
        taken = Time.time;
        pickup = item.transform.position;
    }

    void LateUpdate()
    {
        if (station.OwnsInput) { Prompt = null; return; }
        var keys = Keyboard.current;
        if (Time.timeScale == 0 || keys == null) return;
        Aim(keys.eKey.wasPressedThisFrame, keys.fKey.wasPressedThisFrame, keys.qKey.wasPressedThisFrame);
    }

    internal void Aim(bool use, bool careful, bool drop)
    {
        Prompt = null;
        if (Motor.Hideout)
        {
            Prompt = Motor.Hideout.Sleeping ? "E  Get out of bed" : "E  Leave cover";
            if (Time.time < blockedUntil) Prompt = "Exit blocked";
            if (use)
            {
                if (!Motor.Leave()) blockedUntil = Time.time + 1;
                else if (held) held.Show(true);
            }
            return;
        }
        Vector3 start = eyes.position;
        bool hit = Physics.Raycast(start, eyes.forward, out var info, reach, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        HouseAction action = hit ? info.collider.GetComponentInParent<HouseAction>() : null;
        if (action is HidingSpot hide && (!hide.Accessible(Motor) || held && info.normal.y > .98f &&
            !(hide.Sleeping && snacks.HasGlass))) action = null;
        if (held)
        {
            float motion = Mathf.Clamp01(Vector3.Distance(previous, start) / Mathf.Max(.001f, Time.deltaTime * 2));
            previous = start;
            Vector3 aim = start + eyes.forward * .54f + eyes.right * .225f
                - eyes.up * (.192f + motion * .009f * Mathf.Sin(Time.time * 11));
            // Input always uses the original safe release pose, even on the pickup frame.
            Vector3 release = start + eyes.forward * .56f + eyes.right * .21f - eyes.up * .21f;
            canDrop = Clear(start, release, out dropPoint);
            aim = Vector3.Lerp(pickup, aim, Mathf.SmoothStep(0, 1, (Time.time - taken) * 6));
            bool visible = Clear(start, aim, out var grip);
            held.Show(visible);
            held.MoveTo(visible ? grip : start);
        }
        if (session.Arcade)
        {
            Prompt = station.Context(info.collider, use, careful, drop);
            if (station.Focused) return;
        }
        else Prompt = snacks.Context(action, info, use, careful, drop);
        if (Prompt != null) return;
        if (held)
        {
            canPlace = hit && !action && info.normal.y > 0.98f && Supported(start, info);
            if (drop && canDrop || use && canPlace)
            {
                Stow(drop ? dropPoint : placePoint, drop);
                return;
            }
            if (action is CarryItem) action = null;
            if (canPlace) Prompt = "E  Place     Q  Drop";
            else if (canDrop) Prompt = "Q  Drop";
        }
        if (!action) return;
        Prompt = "E  " + action.Prompt;
        if (use || (careful && action is MovingPanel))
        {
            action.Use(this, careful);
            if (Motor.Hideout && held) held.Show(false);
        }
    }

    public bool CanStow(Vector3 point) => held && Clear(eyes.position, point, out var safe) &&
        (safe - point).sqrMagnitude < .0001f;

    public void Stow(Vector3 point, bool dropped = false)
    {
        held.MoveTo(point);
        held.Show(true);
        held.Release(dropped, Noise);
        if (!dropped) Sounds.Handle(held, false);
        held = null;
    }

    bool Clear(Vector3 start, Vector3 aim, out Vector3 point)
    {
        Vector3 direction = aim - start;
        Vector3 size = held.Half + Vector3.one * 0.006f;
        float distance = direction.magnitude;
        if (Physics.BoxCast(start, size, direction.normalized, out var block, Quaternion.identity,
            distance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            distance = Mathf.Max(0, block.distance - 0.01f);
        point = start + direction.normalized * distance;
        return distance > 0.32f && !Physics.CheckBox(point, size, Quaternion.identity, ~0, QueryTriggerInteraction.Ignore);
    }

    bool Supported(Vector3 start, RaycastHit surface)
    {
        var half = held.Half;
        Vector3 target = surface.point + Vector3.up * (half.y + 0.014f);
        if (!Clear(start, target, out placePoint) || (placePoint - target).sqrMagnitude > 0.0001f) return false;
        for (int x = -1; x <= 1; x += 2)
            for (int z = -1; z <= 1; z += 2)
            {
                Vector3 corner = surface.point + new Vector3(x * half.x, 0.04f, z * half.z);
                if (!Physics.Raycast(corner, Vector3.down, out var support, 0.06f,
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
                    || support.collider != surface.collider) return false;
            }
        return true;
    }
}
