using UnityEngine;

public abstract class ItemEffect : ScriptableObject
{

    // Called by Potion.Use, Charm.Equip, and Charm.Use (Active) 
    public abstract void Apply(PlayerStats user);

}