using UnityEngine;

public abstract class ReversibleEffect : ItemEffect
{
    // Called by Charm.Unequip and // TODO: Add Active end call 
    public abstract void Remove(PlayerStats user);
}