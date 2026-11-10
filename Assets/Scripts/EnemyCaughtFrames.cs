using System.Collections;
using UnityEngine;

// Ready-made enemy animation that plays a list of sprite frames you drew.
// Add it to the Enemy object, fill in Frames, and drag it into the "Custom Animation"
// slot on the Enemy script. Keep the frames the same pixel size as his normal sprite,
// because he is scaled to fit the screen.
public class EnemyCaughtFrames : EnemyCaughtAnimation
{
    [Tooltip("Your animation frames, in order")]
    public Sprite[] frames;
    public float framesPerSecond = 12f;

    public override IEnumerator Play(Enemy enemy)
    {
        SpriteRenderer sr = enemy.Sprite;
        if (sr == null || frames == null || frames.Length == 0) yield break;

        Sprite original = sr.sprite;
        float wait = 1f / Mathf.Max(1f, framesPerSecond);

        foreach (Sprite frame in frames)
        {
            sr.sprite = frame;
            yield return new WaitForSeconds(wait);
        }

        sr.sprite = original;
    }
}
