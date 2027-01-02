using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class RelicIconUI : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler
{
    [Header("References")]
    [SerializeField] private Image icon;
    [SerializeField] private GameObject activeFrame;
    [SerializeField] private GameObject hoverFrame;
    [SerializeField] private TMP_Text counterText;

    [Header("Appearance")]
    [SerializeField] private Color normalColor = Color.white;

    [SerializeField]
    private Color usedColor =
        new Color32(100, 100, 100, 255);

    [Header("Trigger Animation")]
    [SerializeField] private float pulseDuration = 0.35f;
    [SerializeField] private float pulseScale = 1.35f;

    private Coroutine pulseRoutine;
    private Vector3 originalScale;

    private Button button;
    private RelicInstance relic;

    private Action<RelicInstance> onClicked;

    public RelicInstance Relic => relic;

    private void Awake()
    {
        button = GetComponent<Button>();

        button.onClick.AddListener(HandleClick);

        hoverFrame.SetActive(false);

        originalScale = icon.transform.localScale;
    }

    public void Initialize(
    RelicInstance instance,
    Action<RelicInstance> callback)
    {
        if (relic != null)
        {
            relic.OnChanged -= Refresh;
            relic.OnTriggered -= PlayPulse;
        }

        relic = instance;
        onClicked = callback;

        relic.OnChanged += Refresh;
        relic.OnTriggered += PlayPulse;

        icon.sprite = relic.Data.icon;

        Refresh();
    }

    private void Refresh()
    {
        if (relic == null)
            return;

        bool canUse = relic.CanUse();
        bool available = relic.IsAvailable && canUse;

        activeFrame.SetActive(available);

        icon.color = canUse
            ? normalColor
            : usedColor;

        bool showCounter =
            relic.Data.usage == RelicUsage.LimitedPerRun;

        counterText.gameObject.SetActive(showCounter);

        if (showCounter)
        {
            counterText.text =
                relic.RemainingUses.ToString();
        }
    }

    private void HandleClick()
    {
        if (relic == null ||
            !relic.IsAvailable ||
            !relic.CanUse())
            return;

        onClicked?.Invoke(relic);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (relic == null)
            return;

        hoverFrame.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        hoverFrame.SetActive(false);
    }

    private void OnDisable()
    {
        hoverFrame.SetActive(false);

        if (pulseRoutine != null)
        {
            StopCoroutine(pulseRoutine);
            pulseRoutine = null;
        }

        icon.transform.localScale = originalScale;
    }

    private void OnDestroy()
    {
        if (relic != null)
        {
            relic.OnChanged -= Refresh;
            relic.OnTriggered -= PlayPulse;
        }

        if (button != null)
            button.onClick.RemoveListener(HandleClick);
    }

    private void PlayPulse()
    {
        if (!isActiveAndEnabled)
            return;

        if (pulseRoutine != null)
        {
            StopCoroutine(pulseRoutine);
        }

        pulseRoutine = StartCoroutine(Pulse());
    }

    private IEnumerator Pulse()
    {
        float elapsed = 0f;

        while (elapsed < pulseDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(
                elapsed / pulseDuration
            );

            float pulse = Mathf.Sin(progress * Mathf.PI);

            float scale = Mathf.Lerp(
                1f,
                pulseScale,
                pulse
            );

            icon.transform.localScale = originalScale * scale;

            yield return null;
        }

        icon.transform.localScale = originalScale;

        pulseRoutine = null;
    }
}