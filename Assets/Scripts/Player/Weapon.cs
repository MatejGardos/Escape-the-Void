using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    public float normalFireCooldown;
    public float fireForce;
    public int maxShots;
    public Vector2 pointerPos { get; set; } 
    [SerializeField] private GameObject bullet;
    [SerializeField] private Transform firePoint;
    [SerializeField] private AudioClip shootSound;

    public float fireCooldown;
    private Vector2 direction;
    private float fireTimer;
    private int shotsLeft;
    private Dictionary<string, int> properties = null;
    private Color color;

    private void Awake() {
        fireCooldown = normalFireCooldown;
    }

    private void Update() {
        transform.up = pointerPos;
    }

    public void FireProjectile() {
        if ( fireTimer + fireCooldown > Time.time ) return;

        SoundManager.instance.PlaySoundWithRandomPitch(shootSound);
        fireTimer = Time.time;

        int numOfProjectiles = 1;
        if ( properties != null && properties["numberOfShots"] != 0)
            numOfProjectiles = properties["numberOfShots"];
        
        float angleOffset = 0f;
        for ( int i = 0; i < numOfProjectiles; i++ ) {
            GameObject projectile = Instantiate(bullet, firePoint.position, firePoint.rotation);

            if ( shotsLeft > 0 ) 
                projectile.GetComponent<Projectile>().GetProperties(properties, color);
            else {
                properties = null;
                fireCooldown = normalFireCooldown;
            }

            if (i != 0)
                angleOffset = Random.Range(-properties["numberOfShots"] * 5f, properties["numberOfShots"] * 5f );

            Quaternion rotation = Quaternion.Euler(0, 0, angleOffset);
            Vector2 direction = rotation * firePoint.up;

            projectile.GetComponent<Rigidbody2D>().AddForce(direction * fireForce, ForceMode2D.Impulse);

        }
        shotsLeft = Mathf.Max(0, shotsLeft - 1);
    }

    public void GetProperties(Dictionary<string, int> _properties, Color _color) {
        properties = _properties;
        color = _color; 
        shotsLeft = maxShots;
        fireCooldown = Mathf.Max(normalFireCooldown - properties["fire"] * 0.1f, 0.2f);
    }
}
