using UnityEngine;
using UnityEngine.InputSystem;

public class DiceDebug : MonoBehaviour
{
    [SerializeField] private DiceManager diceManager;

    private void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.rKey.wasPressedThisFrame)
        {
            diceManager.Roll();
        }
    }
}