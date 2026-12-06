using UnityEngine;
using UnityEngine.InputSystem;

public class ChargeDebug : MonoBehaviour
{
    [SerializeField] private ChargeManager chargeManager;

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.gKey.wasPressedThisFrame)
        {
            chargeManager.GainCharges(1);
        }

        if (Keyboard.current.hKey.wasPressedThisFrame)
        {
            chargeManager.TrySpendCharge();
        }

        if (Keyboard.current.jKey.wasPressedThisFrame)
        {
            chargeManager.ClearCharges();
        }
    }
}