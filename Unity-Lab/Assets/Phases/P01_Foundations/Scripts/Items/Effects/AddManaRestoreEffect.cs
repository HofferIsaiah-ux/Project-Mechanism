using UnityEngine;

[CreateAssetMenu(menuName = "Inventory/Effect/Mana")]
public class AddManaRestoreEffect : AddItemEffect
{

    [Header("Mana Data")]

    [SerializeField]
    [Min(1)]
    private int _manaAmount;

    public override void AddEffect(PlayerStats user) => user.mana += _manaAmount;

    public override void PassiveEffect(PlayerStats user) { }
    public override void ActiveEffect(PlayerStats user) { }

    public override void RemoveEffect(PlayerStats user) { }
}