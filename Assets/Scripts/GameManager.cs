using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Tooltip("Drag life, life (1), life (2) here from the Hierarchy (leftmost first)")]
    public GameObject[] lives;

    [Header("Lives layout (world-space sprites only, not UI Images)")]
    [Tooltip("Places world-space lives in the top-left corner of the camera view. UI Images are skipped (use anchors for those).")]
    public bool autoLayoutLives = true;
    [Tooltip("Distance from the top-left corner of the screen, in world units (0.06 = 6 px at 100 PPU)")]
    public Vector2 margin = new Vector2(0.06f, 0.06f);
    [Tooltip("Space between lives, in world units")]
    public float gap = 0.04f;

    [Header("Life lost animation")]
    [Tooltip("Drop your own animation component here to replace the built-in swell and shrink. See LifeLostAnimation.cs.")]
    public LifeLostAnimation customLifeAnimation;
    [Tooltip("Built-in animation length in seconds. 0 hides the life instantly.")]
    public float lifeLossAnimTime = 0.4f;

    [Header("End of level")]
    [Tooltip("The LevelEndScreen that shows the lose and win panels")]
    public LevelEndScreen endScreen;

    public bool GameOver { get; private set; }
    public int LivesLeft { get { return livesLeft; } }

    private int livesLeft;
    private Camera cam;

    void Awake()
    {
        Instance = this;
        livesLeft = lives.Length;

        if (livesLeft == 0)
            Debug.LogWarning("GameManager: the Lives array is empty. Drag life, life (1), life (2) into it in the Inspector.");
    }

    void Start()
    {
        cam = Camera.main;
    }

    void LateUpdate()
    {
        if (autoLayoutLives) LayoutLives();
    }

    // Lines the lives up along the top-left of the camera view (assumes centered sprite pivots)
    void LayoutLives()
    {
        if (cam == null || !cam.orthographic || lives == null) return;

        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;
        Vector3 c = cam.transform.position;

        float x = c.x - halfWidth + margin.x;
        float top = c.y + halfHeight - margin.y;

        foreach (GameObject life in lives)
        {
            if (life == null) continue;
            if (life.transform is RectTransform) continue;   // UI images are positioned with anchors, not here

            // Size from the sprite itself so it still works while the life is hidden
            float w = 0.16f, h = 0.16f;
            SpriteRenderer sr = life.GetComponent<SpriteRenderer>();
            if (sr != null && sr.sprite != null)
            {
                w = sr.sprite.bounds.size.x * Mathf.Abs(life.transform.lossyScale.x);
                h = sr.sprite.bounds.size.y * Mathf.Abs(life.transform.lossyScale.y);
            }

            life.transform.position = new Vector3(x + w / 2f, top - h / 2f, life.transform.position.z);
            x += w + gap;
        }
    }

    public void LoseLife()
    {
        if (GameOver || livesLeft <= 0) return;

        livesLeft--;

        GameObject lost = lives[livesLeft];   // the last remaining life
        if (customLifeAnimation != null)
            StartCoroutine(RunCustomLifeAnimation(lost));
        else if (lifeLossAnimTime > 0f)
            StartCoroutine(BuiltInLifeLostAnimation(lost));
        else
            lost.SetActive(false);

        Debug.Log("Life lost. Lives left: " + livesLeft);

        if (livesLeft <= 0)
        {
            GameOver = true;
            Debug.Log("Lose");

            if (endScreen != null) endScreen.ShowLose();
        }
    }

    // Plays your animation, then hides the life
    IEnumerator RunCustomLifeAnimation(GameObject life)
    {
        yield return StartCoroutine(customLifeAnimation.Play(life));
        life.SetActive(false);
    }

    // Built-in: the life swells a little, then shrinks to nothing and is hidden
    IEnumerator BuiltInLifeLostAnimation(GameObject life)
    {
        Transform t = life.transform;
        Vector3 baseScale = t.localScale;

        float time = 0f;
        while (time < lifeLossAnimTime)
        {
            time += Time.deltaTime;
            float p = Mathf.Clamp01(time / lifeLossAnimTime);

            float s = p < 0.3f
                ? Mathf.Lerp(1f, 1.4f, p / 0.3f)
                : Mathf.Lerp(1.4f, 0f, (p - 0.3f) / 0.7f);

            t.localScale = baseScale * s;
            yield return null;
        }

        life.SetActive(false);
        t.localScale = baseScale;   // back to normal so it is ready if the scene restarts
    }

    public void Win()
    {
        if (GameOver) return;

        GameOver = true;

        // One star per life left, from 1 to 3
        int stars = Mathf.Clamp(livesLeft, 1, GameProgress.MaxStars);
        Debug.Log("Win. Stars: " + stars + "/" + GameProgress.MaxStars);

        GameProgress.SaveStars(GameProgress.CurrentLevelIndex(), stars);

        if (endScreen != null) endScreen.ShowWin(stars);
    }
}
