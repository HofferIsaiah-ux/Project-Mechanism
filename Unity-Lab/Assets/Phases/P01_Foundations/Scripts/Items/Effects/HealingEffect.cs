using UnityEngine;

[CreateAssetMenu(menuName = "Inventory/Effect/Healing")]
public class HealingEffect : ItemEffect
{
    [Header("Healing Data")]

    [SerializeField]
    [Min(1)]
    private int _healAmount;

    public override void Apply(PlayerStats user) => user.playerHealth += _healAmount;

    public override void Remove(PlayerStats user) { }
}