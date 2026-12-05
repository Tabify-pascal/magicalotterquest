using System;
using UnityEngine;

public class DiceManager : MonoBehaviour
{
    public int CurrentRoll { get; private set; }

    public event Action<int> OnDiceRolled;

    public int Roll()
    {
        CurrentRoll = UnityEngine.Random.Range(1, 7);

        Debug.Log($"Dice rolled: {CurrentRoll}");

        OnDiceRolled?.Invoke(CurrentRoll);

        return CurrentRoll;
    }
}