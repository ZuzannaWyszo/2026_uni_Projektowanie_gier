using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Item")]
public class ItemData : ScriptableObject
{
    public Vector3 spawn_point; //jesli istnieje na mapie
    public string itemName;
    public Sprite itemIcon; 
    public GameObject prefab3D;   
}