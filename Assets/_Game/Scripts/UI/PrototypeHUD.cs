using UnityEngine;
using UnityEngine.InputSystem;

// Do not auto-create an unconfigured mission on an older scene during script reload.
[RequireComponent(typeof(Hand))]
public sealed class PrototypeHUD : MonoBehaviour
{
    [SerializeField] DadBrain dad;
    Hand hand;
    MissionSession mission;
    MissionView view;
    bool debug;
    public bool Failed => mission.Run.Ended && !mission.Run.Success;
    public void Caught() => mission.Finish(false);

    void Awake()
    {
        hand = GetComponent<Hand>();
        mission = GetComponent<MissionSession>();
        view = GetComponent<MissionView>();
    }

    void Update()
    {
        var keys = Keyboard.current;
        if (keys == null || mission.Station.OwnsInput) return;
        if (keys.escapeKey.wasPressedThisFrame) { mission.Back(); return; }
        if (mission.Active)
        {
            if ((Application.isEditor || Debug.isDebugBuild) && keys.f3Key.wasPressedThisFrame) debug = !debug;
            if (keys.tabKey.wasPressedThisFrame) view.ShowObjectives();
            return;
        }
        if (mission.Page == MissionPage.Selection && keys.digit2Key.wasPressedThisFrame) mission.Choose(2);
        else if (keys.enterKey.wasPressedThisFrame)
        {
            if (mission.Page == MissionPage.Menu) mission.SelectMission();
            else if (mission.Page == MissionPage.Selection) mission.Choose(1);
            else if (mission.Page == MissionPage.Briefing) mission.Begin();
            else if (mission.Page is MissionPage.Settings or MissionPage.Paused) mission.Back();
        }
        if (mission.Page is MissionPage.Paused or MissionPage.Results)
        {
            if (keys.rKey.wasPressedThisFrame) mission.Reload(true);
            else if (keys.mKey.wasPressedThisFrame) mission.Reload(false);
        }
    }

    void LateUpdate()
    {
        if (mission.Active) view.GameplayText(hand.Prompt, dad.Subtitle);
    }

    void OnGUI()
    {
        if (!debug || !mission.Active || Event.current.type != EventType.Repaint) return;
        var e = hand.Noise.Last;
        GUI.color = new Color(.035f, .055f, .09f, .87f);
        GUI.DrawTexture(new Rect(10, 223, 382, 150), Texture2D.whiteTexture);
        GUI.color = Color.white;
        GUI.Label(new Rect(24, 232, 365, 140),
            $"{dad.State}   Awareness {dad.Awareness:F1} / 100\n" +
            $"Last  {(e.Source ? e.Kind.ToString() : "none")}    {e.Intensity:F1}  >  {dad.Heard:F1}\n" +
            $"Investigating  {dad.Target:F1}\n" +
            $"Destination  {dad.Route.Destination:F1}\n" +
            $"Sight  {dad.SeesPlayer}    Hidden  {hand.Motor.Hideout != null}\n" +
            $"Route  {dad.Route.Status}");
    }
}
