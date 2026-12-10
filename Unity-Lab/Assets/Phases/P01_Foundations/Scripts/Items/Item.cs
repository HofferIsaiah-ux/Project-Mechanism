using UnityEngine;

public abstract class Item : ScriptableObject
{
    [Header("Universal Item Data")]
    [field: SerializeField]
    public string DisplayName { get; private set; }       // Name of the item 

    [field: SerializeField]
    public Sprite Icon { get; private set; }       // Item's image in inventory 

    [field: SerializeField]
    [Min(1)]
    public int MaxStack { get; private set; } = 1;  // How many of the item can fit on one inventory slot 

    [field: SerializeField]
    [Min(-1)]
    public float SellPrice { get; private set; }       // How much the item sells for (-1 means Cannot sell)

}
