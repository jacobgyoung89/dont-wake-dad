using UnityEngine;
using J = DadRig.Joint;
using static UnityEngine.Mathf;
using static UnityEngine.Vector3;

// A distance-driven pose graph. The authored rig is a passenger of the NavMesh root.
// Keep the original pivots serialized so scene links survive the art migration.
public sealed class DadPose : MonoBehaviour
{
    [SerializeField] Transform hips, leftLeg, rightLeg, leftArm, rightArm, head, mattress;
    [SerializeField, Range(1.05f,1.6f)] float stride = 1.28f;
    [SerializeField, Range(.06f,.18f)] float footLift = .106f;
    [SerializeField, Range(1.5f,3)] float settleTime = 2.25f;
    [SerializeField, Range(12,48)] float scanAngle = 33;
    DadBrain dad;
    DadRig rig;
    Vector3 before, doorPoint;
    Quaternion facing;
    float phase, weight, run, sit, rise, reach, caught, doorSide, blink, rub;
    float priorYaw, turn, headYaw, stair;
    public const float Reprimand = 1.72f;
    public float Reaction => caught;
    Transform B(J joint) => rig[joint];

    static readonly int Contact = Shader.PropertyToID("_DadContact");

    void OnDisable() => Shader.SetGlobalVector(Contact,Vector4.zero);

    void Awake()
    {
        dad = GetComponent<DadBrain>();
        rig = GetComponentInChildren<DadRig>();
        if (!rig || !rig.Complete)
            throw new System.InvalidOperationException("Dad requires the saved Second Shift rig. Reopen Prototype_House.");
        before = transform.position;
        facing = transform.rotation;
        priorYaw = transform.eulerAngles.y;
        ApplyPose(0);
    }

    static float Ease(float start, float end, float value) =>
        Mathf.SmoothStep(0,1,InverseLerp(start,end,value));

    void LateUpdate()
    {
        bool reprimand = dad.State == DadState.Caught;
        if (!reprimand && Time.timeScale == 0) return;
        if (caught >= Reprimand) return;
        float dt = reprimand ? Time.unscaledDeltaTime : Time.deltaTime;
        if (reprimand) caught = Min(Reprimand,caught+dt);
        ApplyPose(dt);
        if (reprimand)
        {
            Transform eyes = dad.ChildEyes;
            Vector3 direction = B(J.Head).position + up*.075f - eyes.position;
            if (direction.sqrMagnitude > .01f)
                eyes.rotation = Quaternion.RotateTowards(eyes.rotation,Quaternion.LookRotation(direction),dt*265);
        }
    }

