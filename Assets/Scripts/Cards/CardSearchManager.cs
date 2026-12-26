using TMPro;
using UnityEngine;

public class CardSearchManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private DeckManager deckManager;
    [SerializeField] private HandManager handManager;
    [SerializeField] private TurnManager turnManager;

    [Header("UI")]
    [SerializeField] private GameObject searchPanel;
    [SerializeField] private DeckView deckView;
    [SerializeField] private TMP_Text titleText;

    private int remainingSelections;
    private bool isSearching;

    private void Awake()
    {
        searchPanel.SetActive(false);
    }

    public void StartSearch(int amount)
    {
        if (isSearching || amount <= 0)
            return;

        if (!turnManager.IsPlayerTurn)
            return;

        remainingSelections = Mathf.Min(
            amount,
            deckManager.DrawPileCount,
            handManager.AvailableSpace
        );

        if (remainingSelections <= 0)
        {
            Debug.Log("No cards available to search.");

            deckManager.ShuffleDrawPile();
            return;
        }

        if (!turnManager.BeginCardSelection())
            return;

        isSearching = true;

        searchPanel.SetActive(true);

        RefreshSearch();
    }

    private void RefreshSearch()
    {
        titleText.text = remainingSelections == 1
            ? "CHOOSE A CARD"
            : $"CHOOSE {remainingSelections} CARDS";

        deckView.ShowCards(
            deckManager.DrawPile,
            SelectCard
        );
    }

    private void SelectCard(CardView cardView)
    {
        if (!isSearching || turnManager.IsCombatOver)
            return;

        if (cardView == null || cardView.Card == null)
            return;

        if (handManager.AvailableSpace <= 0)
        {
            FinishSearch();
            return;
        }

        CardInstance card = cardView.Card;

        if (!deckManager.RemoveFromDrawPile(card))
            return;

        handManager.AddCardToHand(card);

        remainingSelections--;

        Debug.Log(
            $"Searched for {card.Name}. " +
            $"{remainingSelections} selections remaining."
        );

        if (remainingSelections <= 0 ||
            deckManager.DrawPileCount == 0 ||
            handManager.AvailableSpace == 0)
        {
            FinishSearch();
            return;
        }

        RefreshSearch();
    }

    private void FinishSearch()
    {
        isSearching = false;
        remainingSelections = 0;

        deckManager.ShuffleDrawPile();

        deckView.ClearCards();

        searchPanel.SetActive(false);

        turnManager.EndCardSelection();

        Debug.Log("Search complete. Draw pile shuffled.");
    }

    public void CancelSearch()
    {
        if (!isSearching)
            return;

        isSearching = false;
        remainingSelections = 0;

        deckView.ClearCards();
        searchPanel.SetActive(false);
    }
}