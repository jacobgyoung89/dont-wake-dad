using UnityEngine;

[RequireComponent(typeof(BoxCollider), typeof(Rigidbody))]
public sealed class CarryItem : HouseAction
{
    public override string Prompt => "Pick up " + gameObject.name;
    public Cue Contact => glass ? Cue.Glass : name == "milk carton" ? Cue.Carton : Cue.Grip;
    public Vector3 Half => box.size * 0.5f;
    BoxCollider box;
    Rigidbody body;
    Renderer[] parts;
    [SerializeField] bool crinkles;
    [SerializeField] HouseNoise noise;
    float nextImpact;
    bool dropped;
    [SerializeField] bool glass;
    public bool LeftDropped { get; private set; }

    public void Rustle(HouseNoise bus)
    {
        if (crinkles) bus.Emit(NoiseKind.Wrapper, gameObject, transform.position);
    }

    public void Release(bool drop, HouseNoise bus)
    {
        noise = bus;
        dropped = LeftDropped = drop;
        nextImpact = Time.time + (drop ? 0 : 0.25f);
        Hold(false);
    }

    public void Nudge(Vector3 direction)
    {
        if (body.isKinematic || body.linearVelocity.sqrMagnitude > .32f) return;
        body.AddForce(direction.normalized * .65f, ForceMode.VelocityChange);
        nextImpact = Time.time + .4f;
    }

    void OnCollisionEnter(Collision impact)
    {
        if (!noise || Time.time < nextImpact || body.isKinematic) return;
        float speed = impact.relativeVelocity.magnitude;
        bool release = dropped;
        dropped = false;
        if (speed < 0.85f) return;
        // One event per pair and impact, even if two loose items collide.
        if (impact.collider.TryGetComponent<CarryItem>(out var other))
        {
            if (!release && (other.dropped || other.nextImpact > Time.time)) return;
            other.nextImpact = Time.time + 0.6f;
        }
        nextImpact = Time.time + 0.6f;
        noise.Emit(glass ? NoiseKind.Glass : release ? NoiseKind.Drop : NoiseKind.Collision, gameObject,
            transform.position, Mathf.Clamp(speed / 3.6f, 0.25f, 1.25f));
    }

    void Awake()
    {
        box = GetComponent<BoxCollider>();
        body = GetComponent<Rigidbody>();
        parts = GetComponentsInChildren<Renderer>(true);
    }

    public override void Use(Hand hand, bool careful) => hand.Take(this);

    public void Hold(bool value)
    {
        if (value) LeftDropped = false;
        body.isKinematic = value;
        if (value) body.rotation = Quaternion.identity;
        box.enabled = !value;
    }

    public void Show(bool visible)
    {
        foreach (var part in parts) part.enabled = visible;
    }

    public void MoveTo(Vector3 position) => body.position = position;
}