    void ApplyPose(float dt)
    {
        var state = dad.State;
        bool onFoot = dad.OnFoot || state == DadState.Caught;
        bool waking = state == DadState.GettingUp;
        bool suspicious = state == DadState.Suspicious;
        bool disturbed = state == DadState.Stirring;
        bool searching = state == DadState.Searching;
        float t = Time.time, age = dad.StateTime;
        float breath = Sin(t*1.78f);
        float startled = disturbed ? Sin(PI*Clamp01(age/1.28f)) : 0;
        float scold = Ease(0,.56f,caught);
        if (onFoot) rise = 1;
        else if (waking) rise = Max(rise,Clamp01(age / dad.RiseDuration));
        else rise = MoveTowards(rise,0,dt/settleTime);
        sit = MoveTowards(sit, suspicious || waking || rise>.16f ? 1 : 0,dt*1.34f);
        float seated = Ease(0,1,sit);
        float pivot = Ease(.06f,.62f,rise);
        float stand = Ease(.58f,.98f,rise);
        float strain = Sin(PI*Ease(.45f,.94f,rise));
        var travel = transform.position-before;
        before = transform.position;
        float distance = new Vector2(travel.x,travel.z).magnitude;
        if (!onFoot || distance>.35f) distance=0;
        float yaw = transform.eulerAngles.y;
        float yawChange = DeltaAngle(priorYaw,yaw);
        priorYaw = yaw;
        turn = Lerp(turn,Clamp(yawChange/Max(.001f,220*dt),-1,1),dt*10);
        bool moving = distance>.0001f;
        weight = MoveTowards(weight,moving?1:0,dt*6.5f);
        run = MoveTowards(run,state==DadState.Pursuing?1:0,dt*4);
        var pos = transform.position;
        bool steps = pos.x>4.25f && pos.x<5.7f && pos.z>1.72f && pos.z<6.14f;
        stair = MoveTowards(stair,steps?1:0,dt*7);
        float length = Lerp(stride+run*.42f,1.075f,stair);
        int support = FloorToInt(phase * 2);
        phase = Repeat(phase+distance/length+(!moving?Abs(yawChange)/245:0),1);
        if (moving && dad.OnFoot && support != FloorToInt(phase * 2)) dad.Contact(steps);
        float swing = Sin(phase*PI*2), bob = Cos(phase*PI*4);
        var target = transform.rotation;
        if (state==DadState.Caught) {
            var delta=ProjectOnPlane(dad.ChildEyes.position-pos,up);
            if (delta.sqrMagnitude>.001f) target=Quaternion.LookRotation(delta);
        }
        facing = Quaternion.RotateTowards(facing,target,dt*475);
        var heading = Quaternion.Slerp(Quaternion.Euler(0,180,0),Quaternion.Euler(0,105,0),pivot);
        heading = Quaternion.Slerp(heading,facing,stand);
        var rest = mattress.position + up*(-.027f+.005f*breath);
        var edge = mattress.position+new Vector3(.72f,-.124f,-.253f);
        var pelvis = Lerp(rest,edge,pivot) + up*(.024f*strain);
        float floor = pos.y>.98f ? 2.8f : 0;
        if (steps) floor=Clamp((pos.z-1.8f)*2.8f/4.3f+.06f,0,2.8f);
        var standing = new Vector3(pos.x,floor+.875f+.006f*breath-weight*(.023f+.021f*bob)-stair*.04f,pos.z);
        standing += facing*right*(swing*.024f*weight);
        // Keep the skin inside the rails. The route capsule stays on its authored path.
        standing.x = Lerp(standing.x,Clamp(standing.x,4.85f,5.1f),stair);
        pelvis = Lerp(pelvis,standing,stand);
        Shader.SetGlobalVector(Contact,new Vector4(pelvis.x,pelvis.y,pelvis.z,1));
        float lie = 1-pivot;
        var hip = B(J.Hips);
        hip.SetPositionAndRotation(pelvis,heading*Quaternion.Euler(-90*lie,5*swing*weight,1.8f*swing*weight));
        float hunch = Lerp(7,15,run)+stair*5-5*scold;
        float tilt = (seated*79+startled*8)*lie+strain*17+stand*hunch;
        B(J.Spine).localRotation=Quaternion.Euler(tilt*.74f,0,0);
        B(J.Chest).localRotation=Quaternion.Euler(tilt*.26f+breath*.85f,-12*swing*weight+turn*8,turn*4+startled*6);
        // Let the upper body lead a search turn. Do not feed visual look angles into sight.
        float look = searching?Sin(age*2.17f)*scanAngle:suspicious?-38:disturbed?-19*startled:turn*14;
        if (state==DadState.Caught) look=0;
        headYaw=Lerp(headYaw,look,dt*6);
        B(J.Neck).localRotation=Quaternion.Euler(3+seated*lie*7,headYaw*.38f,0);
        B(J.Head).localRotation=Quaternion.Euler(4-stand*hunch*.62f+5*scold+2*Sin(caught*6)*scold,
            headYaw*.62f-17*(1-seated)*lie,4*Sin(t*.71f)*lie+scold*7+(searching?6:0));

        bool door=dad.Route && dad.Route.Status=="Doorway" && dad.Route.Door;
        if (door){
            var panel=dad.Route.Door;
            doorPoint=panel.transform.TransformPoint(new Vector3(.86f,1.01f,0));
            if(reach<.05f)doorSide=Dot(doorPoint-pos,facing*right)>0?1:-1;
        }
        reach=MoveTowards(reach,door?1:0,dt*5);
        float gesture = searching?Ease(.3f,.86f,age)*(1-Ease(1.18f,1.75f,age)):0;
        rub=MoveTowards(rub,gesture,dt*4);
        for(int side=-1;side<=1;side+=2){
            Step(side,heading,length,stand,pivot,steps);
            Arm(side,heading,stand,seated,scold,startled);
        }
        blink=MoveTowards(blink,suspicious||waking||onFoot||rise>.2f?1:0,dt*6);
        Expression(suspicious,searching,startled,scold);

    }

    // Solve a two-link chain in the plane selected by the elbow or knee pole.
    void Bend(J joint,Vector3 end,Vector3 pole,Quaternion basis,float a,float b)
    {
        Transform root=B(joint), middle=B(joint+1);
        var delta=end-root.position;
        var dir=delta.normalized;
        float d=Clamp(delta.magnitude,Abs(a-b)+.005f,a+b-.0005f);
        float x=(a*a+d*d-b*b)/(2*d);
        Vector3 offset=ProjectOnPlane(pole,dir).normalized*Sqrt(Max(0,a*a-x*x));
        Vector3 upper=dir*x+offset;
        root.rotation=Quaternion.FromToRotation(basis*down,upper)*basis;
        middle.rotation=Quaternion.FromToRotation(basis*down,dir*d-upper)*basis;
    }

