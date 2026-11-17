using UnityEngine;

public class instantiate_door : MonoBehaviour
{
    public Animator doorAnimator;
    public bool isOpen = false;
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

   
}
