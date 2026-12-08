using System.Collections.Generic;
using UnityEngine;

public class PowerUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PowerManager powerManager;
    [SerializeField] private PowerIconUI powerIconPrefab;
    [SerializeField] private Transform iconContainer;

    [Header("Power Definitions")]
    [SerializeField]
    private List<PowerDefinition> powerDefinitions = new();

    private readonly Dictionary<PowerType, PowerIconUI>
        activeIcons = new();

    private void OnEnable()
    {
        powerManager.OnPowersChanged += Refresh;

        Refresh();
    }

    private void OnDisable()
    {
        powerManager.OnPowersChanged -= Refresh;
    }

    private void Refresh()
    {
        List<PowerType> removedPowers = new();

        foreach (var entry in activeIcons)
        {
            if (powerManager.GetStacks(entry.Key) <= 0)
            {
                entry.Value.gameObject.SetActive(false);
                Destroy(entry.Value.gameObject);

                removedPowers.Add(entry.Key);
            }
        }

        foreach (PowerType type in removedPowers)
        {
            activeIcons.Remove(type);
        }

        foreach (PowerDefinition definition in powerDefinitions)
        {
            if (definition == null)
                continue;

            int stacks = powerManager.GetStacks(
                definition.powerType
            );

            if (stacks <= 0)
                continue;

            if (activeIcons.TryGetValue(
                definition.powerType,
                out PowerIconUI existingIcon))
            {
                existingIcon.SetStacks(stacks);
                continue;
            }

            PowerIconUI newIcon = Instantiate(
                powerIconPrefab,
                iconContainer
            );

            newIcon.Initialize(definition, stacks);

            activeIcons.Add(
                definition.powerType,
                newIcon
            );
        }
    }
}