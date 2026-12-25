using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DeckView : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CardView cardPrefab;
    [SerializeField] private Transform cardContainer;
    [SerializeField] private ScrollRect scrollRect;

    [Header("Settings")]
    [SerializeField, Range(0f, 1f)]
    private float disabledBrightness = 0.45f;

    private readonly List<CardView> spawnedCards = new();

    public void ShowCards(
        IEnumerable<CardInstance> cards,
        Action<CardView> onCardClicked = null,
        Func<CardInstance, bool> canSelect = null
    )
    {
        ClearCards();

        foreach (CardInstance card in cards)
        {
            if (card == null)
                continue;

            CardView cardView = Instantiate(
                cardPrefab,
                cardContainer
            );

            cardView.SetCard(card);

            bool selectable =
                canSelect == null || canSelect(card);

            Button button = cardView.GetComponent<Button>();

            button.interactable =
                selectable && onCardClicked != null;

            button.transition = Selectable.Transition.None;

            CardInteraction interaction =
                cardView.GetComponent<CardInteraction>();

            interaction.Initialize(
                selectable ? onCardClicked : null
            );

            if (!selectable)
            {
                DimCard(cardView);
            }

            spawnedCards.Add(cardView);
        }

        Canvas.ForceUpdateCanvases();

        if (scrollRect != null)
        {
            scrollRect.StopMovement();
            scrollRect.verticalNormalizedPosition = 1f;
        }
    }

    public void ClearCards()
    {
        foreach (CardView card in spawnedCards)
        {
            if (card != null)
            {
                card.gameObject.SetActive(false);
                Destroy(card.gameObject);
            }
        }

        spawnedCards.Clear();
    }

    private void DimCard(CardView cardView)
    {
        Graphic[] graphics =
            cardView.GetComponentsInChildren<Graphic>(true);

        foreach (Graphic graphic in graphics)
        {
            Color color = graphic.color;

            color.r *= disabledBrightness;
            color.g *= disabledBrightness;
            color.b *= disabledBrightness;

            graphic.color = color;
        }
    }
}