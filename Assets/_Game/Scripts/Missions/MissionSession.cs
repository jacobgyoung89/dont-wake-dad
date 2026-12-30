using UnityEngine;
using UnityEngine.SceneManagement;

public enum MissionPage { Menu, Settings, Briefing, Playing, Paused, Results }

[RequireComponent(typeof(Hand), typeof(ChildMotor), typeof(NightSettings))]
public sealed class MissionSession : MonoBehaviour
{
    [SerializeField] MissionDefinition mission;
    [SerializeField] DadBrain dad;
    public string Reaction => dad.Subtitle;
    public MissionDefinition Definition => mission;
    public MissionPage Page { get; private set; }
    public MissionRun Run { get; private set; }
    public string BestKey => NightSettings.Key + ".mission." + mission.number;
    public SnackKit Snacks { get; private set; }
    public bool Active => Page == MissionPage.Playing;
    MissionView view;

    ChildMotor motor;
    HouseNoise bus;
    NightSettings settings;
    bool fromPause, loading, subscribed;
    float reprimand;

    void Awake()
    {
        if (!mission || mission.objectives == null || mission.objectives.Length != 3 || !dad)
            throw new System.InvalidOperationException("Player needs the Night 01 definition and Dad. Reopen Prototype_House from disk.");

        motor = GetComponent<ChildMotor>();
        bus = GetComponent<HouseNoise>();
        Snacks = GetComponent<SnackKit>();
        settings = GetComponent<NightSettings>();
        view = GetComponent<MissionView>();
        if (!motor || !bus || !Snacks || !settings || !view)
            throw new System.InvalidOperationException("Incomplete Player. Run Tools > Don't Wake Dad > Validate House.");
        Run = new MissionRun(mission.objectives.Length);
    }

    void OnEnable()
    {
        if (Run == null) return;
        Freeze(!Active);
        bus.Emitted += CountNoise;
        dad.Transition += Run.Observe;
        subscribed = true;
    }

    void Start()
    {
        if (Run == null) return;
        view.Initialize(this, settings);
        view.DrawPage();
    }

    void OnDisable()
    {
        if (!subscribed) return;
        subscribed = false;
        bus.Emitted -= CountNoise;
        dad.Transition -= Run.Observe;
        Freeze(false);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void CountNoise(NoiseEvent e)
    {
        if (Active && !Run.Ended) Run.Noise += e.Intensity;
    }

    static void Freeze(bool stopped)
    {
        Time.timeScale = stopped ? 0 : 1;
        AudioListener.pause = stopped;
        Cursor.lockState = stopped ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = stopped;
    }

    void Show(MissionPage page)
    {
        if (page != MissionPage.Results) GetComponent<HouseCues>().Click();
        Page = page;
        Freeze(!Active);
        view.DrawPage();
    }

    public void Brief()
    {
        if (Page == MissionPage.Menu) Show(MissionPage.Briefing);
    }

    public void Begin()
    {
        if (Page == MissionPage.Briefing) Show(MissionPage.Playing);
    }

    public void Options()
    {
        fromPause = Page == MissionPage.Paused;
        Show(MissionPage.Settings);
    }

    public void Back()
    {
        if (Active) Show(MissionPage.Paused);
        else if (Page == MissionPage.Paused) Show(MissionPage.Playing);
        else if (Page == MissionPage.Briefing) Show(MissionPage.Menu);
        else if (Page == MissionPage.Settings)
        {
            settings.Save();
            Show(fromPause ? MissionPage.Paused : MissionPage.Menu);
        }
    }

    public void SetObjective(int index, bool done)
    {
        if (!Active || Run.Done[index] == done) return;
        Run.Done[index] = done;
        view.ShowObjectives();
    }

    void Update()
    {
        if (reprimand > 0)
        {
            reprimand -= Time.unscaledDeltaTime;
            if (reprimand <= 0) view.DrawPage();
            return;
        }
        if (!Active) return;
        Run.Seconds += Time.deltaTime;
        // Concealment is already resolved by Hand. A witnessed bedtime entry
        // must survive the pursuit before it can count as a successful return.
        if (motor.Hideout && motor.Hideout.Sleeping && Snacks.Ready && dad.State != DadState.Pursuing &&
            dad.State != DadState.Caught)
        {
            SetObjective(2, true);
            Finish(true);
        }
    }

    public void Finish(bool success)
    {
        if (!Active || Run.Ended) return;
        GetComponent<HouseCues>().Result(success);
        Run.Finish(mission, success, Snacks.Evidence(), BestKey);
        if (!success && dad.State == DadState.Caught)
        {
            // End the run and lock input immediately. Only the presentation uses unscaled time.
            Page = MissionPage.Results;
            Freeze(true);
            reprimand = DadPose.Reprimand;
            view.Reprimand();
            return;
        }
        Show(MissionPage.Results);
    }

    // Domain reload may be disabled. Never carry a pending retry into another Play session.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ClearRetry() => SceneManager.sceneLoaded -= ResumeAttempt;

    public void Reload(bool retry)
    {
        if (loading) return;
        loading = true;
        if (retry) SceneManager.sceneLoaded += ResumeAttempt;
#if UNITY_EDITOR
        var path = SceneManager.GetActiveScene().path;
        UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(path, new LoadSceneParameters(LoadSceneMode.Single));
#else
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
#endif
    }

    static void ResumeAttempt(Scene scene, LoadSceneMode mode)
    {
        SceneManager.sceneLoaded -= ResumeAttempt;
        var next = FindAnyObjectByType<MissionSession>();
        next.Page = MissionPage.Playing;
        Freeze(false);
    }
}
