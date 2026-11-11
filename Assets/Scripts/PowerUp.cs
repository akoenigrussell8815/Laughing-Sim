using UnityEngine;

// A power-up that drifts across the screen. Click it to collect it.
// LevelRules creates these, so nothing needs to be placed in the scene.
public class PowerUp : ClickTarget
{
    public enum Kind
    {
        Pacifier,   // safe for a few seconds without holding
        Nda         // the next catch is cancelled
    }

    private Kind kind;
    private float direction = 1f;
    private float speed = 0.35f;
    private float baseY;
    private float driftTime;

    public void Launch(Kind kind, bool fromLeft, float speed, float y)
    {
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();

        this.kind = kind;
        this.speed = Mathf.Max(0.05f, speed);
        baseY = y;
        direction = fromLeft ? 1f : -1f;
        clickPadding = 0.08f;   // a little generous, so they are easy to grab

        LevelRules.GetView(out Vector2 center, out float halfWidth, out float halfHeight);
        transform.position = new Vector3(center.x - direction * (halfWidth + HalfWidth()), y, 0f);
    }

    protected override void OnClicked()
    {
        if (LevelRules.Instance != null) LevelRules.Instance.Collect(kind);
        Destroy(gameObject);
    }

    void Update()
    {
        GameManager gm = GameManager.Instance;
        if (gm != null && (gm.GameOver || gm.Paused)) return;

        float dt = Time.deltaTime;
        driftTime += dt;

        LevelRules.GetView(out Vector2 center, out float halfWidth, out float halfHeight);

        Vector3 pos = transform.position;
        pos.x += direction * speed * dt;
        pos.y = baseY + Mathf.Sin(driftTime * 3f) * 0.03f;   // gentle float
        transform.position = pos;

        // Missed it: gone once it is fully off the far side
        float edge = halfWidth + HalfWidth() + 0.05f;
        if ((direction > 0f && pos.x > center.x + edge) || (direction < 0f && pos.x < center.x - edge))
            Destroy(gameObject);
    }

    float HalfWidth()
    {
        if (spriteRenderer != null && spriteRenderer.sprite != null)
            return spriteRenderer.sprite.bounds.extents.x * Mathf.Abs(transform.localScale.x);

        return 0.15f;
    }
}
