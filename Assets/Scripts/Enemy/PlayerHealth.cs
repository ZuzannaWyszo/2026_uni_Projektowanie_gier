using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using StarterAssets;
using System.Collections.Generic;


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

    [Header("tracking puzzles")]
    public List<GameObject> niezapisane_puzle;

    void Update()
    {
        // Tymczasowo
        if (Input.GetKeyDown(KeyCode.K))
        {
            TakeDamage(50);
        }
    }


    void Awake()
    {
        currentHealth = maxHealth;
        fpsController = GetComponent<FirstPersonController>();
        starterInputs = GetComponent<StarterAssetsInputs>();
    }

    public void TakeDamage(int amount)
    {
        if (isDead || amount <= 0) return;
        if (Time.time - lastHitTime < invulnerabilityTime) return;

        lastHitTime = Time.time;
        currentHealth = Mathf.Max(0, currentHealth - amount);

        Debug.Log($"Player HP: {currentHealth}/{maxHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }



public void Heal(int amount)
    {
        if (isDead || amount <= 0) return;
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        Debug.Log($"Restore health. HP: {currentHealth}/{maxHealth}");
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        Debug.Log("Player dead. Restart the level");

        if (fpsController != null)
            fpsController.enabled = false;

        if (starterInputs != null)
            starterInputs.cursorInputForLook = false;

        if (unlockCursorOnDeath)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        StartCoroutine(RestartLevelRoutine());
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
        foreach(GameObject GO in niezapisane_puzle)
        {
            Vector3 position= GO.transform.position;

        }
    }
}