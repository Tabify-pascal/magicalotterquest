using UnityEngine;
using UnityEngine.InputSystem;

public class CardTargetingController : MonoBehaviour
{
    [SerializeField] private Camera combatCamera;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private EnergyManager energyManager;
    [SerializeField] private TurnManager turnManager;
    [SerializeField] private TargetingArrowUI targetingArrow;
    [SerializeField] private RectTransform gameCanvasRect;
    [SerializeField] private CombatAnimator playerAnimator;
    [SerializeField] private Combatant player;
    [SerializeField] private HandManager handManager;
    [SerializeField] private StormManager stormManager;
    [SerializeField] private ChargeManager chargeManager;
    [SerializeField] private PowerManager powerManager;
    [SerializeField] private CardSearchManager cardSearchManager;

    private CardView selectedCard;
    private RectTransform selectedCharge;

    public void SelectCard(CardView card)
    {
        if (!turnManager.IsPlayerTurn || !player.IsAlive)
            return;

        if (card == null || card.Card == null)
            return;

        if (selectedCard == card)
        {
            CancelSelection();
            Debug.Log("Card selection cancelled.");
            return;
        }

        if (!energyManager.CanSpend(card.Card.EnergyCost))
        {
            Debug.Log("Not enough energy!");
            return;
        }

        CancelSelection();
        selectedCard = card;

        // Self-targeting cards are played immediately.
        if (card.Card.TargetType == CardTargetType.Self)
        {
            PlayCard(player);
            return;
        }

        Debug.Log($"Selected {card.Card.Name}");
    }

    private void Update()
    {
        if (selectedCard == null && selectedCharge == null)
            return;

        UpdateArrow();

        if (Mouse.current == null ||
            !Mouse.current.leftButton.wasPressedThisFrame)
            return;

        Vector2 mousePosition =
            Mouse.current.position.ReadValue();

        Vector3 worldPosition =
            combatCamera.ScreenToWorldPoint(mousePosition);

        Collider2D hit = Physics2D.OverlapPoint(
            new Vector2(worldPosition.x, worldPosition.y),
            enemyLayer
        );

        if (hit == null)
            return;

        Combatant target =
            hit.GetComponentInParent<Combatant>();

        if (target == null || !target.IsAlive)
            return;

        if (selectedCharge != null)
        {
            PlayCharge(target);
        }
        else
        {
            PlayCard(target);
        }
    }

    private void PlayCard(Combatant target)
    {
        if (!turnManager.IsPlayerTurn || !player.IsAlive)
            return;

        if (selectedCard == null || selectedCard.Card == null)
            return;

        if (target == null || !target.IsAlive)
            return;

        CardView playedCard = selectedCard;
        CardInstance card = playedCard.Card;

        if (!energyManager.TrySpend(card.EnergyCost))
        {
            CancelSelection();
            Debug.Log("Not enough energy!");
            return;
        }

        int damage = card.Damage;

        if (chargeManager.CurrentCharges > 0)
        {
            damage += card.DamageBonusWithCharge;
        }

        damage += card.DamagePerStorm *
          stormManager.CurrentStorm;

        // Play the appropriate player animation.
        if (damage > 0)
        {
            playerAnimator.PlaySpell();
        }
        else if (card.Type == CardType.Power ||
                 card.Block > 0)
        {
            playerAnimator.PlayBuff();
        }
        else
        {
            playerAnimator.PlaySpell();
        }

        // Apply damage to the target.
        if (damage > 0)
        {
            int previousHealth = target.CurrentHealth;

            damage = player.Attack(target, damage);

            if (target.IsAlive &&
                target.CurrentHealth < previousHealth &&
                target.TryGetComponent(
                    out CombatAnimator targetAnimator))
            {
                targetAnimator.PlayHurt();
            }
        }

        // Apply status effects.
        if (!turnManager.IsCombatOver)
        {
            ApplyStatusEffects(card, target);
        }

        // Apply block to the player.
        if (card.Block > 0)
        {
            player.GainBlock(card.Block);
        }

        // Generate charges.
        if (card.Charges > 0 && !turnManager.IsCombatOver)
        {
            chargeManager.GainCharges(card.Charges);
        }

        // Activate power.
        if (card.Type == CardType.Power &&
            !turnManager.IsCombatOver)
        {
            powerManager.AddPower(
                card.PowerType,
                card.PowerAmount
            );
        }

        // Draw cards.
        if (card.Draw > 0 && !turnManager.IsCombatOver)
        {
            handManager.DrawCards(card.Draw);
        }

        stormManager.RegisterCardPlayed();

        Debug.Log(
            $"Played {card.Name}: " +
            $"{damage} damage, " +
            $"{card.Block} block."
        );

        CancelSelection();

        handManager.PlayCard(playedCard);

        // Search the draw pile.
        if (card.SearchAmount > 0 && !turnManager.IsCombatOver)
        {
            cardSearchManager.StartSearch(card.SearchAmount);
        }
    }

    public void CancelSelection()
    {
        selectedCard = null;
        selectedCharge = null;

        targetingArrow.Hide();
    }

    private void UpdateArrow()
    {
        if (Mouse.current == null)
            return;

        RectTransform cardRect = selectedCharge;

        if (selectedCard != null)
        {
            cardRect =
                selectedCard.GetComponent<RectTransform>();
        }

        if (cardRect == null)
            return;

        Vector3[] corners = new Vector3[4];
        cardRect.GetWorldCorners(corners);

        Vector2 startScreen = new Vector2(
            (corners[1].x + corners[2].x) * 0.5f,
            (corners[1].y + corners[2].y) * 0.5f
        );

        Vector2 mouseScreen = Mouse.current.position.ReadValue();

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            gameCanvasRect,
            startScreen,
            null,
            out Vector2 startLocal
        );

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            gameCanvasRect,
            mouseScreen,
            null,
            out Vector2 mouseLocal
        );

        targetingArrow.Show(startLocal, mouseLocal);
    }

    public void SelectCharge(RectTransform chargeRect)
    {
        if (!turnManager.IsPlayerTurn || !player.IsAlive)
            return;

        if (chargeManager.CurrentCharges <= 0)
            return;

        if (selectedCharge == chargeRect)
        {
            CancelSelection();
            return;
        }

        CancelSelection();

        selectedCharge = chargeRect;
    }

    private void PlayCharge(Combatant target)
    {
        if (!turnManager.IsPlayerTurn || !player.IsAlive)
            return;

        if (target == null || !target.IsAlive)
            return;

        CancelSelection();

        if (!chargeManager.TrySpendCharge())
            return;

        int damage = chargeManager.ChargeDamage;

        playerAnimator.PlaySpell();

        int previousHealth = target.CurrentHealth;

        damage = player.Attack(target, damage);

        if (target.IsAlive &&
            target.CurrentHealth < previousHealth &&
            target.TryGetComponent(
                out CombatAnimator targetAnimator))
        {
            targetAnimator.PlayHurt();
        }

        stormManager.RegisterCardPlayed();

        Debug.Log($"Charge played: {damage} damage.");
    }

    private void ApplyStatusEffects(
    CardInstance card,
    Combatant target)
    {
        if (card.Data.statusEffects == null)
            return;

        foreach (CardStatusEffect effect in card.Data.statusEffects)
        {
            if (effect == null ||
                effect.type == StatusEffectType.None)
                continue;

            Combatant recipient = effect.applyToSelf
                ? player
                : target;

            if (recipient == null || !recipient.IsAlive)
                continue;

            int amount = effect.GetAmount(card.IsUpgraded);

            recipient.StatusEffects.Apply(
                effect.type,
                amount
            );
        }
    }
}