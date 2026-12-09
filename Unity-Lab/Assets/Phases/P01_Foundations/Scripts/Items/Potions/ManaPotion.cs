using UnityEngine;

// Class for mana potions 

[CreateAssetMenu(menuName = "Inventory/Potion/Mana")]

public class ManaPotion : Potion
{
    public override void Use(PlayerStats user) => user.mana += amount;
}