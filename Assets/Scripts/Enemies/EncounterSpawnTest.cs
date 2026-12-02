using UnityEngine;

public class EncounterSpawnTest : MonoBehaviour
{
    [SerializeField] private EncounterSpawner encounterSpawner;
    [SerializeField] private EncounterData encounter;

    private void Start()
    {
        encounterSpawner.SpawnEncounter(encounter);
    }
}