using UnityEngine;

public interface IUsable
{
    float Cooldown { get; }

    void Use(PlayerStats user);            // Use the item given 
}