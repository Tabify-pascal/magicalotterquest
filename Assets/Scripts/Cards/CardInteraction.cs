using System;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
[RequireComponent(typeof(CardView))]
public class CardInteraction : MonoBehaviour
{
    private Button button;
    private CardView cardView;

    private Action<CardView> onCardClicked;

    private void Awake()
    {
        button = GetComponent<Button>();
        cardView = GetComponent<CardView>();

        button.onClick.AddListener(HandleClick);
    }

    public void Initialize(Action<CardView> callback)
    {
        onCardClicked = callback;
    }

    private void OnDestroy()
    {
        if (button != null)
            button.onClick.RemoveListener(HandleClick);
    }

    private void HandleClick()
    {
        if (cardView.Card == null)
            return;

        onCardClicked?.Invoke(cardView);
    }
}