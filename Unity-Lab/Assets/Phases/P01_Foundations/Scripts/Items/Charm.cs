using UnityEngine;

[CreateAssetMenu(menuName = "Inventory/Item/Charm")]
public class Charm : Item, IEquippable, IUsable
{
    public EquipSlots EquipSlot { get; private set; } = EquipSlots.Weapon;

    [Header("Charm Data")]

    [SerializeField]
    private ReversibleEffect _passiveEffect;

    [SerializeField]
    private ReversibleEffect _activeEffect;

    // Should player just have its own equip functions? user.EquipCharm(this)
    public void Equip(PlayerStats user)
    {
        user.Equipment.Equip(this);
        _passiveEffect.Apply(user);
    }

    public void UnEquip(PlayerStats user)
    {
        user.Equipment.UnEquip(EquipSlot);

        _passiveEffect.Remove(user);
        _activeEffect.Remove(user);     // TODO: Will be moved into Equipment/where timer lives 
    }

    public void Use(PlayerStats user) => _activeEffect.Apply(user);
}