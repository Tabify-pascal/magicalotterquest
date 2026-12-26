using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CardPileViewer : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject pilePanel;
    [SerializeField] private DeckView deckView;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private Button closeButton;

    [Header("HUD")]
    [SerializeField] private Button deckButton;

    [Header("Combat References")]
    [SerializeField] private DeckManager deckManager;
    [SerializeField] private TurnManager turnManager;

    [Header("Combat Buttons")]
    [SerializeField] private Button drawButton;
    [SerializeField] private Button discardButton;
    [SerializeField] private Button exhaustButton;

    private CardPileType currentPile;

    public bool IsOpen { get; private set; }

    private void Awake()
    {
        pilePanel.SetActive(false);

        closeButton.onClick.AddListener(Close);

        deckButton.onClick.AddListener(OpenDeck);

        if (drawButton != null)
            drawButton.onClick.AddListener(OpenDrawPile);

        if (discardButton != null)
            discardButton.onClick.AddListener(OpenDiscardPile);

        if (exhaustButton != null)
            exhaustButton.onClick.AddListener(OpenExhaustPile);
    }

    private void Update()
    {
        if (IsOpen &&
            turnManager != null &&
            turnManager.IsCombatOver)
        {
            Close();
            return;
        }

        Keyboard keyboard = Keyboard.current;

        if (keyboard == null)
            return;

        if (keyboard.escapeKey.wasPressedThisFrame)
        {
            Close();
            return;
        }

        if (keyboard.dKey.wasPressedThisFrame)
            OpenDeck();

        else if (keyboard.qKey.wasPressedThisFrame)
            OpenDrawPile();

        else if (keyboard.wKey.wasPressedThisFrame)
            OpenDiscardPile();

        else if (keyboard.eKey.wasPressedThisFrame)
            OpenExhaustPile();
    }

    public void OpenDeck()
    {
        OpenPile(CardPileType.Deck);
    }

    public void OpenDrawPile()
    {
        OpenPile(CardPileType.Draw);
    }

    public void OpenDiscardPile()
    {
        OpenPile(CardPileType.Discard);
    }

    public void OpenExhaustPile()
    {
        OpenPile(CardPileType.Exhaust);
    }

    public void OpenPile(CardPileType type)
    {
        if (RunManager.Instance == null)
            return;

        if (type != CardPileType.Deck &&
            deckManager == null)
            return;

        // Close when selecting the same pile.
        if (IsOpen && currentPile == type)
        {
            Close();
            return;
        }

        // Lock combat actions while viewing cards.
        if (!IsOpen && turnManager != null)
        {
            if (!turnManager.BeginViewingCards())
                return;
        }

        currentPile = type;
        IsOpen = true;

        pilePanel.SetActive(true);

        IReadOnlyList<CardInstance> cards = GetCards(type);

        titleText.text =
            $"{GetTitle(type)} ({cards.Count})";

        deckView.ShowCards(cards);

        Debug.Log($"Opened {type}: {cards.Count} cards.");
    }

    private IReadOnlyList<CardInstance> GetCards(
        CardPileType type
    )
    {
        return type switch
        {
            CardPileType.Deck =>
                RunManager.Instance.Deck,

            CardPileType.Draw =>
                deckManager.DrawPile
                    .OrderBy(card => card.Name)
                    .ToList(),

            CardPileType.Discard =>
                deckManager.DiscardPile,

            CardPileType.Exhaust =>
                deckManager.ExhaustPile,

            _ => System.Array.Empty<CardInstance>()
        };
    }

    private string GetTitle(CardPileType type)
    {
        return type switch
        {
            CardPileType.Deck => "YOUR DECK",
            CardPileType.Draw => "DRAW PILE",
            CardPileType.Discard => "DISCARD PILE",
            CardPileType.Exhaust => "EXHAUST PILE",
            _ => "CARDS"
        };
    }

    public void Close()
    {
        if (!IsOpen)
            return;

        IsOpen = false;

        deckView.ClearCards();

        pilePanel.SetActive(false);

        if (turnManager != null)
            turnManager.EndViewingCards();
    }

    private void OnDisable()
    {
        Close();
    }
}