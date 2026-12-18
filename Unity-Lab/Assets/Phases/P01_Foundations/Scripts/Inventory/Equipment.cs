using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Equipment : MonoBehaviour
{
    // Inventory
    private Inventory _inventory;

    // Equipped Items 
    private Dictionary<EquipSlots, IEquippable> _validEquipment = new();
    public IReadOnlyDictionary<EquipSlots, IEquippable> ValidEquipment => _validEquipment;

    // Cooldowns 
    private Dictionary<IUsable, float> _itemCooldowns = new();
    public IReadOnlyDictionary<IUsable, float> ItemCooldowns => _itemCooldowns;

    // Coroutines 
    private Dictionary<IUsable, IEnumerator> _activeRoutines = new();
    public IReadOnlyDictionary<IUsable, IEnumerator> ActiveRoutines => _activeRoutines;

    private void Awake()
    {
        _inventory = GetComponent<Inventory>();
    }

    // Equip item; Returns true if successful equip 
    public bool Equip(IEquippable equippable)
    {
        if (!_validEquipment.ContainsKey(equippable.EquipSlot))
        {
            // Get Item type from IEquippable is an item, remove from inventory 
            if (equippable is Item validItem)
                if (_inventory.inventoryList.Contains(validItem)) _inventory.inventoryList.Remove(validItem);

            // Add item to equip slot 
            _validEquipment.Add(equippable.EquipSlot, equippable);

            // If item is usable, reset the cooldown // TODO: Cooldowns should not reset on equip/unequip 
            if (equippable is IUsable use) _itemCooldowns[use] = Mathf.NegativeInfinity;

            return true;
        }
        // Replace/Swap items 
        else
        {
            // Get current IEquippable in this equip slot
            if (ValidEquipment.TryGetValue(equippable.EquipSlot, out IEquippable currentEquippable))
            {
                currentEquippable.UnEquip(GetComponent<PlayerStats>());     // Let IEquippable.UnEquip handle removing current item 

                equippable.Equip(GetComponent<PlayerStats>());              // Let IEquippable.Equip handle adding new item 
                return false;                                               // Returned false so passive effect is only applied once 
            }
        }

        return false;
    }

    public void UnEquip(EquipSlots slot)
    {
        // Get IEquippable in this equip slot 
        if (ValidEquipment.TryGetValue(slot, out IEquippable equippable))
        {
            // Get item type 
            if (equippable is Item item)
                _inventory.inventoryList.Add(item);                    // Add removed item to inventory 

            _validEquipment.Remove(slot);                              // Remove equipped item

            return;
        }
    }

    public void UseCharm(Charm charm)
    {
        if (IsOnCooldown(charm))
        {
            IEnumerator routine = StartAbilityRoutine(charm);
            _activeRoutines[charm] = routine;

            StartCoroutine(routine);
        }
    }



    # region Cooldowns 
    private void StartCooldown(IUsable usable)
    {
        _itemCooldowns[usable] = Time.time;
    }

    private bool IsOnCooldown(IUsable usable)
    {

        if (!ItemCooldowns.TryGetValue(usable, out float time))
        {
            return false;
        }

        return Time.time >= time + usable.Cooldown;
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
    public void StopRoutine(Charm charm)
    {
        // Make sure a routine is active/exists on this IUsable  
        if (ActiveRoutines.TryGetValue(charm, out IEnumerator routine) && routine != null)
        {
            StopCoroutine(routine);

            _activeRoutines.Remove(charm);

            // Make sure Try/Catch block in StartAbilityRoutine runs
            (routine as System.IDisposable)?.Dispose();
        }
    }
    #endregion
}