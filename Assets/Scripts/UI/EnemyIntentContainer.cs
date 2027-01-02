using System.Collections.Generic;
using UnityEngine;

public class EnemyIntentContainer : MonoBehaviour
{
    [SerializeField] private EnemyIntentUI intentPrefab;
    [SerializeField] private Transform iconContainer;

    private readonly List<EnemyIntentUI> activeIcons = new();

    public void ShowIntents(
        IReadOnlyList<EnemyIntent> intents,
        StatusEffectManager attacker,
        ref int playerVulnerable)
    {
        int disarm = attacker.GetStacks(
            StatusEffectType.Disarm
        );

        int strength = attacker.GetStacks(
            StatusEffectType.Strength
        );

        bool isWeak = attacker.HasEffect(
            StatusEffectType.Weak
        );

        for (int i = 0; i < intents.Count; i++)
        {
            EnemyIntent intent = intents[i];

            EnemyIntentUI icon = GetIcon(i);

            if (intent.Type == EnemyIntentType.Attack)
            {
                int damage;

                if (disarm > 0 && intent.Value > 0)
                {
                    disarm--;
                    damage = 0;
                }
                else
                {
                    damage =
                        StatusEffectManager.CalculateAttackDamage(
                            intent.Value,
                            strength,
                            isWeak,
                            playerVulnerable > 0
                        );
                }

                icon.ShowIntent(intent, damage);
            }
            else
            {
                icon.ShowIntent(intent);
            }

            // Preview buffs affecting later attacks.
            if (intent.Type == EnemyIntentType.Buff &&
                intent.StatusEffect == StatusEffectType.Strength)
            {
                strength += intent.Value;
            }

            // Preview debuffs affecting later attacks.
            if (intent.Type == EnemyIntentType.Debuff &&
                intent.StatusEffect == StatusEffectType.Vulnerable)
            {
                playerVulnerable += intent.Value;
            }
        }

        HideUnusedIcons(intents.Count);
    }

    private EnemyIntentUI GetIcon(int index)
    {
        if (index >= activeIcons.Count)
        {
            EnemyIntentUI newIcon = Instantiate(
                intentPrefab,
                iconContainer
            );

            activeIcons.Add(newIcon);
        }

        EnemyIntentUI icon = activeIcons[index];

        icon.gameObject.SetActive(true);

        return icon;
    }

    private void HideUnusedIcons(int visibleCount)
    {
        for (int i = visibleCount; i < activeIcons.Count; i++)
        {
            activeIcons[i].gameObject.SetActive(false);
        }
    }

    public void Clear()
    {
        HideUnusedIcons(0);
    }
}