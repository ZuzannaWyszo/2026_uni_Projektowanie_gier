using Unity.VisualScripting;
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
    public korytarzInstantiate korytarz;

    [Header("Dowolna inna nagroda / akcja (do nadpisania w Inspektorze)")]
    public UnityEvent onPuzzleSolvedEvent;

    protected virtual void OnPuzzleSolved()
    {
        if (isSolved) return;
        isSolved = true;
        if (key != -1)
        {
            GiveKeyReward();
         //   Debug.Log("🎉 Zagadka rozwiązana!, otrzymujesz klucz " + key);
        }
        onPuzzleSolvedEvent?.Invoke(); // Metoda do nadpisania jesli nagroda nie jest klucz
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
           //     Debug.Log("setting key!");
                inventory.set_key(key);
            }
        }

        if (korytarz == null)
        {
            korytarz = FindFirstObjectByType<korytarzInstantiate>();
        }

        if (korytarz != null)
        {
            korytarz.AddRoomDone(key);

            if (korytarz.final_room != null && key == korytarz.final_room._key) // gdy pokoj jest ostatni
            {
                korytarz.finish_procedure();
             //   Debug.Log("You've finished the game!<3");
            }
        }
    }
}