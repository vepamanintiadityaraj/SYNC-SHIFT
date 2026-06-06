using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

public class SyncManager : MonoBehaviour
{
    [Header("Timing")]
    public float allowedDelta = 0.35f;         // max time difference between presses
    public float windowDuration = 0.6f;        // how long we wait for the second press
    public float detectionRadius = 2.0f;       // radius around each player to consider a car "near"

    [Header("Refs")]
    public PlayerMount playerA;                  // assign player transforms
    public PlayerMount playerB;
    public GameObject platform;       

    [Header("Query")]
    public LayerMask carLayer;                 // layer mask for cars (set cars to a dedicated layer)
    public bool debug = true;

    // internal
    private bool waitingForSecond = false;
    private float firstPressTime;
    private int firstPresserId;               // 0 = A, 1 = B

    private bool firstJump = true;

    // call from PlayerInput scripts
    public void RegisterPress(int playerId)
    {
        if (debug) Debug.Log($"SyncManager: RegisterPress from player {playerId}");

        if (!waitingForSecond)
        {
            // First press -> open window
            firstPressTime = Time.time;
            firstPresserId = playerId;
            waitingForSecond = true;
            StartCoroutine(WindowTimeoutCoroutine());
            if (debug) Debug.Log("SyncManager: First press recorded, waiting for second...");
            return;
        }

        // waiting for second press
        float dt = Time.time - firstPressTime;
        if (dt <= allowedDelta)
        {
            // success candidate -> find car and resolve
            if (debug) Debug.Log($"SyncManager: Second press within allowedDelta ({dt:F3}s). Evaluating target...");
            ResolveSyncSuccess();
        }
        else
        {
            // too late, treat as new first press (restart)
            if (debug) Debug.Log($"SyncManager: Second press too late ({dt:F3}s). Restarting window for this press.");
            // Reset to this new press
            StopAllCoroutines();
            waitingForSecond = false;
            RegisterPress(playerId);
        }
    }

    private IEnumerator WindowTimeoutCoroutine()
    {
        float end = Time.time + windowDuration;
        while (Time.time < end)
        {
            yield return null;
        }
        // timed out
        if (waitingForSecond)
        {
            if (debug) Debug.Log("SyncManager: Window timed out -> Sync failed.");
            ResolveSyncFail();
        }
        waitingForSecond = false;
    }

    private void ResolveSyncSuccess()
    {
        waitingForSecond = false;
        StopAllCoroutines();

        Collider carA = FindCarNearPlayer(playerA);
        Collider carB = FindCarNearPlayer(playerB);

        if (carA != null && carB != null)
        {
            if (debug) Debug.Log($"SyncManager: Sync SUCCESS -> CarA: {carA.name}, CarB: {carB.name}");
            var compA = carA.GetComponent<CarInteractable>();
            Transform mountA = null;
            bool reservedA = false;
            if(compA != null)
            {
                reservedA = compA.TryMount(out mountA);
            }

            var compB = carB.GetComponent<CarInteractable>();
            Transform mountB = null;
            bool reservedB = false;
            if(compB != null)
            {
                reservedB = compB.TryMount(out mountB);
            }

            if(reservedA && reservedB)
            {
                var pmA = playerA.GetComponent<PlayerMount>();
                if(pmA != null)
                {
                    StartCoroutine(pmA.MoveToMountAndAttach(mountA, compA));
                }

                var pmB = playerB.GetComponent<PlayerMount>();
                if(pmB != null)
                {
                    StartCoroutine(pmB.MoveToMountAndAttach(mountB, compB));
                }

                if(firstJump)
                {
                    firstJump = false;
                    platform.GetComponent<PlatformRemover>().RemovePlatform();

                }
            }
            else
            {
                // fail and kill
            }

        }
        else
        {
            if (debug) Debug.Log("SyncManager: Sync SUCCESS but one or both players have no nearby car -> treat as fail.");
            ResolveSyncFail();
        }
    }

    private void Fail(Transform player)
    {
        // add fail logic
    }

    private void ResolveSyncFail()
    {
        waitingForSecond = false;
        StopAllCoroutines();
        if (debug) Debug.Log("SyncManager: Sync FAILED.");
    }
    private Collider FindCarNearPlayer(PlayerMount player)
    {
        if (player == null) return null;
        // Use OverlapSphere 
        Collider[] hits = Physics.OverlapSphere(player.gameObject.transform.position, detectionRadius, carLayer.value);
        if (hits == null || hits.Length == 0) return null;

        Collider chosen = null;
        float best = float.MaxValue;
        foreach (var h in hits)
        {
            if (h == player.currentCar.gameObject.GetComponent<Collider>()) continue; // ignore currently mounted car

            float d = Vector3.Distance(h.transform.position, player.gameObject.transform.position);
            if (d < best)
            {
                best = d;
                chosen = h;
            }
        }
        return chosen;
    }



    private void OnDrawGizmosSelected()
    {
        if (!debug || playerA == null || playerB == null) return;
        Gizmos.color = Color.yellow;
        Vector3 mid = (playerA.gameObject.transform.position + playerB.gameObject.transform.position) * 0.5f;
        Gizmos.DrawWireSphere(playerA.gameObject.transform.position, detectionRadius);
        Gizmos.DrawWireSphere(playerB.gameObject.transform.position, detectionRadius);
    }
}
