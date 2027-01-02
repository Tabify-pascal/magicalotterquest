using System.Collections.Generic;
using UnityEngine;

public class RelicManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Combatant player;
    [SerializeField] private EnergyManager energyManager;
    [SerializeField] private HandManager handManager;
    [SerializeField] private ChargeManager chargeManager;
    [SerializeField] private TurnManager turnManager;

    private IReadOnlyList<EnemyController> enemies;

    private IReadOnlyList<RelicInstance> Relics =>
        RunManager.Instance.Relics;

    public void Initialize(
        IReadOnlyList<EnemyController> spawnedEnemies)
    {
        enemies = spawnedEnemies;

        foreach (RelicInstance relic in Relics)
        {
            relic.ResetRoom();
            relic.ResetCombat();
        }
    }

    public void BeginTurn(bool firstTurn)
    {
        foreach (RelicInstance relic in Relics)
        {
            relic.ResetTurn();
        }

        if (firstTurn)
        {
            TriggerRelics(RelicTrigger.CombatStart);
        }

        TriggerRelics(RelicTrigger.TurnStart);
    }

    public void HandleDiceRoll(int roll)
    {
        TriggerRelics(RelicTrigger.DiceRoll, roll);
    }

    public void EnableManualRelics()
    {
        foreach (RelicInstance relic in Relics)
        {
            if (relic.Data.IsManual && relic.CanUse())
            {
                relic.SetAvailable(true);
            }
        }
    }

    public void EndTurn()
    {
        TriggerRelics(RelicTrigger.TurnEnd);

        DisableManualRelics();
    }

    public void EndCombat()
    {
        DisableManualRelics();
    }

    private void DisableManualRelics()
    {
        foreach (RelicInstance relic in Relics)
        {
            relic.SetAvailable(false);
        }
    }

    private void TriggerRelics(
        RelicTrigger trigger,
        int diceRoll = 0)
    {
        foreach (RelicInstance relic in Relics)
        {
            if (!player.IsAlive || turnManager.IsCombatOver)
                return;

            if (!relic.CanUse())
                continue;

            bool triggered = false;

            foreach (RelicEffect effect in relic.Data.effects)
            {
                if (effect == null ||
                    effect.trigger != trigger)
                    continue;

                if (trigger == RelicTrigger.DiceRoll &&
                    !effect.MatchesDiceRoll(diceRoll))
                    continue;

                if (ExecuteEffect(effect))
                {
                    triggered = true;
                }
            }

            if (!triggered)
                continue;

            if (relic.Data.usage != RelicUsage.Unlimited)
            {
                relic.SetAvailable(true);
                relic.TryConsume();
            }

            relic.NotifyTriggered();

            Debug.Log(
                $"Relic triggered: {relic.Data.relicName}"
            );
        }
    }

    public void ActivateRelic(RelicInstance relic)
    {
        if (relic == null ||
            !turnManager.IsPlayerTurn ||
            !player.IsAlive ||
            !relic.IsAvailable ||
            !relic.CanUse())
            return;

        if (!relic.Data.IsManual)
            return;

        bool activated = false;

        foreach (RelicEffect effect in relic.Data.effects)
        {
            if (effect == null ||
                effect.trigger != RelicTrigger.Manual)
                continue;

            if (ExecuteEffect(effect))
            {
                activated = true;
            }
        }

        if (!activated)
            return;

        relic.TryConsume();

        relic.NotifyTriggered();

        Debug.Log(
            $"Relic activated: {relic.Data.relicName}"
        );
    }

    private bool ExecuteEffect(RelicEffect effect)
    {
        int amount = effect.amount;

        if (amount <= 0)
            return false;

        switch (effect.effectType)
        {
            case RelicEffectType.GainEnergy:

                energyManager.GainEnergy(amount);
                return true;

            case RelicEffectType.GainBlock:

                player.GainBlock(amount);
                return true;

            case RelicEffectType.DrawCards:

                handManager.DrawCards(amount);
                return true;

            case RelicEffectType.Heal:

                return player.Heal(amount) > 0;

            case RelicEffectType.GainCharges:

                chargeManager.GainCharges(amount);
                return true;

            case RelicEffectType.GainStrength:

                player.StatusEffects.Apply(
                    StatusEffectType.Strength,
                    amount
                );

                return true;

            case RelicEffectType.GainTemporaryStrength:

                player.StatusEffects
                    .GainTemporaryStrength(amount);

                return true;

            case RelicEffectType.GainNextAttackStrength:

                player.StatusEffects
                    .GainNextAttackStrength(amount);

                return true;

            case RelicEffectType.ApplyWeak:

                ApplyToAllEnemies(
                    StatusEffectType.Weak,
                    amount
                );

                return true;

            case RelicEffectType.ApplyVulnerable:

                ApplyToAllEnemies(
                    StatusEffectType.Vulnerable,
                    amount
                );

                return true;

            default:

                Debug.LogWarning(
                    $"Relic effect not implemented: " +
                    $"{effect.effectType}"
                );

                return false;
        }
    }

    private void ApplyToAllEnemies(
        StatusEffectType type,
        int amount)
    {
        foreach (EnemyController enemy in enemies)
        {
            if (enemy == null || !enemy.IsAlive)
                continue;

            enemy.Combatant.StatusEffects.Apply(
                type,
                amount
            );
        }
    }
}