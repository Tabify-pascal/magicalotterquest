using System;

public class RelicInstance
{
    public RelicData Data { get; }

    public int RemainingUses { get; private set; }

    public bool UsedThisTurn { get; private set; }
    public bool UsedThisCombat { get; private set; }
    public bool UsedThisRoom { get; private set; }

    public bool IsAvailable { get; private set; }

    public event Action OnChanged;
    public event Action OnTriggered;

    public RelicInstance(RelicData data)
    {
        Data = data;
        RemainingUses = data.maximumUses;
    }

    public bool CanUse()
    {
        return Data.usage switch
        {
            RelicUsage.OncePerTurn => !UsedThisTurn,
            RelicUsage.OncePerCombat => !UsedThisCombat,
            RelicUsage.OncePerRoom => !UsedThisRoom,
            RelicUsage.LimitedPerRun => RemainingUses > 0,
            _ => true
        };
    }

    public void SetAvailable(bool available)
    {
        if (IsAvailable == available)
            return;

        IsAvailable = available;

        OnChanged?.Invoke();
    }

    public bool TryConsume()
    {
        if (!IsAvailable || !CanUse())
            return false;

        UsedThisTurn = true;
        UsedThisCombat = true;
        UsedThisRoom = true;

        if (Data.usage == RelicUsage.LimitedPerRun)
        {
            RemainingUses--;
        }

        IsAvailable = false;

        OnChanged?.Invoke();

        return true;
    }

    public void ResetTurn()
    {
        UsedThisTurn = false;
        IsAvailable = false;

        OnChanged?.Invoke();
    }

    public void ResetCombat()
    {
        UsedThisTurn = false;
        UsedThisCombat = false;
        IsAvailable = false;

        OnChanged?.Invoke();
    }

    public void ResetRoom()
    {
        UsedThisRoom = false;
        IsAvailable = false;

        OnChanged?.Invoke();
    }

    public void NotifyTriggered()
    {
        OnTriggered?.Invoke();
    }
}