#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using T = MapNodeType;

public static class CreateOtterAct1
{
    [MenuItem("Tools/Magical Otter Quest/Create Act 1 Test Map")]
    private static void Create()
    {
        string path = EditorUtility.SaveFilePanelInProject(
            "Create Act 1 Test Map", "Level_1_Map_B", "asset",
            "Choose a folder for the new template.");
        if (string.IsNullOrEmpty(path)) return;
        path = AssetDatabase.GenerateUniqueAssetPath(path);

        var map = ScriptableObject.CreateInstance<MapTemplateData>();
        map.templateName = System.IO.Path.GetFileNameWithoutExtension(path);
        map.width = 100;
        map.height = 22;
        map.nodes = new List<MapNodeData>();

        void Add(int id, int x, int y, T? type, params int[] next)
        {
            var node = new MapNodeData
            {
                id = id,
                tilePosition = new Vector2Int(x, y),
                nextNodeIds = new List<int>(next),
                options = new List<MapNodeOption>()
            };
            if (type.HasValue)
                node.options.Add(new MapNodeOption { type = type.Value, weight = 1 });
            else
            {
                node.options.Add(new MapNodeOption { type = T.Event, weight = 60 });
                node.options.Add(new MapNodeOption { type = T.Combat, weight = 40 });
            }
            map.nodes.Add(node);
        }

        // null = weighted location, rolled once by MapGenerator.
        Add(0, 3, 10, T.Start, 1);
        Add(1, 12, 10, T.Combat, 2, 3, 4);
        Add(2, 21, 16, T.Event, 5, 6);
        Add(3, 21, 10, null, 6);
        Add(4, 21, 4, T.Combat, 6, 7);
        Add(5, 30, 16, T.Combat, 8);
        Add(6, 30, 10, T.Combat, 8, 9, 10);
        Add(7, 30, 4, T.Shop, 10);
        Add(8, 39, 15, T.Campfire, 11);
        Add(9, 39, 10, null, 11, 12);
        Add(10, 39, 4, T.Elite, 12);
        Add(11, 48, 14, T.Treasure, 13, 14);
        Add(12, 48, 6, T.Treasure, 14, 15);
        Add(13, 58, 16, T.Combat, 16);
        Add(14, 58, 10, T.Combat, 16, 17, 18);
        Add(15, 58, 4, T.Combat, 18);
        Add(16, 68, 16, T.Elite, 19, 20);
        Add(17, 68, 10, null, 20);
        Add(18, 68, 4, T.Campfire, 20, 21);
        Add(19, 78, 16, T.Shop, 22);
        Add(20, 78, 10, T.Combat, 22);
        Add(21, 78, 4, T.Event, 22);
        Add(22, 87, 10, T.Campfire, 23);
        Add(23, 96, 10, T.Boss);

        AssetDatabase.CreateAsset(map, path);
        AssetDatabase.SaveAssets();
        Selection.activeObject = map;
        EditorGUIUtility.PingObject(map);
        Debug.Log($"Created {map.nodes.Count} nodes at {path}", map);
    }
}
#endif
