using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PowerIconUI : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text stackText;

    public void Initialize(
        PowerDefinition definition,
        int stacks
    )
    {
        iconImage.sprite = definition.icon;

        SetStacks(stacks);
    }

    public void SetStacks(int stacks)
    {
        stackText.text = stacks.ToString();
    }
}