using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "NewMapTemplate",
    menuName = "MagicalOtterQuest/Map Template"
)]
public class MapTemplateData : ScriptableObject
{
    [Header("Identity")]
    public string templateName;

    [Header("Map Dimensions")]
    [Min(1)] public int width = 100;
    [Min(1)] public int height = 22;

    [Header("Nodes")]
    public List<MapNodeData> nodes = new();
}