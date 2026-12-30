using UnityEngine;

// The pelvis, limbs and head are independent pivots on the blockout model.
public sealed class DadPose : MonoBehaviour
{
    [SerializeField] Transform hips, leftLeg, rightLeg, leftArm, rightArm, head, mattress;
    DadBrain dad;
    Vector3 before;
    float cycle, weight, upright, sitting;
    Transform[] eyes;
    bool closed;

    void Awake()
    {
        dad = GetComponent<DadBrain>();
        var parts = new System.Collections.Generic.List<Transform>();
        foreach (Transform part in head)
            if (part.name is "Eye" or "Pupil") parts.Add(part);
        eyes = parts.ToArray();
        before = transform.position;
        hips.SetPositionAndRotation(mattress.position, mattress.rotation);
    }

    void LateUpdate()
    {
        if (Time.timeScale == 0) return;
        bool asleep = dad.State is DadState.Sleeping or DadState.Stirring;
        if (asleep != closed)
        {
            closed = asleep;
            foreach (var part in eyes) part.gameObject.SetActive(!closed);
        }
        float dt = Time.deltaTime;
        bool up = dad.OnFoot || dad.State == DadState.Caught;
        bool rising = dad.State == DadState.GettingUp;
        float travel = Vector3.Distance(transform.position, before);
        before = transform.position;
        cycle += travel * 4.3f;
        weight = Mathf.MoveTowards(weight, travel > .001f ? 1 : 0, dt * 6);
        upright = Mathf.MoveTowards(upright, up || rising && dad.StateTime > 1 ? 1 : 0, dt * 1.4f);
        sitting = Mathf.MoveTowards(sitting, rising || dad.State == DadState.Suspicious ? 1 : 0, dt * 1.7f);
        float breath = Mathf.Sin(Time.time * 2) * .012f;
        float shift = dad.State == DadState.Stirring ? Mathf.Sin(dad.StateTime * 4) * 8 : 0;
        Vector3 stand = transform.position + Vector3.up * (.88f + Mathf.Abs(Mathf.Sin(cycle)) * weight * .035f);
        hips.position = Vector3.Lerp(mattress.position + Vector3.up * (breath - .045f), stand, upright);
        Quaternion bed = mattress.rotation * Quaternion.Euler(sitting * 79, 0, shift);
        hips.rotation = Quaternion.Slerp(bed, transform.rotation, upright);
        float swing = Mathf.Sin(cycle) * 26 * weight;
        float bend = sitting * 79 * (1 - upright);
        leftLeg.localRotation = Quaternion.Euler(swing - bend, 0, 0);
        rightLeg.localRotation = Quaternion.Euler(-swing - bend, 0, 0);
        leftArm.localRotation = Quaternion.Euler(-swing - 6, 0, -8);
        rightArm.localRotation = Quaternion.Euler(swing - 6, 0, 8);
        head.localRotation = Quaternion.Euler(5, dad.State == DadState.Searching ? Mathf.Sin(Time.time * 3) * 30 : shift, 0);
    }
}
