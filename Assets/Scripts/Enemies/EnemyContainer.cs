using UnityEngine;

public class EnemyContainer : MonoBehaviour
{
    [SerializeField] private Transform[] spawnSlots;

    public int SlotCount => spawnSlots.Length;

    public Transform GetSpawnSlot(int index)
    {
        if (index < 0 || index >= spawnSlots.Length)
        {
            Debug.LogError($"Invalid enemy spawn slot: {index}");
            return null;
        }

        return spawnSlots[index];
    }
}