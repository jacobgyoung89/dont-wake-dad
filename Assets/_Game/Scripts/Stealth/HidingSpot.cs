using UnityEngine;

public sealed class HidingSpot : HouseAction
{
    [SerializeField] Transform view;
    [SerializeField] string instruction;
    [SerializeField] bool sleeping;
    [SerializeField] BoxCollider approach;
    public bool Sleeping => sleeping;
    public Transform View => view;
    public override string Prompt => instruction;

    public bool Accessible(ChildMotor motor)
    {
        return approach.bounds.Contains(motor.transform.position) &&
            !Physics.CheckSphere(view.position, 0.075f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
    }

    public bool InApproach(Vector3 point) => approach.bounds.Contains(point);

    public override void Use(Hand hand, bool careful) => hand.Motor.Conceal(this);
}
