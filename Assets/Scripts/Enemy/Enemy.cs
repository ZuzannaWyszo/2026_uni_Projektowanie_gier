using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class Enemy : MonoBehaviour
{
    private enum HauntState
    {
        WaitingForExit,
        Cooldown,
        Hunting
    }

    [System.Serializable]
    public struct EnemyDifficultyPreset
    {
        public float timeBetweenHaunts;
        public float hauntDuration;
        public float moveSpeed;
        public float minSpawnDistance;
        public float maxSpawnDistance;
    }

    [Header("Difficulty Presets")]
    public bool applyDifficultyFromConfig = true;
    public EnemyDifficultyPreset easyPreset = new EnemyDifficultyPreset
    {
        timeBetweenHaunts = 30f,
        hauntDuration = 20f,
        moveSpeed = 20f,
        minSpawnDistance = 12f,
        maxSpawnDistance = 40f
    };
    public EnemyDifficultyPreset normalPreset = new EnemyDifficultyPreset
    {
        timeBetweenHaunts = 20f,
        hauntDuration = 30f,
        moveSpeed = 30f,
        minSpawnDistance = 10f,
        maxSpawnDistance = 30f
    };
    public EnemyDifficultyPreset hardPreset = new EnemyDifficultyPreset
    {
        timeBetweenHaunts = 15f,
        hauntDuration = 40f,
        moveSpeed = 45f,
        minSpawnDistance = 10f,
        maxSpawnDistance = 20f
    };

    [Header("Movement and Attack")]
    public float moveSpeed = 6.5f;
    public float attackRange = 1.6f;
    public int damage = 100;
    public float unseenGraceTime = 0.30f;
    public float maxMoveStepPerFrame = 0.25f;

    [Header("Player Sight Detection")]
    [Range(0f, 1f)]
    public float viewThreshold = 0.62f;
    public float maxSightDistance = 25f;
    public LayerMask obstacleMask = ~0;
    public BlinkSystem blinkSystem;

    [Header("Corridor Haunt Cycle")]
    public bool enableHauntCycle = true;
    public korytarzInstantiate corridorGenerator;
    public float timeBetweenHaunts = 8f;
    public float hauntDuration = 15f;
    public float minSpawnDistance = 9f;
    public float maxSpawnDistance = 40f;
    public float spawnHeightOffset = 0.05f;
    public float startRoomExitDistance = 4.0f;
    [Range(0f, 1f)]
    public float spawnAvoidLookDot = 0.25f;

    [Header("Door Opening")]
    public float doorCheckDistance = 1.6f;
    public LayerMask doorLayerMask = ~0;

    [Header("Flashlight Proximity Flicker")]
    public bool flickerWhenNearPlayer = true;
    public float proximityFlickerDistance = 12f;

    private Transform player;
    private Camera playerCamera;
    private PlayerHealth playerHealth;
    private HotbarController hotbarController;
    private CharacterController controller;
    private float verticalVelocity = 0f;

    private HauntState currentState = HauntState.WaitingForExit;
    private float stateTimer = 0f;
    private float notLookingTimer = 0f;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    public void ResetForPlayerDeath()
    {
        StopAllCoroutines();
        notLookingTimer = 0f;
        verticalVelocity = 0f;

        FlashlightController flashlight = GetFlashlightController();
        if (flashlight != null)
            flashlight.SetProximityFlicker(false, 0f);

        if (enableHauntCycle)
        {
            SetEnemyVisible(false);
            SetState(HauntState.Cooldown);
            stateTimer = timeBetweenHaunts;
        }
        else
        {
            SetEnemyVisible(true);
            SetState(HauntState.Hunting);
            stateTimer = hauntDuration;
        }
    }

    void Start()
    {
        playerCamera = Camera.main;

        if (corridorGenerator == null)
            corridorGenerator = FindFirstObjectByType<korytarzInstantiate>();

        if (hotbarController == null)
            hotbarController = FindFirstObjectByType<HotbarController>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
            playerHealth = playerObj.GetComponent<PlayerHealth>();
            if (blinkSystem == null)
                blinkSystem = playerObj.GetComponent<BlinkSystem>();
        }

        if (blinkSystem == null)
            blinkSystem = FindFirstObjectByType<BlinkSystem>();

        ApplyDifficultyPreset();
        currentState = enableHauntCycle ? HauntState.WaitingForExit : HauntState.Hunting;
        stateTimer = timeBetweenHaunts;
        SetEnemyVisible(!enableHauntCycle);
    }

    private void ApplyDifficultyPreset()
    {
        if (!applyDifficultyFromConfig || GameSessionConfig.Instance == null)
            return;

        EnemyDifficultyPreset preset = GameSessionConfig.Instance.currentDifficulty switch
        {
            GameDifficulty.Easy => easyPreset,
            GameDifficulty.Hard => hardPreset,
            _ => normalPreset
        };

        timeBetweenHaunts = preset.timeBetweenHaunts;
        hauntDuration = preset.hauntDuration;
        moveSpeed = preset.moveSpeed;
        minSpawnDistance = preset.minSpawnDistance;
        maxSpawnDistance = preset.maxSpawnDistance;
    }

    void SetState(HauntState nextState)
    {
        currentState = nextState;
    }

    void SetEnemyVisible(bool visible)
    {
        foreach (Renderer r in GetComponentsInChildren<Renderer>(true))
            r.enabled = visible;

        if (controller != null)
            controller.enabled = visible;
    }

    public void TeleportTo(Vector3 targetPosition)
    {
        bool wasEnabled = controller != null && controller.enabled;
        if (controller != null) controller.enabled = false;

        transform.position = targetPosition;
        verticalVelocity = 0f;
        notLookingTimer = 0f;

        if (controller != null) controller.enabled = wasEnabled;
    }

    bool TryGetSpawnPoint(out Vector3 result)
    {
        result = Vector3.zero;
        if (player == null || corridorGenerator == null) return false;

        List<Vector3> points = corridorGenerator.lista_pozycji_korytarza;
        if (points == null || points.Count == 0) return false;

        if (playerCamera == null) playerCamera = Camera.main;

        List<Vector3> validPoints = new List<Vector3>();
        foreach (Vector3 pt in points)
        {
            Vector3 flatPt = new Vector3(pt.x, player.position.y, pt.z);
            float dist = Vector3.Distance(player.position, flatPt);
            if (dist < minSpawnDistance || dist > maxSpawnDistance) continue;

            if (playerCamera != null)
            {
                Vector3 camPos = playerCamera.transform.position;
                Vector3 targetCheck = flatPt + Vector3.up * 0.9f;
                Vector3 toPt = targetCheck - camPos;
                float checkDist = toPt.magnitude;

                if (checkDist > 0.01f)
                {
                    Vector3 dir = toPt / checkDist;
                    float dot = Vector3.Dot(playerCamera.transform.forward, dir);

                    if (dot > spawnAvoidLookDot) continue;

                    if (!Physics.Raycast(camPos, dir, checkDist, obstacleMask, QueryTriggerInteraction.Ignore))
                        continue;
                }
            }

            validPoints.Add(flatPt);
        }

        if (validPoints.Count == 0) return false;

        result = validPoints[Random.Range(0, validPoints.Count)];
        return true;
    }

    private FlashlightController GetFlashlightController()
    {
        if (hotbarController == null)
            hotbarController = FindFirstObjectByType<HotbarController>();

        if (hotbarController != null && hotbarController.itemHolder != null)
        {
            FlashlightController inHolder = hotbarController.itemHolder.GetComponentInChildren<FlashlightController>(true);
            if (inHolder != null) return inHolder;
        }

        return FindFirstObjectByType<FlashlightController>();
    }

    private void UpdateProximityFlashlightFlicker()
    {
        FlashlightController flashlight = GetFlashlightController();
        if (flashlight == null) return;

        bool enemyActiveAndVisible = !enableHauntCycle || currentState == HauntState.Hunting;
        if (enableHauntCycle)
        {
            Renderer r = GetComponentInChildren<Renderer>(true);
            if (r != null && !r.enabled)
                enemyActiveAndVisible = false;
        }

        if (!flickerWhenNearPlayer || !enemyActiveAndVisible || player == null)
        {
            flashlight.SetProximityFlicker(false, 0f);
            return;
        }

        float dist = Vector3.Distance(transform.position, player.position);
        bool shouldFlicker = dist <= proximityFlickerDistance;
        float closeness = shouldFlicker
            ? 1f - Mathf.Clamp01(dist / Mathf.Max(0.01f, proximityFlickerDistance))
            : 0f;

        flashlight.SetProximityFlicker(shouldFlicker, closeness);
    }

    private void CheckAndOpenDoorAhead()
    {
        Vector3 origin = transform.position + Vector3.up * 1.0f;
        if (Physics.SphereCast(origin, 0.35f, transform.forward, out RaycastHit hit, doorCheckDistance, doorLayerMask, QueryTriggerInteraction.Ignore))
        {
            door_data door = hit.collider.GetComponentInParent<door_data>();
            if (door != null && door.isUnlocked && !door.IsOpen)
            {
                door.OpenByEnemy();
            }
        }
    }

    void Update()
    {
        if (player == null) return;
        if (playerCamera == null) playerCamera = Camera.main;

        if (playerHealth != null && playerHealth.IsDead)
        {
            UpdateProximityFlashlightFlicker();
            return;
        }

        if (enableHauntCycle)
        {
            if (currentState == HauntState.WaitingForExit)
            {
                if (corridorGenerator == null) return;

                Vector3 playerXZ = new Vector3(player.position.x, 0f, player.position.z);
                Vector3 startXZ = new Vector3(corridorGenerator.Poz_start_player.x, 0f, corridorGenerator.Poz_start_player.z);

                if (Vector3.Distance(playerXZ, startXZ) > startRoomExitDistance)
                {
                    SetState(HauntState.Cooldown);
                    stateTimer = timeBetweenHaunts;
                }
                UpdateProximityFlashlightFlicker();
                return;
            }

            if (currentState == HauntState.Cooldown)
            {
                stateTimer -= Time.deltaTime;
                if (stateTimer <= 0f)
                {
                    if (TryGetSpawnPoint(out Vector3 spawnPos))
                    {
                        TeleportTo(spawnPos + Vector3.up * spawnHeightOffset);
                        SetEnemyVisible(true);
                        SetState(HauntState.Hunting);
                        stateTimer = hauntDuration;
                    }
                    else
                    {
                        stateTimer = 1.5f;
                    }
                }
                UpdateProximityFlashlightFlicker();
                return;
            }

            if (currentState == HauntState.Hunting)
            {
                stateTimer -= Time.deltaTime;
                if (stateTimer <= 0f)
                {
                    SetEnemyVisible(false);
                    SetState(HauntState.Cooldown);
                    stateTimer = timeBetweenHaunts;
                    notLookingTimer = 0f;
                    UpdateProximityFlashlightFlicker();
                    return;
                }
            }
        }

        UpdateProximityFlashlightFlicker();

        if (controller == null || !controller.enabled) return;

        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;
        else
            verticalVelocity += Physics.gravity.y * Time.deltaTime;

        bool playerIsBlinking = blinkSystem != null && blinkSystem.IsBlinking;
        bool lookingNow = IsPlayerLookingAtMe();

        if (lookingNow)
        {
            notLookingTimer = 0f;
            controller.Move(new Vector3(0f, verticalVelocity, 0f) * Time.deltaTime);
            return;
        }

        if (!playerIsBlinking)
        {
            notLookingTimer += Time.deltaTime;
            if (notLookingTimer < unseenGraceTime)
            {
                controller.Move(new Vector3(0f, verticalVelocity, 0f) * Time.deltaTime);
                return;
            }
        }

        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0f;
        float distance = toPlayer.magnitude;

        if (distance > 0.01f)
        {
            Vector3 moveDir = toPlayer.normalized;
            transform.rotation = Quaternion.LookRotation(moveDir);
            CheckAndOpenDoorAhead();
            Vector3 step = moveDir * (moveSpeed * Time.deltaTime);
            if (step.magnitude > maxMoveStepPerFrame)
                step = step.normalized * maxMoveStepPerFrame;

            step.y = verticalVelocity * Time.deltaTime;
            controller.Move(step);
        }

        if (distance <= attackRange && playerHealth != null)
        {
            playerHealth.TakeDamage(damage);
        }
    }

    bool IsPlayerLookingAtMe()
    {
        if (playerCamera == null)
            return false;

        if (blinkSystem != null && blinkSystem.IsBlinking)
            return false;

        Vector3 camPos = playerCamera.transform.position;
        Vector3[] checkPoints = new Vector3[]
        {
            transform.position + Vector3.up * 0.9f,
            transform.position + Vector3.up * 1.5f
        };

        foreach (Vector3 targetPoint in checkPoints)
        {
            Vector3 toEnemy = targetPoint - camPos;
            float dist = toEnemy.magnitude;

            if (dist < 0.01f)
                return true;

            if (dist > maxSightDistance)
                continue;

            Vector3 dirToEnemy = toEnemy / dist;
            float dot = Vector3.Dot(playerCamera.transform.forward, dirToEnemy);
            if (dot < viewThreshold)
                continue;

            if (Physics.Raycast(camPos, dirToEnemy, out RaycastHit hit, dist, obstacleMask, QueryTriggerInteraction.Ignore))
            {
                bool hitSelf = hit.transform == transform || hit.transform.IsChildOf(transform);
                if (hitSelf)
                    return true;
            }
            else
            {
                return true;
            }
        }

        return false;
    }
}