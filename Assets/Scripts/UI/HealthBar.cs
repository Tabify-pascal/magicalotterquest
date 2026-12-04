using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private TMP_Text healthText;

    private Combatant combatant;

    private void Awake()
    {
        combatant = GetComponentInParent<Combatant>();
    }

    private void OnEnable()
    {
        combatant.OnHealthChanged += UpdateHealth;

        UpdateHealth(
            combatant.CurrentHealth,
            combatant.MaxHealth
        );
    }

    private void Start()
    {
        UpdateHealth(
            combatant.CurrentHealth,
            combatant.MaxHealth
        );
    }

    private void OnDisable()
    {
        combatant.OnHealthChanged -= UpdateHealth;
    }

    private void UpdateHealth(int current, int max)
    {
        slider.maxValue = max;
        slider.value = current;
        healthText.text = $"{current}/{max}";
    }
}