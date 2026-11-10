using System.Collections;
using UnityEngine;

// Base class for your own "enemy caught the player" animation.
//
// HOW TO MAKE ONE
// 1. Create a new script (for example MyEnemyAnimation.cs) that inherits from EnemyCaughtAnimation.
//    The file name must match the class name. Copy the example at the bottom of this file.
// 2. Put the animation steps inside Play(). Use "yield return null;" to wait one frame, or
//    "yield return new WaitForSeconds(0.1f);" to wait a set time.
// 3. Add your script as a component on the Enemy object.
// 4. Drag that component into the "Custom Animation" slot on the Enemy script.
//
// The enemy keeps walking off screen while your animation plays. Things you can use on "enemy":
//   enemy.Sprite            the SpriteRenderer (change .sprite for frames, or .color)
//   enemy.ScaleMultiplier   1 = normal size. His feet stay on the ground when you change it.
// Put anything you change back at the end of Play(). If you swap sprite frames, keep them the
// same pixel size as his normal sprite, because he is scaled to fit the screen.
public abstract class EnemyCaughtAnimation : MonoBehaviour
{
    public abstract IEnumerator Play(Enemy enemy);
}

/* EXAMPLE: grows to 1.2x size and back over half a second.
   Save this in its own file named MyEnemyAnimation.cs

using System.Collections;
using UnityEngine;

public class MyEnemyAnimation : EnemyCaughtAnimation
{
    public float duration = 0.5f;

    public override IEnumerator Play(Enemy enemy)
    {
        for (float time = 0f; time < duration; time += Time.deltaTime)
        {
            enemy.ScaleMultiplier = 1f + 0.2f * Mathf.Sin(Mathf.PI * time / duration);
            yield return null;
        }

        enemy.ScaleMultiplier = 1f;
    }
}
*/
