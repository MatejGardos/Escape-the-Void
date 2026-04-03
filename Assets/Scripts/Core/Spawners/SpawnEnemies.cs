using UnityEngine;

public class SpawnEnemies : MonoBehaviour
{
    public float spawnDistance;
    public float spawnTime;

    public GameObject[] enemyPrefabs;
    public Transform player;
    public Camera mainCamera;
    public ScoreCounter score;
    private InventoryPauseManager pauseManager;


    private float timer;

    private void Awake() {
        timer = 0;
        pauseManager = GameObject.FindObjectOfType<InventoryPauseManager>();
    }

    private void Update() {
        if ( pauseManager.IsPaused() ) return;

        timer += Time.deltaTime;
        if ( timer < spawnTime ) return;
        
        timer = 0;
        int enemyType = Random.Range(0, Unity.Mathematics.math.min(score.GetLevel(), enemyPrefabs.Length) );
        Instantiate(enemyPrefabs[enemyType], GetRandomSpawnPosition(), Quaternion.identity);

    }

    Vector2 GetRandomSpawnPosition()
    {
        Vector3 playerPosition = player.position;

        // Get the camera's view boundaries
        float camHeight = 2f * mainCamera.orthographicSize;
        float camWidth = camHeight * mainCamera.aspect;

        float xMin = playerPosition.x - camWidth / 2 - spawnDistance;
        float xMax = playerPosition.x + camWidth / 2 + spawnDistance;
        float yMin = playerPosition.y - camHeight / 2 - spawnDistance;
        float yMax = playerPosition.y + camHeight / 2 + spawnDistance;

        // Generate random position outside the camera view
        float xPos = 0;
        float yPos = 0;

        // Determine whether to spawn on horizontal or vertical edges
        bool spawnOnHorizontalEdge = Random.value > 0.5f;

        if (spawnOnHorizontalEdge) {
            xPos = Random.Range(xMin, xMax);
            yPos = Random.value > 0.5f ? yMax : yMin;
        } else {
            yPos = Random.Range(yMin, yMax);
            xPos = Random.value > 0.5f ? xMax : xMin;
        }

        return new Vector2(xPos, yPos);
    }

    
}
