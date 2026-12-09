using UnityEngine; 

public abstract class Potion : Item, IUsable
{
    [Header("Potion Data")] 
    [SerializeField] [Min(1)]
    protected int amount;

    // TODO: Somehow add to inventory

    public abstract void Use(PlayerStats user); 
    
}