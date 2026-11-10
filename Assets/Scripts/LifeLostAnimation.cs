using System.Collections;
using UnityEngine;

// Base class for your own "a life was lost" animation.
//
// HOW TO MAKE ONE
// 1. Create a new script (for example MyLifeAnimation.cs) that inherits from LifeLostAnimation.
//    The file name must match the class name. Copy the example at the bottom of this file.
// 2. Put the animation steps inside Play(). Use "yield return null;" to wait one frame, or
//    "yield return new WaitForSeconds(0.1f);" to wait a set time.
// 3. Add your script as a component on any object (the GameManager object is a good place).
// 4. Drag that component into the "Custom Life Animation" slot on GameManager.
//
// "life" is the life that was just lost (a UI Image or a sprite). When Play() finishes, the
// life is hidden automatically. If your animation changes the life's scale, rotation, color or
// sprite, put it back at the end so the life looks normal when the scene restarts.
public abstract class LifeLostAnimation : MonoBehaviour
{
    public abstract IEnumerator Play(GameObject life);
}

/* EXAMPLE: spins the life once, then it disappears.
   Save this in its own file named MyLifeAnimation.cs

using System.Collections;
using UnityEngine;

public class MyLifeAnimation : LifeLostAnimation
{
    public float duration = 0.5f;

    public override IEnumerator Play(GameObject life)
    {
        Transform t = life.transform;

        for (float time = 0f; time < duration; time += Time.deltaTime)
        {
            t.localRotation = Quaternion.Euler(0f, 0f, 360f * time / duration);
            yield return null;
        }

        t.localRotation = Quaternion.identity;
    }
}
*/
