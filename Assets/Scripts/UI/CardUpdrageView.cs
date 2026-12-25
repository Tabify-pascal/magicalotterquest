using UnityEngine;
using UnityEngine.UI;

public class CardUpgradeView : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CardView cardPrefab;
    [SerializeField] private Transform originalContainer;
    [SerializeField] private Transform upgradedContainer;

    [Header("Settings")]
    [SerializeField] private float cardScale = 2f;

    private CardView originalView;
    private CardView upgradedView;

    public void Show(CardInstance card)
    {
        Clear();

        CardInstance preview =
            new CardInstance(card.Data, true);

        originalView = CreateCard(
            card,
            originalContainer
        );

        upgradedView = CreateCard(
            preview,
            upgradedContainer
        );
    }

    private CardView CreateCard(
        CardInstance card,
        Transform container
    )
    {
        CardView view = Instantiate(
            cardPrefab,
            container
        );

        view.SetCard(card);

        RectTransform rect =
            view.GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.localScale = Vector3.one * cardScale;

        Button button = view.GetComponent<Button>();

        button.transition = Selectable.Transition.None;
        button.interactable = false;

        return view;
    }

    public void Clear()
    {
        if (originalView != null)
        {
            Destroy(originalView.gameObject);
            originalView = null;
        }

        if (upgradedView != null)
        {
            Destroy(upgradedView.gameObject);
            upgradedView = null;
        }
    }
}