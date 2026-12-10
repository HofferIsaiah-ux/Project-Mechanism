using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [SerializeField]
    public int playerHealth = 50;

    [SerializeField]
    public int mana = 50;

    // Stats 
    [SerializeField]
    public int playerTotalDefense = 0;

    // Inventory Slots - for now
    public Charm charmSlot;

    public IEquippable equipSlot;
    public Item[] inventorySlots = new Item[3];

}