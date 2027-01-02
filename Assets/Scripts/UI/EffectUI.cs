using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class EffectUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Combatant combatant;
    [SerializeField] private PowerManager powerManager;
    [SerializeField] private StatusEffectManager statusManager;

    [FormerlySerializedAs("powerIconPrefab")]
    [SerializeField] private EffectIconUI effectIconPrefab;

    [SerializeField] private Transform iconContainer;

    [Header("Power Definitions")]
    [SerializeField]
    private List<PowerDefinition> powerDefinitions = new();

    [Header("Status Effect Definitions")]
    [SerializeField]
    private List<StatusEffectDefinition> statusDefinitions = new();

    private readonly List<EffectIconUI> icons = new();

    private int visibleIconCount;

    private void Awake()
    {
        if (combatant == null)
        {
            combatant = GetComponentInParent<Combatant>();
        }

        if (statusManager == null && combatant != null)
        {
            statusManager =
                combatant.GetComponent<StatusEffectManager>();
        }
    }

    private void OnEnable()
    {
        if (powerManager != null)
        {
            powerManager.OnPowersChanged += Refresh;
        }

        if (statusManager != null)
        {
            statusManager.OnStatusEffectsChanged += Refresh;
        }

        if (combatant != null)
        {
            combatant.OnDeath += HideAll;
        }

        Refresh();
    }

    private void Start()
    {
        Refresh();
    }

    private void OnDisable()
    {
        if (powerManager != null)
        {
            powerManager.OnPowersChanged -= Refresh;
        }

        if (statusManager != null)
        {
            statusManager.OnStatusEffectsChanged -= Refresh;
        }

        if (combatant != null)
        {
            combatant.OnDeath -= HideAll;
        }
    }

    private void Refresh()
    {
        if (combatant != null && !combatant.IsAlive)
        {
            HideAll();
            return;
        }

        visibleIconCount = 0;

        ShowPowers();
        ShowStatusEffects(false);
        ShowStatusEffects(true);

        HideUnusedIcons();
    }

    private void ShowPowers()
    {
        if (powerManager == null)
            return;

        foreach (PowerDefinition definition in powerDefinitions)
        {
            if (definition == null || definition.icon == null)
                continue;

            int stacks = powerManager.GetStacks(
                definition.powerType
            );

            if (stacks <= 0)
                continue;

            ShowIcon(definition.icon, stacks);
        }
    }

    private void ShowStatusEffects(bool showDebuffs)
    {
        if (statusManager == null)
            return;

        foreach (StatusEffectDefinition definition
                 in statusDefinitions)
        {
            if (definition == null || definition.icon == null)
                continue;

            if (definition.isDebuff != showDebuffs)
                continue;

            int stacks = statusManager.GetStacks(
                definition.effectType
            );

            if (stacks <= 0)
                continue;

            ShowIcon(definition.icon, stacks);
        }
    }

    private void ShowIcon(Sprite sprite, int stacks)
    {
        if (visibleIconCount >= icons.Count)
        {
            EffectIconUI newIcon = Instantiate(
                effectIconPrefab,
                iconContainer
            );

            icons.Add(newIcon);
        }

        EffectIconUI icon = icons[visibleIconCount];

        icon.gameObject.SetActive(true);
        icon.Initialize(sprite, stacks);

        visibleIconCount++;
    }

    private void HideUnusedIcons()
    {
        for (int i = visibleIconCount; i < icons.Count; i++)
        {
            icons[i].gameObject.SetActive(false);
        }
    }

    private void HideAll()
    {
        visibleIconCount = 0;

        HideUnusedIcons();
    }
}