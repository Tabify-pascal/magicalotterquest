using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class RelicEffect
{
    public RelicTrigger trigger;

    public RelicEffectType effectType;

    [Min(0)]
    public int amount = 1;

    [Header("Dice Settings")]
    public List<int> diceResults = new();

    public bool MatchesDiceRoll(int roll)
    {
        return diceResults.Contains(roll);
    }
}