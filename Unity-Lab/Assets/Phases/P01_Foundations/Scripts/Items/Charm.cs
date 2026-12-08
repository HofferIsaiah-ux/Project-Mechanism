using UnityEngine; 

public class Charm : MonoBehaviour, IEquippable, IUsable
{
    [Header("Universal Item Data")]
    [SerializeField]
    private Item _data;

    [Header("Charm Data")]
    [SerializeField]
    private string _type;
    
    [SerializeField]
    [Min(1)]
    private int amount;

    public void Equip()
    {
        Debug.Log("Charm was equipped!"); 
    }

    public void Use()
    {
        Debug.Log("Charm was used!"); 
    }
}