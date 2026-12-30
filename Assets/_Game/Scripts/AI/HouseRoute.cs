using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

// Build the small, fixed house once per scene load. All furniture is blocking,
// even when its top would otherwise count as a walkable surface.
public sealed class HouseRoute : MonoBehaviour
{
    [SerializeField] Transform architecture, furniture;
    [SerializeField] MovingPanel[] panels;
    [SerializeField] HouseSounds sounds;
    [SerializeField, Range(.16f, .32f)] float radius = .225f;
    [SerializeField, Min(1)] float blockedTimeout = 3;
    NavMeshData mesh;
    NavMeshDataInstance instance;
    NavMeshPath path;
    readonly Vector3[] points = new Vector3[96];
    int count, index;
    float waiting;
    public Vector3 Destination { get; private set; }
    public string Status { get; private set; } = "Resting";
    public bool Arrived => index >= count;
    public bool Blocked { get; private set; }
    public MovingPanel Door { get; private set; }

    void Awake()
    {
        path = new NavMeshPath();
        var sources = new List<NavMeshBuildSource>();
        foreach (Transform root in new[] { architecture, furniture })
        foreach (var box in root.GetComponentsInChildren<BoxCollider>())
        {
            if (!box.enabled || box.isTrigger) continue;
            bool floor = box.name is "Oak flooring" or "West carpet" or "East carpet" or "Front bridge"
                or "Landing" or "Concrete" or "Continuous stair collider";
            AddBox(sources, box.transform.TransformPoint(box.center), box.transform.rotation,
                Vector3.Scale(box.size, box.transform.lossyScale), floor);
        }
        // Reserve the fully opened leaf against the hinge side. A closed leaf
        // is handled during travel, so the solver can plan across a doorway.
        foreach (var p in panels)
        {
            if (!p.IsPassage) continue;
            var leaf = p.GetComponentInChildren<BoxCollider>();
            Quaternion rotation = p.transform.rotation * Quaternion.Euler(0, p.Swing, 0);
            AddBox(sources, p.transform.position + rotation * leaf.transform.localPosition,
                rotation, leaf.transform.lossyScale, false);
        }
        var settings = NavMesh.GetSettingsByID(0);
        settings.agentRadius = radius;
        settings.agentHeight = 1.78f;
        settings.agentClimb = .16f;
        settings.agentSlope = 45;
        settings.overrideVoxelSize = true;
        settings.voxelSize = .04f;
        settings.minRegionArea = .08f;
        mesh = NavMeshBuilder.BuildNavMeshData(settings, sources,
            new Bounds(new Vector3(3, 2, 5), new Vector3(18, 9, 14)), Vector3.zero, Quaternion.identity);
        if (!mesh) throw new System.InvalidOperationException("Could not build house navigation.");
        instance = NavMesh.AddNavMeshData(mesh);
    }

    static void AddBox(List<NavMeshBuildSource> sources, Vector3 center, Quaternion rotation, Vector3 size, bool floor)
    {
        sources.Add(new NavMeshBuildSource
        {
            shape = NavMeshBuildSourceShape.Box, size = size,
            transform = Matrix4x4.TRS(center, rotation, Vector3.one), area = floor ? 0 : 1
        });
    }

    void OnDestroy()
    {
        if (instance.valid) instance.Remove();
        if (mesh) Destroy(mesh);
    }

    public void Stop()
    {
        count = index = 0;
        waiting = 0;
        Blocked = false;
        Status = "Idle";
    }

    public bool Plan(Vector3 goal)
    {
        Stop();
        Destination = goal;
        if (!NavMesh.SamplePosition(transform.position, out var start, .6f, NavMesh.AllAreas))
            return Fail();
        // Project off countertops and furniture, then try nearby points on this storey.
        for (int i = 0; i < 9; i++)
        {
            Vector3 probe = goal;
            if (i > 0) probe += Quaternion.Euler(0, 45 * i, 0) * Vector3.forward * .95f;
            if (!NavMesh.SamplePosition(probe, out var hit, 1.24f, NavMesh.AllAreas) ||
                Mathf.Abs(hit.position.y - goal.y) > 1.1f) continue;
            if (!NavMesh.CalculatePath(start.position, hit.position, NavMesh.AllAreas, path) ||
                path.status != NavMeshPathStatus.PathComplete) continue;
            count = path.GetCornersNonAlloc(points);
            if (count >= points.Length) continue;
            Destination = hit.position;
            Status = "Walking";
            return true;
        }
        return Fail();
    }

    bool Fail()
    {
        count = index = 0;
        Blocked = true;
        Status = "Blocked";
        return false;
    }

    bool WaitForPanel(Vector3 position, Vector3 direction, float stride)
    {
        Door = null;
        foreach (var p in panels)
        {
            var offset = p.Threshold - position;
            if (offset.sqrMagnitude > 4 || Mathf.Abs(offset.y) > 1.1f) continue;
            if (p.IsPassage && !p.IsOpen && offset.sqrMagnitude < 1.7f)
            {
                Vector3 a = position;
                for (int i = index; i < count; i++)
                {
                    var b = points[i];
                    float side = Vector3.Dot(p.Threshold - a, p.Normal);
                    float across = Vector3.Dot(b - a, p.Normal);
                    if (Mathf.Abs(across) > .001f && side / across is >= 0 and <= 1 &&
                        (a + (b - a) * (side / across) - p.Threshold).sqrMagnitude < .36f)
                    {
                        Door = p;
                        p.AdmitDad(sounds);
                        return true;
                    }
                    if ((b - position).sqrMagnitude > 4) break;
                    a = b;
                }
            }
            // Also guard against a moving leaf crossing the path from the side.
            var middle = position + Vector3.up * (p.IsPassage ? .9f : .72f);
            var toward = p.Leaf.ClosestPoint(middle + direction * stride) - middle;
            if (toward.sqrMagnitude > Mathf.Pow(radius + stride, 2) || Vector3.Dot(toward, direction) <= 0) continue;
            if (p.IsPassage) { Door = p; p.AdmitDad(sounds); }
            else p.CloseForDad();
            return true;
        }
        return false;
    }

    public void Travel(float speed, float dt)
    {
        if (Arrived) return;
        Vector3 here = transform.position;
        while (index < count && (points[index] - here).sqrMagnitude < .0036f) index++;
        if (Arrived) { Status = "Arrived"; return; }
        Vector3 delta = points[index] - here;
        Vector3 flat = Vector3.ProjectOnPlane(delta, Vector3.up);
        if (flat.sqrMagnitude < .0004f) { index++; return; }
        float stride = Mathf.Min(Mathf.Min(speed * dt, .12f), flat.magnitude);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(flat), 330 * dt);
        if (WaitForPanel(here, flat.normalized, stride))
        {
            Status = "Doorway";
            waiting += dt;
            if (waiting > blockedTimeout) Fail();
            return;
        }
        Vector3 next = here + flat.normalized * stride;
        if (!NavMesh.SamplePosition(next, out var floor, .22f, NavMesh.AllAreas))
        {
            Fail();
            return;
        }
        // Follow ramp elevation even when the straight path crosses several triangles.
        next.y = floor.position.y;
        transform.position = next;
        waiting = 0;
        Status = "Walking";
    }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Vector3 last = transform.position;
        for (int i = index; i < count; i++)
        {
            Gizmos.DrawLine(last, points[i]);
            last = points[i];
        }
    }
#endif
}
