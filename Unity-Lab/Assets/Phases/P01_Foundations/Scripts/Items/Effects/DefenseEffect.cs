using UnityEngine;

[CreateAssetMenu(menuName = "Inventory/Effect/Defense")]
public class DefenseEffect : ItemEffect
{
    [Header("Defense Data")]

    [SerializeField]
    [Min(1)]
    private int _defenseAmount;             // Amount of defense to add

    [SerializeField]
    [Min(1)]
    private int _activeDefenseMultiplier;   // Simple multiplier  

    public override void Apply(PlayerStats user) => user.playerTotalDefense += _defenseAmount;

    public override void Remove(PlayerStats user) => user.playerTotalDefense -= _defenseAmount;

}