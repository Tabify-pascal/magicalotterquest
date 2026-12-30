using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Combatant))]
[RequireComponent(typeof(CombatAnimator))]
public class EnemyController : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private Vector3 spawnOffset = Vector3.zero;

    [Header("References")]
    [SerializeField] private Combatant player;
    [SerializeField] private CombatAnimator playerAnimator;
    [SerializeField] private EnemyIntentContainer intentUI;

    private readonly List<EnemyIntent> currentIntents = new();

    private Combatant combatant;
    private CombatAnimator combatAnimator;
    private EnemyBehaviourData behaviourOverride;

    public Combatant Combatant => combatant;
    public CombatAnimator CombatAnimator => combatAnimator;
    public EnemyData Data { get; private set; }
    public bool IsAlive => combatant.IsAlive;
    public Vector3 SpawnOffset => spawnOffset;

    private void Awake()
    {
        combatant = GetComponent<Combatant>();
        combatAnimator = GetComponent<CombatAnimator>();
    }

    public void Initialize(
    EnemyData data,
    Combatant player,
    CombatAnimator playerAnimator,
    EnemyBehaviourData behaviourOverride = null
)
    {
        Data = data;

        this.player = player;
        this.playerAnimator = playerAnimator;
        this.behaviourOverride = behaviourOverride;

        combatant.InitializeHealth(
            data.maxHealth,
            data.maxHealth
        );

        ClearIntents();
    }

    public void PrepareIntent(int diceRoll)
    {
        ClearIntents();

        if (!IsAlive)
            return;

        IReadOnlyList<EnemyIntent> intents =
            behaviourOverride != null
                ? behaviourOverride.GetIntents(diceRoll)
                : Data.GetIntents(diceRoll);

        currentIntents.AddRange(intents);

        Debug.Log(
            $"{name} prepared {currentIntents.Count} " +
            $"intents for dice roll {diceRoll}."
        );
    }

    public void ClearIntents()
    {
        currentIntents.Clear();
        intentUI.Clear();
    }

    public IEnumerator ExecuteTurn()
    {
        intentUI.Clear();

        if (!IsAlive)
            yield break;

        combatant.ClearBlock();

        foreach (EnemyIntent intent in currentIntents)
        {
            if (!IsAlive || !player.IsAlive)
                break;

            switch (intent.Type)
            {
                case EnemyIntentType.Attack:
                    yield return ExecuteAttack(intent.Value);
                    break;

                case EnemyIntentType.Block:
                    combatant.GainBlock(intent.Value);

                    Debug.Log(
                        $"{name} gains {intent.Value} Block."
                    );

                    yield return new WaitForSeconds(0.4f);
                    break;

                case EnemyIntentType.Buff:
                    combatant.StatusEffects.Apply(
                        intent.StatusEffect,
                        intent.Value
                    );

                    Debug.Log(
                        $"{name} applies {intent.Value} " +
                        $"{intent.StatusEffect} to itself."
                    );

                    yield return new WaitForSeconds(0.4f);
                    break;

                case EnemyIntentType.Debuff:
                    player.StatusEffects.Apply(
                        intent.StatusEffect,
                        intent.Value
                    );

                    Debug.Log(
                        $"{name} applies {intent.Value} " +
                        $"{intent.StatusEffect} to the player."
                    );

                    yield return new WaitForSeconds(0.4f);
                    break;

                default:
                    Debug.LogWarning(
                        $"Intent {intent.Type} is not implemented."
                    );
                    break;
            }
        }
    }

    private IEnumerator ExecuteAttack(int damage)
    {
        yield return new WaitForSeconds(0.4f);

        combatAnimator.PlayAttack();

        yield return new WaitForSeconds(0.4f);

        if (!IsAlive || !player.IsAlive)
            yield break;

        int previousHealth = player.CurrentHealth;

        damage = combatant.Attack(player, damage);

        if (player.IsAlive &&
            player.CurrentHealth < previousHealth)
        {
            playerAnimator.PlayHurt();
        }

        Debug.Log($"{name} attacks for {damage} damage!");

        yield return new WaitForSeconds(0.5f);
    }

    public void RefreshIntentPreview(
    ref int playerVulnerable)
    {
        if (!IsAlive)
        {
            intentUI.Clear();
            return;
        }

        intentUI.ShowIntents(
            currentIntents,
            combatant.StatusEffects,
            ref playerVulnerable
        );
    }
}