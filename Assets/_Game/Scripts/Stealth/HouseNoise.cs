using System;
using System.Collections.Generic;
using UnityEngine;

public enum NoiseKind
{
    Carpet, Hardwood, Tile, Concrete, Stairs, Creak, Door, Slam, Refrigerator,
    Cabinet, Drawer, Drop, Collision, Wrapper, Microwave, Alarm, Glass, Pour, Television
}

public readonly struct NoiseEvent
{
    public readonly Vector3 Position;
    public readonly float Intensity, Timestamp, Duration;
    public readonly NoiseKind Kind;
    public readonly GameObject Source;

    public NoiseEvent(Vector3 point, NoiseKind kind, GameObject source, float strength, float duration)
    {
        Position = point;
        Kind = kind;
        Source = source;
        Intensity = Mathf.Clamp(strength, 0, 100);
        Timestamp = Time.time;
        Duration = Mathf.Max(0, duration);
    }
}

// Scene-local dispatcher. Audio and Dad are independent subscribers.
[RequireComponent(typeof(HouseSounds))]
public sealed class HouseNoise : MonoBehaviour
{
    [Header("Strength at source (0 to 100)")]
    [SerializeField] float carpet = 3, hardwood = 8, tile = 10, concrete = 11, stairs = 12;
    [SerializeField] float creak = 38, door = 21, slam = 87, refrigerator = 48, cabinet = 23, drawer = 19;
    [SerializeField] float drop = 77, collision = 51, wrapper = 42, microwave = 26, alarm = 100;
    [SerializeField] float crouchFactor = 0.18f, sprintFactor = 3.1f, carefulFactor = 0.22f;
    [SerializeField] float glass = 84, pour = 9;
    [Header("Transmission")]
    [SerializeField] float distanceLoss = 0.065f;
    [SerializeField, Range(0,1)] float throughWall = 0.82f, throughDoor = 0.70f, betweenFloors = 0.76f;
    readonly RaycastHit[] barriers = new RaycastHit[24];
    readonly Dictionary<(GameObject, NoiseKind), float> cooldowns = new();
    public NoiseEvent Last { get; private set; }
    public event Action<NoiseEvent> Emitted;

    public float Level(NoiseKind kind) => kind switch
    {
        NoiseKind.Carpet => carpet, NoiseKind.Hardwood => hardwood, NoiseKind.Tile => tile,
        NoiseKind.Concrete => concrete, NoiseKind.Stairs => stairs, NoiseKind.Creak => creak,
        NoiseKind.Door => door, NoiseKind.Slam => slam, NoiseKind.Refrigerator => refrigerator,
        NoiseKind.Cabinet => cabinet, NoiseKind.Drawer => drawer, NoiseKind.Drop => drop,
        NoiseKind.Collision => collision, NoiseKind.Wrapper => wrapper,
        NoiseKind.Microwave => microwave, NoiseKind.Television => 100, NoiseKind.Alarm => alarm,
        NoiseKind.Glass => glass, NoiseKind.Pour => pour, _ => 0
    };

    public void Foot(Vector3 point, NoiseKind kind, bool low, bool fast, GameObject source)
    {
        float factor = low ? crouchFactor : fast ? sprintFactor : 1;
        Emit(kind, source, point, factor);
    }

    public void Panel(NoiseKind kind, GameObject source, Vector3 point, bool careful)
        => Emit(kind, source, point, careful ? carefulFactor : 1);

    public void Emit(NoiseKind kind, GameObject source, Vector3 point, float factor = 1, float duration = 0)
    {
        var key = (source, kind);
        if (cooldowns.TryGetValue(key, out float until) && Time.time < until) return;
        cooldowns[key] = Time.time + Mathf.Max(0.14f, duration);
        Last = new NoiseEvent(point, kind, source, Level(kind) * factor, duration);
        Emitted?.Invoke(Last);
    }

    public float Received(NoiseEvent sound, Vector3 ear)
    {
        Vector3 from = sound.Position + Vector3.up * 0.12f;
        Vector3 ray = ear - from;
        float distance = ray.magnitude;
        float strength = sound.Intensity / (1 + distanceLoss * distance);
        // The two storeys meet at the landing. Ground-level sources include the
        // worktops, so compare the source height with the upstairs slab.
        if ((sound.Position.y >= 2.72f) != (ear.y >= 2.8f)) strength *= betweenFloors;
        int count = Physics.RaycastNonAlloc(from, ray.normalized, barriers, distance,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        int walls = 0, doors = 0;
        for (int i = 0; i < count; i++)
        {
            var c = barriers[i].collider;
            if (c.TryGetComponent<SoundBarrier>(out _)) walls++;
            else if (c.GetComponentInParent<MovingPanel>() is MovingPanel panel &&
                panel.gameObject != sound.Source && panel.IsPassage && !panel.IsOpen) doors++;
        }
        // Cap wall losses to allow indirect transmission down the hall.
        return strength * Mathf.Pow(throughWall, Mathf.Min(walls, 2)) * Mathf.Pow(throughDoor, Mathf.Min(doors, 2));
    }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying || Last.Source == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(Last.Position, Last.Intensity * 0.04f);
    }
#endif
}
