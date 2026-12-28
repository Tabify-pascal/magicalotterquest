public class CardInstance
{
    public CardData Data { get; }
    public bool IsUpgraded { get; private set; }

    public string Name => Data.cardName + (IsUpgraded ? "+" : "");

    public CardType Type => Data.cardType;
    public CardColor Color => Data.color;

    public CardRarity Rarity => Data.rarity;

    public CardTargetType TargetType => Data.targetType;

    public int EnergyCost => Data.energyCost;

    public int Damage => IsUpgraded
        ? Data.upgradedDamage
        : Data.damage;

    public int Block => IsUpgraded
        ? Data.upgradedBlock
        : Data.block;

    public bool Exhaust => Data.exhaust;

    public int Charges =>
        IsUpgraded
            ? Data.upgradedCharges
            : Data.charges;

    public int DamageBonusWithCharge =>
    IsUpgraded
        ? Data.upgradedDamageBonusWithCharge
        : Data.damageBonusWithCharge;

    public int DamagePerStorm =>
    IsUpgraded
        ? Data.upgradedDamagePerStorm
        : Data.damagePerStorm;

    public int Draw => IsUpgraded
    ? Data.upgradedDraw
    : Data.draw;
    
    public int SearchAmount =>
    IsUpgraded
        ? Data.upgradedSearchAmount
        : Data.searchAmount;


    public PowerType PowerType => Data.powerType;

    public int PowerAmount =>
        IsUpgraded
            ? Data.upgradedPowerAmount
            : Data.powerAmount;

    public CardInstance(CardData data, bool isUpgraded = false)
    {
        Data = data;
        IsUpgraded = isUpgraded;
    }

    public void Upgrade()
    {
        IsUpgraded = true;
    }
}