using System.Collections.Generic;
using UnityEngine;

public class HandManager : MonoBehaviour
{
    [SerializeField] private DeckManager deckManager;
    [SerializeField] private CardView cardPrefab;
    [SerializeField] private Transform handContainer;
    [SerializeField] private CardTargetingController targetingController;

    [Header("Hand Settings")]
    [SerializeField, Min(1)] private int maxHandSize = 10;

    private readonly List<CardView> cardsInHand = new();

    public int CardCount => cardsInHand.Count;

    public int AvailableSpace =>
        Mathf.Max(0, maxHandSize - CardCount);

    public void DrawCards(int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            if (AvailableSpace == 0)
                break;

            CardInstance card = deckManager.DrawCard();

            if (card == null)
                break;

            AddCardToHand(card);
        }
    }

    public bool AddCardToHand(CardInstance card)
    {
        if (card == null || AvailableSpace == 0)
            return false;

        CardView cardView =
            Instantiate(cardPrefab, handContainer);

        cardView.SetCard(card);

        cardView
            .GetComponent<CardInteraction>()
            .Initialize(targetingController.SelectCard);

        cardsInHand.Add(cardView);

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

        Destroy(cardView.gameObject);
    }

    public void DiscardHand()
    {
        foreach (CardView cardView in cardsInHand)
        {
            deckManager.Discard(cardView.Card);
            Destroy(cardView.gameObject);
        }

        cardsInHand.Clear();
    }
}