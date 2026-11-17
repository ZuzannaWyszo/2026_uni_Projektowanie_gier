
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;

public class Raycastdoor : MonoBehaviour
{
    private Animator animacja_drzwi;
    private InputSystemUIInputModule uiModule;
    private EventSystem eventSystem;
    bool is_open = false;
    void Start()
    {
        uiModule = FindObjectOfType<InputSystemUIInputModule>();
        eventSystem= FindObjectOfType<EventSystem>();
        is_open = false;
    }

    void LateUpdate()
    {
        if (uiModule == null || Mouse.current == null)
            return;


        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current.IsPointerOverGameObject())
            {
                var result = uiModule.GetLastRaycastResult(Mouse.current.deviceId);

                if (result.gameObject != null &&
                    result.gameObject.CompareTag("door_btn"))
                {
                    instantiate_door button = result.gameObject.GetComponentInParent<instantiate_door>();
                    if (button != null)
                    {
                        button.ToggleDoor();
                    }
                    else 
                    {
                        Debug.Log("button not found");
                    }
                }
            }
        }

    }
}
