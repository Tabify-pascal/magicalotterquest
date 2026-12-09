using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class CardRewardManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject rewardPanel;
    [SerializeField] private Transform rewardCardContainer;
    [SerializeField] private Button skipButton;

    [Header("Cards")]
    [SerializeField] private CardView cardPrefab;
    [SerializeField] private List<CardData> rewardPool = new();

    [Header("Settings")]
    [SerializeField, Min(1)] private int rewardCount = 3;

    [Header("Rarity Weights")]
    [SerializeField, Min(0)] private int commonWeight = 65;
    [SerializeField, Min(0)] private int uncommonWeight = 30;
    [SerializeField, Min(0)] private int rareWeight = 5;

    private readonly List<CardView> spawnedCards = new();

    private bool rewardActive;

    private void Awake()
    {
        rewardPanel.SetActive(false);
        skipButton.onClick.AddListener(SkipReward);
    }

    private void OnDestroy()
    {
        if (skipButton != null)
            skipButton.onClick.RemoveListener(SkipReward);
    }

    public void ShowRewards()
    {
        ClearRewards();

        List<CardData> availableCards = new();

        foreach (CardData card in rewardPool)
        {
            if (card == null)
                continue;

            if (card.rarity == CardRarity.Basic)
                continue;

            if (!availableCards.Contains(card))
                availableCards.Add(card);
        }

        int count = Mathf.Min(
            rewardCount,
            availableCards.Count
        );

        rewardActive = true;
        rewardPanel.SetActive(true);

        for (int i = 0; i < count; i++)
        {
            CardData cardData =
                PickRewardCard(availableCards);

            availableCards.Remove(cardData);

            CardInstance card =
                new CardInstance(cardData);

            CardView cardView = Instantiate(
                cardPrefab,
                rewardCardContainer
            );

            cardView.SetCard(card);

            cardView.GetComponent<CardInteraction>()
                .Initialize(SelectReward);

            spawnedCards.Add(cardView);

            Debug.Log(
                $"Reward: {cardData.cardName} " +
                $"({cardData.rarity})"
            );
        }
    }

    private CardData PickRewardCard(
        List<CardData> availableCards
    )
    {
        List<CardData> commons = new();
        List<CardData> uncommons = new();
        List<CardData> rares = new();

        foreach (CardData card in availableCards)
        {
            switch (card.rarity)
            {
                case CardRarity.Common:
                    commons.Add(card);
                    break;

                case CardRarity.Uncommon:
                    uncommons.Add(card);
                    break;

                case CardRarity.Rare:
                    rares.Add(card);
                    break;
            }
        }

        int commonChance =
            commons.Count > 0 ? commonWeight : 0;

        int uncommonChance =
            uncommons.Count > 0 ? uncommonWeight : 0;

        int rareChance =
            rares.Count > 0 ? rareWeight : 0;

        int totalWeight =
            commonChance +
            uncommonChance +
            rareChance;

        // Fallback when all available weights are zero.
        if (totalWeight <= 0)
        {
            return availableCards[
                Random.Range(0, availableCards.Count)
            ];
        }

        int roll = Random.Range(0, totalWeight);

        if (roll < commonChance)
        {
            return commons[
                Random.Range(0, commons.Count)
            ];
        }

        roll -= commonChance;

        if (roll < uncommonChance)
        {
            return uncommons[
                Random.Range(0, uncommons.Count)
            ];
        }

        return rares[
            Random.Range(0, rares.Count)
        ];
    }

    private void SelectReward(CardView cardView)
    {
        if (!rewardActive)
            return;

        RunManager.Instance.AddCard(cardView.Card);

        CloseRewards();
        ContinueRun();
    }

    private void SkipReward()
    {
        if (!rewardActive)
            return;

        Debug.Log("Card reward skipped.");

        CloseRewards();
        ContinueRun();
    }

    private void ContinueRun()
    {
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    private void CloseRewards()
    {
        rewardActive = false;

        ClearRewards();

        rewardPanel.SetActive(false);
    }

    private void ClearRewards()
    {
        foreach (CardView cardView in spawnedCards)
        {
            Destroy(cardView.gameObject);
        }

        spawnedCards.Clear();
    }
}