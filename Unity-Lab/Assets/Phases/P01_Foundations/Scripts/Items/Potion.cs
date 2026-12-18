using UnityEngine;

[CreateAssetMenu(menuName = "Inventory/Item/Potion")]
public class Potion : Item, IUsable
{

    [field: SerializeField]
    public float Cooldown { get; private set; }

    [Header("Potion Data")]

    [SerializeField]
    private ItemEffect _effect;

    // TODO: Somehow add to inventory

    public void OnUse(PlayerStats user) => _effect.Apply(user);

}