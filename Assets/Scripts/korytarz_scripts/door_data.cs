using UnityEngine;

public class door_data : MonoBehaviour
{
    private Collider[] doorColliders;
    private Animator doorAnimator;
    private bool isOpen = false;
    public bool isUnlocked = false;
    private int unlock_with_key = -1;

    public bool IsOpen => isOpen;

    void Start()
    {
        doorColliders = GetComponentsInChildren<Collider>(true);
        doorAnimator = GetComponentInChildren<Animator>(true);

        isOpen = false;
        if (doorAnimator != null)
            doorAnimator.enabled = true;

        SetDoorCollidersEnabled(true);
    }

    public void ToggleDoor()
    {
        if (doorAnimator != null)
        {
            if (!isOpen)
            {
                isUnlocked = true; 
                doorAnimator.SetTrigger("open");
                doorAnimator.ResetTrigger("close");
                isOpen = true;
            }
            else
            {
                doorAnimator.SetTrigger("close");
                doorAnimator.ResetTrigger("open");
                isOpen = false;
            }

            //SetDoorCollidersEnabled(!isOpen);
        }
        else
        {
            Debug.Log("door animator not asigned");
        }
    }
    public void OpenByEnemy()
    {
        if (!isUnlocked || isOpen)
            return;

        ToggleDoor();
    }
    public bool check_if_player_has_key(int player_key)
    {
        if (unlock_with_key < 0)
            return true;
        if (unlock_with_key == 0 && player_key == 1)
            return true;
        return player_key == unlock_with_key;
    }

    public void set_keys(int unlock_key)
    {
        this.unlock_with_key = unlock_key;
        this.isUnlocked = (unlock_key <= 0);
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