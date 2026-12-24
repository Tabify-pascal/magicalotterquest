using System.Collections.Generic;
using UnityEngine;

public class EncounterSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnemyContainer enemyContainer;
    [SerializeField] private Combatant player;
    [SerializeField] private CombatAnimator playerAnimator;
    [SerializeField] private SpriteRenderer backgroundRenderer;

    private readonly List<EnemyController> spawnedEnemies = new();

    public IReadOnlyList<EnemyController> SpawnedEnemies =>
        spawnedEnemies;

    public void SpawnEncounter(EncounterData encounter)
    {
        ClearEncounter();

        if (encounter == null)
        {
            Debug.LogError("No encounter selected.");
            return;
        }

        if (encounter.background != null)
        {
            backgroundRenderer.sprite = encounter.background;
        }

        HashSet<int> occupiedSlots = new();

        foreach (EncounterEnemyEntry entry in encounter.enemies)
        {
            if (entry == null || entry.enemy == null)
                continue;

            if (entry.enemy.prefab == null)
            {
                Debug.LogError(
                    $"Missing prefab for {entry.enemy.enemyName}"
                );
                continue;
            }

            Transform spawnSlot =
                enemyContainer.GetSpawnSlot(entry.spawnSlot);

            if (spawnSlot == null)
                continue;

            if (!occupiedSlots.Add(entry.spawnSlot))
            {
                Debug.LogError(
                    $"Spawn slot {entry.spawnSlot} is already occupied."
                );
                continue;
            }

            GameObject enemyObject = Instantiate(
                entry.enemy.prefab,
                spawnSlot
            );

            enemyObject.transform.localRotation = Quaternion.identity;
            enemyObject.name = entry.enemy.enemyName;

            if (!enemyObject.TryGetComponent(
                out EnemyController enemyController))
            {
                Debug.LogError(
                    $"Missing EnemyController on {enemyObject.name}"
                );

                Destroy(enemyObject);
                continue;
            }

            enemyObject.transform.localPosition = enemyController.SpawnOffset;

            enemyController.Initialize(
            entry.enemy,
            player,
            playerAnimator,
            entry.behaviourOverride
        );

            spawnedEnemies.Add(enemyController);
        }

        Debug.Log(
            $"Spawned encounter: {encounter.encounterName} " +
            $"with {spawnedEnemies.Count} enemies."
        );
    }

    public void ClearEncounter()
    {
        foreach (EnemyController enemy in spawnedEnemies)
        {
            if (enemy != null)
            {
                enemy.gameObject.SetActive(false);
                Destroy(enemy.gameObject);
            }
        }

        spawnedEnemies.Clear();
    }
}