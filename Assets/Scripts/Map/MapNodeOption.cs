using System;
using UnityEngine;

[Serializable]
public class MapNodeOption
{
    public MapNodeType type;

    [Min(1)]
    public int weight = 1;
}