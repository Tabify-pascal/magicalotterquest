using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "NewLevel",
    menuName = "MagicalOtterQuest/Level"
)]
public class LevelData : ScriptableObject
{
    [Header("Identity")]
    public string levelName;

    [Header("World Maps")]
    public List<MapTemplateData> mapTemplates = new();

    [Header("Normal Encounters")]
    public List<EncounterData> normalEncounters = new();

    [Header("Elite Encounters")]
    public List<EncounterData> eliteEncounters = new();

    [Header("Boss Encounters")]
    public List<EncounterData> bossEncounters = new();

    public EncounterData GetRandomEncounter(
        EncounterType type,
        EncounterData previousEncounter = null
    )
    {
        List<EncounterData> pool = type switch
        {
            EncounterType.Normal => normalEncounters,
            EncounterType.Elite => eliteEncounters,
            EncounterType.Boss => bossEncounters,
            _ => null
        };

        if (pool == null)
            return null;

        List<EncounterData> available = new();

        foreach (EncounterData encounter in pool)
        {
            if (encounter != null &&
                !available.Contains(encounter))
            {
                available.Add(encounter);
            }
        }

        if (available.Count == 0)
        {
            Debug.LogError(
                $"No {type} encounters available in {levelName}."
            );

            return null;
        }

        // Avoid repeating the previous encounter.
        if (available.Count > 1)
        {
            available.Remove(previousEncounter);
        }

        return available[Random.Range(0, available.Count)];
    }

    public MapTemplateData GetRandomMapTemplate()
    {
        List<MapTemplateData> available = new();

        foreach (MapTemplateData template in mapTemplates)
        {
            if (template != null && !available.Contains(template))
            {
                available.Add(template);
            }
        }

        if (available.Count == 0)
        {
            Debug.LogError(
                $"No map templates available for {levelName}."
            );

            return null;
        }

        return available[Random.Range(0, available.Count)];
    }
}