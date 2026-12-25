using System.Collections.Generic;
using UnityEngine;

public class RunManager : MonoBehaviour
{
    public static RunManager Instance { get; private set; }

    public MapInstance CurrentMap { get; private set; }

    [Header("Starting Deck")]
    [SerializeField] private List<StartingDeckEntry> startingDeck = new();

    [Header("Levels")]
    [SerializeField] private List<LevelData> levels = new();

    private EncounterData previousEncounter;

    public int CurrentLevelIndex { get; private set; }

    public EncounterType NextEncounterType { get; private set; }

    public LevelData CurrentLevel =>
        levels != null && CurrentLevelIndex >= 0 &&
        CurrentLevelIndex < levels.Count
            ? levels[CurrentLevelIndex]
            : null;

    [Header("Player Stats")]
    [SerializeField, Min(1)] private int startingMaxHealth = 10;

    private readonly List<CardInstance> deck = new();

    public IReadOnlyList<CardInstance> Deck => deck;

    public int MaxHealth { get; private set; }
    public int CurrentHealth { get; private set; }
    public int CombatsWon { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        StartNewRun();
    }

    public void StartNewRun()
    {
        deck.Clear();
        CurrentMap = null;

        CurrentLevelIndex = 0;
        previousEncounter = null;
        NextEncounterType = EncounterType.Normal;

        MaxHealth = startingMaxHealth;
        CurrentHealth = MaxHealth;
        CombatsWon = 0;

        foreach (StartingDeckEntry entry in startingDeck)
        {
            if (entry == null || entry.card == null)
                continue;

            for (int i = 0; i < entry.amount; i++)
            {
                deck.Add(new CardInstance(
                    entry.card,
                    entry.isUpgraded
                ));
            }
        }

        Debug.Log($"New run started with {deck.Count} cards.");
    }

    public void AddCard(CardInstance card)
    {
        if (card == null)
            return;

        deck.Add(card);

        Debug.Log($"Added {card.Name}. Deck size: {deck.Count}");
    }

    public void SetCurrentHealth(int health)
    {
        CurrentHealth = Mathf.Clamp(health, 0, MaxHealth);
    }

    public void RegisterVictory()
    {
        CombatsWon++;
    }

    public EncounterData GetNextEncounter()
    {
        if (CurrentLevel == null)
        {
            Debug.LogError("No current level available.");
            return null;
        }

        EncounterData encounter = CurrentLevel.GetRandomEncounter(
            NextEncounterType,
            previousEncounter
        );

        if (encounter == null)
            return null;

        previousEncounter = encounter;

        Debug.Log(
            $"Selected encounter: {encounter.encounterName} " +
            $"in {CurrentLevel.levelName}"
        );

        return encounter;
    }

    public void SetNextEncounterType(EncounterType type)
    {
        NextEncounterType = type;
    }

    public void AdvanceLevel()
    {
        if (CurrentLevelIndex + 1 >= levels.Count)
        {
            Debug.Log("No more levels available.");
            return;
        }

        CurrentLevelIndex++;
        CurrentMap = null;
        previousEncounter = null;
        NextEncounterType = EncounterType.Normal;

        Debug.Log($"Entering {CurrentLevel.levelName}");
    }

    public MapInstance GetOrCreateMap()
    {
        if (CurrentMap != null)
        {
            Debug.Log("Restoring existing world map.");
            return CurrentMap;
        }

        if (CurrentLevel == null)
        {
            Debug.LogError("No current level available.");
            return null;
        }

        MapTemplateData template =
            CurrentLevel.GetRandomMapTemplate();

        if (template == null)
            return null;

        CurrentMap = MapGenerator.Generate(template);

        if (CurrentMap != null)
        {
            Debug.Log(
                $"Created new world map: {template.templateName}"
            );
        }

        return CurrentMap;
    }

    public int Heal(int amount)
    {
        if (amount <= 0 || CurrentHealth <= 0)
            return 0;

        int previousHealth = CurrentHealth;

        SetCurrentHealth(CurrentHealth + amount);

        int healed = CurrentHealth - previousHealth;

        Debug.Log(
            $"Healed {healed} HP. " +
            $"Current HP: {CurrentHealth}/{MaxHealth}"
        );

        return healed;
    }
}