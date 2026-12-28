using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CardPileViewer : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject pilePanel;
    [SerializeField] private DeckView deckView;
    [SerializeField] private DeckManager deckManager;
    [SerializeField] private TurnManager turnManager;

    [Header("Open Buttons")]
    [SerializeField] private Button deckButton;
    [SerializeField] private Button drawButton;
    [SerializeField] private Button discardButton;

    [Header("Navigation")]
    [SerializeField] private Button deckTab;
    [SerializeField] private Button drawTab;
    [SerializeField] private Button discardTab;
    [SerializeField] private Button exhaustTab;
    [SerializeField] private Button closeButton;

    [Header("Navigation Artwork")]
    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite selectedSprite;

    [Header("Navigation Colors")]
    [SerializeField] private Color normalColor = Color.white;

    [SerializeField] private Color selectedColor =
        new Color32(255, 227, 151, 255);

    private CardPileType currentPile;

    public bool IsOpen => pilePanel.activeSelf;

    private void Awake()
    {
        pilePanel.SetActive(false);

        // External buttons
        deckButton.onClick.AddListener(OpenDeck);

        if (drawButton != null)
            drawButton.onClick.AddListener(OpenDrawPile);

        if (discardButton != null)
            discardButton.onClick.AddListener(OpenDiscardPile);

        // Navigation
        deckTab.onClick.AddListener(OpenDeck);
        drawTab.onClick.AddListener(OpenDrawPile);
        discardTab.onClick.AddListener(OpenDiscardPile);
        exhaustTab.onClick.AddListener(OpenExhaustPile);

        closeButton.onClick.AddListener(Close);
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard == null)
            return;

        if (keyboard.escapeKey.wasPressedThisFrame)
        {
            Close();
            return;
        }

        if (keyboard.dKey.wasPressedThisFrame)
            TogglePile(CardPileType.Deck);

        if (keyboard.qKey.wasPressedThisFrame)
            TogglePile(CardPileType.Draw);

        if (keyboard.wKey.wasPressedThisFrame)
            TogglePile(CardPileType.Discard);

        if (keyboard.eKey.wasPressedThisFrame)
            TogglePile(CardPileType.Exhaust);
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

    private void TogglePile(CardPileType type)
    {
        if (IsOpen && currentPile == type)
        {
            Close();
            return;
        }

        OpenPile(type);
    }

    private void OpenPile(CardPileType type)
    {
        if (RunManager.Instance == null)
            return;

        if (deckManager == null && type != CardPileType.Deck)
            return;

        if (!IsOpen)
        {
            if (turnManager != null &&
                !turnManager.BeginViewingCards())
                return;

            pilePanel.SetActive(true);
        }

        currentPile = type;

        RefreshNavigation();

        deckView.ShowCards(GetCards(type));
    }

    private IEnumerable<CardInstance> GetCards(CardPileType type)
    {
        switch (type)
        {
            case CardPileType.Deck:
                return RunManager.Instance.Deck;

            case CardPileType.Draw:
                return deckManager.DrawPile
                    .OrderBy(card => card.Name)
                    .ToList();

            case CardPileType.Discard:
                return deckManager.DiscardPile;

            case CardPileType.Exhaust:
                return deckManager.ExhaustPile;

            default:
                return Enumerable.Empty<CardInstance>();
        }
    }

    private void RefreshNavigation()
    {
        bool inCombat = deckManager != null;

        drawTab.gameObject.SetActive(inCombat);
        discardTab.gameObject.SetActive(inCombat);
        exhaustTab.gameObject.SetActive(inCombat);

        UpdateTab(
            deckTab,
            CardPileType.Deck,
            "Deck",
            RunManager.Instance.Deck.Count
        );

        if (!inCombat)
            return;

        UpdateTab(
            drawTab,
            CardPileType.Draw,
            "Draw",
            deckManager.DrawPile.Count
        );

        UpdateTab(
            discardTab,
            CardPileType.Discard,
            "Discard",
            deckManager.DiscardPile.Count
        );

        UpdateTab(
            exhaustTab,
            CardPileType.Exhaust,
            "Exhaust",
            deckManager.ExhaustPile.Count
        );
    }

    private void UpdateTab(
        Button button,
        CardPileType type,
        string label,
        int count)
    {
        bool selected = currentPile == type;

        button.image.sprite = selected
            ? selectedSprite
            : normalSprite;

        TMP_Text text =
            button.GetComponentInChildren<TMP_Text>();

        text.text = $"{label} ({count})";

        text.color = selected
            ? selectedColor
            : normalColor;
    }

    public void Close()
    {
        if (!IsOpen)
            return;

        deckView.ClearCards();

        pilePanel.SetActive(false);

        if (turnManager != null)
            turnManager.EndViewingCards();
    }

    private void OnDisable()
    {
        if (pilePanel != null)
            Close();
    }

    private void OnDestroy()
    {
        if (deckButton != null)
            deckButton.onClick.RemoveListener(OpenDeck);

        if (drawButton != null)
            drawButton.onClick.RemoveListener(OpenDrawPile);

        if (discardButton != null)
            discardButton.onClick.RemoveListener(OpenDiscardPile);

        if (deckTab != null)
            deckTab.onClick.RemoveListener(OpenDeck);

        if (drawTab != null)
            drawTab.onClick.RemoveListener(OpenDrawPile);

        if (discardTab != null)
            discardTab.onClick.RemoveListener(OpenDiscardPile);

        if (exhaustTab != null)
            exhaustTab.onClick.RemoveListener(OpenExhaustPile);

        if (closeButton != null)
            closeButton.onClick.RemoveListener(Close);
    }
}