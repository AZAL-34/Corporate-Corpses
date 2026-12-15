using UnityEngine;

public class BasicEnemyController : MonoBehaviour
{
    public bool invincible; // whether the enemy is being protected by a support enemy ("protected" is a term already used for scope)
    public GameObject projectile;
    public PlayerController player;
    public int health;
    public int maxHealth;

    private AudioSource audioSource;
    private bool flipped; // whether the sprite is flipped
    private int attackDelay; // time to wait between attacks
    private float attackTimer; // time since the last attack
    private float flipDelay; // time to wait between flipping the sprite
    private float flipTimer; // time since the last sprite flip

    private void FireProjectile()
    {
        Instantiate(projectile, transform);
    }

    void Start()
    {
        player = FindAnyObjectByType<PlayerController>();
        health = maxHealth;
        attackDelay = Random.Range(1, 4); // this makes it attack every 1-3 seconds (Random.Range() uses an exclusive maximum)
        attackTimer = 0f;
        flipDelay = 0.5f;
        flipTimer = 0f;
        flipped = false;
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        attackTimer += Time.deltaTime; // deltaTime ensures it takes the same amount of time at different framerates
        if (attackTimer >= attackDelay)
        {
            FireProjectile();
            attackTimer = 0f;
            attackDelay = Random.Range(1, 4); // set the time to wait for the next attack
        }

        flipTimer += Time.deltaTime;
        if (flipTimer >= flipDelay)
        {
            flipped = !flipped; // invert the value
            GetComponent<SpriteRenderer>().flipX = flipped;
            flipTimer = 0f;
        }

        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Sword") && !invincible)
        {
            collision.gameObject.GetComponent<AudioSource>().Play();
            health -= player.attackDamage; // reduce health if attacked when not invincible
        }
    }
}
