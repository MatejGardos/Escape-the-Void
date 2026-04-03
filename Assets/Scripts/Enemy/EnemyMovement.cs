using Unity.Mathematics;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{

    public float movementSpeed;
    public float damage;
    private float originalSpeed;


    private GameObject player;
    private Rigidbody2D rb;
    private SpriteRenderer rend;
    private InventoryPauseManager pauseManager;

    private float slownessTimer = 0;
    private Vector2 movement;

    private void Awake() {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindGameObjectWithTag("Player");
        rend = GetComponentInChildren<SpriteRenderer>();
        pauseManager = GameObject.FindObjectOfType<InventoryPauseManager>();
        originalSpeed = movementSpeed;
    }

    private void Update() {
        if ( pauseManager.IsPaused() ) {
            rb.velocity = Vector2.zero;
            return;
        }
        
        Vector3 direction = player.transform.position - transform.position;
        movement = direction.normalized;


        if ( movement.x > 0.1f)
            transform.GetChild(0).transform.localScale = Vector3.one;
		else if ( movement.x < -0.1f )
            transform.GetChild(0).transform.localScale = new Vector3(-1, 1, 1);

        slownessTimer += Time.deltaTime;
        if ( slownessTimer > 10 )
            movementSpeed = originalSpeed;

        Vector2 velocity = movement * movementSpeed;
        Vector2 velocityChange = velocity - rb.velocity;
        rb.AddForce(velocityChange, ForceMode2D.Force);
    }

    private void OnCollisionEnter2D(Collision2D collision) {
        if ( !collision.gameObject.CompareTag("Player") ) return;

        collision.gameObject.GetComponent<Health>().TakeDamage(damage);
    }

    public void Slowness(float slow) {
        slownessTimer = 0;
        slow = math.max(1 - slow/10, 0.2f);
        movementSpeed *= slow;
        gameObject.transform.GetChild(4).gameObject.GetComponent<ParticleSystem>().Play();
    }

    public void Push( Vector2 direction, int strength ) {
        rb.AddForce(direction * movementSpeed * strength, ForceMode2D.Impulse);
    }

}
