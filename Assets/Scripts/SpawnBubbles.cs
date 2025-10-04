using UnityEngine;
using System.Collections.Generic;

public class BubbleSpawner : MonoBehaviour
{
    [Header("Common Spawn Area Settings")]
    public float xRange = 10f;
    public float zRange = 10f;

    [Header("Bubble Type 1 Settings")]
    public GameObject bubblePrefab1;
    public float noSpawnRadius1 = 2f;
    public float minSpawnTime1 = 1f;
    public float maxSpawnTime1 = 3f;
    public int maxBubbles1 = 10;

    [Header("Bubble Type 2 Settings")]
    public GameObject bubblePrefab2;
    public float noSpawnRadius2 = 2f;
    public float minSpawnTime2 = 1f;
    public float maxSpawnTime2 = 3f;
    public int maxBubbles2 = 10;
    public int totalMaxBubbles2 = 50; // NEW: Maximum number of type 2 bubbles that can spawn over time.

    private float nextSpawnTime1;
    private float nextSpawnTime2;
    private int totalBubblesSpawned2 = 0; // NEW: Counter to track total type 2 bubbles spawned.

    private List<GameObject> activeBubbles1 = new List<GameObject>();
    private List<GameObject> activeBubbles2 = new List<GameObject>();

    private void Start()
    {
        SetNextSpawnTime(1);
        SetNextSpawnTime(2);
    }

    private void Update()
    {
        // Handle spawning for bubble type 1
        if (Time.time >= nextSpawnTime1 && activeBubbles1.Count < maxBubbles1)
        {
            SpawnBubble(1);
            SetNextSpawnTime(1);
        }

        // Handle spawning for bubble type 2 (with total spawn limit)
        if (Time.time >= nextSpawnTime2 && activeBubbles2.Count < maxBubbles2 && totalBubblesSpawned2 < totalMaxBubbles2)
        {
            SpawnBubble(2);
            SetNextSpawnTime(2);
        }

        // Clean up destroyed bubbles from their respective lists
        activeBubbles1.RemoveAll(bubble => bubble == null);
        activeBubbles2.RemoveAll(bubble => bubble == null);
    }

    private void SpawnBubble(int bubbleType)
    {
        Vector3 randomPosition = GetRandomSpawnPosition();

        // Check if the position is valid for the given bubble type
        if (IsPositionValid(randomPosition, bubbleType))
        {
            GameObject bubblePrefab = (bubbleType == 1) ? bubblePrefab1 : bubblePrefab2;
            List<GameObject> activeBubbles = (bubbleType == 1) ? activeBubbles1 : activeBubbles2;

            GameObject bubble = Instantiate(bubblePrefab, randomPosition, Quaternion.identity);
            activeBubbles.Add(bubble);

            // Increment the total spawned count for type 2 bubbles
            if (bubbleType == 2)
            {
                totalBubblesSpawned2++;
            }
        }
    }

    private Vector3 GetRandomSpawnPosition()
    {
        float x = transform.position.x + Random.Range(-xRange, xRange);
        float z = transform.position.z + Random.Range(-zRange, zRange);
        return new Vector3(x, transform.position.y, z);
    }

    private bool IsPositionValid(Vector3 position, int bubbleType)
    {
        float noSpawnRadius = (bubbleType == 1) ? noSpawnRadius1 : noSpawnRadius2;

        // Check for overlaps with bubbles of type 1
        foreach (GameObject bubble in activeBubbles1)
        {
            if (bubble != null && Vector3.Distance(position, bubble.transform.position) < noSpawnRadius)
                return false;
        }

        // Check for overlaps with bubbles of type 2
        foreach (GameObject bubble in activeBubbles2)
        {
            if (bubble != null && Vector3.Distance(position, bubble.transform.position) < noSpawnRadius)
                return false;
        }

        return true;
    }

    private void SetNextSpawnTime(int bubbleType)
    {
        if (bubbleType == 1)
        {
            nextSpawnTime1 = Time.time + Random.Range(minSpawnTime1, maxSpawnTime1);
        }
        else if (bubbleType == 2)
        {
            nextSpawnTime2 = Time.time + Random.Range(minSpawnTime2, maxSpawnTime2);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Vector3 center = transform.position;
        Vector3 size = new Vector3(xRange * 2, 0.1f, zRange * 2);
        Gizmos.DrawWireCube(center, size);
    }
}
