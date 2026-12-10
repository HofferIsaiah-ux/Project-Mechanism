using UnityEngine; 

public interface IEquippable 
{
    void Equip(PlayerStats user);          // Equip the item given 

    void UnEquip(PlayerStats user);         // Unequip item 
}