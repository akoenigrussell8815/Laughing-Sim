using System.Collections.Generic;
using UnityEngine;

// The rules for one level: the goal, the timer, the monkey, the power-ups, and the level's art and sound.
// There is one of these on the GameManager object in each level scene. Everything here can be
// tuned in the Inspector. If a level has none, GameManager adds one with default settings.
public class LevelRules : MonoBehaviour
{
    public enum Goal
    {
        CalmDown,   // empty the meter to win (optionally before a time limit)
        HoldOut     // survive until the timer runs out; holding makes the meter climb
    }

    public enum Backdrop { KeepSceneArt, Classroom, Hideout }

    public enum Sfx { Pickup, LifeLost, Shield, Monkey, Shoo, Win, Lose }

    public static LevelRules Instance { get; private set; }

    [Header("Level")]
    [Tooltip("Shown when the level starts. Leave empty to use the name from GameProgress.")]
    public string levelTitle = "";
    [TextArea(2, 4)]
    [Tooltip("One or two sentences shown when the level starts")]
    public string objective = "Laugh it all out without getting caught. Hold SPACE or the mouse button to keep a straight face when someone walks past.";
    public Goal goal = Goal.CalmDown;
    [Tooltip("Seconds the title and objective stay on screen")]
    public float introSeconds = 5f;

    [Header("Meter")]
    [Tooltip("How fast the meter empties while the player laughs freely (per second)")]
    public float drainPerSecond = 1f;

    [Header("Calm Down goal")]
    [Tooltip("Seconds added back to the meter for every second spent holding")]
    public float holdPenalty = 1f;
    [Tooltip("Lose if the meter isn't empty after this many seconds. 0 = no time limit.")]
    public float timeLimit = 0f;
    [Tooltip("Shown on the lose screen when the time limit runs out")]
    public string timeUpMessage = "You ran out of time.";

    [Header("Hold Out goal")]
    [Tooltip("Seconds the player has to survive")]
    public float holdOutSeconds = 75f;
    [Tooltip("How fast the meter climbs while holding (per second)")]
    public float riseWhileHolding = 8f;
    [Tooltip("When the meter fills, the player bursts out laughing, loses a life, and the meter drops to this")]
    public float burstResetTo = 50f;

    [Header("Timer")]
    [Tooltip("Text shown in front of the countdown, for either goal")]
    public string timerLabel = "Time left";

    [Header("Monkey")]
    public bool monkeyEnabled = false;
    [Tooltip("Seconds between monkeys (a random time between these two)")]
    public float monkeyMinDelay = 12f;
    public float monkeyMaxDelay = 22f;
    [Tooltip("Laughter the monkey adds to the meter (a random amount between these two)")]
    public float monkeyMinLaugh = 5f;
    public float monkeyMaxLaugh = 12f;
    [Tooltip("Running speed in world units per second")]
    public float monkeySpeed = 1.1f;
    [Tooltip("How high up the screen the monkey runs. 0 = bottom edge, 1 = top edge.")]
    [Range(0f, 1f)] public float monkeyHeight = 0.45f;
    public float monkeyScale = 3f;
    [Tooltip("Clicking the monkey before it reaches the middle scares it off")]
    public bool monkeyCanBeShooed = true;

    [Header("Power-ups")]
    [Tooltip("Pacifier: safe for a few seconds without holding")]
    public bool pacifierEnabled = true;
    [Tooltip("NDA: the next catch is cancelled")]
    public bool ndaEnabled = false;
    [Tooltip("Seconds between power-ups (a random time between these two)")]
    public float powerUpMinDelay = 16f;
    public float powerUpMaxDelay = 28f;
    [Tooltip("Seconds a pacifier lasts")]
    public float pacifierSeconds = 5f;
    [Tooltip("Drifting speed in world units per second")]
    public float powerUpSpeed = 0.35f;
    [Tooltip("The band of the screen power-ups drift through. 0 = bottom edge, 1 = top edge.")]
    [Range(0f, 1f)] public float powerUpMinHeight = 0.5f;
    [Range(0f, 1f)] public float powerUpMaxHeight = 0.7f;
    public float powerUpScale = 2f;

    [Header("Your art (leave empty to use the placeholders)")]
    [Tooltip("The background's Sprite Renderer. If empty, an object named Laugh_Background001 is used.")]
    public SpriteRenderer backgroundRenderer;
    [Tooltip("Your own background for this level. If empty, the Placeholder Backdrop below is used.")]
    public Sprite background;
    public Backdrop placeholderBackdrop = Backdrop.KeepSceneArt;
    public Sprite monkeySprite;
    public Sprite pacifierSprite;
    public Sprite ndaSprite;

