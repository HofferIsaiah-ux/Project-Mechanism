using UnityEngine;

public abstract class AddItemEffect : ScriptableObject
{

    // To be used for simple value additions 
    // Most used by potions
    public abstract void AddEffect(PlayerStats user);

    // Should be used if effect changes over time 
    // Should be used on charm 
    public abstract void PassiveEffect(PlayerStats user);

    // TODO: Will include cooldown eventually 
    // Should be used for temporary added effects
    // Called from Charm.Use 
    public abstract void ActiveEffect(PlayerStats user);

    // Used to remove Active or Passive effect
    // Passive ends if it is an equippable item and was taken off 
    // Active ends at the end of cooldown <- // TODO: To be added 
    // Both active and passive effects just call effect.RemoveEffect 
    // Called from Charm.Unequip
    public abstract void RemoveEffect(PlayerStats user);

}