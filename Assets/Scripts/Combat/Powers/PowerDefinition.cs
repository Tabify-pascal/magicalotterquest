using UnityEngine;

[CreateAssetMenu(
    fileName = "NewPower",
    menuName = "MagicalOtterQuest/Power"
)]
public class PowerDefinition : ScriptableObject
{
    public PowerType powerType;
    public string displayName;
    public Sprite icon;

    [TextArea]
    public string description;
}