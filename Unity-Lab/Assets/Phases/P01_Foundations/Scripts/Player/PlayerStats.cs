using NUnit.Framework;
using UnityEngine; 

[CreateAssetMenu(menuName = "Player/PlayerStats")]
public class PlayerStats : ScriptableObject
{
    public int      playerHealth   = 50;
    public int      mana           = 50; 

    // Stats 
    public int      defense        = 0; 

    // Inventory Slots - for now
    public Charm    charmSlot;
    public Sword    weaponSlot; 
    public Item[]   inventorySlots  = new Item[3];

}