using UnityEngine;

[CreateAssetMenu(menuName = "Inventory/Effect/Mana")]
public class ManaRestoreEffect : ItemEffect
{

    [Header("Mana Data")]

    [SerializeField]
    [Min(1)]
    private int _manaAmount;

    public override void Apply(PlayerStats user) => user.mana += _manaAmount;

    public override void Remove(PlayerStats user) { }
}