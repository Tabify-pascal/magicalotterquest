using System;
using System.Collections.Generic;
using UnityEngine;

public class PowerManager : MonoBehaviour
{
    private readonly Dictionary<PowerType, int> activePowers = new();

    public IReadOnlyDictionary<PowerType, int> ActivePowers =>
        activePowers;

    public event Action OnPowersChanged;

    public int GetStacks(PowerType type)
    {
        return activePowers.TryGetValue(type, out int stacks)
            ? stacks
            : 0;
    }

    public void AddPower(PowerType type, int amount)
    {
        if (type == PowerType.None || amount <= 0)
            return;

        activePowers[type] = GetStacks(type) + amount;

        Debug.Log(
            $"Power {type}: {GetStacks(type)} stacks."
        );

        OnPowersChanged?.Invoke();
    }

    public void ClearPowers()
    {
        activePowers.Clear();

        OnPowersChanged?.Invoke();
    }
}