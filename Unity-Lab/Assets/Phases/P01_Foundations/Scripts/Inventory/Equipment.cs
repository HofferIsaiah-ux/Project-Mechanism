using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Equipment : MonoBehaviour
{
    [SerializeField]
    private Dictionary<EquipSlots, IEquippable> _validEquipment = new Dictionary<EquipSlots, IEquippable>();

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
}