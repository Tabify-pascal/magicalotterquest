using System;
using UnityEngine;

[Serializable]
public class EncounterEnemyEntry
{
    public EnemyData enemy;

    [Min(0)] public int spawnSlot;
}