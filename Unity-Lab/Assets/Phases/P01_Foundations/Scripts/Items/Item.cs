using UnityEngine;

public abstract class Item : ScriptableObject
{
    [Header("Universal Item Data")]
    private string  _displayName;   // Name of the item 
    private Sprite  _icon;          // Item's image in inventory 

    [Min(1)]
    private int     _maxStack = 1;      // How many of the item can fit on one inventory slot 
    
    [Min(-1)]
    private float   _sellPrice;     // How much the item sells for (-1 means Cannot sell)

}
