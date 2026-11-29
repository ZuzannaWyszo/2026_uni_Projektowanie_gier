using UnityEngine;

public class instantiate_door : MonoBehaviour
{
    public Animator doorAnimator;
    public bool isOpen = false;
    private string unlock_key = string.Empty;
    private string dropped_key = string.Empty;

    void Start()
    {
        doorAnimator = GetComponentInChildren<Animator>(true);
        isOpen = true;
        doorAnimator.enabled = true;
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

    void set_keys(string dropped_key,string unlock_key)
    {
        this.dropped_key = dropped_key;
        this.unlock_key = unlock_key;
    }
    string get_dropped_key()
    {
        return dropped_key;
    }
    string get_unlock_key()
    {
        return unlock_key;
    }


}
