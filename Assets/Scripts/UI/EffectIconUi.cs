using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EffectIconUI : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text stackText;

    public void Initialize(Sprite icon, int stacks)
    {
        iconImage.sprite = icon;

        SetStacks(stacks);
    }

    public void SetStacks(int stacks)
    {
        stackText.text = stacks.ToString();
    }
}