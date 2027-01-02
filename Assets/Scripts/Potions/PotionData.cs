using UnityEngine;

public enum PotionEffectType
{
    None,
    Heal,
    Energy,
    Block,
    Strength,
    Damage,
    Weak
}

[CreateAssetMenu(
    fileName = "NewPotion",
    menuName = "MagicalOtterQuest/Potion"
)]
public class PotionData : ScriptableObject
{
    [Header("Identity")]
    public string potionName;
    public Sprite icon;

    [Header("Effect")]
    public PotionEffectType effectType;
    [Min(1)] public int amount = 1;

    [Header("Shop")]
    [Min(0)] public int price = 3;

    [Header("Description")]
    [TextArea]
    public string description;

    public bool RequiresTarget =>
        effectType == PotionEffectType.Damage ||
        effectType == PotionEffectType.Weak;
}