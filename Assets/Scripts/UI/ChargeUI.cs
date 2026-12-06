using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChargeUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ChargeManager chargeManager;
    [SerializeField] private Button chargePrefab;
    [SerializeField] private Transform chargeContainer;
    [SerializeField] private CardTargetingController targetingController;

    private readonly List<Button> activeIcons = new();

    private void OnEnable()
    {
        chargeManager.OnChargesChanged += Refresh;

        Refresh(chargeManager.CurrentCharges);
    }

    private void OnDisable()
    {
        chargeManager.OnChargesChanged -= Refresh;
    }

    private void Refresh(int amount)
    {
        while (activeIcons.Count > amount)
        {
            int lastIndex = activeIcons.Count - 1;

            Button icon = activeIcons[lastIndex];

            activeIcons.RemoveAt(lastIndex);

            icon.gameObject.SetActive(false);
            Destroy(icon.gameObject);
        }

        while (activeIcons.Count < amount)
        {
            Button icon = Instantiate(
                chargePrefab,
                chargeContainer
            );

            RectTransform iconRect =
                icon.GetComponent<RectTransform>();

            icon.onClick.AddListener(() =>
            {
                targetingController.SelectCharge(iconRect);
            });

            activeIcons.Add(icon);
        }
    }
}