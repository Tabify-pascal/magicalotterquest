using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "RelicPool",
    menuName = "MagicalOtterQuest/Relic Pool"
)]
public class RelicPoolData : ScriptableObject
{
    [SerializeField]
    private List<RelicData> relics = new();

    public List<RelicData> GetAvailableRelics(
        RelicType type,
        RunManager run)
    {
        List<RelicData> available = new();

        foreach (RelicData relic in relics)
        {
            if (relic == null)
                continue;

            if (relic.relicType != type)
                continue;

            if (run.HasRelic(relic))
                continue;

            if (available.Contains(relic))
                continue;

            available.Add(relic);
        }

        return available;
    }

    public RelicData GetRandomRelic(
        RelicType type,
        RunManager run)
    {
        List<RelicData> available =
            GetAvailableRelics(type, run);

        if (available.Count == 0)
            return null;

        int index = Random.Range(0, available.Count);

        return available[index];
    }
}