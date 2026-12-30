using System;
using UnityEngine;

public enum EnemyIntentType
{
    Attack,
    Block,
    Buff,
    Debuff,
    Heal,
    Unknown
}

[Serializable]
public class EnemyIntent
{
    [SerializeField] private EnemyIntentType type;

    [SerializeField, Min(0)] private int value;

    public EnemyIntentType Type => type;
    public int Value => value;

    [SerializeField]
    private StatusEffectType statusEffect;

    public StatusEffectType StatusEffect => statusEffect;

    public EnemyIntent(
    EnemyIntentType type,
    int value = 0,
    StatusEffectType statusEffect = StatusEffectType.None)
    {
        this.type = type;
        this.value = value;
        this.statusEffect = statusEffect;
    }
}