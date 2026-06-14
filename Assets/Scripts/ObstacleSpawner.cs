using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

/// <summary>
/// Spawns obstacle objects (cones, rocks, oil spills) onto active road chunks.
/// Called by WorldSpawner when new chunks appear.
/// </summary>
public class ObstacleSpawner : MonoBehaviour
{
    [Header("Obstacle Prefabs")]
    public GameObject conePrefab;
    public GameObject rockPrefab;
    public GameObject oilSpillPrefab;

    [Header("Settings")]
    public WorldSpawner worldSpawner;
    public float spawnChance = 0.04f;   // per road tile
    [Range(0f, 1f)]
    public float coneWeight  = 0.45f;
    [Range(0f, 1f)]
    public float rockWeight  = 0.25f;
    // remainder is oil spill

    // Track which chunks we've already seeded so we don't double-spawn
    HashSet<Vector2Int> seededChunks = new HashSet<Vector2Int>();

    void Update()
    {
        if (worldSpawner == null) return;
        foreach (var kvp in worldSpawner.GetActiveChunks())
        {
            if (!seededChunks.Contains(kvp.Key))
            {
                SeedChunk(kvp.Key, kvp.Value);
                seededChunks.Add(kvp.Key);
            }
        }

        // Clean up entries for removed chunks
        seededChunks.RemoveWhere(c => !worldSpawner.IsChunkActive(c));
    }

    void SeedChunk(Vector2Int coord, GameObject chunk)
    {
        if (chunk == null) return;
        Tilemap road = chunk.transform.Find("Road")?.GetComponent<Tilemap>();
        if (road == null) return;

        foreach (Vector3Int cell in road.cellBounds.allPositionsWithin)
        {
            if (!road.HasTile(cell)) continue;
            if (Random.value > spawnChance) continue;

            Vector3 pos = road.GetCellCenterWorld(cell);
            GameObject prefab = PickPrefab();
            if (prefab != null)
            {
                GameObject obs = Instantiate(prefab, pos, Quaternion.identity, chunk.transform);
                // Random rotation for visual variety
                obs.transform.rotation = Quaternion.Euler(0, 0, Random.Range(0, 360));
            }
        }
    }

    GameObject PickPrefab()
    {
        float r = Random.value;
        if (r < coneWeight && conePrefab != null) return conePrefab;
        if (r < coneWeight + rockWeight && rockPrefab != null) return rockPrefab;
        if (oilSpillPrefab != null) return oilSpillPrefab;
        return conePrefab;
    }
}