    void Step(int s,Quaternion heading,float length,float stand,float pivot,bool steps)
    {
        J thigh=s<0?J.LeftThigh:J.RightThigh;
        var ankle=B(thigh+2);
        float f=Repeat(phase+(s<0?.5f:0),1);
        float stance=Lerp(.52f,.385f,run*(1-stair));
        float swing=Clamp01((f-stance)/(1-stance));
        float lift=Sin(PI*swing);
        float z=length*stance*(f<stance?.5f-f/stance:Ease(0,1,swing)-.5f);
        Vector3 foot=transform.position+facing*new Vector3(s*(.123f-run*.021f),0,.028f+z*weight);
        float y=transform.position.y>1?2.8f:0;
        if(steps || stair>.3f)
            y=Clamp(Ceil((foot.z-1.8f)/.26875f)*.175f,0,2.8f);
        foot.y=y+.084f+lift*(footLift+.105f*run+.115f*stair)*weight+lift*Abs(turn)*.077f;
        foot.x = Lerp(foot.x,Clamp(foot.x,4.7f,5.25f),stair);
        Vector3 seat=mattress.position+new Vector3(1.065f,-.756f,-.356f-s*.12f);
        foot=Lerp(seat,foot,stand);
        Vector3 bed=B(thigh).position+heading*new Vector3(.039f*s,-.066f,.793f);
        var goal=Lerp(bed,foot,pivot);
        goal.y+=Sin(pivot*PI)*.224f;
        var basis=heading*Quaternion.Euler(-90*(1-pivot),0,0);
        Bend(thigh,goal,basis*forward+heading*right*s*.09f,basis,.414f,.402f);
        ankle.rotation=heading*Quaternion.Euler(-78*(1-pivot)+weight*lift*Lerp(31,-17,swing),s*7,0);
    }

    void Arm(int s,Quaternion heading,float stand,float seated,float scold,float startled)
    {
        J arm=s<0?J.LeftArm:J.RightArm;
        float swing=-Cos(2*PI*phase)*s*weight;
        float reachWeight=s==doorSide?reach:0;
        B(arm-1).localRotation=Quaternion.Euler(0,-s*reachWeight*18,-s*(3+run*7+startled*8));
        var shoulder=B(arm).position;
        var elbow=heading*new Vector3(s*.57f,-.1f,-1);
        var hand=shoulder+heading*new Vector3(s*.069f,-.546f+.107f*run+.037f*Abs(swing),.069f+swing*(.213f+.089f*run));
        var chest=B(J.Chest);
        var resting=chest.TransformPoint(s<0
            ? new Vector3(-.118f,-.21f,.25f+startled*.055f)
            : new Vector3(.34f,-.484f,-.033f+startled*.06f));
        var seatedHand=B(J.Hips).position+heading*new Vector3(s*.284f,.119f,.248f);
        var target=Lerp(Lerp(resting,seatedHand,seated),hand,stand);
        if(s<0)target=Lerp(target,B(J.Head).TransformPoint(new Vector3(-.115f,.192f,.219f)),rub);
        target=Lerp(target,doorPoint,reachWeight);
        target=Lerp(target,B(J.Hips).position+heading*new Vector3(s*.246f,.091f,.104f),scold);
        elbow=Lerp(heading*new Vector3(s*.7f,-1,.05f),elbow,stand);
        elbow=Lerp(elbow,heading*new Vector3(s,-.3f,-.05f),scold);
        Bend(arm,target,elbow,heading,.303f,.265f);
        var wrist=B(arm+2);
        wrist.localRotation=Quaternion.Euler(6*(1-stand),-s*(15+scold*33),s*12*scold);
        var relaxed=heading*Quaternion.Euler(0,s<0?61:-9,0)*Quaternion.Euler(-90,0,0);
        wrist.rotation=Quaternion.Slerp(relaxed,wrist.rotation,Max(seated,stand));
    }

    void Expression(bool suspicious,bool searching,float startled,float scold)
    {
        float blinkCycle=Repeat(Time.time,4.73f);
        float lids=1-Ease(.01f,.091f,blinkCycle)*(1-Ease(.11f,.223f,blinkCycle));
        float wide=suspicious?1.1f:searching?.88f:.77f;
        float open=blink*lids*(wide+.29f*run-.19f*scold);
        for(int s=-1;s<=1;s+=2){
            var eye=B(s<0?J.LeftEye:J.RightEye);
            eye.localScale=new Vector3(1,Max(.003f,open),Lerp(.25f,1,Clamp01(open*3)));
            var brow=B(s<0?J.LeftBrow:J.RightBrow);
            float offset=suspicious?(s<0?.028f:.009f):searching&&s>0?.019f:-.009f*(scold+run);
            brow.localPosition=Lerp(brow.localPosition,new Vector3(.067f*s,.203f+offset-startled*.009f,.153f),.24f);
            brow.localRotation=Quaternion.Euler(0,0,s*(scold*17+run*15+startled*11-(suspicious?10:0)));
        }
        B(J.Mouth).localScale=new Vector3(1-.29f*(1-blink),.35f+.7f*(1-blink)+startled+run*.6f+scold*.8f*Abs(Sin(caught*11)),1);
    }
}
