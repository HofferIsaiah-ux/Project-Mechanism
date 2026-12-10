using UnityEngine;

[CreateAssetMenu(menuName = "Inventory/Item/Sword")]
public class Sword : Item, IEquippable, IDurable
{
    [Header("Sword Data")]

    [SerializeField]
    private int _durability; // TODO: Will be moved in Week 3 

    public void LoseDurability(PlayerStats user) => _durability -= 1;

    public void Equip(PlayerStats user) => user.equipSlot = this;

    public void UnEquip(PlayerStats user) => user.equipSlot = null;
}