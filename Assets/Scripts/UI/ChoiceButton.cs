using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ChoiceButtonUI : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler
{
    [Header("References")]
    [SerializeField] private TMP_Text titleText;

    [Header("Text")]
    [SerializeField] private string normalText;
    [SerializeField] private string hoverText;

    [Header("Hover Settings")]
    [SerializeField] private float hoverScale = 1.05f;
    [SerializeField] private float animationSpeed = 12f;

    [Header("Colors")]
    [SerializeField] private Color normalColor =
        new Color32(255, 226, 154, 255);

    [SerializeField] private Color hoverColor = Color.white;

    private Button button;

    private Vector3 originalScale;
    private Vector3 targetScale;

    private bool isHovered;

    private void Awake()
    {
        button = GetComponent<Button>();

        originalScale = transform.localScale;
        targetScale = originalScale;

        Refresh();
    }

    private void Update()
    {
        transform.localScale = Vector3.Lerp(
            transform.localScale,
            targetScale,
            Time.unscaledDeltaTime * animationSpeed
        );
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!button.IsInteractable())
            return;

        isHovered = true;

        Refresh();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;

        Refresh();
    }

    public void SetHoverText(string text)
    {
        hoverText = text;

        Refresh();
    }

    private void Refresh()
    {
        titleText.text = isHovered
            ? hoverText
            : normalText;

        titleText.color = isHovered
            ? hoverColor
            : normalColor;

        targetScale = isHovered
            ? originalScale * hoverScale
            : originalScale;
    }

    private void OnDisable()
    {
        isHovered = false;
        transform.localScale = originalScale;

        Refresh();
    }
}