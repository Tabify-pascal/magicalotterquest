using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BlockUI : MonoBehaviour
{
    [SerializeField] private Image shieldIcon;
    [SerializeField] private TMP_Text blockText;

    private Combatant combatant;

    private void Awake()
    {
        combatant = GetComponentInParent<Combatant>();
    }

    private void OnEnable()
    {
        combatant.OnBlockChanged += Refresh;
        Refresh(combatant.CurrentBlock);
    }

    private void Start()
    {
        Refresh(combatant.CurrentBlock);
    }

    private void OnDisable()
    {
        combatant.OnBlockChanged -= Refresh;
    }

    private void Refresh(int block)
    {
        bool hasBlock = block > 0;

        shieldIcon.enabled = hasBlock;
        blockText.enabled = hasBlock;

        blockText.text = block.ToString();
    }
}