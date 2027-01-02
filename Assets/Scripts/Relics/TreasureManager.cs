using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TreasureManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RelicPoolData relicPool;
    [SerializeField] private TreasureChestUI treasureChest;

    [Header("Reward Panel")]
    [SerializeField] private GameObject rewardPanel;
    [SerializeField] private TMP_Text relicNameText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private TMP_Text flavourText;

    [Header("Buttons")]
    [SerializeField] private Button takeButton;
    [SerializeField] private Button leaveButton;

    [Header("Gold Fallback")]
    [SerializeField] private Sprite goldSprite;
    [SerializeField, Min(1)] private int fallbackGold = 10;

    [Header("Scene Settings")]
    [SerializeField] private string worldMapScene = "WorldMap";

    private RunManager run;

    private RelicData selectedRelic;

    private bool chestOpened;
    private bool rewardClaimed;
    private bool isLeaving;

    private void Start()
    {
        run = RunManager.Instance;

        rewardPanel.SetActive(false);

        takeButton.onClick.AddListener(TakeReward);
        leaveButton.onClick.AddListener(Leave);

        if (run == null || relicPool == null)
        {
            Debug.LogError(
                "TreasureManager is missing references."
            );

            return;
        }

        treasureChest.OnChestOpened += HandleChestOpened;

        PrepareReward();
    }

    private void OnDestroy()
    {
        if (treasureChest != null)
        {
            treasureChest.OnChestOpened
                -= HandleChestOpened;
        }

        if (takeButton != null)
            takeButton.onClick.RemoveListener(TakeReward);

        if (leaveButton != null)
            leaveButton.onClick.RemoveListener(Leave);
    }

    private void PrepareReward()
    {
        selectedRelic = relicPool.GetRandomRelic(
            RelicType.Normal,
            run
        );

        if (selectedRelic != null)
        {
            treasureChest.SetReward(selectedRelic.icon);

            Debug.Log(
                $"Treasure contains {selectedRelic.relicName}."
            );
        }
        else
        {
            treasureChest.SetReward(goldSprite);

            Debug.Log(
                $"No relics available. " +
                $"Treasure contains {fallbackGold} gold."
            );
        }
    }

    private void HandleChestOpened()
    {
        if (chestOpened || isLeaving)
            return;

        chestOpened = true;

        if (selectedRelic != null)
        {
            ShowRelicReward();
        }
        else
        {
            ShowGoldReward();
        }

        rewardPanel.SetActive(true);
    }

    private void ShowRelicReward()
    {
        relicNameText.text = selectedRelic.relicName;

        descriptionText.text = selectedRelic.description;

        bool hasFlavourText =
            !string.IsNullOrWhiteSpace(
                selectedRelic.flavourText
            );

        flavourText.gameObject.SetActive(hasFlavourText);

        if (hasFlavourText)
        {
            flavourText.text =
                $"\"{selectedRelic.flavourText}\"";
        }
    }

    private void ShowGoldReward()
    {
        relicNameText.text = "Gold";

        descriptionText.text =
            $"Gain {fallbackGold} Gold.";

        flavourText.gameObject.SetActive(true);

        flavourText.text =
            "\"All that glitters...\"";
    }

    private void TakeReward()
    {
        if (!chestOpened ||
            rewardClaimed ||
            isLeaving)
            return;

        if (selectedRelic != null)
        {
            bool added = run.AddRelic(selectedRelic);

            if (!added)
            {
                Debug.LogWarning(
                    "Could not obtain relic."
                );

                return;
            }
        }
        else
        {
            run.AddGold(fallbackGold);
        }

        rewardClaimed = true;

        takeButton.interactable = false;

        rewardPanel.SetActive(false);

        treasureChest.HideReward();

        Debug.Log("Treasure reward claimed.");
    }

    private void Leave()
    {
        if (isLeaving)
            return;

        isLeaving = true;

        SceneManager.LoadScene(worldMapScene);
    }
}