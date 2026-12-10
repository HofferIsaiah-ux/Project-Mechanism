using UnityEngine;

[CreateAssetMenu(menuName = "Inventory/Item/Charm")]
public class Charm : Item, IEquippable, IUsable
{

    [Header("Charm Data")]

    [SerializeField]
    private AddItemEffect _effect;

    // Should player just have its own equip functions? user.EquipCharm(this)
    public void Equip(PlayerStats user)
    {
        user.charmSlot = this;
        _effect.AddEffect(user);
    }

    public void UnEquip(PlayerStats user)
    {
        user.charmSlot = null;
        _effect.RemoveEffect(user);
    }

    public void Use(PlayerStats user) => _effect.ActiveEffect(user);
}