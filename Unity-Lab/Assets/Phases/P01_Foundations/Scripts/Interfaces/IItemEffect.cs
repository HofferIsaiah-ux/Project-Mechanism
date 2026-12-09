using UnityEditor.Build.Player;
using UnityEngine; 

interface IItemEffect
{
    void Apply(PlayerStats target); 

    void Remove(PlayerStats target);
}