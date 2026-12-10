using System.Runtime.CompilerServices;
using UnityEngine;

[CreateAssetMenu(menuName = "Inventory/Effect/Defense")]
public class AddDefenseEffect : AddItemEffect
{
    private int _currentEffect;             // Used to know what effect player is currently using so it can be removed correctly 

    [Header("Defense Data")]

    [SerializeField]
    [Min(1)]
    private int _defenseAmount;             // Amount of defense to add

    [SerializeField]
    [Min(1)]
    private int _activeDefenseMultiplier;   // Simple multiplier  

    public override void AddEffect(PlayerStats user)
    {
        user.playerTotalDefense += _defenseAmount - _currentEffect;

        _currentEffect = _defenseAmount;
    }

    public override void PassiveEffect(PlayerStats user) { }

    public override void ActiveEffect(PlayerStats user)
    {

        user.playerTotalDefense += (_defenseAmount * _activeDefenseMultiplier) - _currentEffect;

        _currentEffect = (_defenseAmount * _activeDefenseMultiplier) - _currentEffect;
    }

    public override void RemoveEffect(PlayerStats user) => user.playerTotalDefense -= _currentEffect;

}