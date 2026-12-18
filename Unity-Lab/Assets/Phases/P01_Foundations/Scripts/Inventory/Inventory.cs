using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    // TODO: Better data type to use? 
    [SerializeField]
    public List<Item> inventoryList = new();

}