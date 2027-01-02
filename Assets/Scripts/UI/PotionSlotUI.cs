using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class PotionSlotUI : MonoBehaviour
{
    [SerializeField] private Image potionIcon;

    private Button button;

    public PotionData Potion { get; private set; }

    public int SlotIndex { get; private set; }

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    public void Initialize(int slotIndex)
    {
        SlotIndex = slotIndex;
    }

    public void SetPotion(PotionData potion)
    {
        Potion = potion;

        potionIcon.sprite = potion != null
            ? potion.icon
            : null;

        potionIcon.enabled = potion != null;

        button.interactable = potion != null;
    }
}