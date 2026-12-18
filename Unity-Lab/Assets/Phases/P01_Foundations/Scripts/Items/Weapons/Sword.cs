using UnityEngine;

[CreateAssetMenu(menuName = "Inventory/Item/Sword")]
public class Sword : Item, IEquippable, IDurable
{
    public EquipSlots EquipSlot { get; private set; } = EquipSlots.Weapon;

    [Header("Sword Data")]

    [SerializeField]
    private int _durability; // TODO: Will be moved in Week 3 

    public void LoseDurability(PlayerStats user) => _durability -= 1;

    public void OnEquipped(PlayerStats user) { } // TODO: Will increase damage 

    public void OnUnEquipped(PlayerStats user) { } // TODO: Will decrease damage
}