using UnityEngine;

[CreateAssetMenu(menuName = "Inventory/Effect/Healing")]
public class AddHealingEffect : AddItemEffect
{
    [Header("Healing Data")]

    [SerializeField]
    [Min(1)]
    private int _healAmount;

    public override void AddEffect(PlayerStats user) => user.playerHealth += _healAmount;

    public override void PassiveEffect(PlayerStats user) { }

    public override void ActiveEffect(PlayerStats user) { }

    public override void RemoveEffect(PlayerStats user) { }
}