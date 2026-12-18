using System.Linq;
using UnityEngine;

public class ItemTest : MonoBehaviour
{
    [SerializeField]
    private GameObject _player;

    [SerializeField]
    private Inventory _inventory;

    [ContextMenu("Use / Equip all")]
    private void Equip()
    {
        PlayerStats stats = _player.GetComponent<PlayerStats>();
        Equipment equipment = stats.Equipment;

        foreach (var item in _inventory.inventoryList.ToList())
        {
            if (item is IEquippable e) equipment.Equip(e);
        }
    }

    [ContextMenu("Use / Unequip all")]
    private void UnEquip()
    {
        PlayerStats stats = _player.GetComponent<PlayerStats>();
        Equipment equipment = stats.Equipment;

        foreach (var item in equipment.Slots.Values.ToList())
        {
            if (item is IEquippable equippable) equipment.UnEquip(equippable.EquipSlot);
        }
    }

    [ContextMenu("Use / Use all")]
    private void Use()
    {
        PlayerStats stats = _player.GetComponent<PlayerStats>();
        Equipment equipment = stats.Equipment;

        foreach (var item in equipment.Slots.Values.ToList())
        {
            if (item is IUsable u)
                if (u is IEquippable e) equipment.Use(e.EquipSlot); //u.Use(_player.GetComponent<PlayerStats>());
        }
    }


}