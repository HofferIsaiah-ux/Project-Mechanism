using UnityEngine; 

[CreateAssetMenu(menuName = "Inventory/Charm/Defense")]

public class DefenseCharm : Charm
{
    [Header("Defense Charm")]
    [SerializeField] [Min(1)]
    private int _defense = 1;

    public override void Equip  (PlayerStats user)  => user.charmSlot = this;   

    public override void Use    (PlayerStats user)  => user.defense += _defense * strength; 
}