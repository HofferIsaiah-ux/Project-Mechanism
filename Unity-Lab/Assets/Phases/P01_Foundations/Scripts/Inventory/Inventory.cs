using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    // TODO: Better data type to use? 
    // TODO: Will change to private once ItemTest is gone
    [SerializeField]
    public List<Item> inventoryList = new();

    public void Add(Item item)
    {
        inventoryList.Add(item);
    }

    public void Remove(Item item)
    {
        inventoryList.Remove(item);
    }

}