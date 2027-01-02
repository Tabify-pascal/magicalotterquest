using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class TreasureChestUI : MonoBehaviour
{
    [Header("Chest")]
    [SerializeField] private Button chestButton;
    [SerializeField] private Image chestImage;
    [SerializeField] private Sprite[] chestFrames;

    [Header("Magic")]
    [SerializeField] private Image magicImage;
    [SerializeField] private Sprite[] magicFrames;

    [Header("Relic")]
    [SerializeField] private Image relicImage;

    [Header("Animation Settings")]
    [SerializeField] private float chestFrameTime = 0.09f;
    [SerializeField] private float magicFrameTime = 0.08f;
    [SerializeField] private float riseDuration = 0.65f;
    [SerializeField] private float riseDistance = 180f;

    [Header("Floating Settings")]
    [SerializeField] private float floatHeight = 5f;
    [SerializeField] private float floatSpeed = 2.5f;

    private Vector2 relicStartPosition;
    private Vector2 relicEndPosition;

    private bool opened;
    private bool floating;

    public event Action OnChestOpened;

    private void Awake()
    {
        relicStartPosition =
            relicImage.rectTransform.anchoredPosition;

        relicEndPosition =
            relicStartPosition + Vector2.up * riseDistance;

        chestButton.onClick.AddListener(OpenChest);

        if (chestFrames.Length > 0)
            chestImage.sprite = chestFrames[0];

        magicImage.gameObject.SetActive(false);
        relicImage.gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        if (chestButton != null)
            chestButton.onClick.RemoveListener(OpenChest);
    }

    public void SetReward(Sprite rewardSprite)
    {
        relicImage.sprite = rewardSprite;
    }

    private void OpenChest()
    {
        if (opened)
            return;

        if (relicImage.sprite == null)
        {
            Debug.LogWarning("No treasure reward configured.");
            return;
        }

        opened = true;

        chestButton.interactable = false;

        StartCoroutine(OpenSequence());
    }

    private IEnumerator OpenSequence()
    {
        for (int i = 0; i < chestFrames.Length; i++)
        {
            chestImage.sprite = chestFrames[i];

            if (i == 3)
            {
                StartCoroutine(PlayMagic());
            }

            yield return new WaitForSeconds(chestFrameTime);
        }

        yield return RiseRelic();

        floating = true;

        OnChestOpened?.Invoke();
    }

    private IEnumerator PlayMagic()
    {
        magicImage.gameObject.SetActive(true);

        foreach (Sprite frame in magicFrames)
        {
            magicImage.sprite = frame;

            yield return new WaitForSeconds(magicFrameTime);
        }

        magicImage.gameObject.SetActive(false);
    }

    private IEnumerator RiseRelic()
    {
        relicImage.rectTransform.anchoredPosition =
            relicStartPosition;

        relicImage.transform.localScale = Vector3.zero;

        relicImage.gameObject.SetActive(true);

        float elapsed = 0f;

        while (elapsed < riseDuration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(
                elapsed / riseDuration
            );

            float eased = 1f - Mathf.Pow(
                1f - progress,
                3f
            );

            relicImage.rectTransform.anchoredPosition =
                Vector2.Lerp(
                    relicStartPosition,
                    relicEndPosition,
                    eased
                );

            relicImage.transform.localScale =
                Vector3.one * eased;

            yield return null;
        }

        relicImage.rectTransform.anchoredPosition =
            relicEndPosition;

        relicImage.transform.localScale = Vector3.one;
    }

    private void Update()
    {
        if (!floating)
            return;

        float offset =
            Mathf.Sin(Time.time * floatSpeed) * floatHeight;

        relicImage.rectTransform.anchoredPosition =
            relicEndPosition + Vector2.up * offset;
    }

    public void HideReward()
    {
        floating = false;

        relicImage.gameObject.SetActive(false);

        magicImage.gameObject.SetActive(false);
    }
}