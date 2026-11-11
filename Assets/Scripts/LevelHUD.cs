using TMPro;
using UnityEngine;
using UnityEngine.UI;

// The on-screen extras for a level: the title and objective when it starts, the countdown,
// which power-ups are active, and short pop-up messages. LevelRules creates this and builds
// it from code, so nothing needs to be placed in the scene.
public class LevelHUD : MonoBehaviour
{
    public static LevelHUD Instance { get; private set; }

    [Tooltip("Seconds a pop-up message stays on screen")]
    public float popupSeconds = 2.2f;

    private Canvas canvas;
    private GameObject timerBox;
    private TextMeshProUGUI timerText;
    private GameObject powerUpBox;
    private TextMeshProUGUI powerUpText;
    private TextMeshProUGUI popupText;
    private GameObject introBox;
    private Image introBack;
    private TextMeshProUGUI introTitle;
    private TextMeshProUGUI introBody;

    private float popupTimer;
    private float introTimer;
    private float introLength;

    private static readonly Color BoxColor = new Color(0f, 0f, 0f, 0.55f);
    private static readonly Color Urgent = new Color(1f, 0.4f, 0.35f, 1f);
    private static readonly Color PopupColor = new Color(1f, 0.9f, 0.4f, 1f);

    void Awake()
    {
        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    // Shows a short message. Safe to call from anywhere, even if there is no HUD.
    public static void Popup(string message)
    {
        if (Instance != null) Instance.ShowPopup(message);
    }

    public void Build()
    {
        if (canvas != null) return;

        canvas = UIBuilder.CreateCanvas("Level HUD", 50);
        Transform root = canvas.transform;

        Vector2 topCenter = new Vector2(0.5f, 1f);
        Vector2 topRight = new Vector2(1f, 1f);
        Vector2 center = new Vector2(0.5f, 0.5f);

        // Countdown, top middle
        Image timerBack = UIBuilder.CreateImage(root, "Timer", null, BoxColor, topCenter, new Vector2(0f, -12f), new Vector2(640f, 76f));
        timerBox = timerBack.gameObject;
        timerText = UIBuilder.CreateText(timerBox.transform, "Text", "", 50f, Color.white, center, Vector2.zero, new Vector2(620f, 70f), TextAlignmentOptions.Center);
        timerBox.SetActive(false);

        // Power-ups, top right
        Image powerBack = UIBuilder.CreateImage(root, "Power-ups", null, BoxColor, topRight, new Vector2(-16f, -12f), new Vector2(500f, 76f));
        powerUpBox = powerBack.gameObject;
        powerUpText = UIBuilder.CreateText(powerUpBox.transform, "Text", "", 40f, Color.white, center, Vector2.zero, new Vector2(480f, 70f), TextAlignmentOptions.Center);
        powerUpBox.SetActive(false);

        // Pop-up messages, under the laugh meter
        popupText = UIBuilder.CreateText(root, "Popup", "", 60f, PopupColor, topCenter, new Vector2(0f, -290f), new Vector2(1700f, 90f), TextAlignmentOptions.Center);
        popupText.fontStyle = FontStyles.Bold;
        popupText.gameObject.SetActive(false);

        // Level title and objective, middle of the screen
        introBack = UIBuilder.CreateImage(root, "Intro", null, BoxColor, center, Vector2.zero, new Vector2(1920f, 380f));
        introBox = introBack.gameObject;
        introTitle = UIBuilder.CreateText(introBox.transform, "Title", "", 110f, Color.white, center, new Vector2(0f, 90f), new Vector2(1700f, 150f), TextAlignmentOptions.Center);
        introTitle.fontStyle = FontStyles.Bold;
        introBody = UIBuilder.CreateText(introBox.transform, "Objective", "", 44f, Color.white, center, new Vector2(0f, -70f), new Vector2(1500f, 170f), TextAlignmentOptions.Center);
        introBox.SetActive(false);
    }

    public void ShowIntro(string title, string objective, float seconds)
    {
        if (introBox == null || seconds <= 0f) return;

        introTitle.text = title;
        introBody.text = objective;
        introLength = seconds;
        introTimer = seconds;
        SetIntroAlpha(1f);
        introBox.SetActive(true);
    }

    public void SetTimer(string label, float seconds, bool urgent)
    {
        if (timerBox == null) return;

        int total = Mathf.CeilToInt(Mathf.Max(0f, seconds));
        string time = (total / 60) + ":" + (total % 60).ToString("00");

        timerText.text = string.IsNullOrEmpty(label) ? time : label + " " + time;
        timerText.color = urgent ? Urgent : Color.white;
        if (!timerBox.activeSelf) timerBox.SetActive(true);
    }

    public void SetPowerUps(float pacifierSecondsLeft, int ndaCharges)
    {
        if (powerUpBox == null) return;

        string text = "";
        if (pacifierSecondsLeft > 0f) text = "Pacifier " + pacifierSecondsLeft.ToString("0.0") + "s";
        if (ndaCharges > 0) text += (text.Length > 0 ? "    " : "") + "NDA x" + ndaCharges;

        bool show = text.Length > 0;
        if (show) powerUpText.text = text;
        if (powerUpBox.activeSelf != show) powerUpBox.SetActive(show);
    }

    void ShowPopup(string message)
    {
        if (popupText == null) return;

        popupText.text = message;
        popupText.alpha = 1f;
        popupText.gameObject.SetActive(true);
        popupTimer = popupSeconds;
    }

    void Update()
    {
        float dt = Time.deltaTime;

        // Pop-ups fade out over their last half second
        if (popupTimer > 0f)
        {
            popupTimer -= dt;
            popupText.alpha = Mathf.Clamp01(popupTimer / 0.5f);
            if (popupTimer <= 0f) popupText.gameObject.SetActive(false);
        }

        // The intro fades out over its last second
        if (introTimer > 0f)
        {
            introTimer -= dt;
            SetIntroAlpha(Mathf.Clamp01(introTimer / Mathf.Min(1f, introLength)));
            if (introTimer <= 0f) introBox.SetActive(false);
        }
    }

    void SetIntroAlpha(float alpha)
    {
        introBack.color = new Color(BoxColor.r, BoxColor.g, BoxColor.b, BoxColor.a * alpha);
        introTitle.alpha = alpha;
        introBody.alpha = alpha;
    }
}
