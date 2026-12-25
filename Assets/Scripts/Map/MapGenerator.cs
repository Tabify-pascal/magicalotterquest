using System.Collections.Generic;
using UnityEngine;

public static class MapGenerator
{
    public static MapInstance Generate(MapTemplateData template)
    {
        if (template == null)
        {
            Debug.LogError("Missing map template.");
            return null;
        }

        MapInstance map = new MapInstance(template);

        bool hasStart = false;

        foreach (MapNodeData data in template.nodes)
        {
            if (data == null)
                continue;

            if (map.Nodes.ContainsKey(data.id))
            {
                Debug.LogError($"Duplicate node ID: {data.id}");
                return null;
            }

            if (data.options == null || data.options.Count == 0)
            {
                Debug.LogError($"Node {data.id} has no options.");
                return null;
            }

            MapNodeType type = GetRandomType(data.options);

            MapNodeInstance node = new MapNodeInstance(
                data,
                type
            );

            map.Nodes.Add(node.Id, node);

            if (type == MapNodeType.Start)
            {
                if (hasStart)
                {
                    Debug.LogError("Multiple Start nodes found.");
                    return null;
                }

                hasStart = true;
                map.CurrentNodeId = node.Id;
                node.IsVisited = true;
            }

            Debug.Log($"Generated node {node.Id}: {node.Type}");
        }

        if (!hasStart)
        {
            Debug.LogError("Map has no Start node.");
            return null;
        }

        // Validate connections.
        foreach (MapNodeInstance node in map.Nodes.Values)
        {
            foreach (int nextId in node.NextNodeIds)
            {
                if (!map.Nodes.ContainsKey(nextId))
                {
                    Debug.LogError(
                        $"Node {node.Id} connects to missing node {nextId}."
                    );

                    return null;
                }
            }
        }

        Debug.Log($"Generated map with {map.Nodes.Count} nodes.");

        return map;
    }

    private static MapNodeType GetRandomType(
        List<MapNodeOption> options
    )
    {
        int totalWeight = 0;

        foreach (MapNodeOption option in options)
        {
            totalWeight += option.weight;
        }

        int roll = Random.Range(0, totalWeight);

        foreach (MapNodeOption option in options)
        {
            if (roll < option.weight)
                return option.type;

            roll -= option.weight;
        }

        return options[0].type;
    }
}