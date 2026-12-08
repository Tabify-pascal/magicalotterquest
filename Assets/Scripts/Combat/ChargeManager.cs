using System;
using UnityEngine;

public class ChargeManager : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField, Min(1)] private int maxCharges = 5;
    [SerializeField, Min(0)] private int chargeDamage = 1;

    [Header("References")]
    [SerializeField] private PowerManager powerManager;

    public int CurrentCharges { get; private set; }

    public int MaxCharges => maxCharges;
    public int ChargeDamage => chargeDamage + powerManager.GetStacks(PowerType.FireBreathing);

    public event Action<int> OnChargesChanged;

    public void GainCharges(int amount)
    {
        if (amount <= 0)
            return;

        CurrentCharges = Mathf.Min(
            CurrentCharges + amount,
            maxCharges
        );

        NotifyChargesChanged();
    }

    public bool TrySpendCharge()
    {
        if (CurrentCharges <= 0)
            return false;

        CurrentCharges--;

        NotifyChargesChanged();

        return true;
    }

    public void ClearCharges()
    {
        CurrentCharges = 0;

        NotifyChargesChanged();
    }

    private void NotifyChargesChanged()
    {
        OnChargesChanged?.Invoke(CurrentCharges);
    }
}