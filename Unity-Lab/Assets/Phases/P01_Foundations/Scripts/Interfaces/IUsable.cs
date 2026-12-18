using UnityEngine;

public interface IUsable
{
    float Cooldown { get; }

    void OnUse(PlayerStats user);            // Use the item given 
}