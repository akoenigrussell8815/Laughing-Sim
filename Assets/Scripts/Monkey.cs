using UnityEngine;

// Runs across the screen. If it reaches the middle it makes the player laugh,
// which adds to the laugh meter. Clicking it first scares it away.
// LevelRules creates these, so nothing needs to be placed in the scene.
public class Monkey : ClickTarget
{
    private float direction = 1f;   // +1 = running right, -1 = running left
    private float speed = 1f;
    private float laugh = 8f;
    private float baseY;
    private bool canBeShooed = true;
    private bool delivered;         // already made the player laugh
    private bool scared;            // clicked, running away
    private float runTime;

    public void Launch(bool fromLeft, float speed, float laugh, float y, bool canBeShooed)
    {
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();

        this.speed = Mathf.Max(0.1f, speed);
        this.laugh = laugh;
        this.canBeShooed = canBeShooed;
        baseY = y;
        direction = fromLeft ? 1f : -1f;

        LevelRules.GetView(out Vector2 center, out float halfWidth, out float halfHeight);
        transform.position = new Vector3(center.x - direction * (halfWidth + HalfWidth()), y, 0f);
        Face();
    }

    protected override bool CanBeClicked { get { return canBeShooed && !scared && !delivered; } }

    protected override void OnClicked()
    {
        scared = true;
        direction = -direction;
        speed *= 1.8f;
        Face();

        LevelHUD.Popup("Shoo!");
        LevelRules.PlaySfx(LevelRules.Sfx.Shoo);
    }

    void Update()
    {
        GameManager gm = GameManager.Instance;
        if (gm != null && (gm.GameOver || gm.Paused)) return;

        float dt = Time.deltaTime;
        runTime += dt;

        LevelRules.GetView(out Vector2 center, out float halfWidth, out float halfHeight);

        Vector3 pos = transform.position;
        pos.x += direction * speed * dt;
        pos.y = baseY + Mathf.Abs(Mathf.Sin(runTime * 12f)) * 0.04f;   // little hops
        transform.position = pos;

        // Reaching the middle of the screen sets the player off
        if (!delivered && !scared)
        {
            bool reachedMiddle = direction > 0f ? pos.x >= center.x : pos.x <= center.x;
            if (reachedMiddle)
            {
                delivered = true;

                if (LaughMeter.Instance != null) LaughMeter.Instance.AddLaughter(laugh);
                LevelHUD.Popup("The monkey set you off! +" + Mathf.RoundToInt(laugh));
            }
        }

        // Gone once it is fully off the far side
        float edge = halfWidth + HalfWidth() + 0.05f;
        if ((direction > 0f && pos.x > center.x + edge) || (direction < 0f && pos.x < center.x - edge))
            Destroy(gameObject);
    }

    // The placeholder art faces right
    void Face()
    {
        if (spriteRenderer != null) spriteRenderer.flipX = direction < 0f;
    }

    float HalfWidth()
    {
        if (spriteRenderer != null && spriteRenderer.sprite != null)
            return spriteRenderer.sprite.bounds.extents.x * Mathf.Abs(transform.localScale.x);

        return 0.2f;
    }
}
