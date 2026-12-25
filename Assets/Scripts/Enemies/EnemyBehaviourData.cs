using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "NewEnemyBehaviour",
    menuName = "MagicalOtterQuest/Enemy Behaviour"
)]
public class EnemyBehaviourData : ScriptableObject
{
    [Header("Identity")]
    public string behaviourName;

    [Header("Dice Behaviour")]
    public List<EnemyDiceBehaviour> diceBehaviour = new()
    {
        new EnemyDiceBehaviour { diceRoll = 1 },
        new EnemyDiceBehaviour { diceRoll = 2 },
        new EnemyDiceBehaviour { diceRoll = 3 },
        new EnemyDiceBehaviour { diceRoll = 4 },
        new EnemyDiceBehaviour { diceRoll = 5 },
        new EnemyDiceBehaviour { diceRoll = 6 }
    };

    public IReadOnlyList<EnemyIntent> GetIntents(int roll)
    {
        foreach (EnemyDiceBehaviour behaviour in diceBehaviour)
        {
            if (behaviour.diceRoll == roll)
            {
                return behaviour.intents;
            }
        }

        Debug.LogWarning(
            $"{behaviourName} has no behaviour for dice roll {roll}."
        );

        return System.Array.Empty<EnemyIntent>();
    }
}