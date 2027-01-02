using System.Collections.Generic;
using UnityEngine;
using System;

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
    [SerializeField, Min(0)] private int startingGold = 0;

    [Header("Starting Relics")]
    [SerializeField]
    private List<RelicData> startingRelics = new();

    private readonly List<RelicInstance> relics = new();

    public IReadOnlyList<RelicInstance> Relics => relics;

    public event Action OnRelicsChanged;

    [Header("Starting Potions")]
    [SerializeField]
    private List<PotionData> startingPotions = new();

    public const int PotionSlotCount = 3;

    private readonly PotionData[] potions =
        new PotionData[PotionSlotCount];

    public IReadOnlyList<PotionData> Potions => potions;

    public event Action OnPotionsChanged;

    public bool HasEmptyPotionSlot =>
        Array.IndexOf(potions, null) >= 0;

    public bool CanGainPotion =>
        HasEmptyPotionSlot &&
        !HasRelicEffect(RelicEffectType.DisablePotionGain);




    private readonly List<CardInstance> deck = new();

    public IReadOnlyList<CardInstance> Deck => deck;

    public int MaxHealth { get; private set; }
    public int CurrentHealth { get; private set; }
    public int Gold { get; private set; }
    public int CombatsWon { get; private set; }
    public event Action<int, int> OnHealthChanged;
    public event Action<int> OnGoldChanged;
    public event Action<int> OnDeckSizeChanged;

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
        relics.Clear();
        Array.Clear(potions, 0, potions.Length);
        CurrentMap = null;

        CurrentLevelIndex = 0;
        previousEncounter = null;
        NextEncounterType = EncounterType.Normal;

        MaxHealth = startingMaxHealth;
        CurrentHealth = MaxHealth;
        CombatsWon = 0;
        Gold = startingGold;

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

        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
        OnGoldChanged?.Invoke(Gold);
        OnDeckSizeChanged?.Invoke(deck.Count);

        Debug.Log($"New run started with {deck.Count} cards.");

        foreach (RelicData relic in startingRelics)
        {
            if (relic == null || HasRelic(relic))
                continue;

            relics.Add(new RelicInstance(relic));
        }

        OnRelicsChanged?.Invoke();

        foreach (PotionData potion in startingPotions)
        {
            if (potion == null)
                continue;

            TryAddPotion(potion);
        }

        OnPotionsChanged?.Invoke();

        Debug.Log($"Starting relics: {relics.Count}");
    }

    public void AddCard(CardInstance card)
    {
        if (card == null)
            return;

        deck.Add(card);

        OnDeckSizeChanged?.Invoke(deck.Count);

        Debug.Log($"Added {card.Name}. Deck size: {deck.Count}");
    }

    public void SetCurrentHealth(int health)
    {
        int newHealth = Mathf.Clamp(health, 0, MaxHealth);

        if (CurrentHealth == newHealth)
            return;

        CurrentHealth = newHealth;

        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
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

    public void AddGold(int amount)
    {
        if (amount <= 0)
            return;

        Gold += amount;

        OnGoldChanged?.Invoke(Gold);

        Debug.Log($"Gained {amount} gold. Total: {Gold}");
    }

    public bool CanAfford(int amount)
    {
        return amount >= 0 && Gold >= amount;
    }

    public bool TrySpendGold(int amount)
    {
        if (!CanAfford(amount))
            return false;

        Gold -= amount;

        OnGoldChanged?.Invoke(Gold);

        Debug.Log($"Spent {amount} gold. Remaining: {Gold}");

        return true;
    }

    public bool HasRelic(RelicData data)
    {
        return relics.Exists(relic => relic.Data == data);
    }

    public bool AddRelic(RelicData data)
    {
        if (data == null)

            return false;

        if (HasRelic(data))
        {
            Debug.LogWarning(
                $"Already owns relic: {data.relicName}"
            );

            return false;
        }

        RelicInstance relic = new RelicInstance(data);

        relics.Add(relic);

        OnRelicsChanged?.Invoke();

        Debug.Log($"Obtained relic: {data.relicName}");

        return true;
    }

    public bool RemoveRelic(RelicInstance relic)
    {
        if (relic == null || !relics.Remove(relic))
            return false;

        OnRelicsChanged?.Invoke();

        Debug.Log($"Removed relic: {relic.Data.relicName}");

        return true;
    }

    public bool HasRelicEffect(RelicEffectType effectType)
    {
        foreach (RelicInstance relic in relics)
        {
            foreach (RelicEffect effect in relic.Data.effects)
            {
                if (effect == null)
                    continue;

                if (effect.trigger == RelicTrigger.Passive &&
                    effect.effectType == effectType)
                {
                    return true;
                }
            }
        }

        return false;
    }

    public PotionData GetPotion(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= potions.Length)
            return null;

        return potions[slotIndex];
    }

    public bool TryAddPotion(PotionData potion)
    {
        if (potion == null || !CanGainPotion)
            return false;

        int emptySlot = Array.IndexOf(potions, null);

        if (emptySlot < 0)
            return false;

        potions[emptySlot] = potion;

        OnPotionsChanged?.Invoke();

        Debug.Log(
            $"Obtained {potion.potionName} " +
            $"in slot {emptySlot}."
        );

        return true;
    }

    public bool RemovePotion(int slotIndex)
    {
        PotionData potion = GetPotion(slotIndex);

        if (potion == null)
            return false;

        potions[slotIndex] = null;

        OnPotionsChanged?.Invoke();

        Debug.Log($"Removed {potion.potionName}.");

        return true;
    }

}