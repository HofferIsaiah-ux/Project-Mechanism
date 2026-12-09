using UnityEngine; 

public abstract class Charm : Item , IEquippable, IUsable
{
    
    [Header("Charm Data")]

    [SerializeField] [Min(1)]
    protected int strength; 

    // Should player just have its own equip functions? user.EquipCharm(this)
    public abstract void Equip  (PlayerStats user); 

    public abstract void Use    (PlayerStats user); 
}