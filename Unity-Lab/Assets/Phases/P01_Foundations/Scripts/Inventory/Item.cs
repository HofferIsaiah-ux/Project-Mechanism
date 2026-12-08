using UnityEngine;

[CreateAssetMenu(fileName = "Item", menuName = "Inventory/Item")]
public abstract class Item : ScriptableObject
{
    public new string name;         // Name of the item 
    public Sprite icon;          // Item's image in inventory 

    public int maxStack;        // How many of the item can fit on one inventory slot 
    public float sellPrice;     // How much the item sells for

}
