using UnityEngine;

[CreateAssetMenu(menuName = "Inventory/Effect/Defense")]
public class DefenseREffect : ReversibleEffect
{
    [Header("Defense Charm Data")]

    [SerializeField]
    [Min(1)]
    private int _defenseAmount;             // Amount of defense to add

    public override void Apply(PlayerStats user) => user.playerTotalDefense += _defenseAmount;

    public override void Remove(PlayerStats user) => user.playerTotalDefense -= _defenseAmount;

}