using System;
using UnityEngine;

[Serializable]
public class CardFrameDefinition
{
    public CardColor color;
    public Sprite normalFrame;
    public Sprite upgradedFrame;

    public Sprite GetFrame(bool isUpgraded)
    {
        return isUpgraded
            ? upgradedFrame
            : normalFrame;
    }
}