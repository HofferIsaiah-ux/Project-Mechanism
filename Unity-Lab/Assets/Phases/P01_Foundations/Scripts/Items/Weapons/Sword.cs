using UnityEngine; 

[CreateAssetMenu(menuName = "Inventory/Sword")]
public class Sword : Weapon
{   
    public override void LoseDurability(PlayerStats user)   => durability -= 1; 

    public override void Equip(PlayerStats user)            => user.weaponSlot = this; 
}