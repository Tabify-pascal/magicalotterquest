using UnityEngine;

public class PotionUI : MonoBehaviour
{
    [SerializeField]
    private PotionSlotUI[] slots =
        new PotionSlotUI[RunManager.PotionSlotCount];

    private RunManager run;

    private void Start()
    {
        run = RunManager.Instance;

        if (run == null)
        {
            Debug.LogError("PotionUI: Missing RunManager.");
            return;
        }

        for (int i = 0; i < slots.Length; i++)
        {
            slots[i].Initialize(i);
        }

        Subscribe();
        Refresh();
    }

    private void OnEnable()
    {
        if (run == null)
            return;

        Subscribe();
        Refresh();
    }

    private void OnDisable()
    {
        if (run == null)
            return;

        run.OnPotionsChanged -= Refresh;
    }

    private void Subscribe()
    {
        run.OnPotionsChanged += Refresh;
    }

    private void Refresh()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            slots[i].SetPotion(run.GetPotion(i));
        }
    }
}