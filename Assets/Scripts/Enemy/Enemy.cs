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
    public bool drawSightDebugRay = true;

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

    [Header("Debug / Test Mode")]
    public bool debugSpawnNearPlayerInRoom = false;
    public float debugSpawnOffsetDistance = 3.0f;
    public bool enableDebugLogs = true;

    [Header("Door Opening")]
    public float doorCheckDistance = 1.6f;
    public LayerMask doorLayerMask = ~0;

    [Header("Screen Dim Flicker on Spawn")]
    public CanvasGroup screenDimOverlay;
    public bool dimScreenOnSpawn = true;
    [Range(0f, 1f)]
    public float maxDimAlpha = 0.85f;
    public float dimInDuration = 0.08f;
    public float dimHoldDuration = 0.08f;
    public float dimOutDuration = 0.25f;

    private Transform player;
    private Camera playerCamera;
    private PlayerHealth playerHealth;
    private CharacterController controller;
    private float verticalVelocity = 0f;

    private HauntState currentState = HauntState.WaitingForExit;
    private float stateTimer = 0f;
    private float notLookingTimer = 0f;
    private bool? lastLookingState = null;
    private string lastBlockReason = "";

    private float dimTimer = 0f;
    private float currentDimAlpha = 0f;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    void Start()
    {
        playerCamera = Camera.main;

        if (corridorGenerator == null)
            corridorGenerator = FindFirstObjectByType<korytarzInstantiate>();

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

        if (screenDimOverlay != null)
        {
            screenDimOverlay.alpha = 0f;
            screenDimOverlay.blocksRaycasts = false;
            screenDimOverlay.interactable = false;
        }

        currentState = enableHauntCycle ? HauntState.WaitingForExit : HauntState.Hunting;
        stateTimer = timeBetweenHaunts;
        SetEnemyVisible(!enableHauntCycle);
    }

    void LogDebug(string msg)
    {
        if (enableDebugLogs)
            Debug.Log($"[EnemyDebug] {msg}");
    }

    void SetState(HauntState nextState)
    {
        if (currentState != nextState)
        {
            LogDebug($"State change: {currentState} -> {nextState}");
            currentState = nextState;
        }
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

        LogDebug($"TeleportTo -> {targetPosition}");
    }

    bool TryGetSpawnPoint(out Vector3 result)
    {
        result = Vector3.zero;
        if (player == null) return false;

        if (debugSpawnNearPlayerInRoom)
        {
            Vector3 forwardFlat = player.forward;
            forwardFlat.y = 0f;
            if (forwardFlat.sqrMagnitude < 0.001f) forwardFlat = Vector3.forward;
            forwardFlat.Normalize();

            result = player.position + forwardFlat * debugSpawnOffsetDistance;
            result.y = player.position.y;
            return true;
        }

        if (corridorGenerator == null) return false;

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

    void TriggerScreenDim()
    {
        if (!dimScreenOnSpawn || screenDimOverlay == null) return;
        dimTimer = 0.0001f;
    }

    void UpdateScreenDim()
    {
        if (screenDimOverlay == null) return;

        if (dimTimer <= 0f)
        {
            if (currentDimAlpha != 0f)
            {
                currentDimAlpha = 0f;
                screenDimOverlay.alpha = 0f;
            }
            return;
        }

        dimTimer += Time.deltaTime;
        float totalDuration = dimInDuration + dimHoldDuration + dimOutDuration;

        if (dimTimer <= dimInDuration)
        {
            float t = dimInDuration > 0f ? Mathf.Clamp01(dimTimer / dimInDuration) : 1f;
            currentDimAlpha = Mathf.Lerp(0f, maxDimAlpha, t);
        }
        else if (dimTimer <= dimInDuration + dimHoldDuration)
        {
            currentDimAlpha = maxDimAlpha;
        }
        else if (dimTimer <= totalDuration)
        {
            float t = dimOutDuration > 0f ? Mathf.Clamp01((dimTimer - dimInDuration - dimHoldDuration) / dimOutDuration) : 1f;
            currentDimAlpha = Mathf.Lerp(maxDimAlpha, 0f, t);
        }
        else
        {
            dimTimer = 0f;
            currentDimAlpha = 0f;
        }

        screenDimOverlay.alpha = currentDimAlpha;
    }

    private void CheckAndOpenDoorAhead()
    {
        Vector3 origin = transform.position + Vector3.up * 1.0f;
        if (Physics.SphereCast(origin, 0.35f, transform.forward, out RaycastHit hit, 1.6f))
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
        UpdateScreenDim();

        if (player == null) return;
        if (playerCamera == null) playerCamera = Camera.main;

        if (enableHauntCycle)
        {
            if (currentState == HauntState.WaitingForExit)
            {
                if (debugSpawnNearPlayerInRoom)
                {
                    SetState(HauntState.Cooldown);
                    stateTimer = 1f;
                    return;
                }

                if (corridorGenerator == null) return;

                Vector3 playerXZ = new Vector3(player.position.x, 0f, player.position.z);
                Vector3 startXZ = new Vector3(corridorGenerator.Poz_start_player.x, 0f, corridorGenerator.Poz_start_player.z);

                if (Vector3.Distance(playerXZ, startXZ) > startRoomExitDistance)
                {
                    SetState(HauntState.Cooldown);
                    stateTimer = timeBetweenHaunts;
                }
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
                        TriggerScreenDim();
                    }
                    else
                    {
                        stateTimer = 1.5f;
                    }
                }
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
                    return;
                }
            }
        }

        if (controller == null || !controller.enabled) return;

        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;
        else
            verticalVelocity += Physics.gravity.y * Time.deltaTime;

        bool playerIsBlinking = blinkSystem != null && blinkSystem.IsBlinking;
        bool lookingNow = IsPlayerLookingAtMe();

        if (!lastLookingState.HasValue || lastLookingState.Value != lookingNow)
        {
            lastLookingState = lookingNow;
            LogDebug($"Looking={lookingNow}, blinking={playerIsBlinking}, dist={Vector3.Distance(transform.position, player.position):F2} ({lastBlockReason})");
        }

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
            LogDebug($"Attack triggered at dist={distance:F2}");
            playerHealth.TakeDamage(damage);
        }
    }

    bool IsPlayerLookingAtMe()
    {
        if (playerCamera == null)
        {
            lastBlockReason = "noCamera";
            return false;
        }

        if (blinkSystem != null && blinkSystem.IsBlinking)
        {
            lastBlockReason = "blinking";
            return false;
        }

        Vector3 camPos = playerCamera.transform.position;
        Vector3[] checkPoints = new Vector3[]
        {
            transform.position + Vector3.up * 0.9f,
            transform.position + Vector3.up * 1.5f
        };

        string lastReason = "";

        foreach (Vector3 targetPoint in checkPoints)
        {
            Vector3 toEnemy = targetPoint - camPos;
            float dist = toEnemy.magnitude;

            if (dist < 0.01f)
            {
                lastBlockReason = "ok_close";
                return true;
            }

            if (dist > maxSightDistance)
            {
                lastReason = $"tooFar({dist:F1}>{maxSightDistance})";
                continue;
            }

            Vector3 dirToEnemy = toEnemy / dist;
            float dot = Vector3.Dot(playerCamera.transform.forward, dirToEnemy);
            if (dot < viewThreshold)
            {
                lastReason = $"angle(dot={dot:F2}<{viewThreshold})";
                continue;
            }

            if (Physics.Raycast(camPos, dirToEnemy, out RaycastHit hit, dist, obstacleMask, QueryTriggerInteraction.Ignore))
            {
                bool hitSelf = hit.transform == transform || hit.transform.IsChildOf(transform);
                if (drawSightDebugRay)
                    Debug.DrawLine(camPos, hit.point, hitSelf ? Color.green : Color.red);

                if (hitSelf)
                {
                    lastBlockReason = "ok_hitSelf";
                    return true;
                }

                string rootName = hit.transform.root != null ? hit.transform.root.name : "none";
                int hitLayer = hit.collider != null ? hit.collider.gameObject.layer : hit.transform.gameObject.layer;
                lastReason = $"hit:{hit.transform.name}(root:{rootName},layer:{LayerMask.LayerToName(hitLayer)})";
            }
            else
            {
                if (drawSightDebugRay)
                    Debug.DrawLine(camPos, targetPoint, Color.green);
                lastBlockReason = "ok_clear";
                return true;
            }
        }

        lastBlockReason = lastReason;
        return false;
    }
}