using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CampfireManager : MonoBehaviour
{
    [Header("Background")]
    [SerializeField] private Image background;
    [SerializeField] private Sprite campfireBackground;
    [SerializeField] private Sprite restBackground;
    [SerializeField] private Sprite smithBackground;

    [Header("Panels")]
    [SerializeField] private GameObject choicePanel;
    [SerializeField] private GameObject restPanel;
    [SerializeField] private GameObject smithPanel;

    [Header("Choice Buttons")]
    [SerializeField] private Button restButton;
    [SerializeField] private Button smithButton;
    [SerializeField] private Button leaveButton;

    [Header("Rest UI")]
    [SerializeField] private Button continueButton;
    [SerializeField] private TMP_Text restResultText;

    [Header("Smith UI")]
    [SerializeField] private DeckView deckView;
    [SerializeField] private GameObject deckPanel;
    [SerializeField] private GameObject upgradePanel;
    [SerializeField] private Button smithBackButton;

    [Header("Upgrade UI")]
    [SerializeField] private CardUpgradeView upgradeView;
    [SerializeField] private Button confirmUpgradeButton;
    [SerializeField] private Button upgradeBackButton;

    private CardInstance selectedCard;

    [Header("Player UI")]
    [SerializeField] private TMP_Text healthText;

    [Header("Settings")]
    [SerializeField, Min(1)] private int restHealAmount = 3;

    private RunManager run;
    private bool actionCompleted;
    private bool isLeaving;

    private bool RestDisabled =>
    run.HasRelicEffect(RelicEffectType.DisableRest);

    private bool SmithDisabled =>
        run.HasRelicEffect(RelicEffectType.DisableSmith);

    private void Start()
    {
        run = RunManager.Instance;

        if (run == null)
        {
            Debug.LogError("Missing RunManager.");
            return;
        }

        restButton.onClick.AddListener(Rest);
        smithButton.onClick.AddListener(OpenSmith);
        leaveButton.onClick.AddListener(Leave);
        continueButton.onClick.AddListener(Leave);
        smithBackButton.onClick.AddListener(CloseSmith);
        confirmUpgradeButton.onClick.AddListener(ConfirmUpgrade);
        upgradeBackButton.onClick.AddListener(CloseUpgrade);

        ShowChoices();
    }

    private void ShowChoices()
    {
        background.sprite = campfireBackground;

        choicePanel.SetActive(true);
        restPanel.SetActive(false);
        smithPanel.SetActive(false);

        UpdateHealthUI();
        UpdateRestButton();
        UpdateSmithButton();
    }

    private int GetRestAmount()
    {
        int missingHealth =
            run.MaxHealth - run.CurrentHealth;

        return Mathf.Min(restHealAmount, missingHealth);
    }

    private void UpdateHealthUI()
    {
        healthText.text =
            $"{run.CurrentHealth}/{run.MaxHealth}";
    }

    private void UpdateRestButton()
    {
        int healAmount = GetRestAmount();

        restButton.interactable =
            healAmount > 0 && !RestDisabled;

        ChoiceButtonUI choiceUI =
            restButton.GetComponent<ChoiceButtonUI>();

        choiceUI.SetHoverText(
            RestDisabled
                ? "DISABLED"
                : $"HEAL {healAmount} HP"
        );
    }

    private void UpdateSmithButton()
    {
        bool canUpgrade = false;

        foreach (CardInstance card in run.Deck)
        {
            if (!card.IsUpgraded)
            {
                canUpgrade = true;
                break;
            }
        }

        smithButton.interactable =
            canUpgrade && !SmithDisabled;

        ChoiceButtonUI choiceUI =
            smithButton.GetComponent<ChoiceButtonUI>();

        choiceUI.SetHoverText(
            SmithDisabled
                ? "DISABLED"
                : "UPGRADE A CARD"
        );
    }

    private void Rest()
    {
        if (RestDisabled)
            return;

        if (actionCompleted || isLeaving)
            return;

        int healAmount = GetRestAmount();

        if (healAmount <= 0)
            return;

        actionCompleted = true;

        int healed = run.Heal(healAmount);

        background.sprite = restBackground;

        choicePanel.SetActive(false);
        restPanel.SetActive(true);

        restResultText.text = $"Recovered {healed} HP!";

        UpdateHealthUI();
    }

    private void OpenSmith()
    {
        if (SmithDisabled)
            return;

        if (actionCompleted || isLeaving)
            return;

        background.sprite = smithBackground;

        choicePanel.SetActive(false);
        restPanel.SetActive(false);
        smithPanel.SetActive(true);

        deckPanel.SetActive(true);
        upgradePanel.SetActive(false);

        deckView.ShowCards(
            run.Deck,
            SelectCardToUpgrade,
            card => !card.IsUpgraded
        );

        Debug.Log("Smith opened.");
    }

    private void Leave()
    {
        if (isLeaving)
            return;

        isLeaving = true;

        SceneManager.LoadScene("WorldMap");
    }

    private void CloseSmith()
    {
        if (actionCompleted || isLeaving)
            return;

        deckView.ClearCards();

        ShowChoices();
    }

    private void SelectCardToUpgrade(CardView cardView)
    {
        if (actionCompleted || isLeaving)
            return;

        if (cardView == null || cardView.Card == null)
            return;

        if (cardView.Card.IsUpgraded)
            return;

        selectedCard = cardView.Card;

        deckPanel.SetActive(false);
        upgradePanel.SetActive(true);

        upgradeView.Show(selectedCard);

        Debug.Log($"Previewing upgrade for {selectedCard.Name}");
    }

    private void CloseUpgrade()
    {
        if (actionCompleted || isLeaving)
            return;

        upgradeView.Clear();

        selectedCard = null;

        upgradePanel.SetActive(false);
        deckPanel.SetActive(true);
    }

    private void ConfirmUpgrade()
    {
        if (SmithDisabled)
            return;
            
        if (actionCompleted || isLeaving)
            return;

        if (selectedCard == null || selectedCard.IsUpgraded)
            return;

        actionCompleted = true;

        selectedCard.Upgrade();

        Debug.Log($"Successfully upgraded {selectedCard.Name}!");

        Leave();
    }
}