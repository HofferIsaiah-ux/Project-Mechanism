using UnityEngine;

[CreateAssetMenu(menuName = "Inventory/Item/Charm")]
public class Charm : Item, IEquippable, IUsable
{
    [Header("Charm Data")]

    [SerializeField]
    private ItemEffect _passiveEffect;

    [SerializeField]
    private ItemEffect _activeEffect;

    // Should player just have its own equip functions? user.EquipCharm(this)
    public void Equip(PlayerStats user)
    {
        user.charmSlot = this;
        _passiveEffect.Apply(user);
    }

    public void UnEquip(PlayerStats user)
    {
        user.charmSlot = null;
        _passiveEffect.Remove(user);
        _activeEffect.Remove(user);     // TODO: Will be moved into Equipment/where timer lives 
    }

    public void Use(PlayerStats user) => _activeEffect.Apply(user);
}