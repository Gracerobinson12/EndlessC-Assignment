using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

/// <summary>
/// Controls the full pickup -> delivery loop.
/// Phase 0 = waiting to pick up package
/// Phase 1 = carrying package, waiting to deliver
/// </summary>
public class DeliveryManager : MonoBehaviour
{
    public enum DeliveryPhase { WaitingForPickup, CarryingPackage }

    [Header("References")]
    public Transform player;
    public WorldSpawner worldSpawner;

    [Header("Package")]
    public GameObject packageObject;

    [Header("Delivery Target")]
    public GameObject deliveryTargetObject;

    [Header("Arrow")]
    public TargetArrow arrowScript;

    [Header("Distances")]
    public float collectDistance = 1.2f;
    public float minSpawnDistance = 10f;

    DeliveryPhase phase = DeliveryPhase.WaitingForPickup;

    void Start()
    {
        if (deliveryTargetObject != null) deliveryTargetObject.SetActive(false);
        Invoke(nameof(InitialSpawn), 0.15f);
    }

    void InitialSpawn()
    {
        SpawnOnRoad(packageObject, true);
        packageObject.SetActive(true);
        SetArrowTarget(packageObject.transform);
    }

    void Update()
    {
        if (player == null || worldSpawner == null) return;
        if (GameManager.Instance != null && !GameManager.Instance.IsGameActive()) return;

        if (phase == DeliveryPhase.WaitingForPickup)
        {
            if (packageObject != null && packageObject.activeSelf)
            {
                // Relocate if chunk unloaded
                Vector2Int coord = worldSpawner.WorldToGrid(packageObject.transform.position);
                if (!worldSpawner.IsChunkActive(coord))
                    SpawnOnRoad(packageObject, false);

                if (Vector3.Distance(player.position, packageObject.transform.position) < collectDistance)
                    PickUpPackage();
            }
        }
        else // CarryingPackage
        {
            if (deliveryTargetObject != null && deliveryTargetObject.activeSelf)
            {
                Vector2Int coord = worldSpawner.WorldToGrid(deliveryTargetObject.transform.position);
                if (!worldSpawner.IsChunkActive(coord))
                    SpawnOnRoad(deliveryTargetObject, false);

                if (Vector3.Distance(player.position, deliveryTargetObject.transform.position) < collectDistance)
                    CompleteDelivery();
            }
        }
    }

    void PickUpPackage()
    {
        phase = DeliveryPhase.CarryingPackage;
        packageObject.SetActive(false);

        // Spawn delivery target far from player
        SpawnOnRoad(deliveryTargetObject, false);
        deliveryTargetObject.SetActive(true);
        SetArrowTarget(deliveryTargetObject.transform);

        GameManager.Instance?.OnPackagePickedUp();
    }

    void CompleteDelivery()
    {
        phase = DeliveryPhase.WaitingForPickup;
        deliveryTargetObject.SetActive(false);

        // Spawn new package
        SpawnOnRoad(packageObject, false);
        packageObject.SetActive(true);
        SetArrowTarget(packageObject.transform);

        GameManager.Instance?.OnDeliveryComplete();
    }

    void SpawnOnRoad(GameObject obj, bool ignoreDistance)
    {
        List<Vector3> candidates = new List<Vector3>();

        foreach (var kvp in worldSpawner.GetActiveChunks())
        {
            GameObject chunk = kvp.Value;
            if (chunk == null) continue;

            if (!ignoreDistance && Vector3.Distance(player.position, chunk.transform.position) < minSpawnDistance)
                continue;

            Tilemap road = chunk.transform.Find("Road")?.GetComponent<Tilemap>();
            if (road == null) continue;

            foreach (Vector3Int cell in road.cellBounds.allPositionsWithin)
            {
                if (road.HasTile(cell))
                    candidates.Add(road.GetCellCenterWorld(cell));
            }
        }

        if (candidates.Count == 0)
        {
            Debug.LogWarning("DeliveryManager: No road tile candidates found.");
            return;
        }

        obj.transform.position = candidates[Random.Range(0, candidates.Count)];
    }

    void SetArrowTarget(Transform t)
    {
        if (arrowScript != null)
            arrowScript.target = t;
    }
}
