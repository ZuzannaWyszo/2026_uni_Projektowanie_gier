using UnityEngine;

public class door_data : MonoBehaviour
{
    private Collider[] doorColliders;
    private Animator doorAnimator;
    private bool isOpen = false;
    public bool isUnlocked = false;
    private int unlock_with_key; //gdy 0 to pokoj poczatkowy

    void Start()
    {
        doorAnimator = GetComponentInChildren<Animator>(true);
        isOpen = true;
        doorAnimator.enabled = true;
        SetDoorCollidersEnabled(!isOpen);
    }
    public void ToggleDoor()
    {
        if (doorAnimator != null)
        {
                {

                    if (isOpen)
                    {
                        doorAnimator.SetTrigger("open");
                        doorAnimator.ResetTrigger("close");

                    }
                    else
                    {
                        doorAnimator.SetTrigger("close");
                        doorAnimator.ResetTrigger("open");
                    }
                    isOpen = !isOpen;
                }
            
        }
        else { Debug.Log("door animator not asigned"); }
    }

    public bool check_if_player_has_key(int player_key)
    {
        if (player_key>= unlock_with_key)
        {
            return true;
        }
        return false;
    }
    public void set_keys(int unlock_key)
    {
        this.unlock_with_key = unlock_key;
    }
    
    public int get_unlock_key()
    {
        return unlock_with_key;
    }

    private void SetDoorCollidersEnabled(bool enabledState)
    {
        if (doorColliders == null) return;

        foreach (Collider col in doorColliders)
        {
            if (col == null || col.isTrigger) continue;
            col.enabled = enabledState;
        }
    }


}
