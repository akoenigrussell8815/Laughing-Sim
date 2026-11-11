using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Shows the "you lost" and "you won" screens at the end of a level.
//
// You don't have to set anything up: GameManager adds this automatically, and if the panel
// slots below are empty the screens are built from code. To use your own art instead, build
// your own panels in the scene, put this on an object that is always active (not on a panel),
// drag the panels and buttons into the slots, and drag this into GameManager's End Screen slot.
public class LevelEndScreen : MonoBehaviour
{
    [Header("Panels (leave empty to have them built automatically)")]
    public GameObject losePanel;
    public GameObject winPanel;

    [Header("Lose panel")]
    public Button loseReplayButton;
    public Button loseMenuButton;
    [Tooltip("Optional text that says why the level was lost")]
    public TMP_Text loseReasonText;

    [Header("Win panel buttons")]
    public Button winReplayButton;
    public Button winMenuButton;
    [Tooltip("Hidden automatically on the last level")]
    public Button winNextButton;

    [Header("Stars on the win panel")]
    [Tooltip("Three star images, left to right")]
    public Image[] starImages;
    [Tooltip("Optional. If either is empty, stars are just brightened or dimmed.")]
    public Sprite starFilled;
    public Sprite starEmpty;
    [Tooltip("Optional text such as 2 / 3")]
    public TMP_Text starsText;

    [Header("Timing")]
    [Tooltip("Seconds to wait before the panel appears, so the last life animation can finish")]
    public float showDelay = 1f;
    [Tooltip("Seconds between each star appearing")]
    public float starRevealInterval = 0.35f;

    private bool ready;

    void Start()
    {
        Prepare();
    }

    // Builds anything that's missing, hides the panels and connects the buttons. Runs once.
    void Prepare()
    {
        if (ready) return;
        ready = true;

        if (losePanel == null || winPanel == null) BuildMissingPanels();

        if (losePanel != null) losePanel.SetActive(false);
        if (winPanel != null) winPanel.SetActive(false);

        if (loseReplayButton != null) loseReplayButton.onClick.AddListener(GameProgress.ReloadCurrent);
        if (loseMenuButton != null) loseMenuButton.onClick.AddListener(GameProgress.LoadMenu);
        if (winReplayButton != null) winReplayButton.onClick.AddListener(GameProgress.ReloadCurrent);
        if (winMenuButton != null) winMenuButton.onClick.AddListener(GameProgress.LoadMenu);
        if (winNextButton != null) winNextButton.onClick.AddListener(LoadNextLevel);
    }

    void LoadNextLevel()
    {
        GameProgress.LoadLevel(GameProgress.CurrentLevelIndex() + 1);
    }

    void BuildMissingPanels()
    {
        Canvas canvas = UIBuilder.CreateCanvas("End Screens", 100);

        Vector2 center = new Vector2(0.5f, 0.5f);
        Vector2 buttonSize = new Vector2(480f, 110f);

        if (losePanel == null)
        {
            losePanel = UIBuilder.CreatePanel(canvas.transform, "LosePanel", UIBuilder.Dim);
            Transform p = losePanel.transform;

            TextMeshProUGUI title = UIBuilder.CreateText(p, "Title", "BUSTED!", 150f, new Color(1f, 0.42f, 0.38f, 1f), center,
                new Vector2(0f, 220f), new Vector2(1700f, 200f), TextAlignmentOptions.Center);
            title.fontStyle = FontStyles.Bold;

            loseReasonText = UIBuilder.CreateText(p, "Reason", "", 52f, Color.white, center,
                new Vector2(0f, 50f), new Vector2(1500f, 140f), TextAlignmentOptions.Center);

            loseReplayButton = UIBuilder.CreateButton(p, "ReplayButton", "Try Again", center, new Vector2(-280f, -190f), buttonSize, null);
            loseMenuButton = UIBuilder.CreateButton(p, "MenuButton", "Main Menu", center, new Vector2(280f, -190f), buttonSize, null);
        }

        if (winPanel == null)
        {
            winPanel = UIBuilder.CreatePanel(canvas.transform, "WinPanel", UIBuilder.Dim);
            Transform p = winPanel.transform;

            TextMeshProUGUI title = UIBuilder.CreateText(p, "Title", "YOU GOT AWAY WITH IT!", 110f, new Color(1f, 0.86f, 0.35f, 1f), center,
                new Vector2(0f, 330f), new Vector2(1800f, 170f), TextAlignmentOptions.Center);
            title.fontStyle = FontStyles.Bold;

            starImages = new Image[GameProgress.MaxStars];
            for (int i = 0; i < starImages.Length; i++)
            {
                float x = (i - (starImages.Length - 1) / 2f) * 230f;
                starImages[i] = UIBuilder.CreateImage(p, "Star " + (i + 1), PlaceholderArt.Star, Color.white, center,
                    new Vector2(x, 110f), new Vector2(190f, 190f));
            }

            starsText = UIBuilder.CreateText(p, "StarsText", "", 60f, Color.white, center,
                new Vector2(0f, -50f), new Vector2(600f, 90f), TextAlignmentOptions.Center);

            winReplayButton = UIBuilder.CreateButton(p, "ReplayButton", "Replay", center, new Vector2(-530f, -230f), buttonSize, null);
            winNextButton = UIBuilder.CreateButton(p, "NextButton", "Next Level", center, new Vector2(0f, -230f), buttonSize, null);
            winMenuButton = UIBuilder.CreateButton(p, "MenuButton", "Main Menu", center, new Vector2(530f, -230f), buttonSize, null);
        }
    }

    public void ShowLose()
    {
        ShowLose("");
    }

    public void ShowLose(string reason)
    {
        Prepare();
        StartCoroutine(LoseRoutine(reason));
    }

    public void ShowWin(int stars)
    {
        Prepare();
        StartCoroutine(WinRoutine(stars));
    }

    IEnumerator LoseRoutine(string reason)
    {
        yield return new WaitForSeconds(showDelay);

        if (loseReasonText != null) loseReasonText.text = reason;
        if (losePanel != null) losePanel.SetActive(true);
    }

    IEnumerator WinRoutine(int stars)
    {
        yield return new WaitForSeconds(showDelay);

        // No "next level" button on the last level or in a scene that isn't a level
        if (winNextButton != null)
            winNextButton.gameObject.SetActive(GameProgress.HasNextLevel(GameProgress.CurrentLevelIndex()));

        if (winPanel != null) winPanel.SetActive(true);

        if (starsText != null) starsText.text = stars + " / " + GameProgress.MaxStars;

        if (starImages == null) yield break;

        // Start with all stars empty, then fill them in one at a time
        for (int i = 0; i < starImages.Length; i++) SetStar(starImages[i], false);

        for (int i = 0; i < starImages.Length && i < stars; i++)
        {
            yield return new WaitForSeconds(starRevealInterval);
            SetStar(starImages[i], true);
        }
    }

    void SetStar(Image star, bool filled)
    {
        if (star == null) return;

        if (starFilled != null && starEmpty != null)
            star.sprite = filled ? starFilled : starEmpty;
        else
            star.color = filled ? Color.white : new Color(1f, 1f, 1f, 0.25f);
    }
}
