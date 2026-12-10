using UnityEngine; 

public interface IItemEffect
{
    void Apply(PlayerStats target); 

    void Remove(PlayerStats target);
}