using UnityEngine;

public class TraderSpawner : MonoBehaviour
{
    public float spawnDistance;
    public float spawnTime;

     public GameObject trader;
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
        if ( timer < spawnTime ) return;
        
        timer = 0;
        Instantiate(trader, GetRandomSpawnPosition(), Quaternion.identity);
    }

    Vector2 GetRandomSpawnPosition(){
        Vector3 playerPosition = player.position;

        // Get the camera's view boundaries
        float camHeight = 2f * mainCamera.orthographicSize;
        float camWidth = camHeight * mainCamera.aspect;

        // Set spawn position to the right of the player
        float xPos = playerPosition.x + camWidth / 2 + spawnDistance;
        float yMin = playerPosition.y - camHeight / 2; // Bottom edge of the camera view
        float yMax = playerPosition.y + camHeight / 2; // Top edge of the camera view

        float yPos = Random.Range(yMin, yMax);

        return new Vector2(xPos, yPos);
    }
}
