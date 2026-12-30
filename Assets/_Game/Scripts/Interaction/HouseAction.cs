using UnityEngine;

public abstract class HouseAction : MonoBehaviour
{
    public abstract string Prompt { get; }
    public abstract void Use(Hand hand, bool careful);
}
