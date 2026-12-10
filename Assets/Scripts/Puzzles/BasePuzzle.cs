using Unity.VisualScripting;
using UnityEngine;

public abstract class BasePuzzle : MonoBehaviour
{
    [Header("Stan Zagadki")]
    public bool isSolved = false;

    [Header("Klucz uzyskany po spelnieniu zagadki")]
    public int key = -1;
    public HotbarController inventory;
    public korytarzInstantiate korytarz;
     
    
    protected virtual void OnPuzzleSolved()
    {
        if (isSolved) return;
        isSolved = true;

        Debug.Log("🎉 Zagadka rozwiązana! (Domyślna akcja bazowa), otrzymujesz klucz " + key);

        if (inventory == null)
        {
            GameObject invObj = GameObject.FindGameObjectWithTag("inventory");
            if (invObj != null)
                inventory = invObj.GetComponent<HotbarController>();
            if (inventory == null)
                inventory = FindFirstObjectByType<HotbarController>();
        }

        if (inventory != null && key >= 0)
        {
            inventory.set_key(key);
        }

        
        
        korytarz = FindFirstObjectByType<korytarzInstantiate>();
        if (korytarz != null)
        {
            korytarz.AddRoomDone(key);
            /*if (this.GetComponentInParent<BoxCollider>())
            {
                GameObject room= GetComponentInParent<BoxCollider>().gameObject;
                korytarz.AddRoomDone(key);
            }
            else { Debug.Log("did not find parent room of solved puzzle"); }*/
        }
    }

    



}