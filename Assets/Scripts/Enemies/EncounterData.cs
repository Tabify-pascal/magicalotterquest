using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "NewEncounter",
    menuName = "MagicalOtterQuest/Encounter"
)]
public class EncounterData : ScriptableObject
{
    [Header("Identity")]
    public string encounterName;

    [Header("Environment")]
    public Sprite background;

    [Header("Enemies")]
    public List<EncounterEnemyEntry> enemies = new();
}