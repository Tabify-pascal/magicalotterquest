
using System;
using UnityEngine;

[RequireComponent(typeof(StatusEffectManager))]

public class Combatant : MonoBehaviour
{
    [SerializeField, Min(1)] private int maxHealth = 10;

    public int MaxHealth => maxHealth;
    public int CurrentHealth { get; private set; }
    public int CurrentBlock { get; private set; }

    public bool IsAlive => CurrentHealth > 0;

    public event Action<int, int> OnHealthChanged;
    public event Action<int> OnBlockChanged;
    public event Action OnDeath;

    public StatusEffectManager StatusEffects { get; private set; }


    private void Awake()
    {
        StatusEffects = GetComponent<StatusEffectManager>();

        CurrentHealth = maxHealth;
        CurrentBlock = 0;
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0 || !IsAlive)
            return;

        // Absorb damage with block.
        int absorbedDamage = Mathf.Min(CurrentBlock, amount);

        if (absorbedDamage > 0)
        {
            CurrentBlock -= absorbedDamage;
            OnBlockChanged?.Invoke(CurrentBlock);
        }

        int remainingDamage = amount - absorbedDamage;

        if (remainingDamage <= 0)
            return;

        // Apply remaining damage to health.
        CurrentHealth = Mathf.Max(
            0,
            CurrentHealth - remainingDamage
        );

        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);

        if (CurrentHealth == 0)
            OnDeath?.Invoke();
    }

    public void GainBlock(int amount)
    {
        if (amount <= 0 || !IsAlive)
            return;

        CurrentBlock += amount;

        OnBlockChanged?.Invoke(CurrentBlock);
    }

    public void ClearBlock()
    {
        if (CurrentBlock == 0)
            return;

        CurrentBlock = 0;

        OnBlockChanged?.Invoke(CurrentBlock);
    }

    public void InitializeHealth(int maximum, int current)
    {
        StatusEffects.ClearAll();
        maxHealth = Mathf.Max(1, maximum);
        CurrentHealth = Mathf.Clamp(current, 0, maxHealth);

        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
    }

    public int PreviewAttackDamage(
    Combatant target,
    int baseDamage)
    {
        if (target == null || !target.IsAlive)
            return 0;

        if (StatusEffects.HasEffect(StatusEffectType.Disarm))
            return 0;

        return StatusEffects.CalculateAttackDamage(
            baseDamage,
            target.StatusEffects
        );
    }

    public int Attack(Combatant target, int baseDamage)
    {
        if (!IsAlive || target == null || !target.IsAlive)
            return 0;

        if (baseDamage <= 0)
            return 0;

        if (StatusEffects.TryConsumeDisarm())
            return 0;

        int damage = StatusEffects.CalculateAttackDamage(
            baseDamage,
            target.StatusEffects
        );

        StatusEffects.ConsumeNextAttackStrength();

        target.TakeDamage(damage);

        return damage;
    }

    public int Heal(int amount)
    {
        if (amount <= 0 || !IsAlive)
            return 0;

        int previousHealth = CurrentHealth;

        CurrentHealth = Mathf.Min(
            maxHealth,
            CurrentHealth + amount
        );

        int healed = CurrentHealth - previousHealth;

        if (healed > 0)
        {
            OnHealthChanged?.Invoke(
                CurrentHealth,
                maxHealth
            );
        }

        return healed;
    }
}
