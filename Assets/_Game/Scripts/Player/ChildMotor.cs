using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController), typeof(HouseSounds))]
public sealed class ChildMotor : MonoBehaviour
{
    [SerializeField, Range(0.01f, 0.5f)] float sensitivity = 0.105f;
    [SerializeField] float walkSpeed = 2.15f, sprintSpeed = 4.1f, crouchSpeed = 1.12f;
    [SerializeField] float standingEye = 1.28f, crouchedEye = 0.72f;
    [SerializeField, Min(0.5f)] float sprintSeconds = 4;
    CharacterController body;
    Footing footing;
    public bool Low => eyes.localPosition.y < standingEye - 0.13f;
    public Transform Eyes => eyes;
    public HidingSpot Hideout { get; private set; }
    Vector3 exit;
    Quaternion facing;
    float previousPitch;
    public Vector3 Entrance => exit;
    public event System.Action<HidingSpot> Entering;
    Transform eyes;
    Vector3 velocity;
    OrbitStation station;
    Camera lens;
    float field, settle;
    void Tuck(bool entering)
    {
        GetComponent<HouseCues>().Play(Cue.Cloth, eyes.position, entering ? .32f : .25f, entering ? .86f : 1.08f);
        settle = .26f;
    }

    void LateUpdate()
    {
        if (settle <= 0) return;
        settle = Mathf.Max(0, settle - Time.deltaTime);
        lens.fieldOfView = field - 4 * Mathf.SmoothStep(0, 1, settle / .26f);
    }

    float pitch, fall, stamina, stride;
    bool exhausted;
    public float Sensitivity { get => sensitivity; set => sensitivity = Mathf.Clamp(value, .01f, .5f); }

    void Awake()
    {
        body = GetComponent<CharacterController>();
        station = GetComponent<OrbitStation>();
        lens = GetComponentInChildren<Camera>();
        field = lens.fieldOfView;
        eyes = lens.transform;
        // Footing needs scene-specific board and tile colliders. An empty component cannot provide them.
        if (!TryGetComponent(out footing))
            throw new System.InvalidOperationException("Player is missing Footing. Reopen Prototype_House from disk.");
        stamina = sprintSeconds;
        Resize(standingEye);
    }

    void Update()
    {
        var keys = Keyboard.current;
        if (station.OwnsInput || Time.timeScale == 0 || keys == null || Mouse.current == null) return;
        Vector2 look = Mouse.current.delta.ReadValue() * sensitivity;
        Vector2 input = new Vector2((keys.dKey.isPressed ? 1 : 0) - (keys.aKey.isPressed ? 1 : 0),
            (keys.wKey.isPressed ? 1 : 0) - (keys.sKey.isPressed ? 1 : 0));
        Tick(input, look, keys.leftCtrlKey.isPressed || keys.cKey.isPressed, keys.leftShiftKey.isPressed, Time.deltaTime);
    }

    void Resize(float eye)
    {
        body.height = eye + 0.14f;
        body.center = Vector3.up * (body.height * 0.5f);
        eyes.localPosition = Vector3.up * eye;
    }

    internal void Tick(Vector2 input, Vector2 look, bool crouch, bool run, float dt)
    {
        if (Hideout)
        {
            transform.Rotate(0, look.x, 0);
            pitch = Mathf.Clamp(pitch - look.y, -55, 55);
            eyes.localRotation = Quaternion.Euler(pitch, 0, 0);
            return;
        }
        transform.Rotate(0, look.x, 0);
        pitch = Mathf.Clamp(pitch - look.y, -85, 85);
        eyes.localRotation = Quaternion.Euler(pitch, 0, 0);
        // Player lives on Ignore Raycast. Only test the space above the current capsule.
        float eye = eyes.localPosition.y;
        if (!crouch && eye < standingEye)
        {
            Vector3 head = transform.position + Vector3.up * (body.height - body.radius);
            crouch = Physics.CheckCapsule(head, head + Vector3.up * (standingEye - eye),
                body.radius, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        }
        float next = Mathf.MoveTowards(eye, crouch ? crouchedEye : standingEye, dt * 3);
        if (next != eye) Resize(next);

        bool moving = input.sqrMagnitude > 0;
        bool sprint = moving && run && !crouch && !exhausted;
        stamina = Mathf.Clamp(stamina + dt * (sprint ? -1 : 0.6f), 0, sprintSeconds);
        if (stamina <= 0) exhausted = true;
        if (stamina >= sprintSeconds * 0.5f) exhausted = false;
        float speed = crouch ? crouchSpeed : sprint ? sprintSpeed : walkSpeed;
        Vector3 wish = transform.TransformDirection(new Vector3(input.x, 0, input.y)).normalized;
        velocity = Vector3.MoveTowards(velocity, wish * speed, dt * (moving ? 23 : 54));
        // Downward bias follows the stair slope even at full sprint.
        fall = body.isGrounded ? -4 : Mathf.Max(-20, fall - 18 * dt);
        var before = transform.position;
        body.Move((velocity + Vector3.up * fall) * dt);
        if (!body.isGrounded) return;
        stride += Vector3.ProjectOnPlane(transform.position - before, Vector3.up).magnitude;
        bool step = stride >= (crouch ? 0.58f : sprint ? 1.04f : 0.82f);
        if (step) stride = 0;
        footing.Travel(before, transform.position, step, crouch, sprint);
    }

    public void Conceal(HidingSpot spot)
    {
        if (Hideout || !spot.Accessible(this)) return;
        exit = transform.position;
        facing = transform.rotation;
        previousPitch = pitch;
        Entering?.Invoke(spot);
        Hideout = spot;
        Tuck(true);
        body.enabled = false;
        velocity = Vector3.zero;
        stride = fall = pitch = 0;
        transform.SetPositionAndRotation(spot.View.position, spot.View.rotation);
        eyes.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
    }

    public bool Leave()
    {
        if (!Hideout) return false;
        // A loose object can settle on the entry point. Only move sideways
        // within the same approach, with clear headroom and a supporting floor.
        Vector3 point = exit;
        if (!RoomToLeave(point))
        {
            bool found = false;
            for (int i = 0; i < 8; i++)
            {
                point = exit + Quaternion.Euler(0, 45 * i, 0) * Vector3.forward * .38f;
                if (!Hideout.InApproach(point) || !RoomToLeave(point)) continue;
                if (Physics.Linecast(exit + Vector3.up * .46f, point + Vector3.up * .46f,
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) continue;
                found = true;
                break;
            }
            if (!found) return false;
        }
        transform.SetPositionAndRotation(point, facing);
        pitch = previousPitch;
        eyes.localRotation = Quaternion.Euler(pitch, 0, 0);
        Resize(crouchedEye);
        body.enabled = true;
        Hideout = null;
        Tuck(false);
        return true;
    }

    bool RoomToLeave(Vector3 point)
    {
        Vector3 foot = point + Vector3.up * (body.radius + .03f);
        return !Physics.CheckCapsule(foot, point + Vector3.up * (crouchedEye + .14f - body.radius),
            body.radius - .01f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
            && Physics.Raycast(foot, Vector3.down, body.radius + .16f,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
    }
}
