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
        foreach (var item in _inventory.inventoryList.ToList())
        {
            if (item is IEquippable e) e.Equip(_player.GetComponent<PlayerStats>());
        }
    }

    [ContextMenu("Use / Unequip all")]
    private void UnEquip()
    {
        PlayerStats stats = _player.GetComponent<PlayerStats>();
        Equipment equipment = stats.Equipment;

        foreach (var item in equipment.ValidEquipment.Values.ToList())
        {
            if (item is IEquippable equippable) equippable.UnEquip(stats);
        }
    }

    [ContextMenu("Use / Use all")]
    private void Use()
    {
        PlayerStats stats = _player.GetComponent<PlayerStats>();
        Equipment equipment = stats.Equipment;

        foreach (var item in equipment.ValidEquipment.Values.ToList())
        {
            if (item is IUsable u) u.Use(_player.GetComponent<PlayerStats>());
        }
    }


}