// Class for healing potions 

using UnityEngine;

[CreateAssetMenu(menuName = "Inventory/Potion/Healing")]
public class HealingPotion : Potion
{
    public override void Use(PlayerStats user) => user.playerHealth += amount;
}