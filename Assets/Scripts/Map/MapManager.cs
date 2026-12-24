using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class MapManager : MonoBehaviour
{
    [Header("Map Data")]

    [Header("Containers")]
    [SerializeField] private Transform nodeContainer;
    [SerializeField] private Transform pathContainer;

    [Header("Temporary Sprites")]
    [SerializeField] private Sprite nodeSprite;
    [SerializeField] private Sprite pathSprite;

    [Header("Map Settings")]
    [SerializeField] private float tileSize = 0.32f;
    [SerializeField] private float nodeSize = 0.48f;
    [SerializeField] private float pathWidth = 0.06f;

    [Header("Player")]
    [SerializeField] private MapPlayerController mapPlayer;

    [Header("Camera")]
    [SerializeField] private MapCameraController cameraController;

    [Header("UI")]
    [SerializeField] private MinimapUI minimapUI;

    private MapInstance map;
    private readonly Dictionary<int, MapNodeView> nodeViews = new();

    private void Start()
    {
        if (nodeSprite == null || pathSprite == null ||
            nodeContainer == null || pathContainer == null ||
            mapPlayer == null || cameraController == null)
        {
            Debug.LogError("Missing map references.");
            return;
        }

        RunManager run = RunManager.Instance;

        if (run == null)
        {
            Debug.LogError("Missing RunManager.");
            return;
        }

        map = run.GetOrCreateMap();

        if (map == null)
            return;

        DrawPaths();
        DrawNodes();

        MapNodeInstance currentNode =
            map.Nodes[map.CurrentNodeId];

        mapPlayer.SetPosition(
            nodeViews[currentNode.Id].transform.position
        );

        RefreshNodes();

        cameraController.Initialize(
            map.Template.width * tileSize,
            map.Template.height * tileSize
        );

        minimapUI.Initialize(map, tileSize);
    }

    private void DrawNodes()
    {
        foreach (MapNodeInstance node in map.Nodes.Values)
        {
            GameObject nodeObject = new GameObject(
                $"Node_{node.Id}_{node.Type}"
            );

            nodeObject.transform.SetParent(nodeContainer, false);

            nodeObject.transform.localPosition =
                GetPosition(node);

            SpriteRenderer renderer =
                nodeObject.AddComponent<SpriteRenderer>();

            renderer.sprite = nodeSprite;
            renderer.sortingOrder = 10;

            nodeObject.transform.localScale = new Vector3(
                nodeSize / nodeSprite.bounds.size.x,
                nodeSize / nodeSprite.bounds.size.y,
                1f
            );

            MapNodeView nodeView =
                nodeObject.AddComponent<MapNodeView>();

            nodeView.Initialize(
                node,
                GetNodeColor(node.Type),
                SelectNode
            );

            nodeViews.Add(node.Id, nodeView);
        }
    }
    private void DrawPaths()
    {
        foreach (MapNodeInstance node in map.Nodes.Values)
        {
            foreach (int nextId in node.NextNodeIds)
            {
                MapNodeInstance nextNode = map.Nodes[nextId];

                CreatePath(node, nextNode);
            }
        }
    }

    private void CreatePath(
        MapNodeInstance from,
        MapNodeInstance to
    )
    {
        Vector3 start = GetPosition(from);
        Vector3 end = GetPosition(to);

        Vector3 direction = end - start;

        float distance = direction.magnitude;

        float angle = Mathf.Atan2(
            direction.y,
            direction.x
        ) * Mathf.Rad2Deg;

        GameObject pathObject = new GameObject(
            $"Path_{from.Id}_{to.Id}"
        );

        pathObject.transform.SetParent(pathContainer, false);

        pathObject.transform.localPosition =
            (start + end) / 2f;

        pathObject.transform.localRotation =
            Quaternion.Euler(0f, 0f, angle);

        pathObject.transform.localScale = new Vector3(
            distance / pathSprite.bounds.size.x,
            pathWidth / pathSprite.bounds.size.y,
            1f
        );

        SpriteRenderer renderer =
            pathObject.AddComponent<SpriteRenderer>();

        renderer.sprite = pathSprite;
        renderer.color = new Color32(220, 190, 130, 255);
        renderer.sortingOrder = 5;
    }

    private Vector3 GetPosition(MapNodeInstance node)
    {
        return new Vector3(
            (node.TilePosition.x + 0.5f) * tileSize,
            (node.TilePosition.y + 0.5f) * tileSize,
            0f
        );
    }

    public static Color GetNodeColor(MapNodeType type)
    {
        return type switch
        {
            MapNodeType.Start => Color.green,
            MapNodeType.Combat => Color.red,
            MapNodeType.Elite => new Color32(160, 50, 200, 255),
            MapNodeType.Event => Color.cyan,
            MapNodeType.Shop => Color.yellow,
            MapNodeType.Campfire => new Color32(255, 140, 30, 255),
            MapNodeType.Treasure => new Color32(255, 215, 0, 255),
            MapNodeType.Boss => new Color32(100, 10, 20, 255),
            _ => Color.white
        };
    }

    private void RefreshNodes()
    {
        MapNodeInstance currentNode =
            map.Nodes[map.CurrentNodeId];

        foreach (MapNodeInstance node in map.Nodes.Values)
        {
            bool isCurrent = node.Id == map.CurrentNodeId;

            bool isAvailable =
                !node.IsVisited &&
                currentNode.NextNodeIds.Contains(node.Id);

            nodeViews[node.Id].Refresh(
                isCurrent,
                isAvailable
            );
        }
    }

    private void SelectNode(MapNodeInstance node)
    {
        if (mapPlayer.IsMoving)
            return;

        MapNodeInstance currentNode =
            map.Nodes[map.CurrentNodeId];

        if (!currentNode.NextNodeIds.Contains(node.Id))
            return;

        if (node.IsVisited)
            return;

        Debug.Log($"Travelling to node {node.Id}...");

        Vector3 destination =
            nodeViews[node.Id].transform.position;

        mapPlayer.MoveTo(
            destination,
            () => ArriveAtNode(node)
        );
    }

    private void ArriveAtNode(MapNodeInstance node)
    {
        map.CurrentNodeId = node.Id;
        node.IsVisited = true;

        RefreshNodes();
        minimapUI.RefreshNodes();

        Debug.Log($"Arrived at node {node.Id}: {node.Type}");

        switch (node.Type)
        {
            case MapNodeType.Combat:
                StartCombat(EncounterType.Normal);
                break;

            case MapNodeType.Elite:
                StartCombat(EncounterType.Elite);
                break;

            case MapNodeType.Boss:
                StartCombat(EncounterType.Boss);
                break;

            case MapNodeType.Campfire:
                Debug.Log("Campfire - Coming soon!");
                break;

            case MapNodeType.Shop:
                Debug.Log("Shop - Coming soon!");
                break;

            case MapNodeType.Event:
                Debug.Log("Event - Coming soon!");
                break;

            case MapNodeType.Treasure:
                Debug.Log("Treasure - Coming soon!");
                break;
        }
    }

    private void StartCombat(EncounterType type)
    {
        RunManager.Instance.SetNextEncounterType(type);

        Debug.Log($"Starting {type} encounter.");

        SceneManager.LoadScene("Combat");
    }

}