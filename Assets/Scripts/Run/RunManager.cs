using System.Collections.Generic;
using UnityEngine;

public class RunManager : MonoBehaviour
{
    public static RunManager Instance { get; private set; }

    [Header("Starting Deck")]
    [SerializeField] private List<StartingDeckEntry> startingDeck = new();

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
}