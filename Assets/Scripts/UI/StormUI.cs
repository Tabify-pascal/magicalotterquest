using TMPro;
using UnityEngine;

public class StormUI : MonoBehaviour
{
    [SerializeField] private StormManager stormManager;
    [SerializeField] private TMP_Text stormText;

    private void OnEnable()
    {
        stormManager.OnStormChanged += Refresh;

        Refresh(stormManager.CurrentStorm);
    }

    private void OnDisable()
    {
        stormManager.OnStormChanged -= Refresh;
    }

    private void Refresh(int storm)
    {
        stormText.text = storm.ToString("D2");
    }
}