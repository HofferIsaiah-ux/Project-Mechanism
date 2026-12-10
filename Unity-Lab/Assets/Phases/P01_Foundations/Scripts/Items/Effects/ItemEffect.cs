using UnityEngine;

public abstract class ItemEffect : ScriptableObject, IItemEffect
{

    // Called by Potion.Use, Charm.Equip, and Charm.Use (Active) 
    public abstract void Apply(PlayerStats user);

    // Called by Charm.Unequip and // TODO: Add Active end call 
    public abstract void Remove(PlayerStats user);

}