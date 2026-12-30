using UnityEngine;

[CreateAssetMenu(
    fileName = "NewStatusEffect",
    menuName = "MagicalOtterQuest/Status Effect"
)]
public class StatusEffectDefinition : ScriptableObject
{
    [Header("Identity")]
    public StatusEffectType effectType;

    public string effectName;
    public Sprite icon;

    [Header("Description")]
    [TextArea]
    public string description;

    [Header("Category")]
    public bool isDebuff;
}