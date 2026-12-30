using UnityEngine;
using UnityEngine.InputSystem;

// Night 01 keeps cookies in pajama pockets. Milk travels in the physical glass.
public sealed class SnackKit : MonoBehaviour
{
    [SerializeField] CarryItem packet, glass, carton;
    [SerializeField] MovingPanel fridge, cupboard;
    [SerializeField] Transform fridgeInterior, fill, stream, seal, cartonArt;
    [SerializeField] CarryItem[] looseItems;
    [SerializeField] float quickSeconds = .28f, carefulSeconds = 1.25f, pourSeconds = 1.45f;
    public bool Open { get; private set; }
    public int Count { get; private set; }
    public bool Filled { get; private set; }
    public bool HasGlass => hand.Held == glass;
    public bool Ready => Count == session.Definition.cookies && Filled && HasGlass;
    public float Progress => task == Task.None ? 0 : Mathf.Clamp01((Time.time - began) / duration);
    enum Task { None, Open, Seal, Pour }
    Task task;
    float began, duration;
    Vector3 slot, packetHome;
    Hand hand;
    Transform label;
    MissionSession session;

    void Awake()
    {
        hand = GetComponent<Hand>();
        session = GetComponent<MissionSession>();
        if (!packet || !glass || !carton || !fridge || !cupboard || !fridgeInterior ||
            !fill || !stream || !seal || !cartonArt || !cartonArt.IsChildOf(carton.transform) ||
            looseItems == null || looseItems.Length == 0 || System.Array.Exists(looseItems, item => !item))
            throw new System.InvalidOperationException("Incomplete SnackKit. Validate the saved Prototype_House scene.");
        label = cartonArt.GetComponentInChildren<TextMesh>(true).transform;
        slot = carton.transform.position;
        packetHome = packet.transform.position;
        ShowFill(0);
        stream.gameObject.SetActive(false);
        seal.gameObject.SetActive(false);
    }

    void LateUpdate()
    {
        // The built-in text shader also draws the back of the carton label.
        bool visible = Vector3.Dot(label.forward, label.position - hand.Motor.Eyes.position) > 0;
        if (label.gameObject.activeSelf != visible) label.gameObject.SetActive(visible);
    }

    public int Evidence()
    {
        int count = fridge.IsClosed ? 0 : 1;
        if (!cupboard.IsClosed) count++;
        if (Open || hand.Held == packet || Vector3.Distance(packet.transform.position, packetHome) > .33f) count++;
        Vector3 local = fridgeInterior.InverseTransformPoint(carton.transform.position);
        if (hand.Held == carton || Mathf.Abs(local.x) > .36f || Mathf.Abs(local.z) > .36f ||
            local.y < .08f || local.y > 1.84f) count++;
        foreach (var item in looseItems) if (item.LeftDropped) count++;
        return count;
    }

    void ShowFill(float fraction)
    {
        fill.gameObject.SetActive(fraction > 0);
        fill.localScale = new Vector3(.106f, .073f * fraction, .106f);
        fill.localPosition = Vector3.up * (-.082f + .073f * fraction);
    }

    bool CanPour()
    {
        Vector3 pos = glass.transform.position;
        return pos.y > .38f && pos.y < 1.4f && !glass.LeftDropped &&
            Physics.Raycast(pos, Vector3.down, out var support, glass.Half.y + .055f,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) &&
            support.normal.y > .98f && !support.rigidbody &&
            !Physics.CheckBox(pos + Vector3.up * .31f, new Vector3(.17f, .165f, .13f),
                Quaternion.identity, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
    }

    void StartAction(Task action, bool slow)
    {
        task = action;
        began = Time.time;
        duration = action == Task.Pour ? pourSeconds : slow ? carefulSeconds : quickSeconds;
        if (action == Task.Pour)
            hand.Noise.Emit(NoiseKind.Pour, glass.gameObject, glass.transform.position, 1, duration);
        else
            hand.Noise.Emit(NoiseKind.Wrapper, packet.gameObject, packet.transform.position,
                (slow ? .18f : 1) * (action == Task.Seal ? .45f : 1), duration);
    }

    void AnimatePour(float progress)
    {
        var pos = glass.transform.position;
        var right = Vector3.ProjectOnPlane(hand.Motor.Eyes.right, Vector3.up).normalized;
        float tilt = Mathf.SmoothStep(0, 1, progress * 5);
        carton.Show(true);
        carton.MoveTo(pos + right * .18f + Vector3.up * .32f);
        cartonArt.rotation = Quaternion.AngleAxis(tilt * 98, Vector3.Cross(Vector3.up, -right));
        var top = pos + right * .18f + Vector3.up * .32f + cartonArt.up * .12f;
        var bottom = pos + Vector3.up * Mathf.Lerp(-.082f, .06f, Mathf.InverseLerp(.16f, 1, progress));
        stream.gameObject.SetActive(progress > .16f);
        stream.position = (top + bottom) / 2;
        stream.up = (top - bottom).normalized;
        stream.localScale = new Vector3(.024f, (top - bottom).magnitude / 2, .024f);
        ShowFill(Mathf.InverseLerp(.16f, 1, progress));
    }

    void EndAction(bool complete)
    {
        if (task == Task.Pour)
        {
            Filled = complete;
            stream.gameObject.SetActive(false);
            cartonArt.localRotation = Quaternion.identity;
            ShowFill(complete ? 1 : 0);
            if (complete) session.SetObjective(1, true);
        }
        else if (complete)
        {
            Open = task == Task.Open;
            seal.gameObject.SetActive(Open);
            if (Open && Count == 0)
            {
                Count = session.Definition.cookies;
                session.SetObjective(0, true);
            }
        }
        task = Task.None;
    }

    // A null result hands the ray back to the ordinary one-object interaction.
    public string Context(HouseAction action, RaycastHit hit, bool use, bool careful, bool drop)
    {
        if (task != Task.None)
        {
            bool pouring = task == Task.Pour;
            if (drop || (pouring ? action != glass || hand.Held != carton || !CanPour() : action != packet))
            {
                EndAction(false);
                return "Interrupted";
            }
            if (pouring) AnimatePour(Progress);
            if (Progress >= 1) EndAction(true);
            return pouring ? "Pouring milk" : "Handling wrapper";
        }
        if (drop) return null;
        if (action == packet)
        {
            if (!hand.Held && Keyboard.current?.gKey.wasPressedThisFrame == true) hand.Take(packet);
            else if (use || careful) StartAction(Open ? Task.Seal : Task.Open, careful);
            string verb = Open ? "Seal packet" : Count > 0 ? "Reopen packet" : "Take cookies";
            return "E  " + verb + "     F  Quietly" + (!hand.Held ? "     G  Move" : "");
        }
        if (hand.Held == carton)
        {
            if (action == glass)
            {
                if (Filled) return "Glass full  /  Put the carton back";
                if (!CanPour()) return "Set the glass on a clear counter";
                if (use) StartAction(Task.Pour, false);
                return "E  Pour milk";
            }
            if (fridge.IsOpen && hit.collider && hit.collider.transform.IsChildOf(fridgeInterior))
            {
                if (!hand.CanStow(slot)) return "Clear the milk shelf";
                if (use) hand.Stow(slot);
                return "E  Return milk";
            }
        }
        if (action == glass && !hand.Held && Filled)
        {
            if (use) hand.Take(glass);
            return "E  Take full glass";
        }
        return null;
    }
}
