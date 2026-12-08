using UnityEngine;
using Unity.Cinemachine;
using StarterAssets;
using UnityEngine.InputSystem;

public class PuzzleController : MonoBehaviour
{
    private CinemachineCamera puzzleCamera;

    public float dystansKlikniecia = 10f;

    private GameObject player;
    private HotbarController inventory;
    private StarterAssetsInputs starterInputs;
    private FirstPersonController fpsController;
    private CharacterController charController;
    private bool isInPuzzle = false;

    void Start()
    {
        puzzleCamera = GetComponentInChildren<CinemachineCamera>();
        player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            starterInputs = player.GetComponent<StarterAssetsInputs>();
            fpsController = player.GetComponent<FirstPersonController>();
            charController = player.GetComponent<CharacterController>();
        }
        inventory = GameObject.FindGameObjectWithTag("inventory").GetComponent<HotbarController>();
        if (inventory == null) Debug.Log("cannot find inventory");
    }

    void Update()
    {
        if (isInPuzzle)
        {
            if (Mouse.current.rightButton.wasPressedThisFrame)
            {
                ExitPuzzle();
            }

            if (Mouse.current.leftButton.wasPressedThisFrame && Camera.main != null)
            {
                Vector2 mousePos = Mouse.current.position.ReadValue();
                Ray ray = Camera.main.ScreenPointToRay(mousePos);

                if (Physics.Raycast(ray, out RaycastHit hit))
                {
                    BasePuzzle base_puzzle = GetComponent<BasePuzzle>();
                    //Debug.Log("hit "+hit.collider.name);
                    

                    
                     //   BasePuzzle base_puzzle = hit.collider.GetComponentInParent<BasePuzzle>();
                    

                    if (base_puzzle != null)
                        {
                            //Debug.Log("found base puzzle");
                            BasePuzzle generator = GetComponent<BasePuzzle>();
                            if (generator != null)
                            {
                                if (!generator.isSolved)
                            {
                                puzzle_action(hit);
                            }
                                
                                generator.CheckWinCondition();
                                if (generator.isSolved)
                                {
                                Debug.Log("Yay, win!");
                                    add_key(generator.key);
                                }
                            
                            }
                        }
                    
                }
            }
        }
        else
        {
            if (Mouse.current.leftButton.wasPressedThisFrame && Camera.main != null)
            {
                Ray ray = Camera.main.ScreenPointToRay(
                    new Vector3(Screen.width / 2f, Screen.height / 2f, 0f)
                );

                if (Physics.Raycast(ray, out RaycastHit hit, dystansKlikniecia))
                {
                    PipePiece pipe = hit.collider.GetComponentInParent<PipePiece>();

                    if (hit.collider.gameObject == this.gameObject || (pipe != null && pipe.transform.IsChildOf(transform)))
                    {
                        EnterPuzzle();
                    }
                }
            }
        }
    }

    void puzzle_action(RaycastHit element)
    {
         //pipe puzzle 
        if (element.collider.GetComponentInParent<PipePiece>())
        {
            PipePiece el = element.collider.GetComponentInParent<PipePiece>();
            el.RotatePipe();
        }
        //simon says puzzle
        else if(element.collider.GetComponentInParent<SimonSays_btn>())
        {
            SimonSays_btn el = element.collider.GetComponentInParent<SimonSays_btn>();
            el.click_button();
        }
        else { Debug.Log(" no puzzle scripts found on object "); }
        
    }
   

    void EnterPuzzle()
     {
        isInPuzzle = true;
         puzzleCamera.Priority = 20;

         fpsController.enabled = false;
         starterInputs.cursorInputForLook = false;

         if (charController != null)
         {
             charController.enabled = false; 
             player.transform.position = puzzleCamera.transform.position - (puzzleCamera.transform.forward * 2f);
             player.transform.rotation = puzzleCamera.transform.rotation;
            charController.enabled = true; 
         }

         starterInputs.cursorLocked = false;
         Cursor.lockState = CursorLockMode.None;
         Cursor.visible = true;
     }
    

    void ExitPuzzle()
    {
        isInPuzzle = false;
        puzzleCamera.Priority = 5;

        fpsController.enabled = true;
        starterInputs.cursorInputForLook = true;

        starterInputs.cursorLocked = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void add_key(int key)
    {
        if (inventory != null)
        {
            if (inventory.key < key && key != -1)
            {
                inventory.key = key;
            }
            else if (key != -1)
            {
                Debug.Log("klucz nie zostal ustawiony");
            }
        }
    }
}

