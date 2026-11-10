using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Shows the "you lost" and "you won" panels at the end of a level.
// Put this on an object that is always active (the GUI canvas or GameManager),
// NOT on one of the panels, and drag it into GameManager's End Screen slot.
public class LevelEndScreen : MonoBehaviour
{
    [Header("Panels (both are hidden when the level starts)")]
    public GameObject losePanel;
    public GameObject winPanel;

    [Header("Lose panel buttons")]
    public Button loseReplayButton;
    public Button loseMenuButton;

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

    void Start()
    {
        if (losePanel != null) losePanel.SetActive(false);
        if (winPanel != null) winPanel.SetActive(false);

        if (loseReplayButton != null) loseReplayButton.onClick.AddListener(GameProgress.ReloadCurrent);
        if (loseMenuButton != null) loseMenuButton.onClick.AddListener(GameProgress.LoadMenu);
        if (winReplayButton != null) winReplayButton.onClick.AddListener(GameProgress.ReloadCurrent);
        if (winMenuButton != null) winMenuButton.onClick.AddListener(GameProgress.LoadMenu);

        if (winNextButton != null)
        {
            winNextButton.onClick.AddListener(() =>
                GameProgress.LoadLevel(GameProgress.CurrentLevelIndex() + 1));
        }
    }

    public void ShowLose()
    {
        StartCoroutine(LoseRoutine());
    }

    public void ShowWin(int stars)
    {
        StartCoroutine(WinRoutine(stars));
    }

    IEnumerator LoseRoutine()
    {
        yield return new WaitForSeconds(showDelay);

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