    [Header("Your sounds (leave empty to use the placeholders)")]
    [Tooltip("A looping laugh. It gets louder and higher as the meter fills.")]
    public AudioClip laughLoop;
    public AudioClip pickupSound;
    public AudioClip lifeLostSound;
    [Tooltip("Played when an NDA cancels a catch")]
    public AudioClip shieldSound;
    public AudioClip monkeySound;
    public AudioClip shooSound;
    public AudioClip winSound;
    public AudioClip loseSound;
    [Range(0f, 1f)] public float sfxVolume = 0.8f;
    [Range(0f, 1f)] public float laughVolume = 0.3f;
    [Tooltip("Untick to play no sound at all for any slot you have left empty")]
    public bool usePlaceholderSounds = true;

    // Seconds left on the level timer (0 when the level has no timer)
    public float TimeLeft { get; private set; }
    public bool HasTimer { get; private set; }

    private bool addedAutomatically;
    private LevelHUD hud;
    private AudioSource sfxSource;
    private AudioSource laughSource;
    private float monkeyTimer;
    private float powerUpTimer;
    private Monkey activeMonkey;
    private bool explainedMonkey, explainedPacifier, explainedNda;   // each hint is shown once per level

    void Awake()
    {
        // A LevelRules placed in the scene always wins over one that was added automatically
        if (Instance != null && Instance != this && Instance.addedAutomatically)
            Destroy(Instance);

        Instance = this;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.spatialBlend = 0f;

        laughSource = gameObject.AddComponent<AudioSource>();
        laughSource.playOnAwake = false;
        laughSource.spatialBlend = 0f;
        laughSource.loop = true;
        laughSource.volume = 0f;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void Start()
    {
        if (Instance != this) return;

        if (string.IsNullOrEmpty(levelTitle))
            levelTitle = GameProgress.LevelName(GameProgress.CurrentLevelIndex());

        // Timer
        if (goal == Goal.HoldOut)
        {
            HasTimer = true;
            TimeLeft = Mathf.Max(1f, holdOutSeconds);
        }
        else if (timeLimit > 0f)
        {
            HasTimer = true;
            TimeLeft = timeLimit;
        }

        monkeyTimer = Random.Range(monkeyMinDelay, monkeyMaxDelay);
        powerUpTimer = Random.Range(powerUpMinDelay, powerUpMaxDelay) * 0.6f;   // the first one comes a little sooner

        ApplyBackground();

        hud = GetComponent<LevelHUD>();
        if (hud == null) hud = gameObject.AddComponent<LevelHUD>();
        hud.Build();
        hud.ShowIntro(levelTitle, objective, introSeconds);
        if (HasTimer) hud.SetTimer(timerLabel, TimeLeft, false);

        AudioClip laugh = laughLoop != null ? laughLoop : (usePlaceholderSounds ? PlaceholderAudio.LaughLoop : null);
        if (laugh != null)
        {
            laughSource.clip = laugh;
            laughSource.Play();
        }
    }

    // Called by LaughMeter when the level starts
    public void Configure(LaughMeter meter)
    {
        meter.drainPerSecond = Mathf.Max(0f, drainPerSecond);
        meter.holdPenalty = Mathf.Max(0f, holdPenalty);

        bool holdOut = goal == Goal.HoldOut;
        meter.riseWhileHeld = holdOut;
        meter.risePerSecond = Mathf.Max(0f, riseWhileHolding);
        meter.burstWhenFull = holdOut;
        meter.burstResetTo = burstResetTo;
        meter.winWhenEmpty = !holdOut;
    }

    void Update()
    {
        if (Instance != this) return;

        GameManager gm = GameManager.Instance;
        if (gm == null || gm.GameOver || gm.Paused)
        {
            FadeLaugh(0f, 1f, Time.unscaledDeltaTime);
            return;
        }

        float dt = Time.deltaTime;

        ClickTarget.ProcessClicks();

        // Timer
        if (HasTimer)
        {
            TimeLeft -= dt;

            if (TimeLeft <= 0f)
            {
                TimeLeft = 0f;
                if (hud != null) hud.SetTimer(timerLabel, 0f, true);

                if (goal == Goal.HoldOut) gm.Win();
                else gm.Lose(timeUpMessage);
                return;
            }

            if (hud != null) hud.SetTimer(timerLabel, TimeLeft, TimeLeft <= 10f);
        }

        // Monkey
        if (monkeyEnabled && activeMonkey == null)
        {
            monkeyTimer -= dt;
            if (monkeyTimer <= 0f)
            {
                SpawnMonkey();
                monkeyTimer = Random.Range(monkeyMinDelay, monkeyMaxDelay);
            }
        }

        // Power-ups
        if (pacifierEnabled || ndaEnabled)
        {
            powerUpTimer -= dt;
            if (powerUpTimer <= 0f)
            {
                SpawnPowerUp();
                powerUpTimer = Random.Range(powerUpMinDelay, powerUpMaxDelay);
            }
        }

        if (hud != null) hud.SetPowerUps(PlayerInput.PacifierSecondsLeft, gm.NdaCharges);

        // Laughing gets louder and higher as the meter fills
        LaughMeter meter = LaughMeter.Instance;
        if (meter != null && meter.LaughingOutLoud)
            FadeLaugh(laughVolume * Mathf.Lerp(0.3f, 1f, meter.Fill), Mathf.Lerp(0.9f, 1.2f, meter.Fill), dt);
        else
            FadeLaugh(0f, 1f, dt);
    }

    void FadeLaugh(float targetVolume, float pitch, float dt)
    {
        if (laughSource == null || laughSource.clip == null) return;

        laughSource.volume = Mathf.MoveTowards(laughSource.volume, targetVolume, dt * 2f);
        laughSource.pitch = pitch;
    }

    // --- Camera view helpers (world units) ---

    public static void GetView(out Vector2 center, out float halfWidth, out float halfHeight)
    {
        center = Vector2.zero;
        halfWidth = 1.2f;       // fallback: 240 x 135 px at 100 PPU
        halfHeight = 0.675f;

        Camera cam = Camera.main;
        if (cam != null && cam.orthographic)
        {
            center = cam.transform.position;
            halfHeight = cam.orthographicSize;
            halfWidth = halfHeight * cam.aspect;
        }
    }

    // Turns "how high up the screen" (0 = bottom, 1 = top) into a world Y position
    static float HeightToWorldY(float fraction)
    {
        GetView(out Vector2 center, out float halfWidth, out float halfHeight);
        return center.y - halfHeight + Mathf.Clamp01(fraction) * halfHeight * 2f;
    }

    // New sprites use the same material as the enemy so they render the same way
    static SpriteRenderer MakeSprite(string name, Sprite sprite, int sortingOrder, float scale)
    {
        GameObject go = new GameObject(name);
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = sortingOrder;

        Enemy enemy = Enemy.Instance;
        if (enemy != null && enemy.Sprite != null && enemy.Sprite.sharedMaterial != null)
            sr.sharedMaterial = enemy.Sprite.sharedMaterial;

        go.transform.localScale = new Vector3(scale, scale, 1f);
        return sr;
    }

    // --- Monkey ---

    void SpawnMonkey()
    {
        Sprite sprite = monkeySprite != null ? monkeySprite : PlaceholderArt.Monkey;
        SpriteRenderer sr = MakeSprite("Monkey", sprite, 40, monkeyScale);

        bool fromLeft = Random.value < 0.5f;
        float laugh = Random.Range(monkeyMinLaugh, monkeyMaxLaugh);

        activeMonkey = sr.gameObject.AddComponent<Monkey>();
        activeMonkey.Launch(fromLeft, monkeySpeed, laugh, HeightToWorldY(monkeyHeight), monkeyCanBeShooed);

        PlaySfx(Sfx.Monkey);

        if (!explainedMonkey && monkeyCanBeShooed)
        {
            explainedMonkey = true;
            LevelHUD.Popup("A monkey! Click it before it reaches you.");
        }
    }

    // --- Power-ups ---

    void SpawnPowerUp()
    {
        List<PowerUp.Kind> kinds = new List<PowerUp.Kind>();
        if (pacifierEnabled) kinds.Add(PowerUp.Kind.Pacifier);
        if (ndaEnabled) kinds.Add(PowerUp.Kind.Nda);
        if (kinds.Count == 0) return;

        PowerUp.Kind kind = kinds[Random.Range(0, kinds.Count)];

        Sprite sprite;
        if (kind == PowerUp.Kind.Pacifier) sprite = pacifierSprite != null ? pacifierSprite : PlaceholderArt.Pacifier;
        else sprite = ndaSprite != null ? ndaSprite : PlaceholderArt.Nda;

        SpriteRenderer sr = MakeSprite(kind == PowerUp.Kind.Pacifier ? "Pacifier" : "NDA", sprite, 45, powerUpScale);

        float low = Mathf.Min(powerUpMinHeight, powerUpMaxHeight);
        float high = Mathf.Max(powerUpMinHeight, powerUpMaxHeight);
        float y = HeightToWorldY(Random.Range(low, high));

        PowerUp powerUp = sr.gameObject.AddComponent<PowerUp>();
        powerUp.Launch(kind, Random.value < 0.5f, powerUpSpeed, y);

        if (kind == PowerUp.Kind.Pacifier && !explainedPacifier)
        {
            explainedPacifier = true;
            LevelHUD.Popup("A pacifier! Click it to grab it.");
        }
        else if (kind == PowerUp.Kind.Nda && !explainedNda)
        {
            explainedNda = true;
            LevelHUD.Popup("An NDA! Click it to grab it.");
        }
    }

    // Called by a power-up when the player clicks it
    public void Collect(PowerUp.Kind kind)
    {
        GameManager gm = GameManager.Instance;
        if (gm == null || gm.GameOver) return;

        if (kind == PowerUp.Kind.Pacifier)
        {
            PlayerInput.PacifierUntil = Time.time + pacifierSeconds;
            LevelHUD.Popup("Pacifier! Safe for " + Mathf.RoundToInt(pacifierSeconds) + " seconds.");
        }
        else
        {
            gm.AddNda();
            LevelHUD.Popup("NDA signed. Your next catch is cancelled.");
        }

        PlaySfx(Sfx.Pickup);
    }

    // --- Background ---

    void ApplyBackground()
    {
        Sprite sprite = background;

        if (sprite == null)
        {
            if (placeholderBackdrop == Backdrop.Classroom) sprite = PlaceholderArt.ClassroomBackground;
            else if (placeholderBackdrop == Backdrop.Hideout) sprite = PlaceholderArt.HideoutBackground;
        }

        if (sprite == null) return;   // keep whatever the scene already shows

        if (backgroundRenderer == null)
        {
            GameObject found = GameObject.Find("Laugh_Background001");
            if (found != null) backgroundRenderer = found.GetComponent<SpriteRenderer>();
        }

        if (backgroundRenderer != null) backgroundRenderer.sprite = sprite;
    }

    // --- Sound effects ---

    // Safe to call from anywhere, even if the scene has no LevelRules
    public static void PlaySfx(Sfx kind)
    {
        if (Instance != null) Instance.Play(kind);
    }

    void Play(Sfx kind)
    {
        if (sfxSource == null) return;

        AudioClip clip = null;
        switch (kind)
        {
            case Sfx.Pickup:   clip = pickupSound != null ? pickupSound : Placeholder(PlaceholderAudio.Pickup); break;
            case Sfx.LifeLost: clip = lifeLostSound != null ? lifeLostSound : Placeholder(PlaceholderAudio.LifeLost); break;
            case Sfx.Shield:   clip = shieldSound != null ? shieldSound : Placeholder(PlaceholderAudio.Shield); break;
            case Sfx.Monkey:   clip = monkeySound != null ? monkeySound : Placeholder(PlaceholderAudio.Monkey); break;
            case Sfx.Shoo:     clip = shooSound != null ? shooSound : Placeholder(PlaceholderAudio.Shoo); break;
            case Sfx.Win:      clip = winSound != null ? winSound : Placeholder(PlaceholderAudio.Win); break;
            case Sfx.Lose:     clip = loseSound != null ? loseSound : Placeholder(PlaceholderAudio.Lose); break;
        }

        if (clip != null) sfxSource.PlayOneShot(clip, sfxVolume);
    }

    AudioClip Placeholder(AudioClip clip)
    {
        return usePlaceholderSounds ? clip : null;
    }

    // --- Defaults used when a level scene has no LevelRules of its own ---

    public void ApplyDefaultsForLevel(int levelIndex)
    {
        addedAutomatically = true;

        if (levelIndex == 1)
        {
            // Test Day: calm down before the bell
            goal = Goal.CalmDown;
            objective = "Calm down before the bell rings. Click the monkey to shoo it away, and click power-ups as they float past.";
            timeLimit = 120f;
            timerLabel = "Bell rings in";
            timeUpMessage = "The bell rang and you were still giggling.";
            monkeyEnabled = true;
            pacifierEnabled = true;
            ndaEnabled = true;
            powerUpMinDelay = 14f;
            powerUpMaxDelay = 24f;
            placeholderBackdrop = Backdrop.Classroom;
        }
        else if (levelIndex == 2)
        {
            // Hostage Situation: hold out until rescue
            goal = Goal.HoldOut;
            objective = "Hold out until rescue arrives. Holding in your laugh builds pressure, and if the meter fills you burst out laughing.";
            drainPerSecond = 5f;
            holdOutSeconds = 75f;
            riseWhileHolding = 8f;
            burstResetTo = 50f;
            timerLabel = "Rescue arrives in";
            monkeyEnabled = true;
            monkeyMinDelay = 10f;
            monkeyMaxDelay = 18f;
            monkeyMinLaugh = 8f;
            monkeyMaxLaugh = 16f;
            pacifierEnabled = true;
            ndaEnabled = true;
            powerUpMinDelay = 12f;
            powerUpMaxDelay = 20f;
            placeholderBackdrop = Backdrop.Hideout;
        }
    }
}
