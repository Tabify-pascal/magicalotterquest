using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(
    fileName = "NewCard",
    menuName = "MagicalOtterQuest/Card"
)]
public class CardData : ScriptableObject
{
    [Header("Identity")]
    public string cardName;
    public Sprite artwork;
    public CardType cardType = CardType.Attack;
    public CardTargetType targetType = CardTargetType.Enemy;
    public CardRarity rarity = CardRarity.Common;
    public CardColor color = CardColor.Colorless;

    [Header("Energy")]
    [Min(0)] public int energyCost = 1;

    [Header("Damage")]
    [Min(0)] public int damage;
    [Min(0)] public int upgradedDamage;

    [Header("Block")]
    [Min(0)] public int block;
    [Min(0)] public int upgradedBlock;

    [Header("Keywords")]
    public bool exhaust;

    [Header("Status Effects")]
    public List<CardStatusEffect> statusEffects = new();

    [Header("Power")]
    public PowerType powerType = PowerType.None;

    [Min(0)] public int powerAmount;
    [Min(0)] public int upgradedPowerAmount;

    [Header("Charges")]
    [Min(0)] public int charges;
    [Min(0)] public int upgradedCharges;

    [Header("Card Draw")]
    [Min(0)] public int draw;
    [Min(0)] public int upgradedDraw;

    [Header("Conditional Damage")]
    [Min(0)] public int damageBonusWithCharge;
    [Min(0)] public int upgradedDamageBonusWithCharge;

    [Header("Storm Damage")]
    [Min(0)] public int damagePerStorm;
    [Min(0)] public int upgradedDamagePerStorm;

    [Header("Search")]
    [Min(0)] public int searchAmount;
    [Min(0)] public int upgradedSearchAmount;



    [Header("Description")]
    [TextArea]
    public string description;
}