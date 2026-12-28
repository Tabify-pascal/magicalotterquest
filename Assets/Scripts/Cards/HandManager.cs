using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class HandManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private DeckManager deckManager;
    [SerializeField] private CardView cardPrefab;
    [SerializeField] private Transform handContainer;
    [SerializeField] private CardTargetingController targetingController;
    [SerializeField] private TurnManager turnManager;

    [Header("Hand Settings")]
    [SerializeField, Min(1)] private int cardsPerPage = 6;

    [Header("Navigation")]
    [SerializeField] private Button previousButton;
    [SerializeField] private Button nextButton;

    private readonly List<CardView> cardsInHand = new();

    private int currentPage;

    public int CardCount => cardsInHand.Count;

    public int PageCount =>
        Mathf.Max(
            1,
            Mathf.CeilToInt((float)CardCount / cardsPerPage)
        );

    public bool HasPreviousPage => currentPage > 0;
    public bool HasNextPage => currentPage < PageCount - 1;

    private void Awake()
    {
        previousButton.onClick.AddListener(PreviousPage);
        nextButton.onClick.AddListener(NextPage);

        RefreshHand();
    }

    private void OnDestroy()
    {
        if (previousButton != null)
            previousButton.onClick.RemoveListener(PreviousPage);

        if (nextButton != null)
            nextButton.onClick.RemoveListener(NextPage);
    }

    private void Update()
    {
        if (!turnManager.IsPlayerTurn)
            return;

        if (PageCount <= 1 || Mouse.current == null)
            return;

        float scroll = Mouse.current.scroll.ReadValue().y;

        if (scroll > 0)
            PreviousPage();
        else if (scroll < 0)
            NextPage();
    }

    public void DrawCards(int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            CardInstance card = deckManager.DrawCard();

            if (card == null)
                break;

            AddCardToHand(card);
        }
    }

    public bool AddCardToHand(CardInstance card)
    {
        if (card == null)
            return false;

        CardView cardView =
            Instantiate(cardPrefab, handContainer);

        cardView.SetCard(card);

        cardView
            .GetComponent<CardInteraction>()
            .Initialize(targetingController.SelectCard);

        cardsInHand.Add(cardView);

        RefreshHand();

        return true;
    }

    public void PlayCard(CardView cardView)
    {
        if (!cardsInHand.Remove(cardView))
            return;

        CardInstance card = cardView.Card;

        if (card.Exhaust)
        {
            deckManager.Exhaust(card);
        }
        else if (card.Type != CardType.Power)
        {
            deckManager.Discard(card);
        }

        cardView.gameObject.SetActive(false);
        Destroy(cardView.gameObject);

        RefreshHand();
    }

    public void DiscardHand()
    {
        foreach (CardView cardView in cardsInHand)
        {
            deckManager.Discard(cardView.Card);

            cardView.gameObject.SetActive(false);
            Destroy(cardView.gameObject);
        }

        cardsInHand.Clear();

        currentPage = 0;

        RefreshHand();
    }

    public void NextPage()
    {
        if (!turnManager.IsPlayerTurn || !HasNextPage)
            return;

        targetingController.CancelSelection();

        currentPage++;

        RefreshHand();
    }

    public void PreviousPage()
    {
        if (!turnManager.IsPlayerTurn || !HasPreviousPage)
            return;

        targetingController.CancelSelection();

        currentPage--;

        RefreshHand();
    }

    private void RefreshHand()
    {
        currentPage = Mathf.Clamp(
            currentPage,
            0,
            PageCount - 1
        );

        int startIndex = currentPage * cardsPerPage;
        int endIndex = startIndex + cardsPerPage;

        for (int i = 0; i < cardsInHand.Count; i++)
        {
            bool visible =
                i >= startIndex && i < endIndex;

            cardsInHand[i].gameObject.SetActive(visible);
        }

        previousButton.gameObject.SetActive(HasPreviousPage);
        nextButton.gameObject.SetActive(HasNextPage);
    }
}