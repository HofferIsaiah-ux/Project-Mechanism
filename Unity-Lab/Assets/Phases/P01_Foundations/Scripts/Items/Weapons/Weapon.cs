using UnityEngine; 

public abstract class Weapon : Item, IDurable, IEquippable 
{
    [Header("Weapon Data")]

    [SerializeField] [Min(1)]
    private     int _damage;

    // TODO: Move to actual sword object? 
    protected   int durability;

    public abstract void LoseDurability (PlayerStats user); 

    public abstract void Equip          (PlayerStats user); 
}