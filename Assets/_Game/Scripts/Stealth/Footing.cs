using UnityEngine;

[RequireComponent(typeof(HouseNoise))]
public sealed class Footing : MonoBehaviour
{
    [SerializeField] BoxCollider[] tileZones, creakyBoards;
    [SerializeField, Min(0.2f)] float boardCooldown = 2.2f;
    HouseNoise noise;
    float[] ready;
    public NoiseKind Surface { get; private set; }
    void Awake()
    {
        noise = GetComponent<HouseNoise>();
        ready = new float[creakyBoards.Length];
    }

    public NoiseKind MaterialAt(Vector3 point)
    {
        foreach (var zone in tileZones)
            if (zone.bounds.Contains(point)) return NoiseKind.Tile;
        if (point.y >= 2.79f) return NoiseKind.Carpet;
        if (point.x < 0) return NoiseKind.Concrete;
        if (point.y > 0.09f) return NoiseKind.Stairs;
        return NoiseKind.Hardwood;
    }

    public void Travel(Vector3 before, Vector3 after, bool step, bool low, bool fast)
    {
        Vector3 delta = after - before;
        if (delta.sqrMagnitude < 0.0000001f) return;
        Surface = MaterialAt(after);
        // Test the swept foot segment independently of the stride timer.
        for (int i = 0; i < creakyBoards.Length; i++)
        {
            Bounds area = creakyBoards[i].bounds;
            if (Time.time < ready[i] || area.Contains(before)) continue;
            if (!area.IntersectRay(new Ray(before, delta.normalized), out float t) || t > delta.magnitude) continue;
            ready[i] = Time.time + boardCooldown;
            noise.Foot(after, NoiseKind.Creak, low, fast, creakyBoards[i].gameObject);
            return;
        }
        if (step) noise.Foot(after, Surface, low, fast, gameObject);
    }
}
