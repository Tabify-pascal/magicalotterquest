using System;
using UnityEngine;

public class StormManager : MonoBehaviour
{
    public int CurrentStorm { get; private set; }

    public event Action<int> OnStormChanged;

    public void RegisterCardPlayed()
    {
        CurrentStorm++;

        OnStormChanged?.Invoke(CurrentStorm);
    }

    public void ResetStorm()
    {
        CurrentStorm = 0;

        OnStormChanged?.Invoke(CurrentStorm);
    }
}