using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Projectile : MonoBehaviour
{
    public float timeToLive;
    public float damage;
    public int pierce;
    [SerializeField] private AudioClip explosionSound;

    private Rigidbody2D rb;
    private SpriteRenderer rend;
    private Dictionary<string, int> properties = null;
    private float timer;
    private int piercedEnemies;

    private void Awake() {
        rb = GetComponent<Rigidbody2D>();
        rend = GetComponent<SpriteRenderer>();
        timer = Time.time;
    }

    private void Update() {
        if ( Time.time > timer + timeToLive)
            Destroy(gameObject);

        if ( pierce <= piercedEnemies )
            Destroy(gameObject);
    }

    private void OnTriggerEnter2D( Collider2D collider) {
        if ( !collider.CompareTag("Enemy") ) return;

        Effects(collider);
        collider.GetComponent<Health>().TakeDamage(damage);
        Vector2 hitDirection = (collider.transform.position - transform.position).normalized;
        collider.GetComponent<EnemyMovement>().Push(hitDirection, 3);
        piercedEnemies++;

        if ( properties != null && properties["explosion"] != 0 )
            StartCoroutine(Explosion());
    } 

    public void GetProperties(Dictionary<string, int> _properties, Color _color) {
        rend.color = _color;
        transform.GetComponentInChildren<Light2D>().color = _color;
        properties = _properties;

        pierce += properties["pierce"];
        damage += properties["pierce"];
    }

    private void Effects( Collider2D collider) {
        Health health = collider.GetComponent<Health>();

        if ( properties != null ) {
            if ( properties["poison"] != 0 )
                health.Poison(properties["poison"]);
            if ( properties["freeze"] != 0 )
                collider.gameObject.GetComponent<EnemyMovement>().Slowness(properties["freeze"]);
        }
    }

    private IEnumerator Explosion() {
        //SoundManager.instance.PlaySound(explosionSound, 0.2f);
        rend.enabled = false;
        rb.velocity = Vector2.zero;
        float radius = properties["explosion"] * 2;
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, radius);

         foreach (Collider2D collider in colliders)
        {
            if (collider.CompareTag("Enemy") && gameObject != collider ) {
                collider.GetComponent<Health>().TakeDamage(damage);
                Effects(collider);
            }
        }

        GetComponentInChildren<ParticleSystem>().Play();
        yield return new WaitForSeconds(0.5f);
        Destroy(gameObject);
    }

}
