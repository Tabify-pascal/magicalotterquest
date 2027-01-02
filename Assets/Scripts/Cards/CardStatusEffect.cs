using System;
using UnityEngine;

[Serializable]
public class CardStatusEffect
{
    public StatusEffectType type;

    [Min(0)]
    public int amount = 1;

    [Min(0)]
    public int upgradedAmount = 1;

    public bool applyToSelf;

    public int GetAmount(bool upgraded)
    {
        return upgraded
            ? upgradedAmount
            : amount;
    }
}