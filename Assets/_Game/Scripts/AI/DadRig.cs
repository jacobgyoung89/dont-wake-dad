using UnityEngine;

// Bone order is shared by the authoring tool, the bind poses and the pose solver.
public sealed class DadRig : MonoBehaviour
{
    public enum Joint
    {
        Hips, Spine, Chest, Neck, Head,
        LeftShoulder, LeftArm, LeftElbow, LeftWrist,
        RightShoulder, RightArm, RightElbow, RightWrist,
        LeftThigh, LeftKnee, LeftAnkle, RightThigh, RightKnee, RightAnkle,
        LeftEye, RightEye, LeftBrow, RightBrow, Mouth, Count
    }

    [SerializeField] Transform[] joints;
    [SerializeField] SkinnedMeshRenderer skin;
    public Transform this[Joint joint] => joints[(int)joint];
    public bool Complete
    {
        get
        {
            if (!skin || !skin.sharedMesh || !skin.sharedMaterial || !skin.enabled ||
                joints == null || joints.Length != (int)Joint.Count ||
                skin.sharedMesh.bindposes.Length != joints.Length) return false;
            var bones = skin.bones;
            if (bones.Length != joints.Length || skin.rootBone != joints[0]) return false;
            for (int i=0; i<joints.Length; i++)
                if (!joints[i] || joints[i]!=bones[i] || !joints[i].IsChildOf(transform)) return false;
            return true;
        }
    }
#if UNITY_EDITOR
    public void Bind(Transform[] bones, SkinnedMeshRenderer renderer)
    {
        joints = bones;
        skin = renderer;
    }
#endif
}
