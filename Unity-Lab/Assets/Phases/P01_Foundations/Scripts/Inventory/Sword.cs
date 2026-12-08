using UnityEngine; 

public class Sword : Item, IDurable, IEquippable
{
    public void LoseDurability()
    {
        Debug.Log("This item lost durability"); 
    }

    public void Equip()
    {
        Debug.Log("This item was equipped"); 
    }
}