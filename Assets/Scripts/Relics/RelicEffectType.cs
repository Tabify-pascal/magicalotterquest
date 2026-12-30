public enum RelicEffectType
{
    None,

    // Resources
    GainEnergy,
    GainBlock,
    GainGold,
    Heal,
    DrawCards,
    GainCharges,

    // Combat
    DealDamage,
    ApplyWeak,
    ApplyVulnerable,
    GainStrength,
    GainTemporaryStrength,
    GainNextAttackStrength,

    // Deck
    UpgradeCards,
    RemoveCards,
    TransformCards,

    // Restrictions
    DisableRest,
    DisableSmith,
    DisableGoldGain,
    DisablePotionGain,

    // Special
    AddCurses,
    LimitHealth
}