using UnityEngine;

[CreateAssetMenu(menuName = "Inventory/Item/Potion")]
public class Potion : Item, IUsable
{
    [Header("Potion Data")]

    [SerializeField]
    private AddItemEffect _effect;

    // TODO: Somehow add to inventory

    public void Use(PlayerStats user) => _effect.AddEffect(user);

}