using Unity.Mathematics;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public float followSpeed;
    public float yOffset;
    public float xOffset;

    public Transform player;
    private InventoryPauseManager pauseManager;


    private void Awake() {
        pauseManager = GameObject.FindObjectOfType<InventoryPauseManager>();
    }
        
    private void Update() {
        if ( pauseManager.IsPaused() ) return;

        Vector3 newPos = new Vector3(player.position.x + math.sign(player.transform.localScale.x) * xOffset,
                                     player.position.y + yOffset,
                                     -10);
        transform.position = Vector3.Slerp(transform.position, newPos, followSpeed * Time.deltaTime);
    }
}
