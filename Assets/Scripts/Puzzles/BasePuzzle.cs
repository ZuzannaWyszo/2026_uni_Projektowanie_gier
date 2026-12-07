using Unity.VisualScripting;
using UnityEngine;

public abstract class BasePuzzle : MonoBehaviour
{
    [Header("Stan Zagadki")]
    public bool isSolved = false;
    [Header("Klucz uzyskany po spelnieniu zagadki")]
    public int key=-1;
    public HotbarController inventory;


    //override
    protected virtual void OnPuzzleSolved()
    {
        if (isSolved) return;
        isSolved = true;

        Debug.Log("🎉 Zagadka rozwiązana! (Domyślna akcja bazowa), otrzymujesz klucz "+key);
    }

    public abstract bool CheckWinCondition();

}