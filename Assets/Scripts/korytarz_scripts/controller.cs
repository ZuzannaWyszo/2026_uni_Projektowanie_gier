
using TMPro;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;

public class RaycastController : MonoBehaviour
{
    private HotbarController inventory;

    private InputSystemUIInputModule uiModule;
    private EventSystem eventSystem;
    public CinemachineCamera AdminCamera;
    private korytarzInstantiate korytarz_script;
    public float interactDistance = 1.5f;
    public PlayerHealth health_script;


    private bool AdminView = false;
    void Start()
    {
        inventory = GameObject.FindGameObjectWithTag("inventory").GetComponent<HotbarController>();
        if (inventory == null) Debug.Log("cannot find inventory");

        uiModule = FindObjectOfType<InputSystemUIInputModule>();
        eventSystem= FindObjectOfType<EventSystem>();
        korytarz_script = GetComponent<korytarzInstantiate>();
        if (!korytarz_script) { Debug.Log("korytarzInstantiate not loaded"); }
    }

    void LateUpdate()
    {
        if (AdminView == true)
        {
            if (Keyboard.current.zKey.wasPressedThisFrame)
            {
                AdminView = false;
                AdminCamera.Priority = 5;
                //if (adminUi) { adminUi.change_admin_text(true); }
            }
            if (uiModule == null || Mouse.current == null) return;
            if (Keyboard.current.xKey.wasPressedThisFrame)
            {
                
                korytarz_script.stworz_korytarz_z_graf();
            }
        }
        else
        {
            if (Mouse.current.leftButton.wasPressedThisFrame && Camera.main != null)
            {
                if (Keyboard.current.leftCtrlKey.isPressed || Keyboard.current.rightCtrlKey.isPressed)
                {
                    //Debug.Log("Admin view!");
                    if (AdminCamera)
                    {
                       // AdminCamera.Priority = 20;
                       // AdminView = true;
                        //if (adminUi) { adminUi.change_admin_text(false); }
                        
                    }

                }
                else
                {

                    Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2f, Screen.height / 2f, 0f));

                    if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
                    {
                        PipePiece pipe = hit.collider.GetComponentInParent<PipePiece>();

                        if (hit.collider.gameObject.CompareTag("door_btn") || hit.collider.gameObject.CompareTag("door"))
                        {
                           // Debug.Log("hit door");
                            door_data door = hit.collider.gameObject.GetComponentInParent<door_data>();
                            
                            if (door != null)
                            {
                                if (!door.isUnlocked)
                                {
                                    if (door.check_if_player_has_key(inventory.GetHeldKeyId()))
                                    {
                                        //door.isUnlocked = true;
                                        door.ToggleDoor();
                                        //Debug.Log("masz klucz " + inventory.GetHeldKeyId() + ", otworzyles drzwi o zamku " + door.get_unlock_key());
                                    }
                                    else
                                    {
                                        //Debug.Log("masz klucz " + inventory.GetHeldKeyId() + ", potrzebujesz klucza rownego lub wiekszego niz " + door.get_unlock_key());
                                        
                                    }
                                }
                                 else { 
                                    door.ToggleDoor();
                                    //Debug.Log("masz klucz " + inventory.GetHeldKeyId() + ", otwierasz drzwi " + door.get_unlock_key());
                                }
                                
                                
                               
                            }
                            else
                            {
                                Debug.Log("button not found");
                            }
                        }
                        else if (hit.collider.gameObject.CompareTag("saver"))
                        {

                            if (health_script)
                            {
                                //Debug.Log("hit saver");
                                health_script.save_data(hit.collider.transform.position);
                                Destroy(hit.collider.gameObject);
                            }
                            else
                            {
                                Debug.Log("no health script assigned in inspector");
                            }
                        }
                    }
                }
            }
        }
    }
}
