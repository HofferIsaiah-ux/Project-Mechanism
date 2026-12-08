using UnityEngine; 

public class Potion : MonoBehaviour, IUsable 
{
    [Header("Universal Item Data")]
    [SerializeField]
    private Item _data;

    [Header("Potion Data")]
    [SerializeField]
    private string _type;
    
    [SerializeField] [Min(1)]
    private int amount;

    public void Use()
    {
        Debug.Log($"{_type} potion restored {amount}"); 
    }
    
}