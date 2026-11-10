using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Ready-made life animation that plays a list of sprite frames you drew.
// Add it to any object (for example GameManager), fill in Frames, and drag it into
// the "Custom Life Animation" slot on GameManager. Works with UI Images and sprites.
public class LifeLostFrames : LifeLostAnimation
{
    [Tooltip("Your animation frames, in order")]
    public Sprite[] frames;
    public float framesPerSecond = 12f;

    public override IEnumerator Play(GameObject life)
    {
        Image image = life.GetComponent<Image>();
        SpriteRenderer spriteRenderer = life.GetComponent<SpriteRenderer>();

        if (frames == null || frames.Length == 0 || (image == null && spriteRenderer == null))
            yield break;

        Sprite original = image != null ? image.sprite : spriteRenderer.sprite;
        float wait = 1f / Mathf.Max(1f, framesPerSecond);

        foreach (Sprite frame in frames)
        {
            if (image != null) image.sprite = frame;
            else spriteRenderer.sprite = frame;

            yield return new WaitForSeconds(wait);
        }

        // Back to the normal picture so the life looks right after a restart
        if (image != null) image.sprite = original;
        else spriteRenderer.sprite = original;
    }
}
