using UnityEngine;

public sealed class HouseSounds : MonoBehaviour
{
    HouseCues cues;
    void Awake() => cues = GetComponent<HouseCues>();

    public void AtDoor(Vector3 point) => Door(point, NoiseKind.Door, true, false);

    public void Door(Vector3 point, NoiseKind kind, bool opening, bool careful)
    {
        float gain = careful ? .16f : .42f;
        cues.Play(kind == NoiseKind.Refrigerator ? Cue.Seal : Cue.Handle, point, gain, opening ? 1 : .84f);
        var cue = kind switch {
            NoiseKind.Drawer => Cue.Drawer, NoiseKind.Cabinet => Cue.Cabinet,
            NoiseKind.Refrigerator => Cue.Fridge, _ => Cue.Hinge
        };
        cues.Play(cue, point, kind == NoiseKind.Refrigerator ? gain * 1.35f : gain, careful ? .7f : 1.07f);
    }

    public void Shut(Vector3 point, NoiseKind kind, bool careful) =>
        cues.Play(kind == NoiseKind.Refrigerator ? Cue.Fridge : Cue.Latch, point, careful ? .11f : .44f, .86f);

    public void Handle(CarryItem item, bool take) =>
        cues.Play(item.Contact, item.transform.position, take ? .17f : .23f, take ? 1.11f : .9f);
}
