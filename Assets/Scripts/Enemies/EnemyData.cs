using UnityEngine;

[CreateAssetMenu(
    fileName = "NewEnemy",
    menuName = "MagicalOtterQuest/Enemy"
)]
public class EnemyData : ScriptableObject
{
    [Header("Identity")]
    public string enemyName;
    public EnemyColor color;

    [Header("Prefab")]
    public GameObject prefab;

    [Header("Stats")]
    [Min(1)] public int maxHealth = 10;

    [Header("Behaviour")]
    [Min(0)] public int attackDamage = 2;
    [Min(0)] public int blockAmount = 3;
}