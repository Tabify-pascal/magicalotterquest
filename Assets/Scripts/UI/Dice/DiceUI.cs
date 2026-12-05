using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class DiceUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private DiceManager diceManager;
    [SerializeField] private Image diceImage;

    [Header("Sprites")]
    [SerializeField] private Sprite[] diceFaces;
    [SerializeField] private Sprite[] rollFrames;

    [Header("Animation")]
    [SerializeField] private float rollDuration = 0.6f;
    [SerializeField] private float frameDuration = 0.08f;

    private Coroutine rollCoroutine;

    private void OnEnable()
    {
        diceManager.OnDiceRolled += PlayRoll;
    }

    private void OnDisable()
    {
        diceManager.OnDiceRolled -= PlayRoll;
    }

    private void PlayRoll(int result)
    {
        if (rollCoroutine != null)
            StopCoroutine(rollCoroutine);

        rollCoroutine = StartCoroutine(
            AnimateRoll(result)
        );
    }

    private IEnumerator AnimateRoll(int result)
    {
        float elapsed = 0f;
        int frame = 0;

        while (elapsed < rollDuration)
        {
            if (rollFrames.Length > 0)
            {
                diceImage.sprite =
                    rollFrames[frame % rollFrames.Length];
            }

            frame++;
            elapsed += frameDuration;

            yield return new WaitForSeconds(frameDuration);
        }

        diceImage.sprite = diceFaces[result - 1];

        rollCoroutine = null;
    }
}