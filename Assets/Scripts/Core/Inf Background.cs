using UnityEngine;

public class InfBackground : MonoBehaviour
{
    [SerializeField] private GameObject[] tiles;
    [SerializeField] private GameObject player;
    [SerializeField] private Vector2 tileSize;
    private GameObject currentTile = null;

    private Vector3 previousTilePos;
    private bool playerHasMoved = false;

    private void Start() {
        previousTilePos = player.transform.position;
        // Set the initial tile the player is standing on
    }

    private void FixedUpdate() {
        // If the player has moved to a new tile, reposition the tiles to keep the player centered
        if (playerHasMoved) {
            playerHasMoved = false;
            ShiftTiles();
            previousTilePos = currentTile.transform.position;
        }
    }

    private void OnTriggerStay2D(Collider2D other) {
        // Check if the collider the player is overlapping is one of the tiles
        foreach (GameObject tile in tiles) {
            if (other.gameObject == tile) {
                if (tile != currentTile) {
                    currentTile = tile;
                    playerHasMoved = true;
                }
                break;
            }
        }
    }

    private void ShiftTiles() {
        Vector3 tilePos = currentTile.transform.position;
        Vector3 delta = tilePos - previousTilePos;

        // Check if the player has moved horizontally (left/right)
        if (Mathf.Abs(delta.x) > 0) {
            float directionX = Mathf.Sign(delta.x); // 1 if player moved right, -1 if left
            ShiftTilesHorizontally(directionX);
        }

        // Check if the player has moved vertically (up/down)
        if (Mathf.Abs(delta.y) > 0) {
            float directionY = Mathf.Sign(delta.y); // 1 if player moved up, -1 if down
            ShiftTilesVertically(directionY);
        }
    }

    private void ShiftTilesHorizontally(float directionX) {
        foreach (GameObject tile in tiles) {
            Vector3 tilePos = tile.transform.position;

            // Adjust the boundaries so the tiles wrap correctly
            if (directionX > 0 && tilePos.x < player.transform.position.x - tileSize.x) {
                tile.transform.position = new Vector3(tilePos.x + tileSize.x * 3, tilePos.y, tilePos.z);
            }
            else if (directionX < 0 && tilePos.x > player.transform.position.x + tileSize.x) {
                tile.transform.position = new Vector3(tilePos.x - tileSize.x * 3, tilePos.y, tilePos.z);
            }
        }
    }

    private void ShiftTilesVertically(float directionY) {
        foreach (GameObject tile in tiles) {
            Vector3 tilePos = tile.transform.position;

            // Adjust the boundaries so the tiles wrap correctly
            if (directionY > 0 && tilePos.y < player.transform.position.y - tileSize.y) {
                tile.transform.position = new Vector3(tilePos.x, tilePos.y + tileSize.y * 3, tilePos.z);
            }
            else if (directionY < 0 && tilePos.y > player.transform.position.y + tileSize.y) {
                tile.transform.position = new Vector3(tilePos.x, tilePos.y - tileSize.y * 3, tilePos.z);
            }
        }
    }
}
