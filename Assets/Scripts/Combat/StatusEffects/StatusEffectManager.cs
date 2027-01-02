using System;
using System.Collections.Generic;
using UnityEngine;

public class StatusEffectManager : MonoBehaviour
{
    private readonly Dictionary<StatusEffectType, int>
        effects = new();

    public event Action OnStatusEffectsChanged;

    public IReadOnlyDictionary<StatusEffectType, int>
        Effects => effects;

    private int temporaryStrength;
    private int nextAttackStrength;

    public int GetStacks(StatusEffectType type)
    {
        return effects.TryGetValue(type, out int stacks)
            ? stacks
            : 0;
    }

    public bool HasEffect(StatusEffectType type)
    {
        return GetStacks(type) > 0;
    }

    public void Apply(StatusEffectType type, int amount)
    {
        if (type == StatusEffectType.None || amount <= 0)
            return;

        effects[type] = GetStacks(type) + amount;

        Debug.Log(
            $"{name} gains {amount} {type}. " +
            $"Total: {effects[type]}"
        );

        OnStatusEffectsChanged?.Invoke();
    }

    public void Remove(StatusEffectType type, int amount = 1)
    {
        if (amount <= 0 || !effects.TryGetValue(
            type, out int stacks))
            return;

        stacks -= amount;

        if (stacks <= 0)
        {
            effects.Remove(type);
        }
        else
        {
            effects[type] = stacks;
        }

        OnStatusEffectsChanged?.Invoke();
    }

    public void ClearAll()
    {
        temporaryStrength = 0;
        nextAttackStrength = 0;

        effects.Clear();

        OnStatusEffectsChanged?.Invoke();
    }

    public int CalculateAttackDamage(
    int baseDamage,
    StatusEffectManager target)
    {
        return CalculateAttackDamage(
            baseDamage,
            GetStacks(StatusEffectType.Strength),
            HasEffect(StatusEffectType.Weak),
            target.HasEffect(StatusEffectType.Vulnerable)
        );
    }

    public static int CalculateAttackDamage(
        int baseDamage,
        int strength,
        bool isWeak,
        bool isVulnerable)
    {
        if (baseDamage <= 0)
            return 0;

        int damage = baseDamage;

        damage += strength;

        if (isWeak)
            damage--;

        if (isVulnerable)
            damage++;

        return Mathf.Max(0, damage);
    }

    public bool TryConsumeDisarm()
    {
        if (!HasEffect(StatusEffectType.Disarm))
            return false;

        Remove(StatusEffectType.Disarm);

        Debug.Log($"{name} is disarmed!");

        return true;
    }

    public void EndTurn()
    {
        Remove(StatusEffectType.Weak);
        Remove(StatusEffectType.Vulnerable);

        if (temporaryStrength > 0)
        {
            int amount = temporaryStrength;

            temporaryStrength = 0;

            Remove(StatusEffectType.Strength, amount);
        }
    }

    public void GainTemporaryStrength(int amount)
    {
        if (amount <= 0)
            return;

        temporaryStrength += amount;

        Apply(StatusEffectType.Strength, amount);
    }

    public void GainNextAttackStrength(int amount)
    {
        if (amount <= 0)
            return;

        nextAttackStrength += amount;

        Apply(StatusEffectType.Strength, amount);
    }

    public void ConsumeNextAttackStrength()
    {
        if (nextAttackStrength <= 0)
            return;

        int amount = nextAttackStrength;

        nextAttackStrength = 0;

        Remove(StatusEffectType.Strength, amount);
    }

#if UNITY_EDITOR

    [ContextMenu("Debug/Add Strength")]
    private void DebugStrength()
    {
        Apply(StatusEffectType.Strength, 1);
    }

    [ContextMenu("Debug/Add Weak")]
    private void DebugWeak()
    {
        Apply(StatusEffectType.Weak, 1);
    }

    [ContextMenu("Debug/Add Vulnerable")]
    private void DebugVulnerable()
    {
        Apply(StatusEffectType.Vulnerable, 1);
    }

    [ContextMenu("Debug/Add Disarm")]
    private void DebugDisarm()
    {
        Apply(StatusEffectType.Disarm, 1);
    }

    [ContextMenu("Debug/Clear All")]
    private void DebugClear()
    {
        ClearAll();
    }

#endif
}
