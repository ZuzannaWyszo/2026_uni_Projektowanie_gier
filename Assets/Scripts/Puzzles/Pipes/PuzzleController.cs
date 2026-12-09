using UnityEngine;
using Unity.Cinemachine;
using StarterAssets;
using UnityEngine.InputSystem;
using Unity.VisualScripting;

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
    public int room_type = -1;

    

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
                    LightsOutTile lightTile = hit.collider.GetComponentInParent<LightsOutTile>();
                    if (lightTile != null)
                    {
                        lightTile.OnTileClicked();
                        return;
                    }

                    PipePiece pipe = hit.collider.GetComponentInParent<PipePiece>();
                    if (pipe != null)
                    {
                        pipe.RotatePipe();
                        PipesGenerator generator = GetComponent<PipesGenerator>();
                        if (generator != null)
                        {
                            generator.CheckWinCondition();
                            if (generator.isSolved)
                            {
                                add_key(generator.key);
                            }
                        }
                    }
                    //tutaj dodajesz swoje nowe puzzle
                    SlidingTile slidingTile = hit.collider.GetComponentInParent<SlidingTile>();
                    if (slidingTile != null)
                    {
                        slidingTile.OnTileClicked();
                        return;
                    }
                    MemoryTile memoryTile = hit.collider.GetComponentInParent<MemoryTile>();
                    if (memoryTile != null)
                    {
                        memoryTile.OnTileClicked();
                        return;
                    }
                    SimonSays_btn simonSays = hit.collider.GetComponentInParent<SimonSays_btn>();
                    if (simonSays != null)
                    {
                        simonSays.click_button();
                        return;
                    }
                    //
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
                    
                    BasePuzzle puzzle = hit.collider.GetComponentInParent<BasePuzzle>();
                    if (puzzle!=null && puzzle==GetComponent<BasePuzzle>())
                    {
                        EnterPuzzle();
                    }

                }
            }
        }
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
                Debug.Log("set inventory key to "+key);
            }
            else if (key != -1)
            {
               // Debug.Log("klucz nie zostal ustawiony");
            }
        }
    }
}

