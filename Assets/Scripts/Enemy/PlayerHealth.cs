using StarterAssets;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using static WorldItemSpawner;


public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    public int maxHealth = 100;
    public int currentHealth;

    [Header("Damage and reset")]
    public float invulnerabilityTime = 1.0f;
    public float restartDelay = 0.25f;
    public bool unlockCursorOnDeath = false;

    private float lastHitTime = -999f;
    private bool isDead = false;
    private FirstPersonController fpsController;
    private StarterAssetsInputs starterInputs;

    [Header("tracking saves")]
    public korytarzInstantiate korytarz;
    public int remembered_health;
    public HotbarController inventory;
    private ItemData[] saved_items = new ItemData[5];
    public WorldItemSpawner itemspawner;
    public int saved_key_lvl=-1;




void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (starterInputs != null)
        {
            starterInputs.cursorInputForLook = true;
            starterInputs.cursorLocked = true;
        }
    }
    void Update()
    {
  
    }


    void Awake()
    {
        currentHealth = maxHealth;
        fpsController = GetComponent<FirstPersonController>();
        starterInputs = GetComponent<StarterAssetsInputs>();

        remembered_health = maxHealth;
        if (inventory == null)
        {
            GameObject invObj = GameObject.FindGameObjectWithTag("inventory");
            if (invObj != null)
                inventory = invObj.GetComponent<HotbarController>();
            if (inventory == null)
                inventory = FindFirstObjectByType<HotbarController>();
        }
        if (korytarz == null) { korytarz = FindFirstObjectByType<korytarzInstantiate>(); }

    }

    public void TakeDamage(int amount)
    {
        if (isDead || amount <= 0) return;
        if (Time.time - lastHitTime < invulnerabilityTime) return;

        lastHitTime = Time.time;
        currentHealth = Mathf.Max(0, currentHealth - amount);

        //Debug.Log($"Player HP: {currentHealth}/{maxHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }



public void Heal(int amount)
    {
        if (isDead || amount <= 0) return;
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        //Debug.Log($"Restore health. HP: {currentHealth}/{maxHealth}");
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        //Debug.Log("Player dead. Restart the level");

        /*if (fpsController != null)
            fpsController.enabled = false;

        if (starterInputs != null)
            starterInputs.cursorInputForLook = false;

        if (unlockCursorOnDeath)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }*/

        //StartCoroutine(RestartLevelRoutine());
        return_to_checkpoint();

    }

    IEnumerator RestartLevelRoutine()
    {
        if (restartDelay > 0f)
            yield return new WaitForSeconds(restartDelay);

        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.buildIndex);
    }

    public void return_to_checkpoint()
    {
        

        if (korytarz != null)
        {
            korytarz.ResetUnsavedRooms_and_GetKeys();
            //korytarz.ustaw_gracz(korytarz.get_checkpoint());
            korytarz.ustaw_gracz(korytarz.get_checkpoint());
        }
        else { Debug.Log("Nie widze skryptu korytarza"); }
        //Debug.Log("this is the remembered health whcich has now reset: " + remembered_health);


        if (inventory != null)
        {
            inventory.items= (ItemData[])saved_items.Clone();
            inventory.key = saved_key_lvl;
            
            inventory.UpdateUI();
            inventory.UpdateHeldItem();
            foreach(Vector3 pos in inventory.unsaved_picked_up_items.Keys)
            {
                GameObject obj = Instantiate(inventory.unsaved_picked_up_items[pos], pos, Quaternion.identity);
            }
            inventory.unsaved_picked_up_items.Clear();
        }



        currentHealth = remembered_health;
        isDead = false;
    }
        
    public void save_data(Vector3 pos)
    {
        remembered_health = currentHealth;
        korytarz.save_rooms();
        korytarz.new_checkpoint(pos);
        //Debug.Log("saving data");
        SaveTVHoverIcon.ShowSavingSpinnerAny(1.2f);
        PauseExitPromptUI.NotifyGameSaved();
        saved_key_lvl=inventory.key;
        

        if (inventory != null)
        {
            saved_items = (ItemData[])inventory.items.Clone();
            inventory.UpdateUI();
            inventory.UpdateHeldItem();
            inventory.unsaved_picked_up_items.Clear();
            //saved_spawned_items = itemspawner.get_spawnedObjects().ToList();
        }
        
    }
}