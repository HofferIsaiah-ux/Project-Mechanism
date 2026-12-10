using System.ComponentModel.Design;
using UnityEngine;

[CreateAssetMenu(menuName = "Inventory/Item/Charm")]
public class Charm : Item, IEquippable, IUsable
{
    public EquipSlots EquipSlot { get; private set; } = EquipSlots.Charm;
    public float Cooldown { get; private set; }


    [Header("Charm Data")]

    [field: SerializeField]
    public ReversibleEffect PassiveEffect { get; private set; }

    [field: SerializeField]
    public ReversibleEffect ActiveEffect { get; private set; }

    [field: SerializeField]
    public float ActiveDuration { get; private set; }               // How long the active effect last for

    // Should player just have its own equip functions? user.EquipCharm(this)+
    public void Equip(PlayerStats user)
    {
        user.Equipment.Equip(this);
        PassiveEffect.Apply(user);
    }

    public void UnEquip(PlayerStats user)
    {
        user.Equipment.UnEquip(EquipSlot);

        PassiveEffect.Remove(user);
    }
    public void Use(PlayerStats user)
    {

        if (user.Equipment.IsOnCooldown(this)) return;
        else user.Equipment.UseCharm(this);
    }
}