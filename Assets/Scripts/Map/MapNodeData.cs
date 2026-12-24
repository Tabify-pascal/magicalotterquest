using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class MapNodeData
{
    [Header("Identity")]
    public int id;

    [Header("Position")]
    public Vector2Int tilePosition;

    [Header("Possible Node Types")]
    public List<MapNodeOption> options = new();

    [Header("Connections")]
    public List<int> nextNodeIds = new();
}