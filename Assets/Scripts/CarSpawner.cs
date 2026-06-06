using UnityEngine;

public class CarSpawner : MonoBehaviour
{
    public GameObject carPrefab;

    [Header("Spawn Settings")]
    public float spawnZ = 40f;
    public float spawnGap = 4.5f;      // slightly tighter
    public float offsetB = 2.5f;       // half-car stagger

    [Header("Lane Speeds")]
    public float slowSpeed = 8f;       // outer lanes
    public float fastSpeed = 11f;      // center lanes

    // Lane positions
    private readonly float[] lanes = { -5f, -2.5f, 2.5f, 5f };

    // Per-lane next spawn position
    private float[] nextSpawnZ;

    // Base speed reference for spawn timing
    private const float BASE_SPEED = 10f;

    void Start()
    {
        nextSpawnZ = new float[4];

        // Stagger pattern (clean base)
        nextSpawnZ[0] = spawnZ;              // A
        nextSpawnZ[1] = spawnZ + offsetB;    // B
        nextSpawnZ[2] = spawnZ + offsetB;    // B
        nextSpawnZ[3] = spawnZ;              // A
    }

    void Update()
    {
        for (int i = 0; i < lanes.Length; i++)
        {
            if (nextSpawnZ[i] <= spawnZ)
            {
                SpawnCar(i);

                // Slight randomness (10%)
                nextSpawnZ[i] += Random.Range(spawnGap * 0.9f, spawnGap * 1.1f);
            }

            // Move spawn window backward (based on base speed)
            nextSpawnZ[i] -= BASE_SPEED * Time.deltaTime;
        }
    }

    void SpawnCar(int laneIndex)
    {
        Vector3 pos = new Vector3(
            lanes[laneIndex],
            0.7f,
            nextSpawnZ[laneIndex]
        );

        GameObject car = Instantiate(carPrefab, pos, Quaternion.identity);

        // Assign lane speed
        float laneSpeed = (laneIndex == 1 || laneIndex == 2) ? fastSpeed : slowSpeed;

        car.GetComponent<CarMover>().SetSpeed(laneSpeed);
    }
}