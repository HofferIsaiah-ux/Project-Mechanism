using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Equipment : MonoBehaviour
{
    // Player Stats 
    private PlayerStats _stats;

    // Inventory
    private Inventory _inventory;

    // Equipped Items 
    private Dictionary<EquipSlots, IEquippable> _slots = new();
    public IReadOnlyDictionary<EquipSlots, IEquippable> Slots => _slots;

    // Cooldowns 
    private Dictionary<IUsable, float> _itemCooldowns = new();
    public IReadOnlyDictionary<IUsable, float> ItemCooldowns => _itemCooldowns;

    // Coroutines 
    private Dictionary<IUsable, IEnumerator> _activeRoutines = new();
    public IReadOnlyDictionary<IUsable, IEnumerator> ActiveRoutines => _activeRoutines;

    private void Awake()
    {
        _stats = GetComponent<PlayerStats>();

        _inventory = GetComponent<Inventory>();
    }

    // Equip item; Only equips items in inventory 
    public void Equip(IEquippable equippable)
    {
        if (equippable is Item item)
        {
            bool itemExists = _inventory.Remove(item);          // Remove item from inventory 

            if (!itemExists) return;                             // New item is not in inventory; do not equip it
        }

        if (Slots.ContainsKey(equippable.EquipSlot))
            UnEquip(equippable.EquipSlot);                      // Remove item from equip slot

        _slots[equippable.EquipSlot] = equippable;              // Add item to slot 

        equippable.OnEquipped(_stats);                          // Let IEquippable.OnEquipped handle Item specific removal 
    }

    public void UnEquip(EquipSlots slot)
    {
        if (!_slots.Remove(slot, out var equippable)) return;   // If there is not item in [slot], leave 

        if (equippable is IUsable usable) StopRoutine(usable);

        equippable.OnUnEquipped(_stats);                        // Let IEquippable handle Item specific removal

        if (equippable is Item item)
            _inventory.Add(item);                               // Add item back to inventory 
    }

    public void Use(EquipSlots slot)
    {
        // Make sure this item is equipped 
        if (!_slots.TryGetValue(slot, out IEquippable equippable))
            return;

        // Call this slots IUsable.OnUse
        if (equippable is IUsable usable)
            usable.OnUse(_stats);
    }

    public void UseCharm(Charm charm)
    {
        if (!IsOnCooldown(charm))
        {
            IEnumerator routine = StartAbilityRoutine(charm);
            _activeRoutines[charm] = routine;

            StartCoroutine(routine);
        }
    }



    # region Cooldowns 

    // TODO: Change to not be Charm specific; need it to be for Total Cooldown
    private void StartCooldown(Charm usable)
    {
        _itemCooldowns[usable] = Time.time;
    }

    private bool IsOnCooldown(Charm usable)
    {

        if (!ItemCooldowns.TryGetValue(usable, out float time))
        {
            return false;
        }

        return Time.time <= time + usable.TotalCooldown;
    }
    #endregion 

    #region Coroutines 

    // TODO: Should also work for any IUsable/ Anything with cooldown? 
    private IEnumerator StartAbilityRoutine(Charm charm)
    {
        try
        {
            StartCooldown(charm);

            charm.ActiveEffect.Apply(GetComponent<PlayerStats>());

            yield return new WaitForSeconds(charm.ActiveDuration);
        }
        finally
        {
            charm.ActiveEffect.Remove(GetComponent<PlayerStats>());
        }
    }

    // TODO: Should work with any IUsable 
    // Stops Routines; Used for IUsable components 
    public void StopRoutine(IUsable usable)
    {
        // Make sure a routine is active/exists on this IUsable  
        if (ActiveRoutines.TryGetValue(usable, out IEnumerator routine) && routine != null)
        {
            StopCoroutine(routine);

            _activeRoutines.Remove(usable);

            // Make sure Try/Catch block in StartAbilityRoutine runs
            (routine as System.IDisposable)?.Dispose();
        }
    }
    #endregion
}