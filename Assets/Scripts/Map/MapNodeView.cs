using System;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(CircleCollider2D))]
public class MapNodeView : MonoBehaviour, IPointerClickHandler
{
    private MapNodeInstance node;
    private SpriteRenderer spriteRenderer;
    private SpriteRenderer selectionRing;

    private Color originalColor;
    private bool isAvailable;

    private Action<MapNodeInstance> onClicked;

    public void Initialize(
        MapNodeInstance node,
        Color color,
        Action<MapNodeInstance> onClicked
    )
    {
        this.node = node;
        this.onClicked = onClicked;

        spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = color;

        spriteRenderer.color = color;

        CircleCollider2D collider =
            GetComponent<CircleCollider2D>();

        collider.radius =
            spriteRenderer.sprite.bounds.size.x / 2f;

        CreateSelectionRing();
    }

    private void CreateSelectionRing()
    {
        GameObject ring = new GameObject("SelectionRing");

        ring.transform.SetParent(transform, false);
        ring.transform.localScale = Vector3.one * 1.25f;

        selectionRing = ring.AddComponent<SpriteRenderer>();

        selectionRing.sprite = spriteRenderer.sprite;
        selectionRing.color = Color.white;
        selectionRing.sortingOrder =
            spriteRenderer.sortingOrder - 1;

        selectionRing.enabled = false;
    }

    public void Refresh(
        bool isCurrent,
        bool isAvailable
    )
    {
        this.isAvailable = isAvailable;

        selectionRing.enabled = isCurrent;

        if (isCurrent)
        {
            spriteRenderer.color = originalColor;
        }
        else if (node.IsVisited)
        {
            spriteRenderer.color = Color.gray;
        }
        else if (isAvailable)
        {
            spriteRenderer.color = originalColor;
        }
        else
        {
            spriteRenderer.color =
                Color.Lerp(originalColor, Color.black, 0.6f);
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!isAvailable)
            return;

        if (eventData.button !=
            PointerEventData.InputButton.Left)
            return;

        onClicked?.Invoke(node);
    }
}