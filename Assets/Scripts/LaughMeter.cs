using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LaughMeter : MonoBehaviour
{
    public static LaughMeter Instance { get; private set; }

    [Tooltip("The value the meter starts at")]
    public float Meter = 100f;
    public float maxMeter = 100f;   // the meter can't go above this

    [Header("Display")]
    [Tooltip("A UI Image with Image Type = Filled (Horizontal). It shows how full the meter is.")]
    public Image fillImage;
    [Tooltip("The number text. If this script is on the text object, it is found automatically.")]
    public TextMeshProUGUI uiText;
    [Tooltip("Untick to hide the number and show only the bar.")]
    public bool showNumber = true;

    // --- Rules. These are set by LevelRules when the level starts, so tune them there. ---

    // How fast the meter empties while the player laughs freely
    [System.NonSerialized] public float drainPerSecond = 1f;
    // Calm Down levels: seconds added back per second of holding, added when the player lets go
    [System.NonSerialized] public float holdPenalty = 1f;
    // Hold Out levels: the meter climbs this fast while holding
    [System.NonSerialized] public bool riseWhileHeld = false;
    [System.NonSerialized] public float risePerSecond = 8f;
    // Calm Down levels end when the meter is empty
    [System.NonSerialized] public bool winWhenEmpty = true;
    // Hold Out levels: a full meter means bursting out laughing, which costs a life
    [System.NonSerialized] public bool burstWhenFull = false;
    [System.NonSerialized] public float burstResetTo = 50f;

    // True while the player is laughing out loud (not holding it in)
    public bool LaughingOutLoud { get; private set; }

    // 0 = empty, 1 = full
    public float Fill { get { return maxMeter > 0f ? Mathf.Clamp01(Meter / maxMeter) : 0f; } }

    private float holdTime = 0f;    // seconds held during this press

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (uiText == null) uiText = GetComponent<TextMeshProUGUI>();
        if (LevelRules.Instance != null) LevelRules.Instance.Configure(this);

        Meter = Mathf.Clamp(Meter, 0f, maxMeter);
        UpdateDisplay();
    }

    void Update()
    {
        GameManager gm = GameManager.Instance;
        if (gm != null && (gm.GameOver || gm.Paused))
        {
            LaughingOutLoud = false;
            return;
        }

        float dt = Time.deltaTime;

        // A pacifier holds the laugh in for free, so holding during one does nothing
        bool held = PlayerInput.LaughHeld && !PlayerInput.PacifierActive;
        LaughingOutLoud = !held && !PlayerInput.PacifierActive && Meter > 0f;

        if (held)
        {
            if (riseWhileHeld) Meter += risePerSecond * dt;   // pressure builds while holding
            else holdTime += dt;                              // remembered and added on release
        }
        else
        {
            if (holdTime > 0f)
            {
                Meter += holdTime * holdPenalty;
                holdTime = 0f;
            }

            Meter -= drainPerSecond * dt;
        }

        if (burstWhenFull && Meter >= maxMeter)
        {
            // Couldn't hold it any longer
            Meter = Mathf.Clamp(burstResetTo, 0f, maxMeter);
            LevelHUD.Popup("You burst out laughing!");
            if (gm != null) gm.LoseLife();
        }

        Meter = Mathf.Clamp(Meter, 0f, maxMeter);

        if (Meter <= 0f && winWhenEmpty && gm != null) gm.Win();

        UpdateDisplay();
    }

    // Adds laughter from outside (the monkey). Negative numbers calm the player down.
    public void AddLaughter(float amount)
    {
        Meter = Mathf.Clamp(Meter + amount, 0f, maxMeter);
        UpdateDisplay();
    }

    void UpdateDisplay()
    {
        if (fillImage != null)
            fillImage.fillAmount = Fill;

        if (uiText != null)
        {
            uiText.enabled = showNumber;
            if (showNumber) uiText.text = Mathf.CeilToInt(Meter).ToString();
        }
    }
}
