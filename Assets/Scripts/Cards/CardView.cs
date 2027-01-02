using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardView : MonoBehaviour
{
    [Header("Card Data")]
    [SerializeField] private CardData startingCard;
    [SerializeField] private bool startUpgraded;

    [Header("Artwork")]
    [SerializeField] private Image artworkImage;

    [Header("Card Frames")]
    [SerializeField] private Image frameImage;

    [SerializeField]
    private List<CardFrameDefinition> cardFrames = new();

    [Header("Card Text")]
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text energyText;
    [SerializeField] private TMP_Text typeText;
    [SerializeField] private TMP_Text descriptionText;

    [Header("Rarity")]
    [SerializeField] private Image rarityIcon;

    [SerializeField] private Sprite commonIcon;
    [SerializeField] private Sprite uncommonIcon;
    [SerializeField] private Sprite rareIcon;

    public CardInstance Card { get; private set; }

    private void Awake()
    {
        if (startingCard != null)
        {
            SetCard(
                new CardInstance(startingCard, startUpgraded)
            );
        }
    }

    public void SetCard(CardInstance card)
    {
        Card = card;
        Refresh();
    }

    public void Refresh()
    {
        if (Card == null)
            return;

        RefreshArtwork();
        RefreshFrame();
        RefreshText();
        RefreshRarity();
    }

    private void RefreshArtwork()
    {
        artworkImage.sprite = Card.Data.artwork;
    }

    private void RefreshFrame()
    {
        foreach (CardFrameDefinition definition in cardFrames)
        {
            if (definition == null ||
                definition.color != Card.Color)
                continue;

            Sprite sprite = definition.GetFrame(
                Card.IsUpgraded
            );

            if (sprite != null)
            {
                frameImage.sprite = sprite;
                return;
            }

            break;
        }

        frameImage.sprite = null;

        Debug.LogWarning(
            $"No frame configured for {Card.Color} " +
            $"(Upgraded: {Card.IsUpgraded})."
        );
    }

    private void RefreshText()
    {
        nameText.text = Card.Name;
        energyText.text = Card.EnergyCost.ToString();
        typeText.text = Card.Type.ToString();

        descriptionText.text = Card.Data.description
            .Replace("{damage}", Card.Damage.ToString())
            .Replace("{block}", Card.Block.ToString())
            .Replace("{charges}", Card.Charges.ToString())
            .Replace(
                "{chargeBonus}",
                Card.DamageBonusWithCharge.ToString()
            )
            .Replace(
                "{stormDamage}",
                Card.DamagePerStorm.ToString()
            )
            .Replace(
                "{powerAmount}",
                Card.PowerAmount.ToString()
            )
            .Replace(
                "{search}",
                Card.SearchAmount.ToString()
            )
            .Replace("{draw}", Card.Draw.ToString());

            if (Card.Data.statusEffects != null)
{
    foreach (CardStatusEffect effect in Card.Data.statusEffects)
    {
        if (effect == null ||
            effect.type == StatusEffectType.None)
            continue;

        string placeholder =
            "{" + effect.type.ToString().ToLowerInvariant() + "}";

        int amount = effect.GetAmount(Card.IsUpgraded);

        descriptionText.text = descriptionText.text.Replace(
            placeholder,
            amount.ToString()
        );
    }
}
    }

    private void RefreshRarity()
    {
        Sprite sprite = Card.Rarity switch
        {
            CardRarity.Common => commonIcon,
            CardRarity.Uncommon => uncommonIcon,
            CardRarity.Rare => rareIcon,
            _ => null
        };

        rarityIcon.sprite = sprite;
        rarityIcon.enabled = sprite != null;
    }
}