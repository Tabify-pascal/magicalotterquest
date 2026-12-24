using System.Collections.Generic;
using UnityEngine;

public class MapInstance
{
    public MapTemplateData Template { get; }

    public Dictionary<int, MapNodeInstance> Nodes { get; } = new();

    public int CurrentNodeId { get; set; } = -1;

    public MapInstance(MapTemplateData template)
    {
        Template = template;
    }
}

public class MapNodeInstance
{
    public int Id { get; }
    public MapNodeType Type { get; }
    public Vector2Int TilePosition { get; }
    public List<int> NextNodeIds { get; }

    public bool IsVisited { get; set; }

    public MapNodeInstance(
        MapNodeData data,
        MapNodeType type
    )
    {
        Id = data.id;
        Type = type;
        TilePosition = data.tilePosition;
        NextNodeIds = new List<int>(data.nextNodeIds);

        IsVisited = false;
    }
}