using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class EnemyDiceBehaviour
{
    [Range(1, 6)]
    public int diceRoll = 1;

    public List<EnemyIntent> intents = new();
}