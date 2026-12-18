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

    private void Awake()
    {
        // Add active to cooldown as cooldown starts at start of Equipment.StartAbilityRoutine
        Cooldown += ActiveDuration;
    }

    public void Equip(PlayerStats user)
    {
        bool isEquipped = user.Equipment.Equip(this);

        // If successful equip - apply passive effect 
        if (isEquipped) PassiveEffect.Apply(user);
    }

    public void UnEquip(PlayerStats user)
    {
        if (!user.Equipment.ValidEquipment.ContainsKey(EquipSlot)) return;

        user.Equipment.UnEquip(EquipSlot);

        Debug.Log("Removing Effects");

        PassiveEffect.Remove(user);             // Stop passive 
        user.Equipment.StopRoutine(this);       // Stop active 
    }
    public void Use(PlayerStats user)
    {
        // Check if charm is actually equipped 
        if (!user.Equipment.ValidEquipment.TryGetValue(EquipSlot, out IEquippable equippable)
            || !ReferenceEquals(equippable, this))

            return;

        user.Equipment.UseCharm(this);
    }
}