using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum TurnState
{
    Player,
    Enemy,
    Victory,
    Defeat,
    StartingTurn,
    SelectingCards,
    ViewingCards
}

public class TurnManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnergyManager energyManager;
    [SerializeField] private CardTargetingController targetingController;
    [SerializeField] private HandManager handManager;
    [SerializeField] private DeckManager deckManager;
    [SerializeField] private Combatant player;
    [SerializeField] private CombatAnimator playerAnimator;
    [SerializeField] private DiceManager diceManager;
    [SerializeField] private StormManager stormManager;

    [Header("Encounter")]
    [SerializeField] private EncounterSpawner encounterSpawner;

    [Header("Rewards")]
    [SerializeField] private CardRewardManager cardRewardManager;
    [SerializeField] private float rewardDelay = 1.5f;

    [Header("UI")]
    [SerializeField] private Button endTurnButton;

    [Header("Turn Settings")]
    [SerializeField, Min(1)] private int cardsPerTurn = 5;
    [SerializeField, Min(0f)] private float diceRollDelay = 0.65f;
    [SerializeField] private ChargeManager chargeManager;
    [SerializeField] private CardSearchManager cardSearchManager;

    [Header("Relics")]
    [SerializeField] private RelicManager relicManager;

    private readonly List<EnemyController> enemies = new();
    private readonly HashSet<EnemyController> defeatedEnemies = new();

    public TurnState CurrentState { get; private set; }
    public int TurnNumber { get; private set; }

    public bool IsPlayerTurn =>
        CurrentState == TurnState.Player && TurnNumber > 0;

    public bool IsCombatOver =>
        CurrentState == TurnState.Victory ||
        CurrentState == TurnState.Defeat;

    private void Start()
    {
        endTurnButton.interactable = false;

        RunManager run = RunManager.Instance;

        player.InitializeHealth(
            run.MaxHealth,
            run.CurrentHealth
        );

        EncounterData encounter = run.GetNextEncounter();

        if (encounter == null)
        {
            Debug.LogError("Could not start encounter.");
            return;
        }

        encounterSpawner.SpawnEncounter(encounter);

        enemies.AddRange(encounterSpawner.SpawnedEnemies);

        if (enemies.Count == 0)
        {
            Debug.LogError("Encounter has no enemies.");
            return;
        }

        player.OnDeath += HandlePlayerDeath;
        player.OnHealthChanged += HandlePlayerHealthChanged;

        player.StatusEffects.OnStatusEffectsChanged
            += RefreshEnemyIntents;

        foreach (EnemyController enemy in enemies)
        {
            enemy.Combatant.OnDeath += HandleEnemyDeath;

            enemy.Combatant.StatusEffects.OnStatusEffectsChanged
                += RefreshEnemyIntents;
        }

        if (!player.IsAlive)
        {
            HandlePlayerDeath();
            return;
        }

        deckManager.InitializeDeck();

        relicManager.Initialize(enemies);

        StartPlayerTurn();
    }

    private void OnDestroy()
    {
        if (player != null)
        {
            player.OnDeath -= HandlePlayerDeath;

            player.OnHealthChanged
                -= HandlePlayerHealthChanged;

            if (player.StatusEffects != null)
            {
                player.StatusEffects.OnStatusEffectsChanged
                    -= RefreshEnemyIntents;
            }
        }

        foreach (EnemyController enemy in enemies)
        {
            if (enemy == null || enemy.Combatant == null)
                continue;

            enemy.Combatant.OnDeath -= HandleEnemyDeath;

            if (enemy.Combatant.StatusEffects != null)
            {
                enemy.Combatant.StatusEffects
                    .OnStatusEffectsChanged
                    -= RefreshEnemyIntents;
            }
        }
    }

    private void StartPlayerTurn()
    {
        if (IsCombatOver)
            return;

        StartCoroutine(PreparePlayerTurn());
    }

    private IEnumerator PreparePlayerTurn()
    {
        CurrentState = TurnState.StartingTurn;

        endTurnButton.interactable = false;

        TurnNumber++;

        player.ClearBlock();
        energyManager.Refill();
        stormManager.ResetStorm();

        // Combat start and turn start relics.
        relicManager.BeginTurn(TurnNumber == 1);

        if (IsCombatOver)
            yield break;

        int diceRoll = diceManager.Roll();

        yield return new WaitForSeconds(diceRollDelay);

        if (IsCombatOver)
            yield break;

        // Dice relics.
        relicManager.HandleDiceRoll(diceRoll);

        if (IsCombatOver)
            yield break;

        // Prepare enemy intents.
        foreach (EnemyController enemy in enemies)
        {
            if (enemy.IsAlive)
            {
                enemy.PrepareIntent(diceRoll);
            }
        }

        RefreshEnemyIntents();

        // Normal card draw.
        handManager.DrawCards(cardsPerTurn);

        CurrentState = TurnState.Player;

        relicManager.EnableManualRelics();

        endTurnButton.interactable = true;

        Debug.Log(
            $"Player turn {TurnNumber} started. " +
            $"Dice roll: {diceRoll}"
        );
    }

    public void EndPlayerTurn()
    {
        if (!IsPlayerTurn)
            return;

        CurrentState = TurnState.Enemy;

        endTurnButton.interactable = false;

        targetingController.CancelSelection();

        relicManager.EndTurn();

        handManager.DiscardHand();

        player.StatusEffects.EndTurn();

        StartCoroutine(ExecuteEnemyTurn());
    }

    private IEnumerator ExecuteEnemyTurn()
    {
        Debug.Log("Enemy turn started.");

        foreach (EnemyController enemy in enemies)
        {
            if (IsCombatOver || !player.IsAlive)
                yield break;

            if (!enemy.IsAlive)
                continue;

            yield return enemy.ExecuteTurn();

            if (!IsCombatOver && enemy.IsAlive)
            {
                enemy.Combatant.StatusEffects.EndTurn();
            }
        }

        if (!IsCombatOver)
        {
            StartPlayerTurn();
        }
    }

    private void HandleEnemyDeath()
    {
        if (IsCombatOver)
            return;

        foreach (EnemyController enemy in enemies)
        {
            if (enemy.IsAlive)
                continue;

            if (!defeatedEnemies.Add(enemy))
                continue;

            enemy.ClearIntents();
            enemy.CombatAnimator.PlayDefeat();

            Debug.Log($"{enemy.name} defeated!");
        }

        RefreshEnemyIntents();

        foreach (EnemyController enemy in enemies)
        {
            if (enemy.IsAlive)
                return;
        }

        HandleVictory();
    }

    private void HandleVictory()
    {
        if (IsCombatOver)
            return;

        CurrentState = TurnState.Victory;

        FinishCombat();

        RunManager.Instance.SetCurrentHealth(
            player.CurrentHealth
        );

        RunManager.Instance.RegisterVictory();

        playerAnimator.PlayVictory();

        Debug.Log("VICTORY!");

        StartCoroutine(ShowRewardsAfterVictory());
    }

    private IEnumerator ShowRewardsAfterVictory()
    {
        yield return new WaitForSeconds(rewardDelay);

        cardRewardManager.ShowRewards();
    }

    private void HandlePlayerDeath()
    {
        if (IsCombatOver)
            return;

        CurrentState = TurnState.Defeat;

        FinishCombat();

        RunManager.Instance.SetCurrentHealth(0);

        playerAnimator.PlayDefeat();

        Debug.Log("DEFEAT!");
    }

    private void FinishCombat()
    {
        StopAllCoroutines();
        relicManager.EndCombat();
        cardSearchManager.CancelSearch();

        targetingController.CancelSelection();

        foreach (EnemyController enemy in enemies)
        {
            enemy.ClearIntents();
        }

        endTurnButton.interactable = false;
    }

    public bool BeginCardSelection()
    {
        if (!IsPlayerTurn)
            return false;

        CurrentState = TurnState.SelectingCards;

        endTurnButton.interactable = false;

        targetingController.CancelSelection();

        return true;
    }

    public void EndCardSelection()
    {
        if (CurrentState != TurnState.SelectingCards)
            return;

        CurrentState = TurnState.Player;

        endTurnButton.interactable = true;
    }

    private void HandlePlayerHealthChanged(int current, int max)
    {
        RunManager.Instance.SetCurrentHealth(current);
    }

    public bool BeginViewingCards()
    {
        if (!IsPlayerTurn)
            return false;

        CurrentState = TurnState.ViewingCards;

        endTurnButton.interactable = false;

        targetingController.CancelSelection();

        return true;
    }

    public void EndViewingCards()
    {
        if (CurrentState != TurnState.ViewingCards)
            return;

        CurrentState = TurnState.Player;

        endTurnButton.interactable = true;
    }

    private void RefreshEnemyIntents()
    {
        if (IsCombatOver ||
            CurrentState == TurnState.Enemy ||
            TurnNumber == 0)
            return;

        int playerVulnerable = player.StatusEffects.GetStacks(
            StatusEffectType.Vulnerable
        );

        // Account for the end of the player's turn.
        playerVulnerable = Mathf.Max(
            0,
            playerVulnerable - 1
        );

        foreach (EnemyController enemy in enemies)
        {
            if (enemy == null || !enemy.IsAlive)
                continue;

            enemy.RefreshIntentPreview(
                ref playerVulnerable
            );
        }
    }
}