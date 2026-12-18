using System.ComponentModel.Design;
using UnityEngine;

[CreateAssetMenu(menuName = "Inventory/Item/Charm")]
public class Charm : Item, IEquippable, IUsable
{
    public EquipSlots EquipSlot { get; private set; } = EquipSlots.Charm;

    [Header("Charm Data")]

    [field: SerializeField]
    public ReversibleEffect PassiveEffect { get; private set; }

    [field: SerializeField]
    public ReversibleEffect ActiveEffect { get; private set; }

    [field: SerializeField]
    public float ActiveDuration { get; private set; }               // How long the active effect last for

    [field: SerializeField]
    public float Cooldown { get; private set; }

    public float TotalCooldown => Cooldown + ActiveDuration;

    public void OnEquipped(PlayerStats user) => PassiveEffect.Apply(user); // Apply passive effect 

    public void OnUnEquipped(PlayerStats user)
    {
        PassiveEffect.Remove(user);             // Stop passive 
        user.Equipment.StopRoutine(this);       // Stop active 
    }
    public void Use(PlayerStats user)
    {
        // Check if charm is actually equipped 
        if (!user.Equipment.Slots.TryGetValue(EquipSlot, out IEquippable equippable)
            || !ReferenceEquals(equippable, this))

            return;

        user.Equipment.UseCharm(this);
    }
}