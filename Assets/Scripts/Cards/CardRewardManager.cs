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
            if (card != null && !availableCards.Contains(card))
                availableCards.Add(card);
        }

        int count = Mathf.Min(rewardCount, availableCards.Count);

        rewardActive = true;
        rewardPanel.SetActive(true);

        for (int i = 0; i < count; i++)
        {
            int index = Random.Range(0, availableCards.Count);

            CardData cardData = availableCards[index];
            availableCards.RemoveAt(index);

            CardInstance card = new CardInstance(cardData);

            CardView cardView = Instantiate(
                cardPrefab,
                rewardCardContainer
            );

            cardView.SetCard(card);

            cardView.GetComponent<CardInteraction>()
                .Initialize(SelectReward);

            spawnedCards.Add(cardView);
        }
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