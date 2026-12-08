using UnityEngine; 

public class Potion : Item, IUsable
{
    private PotionEffect _potion;

    private void Awake()
    {
        _potion = new PotionEffect(); 
    }

    public void Use()
    {
        
    }
    
}