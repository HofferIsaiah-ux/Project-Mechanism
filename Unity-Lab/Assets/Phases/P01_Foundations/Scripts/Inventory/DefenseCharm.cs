using UnityEngine; 

public class DefenseCharm : Item, IEquippable, IUsable
{
    
    public void Equip()
    {
        Debug.Log("Charm was equipped!"); 
    }

    public void Use()
    {
        Debug.Log("Charm was used!"); 
    }
}