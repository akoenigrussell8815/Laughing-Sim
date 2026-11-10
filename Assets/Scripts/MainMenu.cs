using UnityEngine;
using UnityEngine.UI;

// One entry per level on the level select screen
[System.Serializable]
public class LevelSlot
{
    [Tooltip("The button that starts this level")]
    public Button button;
    [Tooltip("Optional: shown while the level is locked")]
    public GameObject lockIcon;
    [Tooltip("Optional: three star images showing the best result")]
    public Image[] stars;
}

public class MainMenu : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainPanel;
    public GameObject levelSelectPanel;

    [Header("Buttons (all optional, they connect themselves)")]
    [Tooltip("Opens the level select")]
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

    void Start()
    {
        Time.timeScale = 1f;

        if (playButton != null) playButton.onClick.AddListener(ShowLevelSelect);
        if (backButton != null) backButton.onClick.AddListener(ShowMain);
        if (quitButton != null) quitButton.onClick.AddListener(QuitGame);
        if (resetProgressButton != null) resetProgressButton.onClick.AddListener(ResetProgress);

        for (int i = 0; i < levels.Length; i++)
        {
            if (levels[i].button == null) continue;

            int index = i;   // copy so each button loads its own level
            levels[i].button.onClick.AddListener(() => GameProgress.LoadLevel(index));
        }

        ShowMain();
        RefreshLevels();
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

    // Locks, unlocks and fills in stars according to the saved progress
    void RefreshLevels()
    {
        for (int i = 0; i < levels.Length; i++)
        {
            LevelSlot slot = levels[i];
            bool unlocked = GameProgress.IsUnlocked(i);
            int earned = GameProgress.GetStars(i);

            if (slot.button != null) slot.button.interactable = unlocked;
            if (slot.lockIcon != null) slot.lockIcon.SetActive(!unlocked);

            if (slot.stars == null) continue;

            for (int s = 0; s < slot.stars.Length; s++)
            {
                Image star = slot.stars[s];
                if (star == null) continue;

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
