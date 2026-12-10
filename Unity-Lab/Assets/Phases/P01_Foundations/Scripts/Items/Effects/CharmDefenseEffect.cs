using UnityEngine;

[CreateAssetMenu(menuName = "Inventory/Charm/Defense")]
public class CharmDefenseEffect : ItemEffect
{
    [Header("Active Defense Charm Data")]

    [SerializeField]
    [Min(1)]
    private int _addedDefense;

    public override void Apply(PlayerStats user) => user.playerTotalDefense += _addedDefense;

    public override void Remove(PlayerStats user) => user.playerTotalDefense -= _addedDefense;
}