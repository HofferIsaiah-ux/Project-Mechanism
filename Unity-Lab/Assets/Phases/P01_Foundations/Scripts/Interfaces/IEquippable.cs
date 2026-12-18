using UnityEngine;

public enum EquipSlots
{
    Weapon,
    Charm
}

public interface IEquippable
{
    public EquipSlots EquipSlot { get; }           // Gets the type of item

    void OnEquipped(PlayerStats user);           // Equip the item given 

    void OnUnEquipped(PlayerStats user);         // Unequip item 
}