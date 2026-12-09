using UnityEditor;
using UnityEngine;
using UnityEngine.SocialPlatforms;

public class ItemTest : MonoBehaviour
{
    [SerializeField]
    private PlayerStats _player; 
    [SerializeField] 
    private Item[]      _items; 

    [ContextMenu("Use / Equip all")]
    private void Run()
    {
        foreach (var item in _items)
        {
            if (item is IUsable u)     u.Use(_player);
            if (item is IEquippable e) e.Equip(_player); 
        }
    }
}