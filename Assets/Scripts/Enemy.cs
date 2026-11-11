using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public enum StartSide { Left, Right, Random }

    [Header("Movement")]
    [Tooltip("Walking speed in world units per second (always positive; direction is handled by the script)")]
    public float speed = 0.6f;
    [Tooltip("Chance per second that the enemy turns around at random. 0.15 = about once every 6-7 seconds.")]
    public float turnChancePerSecond = 0.15f;

    [Header("Off screen")]
    [Tooltip("Which side the enemy starts on (off screen)")]
    public StartSide startSide = StartSide.Left;
    [Tooltip("How far past the screen edge the enemy walks before turning around, in world units, measured from the point where he is completely hidden. 1 unit = 100 px.")]
    public float offscreenDistance = 0.3f;

    [Header("Pauses")]
    [Tooltip("Chance per second that he stops and stands still. 0.1 = about once every 10 seconds of walking.")]
    public float pauseChancePerSecond = 0.1f;
    public float minPauseTime = 0.5f;
    public float maxPauseTime = 10f;
    [Tooltip("Only pause while he is at least partly on screen, so you never wait for him off screen.")]
    public bool pauseOnlyOnScreen = true;

    [Header("Appearance")]
    [Tooltip("Tick if he faces the wrong way while walking. (The Flip X box on the Sprite Renderer is not touched by the script.)")]
    public bool invertFacing = true;
    [Tooltip("How high he bobs on each step, in world units (0.03 = 3 px). Needs Fit To Screen ticked.")]
    public float bobHeight = 0.03f;
    [Tooltip("Steps per second while walking")]
    public float stepsPerSecond = 3f;

    [Header("Walking sound")]
    [Tooltip("Drop your walking audio clip here")]
    public AudioClip walkSound;
    [Range(0f, 1f)] public float walkVolume = 1f;
    [Tooltip("Unticked: the clip loops while he walks. Ticked: the clip plays once per step (matches the bob).")]
    public bool playOnEachStep = false;
    [Tooltip("No sound while he is completely off screen. Ignored when the Doppler effect is on, which fades the sound instead.")]
    public bool muteWhenOffscreen = true;
    [Tooltip("Optional. If empty, one is added automatically.")]
    public AudioSource audioSource;

    [Header("Distance effect (Doppler)")]
    [Tooltip("Volume fades as he gets farther past the screen edge, and the pitch rises as he walks toward the player and drops as he walks away.")]
    public bool useDoppler = true;
    [Tooltip("How far past the screen edge, in world units, until the sound has faded to Far Volume")]
    public float hearingRange = 0.6f;
    [Range(0f, 1f)]
    [Tooltip("Volume (as a share of Walk Volume) when he is as far from the screen as he gets")]
    public float farVolume = 0.1f;
    [Tooltip("Biggest pitch change. 0.25 = up to 25% higher walking toward the player, 25% lower walking away.")]
    public float pitchShift = 0.25f;
    [Tooltip("How quickly the pitch follows the movement. Higher = snappier.")]
    public float pitchSmoothing = 6f;

    [Header("Watch dog")]
    [Tooltip("X position of the player (the spot the enemy 'passes in front of')")]
    public float playerX = 0f;
    [Tooltip("How close to playerX counts as 'in front of the player'. Must be smaller than half the screen width.")]
    public float watchZone = 0.5f;

    [Header("Size and position (fitted to the camera view)")]
    public bool fitToScreen = true;
    [Tooltip("How much of the screen height the enemy covers, measured from the bottom. 0.667 = bottom two thirds.")]
    [Range(0.1f, 1f)] public float screenHeightFraction = 0.6667f;
    [Tooltip("Round the scale to a whole number so pixel art stays perfectly crisp (the height fraction then becomes approximate).")]
    public bool snapToWholeScale = false;
    [Tooltip("Lift the enemy's feet above the bottom edge of the screen, in world units. Use a negative number to sink him.")]
    public float bottomOffset = 0f;

    [Header("Caught reaction (when he takes a life)")]
    [Tooltip("Drop your own animation component here to replace the built-in blink and swell. See EnemyCaughtAnimation.cs.")]
    public EnemyCaughtAnimation customAnimation;
    [Tooltip("Length of the built-in reaction and of the player shake")]
    public float catchReactionTime = 0.6f;
    [Tooltip("Built-in reaction: the enemy blinks between his normal color and this one")]
    public Color flashColor = new Color(1f, 0.35f, 0.35f);
    [Tooltip("Optional: a sprite of him facing the player, shown while the built-in reaction plays")]
    public Sprite caughtSprite;
    [Tooltip("He blinks this color when an NDA stops him from saying anything")]
    public Color silencedColor = new Color(0.45f, 0.7f, 1f);
    [Tooltip("Built-in reaction: how much the enemy swells at the middle (0.08 = 8%)")]
    public float popAmount = 0.08f;
    [Tooltip("Optional: the player object (a sprite or a UI image) that shakes when caught")]
    public Transform playerVisual;
    [Tooltip("Shake distance in world units. For a UI image this is multiplied by 100 (so 0.03 = 3 px).")]
    public float shakeAmount = 0.03f;
    [Tooltip("Optional: if you have Animators with a trigger, they are fired too")]
    public Animator enemyAnimator;
    public Animator playerAnimator;
    public string caughtTrigger = "Caught";

    public static Enemy Instance { get; private set; }

    // --- Things custom animations can use ---

    // The enemy's SpriteRenderer (swap its sprite or color from your animation)
    public SpriteRenderer Sprite { get { return sprite; } }

    // Multiplies the enemy's size. 1 = normal. His feet stay on the ground when this changes.
    public float ScaleMultiplier { get; set; } = 1f;

    private Camera cam;
    private SpriteRenderer sprite;

    private int direction = 1;            // +1 = walking right, -1 = walking left
    private float facingSign = 1f;        // +1 or -1, applied to the object's X scale
    private float pauseTimer = 0f;        // above 0 means standing still
    private float bobTime = 0f;
    private float bobOffset = 0f;
    private Color baseColor = Color.white;
    private Sprite normalSprite;
    private Vector3 playerHome;

    private float previousDist = 0f;
    private bool haveDist = false;
    private float currentPitch = 1f;
    private float currentVolume = 1f;

    // True after the player was caught. The enemy keeps walking in the same
    // direction until it is off screen, with no random turning or pausing,
    // so only one life is lost per pass.
    private bool exitingAfterCatch = false;

    // The enemy can only catch the player after it has been outside the zone at least once.
    private bool armed = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        cam = Camera.main;
        sprite = GetComponentInChildren<SpriteRenderer>();
        if (sprite != null)
        {
            baseColor = sprite.color;
            normalSprite = sprite.sprite;
        }
        if (playerVisual != null) playerHome = playerVisual.localPosition;

        SetUpAudio();

        GetView(out float centerX, out float halfWidth);
        if (watchZone >= halfWidth)
        {
            Debug.LogWarning("Enemy: Watch Zone (" + watchZone + ") is as wide as half the screen (" + halfWidth +
                             "). Lower it in the Inspector, or the enemy will never be able to catch you.");
        }

        FitToScreen();
        PlaceAtStart();
    }

    void SetUpAudio()
    {
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;   // plain 2D sound

        // No walking sound assigned: use the placeholder footstep, one per step
        if (walkSound == null && LevelRules.Instance != null && LevelRules.Instance.usePlaceholderSounds)
        {
            walkSound = PlaceholderAudio.Step;
            playOnEachStep = true;
        }
    }

    // Puts the enemy just off screen on the chosen side, walking inward
    void PlaceAtStart()
    {
        GetView(out float centerX, out float halfWidth);
        float reach = halfWidth + SpriteHalfWidth() + offscreenDistance;

        bool startLeft = startSide == StartSide.Left || (startSide == StartSide.Random && Random.value < 0.5f);

        Vector3 p = transform.position;
        p.x = centerX + (startLeft ? -reach : reach);
        transform.position = p;

        direction = startLeft ? 1 : -1;
    }

    void Update()
    {
        if (GameManager.Instance != null && (GameManager.Instance.GameOver || GameManager.Instance.Paused))
        {
            StopLoopSound();
            return;
        }

        float dt = Time.deltaTime;

        GetView(out float centerX, out float halfWidth);
        float spriteHalf = SpriteHalfWidth();
        float left = centerX - halfWidth - spriteHalf - offscreenDistance;
        float right = centerX + halfWidth + spriteHalf + offscreenDistance;

        Vector3 pos = transform.position;
        bool onScreen = pos.x > centerX - halfWidth - spriteHalf && pos.x < centerX + halfWidth + spriteHalf;

        // Random pause or random turn (never while walking off screen after a catch)
        if (pauseTimer > 0f)
        {
            pauseTimer -= dt;
        }
        else if (!exitingAfterCatch)
        {
            if ((onScreen || !pauseOnlyOnScreen) && Random.value < pauseChancePerSecond * dt)
                pauseTimer = Random.Range(minPauseTime, maxPauseTime);
            else if (Random.value < turnChancePerSecond * dt)
                direction = -direction;
        }

        bool walking = pauseTimer <= 0f;

        if (walking)
        {
            pos.x += direction * Mathf.Abs(speed) * dt;

            // Walking bob: one hop per step
            float previousTime = bobTime;
            bobTime += dt * stepsPerSecond;
            if (Mathf.FloorToInt(bobTime) != Mathf.FloorToInt(previousTime)) OnStep(onScreen);

            bobOffset = Mathf.Abs(Mathf.Sin(bobTime * Mathf.PI)) * bobHeight;
            bobOffset = Mathf.Round(bobOffset * 100f) / 100f;   // snap to whole pixels at 100 PPU
        }
        else
        {
            bobTime = 0f;
            bobOffset = 0f;
        }

        transform.position = pos;

        // Face the way he is walking (keeps the last facing while paused).
        // This mirrors the whole object, so the Flip X box on the Sprite Renderer stays yours to use.
        facingSign = (direction > 0) ? 1f : -1f;
        if (invertFacing) facingSign = -facingSign;

        // Passing in front of the player while they aren't holding it in (and have no pacifier) = caught
        bool inZone = Mathf.Abs(pos.x - playerX) <= watchZone;
        if (!inZone) armed = true;

        if (!exitingAfterCatch && armed && inZone && !PlayerInput.IsSafe)
        {
            armed = false;
            exitingAfterCatch = true;
            pauseTimer = 0f;   // stop pausing and walk off screen

            StopAllCoroutines();   // cancel any reaction still running
            ResetLook();

            if (GameManager.Instance != null && GameManager.Instance.TryUseNda())
            {
                // An NDA: he saw it, but he can't say a word. No life is lost.
                Debug.Log("Enemy was silenced by an NDA at x = " + pos.x);
                LevelHUD.Popup("NDA! He can't say a word.");
                LevelRules.PlaySfx(LevelRules.Sfx.Shield);
                StartCoroutine(SilencedReaction());
            }
            else
            {
                Debug.Log("Enemy caught the player at x = " + pos.x);
                StartCoroutine(CatchReaction());

                if (GameManager.Instance != null)
                    GameManager.Instance.LoseLife();
                else
                    Debug.LogWarning("Enemy: no GameManager found in the scene. Add the GameManager script to an empty GameObject.");
            }
        }

        // Turn around once he is far enough past the screen edge
        if (pos.x < left)
        {
            direction = 1;
            exitingAfterCatch = false;
        }
        else if (pos.x > right)
        {
            direction = -1;
            exitingAfterCatch = false;
        }

        UpdateSound(walking, onScreen, pos.x, centerX, halfWidth, spriteHalf, dt);
    }

    // Runs after the Pixel Perfect Camera has settled its size for the frame
    void LateUpdate()
    {
        FitToScreen();

        if (!fitToScreen)
        {
            // Fit To Screen is off: still apply the facing without touching the size
            Vector3 sc = transform.localScale;
            sc.x = Mathf.Abs(sc.x) * facingSign;
            transform.localScale = sc;
        }
    }

    // Scales the enemy to the chosen fraction of the screen height and puts his feet on the bottom edge.
    // Assumes the SpriteRenderer is on this object and its parents aren't scaled.
    void FitToScreen()
    {
        if (!fitToScreen || cam == null || !cam.orthographic) return;
        if (sprite == null || sprite.sprite == null) return;

        Bounds b = sprite.sprite.bounds;   // sprite size in world units at scale 1
        float visibleHeight = cam.orthographicSize * 2f;

        float s = visibleHeight * screenHeightFraction / b.size.y;
        if (snapToWholeScale) s = Mathf.Max(1f, Mathf.Round(s));
        s *= ScaleMultiplier;

        transform.localScale = new Vector3(s * facingSign, s, 1f);

        // Put the bottom of the sprite on the bottom of the screen (works for any pivot).
        // The bob only lifts him up from a resting point that sits bobHeight below the edge,
        // so at the highest point his feet are exactly on the edge and no gap ever shows.
        float screenBottom = cam.transform.position.y - cam.orthographicSize + bottomOffset;
        Vector3 p = transform.position;
        p.y = screenBottom - (b.center.y - b.extents.y) * s + bobOffset - bobHeight;
        transform.position = p;
    }

    // The camera's horizontal center and half width in world units
    void GetView(out float centerX, out float halfWidth)
    {
        centerX = 0f;
        halfWidth = 1.2f;   // fallback: 240 px at 100 PPU, if no camera is found

        if (cam != null && cam.orthographic)
        {
            centerX = cam.transform.position.x;
            halfWidth = cam.orthographicSize * cam.aspect;
        }
    }

    // Half the sprite's current width in world units
    float SpriteHalfWidth()
    {
        if (sprite != null && sprite.sprite != null)
            return sprite.sprite.bounds.extents.x * Mathf.Abs(transform.localScale.x);

        return 0.1f;
    }

    // --- Walking sound and Doppler effect ---

    void OnStep(bool onScreen)
    {
        if (!playOnEachStep || walkSound == null || audioSource == null) return;
        if (!useDoppler && muteWhenOffscreen && !onScreen) return;

        audioSource.PlayOneShot(walkSound, currentVolume);
    }

    void UpdateSound(bool walking, bool onScreen, float x, float centerX, float halfWidth, float spriteHalf, float dt)
    {
        float closeness = 1f;
        float pitchTarget = 1f;

        if (useDoppler)
        {
            // Volume: full while any part of him can be on screen, fading as he walks farther past the edge
            float beyondEdge = Mathf.Max(0f, Mathf.Abs(x - centerX) - (halfWidth + spriteHalf));
            closeness = 1f - Mathf.Clamp01(beyondEdge / Mathf.Max(0.01f, hearingRange));

            // Pitch: higher while he approaches the player, lower while he moves away
            float dist = Mathf.Abs(x - playerX);
            float approachSpeed = (haveDist && dt > 0f) ? (previousDist - dist) / dt : 0f;
            previousDist = dist;
            haveDist = true;

            float factor = walking ? Mathf.Clamp(approachSpeed / Mathf.Max(0.01f, Mathf.Abs(speed)), -1f, 1f) : 0f;
            pitchTarget = 1f + factor * pitchShift;
        }

        currentPitch = Mathf.Lerp(currentPitch, pitchTarget, 1f - Mathf.Exp(-pitchSmoothing * dt));
        currentVolume = walkVolume * (useDoppler ? Mathf.Lerp(farVolume, 1f, closeness) : 1f);

        if (audioSource == null || walkSound == null) return;

        audioSource.pitch = currentPitch;

        if (playOnEachStep) return;   // footsteps are played in OnStep with currentVolume

        bool audible = useDoppler || onScreen || !muteWhenOffscreen;
        bool shouldPlay = walking && audible;

        if (shouldPlay)
        {
            audioSource.volume = currentVolume;

            if (!audioSource.isPlaying)
            {
                audioSource.clip = walkSound;
                audioSource.loop = true;
                audioSource.Play();
            }
        }
        else if (audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }

    void StopLoopSound()
    {
        if (audioSource != null && audioSource.isPlaying) audioSource.Stop();
    }

    // --- Caught reaction ---

    IEnumerator CatchReaction()
    {
        if (enemyAnimator != null) enemyAnimator.SetTrigger(caughtTrigger);
        if (playerAnimator != null) playerAnimator.SetTrigger(caughtTrigger);

        if (playerVisual != null) StartCoroutine(ShakePlayer());

        if (customAnimation != null)
        {
            yield return StartCoroutine(customAnimation.Play(this));
        }
        else
        {
            // Turn to face the player, if a sprite for that was provided
            if (caughtSprite != null && sprite != null) sprite.sprite = caughtSprite;
            yield return StartCoroutine(DefaultEnemyReaction());
        }

        ResetLook();
    }

    // An NDA stopped him: he blinks blue and walks off without costing a life
    IEnumerator SilencedReaction()
    {
        float t = 0f;
        while (t < catchReactionTime)
        {
            t += Time.deltaTime;

            if (sprite != null)
                sprite.color = (Mathf.FloorToInt(t / 0.08f) % 2 == 0) ? silencedColor : baseColor;

            yield return null;
        }

        ResetLook();
    }

    // Built-in enemy reaction: blinks and swells
    IEnumerator DefaultEnemyReaction()
    {
        float t = 0f;
        while (t < catchReactionTime)
        {
            t += Time.deltaTime;
            float progress = Mathf.Clamp01(t / catchReactionTime);

            if (sprite != null)
                sprite.color = (Mathf.FloorToInt(t / 0.08f) % 2 == 0) ? flashColor : baseColor;

            ScaleMultiplier = 1f + popAmount * Mathf.Sin(progress * Mathf.PI);
            yield return null;
        }
    }

    // Player shake, settling down as it ends
    IEnumerator ShakePlayer()
    {
        float shake = playerVisual is RectTransform ? shakeAmount * 100f : shakeAmount;

        float t = 0f;
        while (t < catchReactionTime)
        {
            t += Time.deltaTime;
            float progress = Mathf.Clamp01(t / catchReactionTime);

            playerVisual.localPosition = playerHome + (Vector3)(Random.insideUnitCircle * shake * (1f - progress));
            yield return null;
        }

        playerVisual.localPosition = playerHome;
    }

    void ResetLook()
    {
        if (sprite != null) sprite.color = baseColor;
        if (sprite != null && caughtSprite != null && normalSprite != null && sprite.sprite == caughtSprite) sprite.sprite = normalSprite;
        ScaleMultiplier = 1f;
        if (playerVisual != null) playerVisual.localPosition = playerHome;
    }

    // Draws the watch zone in the Scene view when the enemy is selected
    void OnDrawGizmosSelected()
    {
        SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
        float height = sr != null ? sr.bounds.size.y : 0.4f;

        Gizmos.color = Color.yellow;
        Vector3 center = new Vector3(playerX, transform.position.y, transform.position.z);
        Gizmos.DrawWireCube(center, new Vector3(watchZone * 2f, height, 0.1f));
    }
}
