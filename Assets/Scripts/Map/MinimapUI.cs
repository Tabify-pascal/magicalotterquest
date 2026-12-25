using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[DefaultExecutionOrder(100)]
public class MinimapUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RectTransform minimapRect;
    [SerializeField] private RectTransform pathContainer;
    [SerializeField] private RectTransform nodeContainer;
    [SerializeField] private RectTransform cameraViewport;
    [SerializeField] private RectTransform playerMarker;

    [Header("World References")]
    [SerializeField] private Camera mapCamera;
    [SerializeField] private Transform player;

    [Header("Sprites")]
    [SerializeField] private Sprite nodeSprite;
    [SerializeField] private Sprite pathSprite;

    [Header("Settings")]
    [SerializeField] private float nodeSize = 9f;
    [SerializeField] private float pathWidth = 2f;
    [SerializeField] private float padding = 8f;

    private readonly Dictionary<int, Image> nodeImages = new();

    private MapInstance map;

    private float worldWidth;
    private float worldHeight;
    private float tileSize;

    private bool initialized;

    private float MapWidth =>
        minimapRect.rect.width - padding * 2f;

    private float MapHeight =>
        minimapRect.rect.height - padding * 2f;

    public void Initialize(MapInstance map, float tileSize)
    {
        this.map = map;
        this.tileSize = tileSize;

        worldWidth = map.Template.width * tileSize;
        worldHeight = map.Template.height * tileSize;

        Canvas.ForceUpdateCanvases();

        DrawPaths();
        DrawNodes();

        initialized = true;

        RefreshNodes();
        UpdatePlayerMarker();
        UpdateCameraViewport();
    }

    private void LateUpdate()
    {
        if (!initialized)
            return;

        UpdatePlayerMarker();
        UpdateCameraViewport();
    }

    private Vector2 WorldToMinimap(Vector3 position)
    {
        float x = position.x / worldWidth;
        float y = position.y / worldHeight;

        return new Vector2(
            (x - 0.5f) * MapWidth,
            (y - 0.5f) * MapHeight
        );
    }

    private Vector2 GetNodePosition(MapNodeInstance node)
    {
        Vector3 worldPosition = new Vector3(
            (node.TilePosition.x + 0.5f) * tileSize,
            (node.TilePosition.y + 0.5f) * tileSize,
            0f
        );

        return WorldToMinimap(worldPosition);
    }

    private void DrawNodes()
    {
        foreach (MapNodeInstance node in map.Nodes.Values)
        {
            GameObject obj = new GameObject(
                $"MiniNode_{node.Id}_{node.Type}",
                typeof(RectTransform),
                typeof(Image)
            );

            obj.transform.SetParent(nodeContainer, false);

            Image image = obj.GetComponent<Image>();

            image.sprite = nodeSprite;
            image.raycastTarget = false;

            RectTransform rect = image.rectTransform;

            rect.sizeDelta = new Vector2(nodeSize, nodeSize);
            rect.anchoredPosition = GetNodePosition(node);

            nodeImages.Add(node.Id, image);
        }
    }

    private void DrawPaths()
    {
        foreach (MapNodeInstance node in map.Nodes.Values)
        {
            foreach (int nextId in node.NextNodeIds)
            {
                MapNodeInstance nextNode = map.Nodes[nextId];

                CreatePath(
                    GetNodePosition(node),
                    GetNodePosition(nextNode)
                );
            }
        }
    }

    private void CreatePath(Vector2 start, Vector2 end)
    {
        GameObject obj = new GameObject(
            "MiniPath",
            typeof(RectTransform),
            typeof(Image)
        );

        obj.transform.SetParent(pathContainer, false);

        Image image = obj.GetComponent<Image>();

        image.sprite = pathSprite;
        image.color = new Color32(220, 190, 130, 255);
        image.raycastTarget = false;

        RectTransform rect = image.rectTransform;

        Vector2 direction = end - start;

        float angle = Mathf.Atan2(
            direction.y,
            direction.x
        ) * Mathf.Rad2Deg;

        rect.anchoredPosition = (start + end) / 2f;

        rect.sizeDelta = new Vector2(
            direction.magnitude,
            pathWidth
        );

        rect.localRotation = Quaternion.Euler(0f, 0f, angle);
    }

    public void RefreshNodes()
    {
        if (!initialized)
            return;

        foreach (MapNodeInstance node in map.Nodes.Values)
        {
            Image image = nodeImages[node.Id];

            image.color = node.IsVisited
                ? Color.gray
                : MapManager.GetNodeColor(node.Type);
        }
    }

    private void UpdatePlayerMarker()
    {
        playerMarker.anchoredPosition =
            WorldToMinimap(player.position);
    }

    private void UpdateCameraViewport()
    {
        float cameraHeight =
            mapCamera.orthographicSize * 2f;

        float cameraWidth =
            cameraHeight * mapCamera.aspect;

        float viewportWidth = Mathf.Min(
            cameraWidth / worldWidth,
            1f
        ) * MapWidth;

        float viewportHeight = Mathf.Min(
            cameraHeight / worldHeight,
            1f
        ) * MapHeight;

        cameraViewport.sizeDelta = new Vector2(
            viewportWidth,
            viewportHeight
        );

        Vector2 position =
            WorldToMinimap(mapCamera.transform.position);

        float maxX = (MapWidth - viewportWidth) / 2f;

        position.x = Mathf.Clamp(position.x, -maxX, maxX);
        position.y = 0f;

        cameraViewport.anchoredPosition = position;
    }
}