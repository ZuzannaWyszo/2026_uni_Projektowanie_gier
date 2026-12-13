using StarterAssets;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    public int maxHealth = 100;
    public int currentHealth;

    [Header("Damage and reset")]
    public float invulnerabilityTime = 1.0f;
    public float fallDuration = 0.85f;
    public float fallHeightDrop = 0.9f;
    public float blackScreenHoldTime = 10f;
    public bool unlockCursorOnDeath = false;

    [Header("Camera")]
    public Transform cameraRootOrTransform;

    [Header("tracking saves")]
    public korytarzInstantiate korytarz;
    public int remembered_health;
    public HotbarController inventory;
    private ItemData[] saved_items = new ItemData[5];
    public WorldItemSpawner itemspawner;
    public int saved_key_lvl = -1;

    public bool IsDead => isDead;

    private float lastHitTime = -999f;
    private bool isDead = false;
    private FirstPersonController fpsController;
    private StarterAssetsInputs starterInputs;
    private Enemy[] enemies;

    private Vector3 initialCamLocalPos;
    private Quaternion initialCamLocalRot;

    private Canvas runtimeDeathCanvas;
    private Image runtimeBlackImage;
    private TMP_Text runtimeTitleText;
    private TMP_Text runtimeHintText;
    private TMP_Text runtimeStatusText;

    private static readonly string[] HintsPl =
    {
        "Latarka ostrzega cię przed atakiem — reaguj na jej migotanie.",
        "Patrz na przeciwnika, wtedy nie może się ruszyć.",
        "Nie trać orientacji w korytarzach i pilnuj zapisów przy telewizorze.",
        "Obserwuj otoczenie, zanim wejdziesz w kolejny korytarz."
    };

    private static readonly string[] HintsEn =
    {
        "Your flashlight warns you before an attack — watch for its flicker.",
        "Look at the enemy and it cannot move.",
        "Keep track of corridors and save your progress at the TV.",
        "Stay alert before entering the next corridor."
    };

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
        if (korytarz == null)
        {
            korytarz = FindFirstObjectByType<korytarzInstantiate>();
        }
    }

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (starterInputs != null)
        {
            starterInputs.cursorInputForLook = true;
            starterInputs.cursorLocked = true;
        }

        if (cameraRootOrTransform == null && Camera.main != null)
            cameraRootOrTransform = Camera.main.transform;

        if (cameraRootOrTransform != null)
        {
            initialCamLocalPos = cameraRootOrTransform.localPosition;
            initialCamLocalRot = cameraRootOrTransform.localRotation;
        }

        enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
    }

    public void TakeDamage(int amount)
    {
        if (isDead || amount <= 0) return;
        if (Time.time - lastHitTime < invulnerabilityTime) return;

        lastHitTime = Time.time;
        currentHealth = Mathf.Max(0, currentHealth - amount);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(int amount)
    {
        if (isDead || amount <= 0) return;
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        if (enemies == null || enemies.Length == 0)
            enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);

        foreach (Enemy enemy in enemies)
        {
            if (enemy != null)
                enemy.ResetForPlayerDeath();
        }

        if (fpsController != null)
            fpsController.enabled = false;

        if (cameraRootOrTransform != null)
        {
            var vcam = cameraRootOrTransform.GetComponentInParent<Unity.Cinemachine.CinemachineVirtualCameraBase>();
            if (vcam != null) vcam.enabled = false;
        }

        foreach (var behaviour in FindObjectsByType<Behaviour>(FindObjectsSortMode.None))
        {
            if (behaviour != null && behaviour.GetType().Name.Contains("Cinemachine"))
                behaviour.enabled = false;
        }

        if (starterInputs != null)
        {
            starterInputs.cursorInputForLook = false;
            starterInputs.move = Vector2.zero;
            starterInputs.look = Vector2.zero;
        }

        StartCoroutine(DeathSequenceRoutine());
    }

    private IEnumerator DeathSequenceRoutine()
    {
        bool isEn = GameSessionConfig.Instance != null &&
                    GameSessionConfig.Instance.currentLanguage == GameLanguage.English;

        bool hasSave = korytarz != null && HasCheckpointAvailable();
        string randomHint = GetRandomHint(isEn);

        EnsureDeathUI();
        runtimeDeathCanvas.gameObject.SetActive(true);

        SetBlackAlpha(0f);
        runtimeTitleText.gameObject.SetActive(false);
        runtimeHintText.gameObject.SetActive(false);
        runtimeStatusText.gameObject.SetActive(false);

        if (cameraRootOrTransform != null)
        {
            Vector3 startLocalPos = cameraRootOrTransform.localPosition;
            Vector3 endLocalPos = startLocalPos + Vector3.down * fallHeightDrop;
            Quaternion startLocalRot = cameraRootOrTransform.localRotation;
            Quaternion endLocalRot = startLocalRot * Quaternion.Euler(25f, 0f, 12f);

            float elapsed = 0f;
            while (elapsed < fallDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / fallDuration);
                float smooth = t * t;

                cameraRootOrTransform.localPosition = Vector3.Lerp(startLocalPos, endLocalPos, smooth);
                cameraRootOrTransform.localRotation = Quaternion.Slerp(startLocalRot, endLocalRot, smooth);
                yield return null;
            }

            cameraRootOrTransform.localPosition = endLocalPos;
            cameraRootOrTransform.localRotation = endLocalRot;
        }

        SetBlackAlpha(1f);

        runtimeTitleText.text = isEn ? "YOU DIED" : "ZGINĄŁEŚ";
        runtimeHintText.text = randomHint;
        runtimeStatusText.text = hasSave
            ? (isEn ? "Loading last save..." : "Ładuje ostatni zapis...")
            : (isEn ? "Resetting run (new corridor)..." : "Resetuje grę (nowy korytarz)...");

        runtimeTitleText.gameObject.SetActive(true);
        runtimeHintText.gameObject.SetActive(true);
        runtimeStatusText.gameObject.SetActive(true);

        yield return new WaitForSecondsRealtime(blackScreenHoldTime);

        if (hasSave)
        {
            return_to_checkpoint();
        }
        else
        {
            ResetNewRunCorridor();
        }

        if (cameraRootOrTransform != null)
        {
            cameraRootOrTransform.localPosition = initialCamLocalPos;
            cameraRootOrTransform.localRotation = initialCamLocalRot;
        }

        foreach (var behaviour in FindObjectsByType<Behaviour>(FindObjectsSortMode.None))
        {
            if (behaviour != null && behaviour.GetType().Name.Contains("Cinemachine"))
                behaviour.enabled = true;
        }

        if (cameraRootOrTransform != null)
        {
            var vcam = cameraRootOrTransform.GetComponentInParent<Unity.Cinemachine.CinemachineVirtualCameraBase>();
            if (vcam != null) vcam.enabled = true;
        }

        currentHealth = hasSave ? remembered_health : maxHealth;
        if (!hasSave)
            remembered_health = maxHealth;

        if (fpsController != null)
            fpsController.enabled = true;

        if (starterInputs != null)
        {
            starterInputs.cursorInputForLook = true;
            starterInputs.cursorLocked = true;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        runtimeDeathCanvas.gameObject.SetActive(false);
        isDead = false;
    }

    private bool HasCheckpointAvailable()
    {
        if (korytarz == null) return false;
        return PlayerPrefs.GetInt("HasSaveData", 0) == 1 || korytarz.get_checkpoint() != Vector3.zero;
    }

    private void ResetNewRunCorridor()
    {
        if (inventory != null)
        {
            inventory.items = new ItemData[5];
            inventory.key = -1;
            inventory.unsaved_picked_up_items.Clear();
            inventory.UpdateUI();
            inventory.UpdateHeldItem();
        }

        if (korytarz != null)
        {
            korytarz.SendMessage("stworz_korytarz_z_graf", SendMessageOptions.DontRequireReceiver);
            korytarz.ustaw_gracz(korytarz.Poz_start_player);
        }
    }

    private string GetRandomHint(bool isEn)
    {
        string[] pool = isEn ? HintsEn : HintsPl;
        return pool[Random.Range(0, pool.Length)];
    }

    public void return_to_checkpoint()
    {
        if (korytarz != null)
        {
            korytarz.ResetUnsavedRooms_and_GetKeys();
            korytarz.ustaw_gracz(korytarz.get_checkpoint());
        }
        else
        {
            Debug.Log("Nie widze skryptu korytarza");
        }

        if (inventory != null)
        {
            inventory.items = (ItemData[])saved_items.Clone();
            inventory.key = saved_key_lvl;

            inventory.UpdateUI();
            inventory.UpdateHeldItem();
            foreach (Vector3 pos in inventory.unsaved_picked_up_items.Keys)
            {
                Instantiate(inventory.unsaved_picked_up_items[pos], pos, Quaternion.identity);
            }
            inventory.unsaved_picked_up_items.Clear();
        }

        currentHealth = remembered_health;
    }

    public void save_data(Vector3 pos)
    {
        remembered_health = currentHealth;
        korytarz.save_rooms();
        korytarz.new_checkpoint(pos);
        PlayerPrefs.SetInt("HasSaveData", 1);
        PlayerPrefs.Save();

        SaveTVHoverIcon.ShowSavingSpinnerAny(1.2f);
        PauseExitPromptUI.NotifyGameSaved();
        saved_key_lvl = inventory.key;

        if (inventory != null)
        {
            saved_items = (ItemData[])inventory.items.Clone();
            inventory.UpdateUI();
            inventory.UpdateHeldItem();
            inventory.unsaved_picked_up_items.Clear();
        }
    }

    private void SetBlackAlpha(float alpha)
    {
        if (runtimeBlackImage == null) return;
        Color c = runtimeBlackImage.color;
        c.a = alpha;
        runtimeBlackImage.color = c;
    }

    private void EnsureDeathUI()
    {
        if (runtimeDeathCanvas != null) return;

        GameObject canvasGo = new GameObject("RuntimeDeathScreenCanvas");
        runtimeDeathCanvas = canvasGo.AddComponent<Canvas>();
        runtimeDeathCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        runtimeDeathCanvas.sortingOrder = 999;

        CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        canvasGo.AddComponent<GraphicRaycaster>();

        GameObject bgGo = new GameObject("BlackOverlay");
        bgGo.transform.SetParent(canvasGo.transform, false);
        runtimeBlackImage = bgGo.AddComponent<Image>();
        runtimeBlackImage.color = Color.black;
        RectTransform bgRect = bgGo.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;

        runtimeTitleText = CreateText(bgGo.transform, "TitleText", 64, new Vector2(0, 120), FontStyles.Bold);
        runtimeHintText = CreateText(bgGo.transform, "HintText", 28, new Vector2(0, 0), FontStyles.Italic);
        runtimeStatusText = CreateText(bgGo.transform, "StatusText", 24, new Vector2(0, -130), FontStyles.Normal);
    }

    private TMP_Text CreateText(Transform parent, string name, int fontSize, Vector2 anchoredPos, FontStyles style)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        TMP_Text tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.fontSize = fontSize;
        tmp.fontStyle = style;
        tmp.color = Color.white;
        tmp.alignment = TextAlignmentOptions.Center;

        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(1400, 140);
        rect.anchoredPosition = anchoredPos;
        return tmp;
    }
}