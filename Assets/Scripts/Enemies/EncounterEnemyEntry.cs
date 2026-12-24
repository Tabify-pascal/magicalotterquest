using System;
using UnityEngine;

[Serializable]
public class EncounterEnemyEntry
{
    public EnemyData enemy;

    public EnemyBehaviourData behaviourOverride;

    [Min(0)] public int spawnSlot;
}