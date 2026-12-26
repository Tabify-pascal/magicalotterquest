using TMPro;
using UnityEngine;

public class RunHUD : MonoBehaviour
{
    [Header("Player Stats")]
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private TMP_Text goldText;
    [SerializeField] private TMP_Text deckText;

    private RunManager run;

    private void Start()
    {
        run = RunManager.Instance;

        if (run == null)
        {
            Debug.LogError("RunHUD: Missing RunManager.");
            return;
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

        run.OnHealthChanged -= UpdateHealth;
        run.OnGoldChanged -= UpdateGold;
        run.OnDeckSizeChanged -= UpdateDeckSize;
    }

    private void Subscribe()
    {
        run.OnHealthChanged += UpdateHealth;
        run.OnGoldChanged += UpdateGold;
        run.OnDeckSizeChanged += UpdateDeckSize;
    }

    public void Refresh()
    {
        if (run == null)
            return;

        UpdateHealth(run.CurrentHealth, run.MaxHealth);
        UpdateGold(run.Gold);
        UpdateDeckSize(run.Deck.Count);
    }

    private void UpdateHealth(int current, int max)
    {
        healthText.text = $"{current}/{max}";
    }

    private void UpdateGold(int amount)
    {
        goldText.text = amount.ToString();
    }

    private void UpdateDeckSize(int count)
    {
        deckText.text = count.ToString();
    }
}