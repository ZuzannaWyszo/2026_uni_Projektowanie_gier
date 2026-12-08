using UnityEngine;
using UnityEngine.Events;

public abstract class BasePuzzle : MonoBehaviour
{
    [Header("Stan Zagadki")]
    public bool isSolved = false;

    [Header("Klucz uzyskany po spelnieniu zagadki")]
    [Tooltip("Zostaw -1, jeśli zagadka nie ma dawać klucza")]
    public int key = -1;
    public HotbarController inventory;

    [Header("Dowolna inna nagroda / akcja (do nadpisania w Inspektorze)")]
    public UnityEvent onPuzzleSolvedEvent;

    protected virtual void OnPuzzleSolved()
    {
        if (isSolved) return;
        isSolved = true;
        if (key != -1)
        {
            GiveKeyReward();
            Debug.Log("🎉 Zagadka rozwiązana! (Domyślna akcja bazowa), otrzymujesz klucz " + key);
        }
        onPuzzleSolvedEvent?.Invoke(); //Metoda do nadpisania jesli nagroda nie jest klucz

      
    }

    private void GiveKeyReward()
    {
        if (inventory == null)
        {
            GameObject invObj = GameObject.FindGameObjectWithTag("inventory");
            if (invObj != null) inventory = invObj.GetComponent<HotbarController>();
        }

        if (inventory != null)
        {
            if (inventory.key < key)
            {
                inventory.set_key(key);
            }
        }
    }
}