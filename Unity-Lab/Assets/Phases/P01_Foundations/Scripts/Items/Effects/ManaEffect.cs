using UnityEngine;

[CreateAssetMenu(menuName = "Inventory/Effect/Mana")]
public class ManaEffect : ItemEffect
{

    [Header("Mana Potion Data")]

    [SerializeField]
    [Min(1)]
    private int _manaAmount;

    public override void Apply(PlayerStats user) => user.mana += _manaAmount;
}