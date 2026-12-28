using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardPilesUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private DeckManager deckManager;

    [Header("Draw Pile")]
    [SerializeField] private TMP_Text drawCountText;
    [SerializeField] private GameObject cardback;
    [SerializeField] private GameObject emptyDrawSlot;

    [Header("Discard Pile")]
    [SerializeField] private TMP_Text discardCountText;
    [SerializeField] private GameObject emptyDiscardSlot;
    [SerializeField] private RectTransform discardCardContainer;
    [SerializeField] private CardView cardPrefab;

    [Header("Settings")]
    [SerializeField] private float cardScale = 0.5f;

    private CardView discardCardView;

    private void Awake()
    {
        CreateDiscardPreview();
    }

    private void OnEnable()
    {
        deckManager.OnPilesChanged += Refresh;

        Refresh();
    }

    private void OnDisable()
    {
        if (deckManager != null)
            deckManager.OnPilesChanged -= Refresh;
    }

    private void CreateDiscardPreview()
    {
        discardCardView = Instantiate(
            cardPrefab,
            discardCardContainer
        );

        RectTransform rect =
            discardCardView.GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);

        rect.anchoredPosition = Vector2.zero;
        rect.localScale = Vector3.one * cardScale;

        CanvasGroup canvasGroup =
            discardCardView.GetComponent<CanvasGroup>();

        if (canvasGroup == null)
        {
            canvasGroup =
                discardCardView.gameObject.AddComponent<CanvasGroup>();
        }

        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;

        if (discardCardView.TryGetComponent(out Button button))
        {
            button.transition = Selectable.Transition.None;
            button.interactable = false;
            button.enabled = false;
        }

        discardCardView.gameObject.SetActive(false);
    }

    private void Refresh()
    {
        RefreshDrawPile();
        RefreshDiscardPile();
    }

    private void RefreshDrawPile()
    {
        int count = deckManager.DrawPile.Count;

        drawCountText.text = count.ToString();

        cardback.SetActive(count > 0);
        emptyDrawSlot.SetActive(count == 0);
    }

    private void RefreshDiscardPile()
    {
        int count = deckManager.DiscardPile.Count;

        discardCountText.text = count.ToString();

        emptyDiscardSlot.SetActive(count == 0);

        discardCardView.gameObject.SetActive(count > 0);

        if (count == 0)
            return;

        CardInstance topCard =
            deckManager.DiscardPile[count - 1];

        discardCardView.SetCard(topCard);
    }
}