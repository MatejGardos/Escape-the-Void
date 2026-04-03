using UnityEngine;

public class PlantSpawner : MonoBehaviour
{
    public float spawnDistance;
    public float spawnTime;

     public GameObject[] plantPrefabs;
    public Transform player;
    public Camera mainCamera;
    private InventoryPauseManager pauseManager;


    private float timer;

    private void Awake() {
        timer = 0;
        pauseManager = GameObject.FindObjectOfType<InventoryPauseManager>();
    }

    private void Update() {
        if ( pauseManager.IsPaused() ) return;

        timer += Time.deltaTime;
        if ( timer < spawnTime) return;
        
        timer = 0;
        int plantType = Random.Range(0, plantPrefabs.Length );
        Instantiate(plantPrefabs[plantType], GetRandomSpawnPosition(), Quaternion.identity);
    }

    /* Outside od the camear window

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
    } */

    // Inside od the camear window
    Vector2 GetRandomSpawnPosition() {
        Vector3 playerPosition = player.position;

        // Get the camera's view boundaries
        float camHeight = 2f * mainCamera.orthographicSize;
        float camWidth = camHeight * mainCamera.aspect;

        // Calculate boundaries for spawning within the camera view
        float xMin = playerPosition.x - camWidth / 2;
        float xMax = playerPosition.x + camWidth / 2;
        float yMin = playerPosition.y - camHeight / 2;
        float yMax = playerPosition.y + camHeight / 2;

        // Generate random position inside the camera view
        float xPos = Random.Range(xMin, xMax);
        float yPos = Random.Range(yMin, yMax);

        // Return the generated position as a Vector2
        return new Vector2(xPos, yPos);
    }

}
