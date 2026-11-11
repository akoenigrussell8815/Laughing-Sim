using TMPro;
using UnityEngine;
using UnityEngine.UI;

// One entry per level on the level select screen
[System.Serializable]
public class LevelSlot
{
    [Tooltip("The button that starts this level")]
    public Button button;
    [Tooltip("Optional: shown while the level is locked. If empty, a placeholder lock is added.")]
    public GameObject lockIcon;
    [Tooltip("Optional: three star images showing the best result. If empty, placeholder stars are added.")]
    public Image[] stars;
}

public class MainMenu : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainPanel;
    public GameObject levelSelectPanel;

    [Header("Buttons (all optional, they connect themselves)")]
    [Tooltip("Starts the first level that hasn't been finished yet")]
    public Button playButton;
    public Button quitButton;
    [Tooltip("Goes from level select back to the main panel")]
    public Button backButton;
    [Tooltip("Wipes saved stars (handy while testing)")]
    public Button resetProgressButton;

    [Header("Levels (one slot per level, in order)")]
    public LevelSlot[] levels;
    [Tooltip("Optional. If either is empty, stars are just brightened or dimmed.")]
    public Sprite starFilled;
    public Sprite starEmpty;

    [Header("Title")]
    [Tooltip("Adds the game's name above the buttons. Untick once you have your own title art.")]
    public bool addTitle = true;
    public string title = "LAUGHING SIM";
    public string subtitle = "Whatever you do, don't get caught laughing.";

    void Start()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;

        if (playButton != null) playButton.onClick.AddListener(PlayNext);
        if (backButton != null) backButton.onClick.AddListener(ShowMain);
        if (quitButton != null) quitButton.onClick.AddListener(QuitGame);
        if (resetProgressButton != null) resetProgressButton.onClick.AddListener(ResetProgress);

        if (levels != null)
        {
            for (int i = 0; i < levels.Length; i++)
            {
                if (levels[i] == null || levels[i].button == null) continue;

                int index = i;   // copy so each button loads its own level
                levels[i].button.onClick.AddListener(() => GameProgress.LoadLevel(index));

                AddPlaceholderIcons(levels[i]);
            }
        }

        if (addTitle) AddTitles();

        ShowMain();
        RefreshLevels();
    }

    // Play goes straight into the next level the player hasn't beaten
    public void PlayNext()
    {
        GameProgress.LoadLevel(GameProgress.NextUnfinishedLevel());
    }

    public void ShowMain()
    {
        if (mainPanel != null) mainPanel.SetActive(true);
        if (levelSelectPanel != null) levelSelectPanel.SetActive(false);
    }

    public void ShowLevelSelect()
    {
        RefreshLevels();

        if (mainPanel != null) mainPanel.SetActive(false);
        if (levelSelectPanel != null) levelSelectPanel.SetActive(true);
    }

    // Gives a level button three stars and a lock if it doesn't have its own
    void AddPlaceholderIcons(LevelSlot slot)
    {
        Transform parent = slot.button.transform;
        Vector2 bottomCenter = new Vector2(0.5f, 0f);

        if (slot.stars == null || slot.stars.Length == 0)
        {
            slot.stars = new Image[GameProgress.MaxStars];
            for (int s = 0; s < slot.stars.Length; s++)
            {
                float x = (s - (slot.stars.Length - 1) / 2f) * 62f;
                Image star = UIBuilder.CreateImage(parent, "Star " + (s + 1), PlaceholderArt.Star, Color.white,
                    bottomCenter, new Vector2(x, 12f), new Vector2(52f, 52f));
                slot.stars[s] = star;
            }
        }

        if (slot.lockIcon == null)
        {
            Image padlock = UIBuilder.CreateImage(parent, "Lock", PlaceholderArt.Lock, Color.white,
                bottomCenter, new Vector2(0f, 12f), new Vector2(60f, 60f));
            slot.lockIcon = padlock.gameObject;
        }
    }

    void AddTitles()
    {
        Vector2 center = new Vector2(0.5f, 0.5f);

        if (mainPanel != null)
        {
            TextMeshProUGUI titleText = UIBuilder.CreateText(mainPanel.transform, "Title", title, 150f, Color.white, center,
                new Vector2(0f, 390f), new Vector2(1700f, 190f), TextAlignmentOptions.Center);
            titleText.fontStyle = FontStyles.Bold;

            UIBuilder.CreateText(mainPanel.transform, "Subtitle", subtitle, 44f, Color.white, center,
                new Vector2(0f, 270f), new Vector2(1500f, 70f), TextAlignmentOptions.Center);
        }

        if (levelSelectPanel != null)
        {
            TextMeshProUGUI header = UIBuilder.CreateText(levelSelectPanel.transform, "Header", "Choose a level", 100f, Color.white, center,
                new Vector2(0f, 350f), new Vector2(1500f, 140f), TextAlignmentOptions.Center);
            header.fontStyle = FontStyles.Bold;
        }
    }

    // Locks, unlocks and fills in stars according to the saved progress
    void RefreshLevels()
    {
        if (levels == null) return;

        for (int i = 0; i < levels.Length; i++)
        {
            LevelSlot slot = levels[i];
            if (slot == null) continue;

            bool unlocked = GameProgress.IsUnlocked(i);
            int earned = GameProgress.GetStars(i);

            if (slot.button != null) slot.button.interactable = unlocked;
            if (slot.lockIcon != null) slot.lockIcon.SetActive(!unlocked);

            if (slot.stars == null) continue;

            for (int s = 0; s < slot.stars.Length; s++)
            {
                Image star = slot.stars[s];
                if (star == null) continue;

                star.gameObject.SetActive(unlocked);   // a locked level shows the lock instead

                bool filled = s < earned;

                if (starFilled != null && starEmpty != null)
                    star.sprite = filled ? starFilled : starEmpty;
                else
                    star.color = filled ? Color.white : new Color(1f, 1f, 1f, 0.25f);
            }
        }
    }

    public void ResetProgress()
    {
        GameProgress.ResetAll();
        RefreshLevels();
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
