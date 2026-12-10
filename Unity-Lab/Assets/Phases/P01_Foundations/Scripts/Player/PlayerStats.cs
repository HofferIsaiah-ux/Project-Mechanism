using NUnit.Framework;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [field: SerializeField]
    public int playerHealth = 50;

    [field: SerializeField]
    public int mana = 50;

    // Stats 
    [field: SerializeField]
    public int playerTotalDefense = 0;

    // Inventory Slots - for now
    public Charm charmSlot;

    public IEquippable equipSlot;
    public Item[] inventorySlots = new Item[3];

}