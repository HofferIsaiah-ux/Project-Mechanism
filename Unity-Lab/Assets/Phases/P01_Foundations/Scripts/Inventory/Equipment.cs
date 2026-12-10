using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms;
using UnityEngine.UIElements;

public class Equipment : MonoBehaviour
{
    [SerializeField]
    private Dictionary<EquipSlots, IEquippable> _validEquipment = new Dictionary<EquipSlots, IEquippable>();

    public IReadOnlyDictionary<EquipSlots, IEquippable> ValidEquipment => _validEquipment;

    // Cooldowns 
    private Dictionary<IUsable, float> _itemCooldowns = new();
    public IReadOnlyDictionary<IUsable, float> ItemCooldowns => _itemCooldowns;

    public void Equip(IEquippable item)
    {
        if (!_validEquipment.ContainsKey(item.EquipSlot))
        {
            _validEquipment.Add(item.EquipSlot, item);

            return;
        }
        else
        {
            // TODO: Add item back to inventory
        }
    }

    public void UnEquip(EquipSlots slot)
    {
        if (_validEquipment.ContainsKey(slot))
        {
            _validEquipment[slot] = null;

            return;
        }
    }

    public void UseCharm(Charm charm)
    {
        StartCoroutine(StartAbilityRoutine(charm));
    }



    # region Cooldowns 
    private void StartCooldown(IUsable usable)
    {
        _itemCooldowns[usable] = Time.time;
    }

    public bool IsOnCooldown(IUsable usable)
    {
        if (!_itemCooldowns.TryGetValue(usable, out float time))
        {
            return false;
        }

        return Time.time >= time + usable.Cooldown;
    }
    #endregion 

    #region Coroutines 

    private IEnumerator StartAbilityRoutine(Charm charm)
    {
        Debug.Log($"{charm} Called");

        charm.ActiveEffect.Apply(GetComponent<PlayerStats>());

        yield return new WaitForSeconds(charm.ActiveDuration);

        charm.ActiveEffect.Remove(GetComponent<PlayerStats>());
        StartCooldown(charm);
    }
    #endregion
}