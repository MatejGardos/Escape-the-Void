using UnityEngine;

public class Health : MonoBehaviour
{   
    public float maxHealth;
    public float health { get; private set; }
    public int scorePoints = 0;
    public float detectionRadius = 0;
    [SerializeField] private AudioClip hurtSound;
    [SerializeField] private UIManager uiManager;

    private ScoreCounter score;
    private float poisonDamage = 0;
    private float poisonTimer = 0;
    private int poisonTicks = 0;

    private void Awake() {
        score = GameObject.FindGameObjectWithTag("Score").GetComponent<ScoreCounter>();
        float multiplier = score.GetScore() / 400 + 1;
        health = maxHealth * multiplier;
    }

    private void Update() {

        if ( gameObject.CompareTag("Player") ) return;

        if ( poisonTicks >= 0 && poisonTimer > 1) {
            TakeDamage(poisonDamage);
            poisonTimer = 0;
            poisonTicks--;
        } 

        poisonTimer += Time.deltaTime;
    }

    public void TakeDamage( float damage ) {
        health -= damage;

        if ( gameObject.CompareTag("Player")) {
            SoundManager.instance.PlaySound(hurtSound);
            ProtectiveCircle();
            score.ResetMultiplier();
        }

        if ( health <= 0 ) {
            Die();
        }
    }

    private void Die() {
        if ( gameObject.CompareTag("Enemy")) {
            score.AddScore( scorePoints );
            Destroy(gameObject);
        }

        if ( gameObject.CompareTag("Player")) {
            gameObject.GetComponent<PlayerMovement>().enabled = false;
            GameOver();
        }
    }

    public void GameOver() {
        Time.timeScale = 0;
        uiManager.GameOverUI();
    }

    private void ProtectiveCircle() {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, detectionRadius);

        foreach (Collider2D collider in colliders) {
            if ( !collider.gameObject.CompareTag("Enemy") ) continue;

            Vector2 direction = (collider.transform.position - transform.position).normalized;
            collider.gameObject.GetComponent<EnemyMovement>().Push(direction, 10);
        }
    }

    public void Poison(float damage) {
        gameObject.transform.GetChild(3).gameObject.GetComponent<ParticleSystem>().Play();
        poisonDamage = Mathf.Min(damage / 20, 0.2f);
        poisonTicks = 6;
    }
}
