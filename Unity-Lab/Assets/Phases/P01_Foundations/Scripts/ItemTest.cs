using System.Linq;
using Codice.CM.Common.Purge;
using UnityEngine;

public class ItemTest : MonoBehaviour
{
    [SerializeField]
    private GameObject _player;
    [SerializeField]
    private Item[] _items;

    [ContextMenu("Use / Equip all")]
    private void Equip()
    {
        foreach (var item in _items)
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
        foreach (var item in _items)
        {
            if (item is IUsable u) u.Use(_player.GetComponent<PlayerStats>());
        }
    }


}