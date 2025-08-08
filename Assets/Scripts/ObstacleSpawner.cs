using UnityEngine;
using System.Collections;
using TMPro;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("Obstacle Settings")]
    public GameObject[] obstacles;             // Array of obstacle prefabs
    public float minSpawnInterval = 0.5f;      // Minimum spawn time
    public float maxSpawnInterval = 2f;        // Maximum spawn time
    public float spawnY = 0.5f;                // Y position of spawn
    public float minX = -1.25f;                // Min X spawn position
    public float maxX = 1.25f;                 // Max X spawn position

    [Header("Movement Settings")]
    public float startSpeed = 1f;              // Starting  speed
    public float speedIncrement = 0.1f;        // Speed increment after each spawn

    private float currentSpeed;
    public TMP_Text gameSpeed;

    void Start()
    {
        currentSpeed = startSpeed;
        StartCoroutine(SpawnObstacles());
    }

    IEnumerator SpawnObstacles()
    {
        while (true)
        {
            // Wait for random time
            float waitTime = Random.Range(minSpawnInterval, maxSpawnInterval);
            yield return new WaitForSeconds(waitTime);

            // Check if obstacle array has entries
            if (obstacles.Length == 0) yield break;

            // Random obstacle from array
            GameObject prefab = obstacles[Random.Range(0, obstacles.Length)];

            // Random spawn position
            float randomX = Random.Range(minX, maxX);
            Vector3 spawnPos = new Vector3(randomX, spawnY, transform.position.z);

            // Spawn obstacle
            GameObject newObstacle = Instantiate(prefab, spawnPos, Quaternion.identity);

            // Start movement coroutine on that obstacle
            StartCoroutine(MoveUpward(newObstacle, currentSpeed));

            // Increase speed for next spawn
            currentSpeed += speedIncrement;

        }
    }

    private void Update()
    {
        gameSpeed.text = "Game Speed :  " + currentSpeed.ToString("F2");

    }

    IEnumerator MoveUpward(GameObject obj, float speed)
    {
        while (obj != null)
        {
            obj.transform.Translate(Vector3.back * speed * Time.deltaTime);

            // Optional: destroy if it goes too high
            if (obj.transform.position.y > 10f)
            {
                Destroy(obj);
                yield break;
            }

            yield return null;
        }
    }

   
}
