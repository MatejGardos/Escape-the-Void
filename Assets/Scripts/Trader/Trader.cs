using System.Collections;
using UnityEngine;

public class Trader : MonoBehaviour
{
    public float stayTime;
    public float travelDistance;
    public float travelSpeed;

    private InventoryPauseManager pauseManager;


    private float timer;
    private void Awake() {
        timer = 0;
        pauseManager = GameObject.FindObjectOfType<InventoryPauseManager>();
    }

    private void Start() {
        StartCoroutine(Entry());
    }

    private void Update() {
        if ( pauseManager.IsPaused() ) return;
        
        timer += Time.deltaTime;
        if ( timer > stayTime ) 
            StartCoroutine(Leave());

    }

    private IEnumerator Entry() {
        Vector3 startPosition = transform.position;
        Vector3 targetPosition = startPosition + Vector3.left * travelDistance;
        float elapsedTime = 0f;

        while (elapsedTime < travelDistance / travelSpeed) {
            transform.position = Vector3.Lerp(startPosition, targetPosition, elapsedTime / (travelDistance / travelSpeed));
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        transform.position = targetPosition;
    }

    public IEnumerator Leave() {
        Vector3 startPosition = transform.position;
        Vector3 targetPosition = startPosition + Vector3.left * travelDistance;
        float elapsedTime = 0f;

        while (elapsedTime < travelDistance / travelSpeed) {
            transform.position = Vector3.Lerp(startPosition, targetPosition, elapsedTime / (travelDistance / travelSpeed));
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        transform.position = targetPosition;

        Destroy(gameObject);
    }
}
