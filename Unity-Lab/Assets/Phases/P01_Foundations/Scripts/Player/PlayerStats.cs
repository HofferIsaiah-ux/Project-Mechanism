using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.SocialPlatforms;

public class PlayerStats : MonoBehaviour
{
    public Equipment Equipment { get; private set; }

    [SerializeField]
    public int playerHealth = 50;

    [SerializeField]
    public int mana = 50;

    // Stats 
    [SerializeField]
    public int playerTotalDefense = 0;

    private void Awake()
    {
        Equipment = GetComponent<Equipment>();
    }

}