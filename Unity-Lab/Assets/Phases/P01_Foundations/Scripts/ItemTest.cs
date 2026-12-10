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
            if (item is IUsable u) u.Use(_player.GetComponent<PlayerStats>());
            if (item is IEquippable e) e.Equip(_player.GetComponent<PlayerStats>());
        }

        foreach (var (key, item) in _player.GetComponent<PlayerStats>().Equipment.ValidEquipment)
        {
            Debug.Log($"{item} was added to {key} slot");
        }
    }

    [ContextMenu("Use / Unequip all")]
    private void UnEquip()
    {
        foreach (var item in _items)
        {
            if (item is IEquippable e) e.UnEquip(_player.GetComponent<PlayerStats>());
        }

        foreach (var (key, item) in _player.GetComponent<PlayerStats>().Equipment.ValidEquipment)
        {
            Debug.Log($"{item} was  removed from {key} slot");
        }
    }
}