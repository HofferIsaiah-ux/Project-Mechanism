using UnityEngine;

public enum EquipSlots
{
    Weapon,
    Charm
}

public interface IEquippable
{
    public EquipSlots EquipSlot { get; }           // Gets the type of item

    void Equip(PlayerStats user);           // Equip the item given 

    void UnEquip(PlayerStats user);         // Unequip item 
}