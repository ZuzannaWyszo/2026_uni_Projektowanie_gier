
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;

public class RaycastController : MonoBehaviour
{
    private Animator animacja_drzwi;
    private InputSystemUIInputModule uiModule;
    private EventSystem eventSystem;
    public CinemachineCamera AdminCamera;
    bool is_open = false;

    private bool AdminView = false;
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

        if (Mouse.current.leftButton.wasPressedThisFrame && Camera.main != null)
        {
            if (Keyboard.current.leftCtrlKey.isPressed || Keyboard.current.rightCtrlKey.isPressed)
            {
                Debug.Log("Admin view!");
                if (AdminCamera) {
                    AdminCamera.Priority = 20;
                    AdminView = true;
                }
               
            }
            else
            {

                Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2f, Screen.height / 2f, 0f));

                if (Physics.Raycast(ray, out RaycastHit hit))
                {
                    PipePiece pipe = hit.collider.GetComponentInParent<PipePiece>();

                    if (hit.collider.gameObject.CompareTag("door_btn")|| hit.collider.gameObject.CompareTag("door"))
                    {
                        Debug.Log("hit door");
                        instantiate_door button = hit.collider.gameObject.GetComponentInParent<instantiate_door>();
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
}
