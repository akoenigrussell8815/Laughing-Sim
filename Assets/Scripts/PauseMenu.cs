using UnityEngine;

// Press Esc during a level to pause. GameManager adds this automatically and the menu is
// built from code, so nothing needs to be placed in the scene.
public class PauseMenu : MonoBehaviour
{
    private GameObject panel;

    void Update()
    {
        GameManager gm = GameManager.Instance;
        if (gm == null) return;

        if (gm.GameOver)
        {
            if (gm.Paused) SetPaused(false);   // the end screen takes over
            return;
        }

        if (PlayerInput.PausePressedThisFrame) SetPaused(!gm.Paused);
    }

    public void SetPaused(bool paused)
    {
        GameManager gm = GameManager.Instance;
        if (gm != null) gm.Paused = paused;

        Time.timeScale = paused ? 0f : 1f;
        AudioListener.pause = paused;

        if (paused && panel == null) Build();
        if (panel != null) panel.SetActive(paused);
    }

    void Build()
    {
        Canvas canvas = UIBuilder.CreateCanvas("Pause Menu", 200);
        panel = UIBuilder.CreatePanel(canvas.transform, "Panel", UIBuilder.Dim);

        Vector2 center = new Vector2(0.5f, 0.5f);
        Vector2 buttonSize = new Vector2(520f, 110f);

        TMPro.TextMeshProUGUI title = UIBuilder.CreateText(panel.transform, "Title", "Paused", 130f, Color.white, center,
            new Vector2(0f, 300f), new Vector2(1400f, 180f), TMPro.TextAlignmentOptions.Center);
        title.fontStyle = TMPro.FontStyles.Bold;

        UIBuilder.CreateButton(panel.transform, "ResumeButton", "Resume", center, new Vector2(0f, 110f), buttonSize, Resume);
        UIBuilder.CreateButton(panel.transform, "RestartButton", "Restart", center, new Vector2(0f, -30f), buttonSize, GameProgress.ReloadCurrent);
        UIBuilder.CreateButton(panel.transform, "MenuButton", "Main Menu", center, new Vector2(0f, -170f), buttonSize, GameProgress.LoadMenu);
    }

    void Resume()
    {
        SetPaused(false);
    }

    // Never leave the game frozen or muted when the scene changes
    void OnDestroy()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }
}
