using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "NewRelic",
    menuName = "MagicalOtterQuest/Relic"
)]
public class RelicData : ScriptableObject
{
    [Header("Identity")]
    public string relicName;

    public Sprite icon;

    public RelicType relicType = RelicType.Normal;

    [Header("Description")]
    [TextArea(2, 5)]
    public string description;

    [TextArea(1, 3)]
    public string flavourText;

    [Header("Effects")]
    public List<RelicEffect> effects = new();

    [Header("Usage")]
    public RelicUsage usage = RelicUsage.Unlimited;

    [Header("Availability")]
    public bool availableAsBlessing;

    [Min(1)]
    public int maximumUses = 1;

    [Header("Merchant")]
    [Min(0)]
    public int goldCost = 7;

    public bool IsManual =>
        effects.Exists(effect =>
            effect != null &&
            effect.trigger == RelicTrigger.Manual
        );
}