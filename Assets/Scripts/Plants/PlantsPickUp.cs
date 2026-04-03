using System.Collections;
using UnityEngine;

public class PlantsPickUp : MonoBehaviour
{
    [SerializeField] private AudioClip pickUpSound;
    private Hints hints = null;

    private PlayerMovement player;
    private SpriteRenderer rend;
    private SpawnIngredient spawnIngredient;

    private bool inRange = false;
    private bool showing = false;

    private void Awake() {
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerMovement>();
        rend = GetComponentInChildren<SpriteRenderer>();
        spawnIngredient = GameObject.FindObjectOfType<SpawnIngredient>();
        hints = GameObject.FindObjectOfType<Hints>();
    }
    private void Update() {
        if ( inRange && !showing )
            StartCoroutine(ShowInRange());
        
        if ( player.CanPickUp() && inRange ) {
            hints.DisableE();
            SoundManager.instance.PlaySound(pickUpSound);
            Destroy(gameObject);
            spawnIngredient.CreateIngredient( gameObject.name );
        }
    }

    private IEnumerator ShowInRange() {
        showing = true;
        rend.color = new Color(0.75f, 0.75f, 0.75f, 1); // light gray
        yield return new WaitForSeconds( 0.5f );
        rend.color = Color.white;
        yield return new WaitForSeconds( 0.5f );
        showing = false;
    }

    private void OnTriggerEnter2D (Collider2D collider) {
        if ( collider.gameObject.CompareTag("Player") ){
            inRange = true;
            hints.EnableE();
        }
    }

    private void OnTriggerExit2D (Collider2D collider) {
        if ( collider.gameObject.CompareTag("Player") ) {
            inRange = false;
            hints.DisableE();
        }
    }
}
