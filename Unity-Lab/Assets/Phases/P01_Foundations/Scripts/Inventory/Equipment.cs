using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Equipment : MonoBehaviour
{
    // Equipped Items 
    private Dictionary<EquipSlots, IEquippable> _validEquipment = new();
    public IReadOnlyDictionary<EquipSlots, IEquippable> ValidEquipment => _validEquipment;

    // Cooldowns 
    private Dictionary<IUsable, float> _itemCooldowns = new();
    public IReadOnlyDictionary<IUsable, float> ItemCooldowns => _itemCooldowns;

    // Coroutines 
    private Dictionary<IUsable, IEnumerator> _activeRoutines = new();
    public IReadOnlyDictionary<IUsable, IEnumerator> ActiveRoutines => _activeRoutines;

    public void Equip(IEquippable item)
    {
        if (!_validEquipment.ContainsKey(item.EquipSlot))
        {
            _validEquipment.Add(item.EquipSlot, item);

            if (item is IUsable use) _itemCooldowns[use] = Mathf.NegativeInfinity;

            return;
        }
        else
        {
            // TODO: Add item back to inventory
        }
    }

    public void UnEquip(EquipSlots slot)
    {
        if (ValidEquipment.ContainsKey(slot))
        {
            _validEquipment.Remove(slot);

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

    public void StopRoutine(Charm charm)
    {
        if (ActiveRoutines.TryGetValue(charm, out IEnumerator routine) && routine != null)
        {
            StopCoroutine(routine);

            _activeRoutines.Remove(charm);

            (routine as System.IDisposable)?.Dispose();
        }
    }
    #endregion
}